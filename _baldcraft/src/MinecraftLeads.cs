using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(450)]
public sealed class MinecraftLeads : MonoBehaviour
{
	private sealed class End
	{
		public MinecraftNpcHealth npc;

		public MinecraftBoats.Boat boat;

		public Knot knot;

		public bool player;

		public object Key
		{
			get
			{
				if ((object)npc == null)
				{
					if (boat == null)
					{
						if (knot == null)
						{
							return null;
						}
						return knot;
					}
					return boat;
				}
				return npc;
			}
		}
	}

	private sealed class Knot
	{
		public Vector3Int cell;

		public GameObject root;
	}

	private sealed class Link
	{
		public End child;

		public End holder;

		public float angularMomentum;

		public bool elastic;

		public GameObject visual;

		public Mesh mesh;

		public readonly Vector3[] vertices = new Vector3[400];

		public readonly Color[] colors = new Color[400];

		public int strips;

		public Vector3 lastChild;

		public Vector3 lastHolder;

		public readonly NavMeshPath path = new NavMeshPath();

		public Vector3[] pathCorners;

		public Vector3 pathGoal;

		public int pathAge;

		public int pathCorner;
	}

	private readonly Dictionary<object, Link> links = new Dictionary<object, Link>();

	private readonly Dictionary<Vector3Int, Knot> knots = new Dictionary<Vector3Int, Knot>();

	private readonly List<Link> pending = new List<Link>();

	private readonly List<Knot> staleKnots = new List<Knot>();

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private MinecraftEntityWorld entities;

	private MinecraftBoats boats;

	private MinecraftBlockWorld world;

	private GameObject root;

	private Material material;

	private bool active;

	private static readonly Dictionary<int, int[]> Indices = new Dictionary<int, int[]>
	{
		{
			1,
			MakeIndices(1)
		},
		{
			4,
			MakeIndices(4)
		}
	};

	private static MinecraftLeads Current => MinecraftIntegrationManager.Instance?.GetComponent<MinecraftLeads>();

	private void Awake()
	{
		Resolve();
	}

	private void Resolve()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		motor = GetComponent<MinecraftPlayerController>();
		inventory = GetComponent<MinecraftInventory>();
		entities = GetComponent<MinecraftEntityWorld>();
		boats = GetComponent<MinecraftBoats>();
		world = GetComponent<MinecraftBlockWorld>();
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		if (root == null)
		{
			root = new GameObject("Minecraft leads");
		}
		root.SetActive(value: true);
	}

	public void ExitMode()
	{
		active = false;
		foreach (Link value in links.Values)
		{
			if (value.child.npc != null)
			{
				value.child.npc.ReleaseLeashMotion();
			}
		}
		if (root != null)
		{
			root.SetActive(value: false);
		}
	}

	public static bool IsLeashed(MinecraftNpcHealth npc)
	{
		if (npc != null && Current != null)
		{
			return Current.links.ContainsKey(npc);
		}
		return false;
	}

	public static MinecraftNpcHealth HolderNpc(MinecraftNpcHealth npc)
	{
		if (!(npc != null) || !(Current != null) || !Current.links.TryGetValue(npc, out var value))
		{
			return null;
		}
		return value.holder.npc;
	}

	public static Vector3? HolderPosition(MinecraftNpcHealth npc)
	{
		if (!(npc != null) || !(Current != null) || !Current.links.TryGetValue(npc, out var value))
		{
			return null;
		}
		return Current.Feet(value.holder);
	}

	public bool AttachNpc(MinecraftNpcHealth child, MinecraftNpcHealth holder, bool playerHolder = false)
	{
		if (child == null || !child.IsAvailable || (!playerHolder && (holder == null || !holder.IsAvailable)) || child == holder)
		{
			return false;
		}
		return Attach(new End
		{
			npc = child
		}, playerHolder ? new End
		{
			player = true
		} : new End
		{
			npc = holder
		});
	}

	private bool Available(End end)
	{
		if (end != null)
		{
			if (!end.player)
			{
				if (!(end.npc != null))
				{
					if (end.boat == null)
					{
						if (end.knot != null && end.knot.root != null)
						{
							return IsFence(end.knot.cell);
						}
						return false;
					}
					if (end.boat.gameObject != null)
					{
						return boats.Boats.Contains(end.boat);
					}
					return false;
				}
				return end.npc.IsAvailable;
			}
			if (!manager.isSpectator)
			{
				return !GetComponent<MinecraftPlayerStats>().IsDead;
			}
			return false;
		}
		return false;
	}

	private float Width(End end)
	{
		if (!end.player)
		{
			if (!(end.npc != null))
			{
				if (end.boat == null)
				{
					return 0.375f;
				}
				return 1.375f;
			}
			return end.npc.BodyBounds.size.x / motor.unitsPerBlock;
		}
		return 0.6f;
	}

	private float Height(End end)
	{
		if (!end.player)
		{
			if (!(end.npc != null))
			{
				if (end.boat == null)
				{
					return 0.5f;
				}
				return 0.5625f;
			}
			return end.npc.BodyBounds.size.y / motor.unitsPerBlock;
		}
		return (float)motor.Simulation.Height;
	}

	private Vector3 Feet(End end)
	{
		if (!end.player)
		{
			if (!(end.npc != null))
			{
				if (end.boat == null)
				{
					return MinecraftBlockWorld.CellOrigin(end.knot.cell) + new Vector3(0.5f, 0.375f, 0.5f) * motor.unitsPerBlock;
				}
				return motor.ToWorld(end.boat.position);
			}
			return end.npc.FeetPosition;
		}
		return base.transform.position;
	}

	private Vector3 Center(End end)
	{
		return Feet(end) + Vector3.up * Height(end) * motor.unitsPerBlock / 2f;
	}

	private float Yaw(End end)
	{
		if (!end.player)
		{
			if (!(end.npc != null))
			{
				if (end.boat == null)
				{
					return 0f;
				}
				return end.boat.yaw;
			}
			return end.npc.transform.eulerAngles.y;
		}
		return base.transform.eulerAngles.y;
	}

	private void Rotate(End end, float degrees)
	{
		if (end.npc != null)
		{
			end.npc.transform.rotation = Quaternion.Euler(0f, degrees, 0f);
		}
		else if (end.boat != null)
		{
			end.boat.yaw = degrees;
		}
	}

	private Vector3 Velocity(End end)
	{
		DVec dVec = (end.player ? motor.Simulation.velocity : ((end.npc != null) ? entities.LeashVelocity(end.npc) : ((end.boat != null) ? end.boat.velocity : default(DVec))));
		return new Vector3((float)dVec.x, (float)dVec.y, (float)dVec.z);
	}

	private bool Happy(End end)
	{
		if (end.npc != null)
		{
			return end.npc.EntityId == "minecraft:happy_ghast";
		}
		return false;
	}

	private float ElasticDistance(End end)
	{
		return Happy(end) ? 10 : 6;
	}

	private float SnapDistance(End end)
	{
		return Happy(end) ? 16 : 12;
	}

	private bool CanAttach(End child, End holder)
	{
		if (Available(child) && Available(holder) && child.Key != holder.Key)
		{
			return (Center(child) - Center(holder)).sqrMagnitude <= Mathf.Pow(SnapDistance(child) * motor.unitsPerBlock, 2f);
		}
		return false;
	}

	private bool IsFence(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null)
		{
			return MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "fences");
		}
		return false;
	}

	private bool Attach(End child, End holder)
	{
		if (!CanAttach(child, holder))
		{
			return false;
		}
		End end = holder;
		HashSet<object> hashSet = new HashSet<object>();
		Link value;
		while (end.Key != null && links.TryGetValue(end.Key, out value))
		{
			if (end.Key == child.Key || !hashSet.Add(end.Key))
			{
				return false;
			}
			end = value.holder;
		}
		if (end.Key == child.Key)
		{
			return false;
		}
		if (child.npc != null && child.npc.IsMounted)
		{
			entities.DismountForLeash(child.npc);
		}
		if (links.TryGetValue(child.Key, out var value2))
		{
			value2.holder = holder;
			value2.elastic = false;
			value2.angularMomentum = 0f;
			RemoveEmptyKnots();
			return true;
		}
		if (root == null)
		{
			EnterMode();
		}
		Link link = new Link
		{
			child = child,
			holder = holder,
			lastChild = Feet(child),
			lastHolder = Feet(holder)
		};
		link.visual = new GameObject("26.3 lead");
		link.visual.transform.SetParent(root.transform, worldPositionStays: false);
		link.mesh = new Mesh
		{
			name = "26.3 lead ribbon"
		};
		link.mesh.MarkDynamic();
		link.visual.AddComponent<MeshFilter>().sharedMesh = link.mesh;
		if (material == null)
		{
			material = new Material(Resources.Load<Shader>("MinecraftLeash"));
		}
		link.visual.AddComponent<MeshRenderer>().sharedMaterial = material;
		links[child.Key] = link;
		return true;
	}

	private void Detach(Link link, bool drop, bool sound = false)
	{
		if (links.Remove(link.child.Key))
		{
			Vector3 vector = ((link.child.npc != null) ? link.child.npc.FeetPosition : ((link.child.boat != null) ? motor.ToWorld(link.child.boat.position) : link.lastChild));
			if (drop)
			{
				MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack("minecraft:lead"), vector);
			}
			if (link.child.npc != null)
			{
				link.child.npc.ReleaseLeashMotion();
			}
			if (link.visual != null)
			{
				Object.Destroy(link.visual);
			}
			if (link.mesh != null)
			{
				Object.Destroy(link.mesh);
			}
			if (sound)
			{
				MinecraftAudio.PlayAt("item.lead.untied", vector);
			}
			RemoveEmptyKnots();
		}
	}

	private void RemoveEmptyKnots()
	{
		staleKnots.Clear();
		foreach (Knot knot in knots.Values)
		{
			if (!links.Values.Any((Link l) => l.holder.knot == knot))
			{
				staleKnots.Add(knot);
			}
		}
		foreach (Knot staleKnot in staleKnots)
		{
			knots.Remove(staleKnot.cell);
			if (staleKnot.root != null)
			{
				Object.Destroy(staleKnot.root);
			}
		}
		staleKnots.Clear();
	}

	private Knot GetKnot(Vector3Int cell)
	{
		if (knots.TryGetValue(cell, out var value))
		{
			return value;
		}
		value = new Knot
		{
			cell = cell,
			root = new GameObject("Minecraft lead knot")
		};
		value.root.transform.SetParent(root.transform, worldPositionStays: false);
		value.root.transform.position = MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0.375f, 0.5f) * motor.unitsPerBlock;
		MinecraftEntityPose minecraftEntityPose = MinecraftEntityModels.Create(value.root.transform, "leash_knot", motor.unitsPerBlock);
		if (minecraftEntityPose.transform.childCount > 0)
		{
			minecraftEntityPose.transform.GetChild(0).localPosition = Vector3.zero;
		}
		knots[cell] = value;
		return value;
	}

	private bool TransferPlayerLeads(End holder)
	{
		bool result = false;
		Link[] array = links.Values.ToArray();
		foreach (Link link in array)
		{
			if (link.holder.player && link.child.Key != holder.Key && WithinScan(link.child, holder) && CanAttach(link.child, holder) && Attach(link.child, holder))
			{
				result = true;
			}
		}
		return result;
	}

	private bool WithinScan(End a, End b)
	{
		Vector3 vector = (Center(a) - Center(b)) / motor.unitsPerBlock;
		if (Mathf.Abs(vector.x) <= 16f && Mathf.Abs(vector.y) <= 16f)
		{
			return Mathf.Abs(vector.z) <= 16f;
		}
		return false;
	}

	public bool TryUse(int slot)
	{
		if (!active || manager.InputBlocked || manager.isSpectator)
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		string text = ((slot2 == null || slot2.IsEmpty) ? "" : slot2.id);
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		float reach = (GetComponent<MinecraftCombat>().BaseAttackRange + (float)(manager.isCreative ? 2 : 0)) * motor.unitsPerBlock;
		Knot knot;
		float distance;
		End end = Pick(ray, reach, out knot, out distance);
		bool key = MinecraftOptions.GetKey("sneak");
		if (knot != null)
		{
			End end2 = new End
			{
				knot = knot
			};
			bool flag;
			if (text == "minecraft:shears")
			{
				flag = Shear(end2, slot);
			}
			else
			{
				flag = TransferPlayerLeads(end2);
				if (!flag && !key)
				{
					Link[] array = links.Values.ToArray();
					foreach (Link link in array)
					{
						if (link.holder.knot == knot && CanAttach(link.child, new End
						{
							player = true
						}))
						{
							flag |= Attach(link.child, new End
							{
								player = true
							});
						}
					}
				}
				if (flag)
				{
					MinecraftAudio.PlayAt("item.lead.tied", Feet(end2));
					MinecraftSculk.Emit(10, Feet(end2), player: true);
				}
			}
			if (flag)
			{
				motor.TriggerSwing();
				return true;
			}
		}
		if (end != null && TryInteract(end, slot, text, key))
		{
			motor.TriggerSwing();
			return true;
		}
		if (end == null && MinecraftLargeFireball.RaycastSolid(motor, ray, world.EffectiveInteractionRange * motor.unitsPerBlock, out var nearest))
		{
			MinecraftPlacedBlock componentInParent = nearest.collider.GetComponentInParent<MinecraftPlacedBlock>();
			if (componentInParent == null || !MinecraftBlockCatalog.HasTag(componentInParent.blockId, "fences"))
			{
				return false;
			}
			if (!links.Values.Any((Link l) => l.holder.player))
			{
				return false;
			}
			End end3 = new End
			{
				knot = GetKnot(componentInParent.cell)
			};
			if (TransferPlayerLeads(end3))
			{
				MinecraftAudio.PlayAt("item.lead.tied", Feet(end3));
				MinecraftSculk.Emit(10, Feet(end3), player: true);
				motor.TriggerSwing();
				return true;
			}
			RemoveEmptyKnots();
		}
		return false;
	}

	public bool TryInteractNpc(MinecraftNpcHealth npc, int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (npc != null)
		{
			return TryInteract(new End
			{
				npc = npc
			}, slot, (slot2 == null || slot2.IsEmpty) ? "" : slot2.id, MinecraftOptions.GetKey("sneak"));
		}
		return false;
	}

	private bool TryInteract(End target, int slot, string item, bool secondary)
	{
		bool flag = target.npc != null && (entities.FindActor(target.npc)?.IsBaby ?? false);
		if (secondary && !flag && TransferPlayerLeads(target))
		{
			MinecraftAudio.PlayAt("item.lead.tied", Feet(target));
			MinecraftSculk.Emit(4, Feet(target), player: true);
			return true;
		}
		if (item == "minecraft:shears" && Shear(target, slot))
		{
			return true;
		}
		if (links.TryGetValue(target.Key, out var value) && value.holder.player)
		{
			Detach(value, !manager.isCreative, sound: true);
			MinecraftSculk.Emit(6, Feet(target), player: true);
			return true;
		}
		if (item != "minecraft:lead" || !CanAttach(target, new End
		{
			player = true
		}))
		{
			return false;
		}
		if (value != null)
		{
			Detach(value, drop: true);
		}
		if (!Attach(target, new End
		{
			player = true
		}))
		{
			return false;
		}
		inventory.Remove(slot, 1);
		MinecraftAudio.PlayAt("item.lead.tied", Feet(target));
		return true;
	}

	private bool Shear(End target, int slot)
	{
		Link[] array = links.Values.Where((Link l) => l.child.Key == target.Key || l.holder.Key == target.Key).ToArray();
		if (array.Length == 0)
		{
			return false;
		}
		Link[] array2 = array;
		foreach (Link link in array2)
		{
			Detach(link, drop: true);
		}
		if (!manager.isCreative)
		{
			inventory.DamageSlot(slot, 1);
		}
		MinecraftAudio.PlayAt("item.shears.snip", Feet(target));
		MinecraftSculk.Emit(6, Feet(target), player: true);
		return true;
	}

	private End Pick(Ray ray, float reach, out Knot knot, out float distance)
	{
		knot = null;
		distance = reach;
		End result = null;
		if (MinecraftLargeFireball.RaycastSolid(motor, ray, reach, out var nearest))
		{
			distance = nearest.distance;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable && item.IntersectAttackRay(ray, 0f, out var distance2) && !(distance2 > distance))
			{
				result = new End
				{
					npc = item
				};
				distance = distance2;
			}
		}
		foreach (MinecraftBoats.Boat boat in boats.Boats)
		{
			if (!(boat.gameObject == null))
			{
				DBox dBox = MinecraftBoats.BoundsAt(boat.position);
				if (new Bounds(motor.ToWorld((dBox.min + dBox.max) * 0.5), motor.ToWorld(dBox.max - dBox.min)).IntersectRay(ray, out var distance3) && distance3 <= distance)
				{
					result = new End
					{
						boat = boat
					};
					distance = distance3;
				}
			}
		}
		foreach (Knot value in knots.Values)
		{
			Vector3 vector = Feet(new End
			{
				knot = value
			});
			if (new Bounds(vector + Vector3.up * 0.25f * motor.unitsPerBlock, new Vector3(0.375f, 0.5f, 0.375f) * motor.unitsPerBlock).IntersectRay(ray, out var distance4) && distance4 <= distance + 0.001f)
			{
				result = null;
				knot = value;
				distance = distance4;
			}
		}
		return result;
	}

	private Knot TargetKnot()
	{
		if (!active || knots.Count == 0 || manager.InputBlocked || manager.isSpectator)
		{
			return null;
		}
		Pick(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), (GetComponent<MinecraftCombat>().BaseAttackRange + (float)(manager.isCreative ? 2 : 0)) * motor.unitsPerBlock, out var knot, out var _);
		return knot;
	}

	public bool HasAttackTarget()
	{
		return TargetKnot() != null;
	}

	public bool TryAttack()
	{
		Knot knot = TargetKnot();
		if (knot == null)
		{
			return false;
		}
		Vector3 position = Feet(new End
		{
			knot = knot
		});
		Link[] array = links.Values.Where((Link l) => l.holder.knot == knot).ToArray();
		foreach (Link link in array)
		{
			Detach(link, !manager.isCreative);
		}
		MinecraftAudio.PlayAt("item.lead.untied", position);
		motor.TriggerSwing();
		return true;
	}

	public bool FollowTarget(MinecraftNpcHealth npc, out Vector3 destination, out bool elastic)
	{
		destination = ((npc != null) ? npc.FeetPosition : Vector3.zero);
		elastic = false;
		if (npc == null || !links.TryGetValue(npc, out var value) || !Available(value.holder))
		{
			return false;
		}
		elastic = value.elastic;
		Vector3 vector = Feet(value.holder) - npc.FeetPosition;
		float magnitude = vector.magnitude;
		destination = npc.FeetPosition + vector.normalized * Mathf.Max(magnitude - 2f * motor.unitsPerBlock, 0f);
		return true;
	}

	public void Tick()
	{
		if (!active || manager.WorldPaused)
		{
			return;
		}
		entities.TickLeashPassengers();
		pending.Clear();
		pending.AddRange(links.Values);
		foreach (Link item in pending)
		{
			if (!links.ContainsKey(item.child.Key))
			{
				continue;
			}
			if (!Available(item.child) || !Available(item.holder))
			{
				Detach(item, MinecraftCommandRules.GetBool("entity_drops"));
				continue;
			}
			item.lastChild = Feet(item.child);
			item.lastHolder = Feet(item.holder);
			float num = Vector3.Distance(Center(item.child), Center(item.holder)) / motor.unitsPerBlock;
			if (num > SnapDistance(item.child))
			{
				MinecraftAudio.PlayAt("item.lead.break", Feet(item.holder));
				Detach(item, drop: true);
				continue;
			}
			bool quad = item.child.boat != null && Happy(item.holder);
			item.elastic = false;
			if (num > ElasticDistance(item.child) - Width(item.child) - Width(item.holder))
			{
				item.elastic = Pull(item, quad);
			}
			if (!item.elastic && item.child.npc != null && item.child.npc.IsSchoolNpc)
			{
				FollowNative(item);
			}
			float degrees = Yaw(item.child) - item.angularMomentum;
			Rotate(item.child, degrees);
			bool flag = ((item.child.boat != null) ? item.child.boat.grounded : (item.child.npc != null && entities.LeashGrounded(item.child.npc)));
			bool flag2 = GetComponent<MinecraftFluids>().At(MinecraftBlockWorld.WorldCell(Feet(item.child))).kind != null;
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(MinecraftBlockWorld.WorldCell(Feet(item.child) - Vector3.up * 0.001f * motor.unitsPerBlock));
			float num2 = ((!(minecraftPlacedBlock != null)) ? 0.6f : (MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId)?.friction ?? 0.6f));
			item.angularMomentum *= (flag ? (num2 * 0.91f) : (flag2 ? 0.8f : 0.91f));
		}
		pending.Clear();
	}

	private void FollowNative(Link link)
	{
		MinecraftNpcHealth npc = link.child.npc;
		Vector3 vector = (Feet(link.holder) - npc.FeetPosition) / motor.unitsPerBlock;
		if (vector.magnitude <= 2f)
		{
			npc.ReleaseLeashMotion();
			return;
		}
		Vector3 vector2 = npc.FeetPosition + vector.normalized * (vector.magnitude - 2f) * motor.unitsPerBlock;
		if (--link.pathAge <= 0 || (vector2 - link.pathGoal).sqrMagnitude > motor.unitsPerBlock * motor.unitsPerBlock)
		{
			link.pathAge = 10;
			link.pathGoal = vector2;
			link.pathCorners = null;
			link.pathCorner = 1;
			if (NavMesh.SamplePosition(npc.FeetPosition, out var hit, motor.unitsPerBlock * 2f, -1) && NavMesh.SamplePosition(vector2, out var hit2, motor.unitsPerBlock * 2f, -1) && NavMesh.CalculatePath(hit.position, hit2.position, -1, link.path))
			{
				link.pathCorners = link.path.corners;
			}
		}
		if (link.pathCorners != null && link.pathCorners.Length > 1)
		{
			while (link.pathCorner < link.pathCorners.Length - 1 && (link.pathCorners[link.pathCorner] - npc.FeetPosition).sqrMagnitude < 0.25f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				link.pathCorner++;
			}
			vector = link.pathCorners[Mathf.Min(link.pathCorner, link.pathCorners.Length - 1)] - npc.FeetPosition;
		}
		vector.y = 0f;
		Vector3 vector3 = vector.normalized * 0.0625f;
		npc.ApplyLeashPull(new DVec(vector3.x, 0.0, vector3.z));
	}

	private bool Pull(Link link, bool quad)
	{
		Vector3 zero = Vector3.zero;
		float num = 0f;
		int num2 = ((!quad) ? 1 : 4);
		int num3 = 0;
		float num4 = ElasticDistance(link.child);
		Vector3 vector = Velocity(link.child);
		for (int i = 0; i < num2; i++)
		{
			Vector3 vector2 = PhysicsOffset(link.child, i, quad, child: true);
			Vector3 vector3 = PhysicsOffset(link.holder, i, quad, child: false);
			Vector3 vector4 = (Feet(link.holder) - Feet(link.child)) / motor.unitsPerBlock + vector3 - vector2;
			float magnitude = vector4.magnitude;
			if (!(magnitude < num4))
			{
				Vector3 vector5 = vector4.normalized * (magnitude - num4);
				num += vector2.z * vector5.x - vector2.x * vector5.z;
				if (Vector3.Dot(vector, vector5) >= 0f)
				{
					vector5 *= 0.3f;
				}
				zero += vector5;
				num3++;
			}
		}
		if (num3 == 0)
		{
			return false;
		}
		if (quad)
		{
			zero *= 0.25f;
			num *= 0.25f;
		}
		link.angularMomentum += num * 10f;
		zero = Vector3.Scale(zero, new Vector3(0.8f, 0.2f, 0.8f)) + (Velocity(link.holder) - vector) * 0.11f;
		DVec dVec = new DVec(zero.x, zero.y, zero.z);
		if (link.child.npc != null)
		{
			entities.ApplyLeashImpulse(link.child.npc, dVec);
		}
		else if (link.child.boat != null)
		{
			link.child.boat.velocity += dVec;
		}
		return true;
	}

	private Vector3 PhysicsOffset(End end, int index, bool quad, bool child)
	{
		Vector3 a = (quad ? new Vector3((index < 2) ? (-0.5f) : 0.5f, 0.5f, (index == 0 || index == 3) ? 0.5f : (-0.5f)) : new Vector3(0f, 0.5f, child ? 0.5f : 0f));
		a = Vector3.Scale(a, new Vector3(Width(end), Height(end), Width(end)));
		return Quaternion.Euler(0f, Yaw(end), 0f) * a;
	}

	private Vector3 RenderFeet(End end)
	{
		if (!end.player)
		{
			if (!(end.npc != null))
			{
				if (end.boat == null)
				{
					return Feet(end);
				}
				return end.boat.gameObject.transform.position;
			}
			return entities.LeashRenderFeet(end.npc, motor.RenderAlpha);
		}
		return base.transform.position;
	}

	private float RenderYaw(End end)
	{
		if (!(end.npc != null))
		{
			if (end.boat == null)
			{
				return Yaw(end);
			}
			return end.boat.gameObject.transform.eulerAngles.y;
		}
		return entities.LeashRenderYaw(end.npc);
	}

	private Vector3 RenderPoint(End end, bool child, int index, bool quad)
	{
		float num = Width(end);
		float num2 = Height(end);
		Vector3 vector;
		if (quad)
		{
			float num3 = (child ? 0.382f : (15f / 32f));
			float num4 = (child ? 0.64f : 0.4375f);
			float num5 = (child ? 0f : (-1f / 32f));
			float num6 = (child ? 0.88f : (1f / 32f));
			vector = new Vector3(((index < 2) ? (0f - num3) : num3) * num, num6 * num2, (((index == 0 || index == 3) ? num4 : (0f - num4)) + num5) * num);
		}
		else if (end.player)
		{
			vector = new Vector3(-0.22f, num2 - 1f, motor.isSneaking ? (-0.2f) : 0.07f);
			if (motor.isSwimming)
			{
				vector = Quaternion.Euler(manager.minecraftCamera.GetComponent<MinecraftCamera>().xRotation, 0f, 0f) * new Vector3(-0.22f, 0.2f, -0.15f);
			}
			else if (motor.isGliding)
			{
				vector = Quaternion.Euler(manager.minecraftCamera.GetComponent<MinecraftCamera>().xRotation, 0f, 0f) * new Vector3(-0.22f, -0.11f, 0.85f);
			}
		}
		else if (end.knot != null)
		{
			vector = new Vector3(0f, 0.2f, 0f);
		}
		else if (end.boat != null)
		{
			vector = (child ? new Vector3(0f, 0.88f * num2, 0.64f * num) : new Vector3(0f, 0.595f * num2, 0f));
		}
		else if (child && Happy(end))
		{
			vector = Vector3.zero;
		}
		else
		{
			float num7 = entities.LeashEyeHeight(end.npc);
			string entityId = end.npc.EntityId;
			vector = ((!child && (entityId == "minecraft:villager" || entityId == "minecraft:wandering_trader")) ? new Vector3(0f, num2 - 1f, 0.2f) : ((child && (entityId == "minecraft:llama" || entityId == "minecraft:trader_llama")) ? new Vector3(0f, num7 * 0.75f, num * 0.5f) : ((child && entityId == "minecraft:pig") ? new Vector3(0f, num7 * 0.6f, num * 0.4f) : ((child && entityId == "minecraft:snow_golem") ? new Vector3(0f, num7 * 0.75f, num * 0.4f) : ((!child || !(entityId == "minecraft:iron_golem")) ? (child ? new Vector3(0f, num7, num * 0.4f) : new Vector3(0f, num7 * 0.7f, 0f)) : new Vector3(0f, num7 * 0.875f, num * 0.4f))))));
		}
		return RenderFeet(end) + Quaternion.Euler(0f, RenderYaw(end), 0f) * vector * motor.unitsPerBlock;
	}

	private void LateUpdate()
	{
		if (!active || manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		foreach (Link value in links.Values)
		{
			if (Available(value.child) && Available(value.holder))
			{
				bool flag = value.child.boat != null && Happy(value.holder);
				int num = ((!flag) ? 1 : 4);
				for (int i = 0; i < num; i++)
				{
					Ribbon(value, RenderPoint(value.child, child: true, i, flag), RenderPoint(value.holder, child: false, i, flag), i * 100, !flag);
				}
				value.mesh.Clear();
				value.mesh.SetVertices(value.vertices, 0, num * 100);
				value.mesh.SetColors(value.colors, 0, num * 100);
				if (value.strips != num)
				{
					value.strips = num;
				}
				value.mesh.SetTriangles(Indices[num], 0);
				value.mesh.RecalculateBounds();
			}
		}
	}

	private static int[] MakeIndices(int strands)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < strands; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				for (int k = 0; k < 24; k++)
				{
					int num = i * 100 + j * 50 + k * 2;
					list.AddRange(new int[6]
					{
						num,
						num + 1,
						num + 2,
						num + 1,
						num + 3,
						num + 2
					});
				}
			}
		}
		return list.ToArray();
	}

	private void Ribbon(Link link, Vector3 start, Vector3 end, int first, bool slack)
	{
		Vector3 vector = end - start;
		float num = 0.05f * motor.unitsPerBlock;
		float num2 = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
		float num3 = (((double)num2 > 1E-06) ? (num / 2f / num2) : 0f);
		float num4 = vector.z * num3;
		float num5 = vector.x * num3;
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j <= 24; j++)
			{
				int num6 = ((i == 0) ? j : (24 - j));
				float num7 = (float)num6 / 24f;
				float y = (slack ? ((vector.y > 0f) ? (vector.y * num7 * num7) : (vector.y - vector.y * (1f - num7) * (1f - num7))) : (vector.y * num7));
				Vector3 vector2 = start + new Vector3(vector.x * num7, y, vector.z * num7);
				int num8 = first + i * 50 + j * 2;
				link.vertices[num8] = vector2 + new Vector3(0f - num4, (i == 0) ? num : 0f, num5);
				link.vertices[num8 + 1] = vector2 + new Vector3(num4, (i == 0) ? 0f : num, 0f - num5);
				Color color = new Color(0.5f, 0.4f, 0.3f, 1f) * ((num6 % 2 == ((i == 1) ? 1 : 0)) ? 0.7f : 1f);
				color.a = 1f;
				link.colors[num8] = (link.colors[num8 + 1] = color);
			}
		}
	}

	public void Clear()
	{
		Link[] array = links.Values.ToArray();
		foreach (Link link in array)
		{
			Detach(link, drop: false);
		}
		RemoveEmptyKnots();
		if (entities != null)
		{
			entities.ClearLeashPassengers();
		}
	}

	private void OnDestroy()
	{
		Clear();
		if (root != null)
		{
			Object.Destroy(root);
		}
		if (material != null)
		{
			Object.Destroy(material);
		}
	}
}
