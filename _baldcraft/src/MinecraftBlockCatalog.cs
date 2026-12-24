using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public static class MinecraftBlockCatalog
{
	[Serializable]
	private class Tool
	{
		public string material;

		public float speed;

		public int durability;

		public string[] incorrectBlocks;
	}

	[Serializable]
	private class Tag
	{
		public string id;

		public string[] values;
	}

	[Serializable]
	private class File
	{
		public MinecraftBlockDefinition[] blocks;

		public Tool[] tools;

		public Tag[] tags;
	}

	private sealed class StateLayout
	{
		public string[] properties;

		public string[] selectors;

		public readonly Dictionary<string, string> defaults = new Dictionary<string, string>();
	}

	private static readonly Dictionary<string, MinecraftBlockDefinition> definitions = new Dictionary<string, MinecraftBlockDefinition>();

	private static readonly Dictionary<string, Tool> materials = new Dictionary<string, Tool>();

	private static readonly Dictionary<string, HashSet<string>> blockTags = new Dictionary<string, HashSet<string>>();

	private static readonly Dictionary<string, Material> customMaterials = new Dictionary<string, Material>();

	private static readonly Dictionary<string, string> materialIds = new Dictionary<string, string>();

	private static readonly HashSet<string> uniformSchoolTiles = new HashSet<string>();

	private static readonly Dictionary<string, MinecraftBlockDefinition> items = new Dictionary<string, MinecraftBlockDefinition>();

	private static readonly Dictionary<string, StateLayout> layouts = new Dictionary<string, StateLayout>();

	private static readonly Dictionary<string, List<MinecraftBlockModelReference>> modelStates = new Dictionary<string, List<MinecraftBlockModelReference>>();

	private static readonly Dictionary<string, List<Bounds>> collisionStates = new Dictionary<string, List<Bounds>>();

	private static bool loaded;

	public static int ModelStateBuildCount { get; private set; }

	public static int CollisionStateBuildCount { get; private set; }

	public static int ItemLookupCount { get; private set; }

	public static IEnumerable<MinecraftBlockDefinition> All
	{
		get
		{
			Load();
			return definitions.Values;
		}
	}

	public static IEnumerable<string> TagIds
	{
		get
		{
			Load();
			return blockTags.Keys;
		}
	}

	private static string Id(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			if (!id.Contains(":"))
			{
				return "minecraft:" + id;
			}
			return id;
		}
		return "minecraft:air";
	}

	private static void Load()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftBlocks/catalog");
		if (textAsset == null)
		{
			return;
		}
		File file = JsonUtility.FromJson<File>(textAsset.text);
		MinecraftBlockDefinition[] array = file.blocks ?? new MinecraftBlockDefinition[0];
		foreach (MinecraftBlockDefinition minecraftBlockDefinition in array)
		{
			if (!MinecraftItemRegistry.IsDisabledItem(minecraftBlockDefinition.id))
			{
				definitions[minecraftBlockDefinition.id] = minecraftBlockDefinition;
				if (!string.IsNullOrEmpty(minecraftBlockDefinition.itemId) && minecraftBlockDefinition.id != "minecraft:air" && !items.ContainsKey(minecraftBlockDefinition.itemId))
				{
					items[minecraftBlockDefinition.itemId] = minecraftBlockDefinition;
				}
			}
		}
		foreach (MinecraftBlockDefinition value3 in definitions.Values)
		{
			if (MinecraftMobHeads.Supports(value3.id) && value3.id.Contains("_wall_") && definitions.TryGetValue(value3.id.Replace("_wall_", "_"), out var value))
			{
				value3.itemId = value.itemId;
				value3.lootResource = value.lootResource;
				value3.displayName = value.displayName;
			}
		}
		if (definitions.TryGetValue("minecraft:creaking_heart", out var value2))
		{
			value2.defaultState = new MinecraftBlockProperty[3]
			{
				new MinecraftBlockProperty
				{
					key = "axis",
					value = "y"
				},
				new MinecraftBlockProperty
				{
					key = "creaking_heart_state",
					value = "uprooted"
				},
				new MinecraftBlockProperty
				{
					key = "natural",
					value = "false"
				}
			};
		}
		Tool[] array2 = file.tools ?? new Tool[0];
		foreach (Tool tool in array2)
		{
			materials[tool.material] = tool;
		}
		Tag[] array3 = file.tags ?? new Tag[0];
		foreach (Tag tag in array3)
		{
			blockTags[tag.id] = new HashSet<string>(tag.values ?? new string[0]);
		}
	}

	public static MinecraftBlockDefinition Get(string id)
	{
		Load();
		if (!definitions.TryGetValue(Id(id), out var value))
		{
			return null;
		}
		return value;
	}

	public static bool TryGet(string id, out MinecraftBlockDefinition definition)
	{
		definition = Get(id);
		return definition != null;
	}

	public static bool TryGetCustomMaterial(string id, out Material material)
	{
		return customMaterials.TryGetValue(Id(id), out material);
	}

	public static void RegisterCustom(MinecraftBlockDefinition definition, Material material)
	{
		Load();
		if (definition == null || string.IsNullOrEmpty(definition.id))
		{
			throw new ArgumentException("A block id is required");
		}
		if (definitions.TryGetValue(definition.id, out var value))
		{
			layouts.Remove(definition.id);
			ClearStateCache(modelStates, definition.id);
			ClearStateCache(collisionStates, definition.id);
			if (!string.IsNullOrEmpty(value.itemId) && items.TryGetValue(value.itemId, out var value2) && value2 == value)
			{
				items.Remove(value.itemId);
			}
		}
		definitions[definition.id] = definition;
		customMaterials[definition.id] = material;
		MinecraftBlockItemVisuals.Invalidate(definition.id);
		if (!string.IsNullOrEmpty(definition.itemId) && !items.ContainsKey(definition.itemId))
		{
			items[definition.itemId] = definition;
		}
	}

	public static string RegisterSchoolTile(string kind, Material material, float worldCellSize = 2.5f)
	{
		Load();
		kind = kind.Replace("school:", "").Replace("_tile", "");
		string text = ((material != null) ? material.name.Replace(" (Instance)", "") : "missing");
		if (kind == "floor" || (kind == "ceiling" && text == "BlackCeiling"))
		{
			goto IL_00a7;
		}
		switch (text)
		{
		case "WhiteBrickWall":
		case "WhiteBrickWallThin":
		case "Dark_WhiteBrickWall":
			goto IL_00a7;
		}
		int num = ((text == "White") ? 1 : 0);
		goto IL_00a8;
		IL_00a7:
		num = 1;
		goto IL_00a8;
		IL_00a8:
		bool flag = (byte)num != 0;
		bool flag2 = text == "WhiteBrickWallThin";
		if (flag2)
		{
			text = "WhiteBrickWall";
		}
		string text2 = kind + ":" + text + ":" + ((material != null && material.mainTexture != null) ? material.mainTexture.name : "none");
		if (material != null && material.HasProperty("_Color"))
		{
			text2 = text2 + ":" + ColorUtility.ToHtmlStringRGBA(material.color);
		}
		if (materialIds.TryGetValue(text2, out var value) && customMaterials.TryGetValue(value, out var value2) && value2 != null && value2.mainTexture != null)
		{
			return value;
		}
		uint num2 = 2166136261u;
		string text3 = text2;
		foreach (char c in text3)
		{
			num2 ^= c;
			num2 *= 16777619;
		}
		value = "school:" + kind + "_tile_" + num2.ToString("x8");
		string displayName = "School " + char.ToUpperInvariant(kind[0]) + kind.Substring(1);
		MinecraftBlockDefinition definition = new MinecraftBlockDefinition
		{
			id = value,
			itemId = value,
			displayName = displayName,
			hardness = 1.5f,
			blastResistance = 6f,
			friction = 0.6f,
			speedFactor = 1f,
			jumpFactor = 1f,
			blockClass = "SchoolTile",
			collisionKind = "full",
			collisionExact = true,
			propertiesKnown = true,
			defaultState = new MinecraftBlockProperty[0],
			parts = new MinecraftBlockPart[0],
			tags = new string[0]
		};
		if (flag2)
		{
			material = new Material(material)
			{
				name = "WhiteBrickWall"
			};
			material.mainTextureScale = new Vector2(2f, 2f);
		}
		RegisterCustom(definition, material);
		materialIds[text2] = value;
		if (flag)
		{
			uniformSchoolTiles.Add(value);
		}
		MinecraftItemRegistry.RegisterCustom(new MinecraftItemDefinition
		{
			id = value,
			displayName = displayName,
			maxStack = 64,
			modelId = "block/" + value.Substring(7)
		}, (material != null) ? material.mainTexture : null);
		return value;
	}

	public static bool IsUniformSchoolTile(string id)
	{
		if (id != null)
		{
			return uniformSchoolTiles.Contains(id);
		}
		return false;
	}

	public static void NormalizeSchoolTile(MinecraftItemStack stack)
	{
		if (stack != null)
		{
			Material value;
			if (IsUniformSchoolTile(stack.id))
			{
				stack.components?.Remove("school:tile_uv");
			}
			else if (stack.id != null && stack.id.StartsWith("school:ceiling_tile_", StringComparison.Ordinal) && customMaterials.TryGetValue(stack.id, out value))
			{
				MinecraftSchoolTileVariants.NormalizeCeiling(stack, value);
			}
		}
	}

	public static Dictionary<string, string> State(string id, Dictionary<string, string> overrides = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		MinecraftBlockDefinition minecraftBlockDefinition = Get(id);
		if (minecraftBlockDefinition != null)
		{
			MinecraftBlockProperty[] array = minecraftBlockDefinition.defaultState ?? new MinecraftBlockProperty[0];
			foreach (MinecraftBlockProperty minecraftBlockProperty in array)
			{
				dictionary[minecraftBlockProperty.key] = minecraftBlockProperty.value;
			}
		}
		if (overrides != null)
		{
			foreach (KeyValuePair<string, string> @override in overrides)
			{
				dictionary[@override.Key] = @override.Value;
			}
		}
		return dictionary;
	}

	private static void ClearStateCache<T>(Dictionary<string, T> cache, string id)
	{
		string[] array = cache.Keys.Where((string k) => k == id || k.StartsWith(id + ";", StringComparison.Ordinal)).ToArray();
		foreach (string key in array)
		{
			cache.Remove(key);
		}
	}

	private static StateLayout Layout(MinecraftBlockDefinition block)
	{
		if (layouts.TryGetValue(block.id, out var value))
		{
			return value;
		}
		value = new StateLayout();
		MinecraftBlockProperty[] array = block.defaultState ?? new MinecraftBlockProperty[0];
		foreach (MinecraftBlockProperty minecraftBlockProperty in array)
		{
			value.defaults[minecraftBlockProperty.key] = minecraftBlockProperty.value;
		}
		HashSet<string> hashSet = new HashSet<string>();
		MinecraftBlockPart[] array2 = block.parts ?? new MinecraftBlockPart[0];
		for (int i = 0; i < array2.Length; i++)
		{
			MinecraftBlockCondition[] array3 = array2[i].conditions ?? new MinecraftBlockCondition[0];
			for (int j = 0; j < array3.Length; j++)
			{
				array = array3[j].values ?? new MinecraftBlockProperty[0];
				foreach (MinecraftBlockProperty minecraftBlockProperty2 in array)
				{
					hashSet.Add(minecraftBlockProperty2.key);
				}
			}
		}
		value.properties = value.defaults.Keys.OrderBy((string x) => x, StringComparer.Ordinal).ToArray();
		value.selectors = hashSet.OrderBy((string x) => x, StringComparer.Ordinal).ToArray();
		layouts[block.id] = value;
		return value;
	}

	private static string StateKey(MinecraftBlockDefinition block, Dictionary<string, string> state, bool selectorOnly)
	{
		StateLayout stateLayout = Layout(block);
		string[] array = (selectorOnly ? stateLayout.selectors : stateLayout.properties);
		if (array.Length == 0 && (selectorOnly || state == null || state.Count == 0))
		{
			return block.id;
		}
		StringBuilder stringBuilder = new StringBuilder(block.id);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (state == null || !state.TryGetValue(text, out var value))
			{
				stateLayout.defaults.TryGetValue(text, out value);
			}
			stringBuilder.Append(';').Append(text).Append('=')
				.Append(value);
		}
		if (!selectorOnly && state != null)
		{
			List<string> list = null;
			foreach (string key in state.Keys)
			{
				if (!stateLayout.defaults.ContainsKey(key))
				{
					if (list == null)
					{
						list = new List<string>();
					}
					list.Add(key);
				}
			}
			if (list != null)
			{
				list.Sort(StringComparer.Ordinal);
				foreach (string item in list)
				{
					stringBuilder.Append(';').Append(item).Append('=')
						.Append(state[item]);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static List<MinecraftBlockModelReference> GetModelInstances(string id, Dictionary<string, string> state = null)
	{
		return new List<MinecraftBlockModelReference>(ModelInstances(id, state));
	}

	internal static IReadOnlyList<MinecraftBlockModelReference> ModelInstances(string id, Dictionary<string, string> state = null)
	{
		MinecraftBlockDefinition minecraftBlockDefinition = Get(id);
		if (minecraftBlockDefinition == null)
		{
			return Array.Empty<MinecraftBlockModelReference>();
		}
		string key = StateKey(minecraftBlockDefinition, state, selectorOnly: true);
		if (modelStates.TryGetValue(key, out var value))
		{
			return value;
		}
		List<MinecraftBlockModelReference> list = new List<MinecraftBlockModelReference>();
		Dictionary<string, string> values = State(id, state);
		MinecraftBlockPart[] array = minecraftBlockDefinition.parts ?? new MinecraftBlockPart[0];
		foreach (MinecraftBlockPart minecraftBlockPart in array)
		{
			if ((minecraftBlockPart.conditions ?? new MinecraftBlockCondition[0]).Any((MinecraftBlockCondition group) => (group.values ?? new MinecraftBlockProperty[0]).All((MinecraftBlockProperty property) => values.TryGetValue(property.key, out var value2) && property.value.Split('|').Contains(value2))) && minecraftBlockPart.models != null && minecraftBlockPart.models.Length != 0)
			{
				list.Add(minecraftBlockPart.models[0]);
				if (!minecraftBlockDefinition.multipart)
				{
					break;
				}
			}
		}
		modelStates[key] = list;
		ModelStateBuildCount++;
		return list;
	}

	public static bool HasTag(string blockId, string tag)
	{
		Load();
		if (blockTags.TryGetValue(Id(tag), out var value))
		{
			return value.Contains(Id(blockId));
		}
		return false;
	}

	private static Tool MaterialFor(string itemId)
	{
		Load();
		string text = Id(itemId).Replace("minecraft:", "");
		int num = text.IndexOf('_');
		if (num < 0)
		{
			return null;
		}
		string text2 = text.Substring(0, num);
		if (text2 == "wooden")
		{
			text2 = "wood";
		}
		if (text2 == "golden")
		{
			text2 = "gold";
		}
		if (!materials.TryGetValue(text2, out var value))
		{
			return null;
		}
		return value;
	}

	private static string ToolKind(string itemId)
	{
		string text = Id(itemId);
		string[] array = new string[5] { "pickaxe", "axe", "shovel", "hoe", "sword" };
		foreach (string text2 in array)
		{
			if (text.EndsWith("_" + text2, StringComparison.Ordinal))
			{
				return text2;
			}
		}
		return "";
	}

	public static float MiningSpeed(string itemId, string blockId)
	{
		string text = Id(itemId);
		string text2 = Id(blockId);
		string text3 = ToolKind(text);
		if (text == "minecraft:shears")
		{
			if (text2 == "minecraft:cobweb" || HasTag(text2, "shears_extreme_breaking_speed"))
			{
				return 15f;
			}
			if (HasTag(text2, "shears_major_breaking_speed"))
			{
				return 5f;
			}
			if (HasTag(text2, "shears_minor_breaking_speed"))
			{
				return 2f;
			}
			return 1f;
		}
		if (text3 == "sword")
		{
			if (!(text2 == "minecraft:cobweb"))
			{
				if (!HasTag(text2, "sword_instantly_mines"))
				{
					if (!HasTag(text2, "sword_efficient"))
					{
						return 1f;
					}
					return 1.5f;
				}
				return float.MaxValue;
			}
			return 15f;
		}
		Tool tool = MaterialFor(text);
		if (tool == null || text3.Length <= 0 || !HasTag(text2, "mineable/" + text3))
		{
			return 1f;
		}
		return tool.speed;
	}

	public static bool CanHarvest(string itemId, string blockId)
	{
		MinecraftBlockDefinition minecraftBlockDefinition = Get(blockId);
		if (minecraftBlockDefinition == null)
		{
			return false;
		}
		if (!minecraftBlockDefinition.requiresCorrectTool)
		{
			return true;
		}
		string text = Id(itemId);
		string text2 = ToolKind(text);
		if (Id(blockId) == "minecraft:cobweb" && (text2 == "sword" || text == "minecraft:shears"))
		{
			return true;
		}
		Tool tool = MaterialFor(text);
		if (tool != null && text2.Length > 0 && !(tool.incorrectBlocks ?? new string[0]).Contains(Id(blockId)))
		{
			return HasTag(blockId, "mineable/" + text2);
		}
		return false;
	}

	public static List<MinecraftItemStack> GetDrops(string blockId, MinecraftItemStack tool, Dictionary<string, string> state = null)
	{
		return MinecraftBlockLoot.GetDrops(blockId, tool, state);
	}

	public static int GetExperienceDrop(string blockId, MinecraftItemStack tool)
	{
		MinecraftBlockDefinition minecraftBlockDefinition = Get(blockId);
		if (minecraftBlockDefinition == null || (tool != null && tool.GetEnchantment("silk_touch") > 0) || !CanHarvest(tool?.id, blockId))
		{
			return 0;
		}
		return UnityEngine.Random.Range(minecraftBlockDefinition.experienceMin, minecraftBlockDefinition.experienceMax + 1);
	}

	public static MinecraftBlockDefinition ForItem(string itemId)
	{
		Load();
		ItemLookupCount++;
		if (!items.TryGetValue(Id(itemId), out var value))
		{
			return null;
		}
		return value;
	}

	private static Bounds Box(float x0, float y0, float z0, float x1, float y1, float z1)
	{
		return new Bounds(new Vector3((x0 + x1) / 32f, (y0 + y1) / 32f, (z0 + z1) / 32f), new Vector3(x1 - x0, y1 - y0, z1 - z0) / 16f);
	}

	public static List<Bounds> GetCollisionBoxes(string id, Dictionary<string, string> state = null)
	{
		if (Id(id) == "minecraft:powder_snow")
		{
			return new List<Bounds>();
		}
		if (Id(id) == "minecraft:pitcher_crop")
		{
			if (state != null && state.TryGetValue("half", out var value) && value == "upper")
			{
				return new List<Bounds>();
			}
			string value2;
			int result;
			int num = ((state != null && state.TryGetValue("age", out value2) && int.TryParse(value2, out result)) ? result : 0);
			return new List<Bounds> { (num == 0) ? Box(5f, -1f, 5f, 11f, 3f, 11f) : Box(3f, -1f, 3f, 13f, 5f, 13f) };
		}
		if (MinecraftMobHeads.Supports(id))
		{
			return MinecraftMobHeads.Collision(id, state);
		}
		if (MinecraftSigns.IsWallHanging(Id(id)))
		{
			return MinecraftSigns.CollisionBoxes(Id(id), state);
		}
		MinecraftBlockDefinition minecraftBlockDefinition = Get(id);
		if (minecraftBlockDefinition == null || minecraftBlockDefinition.noCollision || minecraftBlockDefinition.collisionKind == "none")
		{
			return new List<Bounds>();
		}
		string key = ((minecraftBlockDefinition.collisionKind == "full") ? minecraftBlockDefinition.id : StateKey(minecraftBlockDefinition, state, selectorOnly: false));
		if (!collisionStates.TryGetValue(key, out var value3))
		{
			value3 = BuildCollisionBoxes(id, state);
			collisionStates[key] = value3;
			CollisionStateBuildCount++;
		}
		return new List<Bounds>(value3);
	}

	private static List<Bounds> BuildCollisionBoxes(string id, Dictionary<string, string> state)
	{
		List<Bounds> list = new List<Bounds>();
		MinecraftBlockDefinition minecraftBlockDefinition = Get(id);
		if (minecraftBlockDefinition == null || minecraftBlockDefinition.noCollision)
		{
			return list;
		}
		Dictionary<string, string> dictionary = State(id, state);
		if (minecraftBlockDefinition.collisionKind == "none")
		{
			return list;
		}
		if (minecraftBlockDefinition.blockClass == "BellBlock")
		{
			return MinecraftDecorations.BellCollision(dictionary);
		}
		MinecraftContainers.Kind kind = MinecraftContainers.GetKind(minecraftBlockDefinition.id);
		string value;
		switch (kind)
		{
		case MinecraftContainers.Kind.Pot:
			list.Add(Box(1f, 0f, 1f, 15f, 16f, 15f));
			return list;
		case MinecraftContainers.Kind.Shulker:
			list.Add(Box(0f, 0f, 0f, 16f, 16f, 16f));
			return list;
		case MinecraftContainers.Kind.Chest:
		case MinecraftContainers.Kind.EnderChest:
		{
			float x = 1f;
			float z = 1f;
			float x2 = 15f;
			float z2 = 15f;
			if (kind == MinecraftContainers.Kind.Chest && dictionary.TryGetValue("type", out value) && (value == "left" || value == "right"))
			{
				dictionary.TryGetValue("facing", out var value3);
				Vector3Int vector3Int = MinecraftContainers.Direction(value3);
				Vector3Int vector3Int2 = new Vector3Int(-vector3Int.z, 0, vector3Int.x) * ((value == "left") ? 1 : (-1));
				if (vector3Int2.x < 0)
				{
					x = 0f;
				}
				else if (vector3Int2.x > 0)
				{
					x2 = 16f;
				}
				if (vector3Int2.z < 0)
				{
					z = 0f;
				}
				else if (vector3Int2.z > 0)
				{
					z2 = 16f;
				}
			}
			list.Add(Box(x, 0f, z, x2, 14f, z2));
			return list;
		}
		default:
			if (minecraftBlockDefinition.blockClass == "FenceGateBlock")
			{
				if (dictionary.TryGetValue("open", out value) && value == "true")
				{
					return list;
				}
				dictionary.TryGetValue("facing", out var value2);
				list.Add((value2 == "east" || value2 == "west") ? Box(6f, 0f, 0f, 10f, 24f, 16f) : Box(0f, 0f, 6f, 16f, 24f, 10f));
				return list;
			}
			if (minecraftBlockDefinition.collisionKind == "full")
			{
				list.Add(Box(0f, 0f, 0f, 16f, 16f, 16f));
				return list;
			}
			if (minecraftBlockDefinition.collisionKind == "slab")
			{
				dictionary.TryGetValue("type", out value);
				list.Add((value == "top") ? Box(0f, 8f, 0f, 16f, 16f, 16f) : ((value == "double") ? Box(0f, 0f, 0f, 16f, 16f, 16f) : Box(0f, 0f, 0f, 16f, 8f, 16f)));
				return list;
			}
			if (minecraftBlockDefinition.collisionKind == "carpet")
			{
				list.Add(Box(0f, 0f, 0f, 16f, 1f, 16f));
				return list;
			}
			if (minecraftBlockDefinition.blockClass == "SnowLayerBlock")
			{
				int result = 1;
				if (dictionary.TryGetValue("layers", out value))
				{
					int.TryParse(value, out result);
				}
				if (result > 1)
				{
					list.Add(Box(0f, 0f, 0f, 16f, (result - 1) * 2, 16f));
				}
				return list;
			}
			if (minecraftBlockDefinition.blockClass == "FarmBlock" || minecraftBlockDefinition.blockClass == "FarmlandBlock" || minecraftBlockDefinition.blockClass == "DirtPathBlock")
			{
				list.Add(Box(0f, 0f, 0f, 16f, 15f, 16f));
				return list;
			}
			if (minecraftBlockDefinition.blockClass == "SoulSandBlock" || minecraftBlockDefinition.blockClass == "MudBlock")
			{
				list.Add(Box(0f, 0f, 0f, 16f, 14f, 16f));
				return list;
			}
			if (minecraftBlockDefinition.blockClass == "CactusBlock")
			{
				list.Add(Box(1f, 0f, 1f, 15f, 15f, 15f));
				return list;
			}
			if (minecraftBlockDefinition.blockClass == "HoneyBlock")
			{
				list.Add(Box(1f, 0f, 1f, 15f, 15f, 15f));
				return list;
			}
			if (minecraftBlockDefinition.blockClass == "FenceBlock" || minecraftBlockDefinition.blockClass == "WallBlock" || minecraftBlockDefinition.blockClass == "IronBarsBlock")
			{
				bool flag = minecraftBlockDefinition.blockClass == "WallBlock";
				bool num = minecraftBlockDefinition.blockClass == "IronBarsBlock";
				float num2 = (num ? 7 : (flag ? 4 : 6));
				float num3 = 16f - num2;
				float y = (num ? 16 : 24);
				if (!flag || !dictionary.TryGetValue("up", out value) || value != "false")
				{
					list.Add(Box(num2, 0f, num2, num3, y, num3));
				}
				string[] array = new string[4] { "north", "south", "west", "east" };
				foreach (string text in array)
				{
					if (dictionary.TryGetValue(text, out value) && value != "false" && value != "none")
					{
						list.Add(text switch
						{
							"west" => Box(0f, 0f, num2, 8f, y, num3), 
							"south" => Box(num2, 0f, 8f, num3, y, 16f), 
							"north" => Box(num2, 0f, 0f, num3, y, 8f), 
							_ => Box(8f, 0f, num2, 16f, y, num3), 
						});
					}
				}
				return list;
			}
			{
				foreach (MinecraftBlockModelReference item in ModelInstances(id, state))
				{
					foreach (Bounds item2 in VisualBoxes(item))
					{
						if (item2.size.x > 0f && item2.size.y > 0f && item2.size.z > 0f)
						{
							list.Add(item2);
						}
					}
				}
				return list;
			}
		}
	}

	private static IEnumerable<Bounds> VisualBoxes(MinecraftBlockModelReference reference)
	{
		MinecraftBlockModels.Model model = MinecraftBlockModels.GetModel(reference.model);
		if (model == null || model.elements == null)
		{
			yield break;
		}
		Quaternion variant = Quaternion.Euler(-reference.x, -reference.y, 0f);
		MinecraftBlockModels.Element[] elements = model.elements;
		foreach (MinecraftBlockModels.Element element in elements)
		{
			Vector3 vector = new Vector3(element.from_[0], element.from_[1], element.from_[2]) / 16f;
			Vector3 vector2 = new Vector3(element.to[0], element.to[1], element.to[2]) / 16f;
			Vector3 axis = ((element.rotationAxis == "x") ? Vector3.right : ((element.rotationAxis == "y") ? Vector3.up : Vector3.forward));
			Quaternion quaternion = Quaternion.AngleAxis(element.rotationAngle, axis);
			Vector3 vector3 = new Vector3(element.rotationOrigin[0], element.rotationOrigin[1], element.rotationOrigin[2]) / 16f;
			Bounds bounds = default(Bounds);
			bool flag = true;
			for (int j = 0; j < 8; j++)
			{
				Vector3 vector4 = new Vector3(((j & 1) == 0) ? vector.x : vector2.x, ((j & 2) == 0) ? vector.y : vector2.y, ((j & 4) == 0) ? vector.z : vector2.z);
				vector4 = variant * (quaternion * (vector4 - vector3) + vector3 - Vector3.one * 0.5f) + Vector3.one * 0.5f;
				if (flag)
				{
					bounds = new Bounds(vector4, Vector3.zero);
					flag = false;
				}
				else
				{
					bounds.Encapsulate(vector4);
				}
			}
			yield return bounds;
		}
	}
}
