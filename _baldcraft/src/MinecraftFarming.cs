using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftFarming : MonoBehaviour
{
	private static readonly Dictionary<string, string> seeds = new Dictionary<string, string>
	{
		{ "minecraft:wheat_seeds", "minecraft:wheat" },
		{ "minecraft:beetroot_seeds", "minecraft:beetroots" },
		{ "minecraft:carrot", "minecraft:carrots" },
		{ "minecraft:potato", "minecraft:potatoes" },
		{ "minecraft:melon_seeds", "minecraft:melon_stem" },
		{ "minecraft:pumpkin_seeds", "minecraft:pumpkin_stem" },
		{ "minecraft:torchflower_seeds", "minecraft:torchflower_crop" },
		{ "minecraft:pitcher_pod", "minecraft:pitcher_crop" }
	};

	private static readonly Vector3Int[] horizontal = new Vector3Int[4]
	{
		Vector3Int.back,
		Vector3Int.forward,
		Vector3Int.left,
		Vector3Int.right
	};

	private readonly HashSet<Vector3Int> tracked = new HashSet<Vector3Int>();

	private readonly HashSet<Vector3Int> dirty = new HashSet<Vector3Int>();

	private readonly Dictionary<Vector3Int, int> sections = new Dictionary<Vector3Int, int>();

	private readonly List<Vector3Int> work = new List<Vector3Int>();

	private readonly List<Vector3Int> sectionWork = new List<Vector3Int>();

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private MinecraftFluids fluids;

	private bool subscribed;

	private void Awake()
	{
		Resolve();
	}

	private void Resolve()
	{
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (world == null)
		{
			world = GetComponent<MinecraftBlockWorld>();
		}
		if (motor == null)
		{
			motor = GetComponent<MinecraftPlayerController>();
		}
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (fluids == null)
		{
			fluids = GetComponent<MinecraftFluids>();
		}
		if (subscribed || !(world != null))
		{
			return;
		}
		subscribed = true;
		world.Changed += Changed;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			Track(placedBlock.cell);
		}
	}

	private void OnDestroy()
	{
		if (subscribed && world != null)
		{
			world.Changed -= Changed;
		}
	}

	private static bool Crop(string id)
	{
		switch (id)
		{
		default:
			return Stem(id);
		case "minecraft:wheat":
		case "minecraft:carrots":
		case "minecraft:potatoes":
		case "minecraft:beetroots":
		case "minecraft:torchflower_crop":
		case "minecraft:pitcher_crop":
			return true;
		}
	}

	private static bool Stem(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:attached_pumpkin_stem";
		case "minecraft:melon_stem":
		case "minecraft:pumpkin_stem":
		case "minecraft:attached_melon_stem":
			return true;
		}
	}

	private static int Value(MinecraftPlacedBlock block, string key)
	{
		if (!block.state.TryGetValue(key, out var value) || !int.TryParse(value, out var result))
		{
			return 0;
		}
		return result;
	}

	private static bool Upper(Dictionary<string, string> state)
	{
		if (state != null && state.TryGetValue("half", out var value))
		{
			return value == "upper";
		}
		return false;
	}

	private static Vector3Int Section(Vector3Int p)
	{
		return new Vector3Int(Mathf.FloorToInt((float)p.x / 16f), Mathf.FloorToInt((float)p.y / 16f), Mathf.FloorToInt((float)p.z / 16f));
	}

	private void Track(Vector3Int cell)
	{
		string text = world.BlockAt(cell)?.blockId;
		bool flag = text == "minecraft:farmland" || Crop(text);
		bool flag2 = tracked.Contains(cell);
		if (flag == flag2)
		{
			return;
		}
		Vector3Int key = Section(cell);
		sections.TryGetValue(key, out var value);
		if (flag)
		{
			tracked.Add(cell);
			sections[key] = value + 1;
			return;
		}
		tracked.Remove(cell);
		if (value <= 1)
		{
			sections.Remove(key);
		}
		else
		{
			sections[key] = value - 1;
		}
	}

	private void Changed(Vector3Int cell)
	{
		Track(cell);
		dirty.Add(cell);
		dirty.Add(cell + Vector3Int.up);
		dirty.Add(cell + Vector3Int.down);
		Vector3Int[] array = horizontal;
		foreach (Vector3Int vector3Int in array)
		{
			dirty.Add(cell + vector3Int);
		}
	}

	public bool TryUse(int slot)
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.ActionInputBlocked || manager.isSpectator)
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2 == null || slot2.IsEmpty)
		{
			return false;
		}
		bool flag = slot2.id.EndsWith("_hoe", StringComparison.Ordinal);
		string value;
		bool flag2 = seeds.TryGetValue(slot2.id, out value);
		if (!flag && !flag2 && slot2.id != "minecraft:bone_meal")
		{
			return false;
		}
		MinecraftBlockWorld.Target target = world.FindTarget();
		if (target?.placed == null)
		{
			return false;
		}
		if (flag)
		{
			if (manager.isAdventure)
			{
				return true;
			}
			string blockId = target.placed.blockId;
			string text = null;
			if (blockId == "minecraft:rooted_dirt")
			{
				text = "minecraft:dirt";
			}
			else if (target.normal.y >= -0.5f && Air(world, target.placed.cell + Vector3Int.up))
			{
				if (MinecraftBlockCatalog.HasTag(blockId, "turns_into_farmland"))
				{
					text = "minecraft:farmland";
				}
				else if (blockId == "minecraft:coarse_dirt")
				{
					text = "minecraft:dirt";
				}
			}
			if (text == null)
			{
				return false;
			}
			Vector3Int cell = target.placed.cell;
			if (!Replace(target.placed, text))
			{
				return true;
			}
			if (blockId == "minecraft:rooted_dirt" && MinecraftCommandRules.GetBool("block_drops"))
			{
				MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack("hanging_roots"), target.point + target.normal * 0.1f * 2.5f);
			}
			if (!manager.isCreative)
			{
				inventory.DamageSlot(slot, 1);
			}
			motor.TriggerSwing();
			MinecraftAudio.PlayAt("item.hoe.till", target.point);
			MinecraftSculk.Emit(10, MinecraftBlockWorld.CellOrigin(cell), player: true);
			return true;
		}
		if (slot2.id == "minecraft:bone_meal" && Crop(target.placed.blockId))
		{
			if (manager.isAdventure || !Bonemeal(target.placed))
			{
				return false;
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			motor.TriggerSwing();
			MinecraftAudio.PlayAt("item.bone_meal.use", target.point);
			for (int i = 0; i < 15; i++)
			{
				MinecraftVisualEffects.SourceParticle("happy_villager", target.placed.transform.position + new Vector3(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value) * 2.5f, Vector3.zero);
			}
			return true;
		}
		if (!flag2 || manager.isAdventure)
		{
			return false;
		}
		if (target.normal.y < 0.5f || !MinecraftBlockCatalog.HasTag(target.placed.blockId, "supports_crops"))
		{
			return false;
		}
		Vector3Int cell2 = target.placed.cell + Vector3Int.up;
		if (!Air(world, cell2))
		{
			return false;
		}
		if (world.Place(cell2, value))
		{
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			motor.TriggerSwing();
			MinecraftAudio.PlayAt("item.crop.plant", MinecraftBlockWorld.CellOrigin(cell2));
			MinecraftSculk.Emit(13, MinecraftBlockWorld.CellOrigin(cell2), player: true);
			return true;
		}
		return false;
	}

	private static bool Air(MinecraftBlockWorld world, Vector3Int cell)
	{
		if (!(world.BlockAt(cell) != null))
		{
			MinecraftFluids component = world.GetComponent<MinecraftFluids>();
			if ((object)component == null || component.At(cell).Empty)
			{
				return NativeClear(world, cell);
			}
		}
		return false;
	}

	private static bool NativeClear(MinecraftBlockWorld world, Vector3Int cell)
	{
		float num = 2.5f;
		MinecraftPlayerController component = world.GetComponent<MinecraftPlayerController>();
		Collider[] array = Physics.OverlapBox((cell + Vector3.one * 0.5f) * num, Vector3.one * 0.499f * num, Quaternion.identity, -1, QueryTriggerInteraction.Ignore);
		foreach (Collider collider in array)
		{
			if (!component.IsSelf(collider) && collider.GetComponentInParent<MinecraftNpcHealth>() == null && collider.GetComponentInParent<MinecraftPlacedBlock>() == null)
			{
				return false;
			}
		}
		return true;
	}

	public static bool CanSurvive(MinecraftBlockWorld world, Vector3Int cell, string id, Dictionary<string, string> state)
	{
		if (!Crop(id))
		{
			return true;
		}
		if (id == "minecraft:pitcher_crop" && Upper(state))
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + Vector3Int.down);
			if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == id && !Upper(minecraftPlacedBlock.state))
			{
				return Value(minecraftPlacedBlock, "age") >= 3;
			}
			return false;
		}
		if (!Stem(id))
		{
			MinecraftFarming component = world.GetComponent<MinecraftFarming>();
			if ((object)component != null && component.Brightness(cell) < 8)
			{
				return false;
			}
		}
		MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(cell + Vector3Int.down);
		if (minecraftPlacedBlock2 != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock2.blockId, "supports_crops"))
		{
			return NativeClear(world, cell);
		}
		return false;
	}

	private bool Replace(MinecraftPlacedBlock block, string id, Dictionary<string, string> state = null)
	{
		if (block == null)
		{
			return false;
		}
		Vector3Int cell = block.cell;
		world.RemoveForPriming(block, dropContents: false);
		return world.PlaceFromFalling(cell, id, state);
	}

	public void Tick()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		work.Clear();
		work.AddRange(dirty);
		dirty.Clear();
		foreach (Vector3Int item in work)
		{
			CheckSupport(item);
		}
		int @int = MinecraftCommandRules.GetInt("random_tick_speed");
		if (@int <= 0 || sections.Count == 0)
		{
			return;
		}
		sectionWork.Clear();
		sectionWork.AddRange(sections.Keys);
		foreach (Vector3Int item2 in sectionWork)
		{
			for (int i = 0; i < @int; i++)
			{
				Vector3Int cell = item2 * 16 + new Vector3Int(UnityEngine.Random.Range(0, 16), UnityEngine.Random.Range(0, 16), UnityEngine.Random.Range(0, 16));
				MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
				if (!(minecraftPlacedBlock == null))
				{
					if (minecraftPlacedBlock.blockId == "minecraft:farmland")
					{
						Hydrate(minecraftPlacedBlock);
					}
					else if (Crop(minecraftPlacedBlock.blockId))
					{
						Grow(minecraftPlacedBlock, meal: false);
					}
				}
			}
		}
	}

	private void CheckSupport(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null)
		{
			return;
		}
		if (minecraftPlacedBlock.blockId == "minecraft:farmland")
		{
			MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(cell + Vector3Int.up);
			if (minecraftPlacedBlock2 != null && MinecraftFluids.IsSourceSolid(minecraftPlacedBlock2.blockId, minecraftPlacedBlock2.state) && !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock2.blockId, "maintains_farmland"))
			{
				Replace(minecraftPlacedBlock, "minecraft:dirt");
			}
		}
		else
		{
			if (!Crop(minecraftPlacedBlock.blockId))
			{
				return;
			}
			if (!CanSurvive(world, cell, minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
			{
				DropCrop(minecraftPlacedBlock);
				return;
			}
			if (minecraftPlacedBlock.blockId == "minecraft:pitcher_crop" && !Upper(minecraftPlacedBlock.state) && Value(minecraftPlacedBlock, "age") >= 3)
			{
				MinecraftPlacedBlock minecraftPlacedBlock3 = world.BlockAt(cell + Vector3Int.up);
				if (minecraftPlacedBlock3 == null || minecraftPlacedBlock3.blockId != minecraftPlacedBlock.blockId || !Upper(minecraftPlacedBlock3.state))
				{
					DropCrop(minecraftPlacedBlock);
				}
			}
			if (minecraftPlacedBlock.blockId.StartsWith("minecraft:attached_", StringComparison.Ordinal))
			{
				string text = (minecraftPlacedBlock.blockId.Contains("melon") ? "minecraft:melon" : "minecraft:pumpkin");
				Vector3Int vector3Int = MinecraftContainers.Direction(MinecraftContainers.State(minecraftPlacedBlock, "facing", "north"));
				if (world.BlockAt(cell + vector3Int)?.blockId != text)
				{
					Replace(minecraftPlacedBlock, text + "_stem", new Dictionary<string, string> { { "age", "7" } });
				}
			}
		}
	}

	private void DropCrop(MinecraftPlacedBlock block)
	{
		List<MinecraftItemStack> drops = MinecraftBlockCatalog.GetDrops(block.blockId, new MinecraftItemStack(), block.state);
		Vector3 worldPosition = block.transform.position + Vector3.one * 0.5f * 2.5f;
		world.RemoveForPriming(block, dropContents: false);
		if (!MinecraftCommandRules.GetBool("block_drops"))
		{
			return;
		}
		foreach (MinecraftItemStack item in drops)
		{
			MinecraftDroppedItem.SpawnAt(inventory, item, worldPosition);
		}
	}

	private void Hydrate(MinecraftPlacedBlock block)
	{
		bool flag = false;
		Vector3Int cell = block.cell;
		for (int i = -4; i <= 4; i++)
		{
			if (flag)
			{
				break;
			}
			for (int j = 0; j <= 1; j++)
			{
				if (flag)
				{
					break;
				}
				for (int k = -4; k <= 4; k++)
				{
					if (fluids != null && fluids.At(cell + new Vector3Int(i, j, k)).kind == "minecraft:water")
					{
						flag = true;
						break;
					}
				}
			}
		}
		int num = Value(block, "moisture");
		if (flag && num < 7)
		{
			Set(block, "moisture", 7);
		}
		else if (!flag && num > 0)
		{
			Set(block, "moisture", num - 1);
		}
		else if (!flag && num == 0 && !MinecraftBlockCatalog.HasTag(world.BlockAt(cell + Vector3Int.up)?.blockId ?? "air", "maintains_farmland"))
		{
			Replace(block, "minecraft:dirt");
		}
	}

	private void Set(MinecraftPlacedBlock block, string key, int n)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
		dictionary[key] = n.ToString();
		world.UpdatePlacedState(block, dictionary);
	}

	private int MaxAge(string id)
	{
		return id switch
		{
			"minecraft:pitcher_crop" => 4, 
			"minecraft:torchflower_crop" => 2, 
			"minecraft:beetroots" => 3, 
			_ => 7, 
		};
	}

	private bool Bonemeal(MinecraftPlacedBlock block)
	{
		if (block.blockId == "minecraft:pitcher_crop" && Upper(block.state))
		{
			block = world.BlockAt(block.cell + Vector3Int.down);
		}
		if (block == null || block.blockId.StartsWith("minecraft:attached_", StringComparison.Ordinal) || Value(block, "age") >= MaxAge(block.blockId))
		{
			return false;
		}
		return Grow(block, meal: true);
	}

	private bool Grow(MinecraftPlacedBlock block, bool meal)
	{
		if (block.blockId.StartsWith("minecraft:attached_", StringComparison.Ordinal) || (block.blockId == "minecraft:pitcher_crop" && Upper(block.state)))
		{
			return false;
		}
		int num = Value(block, "age");
		int num2 = MaxAge(block.blockId);
		bool flag = Stem(block.blockId);
		if (!flag && num >= num2)
		{
			return false;
		}
		if (!meal)
		{
			if ((block.blockId == "minecraft:beetroots" || block.blockId == "minecraft:torchflower_crop") && UnityEngine.Random.Range(0, 3) == 0)
			{
				return false;
			}
			if (Brightness(block.cell) < ((block.blockId == "minecraft:pitcher_crop") ? 8 : 9))
			{
				return false;
			}
			if (UnityEngine.Random.Range(0, (int)(25f / GrowthSpeed(block)) + 1) != 0)
			{
				return false;
			}
		}
		int num3 = ((!meal) ? 1 : ((block.blockId == "minecraft:pitcher_crop" || block.blockId == "minecraft:torchflower_crop") ? 1 : ((block.blockId == "minecraft:beetroots") ? (UnityEngine.Random.Range(2, 6) / 3) : UnityEngine.Random.Range(2, 6))));
		if (block.blockId == "minecraft:pitcher_crop" && Brightness(block.cell) < 8)
		{
			return false;
		}
		if (flag && num >= 7)
		{
			return Fruit(block);
		}
		int num4 = Math.Min(num2, num + num3);
		if (block.blockId == "minecraft:pitcher_crop" && num4 >= 3 && !Air(world, block.cell + Vector3Int.up) && world.BlockAt(block.cell + Vector3Int.up)?.blockId != block.blockId)
		{
			return false;
		}
		if (block.blockId == "minecraft:torchflower_crop" && num4 == 2)
		{
			return Replace(block, "minecraft:torchflower");
		}
		Set(block, "age", num4);
		if (block.blockId == "minecraft:pitcher_crop" && num4 >= 3)
		{
			Vector3Int cell = block.cell + Vector3Int.up;
			Dictionary<string, string> state = new Dictionary<string, string>
			{
				{
					"age",
					num4.ToString()
				},
				{ "half", "upper" }
			};
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
			if (minecraftPlacedBlock == null)
			{
				world.PlaceFromFalling(cell, block.blockId, state);
			}
			else
			{
				world.UpdatePlacedState(minecraftPlacedBlock, state);
			}
		}
		if (meal && flag && num4 == 7)
		{
			Grow(block, meal: false);
		}
		return true;
	}

	private bool Fruit(MinecraftPlacedBlock stem)
	{
		Vector3Int vector3Int = horizontal[UnityEngine.Random.Range(0, horizontal.Length)];
		Vector3Int vector3Int2 = stem.cell + vector3Int;
		string text = (stem.blockId.Contains("melon") ? "minecraft:melon" : "minecraft:pumpkin");
		string text2 = ((text == "minecraft:melon") ? "supports_melon_stem_fruit" : "supports_pumpkin_stem_fruit");
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int2 + Vector3Int.down);
		if (!Air(world, vector3Int2) || minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, text2) || !world.PlaceFromFalling(vector3Int2, text))
		{
			return false;
		}
		string value = ((vector3Int == Vector3Int.back) ? "north" : ((vector3Int == Vector3Int.forward) ? "south" : ((vector3Int == Vector3Int.left) ? "west" : "east")));
		Replace(stem, "minecraft:attached_" + text.Substring(10) + "_stem", new Dictionary<string, string> { { "facing", value } });
		return true;
	}

	private float GrowthSpeed(MinecraftPlacedBlock crop)
	{
		float num = 1f;
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(crop.cell + new Vector3Int(i, -1, j));
				float num2 = ((minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "grows_crops")) ? ((Value(minecraftPlacedBlock, "moisture") <= 0) ? 1 : 3) : 0);
				if (i != 0 || j != 0)
				{
					num2 /= 4f;
				}
				num += num2;
			}
		}
		Func<Vector3Int, bool> func = (Vector3Int d) => world.BlockAt(crop.cell + d)?.blockId == crop.blockId;
		if (((func(Vector3Int.left) || func(Vector3Int.right)) && (func(Vector3Int.back) || func(Vector3Int.forward))) || func(new Vector3Int(-1, 0, -1)) || func(new Vector3Int(1, 0, -1)) || func(new Vector3Int(-1, 0, 1)) || func(new Vector3Int(1, 0, 1)))
		{
			num /= 2f;
		}
		return num;
	}

	private int Brightness(Vector3Int cell)
	{
		Color ambientLight = RenderSettings.ambientLight;
		int num = Mathf.Clamp(Mathf.RoundToInt(Mathf.Max(ambientLight.r, Mathf.Max(ambientLight.g, ambientLight.b)) * RenderSettings.ambientIntensity * 15f), 0, 15);
		for (int i = -6; i <= 6; i++)
		{
			if (num >= 9)
			{
				break;
			}
			for (int j = -3; j <= 3; j++)
			{
				if (num >= 9)
				{
					break;
				}
				for (int k = -6; k <= 6; k++)
				{
					MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + new Vector3Int(i, j, k));
					if (!(minecraftPlacedBlock == null) && MinecraftDecorations.IsTorch(minecraftPlacedBlock.blockId))
					{
						num = Math.Max(num, MinecraftTorchVisual.LightLevel(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state) - Math.Abs(i) - Math.Abs(j) - Math.Abs(k));
					}
				}
			}
		}
		return num;
	}
}
