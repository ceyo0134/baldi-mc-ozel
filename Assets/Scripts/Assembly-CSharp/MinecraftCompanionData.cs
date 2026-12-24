using System;
using System.Linq;
using UnityEngine;

public static class MinecraftCompanionData
{
	[Serializable]
	public sealed class Variant
	{
		public string family;

		public string id;
	}

	[Serializable]
	public sealed class Voice
	{
		public string family;

		public string id;

		public string action;

		public string @event;

		public bool baby;
	}

	[Serializable]
	public sealed class Food
	{
		public string family;

		public string[] items;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Variant[] variants;

		public Voice[] sounds;

		public Food[] foods;
	}

	private static Catalog catalog;

	public static readonly string[] Dyes = new string[16]
	{
		"white", "orange", "magenta", "light_blue", "yellow", "lime", "pink", "gray", "light_gray", "cyan",
		"purple", "blue", "brown", "green", "red", "black"
	};

	private static Catalog Data
	{
		get
		{
			if (catalog == null)
			{
				TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEntities/companions26_3");
				catalog = ((textAsset != null) ? JsonUtility.FromJson<Catalog>(textAsset.text) : new Catalog
				{
					variants = new Variant[0],
					sounds = new Voice[0],
					foods = new Food[0]
				});
			}
			return catalog;
		}
	}

	public static string[] Variants(string family)
	{
		return (from v in Data.variants
			where v.family == family
			select v.id).ToArray();
	}

	public static string[] Voices(string family)
	{
		return (from v in Data.sounds
			where v.family == family
			select v.id).Distinct().ToArray();
	}

	public static string Validate(string family, string id, bool sound = false)
	{
		id = (id ?? "").Replace("minecraft:", "");
		if (!(sound ? Voices(family) : Variants(family)).Contains(id))
		{
			throw new MinecraftCommandException("Unknown " + family + (sound ? " sound" : "") + " variant '" + id + "'");
		}
		return id;
	}

	public static bool IsFood(string entity, string item)
	{
		return Data.foods.FirstOrDefault((Food f) => "minecraft:" + f.family == entity)?.items.Contains(item) ?? false;
	}

	public static string Sound(string family, string variant, bool baby, string action)
	{
		return Data.sounds.FirstOrDefault((Voice v) => v.family == family && v.id == variant && v.baby == baby && v.action == action)?.@event;
	}

	public static int Dye(string item)
	{
		return Array.IndexOf(Dyes, (item ?? "").Replace("minecraft:", "").Replace("_dye", ""));
	}

	public static int MixedCollar(int a, int b)
	{
		if (a == b)
		{
			return a;
		}
		int num = Math.Min(a, b);
		int num2 = Math.Max(a, b);
		switch (num + "," + num2)
		{
		case "0,11":
			return 3;
		case "0,13":
			return 5;
		case "0,14":
			return 6;
		case "0,15":
			return 7;
		case "0,7":
		case "0,8":
			return 8;
		case "4,14":
			return 1;
		case "6,10":
		case "3,14":
			return 2;
		case "11,13":
			return 9;
		case "11,14":
			return 10;
		default:
			if (!(UnityEngine.Random.value < 0.5f))
			{
				return b;
			}
			return a;
		}
	}
}
