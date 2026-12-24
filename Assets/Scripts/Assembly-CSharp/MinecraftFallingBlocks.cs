using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftFallingBlocks : MonoBehaviour
{
	[Serializable]
	public sealed class Rule
	{
		public string id;

		public string kind;

		public string blockClass;

		public int delay;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Rule[] blocks;
	}

	public sealed class Body
	{
		public string blockId;

		public Dictionary<string, string> state;

		public Rule rule;

		public GameObject visual;

		public DVec position;

		public DVec velocity;

		public int age;

		public double fallDistance;

		public float damagePerDistance;

		public bool cancelDrop;

		public Vector3Int startCell;
	}

	private sealed class Scheduled
	{
		public string id;

		public int due;
	}

	private static Dictionary<string, Rule> rules;

	private readonly List<Body> bodies = new List<Body>();

	private readonly Dictionary<Vector3Int, Scheduled> pending = new Dictionary<Vector3Int, Scheduled>();

	private readonly List<DBox> shapes = new List<DBox>();

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftBlockWorld world;

	private MinecraftInventory inventory;

	private MinecraftPlayerStats stats;

	private GameObject root;

	private bool active;

	private bool subscribed;

	private int ticks;

	private static readonly Vector3Int[] neighbors = new Vector3Int[7]
	{
		Vector3Int.zero,
		Vector3Int.up,
		Vector3Int.down,
		Vector3Int.left,
		Vector3Int.right,
		Vector3Int.back,
		Vector3Int.forward
	};

	public IReadOnlyList<Body> Bodies => bodies;

	public int PendingCount => pending.Count;

	public static IEnumerable<Rule> Rules
	{
		get
		{
			Load();
			return rules.Values;
		}
	}

	private static void Load()
	{
		if (rules != null)
		{
			return;
		}
		rules = new Dictionary<string, Rule>();
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/gravity26_3");
		if (!(textAsset == null))
		{
			Rule[] blocks = JsonUtility.FromJson<Catalog>(textAsset.text).blocks;
			foreach (Rule rule in blocks)
			{
				rules[rule.id] = rule;
			}
		}
	}

	public static Rule GetRule(string id)
	{
		Load();
		if (!rules.TryGetValue(MinecraftItemRegistry.NormalizeId(id), out var value))
		{
			return null;
		}
		return value;
	}

	public static bool HasGravity(string id)
	{
		return GetRule(id) != null;
	}

	private void Awake()
	{
		Resolve();
	}

	private void Resolve()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		motor = GetComponent<MinecraftPlayerController>();
		world = GetComponent<MinecraftBlockWorld>();
		inventory = GetComponent<MinecraftInventory>();
		stats = GetComponent<MinecraftPlayerStats>();
		if (world != null && !subscribed)
		{
			world.Changed += OnChanged;
			subscribed = true;
		}
	}

	private void OnChanged(Vector3Int cell)
	{
		if (active && !(world == null))
		{
			Vector3Int[] array = neighbors;
			foreach (Vector3Int vector3Int in array)
			{
				Schedule(world.BlockAt(cell + vector3Int));
			}
		}
	}

	private void Schedule(MinecraftPlacedBlock block)
	{
		if (!(block == null))
		{
			Rule rule = GetRule(block.blockId);
			if (rule != null && (!pending.TryGetValue(block.cell, out var value) || !(value.id == block.blockId)))
			{
				pending[block.cell] = new Scheduled
				{
					id = block.blockId,
					due = ticks + rule.delay
				};
			}
		}
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		if (root == null)
		{
			root = new GameObject("Minecraft falling blocks");
		}
		root.SetActive(value: true);
		NotifyChanged();
	}

	public void ExitMode()
	{
		active = false;
		if (root != null)
		{
			root.SetActive(value: false);
		}
	}

	public void ClearFallingEntities()
	{
		foreach (Body body in bodies)
		{
			if (body.visual != null)
			{
				UnityEngine.Object.Destroy(body.visual);
			}
		}
		bodies.Clear();
		pending.Clear();
	}

	private void OnDestroy()
	{
		if (world != null && subscribed)
		{
			world.Changed -= OnChanged;
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}

	public void NotifyChanged()
	{
		if (world == null)
		{
			Resolve();
		}
		if (!active || world == null)
		{
			return;
		}
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			Schedule(placedBlock);
		}
	}

	public void Tick()
	{
		if (!active || manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		KeyValuePair<Vector3Int, Scheduled>[] array = (from p in pending
			where p.Value.due <= ticks
			orderby p.Key.y
			select p).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			KeyValuePair<Vector3Int, Scheduled> keyValuePair = array[num];
			pending.Remove(keyValuePair.Key);
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(keyValuePair.Key);
			if (!(minecraftPlacedBlock == null) && !(minecraftPlacedBlock.blockId != keyValuePair.Value.id))
			{
				CheckBlock(minecraftPlacedBlock, GetRule(minecraftPlacedBlock.blockId));
			}
		}
		for (int num2 = bodies.Count - 1; num2 >= 0; num2--)
		{
			if (TickBody(bodies[num2]))
			{
				UnityEngine.Object.Destroy(bodies[num2].visual);
				bodies.RemoveAt(num2);
			}
		}
	}

	private void CheckBlock(MinecraftPlacedBlock block, Rule rule)
	{
		if (rule == null)
		{
			return;
		}
		MinecraftPistons component = GetComponent<MinecraftPistons>();
		if (component != null && component.IsMoving(block))
		{
			pending[block.cell] = new Scheduled
			{
				id = block.blockId,
				due = ticks + 1
			};
		}
		else if (rule.kind == "concrete" && TouchesWater(block.cell))
		{
			Vector3Int cell = block.cell;
			string blockId = block.blockId.Replace("_powder", "");
			world.RemoveForPriming(block);
			world.PlaceFromFalling(cell, blockId, new Dictionary<string, string>());
		}
		else if (rule.kind == "scaffolding")
		{
			int num = ScaffoldDistance(block.cell);
			int num2 = StateInt(block.state, "distance", 7);
			if (num == 7)
			{
				if (num2 == 7)
				{
					BeginFall(block);
					return;
				}
				Vector3 position = block.transform.position + Vector3.one * 2.5f / 2f;
				string blockId2 = block.blockId;
				world.RemoveForPriming(block);
				if (MinecraftCommandRules.GetBool("block_drops"))
				{
					Drop(blockId2, position);
				}
			}
			else
			{
				Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(block.blockId, block.state);
				dictionary["distance"] = num.ToString();
				MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(block.cell + Vector3Int.down);
				dictionary["bottom"] = ((num > 0 && (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId != block.blockId)) ? "true" : "false");
				if (!StatesEqual(block.state, dictionary))
				{
					world.UpdateBlockState(block.cell, dictionary);
				}
			}
		}
		else if (rule.kind == "speleothem")
		{
			Dictionary<string, string> state = MinecraftBlockCatalog.State(block.blockId, block.state);
			bool flag = Value(state, "vertical_direction", "up") == "down";
			Vector3Int cell2 = block.cell + (flag ? Vector3Int.up : Vector3Int.down);
			MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(cell2);
			if ((minecraftPlacedBlock2 != null && GetRule(minecraftPlacedBlock2.blockId)?.kind == "speleothem" && Value(MinecraftBlockCatalog.State(minecraftPlacedBlock2.blockId, minecraftPlacedBlock2.state), "vertical_direction", "up") == Value(state, "vertical_direction", "up")) || NativeOrPlacedFaceSupport(block.cell, flag))
			{
				return;
			}
			if (!flag)
			{
				Vector3 position2 = block.transform.position + Vector3.one * 2.5f / 2f;
				string blockId3 = block.blockId;
				world.RemoveForPriming(block);
				if (MinecraftCommandRules.GetBool("block_drops"))
				{
					Drop(blockId3, position2);
				}
				return;
			}
			Vector3Int cell3 = block.cell;
			int num3 = 0;
			while (true)
			{
				MinecraftPlacedBlock minecraftPlacedBlock3 = world.BlockAt(cell3);
				if (!(minecraftPlacedBlock3 == null) && !(GetRule(minecraftPlacedBlock3.blockId)?.kind != "speleothem"))
				{
					Dictionary<string, string> state2 = MinecraftBlockCatalog.State(minecraftPlacedBlock3.blockId, minecraftPlacedBlock3.state);
					if (!(Value(state2, "vertical_direction", "up") != "down"))
					{
						string text = Value(state2, "thickness", "tip");
						Body body = BeginFall(minecraftPlacedBlock3);
						num3++;
						if (body != null && (text == "tip" || text == "tip_merge"))
						{
							body.damagePerDistance = Mathf.Max(num3, 6);
							break;
						}
						cell3 += Vector3Int.down;
						continue;
					}
					break;
				}
				break;
			}
		}
		else if (!HasSupport(block.cell))
		{
			BeginFall(block);
		}
	}

	public Body BeginFall(MinecraftPlacedBlock block)
	{
		if (!active || block == null)
		{
			return null;
		}
		Rule rule = GetRule(block.blockId);
		if (rule == null)
		{
			return null;
		}
		Body body = new Body
		{
			blockId = block.blockId,
			rule = rule,
			state = MinecraftBlockCatalog.State(block.blockId, block.state),
			startCell = block.cell,
			position = new DVec((double)block.cell.x + 0.5, block.cell.y, (double)block.cell.z + 0.5),
			cancelDrop = (rule.kind == "brushable"),
			damagePerDistance = ((rule.kind == "anvil") ? 2 : 0)
		};
		if (body.state.ContainsKey("waterlogged"))
		{
			body.state["waterlogged"] = "false";
		}
		if (!world.RemoveForPriming(block))
		{
			return null;
		}
		body.visual = new GameObject("Falling " + body.blockId);
		body.visual.transform.SetParent(root.transform, worldPositionStays: false);
		MinecraftBlockModels.Create(body.visual.transform, body.blockId, body.state, 2.5f).transform.localPosition = new Vector3(-0.5f, 0f, -0.5f) * 2.5f;
		body.visual.transform.position = motor.ToWorld(body.position);
		bodies.Add(body);
		MinecraftCommandEntity.Register(body.visual, "minecraft:falling_block", "Falling " + MinecraftBlockCatalog.Get(body.blockId).displayName, 0.98f, () => motor.ToWorld(body.position), (Vector3 p) =>
		{
			body.position = motor.ToBlocks(p);
			body.velocity.y = 0.0;
			body.fallDistance = 0.0;
			body.visual.transform.position = p;
		}, () =>
		{
			bodies.Remove(body);
			body.visual.SetActive(value: false);
			UnityEngine.Object.Destroy(body.visual);
		});
		return body;
	}

	public bool HasSupport(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + Vector3Int.down);
		if (minecraftPlacedBlock != null)
		{
			return !IsFree(minecraftPlacedBlock);
		}
		return NativePlaneSupport(cell, above: false, fullFace: false);
	}

	private static bool IsFree(MinecraftPlacedBlock block)
	{
		if (block == null)
		{
			return true;
		}
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(block.blockId);
		if (!(block.blockId == "minecraft:air") && !(block.blockId == "minecraft:water") && !(block.blockId == "minecraft:lava") && !(block.blockId == "minecraft:fire") && !(block.blockId == "minecraft:soul_fire"))
		{
			return minecraftBlockDefinition?.replaceable ?? false;
		}
		return true;
	}

	private bool NativeOrPlacedFaceSupport(Vector3Int cell, bool above)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + (above ? Vector3Int.up : Vector3Int.down));
		if (minecraftPlacedBlock != null)
		{
			foreach (Bounds collisionBox in MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
			{
				if ((above ? (collisionBox.min.y <= 0.001f) : (collisionBox.max.y >= 0.999f)) && collisionBox.min.x <= 0.001f && collisionBox.max.x >= 0.999f && collisionBox.min.z <= 0.001f && collisionBox.max.z >= 0.999f)
				{
					return true;
				}
			}
			return false;
		}
		return NativePlaneSupport(cell, above, fullFace: true);
	}

	private bool NativePlaneSupport(Vector3Int cell, bool above, bool fullFace)
	{
		if (motor.World == null)
		{
			return false;
		}
		double y = cell.y + (above ? 1 : 0);
		DBox region = new DBox(new DVec((double)cell.x + 0.01, y - 0.002, (double)cell.z + 0.01), new DVec((double)cell.x + 0.99, y + 0.002, (double)cell.z + 0.99));
		shapes.Clear();
		motor.World.GetShapes(region, shapes);
		shapes.RemoveAll((DBox b) => (!above) ? (b.max.y > y + 0.003) : (b.min.y < y - 0.003));
		if (!fullFace)
		{
			return shapes.Any((DBox b) => b.Intersects(region));
		}
		DVec[] array = new DVec[5]
		{
			new DVec(0.05, 0.0, 0.05),
			new DVec(0.95, 0.0, 0.05),
			new DVec(0.05, 0.0, 0.95),
			new DVec(0.95, 0.0, 0.95),
			new DVec(0.5, 0.0, 0.5)
		};
		for (int num = 0; num < array.Length; num++)
		{
			DVec dVec = array[num];
			DBox probe = new DBox(new DVec((double)cell.x + dVec.x - 0.001, y - 0.002, (double)cell.z + dVec.z - 0.001), new DVec((double)cell.x + dVec.x + 0.001, y + 0.002, (double)cell.z + dVec.z + 0.001));
			if (!shapes.Any((DBox b) => b.Intersects(probe)))
			{
				return false;
			}
		}
		return true;
	}

	public int ScaffoldDistance(Vector3Int origin)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(origin + Vector3Int.down);
		int num = 7;
		if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:scaffolding")
		{
			num = StateInt(minecraftPlacedBlock.state, "distance", 7);
		}
		else if (NativeOrPlacedFaceSupport(origin, above: false))
		{
			return 0;
		}
		Vector3Int[] array = new Vector3Int[4]
		{
			Vector3Int.left,
			Vector3Int.right,
			Vector3Int.forward,
			Vector3Int.back
		};
		foreach (Vector3Int vector3Int in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(origin + vector3Int);
			if (minecraftPlacedBlock2 != null && minecraftPlacedBlock2.blockId == "minecraft:scaffolding")
			{
				num = Mathf.Min(num, StateInt(minecraftPlacedBlock2.state, "distance", 7) + 1);
			}
			if (num == 1)
			{
				break;
			}
		}
		return num;
	}

	private bool TickBody(Body body)
	{
		body.age++;
		body.velocity.y -= 0.04;
		DBox box = Bounds(body.position);
		shapes.Clear();
		motor.World.GetShapes(box.Expand(body.velocity), shapes);
		DVec dVec = MinecraftPhysics.Resolve(box, body.velocity, shapes);
		body.position += dVec;
		if (dVec.y < 0.0)
		{
			body.fallDistance -= dVec.y;
		}
		bool flag = body.velocity.y < 0.0 && dVec.y != body.velocity.y;
		Vector3 vector = motor.ToWorld(body.position);
		body.visual.transform.position = vector;
		bool flag2 = body.rule.kind == "concrete" && WaterAlong(motor.ToWorld(body.position - dVec), vector);
		if (flag | flag2)
		{
			if (flag)
			{
				ApplyFallDamage(body);
			}
			Vector3Int vector3Int = new Vector3Int((int)Math.Floor(body.position.x), (int)Math.Floor(body.position.y + 1E-06), (int)Math.Floor(body.position.z));
			string blockId = (flag2 ? body.blockId.Replace("_powder", "") : body.blockId);
			bool flag3 = flag2 || HasSupport(vector3Int);
			if (body.rule.kind == "scaffolding")
			{
				flag3 = ScaffoldDistance(vector3Int) < 7;
			}
			if (body.rule.kind == "speleothem")
			{
				flag3 = false;
			}
			bool flag4 = (!body.cancelDrop & flag3) && world.PlaceFromFalling(vector3Int, blockId, body.state);
			if (!flag4 && !body.cancelDrop && MinecraftCommandRules.GetBool("entity_drops"))
			{
				Drop(body.blockId, vector);
			}
			if (body.rule.kind == "anvil")
			{
				MinecraftAudio.PlayAt(flag4 ? "block.anvil.land" : "block.anvil.destroy", vector);
			}
			else if (body.rule.kind == "speleothem")
			{
				MinecraftAudio.PlayAt("block." + body.blockId.Substring(10) + ".land", vector);
			}
			return true;
		}
		if (body.age > 600 || (body.age > 100 && (body.position.y <= -64.0 || body.position.y > 320.0)))
		{
			if (MinecraftCommandRules.GetBool("entity_drops"))
			{
				Drop(body.blockId, vector);
			}
			return true;
		}
		body.velocity *= 0.9800000190734863;
		return false;
	}

	public static DBox Bounds(DVec feet)
	{
		double num = 0.49000000953674316;
		return new DBox(feet + new DVec(0.0 - num, 0.0, 0.0 - num), feet + new DVec(num, 0.9800000190734863, num));
	}

	public static float FallDamage(double distance, float perDistance)
	{
		return Mathf.Min(40f, Mathf.Floor(Mathf.Max(0f, (float)Math.Ceiling(distance - 1.0)) * perDistance));
	}

	private void ApplyFallDamage(Body body)
	{
		float num = FallDamage(body.fallDistance, body.damagePerDistance);
		if (num <= 0f)
		{
			return;
		}
		string text = ((body.rule.kind == "anvil") ? "minecraft:falling_anvil" : "minecraft:falling_stalactite");
		DBox dBox = Bounds(body.position);
		if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && motor.Simulation != null && dBox.Intersects(motor.Simulation.Bounds))
		{
			MinecraftDeathMessageContext.Record(text);
			stats.DamageByType(num, text, motor.ToWorld(body.position));
		}
		MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
		foreach (MinecraftNpcHealth minecraftNpcHealth in array)
		{
			if (!(minecraftNpcHealth == null) && minecraftNpcHealth.IsAvailable)
			{
				Bounds bodyBounds = minecraftNpcHealth.BodyBounds;
				if (dBox.Intersects(new DBox(motor.ToBlocks(bodyBounds.min), motor.ToBlocks(bodyBounds.max))))
				{
					minecraftNpcHealth.DamageByType(num, motor.ToWorld(body.position), text, playerSource: false);
				}
			}
		}
		if (body.rule.kind == "anvil" && UnityEngine.Random.value < 0.05f + (float)Math.Ceiling(body.fallDistance - 1.0) * 0.05f)
		{
			if (body.blockId == "minecraft:anvil")
			{
				body.blockId = "minecraft:chipped_anvil";
			}
			else if (body.blockId == "minecraft:chipped_anvil")
			{
				body.blockId = "minecraft:damaged_anvil";
			}
			else
			{
				body.cancelDrop = true;
			}
		}
	}

	private bool TouchesWater(Vector3Int cell)
	{
		Vector3Int[] array = new Vector3Int[6]
		{
			Vector3Int.zero,
			Vector3Int.up,
			Vector3Int.left,
			Vector3Int.right,
			Vector3Int.forward,
			Vector3Int.back
		};
		foreach (Vector3Int vector3Int in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + vector3Int);
			if (minecraftPlacedBlock != null && (minecraftPlacedBlock.blockId == "minecraft:water" || Value(minecraftPlacedBlock.state, "waterlogged", "false") == "true"))
			{
				return true;
			}
			Vector3 point = MinecraftBlockWorld.CellOrigin(cell + vector3Int) + Vector3.one * 2.5f / 2f;
			foreach (MinecraftEnvironmentVolume item in MinecraftEnvironmentVolume.Active)
			{
				if (item != null && item.kind == MinecraftEnvironmentVolume.Kind.Water && item.Volume.bounds.Contains(point))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool WaterAlong(Vector3 start, Vector3 end)
	{
		Vector3 vector = end - start;
		foreach (MinecraftEnvironmentVolume item in MinecraftEnvironmentVolume.Active)
		{
			if (!(item == null) && item.kind == MinecraftEnvironmentVolume.Kind.Water)
			{
				Bounds bounds = item.Volume.bounds;
				if (bounds.Contains(end))
				{
					return true;
				}
				if (vector.sqrMagnitude > 0f && bounds.IntersectRay(new Ray(start, vector.normalized), out var distance) && distance <= vector.magnitude)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void Drop(string id, Vector3 position)
	{
		MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack(id), position);
	}

	private static string Value(Dictionary<string, string> state, string key, string fallback)
	{
		if (state == null || !state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static int StateInt(Dictionary<string, string> state, string key, int fallback)
	{
		if (!int.TryParse(Value(state, key, ""), out var result))
		{
			return fallback;
		}
		return result;
	}

	private static bool StatesEqual(Dictionary<string, string> a, Dictionary<string, string> b)
	{
		if (a != null && a.Count == b.Count)
		{
			return a.All((KeyValuePair<string, string> p) => b.TryGetValue(p.Key, out var value) && value == p.Value);
		}
		return false;
	}
}
