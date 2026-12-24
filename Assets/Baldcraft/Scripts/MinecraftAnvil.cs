using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class MinecraftAnvil
{
	[Serializable]
	private sealed class Repair
	{
		public string id;

		public string[] items;
	}

	[Serializable]
	private sealed class Fee
	{
		public string id;

		public int cost;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Repair[] repairs;

		public Fee[] enchantments;
	}

	public sealed class Result
	{
		public MinecraftItemStack stack = new MinecraftItemStack();

		public int cost;

		public int repairItemCount;

		public bool onlyRenaming;
	}

	private static readonly Dictionary<string, HashSet<string>> repairs = new Dictionary<string, HashSet<string>>();

	private static readonly Dictionary<string, int> fees = new Dictionary<string, int>();

	private static bool loaded;

	private static void Load()
	{
		if (!loaded)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftUI/workstations/catalog");
			if (textAsset == null)
			{
				throw new InvalidOperationException("Source workstation catalog is missing");
			}
			Catalog catalog = JsonUtility.FromJson<Catalog>(textAsset.text);
			Repair[] array = catalog.repairs;
			foreach (Repair repair in array)
			{
				repairs[repair.id] = new HashSet<string>(repair.items);
			}
			Fee[] enchantments = catalog.enchantments;
			foreach (Fee fee in enchantments)
			{
				fees[fee.id] = fee.cost;
			}
			loaded = true;
		}
	}

	public static bool IsRepairMaterial(MinecraftItemStack item, MinecraftItemStack material)
	{
		Load();
		if (item != null && material != null && !material.IsEmpty && repairs.TryGetValue(item.id, out var value))
		{
			return value.Contains(material.id);
		}
		return false;
	}

	public static int RepairCost(MinecraftItemStack item)
	{
		if (item == null || !item.components.TryGetValue("minecraft:repair_cost", out var value) || !MinecraftCommandDispatcher.TrySnbtInt(value, out var value2))
		{
			return 0;
		}
		return Math.Max(0, value2);
	}

	public static int IncreasedRepairCost(int previous)
	{
		return (int)Math.Min(2147483647L, (long)previous * 2L + 1);
	}

	public static Dictionary<string, int> Enchantments(MinecraftItemStack item)
	{
		if (item.id != "minecraft:enchanted_book")
		{
			return new Dictionary<string, int>(item.enchantments);
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		if (item.components.TryGetValue("minecraft:stored_enchantments", out var value))
		{
			foreach (KeyValuePair<string, string> item2 in MinecraftCommandDispatcher.ComponentMap(value))
			{
				if (MinecraftCommandDispatcher.TrySnbtInt(item2.Value, out var value2) && value2 > 0)
				{
					dictionary[MinecraftItemRegistry.NormalizeId(item2.Key)] = value2;
				}
			}
		}
		return dictionary;
	}

	private static string EnchantmentComponent(Dictionary<string, int> values)
	{
		return "{" + string.Join(",", values.Select((KeyValuePair<string, int> p) => Quote(p.Key) + ":" + p.Value.ToString(CultureInfo.InvariantCulture))) + "}";
	}

	public static string Quote(string value)
	{
		return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n")
			.Replace("\r", "\\r") + "\"";
	}

	public static string ValidName(string value)
	{
		if (value == null)
		{
			return null;
		}
		string text = new string(value.Where((char c) => c >= ' ' && c != '\u007f' && c != '§').ToArray());
		if (text.Length > 50)
		{
			return null;
		}
		return text;
	}

	public static Result Evaluate(MinecraftItemStack input, MinecraftItemStack addition, string name, bool creative)
	{
		Load();
		Result result = new Result();
		if (input == null || input.IsEmpty)
		{
			return result;
		}
		addition = addition ?? new MinecraftItemStack();
		MinecraftItemStack minecraftItemStack = input.Clone();
		Dictionary<string, int> dictionary = Enchantments(minecraftItemStack);
		int num = 0;
		int num2 = 0;
		long num3 = (long)RepairCost(input) + (long)RepairCost(addition);
		bool flag = minecraftItemStack.MaxDamage > 0 && !minecraftItemStack.Unbreakable;
		if (!addition.IsEmpty)
		{
			bool flag2 = addition.id == "minecraft:enchanted_book" || addition.components.ContainsKey("minecraft:stored_enchantments");
			if (flag && IsRepairMaterial(input, addition))
			{
				int num4 = Math.Min(Math.Max(0, minecraftItemStack.damage), minecraftItemStack.MaxDamage / 4);
				if (num4 <= 0)
				{
					return result;
				}
				int num5 = 0;
				while (num4 > 0 && num5 < addition.count)
				{
					minecraftItemStack.damage -= num4;
					num++;
					num4 = Math.Min(minecraftItemStack.damage, minecraftItemStack.MaxDamage / 4);
					num5++;
				}
				result.repairItemCount = num5;
			}
			else
			{
				if (!flag2 && (minecraftItemStack.id != addition.id || !flag))
				{
					return result;
				}
				if (flag && !flag2)
				{
					int num6 = Math.Max(0, input.MaxDamage - input.damage) + Math.Max(0, addition.MaxDamage - addition.damage) + minecraftItemStack.MaxDamage * 12 / 100;
					int num7 = Math.Max(0, minecraftItemStack.MaxDamage - num6);
					if (num7 < minecraftItemStack.damage)
					{
						minecraftItemStack.damage = num7;
						num += 2;
					}
				}
				bool flag3 = false;
				bool flag4 = false;
				foreach (KeyValuePair<string, int> item in Enchantments(addition))
				{
					MinecraftCommandRegistry.Enchantment enchantment = MinecraftCommandRegistry.GetEnchantment(item.Key);
					if (enchantment == null)
					{
						continue;
					}
					int value;
					int num8 = (dictionary.TryGetValue(item.Key, out value) ? value : 0);
					int val = ((num8 == item.Value) ? (item.Value + 1) : Math.Max(num8, item.Value));
					bool flag5 = creative || input.id == "minecraft:enchanted_book" || enchantment.supported.Contains(input.id);
					foreach (string key in dictionary.Keys)
					{
						if (!(key == item.Key))
						{
							MinecraftCommandRegistry.Enchantment enchantment2 = MinecraftCommandRegistry.GetEnchantment(key);
							if ((enchantment.exclusive ?? Array.Empty<string>()).Contains(key) || (enchantment2 != null && (enchantment2.exclusive ?? Array.Empty<string>()).Contains(item.Key)))
							{
								flag5 = false;
								num++;
							}
						}
					}
					if (!flag5)
					{
						flag4 = true;
						continue;
					}
					flag3 = true;
					val = Math.Min(val, enchantment.maxLevel);
					dictionary[item.Key] = val;
					int value2;
					int num9 = ((!fees.TryGetValue(item.Key, out value2)) ? 1 : value2);
					if (flag2)
					{
						num9 = Math.Max(1, num9 / 2);
					}
					num += num9 * val;
					if (input.count > 1)
					{
						num = 40;
					}
				}
				if (flag4 && !flag3)
				{
					return new Result();
				}
			}
		}
		name = ValidName(name);
		if (!string.IsNullOrWhiteSpace(name))
		{
			if (name != input.DisplayName)
			{
				num2 = 1;
				num++;
				minecraftItemStack.components["minecraft:custom_name"] = Quote(name);
			}
		}
		else if (input.components.ContainsKey("minecraft:custom_name"))
		{
			num2 = 1;
			num++;
			minecraftItemStack.components.Remove("minecraft:custom_name");
		}
		result.cost = (int)((num > 0) ? Math.Max(0L, Math.Min(2147483647L, num3 + num)) : 0);
		if (num <= 0)
		{
			return result;
		}
		if (num2 == num && num2 > 0)
		{
			result.cost = Math.Min(39, result.cost);
			result.onlyRenaming = true;
		}
		if (result.cost >= 40 && !creative)
		{
			return result;
		}
		int previous = Math.Max(RepairCost(minecraftItemStack), RepairCost(addition));
		if (num2 != num || num2 == 0)
		{
			previous = IncreasedRepairCost(previous);
		}
		minecraftItemStack.components["minecraft:repair_cost"] = previous.ToString(CultureInfo.InvariantCulture);
		if (minecraftItemStack.components.ContainsKey("minecraft:damage"))
		{
			minecraftItemStack.components["minecraft:damage"] = minecraftItemStack.damage.ToString(CultureInfo.InvariantCulture);
		}
		if (minecraftItemStack.id == "minecraft:enchanted_book")
		{
			minecraftItemStack.components["minecraft:stored_enchantments"] = EnchantmentComponent(dictionary);
		}
		else
		{
			minecraftItemStack.enchantments = dictionary;
			if (minecraftItemStack.components.ContainsKey("minecraft:enchantments"))
			{
				minecraftItemStack.components["minecraft:enchantments"] = EnchantmentComponent(dictionary);
			}
		}
		result.stack = minecraftItemStack;
		return result;
	}
}
