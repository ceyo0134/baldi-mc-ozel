using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class MinecraftBlockLoot
{
	private sealed class Context
	{
		public string blockId;

		public MinecraftItemStack tool;

		public Dictionary<string, string> state;

		public int Enchantment(string id)
		{
			if (tool != null)
			{
				return tool.GetEnchantment(id);
			}
			return 0;
		}
	}

	private static readonly Dictionary<string, object> cache = new Dictionary<string, object>();

	private static object Load(string path)
	{
		if (cache.TryGetValue(path, out var value))
		{
			return value;
		}
		TextAsset textAsset = Resources.Load<TextAsset>(path);
		value = ((textAsset == null) ? null : MinecraftBlockJson.Read(textAsset.text));
		cache[path] = value;
		return value;
	}

	private static Dictionary<string, object> Map(object value)
	{
		return value as Dictionary<string, object>;
	}

	private static object Get(object value, string key)
	{
		Dictionary<string, object> dictionary = Map(value);
		if (dictionary == null || !dictionary.TryGetValue(key, out var value2))
		{
			return null;
		}
		return value2;
	}

	private static string Str(object value)
	{
		return (value as string) ?? "";
	}

	private static string Type(object value)
	{
		return Str(Get(value, "type")).Replace("minecraft:", "");
	}

	private static IEnumerable<object> List(object value)
	{
		if (!(value is List<object>))
		{
			return (value == null) ? new object[0] : new object[1] { value };
		}
		return (List<object>)value;
	}

	private static double Number(object value, double fallback = 0.0)
	{
		if (!(value is double))
		{
			return fallback;
		}
		return (double)value;
	}

	public static List<MinecraftItemStack> GetDrops(string blockId, MinecraftItemStack tool, Dictionary<string, string> state = null)
	{
		List<MinecraftItemStack> list = new List<MinecraftItemStack>();
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(blockId);
		if (minecraftBlockDefinition == null)
		{
			return list;
		}
		if (minecraftBlockDefinition.IsCustom)
		{
			list.Add(new MinecraftItemStack(minecraftBlockDefinition.itemId));
			return list;
		}
		string text = minecraftBlockDefinition.lootResource;
		if (string.IsNullOrEmpty(text) && MinecraftBanner.IsBanner(blockId))
		{
			text = MinecraftBlockCatalog.Get(blockId.Replace("_wall_banner", "_banner"))?.lootResource;
		}
		if (!MinecraftBlockCatalog.CanHarvest(tool?.id, blockId) || string.IsNullOrEmpty(text))
		{
			return list;
		}
		object obj = Load(text);
		if (obj == null)
		{
			return list;
		}
		Context context = new Context
		{
			blockId = minecraftBlockDefinition.id,
			tool = tool,
			state = MinecraftBlockCatalog.State(blockId, state)
		};
		foreach (object item in List(Get(obj, "pools")))
		{
			if (!Condition(Get(item, "condition") ?? Get(item, "conditions"), context))
			{
				continue;
			}
			int num = Count(Get(item, "rolls"), context, 1);
			for (int i = 0; i < num; i++)
			{
				List<object> list2 = (from e in List(Get(item, "entries"))
					where Condition(Get(e, "condition") ?? Get(e, "conditions"), context)
					select e).ToList();
				if (list2.Count == 0)
				{
					continue;
				}
				int val = list2.Sum((object e) => Math.Max(0, (int)Number(Get(e, "weight"), 1.0)));
				int num2 = UnityEngine.Random.Range(0, Math.Max(1, val));
				object entry = list2[0];
				foreach (object item2 in list2)
				{
					num2 -= Math.Max(0, (int)Number(Get(item2, "weight"), 1.0));
					if (num2 < 0)
					{
						entry = item2;
						break;
					}
				}
				List<MinecraftItemStack> list3 = new List<MinecraftItemStack>();
				Entry(entry, context, list3, check: false);
				Apply(Get(item, "modifier") ?? Get(item, "functions"), context, list3);
				list.AddRange(list3);
			}
		}
		Apply(Get(obj, "modifier") ?? Get(obj, "functions"), context, list);
		return list.Where((MinecraftItemStack s) => !s.IsEmpty).ToList();
	}

	private static bool Entry(object entry, Context context, List<MinecraftItemStack> result, bool check = true)
	{
		if (check && !Condition(Get(entry, "condition") ?? Get(entry, "conditions"), context))
		{
			return false;
		}
		string text = Type(entry);
		List<MinecraftItemStack> list = new List<MinecraftItemStack>();
		switch (text)
		{
		case "item":
		{
			string text2 = Str(Get(entry, "name"));
			if (MinecraftItemRegistry.Get(text2) == null)
			{
				return false;
			}
			list.Add(new MinecraftItemStack(text2));
			break;
		}
		case "alternatives":
		{
			using (IEnumerator<object> enumerator = List(Get(entry, "children")).GetEnumerator())
			{
				while (enumerator.MoveNext() && !Entry(enumerator.Current, context, list))
				{
				}
			}
			break;
		}
		case "group":
		case "sequence":
		{
			using (IEnumerator<object> enumerator = List(Get(entry, "children")).GetEnumerator())
			{
				while (enumerator.MoveNext() && (Entry(enumerator.Current, context, list) || !(text == "sequence")))
				{
				}
			}
			break;
		}
		case "empty":
			return true;
		default:
			return false;
		}
		Apply(Get(entry, "modifier") ?? Get(entry, "functions"), context, list);
		result.AddRange(list);
		return list.Count > 0;
	}

	private static bool Condition(object condition, Context context)
	{
		if (condition == null)
		{
			return true;
		}
		if (condition is List<object>)
		{
			return List(condition).All((object c) => Condition(c, context));
		}
		if (condition is string)
		{
			object obj = Load("MinecraftBlocks/Predicates/" + Str(condition).Replace("minecraft:", ""));
			if (obj != null)
			{
				return Condition(obj, context);
			}
			return false;
		}
		switch (Type(condition))
		{
		case "survives_explosion":
			return true;
		case "inverted":
			return !Condition(Get(condition, "term"), context);
		case "any_of":
			return List(Get(condition, "terms")).Any((object c) => Condition(c, context));
		case "all_of":
			return List(Get(condition, "terms")).All((object c) => Condition(c, context));
		case "match_tool":
			return ToolPredicate(Get(condition, "predicate"), context);
		case "match_block":
		case "block_state_property":
		{
			object obj2 = Get(condition, "blocks") ?? Get(condition, "block");
			if (obj2 != null && !List(obj2).Any((object v) => (!Str(v).StartsWith("#")) ? (Str(v) == context.blockId) : MinecraftBlockCatalog.HasTag(context.blockId, Str(v).Substring(1))))
			{
				return false;
			}
			Dictionary<string, object> dictionary = Map(Get(condition, "state") ?? Get(condition, "properties"));
			if (dictionary == null)
			{
				return true;
			}
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				if (!context.state.TryGetValue(item.Key, out var value) || !RangeMatch(value, item.Value))
				{
					return false;
				}
			}
			return true;
		}
		case "random_chance":
			return (double)UnityEngine.Random.value < Number(Get(condition, "chance"));
		case "table_bonus":
		{
			List<object> list = List(Get(condition, "chances")).ToList();
			if (list.Count > 0)
			{
				return (double)UnityEngine.Random.value < Number(list[Math.Min(list.Count - 1, context.Enchantment(Str(Get(condition, "enchantment"))))]);
			}
			return false;
		}
		case "entity_properties":
			if (Map(Get(condition, "predicate")) != null)
			{
				return Map(Get(condition, "predicate")).Count == 0;
			}
			return false;
		default:
			return false;
		}
	}

	private static bool RangeMatch(string value, object required)
	{
		if (required is string)
		{
			return value == (string)required;
		}
		if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		if (required is double)
		{
			return result == (double)required;
		}
		if (result >= Number(Get(required, "min"), double.NegativeInfinity))
		{
			return result <= Number(Get(required, "max"), double.PositiveInfinity);
		}
		return false;
	}

	private static bool ToolPredicate(object predicate, Context context)
	{
		if (context.tool == null || context.tool.IsEmpty)
		{
			return false;
		}
		object obj = Get(predicate, "items");
		if (obj != null && !List(obj).Any(delegate(object item)
		{
			string id2 = Str(item);
			return (!id2.StartsWith("#")) ? (id2 == context.tool.id) : (MinecraftCommandRegistry.ItemTags.FirstOrDefault((MinecraftCommandRegistry.Tag t) => t.id == id2.Substring(1))?.values.Contains(context.tool.id) ?? false);
		}))
		{
			return false;
		}
		Dictionary<string, object> dictionary = Map(Get(predicate, "predicates"));
		if (dictionary != null)
		{
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				if (item.Key != "minecraft:enchantments")
				{
					return false;
				}
				foreach (object enchantment in List(item.Value))
				{
					if (!List(Get(enchantment, "enchantments")).Any((object id) => RangeMatch(context.Enchantment(Str(id)).ToString(), Get(enchantment, "levels") ?? ((object)1.0))))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private static int Count(object number, Context context, int fallback = 0)
	{
		if (number == null)
		{
			return fallback;
		}
		if (number is double)
		{
			return Mathf.FloorToInt((float)(double)number);
		}
		switch (Type(number))
		{
		case "uniform":
			return UnityEngine.Random.Range(Count(Get(number, "min"), context), Count(Get(number, "max"), context) + 1);
		case "binomial":
		{
			int num = 0;
			int num2 = Count(Get(number, "n"), context);
			double num3 = Number(Get(number, "p"));
			for (int i = 0; i < num2; i++)
			{
				if ((double)UnityEngine.Random.value < num3)
				{
					num++;
				}
			}
			return num;
		}
		case "constant":
			return Count(Get(number, "value"), context);
		default:
			return fallback;
		}
	}

	private static void Apply(object functions, Context context, List<MinecraftItemStack> items)
	{
		foreach (object item in List(functions))
		{
			if (!Condition(Get(item, "condition") ?? Get(item, "conditions"), context))
			{
				continue;
			}
			string text = Type(item);
			foreach (MinecraftItemStack item2 in items)
			{
				switch (text)
				{
				case "set_count":
					item2.count = Count(Get(item, "count"), context) + ((Get(item, "add") is bool && (bool)Get(item, "add")) ? item2.count : 0);
					break;
				case "limit_count":
				{
					object obj = Get(item, "limit");
					if (obj is double)
					{
						item2.count = (int)(double)obj;
					}
					else
					{
						item2.count = Mathf.Clamp(item2.count, (int)Number(Get(obj, "min")), (int)Number(Get(obj, "max"), 2147483647.0));
					}
					break;
				}
				case "apply_bonus":
				{
					int num = context.Enchantment(Str(Get(item, "enchantment")));
					string text2 = Str(Get(item, "formula")).Replace("minecraft:", "");
					object value2 = Get(item, "parameters");
					if (text2 == "ore_drops" && num > 0)
					{
						item2.count *= Math.Max(0, UnityEngine.Random.Range(0, num + 2) - 1) + 1;
					}
					else if (text2 == "uniform_bonus_count")
					{
						item2.count += UnityEngine.Random.Range(0, num * (int)Number(Get(value2, "bonusMultiplier"), 1.0) + 1);
					}
					else
					{
						if (!(text2 == "binomial_with_bonus_count"))
						{
							break;
						}
						int num2 = num + (int)Number(Get(value2, "extra"));
						for (int i = 0; i < num2; i++)
						{
							if ((double)UnityEngine.Random.value < Number(Get(value2, "probability")))
							{
								item2.count++;
							}
						}
					}
					break;
				}
				case "copy_state":
				{
					List<string> list = new List<string>();
					foreach (object item3 in List(Get(item, "properties")))
					{
						if (context.state.TryGetValue(Str(item3), out var value3))
						{
							list.Add(Str(item3) + ":" + value3);
						}
					}
					if (list.Count > 0)
					{
						item2.components["minecraft:block_state"] = "{" + string.Join(",", list) + "}";
					}
					break;
				}
				case "copy_components":
					if (!MinecraftBanner.IsBanner(context.blockId) || !(Str(Get(item, "source")) == "block_entity"))
					{
						break;
					}
					foreach (object item4 in List(Get(item, "include")))
					{
						if (context.state.TryGetValue(Str(item4), out var value))
						{
							item2.components[Str(item4)] = value;
						}
					}
					break;
				}
			}
		}
	}
}
