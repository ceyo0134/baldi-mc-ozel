using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class MinecraftBlockConnections : MonoBehaviour
{
	public static readonly string[] Horizontal = new string[4] { "north", "east", "south", "west" };

	public static readonly Vector3Int[] Directions = new Vector3Int[4]
	{
		new Vector3Int(0, 0, -1),
		Vector3Int.right,
		new Vector3Int(0, 0, 1),
		Vector3Int.left
	};

	private MinecraftBlockWorld world;

	private MinecraftIntegrationManager manager;

	private readonly HashSet<Vector3Int> dirty = new HashSet<Vector3Int>();

	private bool subscribed;

	private bool active;

	private void Awake()
	{
		Resolve();
	}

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
		if (!subscribed && world != null)
		{
			world.Changed += Changed;
			subscribed = true;
		}
	}

	private void OnDestroy()
	{
		if (subscribed && world != null)
		{
			world.Changed -= Changed;
		}
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			dirty.Add(placedBlock.cell);
		}
	}

	public void ExitMode()
	{
		active = false;
	}

	private void Changed(Vector3Int cell)
	{
		dirty.Add(cell);
		dirty.Add(cell + Vector3Int.down);
		dirty.Add(cell + Vector3Int.up);
		Vector3Int[] directions = Directions;
		foreach (Vector3Int vector3Int in directions)
		{
			dirty.Add(cell + vector3Int);
		}
	}

	public void Tick()
	{
		if (!active || !manager.isMinecraftMode || manager.WorldPaused || dirty.Count == 0)
		{
			return;
		}
		Vector3Int[] array = dirty.ToArray();
		dirty.Clear();
		MinecraftPistons component = GetComponent<MinecraftPistons>();
		Vector3Int[] array2 = array;
		foreach (Vector3Int vector3Int in array2)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int);
			if (minecraftPlacedBlock == null)
			{
				continue;
			}
			if (component != null && component.IsMoving(minecraftPlacedBlock))
			{
				dirty.Add(vector3Int);
				continue;
			}
			Dictionary<string, string> dictionary = Calculate(minecraftPlacedBlock);
			if (dictionary != null)
			{
				world.UpdatePlacedState(minecraftPlacedBlock, dictionary);
			}
		}
	}

	public Dictionary<string, string> Calculate(MinecraftPlacedBlock block)
	{
		Resolve();
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(block.blockId);
		if (minecraftBlockDefinition == null)
		{
			return null;
		}
		string blockClass = minecraftBlockDefinition.blockClass;
		if (blockClass != "FenceBlock" && blockClass != "IronBarsBlock" && blockClass != "WallBlock" && blockClass != "StairBlock")
		{
			return null;
		}
		Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(block.blockId, block.state);
		if (blockClass == "StairBlock")
		{
			dictionary["shape"] = StairShape(block, dictionary);
			return dictionary;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = ((blockClass == "WallBlock") ? world.BlockAt(block.cell + Vector3Int.up) : null);
		List<Bounds> boxes = ((blockClass == "WallBlock" && minecraftPlacedBlock != null) ? MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state) : null);
		bool flag = blockClass == "WallBlock" && minecraftPlacedBlock == null && NativeFaceSolid(block.cell + Vector3Int.up, Vector3Int.down);
		for (int i = 0; i < 4; i++)
		{
			MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(block.cell + Directions[i]);
			bool flag2 = minecraftPlacedBlock2 != null && Connects(block.blockId, minecraftPlacedBlock2.blockId, minecraftPlacedBlock2.state, sturdy: false, Directions[i]);
			if (!flag2)
			{
				bool sturdy = ((minecraftPlacedBlock2 != null) ? IsFaceSolid(minecraftPlacedBlock2.blockId, minecraftPlacedBlock2.state, -Directions[i]) : NativeFaceSolid(block.cell + Directions[i], -Directions[i]));
				flag2 = Connects(block.blockId, (minecraftPlacedBlock2 != null) ? minecraftPlacedBlock2.blockId : null, (minecraftPlacedBlock2 != null) ? minecraftPlacedBlock2.state : null, sturdy, Directions[i]);
			}
			dictionary[Horizontal[i]] = ((blockClass == "WallBlock") ? ((!flag2) ? "none" : ((flag || Covered(boxes, Vector3Int.down, WallTest(i))) ? "tall" : "low")) : (flag2 ? "true" : "false"));
		}
		if (blockClass == "WallBlock")
		{
			bool flag3 = dictionary["north"] == "none";
			bool flag4 = dictionary["east"] == "none";
			bool flag5 = dictionary["south"] == "none";
			bool flag6 = dictionary["west"] == "none";
			bool flag7 = (flag3 && flag4 && flag5 && flag6) || flag3 != flag5 || flag4 != flag6;
			bool flag8 = (dictionary["north"] == "tall" && dictionary["south"] == "tall") || (dictionary["east"] == "tall" && dictionary["west"] == "tall");
			bool flag9 = minecraftPlacedBlock != null && Class(minecraftPlacedBlock.blockId) == "WallBlock" && Value(minecraftPlacedBlock.state, "up", "true") == "true";
			bool flag10 = minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "wall_post_override");
			dictionary["up"] = ((flag9 || flag7 || (!flag8 && (flag10 || flag || Covered(boxes, Vector3Int.down, new Rect(0.4375f, 0.4375f, 0.125f, 0.125f))))) ? "true" : "false");
		}
		return dictionary;
	}

	private static Rect WallTest(int i)
	{
		return i switch
		{
			2 => new Rect(0.4375f, 0.4375f, 0.125f, 0.5625f), 
			1 => new Rect(0.4375f, 0.4375f, 0.5625f, 0.125f), 
			0 => new Rect(0.4375f, 0f, 0.125f, 0.5625f), 
			_ => new Rect(0f, 0.4375f, 0.5625f, 0.125f), 
		};
	}

	public static bool Connects(string self, string neighbor, Dictionary<string, string> neighborState, bool sturdy, Vector3Int direction)
	{
		string text = Class(self);
		string text2 = Class(neighbor);
		bool flag = sturdy && !ConnectionException(neighbor);
		switch (text)
		{
		case "FenceBlock":
		{
			bool flag2 = neighbor != null && MinecraftBlockCatalog.HasTag(neighbor, "fences") && MinecraftBlockCatalog.HasTag(self, "wooden_fences") == MinecraftBlockCatalog.HasTag(neighbor, "wooden_fences");
			if (!(flag || flag2))
			{
				if (text2 == "FenceGateBlock")
				{
					return GateConnects(neighborState, direction);
				}
				return false;
			}
			return true;
		}
		case "WallBlock":
			if (!flag && (neighbor == null || !MinecraftBlockCatalog.HasTag(neighbor, "walls")) && !(text2 == "IronBarsBlock"))
			{
				if (text2 == "FenceGateBlock")
				{
					return GateConnects(neighborState, direction);
				}
				return false;
			}
			return true;
		case "IronBarsBlock":
			if (!flag && !(text2 == "IronBarsBlock"))
			{
				if (neighbor != null)
				{
					return MinecraftBlockCatalog.HasTag(neighbor, "walls");
				}
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	private static bool ConnectionException(string id)
	{
		if (id == null)
		{
			return false;
		}
		if (!MinecraftBlockCatalog.HasTag(id, "leaves") && !MinecraftBlockCatalog.HasTag(id, "shulker_boxes"))
		{
			switch (id)
			{
			default:
				return id == "minecraft:pumpkin";
			case "minecraft:barrier":
			case "minecraft:carved_pumpkin":
			case "minecraft:jack_o_lantern":
			case "minecraft:melon":
				break;
			}
		}
		return true;
	}

	private static bool GateConnects(Dictionary<string, string> state, Vector3Int direction)
	{
		return Facing(Value(state, "facing", "north")).x == 0 == (direction.z == 0);
	}

	public static string Value(Dictionary<string, string> state, string key, string fallback = "")
	{
		if (state == null || !state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	public static Vector3Int Facing(string value)
	{
		return value switch
		{
			"down" => Vector3Int.down, 
			"up" => Vector3Int.up, 
			"south" => new Vector3Int(0, 0, 1), 
			"west" => Vector3Int.left, 
			"east" => Vector3Int.right, 
			_ => new Vector3Int(0, 0, -1), 
		};
	}

	private static string Class(string id)
	{
		object obj;
		if (id != null)
		{
			obj = MinecraftBlockCatalog.Get(id)?.blockClass;
			if (obj == null)
			{
				return "";
			}
		}
		else
		{
			obj = "";
		}
		return (string)obj;
	}

	private string StairShape(MinecraftPlacedBlock block, Dictionary<string, string> state)
	{
		Vector3Int vector3Int = Facing(Value(state, "facing", "north"));
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(block.cell + vector3Int);
		if (SameHalf(minecraftPlacedBlock, state))
		{
			Vector3Int vector3Int2 = Facing(Value(minecraftPlacedBlock.state, "facing", "north"));
			if (vector3Int2.x == 0 != (vector3Int.x == 0) && CanTakeShape(block.cell - vector3Int2, state))
			{
				if (!(vector3Int2 == new Vector3Int(vector3Int.z, 0, -vector3Int.x)))
				{
					return "outer_right";
				}
				return "outer_left";
			}
		}
		MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(block.cell - vector3Int);
		if (SameHalf(minecraftPlacedBlock2, state))
		{
			Vector3Int vector3Int3 = Facing(Value(minecraftPlacedBlock2.state, "facing", "north"));
			if (vector3Int3.x == 0 != (vector3Int.x == 0) && CanTakeShape(block.cell + vector3Int3, state))
			{
				if (!(vector3Int3 == new Vector3Int(vector3Int.z, 0, -vector3Int.x)))
				{
					return "inner_right";
				}
				return "inner_left";
			}
		}
		return "straight";
	}

	private bool CanTakeShape(Vector3Int cell, Dictionary<string, string> state)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (SameHalf(minecraftPlacedBlock, state))
		{
			return Value(minecraftPlacedBlock.state, "facing", "north") != Value(state, "facing", "north");
		}
		return true;
	}

	private static bool SameHalf(MinecraftPlacedBlock block, Dictionary<string, string> state)
	{
		if (block != null && Class(block.blockId) == "StairBlock")
		{
			return Value(block.state, "half", "bottom") == Value(state, "half", "bottom");
		}
		return false;
	}

	public static bool IsFaceSolid(string id, Dictionary<string, string> state, Vector3Int direction)
	{
		return Covered(MinecraftBlockCatalog.GetCollisionBoxes(id, state), direction, new Rect(0f, 0f, 1f, 1f));
	}

	public static bool IsCenterSupported(string id, Dictionary<string, string> state, Vector3Int direction)
	{
		return Covered(MinecraftBlockCatalog.GetCollisionBoxes(id, state), direction, new Rect(0.4375f, 0.4375f, 0.125f, 0.125f));
	}

	public static bool MergedFaceOccludes(MinecraftPlacedBlock source, MinecraftPlacedBlock target, Vector3Int direction)
	{
		List<Bounds> list = ((source != null) ? MinecraftBlockCatalog.GetCollisionBoxes(source.blockId, source.state) : new List<Bounds>());
		if (target != null)
		{
			foreach (Bounds collisionBox in MinecraftBlockCatalog.GetCollisionBoxes(target.blockId, target.state))
			{
				list.Add(new Bounds(collisionBox.center + direction, collisionBox.size));
			}
		}
		return Covered(list, direction, new Rect(0f, 0f, 1f, 1f));
	}

	private static bool Covered(List<Bounds> boxes, Vector3Int direction, Rect area)
	{
		if (boxes == null || boxes.Count == 0)
		{
			return false;
		}
		int num = ((direction.x == 0) ? ((direction.y != 0) ? 1 : 2) : 0);
		int index = ((num == 0) ? 2 : 0);
		int index2 = ((num != 1) ? 1 : 2);
		float num2 = ((direction[num] > 0) ? 1 : 0);
		List<Rect> list = new List<Rect>();
		List<float> list2 = new List<float> { area.xMin, area.xMax };
		List<float> list3 = new List<float> { area.yMin, area.yMax };
		foreach (Bounds box in boxes)
		{
			if (!(box.min[num] > num2 + 1E-05f) && !(box.max[num] < num2 - 1E-05f))
			{
				Rect item = Rect.MinMaxRect(Mathf.Max(area.xMin, box.min[index]), Mathf.Max(area.yMin, box.min[index2]), Mathf.Min(area.xMax, box.max[index]), Mathf.Min(area.yMax, box.max[index2]));
				if (!(item.width <= 0f) && !(item.height <= 0f))
				{
					list.Add(item);
					list2.Add(item.xMin);
					list2.Add(item.xMax);
					list3.Add(item.yMin);
					list3.Add(item.yMax);
				}
			}
		}
		list2.Sort();
		list3.Sort();
		for (int i = 1; i < list2.Count; i++)
		{
			for (int j = 1; j < list3.Count; j++)
			{
				if (list2[i] - list2[i - 1] < 1E-06f || list3[j] - list3[j - 1] < 1E-06f)
				{
					continue;
				}
				Vector2 point = new Vector2((list2[i] + list2[i - 1]) * 0.5f, (list3[j] + list3[j - 1]) * 0.5f);
				bool flag = false;
				foreach (Rect item2 in list)
				{
					if (item2.Contains(point))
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
		}
		return list.Count > 0;
	}

	private bool NativeFaceSolid(Vector3Int cell, Vector3Int direction)
	{
		Vector3 vector = direction;
		Vector3 vector2 = MinecraftBlockWorld.CellOrigin(cell) + (Vector3.one * 0.5f + vector * 0.5f) * 2.5f;
		Vector3 vector3 = ((direction.x != 0) ? Vector3.forward : Vector3.right);
		Vector3 vector4 = ((direction.y == 0) ? Vector3.up : Vector3.forward);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Vector3 vector5 = vector2 + (vector3 * i + vector4 * j) * 1.225f;
				bool flag = false;
				RaycastHit[] array = Physics.RaycastAll(vector5 + vector * 0.02f, -vector, 0.04f, -1, QueryTriggerInteraction.Ignore);
				for (int k = 0; k < array.Length; k++)
				{
					RaycastHit raycastHit = array[k];
					if (raycastHit.collider.GetComponentInParent<MinecraftPlacedBlock>() == null && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null && !manager.minecraftController.IsSelf(raycastHit.collider))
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
		}
		return true;
	}
}
