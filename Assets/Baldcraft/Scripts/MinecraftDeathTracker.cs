using System.Collections.Generic;

public sealed class MinecraftDeathTracker
{
	private sealed class Entry
	{
		public MinecraftDeathMessageContext.Source source;

		public MinecraftDamageTypes.Definition damageType;

		public float damage;

		public float fallDistance;

		public string fallLocation;
	}

	private readonly List<Entry> entries = new List<Entry>();

	private int lastDamageTick;

	private int lastAttackerTick;

	private bool combat;

	private string lastAttacker;

	public void Clear()
	{
		entries.Clear();
		combat = false;
		lastAttacker = null;
	}

	public void Tick(int tick)
	{
		if (lastAttacker != null && tick - lastAttackerTick > 100)
		{
			lastAttacker = null;
		}
		if (entries.Count > 0 && tick - lastDamageTick > (combat ? 300 : 100))
		{
			entries.Clear();
			combat = false;
		}
	}

	public void Accept(MinecraftDeathMessageContext.Source source, MinecraftDamageTypes.Definition type, float damage, float fallDistance, string fallLocation, int tick, bool aliveAfter)
	{
		Tick(tick);
		if (!string.IsNullOrEmpty(source.attackerName))
		{
			lastAttacker = source.attackerName;
			lastAttackerTick = tick;
			if (aliveAfter)
			{
				combat = true;
			}
		}
		if (!(damage <= 0f))
		{
			entries.Add(new Entry
			{
				source = source,
				damageType = type,
				damage = damage,
				fallDistance = fallDistance,
				fallLocation = fallLocation
			});
			lastDamageTick = tick;
		}
	}

	private static bool NamedWeapon(MinecraftDeathMessageContext.Source source)
	{
		if (source.weapon != null && !source.weapon.IsEmpty && source.weapon.components != null)
		{
			return source.weapon.components.ContainsKey("minecraft:custom_name");
		}
		return false;
	}

	private static string Weapon(MinecraftDeathMessageContext.Source source)
	{
		return "[" + source.weapon.DisplayName + "]";
	}

	public string Message(string victim)
	{
		if (entries.Count == 0)
		{
			return MinecraftDeathLanguage.Text("death.attack.generic", victim);
		}
		Entry entry = entries[entries.Count - 1];
		MinecraftDeathMessageContext.Source source = entry.source;
		if (entry.damageType.id == "minecraft:fall" || entry.damageType.id == "minecraft:ender_pearl")
		{
			Entry entry2 = null;
			Entry entry3 = null;
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < entries.Count; i++)
			{
				Entry entry4 = entries[i];
				bool flag = entry4.damageType.Has("always_most_significant_fall");
				float num3 = (flag ? float.MaxValue : entry4.fallDistance);
				if ((entry4.damageType.Has("is_fall") || flag) && num3 > 0f && (entry2 == null || num3 > num))
				{
					entry2 = ((i > 0) ? entries[i - 1] : entry4);
					num = num3;
				}
				if (entry4.fallLocation != null && (entry3 == null || entry4.damage > num2))
				{
					entry3 = entry4;
					num2 = entry4.damage;
				}
			}
			Entry entry5 = ((num > 5f && entry2 != null) ? entry2 : ((num2 > 5f) ? entry3 : null));
			if (entry5 != null)
			{
				if (entry5.damageType.Has("is_fall") || entry5.damageType.Has("always_most_significant_fall"))
				{
					return MinecraftDeathLanguage.Text("death.fell.accident." + (entry5.fallLocation ?? "generic"), victim);
				}
				MinecraftDeathMessageContext.Source source2 = entry5.source;
				if (!string.IsNullOrEmpty(source2.attackerName) && source2.attackerName != source.attackerName)
				{
					return MinecraftDeathLanguage.Text(NamedWeapon(source2) ? "death.fell.assist.item" : "death.fell.assist", victim, source2.attackerName, NamedWeapon(source2) ? Weapon(source2) : "");
				}
				if (!string.IsNullOrEmpty(source.attackerName))
				{
					return MinecraftDeathLanguage.Text(NamedWeapon(source) ? "death.fell.finish.item" : "death.fell.finish", victim, source.attackerName, NamedWeapon(source) ? Weapon(source) : "");
				}
				return MinecraftDeathLanguage.Text("death.fell.killer", victim);
			}
		}
		string text = "death.attack." + entry.damageType.messageId;
		if (entry.damageType.id == "minecraft:bad_respawn_point")
		{
			return MinecraftDeathLanguage.Text(text + ".message", victim, "[" + MinecraftDeathLanguage.Text(text + ".link") + "]");
		}
		string text2 = source.attackerName ?? source.directEntityName;
		if (text2 == null)
		{
			if (lastAttacker == null)
			{
				return MinecraftDeathLanguage.Text(text, victim);
			}
			return MinecraftDeathLanguage.Text(text + ".player", victim, lastAttacker);
		}
		if (!NamedWeapon(source))
		{
			return MinecraftDeathLanguage.Text(text, victim, text2);
		}
		return MinecraftDeathLanguage.Text(text + ".item", victim, text2, Weapon(source));
	}
}
