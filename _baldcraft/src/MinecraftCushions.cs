using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftCushions : MonoBehaviour
{
	public sealed class Seat
	{
		public string id;

		public GameObject root;

		public Vector3 feet;

		public Bounds bounds;

		public MinecraftItemStack item;

		public float yaw;
	}

	private static readonly string[] Colors = new string[16]
	{
		"white", "orange", "magenta", "light_blue", "yellow", "lime", "pink", "gray", "light_gray", "cyan",
		"purple", "blue", "brown", "green", "red", "black"
	};

	private readonly List<Seat> seats = new List<Seat>();

	private readonly List<DBox> shapes = new List<DBox>();

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static Mesh mesh;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private MinecraftBlockWorld world;

	private MinecraftCombat combat;

	private GameObject root;

	private Seat riding;

	private int checkedTick = -100;

	public static IEnumerable<string> SupportedIds => Colors.Select((string c) => "minecraft:" + c + "_cushion");

	public bool IsRiding
	{
		get
		{
			if (manager != null && manager.isMinecraftMode && riding != null)
			{
				return riding.root != null;
			}
			return false;
		}
	}

	public static bool IsCushion(string id)
	{
		if (id != null)
		{
			return SupportedIds.Contains(MinecraftItemRegistry.NormalizeId(id));
		}
		return false;
	}

	private void Resolve()
	{
		if (!(manager != null))
		{
			manager = GetComponent<MinecraftIntegrationManager>();
			motor = GetComponent<MinecraftPlayerController>();
			inventory = GetComponent<MinecraftInventory>();
			world = GetComponent<MinecraftBlockWorld>();
			combat = GetComponent<MinecraftCombat>();
		}
	}

	private void Awake()
	{
		Resolve();
	}

	private static Mesh CushionMesh()
	{
		if (mesh != null)
		{
			return mesh;
		}
		MinecraftEntityModels.Model model = new MinecraftEntityModels.Model
		{
			id = "cushion",
			width = 64,
			height = 64
		};
		MinecraftEntityModels.Part part = new MinecraftEntityModels.Part();
		part.name = "cushion";
		part.cubes = new MinecraftEntityModels.Cube[1]
		{
			new MinecraftEntityModels.Cube
			{
				min = new float[3] { -8f, -4f, -8f },
				size = new float[3] { 16f, 4f, 16f },
				uv = new float[2],
				inflate = -0.005f
			}
		};
		MinecraftEntityModels.Part part2 = part;
		mesh = MinecraftEntityModels.Build(model, part2);
		return mesh;
	}

	private static Material Material(string id)
	{
		if (materials.TryGetValue(id, out var value))
		{
			return value;
		}
		value = new Material(Resources.Load<Shader>("MinecraftEntity"))
		{
			name = id,
			mainTexture = Resources.Load<Texture2D>("MinecraftCushions/" + id.Substring(10))
		};
		materials[id] = value;
		return value;
	}

	public Seat Spawn(string id, Vector3 feet, float yaw = 0f, MinecraftItemStack item = null)
	{
		Resolve();
		id = MinecraftItemRegistry.NormalizeId(id);
		if (!IsCushion(id))
		{
			throw new MinecraftCommandException("Unknown cushion '" + id + "'");
		}
		if (root == null)
		{
			root = new GameObject("Minecraft cushions");
		}
		Seat seat = new Seat
		{
			id = id,
			feet = feet,
			yaw = Mathf.Round(yaw / 90f) * 90f,
			item = (item?.Clone() ?? new MinecraftItemStack(id))
		};
		seat.item.count = 1;
		seat.bounds = new Bounds(feet + Vector3.up * 0.125f * motor.unitsPerBlock, new Vector3(1f, 0.25f, 1f) * motor.unitsPerBlock);
		seat.root = new GameObject(id);
		seat.root.transform.SetParent(root.transform, worldPositionStays: false);
		seat.root.transform.SetPositionAndRotation(feet, Quaternion.Euler(0f, seat.yaw, 0f));
		seat.root.transform.localScale = Vector3.one * motor.unitsPerBlock;
		seat.root.AddComponent<MeshFilter>().sharedMesh = CushionMesh();
		seat.root.AddComponent<MeshRenderer>().sharedMaterial = Material(id);
		seats.Add(seat);
		MinecraftCommandEntity.Register(seat.root, "minecraft:cushion", MinecraftItemRegistry.Get(id)?.displayName ?? "Cushion", 0.25f, () => seat.feet, delegate(Vector3 p)
		{
			seat.feet = p;
			seat.bounds.center = p + Vector3.up * 0.125f * motor.unitsPerBlock;
			seat.root.transform.position = p;
		}, delegate
		{
			Break(seat, creative: false);
		}, delegate(float amount, string type, Vector3? source, bool creative)
		{
			if (amount <= 0f)
			{
				return false;
			}
			Break(seat, creative);
			return true;
		});
		return seat;
	}

	private bool Supported(Bounds bounds)
	{
		if (motor.World == null)
		{
			return false;
		}
		DBox dBox = new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max));
		DBox anchor = new DBox(new DVec(dBox.min.x, dBox.min.y - 1.0 / 64.0, dBox.min.z), new DVec(dBox.max.x, dBox.min.y + 1E-05, dBox.max.z));
		shapes.Clear();
		motor.World.GetBlockShapes(anchor, shapes);
		return shapes.Any((DBox s) => s.Intersects(anchor));
	}

	private Seat Target()
	{
		if (manager == null || !manager.isMinecraftMode || manager.InputBlocked || manager.isSpectator)
		{
			return null;
		}
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		float num = (combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0)) * motor.unitsPerBlock;
		if (MinecraftLargeFireball.RaycastSolid(motor, ray, num, out var nearest))
		{
			num = nearest.distance;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && item.IntersectAttackRay(ray, 0f, out var distance))
			{
				num = Mathf.Min(num, distance);
			}
		}
		Seat result = null;
		foreach (Seat seat in seats)
		{
			if (seat.root != null && seat.bounds.IntersectRay(ray, out var distance2) && distance2 <= num)
			{
				num = distance2;
				result = seat;
			}
		}
		return result;
	}

	public bool HasAttackTarget()
	{
		Resolve();
		return Target() != null;
	}

	public bool TryUse(int slot)
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.InputBlocked || manager.isSpectator)
		{
			return false;
		}
		bool key = MinecraftOptions.GetKey("sneak");
		Seat seat = Target();
		if (seat != null && !key && riding != seat)
		{
			Mount(seat);
			return true;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (!IsCushion(slot2.id))
		{
			return false;
		}
		if (manager.isAdventure)
		{
			return true;
		}
		MinecraftBlockWorld.Target target = world.FindTarget();
		if (target == null || target.normal.y < 0.5f)
		{
			return true;
		}
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(target.point + target.normal * (0.0001f * motor.unitsPerBlock));
		Vector3 vector = new Vector3((float)vector3Int.x + 0.5f, target.point.y / motor.unitsPerBlock, (float)vector3Int.z + 0.5f) * motor.unitsPerBlock;
		Bounds bounds = new Bounds(vector + Vector3.up * 0.125f * motor.unitsPerBlock, new Vector3(1f, 0.25f, 1f) * motor.unitsPerBlock);
		if (!Supported(bounds) || seats.Any((Seat s) => s.root != null && s.bounds.Intersects(bounds)))
		{
			return true;
		}
		DBox slice = new DBox(motor.ToBlocks(bounds.min) + new DVec(1E-05, 1E-05, 1E-05), motor.ToBlocks(bounds.max) - new DVec(1E-05, 15.0 / 64.0, 1E-05));
		shapes.Clear();
		motor.World.GetBlockShapes(slice, shapes);
		if (shapes.Any((DBox s) => s.min.x <= slice.min.x && s.max.x >= slice.max.x && s.min.z <= slice.min.z && s.max.z >= slice.max.z && s.min.y <= slice.min.y && s.max.y >= slice.max.y))
		{
			return true;
		}
		Spawn(slot2.id, vector, base.transform.eulerAngles.y, slot2);
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		MinecraftAudio.PlayAt("entity.cushion.place", vector, 0.75f, 0.8f);
		MinecraftSculk.Emit(14, vector, player: true);
		return true;
	}

	public bool MountEntity(GameObject entity)
	{
		Resolve();
		Seat seat = seats.FirstOrDefault((Seat s) => s.root == entity);
		if (seat == null || manager.isSpectator || GetComponent<MinecraftPlayerStats>().IsDead)
		{
			return false;
		}
		Mount(seat);
		return true;
	}

	private void Mount(Seat seat)
	{
		if (IsRiding)
		{
			Dismount();
		}
		GetComponent<MinecraftBoats>()?.Dismount();
		GetComponent<MinecraftRails>()?.Dismount();
		MinecraftEntityWorld component = GetComponent<MinecraftEntityWorld>();
		component?.DismountAnimal();
		component?.DismountLlama();
		component?.DismountHappyGhast();
		riding = seat;
		UpdateRiderPosition();
		MinecraftAudio.PlayAt("entity.cushion.sit", seat.feet);
		motor.TriggerSwing();
	}

	public void UpdateRiderPosition()
	{
		if (IsRiding)
		{
			motor.SetRidingPosition(riding.feet + Vector3.up * -0.41250002f * motor.unitsPerBlock);
		}
	}

	public void Dismount()
	{
		if (riding == null)
		{
			return;
		}
		Seat seat = riding;
		riding = null;
		Vector3[] array = new Vector3[5]
		{
			Vector3.right,
			Vector3.left,
			Vector3.forward,
			Vector3.back,
			Vector3.zero
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = array[i];
			DVec dVec = motor.ToBlocks(seat.feet) + new DVec((double)vector.x * 0.9, 1.0, (double)vector.z * 0.9);
			DBox box = MinecraftPhysics.BoxAt(dVec, 1.8);
			DVec dVec2 = new DVec(0.0, -3.0, 0.0);
			shapes.Clear();
			motor.World.GetShapes(box.Expand(dVec2), shapes);
			DVec moved = MinecraftPhysics.Resolve(box, dVec2, shapes);
			if (moved.y > -3.0 && !shapes.Any((DBox s) => s.Intersects(box.Move(moved).Deflate(1E-05))))
			{
				motor.SetRidingPosition(motor.ToWorld(dVec + moved));
				MinecraftAudio.PlayAt("entity.cushion.get_up", seat.feet);
				return;
			}
		}
		motor.SetRidingPosition(seat.feet + Vector3.up * 0.25f * motor.unitsPerBlock);
	}

	public bool TryAttack()
	{
		Resolve();
		Seat seat = Target();
		if (seat == null || manager.isAdventure)
		{
			return false;
		}
		world.SuppressMiningUntilAttackReleased();
		Break(seat, manager.isCreative);
		motor.TriggerSwing();
		return true;
	}

	private void Break(Seat seat, bool creative)
	{
		if (seat != null && seats.Remove(seat))
		{
			if (riding == seat)
			{
				Dismount();
			}
			MinecraftAudio.PlayAt("entity.cushion.break", seat.feet);
			MinecraftSculk.Emit(15, seat.feet, player: true);
			GetComponent<MinecraftTerrainParticles>()?.EmitCrumble(seat.id.Replace("_cushion", "_wool"), seat.bounds, 10);
			if (!creative && MinecraftCommandRules.GetBool("entity_drops"))
			{
				MinecraftDroppedItem.SpawnAt(inventory, seat.item, seat.feet);
			}
			if (seat.root != null)
			{
				seat.root.SetActive(value: false);
				Object.Destroy(seat.root);
			}
		}
	}

	public void Explode(Vector3 position, float radius)
	{
		Seat[] array = seats.ToArray();
		foreach (Seat seat in array)
		{
			if (seat.bounds.SqrDistance(position) <= radius * radius)
			{
				Break(seat, creative: false);
			}
		}
	}

	private void Update()
	{
		Resolve();
		if (manager == null)
		{
			return;
		}
		if (root != null)
		{
			root.SetActive(manager.isMinecraftMode);
		}
		if (!manager.isMinecraftMode)
		{
			Dismount();
		}
		else
		{
			if (manager.WorldPaused)
			{
				return;
			}
			if (IsRiding && ((!manager.InputBlocked && MinecraftOptions.GetKeyDown("sneak")) || manager.isSpectator || GetComponent<MinecraftPlayerStats>().IsDead))
			{
				Dismount();
			}
			if (motor.WorldTickCount - checkedTick >= 100)
			{
				checkedTick = motor.WorldTickCount;
				Seat[] array = seats.ToArray();
				foreach (Seat seat in array)
				{
					string text = world.BlockAt(MinecraftBlockWorld.WorldCell(seat.feet + Vector3.up * 0.01f))?.blockId;
					if (Supported(seat.bounds))
					{
						switch (text)
						{
						case "minecraft:fire":
						case "minecraft:soul_fire":
						case "minecraft:lava":
							break;
						default:
							continue;
						}
					}
					Break(seat, creative: false);
				}
			}
			if (manager.ActionInputBlocked || !MinecraftOptions.GetKeyDown("pick"))
			{
				return;
			}
			Seat seat2 = Target();
			if (seat2 == null)
			{
				return;
			}
			for (int j = 0; j < 9; j++)
			{
				if (inventory.GetSlot(j).CanStackWith(seat2.item) && !inventory.GetSlot(j).IsEmpty)
				{
					inventory.selected = j;
					return;
				}
			}
			if (manager.isCreative)
			{
				inventory.SetSlotFromCommand(inventory.selected, seat2.item.Clone());
			}
		}
	}

	private void LateUpdate()
	{
		if (IsRiding && !manager.WorldPaused)
		{
			UpdateRiderPosition();
		}
	}

	private void OnDestroy()
	{
		if (root != null)
		{
			Object.Destroy(root);
		}
	}
}
