using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftRedstoneWorld : MonoBehaviour
{
	private sealed class Pending
	{
		public string id;

		public string key;

		public string value;

		public int due;
	}

	private struct DueWork
	{
		public Vector3Int cell;

		public Pending task;

		public int order;
	}

	private readonly Dictionary<Vector3Int, Pending> pending = new Dictionary<Vector3Int, Pending>();

	private readonly List<DueWork> dueWork = new List<DueWork>();

	private static readonly Comparison<DueWork> DueOrder = (DueWork a, DueWork b) => (a.task.due == b.task.due) ? a.order.CompareTo(b.order) : a.task.due.CompareTo(b.task.due);

	private readonly Dictionary<Vector3Int, Queue<int>> torchToggles = new Dictionary<Vector3Int, Queue<int>>();

	private readonly Dictionary<Vector3Int, int> burntUntil = new Dictionary<Vector3Int, int>();

	private readonly Dictionary<Vector3Int, int> wirePower = new Dictionary<Vector3Int, int>();

	private readonly Dictionary<Vector3Int, int> plateChecks = new Dictionary<Vector3Int, int>();

	private readonly Dictionary<Vector3Int, MinecraftPlacedBlock> components = new Dictionary<Vector3Int, MinecraftPlacedBlock>();

	private MinecraftPlacedBlock[] componentSnapshot = new MinecraftPlacedBlock[0];

	private bool componentsChanged;

	private static readonly Vector3Int[] sides = new Vector3Int[4]
	{
		Vector3Int.back,
		Vector3Int.right,
		Vector3Int.forward,
		Vector3Int.left
	};

	private static readonly string[] names = new string[4] { "north", "east", "south", "west" };

	private static readonly Vector3Int[] all = new Vector3Int[6]
	{
		Vector3Int.up,
		Vector3Int.down,
		Vector3Int.back,
		Vector3Int.right,
		Vector3Int.forward,
		Vector3Int.left
	};

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private bool active;

	private bool dirty;

	private int ticks;

	public int ActiveComponentCount => components.Count;

	public int LastEvaluatedBlocks { get; private set; }

	public int TickCount => ticks;

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		world = GetComponent<MinecraftBlockWorld>();
		world.Changed += NotifyChanged;
	}

	private void OnDestroy()
	{
		if (world != null)
		{
			world.Changed -= NotifyChanged;
		}
	}

	public void EnterMode()
	{
		active = true;
		Reindex();
		dirty = true;
	}

	public void ExitMode()
	{
		active = false;
	}

	public void NotifyChanged(Vector3Int cell)
	{
		IndexCell(cell);
		dirty = true;
		Vector3Int[] array = all;
		foreach (Vector3Int vector3Int in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + vector3Int);
			if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:observer" && Direction(Value(minecraftPlacedBlock, "facing", "south")) == -vector3Int && !Flag(minecraftPlacedBlock, "powered"))
			{
				Schedule(minecraftPlacedBlock, "powered", "true", 2);
			}
		}
	}

	public void NotifyChanged()
	{
		Reindex();
		dirty = true;
	}

	public void NotifyAnalogChanged()
	{
		dirty = true;
	}

	private static bool TickingComponent(MinecraftPlacedBlock b)
	{
		if (b == null)
		{
			return false;
		}
		string blockId = b.blockId;
		if (!Wire(b) && !Torch(b) && !Diode(b) && !blockId.EndsWith("pressure_plate", StringComparison.Ordinal))
		{
			switch (blockId)
			{
			default:
				if (!MinecraftMobHeads.Supports(blockId))
				{
					return MinecraftPairedBlocks.IsInteractive(blockId);
				}
				break;
			case "minecraft:redstone_lamp":
			case "minecraft:tnt":
			case "minecraft:piston":
			case "minecraft:sticky_piston":
			case "minecraft:note_block":
				break;
			}
		}
		return true;
	}

	private void IndexCell(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (TickingComponent(minecraftPlacedBlock))
		{
			if (!components.TryGetValue(cell, out var value) || value != minecraftPlacedBlock)
			{
				components[cell] = minecraftPlacedBlock;
				componentsChanged = true;
			}
		}
		else if (components.Remove(cell))
		{
			componentsChanged = true;
		}
	}

	private void Reindex()
	{
		components.Clear();
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			if (TickingComponent(placedBlock))
			{
				components[placedBlock.cell] = placedBlock;
			}
		}
		componentsChanged = true;
	}

	public static Vector3Int Direction(string facing)
	{
		if (!(facing == "up"))
		{
			if (!(facing == "down"))
			{
				return MinecraftPairedBlocks.Direction(facing);
			}
			return Vector3Int.down;
		}
		return Vector3Int.up;
	}

	private static string Value(MinecraftPlacedBlock b, string key, string fallback = "false")
	{
		if (!(b != null) || !b.state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static bool Flag(MinecraftPlacedBlock b, string key)
	{
		return Value(b, key) == "true";
	}

	private static int Number(MinecraftPlacedBlock b, string key, int fallback = 0)
	{
		if (!int.TryParse(Value(b, key, ""), out var result))
		{
			return fallback;
		}
		return result;
	}

	private static bool Wire(MinecraftPlacedBlock b)
	{
		if (b != null)
		{
			return b.blockId == "minecraft:redstone_wire";
		}
		return false;
	}

	private static bool Torch(MinecraftPlacedBlock b)
	{
		if (b != null)
		{
			if (!(b.blockId == "minecraft:redstone_torch"))
			{
				return b.blockId == "minecraft:redstone_wall_torch";
			}
			return true;
		}
		return false;
	}

	private static bool Diode(MinecraftPlacedBlock b)
	{
		if (b != null)
		{
			if (!(b.blockId == "minecraft:repeater"))
			{
				return b.blockId == "minecraft:comparator";
			}
			return true;
		}
		return false;
	}

	public static bool Conductor(MinecraftPlacedBlock b)
	{
		if (b == null)
		{
			return false;
		}
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(b.blockId);
		if (minecraftBlockDefinition == null || minecraftBlockDefinition.noOcclusion || minecraftBlockDefinition.noCollision)
		{
			return false;
		}
		if (minecraftBlockDefinition.collisionKind == "full")
		{
			return true;
		}
		return MinecraftBlockCatalog.GetCollisionBoxes(b.blockId, b.state).Any((Bounds box) => box.min.x <= 0f && box.min.y <= 0f && box.min.z <= 0f && box.max.x >= 1f && box.max.y >= 1f && box.max.z >= 1f);
	}

	private Vector3Int Attached(MinecraftPlacedBlock b)
	{
		string text = Value(b, "face", "floor");
		if (!(text == "ceiling"))
		{
			if (!(text == "wall") && !b.blockId.EndsWith("wall_torch", StringComparison.Ordinal))
			{
				return Vector3Int.down;
			}
			return -Direction(Value(b, "facing", "north"));
		}
		return Vector3Int.up;
	}

	private int Output(MinecraftPlacedBlock b, Vector3Int toward, bool strong, bool includeWire)
	{
		if (b == null)
		{
			return 0;
		}
		string blockId = b.blockId;
		if (blockId == "minecraft:redstone_block")
		{
			if (!strong)
			{
				return 15;
			}
			return 0;
		}
		if (MinecraftSculk.IsSensor(blockId))
		{
			if (strong && !(toward == Vector3Int.down))
			{
				return 0;
			}
			return Number(b, "power");
		}
		if (blockId == "minecraft:trapped_chest")
		{
			if (strong && !(toward == Vector3Int.down))
			{
				return 0;
			}
			return GetComponent<MinecraftContainers>()?.DirectSignal(b) ?? 0;
		}
		if (blockId == "minecraft:jukebox")
		{
			if (strong)
			{
				return 0;
			}
			return GetComponent<MinecraftContainers>()?.DirectSignal(b) ?? 0;
		}
		if (Wire(b))
		{
			if (!includeWire || toward == Vector3Int.up)
			{
				return 0;
			}
			int result = (wirePower.TryGetValue(b.cell, out var value) ? value : Number(b, "power"));
			if (toward == Vector3Int.down)
			{
				return result;
			}
			int num = Array.IndexOf(sides, toward);
			if (num < 0 || !(Value(b, names[num], "none") != "none"))
			{
				return 0;
			}
			return result;
		}
		if (Torch(b))
		{
			if (!Flag(b, "lit") || !(toward != Attached(b)) || (strong && !(toward == Vector3Int.up)))
			{
				return 0;
			}
			return 15;
		}
		if (Diode(b) || blockId == "minecraft:observer")
		{
			if (!Flag(b, "powered") || !(toward == -Direction(Value(b, "facing", "north"))))
			{
				return 0;
			}
			if (!(blockId == "minecraft:comparator"))
			{
				return 15;
			}
			return Number(b, "output");
		}
		if (blockId == "minecraft:lever" || blockId.EndsWith("_button", StringComparison.Ordinal))
		{
			if (!Flag(b, "powered") || (strong && !(toward == Attached(b))))
			{
				return 0;
			}
			return 15;
		}
		if (!blockId.EndsWith("pressure_plate", StringComparison.Ordinal))
		{
			switch (blockId)
			{
			case "minecraft:detector_rail":
				break;
			case "minecraft:daylight_detector":
			case "minecraft:target":
			case "minecraft:lightning_rod":
				if (strong)
				{
					return 0;
				}
				return Number(b, "power", Flag(b, "powered") ? 15 : 0);
			default:
				return 0;
			}
		}
		if (strong && !(toward == Vector3Int.down))
		{
			return 0;
		}
		if (!Flag(b, "powered"))
		{
			return Number(b, "power");
		}
		return 15;
	}

	private int SignalFrom(Vector3Int cell, Vector3Int toward, bool includeWire = true)
	{
		MinecraftPlacedBlock b = world.BlockAt(cell);
		int num = Output(b, toward, strong: false, includeWire);
		if (Conductor(b))
		{
			Vector3Int[] array = all;
			foreach (Vector3Int vector3Int in array)
			{
				num = Mathf.Max(num, Output(world.BlockAt(cell + vector3Int), -vector3Int, strong: true, includeWire));
			}
		}
		return num;
	}

	public int GetSignal(Vector3Int cell)
	{
		return NeighborSignal(cell, includeWire: true);
	}

	public int GetDirectionalSignal(Vector3Int source, Vector3Int toward)
	{
		return SignalFrom(source, toward);
	}

	public bool HasPistonSignal(MinecraftPlacedBlock piston)
	{
		Vector3Int vector3Int = Direction(Value(piston, "facing", "north"));
		Vector3Int[] array = all;
		foreach (Vector3Int vector3Int2 in array)
		{
			if (vector3Int2 != vector3Int && SignalFrom(piston.cell + vector3Int2, -vector3Int2) > 0)
			{
				return true;
			}
		}
		if (SignalFrom(piston.cell, Vector3Int.up) > 0)
		{
			return true;
		}
		array = all;
		foreach (Vector3Int vector3Int3 in array)
		{
			if (vector3Int3 != Vector3Int.down && SignalFrom(piston.cell + Vector3Int.up + vector3Int3, -vector3Int3) > 0)
			{
				return true;
			}
		}
		return false;
	}

	private int NeighborSignal(Vector3Int cell, bool includeWire)
	{
		int num = 0;
		Vector3Int[] array = all;
		foreach (Vector3Int vector3Int in array)
		{
			num = Mathf.Max(num, SignalFrom(cell + vector3Int, -vector3Int, includeWire));
		}
		return num;
	}

	private void Set(MinecraftPlacedBlock b, string key, string value, bool player = false)
	{
		if (!(b == null) && !(Value(b, key, "") == value))
		{
			if ((key == "powered" || key == "power") && (b.blockId == "minecraft:lever" || b.blockId.EndsWith("_button", StringComparison.Ordinal) || b.blockId.EndsWith("pressure_plate", StringComparison.Ordinal)))
			{
				MinecraftSculk.Emit((value == "true" || (int.TryParse(value, out var result) && result > 0)) ? 10 : 9, b.transform.position + Vector3.one * 2.5f / 2f, player);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(b.state);
			dictionary[key] = value;
			world.UpdatePlacedState(b, dictionary);
		}
	}

	private void Schedule(MinecraftPlacedBlock b, string key, string value, int delay)
	{
		if (!(b == null) && (!pending.TryGetValue(b.cell, out var value2) || !(value2.id == b.blockId)))
		{
			pending[b.cell] = new Pending
			{
				id = b.blockId,
				key = key,
				value = value,
				due = ticks + delay
			};
		}
	}

	public bool TryInteract(MinecraftPlacedBlock block)
	{
		if (!active || block == null || manager.isSpectator)
		{
			return false;
		}
		string blockId = block.blockId;
		if (blockId == "minecraft:lever")
		{
			bool flag = !Flag(block, "powered");
			Set(block, "powered", flag ? "true" : "false", player: true);
			MinecraftAudio.PlayAt("block.lever.click", block.transform.position, 0.3f, flag ? 0.6f : 0.5f);
			return true;
		}
		if (blockId.EndsWith("_button", StringComparison.Ordinal))
		{
			if (Flag(block, "powered"))
			{
				return true;
			}
			Set(block, "powered", "true", player: true);
			bool flag2 = blockId == "minecraft:stone_button" || blockId == "minecraft:polished_blackstone_button";
			Schedule(block, "powered", "false", flag2 ? 20 : 30);
			MinecraftAudio.PlayAt(flag2 ? "block.stone_button.click_on" : "block.wooden_button.click_on", block.transform.position, 0.3f);
			return true;
		}
		switch (blockId)
		{
		case "minecraft:repeater":
			Set(block, "delay", (Number(block, "delay", 1) % 4 + 1).ToString());
			return true;
		case "minecraft:comparator":
			Set(block, "mode", (Value(block, "mode", "compare") == "compare") ? "subtract" : "compare");
			return true;
		case "minecraft:daylight_detector":
			Set(block, "inverted", Flag(block, "inverted") ? "false" : "true");
			return true;
		default:
			if (Wire(block))
			{
				bool flag3 = sides.Select((Vector3Int d, int i) => Value(block, names[i], "none")).All((string s) => s == "none");
				Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
				for (int num = 0; num < 4; num++)
				{
					dictionary[names[num]] = (flag3 ? "side" : "none");
				}
				dictionary["manual_dot"] = (flag3 ? "false" : "true");
				world.UpdatePlacedState(block, dictionary);
				return true;
			}
			return false;
		}
	}

	private bool Connects(MinecraftPlacedBlock b, Vector3Int direction)
	{
		if (b == null)
		{
			return false;
		}
		if (Wire(b))
		{
			return true;
		}
		if (Diode(b))
		{
			if (!(Direction(Value(b, "facing", "north")) == direction))
			{
				return Direction(Value(b, "facing", "north")) == -direction;
			}
			return true;
		}
		if (b.blockId == "minecraft:observer")
		{
			return Direction(Value(b, "facing", "south")) == direction;
		}
		if (!MinecraftSculk.IsSensor(b.blockId) && !(b.blockId == "minecraft:trapped_chest") && !Torch(b) && !(b.blockId == "minecraft:redstone_block") && !(b.blockId == "minecraft:lever") && !b.blockId.EndsWith("_button", StringComparison.Ordinal) && !b.blockId.EndsWith("pressure_plate", StringComparison.Ordinal) && !(b.blockId == "minecraft:detector_rail") && !(b.blockId == "minecraft:daylight_detector"))
		{
			return b.blockId == "minecraft:target";
		}
		return true;
	}

	private IEnumerable<Vector3Int> ConnectedWires(Vector3Int cell)
	{
		Vector3Int[] array = sides;
		foreach (Vector3Int vector3Int in array)
		{
			Vector3Int at = cell + vector3Int;
			MinecraftPlacedBlock b = world.BlockAt(at);
			if (Wire(b))
			{
				yield return at;
			}
			if (Conductor(b) && !Conductor(world.BlockAt(cell + Vector3Int.up)) && Wire(world.BlockAt(at + Vector3Int.up)))
			{
				yield return at + Vector3Int.up;
			}
			if (!Conductor(b) && Wire(world.BlockAt(at + Vector3Int.down)))
			{
				yield return at + Vector3Int.down;
			}
		}
	}

	private void UpdateWireShape(MinecraftPlacedBlock b)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(b.state);
		bool[] array = new bool[4];
		bool flag = false;
		for (int i = 0; i < 4; i++)
		{
			Vector3Int vector3Int = b.cell + sides[i];
			MinecraftPlacedBlock b2 = world.BlockAt(vector3Int);
			string text = "none";
			if (Connects(b2, sides[i]))
			{
				text = "side";
			}
			else if (Conductor(b2) && !Conductor(world.BlockAt(b.cell + Vector3Int.up)) && Wire(world.BlockAt(vector3Int + Vector3Int.up)))
			{
				text = "up";
			}
			else if (!Conductor(b2) && Wire(world.BlockAt(vector3Int + Vector3Int.down)))
			{
				text = "side";
			}
			array[i] = text != "none";
			flag |= array[i];
			dictionary[names[i]] = text;
		}
		if (flag || !Flag(b, "manual_dot"))
		{
			if (!array[0] && !array[2])
			{
				if (!array[1])
				{
					dictionary["east"] = "side";
				}
				if (!array[3])
				{
					dictionary["west"] = "side";
				}
			}
			if (!array[1] && !array[3])
			{
				if (!array[0])
				{
					dictionary["north"] = "side";
				}
				if (!array[2])
				{
					dictionary["south"] = "side";
				}
			}
		}
		world.UpdatePlacedState(b, dictionary);
	}

	private void RecomputeWires(MinecraftPlacedBlock[] blocks)
	{
		MinecraftPlacedBlock[] array = blocks.Where(Wire).ToArray();
		MinecraftPlacedBlock[] array2 = array;
		foreach (MinecraftPlacedBlock b in array2)
		{
			UpdateWireShape(b);
		}
		wirePower.Clear();
		Queue<Vector3Int> queue = new Queue<Vector3Int>();
		array2 = array;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock in array2)
		{
			int num = NeighborSignal(minecraftPlacedBlock.cell, includeWire: false);
			wirePower[minecraftPlacedBlock.cell] = num;
			if (num > 0)
			{
				queue.Enqueue(minecraftPlacedBlock.cell);
			}
		}
		while (queue.Count > 0)
		{
			Vector3Int vector3Int = queue.Dequeue();
			int num2 = wirePower[vector3Int] - 1;
			if (num2 <= 0)
			{
				continue;
			}
			foreach (Vector3Int item in ConnectedWires(vector3Int))
			{
				if (wirePower.TryGetValue(item, out var value) && num2 > value)
				{
					wirePower[item] = num2;
					queue.Enqueue(item);
				}
			}
		}
		array2 = array;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock2 in array2)
		{
			Set(minecraftPlacedBlock2, "power", wirePower[minecraftPlacedBlock2.cell].ToString());
		}
	}

	private int SideInput(MinecraftPlacedBlock b, bool diodesOnly)
	{
		Vector3Int vector3Int = Direction(Value(b, "facing", "north"));
		Vector3Int vector3Int2 = new Vector3Int(vector3Int.z, 0, -vector3Int.x);
		int num = 0;
		Vector3Int[] array = new Vector3Int[2]
		{
			vector3Int2,
			-vector3Int2
		};
		foreach (Vector3Int vector3Int3 in array)
		{
			MinecraftPlacedBlock b2 = world.BlockAt(b.cell + vector3Int3);
			if (!diodesOnly || Diode(b2))
			{
				num = Mathf.Max(num, Output(b2, -vector3Int3, strong: false, includeWire: true));
			}
		}
		return num;
	}

	private int Input(MinecraftPlacedBlock b)
	{
		Vector3Int vector3Int = Direction(Value(b, "facing", "north"));
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(b.cell + vector3Int);
		int num = SignalFrom(b.cell + vector3Int, -vector3Int);
		if (b.blockId == "minecraft:comparator")
		{
			int num2 = Analog(minecraftPlacedBlock, -vector3Int);
			if (num2 >= 0)
			{
				return num2;
			}
			if (num < 15 && Conductor(minecraftPlacedBlock))
			{
				num2 = Analog(world.BlockAt(b.cell + vector3Int * 2), -vector3Int);
				int num3 = GetComponent<MinecraftItemFrames>()?.AnalogSignal(b.cell + vector3Int * 2, vector3Int) ?? 0;
				if (num2 >= 0 || num3 > 0)
				{
					return Mathf.Max(num2, num3);
				}
			}
		}
		return num;
	}

	private int Analog(MinecraftPlacedBlock block, Vector3Int? towards = null)
	{
		if (block == null)
		{
			return -1;
		}
		if (block.blockId == "minecraft:cake")
		{
			return (7 - Number(block, "bites")) * 2;
		}
		if (block.blockId == "minecraft:candle_cake" || block.blockId.EndsWith("_candle_cake", StringComparison.Ordinal))
		{
			return 14;
		}
		if (block.blockId == "minecraft:creaking_heart")
		{
			return GetComponent<MinecraftEntityWorld>()?.CreakingHeartOutput(block) ?? 0;
		}
		if (MinecraftCopperStatueModels.Supports(block.blockId))
		{
			return Array.IndexOf(new string[4] { "standing", "sitting", "running", "star" }, Value(block, "copper_golem_pose", "standing")) + 1;
		}
		if (MinecraftCommandBlockEntities.IsCommandBlock(block.blockId))
		{
			return GetComponent<MinecraftCommandBlockEntities>()?.ComparatorOutput(block) ?? 0;
		}
		if (MinecraftSculk.IsSensor(block.blockId))
		{
			return GetComponent<MinecraftSculk>()?.ComparatorOutput(block) ?? 0;
		}
		if (block.state.ContainsKey("analog_output"))
		{
			return Number(block, "analog_output");
		}
		MinecraftContainers.Kind kind = MinecraftContainers.GetKind(block.blockId);
		if (kind != MinecraftContainers.Kind.None && kind != MinecraftContainers.Kind.EnderChest)
		{
			return GetComponent<MinecraftContainers>()?.ComparatorOutput(block, towards) ?? (-1);
		}
		return -1;
	}

	private int ComparatorOutput(MinecraftPlacedBlock b)
	{
		int num = Input(b);
		int num2 = SideInput(b, diodesOnly: false);
		if (num >= num2)
		{
			if (!(Value(b, "mode", "compare") == "subtract"))
			{
				return num;
			}
			return num - num2;
		}
		return 0;
	}

	private void Plate(MinecraftPlacedBlock b)
	{
		if (plateChecks.TryGetValue(b.cell, out var value) && value > ticks)
		{
			return;
		}
		int num = (Flag(b, "powered") ? 15 : Number(b, "power"));
		float num2 = 2.5f;
		Bounds bounds = new Bounds(b.transform.position + new Vector3(0.5f, 0.125f, 0.5f) * num2, new Vector3(0.875f, 0.25f, 0.875f) * num2);
		int num3 = 0;
		MinecraftPlayerController minecraftController = manager.minecraftController;
		if (!manager.isSpectator && minecraftController.Simulation != null)
		{
			DBox bounds2 = minecraftController.Simulation.Bounds;
			if (bounds.Intersects(new Bounds(minecraftController.ToWorld((bounds2.min + bounds2.max) * 0.5), minecraftController.ToWorld(bounds2.max - bounds2.min))))
			{
				num3++;
			}
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && item.BodyBounds.Intersects(bounds))
			{
				num3++;
			}
		}
		bool flag = b.blockId == "minecraft:stone_pressure_plate" || b.blockId == "minecraft:polished_blackstone_pressure_plate";
		if (!flag)
		{
			foreach (MinecraftDroppedItem item2 in MinecraftDroppedItem.All)
			{
				if (item2 != null && item2.gameObject.activeInHierarchy && bounds.Contains(item2.transform.position))
				{
					num3++;
				}
			}
		}
		if (b.blockId == "minecraft:heavy_weighted_pressure_plate")
		{
			Set(b, "power", Mathf.CeilToInt((float)Mathf.Min(num3, 150) / 10f).ToString());
		}
		else if (b.blockId == "minecraft:light_weighted_pressure_plate")
		{
			Set(b, "power", Mathf.Min(15, num3).ToString());
		}
		else
		{
			Set(b, "powered", (num3 > 0) ? "true" : "false");
		}
		int num4 = (Flag(b, "powered") ? 15 : Number(b, "power"));
		if (num4 > 0)
		{
			plateChecks[b.cell] = ticks + (b.blockId.Contains("weighted") ? 10 : 20);
		}
		else
		{
			plateChecks.Remove(b.cell);
		}
		if (num == 0 != (num4 == 0))
		{
			MinecraftAudio.PlayAt(flag ? ("block.stone_pressure_plate.click_" + ((num4 > 0) ? "on" : "off")) : (b.blockId.Contains("weighted") ? ("block.metal_pressure_plate.click_" + ((num4 > 0) ? "on" : "off")) : ("block.wooden_pressure_plate.click_" + ((num4 > 0) ? "on" : "off"))), b.transform.position, 0.3f, (num4 > 0) ? 0.6f : 0.5f);
		}
	}

	public void Tick()
	{
		if (!active || manager.WorldPaused || !manager.isMinecraftMode)
		{
			return;
		}
		ticks++;
		dueWork.Clear();
		if (pending.Count > 0)
		{
			foreach (KeyValuePair<Vector3Int, Pending> item in pending)
			{
				if (item.Value.due <= ticks)
				{
					dueWork.Add(new DueWork
					{
						cell = item.Key,
						task = item.Value,
						order = dueWork.Count
					});
				}
			}
			if (dueWork.Count > 1)
			{
				dueWork.Sort(DueOrder);
			}
		}
		foreach (DueWork item2 in dueWork)
		{
			pending.Remove(item2.cell);
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(item2.cell);
			Pending task = item2.task;
			if (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId != task.id || (minecraftPlacedBlock.blockId == "minecraft:repeater" && SideInput(minecraftPlacedBlock, diodesOnly: true) > 0))
			{
				continue;
			}
			if (Torch(minecraftPlacedBlock))
			{
				bool flag = SignalFrom(minecraftPlacedBlock.cell + Attached(minecraftPlacedBlock), -Attached(minecraftPlacedBlock)) <= 0 && (!burntUntil.TryGetValue(minecraftPlacedBlock.cell, out var value) || ticks >= value);
				if (!flag && Flag(minecraftPlacedBlock, "lit"))
				{
					if (!torchToggles.TryGetValue(minecraftPlacedBlock.cell, out var value2))
					{
						value2 = (torchToggles[minecraftPlacedBlock.cell] = new Queue<int>());
					}
					value2.Enqueue(ticks);
					while (value2.Count > 0 && ticks - value2.Peek() > 60)
					{
						value2.Dequeue();
					}
					if (value2.Count >= 8)
					{
						burntUntil[minecraftPlacedBlock.cell] = ticks + 160;
					}
				}
				Set(minecraftPlacedBlock, "lit", flag ? "true" : "false");
			}
			else if (minecraftPlacedBlock.blockId == "minecraft:comparator")
			{
				int num = ComparatorOutput(minecraftPlacedBlock);
				Set(minecraftPlacedBlock, "output", num.ToString());
				Set(minecraftPlacedBlock, "powered", (num > 0) ? "true" : "false");
			}
			else
			{
				Set(minecraftPlacedBlock, task.key, task.value);
				if (minecraftPlacedBlock.blockId == "minecraft:observer" && task.value == "true")
				{
					Schedule(minecraftPlacedBlock, "powered", "false", 2);
				}
				if (minecraftPlacedBlock.blockId == "minecraft:repeater" && task.value == "true" && Input(minecraftPlacedBlock) == 0)
				{
					Schedule(minecraftPlacedBlock, "powered", "false", Number(minecraftPlacedBlock, "delay", 1) * 2);
				}
			}
		}
		if (componentsChanged)
		{
			componentSnapshot = components.Values.ToArray();
			componentsChanged = false;
		}
		MinecraftPlacedBlock[] array = componentSnapshot;
		LastEvaluatedBlocks = array.Length;
		MinecraftPlacedBlock[] array2 = array;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock2 in array2)
		{
			if (minecraftPlacedBlock2 != null && world.BlockAt(minecraftPlacedBlock2.cell) == minecraftPlacedBlock2 && minecraftPlacedBlock2.blockId.EndsWith("pressure_plate", StringComparison.Ordinal))
			{
				Plate(minecraftPlacedBlock2);
			}
		}
		if (dirty)
		{
			dirty = false;
			RecomputeWires(array);
		}
		array2 = array;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock3 in array2)
		{
			if (minecraftPlacedBlock3 == null || world.BlockAt(minecraftPlacedBlock3.cell) != minecraftPlacedBlock3)
			{
				continue;
			}
			string blockId = minecraftPlacedBlock3.blockId;
			if (Torch(minecraftPlacedBlock3))
			{
				bool flag2 = SignalFrom(minecraftPlacedBlock3.cell + Attached(minecraftPlacedBlock3), -Attached(minecraftPlacedBlock3)) == 0 && (!burntUntil.TryGetValue(minecraftPlacedBlock3.cell, out var value3) || ticks >= value3);
				if (flag2 != Flag(minecraftPlacedBlock3, "lit"))
				{
					Schedule(minecraftPlacedBlock3, "lit", flag2 ? "true" : "false", 2);
				}
				continue;
			}
			switch (blockId)
			{
			case "minecraft:repeater":
			{
				bool flag3 = SideInput(minecraftPlacedBlock3, diodesOnly: true) > 0;
				Set(minecraftPlacedBlock3, "locked", flag3 ? "true" : "false");
				bool flag4 = Input(minecraftPlacedBlock3) > 0;
				if (!flag3 && flag4 != Flag(minecraftPlacedBlock3, "powered"))
				{
					Schedule(minecraftPlacedBlock3, "powered", flag4 ? "true" : "false", Number(minecraftPlacedBlock3, "delay", 1) * 2);
				}
				continue;
			}
			case "minecraft:comparator":
			{
				int num2 = ComparatorOutput(minecraftPlacedBlock3);
				if (num2 != Number(minecraftPlacedBlock3, "output") || Flag(minecraftPlacedBlock3, "powered") != num2 > 0)
				{
					Schedule(minecraftPlacedBlock3, "output", num2.ToString(), 2);
				}
				continue;
			}
			case "minecraft:redstone_lamp":
				if (GetSignal(minecraftPlacedBlock3.cell) > 0)
				{
					pending.Remove(minecraftPlacedBlock3.cell);
					Set(minecraftPlacedBlock3, "lit", "true");
				}
				else if (Flag(minecraftPlacedBlock3, "lit"))
				{
					Schedule(minecraftPlacedBlock3, "lit", "false", 4);
				}
				continue;
			case "minecraft:tnt":
				if (GetSignal(minecraftPlacedBlock3.cell) > 0)
				{
					MinecraftExplosives.PrimeBlock(minecraftPlacedBlock3);
					continue;
				}
				break;
			}
			switch (blockId)
			{
			case "minecraft:piston":
			case "minecraft:sticky_piston":
				GetComponent<MinecraftPistons>()?.ApplyPower(minecraftPlacedBlock3, HasPistonSignal(minecraftPlacedBlock3));
				break;
			default:
				if (!MinecraftMobHeads.Supports(blockId))
				{
					if (MinecraftPairedBlocks.IsInteractive(blockId))
					{
						bool flag5 = GetSignal(minecraftPlacedBlock3.cell) > 0;
						MinecraftPairedBlocks component = GetComponent<MinecraftPairedBlocks>();
						MinecraftPlacedBlock minecraftPlacedBlock4 = (MinecraftPairedBlocks.IsDoor(blockId) ? component.OtherHalf(minecraftPlacedBlock3) : null);
						if (minecraftPlacedBlock4 != null)
						{
							flag5 |= GetSignal(minecraftPlacedBlock4.cell) > 0;
						}
						component.ApplyPower(minecraftPlacedBlock3, flag5);
					}
					break;
				}
				goto case "minecraft:note_block";
			case "minecraft:note_block":
			{
				bool flag6 = GetSignal(minecraftPlacedBlock3.cell) > 0;
				if (flag6 != Flag(minecraftPlacedBlock3, "powered"))
				{
					if (flag6 && blockId == "minecraft:note_block")
					{
						MinecraftMobHeads.PlayNote(minecraftPlacedBlock3);
					}
					Set(minecraftPlacedBlock3, "powered", flag6 ? "true" : "false");
				}
				break;
			}
			}
		}
	}
}
