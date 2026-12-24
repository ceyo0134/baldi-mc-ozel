using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public static class MinecraftItemRegistry
{
	[Serializable]
	private sealed class EnchantmentName
	{
		public string id;

		public string displayName;

		public int maxLevel;
	}

	[Serializable]
	private sealed class Catalog
	{
		public MinecraftItemDefinition[] items;

		public EnchantmentName[] enchantments;

		public string[] levels;
	}

	private sealed class GuiRequest
	{
		public MinecraftItemStack stack;

		public int frame;

		public int warmUntil;

		public int pixels;

		public bool visibleQueued;

		public bool warmQueued;

		public bool geometry;
	}

	private static readonly Dictionary<string, MinecraftItemDefinition> items = new Dictionary<string, MinecraftItemDefinition>(StringComparer.Ordinal);

	private static readonly Dictionary<string, Texture> icons = new Dictionary<string, Texture>();

	private static readonly Dictionary<string, Texture> guiIcons = new Dictionary<string, Texture>();

	private static readonly Dictionary<string, GuiRequest> guiPending = new Dictionary<string, GuiRequest>();

	private static readonly Queue<string> guiQueue = new Queue<string>();

	private static readonly Queue<string> guiWarmQueue = new Queue<string>();

	private static readonly Dictionary<string, bool> unsupportedEggs = new Dictionary<string, bool>();

	private static bool loaded;

	private static readonly Dictionary<string, EnchantmentName> enchantmentNames = new Dictionary<string, EnchantmentName>();

	private static string[] levelNames;

	public static int PendingGuiIcons => guiPending.Count;

	public static int GuiIconsLoaded { get; private set; }

	public static double LastGuiIconPumpMilliseconds { get; private set; }

	public static int LastGuiIconPumpCount { get; private set; }

	public static int Revision { get; private set; }

	public static int SourceCount { get; private set; }

	public static IEnumerable<MinecraftItemDefinition> All
	{
		get
		{
			EnsureLoaded();
			return items.Values;
		}
	}

	public static int Count
	{
		get
		{
			EnsureLoaded();
			return items.Count;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetGuiSession()
	{
		guiIcons.Clear();
		guiPending.Clear();
		guiQueue.Clear();
		guiWarmQueue.Clear();
		GuiIconsLoaded = (LastGuiIconPumpCount = 0);
		LastGuiIconPumpMilliseconds = 0.0;
	}

	public static string NormalizeId(string id)
	{
		if (string.IsNullOrWhiteSpace(id))
		{
			return "minecraft:air";
		}
		if (!id.Contains(":"))
		{
			return "minecraft:" + id;
		}
		return id;
	}

	public static bool IsUnsupportedSpawnEgg(string id)
	{
		id = NormalizeId(id);
		if (!id.EndsWith("_spawn_egg", StringComparison.Ordinal) || !id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			return false;
		}
		if (!unsupportedEggs.TryGetValue(id, out var value))
		{
			value = MinecraftEntityWorld.GetDefinition(id.Substring(0, id.Length - "_spawn_egg".Length)) == null;
			unsupportedEggs[id] = value;
		}
		return value;
	}

	public static bool IsDisabledItem(string id)
	{
		id = NormalizeId(id);
		switch (id)
		{
		default:
			return id == "minecraft:daylight_detector";
		case "minecraft:respawn_anchor":
		case "minecraft:map":
		case "minecraft:filled_map":
			return true;
		}
	}

	public static MinecraftItemDefinition Get(string id)
	{
		if (!TryGet(id, out var definition))
		{
			return null;
		}
		return definition;
	}

	public static bool TryGet(string id, out MinecraftItemDefinition definition)
	{
		EnsureLoaded();
		return items.TryGetValue(NormalizeId(id), out definition);
	}

	public static void RegisterCustom(MinecraftItemDefinition definition, Texture icon = null)
	{
		if (definition == null || string.IsNullOrWhiteSpace(definition.id))
		{
			throw new ArgumentException("Custom item requires an id.");
		}
		if (IsDisabledItem(definition.id))
		{
			throw new ArgumentException("This item has been removed from the school.");
		}
		if (IsUnsupportedSpawnEgg(definition.id))
		{
			throw new ArgumentException("This spawn egg's entity is not implemented in the school.");
		}
		EnsureLoaded();
		definition.id = NormalizeId(definition.id);
		items[definition.id] = definition;
		if (icon != null)
		{
			icons[definition.id] = icon;
		}
		else
		{
			icons.Remove(definition.id);
		}
		guiIcons.Remove(definition.id);
		Revision++;
	}

	private static void EnsureLoaded()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/items26_3");
		if (textAsset == null)
		{
			UnityEngine.Debug.LogError("Minecraft 26.3 item catalog is missing.");
			return;
		}
		Catalog catalog = JsonUtility.FromJson<Catalog>(textAsset.text);
		SourceCount = catalog.items.Length;
		MinecraftItemDefinition[] array = catalog.items;
		foreach (MinecraftItemDefinition minecraftItemDefinition in array)
		{
			if (!IsDisabledItem(minecraftItemDefinition.id) && !IsUnsupportedSpawnEgg(minecraftItemDefinition.id))
			{
				items[minecraftItemDefinition.id] = minecraftItemDefinition;
			}
		}
		if (catalog.enchantments != null)
		{
			EnchantmentName[] enchantments = catalog.enchantments;
			foreach (EnchantmentName enchantmentName in enchantments)
			{
				enchantmentNames[enchantmentName.id] = enchantmentName;
			}
		}
		levelNames = catalog.levels;
	}

	public static Texture Icon(string id)
	{
		if (Application.isPlaying && Event.current != null)
		{
			return RequestGuiIcon(new MinecraftItemStack(id));
		}
		return LoadIcon(id);
	}

	private static Texture LoadIcon(string id)
	{
		MinecraftItemDefinition minecraftItemDefinition = Get(id);
		if (minecraftItemDefinition == null)
		{
			return null;
		}
		Texture texture = MinecraftItemTintTextures.Icon(new MinecraftItemStack(minecraftItemDefinition.id));
		if (texture != null)
		{
			return texture;
		}
		Texture texture2 = MinecraftBlockItemVisuals.Icon(new MinecraftItemStack(minecraftItemDefinition.id));
		if (texture2 != null)
		{
			return texture2;
		}
		if (minecraftItemDefinition.schoolItemId > 0)
		{
			MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
			GameControllerScript gameControllerScript = ((instance != null) ? instance.GameController : null);
			if (!(gameControllerScript != null) || minecraftItemDefinition.schoolItemId >= gameControllerScript.itemTextures.Length)
			{
				return null;
			}
			return gameControllerScript.itemTextures[minecraftItemDefinition.schoolItemId];
		}
		if (!icons.TryGetValue(minecraftItemDefinition.id, out var value))
		{
			value = (string.IsNullOrEmpty(minecraftItemDefinition.icon) ? null : Resources.Load<Texture2D>("MinecraftItems/" + minecraftItemDefinition.icon));
			if (value != null)
			{
				value.filterMode = FilterMode.Point;
			}
			icons[minecraftItemDefinition.id] = value;
		}
		return value;
	}

	public static Texture Icon(MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			return null;
		}
		if (Application.isPlaying && Event.current != null)
		{
			return RequestGuiIcon(stack);
		}
		return MinecraftItemTintTextures.Icon(stack) ?? MinecraftBlockItemVisuals.Icon(stack) ?? LoadIcon(stack.id);
	}

	public static Texture WorldSprite(MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			return null;
		}
		MinecraftItemDefinition definition = stack.Definition;
		if (definition == null)
		{
			return null;
		}
		if (definition.schoolItemId > 0)
		{
			GameControllerScript gameControllerScript = MinecraftIntegrationManager.Instance?.GameController;
			if (!(gameControllerScript != null) || definition.schoolItemId >= gameControllerScript.itemTextures.Length)
			{
				return null;
			}
			return gameControllerScript.itemTextures[definition.schoolItemId];
		}
		if (icons.TryGetValue(definition.id, out var value) && value != null && !(value is RenderTexture))
		{
			return value;
		}
		if (string.IsNullOrEmpty(definition.icon))
		{
			return null;
		}
		value = Resources.Load<Texture2D>("MinecraftItems/" + definition.icon);
		if (value != null)
		{
			value.filterMode = FilterMode.Point;
			icons[definition.id] = value;
		}
		return value;
	}

	public static Texture RequestGuiIcon(MinecraftItemStack stack)
	{
		return RequestIcon(stack, visible: true);
	}

	public static void PrewarmGuiIcon(MinecraftItemStack stack)
	{
		RequestIcon(stack, visible: false);
	}

	private static Texture RequestIcon(MinecraftItemStack stack, bool visible)
	{
		if (stack == null || stack.IsEmpty)
		{
			return null;
		}
		string text = MinecraftBlockItemVisuals.Key(stack);
		Texture value = null;
		int resolution = MinecraftGuiIconRenderer.Resolution;
		if (guiIcons.TryGetValue(text, out value))
		{
			if ((object)value == null)
			{
				return null;
			}
			if (value != null)
			{
				if (visible)
				{
					MinecraftGuiIconRenderer.Touch("block|" + text);
					MinecraftGuiIconRenderer.Touch("shield|" + MinecraftItemTintTextures.AppearanceKey(stack));
				}
				if (!(value is RenderTexture renderTexture) || (renderTexture.IsCreated() && renderTexture.width >= resolution))
				{
					return value;
				}
			}
			else
			{
				guiIcons.Remove(text);
			}
		}
		if (!guiPending.TryGetValue(text, out var value2))
		{
			Dictionary<string, GuiRequest> dictionary = guiPending;
			GuiRequest obj = new GuiRequest
			{
				stack = stack.Clone(),
				frame = -1000,
				pixels = resolution
			};
			value2 = obj;
			dictionary[text] = obj;
		}
		value2.pixels = Math.Max(value2.pixels, resolution);
		if (visible)
		{
			value2.frame = Time.frameCount;
			if (!value2.visibleQueued)
			{
				value2.visibleQueued = true;
				guiQueue.Enqueue(text);
			}
		}
		else
		{
			value2.warmUntil = Time.frameCount + 180;
			if (!value2.visibleQueued && !value2.warmQueued)
			{
				value2.warmQueued = true;
				guiWarmQueue.Enqueue(text);
			}
		}
		return value;
	}

	public static void ProcessGuiIcons(int maximum = 8, double budgetMilliseconds = 2.0)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		LastGuiIconPumpCount = 0;
		MinecraftBlockModels.PrepareCatalog();
		int num = Math.Min(guiQueue.Count, 128);
		int num2 = Math.Min(guiWarmQueue.Count, 32);
		while (LastGuiIconPumpCount < maximum && stopwatch.Elapsed.TotalMilliseconds < budgetMilliseconds && (num > 0 || num2 > 0))
		{
			bool flag = num > 0;
			if (flag)
			{
				num--;
			}
			else
			{
				num2--;
			}
			string text = (flag ? guiQueue : guiWarmQueue).Dequeue();
			if (!guiPending.TryGetValue(text, out var value))
			{
				continue;
			}
			if (flag)
			{
				value.visibleQueued = false;
			}
			else
			{
				value.warmQueued = false;
			}
			bool flag2 = Time.frameCount - value.frame <= 2;
			if (!flag2 && Time.frameCount > value.warmUntil)
			{
				guiPending.Remove(text);
			}
			else
			{
				if (!flag && value.visibleQueued)
				{
					continue;
				}
				if (!PrepareGuiIcon(value))
				{
					if (flag2)
					{
						if (!value.visibleQueued)
						{
							value.visibleQueued = true;
							guiQueue.Enqueue(text);
						}
					}
					else if (!value.warmQueued)
					{
						value.warmQueued = true;
						guiWarmQueue.Enqueue(text);
					}
				}
				else
				{
					guiPending.Remove(text);
					Texture value2 = (MinecraftItemTintTextures.HasIcon(value.stack) ? MinecraftItemTintTextures.Icon(value.stack, value.pixels) : ((!value.geometry) ? LoadedFlatIcon(value.stack.Definition) : MinecraftBlockItemVisuals.Icon(value.stack, value.pixels)));
					guiIcons[text] = value2;
					LastGuiIconPumpCount++;
					GuiIconsLoaded++;
				}
			}
		}
		LastGuiIconPumpMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
	}

	private static Texture LoadedFlatIcon(MinecraftItemDefinition definition)
	{
		if (definition == null)
		{
			return null;
		}
		if (definition.schoolItemId > 0)
		{
			GameControllerScript gameControllerScript = MinecraftIntegrationManager.Instance?.GameController;
			if (!(gameControllerScript != null) || definition.schoolItemId >= gameControllerScript.itemTextures.Length)
			{
				return null;
			}
			return gameControllerScript.itemTextures[definition.schoolItemId];
		}
		if (!icons.TryGetValue(definition.id, out var value))
		{
			return null;
		}
		return value;
	}

	private static bool PrepareGuiIcon(GuiRequest request)
	{
		MinecraftItemStack stack = request.stack;
		MinecraftItemDefinition definition = stack.Definition;
		if (definition == null)
		{
			return true;
		}
		if (MinecraftItemTintTextures.HasIcon(stack))
		{
			return MinecraftItemTintTextures.PrepareIcon(stack);
		}
		if (MinecraftBlockCatalog.Get(stack.id) != null)
		{
			if (!MinecraftBlockModels.PrepareItemIcon(stack.id, MinecraftBlockItemVisuals.State(stack)))
			{
				return false;
			}
			request.geometry = MinecraftBlockModels.ItemUsesGeometry(stack.id);
			if (request.geometry)
			{
				return true;
			}
		}
		if (definition.schoolItemId > 0 || string.IsNullOrEmpty(definition.icon) || icons.ContainsKey(definition.id))
		{
			return true;
		}
		string path = "MinecraftItems/" + definition.icon;
		if (!MinecraftGuiAssets.Prepare<Texture2D>(path))
		{
			return false;
		}
		icons[definition.id] = MinecraftGuiAssets.Load<Texture2D>(path);
		if (icons[definition.id] != null)
		{
			icons[definition.id].filterMode = FilterMode.Point;
		}
		return true;
	}

	public static string FromSchoolItem(int item)
	{
		string[] array = new string[12]
		{
			"minecraft:air", "school:energy_bar", "school:yellow_door_lock", "school:key", "school:bsoda", "school:quarter", "school:tape", "school:alarm_clock", "school:wd_no_squee", "school:safety_scissors",
			"school:big_boots", "school:teleporter"
		};
		if (item < 0 || item >= array.Length)
		{
			return "minecraft:air";
		}
		return array[item];
	}

	public static string EnchantmentLabel(string id, int level)
	{
		EnsureLoaded();
		if (!enchantmentNames.TryGetValue(NormalizeId(id), out var value))
		{
			return id + " " + level;
		}
		if (value.maxLevel == 1 && level == 1)
		{
			return value.displayName;
		}
		return value.displayName + " " + ((levelNames != null && level >= 0 && level < levelNames.Length) ? levelNames[level] : ("enchantment.level." + level));
	}
}
