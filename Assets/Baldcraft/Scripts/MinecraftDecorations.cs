using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class MinecraftDecorations : MonoBehaviour
{
	public sealed class RingState
	{
		public int ticks;

		public Vector3Int direction;

		public bool shaking;
	}

	private readonly Dictionary<Vector3Int, RingState> bells = new Dictionary<Vector3Int, RingState>();

	private readonly HashSet<Vector3Int> dirty = new HashSet<Vector3Int>();

	private readonly Dictionary<Vector3Int, MinecraftPlacedBlock> decorations = new Dictionary<Vector3Int, MinecraftPlacedBlock>();

	private MinecraftPlacedBlock[] decorated = new MinecraftPlacedBlock[0];

	private bool indexChanged;

	private static readonly Vector3Int[] six = new Vector3Int[6]
	{
		Vector3Int.up,
		Vector3Int.down,
		Vector3Int.left,
		Vector3Int.right,
		Vector3Int.back,
		Vector3Int.forward
	};

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private bool active;

	private bool subscribed;

	private int ticks;

	public event Action<Vector3> BellRung;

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

	public void EnterMode()
	{
		Resolve();
		active = true;
		decorations.Clear();
		indexChanged = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			Changed(placedBlock.cell);
		}
	}

	public void ExitMode()
	{
		active = false;
	}

	private void Changed(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && IsDecoration(minecraftPlacedBlock.blockId))
		{
			if (!decorations.TryGetValue(cell, out var value) || value != minecraftPlacedBlock)
			{
				decorations[cell] = minecraftPlacedBlock;
				indexChanged = true;
			}
		}
		else if (decorations.Remove(cell))
		{
			indexChanged = true;
		}
		dirty.Add(cell);
		Vector3Int[] array = six;
		foreach (Vector3Int vector3Int in array)
		{
			dirty.Add(cell + vector3Int);
		}
	}

	public static bool IsTorch(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:redstone_wall_torch";
		case "minecraft:torch":
		case "minecraft:wall_torch":
		case "minecraft:soul_torch":
		case "minecraft:soul_wall_torch":
		case "minecraft:copper_torch":
		case "minecraft:copper_wall_torch":
		case "minecraft:redstone_torch":
			return true;
		}
	}

	public static bool IsDecoration(string id)
	{
		if (id == null)
		{
			return false;
		}
		if (!(id == "minecraft:bell") && !IsTorch(id) && !(id == "minecraft:lever") && !(id == "minecraft:ladder") && !id.EndsWith("_button", StringComparison.Ordinal) && !id.EndsWith("_pressure_plate", StringComparison.Ordinal) && !id.EndsWith("_carpet", StringComparison.Ordinal) && !(id == "minecraft:cake") && !id.EndsWith("_candle_cake", StringComparison.Ordinal) && !(id == "minecraft:candle_cake"))
		{
			return MinecraftBlockWorld.IsNetherVine(id);
		}
		return true;
	}

	private static string Value(Dictionary<string, string> state, string key, string fallback)
	{
		return MinecraftBlockConnections.Value(state, key, fallback);
	}

	private static string Name(Vector3Int d)
	{
		if (d.x <= 0)
		{
			if (d.x >= 0)
			{
				if (d.z <= 0)
				{
					if (d.z >= 0)
					{
						if (d.y <= 0)
						{
							return "down";
						}
						return "up";
					}
					return "north";
				}
				return "south";
			}
			return "west";
		}
		return "east";
	}

	public static bool Support(MinecraftBlockWorld world, Vector3Int cell, Vector3Int toward, bool center)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + toward);
		Vector3Int vector3Int = -toward;
		if (minecraftPlacedBlock != null)
		{
			if (center && vector3Int == Vector3Int.down && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "unstable_bottom_center"))
			{
				return false;
			}
			if (minecraftPlacedBlock.blockId == "minecraft:soul_sand")
			{
				return true;
			}
			if (!center)
			{
				return MinecraftBlockConnections.IsFaceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, vector3Int);
			}
			return MinecraftBlockConnections.IsCenterSupported(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, vector3Int);
		}
		float num = 2.5f;
		Vector3 vector = toward;
		Vector3 vector2 = MinecraftBlockWorld.CellOrigin(cell) + (Vector3.one * 0.5f + vector * 0.5f) * num;
		Vector3 vector3 = ((toward.x != 0) ? Vector3.forward : Vector3.right);
		Vector3 vector4 = ((toward.y == 0) ? Vector3.up : Vector3.forward);
		float num2 = (center ? 0.0625f : 0.49f);
		bool queriesHitBackfaces = Physics.queriesHitBackfaces;
		try
		{
			Physics.queriesHitBackfaces = true;
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					bool flag = false;
					RaycastHit[] array = Physics.RaycastAll(vector2 + (vector3 * i + vector4 * j) * (num2 * num) - vector * 0.03f, vector, 0.06f, -1, QueryTriggerInteraction.Ignore);
					for (int k = 0; k < array.Length; k++)
					{
						RaycastHit raycastHit = array[k];
						if (raycastHit.collider.GetComponentInParent<MinecraftPlacedBlock>() == null && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null && raycastHit.collider.GetComponentInParent<PlayerScript>() == null && raycastHit.collider.GetComponentInParent<MinecraftBodyProxy>() == null)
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
		finally
		{
			Physics.queriesHitBackfaces = queriesHitBackfaces;
		}
	}

	public static bool CanSurvive(MinecraftBlockWorld world, Vector3Int cell, string id, Dictionary<string, string> state)
	{
		if (!IsDecoration(id))
		{
			return true;
		}
		Vector3Int vector3Int = MinecraftBlockConnections.Facing(Value(state, "facing", "north"));
		if (IsTorch(id))
		{
			return Support(world, cell, id.EndsWith("wall_torch", StringComparison.Ordinal) ? (-vector3Int) : Vector3Int.down, !id.EndsWith("wall_torch", StringComparison.Ordinal));
		}
		if (id == "minecraft:lever" || id.EndsWith("_button", StringComparison.Ordinal))
		{
			string text = Value(state, "face", "wall");
			return Support(world, cell, (text == "floor") ? Vector3Int.down : ((text == "ceiling") ? Vector3Int.up : (-vector3Int)), center: false);
		}
		if (id == "minecraft:ladder")
		{
			return Support(world, cell, -vector3Int, center: false);
		}
		if (MinecraftBlockWorld.IsNetherVine(id))
		{
			Vector3Int vector3Int2 = (id.StartsWith("minecraft:twisting", StringComparison.Ordinal) ? Vector3Int.down : Vector3Int.up);
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + vector3Int2);
			if (!(minecraftPlacedBlock != null) || !(minecraftPlacedBlock.blockId.Replace("_plant", "") == id.Replace("_plant", "")))
			{
				return Support(world, cell, vector3Int2, center: false);
			}
			return true;
		}
		if (id != "minecraft:bell")
		{
			return Support(world, cell, Vector3Int.down, id.EndsWith("_pressure_plate", StringComparison.Ordinal));
		}
		string text2 = Value(state, "attachment", "floor");
		if (text2 == "double_wall")
		{
			if (!Support(world, cell, vector3Int, center: false))
			{
				return Support(world, cell, -vector3Int, center: false);
			}
			return true;
		}
		return Support(world, cell, (text2 == "floor") ? Vector3Int.down : ((text2 == "ceiling") ? Vector3Int.up : vector3Int), text2 == "ceiling");
	}

	public static Dictionary<string, string> ResolveBellPlacement(MinecraftBlockWorld world, Vector3Int cell, Vector3 hitNormal, string horizontalFacing)
	{
		Vector3Int vector3Int = ((!(Mathf.Abs(hitNormal.y) > 0.5f)) ? ((!(Mathf.Abs(hitNormal.x) > 0.5f)) ? ((hitNormal.z > 0f) ? Vector3Int.forward : Vector3Int.back) : ((hitNormal.x > 0f) ? Vector3Int.right : Vector3Int.left)) : ((hitNormal.y > 0f) ? Vector3Int.up : Vector3Int.down));
		Dictionary<string, string> dictionary = MinecraftBlockCatalog.State("minecraft:bell");
		dictionary["facing"] = horizontalFacing;
		if (vector3Int.y != 0)
		{
			dictionary["attachment"] = ((vector3Int.y < 0) ? "ceiling" : "floor");
			if (!CanSurvive(world, cell, "minecraft:bell", dictionary))
			{
				return null;
			}
			return dictionary;
		}
		dictionary["facing"] = Name(-vector3Int);
		dictionary["attachment"] = ((Support(world, cell, vector3Int, center: false) && Support(world, cell, -vector3Int, center: false)) ? "double_wall" : "single_wall");
		if (CanSurvive(world, cell, "minecraft:bell", dictionary))
		{
			return dictionary;
		}
		dictionary["attachment"] = (Support(world, cell, Vector3Int.down, center: false) ? "floor" : "ceiling");
		if (!CanSurvive(world, cell, "minecraft:bell", dictionary))
		{
			return null;
		}
		return dictionary;
	}

	public static bool ProperBellHit(Dictionary<string, string> state, Vector3 normal, double height)
	{
		if ((double)Math.Abs(normal.y) > 0.5 || height > 0.8123999834060669)
		{
			return false;
		}
		bool flag = (double)Math.Abs(normal.x) > 0.5;
		bool flag2 = Math.Abs(MinecraftBlockConnections.Facing(Value(state, "facing", "north")).x) > 0;
		string text = Value(state, "attachment", "floor");
		if (!(text == "ceiling") && !(text == "floor"))
		{
			return flag != flag2;
		}
		if (!(text == "ceiling"))
		{
			return flag == flag2;
		}
		return true;
	}

	public bool TryUse()
	{
		Resolve();
		if (!active || manager.InputBlocked || manager.isSpectator)
		{
			return false;
		}
		MinecraftInventory component = GetComponent<MinecraftInventory>();
		if (manager.minecraftController.isSneaking && (!component.Held.IsEmpty || !component.Offhand.IsEmpty))
		{
			return false;
		}
		MinecraftBlockWorld.Target target = world.FindTarget();
		if (target == null || target.placed == null || target.placed.blockId != "minecraft:bell")
		{
			return false;
		}
		if (!ProjectileHit(target.placed, target.point, target.normal))
		{
			return false;
		}
		manager.minecraftController.TriggerSwing();
		return true;
	}

	public bool ProjectileHit(MinecraftPlacedBlock block, Vector3 point, Vector3 normal)
	{
		if (block == null || block.blockId != "minecraft:bell" || !ProperBellHit(block.state, normal, point.y / 2.5f - (float)block.cell.y))
		{
			return false;
		}
		Vector3Int value = ((!((double)Mathf.Abs(normal.x) > 0.5)) ? ((normal.z > 0f) ? Vector3Int.forward : Vector3Int.back) : ((normal.x > 0f) ? Vector3Int.right : Vector3Int.left));
		return Ring(block, value);
	}

	public bool Ring(MinecraftPlacedBlock block, Vector3Int? direction = null)
	{
		Resolve();
		if (!active || !manager.isMinecraftMode || block == null || block.blockId != "minecraft:bell" || world.BlockAt(block.cell) != block)
		{
			return false;
		}
		if (!bells.TryGetValue(block.cell, out var value))
		{
			value = (bells[block.cell] = new RingState());
		}
		value.direction = direction ?? MinecraftBlockConnections.Facing(Value(block.state, "facing", "north"));
		value.ticks = 0;
		value.shaking = true;
		MinecraftAudio.PlayAt("block.bell.use", block.transform.position, 2f);
		this.BellRung?.Invoke(block.transform.position + Vector3.one * 2.5f / 2f);
		RenderBell(block, value);
		return true;
	}

	public RingState GetRing(Vector3Int cell)
	{
		if (!bells.TryGetValue(cell, out var value))
		{
			return null;
		}
		return value;
	}

	public void ApplyPower(MinecraftPlacedBlock block, bool powered)
	{
		if (!(block == null) && !(block.blockId != "minecraft:bell") && Value(block.state, "powered", "false") == "true" != powered)
		{
			if (powered)
			{
				Ring(block);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
			dictionary["powered"] = (powered ? "true" : "false");
			world.UpdatePlacedState(block, dictionary);
		}
	}

	public void Tick()
	{
		Resolve();
		if (!active || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		Vector3Int[] array = dirty.ToArray();
		dirty.Clear();
		Vector3Int[] array2 = array;
		foreach (Vector3Int cell in array2)
		{
			UpdateSupport(cell);
		}
		KeyValuePair<Vector3Int, RingState>[] array3 = bells.ToArray();
		for (int i = 0; i < array3.Length; i++)
		{
			KeyValuePair<Vector3Int, RingState> keyValuePair = array3[i];
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(keyValuePair.Key);
			if (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId != "minecraft:bell")
			{
				bells.Remove(keyValuePair.Key);
				continue;
			}
			if (keyValuePair.Value.shaking && ++keyValuePair.Value.ticks >= 50)
			{
				keyValuePair.Value.shaking = false;
				keyValuePair.Value.ticks = 0;
			}
			RenderBell(minecraftPlacedBlock, keyValuePair.Value);
		}
		if (indexChanged)
		{
			decorated = decorations.Values.ToArray();
			indexChanged = false;
		}
		MinecraftRedstoneWorld component = GetComponent<MinecraftRedstoneWorld>();
		MinecraftPlacedBlock[] array4 = decorated;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock2 in array4)
		{
			if (!(minecraftPlacedBlock2 == null) && !(world.BlockAt(minecraftPlacedBlock2.cell) != minecraftPlacedBlock2))
			{
				if (minecraftPlacedBlock2.blockId == "minecraft:bell" && component != null)
				{
					ApplyPower(minecraftPlacedBlock2, component.GetSignal(minecraftPlacedBlock2.cell) > 0);
				}
				if (IsTorch(minecraftPlacedBlock2.blockId))
				{
					minecraftPlacedBlock2.GetComponentInChildren<MinecraftTorchVisual>()?.Tick(ticks);
				}
			}
		}
	}

	private void UpdateSupport(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null || !IsDecoration(minecraftPlacedBlock.blockId))
		{
			return;
		}
		if (minecraftPlacedBlock.blockId == "minecraft:bell")
		{
			string text = Value(minecraftPlacedBlock.state, "attachment", "floor");
			Vector3Int vector3Int = MinecraftBlockConnections.Facing(Value(minecraftPlacedBlock.state, "facing", "north"));
			if (text == "double_wall" || text == "single_wall")
			{
				bool flag = Support(world, cell, vector3Int, center: false);
				bool flag2 = Support(world, cell, -vector3Int, center: false);
				Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
				if (flag && flag2)
				{
					dictionary["attachment"] = "double_wall";
				}
				else if (text == "double_wall" && (flag || flag2))
				{
					dictionary["attachment"] = "single_wall";
					dictionary["facing"] = Name(flag ? vector3Int : (-vector3Int));
				}
				if (flag || (text == "double_wall" && flag2))
				{
					world.UpdatePlacedState(minecraftPlacedBlock, dictionary);
					return;
				}
			}
		}
		if (CanSurvive(world, cell, minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
		{
			world.RefreshNetherVine(minecraftPlacedBlock);
			return;
		}
		List<MinecraftItemStack> drops = MinecraftBlockCatalog.GetDrops(minecraftPlacedBlock.blockId, new MinecraftItemStack(), minecraftPlacedBlock.state);
		Vector3 worldPosition = minecraftPlacedBlock.transform.position + Vector3.one * 2.5f / 2f;
		world.RemoveForPriming(minecraftPlacedBlock);
		if (!MinecraftCommandRules.GetBool("block_drops"))
		{
			return;
		}
		foreach (MinecraftItemStack item in drops)
		{
			MinecraftDroppedItem.SpawnAt(GetComponent<MinecraftInventory>(), item, worldPosition);
		}
	}

	private static void RenderBell(MinecraftPlacedBlock block, RingState state)
	{
		MinecraftBellVisual componentInChildren = block.GetComponentInChildren<MinecraftBellVisual>();
		if (componentInChildren != null)
		{
			componentInChildren.SetRing(state.shaking ? state.ticks : 0, state.shaking ? state.direction : Vector3Int.zero);
		}
	}

	public static void BuildVisual(MinecraftPlacedBlock block)
	{
		if (block.blockId == "minecraft:bell")
		{
			MinecraftBellVisual.Create(block);
		}
		else if (IsTorch(block.blockId))
		{
			MinecraftTorchVisual.Create(block);
		}
	}

	private static Bounds Box(float x, float y, float z, float X, float Y, float Z)
	{
		return new Bounds(new Vector3(x + X, y + Y, z + Z) / 32f, new Vector3(X - x, Y - y, Z - z) / 16f);
	}

	public static List<Bounds> BellCollision(Dictionary<string, string> state)
	{
		string text = Value(state, "attachment", "floor");
		Vector3Int vector3Int = MinecraftBlockConnections.Facing(Value(state, "facing", "north"));
		if (text == "floor")
		{
			return new List<Bounds> { (vector3Int.x == 0) ? Box(0f, 0f, 4f, 16f, 16f, 12f) : Box(4f, 0f, 0f, 12f, 16f, 16f) };
		}
		List<Bounds> list = new List<Bounds>
		{
			Box(5f, 6f, 5f, 11f, 13f, 11f),
			Box(4f, 4f, 4f, 12f, 6f, 12f)
		};
		if (text == "ceiling")
		{
			list.Add(Box(7f, 13f, 7f, 9f, 16f, 9f));
		}
		else if (text == "double_wall")
		{
			list.Add((vector3Int.x == 0) ? Box(7f, 13f, 0f, 9f, 15f, 16f) : Box(0f, 13f, 7f, 16f, 15f, 9f));
		}
		else
		{
			list.Add((vector3Int.x < 0) ? Box(0f, 13f, 7f, 13f, 15f, 9f) : ((vector3Int.x > 0) ? Box(3f, 13f, 7f, 16f, 15f, 9f) : ((vector3Int.z < 0) ? Box(7f, 13f, 0f, 9f, 15f, 13f) : Box(7f, 13f, 3f, 9f, 15f, 16f))));
		}
		return list;
	}
}
