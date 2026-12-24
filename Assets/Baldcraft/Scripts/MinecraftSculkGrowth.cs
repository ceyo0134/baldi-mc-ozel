using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftSculkGrowth
{
	private sealed class Cursor
	{
		public Vector3Int position;

		public int charge;

		public int delay;

		public int decay = 1;

		public int faces = -1;
	}

	private sealed class Spread
	{
		public Vector3Int origin;

		public List<Cursor> cursors = new List<Cursor>();
	}

	private const string Sculk = "minecraft:sculk";

	private const string Vein = "minecraft:sculk_vein";

	private const string Catalyst = "minecraft:sculk_catalyst";

	private static readonly Vector3Int[] Directions = new Vector3Int[6]
	{
		Vector3Int.down,
		Vector3Int.up,
		Vector3Int.back,
		Vector3Int.forward,
		Vector3Int.left,
		Vector3Int.right
	};

	private static readonly string[] FaceNames = new string[6] { "down", "up", "north", "south", "west", "east" };

	private static readonly Vector3Int[] MovementOffsets = CreateOffsets();

	private readonly MinecraftBlockWorld world;

	private readonly Dictionary<Vector3Int, Spread> spreaders = new Dictionary<Vector3Int, Spread>();

	private readonly List<Vector3Int> expired = new List<Vector3Int>();

	private static readonly Dictionary<string, string> EmptyState = new Dictionary<string, string>();

	public MinecraftSculkGrowth(MinecraftBlockWorld world)
	{
		this.world = world ?? throw new ArgumentNullException("world");
	}

	public void Clear()
	{
		spreaders.Clear();
	}

	public void AddCharge(Vector3Int catalyst, Vector3Int death, int xp)
	{
		if (xp > 0)
		{
			if (!spreaders.TryGetValue(catalyst, out var value))
			{
				Dictionary<Vector3Int, Spread> dictionary = spreaders;
				Spread obj = new Spread
				{
					origin = catalyst
				};
				value = obj;
				dictionary[catalyst] = obj;
			}
			while (xp > 0 && value.cursors.Count < 32)
			{
				int num = Math.Min(1000, xp);
				value.cursors.Add(new Cursor
				{
					position = death,
					charge = num
				});
				xp -= num;
			}
		}
	}

	public void Tick()
	{
		if (spreaders.Count == 0)
		{
			return;
		}
		MinecraftIntegrationManager component = world.GetComponent<MinecraftIntegrationManager>();
		if (component == null || !component.isMinecraftMode || component.WorldPaused)
		{
			return;
		}
		expired.Clear();
		world.BeginCommandBatch(includeNative: false);
		try
		{
			foreach (KeyValuePair<Vector3Int, Spread> spreader in spreaders)
			{
				Spread value = spreader.Value;
				if (Id(value.origin) != "minecraft:sculk_catalyst")
				{
					expired.Add(spreader.Key);
					continue;
				}
				List<Cursor> list = new List<Cursor>();
				Dictionary<Vector3Int, Cursor> dictionary = new Dictionary<Vector3Int, Cursor>();
				foreach (Cursor cursor in value.cursors)
				{
					Vector3Int vector3Int = cursor.position - value.origin;
					if (Mathf.Max(Mathf.Abs(vector3Int.x), Mathf.Max(Mathf.Abs(vector3Int.y), Mathf.Abs(vector3Int.z))) > 1024)
					{
						continue;
					}
					Update(cursor, value.origin);
					if (cursor.charge <= 0)
					{
						continue;
					}
					if (!dictionary.TryGetValue(cursor.position, out var value2))
					{
						dictionary[cursor.position] = cursor;
						list.Add(cursor);
						continue;
					}
					if (value2.charge + cursor.charge <= 1000)
					{
						value2.charge += cursor.charge;
						value2.delay = Math.Min(value2.delay, cursor.delay);
						continue;
					}
					list.Add(cursor);
					if (cursor.charge < value2.charge)
					{
						dictionary[cursor.position] = cursor;
					}
				}
				value.cursors = list;
				if (list.Count == 0)
				{
					expired.Add(spreader.Key);
				}
			}
		}
		finally
		{
			world.EndCommandBatch();
		}
		foreach (Vector3Int item in expired)
		{
			spreaders.Remove(item);
		}
	}

	private void Update(Cursor cursor, Vector3Int origin)
	{
		if (cursor.charge <= 0)
		{
			return;
		}
		if (cursor.delay > 0)
		{
			cursor.delay--;
			return;
		}
		string text = Id(cursor.position);
		Dictionary<string, string> state = State(cursor.position);
		if ((text == "minecraft:sculk" || text == "minecraft:sculk_vein") ? SpreadAll(cursor.position, text, state, samePositionOnly: false) : ((cursor.faces < 0) ? SpreadAll(cursor.position, text, state, samePositionOnly: true) : ((cursor.faces == 0) ? SpreadAll(cursor.position, text, state, samePositionOnly: false) : ((IsAir(text) || text == "minecraft:water") && Regrow(cursor.position, cursor.faces)))))
		{
			if (text != "minecraft:sculk")
			{
				text = Id(cursor.position);
				state = State(cursor.position);
			}
			Sound(cursor.position, "block.sculk.spread");
		}
		if (text == "minecraft:sculk_vein")
		{
			if (ConvertSubstrate(cursor.position))
			{
				cursor.charge--;
			}
			else if (UnityEngine.Random.Range(0, 10) == 0)
			{
				cursor.charge = Mathf.FloorToInt((float)cursor.charge * 0.5f);
			}
		}
		else if (text == "minecraft:sculk")
		{
			UseSculkCharge(cursor, origin);
		}
		else if (cursor.decay <= 0)
		{
			cursor.charge = 0;
		}
		if (cursor.charge <= 0)
		{
			if (text == "minecraft:sculk_vein")
			{
				Discharge(cursor.position);
			}
			return;
		}
		Vector3Int? vector3Int = Movement(cursor.position);
		if (vector3Int.HasValue)
		{
			if (text == "minecraft:sculk_vein")
			{
				Discharge(cursor.position);
			}
			cursor.position = vector3Int.Value;
		}
		string text2 = Id(cursor.position);
		if (text2 == "minecraft:sculk" || text2 == "minecraft:sculk_vein")
		{
			cursor.faces = ((!(text2 == "minecraft:sculk")) ? Faces(State(cursor.position)) : 0);
		}
		cursor.decay = ((text == "minecraft:sculk" || text == "minecraft:sculk_vein") ? 1 : Math.Max(0, cursor.decay - 1));
		cursor.delay = 1;
	}

	private void UseSculkCharge(Cursor cursor, Vector3Int origin)
	{
		if (cursor.charge == 0 || UnityEngine.Random.Range(0, 10) != 0)
		{
			return;
		}
		float magnitude = (cursor.position - origin).magnitude;
		bool flag = magnitude < 4f;
		if (!flag && CanPlaceGrowth(cursor.position))
		{
			if (UnityEngine.Random.Range(0, 10) < cursor.charge)
			{
				string text = ((UnityEngine.Random.Range(0, 11) == 0) ? "minecraft:sculk_shrieker" : "minecraft:sculk_sensor");
				Vector3Int pos = cursor.position + Vector3Int.up;
				Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(text);
				if (dictionary.ContainsKey("can_summon"))
				{
					dictionary["can_summon"] = "false";
				}
				if (dictionary.ContainsKey("waterlogged"))
				{
					dictionary["waterlogged"] = (HasWater(pos) ? "true" : "false");
				}
				Put(pos, text, dictionary);
				Sound(pos, (text == "minecraft:sculk_shrieker") ? "block.sculk_shrieker.place" : "block.sculk_sensor.place");
			}
			cursor.charge = Math.Max(0, cursor.charge - 10);
		}
		else if (UnityEngine.Random.Range(0, 5) == 0)
		{
			int num = (flag ? 1 : Math.Max(1, (int)((float)cursor.charge * Mathf.Min(1f, (magnitude - 4f) * (magnitude - 4f) / 400f) * 0.5f)));
			cursor.charge -= num;
		}
	}

	private bool CanPlaceGrowth(Vector3Int pos)
	{
		string text = Id(pos + Vector3Int.up);
		if (!IsAir(text) && text != "minecraft:water")
		{
			return false;
		}
		int num = 0;
		for (int i = -4; i <= 4; i++)
		{
			for (int j = 0; j <= 2; j++)
			{
				for (int k = -4; k <= 4; k++)
				{
					if (MinecraftBlockCatalog.HasTag(Id(pos + new Vector3Int(k, j, i)), "sculk_growth_inhibitors") && ++num > 2)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool ConvertSubstrate(Vector3Int pos)
	{
		Dictionary<string, string> state = State(pos);
		int[] array = ShuffledDirections();
		foreach (int num in array)
		{
			if (!HasFace(state, num))
			{
				continue;
			}
			Vector3Int vector3Int = pos + Directions[num];
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int);
			if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "sculk_replaceable"))
			{
				continue;
			}
			List<Bounds> collisionBoxes = MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state);
			if (!Put(vector3Int, "minecraft:sculk"))
			{
				continue;
			}
			PushEntitiesUp(vector3Int, collisionBoxes);
			Sound(vector3Int, "block.sculk.spread");
			SpreadAll(vector3Int, "minecraft:sculk", State(vector3Int), samePositionOnly: false);
			int num2 = Opposite(num);
			for (int j = 0; j < Directions.Length; j++)
			{
				if (j != num2 && Id(vector3Int + Directions[j]) == "minecraft:sculk_vein")
				{
					Discharge(vector3Int + Directions[j]);
				}
			}
			return true;
		}
		return false;
	}

	private bool Regrow(Vector3Int pos, int faces)
	{
		Dictionary<string, string> dictionary = MinecraftBlockCatalog.State("minecraft:sculk_vein");
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			if ((faces & (1 << i)) != 0 && Attach(pos, i))
			{
				dictionary[FaceNames[i]] = "true";
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		dictionary["waterlogged"] = (HasWater(pos) ? "true" : "false");
		return Put(pos, "minecraft:sculk_vein", dictionary);
	}

	private bool SpreadAll(Vector3Int pos, string kind, Dictionary<string, string> state, bool samePositionOnly)
	{
		bool result = false;
		for (int i = 0; i < 6; i++)
		{
			if (kind == "minecraft:sculk_vein" && !HasFace(state, i))
			{
				continue;
			}
			for (int j = 0; j < 6; j++)
			{
				if (i / 2 == j / 2 || (kind == "minecraft:sculk_vein" && HasFace(state, j)))
				{
					continue;
				}
				if (TrySpread(pos, pos, j))
				{
					result = true;
				}
				else if (!samePositionOnly)
				{
					if (TrySpread(pos, pos + Directions[j], i))
					{
						result = true;
					}
					else if (TrySpread(pos, pos + Directions[j] + Directions[i], Opposite(j)))
					{
						result = true;
					}
				}
			}
		}
		return result;
	}

	private bool TrySpread(Vector3Int source, Vector3Int target, int face)
	{
		string text = Id(target);
		switch (Id(target + Directions[face]))
		{
		case "minecraft:sculk":
		case "minecraft:sculk_catalyst":
		case "minecraft:moving_piston":
			return false;
		default:
		{
			if (Manhattan(source - target) == 2 && Solid(source - Directions[face], face))
			{
				return false;
			}
			if (text == "minecraft:lava" || MinecraftBlockCatalog.HasTag(text, "fire"))
			{
				return false;
			}
			MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(text);
			if (!IsAir(text) && text != "minecraft:sculk_vein" && text != "minecraft:water" && (minecraftBlockDefinition == null || !minecraftBlockDefinition.replaceable))
			{
				return false;
			}
			Dictionary<string, string> dictionary = State(target);
			if ((text == "minecraft:sculk_vein" && HasFace(dictionary, face)) || !Attach(target, face))
			{
				return false;
			}
			Dictionary<string, string> dictionary2 = ((text == "minecraft:sculk_vein") ? new Dictionary<string, string>(dictionary) : MinecraftBlockCatalog.State("minecraft:sculk_vein"));
			dictionary2[FaceNames[face]] = "true";
			dictionary2["waterlogged"] = ((text == "minecraft:sculk_vein") ? Value(dictionary, "waterlogged", "false") : (IsWaterSource(target) ? "true" : "false"));
			return Put(target, "minecraft:sculk_vein", dictionary2);
		}
		}
	}

	private void Discharge(Vector3Int pos)
	{
		if (Id(pos) != "minecraft:sculk_vein")
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(State(pos));
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			if (HasFace(dictionary, i) && Id(pos + Directions[i]) == "minecraft:sculk")
			{
				dictionary[FaceNames[i]] = "false";
				flag = true;
			}
		}
		if (Faces(dictionary) == 0)
		{
			Put(pos, HasWater(pos) ? "minecraft:water" : "minecraft:air");
		}
		else if (flag)
		{
			Put(pos, "minecraft:sculk_vein", dictionary);
		}
	}

	private Vector3Int? Movement(Vector3Int from)
	{
		Vector3Int[] obj = (Vector3Int[])MovementOffsets.Clone();
		Shuffle(obj);
		Vector3Int? result = null;
		Vector3Int[] array = obj;
		foreach (Vector3Int vector3Int in array)
		{
			Vector3Int vector3Int2 = from + vector3Int;
			string text = Id(vector3Int2);
			if ((!(text != "minecraft:sculk") || !(text != "minecraft:sculk_vein")) && MovementUnobstructed(from, vector3Int))
			{
				result = vector3Int2;
				if (text == "minecraft:sculk_vein" && HasSubstrate(vector3Int2))
				{
					break;
				}
			}
		}
		return result;
	}

	private bool MovementUnobstructed(Vector3Int from, Vector3Int delta)
	{
		if (Manhattan(delta) == 1)
		{
			return true;
		}
		for (int i = 0; i < 6; i++)
		{
			Vector3Int vector3Int = Directions[i];
			if (delta.x * vector3Int.x + delta.y * vector3Int.y + delta.z * vector3Int.z > 0 && !Solid(from + vector3Int, Opposite(i)))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasSubstrate(Vector3Int pos)
	{
		Dictionary<string, string> state = State(pos);
		for (int i = 0; i < 6; i++)
		{
			if (HasFace(state, i) && MinecraftBlockCatalog.HasTag(Id(pos + Directions[i]), "sculk_replaceable"))
			{
				return true;
			}
		}
		return false;
	}

	private bool Attach(Vector3Int pos, int face)
	{
		return Solid(pos + Directions[face], Opposite(face));
	}

	private bool Solid(Vector3Int pos, int face)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(pos);
		if (minecraftPlacedBlock != null)
		{
			return MinecraftBlockConnections.IsFaceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, Directions[face]);
		}
		return false;
	}

	private string Id(Vector3Int pos)
	{
		return world.BlockAt(pos)?.blockId ?? "minecraft:air";
	}

	private Dictionary<string, string> State(Vector3Int pos)
	{
		return world.BlockAt(pos)?.state ?? EmptyState;
	}

	private bool HasWater(Vector3Int pos)
	{
		if (!(Id(pos) == "minecraft:water"))
		{
			return Value(State(pos), "waterlogged", "false") == "true";
		}
		return true;
	}

	private bool IsWaterSource(Vector3Int pos)
	{
		if (Id(pos) == "minecraft:water")
		{
			return Value(State(pos), "level", "0") == "0";
		}
		return false;
	}

	private bool Put(Vector3Int pos, string id, Dictionary<string, string> state = null)
	{
		if (pos.y < -64 || pos.y >= 320)
		{
			return false;
		}
		if (Id(pos) == id && world.BlockAt(pos) != null)
		{
			return world.UpdateBlockState(pos, MinecraftBlockCatalog.State(id, state));
		}
		return world.SetBlockFromCommand(pos, id, state);
	}

	private static string Value(Dictionary<string, string> state, string key, string fallback)
	{
		if (!state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static bool IsAir(string id)
	{
		if (!(id == "minecraft:air") && !(id == "minecraft:cave_air"))
		{
			return id == "minecraft:void_air";
		}
		return true;
	}

	private static bool HasFace(Dictionary<string, string> state, int face)
	{
		return Value(state, FaceNames[face], "false") == "true";
	}

	private static int Faces(Dictionary<string, string> state)
	{
		int num = 0;
		for (int i = 0; i < 6; i++)
		{
			if (HasFace(state, i))
			{
				num |= 1 << i;
			}
		}
		return num;
	}

	private static int Opposite(int direction)
	{
		return direction ^ 1;
	}

	private static int Manhattan(Vector3Int value)
	{
		return Math.Abs(value.x) + Math.Abs(value.y) + Math.Abs(value.z);
	}

	private static void Sound(Vector3Int pos, string id)
	{
		MinecraftAudio.PlayAt(id, MinecraftBlockWorld.CellOrigin(pos) + Vector3.one * 2.5f * 0.5f);
	}

	private static int[] ShuffledDirections()
	{
		int[] obj = new int[6] { 0, 1, 2, 3, 4, 5 };
		Shuffle(obj);
		return obj;
	}

	private static void Shuffle<T>(T[] values)
	{
		for (int num = values.Length - 1; num > 0; num--)
		{
			int num2 = UnityEngine.Random.Range(0, num + 1);
			T val = values[num];
			values[num] = values[num2];
			values[num2] = val;
		}
	}

	private static Vector3Int[] CreateOffsets()
	{
		List<Vector3Int> list = new List<Vector3Int>();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					if ((k == 0 || j == 0 || i == 0) && (k != 0 || j != 0 || i != 0))
					{
						list.Add(new Vector3Int(k, j, i));
					}
				}
			}
		}
		return list.ToArray();
	}

	private void PushEntitiesUp(Vector3Int cell, List<Bounds> previous)
	{
		float num = 2.5f;
		Vector3 origin = MinecraftBlockWorld.CellOrigin(cell);
		MinecraftIntegrationManager component = world.GetComponent<MinecraftIntegrationManager>();
		MinecraftPlayerController minecraftController = component.minecraftController;
		if (minecraftController != null && minecraftController.Simulation != null && !component.isSpectator)
		{
			float num2 = AddedHeight(new Bounds(minecraftController.transform.position + Vector3.up * (float)minecraftController.Simulation.Height * num / 2f, new Vector3(0.6f, (float)minecraftController.Simulation.Height, 0.6f) * num), origin, num, previous);
			if (num2 > 0f)
			{
				minecraftController.Teleport(minecraftController.transform.position + Vector3.up * num2);
			}
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable)
			{
				float num3 = AddedHeight(item.BodyBounds, origin, num, previous);
				if (num3 > 0f)
				{
					item.TeleportFeet(item.FeetPosition + Vector3.up * num3);
				}
			}
		}
	}

	private static float AddedHeight(Bounds body, Vector3 origin, float scale, List<Bounds> before)
	{
		Bounds bounds = new Bounds(origin + Vector3.one * scale / 2f, Vector3.one * scale);
		if (!body.Intersects(bounds) || body.min.y >= bounds.max.y - 0.0001f)
		{
			return 0f;
		}
		foreach (Bounds item in before)
		{
			Bounds bounds2 = new Bounds(origin + item.center * scale, item.size * scale);
			if (bounds2.min.x <= body.min.x && bounds2.max.x >= body.max.x && bounds2.min.z <= body.min.z && bounds2.max.z >= body.max.z && bounds2.min.y <= body.min.y && bounds2.max.y >= bounds.max.y - 0.0001f)
			{
				return 0f;
			}
		}
		foreach (Bounds item2 in before)
		{
			if (item2.min == Vector3.zero && item2.max == Vector3.one)
			{
				return 0f;
			}
		}
		return Mathf.Clamp(bounds.max.y - body.min.y, 0f, scale);
	}
}
