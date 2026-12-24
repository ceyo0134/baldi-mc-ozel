using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftFluids : MonoBehaviour
{
	[Serializable]
	public sealed class Properties
	{
		public string id;

		public bool forceSolidOn;

		public bool forceSolidOff;

		public bool ignitedByLava;

		public bool dynamicShape;
	}

	[Serializable]
	private sealed class PropertyFile
	{
		public Properties[] blocks;
	}

	public struct Cell
	{
		public string kind;

		public int level;

		public bool Empty => kind == null;

		public bool Source
		{
			get
			{
				if (!Empty)
				{
					return level == 0;
				}
				return false;
			}
		}

		public bool Falling => level >= 8;

		public int Amount
		{
			get
			{
				if (!Empty)
				{
					if (!Source && !Falling)
					{
						return 8 - level;
					}
					return 8;
				}
				return 0;
			}
		}

		public float OwnHeight => (float)Amount / 9f;
	}

	private struct FaceQuery : IEquatable<FaceQuery>
	{
		public Vector3Int from;

		public Vector3Int to;

		public bool Equals(FaceQuery other)
		{
			if (from == other.from)
			{
				return to == other.to;
			}
			return false;
		}

		public override bool Equals(object other)
		{
			if (other is FaceQuery)
			{
				return Equals((FaceQuery)other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (from.GetHashCode() * 397) ^ to.GetHashCode();
		}
	}

	private static Dictionary<string, Properties> properties;

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private MinecraftPlayerController motor;

	private MinecraftPistons pistons;

	private readonly Dictionary<Vector3Int, int> scheduled = new Dictionary<Vector3Int, int>();

	private readonly Dictionary<Vector3Int, int> columns = new Dictionary<Vector3Int, int>();

	private readonly HashSet<Vector3Int> visuals = new HashSet<Vector3Int>();

	private readonly Dictionary<MinecraftNpcHealth, int> npcAir = new Dictionary<MinecraftNpcHealth, int>();

	private readonly Dictionary<Vector3Int, bool> nativeEmpty = new Dictionary<Vector3Int, bool>();

	private readonly Dictionary<FaceQuery, bool> nativeFaces = new Dictionary<FaceQuery, bool>();

	private readonly Dictionary<Collider, bool> nativeColliderKinds = new Dictionary<Collider, bool>();

	private readonly HashSet<Vector3Int> lavaCells = new HashSet<Vector3Int>();

	private readonly Dictionary<Vector3Int, int> lavaSections = new Dictionary<Vector3Int, int>();

	private readonly List<Vector3Int> visualWork = new List<Vector3Int>();

	private readonly List<Vector3Int> columnWork = new List<Vector3Int>();

	private readonly List<Vector3Int> scheduledWork = new List<Vector3Int>();

	private readonly List<MinecraftNpcHealth> npcWork = new List<MinecraftNpcHealth>();

	private Collider[] overlapBuffer = new Collider[32];

	private RaycastHit[] rayBuffer = new RaycastHit[32];

	private bool cachingNative;

	private static readonly Vector3Int[] horizontal = new Vector3Int[4]
	{
		Vector3Int.back,
		Vector3Int.right,
		Vector3Int.forward,
		Vector3Int.left
	};

	private static readonly Vector3Int[] six = new Vector3Int[6]
	{
		Vector3Int.up,
		Vector3Int.down,
		Vector3Int.back,
		Vector3Int.right,
		Vector3Int.forward,
		Vector3Int.left
	};

	private int ticks;

	private bool active;

	private bool subscribed;

	public int RandomTickSpeed = 3;

	public int FireSpreadRadius = 128;

	public bool EyesInBubbleColumn { get; private set; }

	public int NativePhysicsQueries { get; private set; }

	public int LastTickNativePhysicsQueries { get; private set; }

	public int NativeQueryCacheHits { get; private set; }

	public int LastTickNativeQueryCacheHits { get; private set; }

	public double LastTickMilliseconds { get; private set; }

	public int LavaSectionCount => lavaSections.Count;

	public int FluidCount
	{
		get
		{
			if (!(world != null))
			{
				return 0;
			}
			return world.PlacedBlocks.Count((MinecraftPlacedBlock b) => !At(b.cell).Empty);
		}
	}

	public static Properties Property(string id)
	{
		if (MinecraftFluids.properties == null)
		{
			MinecraftFluids.properties = new Dictionary<string, Properties>();
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/fluids26_3");
			if (textAsset != null)
			{
				Properties[] blocks = JsonUtility.FromJson<PropertyFile>(textAsset.text).blocks;
				foreach (Properties properties in blocks)
				{
					MinecraftFluids.properties[properties.id] = properties;
				}
			}
		}
		if (!MinecraftFluids.properties.TryGetValue(id, out var value))
		{
			return new Properties
			{
				id = id
			};
		}
		return value;
	}

	public static bool IsSourceSolid(string id, Dictionary<string, string> state = null)
	{
		Properties properties = Property(id);
		if (properties.forceSolidOn)
		{
			return true;
		}
		if (properties.forceSolidOff)
		{
			return false;
		}
		if (properties.dynamicShape)
		{
			return true;
		}
		List<Bounds> collisionBoxes = MinecraftBlockCatalog.GetCollisionBoxes(id, state);
		if (collisionBoxes.Count == 0)
		{
			return false;
		}
		Bounds bounds = collisionBoxes[0];
		for (int i = 1; i < collisionBoxes.Count; i++)
		{
			bounds.Encapsulate(collisionBoxes[i]);
		}
		if (!(((double)bounds.size.x + (double)bounds.size.y + (double)bounds.size.z) / 3.0 >= 35.0 / 48.0))
		{
			return bounds.size.y >= 1f;
		}
		return true;
	}

	public static bool IsFluid(string id)
	{
		if (!(id == "minecraft:water") && !(id == "minecraft:lava"))
		{
			return id == "minecraft:bubble_column";
		}
		return true;
	}

	public static int TickDelay(string kind)
	{
		if (!(kind == "minecraft:lava"))
		{
			return 5;
		}
		return 30;
	}

	public static int DropOff(string kind)
	{
		if (!(kind == "minecraft:lava"))
		{
			return 1;
		}
		return 2;
	}

	public static int SlopeDistance(string kind)
	{
		if (!(kind == "minecraft:lava"))
		{
			return 4;
		}
		return 2;
	}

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
		if (pistons == null)
		{
			pistons = GetComponent<MinecraftPistons>();
		}
		if (world != null && !subscribed)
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
		lavaCells.Clear();
		lavaSections.Clear();
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			if (!At(placedBlock.cell).Empty)
			{
				Changed(placedBlock.cell);
			}
		}
	}

	public void ExitMode()
	{
		active = false;
		EyesInBubbleColumn = false;
	}

	public Cell At(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = ((world != null) ? world.BlockAt(cell) : null);
		if (minecraftPlacedBlock == null)
		{
			return default(Cell);
		}
		if (pistons != null && pistons.IsMoving(minecraftPlacedBlock))
		{
			return default(Cell);
		}
		if (minecraftPlacedBlock.blockId == "minecraft:bubble_column")
		{
			Cell result = default(Cell);
			result.kind = "minecraft:water";
			result.level = 0;
			return result;
		}
		if (IsFluid(minecraftPlacedBlock.blockId))
		{
			int.TryParse(MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "level", "0"), out var result2);
			Cell result = default(Cell);
			result.kind = minecraftPlacedBlock.blockId;
			result.level = Mathf.Clamp(result2, 0, 15);
			return result;
		}
		if (MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "waterlogged") == "true")
		{
			Cell result = default(Cell);
			result.kind = "minecraft:water";
			result.level = 0;
			return result;
		}
		return default(Cell);
	}

	public float Height(Vector3Int cell)
	{
		Cell cell2 = At(cell);
		if (cell2.Empty || !(At(cell + Vector3Int.up).kind == cell2.kind))
		{
			return cell2.OwnHeight;
		}
		return 1f;
	}

	private void Changed(Vector3Int cell)
	{
		UpdateLavaIndex(cell);
		Schedule(cell);
		Vector3Int[] array = six;
		foreach (Vector3Int vector3Int in array)
		{
			Schedule(cell + vector3Int);
		}
		ScheduleColumn(cell);
		array = six;
		foreach (Vector3Int vector3Int2 in array)
		{
			ScheduleColumn(cell + vector3Int2);
		}
		for (int j = -1; j <= 1; j++)
		{
			for (int k = -1; k <= 1; k++)
			{
				visuals.Add(cell + new Vector3Int(j, 0, k));
				visuals.Add(cell + new Vector3Int(j, -1, k));
			}
		}
		visuals.Add(cell + Vector3Int.up);
	}

	private void UpdateLavaIndex(Vector3Int cell)
	{
		bool flag = world.BlockAt(cell)?.blockId == "minecraft:lava";
		Vector3Int key = new Vector3Int(cell.x >> 4, cell.y >> 4, cell.z >> 4);
		if (flag && lavaCells.Add(cell))
		{
			lavaSections.TryGetValue(key, out var value);
			lavaSections[key] = value + 1;
		}
		else if (!flag && lavaCells.Remove(cell))
		{
			int num = lavaSections[key] - 1;
			if (num == 0)
			{
				lavaSections.Remove(key);
			}
			else
			{
				lavaSections[key] = num;
			}
		}
	}

	private void Schedule(Vector3Int cell, int delay = -1)
	{
		Cell cell2 = At(cell);
		if (!cell2.Empty)
		{
			int num = ticks + ((delay < 0) ? TickDelay(cell2.kind) : delay);
			if (!scheduled.TryGetValue(cell, out var value) || num < value)
			{
				scheduled[cell] = num;
			}
		}
	}

	private bool InWorld(Vector3Int cell)
	{
		if (cell.y >= -64 && cell.y < 320 && cell.x >= -30000000 && cell.x < 30000000 && cell.z >= -30000000)
		{
			return cell.z < 30000000;
		}
		return false;
	}

	private bool CanHold(Vector3Int cell, string kind)
	{
		if (!InWorld(cell))
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null)
		{
			return NativeCellEmpty(cell);
		}
		if (minecraftPlacedBlock.state.ContainsKey("waterlogged"))
		{
			if (kind == "minecraft:water" && MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "waterlogged") != "true")
			{
				return MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "type") != "double";
			}
			return false;
		}
		return MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "washed_away_by_fluids");
	}

	private bool Pass(Vector3Int from, Vector3Int to, string kind, bool rejectSource = true)
	{
		Cell cell = At(to);
		if (rejectSource && cell.kind == kind && cell.Source)
		{
			return false;
		}
		if (!CanHold(to, kind) && (!(cell.kind == kind) || cell.Source))
		{
			return false;
		}
		return WallPass(from, to);
	}

	private bool WallPass(Vector3Int from, Vector3Int to)
	{
		Vector3Int vector3Int = to - from;
		if (MinecraftBlockConnections.MergedFaceOccludes(world.BlockAt(from), world.BlockAt(to), vector3Int))
		{
			return false;
		}
		FaceQuery faceQuery = default(FaceQuery);
		faceQuery.from = from;
		faceQuery.to = to;
		FaceQuery key = faceQuery;
		if (cachingNative && nativeFaces.TryGetValue(key, out var value))
		{
			int nativeQueryCacheHits = NativeQueryCacheHits + 1;
			NativeQueryCacheHits = nativeQueryCacheHits;
			return value;
		}
		Vector3 origin = MinecraftBlockWorld.CellOrigin(from) + Vector3.one * 1.25f;
		int num;
		while (true)
		{
			int nativeQueryCacheHits = NativePhysicsQueries + 1;
			NativePhysicsQueries = nativeQueryCacheHits;
			num = Physics.RaycastNonAlloc(origin, vector3Int, rayBuffer, 2.5f, -1, QueryTriggerInteraction.Ignore);
			if (num < rayBuffer.Length)
			{
				break;
			}
			Array.Resize(ref rayBuffer, rayBuffer.Length * 2);
		}
		bool flag = true;
		for (int i = 0; i < num; i++)
		{
			if (IsNative(rayBuffer[i].collider))
			{
				flag = false;
				break;
			}
		}
		if (cachingNative)
		{
			nativeFaces[key] = flag;
		}
		return flag;
	}

	private bool IsNative(Collider collider)
	{
		if (cachingNative && nativeColliderKinds.TryGetValue(collider, out var value))
		{
			return value;
		}
		bool flag = collider.GetComponentInParent<MinecraftPlacedBlock>() == null && collider.GetComponentInParent<MinecraftNpcHealth>() == null && !motor.IsSelf(collider);
		if (cachingNative)
		{
			nativeColliderKinds[collider] = flag;
		}
		return flag;
	}

	private bool NativeCellEmpty(Vector3Int cell)
	{
		if (cachingNative && nativeEmpty.TryGetValue(cell, out var value))
		{
			int nativeQueryCacheHits = NativeQueryCacheHits + 1;
			NativeQueryCacheHits = nativeQueryCacheHits;
			return value;
		}
		float num = 2.5f;
		int num2;
		while (true)
		{
			int nativeQueryCacheHits = NativePhysicsQueries + 1;
			NativePhysicsQueries = nativeQueryCacheHits;
			num2 = Physics.OverlapBoxNonAlloc(MinecraftBlockWorld.CellOrigin(cell) + Vector3.one * (num * 0.5f), Vector3.one * (num * 0.499f), overlapBuffer, Quaternion.identity, -1, QueryTriggerInteraction.Ignore);
			if (num2 < overlapBuffer.Length)
			{
				break;
			}
			Array.Resize(ref overlapBuffer, overlapBuffer.Length * 2);
		}
		bool flag = true;
		for (int i = 0; i < num2; i++)
		{
			if (IsNative(overlapBuffer[i]))
			{
				flag = false;
				break;
			}
		}
		if (cachingNative)
		{
			nativeEmpty[cell] = flag;
		}
		return flag;
	}

	private bool Hole(Vector3Int cell, string kind)
	{
		Vector3Int vector3Int = cell + Vector3Int.down;
		if (WallPass(cell, vector3Int))
		{
			if (!(At(vector3Int).kind == kind))
			{
				return CanHold(vector3Int, kind);
			}
			return true;
		}
		return false;
	}

	private int Sources(Vector3Int cell, string kind)
	{
		return horizontal.Count(delegate(Vector3Int d)
		{
			Cell cell2 = At(cell + d);
			return cell2.kind == kind && cell2.Source;
		});
	}

	private Cell NewLiquid(Vector3Int cell, string kind)
	{
		int num = 0;
		int num2 = 0;
		Vector3Int[] array = horizontal;
		foreach (Vector3Int vector3Int in array)
		{
			Cell cell2 = At(cell + vector3Int);
			if (cell2.kind == kind && WallPass(cell, cell + vector3Int))
			{
				num = Math.Max(num, cell2.Amount);
				if (cell2.Source)
				{
					num2++;
				}
			}
		}
		bool @bool = MinecraftCommandRules.GetBool((kind == "minecraft:water") ? "water_source_conversion" : "lava_source_conversion");
		if (num2 >= 2 && @bool)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + Vector3Int.down);
			Cell cell3 = At(cell + Vector3Int.down);
			bool num3;
			if (!(minecraftPlacedBlock != null))
			{
				if (!NativeCellEmpty(cell + Vector3Int.down))
				{
					goto IL_0130;
				}
				num3 = !WallPass(cell, cell + Vector3Int.down);
			}
			else
			{
				num3 = IsSourceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state);
			}
			if (num3 || (cell3.kind == kind && cell3.Source))
			{
				goto IL_0130;
			}
		}
		Cell result;
		if (At(cell + Vector3Int.up).kind == kind && WallPass(cell, cell + Vector3Int.up))
		{
			result = default(Cell);
			result.kind = kind;
			result.level = 8;
			return result;
		}
		int num4 = num - DropOff(kind);
		if (num4 > 0)
		{
			result = default(Cell);
			result.kind = kind;
			result.level = 8 - num4;
			return result;
		}
		return default(Cell);
		IL_0130:
		result = default(Cell);
		result.kind = kind;
		result.level = 0;
		return result;
	}

	public void Tick()
	{
		if (!active || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		long timestamp = Stopwatch.GetTimestamp();
		int nativePhysicsQueries = NativePhysicsQueries;
		int nativeQueryCacheHits = NativeQueryCacheHits;
		nativeEmpty.Clear();
		nativeFaces.Clear();
		nativeColliderKinds.Clear();
		cachingNative = true;
		try
		{
			columnWork.Clear();
			if (columns.Count > 0)
			{
				foreach (KeyValuePair<Vector3Int, int> column in columns)
				{
					if (column.Value <= ticks)
					{
						columnWork.Add(column.Key);
					}
				}
			}
			foreach (Vector3Int item in columnWork)
			{
				columns.Remove(item);
				UpdateColumn(item);
			}
			scheduledWork.Clear();
			if (scheduled.Count > 0)
			{
				foreach (KeyValuePair<Vector3Int, int> item2 in scheduled)
				{
					if (item2.Value <= ticks)
					{
						scheduledWork.Add(item2.Key);
						if (scheduledWork.Count >= 65536)
						{
							break;
						}
					}
				}
			}
			foreach (Vector3Int item3 in scheduledWork)
			{
				scheduled.Remove(item3);
				Vector3Int vector3Int = item3;
				Cell fluid = At(vector3Int);
				if (fluid.Empty || MixLava(vector3Int))
				{
					continue;
				}
				if (!fluid.Source)
				{
					Cell cell = NewLiquid(vector3Int, fluid.kind);
					if (cell.Empty)
					{
						MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int);
						if (minecraftPlacedBlock != null && IsFluid(minecraftPlacedBlock.blockId))
						{
							world.RemoveForPriming(minecraftPlacedBlock);
						}
						continue;
					}
					if (cell.level != fluid.level)
					{
						int num = TickDelay(fluid.kind);
						if (fluid.kind == "minecraft:lava" && !fluid.Falling && !cell.Falling && cell.OwnHeight > fluid.OwnHeight && UnityEngine.Random.Range(0, 4) != 0)
						{
							num *= 4;
						}
						Set(vector3Int, cell, bucket: false);
						scheduled[vector3Int] = ticks + num;
						fluid = cell;
					}
				}
				Spread(vector3Int, fluid);
			}
			visualWork.Clear();
			foreach (Vector3Int visual in visuals)
			{
				visualWork.Add(visual);
			}
			visuals.Clear();
			bool flag = false;
			foreach (Vector3Int item4 in visualWork)
			{
				MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(item4);
				if (minecraftPlacedBlock2 != null && !At(item4).Empty)
				{
					MinecraftFluidVisual componentInChildren = minecraftPlacedBlock2.GetComponentInChildren<MinecraftFluidVisual>();
					if (componentInChildren != null)
					{
						flag |= componentInChildren.Refresh(this, syncPhysics: false);
					}
				}
			}
			if (flag)
			{
				Physics.SyncTransforms();
			}
			MinecraftFluidVisual.Animate(ticks);
			TickNpcs();
			RandomTicks();
		}
		finally
		{
			cachingNative = false;
			LastTickNativePhysicsQueries = NativePhysicsQueries - nativePhysicsQueries;
			LastTickNativeQueryCacheHits = NativeQueryCacheHits - nativeQueryCacheHits;
			LastTickMilliseconds = (double)(Stopwatch.GetTimestamp() - timestamp) * 1000.0 / (double)Stopwatch.Frequency;
		}
	}

	private void Spread(Vector3Int cell, Cell fluid)
	{
		Vector3Int vector3Int = cell + Vector3Int.down;
		if (Pass(cell, vector3Int, fluid.kind) && CanReplace(At(vector3Int), fluid.kind, Vector3Int.down))
		{
			Cell fluid2 = NewLiquid(vector3Int, fluid.kind);
			if (!fluid2.Empty && Set(vector3Int, fluid2, bucket: false))
			{
				if (Sources(cell, fluid.kind) >= 3)
				{
					SpreadSides(cell, fluid);
				}
				return;
			}
		}
		if (fluid.Source || !Hole(cell, fluid.kind))
		{
			SpreadSides(cell, fluid);
		}
	}

	private static bool CanReplace(Cell existing, string kind, Vector3Int direction)
	{
		if (existing.Empty)
		{
			return true;
		}
		if (existing.kind == kind)
		{
			return !existing.Source;
		}
		if (existing.kind == "minecraft:water")
		{
			return direction == Vector3Int.down;
		}
		if (kind == "minecraft:water")
		{
			return existing.OwnHeight >= 4f / 9f;
		}
		return false;
	}

	private void SpreadSides(Vector3Int cell, Cell fluid)
	{
		if (!fluid.Falling && fluid.Amount - DropOff(fluid.kind) <= 0)
		{
			return;
		}
		int num = 1000;
		List<KeyValuePair<Vector3Int, Cell>> list = new List<KeyValuePair<Vector3Int, Cell>>();
		Vector3Int[] array = horizontal;
		foreach (Vector3Int vector3Int in array)
		{
			Vector3Int vector3Int2 = cell + vector3Int;
			if (!Pass(cell, vector3Int2, fluid.kind))
			{
				continue;
			}
			Cell value = NewLiquid(vector3Int2, fluid.kind);
			if (value.Empty)
			{
				continue;
			}
			int num2 = ((!Hole(vector3Int2, fluid.kind)) ? Slope(vector3Int2, fluid.kind, 1, -vector3Int) : 0);
			if (num2 < num)
			{
				list.Clear();
			}
			if (num2 <= num)
			{
				if (CanReplace(At(vector3Int2), fluid.kind, vector3Int))
				{
					list.Add(new KeyValuePair<Vector3Int, Cell>(vector3Int2, value));
				}
				num = num2;
			}
		}
		foreach (KeyValuePair<Vector3Int, Cell> item in list)
		{
			Set(item.Key, item.Value, bucket: false);
		}
	}

	private int Slope(Vector3Int cell, string kind, int pass, Vector3Int from)
	{
		int num = 1000;
		Vector3Int[] array = horizontal;
		foreach (Vector3Int vector3Int in array)
		{
			if (vector3Int != from && Pass(cell, cell + vector3Int, kind))
			{
				if (Hole(cell + vector3Int, kind))
				{
					return pass;
				}
				if (pass < SlopeDistance(kind))
				{
					num = Math.Min(num, Slope(cell + vector3Int, kind, pass + 1, -vector3Int));
				}
			}
		}
		return num;
	}

	private bool Set(Vector3Int cell, Cell fluid, bool bucket)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		Cell cell2 = At(cell);
		if (fluid.kind == "minecraft:lava" && cell2.kind == "minecraft:water")
		{
			return Solidify(cell, "minecraft:stone");
		}
		if (fluid.kind == "minecraft:water" && cell2.kind == "minecraft:lava")
		{
			return Solidify(cell, cell2.Source ? "minecraft:obsidian" : "minecraft:cobblestone");
		}
		if (minecraftPlacedBlock != null && minecraftPlacedBlock.state.ContainsKey("waterlogged") && !IsFluid(minecraftPlacedBlock.blockId))
		{
			if (fluid.kind != "minecraft:water" || MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "type") == "double")
			{
				return false;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
			dictionary["waterlogged"] = "true";
			if (dictionary.ContainsKey("lit"))
			{
				dictionary["lit"] = "false";
			}
			return world.UpdatePlacedState(minecraftPlacedBlock, dictionary);
		}
		if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == fluid.kind)
		{
			if (cell2.level == fluid.level)
			{
				return true;
			}
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>(minecraftPlacedBlock.state);
			dictionary2["level"] = fluid.level.ToString();
			return world.UpdatePlacedState(minecraftPlacedBlock, dictionary2);
		}
		if (minecraftPlacedBlock != null)
		{
			if (!CanHold(cell, fluid.kind) && !bucket)
			{
				return false;
			}
			if (!IsFluid(minecraftPlacedBlock.blockId) && MinecraftCommandRules.GetBool("block_drops") && (fluid.kind == "minecraft:water" || bucket))
			{
				foreach (MinecraftItemStack drop in MinecraftBlockCatalog.GetDrops(minecraftPlacedBlock.blockId, new MinecraftItemStack(), minecraftPlacedBlock.state))
				{
					MinecraftDroppedItem.SpawnAt(GetComponent<MinecraftInventory>(), drop, minecraftPlacedBlock.transform.position);
				}
			}
			world.RemoveForPriming(minecraftPlacedBlock);
		}
		bool num = world.PlaceFromFalling(cell, fluid.kind, new Dictionary<string, string> { 
		{
			"level",
			fluid.level.ToString()
		} });
		if (num)
		{
			MixAround(cell);
		}
		return num;
	}

	private bool Solidify(Vector3Int cell, string block)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null)
		{
			world.RemoveForPriming(minecraftPlacedBlock);
		}
		bool num = world.PlaceFromFalling(cell, block);
		if (num)
		{
			MinecraftAudio.PlayAt("block.lava.extinguish", MinecraftBlockWorld.CellOrigin(cell));
		}
		return num;
	}

	private bool MixLava(Vector3Int cell)
	{
		Cell cell2 = At(cell);
		if (cell2.kind != "minecraft:lava")
		{
			return false;
		}
		foreach (Vector3Int item in horizontal.Concat(new Vector3Int[1] { Vector3Int.up }))
		{
			if (At(cell + item).kind == "minecraft:water")
			{
				return Solidify(cell, cell2.Source ? "minecraft:obsidian" : "minecraft:cobblestone");
			}
			if (world.BlockAt(cell + Vector3Int.down)?.blockId == "minecraft:soul_soil" && world.BlockAt(cell + item)?.blockId == "minecraft:blue_ice")
			{
				return Solidify(cell, "minecraft:basalt");
			}
		}
		return false;
	}

	private void MixAround(Vector3Int cell)
	{
		MixLava(cell);
		Vector3Int[] array = six;
		foreach (Vector3Int vector3Int in array)
		{
			MixLava(cell + vector3Int);
		}
	}

	public bool PlaceSource(Vector3Int cell, string kind)
	{
		Resolve();
		if (!active || !manager.isMinecraftMode || !IsFluid(kind) || !InWorld(cell))
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && !IsFluid(minecraftPlacedBlock.blockId) && !minecraftPlacedBlock.state.ContainsKey("waterlogged") && !MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId).replaceable)
		{
			return false;
		}
		if (minecraftPlacedBlock == null && !NativeCellEmpty(cell))
		{
			return false;
		}
		return Set(cell, new Cell
		{
			kind = kind,
			level = 0
		}, bucket: true);
	}

	public bool ScoopSource(Vector3Int cell, out string kind)
	{
		Resolve();
		kind = null;
		Cell cell2 = At(cell);
		if (!active || !cell2.Source)
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null)
		{
			return false;
		}
		kind = cell2.kind;
		if (IsFluid(minecraftPlacedBlock.blockId))
		{
			world.RemoveForPriming(minecraftPlacedBlock);
		}
		else
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
			dictionary["waterlogged"] = "false";
			world.UpdatePlacedState(minecraftPlacedBlock, dictionary);
		}
		return true;
	}

	public bool TryUseBucket(int slot)
	{
		Resolve();
		if (!active || manager.InputBlocked || manager.isSpectator || manager.isAdventure)
		{
			return false;
		}
		MinecraftInventory component = GetComponent<MinecraftInventory>();
		string id = component.GetSlot(slot).id;
		if (GetComponent<MinecraftBlockWorld>().TryPowderSnowBucket(slot))
		{
			return true;
		}
		bool flag = id == "minecraft:bucket";
		string kind = ((id == "minecraft:water_bucket") ? "minecraft:water" : ((id == "minecraft:lava_bucket") ? "minecraft:lava" : null));
		if (!flag && kind == null)
		{
			return false;
		}
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		float maxDistance = GetComponent<MinecraftBlockWorld>().EffectiveInteractionRange * 2.5f;
		foreach (RaycastHit item in from h in Physics.RaycastAll(ray, maxDistance, -1, QueryTriggerInteraction.Collide)
			orderby h.distance
			select h)
		{
			if (motor.IsSelf(item.collider) || item.collider.GetComponentInParent<MinecraftNpcHealth>() != null)
			{
				continue;
			}
			MinecraftPlacedBlock componentInParent = item.collider.GetComponentInParent<MinecraftPlacedBlock>();
			if (item.collider.isTrigger && componentInParent == null)
			{
				continue;
			}
			if (componentInParent != null && IsFluid(componentInParent.blockId))
			{
				if (flag && At(componentInParent.cell).Source)
				{
					if (!ScoopSource(componentInParent.cell, out kind))
					{
						return false;
					}
					FinishBucket(component, slot, (kind == "minecraft:water") ? "minecraft:water_bucket" : "minecraft:lava_bucket", pickup: true);
					MinecraftSculk.Emit(12, item.point, player: true);
					MinecraftAudio.PlayAt((kind == "minecraft:water") ? "item.bucket.fill" : "item.bucket.fill_lava", item.point);
					return true;
				}
				continue;
			}
			if (flag)
			{
				if (componentInParent != null && ScoopSource(componentInParent.cell, out kind))
				{
					FinishBucket(component, slot, "minecraft:water_bucket", pickup: true);
					MinecraftSculk.Emit(12, item.point, player: true);
					MinecraftAudio.PlayAt("item.bucket.fill", item.point);
					return true;
				}
				return false;
			}
			if (!(item.collider.GetComponent<MinecraftFluidVolume>() != null))
			{
				bool flag2 = componentInParent != null && kind == "minecraft:water" && componentInParent.state.ContainsKey("waterlogged") && MinecraftBlockConnections.Value(componentInParent.state, "waterlogged") != "true" && !MinecraftOptions.GetKey("sneak");
				Vector3 vector = MinecraftBlockWorld.FacingNormal(item.normal, ray);
				Vector3Int cell = (flag2 ? componentInParent.cell : ((componentInParent != null) ? (componentInParent.cell + Dominant(vector)) : MinecraftBlockWorld.WorldCell(item.point + vector * 0.01f)));
				if (!PlaceSource(cell, kind) && (!flag2 || !PlaceSource(componentInParent.cell + Dominant(vector), kind)))
				{
					return false;
				}
				FinishBucket(component, slot, "minecraft:bucket", pickup: false);
				MinecraftSculk.Emit(13, item.point, player: true);
				MinecraftAudio.PlayAt((kind == "minecraft:water") ? "item.bucket.empty" : "item.bucket.empty_lava", item.point);
				return true;
			}
		}
		return false;
	}

	private static Vector3Int Dominant(Vector3 normal)
	{
		if (!(Mathf.Abs(normal.y) > 0.5f))
		{
			if (!(Mathf.Abs(normal.x) > 0.5f))
			{
				if (!(normal.z > 0f))
				{
					return Vector3Int.back;
				}
				return Vector3Int.forward;
			}
			if (!(normal.x > 0f))
			{
				return Vector3Int.left;
			}
			return Vector3Int.right;
		}
		if (!(normal.y > 0f))
		{
			return Vector3Int.down;
		}
		return Vector3Int.up;
	}

	private void FinishBucket(MinecraftInventory inventory, int slot, string result, bool pickup)
	{
		if (manager.isCreative)
		{
			if (pickup && !inventory.slots.Any((MinecraftItemStack s) => s.id == result && !s.IsEmpty))
			{
				inventory.Add(new MinecraftItemStack(result));
			}
		}
		else
		{
			inventory.Remove(slot, 1);
			if (inventory.GetSlot(slot).IsEmpty)
			{
				inventory.SetSlot(slot, new MinecraftItemStack(result));
			}
			else
			{
				MinecraftItemStack stack = new MinecraftItemStack(result);
				if (inventory.Add(stack) > 0)
				{
					inventory.Drop(stack);
				}
			}
		}
		motor.TriggerSwing();
	}

	public Vector3 Flow(Vector3Int cell)
	{
		DVec dVec = FlowVector(cell);
		return new Vector3((float)dVec.x, (float)dVec.y, (float)dVec.z);
	}

	public DVec FlowVector(Vector3Int cell)
	{
		Cell cell2 = At(cell);
		if (cell2.Empty)
		{
			return default(DVec);
		}
		DVec v = default(DVec);
		Vector3Int[] array = horizontal;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3Int vector3Int = array[i];
			Cell cell3 = At(cell + vector3Int);
			if (!cell3.Empty && cell3.kind != cell2.kind)
			{
				continue;
			}
			float num = 0f;
			if (cell3.OwnHeight == 0f)
			{
				MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + vector3Int);
				if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "blocks_fluid_flow"))
				{
					Cell cell4 = At(cell + vector3Int + Vector3Int.down);
					if ((cell4.Empty || cell4.kind == cell2.kind) && cell4.OwnHeight > 0f)
					{
						num = cell2.OwnHeight - (cell4.OwnHeight - 8f / 9f);
					}
				}
			}
			else
			{
				num = cell2.OwnHeight - cell3.OwnHeight;
			}
			v.x += (float)vector3Int.x * num;
			v.z += (float)vector3Int.z * num;
		}
		if (cell2.Falling)
		{
			array = horizontal;
			foreach (Vector3Int vector3Int2 in array)
			{
				if (SolidSide(cell + vector3Int2, vector3Int2, cell2.kind) || SolidSide(cell + vector3Int2 + Vector3Int.up, vector3Int2, cell2.kind))
				{
					v = Normalize(v) + new DVec(0.0, -6.0, 0.0);
					break;
				}
			}
		}
		return Normalize(v);
	}

	private static DVec Normalize(DVec v)
	{
		double num = Math.Sqrt(v.LengthSquared);
		if (!(num < 9.999999747378752E-06))
		{
			return new DVec(v.x / num, v.y / num, v.z / num);
		}
		return default(DVec);
	}

	private bool SolidSide(Vector3Int cell, Vector3Int direction, string kind)
	{
		if (At(cell).kind == kind)
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (!(minecraftPlacedBlock != null))
		{
			return !NativeCellEmpty(cell);
		}
		if (minecraftPlacedBlock.blockId != "minecraft:ice" && minecraftPlacedBlock.blockId != "minecraft:frosted_ice")
		{
			return MinecraftBlockConnections.IsFaceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, direction);
		}
		return false;
	}

	public bool TouchingWater(DBox bounds)
	{
		if (!active)
		{
			return false;
		}
		for (int i = (int)Math.Floor(bounds.min.x); (double)i < Math.Ceiling(bounds.max.x); i++)
		{
			for (int j = (int)Math.Floor(bounds.min.y); (double)j < Math.Ceiling(bounds.max.y); j++)
			{
				for (int k = (int)Math.Floor(bounds.min.z); (double)k < Math.Ceiling(bounds.max.z); k++)
				{
					Vector3Int cell = new Vector3Int(i, j, k);
					if (At(cell).kind == "minecraft:water" && (double)((float)j + Height(cell)) > bounds.min.y + 0.001)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool IntersectsWaterSegment(DVec start, DVec delta)
	{
		if (!active)
		{
			return false;
		}
		DVec dVec = start + delta;
		for (int i = (int)Math.Floor(Math.Min(start.x, dVec.x)); (double)i <= Math.Floor(Math.Max(start.x, dVec.x)); i++)
		{
			for (int j = (int)Math.Floor(Math.Min(start.y, dVec.y)); (double)j <= Math.Floor(Math.Max(start.y, dVec.y)); j++)
			{
				for (int k = (int)Math.Floor(Math.Min(start.z, dVec.z)); (double)k <= Math.Floor(Math.Max(start.z, dVec.z)); k++)
				{
					Vector3Int cell = new Vector3Int(i, j, k);
					if (At(cell).kind != "minecraft:water")
					{
						continue;
					}
					DVec dVec2 = new DVec(i, j, k);
					DVec dVec3 = new DVec(i + 1, (float)j + Height(cell), k + 1);
					double num = 0.0;
					double num2 = 1.0;
					for (int l = 0; l < 3; l++)
					{
						if (!(num <= num2))
						{
							break;
						}
						double num3 = delta.Get(l);
						double num4 = start.Get(l);
						if (Math.Abs(num3) < 1E-12)
						{
							if (num4 < dVec2.Get(l) || num4 > dVec3.Get(l))
							{
								num = 2.0;
							}
						}
						else
						{
							double val = (dVec2.Get(l) - num4) / num3;
							double val2 = (dVec3.Get(l) - num4) / num3;
							num = Math.Max(num, Math.Min(val, val2));
							num2 = Math.Min(num2, Math.Max(val, val2));
						}
					}
					if (num <= num2)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void SamplePlayerEnvironment(MinecraftEnvironment environment)
	{
		EyesInBubbleColumn = false;
		if (!active || motor.Simulation == null)
		{
			return;
		}
		MinecraftPhysics simulation = motor.Simulation;
		DBox dBox = simulation.Bounds.Deflate(0.001);
		DVec sum = default(DVec);
		DVec sum2 = default(DVec);
		int num = 0;
		int num2 = 0;
		double num3 = 0.0;
		double num4 = 0.0;
		bool eyesInWater = false;
		double num5 = simulation.position.y + (double)simulation.EyeHeight;
		for (int i = (int)Math.Floor(dBox.min.x); (double)i < Math.Ceiling(dBox.max.x); i++)
		{
			for (int j = (int)Math.Floor(dBox.min.y); (double)j < Math.Ceiling(dBox.max.y); j++)
			{
				for (int k = (int)Math.Floor(dBox.min.z); (double)k < Math.Ceiling(dBox.max.z); k++)
				{
					Vector3Int vector3Int = new Vector3Int(i, j, k);
					Cell cell = At(vector3Int);
					if (cell.Empty)
					{
						continue;
					}
					double num6 = (float)j + Height(vector3Int);
					if (num6 < dBox.min.y)
					{
						continue;
					}
					DVec dVec = FlowVector(vector3Int);
					double val = Math.Max(0.0, num6 - simulation.position.y);
					if (cell.kind == "minecraft:water")
					{
						num3 = Math.Max(num3, val);
						sum += dVec * ((num3 < 0.4) ? num3 : 1.0);
						num++;
						MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int + Vector3Int.up);
						double num7 = ((cell.Source && minecraftPlacedBlock != null && MinecraftBlockConnections.IsFaceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, Vector3Int.down)) ? ((double)(j + 1)) : num6);
						if ((double)i == Math.Floor(simulation.position.x) && (double)k == Math.Floor(simulation.position.z) && num5 >= (double)j && num5 <= num7)
						{
							eyesInWater = true;
							if (world.BlockAt(vector3Int)?.blockId == "minecraft:bubble_column")
							{
								EyesInBubbleColumn = true;
							}
						}
						MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(vector3Int);
						if (minecraftPlacedBlock2 != null && minecraftPlacedBlock2.blockId == "minecraft:bubble_column" && !manager.isSpectator)
						{
							bool flag = BubbleSurface(vector3Int);
							simulation.velocity.y = BubbleVelocity(simulation.velocity.y, MinecraftBlockConnections.Value(minecraftPlacedBlock2.state, "drag", "true") == "true", flag);
							if (!flag)
							{
								simulation.fallDistance = 0.0;
							}
						}
					}
					else
					{
						num4 = Math.Max(num4, val);
						sum2 += dVec * ((num4 < 0.4) ? num4 : 1.0);
						num2++;
					}
				}
			}
		}
		if (num != 0 || num2 != 0)
		{
			environment.flow = Current(sum, num, 0.014, simulation.velocity) + Current(sum2, num2, 0.0023333333333333335, simulation.velocity);
			environment.fluid = ((num2 <= 0) ? FluidKind.Water : FluidKind.Lava);
			environment.fluidDepth = ((num2 > 0) ? num4 : num3);
			environment.eyesInWater = eyesInWater;
			Vector3Int cell2 = new Vector3Int((int)Math.Floor(simulation.position.x), (int)Math.Floor(simulation.position.y + 0.9), (int)Math.Floor(simulation.position.z));
			environment.waterAtSwimHeight = At(cell2).kind == "minecraft:water" && (double)((float)cell2.y + Height(cell2)) > simulation.position.y + 0.9;
		}
	}

	private static DVec Current(DVec sum, int count, double scale, DVec velocity)
	{
		if (count == 0 || sum.LengthSquared < 9.999999747378752E-06)
		{
			return default(DVec);
		}
		DVec dVec = sum * (1.0 / (double)count) * scale;
		double num = Math.Sqrt(dVec.LengthSquared);
		if (Math.Abs(velocity.x) < 0.003 && Math.Abs(velocity.z) < 0.003 && num < 0.0045000000000000005 && num > 0.0)
		{
			dVec = Normalize(dVec) * 0.0045000000000000005;
		}
		return dVec;
	}

	private static bool ColumnSupport(MinecraftPlacedBlock block)
	{
		if (block != null)
		{
			if (!(block.blockId == "minecraft:bubble_column") && !MinecraftBlockCatalog.HasTag(block.blockId, "enables_bubble_column_push_up"))
			{
				return MinecraftBlockCatalog.HasTag(block.blockId, "enables_bubble_column_drag_down");
			}
			return true;
		}
		return false;
	}

	private void ScheduleColumn(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null)
		{
			return;
		}
		int num;
		if (minecraftPlacedBlock.blockId == "minecraft:bubble_column")
		{
			num = 5;
		}
		else
		{
			if (!(minecraftPlacedBlock.blockId == "minecraft:water") || !At(cell).Source || !ColumnSupport(world.BlockAt(cell + Vector3Int.down)))
			{
				return;
			}
			num = ((world.BlockAt(cell + Vector3Int.down).blockId == "minecraft:bubble_column") ? 5 : 20);
		}
		int num2 = ticks + num;
		if (!columns.TryGetValue(cell, out var value) || num2 < value)
		{
			columns[cell] = num2;
		}
	}

	private void UpdateColumn(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null || (minecraftPlacedBlock.blockId != "minecraft:bubble_column" && (minecraftPlacedBlock.blockId != "minecraft:water" || !At(cell).Source)))
		{
			return;
		}
		MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(cell + Vector3Int.down);
		bool flag = ColumnSupport(minecraftPlacedBlock2);
		bool flag2 = minecraftPlacedBlock2 != null && ((minecraftPlacedBlock2.blockId == "minecraft:bubble_column") ? (MinecraftBlockConnections.Value(minecraftPlacedBlock2.state, "drag", "true") == "true") : MinecraftBlockCatalog.HasTag(minecraftPlacedBlock2.blockId, "enables_bubble_column_drag_down"));
		for (Vector3Int cell2 = cell; InWorld(cell2); cell2 += Vector3Int.up)
		{
			MinecraftPlacedBlock minecraftPlacedBlock3 = world.BlockAt(cell2);
			if (minecraftPlacedBlock3 == null || (minecraftPlacedBlock3.blockId != "minecraft:bubble_column" && (minecraftPlacedBlock3.blockId != "minecraft:water" || !At(cell2).Source)))
			{
				break;
			}
			string text = (flag ? "minecraft:bubble_column" : "minecraft:water");
			if (minecraftPlacedBlock3.blockId == text)
			{
				if (flag && MinecraftBlockConnections.Value(minecraftPlacedBlock3.state, "drag", "true") != (flag2 ? "true" : "false"))
				{
					world.UpdatePlacedState(minecraftPlacedBlock3, new Dictionary<string, string> { 
					{
						"drag",
						flag2 ? "true" : "false"
					} });
				}
			}
			else
			{
				world.RemoveForPriming(minecraftPlacedBlock3);
				world.PlaceFromFalling(cell2, text, flag ? new Dictionary<string, string> { 
				{
					"drag",
					flag2 ? "true" : "false"
				} } : new Dictionary<string, string> { { "level", "0" } });
			}
		}
	}

	private bool BubbleSurface(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + Vector3Int.up);
		if (At(cell + Vector3Int.up).Empty)
		{
			if (!(minecraftPlacedBlock == null))
			{
				return MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state).Count == 0;
			}
			return true;
		}
		return false;
	}

	public static double BubbleVelocity(double velocity, bool down, bool surface)
	{
		if (!down)
		{
			return Math.Min(surface ? 1.8 : 0.7, velocity + (surface ? 0.1 : 0.06));
		}
		return Math.Max(surface ? (-0.9) : (-0.3), velocity - 0.03);
	}

	private void RandomTicks()
	{
		if (RandomTickSpeed <= 0)
		{
			return;
		}
		foreach (Vector3Int key in lavaSections.Keys)
		{
			for (int i = 0; i < RandomTickSpeed; i++)
			{
				Vector3Int cell = key * 16 + new Vector3Int(UnityEngine.Random.Range(0, 16), UnityEngine.Random.Range(0, 16), UnityEngine.Random.Range(0, 16));
				if (world.BlockAt(cell)?.blockId == "minecraft:lava")
				{
					RandomTickLava(cell);
				}
			}
		}
	}

	public bool RandomTickLava(Vector3Int cell, Func<int, int> nextInt = null)
	{
		if (!active || !manager.isMinecraftMode || At(cell).kind != "minecraft:lava")
		{
			return false;
		}
		if (FireSpreadRadius >= 0 && motor.Simulation != null)
		{
			double num = (double)cell.x + 0.5 - motor.Simulation.position.x;
			double num2 = (double)cell.z + 0.5 - motor.Simulation.position.z;
			if (num * num + num2 * num2 > (double)FireSpreadRadius * (double)FireSpreadRadius)
			{
				return false;
			}
		}
		if (nextInt == null)
		{
			nextInt = (int max) => UnityEngine.Random.Range(0, max);
		}
		int num3 = nextInt(3);
		bool flag = false;
		if (num3 > 0)
		{
			Vector3Int at = cell;
			for (int i = 0; i < num3; i++)
			{
				at += new Vector3Int(nextInt(3) - 1, 1, nextInt(3) - 1);
				if (!InWorld(at))
				{
					return false;
				}
				MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(at);
				if (minecraftPlacedBlock == null)
				{
					if (NativeCellEmpty(at) && six.Any((Vector3Int d) => LavaIgnites(at + d)))
					{
						return IgniteFromLava(at);
					}
				}
				else if (MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "blocks_lava_fire_spread"))
				{
					return false;
				}
			}
		}
		else
		{
			for (int j = 0; j < 3; j++)
			{
				Vector3Int vector3Int = cell + new Vector3Int(nextInt(3) - 1, 0, nextInt(3) - 1);
				Vector3Int cell2 = vector3Int + Vector3Int.up;
				if (InWorld(cell2) && world.BlockAt(cell2) == null && NativeCellEmpty(cell2) && LavaIgnites(vector3Int))
				{
					flag |= IgniteFromLava(cell2);
				}
			}
		}
		return flag;
	}

	private bool LavaIgnites(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null)
		{
			return Property(minecraftPlacedBlock.blockId).ignitedByLava;
		}
		return false;
	}

	private bool IgniteFromLava(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + Vector3Int.down);
		string blockId = ((minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "soul_fire_base_blocks")) ? "minecraft:soul_fire" : "minecraft:fire");
		return world.PlaceFromFalling(cell, blockId);
	}

	private void TickNpcs()
	{
		npcWork.Clear();
		IReadOnlyList<MinecraftNpcHealth> all = MinecraftNpcHealth.All;
		for (int i = 0; i < all.Count; i++)
		{
			npcWork.Add(all[i]);
		}
		foreach (MinecraftNpcHealth item in npcWork)
		{
			if (!(item != null) || !item.IsAvailable)
			{
				continue;
			}
			Bounds bodyBounds = item.BodyBounds;
			Vector3Int cell = MinecraftBlockWorld.WorldCell(bodyBounds.center);
			Cell cell2 = At(cell);
			if (cell2.kind == "minecraft:water")
			{
				item.Extinguish();
			}
			if (cell2.kind == "minecraft:lava")
			{
				item.Ignite(300);
				item.DamageByType(4f, null, "minecraft:lava", playerSource: false);
			}
			Vector3Int cell3 = MinecraftBlockWorld.WorldCell(new Vector3(bodyBounds.center.x, bodyBounds.max.y - 0.1f, bodyBounds.center.z));
			bool num = At(cell3).kind == "minecraft:water" && MinecraftBlockWorld.CellOrigin(cell3).y + Height(cell3) * 2.5f >= bodyBounds.max.y - 0.1f;
			int num2 = (npcAir.TryGetValue(item, out var value) ? value : 300);
			if (num && world.BlockAt(cell3)?.blockId != "minecraft:bubble_column" && !item.aquatic && item.Amplifier("water_breathing") < 0)
			{
				if (--num2 <= -20)
				{
					num2 = 0;
					item.DamageByType(2f, null, "minecraft:drown", playerSource: false);
				}
			}
			else
			{
				num2 = Math.Min(300, num2 + 4);
			}
			npcAir[item] = num2;
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
			if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:bubble_column")
			{
				item.ApplyBubbleColumn(MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "drag", "true") == "true", BubbleSurface(cell));
			}
		}
	}

	public static void BuildVisual(MinecraftPlacedBlock block)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		MinecraftFluids minecraftFluids = ((instance != null) ? instance.GetComponent<MinecraftFluids>() : null);
		if (!(minecraftFluids == null))
		{
			minecraftFluids.Resolve();
			MinecraftFluidVisual.Build(block, minecraftFluids, selectable: true);
		}
	}

	public static void AttachWaterloggedVolume(MinecraftPlacedBlock block)
	{
		if (!(MinecraftBlockConnections.Value(block.state, "waterlogged") != "true"))
		{
			MinecraftFluids minecraftFluids = MinecraftIntegrationManager.Instance?.GetComponent<MinecraftFluids>();
			if (minecraftFluids != null)
			{
				MinecraftFluidVisual.Build(block, minecraftFluids, selectable: false);
			}
		}
	}

	public static void RefreshWaterloggedVolume(MinecraftPlacedBlock block)
	{
		MinecraftFluids minecraftFluids = MinecraftIntegrationManager.Instance?.GetComponent<MinecraftFluids>();
		if (minecraftFluids == null || block == null)
		{
			return;
		}
		MinecraftFluidVisual[] componentsInChildren = block.GetComponentsInChildren<MinecraftFluidVisual>(includeInactive: true);
		MinecraftFluidVisual minecraftFluidVisual = ((componentsInChildren.Length != 0) ? componentsInChildren[^1] : null);
		bool flag = MinecraftBlockConnections.Value(block.state, "waterlogged") == "true";
		if (minecraftFluidVisual == null)
		{
			if (flag)
			{
				MinecraftFluidVisual.Build(block, minecraftFluids, selectable: false);
			}
			return;
		}
		bool num = minecraftFluidVisual.gameObject.activeSelf != flag;
		if (num)
		{
			minecraftFluidVisual.gameObject.SetActive(flag);
		}
		bool flag2 = flag && minecraftFluidVisual.Refresh(minecraftFluids, syncPhysics: false);
		if (num || flag2)
		{
			Physics.SyncTransforms();
		}
	}

	public static void RefreshVisual(MinecraftPlacedBlock block)
	{
		MinecraftFluids minecraftFluids = MinecraftIntegrationManager.Instance?.GetComponent<MinecraftFluids>();
		if (!(minecraftFluids == null))
		{
			MinecraftFluidVisual componentInChildren = block.GetComponentInChildren<MinecraftFluidVisual>();
			if (componentInChildren != null)
			{
				componentInChildren.Refresh(minecraftFluids);
			}
			else
			{
				BuildVisual(block);
			}
		}
	}
}
