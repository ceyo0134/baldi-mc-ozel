using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftDriedGhasts : MonoBehaviour
{
	private sealed class Entry
	{
		public MinecraftPlacedBlock block;

		public bool wet;

		public int scheduledAt = -1;
	}

	public const int HydrationTickDelay = 5000;

	private readonly Dictionary<Vector3Int, Entry> entries = new Dictionary<Vector3Int, Entry>();

	private readonly Dictionary<Vector3Int, int> sections = new Dictionary<Vector3Int, int>();

	private readonly List<Vector3Int> pending = new List<Vector3Int>();

	private MinecraftBlockWorld world;

	private MinecraftEntityWorld entities;

	private MinecraftFluids fluids;

	private MinecraftIntegrationManager manager;

	private int ticks;

	private bool active;

	private bool listening;

	public int Count => entries.Count;

	private void Resolve()
	{
		world = GetComponent<MinecraftBlockWorld>();
		entities = GetComponent<MinecraftEntityWorld>();
		fluids = GetComponent<MinecraftFluids>();
		manager = GetComponent<MinecraftIntegrationManager>();
		if (!listening && world != null)
		{
			world.Changed += Changed;
			listening = true;
		}
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			if (placedBlock.blockId == "minecraft:dried_ghast")
			{
				Track(placedBlock, sound: false);
			}
		}
	}

	public void ExitMode()
	{
		active = false;
	}

	private void OnDestroy()
	{
		if (listening && world != null)
		{
			world.Changed -= Changed;
		}
	}

	private static Vector3Int Section(Vector3Int cell)
	{
		return new Vector3Int(cell.x >> 4, cell.y >> 4, cell.z >> 4);
	}

	private static bool Wet(MinecraftPlacedBlock b)
	{
		if (b.state.TryGetValue("waterlogged", out var value))
		{
			return value == "true";
		}
		return false;
	}

	public static int Hydration(MinecraftPlacedBlock b)
	{
		if (!(b != null) || !b.state.TryGetValue("hydration", out var value) || !int.TryParse(value, out var result))
		{
			return 0;
		}
		return Mathf.Clamp(result, 0, 3);
	}

	private void Changed(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:dried_ghast")
		{
			Track(minecraftPlacedBlock, active);
		}
		else if (entries.Remove(cell))
		{
			Vector3Int key = Section(cell);
			if (--sections[key] <= 0)
			{
				sections.Remove(key);
			}
		}
	}

	private void Track(MinecraftPlacedBlock b, bool sound)
	{
		bool flag = Wet(b);
		if (entries.TryGetValue(b.cell, out var value) && value.block == b)
		{
			if ((sound & flag) && !value.wet)
			{
				Play(b.cell, "place_in_water");
			}
			value.wet = flag;
			return;
		}
		if (!entries.ContainsKey(b.cell))
		{
			Vector3Int key = Section(b.cell);
			sections.TryGetValue(key, out var value2);
			sections[key] = value2 + 1;
		}
		entries[b.cell] = new Entry
		{
			block = b,
			wet = flag
		};
		if (sound)
		{
			Play(b.cell, flag ? "place_in_water" : "place");
		}
	}

	private void Play(Vector3Int cell, string sound)
	{
		MinecraftAudio.PlayAt("block.dried_ghast." + sound, MinecraftBlockWorld.CellOrigin(cell) + Vector3.one * 2.5f * 0.5f);
	}

	public void Tick()
	{
		if (!active || manager == null || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		pending.Clear();
		foreach (KeyValuePair<Vector3Int, Entry> entry in entries)
		{
			if (entry.Value.scheduledAt >= 0 && entry.Value.scheduledAt <= ticks)
			{
				pending.Add(entry.Key);
			}
		}
		foreach (Vector3Int item in pending)
		{
			ScheduledTick(item);
		}
		int num = ((fluids != null) ? fluids.RandomTickSpeed : 3);
		if (num > 0)
		{
			foreach (Vector3Int key in sections.Keys)
			{
				for (int i = 0; i < num; i++)
				{
					Vector3Int cell = key * 16 + new Vector3Int(Random.Range(0, 16), Random.Range(0, 16), Random.Range(0, 16));
					RandomTick(cell);
				}
			}
		}
		if (ticks % 6 == 0)
		{
			Animate();
		}
	}

	public void RandomTick(Vector3Int cell)
	{
		if (active && entries.TryGetValue(cell, out var value) && !(value.block == null) && value.scheduledAt < 0 && (Wet(value.block) || Hydration(value.block) > 0))
		{
			value.scheduledAt = ticks + 5000;
		}
	}

	private void ScheduledTick(Vector3Int cell)
	{
		if (!entries.TryGetValue(cell, out var value))
		{
			return;
		}
		value.scheduledAt = -1;
		MinecraftPlacedBlock block = value.block;
		if (block == null || world.BlockAt(cell) != block)
		{
			Changed(cell);
			return;
		}
		int num = Hydration(block);
		bool flag = Wet(block);
		if (flag && num == 3)
		{
			float yaw = MinecraftBlockConnections.Value(block.state, "facing", "north") switch
			{
				"east" => 270, 
				"west" => 90, 
				"south" => 0, 
				_ => 180, 
			};
			try
			{
				entities.HatchHappyGhast(MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * 2.5f, yaw);
			}
			catch (MinecraftCommandException)
			{
				value.scheduledAt = ticks + 5000;
				return;
			}
			world.RemoveForPriming(block, dropContents: false);
			fluids?.PlaceSource(cell, "minecraft:water");
		}
		else if (flag || num != 0)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
			dictionary["hydration"] = (num + (flag ? 1 : (-1))).ToString();
			if (flag)
			{
				Play(cell, "transition");
			}
			world.UpdatePlacedState(block, dictionary);
			MinecraftSculk.Emit(11, MinecraftBlockWorld.CellOrigin(cell), player: false);
		}
	}

	private void Animate()
	{
		float num = 2.5f;
		foreach (KeyValuePair<Vector3Int, Entry> entry in entries)
		{
			if (entry.Value.block == null)
			{
				continue;
			}
			Vector3 vector = MinecraftBlockWorld.CellOrigin(entry.Key) + Vector3.one * 0.5f * num;
			if ((vector - base.transform.position).sqrMagnitude > 1024f * num * num)
			{
				continue;
			}
			bool flag = Wet(entry.Value.block);
			if (flag)
			{
				MinecraftVisualEffects.SourceParticle("happy_villager", vector + new Vector3(Random.Range(-1f, 1f) / 3f, 0.4f, Random.Range(-1f, 1f) / 3f) * num, Vector3.up * Random.value * num);
			}
			else
			{
				MinecraftVisualEffects.SourceParticle("white_smoke", vector, Vector3.up * 0.02f * num);
			}
			if (Random.Range(0, 40) != 0)
			{
				continue;
			}
			if (flag)
			{
				Play(entry.Key, "ambient_water");
				continue;
			}
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(entry.Key + Vector3Int.down);
			if (minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "triggers_ambient_dried_ghast_block_sounds"))
			{
				Play(entry.Key, "ambient");
			}
		}
	}
}
