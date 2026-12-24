using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftSculk : MonoBehaviour
{
	private sealed class Vibration
	{
		public int frequency;

		public int emitted;

		public int arrival;

		public float distance;

		public Vector3 position;

		public bool player;
	}

	private sealed class Listener
	{
		public MinecraftPlacedBlock block;

		public Vibration selected;

		public Vibration travelling;

		public int until;

		public int lastFrequency;

		public int warningLevel;
	}

	private readonly Dictionary<Vector3Int, Listener> listeners = new Dictionary<Vector3Int, Listener>();

	private readonly List<Listener> snapshot = new List<Listener>();

	private static readonly Vector3Int[] directions = new Vector3Int[6]
	{
		Vector3Int.down,
		Vector3Int.up,
		Vector3Int.back,
		Vector3Int.forward,
		Vector3Int.left,
		Vector3Int.right
	};

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private MinecraftSculkGrowth growth;

	private int ticks;

	private bool active;

	private bool indexDirty;

	private Vector3Int lastStepCell = new Vector3Int(int.MinValue, 0, 0);

	private const float Size = 2.5f;

	private int wardenWarning;

	private int wardenWarningCooldown;

	private int wardenWarningAge;

	private readonly List<DBox> wardenSpawnShapes = new List<DBox>();

	private static Vector3 Center(Vector3Int cell)
	{
		return MinecraftBlockWorld.CellOrigin(cell) + Vector3.one * 2.5f * 0.5f;
	}

	private static string State(MinecraftPlacedBlock b, string key, string fallback = "false")
	{
		if (!(b != null) || !b.state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	public static bool IsSensor(string id)
	{
		if (!(id == "minecraft:sculk_sensor"))
		{
			return id == "minecraft:calibrated_sculk_sensor";
		}
		return true;
	}

	private static bool IsListener(string id)
	{
		if (!IsSensor(id) && !(id == "minecraft:sculk_shrieker"))
		{
			return id == "minecraft:sculk_catalyst";
		}
		return true;
	}

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		world = GetComponent<MinecraftBlockWorld>();
		growth = new MinecraftSculkGrowth(world);
		world.Changed += Changed;
	}

	private void OnDestroy()
	{
		if (world != null)
		{
			world.Changed -= Changed;
		}
	}

	private void Changed(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && IsListener(minecraftPlacedBlock.blockId))
		{
			if (!listeners.TryGetValue(cell, out var value) || value.block != minecraftPlacedBlock)
			{
				listeners[cell] = new Listener
				{
					block = minecraftPlacedBlock
				};
				indexDirty = true;
			}
		}
		else if (listeners.Remove(cell))
		{
			indexDirty = true;
		}
	}

	public void OnCellChanged(Vector3Int cell)
	{
		Changed(cell);
	}

	public void EnterMode()
	{
		active = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			Changed(placedBlock.cell);
		}
		indexDirty = true;
	}

	public void ExitMode()
	{
		active = false;
	}

	private void RefreshSnapshot()
	{
		if (indexDirty)
		{
			snapshot.Clear();
			snapshot.AddRange(listeners.Values);
			indexDirty = false;
		}
	}

	public static void Emit(int frequency, Vector3 position, bool player, bool sneaking = false, MinecraftNpcHealth source = null, bool projectile = false)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (!(instance == null) && instance.isMinecraftMode && !instance.WorldPaused && (!player || !instance.isSpectator))
		{
			instance.GetComponent<MinecraftSculk>()?.Receive(frequency, position, player, sneaking);
			instance.GetComponent<MinecraftEntityWorld>()?.NotifyWardenVibration(frequency, position, player, sneaking, source, projectile);
		}
	}

	private void Receive(int frequency, Vector3 position, bool player, bool sneaking)
	{
		if (!active || frequency < 1 || frequency > 15 || (sneaking && (frequency == 1 || frequency == 2 || frequency == 3)))
		{
			return;
		}
		RefreshSnapshot();
		foreach (Listener item in snapshot)
		{
			MinecraftPlacedBlock block = item.block;
			if (block == null || !IsSensor(block.blockId) || State(block, "sculk_sensor_phase", "inactive") != "inactive" || item.travelling != null || ((frequency == 12 || frequency == 13) && MinecraftBlockWorld.WorldCell(position) == block.cell))
			{
				continue;
			}
			int num = ((block.blockId == "minecraft:calibrated_sculk_sensor") ? 16 : 8);
			float num2 = Vector3.Distance(position, Center(block.cell)) / 2.5f;
			if (num2 > (float)num)
			{
				continue;
			}
			if (num == 16)
			{
				Vector3Int vector3Int = -MinecraftRedstoneWorld.Direction(State(block, "facing", "north"));
				int num3 = GetComponent<MinecraftRedstoneWorld>()?.GetDirectionalSignal(block.cell + vector3Int, -vector3Int) ?? 0;
				if (num3 != 0 && num3 != frequency)
				{
					continue;
				}
			}
			if (!Occluded(position, Center(block.cell)))
			{
				Select(item, frequency, position, player, num2);
			}
		}
	}

	private void Select(Listener listener, int frequency, Vector3 position, bool player, float distance)
	{
		Vibration selected = listener.selected;
		if (selected == null || (selected.emitted >= ticks && !(selected.distance < distance) && (!Mathf.Approximately(selected.distance, distance) || selected.frequency < frequency)))
		{
			listener.selected = new Vibration
			{
				frequency = frequency,
				position = position,
				player = player,
				distance = distance,
				emitted = ticks
			};
		}
	}

	private bool Occluded(Vector3 from, Vector3 to)
	{
		from = Center(MinecraftBlockWorld.WorldCell(from));
		to = Center(MinecraftBlockWorld.WorldCell(to));
		Vector3Int[] array = directions;
		foreach (Vector3Int vector3Int in array)
		{
			if (!WoolRay(from + (Vector3)vector3Int * 2.5E-05f, to))
			{
				return false;
			}
		}
		return true;
	}

	private bool WoolRay(Vector3 from, Vector3 to)
	{
		Vector3 vector = from / 2.5f;
		Vector3 vector2 = to / 2.5f;
		Vector3 vector3 = vector2 - vector;
		Vector3Int vector3Int = Vector3Int.FloorToInt(vector);
		Vector3Int vector3Int2 = Vector3Int.FloorToInt(vector2);
		int num = ((vector3.x > 0f) ? 1 : ((vector3.x < 0f) ? (-1) : 0));
		int num2 = ((vector3.y > 0f) ? 1 : ((vector3.y < 0f) ? (-1) : 0));
		int num3 = ((vector3.z > 0f) ? 1 : ((vector3.z < 0f) ? (-1) : 0));
		float num4 = ((num == 0) ? float.PositiveInfinity : (((float)((num > 0) ? (vector3Int.x + 1) : vector3Int.x) - vector.x) / vector3.x));
		float num5 = ((num2 == 0) ? float.PositiveInfinity : (((float)((num2 > 0) ? (vector3Int.y + 1) : vector3Int.y) - vector.y) / vector3.y));
		float num6 = ((num3 == 0) ? float.PositiveInfinity : (((float)((num3 > 0) ? (vector3Int.z + 1) : vector3Int.z) - vector.z) / vector3.z));
		float num7 = ((num == 0) ? float.PositiveInfinity : Mathf.Abs(1f / vector3.x));
		float num8 = ((num2 == 0) ? float.PositiveInfinity : Mathf.Abs(1f / vector3.y));
		float num9 = ((num3 == 0) ? float.PositiveInfinity : Mathf.Abs(1f / vector3.z));
		for (int i = 0; i < 128; i++)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int);
			if (minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "occludes_vibration_signals"))
			{
				return true;
			}
			if (vector3Int == vector3Int2)
			{
				break;
			}
			if (num4 <= num5 && num4 <= num6)
			{
				vector3Int.x += num;
				num4 += num7;
			}
			else if (num5 <= num6)
			{
				vector3Int.y += num2;
				num5 += num8;
			}
			else
			{
				vector3Int.z += num3;
				num6 += num9;
			}
		}
		return false;
	}

	private void Set(MinecraftPlacedBlock b, string key, string value, string second = null, string other = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(b.state);
		dictionary[key] = value;
		if (second != null)
		{
			dictionary[second] = other;
		}
		world.UpdatePlacedState(b, dictionary);
	}

	public int ComparatorOutput(MinecraftPlacedBlock block)
	{
		if (!(block != null) || !IsSensor(block.blockId) || !(State(block, "sculk_sensor_phase") == "active") || !listeners.TryGetValue(block.cell, out var value))
		{
			return 0;
		}
		return value.lastFrequency;
	}

	public void Tick()
	{
		if (!active || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		TickWardenWarning();
		RefreshSnapshot();
		foreach (Listener item in snapshot)
		{
			MinecraftPlacedBlock block = item.block;
			if (block == null)
			{
				continue;
			}
			if (item.selected != null && item.selected.emitted < ticks && item.travelling == null)
			{
				Vibration selected = item.selected;
				item.selected = null;
				item.travelling = selected;
				selected.arrival = ticks + Mathf.Max(0, Mathf.FloorToInt(selected.distance) - 1);
				MinecraftVisualEffects.Vibration(selected.position, Center(block.cell), Mathf.Max(1, selected.arrival - ticks));
			}
			if (item.travelling != null && ticks >= item.travelling.arrival)
			{
				Vibration travelling = item.travelling;
				item.travelling = null;
				if (IsSensor(block.blockId))
				{
					Activate(item, travelling);
				}
				else if (block.blockId == "minecraft:sculk_shrieker" && travelling.player)
				{
					Shriek(item);
				}
			}
			if (item.until <= 0 || ticks < item.until)
			{
				continue;
			}
			item.until = 0;
			if (IsSensor(block.blockId))
			{
				if (State(block, "sculk_sensor_phase") == "active")
				{
					Set(block, "sculk_sensor_phase", "cooldown", "power", "0");
					item.until = ticks + 10;
					continue;
				}
				Set(block, "sculk_sensor_phase", "inactive");
				if (State(block, "waterlogged") != "true")
				{
					MinecraftAudio.PlayAt("block.sculk_sensor.clicking_stop", Center(block.cell), 1f, UnityEngine.Random.Range(0.8f, 1f));
				}
			}
			else if (block.blockId == "minecraft:sculk_shrieker")
			{
				Set(block, "shrieking", "false");
				RespondToShriek(item);
			}
			else if (block.blockId == "minecraft:sculk_catalyst")
			{
				Set(block, "bloom", "false");
			}
		}
		MinecraftPlayerController minecraftController = manager.minecraftController;
		MinecraftPhysics minecraftPhysics = ((minecraftController != null) ? minecraftController.Simulation : null);
		if (minecraftPhysics != null && minecraftPhysics.onGround && !manager.isSpectator && !GetComponent<MinecraftPlayerStats>().IsDead)
		{
			Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(base.transform.position - Vector3.up * 0.01f);
			if (listeners.TryGetValue(vector3Int, out var value) && value.block.blockId == "minecraft:sculk_shrieker")
			{
				Shriek(value);
			}
			if (vector3Int != lastStepCell && minecraftPhysics.pose != PlayerPose.Crouching && listeners.TryGetValue(vector3Int, out value) && IsSensor(value.block.blockId) && State(value.block, "sculk_sensor_phase", "inactive") == "inactive")
			{
				Select(value, 1, base.transform.position, player: true, 0f);
			}
			lastStepCell = vector3Int;
		}
		growth.Tick();
	}

	private void Activate(Listener listener, Vibration vibration)
	{
		MinecraftPlacedBlock block = listener.block;
		if (State(block, "sculk_sensor_phase", "inactive") != "inactive")
		{
			return;
		}
		int num = ((block.blockId == "minecraft:calibrated_sculk_sensor") ? 16 : 8);
		listener.lastFrequency = vibration.frequency;
		float magnitude = ((Vector3)(MinecraftBlockWorld.WorldCell(vibration.position) - block.cell)).magnitude;
		Set(block, "sculk_sensor_phase", "active", "power", Mathf.Max(1, 15 - Mathf.FloorToInt(15f / (float)num * magnitude)).ToString());
		listener.until = ticks + ((num == 16) ? 10 : 30);
		if (State(block, "waterlogged") != "true")
		{
			MinecraftAudio.PlayAt("block.sculk_sensor.clicking", Center(block.cell), 1f, UnityEngine.Random.Range(0.8f, 1f));
		}
		if (vibration.player)
		{
			foreach (Listener item in snapshot)
			{
				if (!(item.block == null) && !(item.block.blockId != "minecraft:sculk_shrieker") && !(State(item.block, "shrieking") == "true") && item.travelling == null)
				{
					float num2 = Vector3.Distance(Center(block.cell), Center(item.block.cell)) / 2.5f;
					if (num2 <= 8f && !Occluded(Center(block.cell), Center(item.block.cell)))
					{
						Select(item, 0, Center(block.cell), player: true, num2);
					}
				}
			}
		}
		Vector3Int[] array = directions;
		foreach (Vector3Int vector3Int in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(block.cell + vector3Int);
			if (minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "vibration_resonators"))
			{
				Receive(vibration.frequency, Center(minecraftPlacedBlock.cell), vibration.player, sneaking: false);
				MinecraftAudio.PlayAt("block.amethyst_block.resonate", Center(minecraftPlacedBlock.cell));
			}
		}
	}

	private void Shriek(Listener listener)
	{
		MinecraftPlacedBlock block = listener.block;
		if (block == null || State(block, "shrieking") == "true" || manager.isSpectator)
		{
			return;
		}
		listener.warningLevel = 0;
		if (!CanSummonWarden(block) || WarnWarden(listener))
		{
			Set(block, "shrieking", "true");
			listener.until = ticks + 90;
			if (State(block, "waterlogged") != "true")
			{
				MinecraftAudio.PlayAt("block.sculk_shrieker.shriek", Center(block.cell), 2f);
			}
		}
	}

	public bool TryConsumeExperience(MinecraftNpcHealth npc)
	{
		if (!active || npc == null || !npc.IsDead || npc.ExperienceConsumed)
		{
			return false;
		}
		RefreshSnapshot();
		Listener listener = null;
		float num = 20f;
		foreach (Listener item in snapshot)
		{
			MinecraftPlacedBlock block = item.block;
			if (!(block == null) && !(block.blockId != "minecraft:sculk_catalyst"))
			{
				float num2 = Vector3.Distance(npc.FeetPosition, Center(block.cell));
				if (num2 <= num)
				{
					num = num2;
					listener = item;
				}
			}
		}
		if (listener == null)
		{
			return false;
		}
		npc.ExperienceConsumed = true;
		if (npc.experienceReward > 0)
		{
			growth.AddCharge(listener.block.cell, MinecraftBlockWorld.WorldCell(npc.FeetPosition + Vector3.up * 0.5f * 2.5f), npc.experienceReward);
		}
		Set(listener.block, "bloom", "true");
		listener.until = ticks + 8;
		MinecraftAudio.PlayAt("block.sculk_catalyst.bloom", Center(listener.block.cell), 2f, UnityEngine.Random.Range(0.6f, 1f));
		return true;
	}

	private bool CanSummonWarden(MinecraftPlacedBlock b)
	{
		if (State(b, "can_summon") == "true" && GetComponent<MinecraftPlayerStats>().difficulty != MinecraftPlayerStats.Difficulty.Peaceful)
		{
			return MinecraftCommandRules.GetBool("spawn_wardens");
		}
		return false;
	}

	private void TickWardenWarning()
	{
		if (wardenWarningCooldown > 0)
		{
			wardenWarningCooldown--;
		}
		if (++wardenWarningAge >= 12000)
		{
			wardenWarning = Mathf.Max(0, wardenWarning - 1);
			wardenWarningAge = 0;
		}
	}

	private bool WarnWarden(Listener listener)
	{
		if (wardenWarningCooldown > 0)
		{
			return false;
		}
		Vector3 vector = Center(listener.block.cell);
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable && !(item.EntityId != "minecraft:warden"))
			{
				Vector3 vector2 = (item.FeetPosition - vector) / 2.5f;
				if (Mathf.Abs(vector2.x) <= 24f && Mathf.Abs(vector2.y) <= 24f && Mathf.Abs(vector2.z) <= 24f)
				{
					return false;
				}
			}
		}
		wardenWarning = Mathf.Min(4, wardenWarning + 1);
		wardenWarningCooldown = 200;
		wardenWarningAge = 0;
		listener.warningLevel = wardenWarning;
		return true;
	}

	private void RespondToShriek(Listener listener)
	{
		MinecraftPlacedBlock block = listener.block;
		if (!(block == null) && listener.warningLevel > 0 && CanSummonWarden(block))
		{
			Vector3 vector = Center(block.cell);
			if (listener.warningLevel < 4 || !TrySpawnWarden(block.cell))
			{
				string text = ((listener.warningLevel == 1) ? "nearby_close" : ((listener.warningLevel == 2) ? "nearby_closer" : ((listener.warningLevel == 3) ? "nearby_closest" : "listening_angry")));
				MinecraftAudio.PlayAt("entity.warden." + text, vector + new Vector3(UnityEngine.Random.Range(-10, 11), UnityEngine.Random.Range(-10, 11), UnityEngine.Random.Range(-10, 11)) * 2.5f, 5f);
			}
			if (!manager.isCreative && !manager.isSpectator && !manager.isAdventure && (manager.transform.position - vector).sqrMagnitude <= 10000f)
			{
				GetComponent<MinecraftPlayerEffects>()?.Give("darkness", 260, 0);
			}
		}
	}

	private bool TrySpawnWarden(Vector3Int origin)
	{
		MinecraftEntityWorld component = GetComponent<MinecraftEntityWorld>();
		MinecraftPlayerController minecraftController = manager.minecraftController;
		if (component == null || minecraftController?.World == null)
		{
			return false;
		}
		for (int i = 0; i < 20; i++)
		{
			RaycastHit[] array = Physics.RaycastAll(new Vector3((float)(origin.x + UnityEngine.Random.Range(-5, 6)) + 0.5f, origin.y + 7, (float)(origin.z + UnityEngine.Random.Range(-5, 6)) + 0.5f) * 2.5f, Vector3.down, 32.5f, -1, QueryTriggerInteraction.Ignore);
			Array.Sort(array, (RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance));
			RaycastHit[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				RaycastHit raycastHit = array2[num];
				if (raycastHit.normal.y < 0.7f || minecraftController.IsSelf(raycastHit.collider) || raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() != null)
				{
					continue;
				}
				Vector3 vector = raycastHit.point + Vector3.up * 0.001f;
				DVec dVec = minecraftController.ToBlocks(vector);
				DBox region = new DBox(dVec - new DVec(0.45, 0.0, 0.45), dVec + new DVec(0.45, 2.9, 0.45));
				wardenSpawnShapes.Clear();
				minecraftController.World.GetShapes(region, wardenSpawnShapes);
				bool flag = false;
				foreach (DBox wardenSpawnShape in wardenSpawnShapes)
				{
					if (region.Intersects(wardenSpawnShape))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					try
					{
						component.WardenShriekerSpawn(vector);
						return true;
					}
					catch (MinecraftCommandException)
					{
						return false;
					}
				}
			}
		}
		return false;
	}
}
