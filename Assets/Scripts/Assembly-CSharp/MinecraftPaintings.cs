using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftPaintings : MonoBehaviour
{
	[Serializable]
	public sealed class Variant
	{
		public string id;

		public string texture;

		public string title;

		public string author;

		public int width;

		public int height;

		public bool placeable;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Variant[] variants;
	}

	public sealed class Painting
	{
		public Variant variant;

		public Vector3Int cell;

		public Vector3Int face;

		public Bounds bounds;

		public GameObject root;

		internal Mesh mesh;

		internal string customName;

		internal bool removed;
	}

	private static Variant[] variants;

	private readonly List<Painting> paintings = new List<Painting>();

	private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private readonly List<DBox> shapes = new List<DBox>();

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftBlockWorld world;

	private MinecraftInventory inventory;

	private MinecraftCombat combat;

	private GameObject root;

	private long lastTick;

	private bool dirty = true;

	private int nextSupportTick;

	public static IReadOnlyList<Variant> Variants
	{
		get
		{
			if (variants == null)
			{
				TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/paintings26_3");
				variants = ((textAsset != null) ? JsonUtility.FromJson<Catalog>(textAsset.text).variants : Array.Empty<Variant>());
			}
			return variants;
		}
	}

	public static string ValidateVariant(string raw)
	{
		string id = MinecraftItemRegistry.NormalizeId(MinecraftCommandReader.Unquote(raw));
		if (!Variants.Any((Variant v) => v.id == id))
		{
			throw new MinecraftCommandException("Unknown painting variant '" + id + "'");
		}
		return id;
	}

	public static string Tooltip(MinecraftItemStack stack)
	{
		if (stack.id != "minecraft:painting" || !stack.components.TryGetValue("minecraft:painting/variant", out var raw))
		{
			return null;
		}
		Variant variant = Variants.FirstOrDefault((Variant v) => v.id == MinecraftItemRegistry.NormalizeId(MinecraftCommandReader.Unquote(raw)));
		if (variant == null)
		{
			return null;
		}
		return (string.IsNullOrEmpty(variant.title) ? "" : ("\n§e" + variant.title)) + (string.IsNullOrEmpty(variant.author) ? "" : ("\n§7" + variant.author)) + "\n§7" + variant.width + "×" + variant.height;
	}

	private void Resolve()
	{
		if (!(manager != null))
		{
			manager = GetComponent<MinecraftIntegrationManager>();
			motor = GetComponent<MinecraftPlayerController>();
			world = GetComponent<MinecraftBlockWorld>();
			inventory = GetComponent<MinecraftInventory>();
			combat = GetComponent<MinecraftCombat>();
			if (world != null)
			{
				world.Changed += Changed;
			}
		}
	}

	private void Changed(Vector3Int cell)
	{
		dirty = true;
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
			lastTick = num;
			if (dirty || num >= nextSupportTick)
			{
				dirty = false;
				nextSupportTick = (int)num + 100;
				Painting[] array = paintings.ToArray();
				foreach (Painting painting in array)
				{
					if (!Survives(painting.variant, painting.cell, painting.face, painting))
					{
						Break(painting, creative: false);
					}
				}
			}
		}
		if (manager.ActionInputBlocked || manager.isSpectator || !MinecraftOptions.GetKeyDown("pick"))
		{
			return;
		}
		Painting painting2 = Target(combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		if (painting2 == null)
		{
			return;
		}
		MinecraftItemStack minecraftItemStack = new MinecraftItemStack("painting");
		if (manager.isCreative && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)))
		{
			minecraftItemStack.components["minecraft:painting/variant"] = "\"" + painting2.variant.id + "\"";
		}
		for (int j = 0; j < 9; j++)
		{
			if (inventory.GetSlot(j).CanStackWith(minecraftItemStack) && !inventory.GetSlot(j).IsEmpty)
			{
				inventory.selected = j;
				return;
			}
		}
		if (manager.isCreative)
		{
			inventory.SetSlotFromCommand(inventory.selected, minecraftItemStack);
		}
	}

	private static Vector3Int Face(Vector3 normal)
	{
		if (!(Mathf.Abs(normal.x) > Mathf.Abs(normal.z)))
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

	private static Vector3Int Left(Vector3Int face)
	{
		return new Vector3Int(face.z, 0, -face.x);
	}

	private static Bounds Box(Variant v, Vector3Int cell, Vector3Int face)
	{
		float num = 2.5f;
		return new Bounds((cell + Vector3.one * 0.5f - (Vector3)face * (15f / 32f) + (Vector3)Left(face) * ((v.width % 2 == 0) ? 0.5f : 0f) + Vector3.up * ((v.height % 2 == 0) ? 0.5f : 0f)) * num, new Vector3((face.x == 0) ? ((float)v.width) : 0.0625f, v.height, (face.z == 0) ? ((float)v.width) : 0.0625f) * num);
	}

	private bool Survives(Variant v, Vector3Int cell, Vector3Int face, Painting self = null)
	{
		if (v == null || motor.World == null || face.y != 0)
		{
			return false;
		}
		Bounds bounds = Box(v, cell, face);
		DBox region = new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max)).Deflate(0.001001);
		shapes.Clear();
		motor.World.GetBlockShapes(region, shapes);
		foreach (DBox shape in shapes)
		{
			if (region.Intersects(shape))
			{
				return false;
			}
		}
		foreach (Painting painting in paintings)
		{
			if (painting != self && !painting.removed && painting.bounds.Intersects(bounds))
			{
				return false;
			}
		}
		MinecraftItemFrames component = GetComponent<MinecraftItemFrames>();
		if ((object)component != null && component.IntersectsHanging(bounds, face))
		{
			return false;
		}
		Vector3 vector = Left(face);
		float unitsPerBlock = motor.unitsPerBlock;
		for (int i = 0; i < v.width; i++)
		{
			for (int j = 0; j < v.height; j++)
			{
				Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(bounds.center + vector * ((float)i + 0.5f - (float)v.width * 0.5f) * unitsPerBlock + Vector3.up * ((float)j + 0.5f - (float)v.height * 0.5f) * unitsPerBlock + (Vector3)face * (15f / 32f) * unitsPerBlock);
				MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int - face);
				if (minecraftPlacedBlock != null)
				{
					if (!MinecraftFluids.IsSourceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state) && minecraftPlacedBlock.blockId != "minecraft:repeater" && minecraftPlacedBlock.blockId != "minecraft:comparator")
					{
						return false;
					}
				}
				else if (!MinecraftDecorations.Support(world, vector3Int, -face, center: false))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool TryUse(int slot)
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.InputBlocked || manager.isSpectator || manager.isAdventure || inventory.GetSlot(slot).id != "minecraft:painting")
		{
			return false;
		}
		MinecraftBlockWorld.Target target = world.FindTarget();
		if (target == null || Mathf.Abs(target.normal.y) > 0.5f)
		{
			return false;
		}
		Vector3Int face = Face(target.normal);
		Vector3Int cell = MinecraftBlockWorld.PlacementCell(target);
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		Variant variant = null;
		if (slot2.components.TryGetValue("minecraft:painting/variant", out var raw))
		{
			variant = Variants.FirstOrDefault((Variant v) => v.id == MinecraftItemRegistry.NormalizeId(MinecraftCommandReader.Unquote(raw)));
		}
		else
		{
			int num = 0;
			List<Variant> list = new List<Variant>();
			foreach (Variant variant2 in Variants)
			{
				int num2 = variant2.width * variant2.height;
				if (variant2.placeable && num2 >= num && Survives(variant2, cell, face))
				{
					if (num2 > num)
					{
						list.Clear();
						num = num2;
					}
					list.Add(variant2);
				}
			}
			if (list.Count > 0)
			{
				variant = list[UnityEngine.Random.Range(0, list.Count)];
			}
		}
		if (variant == null || !Survives(variant, cell, face))
		{
			return true;
		}
		Create(variant, cell, face, slot2.components.TryGetValue("minecraft:custom_name", out var value) ? MinecraftCommandDispatcher.TextComponent(value) : null);
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		MinecraftAudio.PlayAt("entity.painting.place", target.point);
		MinecraftSculk.Emit(14, target.point, player: true);
		return true;
	}

	public GameObject Summon(Vector3 position, string variant = "minecraft:kebab", int facing = 0, string customName = null)
	{
		Resolve();
		Variant variant2 = Variants.FirstOrDefault((Variant n) => n.id == MinecraftItemRegistry.NormalizeId(variant));
		if (variant2 == null)
		{
			throw new MinecraftCommandException("Unknown painting variant '" + variant + "'");
		}
		Vector3Int[] array = new Vector3Int[4]
		{
			Vector3Int.forward,
			Vector3Int.left,
			Vector3Int.back,
			Vector3Int.right
		};
		return Create(variant2, MinecraftBlockWorld.WorldCell(position), array[(facing % 4 + 4) % 4], customName).root;
	}

	private Painting Create(Variant variant, Vector3Int cell, Vector3Int face, string customName)
	{
		if (root == null)
		{
			root = new GameObject("Minecraft paintings");
		}
		Painting p = new Painting
		{
			variant = variant,
			cell = cell,
			face = face,
			bounds = Box(variant, cell, face),
			customName = customName
		};
		p.root = new GameObject("Painting " + variant.id);
		p.root.transform.SetParent(root.transform, worldPositionStays: false);
		p.root.transform.position = p.bounds.center;
		p.root.transform.rotation = Quaternion.LookRotation(-(Vector3)face);
		p.root.transform.localScale = Vector3.one * motor.unitsPerBlock;
		p.mesh = BuildMesh(variant);
		p.root.AddComponent<MeshFilter>().sharedMesh = p.mesh;
		p.root.AddComponent<MeshRenderer>().sharedMaterials = new Material[2]
		{
			Material(variant.texture),
			Material("back")
		};
		paintings.Add(p);
		MinecraftCommandEntity.Register(p.root, "minecraft:painting", customName ?? "Painting", variant.height, () => p.bounds.min, (Vector3 to) =>
		{
			Teleport(p, to);
		}, () =>
		{
			Break(p, creative: false);
		}, (float amount, string type, Vector3? source, bool creative) =>
		{
			if (amount <= 0f)
			{
				return false;
			}
			Break(p, creative);
			return true;
		});
		return p;
	}

	private void Teleport(Painting p, Vector3 to)
	{
		p.cell = MinecraftBlockWorld.WorldCell(to);
		p.bounds = Box(p.variant, p.cell, p.face);
		p.root.transform.position = p.bounds.center;
		dirty = true;
	}

	private Material Material(string texture)
	{
		if (materials.TryGetValue(texture, out var value))
		{
			return value;
		}
		value = new Material(Resources.Load<Shader>("MinecraftHeldItem"))
		{
			name = "26.3 painting " + texture,
			mainTexture = Resources.Load<Texture2D>("MinecraftPaintings/" + texture)
		};
		materials[texture] = value;
		return value;
	}

	public bool IntersectsHanging(Bounds bounds, Vector3Int face)
	{
		return paintings.Any((Painting p) => !p.removed && p.face == face && p.bounds.Intersects(bounds));
	}

	public bool HasAttackTarget()
	{
		Resolve();
		if (manager != null && manager.isMinecraftMode)
		{
			return Target(combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0)) != null;
		}
		return false;
	}

	private Painting Target(float blocks)
	{
		if (manager.minecraftCamera == null)
		{
			return null;
		}
		return RayTarget(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), blocks * motor.unitsPerBlock, checkLiving: true);
	}

	private Painting RayTarget(Ray ray, float range, bool checkLiving)
	{
		float num = range;
		if (MinecraftLargeFireball.RaycastSolid(motor, ray, range, out var nearest))
		{
			num = nearest.distance;
		}
		if (checkLiving)
		{
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (item != null && item.IsAvailable && item.IntersectAttackRay(ray, 0f, out var distance))
				{
					num = Mathf.Min(num, distance);
				}
			}
		}
		MinecraftItemFrames component = GetComponent<MinecraftItemFrames>();
		if (component != null && component.FindProjectileTarget(ray, num, out var distance2) != null)
		{
			num = distance2;
		}
		MinecraftEndCrystals component2 = GetComponent<MinecraftEndCrystals>();
		if (component2 != null && component2.FindProjectileTarget(ray, num, out var distance3) != null)
		{
			num = distance3;
		}
		Painting result = null;
		foreach (Painting painting in paintings)
		{
			if (!painting.removed && painting.bounds.IntersectRay(ray, out var distance4) && distance4 <= num)
			{
				num = distance4;
				result = painting;
			}
		}
		return result;
	}

	public bool TryAttack()
	{
		Resolve();
		if (manager == null || manager.InputBlocked || manager.isSpectator || !manager.isMinecraftMode)
		{
			return false;
		}
		Painting painting = Target(combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		if (painting == null)
		{
			return false;
		}
		world?.SuppressMiningUntilAttackReleased();
		Break(painting, manager.isCreative);
		motor.TriggerSwing();
		return true;
	}

	public Painting FindProjectileTarget(Ray ray, float maxDistance, out float distance, ISet<int> ignored = null)
	{
		Resolve();
		distance = maxDistance;
		Painting result = null;
		foreach (Painting painting in paintings)
		{
			if (!painting.removed && (ignored == null || !ignored.Contains(painting.root.GetInstanceID())) && painting.bounds.IntersectRay(ray, out var distance2) && distance2 <= distance)
			{
				distance = distance2;
				result = painting;
			}
		}
		return result;
	}

	public bool DamagePainting(Painting p, bool creative = false, bool mob = false)
	{
		if (p == null || p.removed || (mob && !MinecraftCommandRules.GetBool("mob_griefing")))
		{
			return false;
		}
		Break(p, creative);
		return true;
	}

	public void Explode(Vector3 position, float radius)
	{
		Resolve();
		Painting[] array = paintings.ToArray();
		foreach (Painting painting in array)
		{
			Vector3 vector = painting.bounds.center - position;
			if (!(vector.magnitude > radius * motor.unitsPerBlock) && !MinecraftLargeFireball.RaycastSolid(motor, new Ray(position, vector.normalized), Mathf.Max(0f, vector.magnitude - 0.01f), out var _))
			{
				Break(painting, creative: false);
			}
		}
	}

	private void Break(Painting p, bool creative)
	{
		if (p == null || p.removed)
		{
			return;
		}
		p.removed = true;
		paintings.Remove(p);
		p.root.SetActive(value: false);
		if (MinecraftCommandRules.GetBool("entity_drops"))
		{
			MinecraftAudio.PlayAt("entity.painting.break", p.bounds.center);
			if (!creative)
			{
				MinecraftItemStack minecraftItemStack = new MinecraftItemStack("painting");
				if (p.customName != null)
				{
					minecraftItemStack.components["minecraft:custom_name"] = "\"" + p.customName.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
				}
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, p.bounds.center + (Vector3)p.face * 0.15f * motor.unitsPerBlock);
			}
		}
		UnityEngine.Object.Destroy(p.mesh);
		UnityEngine.Object.Destroy(p.root);
	}

	private static Mesh BuildMesh(Variant v)
	{
		List<Vector3> vertices = new List<Vector3>();
		List<Vector2> uv = new List<Vector2>();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		Action<Vector3, Vector3, Vector3, Vector3, Rect, List<int>> action = (Vector3 a, Vector3 b, Vector3 c, Vector3 d, Rect r, List<int> triangles) =>
		{
			int count = vertices.Count;
			vertices.AddRange(new Vector3[4] { a, b, c, d });
			uv.AddRange(new Vector2[4]
			{
				new Vector2(r.xMin, r.yMin),
				new Vector2(r.xMax, r.yMin),
				new Vector2(r.xMax, r.yMax),
				new Vector2(r.xMin, r.yMax)
			});
			triangles.AddRange(new int[6]
			{
				count,
				count + 2,
				count + 1,
				count,
				count + 3,
				count + 2
			});
		};
		float num = 1f / 32f;
		for (int num2 = 0; num2 < v.width; num2++)
		{
			for (int num3 = 0; num3 < v.height; num3++)
			{
				float num4 = (float)num2 - (float)v.width * 0.5f;
				float x = num4 + 1f;
				float num5 = (float)num3 - (float)v.height * 0.5f;
				float y = num5 + 1f;
				action(new Vector3(num4, num5, 0f - num), new Vector3(x, num5, 0f - num), new Vector3(x, y, 0f - num), new Vector3(num4, y, 0f - num), new Rect((float)num2 / (float)v.width, (float)num3 / (float)v.height, 1f / (float)v.width, 1f / (float)v.height), list);
				action(new Vector3(x, num5, num), new Vector3(num4, num5, num), new Vector3(num4, y, num), new Vector3(x, y, num), new Rect(0f, 0f, 1f, 1f), list2);
				if (num3 == v.height - 1)
				{
					action(new Vector3(num4, y, 0f - num), new Vector3(x, y, 0f - num), new Vector3(x, y, num), new Vector3(num4, y, num), new Rect(0f, 0f, 1f, 0.0625f), list2);
				}
				if (num3 == 0)
				{
					action(new Vector3(num4, num5, num), new Vector3(x, num5, num), new Vector3(x, num5, 0f - num), new Vector3(num4, num5, 0f - num), new Rect(0f, 0f, 1f, 0.0625f), list2);
				}
				if (num2 == 0)
				{
					action(new Vector3(num4, num5, num), new Vector3(num4, num5, 0f - num), new Vector3(num4, y, 0f - num), new Vector3(num4, y, num), new Rect(0f, 0f, 0.0625f, 1f), list2);
				}
				if (num2 == v.width - 1)
				{
					action(new Vector3(x, num5, 0f - num), new Vector3(x, num5, num), new Vector3(x, y, num), new Vector3(x, y, 0f - num), new Rect(0f, 0f, 0.0625f, 1f), list2);
				}
			}
		}
		Mesh mesh = new Mesh();
		mesh.name = "26.3 painting " + v.id;
		mesh.SetVertices(vertices);
		mesh.SetUVs(0, uv);
		mesh.subMeshCount = 2;
		mesh.SetTriangles(list, 0);
		mesh.SetTriangles(list2, 1);
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	private void OnDestroy()
	{
		if (world != null)
		{
			world.Changed -= Changed;
		}
		foreach (Painting painting in paintings)
		{
			if (painting.mesh != null)
			{
				UnityEngine.Object.Destroy(painting.mesh);
			}
		}
		foreach (Material value in materials.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}
}
