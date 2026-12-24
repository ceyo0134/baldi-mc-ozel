using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftEndCrystals : MonoBehaviour
{
	public sealed class Crystal
	{
		public GameObject root;

		public Bounds bounds;

		public Vector3Int? beamTarget;

		public bool showBottom = true;

		public bool invulnerable;

		public bool removed;

		public int time;

		internal Transform bottom;

		internal Transform outer;

		internal Transform inner;

		internal Transform cube;

		internal MinecraftCrystalBeam beam;

		public Vector3 Position
		{
			get
			{
				if (!(root != null))
				{
					return bounds.center - Vector3.up * bounds.extents.y;
				}
				return root.transform.position;
			}
		}
	}

	private readonly List<Crystal> crystals = new List<Crystal>();

	private readonly List<DBox> shapes = new List<DBox>();

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftBlockWorld world;

	private MinecraftInventory inventory;

	private MinecraftCombat combat;

	private GameObject root;

	private long lastTick;

	private static Mesh glassMesh;

	private static Mesh cubeMesh;

	private static Mesh baseMesh;

	private static Material material;

	public IReadOnlyList<Crystal> All => crystals;

	private void Resolve()
	{
		if (!(manager != null))
		{
			manager = GetComponent<MinecraftIntegrationManager>();
			motor = GetComponent<MinecraftPlayerController>();
			world = GetComponent<MinecraftBlockWorld>();
			inventory = GetComponent<MinecraftInventory>();
			combat = GetComponent<MinecraftCombat>();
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
		if (!manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		long num = motor.WorldTickCount;
		if (num != lastTick)
		{
			int num2 = (int)Math.Min(20L, Math.Max(1L, num - lastTick));
			lastTick = num;
			foreach (Crystal crystal in crystals)
			{
				crystal.time += num2;
			}
		}
		if (manager.ActionInputBlocked || manager.isSpectator || !MinecraftOptions.GetKeyDown("pick") || Target() == null)
		{
			return;
		}
		for (int i = 0; i < 9; i++)
		{
			if (inventory.GetSlot(i).id == "minecraft:end_crystal")
			{
				inventory.selected = i;
				return;
			}
		}
		if (manager.isCreative)
		{
			inventory.SetSlotFromCommand(inventory.selected, new MinecraftItemStack("end_crystal"));
		}
	}

	private void LateUpdate()
	{
		if (manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		float num = (manager.WorldPaused ? 0f : motor.RenderAlpha);
		foreach (Crystal crystal in crystals)
		{
			float num2 = (float)crystal.time + num;
			float angle = num2 * 3f;
			Quaternion quaternion = Quaternion.AngleAxis(60f, new Vector3(1f, 0f, 1f).normalized);
			crystal.bottom.gameObject.SetActive(crystal.showBottom);
			crystal.outer.localPosition = Vector3.up * (1.5f + Bob(num2) * 0.5f);
			crystal.outer.localRotation = Quaternion.AngleAxis(angle, Vector3.up) * quaternion;
			crystal.inner.localRotation = quaternion * Quaternion.AngleAxis(angle, Vector3.up);
			crystal.cube.localRotation = crystal.inner.localRotation;
			if (crystal.beamTarget.HasValue)
			{
				if (crystal.beam == null)
				{
					crystal.beam = new MinecraftCrystalBeam(crystal.root.transform);
				}
				Vector3 from = MinecraftBlockWorld.CellOrigin(crystal.beamTarget.Value) + Vector3.one * 0.5f * motor.unitsPerBlock + Vector3.up * 2f * motor.unitsPerBlock;
				crystal.beam.Present(from, crystal.Position + Vector3.up * (2f + Bob(num2)) * motor.unitsPerBlock, num2, motor.unitsPerBlock);
			}
			else
			{
				crystal.beam?.SetActive(value: false);
			}
		}
	}

	public static float Bob(float age)
	{
		float num = Mathf.Sin(age * 0.2f) * 0.5f + 0.5f;
		return (num * num + num) * 0.4f - 1.4f;
	}

	public bool TryUse(int slot)
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.InputBlocked || manager.isSpectator || manager.isAdventure || inventory.GetSlot(slot).id != "minecraft:end_crystal")
		{
			return false;
		}
		MinecraftBlockWorld.Target target = world.FindTarget();
		if (target == null || target.placed == null)
		{
			return false;
		}
		string blockId = target.placed.blockId;
		if (blockId != "minecraft:obsidian" && blockId != "minecraft:bedrock")
		{
			return false;
		}
		Vector3Int cell = target.placed.cell + Vector3Int.up;
		if (!Air(cell))
		{
			return true;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Bounds b = new Bounds(MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 1f, 0.5f) * unitsPerBlock, new Vector3(1f, 2f, 1f) * unitsPerBlock);
		if (Occupied(b))
		{
			return true;
		}
		Summon(MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock, showBottom: false);
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		MinecraftSculk.Emit(14, b.center, player: true);
		return true;
	}

	private bool Air(Vector3Int cell)
	{
		if (world.BlockAt(cell) != null)
		{
			return false;
		}
		MinecraftFluids component = GetComponent<MinecraftFluids>();
		if (component != null && !component.At(cell).Empty)
		{
			return false;
		}
		DBox region = new DBox(new DVec((double)cell.x + 0.001001, (double)cell.y + 0.001001, (double)cell.z + 0.001001), new DVec((double)cell.x + 0.998999, (double)cell.y + 0.998999, (double)cell.z + 0.998999));
		shapes.Clear();
		motor.World.GetBlockShapes(region, shapes);
		return shapes.Count == 0;
	}

	private bool Occupied(Bounds b)
	{
		if (IntersectsPlacement(b))
		{
			return true;
		}
		if (!manager.isSpectator && motor.Simulation != null)
		{
			DBox bounds = motor.Simulation.Bounds;
			if (b.Intersects(new Bounds(motor.ToWorld((bounds.min + bounds.max) * 0.5), motor.ToWorld(bounds.max - bounds.min))))
			{
				return true;
			}
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && b.Intersects(item.BodyBounds))
			{
				return true;
			}
		}
		foreach (MinecraftCommandEntity item2 in MinecraftCommandEntity.All)
		{
			if (item2 != null && item2.IsAvailable)
			{
				float num = item2.HeightBlocks * motor.unitsPerBlock;
				if (b.Intersects(new Bounds(item2.FeetPosition + Vector3.up * num * 0.5f, new Vector3(Mathf.Min(num, 2f * motor.unitsPerBlock), num, Mathf.Min(num, 2f * motor.unitsPerBlock)))))
				{
					return true;
				}
			}
		}
		MinecraftDroppedItem[] array = UnityEngine.Object.FindObjectsOfType<MinecraftDroppedItem>();
		foreach (MinecraftDroppedItem minecraftDroppedItem in array)
		{
			if (minecraftDroppedItem.gameObject.activeInHierarchy && b.Intersects(new Bounds(minecraftDroppedItem.transform.position + Vector3.up * 0.125f * motor.unitsPerBlock, Vector3.one * 0.25f * motor.unitsPerBlock)))
			{
				return true;
			}
		}
		return false;
	}

	public GameObject Summon(Vector3 position, bool showBottom = true, Vector3Int? beamTarget = null, bool invulnerable = false)
	{
		Resolve();
		EnsureResources();
		if (root == null)
		{
			root = new GameObject("Minecraft end crystals");
		}
		Crystal c = new Crystal
		{
			showBottom = showBottom,
			beamTarget = beamTarget,
			invulnerable = invulnerable,
			time = UnityEngine.Random.Range(0, 100000)
		};
		c.root = new GameObject("End Crystal");
		c.root.transform.SetParent(root.transform, worldPositionStays: false);
		c.root.transform.position = position;
		SetBounds(c);
		Transform transform = new GameObject("26.3 crystal model").transform;
		transform.SetParent(c.root.transform, worldPositionStays: false);
		transform.localScale = Vector3.one * 2f * motor.unitsPerBlock;
		transform.localPosition = Vector3.down * motor.unitsPerBlock;
		c.bottom = Part(transform, "Base", baseMesh);
		c.outer = Part(transform, "Outer glass", glassMesh);
		c.inner = Part(c.outer, "Inner glass", glassMesh);
		c.inner.localScale = Vector3.one * 0.875f;
		c.cube = Part(c.inner, "Cube", cubeMesh);
		c.cube.localScale = Vector3.one * (49f / 64f);
		c.bottom.gameObject.SetActive(showBottom);
		c.outer.localPosition = Vector3.up * (1.5f + Bob(c.time) * 0.5f);
		crystals.Add(c);
		MinecraftCommandEntity.Register(c.root, "minecraft:end_crystal", "End Crystal", 2f, () => c.Position, delegate(Vector3 to)
		{
			c.root.transform.position = to;
			SetBounds(c);
		}, delegate
		{
			Remove(c, notify: true);
		}, delegate(float amount, string type, Vector3? source, bool creative)
		{
			MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(type);
			return (definition == null || !definition.Has("is_fire")) && DamageCrystal(c, MinecraftDamageTypes.Get(type)?.Has("is_explosion") ?? false, null, creative, creative || (MinecraftDamageTypes.Get(type)?.Has("bypasses_invulnerability") ?? false));
		});
		return c.root;
	}

	private void SetBounds(Crystal c)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		c.bounds = new Bounds(c.Position + Vector3.up * unitsPerBlock, Vector3.one * 2f * unitsPerBlock);
	}

	public bool IntersectsPlacement(Bounds bounds)
	{
		return crystals.Any((Crystal c) => !c.removed && c.bounds.Intersects(bounds));
	}

	public bool HasAttackTarget()
	{
		Resolve();
		if (manager != null && manager.isMinecraftMode)
		{
			return Target() != null;
		}
		return false;
	}

	private Crystal Target()
	{
		if (manager.minecraftCamera == null)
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
		MinecraftPaintings component = GetComponent<MinecraftPaintings>();
		if (component != null && component.FindProjectileTarget(ray, num, out var distance2) != null)
		{
			num = distance2;
		}
		MinecraftItemFrames component2 = GetComponent<MinecraftItemFrames>();
		if (component2 != null && component2.FindProjectileTarget(ray, num, out var distance3) != null)
		{
			num = distance3;
		}
		float distance4;
		return FindProjectileTarget(ray, num, out distance4);
	}

	public bool TryAttack()
	{
		Resolve();
		if (manager == null || manager.InputBlocked || manager.isSpectator || !manager.isMinecraftMode)
		{
			return false;
		}
		Crystal crystal = Target();
		if (crystal == null)
		{
			return false;
		}
		world.SuppressMiningUntilAttackReleased();
		motor.TriggerSwing();
		DamageCrystal(crystal, explosion: false, null, player: true, manager.isCreative);
		return true;
	}

	public Crystal FindProjectileTarget(Ray ray, float limit, out float distance, ISet<int> ignored = null)
	{
		Resolve();
		distance = limit;
		Crystal result = null;
		foreach (Crystal crystal in crystals)
		{
			if (!crystal.removed && (ignored == null || !ignored.Contains(crystal.root.GetInstanceID())))
			{
				float distance2;
				float num = (crystal.bounds.Contains(ray.origin) ? 0f : (crystal.bounds.IntersectRay(ray, out distance2) ? distance2 : float.PositiveInfinity));
				if (num <= distance)
				{
					distance = num;
					result = crystal;
				}
			}
		}
		return result;
	}

	public bool DamageCrystal(Crystal crystal, bool explosion = false, MinecraftNpcHealth attacker = null, bool player = true, bool bypassInvulnerable = false)
	{
		if (crystal == null || crystal.removed || (crystal.invulnerable && !bypassInvulnerable) || (attacker != null && attacker.EntityId == "minecraft:ender_dragon"))
		{
			return false;
		}
		MinecraftCrystalExplosionSource minecraftCrystalExplosionSource = crystal.root.AddComponent<MinecraftCrystalExplosionSource>();
		minecraftCrystalExplosionSource.OwnerNpc = attacker;
		minecraftCrystalExplosionSource.PlayerOwned = player;
		Vector3 position = crystal.Position;
		Remove(crystal, notify: false);
		if (!explosion)
		{
			MinecraftExplosives.Explode(position, 6f, crystal.root);
		}
		GetComponent<MinecraftEntityWorld>()?.EndCrystalDestroyed(crystal, attacker, player);
		return true;
	}

	private void Remove(Crystal c, bool notify)
	{
		if (c != null && !c.removed)
		{
			c.removed = true;
			crystals.Remove(c);
			if (notify)
			{
				GetComponent<MinecraftEntityWorld>()?.EndCrystalDestroyed(c, null, player: false);
			}
			c.beam?.Dispose();
			c.root.SetActive(value: false);
			UnityEngine.Object.Destroy(c.root);
		}
	}

	public void Explode(Vector3 center, float radius, MinecraftNpcHealth attacker = null, bool player = false)
	{
		Resolve();
		float num = radius * motor.unitsPerBlock;
		Crystal[] array = crystals.ToArray();
		foreach (Crystal crystal in array)
		{
			if ((crystal.Position - center).sqrMagnitude <= num * num)
			{
				DamageCrystal(crystal, explosion: true, attacker, player);
			}
		}
	}

	public Crystal Nearest(Vector3 position, Bounds search)
	{
		Crystal result = null;
		float num = float.PositiveInfinity;
		foreach (Crystal crystal in crystals)
		{
			if (!crystal.removed && crystal.bounds.Intersects(search))
			{
				float sqrMagnitude = (crystal.Position - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					result = crystal;
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}

	private static Transform Part(Transform parent, string name, Mesh mesh)
	{
		GameObject obj = new GameObject(name);
		obj.transform.SetParent(parent, worldPositionStays: false);
		obj.AddComponent<MeshFilter>().sharedMesh = mesh;
		obj.AddComponent<MeshRenderer>().sharedMaterial = material;
		return obj.transform;
	}

	private static void EnsureResources()
	{
		if (!(material != null))
		{
			material = new Material(Resources.Load<Shader>("MinecraftEntity"))
			{
				mainTexture = LoadTexture("end_crystal"),
				name = "26.3 end crystal"
			};
			glassMesh = Cube("glass", new float[3] { -4f, -4f, -4f }, new float[3] { 8f, 8f, 8f }, 0f, 0f);
			cubeMesh = Cube("cube", new float[3] { -4f, -4f, -4f }, new float[3] { 8f, 8f, 8f }, 32f, 0f);
			baseMesh = Cube("base", new float[3] { -6f, 0f, -6f }, new float[3] { 12f, 4f, 12f }, 0f, 16f);
		}
	}

	private static Mesh Cube(string name, float[] min, float[] size, float u, float v)
	{
		Mesh mesh = MinecraftEntityModels.Build(new MinecraftEntityModels.Model
		{
			id = "end_crystal",
			width = 64,
			height = 32
		}, new MinecraftEntityModels.Part
		{
			name = name,
			cubes = new MinecraftEntityModels.Cube[1]
			{
				new MinecraftEntityModels.Cube
				{
					min = min,
					size = size,
					uv = new float[2] { u, v }
				}
			}
		});
		Vector3[] vertices = mesh.vertices;
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] = new Vector3(vertices[i].x, 0f - vertices[i].y, 0f - vertices[i].z);
		}
		mesh.vertices = vertices;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	internal static Texture2D LoadTexture(string name)
	{
		Texture2D obj = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false)
		{
			name = "26.3 " + name,
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Repeat
		};
		obj.LoadImage(Resources.Load<TextAsset>("MinecraftEndCrystals/" + name).bytes);
		return obj;
	}

	private void OnDestroy()
	{
		foreach (Crystal crystal in crystals)
		{
			crystal.beam?.Dispose();
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}
}
