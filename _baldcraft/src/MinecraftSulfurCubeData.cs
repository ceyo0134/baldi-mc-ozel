using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftSulfurCubeData
{
	[Serializable]
	public sealed class Modifier
	{
		public string attribute;

		public string operation;

		public float amount;
	}

	[Serializable]
	public sealed class Knockback
	{
		public float horizontal_power = 0.33f;

		public float vertical_power = 0.06f;
	}

	[Serializable]
	public sealed class Sounds
	{
		public string hit_sound = "entity.sulfur_cube.regular.hit";

		public string push_sound = "entity.sulfur_cube.regular.push";

		public float push_sound_cooldown = 0.5f;

		public float push_sound_impulse_threshold = 0.2f;
	}

	[Serializable]
	public sealed class Explosion
	{
		public float power;

		public int fuse;

		public bool causes_fire;
	}

	[Serializable]
	public sealed class Contact
	{
		public float amount;

		public string damage_type;

		public bool attribute_to_source;
	}

	[Serializable]
	public sealed class Archetype
	{
		public string id;

		public string[] items;

		public Modifier[] attribute_modifiers;

		public bool buoyant;

		public Explosion explosion;

		public Contact contact_damage;

		public Knockback knockback_modifiers;

		public Sounds sound_settings;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Archetype[] archetypes;

		public string[] immune;
	}

	public sealed class Profile
	{
		public float bounce;

		public float friction = 1f;

		public float drag = 1f;

		public float resistance;

		public float explosionResistance;

		public bool buoyant;

		public Explosion explosion;

		public Knockback knockback = new Knockback();

		public Sounds sounds = new Sounds();

		public readonly List<Contact> contacts = new List<Contact>();
	}

	private static Catalog catalog;

	private static readonly Dictionary<string, Profile> profiles = new Dictionary<string, Profile>();

	private static HashSet<string> immune;

	private static void Load()
	{
		if (catalog == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEntities/sulfur-cube-data");
			catalog = ((textAsset != null) ? JsonUtility.FromJson<Catalog>(textAsset.text) : new Catalog
			{
				archetypes = new Archetype[0],
				immune = new string[0]
			});
			immune = new HashSet<string>(catalog.immune);
		}
	}

	public static bool Swallowable(string id)
	{
		Load();
		if (string.IsNullOrEmpty(id))
		{
			return false;
		}
		Archetype[] archetypes = catalog.archetypes;
		for (int i = 0; i < archetypes.Length; i++)
		{
			if (Array.IndexOf(archetypes[i].items, id) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool Immune(string type)
	{
		Load();
		return immune.Contains(MinecraftItemRegistry.NormalizeId(type));
	}

	public static Profile For(string id)
	{
		Load();
		if (profiles.TryGetValue(id ?? "", out var value))
		{
			return value;
		}
		value = new Profile();
		Archetype[] archetypes = catalog.archetypes;
		foreach (Archetype archetype in archetypes)
		{
			if (Array.IndexOf(archetype.items, id) < 0)
			{
				continue;
			}
			value.buoyant |= archetype.buoyant;
			if (archetype.explosion != null && archetype.explosion.power > 0f)
			{
				value.explosion = archetype.explosion;
			}
			if (archetype.contact_damage != null && archetype.contact_damage.amount > 0f)
			{
				value.contacts.Add(archetype.contact_damage);
			}
			value.knockback = archetype.knockback_modifiers;
			value.sounds = archetype.sound_settings;
			Modifier[] attribute_modifiers = archetype.attribute_modifiers;
			foreach (Modifier modifier in attribute_modifiers)
			{
				switch (modifier.attribute)
				{
				case "minecraft:bounciness":
					Apply(ref value.bounce, modifier);
					break;
				case "minecraft:friction_modifier":
					Apply(ref value.friction, modifier);
					break;
				case "minecraft:air_drag_modifier":
					Apply(ref value.drag, modifier);
					break;
				case "minecraft:knockback_resistance":
					Apply(ref value.resistance, modifier);
					break;
				case "minecraft:explosion_knockback_resistance":
					Apply(ref value.explosionResistance, modifier);
					break;
				}
			}
		}
		profiles[id ?? ""] = value;
		return value;
	}

	private static void Apply(ref float value, Modifier mod)
	{
		if (mod.operation == "add_multiplied_total")
		{
			value *= 1f + mod.amount;
		}
		else
		{
			value += mod.amount;
		}
	}
}
