using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public class MinecraftPlayerEffects : MonoBehaviour
{
	[Serializable]
	public class Effect
	{
		public string id;

		public int duration;

		public int amplifier;

		public bool hideParticles;

		public bool ambient;

		public bool showIcon = true;

		public Effect hidden;

		public Effect Clone()
		{
			return new Effect
			{
				id = id,
				duration = duration,
				amplifier = amplifier,
				hideParticles = hideParticles,
				ambient = ambient,
				showIcon = showIcon,
				hidden = hidden?.Clone()
			};
		}
	}

	private readonly List<Effect> entries = new List<Effect>();

	private static readonly string[] ids = new string[40]
	{
		"speed", "slowness", "haste", "mining_fatigue", "strength", "instant_health", "instant_damage", "jump_boost", "nausea", "regeneration",
		"resistance", "fire_resistance", "water_breathing", "invisibility", "blindness", "night_vision", "hunger", "weakness", "poison", "wither",
		"health_boost", "absorption", "saturation", "glowing", "levitation", "luck", "unluck", "slow_falling", "conduit_power", "dolphins_grace",
		"bad_omen", "hero_of_the_village", "darkness", "trial_omen", "raid_omen", "wind_charged", "weaving", "oozing", "infested", "breath_of_the_nautilus"
	};

	private MinecraftPlayerStats stats;

	private MinecraftPlayerController motor;

	private int ticks;

	private int healthBonus;

	private int absorptionMax;

	private double fallBonus;

	public IReadOnlyList<Effect> Entries => entries;

	public static IEnumerable<string> EffectIds
	{
		get
		{
			string[] array = ids;
			foreach (string text in array)
			{
				yield return "minecraft:" + text;
			}
		}
	}

	private static string Key(string id)
	{
		if (id == null || !id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			return id;
		}
		return id.Substring(10);
	}

	public static bool IsValid(string id)
	{
		return Array.IndexOf(ids, Key(id)) >= 0;
	}

	public bool Has(string id)
	{
		return Find(id) != null;
	}

	public int Amplifier(string id)
	{
		return Find(id)?.amplifier ?? (-1);
	}

	private Effect Find(string id)
	{
		string key = Key(id);
		return entries.Find((Effect e) => e.id == key);
	}

	private void Resolve()
	{
		if (stats == null)
		{
			stats = GetComponent<MinecraftPlayerStats>();
		}
		if (motor == null)
		{
			motor = GetComponent<MinecraftPlayerController>();
		}
	}

	public bool Give(string id, int durationTicks, int amplifier, bool hideParticles = false, bool ambient = false, bool? showIcon = null)
	{
		if (!IsValid(id) || durationTicks < -1 || amplifier < 0 || amplifier > 255)
		{
			return false;
		}
		Resolve();
		id = Key(id);
		switch (id)
		{
		case "instant_health":
			stats?.Heal(Math.Max(4 << amplifier, 0));
			return true;
		case "instant_damage":
			stats?.Damage(6 << amplifier, MinecraftPlayerStats.DamageKind.Magic);
			return true;
		case "saturation":
			stats?.AddHunger(amplifier + 1, (amplifier + 1) * 2);
			return true;
		default:
		{
			Effect effect = new Effect
			{
				id = id,
				duration = durationTicks,
				amplifier = amplifier,
				hideParticles = hideParticles,
				ambient = ambient,
				showIcon = (showIcon ?? (!hideParticles))
			};
			Effect effect2 = Find(id);
			bool flag;
			if (effect2 == null)
			{
				entries.Add(effect);
				flag = true;
			}
			else
			{
				flag = Merge(effect2, effect);
			}
			if (((id == "absorption") & flag) && stats != null)
			{
				stats.absorption = Math.Max(stats.absorption, 4 * (amplifier + 1));
			}
			ApplyAttributes();
			return flag;
		}
		}
	}

	private static bool Shorter(Effect a, Effect b)
	{
		if (a.duration != -1)
		{
			if (b.duration != -1)
			{
				return a.duration < b.duration;
			}
			return true;
		}
		return false;
	}

	private static bool Merge(Effect a, Effect b)
	{
		bool flag = false;
		if (b.amplifier > a.amplifier)
		{
			if (Shorter(b, a))
			{
				Effect hidden = a.Clone();
				a.hidden = hidden;
			}
			a.amplifier = b.amplifier;
			a.duration = b.duration;
			flag = true;
		}
		else if (Shorter(a, b))
		{
			if (b.amplifier == a.amplifier)
			{
				a.duration = b.duration;
				flag = true;
			}
			else if (a.hidden == null)
			{
				a.hidden = b.Clone();
			}
			else
			{
				Merge(a.hidden, b);
			}
		}
		if ((!b.ambient && a.ambient) | flag)
		{
			a.ambient = b.ambient;
			flag = true;
		}
		if (a.hideParticles != b.hideParticles)
		{
			a.hideParticles = b.hideParticles;
			flag = true;
		}
		if (a.showIcon != b.showIcon)
		{
			a.showIcon = b.showIcon;
			flag = true;
		}
		return flag;
	}

	public int Clear(string id = null)
	{
		int result = ((id == null) ? entries.Count : entries.RemoveAll((Effect e) => e.id == Key(id)));
		if (id == null)
		{
			entries.Clear();
		}
		ApplyAttributes();
		return result;
	}

	private static void Decrement(Effect effect)
	{
		if (effect.hidden != null)
		{
			Decrement(effect.hidden);
		}
		if (effect.duration > 0)
		{
			effect.duration--;
		}
	}

	private static bool Due(int tick, int period, int amplifier)
	{
		int num = period >> (amplifier & 0x1F);
		if (num > 0)
		{
			return tick % num == 0;
		}
		return true;
	}

	public void SimulateTick()
	{
		Resolve();
		ticks++;
		for (int num = entries.Count - 1; num >= 0; num--)
		{
			Effect effect = entries[num];
			int tick = ((effect.duration == -1) ? ticks : effect.duration);
			if (effect.duration == 0)
			{
				entries.RemoveAt(num);
			}
			else
			{
				if (stats != null && !stats.IsDead)
				{
					if (effect.id == "regeneration" && Due(tick, 50, effect.amplifier))
					{
						stats.Heal(1f);
					}
					else if (effect.id == "poison" && Due(tick, 25, effect.amplifier) && stats.health > 1f)
					{
						stats.Damage(1f, MinecraftPlayerStats.DamageKind.Magic);
					}
					else if (effect.id == "wither" && Due(tick, 40, effect.amplifier))
					{
						stats.Damage(1f, MinecraftPlayerStats.DamageKind.Wither);
					}
					else if (effect.id == "hunger")
					{
						stats.AddExhaustion(0.005f * (float)(effect.amplifier + 1));
					}
					else if (effect.id == "absorption" && stats.absorption <= 0f)
					{
						effect.duration = 0;
					}
				}
				Decrement(effect);
				if (effect.duration == 0 && effect.hidden != null)
				{
					entries[num] = effect.hidden;
					effect = entries[num];
				}
				if (effect.duration == 0)
				{
					entries.RemoveAt(num);
				}
			}
		}
		ApplyAttributes();
	}

	public void ApplyAttributes()
	{
		Resolve();
		if (motor != null)
		{
			MinecraftAttributes attributes = motor.attributes;
			attributes.speedLevel = Amplifier("speed") + 1;
			attributes.slownessLevel = Amplifier("slowness") + 1;
			attributes.jumpBoost = Amplifier("jump_boost") + 1;
			attributes.levitationLevel = Amplifier("levitation") + 1;
			attributes.slowFalling = Has("slow_falling");
			attributes.dolphinsGrace = Has("dolphins_grace");
			attributes.blindness = Has("blindness");
			double num = attributes.jumpBoost;
			attributes.safeFallDistance += num - fallBonus;
			fallBonus = num;
		}
		if (stats != null)
		{
			stats.waterBreathing = Has("water_breathing") || Has("conduit_power") || Has("breath_of_the_nautilus");
			stats.holdAirOnly = Has("breath_of_the_nautilus") && !Has("water_breathing") && !Has("conduit_power");
			stats.fireResistance = Has("fire_resistance");
			stats.resistanceLevel = Amplifier("resistance") + 1;
			int num2 = 4 * (Amplifier("health_boost") + 1);
			stats.maxHealth += num2 - healthBonus;
			healthBonus = num2;
			stats.health = Mathf.Min(stats.health, stats.maxHealth);
			int num3 = 4 * (Amplifier("absorption") + 1);
			if (num3 < absorptionMax)
			{
				stats.absorption = Mathf.Min(stats.absorption, num3);
			}
			absorptionMax = num3;
		}
	}
}
