using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class MinecraftCreativeCatalog
{
	[Serializable]
	public sealed class Component
	{
		public string key;

		public string value;
	}

	[Serializable]
	public sealed class Entry
	{
		public string id;

		public string label;

		public string visibility;

		public Component[] components;

		[NonSerialized]
		private MinecraftItemStack cached;

		[NonSerialized]
		private string key;

		public string Key => key ?? (key = StackKey(Stack));

		public MinecraftItemStack Stack
		{
			get
			{
				if (cached != null)
				{
					return cached;
				}
				cached = new MinecraftItemStack(id);
				Component[] array = components ?? new Component[0];
				foreach (Component component in array)
				{
					cached.components[component.key] = component.value;
				}
				return cached;
			}
		}
	}

	[Serializable]
	public sealed class Tab
	{
		public string id;

		public string title;

		public string icon;

		public int row;

		public int column;

		public bool alignedRight;

		public Entry[] items;

		[NonSerialized]
		private MinecraftItemStack iconStack;

		public MinecraftItemStack IconStack => iconStack ?? (iconStack = new MinecraftItemStack(icon));
	}

	[Serializable]
	private sealed class Rarity
	{
		public string id;

		public string value;
	}

	[Serializable]
	private sealed class File
	{
		public Tab[] tabs;

		public Rarity[] rarities;
	}

	private static File data;

	private static Tab[] regularTabs;

	private static readonly Dictionary<string, string> rarities = new Dictionary<string, string>();

	private static readonly Dictionary<string, string> potionNames = new Dictionary<string, string>();

	private static readonly Dictionary<string, List<MinecraftItemStack>> categories = new Dictionary<string, List<MinecraftItemStack>>();

	private static readonly Dictionary<MinecraftItemStack, string> searchTexts = new Dictionary<MinecraftItemStack, string>();

	private static int revision = -1;

	private static bool cachedOperators;

	private static bool categoryPermissionKnown;

	public static Tab[] Tabs
	{
		get
		{
			Load();
			if (!MinecraftSessionOptions.CanUsePlayerCommands)
			{
				return regularTabs;
			}
			return data.tabs;
		}
	}

	private static void Load()
	{
		if (data != null)
		{
			return;
		}
		data = JsonUtility.FromJson<File>(Resources.Load<TextAsset>("MinecraftUI/creative/catalog").text);
		regularTabs = data.tabs.Where((Tab tab) => tab.id != "op_blocks").ToArray();
		Rarity[] array = data.rarities;
		foreach (Rarity rarity in array)
		{
			rarities[rarity.id] = rarity.value;
		}
		Tab[] tabs = data.tabs;
		for (int i = 0; i < tabs.Length; i++)
		{
			Entry[] items = tabs[i].items;
			foreach (Entry entry in items)
			{
				searchTexts[entry.Stack] = SearchText(entry.Stack, entry.label);
				if (!string.IsNullOrEmpty(entry.label) && entry.Stack.components.TryGetValue("minecraft:potion_contents", out var value) && MinecraftItemUse.PotionContents(value).TryGetValue("potion", out var value2))
				{
					potionNames[entry.id + ":" + MinecraftCommandDispatcher.SnbtString(value2)] = entry.label;
				}
			}
		}
	}

	public static string VariantName(MinecraftItemStack stack)
	{
		if (stack.components == null || !stack.components.TryGetValue("minecraft:potion_contents", out var value))
		{
			return null;
		}
		Load();
		try
		{
			if (MinecraftItemUse.PotionContents(value).TryGetValue("potion", out var value2) && potionNames.TryGetValue(stack.id + ":" + MinecraftItemRegistry.NormalizeId(MinecraftCommandDispatcher.SnbtString(value2)), out var value3))
			{
				return value3;
			}
		}
		catch (MinecraftCommandException)
		{
		}
		return null;
	}

	public static Color RarityColor(MinecraftItemStack stack)
	{
		Load();
		string value;
		string text = (rarities.TryGetValue(stack.id, out value) ? value : "common");
		if (stack.components != null && stack.components.TryGetValue("minecraft:rarity", out var value2))
		{
			text = value2.Trim('"', '\'');
		}
		if (stack.enchantments != null && stack.enchantments.Count > 0)
		{
			object obj;
			switch (text)
			{
			default:
				obj = text;
				break;
			case "rare":
				obj = "epic";
				break;
			case "common":
			case "uncommon":
				obj = "rare";
				break;
			}
			text = (string)obj;
		}
		return text switch
		{
			"epic" => new Color(1f, 1f / 3f, 1f), 
			"rare" => new Color(1f / 3f, 1f, 1f), 
			"uncommon" => new Color(1f, 1f, 1f / 3f), 
			_ => Color.white, 
		};
	}

	public static string StackKey(MinecraftItemStack stack)
	{
		string text = stack.id + ":" + stack.damage;
		if (stack.components != null)
		{
			foreach (KeyValuePair<string, string> item in stack.components.OrderBy((KeyValuePair<string, string> x) => x.Key, StringComparer.Ordinal))
			{
				text = text + ";" + item.Key + "=" + item.Value;
			}
		}
		if (stack.enchantments != null)
		{
			foreach (KeyValuePair<string, int> item2 in stack.enchantments.OrderBy((KeyValuePair<string, int> x) => x.Key, StringComparer.Ordinal))
			{
				text = text + ";e:" + item2.Key + "=" + item2.Value;
			}
		}
		return text;
	}

	public static List<MinecraftItemStack> Items(string tabId, string search = "")
	{
		Load();
		bool canUsePlayerCommands = MinecraftSessionOptions.CanUsePlayerCommands;
		if (revision != MinecraftItemRegistry.Revision || !categoryPermissionKnown || canUsePlayerCommands != cachedOperators)
		{
			categories.Clear();
			revision = MinecraftItemRegistry.Revision;
			cachedOperators = canUsePlayerCommands;
			categoryPermissionKnown = true;
		}
		if (!categories.TryGetValue(tabId, out var value))
		{
			value = new List<MinecraftItemStack>();
			HashSet<string> hashSet = new HashSet<string>();
			Tab[] tabs = data.tabs;
			foreach (Tab tab in tabs)
			{
				if ((tab.id == "op_blocks" && !canUsePlayerCommands) || (tabId != "search" && tab.id != tabId))
				{
					continue;
				}
				Entry[] items = tab.items;
				foreach (Entry entry in items)
				{
					if (!(entry.visibility == ((tabId == "search") ? "parent" : "search")) && MinecraftItemRegistry.Get(entry.id) != null)
					{
						MinecraftItemStack stack = entry.Stack;
						if (hashSet.Add(entry.Key))
						{
							value.Add(stack);
						}
					}
				}
			}
			if (tabId == "search" || tabId == "functional_blocks")
			{
				foreach (MinecraftItemDefinition item in MinecraftItemRegistry.All.Where((MinecraftItemDefinition x) => x.id.StartsWith("school:", StringComparison.Ordinal)).OrderBy((MinecraftItemDefinition x) => x.id, StringComparer.Ordinal))
				{
					value.Add(new MinecraftItemStack(item.id));
				}
			}
			categories[tabId] = value;
		}
		if (string.IsNullOrEmpty(search))
		{
			return value;
		}
		string term = search.Trim().ToLowerInvariant();
		if (term.StartsWith("#"))
		{
			HashSet<string> matching = new HashSet<string>(MinecraftCommandRegistry.ItemTags.Where((MinecraftCommandRegistry.Tag t) => t.id.IndexOf(term.Substring(1), StringComparison.OrdinalIgnoreCase) >= 0).SelectMany((MinecraftCommandRegistry.Tag t) => t.values));
			return value.Where((MinecraftItemStack x) => matching.Contains(x.id)).ToList();
		}
		string[] tokens = term.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		return value.Where((MinecraftItemStack x) => tokens.All((string t) => CachedSearchText(x).IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
	}

	private static string SearchText(MinecraftItemStack item, string label = null)
	{
		return item.id + "\n" + (label ?? item.Definition?.displayName ?? item.id) + "\n" + string.Join("\n", item.components.Values);
	}

	private static string CachedSearchText(MinecraftItemStack item)
	{
		if (!searchTexts.TryGetValue(item, out var value))
		{
			value = SearchText(item);
			searchTexts[item] = value;
		}
		return value;
	}
}
