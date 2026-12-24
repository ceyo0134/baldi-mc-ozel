using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class MinecraftCommandRegistry
{
	[Serializable]
	public class Enchantment
	{
		public string id;

		public int maxLevel;

		public string[] supported;

		public string[] exclusive;
	}

	[Serializable]
	public class Tag
	{
		public string id;

		public string[] values;
	}

	[Serializable]
	private class File
	{
		public Enchantment[] enchantments;

		public string[] damageTypes;

		public string[] entityTypes;

		public Tag[] itemTags;

		public Tag[] entityTags;
	}

	private static File data;

	private static File Data
	{
		get
		{
			if (data == null)
			{
				TextAsset textAsset = Resources.Load<TextAsset>("MinecraftCommands/registry");
				data = ((textAsset != null) ? JsonUtility.FromJson<File>(textAsset.text) : new File
				{
					enchantments = new Enchantment[0],
					damageTypes = new string[0]
				});
			}
			return data;
		}
	}

	public static IEnumerable<Enchantment> Enchantments => Data.enchantments;

	public static IEnumerable<string> DamageTypes => Data.damageTypes;

	public static IEnumerable<string> EntityTypes => Data.entityTypes ?? new string[0];

	public static IEnumerable<Tag> ItemTags => Data.itemTags ?? new Tag[0];

	public static IEnumerable<Tag> EntityTags => Data.entityTags ?? new Tag[0];

	public static Enchantment GetEnchantment(string id)
	{
		return Data.enchantments.FirstOrDefault((Enchantment e) => e.id == MinecraftCommandReader.NormalizeId(id));
	}
}
