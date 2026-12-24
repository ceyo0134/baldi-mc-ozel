using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftPistons : MonoBehaviour
{
	[Serializable]
	public sealed class PushProperty
	{
		public string id;

		public string reaction;

		public bool blockEntity;
	}

	[Serializable]
	private sealed class File
	{
		public PushProperty[] blocks;
	}

	private sealed class Motion
	{
		public MinecraftPlacedBlock block;

		public Vector3 from;

		public Vector3 to;
	}

	private sealed class Operation
	{
		public MinecraftPlacedBlock piston;

		public bool extending;

		public bool desiredPower;

		public bool drop;

		public int age;

		public Vector3Int direction;

		public readonly List<Motion> moving = new List<Motion>();
	}

	public sealed class Plan
	{
		public readonly List<MinecraftPlacedBlock> push = new List<MinecraftPlacedBlock>();

		public readonly List<MinecraftPlacedBlock> destroy = new List<MinecraftPlacedBlock>();

		public Vector3Int direction;
	}

	private sealed class Resolver
	{
		private readonly MinecraftPistons owner;

		private readonly MinecraftPlacedBlock piston;

		private readonly bool extending;

		private readonly Vector3Int facing;

		private readonly Plan plan;

		public Resolver(MinecraftPistons owner, MinecraftPlacedBlock piston, bool extending, Vector3Int facing, Plan plan)
		{
			this.owner = owner;
			this.piston = piston;
			this.extending = extending;
			this.facing = facing;
			this.plan = plan;
		}

		private MinecraftPlacedBlock At(Vector3Int cell)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = owner.world.BlockAt(cell);
			if (!extending && cell == piston.cell + facing && minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:piston_head")
			{
				return null;
			}
			return minecraftPlacedBlock;
		}

		public bool Resolve()
		{
			Vector3Int vector3Int = piston.cell + facing * (extending ? 1 : 2);
			MinecraftPlacedBlock minecraftPlacedBlock = At(vector3Int);
			if (!Pushable(minecraftPlacedBlock, allow: false, facing))
			{
				if (extending && minecraftPlacedBlock != null && Property(minecraftPlacedBlock.blockId).reaction == "POPPED")
				{
					plan.destroy.Add(minecraftPlacedBlock);
					return true;
				}
				return false;
			}
			if (!AddLine(vector3Int, plan.direction))
			{
				return false;
			}
			for (int i = 0; i < plan.push.Count; i++)
			{
				if (Sticky(plan.push[i]) && !Branch(plan.push[i]))
				{
					return false;
				}
			}
			return true;
		}

		private bool Pushable(MinecraftPlacedBlock b, bool allow, Vector3Int connection)
		{
			if (!owner.IsMoving(b))
			{
				return IsPushable(b, plan.direction, allow, connection);
			}
			return false;
		}

		private bool AddLine(Vector3Int start, Vector3Int connection)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = At(start);
			if (minecraftPlacedBlock == null || !Pushable(minecraftPlacedBlock, allow: false, connection) || minecraftPlacedBlock == piston || plan.push.Contains(minecraftPlacedBlock))
			{
				return true;
			}
			int num = 1;
			if (num + plan.push.Count > 12)
			{
				return false;
			}
			while (Sticky(minecraftPlacedBlock))
			{
				MinecraftPlacedBlock a = minecraftPlacedBlock;
				minecraftPlacedBlock = At(start - plan.direction * num);
				if (minecraftPlacedBlock == null || !CanStick(a, minecraftPlacedBlock) || !Pushable(minecraftPlacedBlock, allow: false, -plan.direction) || minecraftPlacedBlock == piston)
				{
					break;
				}
				if (++num + plan.push.Count > 12)
				{
					return false;
				}
			}
			int num2 = 0;
			for (int num3 = num - 1; num3 >= 0; num3--)
			{
				plan.push.Add(At(start - plan.direction * num3));
				num2++;
			}
			int num4 = 1;
			while (true)
			{
				MinecraftPlacedBlock minecraftPlacedBlock2 = At(start + plan.direction * num4);
				int num5 = ((minecraftPlacedBlock2 != null) ? plan.push.IndexOf(minecraftPlacedBlock2) : (-1));
				if (num5 >= 0)
				{
					int num6 = plan.push.Count - num2;
					List<MinecraftPlacedBlock> collection = plan.push.Take(num5).ToList();
					List<MinecraftPlacedBlock> collection2 = plan.push.Skip(num6).ToList();
					List<MinecraftPlacedBlock> collection3 = plan.push.Skip(num5).Take(num6 - num5).ToList();
					plan.push.Clear();
					plan.push.AddRange(collection);
					plan.push.AddRange(collection2);
					plan.push.AddRange(collection3);
					for (int i = 0; i <= num5 + num2; i++)
					{
						if (Sticky(plan.push[i]) && !Branch(plan.push[i]))
						{
							return false;
						}
					}
					return true;
				}
				if (minecraftPlacedBlock2 == null)
				{
					return true;
				}
				if (!Pushable(minecraftPlacedBlock2, allow: true, plan.direction) || minecraftPlacedBlock2 == piston)
				{
					return false;
				}
				if (Property(minecraftPlacedBlock2.blockId).reaction == "POPPED")
				{
					if (!plan.destroy.Contains(minecraftPlacedBlock2))
					{
						plan.destroy.Add(minecraftPlacedBlock2);
					}
					return true;
				}
				if (plan.push.Count >= 12)
				{
					break;
				}
				plan.push.Add(minecraftPlacedBlock2);
				num2++;
				num4++;
			}
			return false;
		}

		private bool Branch(MinecraftPlacedBlock block)
		{
			Vector3Int[] array = new Vector3Int[6]
			{
				Vector3Int.up,
				Vector3Int.down,
				Vector3Int.left,
				Vector3Int.right,
				new Vector3Int(0, 0, -1),
				new Vector3Int(0, 0, 1)
			};
			foreach (Vector3Int vector3Int in array)
			{
				if (Dot(vector3Int, plan.direction) == 0 && CanStick(At(block.cell + vector3Int), block) && !AddLine(block.cell + vector3Int, vector3Int))
				{
					return false;
				}
			}
			return true;
		}
	}

	private static Dictionary<string, PushProperty> properties;

	private MinecraftBlockWorld world;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private readonly Dictionary<int, Operation> operations = new Dictionary<int, Operation>();

	private readonly HashSet<int> dropping = new HashSet<int>();

	private bool active;

	public int MovingCount => operations.Values.Sum((Operation o) => o.moving.Count);

	public static PushProperty Property(string id)
	{
		if (properties == null)
		{
			properties = new Dictionary<string, PushProperty>();
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/pistons26_3");
			if (textAsset != null)
			{
				PushProperty[] blocks = JsonUtility.FromJson<File>(textAsset.text).blocks;
				foreach (PushProperty pushProperty in blocks)
				{
					properties[pushProperty.id] = pushProperty;
				}
			}
		}
		if (!properties.TryGetValue(id, out var value))
		{
			return new PushProperty
			{
				id = id,
				reaction = "PUSH_PULL"
			};
		}
		return value;
	}

	private static int Dot(Vector3Int a, Vector3Int b)
	{
		return a.x * b.x + a.y * b.y + a.z * b.z;
	}

	public void OnRemoved(MinecraftPlacedBlock removed, bool creative)
	{
		if (removed == null)
		{
			return;
		}
		Resolve();
		bool flag = removed.blockId == "minecraft:piston_head";
		if (!flag && removed.blockId != "minecraft:piston" && removed.blockId != "minecraft:sticky_piston")
		{
			return;
		}
		Vector3Int vector3Int = MinecraftBlockConnections.Facing(Get(removed, "facing", "north"));
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(removed.cell + (flag ? (-vector3Int) : vector3Int));
		bool flag2 = minecraftPlacedBlock != null && Get(minecraftPlacedBlock, "facing", "north") == Get(removed, "facing", "north") && ((!flag) ? (minecraftPlacedBlock.blockId == "minecraft:piston_head") : ((minecraftPlacedBlock.blockId == "minecraft:piston" || minecraftPlacedBlock.blockId == "minecraft:sticky_piston") && Get(minecraftPlacedBlock, "extended", "false") == "true"));
		KeyValuePair<int, Operation>[] array = operations.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<int, Operation> keyValuePair = array[i];
			if (keyValuePair.Value.piston != removed && (!flag2 || keyValuePair.Value.piston != minecraftPlacedBlock))
			{
				continue;
			}
			foreach (Motion item in keyValuePair.Value.moving)
			{
				if (item.block != null && item.block != removed && item.block != minecraftPlacedBlock)
				{
					item.block.transform.position = item.to;
					world.RefreshPlacedCollision(item.block);
				}
			}
			operations.Remove(keyValuePair.Key);
			dropping.Remove(keyValuePair.Key);
		}
		if (!flag2)
		{
			return;
		}
		if (flag && !creative && MinecraftCommandRules.GetBool("block_drops"))
		{
			foreach (MinecraftItemStack drop in MinecraftBlockCatalog.GetDrops(minecraftPlacedBlock.blockId, new MinecraftItemStack(), minecraftPlacedBlock.state))
			{
				MinecraftDroppedItem.SpawnAt(GetComponent<MinecraftInventory>(), drop, minecraftPlacedBlock.transform.position + Vector3.one * 2.5f / 2f);
			}
		}
		world.RemoveForPriming(minecraftPlacedBlock, dropContents: true, notifyPiston: false);
	}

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
		if (motor == null)
		{
			motor = GetComponent<MinecraftPlayerController>();
		}
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
	}

	public void ExitMode()
	{
		active = false;
	}

	private static string Get(MinecraftPlacedBlock b, string key, string fallback = "")
	{
		return MinecraftBlockConnections.Value(b.state, key, fallback);
	}

	private static bool Sticky(MinecraftPlacedBlock b)
	{
		if (b != null)
		{
			if (!(b.blockId == "minecraft:slime_block"))
			{
				return b.blockId == "minecraft:honey_block";
			}
			return true;
		}
		return false;
	}

	private static bool CanStick(MinecraftPlacedBlock a, MinecraftPlacedBlock b)
	{
		if (a != null && b != null && (!(a.blockId == "minecraft:slime_block") || !(b.blockId == "minecraft:honey_block")) && (!(a.blockId == "minecraft:honey_block") || !(b.blockId == "minecraft:slime_block")))
		{
			if (!Sticky(a))
			{
				return Sticky(b);
			}
			return true;
		}
		return false;
	}

	public bool IsMoving(MinecraftPlacedBlock block)
	{
		if (block == null || operations.Count == 0)
		{
			return false;
		}
		foreach (Operation value in operations.Values)
		{
			if (value.piston == block)
			{
				return true;
			}
			foreach (Motion item in value.moving)
			{
				if (item.block == block)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsPushable(MinecraftPlacedBlock block, Vector3Int movement, bool allowPopped, Vector3Int connection)
	{
		if (block == null)
		{
			return true;
		}
		string blockId = block.blockId;
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(blockId);
		if (minecraftBlockDefinition == null)
		{
			return false;
		}
		if (blockId == "minecraft:piston" || blockId == "minecraft:sticky_piston")
		{
			return Get(block, "extended", "false") != "true";
		}
		if (minecraftBlockDefinition.hardness < 0f)
		{
			return false;
		}
		PushProperty pushProperty = Property(blockId);
		if (pushProperty.reaction == "IMMOVEABLE")
		{
			return false;
		}
		if (pushProperty.reaction == "POPPED")
		{
			return allowPopped;
		}
		if (pushProperty.reaction == "PUSH" && movement != connection)
		{
			return false;
		}
		return !pushProperty.blockEntity;
	}

	public bool ResolvePlan(MinecraftPlacedBlock piston, bool extending, out Plan plan)
	{
		Resolve();
		plan = new Plan();
		if (piston == null)
		{
			return false;
		}
		Vector3Int vector3Int = MinecraftBlockConnections.Facing(Get(piston, "facing", "north"));
		plan.direction = (extending ? vector3Int : (-vector3Int));
		if (new Resolver(this, piston, extending, vector3Int, plan).Resolve())
		{
			return NativeDestinationsClear(piston, plan, extending, vector3Int);
		}
		return false;
	}

	private bool NativeDestinationsClear(MinecraftPlacedBlock piston, Plan plan, bool extending, Vector3Int facing)
	{
		HashSet<MinecraftPlacedBlock> hashSet = new HashSet<MinecraftPlacedBlock>(plan.push.Concat(plan.destroy));
		hashSet.Add(piston);
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(piston.cell + facing);
		if (!extending && minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:piston_head")
		{
			hashSet.Add(minecraftPlacedBlock);
		}
		foreach (MinecraftPlacedBlock item in plan.push)
		{
			if (!DestinationClear(item.cell + plan.direction, MinecraftBlockCatalog.GetCollisionBoxes(item.blockId, item.state), hashSet))
			{
				return false;
			}
		}
		if (extending)
		{
			return DestinationClear(piston.cell + facing, new List<Bounds>
			{
				new Bounds(Vector3.one * 0.5f, Vector3.one)
			}, hashSet);
		}
		return true;
	}

	private bool DestinationClear(Vector3Int cell, List<Bounds> shapes, HashSet<MinecraftPlacedBlock> ignored)
	{
		foreach (Bounds shape in shapes)
		{
			Vector3 center = MinecraftBlockWorld.CellOrigin(cell) + shape.center * 2.5f;
			Vector3 halfExtents = Vector3.Max(shape.extents * 2.5f - Vector3.one * 0.0025f, Vector3.one * 0.0001f);
			Collider[] array = Physics.OverlapBox(center, halfExtents, Quaternion.identity, -1, QueryTriggerInteraction.Ignore);
			foreach (Collider collider in array)
			{
				if (!motor.IsSelf(collider) && !(collider.GetComponentInParent<MinecraftNpcHealth>() != null))
				{
					MinecraftPlacedBlock componentInParent = collider.GetComponentInParent<MinecraftPlacedBlock>();
					if (!(componentInParent != null) || !ignored.Contains(componentInParent))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public bool ApplyPower(MinecraftPlacedBlock piston, bool powered)
	{
		Resolve();
		if (!active || !manager.isMinecraftMode || piston == null || (piston.blockId != "minecraft:piston" && piston.blockId != "minecraft:sticky_piston"))
		{
			return false;
		}
		int instanceID = piston.GetInstanceID();
		if (operations.TryGetValue(instanceID, out var value))
		{
			value.desiredPower = powered;
			if (!powered && value.extending && value.age < 2)
			{
				value.drop = true;
			}
			return false;
		}
		if (Get(piston, "extended", "false") == "true" == powered)
		{
			return false;
		}
		Vector3Int vector3Int = MinecraftBlockConnections.Facing(Get(piston, "facing", "north"));
		Plan plan;
		if (powered)
		{
			if (!ResolvePlan(piston, extending: true, out plan))
			{
				return false;
			}
		}
		else
		{
			plan = new Plan
			{
				direction = -vector3Int
			};
			if (piston.blockId == "minecraft:sticky_piston" && !dropping.Remove(instanceID))
			{
				MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(piston.cell + vector3Int * 2);
				if (minecraftPlacedBlock != null && (Property(minecraftPlacedBlock.blockId).reaction == "PUSH_PULL" || minecraftPlacedBlock.blockId == "minecraft:piston" || minecraftPlacedBlock.blockId == "minecraft:sticky_piston") && ResolvePlan(piston, extending: false, out var plan2))
				{
					plan = plan2;
				}
			}
			MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(piston.cell + vector3Int);
			if (minecraftPlacedBlock2 != null && minecraftPlacedBlock2.blockId == "minecraft:piston_head")
			{
				world.RemoveForPriming(minecraftPlacedBlock2, dropContents: false, notifyPiston: false);
			}
		}
		Operation operation = new Operation
		{
			piston = piston,
			extending = powered,
			desiredPower = powered,
			direction = plan.direction
		};
		foreach (MinecraftPlacedBlock item in plan.destroy)
		{
			Pop(item);
		}
		MinecraftPlacedBlock[] array = plan.push.OrderByDescending((MinecraftPlacedBlock b) => Dot(b.cell, plan.direction)).ToArray();
		foreach (MinecraftPlacedBlock minecraftPlacedBlock3 in array)
		{
			Vector3 position = minecraftPlacedBlock3.transform.position;
			Vector3Int destination = minecraftPlacedBlock3.cell + plan.direction;
			if (!world.MovePlacedBlock(minecraftPlacedBlock3, destination))
			{
				throw new InvalidOperationException("Resolved piston destination unexpectedly became occupied");
			}
			operation.moving.Add(new Motion
			{
				block = minecraftPlacedBlock3,
				from = position,
				to = minecraftPlacedBlock3.transform.position
			});
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(piston.state);
		dictionary["extended"] = (powered ? "true" : "false");
		world.UpdatePlacedState(piston, dictionary);
		if (powered)
		{
			Dictionary<string, string> state = new Dictionary<string, string>
			{
				{
					"facing",
					Get(piston, "facing", "north")
				},
				{
					"type",
					(piston.blockId == "minecraft:sticky_piston") ? "sticky" : "normal"
				},
				{ "short", "false" }
			};
			if (world.PlaceFromFalling(piston.cell + vector3Int, "minecraft:piston_head", state))
			{
				MinecraftPlacedBlock minecraftPlacedBlock4 = world.BlockAt(piston.cell + vector3Int);
				operation.moving.Add(new Motion
				{
					block = minecraftPlacedBlock4,
					from = MinecraftBlockWorld.CellOrigin(piston.cell),
					to = minecraftPlacedBlock4.transform.position
				});
			}
		}
		foreach (Motion item2 in operation.moving)
		{
			if (item2.block != null)
			{
				item2.block.transform.position = item2.from;
				MinecraftFluidVisual[] componentsInChildren = item2.block.GetComponentsInChildren<MinecraftFluidVisual>();
				for (int num = 0; num < componentsInChildren.Length; num++)
				{
					componentsInChildren[num].gameObject.SetActive(value: false);
				}
			}
		}
		operations.Add(instanceID, operation);
		Physics.SyncTransforms();
		foreach (Motion item3 in operation.moving)
		{
			world.RefreshPlacedCollision(item3.block);
		}
		MinecraftAudio.PlayAt(powered ? "block.piston.extend" : "block.piston.contract", piston.transform.position, 0.5f, 0.6f + UnityEngine.Random.value * (powered ? 0.25f : 0.15f));
		return true;
	}

	private void Pop(MinecraftPlacedBlock block)
	{
		if (block == null)
		{
			return;
		}
		Vector3 worldPosition = block.transform.position + Vector3.one * 1.25f;
		MinecraftPairedBlocks component = GetComponent<MinecraftPairedBlocks>();
		if (component != null && component.RemovePair(block, new MinecraftItemStack(), MinecraftCommandRules.GetBool("block_drops"), obeyHarvest: false, out var drops))
		{
			foreach (MinecraftItemStack item in drops)
			{
				MinecraftDroppedItem.SpawnAt(GetComponent<MinecraftInventory>(), item, worldPosition);
			}
			return;
		}
		if (MinecraftCommandRules.GetBool("block_drops"))
		{
			foreach (MinecraftItemStack drop in MinecraftBlockCatalog.GetDrops(block.blockId, new MinecraftItemStack(), block.state))
			{
				MinecraftDroppedItem.SpawnAt(GetComponent<MinecraftInventory>(), drop, worldPosition);
			}
		}
		world.RemoveForPriming(block);
	}

	public void Tick()
	{
		if (!active || !manager.isMinecraftMode || manager.WorldPaused || operations.Count == 0)
		{
			return;
		}
		KeyValuePair<int, Operation>[] array = operations.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<int, Operation> keyValuePair = array[i];
			Operation value = keyValuePair.Value;
			float t = Mathf.Min(1f, (float)(++value.age) * 0.5f);
			foreach (Motion item in value.moving)
			{
				if (!(item.block == null))
				{
					Vector3 vector = Vector3.Lerp(item.from, item.to, t);
					Vector3 delta = vector - item.block.transform.position;
					CarryOnHoney(item.block, delta, value.direction);
					PushEntities(item.block, delta, value.direction);
					item.block.transform.position = vector;
					world.RefreshPlacedCollision(item.block);
				}
			}
			if (value.age < 2)
			{
				continue;
			}
			operations.Remove(keyValuePair.Key);
			if (value.drop)
			{
				dropping.Add(keyValuePair.Key);
			}
			foreach (Motion item2 in value.moving)
			{
				if (item2.block != null && Get(item2.block, "waterlogged") == "true")
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>(item2.block.state);
					dictionary["waterlogged"] = "false";
					world.UpdatePlacedState(item2.block, dictionary);
				}
			}
			if (value.piston != null && value.desiredPower != value.extending)
			{
				ApplyPower(value.piston, value.desiredPower);
			}
		}
		Physics.SyncTransforms();
	}

	private void CarryOnHoney(MinecraftPlacedBlock block, Vector3 delta, Vector3Int direction)
	{
		if (block.blockId != "minecraft:honey_block" || direction.y != 0)
		{
			return;
		}
		float num = 2.5f;
		Vector3 vector = block.transform.position + Vector3.up * (0.9375f * num);
		Vector3 vector2 = block.transform.position + new Vector3(1f, 1.500001f, 1f) * num;
		if (motor.Simulation != null && motor.Simulation.onGround && !manager.isSpectator)
		{
			Vector3 vector3 = motor.ToWorld(motor.Simulation.position);
			if (vector3.x >= vector.x && vector3.x <= vector2.x && vector3.z >= vector.z && vector3.z <= vector2.z && vector3.y >= vector.y - 0.001f && vector3.y < vector2.y)
			{
				motor.ApplyPistonPush(motor.ToBlocks(delta));
			}
		}
		MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
		foreach (MinecraftNpcHealth minecraftNpcHealth in array)
		{
			if (minecraftNpcHealth != null && minecraftNpcHealth.IsAvailable && !minecraftNpcHealth.PhysicsOwnsMotion)
			{
				Vector3 feetPosition = minecraftNpcHealth.FeetPosition;
				if (feetPosition.x >= vector.x && feetPosition.x <= vector2.x && feetPosition.z >= vector.z && feetPosition.z <= vector2.z && Mathf.Abs(feetPosition.y - vector.y) < 0.01f * num)
				{
					minecraftNpcHealth.PushByPiston(delta);
				}
			}
		}
	}

	private void PushEntities(MinecraftPlacedBlock block, Vector3 delta, Vector3Int direction)
	{
		if (delta.sqrMagnitude < 1E-08f)
		{
			return;
		}
		foreach (Bounds collisionBox in MinecraftBlockCatalog.GetCollisionBoxes(block.blockId, block.state))
		{
			Bounds bounds = new Bounds(block.transform.position + collisionBox.center * 2.5f, collisionBox.size * 2.5f);
			Bounds bounds2 = new Bounds(bounds.center + delta, bounds.size);
			Bounds sweep = bounds;
			sweep.Encapsulate(bounds2);
			if (motor.Simulation != null && !manager.isSpectator)
			{
				DBox bounds3 = motor.Simulation.Bounds;
				float num = PushDistance(entity: new Bounds(motor.ToWorld((bounds3.min + bounds3.max) * 0.5), motor.ToWorld(bounds3.max - bounds3.min)), sweep: sweep, moved: bounds2, direction: direction, maximum: delta.magnitude);
				if (num > 0f)
				{
					motor.ApplyPistonPush(motor.ToBlocks((Vector3)direction * num));
				}
				if (num > 0f && block.blockId == "minecraft:slime_block")
				{
					int num2 = ((direction.x == 0) ? ((direction.y != 0) ? 1 : 2) : 0);
					motor.Simulation.velocity.Set(num2, direction[num2]);
				}
			}
			MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
			foreach (MinecraftNpcHealth minecraftNpcHealth in array)
			{
				if (minecraftNpcHealth != null && minecraftNpcHealth.IsAvailable)
				{
					float num3 = PushDistance(sweep, bounds2, minecraftNpcHealth.BodyBounds, direction, delta.magnitude);
					if (num3 > 0f)
					{
						minecraftNpcHealth.PushByPiston((Vector3)direction * num3);
					}
				}
			}
		}
	}

	private static float PushDistance(Bounds sweep, Bounds moved, Bounds entity, Vector3Int direction, float maximum)
	{
		if (sweep.min.x >= entity.max.x - 1E-06f || sweep.max.x <= entity.min.x + 1E-06f || sweep.min.y >= entity.max.y - 1E-06f || sweep.max.y <= entity.min.y + 1E-06f || sweep.min.z >= entity.max.z - 1E-06f || sweep.max.z <= entity.min.z + 1E-06f)
		{
			return 0f;
		}
		int index = ((direction.x == 0) ? ((direction.y != 0) ? 1 : 2) : 0);
		float num = ((direction[index] > 0) ? (moved.max[index] - entity.min[index]) : (entity.max[index] - moved.min[index]));
		if (!(num > 0f))
		{
			return 0f;
		}
		return Mathf.Min(num, maximum) + 0.024999999f;
	}
}
