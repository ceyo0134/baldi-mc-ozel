using System;
using System.Collections.Generic;
using System.Linq;

public static class MinecraftPotDecorations
{
	public static readonly string[] Sides = new string[4] { "back", "left", "right", "front" };

	public static MinecraftItemStack[] Parse(string raw)
	{
		MinecraftItemStack[] array = MinecraftContainerContents.Empty(4);
		if (string.IsNullOrWhiteSpace(raw))
		{
			return array;
		}
		raw = raw.Trim();
		if (raw.StartsWith("[", StringComparison.Ordinal))
		{
			List<string> list = MinecraftCommandReader.SplitTopLevel(raw.Substring(1, raw.Length - 2), ',');
			if (list.Count > 4)
			{
				throw new MinecraftCommandException("A pot has four decorated sides");
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (!string.IsNullOrWhiteSpace(list[i]))
				{
					array[i] = ReadSide(list[i]);
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, string> item in MinecraftCommandDispatcher.ComponentMap(raw))
			{
				int num = Array.IndexOf(Sides, item.Key);
				if (num < 0)
				{
					throw new MinecraftCommandException("Unknown pot decoration side '" + item.Key + "'");
				}
				array[num] = ReadSide(item.Value);
			}
		}
		return array;
	}

	private static MinecraftItemStack ReadSide(string raw)
	{
		MinecraftItemStack minecraftItemStack = (raw.TrimStart().StartsWith("{", StringComparison.Ordinal) ? MinecraftContainerContents.DecodeItem(raw) : new MinecraftItemStack(MinecraftCommandDispatcher.SnbtString(raw)));
		if (minecraftItemStack.IsEmpty || MinecraftItemRegistry.Get(minecraftItemStack.id) == null)
		{
			throw new MinecraftCommandException("Unknown pot decoration item '" + minecraftItemStack.id + "'");
		}
		minecraftItemStack.count = 1;
		return minecraftItemStack;
	}

	public static string Encode(MinecraftItemStack[] sides)
	{
		return "{" + string.Join(",", from s in Sides.Select((string s, int i) => (!sides[i].IsEmpty) ? (s + ":" + EncodeSide(sides[i])) : null)
			where s != null
			select s) + "}";
	}

	private static string EncodeSide(MinecraftItemStack side)
	{
		MinecraftItemStack minecraftItemStack = side.Clone();
		minecraftItemStack.count = 1;
		return MinecraftContainerContents.EncodeItem(minecraftItemStack);
	}
}
