using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftDamageTypes
{
	[Serializable]
	public sealed class Definition
	{
		public string id;

		public string scaling;

		public string messageId;

		public float exhaustion;

		public string[] tags;

		public bool Has(string tag)
		{
			if (tags != null)
			{
				return Array.IndexOf(tags, tag) >= 0;
			}
			return false;
		}
	}

	[Serializable]
	private sealed class Catalog
	{
		public Definition[] entries;
	}

	private static Dictionary<string, Definition> entries;

	public static Definition Get(string id)
	{
		if (entries == null)
		{
			entries = new Dictionary<string, Definition>(StringComparer.Ordinal);
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftDamageTypes26_3");
			if (textAsset == null)
			{
				throw new InvalidOperationException("Missing extracted 26.3 damage type registry.");
			}
			Definition[] array = JsonUtility.FromJson<Catalog>(textAsset.text).entries;
			foreach (Definition definition in array)
			{
				entries[definition.id] = definition;
			}
		}
		if (!id.Contains(":"))
		{
			id = "minecraft:" + id;
		}
		if (!entries.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public static string ForKind(MinecraftPlayerStats.DamageKind kind)
	{
		return kind switch
		{
			MinecraftPlayerStats.DamageKind.Fall => "minecraft:fall", 
			MinecraftPlayerStats.DamageKind.Drowning => "minecraft:drown", 
			MinecraftPlayerStats.DamageKind.Starvation => "minecraft:starve", 
			MinecraftPlayerStats.DamageKind.Fire => "minecraft:on_fire", 
			MinecraftPlayerStats.DamageKind.FireContact => "minecraft:in_fire", 
			MinecraftPlayerStats.DamageKind.Lava => "minecraft:lava", 
			MinecraftPlayerStats.DamageKind.Freeze => "minecraft:freeze", 
			MinecraftPlayerStats.DamageKind.Void => "minecraft:out_of_world", 
			MinecraftPlayerStats.DamageKind.Suffocation => "minecraft:in_wall", 
			MinecraftPlayerStats.DamageKind.Magic => "minecraft:magic", 
			MinecraftPlayerStats.DamageKind.Wither => "minecraft:wither", 
			MinecraftPlayerStats.DamageKind.Melee => "minecraft:mob_attack", 
			MinecraftPlayerStats.DamageKind.Projectile => "minecraft:arrow", 
			MinecraftPlayerStats.DamageKind.Explosion => "minecraft:explosion", 
			_ => "minecraft:generic", 
		};
	}
}
