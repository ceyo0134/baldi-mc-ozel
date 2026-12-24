using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class MinecraftPairedBlocks : MonoBehaviour
{
	private MinecraftBlockWorld world;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private bool subscribed;

	private readonly HashSet<Vector3Int> dirty = new HashSet<Vector3Int>();

	private void Resolve()
	{
		if (world == null)
		{
			world = GetComponent<MinecraftBlockWorld>();
		}
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (motor == null)
		{
			motor = GetComponent<MinecraftPlayerController>();
		}
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (world != null && !subscribed)
		{
			world.Changed += Changed;
			subscribed = true;
		}
	}

	private void Awake()
	{
		Resolve();
	}

	private void OnDestroy()
	{
		if (subscribed && world != null)
		{
			world.Changed -= Changed;
		}
	}

	private void Changed(Vector3Int cell)
	{
		dirty.Add(cell);
		dirty.Add(cell + Vector3Int.up);
		dirty.Add(cell + Vector3Int.down);
		Vector3Int[] directions = MinecraftBlockConnections.Directions;
		foreach (Vector3Int vector3Int in directions)
		{
			dirty.Add(cell + vector3Int);
		}
	}

	public void Tick()
	{
		Resolve();
		if (dirty.Count != 0 && !(manager == null) && manager.isMinecraftMode && !manager.WorldPaused)
		{
			Vector3Int[] array = dirty.ToArray();
			dirty.Clear();
			Vector3Int[] array2 = array;
			foreach (Vector3Int cell in array2)
			{
				UpdateNeighbor(world.BlockAt(cell));
			}
		}
	}

	public static bool IsDoor(string id)
	{
		if (id != null && id.StartsWith("minecraft:", StringComparison.Ordinal) && id.EndsWith("_door", StringComparison.Ordinal))
		{
			return !id.EndsWith("_trapdoor", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool IsBed(string id)
	{
		if (id != null && id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			return id.EndsWith("_bed", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool IsTrapdoor(string id)
	{
		if (id != null && id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			return id.EndsWith("_trapdoor", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool IsGate(string id)
	{
		if (id != null && id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			return id.EndsWith("_fence_gate", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool IsPaired(string id)
	{
		if (!IsDoor(id))
		{
			return IsBed(id);
		}
		return true;
	}

	public static bool IsInteractive(string id)
	{
		if (!IsDoor(id) && !IsTrapdoor(id))
		{
			return IsGate(id);
		}
		return true;
	}

	public static string Facing(Vector3 forward)
	{
		return (Mathf.FloorToInt(Mathf.Atan2(0f - forward.x, forward.z) * 57.29578f / 90f + 0.5f) & 3) switch
		{
			2 => "north", 
			1 => "west", 
			0 => "south", 
			_ => "east", 
		};
	}

	public static Vector3Int Direction(string facing)
	{
		return facing switch
		{
			"south" => new Vector3Int(0, 0, 1), 
			"west" => Vector3Int.left, 
			"east" => Vector3Int.right, 
			_ => new Vector3Int(0, 0, -1), 
		};
	}

	public static string Opposite(string facing)
	{
		return facing switch
		{
			"south" => "north", 
			"west" => "east", 
			"east" => "west", 
			_ => "south", 
		};
	}

	private static string Value(Dictionary<string, string> state, string name, string fallback)
	{
		if (state == null || !state.TryGetValue(name, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static bool Flag(Dictionary<string, string> state, string name)
	{
		return Value(state, name, "false") == "true";
	}

	public Dictionary<string, string> PlacementState(Vector3Int cell, string id, Vector3 forward, Vector3 hitPoint, Vector3 normal)
	{
		Resolve();
		Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(id);
		string text = Facing(forward);
		if (IsPaired(id) || IsGate(id))
		{
			dictionary["facing"] = text;
		}
		if (IsDoor(id))
		{
			dictionary["half"] = "lower";
			dictionary["hinge"] = Hinge(cell, text, hitPoint);
		}
		if (IsBed(id))
		{
			dictionary["part"] = "foot";
			dictionary["occupied"] = "false";
		}
		if (IsTrapdoor(id))
		{
			bool flag = Mathf.Abs(normal.y) < 0.5f;
			dictionary["facing"] = (flag ? Facing(normal) : Opposite(text));
			dictionary["half"] = ((!flag) ? ((normal.y > 0f) ? "bottom" : "top") : ((hitPoint.y / 2.5f - (float)cell.y > 0.5f) ? "top" : "bottom"));
			dictionary["waterlogged"] = "false";
		}
		if (IsInteractive(id))
		{
			dictionary["open"] = "false";
			dictionary["powered"] = "false";
		}
		if (IsGate(id))
		{
			dictionary["in_wall"] = (InWall(cell, text) ? "true" : "false");
		}
		return dictionary;
	}

	public bool TryPlace(Vector3Int cell, string id, Vector3 playerForward, Vector3 hitPoint)
	{
		Resolve();
		if (!IsPaired(id) || manager == null || !manager.isMinecraftMode || manager.isAdventure || manager.isSpectator)
		{
			return false;
		}
		Dictionary<string, string> dictionary = PlacementState(cell, id, playerForward, hitPoint, Vector3.up);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(dictionary);
		Vector3Int cell2 = cell + (IsDoor(id) ? Vector3Int.up : Direction(dictionary["facing"]));
		dictionary2[IsDoor(id) ? "half" : "part"] = (IsDoor(id) ? "upper" : "head");
		if (world.BlockAt(cell) != null || world.BlockAt(cell2) != null || (IsDoor(id) && !Supported(cell)))
		{
			return false;
		}
		if (!MinecraftBlockModels.HasGeometry(id, dictionary) || !MinecraftBlockModels.HasGeometry(id, dictionary2) || !world.CanPlace(cell, MinecraftBlockCatalog.GetCollisionBoxes(id, dictionary)) || !world.CanPlace(cell2, MinecraftBlockCatalog.GetCollisionBoxes(id, dictionary2)))
		{
			return false;
		}
		if (!world.Place(cell, id, dictionary))
		{
			return false;
		}
		if (!world.Place(cell2, id, dictionary2))
		{
			world.RemoveForPriming(world.BlockAt(cell));
			Physics.SyncTransforms();
			return false;
		}
		return true;
	}

	public MinecraftPlacedBlock OtherHalf(MinecraftPlacedBlock block)
	{
		Resolve();
		if (block == null || !IsPaired(block.blockId))
		{
			return null;
		}
		bool num = IsDoor(block.blockId);
		Vector3Int vector3Int = ((!num) ? (Direction(Value(block.state, "facing", "north")) * ((Value(block.state, "part", "foot") == "foot") ? 1 : (-1))) : ((Value(block.state, "half", "lower") == "lower") ? Vector3Int.up : Vector3Int.down));
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(block.cell + vector3Int);
		string text = (num ? "half" : "part");
		if (!(minecraftPlacedBlock != null) || !(minecraftPlacedBlock.blockId == block.blockId) || !(Value(minecraftPlacedBlock.state, text, "") != Value(block.state, text, "")))
		{
			return null;
		}
		return minecraftPlacedBlock;
	}

	public bool RemovePair(MinecraftPlacedBlock block, MinecraftItemStack tool, bool dropItems, bool obeyHarvest, out List<MinecraftItemStack> drops)
	{
		Resolve();
		drops = new List<MinecraftItemStack>();
		if (block == null || !IsPaired(block.blockId) || world.BlockAt(block.cell) != block)
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = OtherHalf(block);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
		dictionary[IsDoor(block.blockId) ? "half" : "part"] = (IsDoor(block.blockId) ? "lower" : "head");
		if (dropItems && (!obeyHarvest || MinecraftBlockCatalog.CanHarvest(tool?.id, block.blockId)))
		{
			drops.AddRange(MinecraftBlockCatalog.GetDrops(block.blockId, tool, dictionary));
		}
		if (minecraftPlacedBlock != null)
		{
			world.RemoveForPriming(minecraftPlacedBlock);
		}
		world.RemoveForPriming(block);
		return true;
	}

	public bool TryInteract(MinecraftPlacedBlock block)
	{
		Resolve();
		if (block == null || !IsInteractive(block.blockId) || manager == null || !manager.isMinecraftMode || manager.isSpectator)
		{
			return false;
		}
		if (block.blockId == "minecraft:iron_door" || block.blockId == "minecraft:iron_trapdoor")
		{
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
		bool flag = !Flag(dictionary, "open");
		if (IsGate(block.blockId) && flag)
		{
			string text = Facing(base.transform.forward);
			if (Value(dictionary, "facing", "north") == Opposite(text))
			{
				dictionary["facing"] = text;
			}
		}
		dictionary["open"] = (flag ? "true" : "false");
		ChangeState(block, dictionary);
		PlayToggle(block.blockId, block.cell, flag, player: true);
		motor.TriggerSwing();
		return true;
	}

	private void ChangeState(MinecraftPlacedBlock block, Dictionary<string, string> state)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = (IsDoor(block.blockId) ? OtherHalf(block) : null);
		if (minecraftPlacedBlock != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(state);
			dictionary["half"] = Value(minecraftPlacedBlock.state, "half", "upper");
			world.UpdatePlacedState(minecraftPlacedBlock, dictionary);
		}
		world.UpdatePlacedState(block, state);
	}

	public bool ApplyPower(MinecraftPlacedBlock block, bool powered)
	{
		Resolve();
		if (block == null || !IsInteractive(block.blockId) || Flag(block.state, "powered") == powered)
		{
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
		bool num = Flag(dictionary, "open");
		string value = (dictionary["open"] = (powered ? "true" : "false"));
		dictionary["powered"] = value;
		ChangeState(block, dictionary);
		if (num != powered)
		{
			PlayToggle(block.blockId, block.cell, powered);
		}
		return true;
	}

	public void UpdateNeighbors()
	{
		Resolve();
		dirty.Clear();
		MinecraftPlacedBlock[] array = world.PlacedBlocks.ToArray();
		foreach (MinecraftPlacedBlock block in array)
		{
			UpdateNeighbor(block);
		}
	}

	private void UpdateNeighbor(MinecraftPlacedBlock block)
	{
		if (block == null || world.BlockAt(block.cell) != block)
		{
			return;
		}
		if (IsPaired(block.blockId))
		{
			if (!(OtherHalf(block) == null) && (!IsDoor(block.blockId) || !(Value(block.state, "half", "lower") == "lower") || Supported(block.cell)))
			{
				return;
			}
			Vector3 worldPosition = MinecraftBlockWorld.CellOrigin(block.cell) + Vector3.one * 2.5f * 0.5f;
			if (RemovePair(block, new MinecraftItemStack(), dropItems: true, obeyHarvest: false, out var drops) && MinecraftCommandRules.GetBool("block_drops"))
			{
				foreach (MinecraftItemStack item in drops)
				{
					if (!item.IsEmpty)
					{
						MinecraftDroppedItem.SpawnAt(inventory, item, worldPosition);
					}
				}
			}
			Physics.SyncTransforms();
		}
		else if (IsGate(block.blockId))
		{
			bool flag = InWall(block.cell, Value(block.state, "facing", "north"));
			if (flag != Flag(block.state, "in_wall"))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
				dictionary["in_wall"] = (flag ? "true" : "false");
				world.UpdatePlacedState(block, dictionary);
			}
		}
	}

	private bool InWall(Vector3Int cell, string facing)
	{
		Vector3Int vector3Int = ((facing == "north" || facing == "south") ? Vector3Int.right : new Vector3Int(0, 0, 1));
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + vector3Int);
		MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(cell - vector3Int);
		if (!(minecraftPlacedBlock != null) || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "walls"))
		{
			if (minecraftPlacedBlock2 != null)
			{
				return MinecraftBlockCatalog.HasTag(minecraftPlacedBlock2.blockId, "walls");
			}
			return false;
		}
		return true;
	}

	public bool Supported(Vector3Int cell)
	{
		Resolve();
		float num = 2.5f;
		Vector3 vector = MinecraftBlockWorld.CellOrigin(cell);
		Vector2[] array = new Vector2[5]
		{
			new Vector2(0.05f, 0.05f),
			new Vector2(0.95f, 0.05f),
			new Vector2(0.05f, 0.95f),
			new Vector2(0.95f, 0.95f),
			new Vector2(0.5f, 0.5f)
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector2 vector2 = array[i];
			Vector3 origin = vector + new Vector3(vector2.x * num, 0.02f, vector2.y * num);
			bool flag = false;
			RaycastHit[] array2 = Physics.RaycastAll(origin, Vector3.down, 0.04f, -1, QueryTriggerInteraction.Ignore);
			for (int j = 0; j < array2.Length; j++)
			{
				RaycastHit raycastHit = array2[j];
				if (!motor.IsSelf(raycastHit.collider) && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null && raycastHit.normal.y > 0.5f)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private bool FullBlock(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null)
		{
			return false;
		}
		return MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state).Any((Bounds b) => b.min.x <= 0f && b.min.y <= 0f && b.min.z <= 0f && b.max.x >= 1f && b.max.y >= 1f && b.max.z >= 1f);
	}

	private string Hinge(Vector3Int cell, string facing, Vector3 hit)
	{
		Vector3Int vector3Int = Direction(facing);
		Vector3Int vector3Int2 = new Vector3Int(vector3Int.z, 0, -vector3Int.x);
		Vector3Int vector3Int3 = -vector3Int2;
		int num = (FullBlock(cell + vector3Int2) ? (-1) : 0) + (FullBlock(cell + vector3Int2 + Vector3Int.up) ? (-1) : 0) + (FullBlock(cell + vector3Int3) ? 1 : 0) + (FullBlock(cell + vector3Int3 + Vector3Int.up) ? 1 : 0);
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + vector3Int2);
		MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(cell + vector3Int3);
		bool flag = minecraftPlacedBlock != null && IsDoor(minecraftPlacedBlock.blockId) && Value(minecraftPlacedBlock.state, "half", "lower") == "lower";
		bool flag2 = minecraftPlacedBlock2 != null && IsDoor(minecraftPlacedBlock2.blockId) && Value(minecraftPlacedBlock2.state, "half", "lower") == "lower";
		if ((!flag || flag2) && num <= 0)
		{
			if ((!flag2 || flag) && num >= 0)
			{
				Vector3 vector = hit / 2.5f - cell;
				if ((vector3Int.x < 0 && vector.z < 0.5f) || (vector3Int.x > 0 && vector.z > 0.5f) || (vector3Int.z < 0 && vector.x > 0.5f) || (vector3Int.z > 0 && vector.x < 0.5f))
				{
					return "right";
				}
				return "left";
			}
			return "left";
		}
		return "right";
	}

	public static string ToggleSound(string id, bool open)
	{
		string text = (id.Contains("cherry") ? "cherry_wood_" : (id.Contains("bamboo") ? "bamboo_wood_" : ((id.Contains("crimson") || id.Contains("warped")) ? "nether_wood_" : "")));
		string text2;
		if (IsGate(id))
		{
			text2 = text + "fence_gate";
		}
		else
		{
			if (text.Length == 0)
			{
				text = (id.Contains("copper") ? "copper_" : (id.Contains("iron") ? "iron_" : "wooden_"));
			}
			text2 = text + (IsTrapdoor(id) ? "trapdoor" : "door");
		}
		return "block." + text2 + (open ? ".open" : ".close");
	}

	private static void PlayToggle(string id, Vector3Int cell, bool open, bool player = false)
	{
		Vector3 position = MinecraftBlockWorld.CellOrigin(cell) + Vector3.one * 2.5f / 2f;
		MinecraftAudio.PlayAt(ToggleSound(id, open), position, 1f, 0.9f + UnityEngine.Random.value * 0.1f);
		MinecraftSculk.Emit(open ? 10 : 9, position, player);
	}
}
