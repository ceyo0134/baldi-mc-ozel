using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class MinecraftEnchanting
{
	[Serializable]
	public sealed class Enchantment
	{
		public string id;

		public int weight;

		public int maxLevel;

		public int minBase;

		public int minPerLevel;

		public int maxBase;

		public int maxPerLevel;

		public string[] primary;

		public string[] exclusive;
	}

	[Serializable]
	public sealed class Item
	{
		public string id;

		public int value;
	}

	[Serializable]
	private sealed class Data
	{
		public Enchantment[] enchantments;

		public Item[] items;

		public string[] words;

		public string[] providers;

		public string[] transmitters;

		public int[] glyphWidths;
	}

	public sealed class Offer
	{
		public int cost;

		public int clueLevel;

		public string clue;

		public List<KeyValuePair<string, int>> enchantments = new List<KeyValuePair<string, int>>();
	}

	private sealed class Candidate
	{
		public Enchantment enchantment;

		public int level;
	}

	public sealed class JavaRandom
	{
		private const long Mask = 281474976710655L;

		private long state;

		public JavaRandom(int seed)
		{
			SetSeed(seed);
		}

		public void SetSeed(long seed)
		{
			state = (seed ^ 0x5DEECE66DL) & 0xFFFFFFFFFFFFL;
		}

		private int Next(int bits)
		{
			state = (state * 25214903917L + 11) & 0xFFFFFFFFFFFFL;
			return (int)((ulong)state >> 48 - bits);
		}

		public int NextInt()
		{
			return Next(32);
		}

		public int NextInt(int bound)
		{
			if (bound <= 0)
			{
				throw new ArgumentOutOfRangeException("bound");
			}
			if ((bound & -bound) == bound)
			{
				return (int)((long)bound * (long)Next(31) >> 31);
			}
			int num;
			int num2;
			do
			{
				num = Next(31);
				num2 = num % bound;
			}
			while (num - num2 + (bound - 1) < 0);
			return num2;
		}

		public float NextFloat()
		{
			return (float)Next(24) / 16777216f;
		}
	}

	private static Data data;

	private static Dictionary<string, int> enchantability;

	private static HashSet<string> providers;

	private static HashSet<string> transmitters;

	private static void Load()
	{
		if (MinecraftEnchanting.data == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEnchanting/catalog");
			Data obj;
			if (!(textAsset != null))
			{
				Data data = new Data();
				data.enchantments = Array.Empty<Enchantment>();
				data.items = Array.Empty<Item>();
				data.words = new string[1] { "enchant" };
				data.glyphWidths = new int[256];
				data.providers = new string[1] { "minecraft:bookshelf" };
				data.transmitters = new string[1] { "minecraft:air" };
				obj = data;
			}
			else
			{
				obj = JsonUtility.FromJson<Data>(textAsset.text);
			}
			MinecraftEnchanting.data = obj;
			enchantability = MinecraftEnchanting.data.items.ToDictionary((Item x) => x.id, (Item x) => x.value);
			providers = new HashSet<string>(MinecraftEnchanting.data.providers);
			transmitters = new HashSet<string>(MinecraftEnchanting.data.transmitters);
		}
	}

	public static bool ProvidesPower(string id)
	{
		Load();
		return providers.Contains(id);
	}

	public static bool TransmitsPower(string id)
	{
		Load();
		return transmitters.Contains(id);
	}

	public static int Enchantability(MinecraftItemStack stack)
	{
		Load();
		if (stack == null || stack.IsEmpty)
		{
			return 0;
		}
		if (stack.components.TryGetValue("minecraft:enchantable", out var value))
		{
			if (int.TryParse(value, out var result))
			{
				return Math.Max(0, result);
			}
			try
			{
				if (MinecraftCommandDispatcher.ComponentMap(value).TryGetValue("value", out var value2) && int.TryParse(value2, out var result2))
				{
					return Math.Max(0, result2);
				}
			}
			catch (MinecraftCommandException)
			{
			}
		}
		if (!enchantability.TryGetValue(stack.id, out var value3))
		{
			return 0;
		}
		return value3;
	}

	public static bool CanEnchant(MinecraftItemStack stack)
	{
		if (stack != null && !stack.IsEmpty && Enchantability(stack) > 0)
		{
			return MinecraftAnvil.Enchantments(stack).Count == 0;
		}
		return false;
	}

	public static Offer[] Offers(MinecraftItemStack stack, int shelves, int seed)
	{
		Offer[] array = new Offer[3]
		{
			new Offer(),
			new Offer(),
			new Offer()
		};
		if (!CanEnchant(stack))
		{
			return array;
		}
		shelves = Math.Min(15, Math.Max(0, shelves));
		JavaRandom javaRandom = new JavaRandom(seed);
		for (int i = 0; i < 3; i++)
		{
			int num = javaRandom.NextInt(8) + 1 + (shelves >> 1) + javaRandom.NextInt(shelves + 1);
			int num2 = i switch
			{
				1 => num * 2 / 3 + 1, 
				0 => Math.Max(num / 3, 1), 
				_ => Math.Max(num, shelves * 2), 
			};
			array[i].cost = ((num2 >= i + 1) ? num2 : 0);
		}
		for (int j = 0; j < 3; j++)
		{
			Offer offer = array[j];
			if (offer.cost != 0)
			{
				javaRandom.SetSeed(seed + j);
				offer.enchantments = Select(stack, offer.cost, javaRandom);
				if (stack.id == "minecraft:book" && offer.enchantments.Count > 1)
				{
					offer.enchantments.RemoveAt(javaRandom.NextInt(offer.enchantments.Count));
				}
				if (offer.enchantments.Count != 0)
				{
					KeyValuePair<string, int> keyValuePair = offer.enchantments[javaRandom.NextInt(offer.enchantments.Count)];
					offer.clue = keyValuePair.Key;
					offer.clueLevel = keyValuePair.Value;
				}
			}
		}
		return array;
	}

	public static List<KeyValuePair<string, int>> EnchantAtLevel(MinecraftItemStack stack, int cost, int seed)
	{
		Load();
		if (Enchantability(stack) > 0)
		{
			return Select(stack, cost, new JavaRandom(seed));
		}
		return new List<KeyValuePair<string, int>>();
	}

	private static List<KeyValuePair<string, int>> Select(MinecraftItemStack stack, int cost, JavaRandom random)
	{
		int num = Enchantability(stack);
		cost += 1 + random.NextInt(num / 4 + 1) + random.NextInt(num / 4 + 1);
		float num2 = (random.NextFloat() + random.NextFloat() - 1f) * 0.15f;
		cost = Math.Max(1, (int)Math.Floor((float)cost + (float)cost * num2 + 0.5f));
		List<Candidate> list = new List<Candidate>();
		Enchantment[] enchantments = data.enchantments;
		foreach (Enchantment enchantment in enchantments)
		{
			if (stack.id != "minecraft:book" && !enchantment.primary.Contains(stack.id))
			{
				continue;
			}
			for (int num3 = enchantment.maxLevel; num3 >= 1; num3--)
			{
				if (cost >= enchantment.minBase + enchantment.minPerLevel * (num3 - 1) && cost <= enchantment.maxBase + enchantment.maxPerLevel * (num3 - 1))
				{
					list.Add(new Candidate
					{
						enchantment = enchantment,
						level = num3
					});
					break;
				}
			}
		}
		List<Candidate> list2 = new List<Candidate>();
		if (list.Count > 0)
		{
			list2.Add(Weighted(list, random));
			while (random.NextInt(50) <= cost)
			{
				Enchantment previous = list2[list2.Count - 1].enchantment;
				list.RemoveAll((Candidate c) => c.enchantment.id == previous.id || previous.exclusive.Contains(c.enchantment.id) || c.enchantment.exclusive.Contains(previous.id));
				if (list.Count == 0)
				{
					break;
				}
				list2.Add(Weighted(list, random));
				cost /= 2;
			}
		}
		return list2.Select((Candidate c) => new KeyValuePair<string, int>(c.enchantment.id, c.level)).ToList();
	}

	private static Candidate Weighted(List<Candidate> choices, JavaRandom random)
	{
		int num = random.NextInt(choices.Sum((Candidate c) => c.enchantment.weight));
		foreach (Candidate choice in choices)
		{
			num -= choice.enchantment.weight;
			if (num < 0)
			{
				return choice;
			}
		}
		return choices[choices.Count - 1];
	}

	public static string[] Names(int seed, Offer[] offers)
	{
		Load();
		JavaRandom javaRandom = new JavaRandom(seed);
		string[] array = new string[3];
		for (int i = 0; i < 3; i++)
		{
			if (offers[i].cost == 0)
			{
				array[i] = "";
				continue;
			}
			int num = javaRandom.NextInt(2) + 3;
			List<string> list = new List<string>();
			for (int j = 0; j < num; j++)
			{
				list.Add(data.words[javaRandom.NextInt(data.words.Length)]);
			}
			float num2 = 86f - MinecraftGuiFont.Width(offers[i].cost.ToString());
			string text = string.Join(" ", list);
			string text2 = "";
			int num3 = 0;
			string text3 = text;
			for (int k = 0; k < text3.Length; k++)
			{
				char c = text3[k];
				int num4 = GlyphWidth(c);
				if ((float)(num3 + num4) > num2)
				{
					break;
				}
				num3 += num4;
				text2 += c;
			}
			array[i] = text2;
		}
		return array;
	}

	public static int GlyphWidth(char c)
	{
		Load();
		if (c != ' ')
		{
			if (c >= data.glyphWidths.Length)
			{
				return 6;
			}
			return data.glyphWidths[(uint)c];
		}
		return 4;
	}
}
