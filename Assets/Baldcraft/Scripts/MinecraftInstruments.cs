using System;
using UnityEngine;

public static class MinecraftInstruments
{
	[Serializable]
	public sealed class Instrument
	{
		public string id;

		public string sound;

		public string description;

		public float useDuration;

		public float range;

		public int durabilityDamage;

		public int DurationTicks => Mathf.FloorToInt(useDuration * 20f);
	}

	[Serializable]
	private sealed class Catalog
	{
		public Instrument[] instruments;
	}

	private static Catalog catalog;

	public static readonly string[] Ids = new string[8] { "minecraft:ponder_goat_horn", "minecraft:sing_goat_horn", "minecraft:seek_goat_horn", "minecraft:feel_goat_horn", "minecraft:admire_goat_horn", "minecraft:call_goat_horn", "minecraft:yearn_goat_horn", "minecraft:dream_goat_horn" };

	private static void Load()
	{
		if (catalog == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/instruments26_3");
			catalog = ((textAsset != null) ? JsonUtility.FromJson<Catalog>(textAsset.text) : new Catalog
			{
				instruments = new Instrument[0]
			});
		}
	}

	public static string Validate(string raw)
	{
		if (string.IsNullOrWhiteSpace(raw) || raw.TrimStart().StartsWith("{", StringComparison.Ordinal))
		{
			throw new MinecraftCommandException("Expected a registered instrument id; inline instruments are not supported");
		}
		string text = MinecraftItemRegistry.NormalizeId(MinecraftCommandDispatcher.SnbtString(raw.Trim()));
		if (Array.IndexOf(Ids, text) < 0)
		{
			throw new MinecraftCommandException("Unknown instrument '" + text + "'");
		}
		return text;
	}

	public static Instrument Resolve(MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			return null;
		}
		string id;
		if (stack.components != null && stack.components.TryGetValue("minecraft:instrument", out var value))
		{
			try
			{
				id = Validate(value);
			}
			catch (MinecraftCommandException)
			{
				return null;
			}
		}
		else
		{
			if (!(stack.id == "minecraft:goat_horn"))
			{
				return null;
			}
			id = "minecraft:ponder_goat_horn";
		}
		Load();
		return Array.Find(catalog.instruments, (Instrument instrument) => instrument.id == id);
	}
}
