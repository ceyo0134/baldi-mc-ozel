using System.Collections.Generic;
using System.Linq;

public static class MinecraftContainerContents
{
	public static MinecraftItemStack[] Empty(int size)
	{
		MinecraftItemStack[] array = new MinecraftItemStack[size];
		for (int i = 0; i < size; i++)
		{
			array[i] = new MinecraftItemStack();
		}
		return array;
	}

	public static MinecraftItemStack[] Parse(string raw, int size = 256, int depth = 0)
	{
		if (depth > 16)
		{
			throw new MinecraftCommandException("Container nesting is too deep");
		}
		MinecraftItemStack[] array = Empty(size);
		raw = raw.Trim();
		if (raw.Length < 2 || raw[0] != '[' || raw[raw.Length - 1] != ']')
		{
			throw new MinecraftCommandException("Container contents must be a slot list");
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(raw.Substring(1, raw.Length - 2), ','))
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(item.Trim());
				if (!dictionary.TryGetValue("slot", out var value) || !int.TryParse(value, out var result) || result < 0 || result > 255 || !dictionary.TryGetValue("item", out var value2))
				{
					throw new MinecraftCommandException("Invalid container slot entry");
				}
				MinecraftItemStack minecraftItemStack = DecodeItem(value2, depth);
				if (result < size)
				{
					array[result] = minecraftItemStack;
				}
			}
		}
		return array;
	}

	public static MinecraftItemStack DecodeItem(string raw, int depth = 0)
	{
		Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(raw);
		if (!dictionary.TryGetValue("id", out var value))
		{
			throw new MinecraftCommandException("Container item needs an id");
		}
		value = MinecraftItemRegistry.NormalizeId(MinecraftCommandDispatcher.SnbtString(value));
		if (!MinecraftItemRegistry.TryGet(value, out var _))
		{
			throw new MinecraftCommandException("Unknown container item '" + value + "'");
		}
		int result = 1;
		if (dictionary.TryGetValue("count", out var value2) && (!int.TryParse(value2, out result) || result < 1 || result > 99))
		{
			throw new MinecraftCommandException("Invalid container item count");
		}
		MinecraftItemStack minecraftItemStack = new MinecraftItemStack(value, result);
		if (dictionary.TryGetValue("components", out var value3))
		{
			foreach (KeyValuePair<string, string> item in MinecraftCommandDispatcher.ComponentMap(value3))
			{
				string text = MinecraftItemRegistry.NormalizeId(item.Key);
				minecraftItemStack.components[text] = item.Value;
				if (text == "minecraft:damage" && (!int.TryParse(item.Value, out minecraftItemStack.damage) || minecraftItemStack.damage < 0))
				{
					throw new MinecraftCommandException("Invalid item damage");
				}
				if (text == "minecraft:enchantments")
				{
					foreach (KeyValuePair<string, string> item2 in MinecraftCommandDispatcher.ComponentMap(item.Value))
					{
						if (!int.TryParse(item2.Value, out var result2))
						{
							throw new MinecraftCommandException("Invalid enchantment level");
						}
						minecraftItemStack.enchantments[MinecraftItemRegistry.NormalizeId(item2.Key)] = result2;
					}
				}
				if (text == "minecraft:container")
				{
					Parse(item.Value, 256, depth + 1);
				}
			}
		}
		return minecraftItemStack;
	}

	public static string Encode(IEnumerable<MinecraftItemStack> items)
	{
		int num = 0;
		List<string> list = new List<string>();
		foreach (MinecraftItemStack item in items)
		{
			if (item != null && !item.IsEmpty)
			{
				list.Add("{slot:" + num + ",item:" + EncodeItem(item) + "}");
			}
			num++;
		}
		return "[" + string.Join(",", list) + "]";
	}

	public static string EncodeItem(MinecraftItemStack item)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(item.components);
		if (item.damage > 0)
		{
			dictionary["minecraft:damage"] = item.damage.ToString();
		}
		else
		{
			dictionary.Remove("minecraft:damage");
		}
		if (item.enchantments.Count > 0)
		{
			dictionary["minecraft:enchantments"] = "{" + string.Join(",", item.enchantments.Select((KeyValuePair<string, int> p) => Quote(p.Key) + ":" + p.Value)) + "}";
		}
		return "{id:" + Quote(item.id) + ",count:" + item.count + ((dictionary.Count == 0) ? "" : (",components:{" + string.Join(",", dictionary.Select((KeyValuePair<string, string> p) => Quote(p.Key) + ":" + p.Value)) + "}")) + "}";
	}

	public static string Quote(string s)
	{
		return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
	}
}
