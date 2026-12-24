using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.AI;

public sealed class MinecraftBoats : MonoBehaviour
{
	public enum Status
	{
		InWater = 0,
		UnderWater = 1,
		UnderFlowingWater = 2,
		OnLand = 3,
		InAir = 4
	}

	public sealed class Passenger
	{
		public MinecraftNpcHealth npc;

		public bool player;

		internal bool suspended;

		internal bool captured;

		internal float feetOffset;

		internal readonly Dictionary<Behaviour, bool> behaviours = new Dictionary<Behaviour, bool>();

		internal NavMeshAgent agent;

		internal bool agentEnabled;

		internal bool stopped;

		internal bool hadPath;

		internal Vector3 destination;
	}

	public sealed class Boat
	{
		public string id;

		public string wood;

		public GameObject gameObject;

		public BoxCollider collider;

		public MinecraftBoatModels model;

		public DVec position;

		public DVec previousPosition;

		public DVec velocity;

		public float yaw;

		public float previousYaw;

		public float deltaRotation;

		public float damage;

		public float landFriction = 0.6f;

		public float leftPaddle;

		public float rightPaddle;

		public bool paddlingLeft;

		public bool paddlingRight;

		public bool grounded;

		public int hurtTicks;

		public int hurtDirection = 1;

		public int underwaterTicks;

		public int bubbleTicks;

		public double waterLevel;

		public double lastYd;

		public Status status = Status.InAir;

		public Status oldStatus = Status.InAir;

		internal bool statusInitialized;

		public readonly List<Passenger> passengers = new List<Passenger>(2);

		public MinecraftItemStack[] storage;

		public bool PlayerControls
		{
			get
			{
				if (passengers.Count > 0)
				{
					return passengers[0].player;
				}
				return false;
			}
		}

		public bool IsRaft => wood == "bamboo";

		public bool HasChest => id.Contains("_chest_");
	}

	public const double Width = 1.375;

	public const double Height = 0.5625;

	public static readonly string[] Woods = new string[11]
	{
		"oak", "spruce", "birch", "jungle", "acacia", "dark_oak", "mangrove", "cherry", "pale_oak", "poplar",
		"bamboo"
	};

	private readonly List<Boat> boats = new List<Boat>();

	private readonly List<DBox> shapes = new List<DBox>();

	private readonly Dictionary<MinecraftNpcHealth, int> boardingCooldown = new Dictionary<MinecraftNpcHealth, int>();

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private MinecraftBlockWorld world;

	private MinecraftFluids fluids;

	private MinecraftCombat combat;

	private GameObject root;

	private bool active;

	private Boat riding;

	private Boat collisionExcluded;

	private int ticks;

	private int playerBoardingUntil;

	public static IEnumerable<string> SupportedIds => Woods.SelectMany((string w) => new string[2]
	{
		"minecraft:" + w + ((w == "bamboo") ? "_raft" : "_boat"),
		"minecraft:" + w + ((w == "bamboo") ? "_chest_raft" : "_chest_boat")
	});

	public IReadOnlyList<Boat> Boats => boats;

	public bool IsRiding
	{
		get
		{
			if (active)
			{
				return riding != null;
			}
			return false;
		}
	}

	public Boat RiddenBoat => riding;

	public static bool IsBoat(string id)
	{
		if (id != null)
		{
			return SupportedIds.Contains(MinecraftItemRegistry.NormalizeId(id));
		}
		return false;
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
		if (motor == null)
		{
			motor = GetComponent<MinecraftPlayerController>();
		}
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (world == null)
		{
			world = GetComponent<MinecraftBlockWorld>();
		}
		if (fluids == null)
		{
			fluids = GetComponent<MinecraftFluids>();
		}
		if (combat == null)
		{
			combat = GetComponent<MinecraftCombat>();
		}
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		if (root == null)
		{
			root = new GameObject("Minecraft boats");
		}
		root.SetActive(value: true);
		foreach (Boat boat in boats)
		{
			foreach (Passenger passenger in boat.passengers)
			{
				Suspend(passenger);
			}
			ApplyTransform(boat);
			PositionPassengers(boat);
		}
	}

	public void ExitMode()
	{
		foreach (Boat boat in boats)
		{
			foreach (Passenger passenger in boat.passengers)
			{
				Resume(passenger, navigation: false);
			}
		}
		active = false;
		if (root != null)
		{
			root.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		foreach (Boat boat in boats)
		{
			foreach (Passenger passenger in boat.passengers)
			{
				Resume(passenger, navigation: false);
			}
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}

	public static DBox BoundsAt(DVec feet)
	{
		return new DBox(feet + new DVec(-0.6875, 0.0, -0.6875), feet + new DVec(0.6875, 0.5625, 0.6875));
	}

	public Boat Spawn(string id, Vector3 worldFeet, float yaw = 0f)
	{
		Resolve();
		id = MinecraftItemRegistry.NormalizeId(id);
		if (!active || !manager.isMinecraftMode)
		{
			throw new MinecraftCommandException("Boats are available only in Minecraft mode");
		}
		if (!IsBoat(id))
		{
			throw new MinecraftCommandException("Boat type '" + id + "' is not implemented");
		}
		string text = id.Substring(10, id.Length - 15).Replace("_chest", "");
		Boat boat = new Boat
		{
			id = id,
			wood = text,
			position = motor.ToBlocks(worldFeet),
			previousPosition = motor.ToBlocks(worldFeet),
			yaw = yaw,
			previousYaw = yaw
		};
		GameObject gameObject = new GameObject("Minecraft " + text + " boat");
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		boat.gameObject = gameObject;
		boat.collider = gameObject.AddComponent<BoxCollider>();
		boat.collider.isTrigger = true;
		boat.collider.size = new Vector3(1.375f, 0.5625f, 1.375f) * motor.unitsPerBlock;
		boat.collider.center = Vector3.up * 0.5625f * 0.5f * motor.unitsPerBlock;
		MinecraftBoat minecraftBoat = gameObject.AddComponent<MinecraftBoat>();
		minecraftBoat.Owner = this;
		minecraftBoat.Data = boat;
		if (boat.HasChest)
		{
			boat.storage = MinecraftContainerContents.Empty(27);
		}
		boat.model = MinecraftBoatModels.Create(gameObject.transform, text, motor.unitsPerBlock, boat.HasChest);
		boats.Add(boat);
		ApplyTransform(boat);
		MinecraftCommandEntity.Register(gameObject, id, MinecraftItemRegistry.Get(id)?.displayName ?? "Boat", 0.5625f, () => motor.ToWorld(boat.position), (Vector3 p) =>
		{
			Teleport(boat, p);
		}, () =>
		{
			Remove(boat, drop: false);
		}, (float amount, string type, Vector3? source, bool creative) => Damage(boat, amount, creative));
		return boat;
	}

	public void Teleport(Boat boat, Vector3 worldFeet)
	{
		if (boat != null && boats.Contains(boat))
		{
			boat.position = (boat.previousPosition = motor.ToBlocks(worldFeet));
			boat.velocity = default;
			ApplyTransform(boat);
			PositionPassengers(boat);
		}
	}

	public void SetYaw(Boat boat, float yaw)
	{
		if (boat != null && boats.Contains(boat))
		{
			boat.yaw = (boat.previousYaw = yaw);
			boat.deltaRotation = 0f;
			ApplyTransform(boat);
			PositionPassengers(boat);
		}
	}

	public bool Damage(Boat boat, float amount, bool creative = false)
	{
		if (boat == null || !boats.Contains(boat) || amount < 0f || float.IsNaN(amount))
		{
			return false;
		}
		boat.hurtDirection = -boat.hurtDirection;
		boat.hurtTicks = 10;
		boat.damage += amount * 10f;
		if (creative || boat.damage > 40f)
		{
			Remove(boat, !creative);
		}
		return true;
	}

	public void Remove(Boat boat, bool drop, bool dropContents = true)
	{
		if (boat == null || !boats.Contains(boat))
		{
			return;
		}
		Eject(boat);
		boats.Remove(boat);
		boat.gameObject.SetActive(value: false);
		if (drop && MinecraftCommandRules.GetBool("entity_drops"))
		{
			MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack(boat.id), motor.ToWorld(boat.position));
		}
		if (dropContents && boat.storage != null && MinecraftCommandRules.GetBool("entity_drops"))
		{
			MinecraftItemStack[] storage = boat.storage;
			foreach (MinecraftItemStack minecraftItemStack in storage)
			{
				if (minecraftItemStack != null && !minecraftItemStack.IsEmpty)
				{
					MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, motor.ToWorld(boat.position));
				}
			}
		}
		UnityEngine.Object.Destroy(boat.gameObject);
	}

	public void Clear()
	{
		Boat[] array = boats.ToArray();
		foreach (Boat boat in array)
		{
			Remove(boat, drop: false, dropContents: false);
		}
	}

	public bool Mount(Boat boat)
	{
		if (!active || manager.isSpectator || manager.GetComponent<MinecraftPlayerStats>().IsDead || riding != null || ticks < playerBoardingUntil || !CanMount(boat))
		{
			return false;
		}
		GetComponent<MinecraftCushions>()?.Dismount();
		MinecraftRails component = GetComponent<MinecraftRails>();
		if ((object)component != null && component.IsRiding)
		{
			GetComponent<MinecraftRails>().Dismount();
		}
		GetComponent<MinecraftEntityWorld>()?.DismountHappyGhast();
		GetComponent<MinecraftEntityWorld>()?.DismountLlama();
		GetComponent<MinecraftEntityWorld>()?.DismountAnimal();
		boat.passengers.Insert(0, new Passenger
		{
			player = true
		});
		riding = boat;
		PositionPassengers(boat);
		return true;
	}

	private bool CanMount(Boat boat)
	{
		if (boat != null && boats.Contains(boat) && boat.passengers.Count < (boat.HasChest ? 1 : 2) && boat.underwaterTicks < 60 && boat.status != Status.UnderWater)
		{
			return boat.status != Status.UnderFlowingWater;
		}
		return false;
	}

	public bool MountNpc(Boat boat, MinecraftNpcHealth npc)
	{
		if (!active || !CanMount(boat) || npc == null || !npc.IsAvailable || npc.IsMounted || npc.EntityId == "minecraft:warden" || MinecraftEntityWorld.IsBoss(npc.EntityId) || (boardingCooldown.TryGetValue(npc, out var value) && ticks < value))
		{
			return false;
		}
		Passenger passenger = new Passenger
		{
			npc = npc
		};
		boat.passengers.Add(passenger);
		Suspend(passenger);
		PositionPassengers(boat);
		return true;
	}

	private void Suspend(Passenger p)
	{
		if (p.player || p.npc == null || p.suspended || p.npc.IsDead)
		{
			return;
		}
		p.suspended = true;
		p.npc.IsMounted = true;
		MinecraftEntityPose[] componentsInChildren = p.npc.GetComponentsInChildren<MinecraftEntityPose>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetSeated(value: true);
		}
		if (p.captured)
		{
			foreach (KeyValuePair<Behaviour, bool> behaviour in p.behaviours)
			{
				if (behaviour.Key != null)
				{
					behaviour.Key.enabled = false;
				}
			}
			if (p.agent != null)
			{
				p.agent.enabled = false;
			}
			return;
		}
		p.captured = true;
		p.feetOffset = p.npc.transform.position.y - p.npc.FeetPosition.y;
		p.behaviours.Clear();
		MonoBehaviour[] componentsInChildren2 = p.npc.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren2)
		{
			if (!(monoBehaviour == p.npc) && !(monoBehaviour is Billboard) && !(monoBehaviour is MinecraftEntityPose) && !(monoBehaviour is MinecraftCommandEntity) && !(monoBehaviour.GetType().Assembly != typeof(MinecraftNpcHealth).Assembly))
			{
				p.behaviours[monoBehaviour] = monoBehaviour.enabled;
				monoBehaviour.enabled = false;
			}
		}
		p.agent = p.npc.GetComponent<NavMeshAgent>();
		if (p.agent != null)
		{
			p.agentEnabled = p.agent.enabled;
			p.hadPath = p.agent.enabled && p.agent.isOnNavMesh && p.agent.hasPath;
			if (p.agent.enabled && p.agent.isOnNavMesh)
			{
				p.destination = p.agent.destination;
				p.stopped = p.agent.isStopped;
			}
			p.agent.enabled = false;
		}
	}

	private void Resume(Passenger p, bool navigation)
	{
		if (p.player || p.npc == null || !p.suspended)
		{
			return;
		}
		p.suspended = false;
		p.npc.IsMounted = false;
		MinecraftEntityPose[] componentsInChildren = p.npc.GetComponentsInChildren<MinecraftEntityPose>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetSeated(value: false);
		}
		if (p.npc.IsDead)
		{
			return;
		}
		foreach (KeyValuePair<Behaviour, bool> behaviour in p.behaviours)
		{
			if (behaviour.Key != null)
			{
				behaviour.Key.enabled = behaviour.Value;
			}
		}
		if (!(p.agent != null) || (!navigation && !p.npc.IsRuntimeSpawned))
		{
			return;
		}
		p.agent.enabled = p.agentEnabled;
		if (navigation && p.agent.enabled && p.agent.isOnNavMesh)
		{
			p.agent.Warp(p.npc.transform.position);
			if (p.hadPath)
			{
				p.agent.SetDestination(p.destination);
			}
			else
			{
				p.agent.ResetPath();
			}
			p.agent.isStopped = p.stopped;
		}
	}

	public void Dismount()
	{
		if (riding != null)
		{
			Boat boat = riding;
			Passenger passenger = boat.passengers.FirstOrDefault((Passenger v) => v.player);
			if (passenger != null)
			{
				Dismount(boat, passenger);
			}
			else
			{
				riding = null;
			}
		}
	}

	public bool DismountNpc(MinecraftNpcHealth npc)
	{
		foreach (Boat boat in boats)
		{
			Passenger passenger = boat.passengers.FirstOrDefault((Passenger v) => v.npc == npc && !v.player);
			if (passenger != null)
			{
				Dismount(boat, passenger);
				return true;
			}
		}
		return false;
	}

	private void Dismount(Boat boat, Passenger p)
	{
		DVec p2 = DismountPosition(boat, p);
		boat.passengers.Remove(p);
		if (p.player)
		{
			riding = null;
			playerBoardingUntil = ticks + 60;
			motor.SetRidingPosition(motor.ToWorld(p2));
		}
		else if (p.npc != null)
		{
			boardingCooldown[p.npc] = ticks + 60;
			p.npc.TeleportFeet(motor.ToWorld(p2));
			Resume(p, navigation: true);
		}
	}

	private void Eject(Boat boat)
	{
		Passenger[] array = boat.passengers.ToArray();
		foreach (Passenger p in array)
		{
			Dismount(boat, p);
		}
	}

	private DVec DismountPosition(Boat boat, Passenger passenger)
	{
		double num = ((passenger.player || passenger.npc == null) ? 0.6 : ((double)(passenger.npc.BodyBounds.size.x / motor.unitsPerBlock)));
		double y = ((passenger.player || passenger.npc == null) ? 1.8 : ((double)(passenger.npc.BodyBounds.size.y / motor.unitsPerBlock)));
		float num2 = (passenger.player ? base.transform.eulerAngles.y : boat.yaw);
		float[] array = new float[4] { 0f, 90f, -90f, 180f };
		foreach (float num3 in array)
		{
			float num4 = (num2 + num3) * (MathF.PI / 180f);
			double num5 = (1.375 * Math.Sqrt(2.0) + num) / 2.0 + 0.01;
			DVec dVec = boat.position + new DVec(Math.Sin(num4) * num5, 1.5625, Math.Cos(num4) * num5);
			DBox box = new DBox(dVec + new DVec((0.0 - num) / 2.0, 0.0, (0.0 - num) / 2.0), dVec + new DVec(num / 2.0, y, num / 2.0));
			DVec dVec2 = new DVec(0.0, -3.0, 0.0);
			QueryShapes(boat, box.Expand(dVec2));
			DVec movement = MinecraftPhysics.Resolve(box, dVec2, shapes);
			if (movement.y > -3.0 && !shapes.Any((DBox s) => s.Intersects(box.Move(movement).Deflate(1E-06))))
			{
				return dVec + movement;
			}
		}
		return boat.position + new DVec(0.0, 0.5625, 0.0);
	}

	public static DVec SeatOffset(bool raft, int index, int count, bool animal, float yaw)
	{
		float num = ((count <= 1) ? 0f : ((index == 0) ? 0.2f : (-0.6f)));
		if ((count > 1) & animal)
		{
			num += 0.2f;
		}
		double num2 = yaw * (MathF.PI / 180f);
		return new DVec(Math.Sin(num2) * (double)num, raft ? 0.5000000037252903 : 0.1875, Math.Cos(num2) * (double)num);
	}

	private static bool Animal(MinecraftNpcHealth npc)
	{
		if (npc != null)
		{
			if (!(npc.EntityId == "minecraft:cow") && !(npc.EntityId == "minecraft:pig") && !(npc.EntityId == "minecraft:sheep"))
			{
				return npc.EntityId == "minecraft:chicken";
			}
			return true;
		}
		return false;
	}

	private void PositionPassengers(Boat boat)
	{
		for (int num = boat.passengers.Count - 1; num >= 0; num--)
		{
			Passenger passenger = boat.passengers[num];
			if (!passenger.player && (passenger.npc == null || passenger.npc.IsDead || !passenger.npc.gameObject.activeInHierarchy))
			{
				Resume(passenger, navigation: true);
				boat.passengers.RemoveAt(num);
			}
			else
			{
				DVec p = boat.position + SeatOffset(boat.IsRaft, num, boat.passengers.Count, Animal(passenger.npc), boat.yaw);
				if (boat.HasChest)
				{
					double num2 = boat.yaw * (MathF.PI / 180f);
					p += new DVec(Math.Sin(num2) * 0.15, 0.0, Math.Cos(num2) * 0.15);
				}
				if (passenger.player)
				{
					if (manager.isSpectator || manager.GetComponent<MinecraftPlayerStats>().IsDead)
					{
						Dismount(boat, passenger);
					}
					else
					{
						p.y -= 0.6;
						float value = Mathf.DeltaAngle(boat.yaw, base.transform.eulerAngles.y);
						base.transform.rotation = Quaternion.Euler(0f, boat.yaw + Mathf.Clamp(value, -105f, 105f), 0f);
						motor.SetRidingPosition(motor.ToWorld(p));
					}
				}
				else
				{
					passenger.npc.transform.position = motor.ToWorld(p) + Vector3.up * passenger.feetOffset;
					float y = boat.yaw + (float)((Animal(passenger.npc) && boat.passengers.Count == 2) ? ((passenger.npc.GetInstanceID() % 2 == 0) ? 90 : 270) : 0);
					passenger.npc.transform.rotation = Quaternion.Euler(0f, y, 0f);
				}
			}
		}
	}

	public void UpdateRiderPosition()
	{
		if (IsRiding && manager.isMinecraftMode)
		{
			PositionPassengers(riding);
		}
	}

	private void Update()
	{
		if (IsRiding && !manager.InputBlocked && MinecraftOptions.GetKeyDown("sneak"))
		{
			Dismount();
		}
	}

	public void Tick()
	{
		if (active && manager.isMinecraftMode && !manager.WorldPaused)
		{
			ticks++;
			MinecraftInput minecraftInput = default;
			if (!manager.InputBlocked)
			{
				minecraftInput.forward = MinecraftOptions.GetKey("forward");
				minecraftInput.backward = MinecraftOptions.GetKey("back");
				minecraftInput.left = MinecraftOptions.GetKey("left");
				minecraftInput.right = MinecraftOptions.GetKey("right");
			}
			Boat[] array = boats.ToArray();
			foreach (Boat boat in array)
			{
				TickBoat(boat, boat.PlayerControls ? minecraftInput : default(MinecraftInput));
			}
		}
	}

	public void TickBoat(Boat boat, MinecraftInput input)
	{
		if (!active || !boats.Contains(boat))
		{
			return;
		}
		boat.previousPosition = boat.position;
		boat.previousYaw = boat.yaw;
		boat.oldStatus = boat.status;
		boat.status = FindStatus(boat);
		bool num = !boat.statusInitialized;
		boat.statusInitialized = true;
		boat.underwaterTicks = ((boat.status == Status.UnderWater || boat.status == Status.UnderFlowingWater) ? (boat.underwaterTicks + 1) : 0);
		if (boat.underwaterTicks >= 60)
		{
			Eject(boat);
		}
		if (boat.hurtTicks > 0)
		{
			boat.hurtTicks--;
		}
		if (boat.damage > 0f)
		{
			boat.damage = Mathf.Max(0f, boat.damage - 1f);
		}
		ApplyFluidCurrent(boat);
		if (!num && boat.oldStatus == Status.InAir && boat.status != Status.InAir && boat.status != Status.OnLand)
		{
			double y = WaterLevelAbove(boat) - 0.5625 + 0.101;
			DVec target = new DVec(boat.position.x, y, boat.position.z);
			QueryShapes(boat, BoundsAt(target));
			if (!shapes.Any((DBox s) => s.Intersects(BoundsAt(target).Deflate(1E-06))))
			{
				boat.position = target;
				boat.velocity.y = 0.0;
				boat.lastYd = 0.0;
			}
			boat.status = Status.InWater;
		}
		else
		{
			FloatStep(boat);
		}
		if (boat.PlayerControls)
		{
			ControlStep(boat, input);
			base.transform.Rotate(Vector3.up * boat.deltaRotation, Space.World);
		}
		else
		{
			boat.paddlingLeft = (boat.paddlingRight = false);
		}
		DBox box = BoundsAt(boat.position);
		QueryShapes(boat, box.Expand(boat.velocity));
		DVec velocity = boat.velocity;
		DVec dVec = MinecraftPhysics.Resolve(box, velocity, shapes);
		boat.position += dVec;
		boat.grounded = velocity.y < 0.0 && dVec.y != velocity.y;
		if (dVec.x != velocity.x)
		{
			boat.velocity.x = 0.0;
		}
		if (dVec.y != velocity.y)
		{
			boat.velocity.y = 0.0;
		}
		if (dVec.z != velocity.z)
		{
			boat.velocity.z = 0.0;
		}
		boat.lastYd = boat.velocity.y;
		TickBubble(boat);
		AdvancePaddles(boat);
		ApplyTransform(boat);
		PickUpPassengers(boat);
		PositionPassengers(boat);
		if (boat.position.y < -256.0)
		{
			Remove(boat, drop: false);
		}
	}

	public static void FloatStep(Boat boat)
	{
		double num = -0.04;
		double num2 = 0.0;
		float num3 = 0.05f;
		switch (boat.status)
		{
		case Status.InWater:
			num2 = (boat.waterLevel - boat.position.y) / 0.5625;
			num3 = 0.9f;
			break;
		case Status.UnderFlowingWater:
			num = -0.0007;
			num3 = 0.9f;
			break;
		case Status.UnderWater:
			num2 = 0.009999999776482582;
			num3 = 0.45f;
			break;
		case Status.InAir:
			num3 = 0.9f;
			break;
		case Status.OnLand:
			num3 = boat.landFriction;
			if (boat.PlayerControls)
			{
				boat.landFriction /= 2f;
			}
			break;
		}
		boat.velocity = new DVec(boat.velocity.x * (double)num3, boat.velocity.y + num, boat.velocity.z * (double)num3);
		boat.deltaRotation *= num3;
		if (num2 > 0.0)
		{
			boat.velocity.y = (boat.velocity.y + num2 * 0.061538461538461535) * 0.75;
		}
	}

	public static void ControlStep(Boat boat, MinecraftInput input)
	{
		float num = 0f;
		if (input.left)
		{
			boat.deltaRotation--;
		}
		if (input.right)
		{
			boat.deltaRotation++;
		}
		if (input.left != input.right && !input.forward && !input.backward)
		{
			num += 0.005f;
		}
		boat.yaw += boat.deltaRotation;
		if (input.forward)
		{
			num += 0.04f;
		}
		if (input.backward)
		{
			num -= 0.005f;
		}
		float num2 = boat.yaw * (MathF.PI / 180f);
		boat.velocity.x += MinecraftPhysics.Sin(num2) * num;
		boat.velocity.z += MinecraftPhysics.Cos(num2) * num;
		boat.paddlingLeft = (input.right && !input.left) || input.forward;
		boat.paddlingRight = (input.left && !input.right) || input.forward;
	}

	private void QueryShapes(Boat boat, DBox box)
	{
		shapes.Clear();
		Boat boat2 = collisionExcluded;
		collisionExcluded = boat;
		try
		{
			motor.World.GetShapes(box, shapes);
		}
		finally
		{
			collisionExcluded = boat2;
		}
	}

	public void AppendCollisionShapes(DBox region, List<DBox> output)
	{
		if (!active)
		{
			return;
		}
		foreach (Boat boat in boats)
		{
			if (boat != collisionExcluded && !(boat.gameObject == null) && boat.gameObject.activeInHierarchy)
			{
				DBox dBox = BoundsAt(boat.position);
				if (region.Intersects(dBox))
				{
					output.Add(dBox);
				}
			}
		}
	}

	public bool Intersects(DBox region)
	{
		if (!active)
		{
			return false;
		}
		foreach (Boat boat in boats)
		{
			if (boat.gameObject != null && boat.gameObject.activeInHierarchy && region.Intersects(BoundsAt(boat.position)))
			{
				return true;
			}
		}
		return false;
	}

	private Status FindStatus(Boat boat)
	{
		DBox dBox = BoundsAt(boat.position);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		boat.waterLevel = double.MinValue;
		for (int i = (int)Math.Floor(dBox.min.x); (double)i < Math.Ceiling(dBox.max.x); i++)
		{
			for (int j = (int)Math.Floor(dBox.min.z); (double)j < Math.Ceiling(dBox.max.z); j++)
			{
				int num = (int)Math.Floor(dBox.max.y);
				Vector3Int cell = new Vector3Int(i, num, j);
				MinecraftFluids.Cell cell2 = fluids.At(cell);
				if (cell2.kind == "minecraft:water" && dBox.max.y + 0.001 < (double)((float)num + fluids.Height(cell)))
				{
					flag = true;
					flag2 |= !cell2.Source;
				}
				num = (int)Math.Floor(dBox.min.y);
				Vector3Int cell3 = new Vector3Int(i, num, j);
				if (fluids.At(cell3).kind == "minecraft:water")
				{
					double num2 = (float)num + fluids.Height(cell3);
					boat.waterLevel = Math.Max(boat.waterLevel, num2);
					flag3 |= dBox.min.y < num2;
				}
			}
		}
		if (flag)
		{
			boat.waterLevel = dBox.max.y;
			if (!flag2)
			{
				return Status.UnderWater;
			}
			return Status.UnderFlowingWater;
		}
		if (flag3)
		{
			return Status.InWater;
		}
		DBox ground = new DBox(new DVec(dBox.min.x, dBox.min.y - 0.001, dBox.min.z), new DVec(dBox.max.x, dBox.min.y, dBox.max.z));
		QueryShapes(boat, ground);
		if (!shapes.Any((DBox s) => s.Intersects(ground)))
		{
			return Status.InAir;
		}
		float num3 = 0f;
		int num4 = 0;
		for (int num5 = (int)Math.Floor(ground.min.x) - 1; (double)num5 <= Math.Ceiling(ground.max.x); num5++)
		{
			for (int num6 = (int)Math.Floor(ground.min.y) - 1; (double)num6 <= Math.Ceiling(ground.max.y); num6++)
			{
				for (int num7 = (int)Math.Floor(ground.min.z) - 1; (double)num7 <= Math.Ceiling(ground.max.z); num7++)
				{
					MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(new Vector3Int(num5, num6, num7));
					if (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId == "minecraft:lily_pad")
					{
						continue;
					}
					foreach (Bounds collisionBox in MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
					{
						if (new DBox(new DVec((float)num5 + collisionBox.min.x, (float)num6 + collisionBox.min.y, (float)num7 + collisionBox.min.z), new DVec((float)num5 + collisionBox.max.x, (float)num6 + collisionBox.max.y, (float)num7 + collisionBox.max.z)).Intersects(ground))
						{
							num3 += MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId).friction;
							num4++;
							break;
						}
					}
				}
			}
		}
		boat.landFriction = ((num4 == 0) ? 0.6f : (num3 / (float)num4));
		return Status.OnLand;
	}

	private double WaterLevelAbove(Boat boat)
	{
		DBox dBox = BoundsAt(boat.position);
		int num = (int)Math.Ceiling(dBox.max.y - boat.lastYd);
		for (int i = (int)Math.Floor(dBox.max.y); i < num; i++)
		{
			float num2 = 0f;
			for (int j = (int)Math.Floor(dBox.min.x); (double)j < Math.Ceiling(dBox.max.x); j++)
			{
				for (int k = (int)Math.Floor(dBox.min.z); (double)k < Math.Ceiling(dBox.max.z); k++)
				{
					Vector3Int cell = new Vector3Int(j, i, k);
					if (fluids.At(cell).kind == "minecraft:water")
					{
						num2 = Mathf.Max(num2, fluids.Height(cell));
					}
				}
			}
			if (num2 < 1f)
			{
				return (float)i + num2;
			}
		}
		return num + 1;
	}

	private void ApplyFluidCurrent(Boat boat)
	{
		DBox dBox = BoundsAt(boat.position).Deflate(0.001);
		DVec dVec = default;
		int num = 0;
		for (int i = (int)Math.Floor(dBox.min.x); (double)i < Math.Ceiling(dBox.max.x); i++)
		{
			for (int j = (int)Math.Floor(dBox.min.y); (double)j < Math.Ceiling(dBox.max.y); j++)
			{
				for (int k = (int)Math.Floor(dBox.min.z); (double)k < Math.Ceiling(dBox.max.z); k++)
				{
					Vector3Int cell = new Vector3Int(i, j, k);
					if (!(fluids.At(cell).kind != "minecraft:water") && !((double)((float)j + fluids.Height(cell)) < dBox.min.y))
					{
						DVec dVec2 = fluids.FlowVector(cell);
						double num2 = (double)((float)j + fluids.Height(cell)) - dBox.min.y;
						dVec += new DVec(dVec2.x, dVec2.y, dVec2.z) * ((num2 < 0.4) ? num2 : 1.0);
						num++;
					}
				}
			}
		}
		if (num != 0 && dVec.LengthSquared != 0.0)
		{
			dVec *= 1.0 / (double)num;
			dVec *= 1.0 / Math.Sqrt(dVec.LengthSquared);
			dVec *= 0.014;
			if (Math.Abs(boat.velocity.x) < 0.003 && Math.Abs(boat.velocity.z) < 0.003 && dVec.LengthSquared < 2.0249999999999998E-05)
			{
				dVec *= 0.0045 / Math.Sqrt(dVec.LengthSquared);
			}
			boat.velocity += dVec;
		}
	}

	private void TickBubble(Boat boat)
	{
		Vector3Int cell = new Vector3Int((int)Math.Floor(boat.position.x), (int)Math.Floor(boat.position.y), (int)Math.Floor(boat.position.z));
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (!(minecraftPlacedBlock != null) || !(minecraftPlacedBlock.blockId == "minecraft:bubble_column"))
		{
			boat.bubbleTicks = 0;
			return;
		}
		if (boat.bubbleTicks == 0)
		{
			boat.bubbleTicks = 60;
		}
		if (--boat.bubbleTicks == 0)
		{
			if (MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "drag", "true") == "true")
			{
				boat.velocity.y -= 0.7;
				Eject(boat);
			}
			else
			{
				boat.velocity.y = 0.6;
			}
		}
	}

	private void AdvancePaddles(Boat boat)
	{
		AdvancePaddle(boat, ref boat.leftPaddle, boat.paddlingLeft);
		AdvancePaddle(boat, ref boat.rightPaddle, boat.paddlingRight);
	}

	private void AdvancePaddle(Boat boat, ref float phase, bool activePaddle)
	{
		if (!activePaddle || !boat.PlayerControls)
		{
			phase = 0f;
			return;
		}
		if (phase % (MathF.PI * 2f) <= MathF.PI / 4f && (phase + MathF.PI / 8f) % (MathF.PI * 2f) >= MathF.PI / 4f)
		{
			string text = ((boat.status == Status.OnLand) ? "entity.boat.paddle_land" : ((boat.status == Status.InAir) ? null : "entity.boat.paddle_water"));
			if (text != null)
			{
				MinecraftAudio.PlayAt(text, motor.ToWorld(boat.position), 1f, 0.8f + UnityEngine.Random.value * 0.4f);
			}
		}
		phase += MathF.PI / 8f;
	}

	private void PickUpPassengers(Boat boat)
	{
		DBox dBox = BoundsAt(boat.position);
		dBox.min += new DVec(-0.20000000298023224, 0.009999999776482582, -0.20000000298023224);
		dBox.max += new DVec(0.20000000298023224, -0.009999999776482582, 0.20000000298023224);
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item == null || !item.IsAvailable || item.IsMounted)
			{
				continue;
			}
			Bounds bodyBounds = item.BodyBounds;
			DBox b = new DBox(motor.ToBlocks(bodyBounds.min), motor.ToBlocks(bodyBounds.max));
			if (dBox.Intersects(b) && (boat.PlayerControls || !((double)(item.BodyBounds.size.x / motor.unitsPerBlock) < 1.375) || !MountNpc(boat, item)))
			{
				DVec dVec = motor.ToBlocks(bodyBounds.center) - boat.position;
				double num = Math.Sqrt(dVec.HorizontalSquared);
				if (!(num < 0.01) && !(bodyBounds.min.y > motor.ToWorld(boat.position).y + 0.01f))
				{
					double num2 = Math.Min(1.0, 1.0 / num) * 0.05 / num;
					boat.velocity -= new DVec(dVec.x * num2, 0.0, dVec.z * num2);
				}
			}
		}
	}

	private void ApplyTransform(Boat boat)
	{
		boat.gameObject.transform.position = motor.ToWorld(boat.position);
		boat.gameObject.transform.rotation = Quaternion.identity;
		Render(boat, 1f);
	}

	private void LateUpdate()
	{
		if (!active || manager.WorldPaused)
		{
			return;
		}
		foreach (Boat boat in boats)
		{
			Render(boat, motor.RenderAlpha);
		}
	}

	private void Render(Boat boat, float alpha)
	{
		DVec dVec = boat.previousPosition + (boat.position - boat.previousPosition) * alpha;
		boat.model.transform.localPosition = motor.ToWorld(dVec - boat.position) + Vector3.up * 0.375f * motor.unitsPerBlock;
		float num = Mathf.LerpAngle(boat.previousYaw, boat.yaw, alpha);
		float num2 = Mathf.Max(0f, (float)boat.hurtTicks - (1f - alpha));
		boat.model.transform.localRotation = Quaternion.Euler(0f, num - 90f, 0f) * Quaternion.AngleAxis(Mathf.Sin(num2) * num2 * Mathf.Max(0f, boat.damage - (1f - alpha)) / 10f * (float)boat.hurtDirection, Vector3.right);
		boat.model.Row(boat.paddlingLeft ? (boat.leftPaddle - (1f - alpha) * MathF.PI / 8f) : 0f, boat.paddlingRight ? (boat.rightPaddle - (1f - alpha) * MathF.PI / 8f) : 0f);
	}

	private Boat RayBoat(Ray ray, float range)
	{
		float num = range * motor.unitsPerBlock;
		RaycastHit[] array = Physics.RaycastAll(ray, num, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (!motor.IsSelf(raycastHit.collider) && raycastHit.collider.GetComponentInParent<MinecraftBoat>() == null)
			{
				num = Mathf.Min(num, raycastHit.distance);
			}
		}
		Boat result = null;
		foreach (Boat boat in boats)
		{
			if (boat != riding)
			{
				DBox dBox = BoundsAt(boat.position);
				if (new Bounds((motor.ToWorld(dBox.min) + motor.ToWorld(dBox.max)) / 2f, motor.ToWorld(dBox.max - dBox.min)).IntersectRay(ray, out var distance) && distance <= num)
				{
					num = distance;
					result = boat;
				}
			}
		}
		return result;
	}

	public bool TryUse(int slot)
	{
		if (!active || manager.InputBlocked || manager.isSpectator)
		{
			return false;
		}
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		Boat boat = RayBoat(ray, combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		if (boat != null)
		{
			bool key = MinecraftOptions.GetKey("sneak");
			if (boat.HasChest && (key || !CanMount(boat)))
			{
				return OpenInventory(boat);
			}
			if (!key)
			{
				return Mount(boat);
			}
		}
		if (slot < 0 || slot >= inventory.slots.Length || inventory.slots[slot].IsEmpty)
		{
			return false;
		}
		string id = inventory.slots[slot].id;
		if (!IsBoat(id))
		{
			return false;
		}
		foreach (RaycastHit item in from h in Physics.RaycastAll(ray, 5f * motor.unitsPerBlock, -1, QueryTriggerInteraction.Collide)
			orderby h.distance
			select h)
		{
			if (motor.IsSelf(item.collider) || item.collider.GetComponentInParent<MinecraftNpcHealth>() != null)
			{
				continue;
			}
			MinecraftPlacedBlock componentInParent = item.collider.GetComponentInParent<MinecraftPlacedBlock>();
			bool flag = componentInParent != null && MinecraftFluids.IsFluid(componentInParent.blockId);
			if (!item.collider.isTrigger || flag)
			{
				Vector3 point = item.point;
				if (flag)
				{
					point.y = ((float)componentInParent.cell.y + fluids.Height(componentInParent.cell)) * motor.unitsPerBlock;
				}
				if (!flag && MinecraftBlockWorld.FacingNormal(item.normal, ray).y > 0.5f)
				{
					point.y += 0.001f * motor.unitsPerBlock;
				}
				DVec feet = motor.ToBlocks(point);
				DBox bounds = BoundsAt(feet).Deflate(1E-06);
				shapes.Clear();
				motor.World.GetShapes(bounds, shapes);
				if (shapes.Any((DBox s) => s.Intersects(bounds)))
				{
					return false;
				}
				if (MinecraftNpcHealth.All.Any((MinecraftNpcHealth n) => n != null && n.IsAvailable && new DBox(motor.ToBlocks(n.BodyBounds.min), motor.ToBlocks(n.BodyBounds.max)).Intersects(bounds)))
				{
					return false;
				}
				Spawn(id, point, base.transform.eulerAngles.y);
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
				motor.TriggerSwing();
				return true;
			}
		}
		return false;
	}

	public bool OpenRidingInventory()
	{
		if (IsRiding && riding.HasChest)
		{
			return OpenInventory(riding);
		}
		return false;
	}

	private bool OpenInventory(Boat boat)
	{
		if (boat == null || !boat.HasChest)
		{
			return false;
		}
		MinecraftContainers component = GetComponent<MinecraftContainers>();
		if (component == null)
		{
			return false;
		}
		bool num = component.OpenExternal(MinecraftItemRegistry.Get(boat.id)?.displayName ?? "Boat with Chest", boat.storage, () => motor.ToWorld(boat.position), () => boat.gameObject != null && boats.Contains(boat) && active);
		if (num)
		{
			MinecraftSculk.Emit(10, motor.ToWorld(boat.position), player: true);
			MinecraftEntityWorld component2 = GetComponent<MinecraftEntityWorld>();
			if ((object)component2 == null)
			{
				return num;
			}
			component2.AngerPiglinsAtPlayer(base.transform.position, requireSight: true);
		}
		return num;
	}

	public bool TryAttack()
	{
		if (!active || manager.InputBlocked || manager.isSpectator)
		{
			return false;
		}
		Boat boat = RayBoat(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		if (boat == null)
		{
			return false;
		}
		float attackStrength = combat.AttackStrength;
		Damage(boat, combat.AttackDamage * (0.2f + 0.8f * attackStrength * attackStrength), manager.isCreative);
		motor.TriggerSwing();
		return true;
	}

	public bool HasAttackTarget()
	{
		if (active && manager != null && !manager.InputBlocked && !manager.isSpectator)
		{
			return RayBoat(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0)) != null;
		}
		return false;
	}
}
