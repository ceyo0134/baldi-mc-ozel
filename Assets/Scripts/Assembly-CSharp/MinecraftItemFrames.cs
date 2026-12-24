using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftItemFrames : MonoBehaviour
{
	public sealed class Frame
	{
		public Vector3Int cell;

		public Vector3Int face;

		public Bounds bounds;

		public GameObject root;

		public MinecraftItemStack item = new MinecraftItemStack();

		public int rotation;

		public bool glow;

		public bool invisible;

		public bool fixedFrame;

		public bool removed;

		internal GameObject visual;

		internal GameObject itemVisual;

		internal Mesh itemMesh;

		internal Material[] itemMaterials;

		internal bool ownItemMaterials;

		internal bool pendingItem;

		internal float nextItemRetry;
	}

	[Serializable]
	private sealed class FaceData
	{
		public float[] vertices;

		public float[] uv;

		public string texture;
	}

	[Serializable]
	private sealed class FrameModel
	{
		public FaceData[] faces;
	}

	[Serializable]
	private sealed class FixedItem
	{
		public string id;

		public string model;

		public string texture;

		public float[] @fixed;
	}

	[Serializable]
	private sealed class FixedItems
	{
		public FixedItem[] entries;
	}

	private static readonly Dictionary<string, FixedItem> itemTransforms = new Dictionary<string, FixedItem>();

	private static readonly Dictionary<string, Material> frameMaterials = new Dictionary<string, Material>();

	private static Mesh frameMesh;

	private static bool fixedLoaded;

	private readonly List<Frame> frames = new List<Frame>();

	private readonly List<DBox> shapes = new List<DBox>();

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftBlockWorld world;

	private MinecraftInventory inventory;

	private MinecraftCombat combat;

	private GameObject root;

	private long lastTick;

	private long nextSupportTick;

	private bool dirty = true;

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

	private static Vector3Int Face(Vector3 n)
	{
		if (!(Mathf.Abs(n.y) > 0.5f))
		{
			if (!(Mathf.Abs(n.x) > Mathf.Abs(n.z)))
			{
				if (!(n.z > 0f))
				{
					return Vector3Int.back;
				}
				return Vector3Int.forward;
			}
			if (!(n.x > 0f))
			{
				return Vector3Int.left;
			}
			return Vector3Int.right;
		}
		if (!(n.y > 0f))
		{
			return Vector3Int.down;
		}
		return Vector3Int.up;
	}

	private static Bounds Box(Vector3Int cell, Vector3Int face, bool map = false)
	{
		float num = (map ? 1f : 0.75f);
		float num2 = 2.5f;
		return new Bounds((cell + Vector3.one * 0.5f - (Vector3)face * (15f / 32f)) * num2, new Vector3((face.x != 0) ? 0.0625f : num, (face.y != 0) ? 0.0625f : num, (face.z != 0) ? 0.0625f : num) * num2);
	}

	private bool Survives(Vector3Int cell, Vector3Int face, Frame self = null)
	{
		if (self != null && self.fixedFrame)
		{
			return true;
		}
		if (motor.World == null)
		{
			return false;
		}
		Bounds bounds = Box(cell, face);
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
		foreach (Frame frame in frames)
		{
			if (frame != self && !frame.removed && frame.face == face && frame.bounds.Intersects(bounds))
			{
				return false;
			}
		}
		MinecraftPaintings component = GetComponent<MinecraftPaintings>();
		if ((object)component != null && component.IntersectsHanging(bounds, face))
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell - face);
		if (!(minecraftPlacedBlock != null))
		{
			return MinecraftDecorations.Support(world, cell, -face, center: false);
		}
		if (!MinecraftFluids.IsSourceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
		{
			if (face.y == 0)
			{
				if (!(minecraftPlacedBlock.blockId == "minecraft:repeater"))
				{
					return minecraftPlacedBlock.blockId == "minecraft:comparator";
				}
				return true;
			}
			return false;
		}
		return true;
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
		if (lastTick != motor.WorldTickCount)
		{
			lastTick = motor.WorldTickCount;
			if (dirty || lastTick >= nextSupportTick)
			{
				dirty = false;
				nextSupportTick = lastTick + 100;
				Frame[] array = frames.ToArray();
				foreach (Frame frame in array)
				{
					if (!Survives(frame.cell, frame.face, frame))
					{
						Break(frame, creative: false);
					}
				}
			}
		}
		foreach (Frame frame3 in frames)
		{
			if (frame3.pendingItem && Time.unscaledTime >= frame3.nextItemRetry)
			{
				UpdateItem(frame3);
			}
		}
		if (manager.ActionInputBlocked || manager.isSpectator || !MinecraftOptions.GetKeyDown("pick"))
		{
			return;
		}
		Frame frame2 = Target();
		if (frame2 == null)
		{
			return;
		}
		MinecraftItemStack minecraftItemStack = (frame2.item.IsEmpty ? new MinecraftItemStack(frame2.glow ? "glow_item_frame" : "item_frame") : frame2.item.Clone());
		minecraftItemStack.count = 1;
		for (int j = 0; j < 9; j++)
		{
			if (!inventory.GetSlot(j).IsEmpty && inventory.GetSlot(j).CanStackWith(minecraftItemStack))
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

	public bool TryUse(int slot)
	{
		Resolve();
		if (manager == null || manager.InputBlocked || manager.isSpectator || !manager.isMinecraftMode)
		{
			return false;
		}
		Frame frame = Target();
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (frame != null)
		{
			if (frame.fixedFrame)
			{
				return false;
			}
			if (frame.item.IsEmpty)
			{
				if (slot2.IsEmpty)
				{
					return false;
				}
				frame.item = slot2.Clone();
				frame.item.count = 1;
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
				Sound(frame, "add_item");
			}
			else
			{
				frame.rotation = (frame.rotation + 1) % 8;
				Sound(frame, "rotate_item");
			}
			UpdateItem(frame);
			Notify(frame);
			motor.TriggerSwing();
			return true;
		}
		if (slot2.id != "minecraft:item_frame" && slot2.id != "minecraft:glow_item_frame")
		{
			return false;
		}
		if (manager.isAdventure)
		{
			return false;
		}
		MinecraftBlockWorld.Target target = world.FindTarget();
		if (target == null)
		{
			return false;
		}
		Vector3Int face = Face(target.normal);
		Vector3Int cell = MinecraftBlockWorld.PlacementCell(target);
		if (!Survives(cell, face))
		{
			return true;
		}
		Frame f = Create(cell, face, slot2.id == "minecraft:glow_item_frame");
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		Sound(f, "place");
		Notify(f);
		motor.TriggerSwing();
		return true;
	}

	public GameObject Summon(Vector3 position, bool glow = false, int facing = 2, MinecraftItemStack item = null, int rotation = 0, bool invisible = false, bool fixedFrame = false)
	{
		Resolve();
		Vector3Int[] array = new Vector3Int[6]
		{
			Vector3Int.down,
			Vector3Int.up,
			Vector3Int.back,
			Vector3Int.forward,
			Vector3Int.left,
			Vector3Int.right
		};
		Frame frame = Create(MinecraftBlockWorld.WorldCell(position), array[Mathf.Clamp(facing, 0, 5)], glow);
		frame.item = item?.Clone() ?? new MinecraftItemStack();
		if (!frame.item.IsEmpty)
		{
			frame.item.count = 1;
		}
		frame.rotation = (rotation % 8 + 8) % 8;
		frame.invisible = invisible;
		frame.fixedFrame = fixedFrame;
		UpdateItem(frame);
		Notify(frame);
		return frame.root;
	}

	private Frame Create(Vector3Int cell, Vector3Int face, bool glow)
	{
		if (root == null)
		{
			root = new GameObject("Minecraft item frames");
		}
		Frame f = new Frame
		{
			cell = cell,
			face = face,
			glow = glow,
			bounds = Box(cell, face)
		};
		f.root = new GameObject(glow ? "Glow Item Frame" : "Item Frame");
		f.root.transform.SetParent(root.transform, worldPositionStays: false);
		f.root.transform.position = f.bounds.center;
		f.root.transform.rotation = Quaternion.LookRotation(-(Vector3)face, (face.y > 0) ? Vector3.back : ((face.y < 0) ? Vector3.forward : Vector3.up));
		f.root.transform.localScale = Vector3.one * motor.unitsPerBlock;
		f.visual = new GameObject("Frame");
		f.visual.transform.SetParent(f.root.transform, worldPositionStays: false);
		f.visual.AddComponent<MeshFilter>().sharedMesh = GetFrameMesh();
		f.visual.AddComponent<MeshRenderer>().sharedMaterials = new Material[2]
		{
			Material("birch_planks", glow: false),
			Material(glow ? "glow_item_frame" : "item_frame", glow)
		};
		frames.Add(f);
		MinecraftCommandEntity.Register(f.root, glow ? "minecraft:glow_item_frame" : "minecraft:item_frame", glow ? "Glow Item Frame" : "Item Frame", 0.75f, () => f.bounds.min, (Vector3 to) =>
		{
			Teleport(f, to);
		}, () =>
		{
			Break(f, creative: false);
		}, (float amount, string type, Vector3? source, bool creative) => amount > 0f && DamageFrame(f, creative));
		return f;
	}

	private void Teleport(Frame f, Vector3 to)
	{
		f.cell = MinecraftBlockWorld.WorldCell(to);
		f.bounds = Box(f.cell, f.face);
		f.root.transform.position = f.bounds.center;
		dirty = true;
	}

	public bool IntersectsHanging(Bounds bounds, Vector3Int face)
	{
		return frames.Any((Frame f) => !f.removed && f.face == face && f.bounds.Intersects(bounds));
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

	private Frame Target()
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
		MinecraftEndCrystals component2 = GetComponent<MinecraftEndCrystals>();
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
		Frame frame = Target();
		if (frame == null)
		{
			return false;
		}
		world.SuppressMiningUntilAttackReleased();
		DamageFrame(frame, manager.isCreative);
		motor.TriggerSwing();
		return true;
	}

	public Frame FindProjectileTarget(Ray ray, float maxDistance, out float distance, ISet<int> ignored = null)
	{
		Resolve();
		distance = maxDistance;
		Frame result = null;
		foreach (Frame frame in frames)
		{
			if (!frame.removed && (ignored == null || !ignored.Contains(frame.root.GetInstanceID())) && frame.bounds.IntersectRay(ray, out var distance2) && distance2 <= distance)
			{
				distance = distance2;
				result = frame;
			}
		}
		return result;
	}

	public bool DamageFrame(Frame f, bool creative = false, bool mob = false)
	{
		if (f == null || f.removed || (f.fixedFrame && !creative) || (mob && !MinecraftCommandRules.GetBool("mob_griefing")))
		{
			return false;
		}
		if (!f.item.IsEmpty)
		{
			DropItem(f, creative);
			f.rotation = 0;
			UpdateItem(f);
			Sound(f, "remove_item");
			Notify(f);
		}
		else
		{
			Break(f, creative);
		}
		return true;
	}

	private void DropItem(Frame f, bool creative)
	{
		if (!f.item.IsEmpty && !creative && MinecraftCommandRules.GetBool("entity_drops"))
		{
			MinecraftDroppedItem.SpawnAt(inventory, f.item.Clone(), f.bounds.center + (Vector3)f.face * 0.15f * motor.unitsPerBlock);
		}
		f.item = new MinecraftItemStack();
	}

	public void Explode(Vector3 position, float radius)
	{
		Resolve();
		Frame[] array = frames.ToArray();
		foreach (Frame frame in array)
		{
			Vector3 vector = frame.bounds.center - position;
			if (!frame.fixedFrame && !(vector.magnitude > radius * motor.unitsPerBlock) && !MinecraftLargeFireball.RaycastSolid(motor, new Ray(position, vector.normalized), Mathf.Max(0f, vector.magnitude - 0.01f), out var _))
			{
				Break(frame, creative: false);
			}
		}
	}

	private void Break(Frame f, bool creative)
	{
		if (f != null && !f.removed)
		{
			f.removed = true;
			frames.Remove(f);
			DropItem(f, creative);
			Sound(f, "break");
			Notify(f);
			if (!creative && MinecraftCommandRules.GetBool("entity_drops"))
			{
				MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack(f.glow ? "glow_item_frame" : "item_frame"), f.bounds.center + (Vector3)f.face * 0.15f * motor.unitsPerBlock);
			}
			ClearItem(f);
			f.root.SetActive(value: false);
			UnityEngine.Object.Destroy(f.root);
		}
	}

	private static void Sound(Frame f, string sound)
	{
		MinecraftAudio.PlayAt("entity." + (f.glow ? "glow_item_frame" : "item_frame") + "." + sound, f.bounds.center);
	}

	private void Notify(Frame f)
	{
		GetComponent<MinecraftRedstoneWorld>()?.NotifyAnalogChanged();
		MinecraftSculk.Emit(14, f.bounds.center, player: true);
	}

	public int AnalogSignal(Vector3Int cell, Vector3Int face)
	{
		int num = -1;
		foreach (Frame frame in frames)
		{
			if (!frame.removed && frame.cell == cell && frame.face == face)
			{
				if (num >= 0)
				{
					return -1;
				}
				num = ((!frame.item.IsEmpty) ? (frame.rotation + 1) : 0);
			}
		}
		return num;
	}

	private void ClearItem(Frame f)
	{
		if (f.itemVisual != null)
		{
			UnityEngine.Object.Destroy(f.itemVisual);
		}
		if (f.itemMesh != null)
		{
			UnityEngine.Object.Destroy(f.itemMesh);
		}
		if (f.ownItemMaterials && f.itemMaterials != null)
		{
			Material[] itemMaterials = f.itemMaterials;
			foreach (Material material in itemMaterials)
			{
				if (material != null)
				{
					UnityEngine.Object.Destroy(material);
				}
			}
		}
		f.itemVisual = null;
		f.itemMesh = null;
		f.itemMaterials = null;
		f.ownItemMaterials = false;
	}

	private void UpdateItem(Frame f)
	{
		ClearItem(f);
		f.pendingItem = false;
		f.nextItemRetry = Time.unscaledTime + 0.25f;
		f.visual.SetActive(!f.invisible);
		bool map = f.item.components.ContainsKey("minecraft:map_id");
		f.bounds = Box(f.cell, f.face, map);
		if (f.item.IsEmpty)
		{
			return;
		}
		if (!fixedLoaded)
		{
			fixedLoaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/framed_items26_3");
			if (textAsset != null)
			{
				FixedItem[] entries = JsonUtility.FromJson<FixedItems>(textAsset.text).entries;
				foreach (FixedItem fixedItem in entries)
				{
					itemTransforms[fixedItem.id] = fixedItem;
				}
			}
		}
		bool flag = MinecraftBlockCatalog.Get(f.item.id)?.blockClass == "SchoolTile";
		if (flag && (!MinecraftBlockCatalog.TryGetCustomMaterial(f.item.id, out var material) || material == null || material.mainTexture == null))
		{
			f.pendingItem = true;
			return;
		}
		itemTransforms.TryGetValue(f.item.id, out var value);
		MinecraftBlockModels.Geometry geometry = MinecraftBlockItemVisuals.Geometry(f.item);
		bool flag2 = geometry != null;
		if (flag && (geometry == null || geometry.materials.Any((Material m) => m == null || m.mainTexture == null)))
		{
			MinecraftBlockItemVisuals.Invalidate(f.item.id);
			f.pendingItem = true;
			return;
		}
		if (flag2)
		{
			f.itemMesh = UnityEngine.Object.Instantiate(geometry.mesh);
			f.itemMaterials = geometry.materials;
		}
		else
		{
			Texture2D texture2D = MinecraftItemTintTextures.Texture(f.item, value?.model) ?? ((value != null && value.texture != null) ? Resources.Load<Texture2D>("MinecraftItems/" + value.texture) : null) ?? (MinecraftItemRegistry.WorldSprite(f.item) as Texture2D);
			if (texture2D == null)
			{
				f.pendingItem = true;
				return;
			}
			f.itemMesh = ((f.item.Definition != null && f.item.Definition.shield) ? UnityEngine.Object.Instantiate(MinecraftSpecialItemModels.ShieldMesh) : MinecraftHeldItemView.BuildMesh(texture2D));
			if (f.item.Definition != null && f.item.Definition.shield)
			{
				texture2D = MinecraftItemTintTextures.ShieldTexture(f.item);
			}
			f.itemMaterials = new Material[1]
			{
				new Material(Resources.Load<Shader>("MinecraftHeldItem"))
				{
					mainTexture = texture2D
				}
			};
			f.ownItemMaterials = true;
		}
		Matrix4x4 matrix4x = Matrix4x4.identity;
		float[] array = value?.@fixed;
		if (array == null || array.Length != 9)
		{
			array = ((!flag2) ? new float[9] { 0f, 180f, 0f, 0f, 0f, 0f, 1f, 1f, 1f } : new float[9] { 0f, 0f, 0f, 0f, 0f, 0f, 0.5f, 0.5f, 0.5f });
		}
		if (array != null && array.Length == 9)
		{
			matrix4x = Matrix4x4.TRS(new Vector3(array[3], array[4], array[5]), Quaternion.AngleAxis(array[0], Vector3.right) * Quaternion.AngleAxis(array[1], Vector3.up) * Quaternion.AngleAxis(array[2], Vector3.forward), new Vector3(array[6], array[7], array[8]));
		}
		if (flag2)
		{
			matrix4x *= Matrix4x4.Translate(-Vector3.one * 0.5f);
		}
		Vector3[] vertices = f.itemMesh.vertices;
		for (int num = 0; num < vertices.Length; num++)
		{
			vertices[num] = matrix4x.MultiplyPoint3x4(vertices[num]);
		}
		f.itemMesh.vertices = vertices;
		f.itemMesh.RecalculateBounds();
		f.itemMesh.RecalculateNormals();
		if (flag2)
		{
			MinecraftBlockModels.ConvertSourceItemToWorld(f.itemMesh);
		}
		f.itemVisual = new GameObject("Framed " + f.item.DisplayName);
		f.itemVisual.transform.SetParent(f.root.transform, worldPositionStays: false);
		f.itemVisual.transform.localPosition = new Vector3(0f, 0f, f.invisible ? (1f / 32f) : (-0.03325f));
		f.itemVisual.transform.localRotation = Quaternion.AngleAxis(f.rotation * 45, Vector3.forward);
		f.itemVisual.transform.localScale = Vector3.one * 0.5f;
		f.itemVisual.AddComponent<MeshFilter>().sharedMesh = f.itemMesh;
		f.itemVisual.AddComponent<MeshRenderer>().sharedMaterials = f.itemMaterials;
	}

	private static Material Material(string texture, bool glow)
	{
		string text = texture + "/" + glow;
		if (frameMaterials.TryGetValue(text, out var value) && value != null)
		{
			return value;
		}
		Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false)
		{
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp,
			name = "26.3 " + texture
		};
		texture2D.LoadImage(Resources.Load<TextAsset>("MinecraftFrames/" + texture).bytes);
		value = new Material(Resources.Load<Shader>(glow ? "MinecraftHeldItem" : "MinecraftBlock"))
		{
			name = "26.3 frame " + text,
			mainTexture = texture2D
		};
		frameMaterials[text] = value;
		return value;
	}

	private static Mesh GetFrameMesh()
	{
		if (frameMesh != null)
		{
			return frameMesh;
		}
		FrameModel frameModel = JsonUtility.FromJson<FrameModel>(Resources.Load<TextAsset>("MinecraftFrames/model").text);
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		FaceData[] faces = frameModel.faces;
		foreach (FaceData faceData in faces)
		{
			int count = list.Count;
			for (int j = 0; j < 4; j++)
			{
				list.Add(new Vector3(faceData.vertices[j * 3], faceData.vertices[j * 3 + 1], faceData.vertices[j * 3 + 2]));
			}
			list2.AddRange(new Vector2[4]
			{
				new Vector2(faceData.uv[0] / 16f, 1f - faceData.uv[1] / 16f),
				new Vector2(faceData.uv[0] / 16f, 1f - faceData.uv[3] / 16f),
				new Vector2(faceData.uv[2] / 16f, 1f - faceData.uv[3] / 16f),
				new Vector2(faceData.uv[2] / 16f, 1f - faceData.uv[1] / 16f)
			});
			((faceData.texture == "wood") ? list3 : list4).AddRange(new int[6]
			{
				count,
				count + 1,
				count + 2,
				count,
				count + 2,
				count + 3
			});
		}
		frameMesh = new Mesh
		{
			name = "26.3 item frame"
		};
		frameMesh.SetVertices(list);
		frameMesh.SetUVs(0, list2);
		frameMesh.subMeshCount = 2;
		frameMesh.SetTriangles(list3, 0);
		frameMesh.SetTriangles(list4, 1);
		frameMesh.colors = Enumerable.Repeat(Color.white, list.Count).ToArray();
		frameMesh.RecalculateNormals();
		frameMesh.RecalculateBounds();
		return frameMesh;
	}

	private void OnDestroy()
	{
		if (world != null)
		{
			world.Changed -= Changed;
		}
		foreach (Frame frame in frames)
		{
			ClearItem(frame);
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}
}
