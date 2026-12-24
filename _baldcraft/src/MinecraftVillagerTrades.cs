using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class MinecraftVillagerTrades
{
	[Serializable]
	private sealed class Effect
	{
		public string type;

		public int duration;
	}

	[Serializable]
	private sealed class Entry
	{
		public string id;

		public MinecraftPassiveMobMenu.StackData want;

		public MinecraftPassiveMobMenu.StackData wantB;

		public MinecraftPassiveMobMenu.StackData give;

		public int maxUses;

		public int xp;

		public int enchantMin;

		public int enchantMax;

		public float multiplier;

		public string[] variants;

		public string[] enchantments;

		public string[] doubleEnchantments;

		public string[] potions;

		public Effect[] stew;

		public bool randomEnchant;

		public bool additionalCost;

		public bool dye;

		public bool exploration;
	}

	[Serializable]
	private sealed class Group
	{
		public string profession;

		public int level;

		public int amount;

		public bool duplicates;

		public Entry[] entries;
	}

	[Serializable]
	private sealed class Enchantment
	{
		public string id;

		public int maxLevel;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Group[] groups;

		public Enchantment[] enchantments;
	}

	private static Catalog data;

	private static Dictionary<string, int> enchantLevels;

	private static void Load()
	{
		if (data == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEntities/villager-trades");
			data = ((textAsset != null) ? JsonUtility.FromJson<Catalog>(textAsset.text) : new Catalog
			{
				groups = Array.Empty<Group>(),
				enchantments = Array.Empty<Enchantment>()
			});
			enchantLevels = data.enchantments.ToDictionary((Enchantment e) => e.id, (Enchantment e) => e.maxLevel);
		}
	}

	private static MinecraftItemStack Stack(MinecraftPassiveMobMenu.StackData s)
	{
		if (s == null)
		{
			return new MinecraftItemStack();
		}
		MinecraftItemStack minecraftItemStack = new MinecraftItemStack(s.id, s.count);
		MinecraftPassiveMobMenu.ComponentValue[] array = s.components ?? Array.Empty<MinecraftPassiveMobMenu.ComponentValue>();
		foreach (MinecraftPassiveMobMenu.ComponentValue componentValue in array)
		{
			minecraftItemStack.components[componentValue.key] = componentValue.value;
		}
		return minecraftItemStack;
	}

	public static List<MinecraftPassiveMobMenu.Offer> Create(string profession, string variant, int level)
	{
		Load();
		Group group = data.groups.FirstOrDefault((Group g) => g.profession == profession && g.level == level);
		List<MinecraftPassiveMobMenu.Offer> list = new List<MinecraftPassiveMobMenu.Offer>();
		if (group == null)
		{
			return list;
		}
		List<Entry> list2 = new List<Entry>(group.entries);
		while (list2.Count > 0 && list.Count < group.amount)
		{
			int index = UnityEngine.Random.Range(0, list2.Count);
			Entry e = list2[index];
			if (!group.duplicates)
			{
				list2.RemoveAt(index);
			}
			MinecraftPassiveMobMenu.Offer offer = Build(e, variant);
			if (offer != null)
			{
				list.Add(offer);
			}
			else if (group.duplicates)
			{
				list2.RemoveAt(index);
			}
		}
		return list;
	}

	private static MinecraftPassiveMobMenu.Offer Build(Entry e, string variant)
	{
		if (e.variants != null && e.variants.Length != 0 && !e.variants.Contains("minecraft:" + variant))
		{
			return null;
		}
		if (e.exploration)
		{
			return null;
		}
		MinecraftItemStack minecraftItemStack = Stack(e.give);
		int num = 0;
		if (e.enchantMin > 0)
		{
			int num2 = UnityEngine.Random.Range(e.enchantMin, e.enchantMax + 1);
			foreach (KeyValuePair<string, int> item in MinecraftEnchanting.EnchantAtLevel(minecraftItemStack, num2, UnityEngine.Random.Range(0, int.MaxValue)))
			{
				minecraftItemStack.enchantments[item.Key] = item.Value;
			}
			if (minecraftItemStack.enchantments.Count == 0)
			{
				return null;
			}
			if (e.additionalCost)
			{
				num = num2;
			}
		}
		if (e.randomEnchant)
		{
			if (e.enchantments == null || e.enchantments.Length == 0)
			{
				return null;
			}
			string text = e.enchantments[UnityEngine.Random.Range(0, e.enchantments.Length)];
			int num3 = UnityEngine.Random.Range(1, enchantLevels[text] + 1);
			minecraftItemStack.components["minecraft:stored_enchantments"] = "{" + MinecraftContainerContents.Quote(text) + ":" + num3 + "}";
			if (e.additionalCost)
			{
				num = 2 + UnityEngine.Random.Range(0, 5 + num3 * 10) + 3 * num3;
			}
			if (e.doubleEnchantments != null && e.doubleEnchantments.Contains(text))
			{
				num *= 2;
			}
		}
		if (e.dye)
		{
			string[] array = new string[16]
			{
				"white", "orange", "magenta", "light_blue", "yellow", "lime", "pink", "gray", "light_gray", "cyan",
				"purple", "blue", "brown", "green", "red", "black"
			};
			int num4 = 1 + ((UnityEngine.Random.value < 0.75f) ? 1 : 0) + ((UnityEngine.Random.value < 0.75f) ? 1 : 0);
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			for (int i = 0; i < num4; i++)
			{
				Color32 color = MinecraftBanner.DyeColor(array[UnityEngine.Random.Range(0, 16)]);
				num5 += color.r;
				num6 += color.g;
				num7 += color.b;
				num8 += Math.Max(color.r, Math.Max(color.g, color.b));
			}
			num5 /= num4;
			num6 /= num4;
			num7 /= num4;
			float num9 = (float)num8 / (float)num4 / (float)Mathf.Max(1, Mathf.Max(num5, Mathf.Max(num6, num7)));
			minecraftItemStack.components["minecraft:dyed_color"] = (((int)((float)num5 * num9) << 16) | ((int)((float)num6 * num9) << 8) | (int)((float)num7 * num9)).ToString();
		}
		if (e.stew != null && e.stew.Length != 0)
		{
			Effect effect = e.stew[UnityEngine.Random.Range(0, e.stew.Length)];
			minecraftItemStack.components["minecraft:suspicious_stew_effects"] = "[{id:" + MinecraftContainerContents.Quote(effect.type) + ",duration:" + ((effect.type == "minecraft:saturation") ? effect.duration : (effect.duration * 20)) + "}]";
		}
		if (e.potions != null && e.potions.Length != 0)
		{
			minecraftItemStack.components["minecraft:potion_contents"] = "{potion:" + MinecraftContainerContents.Quote(e.potions[UnityEngine.Random.Range(0, e.potions.Length)]) + "}";
		}
		MinecraftItemStack minecraftItemStack2 = Stack(e.want);
		minecraftItemStack2.count = Mathf.Clamp(minecraftItemStack2.count + num, 0, minecraftItemStack2.MaxStack);
		if (minecraftItemStack2.IsEmpty)
		{
			return null;
		}
		return new MinecraftPassiveMobMenu.Offer
		{
			cost = minecraftItemStack2,
			costB = Stack(e.wantB),
			result = minecraftItemStack,
			maxUses = Math.Max(1, e.maxUses),
			baseCost = minecraftItemStack2.count,
			xp = e.xp,
			priceMultiplier = e.multiplier,
			sourceId = e.id
		};
	}

	public static int MinimumXp(int level)
	{
		return (new int[6] { 0, 0, 10, 70, 150, 250 })[Mathf.Clamp(level, 1, 5)];
	}

	public static int MaximumXp(int level)
	{
		return (new int[6] { 0, 10, 70, 150, 250, 250 })[Mathf.Clamp(level, 1, 5)];
	}
}
