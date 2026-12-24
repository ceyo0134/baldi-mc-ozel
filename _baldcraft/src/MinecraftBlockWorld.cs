using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

[DefaultExecutionOrder(-20)]
public sealed class MinecraftBlockWorld : MonoBehaviour
{
	public sealed class Target
	{
		public MinecraftPlacedBlock placed;

		public MinecraftSchoolTiles.SectionTarget school;

		public MinecraftSchoolDoors.DoorTarget door;

		public MinecraftSchoolFurniture.Piece furniture;

		public Collider collider;

		public Vector3 point;

		public Vector3 normal;

		public Bounds bounds;

		public string itemId;

		public bool missing;

		public string Key
		{
			get
			{
				if (!(placed != null))
				{
					if (school == null)
					{
						if (door == null)
						{
							if (furniture == null)
							{
								return "";
							}
							return "furniture:" + furniture.root.GetInstanceID();
						}
						return "door:" + door.cellID;
					}
					return "school:" + school.cellID;
				}
				Vector3Int cell = placed.cell;
				return "placed:" + cell.ToString();
			}
		}
	}

	private sealed class NativeCommandCell
	{
		public MinecraftSchoolTiles.SectionTarget section;

		public MinecraftSchoolDoors.DoorTarget door;

		public string Id
		{
			get
			{
				if (section == null)
				{
					return door.itemId;
				}
				return section.itemId;
			}
		}

		public bool Present
		{
			get
			{
				if (section == null)
				{
					return MinecraftSchoolDoors.CommandTargetPresent(door);
				}
				return MinecraftSchoolTiles.CommandTargetPresent(section);
			}
		}

		public Bounds Bounds
		{
			get
			{
				if (section == null)
				{
					return door.cellWorldBounds;
				}
				return section.cellWorldBounds;
			}
		}
	}

	public const float BlockSize = 2.5f;

	public float BlockInteractionRange = 4.5f;

	public float BaseBlockBreakSpeed = 1f;

	public float BaseMiningEfficiency;

	public float BaseSubmergedMiningSpeed = 0.2f;

	private readonly Dictionary<Vector3Int, MinecraftPlacedBlock> blocks = new Dictionary<Vector3Int, MinecraftPlacedBlock>();

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private MinecraftPlayerStats stats;

	private MinecraftSchoolTiles school;

	private MinecraftSchoolDoors doors;

	private MinecraftSchoolFurniture furniture;

	private GameObject root;

	private GameObject selection;

	private GameObject cracks;

	private LineRenderer outline;

	private Material outlineMaterial;

	private Material crackMaterial;

	private Mesh crackMesh;

	private Target target;

	private string miningKey;

	private string miningTool;

	private float progress;

	private int destroyDelay;

	private int placeDelay;

	private int worldTicks;

	private int lastPlaceFrame = -1;

	private int blockAttackFrame = -1;

	private bool active;

	private bool waitForAttackRelease;

	private readonly Queue<Vector3Int> visualChanges = new Queue<Vector3Int>();

	private readonly HashSet<Vector3Int> queuedVisuals = new HashSet<Vector3Int>();

	private static readonly Vector3Int[] faceDirections = new Vector3Int[6]
	{
		Vector3Int.down,
		Vector3Int.up,
		Vector3Int.back,
		Vector3Int.forward,
		Vector3Int.left,
		Vector3Int.right
	};

	private readonly HashSet<Vector3Int> netherVineCells = new HashSet<Vector3Int>();

	private readonly List<Vector3Int> vineTickCells = new List<Vector3Int>();

	private Texture2D frostOverlay;

	private readonly Dictionary<Vector3Int, List<NativeCommandCell>> commandNativeCells = new Dictionary<Vector3Int, List<NativeCommandCell>>();

	private readonly HashSet<Vector3Int> commandChanges = new HashSet<Vector3Int>();

	private readonly List<Vector3Int> commandChangeOrder = new List<Vector3Int>();

	private int commandBatchDepth;

	private bool commandNativeChanged;

	public Target CurrentTarget => target;

	public bool TargetsBlock
	{
		get
		{
			if (target != null)
			{
				return !target.missing;
			}
			return false;
		}
	}

	public bool HandledBlockAttackThisFrame => blockAttackFrame == Time.frameCount;

	public float MiningProgress => progress;

	public int PlacedCount => blocks.Count;

	public IEnumerable<MinecraftPlacedBlock> PlacedBlocks => blocks.Values;

	public float EffectiveInteractionRange => Mathf.Clamp(BlockInteractionRange + ((manager != null && manager.isCreative) ? 0.5f : 0f), 0f, 64f);

	public event Action<Vector3Int> Changed;

	public void NotifyChanged(Vector3Int cell)
	{
		TrackSourceInteraction(cell);
		if (!QueueCommandChange(cell))
		{
			NotifyCommandVisualChanged(cell);
			this.Changed?.Invoke(cell);
		}
	}

	internal void NotifyCommandVisualChanged(Vector3Int cell)
	{
		QueueVisual(cell);
		Vector3Int[] array = faceDirections;
		foreach (Vector3Int vector3Int in array)
		{
			QueueVisual(cell + vector3Int);
		}
	}

	private void QueueVisual(Vector3Int cell)
	{
		if (queuedVisuals.Add(cell))
		{
			visualChanges.Enqueue(cell);
		}
	}

	private int HiddenFaces(MinecraftPlacedBlock block, Dictionary<string, string> state = null)
	{
		int num = 0;
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(block.blockId);
		bool flag = minecraftBlockDefinition != null && (minecraftBlockDefinition.blockClass == "TransparentBlock" || minecraftBlockDefinition.blockClass == "HalfTransparentBlock" || minecraftBlockDefinition.blockClass == "StainedGlassBlock" || minecraftBlockDefinition.blockClass == "TintedGlassBlock" || minecraftBlockDefinition.blockClass == "IceBlock" || minecraftBlockDefinition.blockClass == "SlimeBlock" || minecraftBlockDefinition.blockClass == "HoneyBlock" || minecraftBlockDefinition.blockClass == "IronBarsBlock" || minecraftBlockDefinition.blockClass == "StainedGlassPaneBlock");
		Vector3Int[] array = faceDirections;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3Int vector3Int = array[i];
			MinecraftPlacedBlock minecraftPlacedBlock = BlockAt(block.cell + vector3Int);
			if (minecraftPlacedBlock == null)
			{
				continue;
			}
			MinecraftBlockDefinition minecraftBlockDefinition2 = MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId);
			bool flag2 = flag && minecraftPlacedBlock.blockId == block.blockId;
			if (minecraftBlockDefinition != null && (minecraftBlockDefinition.blockClass == "IronBarsBlock" || minecraftBlockDefinition.blockClass == "StainedGlassPaneBlock"))
			{
				flag2 = minecraftPlacedBlock.blockId == block.blockId || (MinecraftBlockCatalog.HasTag(block.blockId, "bars") && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "bars"));
				if (flag2 && vector3Int.y == 0)
				{
					string key = ((vector3Int.x < 0) ? "west" : ((vector3Int.x > 0) ? "east" : ((vector3Int.z < 0) ? "north" : "south")));
					string key2 = ((vector3Int.x < 0) ? "east" : ((vector3Int.x > 0) ? "west" : ((vector3Int.z < 0) ? "south" : "north")));
					flag2 = (state ?? block.state).TryGetValue(key, out var value) && value == "true" && minecraftPlacedBlock.state.TryGetValue(key2, out var value2) && value2 == "true";
				}
			}
			if (flag2 || (minecraftBlockDefinition2 != null && !minecraftBlockDefinition2.noOcclusion && MinecraftBlockConnections.IsFaceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, -vector3Int)))
			{
				num |= MinecraftBlockModels.FaceBit(vector3Int);
			}
		}
		return num;
	}

	private void LateUpdate()
	{
		if (!active)
		{
			return;
		}
		for (int i = 0; i < 256; i++)
		{
			if (visualChanges.Count <= 0)
			{
				break;
			}
			Vector3Int vector3Int = visualChanges.Dequeue();
			queuedVisuals.Remove(vector3Int);
			MinecraftPlacedBlock minecraftPlacedBlock = BlockAt(vector3Int);
			if (minecraftPlacedBlock == null || MinecraftFluids.IsFluid(minecraftPlacedBlock.blockId) || MinecraftBanner.IsBanner(minecraftPlacedBlock.blockId) || minecraftPlacedBlock.blockId == "minecraft:bell" || MinecraftContainerModels.Supports(minecraftPlacedBlock.blockId))
			{
				continue;
			}
			if (MinecraftMobHeads.Supports(minecraftPlacedBlock.blockId))
			{
				MinecraftMobHeads.RefreshVisual(minecraftPlacedBlock);
				continue;
			}
			MeshFilter componentInChildren = minecraftPlacedBlock.GetComponentInChildren<MeshFilter>();
			if (!(componentInChildren == null))
			{
				MinecraftBlockModels.Geometry geometry = MinecraftBlockModels.BuildWorld(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, HiddenFaces(minecraftPlacedBlock));
				if (componentInChildren.sharedMesh != geometry.mesh)
				{
					componentInChildren.sharedMesh = geometry.mesh;
					componentInChildren.GetComponent<MeshRenderer>().sharedMaterials = geometry.materials;
				}
			}
		}
	}

	public MinecraftPlacedBlock BlockAt(Vector3Int cell)
	{
		if (!blocks.TryGetValue(cell, out var value))
		{
			return null;
		}
		return value;
	}

	public static Bounds SelectionBounds(MinecraftPlacedBlock block)
	{
		if (MinecraftMobHeads.Supports(block.blockId))
		{
			Bounds bounds = MinecraftMobHeads.SelectionBounds(block.blockId, block.state);
			return new Bounds(CellOrigin(block.cell) + bounds.center * 2.5f, bounds.size * 2.5f);
		}
		if (MinecraftSigns.IsWallHanging(block.blockId))
		{
			string value;
			bool flag = block.state.TryGetValue("facing", out value) && (value == "east" || value == "west");
			return new Bounds(CellOrigin(block.cell) + Vector3.one * 2.5f / 2f, new Vector3(flag ? 0.25f : 1f, 1f, flag ? 1f : 0.25f) * 2.5f);
		}
		Collider[] components = block.GetComponents<Collider>();
		bool flag2 = false;
		Bounds result = new Bounds(CellOrigin(block.cell) + Vector3.one * 2.5f / 2f, Vector3.zero);
		Collider[] array = components;
		foreach (Collider collider in array)
		{
			if (collider.enabled)
			{
				if (!flag2)
				{
					result = collider.bounds;
					flag2 = true;
				}
				else
				{
					result.Encapsulate(collider.bounds);
				}
			}
		}
		if (!flag2)
		{
			return new Bounds(CellOrigin(block.cell) + Vector3.one * 2.5f / 2f, Vector3.one * 2.5f);
		}
		return result;
	}

	public static Vector3Int PlacementCell(Target selected)
	{
		if (selected.placed == null)
		{
			return WorldCell(selected.point + selected.normal * 0.01f);
		}
		Vector3 normal = selected.normal;
		Vector3Int vector3Int = ((!(Mathf.Abs(normal.y) >= Mathf.Max(Mathf.Abs(normal.x), Mathf.Abs(normal.z)))) ? ((!(Mathf.Abs(normal.x) >= Mathf.Abs(normal.z))) ? ((normal.z >= 0f) ? Vector3Int.forward : Vector3Int.back) : ((normal.x >= 0f) ? Vector3Int.right : Vector3Int.left)) : ((normal.y >= 0f) ? Vector3Int.up : Vector3Int.down));
		return selected.placed.cell + vector3Int;
	}

	public bool MovePlacedBlock(MinecraftPlacedBlock block, Vector3Int destination)
	{
		if (block == null || BlockAt(block.cell) != block || blocks.ContainsKey(destination))
		{
			return false;
		}
		Vector3Int cell = block.cell;
		blocks.Remove(cell);
		block.cell = destination;
		block.transform.position = CellOrigin(destination);
		blocks[destination] = block;
		Physics.SyncTransforms();
		RefreshPlacedCollision(block);
		NotifyChanged(cell);
		NotifyChanged(destination);
		return true;
	}

	public bool RemoveForPriming(MinecraftPlacedBlock block, bool dropContents = true, bool notifyPiston = true)
	{
		if (block == null || !blocks.ContainsKey(block.cell))
		{
			return false;
		}
		List<MinecraftItemStack> list = new List<MinecraftItemStack>();
		GetComponent<MinecraftEntityWorld>()?.CollectHiveDrops(block, list, silkTouch: false);
		GetComponent<MinecraftContainers>()?.CollectRemovalDrops(block, list, creative: false, dropContents && MinecraftCommandRules.GetBool("block_drops"));
		foreach (MinecraftItemStack item in list)
		{
			if (!item.IsEmpty)
			{
				MinecraftDroppedItem.SpawnAt(inventory, item, block.transform.position + Vector3.one * 2.5f / 2f);
			}
		}
		blocks.Remove(block.cell);
		if (notifyPiston)
		{
			GetComponent<MinecraftPistons>()?.OnRemoved(block, creative: false);
		}
		Collider[] componentsInChildren = block.GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren)
		{
			motor.World?.RemoveCollider(collider);
		}
		block.gameObject.SetActive(value: false);
		UnityEngine.Object.Destroy(block.gameObject);
		NotifyChanged(block.cell);
		return true;
	}

	public bool TryGetBlastTarget(RaycastHit hit, out Target selected)
	{
		Resolve();
		selected = null;
		if (hit.collider == null || motor.IsSelf(hit.collider) || hit.collider.GetComponentInParent<MinecraftNpcHealth>() != null)
		{
			return false;
		}
		MinecraftPlacedBlock componentInParent = hit.collider.GetComponentInParent<MinecraftPlacedBlock>();
		if (componentInParent != null)
		{
			selected = new Target
			{
				placed = componentInParent,
				collider = hit.collider,
				point = hit.point,
				normal = hit.normal,
				bounds = new Bounds(CellOrigin(componentInParent.cell) + Vector3.one * 2.5f / 2f, Vector3.one * 2.5f),
				itemId = componentInParent.blockId
			};
			return true;
		}
		if (doors != null && doors.TryGetTarget(hit, out var doorTarget))
		{
			selected = new Target
			{
				door = doorTarget,
				collider = hit.collider,
				point = hit.point,
				normal = hit.normal,
				bounds = doorTarget.cellWorldBounds,
				itemId = doorTarget.itemId
			};
			return true;
		}
		if (furniture != null && furniture.TryGetTarget(hit.collider, out var piece))
		{
			selected = new Target
			{
				furniture = piece,
				collider = hit.collider,
				point = hit.point,
				normal = hit.normal,
				bounds = piece.bounds,
				itemId = piece.itemId
			};
			return true;
		}
		if (school.TryGetTarget(hit, out var sectionTarget))
		{
			selected = new Target
			{
				school = sectionTarget,
				collider = hit.collider,
				point = hit.point,
				normal = hit.normal,
				bounds = sectionTarget.cellWorldBounds,
				itemId = sectionTarget.itemId
			};
			return true;
		}
		return false;
	}

	public bool BreakByExplosion(Target selected, float radius)
	{
		Resolve();
		if (!active || selected == null)
		{
			return false;
		}
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(selected.itemId);
		if (minecraftBlockDefinition == null || minecraftBlockDefinition.hardness < 0f)
		{
			return false;
		}
		List<MinecraftItemStack> drops = new List<MinecraftItemStack>();
		List<MinecraftItemStack> list = new List<MinecraftItemStack>();
		if (selected.placed != null)
		{
			MinecraftPlacedBlock placed = selected.placed;
			if (!blocks.ContainsKey(placed.cell))
			{
				return false;
			}
			if (placed.blockId == "minecraft:tnt")
			{
				return MinecraftExplosives.PrimeBlock(placed, UnityEngine.Random.Range(10, 30), refresh: false) != null;
			}
			if (MinecraftPairedBlocks.IsPaired(placed.blockId))
			{
				if (!GetComponent<MinecraftPairedBlocks>().RemovePair(placed, new MinecraftItemStack("minecraft:air", 0), dropItems: true, obeyHarvest: false, out drops))
				{
					return false;
				}
			}
			else
			{
				drops.AddRange(MinecraftBlockCatalog.GetDrops(placed.blockId, new MinecraftItemStack("minecraft:air", 0), placed.state));
				GetComponent<MinecraftContainers>()?.CollectRemovalDrops(placed, (MinecraftContainers.IsShulker(placed.blockId) || placed.blockId == "minecraft:decorated_pot") ? drops : list, creative: false, MinecraftCommandRules.GetBool("block_drops"));
				RemoveForPriming(placed, dropContents: false);
			}
		}
		else if (selected.furniture != null)
		{
			if (!furniture.Break(selected.furniture, out var drop))
			{
				return false;
			}
			drops.Add(drop);
		}
		else if (selected.door != null)
		{
			if (!doors.BreakTarget(selected.door, out var drop2))
			{
				return false;
			}
			drops.Add(drop2);
		}
		else
		{
			if (selected.school == null)
			{
				return false;
			}
			if (!school.BreakTarget(selected.school, out var drop3))
			{
				return false;
			}
			drops.Add(drop3);
		}
		RestoreWaterAfterBreak(selected.placed);
		GetComponent<MinecraftEntityWorld>()?.OnSchoolWildlifeBlockBroken(selected.placed, silkTouch: false);
		if (MinecraftCommandRules.GetBool("block_drops"))
		{
			foreach (MinecraftItemStack item in drops)
			{
				int num = 0;
				for (int i = 0; i < item.count; i++)
				{
					if (UnityEngine.Random.value <= 1f / Mathf.Max(1f, radius))
					{
						num++;
					}
				}
				if (num > 0)
				{
					item.count = num;
					MinecraftDroppedItem.SpawnAt(inventory, item, selected.bounds.center);
				}
			}
		}
		if (MinecraftCommandRules.GetBool("block_drops"))
		{
			foreach (MinecraftItemStack item2 in list)
			{
				if (!item2.IsEmpty)
				{
					MinecraftDroppedItem.SpawnAt(inventory, item2, selected.bounds.center);
				}
			}
		}
		GetComponent<MinecraftTerrainParticles>()?.Emit(selected, broken: true);
		NotifyTargetChanged(selected);
		return true;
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
		if (stats == null)
		{
			stats = GetComponent<MinecraftPlayerStats>();
		}
		if (school == null)
		{
			school = GetComponent<MinecraftSchoolTiles>();
		}
		if (doors == null)
		{
			doors = GetComponent<MinecraftSchoolDoors>();
		}
		if (furniture == null)
		{
			furniture = GetComponent<MinecraftSchoolFurniture>();
		}
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		if (root == null)
		{
			root = new GameObject("Minecraft placed blocks");
		}
		root.SetActive(value: true);
		school.EnterMode();
		doors?.EnterMode();
		furniture?.Initialize();
		ResetMining();
		if (selection == null)
		{
			selection = new GameObject("Minecraft targeted block outline", typeof(LineRenderer));
		}
		if (outline == null && !selection.TryGetComponent<LineRenderer>(out outline))
		{
			outline = selection.AddComponent<LineRenderer>();
		}
		outline.useWorldSpace = true;
		outline.positionCount = 16;
		LineRenderer lineRenderer = outline;
		float startWidth = (outline.endWidth = 0.015000001f);
		lineRenderer.startWidth = startWidth;
		if (outlineMaterial == null)
		{
			Shader shader = Resources.Load<Shader>("MinecraftOutline");
			if (shader != null)
			{
				outlineMaterial = new Material(shader)
				{
					color = new Color(0f, 0f, 0f, 0.65f)
				};
			}
		}
		if (outlineMaterial != null)
		{
			outline.sharedMaterial = outlineMaterial;
		}
		outline.shadowCastingMode = ShadowCastingMode.Off;
		if (cracks == null)
		{
			cracks = new GameObject("Minecraft block breaking cracks", typeof(MeshFilter), typeof(MeshRenderer));
		}
		if (crackMaterial == null)
		{
			Shader shader2 = Resources.Load<Shader>("MinecraftBreaking");
			if (shader2 != null)
			{
				crackMaterial = new Material(shader2);
			}
		}
		if (!cracks.TryGetComponent<MeshFilter>(out var _))
		{
			cracks.AddComponent<MeshFilter>();
		}
		if (!cracks.TryGetComponent<MeshRenderer>(out var component2))
		{
			component2 = cracks.AddComponent<MeshRenderer>();
		}
		if (crackMaterial != null)
		{
			component2.sharedMaterial = crackMaterial;
		}
		component2.shadowCastingMode = ShadowCastingMode.Off;
		selection.SetActive(value: false);
		cracks.SetActive(value: false);
	}

	public void ExitMode()
	{
		active = false;
		ResetMining();
		target = null;
		if (root != null)
		{
			root.SetActive(value: false);
		}
		if (selection != null)
		{
			selection.SetActive(value: false);
		}
		if (cracks != null)
		{
			cracks.SetActive(value: false);
		}
		if (school != null)
		{
			school.ExitMode();
		}
		if (doors != null)
		{
			doors.ExitMode();
		}
	}

	private void Update()
	{
		Resolve();
		if (!MinecraftOptions.GetKey("attack"))
		{
			waitForAttackRelease = false;
		}
		if (!active || !manager.isMinecraftMode)
		{
			return;
		}
		target = ((manager.ActionInputBlocked || manager.isSpectator) ? null : FindTarget());
		if (!manager.ActionInputBlocked && !manager.isSpectator)
		{
			Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
			if (school.TryGetRemovedTarget(ray, EffectiveInteractionRange * 2.5f, out var sectionTarget) && (inventory.Held.id == sectionTarget.itemId || inventory.Offhand.id == sectionTarget.itemId))
			{
				target = new Target
				{
					school = sectionTarget,
					bounds = sectionTarget.cellWorldBounds,
					itemId = sectionTarget.itemId,
					normal = sectionTarget.normal,
					point = sectionTarget.cellWorldBounds.center,
					missing = true
				};
			}
			if (doors != null && doors.TryGetRemovedTarget(ray, EffectiveInteractionRange * 2.5f, out var doorTarget) && (inventory.Held.id == doorTarget.itemId || inventory.Offhand.id == doorTarget.itemId))
			{
				target = new Target
				{
					door = doorTarget,
					bounds = doorTarget.cellWorldBounds,
					itemId = doorTarget.itemId,
					normal = doorTarget.normal,
					point = doorTarget.cellWorldBounds.center,
					missing = true
				};
			}
		}
		UpdateOutline();
		if (TargetsBlock && MinecraftOptions.GetKeyDown("attack"))
		{
			blockAttackFrame = Time.frameCount;
		}
		if (manager.ActionInputBlocked || manager.isSpectator || target == null || !MinecraftOptions.GetKey("attack"))
		{
			ResetMining();
		}
		if (target != null && MinecraftOptions.GetKeyDown("pick"))
		{
			PickBlock();
		}
		if (target != null && MinecraftOptions.GetKeyDown("attack") && manager.isCreative && destroyDelay == 0)
		{
			MineTick();
		}
	}

	public Target FindTarget()
	{
		Resolve();
		if (manager.minecraftCamera == null)
		{
			return null;
		}
		MinecraftPaintings component = GetComponent<MinecraftPaintings>();
		if ((object)component != null && component.HasAttackTarget())
		{
			return null;
		}
		MinecraftItemFrames component2 = GetComponent<MinecraftItemFrames>();
		if ((object)component2 != null && component2.HasAttackTarget())
		{
			return null;
		}
		MinecraftCushions component3 = GetComponent<MinecraftCushions>();
		if ((object)component3 != null && component3.HasAttackTarget())
		{
			return null;
		}
		MinecraftEndCrystals component4 = GetComponent<MinecraftEndCrystals>();
		if ((object)component4 != null && component4.HasAttackTarget())
		{
			return null;
		}
		MinecraftLeads component5 = GetComponent<MinecraftLeads>();
		if ((object)component5 != null && component5.HasAttackTarget())
		{
			return null;
		}
		MinecraftRails component6 = GetComponent<MinecraftRails>();
		if ((object)component6 != null && component6.HasAttackTarget())
		{
			return null;
		}
		MinecraftBoats component7 = GetComponent<MinecraftBoats>();
		if ((object)component7 != null && component7.HasAttackTarget())
		{
			return null;
		}
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		float maxDistance = EffectiveInteractionRange * 2.5f;
		RaycastHit[] array = Physics.RaycastAll(ray, maxDistance, -1, QueryTriggerInteraction.Collide);
		Array.Sort(array, (RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance));
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit hit = array[i];
			if (motor.IsSelf(hit.collider) || hit.collider.transform.root.name == "MinecraftRig" || hit.collider.GetComponent<MinecraftFluidVolume>() != null)
			{
				continue;
			}
			MinecraftPlacedBlock componentInParent = hit.collider.GetComponentInParent<MinecraftPlacedBlock>();
			if (componentInParent != null && MinecraftFluids.IsFluid(componentInParent.blockId))
			{
				continue;
			}
			MinecraftSchoolDoors.DoorTarget doorTarget = null;
			bool flag = doors != null && doors.TryGetTarget(hit, out doorTarget);
			if (hit.collider.isTrigger && componentInParent == null && !flag)
			{
				continue;
			}
			RaycastHit wallHit;
			MinecraftSchoolTiles.SectionTarget section;
			bool flag2 = TryPrioritizeSchoolWall(array, i, out wallHit, out section);
			if (flag2)
			{
				hit = wallHit;
			}
			if (!flag2 && flag && !doorTarget.blocksPassage && GetComponent<MinecraftCombat>().HasAttackTarget())
			{
				return null;
			}
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (item != null && item.IsAvailable && item.IntersectAttackRay(ray, 0f, out var distance) && distance < hit.distance)
				{
					return null;
				}
			}
			if (flag2)
			{
				return new Target
				{
					school = section,
					collider = hit.collider,
					point = hit.point,
					normal = FacingNormal(hit.normal, ray),
					bounds = section.cellWorldBounds,
					itemId = section.itemId
				};
			}
			if (componentInParent != null)
			{
				return new Target
				{
					placed = componentInParent,
					collider = hit.collider,
					point = hit.point,
					normal = hit.normal,
					bounds = SelectionBounds(componentInParent),
					itemId = componentInParent.blockId
				};
			}
			if (flag)
			{
				return new Target
				{
					door = doorTarget,
					collider = hit.collider,
					point = hit.point,
					normal = FacingNormal(hit.normal, ray),
					bounds = doorTarget.cellWorldBounds,
					itemId = doorTarget.itemId
				};
			}
			if (furniture != null && furniture.TryGetTarget(hit.collider, out var piece))
			{
				return new Target
				{
					furniture = piece,
					collider = hit.collider,
					point = hit.point,
					normal = FacingNormal(hit.normal, ray),
					bounds = piece.bounds,
					itemId = piece.itemId
				};
			}
			if (school.TryGetTarget(hit, out var sectionTarget))
			{
				return new Target
				{
					school = sectionTarget,
					collider = hit.collider,
					point = hit.point,
					normal = FacingNormal(hit.normal, ray),
					bounds = sectionTarget.cellWorldBounds,
					itemId = sectionTarget.itemId
				};
			}
			return null;
		}
		return null;
	}

	private bool TryPrioritizeSchoolWall(RaycastHit[] hits, int firstIndex, out RaycastHit wallHit, out MinecraftSchoolTiles.SectionTarget section)
	{
		wallHit = default(RaycastHit);
		section = null;
		float num = hits[firstIndex].distance + 0.01f;
		for (int i = firstIndex; i < hits.Length && hits[i].distance <= num; i++)
		{
			RaycastHit raycastHit = hits[i];
			if (!(raycastHit.collider == null) && !raycastHit.collider.isTrigger && !motor.IsSelf(raycastHit.collider) && school.TryGetTarget(raycastHit, out var sectionTarget) && sectionTarget.sourceKind == "wall")
			{
				wallHit = raycastHit;
				section = sectionTarget;
				return true;
			}
		}
		return false;
	}

	public static Vector3 FacingNormal(Vector3 normal, Ray ray)
	{
		if (!(Vector3.Dot(normal, ray.direction) > 0f))
		{
			return normal;
		}
		return -normal;
	}

	public void Tick()
	{
		if (!active || manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		MinecraftBlockModels.UpdateAnimations(++worldTicks);
		TickSourceInteractions();
		if (destroyDelay > 0)
		{
			destroyDelay--;
		}
		if (placeDelay > 0)
		{
			placeDelay--;
		}
		if (manager.ActionInputBlocked || manager.isSpectator)
		{
			ResetMining();
			return;
		}
		if (MinecraftOptions.GetKey("attack"))
		{
			MineTick();
		}
		if (MinecraftOptions.GetKey("use") && placeDelay == 0 && !GetComponent<MinecraftCombat>().IsUsing && !GetComponent<MinecraftItemUse>().IsConsuming)
		{
			GetComponent<MinecraftItemUse>().TryUseRepeated();
		}
	}

	public float ProgressPerTick(Target selected)
	{
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(selected.itemId);
		if (minecraftBlockDefinition == null || minecraftBlockDefinition.hardness < 0f)
		{
			return 0f;
		}
		if (minecraftBlockDefinition.hardness == 0f)
		{
			return 1f;
		}
		MinecraftItemStack held = inventory.Held;
		float num = MinecraftBlockCatalog.MiningSpeed(held.id, selected.itemId);
		if (num > 1f)
		{
			int enchantment = held.GetEnchantment("efficiency");
			num += Mathf.Clamp(BaseMiningEfficiency + (float)((enchantment > 0) ? (enchantment * enchantment + 1) : 0), 0f, 1024f);
		}
		MinecraftPlayerEffects component = GetComponent<MinecraftPlayerEffects>();
		int num2 = Mathf.Max(component.Amplifier("haste"), component.Amplifier("conduit_power"));
		if (num2 >= 0)
		{
			num *= 1f + 0.2f * (float)(num2 + 1);
		}
		int num3 = component.Amplifier("mining_fatigue");
		if (num3 >= 0)
		{
			num *= (float)Math.Pow(0.3, num3 + 1);
		}
		num *= BaseBlockBreakSpeed;
		if (motor.HeadUnderwater)
		{
			num *= Mathf.Clamp(BaseSubmergedMiningSpeed * (float)((inventory.GetSlot(39).GetEnchantment("aqua_affinity") <= 0) ? 1 : 5), 0f, 20f);
		}
		if (motor.Simulation != null && !motor.Simulation.onGround)
		{
			num /= 5f;
		}
		return num / minecraftBlockDefinition.hardness / (float)(MinecraftBlockCatalog.CanHarvest(held.id, selected.itemId) ? 30 : 100);
	}

	public bool MineTick()
	{
		if (manager == null || manager.ActionInputBlocked)
		{
			ResetMining();
			return false;
		}
		if (waitForAttackRelease || target == null || target.missing || destroyDelay > 0 || manager.isAdventure || manager.isSpectator)
		{
			return false;
		}
		if (MinecraftSessionOptions.IsGameMasterBlock(target.itemId) && !MinecraftSessionOptions.CanUseGameMasterBlocks(manager))
		{
			ResetMining();
			return false;
		}
		if (inventory.Held.id == "minecraft:debug_stick")
		{
			GetComponent<MinecraftDebugStick>()?.Interact(target, inventory.Held, cycle: false, MinecraftOptions.GetKey("sneak"));
			destroyDelay = 5;
			ResetMining();
			motor.TriggerSwing();
			return false;
		}
		if (GetComponent<MinecraftItemUse>().IsConsuming || GetComponent<MinecraftCombat>().IsUsing || (!inventory.Held.IsEmpty && inventory.Held.Definition.spear))
		{
			return false;
		}
		if (manager.isCreative && !inventory.Held.IsEmpty && (inventory.Held.Definition.sword || inventory.Held.Definition.trident || inventory.Held.Definition.mace))
		{
			return false;
		}
		string text = inventory.selected + ":" + inventory.Held.id;
		if (miningKey != target.Key || miningTool != text)
		{
			miningKey = target.Key;
			miningTool = text;
			progress = 0f;
		}
		motor.TriggerSwing();
		if (manager.isCreative)
		{
			bool result = Break(target);
			destroyDelay = 5;
			return result;
		}
		progress += ProgressPerTick(target);
		if (progress >= 1f)
		{
			bool result2 = Break(target);
			destroyDelay = 5;
			return result2;
		}
		GetComponent<MinecraftTerrainParticles>()?.Emit(target, broken: false);
		if (worldTicks % 4 == 0)
		{
			MinecraftAudio.PlayBlock(target.itemId, "hit", target.point, target.placed?.state);
		}
		UpdateCracks();
		return false;
	}

	public bool Break(Target selected)
	{
		Resolve();
		if (!active || selected == null || selected.missing || manager.isAdventure || manager.isSpectator)
		{
			return false;
		}
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(selected.itemId);
		if (minecraftBlockDefinition == null || (minecraftBlockDefinition.hardness < 0f && !manager.isCreative))
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = inventory.Held.Clone();
		List<MinecraftItemStack> drops = new List<MinecraftItemStack>();
		if (selected.furniture != null)
		{
			if (!furniture.Break(selected.furniture, out var drop))
			{
				return false;
			}
			drops.Add(drop);
		}
		else if (selected.door != null)
		{
			if (doors == null || !doors.BreakTarget(selected.door, out var drop2))
			{
				return false;
			}
			drops.Add(drop2);
		}
		else if (selected.school != null)
		{
			if (!school.BreakTarget(selected.school, out var drop3))
			{
				return false;
			}
			drops.Add(drop3);
		}
		else
		{
			if (!(selected.placed != null))
			{
				return false;
			}
			MinecraftPlacedBlock placed = selected.placed;
			MinecraftContainers.PreparePotBreak(placed, minecraftItemStack);
			if (!manager.isCreative && placed.blockId == "minecraft:turtle_egg" && GetComponent<MinecraftEntityWorld>().BreakOneTurtleEgg(placed))
			{
				if (minecraftItemStack.GetEnchantment("silk_touch") > 0)
				{
					drops.Add(new MinecraftItemStack("turtle_egg"));
				}
			}
			else if (MinecraftPairedBlocks.IsPaired(placed.blockId))
			{
				if (!GetComponent<MinecraftPairedBlocks>().RemovePair(placed, minecraftItemStack, !manager.isCreative, obeyHarvest: true, out drops))
				{
					return false;
				}
			}
			else
			{
				if (!blocks.Remove(placed.cell))
				{
					return false;
				}
				GetComponent<MinecraftPistons>()?.OnRemoved(placed, manager.isCreative);
				if ((!manager.isCreative || placed.blockId.StartsWith("school:", StringComparison.Ordinal)) && MinecraftBlockCatalog.CanHarvest(minecraftItemStack.id, placed.blockId))
				{
					drops.AddRange(MinecraftBlockCatalog.GetDrops(placed.blockId, minecraftItemStack, placed.state));
				}
				if (placed.state.TryGetValue("school_uv", out var value))
				{
					foreach (MinecraftItemStack item in drops)
					{
						if (item.id.StartsWith("school:", StringComparison.Ordinal))
						{
							item.components["school:tile_uv"] = value;
						}
					}
				}
				MinecraftEntityWorld.CopperStatueDrops(placed, drops);
				GetComponent<MinecraftEntityWorld>()?.CollectHiveDrops(placed, drops, minecraftItemStack.GetEnchantment("silk_touch") > 0 && !manager.isCreative);
				GetComponent<MinecraftContainers>()?.CollectRemovalDrops(placed, drops, manager.isCreative, MinecraftCommandRules.GetBool("block_drops"));
				ForgetPlacedCollision(placed);
				placed.gameObject.SetActive(value: false);
				UnityEngine.Object.Destroy(placed.gameObject);
			}
		}
		RestoreWaterAfterBreak(selected.placed);
		if (MinecraftBlockCatalog.HasTag(selected.itemId, "minecraft:guarded_by_piglins"))
		{
			GetComponent<MinecraftEntityWorld>()?.AngerPiglinsAtPlayer(base.transform.position, requireSight: false);
		}
		if (!manager.isCreative)
		{
			GetComponent<MinecraftEntityWorld>()?.OnSchoolWildlifeBlockBroken(selected.placed, minecraftItemStack.GetEnchantment("silk_touch") > 0);
		}
		if (!manager.isCreative)
		{
			int num = MiningToolWear(minecraftItemStack, minecraftBlockDefinition);
			if (num > 0)
			{
				inventory.DamageSlot(inventory.selected, num);
			}
			stats.AddExhaustion(0.005f);
		}
		if (MinecraftCommandRules.GetBool("block_drops"))
		{
			foreach (MinecraftItemStack item2 in drops)
			{
				if (!item2.IsEmpty)
				{
					MinecraftDroppedItem.SpawnAt(inventory, item2, selected.bounds.center + selected.normal * 0.18f * 2.5f);
				}
			}
		}
		if (!manager.isCreative && MinecraftCommandRules.GetBool("block_drops"))
		{
			GetComponent<MinecraftCombat>()?.SpawnExperience(selected.bounds.center, MinecraftBlockCatalog.GetExperienceDrop(selected.itemId, minecraftItemStack));
		}
		GetComponent<MinecraftTerrainParticles>()?.Emit(selected, broken: true);
		MinecraftAudio.PlayBlock(selected.itemId, "break", selected.bounds.center, selected.placed?.state);
		if (!MinecraftBlockCatalog.HasTag(selected.itemId, "dampens_vibrations"))
		{
			MinecraftSculk.Emit(12, selected.bounds.center, player: true);
		}
		NotifyTargetChanged(selected);
		ResetMining();
		target = null;
		if (selected.placed == null)
		{
			motor.RefreshWorld();
		}
		Physics.SyncTransforms();
		return true;
	}

	public bool TryUseBlock(int requestedSlot = -1)
	{
		Resolve();
		if (!active || manager.ActionInputBlocked || manager.isSpectator || placeDelay > 0 || lastPlaceFrame == Time.frameCount)
		{
			return false;
		}
		Target target = FindTarget();
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem() && TrySourceBlockInteraction(target, requestedSlot))
		{
			placeDelay = 4;
			lastPlaceFrame = Time.frameCount;
			return true;
		}
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem())
		{
			MinecraftEntityWorld component = GetComponent<MinecraftEntityWorld>();
			if ((object)component != null && component.TryUseCopperStatue(target.placed, requestedSlot))
			{
				placeDelay = 4;
				lastPlaceFrame = Time.frameCount;
				return true;
			}
		}
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem())
		{
			MinecraftEntityWorld component2 = GetComponent<MinecraftEntityWorld>();
			if ((object)component2 != null && component2.TryUseBeeHive(target.placed, requestedSlot))
			{
				placeDelay = 4;
				lastPlaceFrame = Time.frameCount;
				return true;
			}
		}
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem() && MinecraftMobHeads.TryUseNote(target.placed, requestedSlot, target.normal))
		{
			placeDelay = 4;
			lastPlaceFrame = Time.frameCount;
			return true;
		}
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem())
		{
			MinecraftCommandBlockEntities component3 = GetComponent<MinecraftCommandBlockEntities>();
			if ((object)component3 != null && component3.TryInteract(target.placed, requestedSlot))
			{
				placeDelay = 4;
				lastPlaceFrame = Time.frameCount;
				return true;
			}
		}
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem())
		{
			MinecraftSigns component4 = GetComponent<MinecraftSigns>();
			if ((object)component4 != null && component4.TryInteract(target.placed, requestedSlot))
			{
				placeDelay = 4;
				lastPlaceFrame = Time.frameCount;
				return true;
			}
		}
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem())
		{
			MinecraftContainers component5 = GetComponent<MinecraftContainers>();
			if ((object)component5 == null || !component5.TryInteract(target.placed, requestedSlot))
			{
				MinecraftBeacons component6 = GetComponent<MinecraftBeacons>();
				if ((object)component6 == null || !component6.TryInteract(target.placed))
				{
					goto IL_0254;
				}
			}
			placeDelay = 4;
			lastPlaceFrame = Time.frameCount;
			return true;
		}
		goto IL_0254;
		IL_0254:
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem())
		{
			MinecraftWorkstations component7 = GetComponent<MinecraftWorkstations>();
			if ((object)component7 != null && component7.TryInteract(target.placed))
			{
				placeDelay = 4;
				lastPlaceFrame = Time.frameCount;
				return true;
			}
		}
		if (!MinecraftInteract.SneakHoldingItem())
		{
			MinecraftDecorations component8 = GetComponent<MinecraftDecorations>();
			if ((object)component8 != null && component8.TryUse())
			{
				motor.TriggerSwing();
				placeDelay = 4;
				lastPlaceFrame = Time.frameCount;
				return true;
			}
		}
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem())
		{
			MinecraftPairedBlocks component9 = GetComponent<MinecraftPairedBlocks>();
			if ((object)component9 != null && component9.TryInteract(target.placed))
			{
				placeDelay = 4;
				lastPlaceFrame = Time.frameCount;
				return true;
			}
		}
		if (target?.placed != null && !MinecraftInteract.SneakHoldingItem())
		{
			MinecraftRedstoneWorld component10 = GetComponent<MinecraftRedstoneWorld>();
			if ((object)component10 != null && component10.TryInteract(target.placed))
			{
				motor.TriggerSwing();
				placeDelay = 4;
				lastPlaceFrame = Time.frameCount;
				return true;
			}
		}
		MinecraftFarming component11 = GetComponent<MinecraftFarming>();
		if ((object)component11 != null && component11.TryUse((requestedSlot >= 0) ? requestedSlot : inventory.selected))
		{
			placeDelay = 4;
			lastPlaceFrame = Time.frameCount;
			return true;
		}
		int slot = ((requestedSlot >= 0) ? requestedSlot : inventory.selected);
		if (inventory.GetSlot(slot).id == "minecraft:debug_stick" && target != null)
		{
			bool num = GetComponent<MinecraftDebugStick>().Interact(target, inventory.GetSlot(slot), cycle: true, MinecraftOptions.GetKey("sneak"));
			placeDelay = 4;
			lastPlaceFrame = Time.frameCount;
			if (num)
			{
				motor.TriggerSwing();
			}
			return num;
		}
		if (manager.isAdventure)
		{
			return false;
		}
		int num2 = ((requestedSlot >= 0) ? requestedSlot : ((MinecraftBlockCatalog.ForItem(inventory.Held.id) != null) ? inventory.selected : ((MinecraftBlockCatalog.ForItem(inventory.Offhand.id) != null) ? 40 : (-1))));
		if (num2 < 0)
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(num2);
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.ForItem(slot2.id);
		if (minecraftBlockDefinition == null || slot2.IsEmpty)
		{
			return false;
		}
		if (MinecraftSessionOptions.IsGameMasterBlock(minecraftBlockDefinition.id) && !MinecraftSessionOptions.CanUseGameMasterBlocks(manager))
		{
			return false;
		}
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		if (furniture != null && furniture.IsItem(slot2.id))
		{
			Target target2 = FindTarget();
			if (target2 != null && furniture.TryPlace(slot2.id, target2.point, target2.normal, base.transform.eulerAngles.y))
			{
				FinishPlacement(num2, slot2);
				return true;
			}
			return false;
		}
		if (doors != null && doors.IsDoorItem(slot2.id))
		{
			if (doors.TryGetRemovedTarget(ray, EffectiveInteractionRange * 2.5f, out var doorTarget) && doorTarget.itemId == slot2.id && CanRestore(doorTarget.wholeBounds) && doors.RestoreTarget(doorTarget))
			{
				FinishPlacement(num2, slot2);
				Physics.SyncTransforms();
				motor.RefreshWorld();
				return true;
			}
			if (GetComponent<MinecraftItemUse>().TargetHandlesInteraction())
			{
				return false;
			}
			Target target3 = FindTarget();
			if (target3 == null || target3.normal.y < 0.5f || !doors.TryGetPlacementSize(slot2.id, out var size))
			{
				return false;
			}
			Quaternion rotation = Quaternion.Euler(0f, Mathf.Round(base.transform.eulerAngles.y / 90f) * 90f, 0f);
			Vector3 vector = new Vector3(Mathf.Round(target3.point.x / 2.5f) * 2.5f, target3.point.y, Mathf.Round(target3.point.z / 2.5f) * 2.5f);
			if (CanPlaceDoor(vector, rotation, size) && doors.TryPlace(slot2.id, vector, rotation))
			{
				FinishPlacement(num2, slot2);
				Physics.SyncTransforms();
				motor.RefreshWorld();
				return true;
			}
			return false;
		}
		if (slot2.id.StartsWith("school:", StringComparison.Ordinal) && school.TryGetRemovedTarget(ray, EffectiveInteractionRange * 2.5f, out var sectionTarget) && sectionTarget.itemId == slot2.id && CanRestore(sectionTarget.cellWorldBounds) && school.RestoreTarget(sectionTarget))
		{
			FinishPlacement(num2, slot2);
			motor.RefreshWorld();
			return true;
		}
		if (GetComponent<MinecraftItemUse>().TargetHandlesInteraction())
		{
			return false;
		}
		Target target4 = FindTarget();
		if (target4 == null)
		{
			return false;
		}
		if (!MinecraftInteract.SneakHoldingItem() && minecraftBlockDefinition.id == "minecraft:turtle_egg" && GetComponent<MinecraftEntityWorld>().StackTurtleEgg(target4.placed))
		{
			FinishPlacement(num2, slot2);
			return true;
		}
		if (TryMergeSlab(target4, minecraftBlockDefinition.id))
		{
			FinishPlacement(num2, slot2);
			return true;
		}
		Vector3Int cell = PlacementCell(target4);
		string id = MinecraftPlacementStates.ResolveBlockId(minecraftBlockDefinition.id, target4.normal);
		id = ResolveVinePlacement(cell, id);
		if (MinecraftPairedBlocks.IsPaired(id))
		{
			if (GetComponent<MinecraftPairedBlocks>().TryPlace(cell, id, base.transform.forward, target4.point))
			{
				FinishPlacement(num2, slot2);
				return true;
			}
			return false;
		}
		if (id.EndsWith("torch", StringComparison.Ordinal) && !id.EndsWith("wall_torch", StringComparison.Ordinal))
		{
			if (target4.normal.y < -0.5f)
			{
				return false;
			}
			if (Mathf.Abs(target4.normal.y) < 0.5f)
			{
				id = id.Substring(0, id.Length - 5) + "wall_torch";
			}
		}
		Dictionary<string, string> dictionary = PlacementState(id, target4);
		if (dictionary != null && IsNetherVine(id) && !id.EndsWith("_plant", StringComparison.Ordinal))
		{
			dictionary["age"] = UnityEngine.Random.Range(0, 25).ToString();
		}
		if (dictionary == null)
		{
			return false;
		}
		if (slot2.components.TryGetValue("school:tile_uv", out var value))
		{
			dictionary["school_uv"] = value;
		}
		MinecraftBanner.CopyToState(slot2, dictionary);
		if (MinecraftCopperStatueModels.Supports(slot2.id))
		{
			if (slot2.components.TryGetValue("minecraft:block_state", out var value2))
			{
				foreach (KeyValuePair<string, string> item in MinecraftCommandDispatcher.ComponentMap(value2))
				{
					if (item.Key == "copper_golem_pose")
					{
						dictionary[item.Key] = MinecraftCommandDispatcher.SnbtString(item.Value);
					}
				}
			}
			if (slot2.components.TryGetValue("minecraft:custom_name", out var value3))
			{
				dictionary["school_custom_name"] = MinecraftCommandDispatcher.SnbtString(value3);
			}
		}
		if (Place(cell, id, dictionary))
		{
			GetComponent<MinecraftContainers>()?.OnPlaced(BlockAt(cell), slot2);
			GetComponent<MinecraftEntityWorld>()?.OnBeeHivePlaced(BlockAt(cell), slot2);
			GetComponent<MinecraftSigns>()?.OnPlayerPlaced(BlockAt(cell));
			FinishPlacement(num2, slot2);
			return true;
		}
		return false;
	}

	private void RestoreWaterAfterBreak(MinecraftPlacedBlock removed)
	{
		if (removed != null && BlockAt(removed.cell) == null && removed.state.TryGetValue("waterlogged", out var value) && value == "true")
		{
			PlaceFromFalling(removed.cell, "minecraft:water", new Dictionary<string, string> { { "level", "0" } });
		}
	}

	private void FinishPlacement(int slot, MinecraftItemStack stack)
	{
		if (!MinecraftBlockCatalog.HasTag(stack.id, "dampens_vibrations"))
		{
			MinecraftSculk.Emit(13, (target != null) ? target.point : base.transform.position, player: true);
		}
		NotifyChanged(WorldCell((target != null) ? target.point : base.transform.position));
		MinecraftAudio.PlayBlock(stack.id, "place", (target != null) ? target.point : base.transform.position);
		if (!manager.isCreative)
		{
			string id = stack.id;
			inventory.Remove(slot, 1);
			if (id == "minecraft:powder_snow_bucket")
			{
				MinecraftItemStack stack2 = new MinecraftItemStack("minecraft:bucket");
				if (inventory.GetSlot(slot).IsEmpty)
				{
					inventory.SetSlotFromCommand(slot, stack2);
				}
				else if (inventory.Add(stack2) > 0)
				{
					inventory.Drop(stack2);
				}
			}
		}
		motor.TriggerSwing();
		placeDelay = 4;
		lastPlaceFrame = Time.frameCount;
	}

	private bool CanPlaceDoor(Vector3 ground, Quaternion rotation, Vector3 size)
	{
		Vector3 center = ground + Vector3.up * size.y / 2f;
		Vector3 vector = Vector3.Max(size / 2f - Vector3.one * 0.005f, Vector3.one * 0.001f);
		Vector3 vector2 = rotation * vector;
		Bounds bounds = new Bounds(center, new Vector3(Mathf.Abs(vector2.x), Mathf.Abs(vector2.y), Mathf.Abs(vector2.z)) * 2f);
		if (motor.Simulation != null && new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max)).Intersects(motor.Simulation.Bounds))
		{
			return false;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && bounds.Intersects(item.HitBounds))
			{
				return false;
			}
		}
		Collider[] array = Physics.OverlapBox(center, vector, rotation, -1, QueryTriggerInteraction.Collide);
		foreach (Collider collider in array)
		{
			if (!motor.IsSelf(collider) && (!collider.isTrigger || doors.OwnsCollider(collider)))
			{
				return false;
			}
		}
		float[] array2 = new float[2] { -0.5f, 0.5f };
		foreach (float num in array2)
		{
			if (!Physics.Raycast(ground + rotation * Vector3.right * (size.x - 0.02f) * num + Vector3.up * 0.05f, Vector3.down, 0.1f, -1, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
		}
		return true;
	}

	public bool CanRestore(Bounds bounds)
	{
		if (motor.Simulation != null && new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max)).Intersects(motor.Simulation.Bounds))
		{
			return false;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && StrictOverlap(bounds, item.HitBounds))
			{
				return false;
			}
		}
		Collider[] array = Physics.OverlapBox(bounds.center, Vector3.Max(bounds.extents - Vector3.one * 0.002f, Vector3.one * 0.002f), Quaternion.identity, -1, QueryTriggerInteraction.Collide);
		foreach (Collider collider in array)
		{
			if (!motor.IsSelf(collider) && (!collider.isTrigger || (doors != null && doors.OwnsCollider(collider))) && StrictOverlap(bounds, collider.bounds))
			{
				return false;
			}
		}
		return true;
	}

	private static bool StrictOverlap(Bounds surface, Bounds body)
	{
		int num = 0;
		while (num < 3)
		{
			bool num2;
			if (!(surface.size[num] < 0.01f))
			{
				if (!(body.max[num] <= surface.min[num] + 0.001f))
				{
					num2 = body.min[num] >= surface.max[num] - 0.001f;
					goto IL_00cc;
				}
			}
			else if (!(body.min[num] >= surface.center[num] - 0.001f))
			{
				num2 = body.max[num] <= surface.center[num] + 0.001f;
				goto IL_00cc;
			}
			goto IL_00ce;
			IL_00cc:
			if (!num2)
			{
				num++;
				continue;
			}
			goto IL_00ce;
			IL_00ce:
			return false;
		}
		return true;
	}

	public static int MiningToolWear(MinecraftItemStack tool, MinecraftBlockDefinition block)
	{
		if (tool == null || tool.IsEmpty || tool.MaxDamage <= 0 || block == null)
		{
			return 0;
		}
		if (tool.id == "minecraft:shears")
		{
			if (!(block.id == "minecraft:fire") && !(block.id == "minecraft:soul_fire"))
			{
				return 1;
			}
			return 0;
		}
		if (block.hardness == 0f)
		{
			return 0;
		}
		if (tool.Definition.sword || tool.Definition.trident || tool.Definition.mace)
		{
			return 2;
		}
		if (!tool.Definition.axe && !tool.id.EndsWith("_pickaxe", StringComparison.Ordinal) && !tool.id.EndsWith("_shovel", StringComparison.Ordinal) && !tool.id.EndsWith("_hoe", StringComparison.Ordinal))
		{
			return 0;
		}
		return 1;
	}

	public bool TryMergeSlab(Target selected, string blockId)
	{
		if (selected == null || selected.placed == null || selected.placed.blockId != blockId || !blockId.EndsWith("_slab", StringComparison.Ordinal))
		{
			return false;
		}
		MinecraftPlacedBlock placed = selected.placed;
		Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(blockId, placed.state);
		if (!dictionary.TryGetValue("type", out var value) || value == "double")
		{
			return false;
		}
		bool flag = selected.point.y / 2.5f - (float)placed.cell.y > 0.5f;
		bool flag2 = Mathf.Abs(selected.normal.y) < 0.5f;
		bool num;
		if (!(value == "bottom"))
		{
			if (!(selected.normal.y < -0.5f))
			{
				num = !(!flag && flag2);
				goto IL_00ef;
			}
		}
		else if (!(selected.normal.y > 0.5f))
		{
			num = !(flag && flag2);
			goto IL_00ef;
		}
		goto IL_00f3;
		IL_00f3:
		dictionary["type"] = "double";
		dictionary["waterlogged"] = "false";
		blocks.Remove(placed.cell);
		placed.gameObject.SetActive(value: false);
		Physics.SyncTransforms();
		if (Place(placed.cell, blockId, dictionary))
		{
			ForgetPlacedCollision(placed);
			UnityEngine.Object.Destroy(placed.gameObject);
			return true;
		}
		blocks[placed.cell] = placed;
		placed.gameObject.SetActive(value: true);
		Physics.SyncTransforms();
		RefreshPlacedCollision(placed);
		return false;
		IL_00ef:
		if (num)
		{
			return false;
		}
		goto IL_00f3;
	}

	public bool Place(Vector3Int cell, string blockId, Dictionary<string, string> state = null)
	{
		Resolve();
		if (!active || manager.isSpectator || manager.isAdventure)
		{
			return false;
		}
		return PlaceInternal(cell, blockId, state, ignoreEntities: false);
	}

	public bool PlaceFromFalling(Vector3Int cell, string blockId, Dictionary<string, string> state = null)
	{
		Resolve();
		if (!active)
		{
			return false;
		}
		return PlaceInternal(cell, blockId, state, ignoreEntities: true);
	}

	private bool PlaceInternal(Vector3Int cell, string blockId, Dictionary<string, string> state, bool ignoreEntities)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = BlockAt(cell);
		if (minecraftPlacedBlock != null && !MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId).replaceable)
		{
			return false;
		}
		if (MinecraftBlockCatalog.Get(blockId) == null)
		{
			return false;
		}
		state = MinecraftBlockCatalog.State(blockId, state);
		if (!MinecraftDecorations.CanSurvive(this, cell, blockId, state) || !MinecraftSigns.CanSurvive(this, cell, blockId, state) || !MinecraftFarming.CanSurvive(this, cell, blockId, state))
		{
			return false;
		}
		if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:water" && state.ContainsKey("waterlogged") && (!state.TryGetValue("type", out var value) || value != "double") && minecraftPlacedBlock.state.TryGetValue("level", out var value2) && value2 == "0")
		{
			state["waterlogged"] = "true";
		}
		if (!MinecraftFluids.IsFluid(blockId) && !MinecraftBlockModels.HasGeometry(blockId, state))
		{
			return false;
		}
		List<Bounds> collisionBoxes = MinecraftBlockCatalog.GetCollisionBoxes(blockId, state);
		if (!ignoreEntities)
		{
			MinecraftEndCrystals component = GetComponent<MinecraftEndCrystals>();
			if ((object)component != null && component.IntersectsPlacement(new Bounds((cell + Vector3.one * 0.5f) * 2.5f, Vector3.one * 2.5f)))
			{
				return false;
			}
		}
		if (!CanPlace(cell, collisionBoxes, ignoreEntities, minecraftPlacedBlock))
		{
			return false;
		}
		if (minecraftPlacedBlock != null)
		{
			RemoveForPriming(minecraftPlacedBlock);
		}
		Vector3Int vector3Int = cell;
		GameObject obj = new GameObject("Block " + blockId + " " + vector3Int.ToString());
		obj.transform.SetParent(root.transform, worldPositionStays: false);
		obj.transform.position = CellOrigin(cell);
		MinecraftPlacedBlock minecraftPlacedBlock2 = obj.AddComponent<MinecraftPlacedBlock>();
		minecraftPlacedBlock2.cell = cell;
		minecraftPlacedBlock2.blockId = blockId;
		minecraftPlacedBlock2.state = MinecraftBlockCatalog.State(blockId, state);
		blocks[cell] = minecraftPlacedBlock2;
		RebuildPlacedBlock(minecraftPlacedBlock2);
		GetComponent<MinecraftContainers>()?.OnPlaced(minecraftPlacedBlock2);
		GetComponent<MinecraftBeacons>()?.OnPlaced(minecraftPlacedBlock2);
		GetComponent<MinecraftEntityWorld>()?.RegisterCreakingHeart(minecraftPlacedBlock2);
		Physics.SyncTransforms();
		RefreshPlacedCollision(minecraftPlacedBlock2);
		NotifyChanged(cell);
		MinecraftEntityWorld component2 = GetComponent<MinecraftEntityWorld>();
		if ((object)component2 == null || !component2.OnSnowGolemHeadPlaced(minecraftPlacedBlock2))
		{
			component2?.OnGolemHeadPlaced(minecraftPlacedBlock2);
			component2?.OnCopperGolemHeadPlaced(minecraftPlacedBlock2);
			component2?.OnWitherHeadPlaced(minecraftPlacedBlock2);
		}
		return true;
	}

	public bool UpdateBlockState(Vector3Int cell, Dictionary<string, string> state, bool notifyNeighbors = true)
	{
		return UpdatePlacedState(BlockAt(cell), state, notifyNeighbors);
	}

	public bool UpdatePlacedState(MinecraftPlacedBlock placed, Dictionary<string, string> state, bool notifyNeighbors = true)
	{
		if (placed == null || BlockAt(placed.cell) != placed)
		{
			return false;
		}
		Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(placed.blockId, state);
		bool flag = dictionary.Count != placed.state.Count;
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			if (!placed.state.TryGetValue(item.Key, out var value) || item.Value != value)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return true;
		}
		if (MinecraftFluids.IsFluid(placed.blockId))
		{
			placed.state = dictionary;
			MinecraftFluids.RefreshVisual(placed);
			if (notifyNeighbors)
			{
				NotifyChanged(placed.cell);
			}
			return true;
		}
		List<Bounds> collisionBoxes = MinecraftBlockCatalog.GetCollisionBoxes(placed.blockId, placed.state);
		List<Bounds> collisionBoxes2 = MinecraftBlockCatalog.GetCollisionBoxes(placed.blockId, dictionary);
		bool flag2 = collisionBoxes.Count == collisionBoxes2.Count;
		int num = 0;
		while (flag2 && num < collisionBoxes.Count)
		{
			flag2 = collisionBoxes[num].center == collisionBoxes2[num].center && collisionBoxes[num].size == collisionBoxes2[num].size;
			num++;
		}
		MeshFilter componentInChildren = placed.GetComponentInChildren<MeshFilter>();
		string value2;
		string value3;
		bool flag3 = placed.state.TryGetValue("waterlogged", out value2) != dictionary.TryGetValue("waterlogged", out value3) || value2 != value3;
		if (MinecraftMobHeads.Supports(placed.blockId) && flag2 && placed.state.TryGetValue("rotation", out var value4) == dictionary.TryGetValue("rotation", out var value5) && value4 == value5 && placed.state.TryGetValue("facing", out var value6) == dictionary.TryGetValue("facing", out var value7) && value6 == value7)
		{
			placed.state = dictionary;
			if (notifyNeighbors)
			{
				NotifyChanged(placed.cell);
			}
			return true;
		}
		if (componentInChildren != null && !MinecraftMobHeads.Supports(placed.blockId) && !MinecraftBanner.IsBanner(placed.blockId) && placed.blockId != "minecraft:bell" && !MinecraftContainerModels.Supports(placed.blockId) && !MinecraftDecoratedPotModels.Supports(placed.blockId))
		{
			MinecraftBlockModels.Geometry geometry = MinecraftBlockModels.BuildWorld(placed.blockId, dictionary, HiddenFaces(placed, dictionary));
			if (geometry.mesh != null)
			{
				placed.state = dictionary;
				if (componentInChildren.sharedMesh != geometry.mesh)
				{
					componentInChildren.sharedMesh = geometry.mesh;
					componentInChildren.GetComponent<MeshRenderer>().sharedMaterials = geometry.materials;
				}
				if (!flag2 || collisionBoxes2.Count == 0)
				{
					UpdatePlacedColliders(placed, collisionBoxes2, geometry.mesh.bounds);
				}
				if (flag3)
				{
					MinecraftFluids.RefreshWaterloggedVolume(placed);
				}
				if (notifyNeighbors)
				{
					NotifyChanged(placed.cell);
				}
				return true;
			}
		}
		placed.state = dictionary;
		RebuildPlacedBlock(placed);
		Physics.SyncTransforms();
		RefreshPlacedCollision(placed);
		if (notifyNeighbors)
		{
			NotifyChanged(placed.cell);
		}
		return true;
	}

	public void RefreshPlacedCollision(MinecraftPlacedBlock block)
	{
		if (!(block == null) && motor.World != null)
		{
			Collider[] componentsInChildren = block.GetComponentsInChildren<Collider>(includeInactive: true);
			foreach (Collider collider in componentsInChildren)
			{
				motor.World.UpdateCollider(collider);
			}
		}
	}

	private void ForgetPlacedCollision(MinecraftPlacedBlock block)
	{
		if (motor.World != null)
		{
			Collider[] componentsInChildren = block.GetComponentsInChildren<Collider>(includeInactive: true);
			foreach (Collider collider in componentsInChildren)
			{
				motor.World.RemoveCollider(collider);
			}
		}
	}

	private void UpdatePlacedColliders(MinecraftPlacedBlock placed, List<Bounds> shapes, Bounds visualBounds)
	{
		BoxCollider[] components = placed.GetComponents<BoxCollider>();
		int num = Mathf.Max(1, shapes.Count);
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			bool num2 = i >= components.Length;
			BoxCollider boxCollider = (num2 ? placed.gameObject.AddComponent<BoxCollider>() : components[i]);
			Bounds bounds = ((shapes.Count > 0) ? shapes[i] : visualBounds);
			if (shapes.Count == 0 && MinecraftPairedBlocks.IsGate(placed.blockId))
			{
				string value;
				float num3 = ((placed.state.TryGetValue("in_wall", out value) && value == "true") ? 0.8125f : 1f);
				string value2;
				string text = (placed.state.TryGetValue("facing", out value2) ? value2 : "north");
				bool flag2 = text == "east" || text == "west";
				bounds = new Bounds(new Vector3(0.5f, num3 / 2f, 0.5f), new Vector3(flag2 ? 0.25f : 1f, num3, flag2 ? 1f : 0.25f));
			}
			Vector3 vector = bounds.center * 2.5f;
			Vector3 vector2 = ((shapes.Count > 0) ? bounds.size : Vector3.Max(bounds.size, Vector3.one * (1f / 64f))) * 2.5f;
			bool flag3 = shapes.Count == 0;
			if (num2 || !boxCollider.enabled || boxCollider.center != vector || boxCollider.size != vector2 || boxCollider.isTrigger != flag3)
			{
				boxCollider.center = vector;
				boxCollider.size = vector2;
				boxCollider.isTrigger = flag3;
				boxCollider.enabled = true;
				flag = true;
				motor.World?.UpdateCollider(boxCollider);
			}
		}
		for (int j = num; j < components.Length; j++)
		{
			if (components[j].enabled)
			{
				components[j].enabled = false;
				motor.World?.RemoveCollider(components[j]);
				flag = true;
			}
		}
		NavMeshObstacle navMeshObstacle = placed.GetComponent<NavMeshObstacle>();
		if (shapes.Count == 0)
		{
			if (navMeshObstacle != null && navMeshObstacle.enabled)
			{
				navMeshObstacle.enabled = false;
			}
		}
		else
		{
			Bounds bounds2 = shapes[0];
			for (int k = 1; k < shapes.Count; k++)
			{
				bounds2.Encapsulate(shapes[k]);
			}
			if (navMeshObstacle == null)
			{
				navMeshObstacle = placed.gameObject.AddComponent<NavMeshObstacle>();
				navMeshObstacle.shape = NavMeshObstacleShape.Box;
				navMeshObstacle.carving = true;
			}
			Vector3 vector3 = bounds2.center * 2.5f;
			Vector3 vector4 = bounds2.size * 2.5f;
			if (navMeshObstacle.center != vector3)
			{
				navMeshObstacle.center = vector3;
			}
			if (navMeshObstacle.size != vector4)
			{
				navMeshObstacle.size = vector4;
			}
			if (!navMeshObstacle.enabled)
			{
				navMeshObstacle.enabled = true;
			}
		}
		if (flag)
		{
			Physics.SyncTransforms();
		}
	}

	private void RebuildPlacedBlock(MinecraftPlacedBlock placed)
	{
		GameObject gameObject = placed.gameObject;
		string blockId = placed.blockId;
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(blockId);
		List<Bounds> collisionBoxes = MinecraftBlockCatalog.GetCollisionBoxes(blockId, placed.state);
		ForgetPlacedCollision(placed);
		Collider[] components = gameObject.GetComponents<Collider>();
		foreach (Collider obj in components)
		{
			obj.enabled = false;
			UnityEngine.Object.Destroy(obj);
		}
		NavMeshObstacle navMeshObstacle = gameObject.GetComponent<NavMeshObstacle>();
		if (navMeshObstacle != null)
		{
			navMeshObstacle.enabled = false;
		}
		for (int num = gameObject.transform.childCount - 1; num >= 0; num--)
		{
			GameObject obj2 = gameObject.transform.GetChild(num).gameObject;
			obj2.SetActive(value: false);
			UnityEngine.Object.Destroy(obj2);
		}
		if (MinecraftFluids.IsFluid(blockId))
		{
			MinecraftFluids.BuildVisual(placed);
			return;
		}
		MinecraftBlockModels.Create(gameObject.transform, blockId, placed.state, 2.5f, HiddenFaces(placed));
		MinecraftDecorations.BuildVisual(placed);
		MinecraftSigns.BuildVisual(placed);
		if (blockId == "minecraft:enchanting_table")
		{
			MinecraftEnchantingBook.Attach(placed);
		}
		MinecraftSurface minecraftSurface = gameObject.GetComponent<MinecraftSurface>();
		if (minecraftSurface == null)
		{
			minecraftSurface = gameObject.AddComponent<MinecraftSurface>();
		}
		minecraftSurface.friction = minecraftBlockDefinition.friction;
		minecraftSurface.speedFactor = minecraftBlockDefinition.speedFactor;
		minecraftSurface.jumpFactor = minecraftBlockDefinition.jumpFactor;
		if (blockId == "minecraft:slime_block")
		{
			minecraftSurface.bounce = 1f;
		}
		if (blockId == "minecraft:hay_block" || blockId == "minecraft:honey_block")
		{
			minecraftSurface.landingDamageMultiplier = 0.2f;
		}
		foreach (Bounds item in collisionBoxes)
		{
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.center = item.center * 2.5f;
			boxCollider.size = item.size * 2.5f;
		}
		if (blockId == "minecraft:dragon_head")
		{
			Bounds bounds = MinecraftMobHeads.SelectionBounds(blockId, placed.state);
			BoxCollider boxCollider2 = gameObject.AddComponent<BoxCollider>();
			boxCollider2.center = bounds.center * 2.5f;
			boxCollider2.size = bounds.size * 2.5f;
			boxCollider2.isTrigger = true;
		}
		if (collisionBoxes.Count > 0)
		{
			Bounds bounds2 = collisionBoxes[0];
			for (int j = 1; j < collisionBoxes.Count; j++)
			{
				bounds2.Encapsulate(collisionBoxes[j]);
			}
			if (navMeshObstacle == null)
			{
				navMeshObstacle = gameObject.AddComponent<NavMeshObstacle>();
			}
			navMeshObstacle.shape = NavMeshObstacleShape.Box;
			navMeshObstacle.center = bounds2.center * 2.5f;
			navMeshObstacle.size = bounds2.size * 2.5f;
			navMeshObstacle.carving = true;
			navMeshObstacle.enabled = true;
		}
		if (collisionBoxes.Count == 0)
		{
			BoxCollider boxCollider3 = gameObject.AddComponent<BoxCollider>();
			boxCollider3.center = Vector3.one * 2.5f / 2f;
			boxCollider3.size = Vector3.one * 2.5f;
			boxCollider3.isTrigger = true;
			MinecraftBlockModels.Geometry geometry = MinecraftBlockModels.BuildWorld(blockId, placed.state);
			if (geometry.mesh != null)
			{
				Bounds bounds3 = geometry.mesh.bounds;
				boxCollider3.center = bounds3.center * 2.5f;
				boxCollider3.size = Vector3.Max(bounds3.size, Vector3.one * (1f / 64f)) * 2.5f;
			}
			if (MinecraftBanner.IsBanner(blockId))
			{
				Bounds bounds4 = MinecraftBanner.SelectionBounds(blockId, placed.state);
				boxCollider3.center = bounds4.center * 2.5f;
				boxCollider3.size = bounds4.size * 2.5f;
			}
			if (MinecraftPairedBlocks.IsGate(blockId))
			{
				string value;
				float num2 = ((placed.state.TryGetValue("in_wall", out value) && value == "true") ? 0.8125f : 1f);
				string value2;
				string text = (placed.state.TryGetValue("facing", out value2) ? value2 : "north");
				bool flag = text == "east" || text == "west";
				boxCollider3.center = new Vector3(0.5f, num2 / 2f, 0.5f) * 2.5f;
				boxCollider3.size = new Vector3(flag ? 0.25f : 1f, num2, flag ? 1f : 0.25f) * 2.5f;
			}
		}
		switch (blockId)
		{
		default:
			if (!IsNetherVine(blockId))
			{
				switch (blockId)
				{
				case "minecraft:powder_snow":
				case "minecraft:fire":
				case "minecraft:soul_fire":
					break;
				default:
					goto end_IL_04ad;
				}
			}
			goto case "minecraft:cobweb";
		case "minecraft:cobweb":
		case "minecraft:ladder":
		case "minecraft:scaffolding":
			{
				GameObject obj3 = new GameObject("Block environment");
				obj3.transform.SetParent(gameObject.transform, worldPositionStays: false);
				BoxCollider boxCollider4 = obj3.AddComponent<BoxCollider>();
				boxCollider4.center = Vector3.one * 2.5f / 2f;
				boxCollider4.size = Vector3.one * 2.5f;
				boxCollider4.isTrigger = true;
				obj3.AddComponent<MinecraftEnvironmentVolume>().kind = ((blockId == "minecraft:cobweb") ? MinecraftEnvironmentVolume.Kind.Cobweb : ((blockId == "minecraft:ladder" || IsNetherVine(blockId)) ? MinecraftEnvironmentVolume.Kind.Ladder : ((blockId == "minecraft:scaffolding") ? MinecraftEnvironmentVolume.Kind.Scaffolding : (blockId.EndsWith("fire", StringComparison.Ordinal) ? MinecraftEnvironmentVolume.Kind.Fire : MinecraftEnvironmentVolume.Kind.PowderSnow))));
				break;
			}
			end_IL_04ad:
			break;
		}
		MinecraftFluids.AttachWaterloggedVolume(placed);
	}

	public bool CanPlace(Vector3Int cell, List<Bounds> shapes, bool ignoreEntities = false, MinecraftPlacedBlock replaced = null)
	{
		Resolve();
		Vector3 vector = CellOrigin(cell);
		foreach (Bounds shape in shapes)
		{
			Bounds bounds = new Bounds(vector + shape.center * 2.5f, shape.size * 2.5f);
			DBox region = new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max));
			if (!ignoreEntities && motor.Simulation != null && region.Intersects(motor.Simulation.Bounds))
			{
				return false;
			}
			if (!ignoreEntities)
			{
				MinecraftBoats component = GetComponent<MinecraftBoats>();
				if ((object)component != null && component.Intersects(region))
				{
					return false;
				}
			}
			if (!ignoreEntities)
			{
				foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
				{
					if (item != null && item.IsAvailable && bounds.Intersects(item.HitBounds))
					{
						return false;
					}
				}
			}
			Vector3 halfExtents = Vector3.Max(bounds.extents - Vector3.one * 0.005f, Vector3.one * 0.001f);
			Collider[] array = Physics.OverlapBox(bounds.center, halfExtents, Quaternion.identity, -1, QueryTriggerInteraction.Ignore);
			foreach (Collider collider in array)
			{
				MinecraftPlacedBlock componentInParent = collider.GetComponentInParent<MinecraftPlacedBlock>();
				if ((!(componentInParent != null) || !(componentInParent == replaced)) && (!(componentInParent != null) || !(componentInParent.cell != cell)) && !motor.IsSelf(collider) && !collider.transform.IsChildOf(base.transform) && (!ignoreEntities || !(collider.GetComponentInParent<MinecraftNpcHealth>() != null)))
				{
					return false;
				}
			}
		}
		return true;
	}

	private Dictionary<string, string> PlacementState(string id, Target selected)
	{
		Vector3 vector = ((manager.minecraftCamera != null) ? manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay().direction : base.transform.forward);
		Vector3Int vector3Int = PlacementCell(selected);
		Dictionary<string, string> state = MinecraftPlacementStates.Resolve(id, base.transform.forward, vector, selected.point, selected.normal, vector3Int, this);
		state = MinecraftSigns.ResolvePlacement(id, state, base.transform.forward, vector, selected.normal, vector3Int, this);
		if (state != null && id == "minecraft:scaffolding")
		{
			int num = GetComponent<MinecraftFallingBlocks>().ScaffoldDistance(vector3Int);
			state["distance"] = num.ToString();
			state["bottom"] = ((num > 0 && BlockAt(vector3Int + Vector3Int.down)?.blockId != "minecraft:scaffolding") ? "true" : "false");
		}
		return state;
	}

	public bool PickBlock()
	{
		if (target == null || target.missing || manager.isSpectator)
		{
			return false;
		}
		if (GetComponent<MinecraftItemUse>().IsConsuming || GetComponent<MinecraftCombat>().IsUsing)
		{
			return false;
		}
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(target.itemId);
		string text = ((minecraftBlockDefinition != null) ? minecraftBlockDefinition.itemId : target.itemId);
		if (string.IsNullOrEmpty(text) && MinecraftBanner.IsBanner(target.itemId))
		{
			text = target.itemId.Replace("_wall_banner", "_banner");
		}
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = new MinecraftItemStack(text);
		if (target.placed != null)
		{
			MinecraftBanner.CopyToItem(target.placed.state, minecraftItemStack);
			GetComponent<MinecraftContainers>()?.CopyPick(target.placed, minecraftItemStack, manager.isCreative && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)));
		}
		for (int i = 0; i < 9; i++)
		{
			if ((MinecraftBanner.IsBanner(text) || text == "minecraft:decorated_pot") ? inventory.GetSlot(i).CanStackWith(minecraftItemStack) : (inventory.GetSlot(i).id == text))
			{
				inventory.selected = i;
				return true;
			}
		}
		if (!manager.isCreative)
		{
			return false;
		}
		inventory.SetSlotFromCommand(inventory.selected, minecraftItemStack);
		return true;
	}

	public static Vector3Int WorldCell(Vector3 point)
	{
		return new Vector3Int(Mathf.FloorToInt(point.x / 2.5f), Mathf.FloorToInt(point.y / 2.5f), Mathf.FloorToInt(point.z / 2.5f));
	}

	public static Vector3 CellOrigin(Vector3Int cell)
	{
		return new Vector3((float)cell.x * 2.5f, (float)cell.y * 2.5f, (float)cell.z * 2.5f);
	}

	public void SuppressMiningUntilAttackReleased()
	{
		waitForAttackRelease = true;
		ResetMining();
	}

	private void ResetMining()
	{
		miningKey = (miningTool = null);
		progress = 0f;
		if (cracks != null)
		{
			cracks.SetActive(value: false);
		}
	}

	private void UpdateOutline()
	{
		if (selection == null)
		{
			return;
		}
		selection.SetActive(target != null);
		if (target == null)
		{
			if (cracks != null)
			{
				cracks.SetActive(value: false);
			}
			return;
		}
		Bounds bounds = target.bounds;
		bounds.Expand(0.010000001f);
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		Vector3[] array = new Vector3[8]
		{
			new Vector3(min.x, min.y, min.z),
			new Vector3(max.x, min.y, min.z),
			new Vector3(max.x, min.y, max.z),
			new Vector3(min.x, min.y, max.z),
			new Vector3(min.x, max.y, min.z),
			new Vector3(max.x, max.y, min.z),
			new Vector3(max.x, max.y, max.z),
			new Vector3(min.x, max.y, max.z)
		};
		int[] array2 = new int[16]
		{
			0, 1, 2, 3, 0, 4, 5, 1, 5, 6,
			2, 6, 7, 3, 7, 4
		};
		for (int i = 0; i < array2.Length; i++)
		{
			outline.SetPosition(i, array[array2[i]]);
		}
		if (miningKey != target.Key && cracks != null)
		{
			cracks.SetActive(value: false);
		}
	}

	private void UpdateCracks()
	{
		if (target != null && !(progress <= 0f) && !(cracks == null) && !(crackMaterial == null))
		{
			List<Vector3> vertices = new List<Vector3>();
			List<Vector2> uvs = new List<Vector2>();
			List<int> triangles = new List<int>();
			Bounds bounds = target.bounds;
			bounds.Expand(0.0075000003f);
			Vector3 min = bounds.min;
			Vector3 max = bounds.max;
			Action<Vector3, Vector3, Vector3, Vector3> obj = delegate(Vector3 p, Vector3 q, Vector3 r, Vector3 s)
			{
				int count = vertices.Count;
				vertices.AddRange(new Vector3[4] { p, q, r, s });
				uvs.AddRange(new Vector2[4]
				{
					Vector2.zero,
					Vector2.right,
					Vector2.one,
					Vector2.up
				});
				triangles.AddRange(new int[6]
				{
					count,
					count + 1,
					count + 2,
					count,
					count + 2,
					count + 3
				});
			};
			obj(new Vector3(min.x, min.y, min.z), new Vector3(max.x, min.y, min.z), new Vector3(max.x, max.y, min.z), new Vector3(min.x, max.y, min.z));
			obj(new Vector3(max.x, min.y, max.z), new Vector3(min.x, min.y, max.z), new Vector3(min.x, max.y, max.z), new Vector3(max.x, max.y, max.z));
			obj(new Vector3(min.x, min.y, max.z), new Vector3(min.x, min.y, min.z), new Vector3(min.x, max.y, min.z), new Vector3(min.x, max.y, max.z));
			obj(new Vector3(max.x, min.y, min.z), new Vector3(max.x, min.y, max.z), new Vector3(max.x, max.y, max.z), new Vector3(max.x, max.y, min.z));
			obj(new Vector3(min.x, max.y, min.z), new Vector3(max.x, max.y, min.z), new Vector3(max.x, max.y, max.z), new Vector3(min.x, max.y, max.z));
			obj(new Vector3(min.x, min.y, max.z), new Vector3(max.x, min.y, max.z), new Vector3(max.x, min.y, min.z), new Vector3(min.x, min.y, min.z));
			if (crackMesh == null)
			{
				crackMesh = new Mesh
				{
					name = "Block damage overlay"
				};
				crackMesh.MarkDynamic();
			}
			else
			{
				crackMesh.Clear();
			}
			crackMesh.SetVertices(vertices);
			crackMesh.SetUVs(0, uvs);
			crackMesh.SetTriangles(triangles, 0);
			crackMesh.RecalculateBounds();
			cracks.GetComponent<MeshFilter>().sharedMesh = crackMesh;
			crackMaterial.mainTexture = Resources.Load<Texture2D>("MinecraftHUD/destroy_stage_" + Mathf.Clamp(Mathf.FloorToInt(progress * 10f), 0, 9));
			cracks.SetActive(value: true);
		}
	}

	private void OnDestroy()
	{
		ExitMode();
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
		if (selection != null)
		{
			UnityEngine.Object.Destroy(selection);
		}
		if (cracks != null)
		{
			UnityEngine.Object.Destroy(cracks);
		}
		if (outlineMaterial != null)
		{
			UnityEngine.Object.Destroy(outlineMaterial);
		}
		if (crackMaterial != null)
		{
			UnityEngine.Object.Destroy(crackMaterial);
		}
		if (crackMesh != null)
		{
			UnityEngine.Object.Destroy(crackMesh);
		}
	}

	private void OnGUI()
	{
		if (!active || manager == null || !manager.isMinecraftMode || stats == null || stats.frozenTicks <= 0 || stats.IsDead || manager.minecraftCamera == null || (manager.GameController != null && manager.GameController.IsLearningActive))
		{
			return;
		}
		MinecraftCamera component = manager.minecraftCamera.GetComponent<MinecraftCamera>();
		if (!(component == null) && component.currentPerspective == MinecraftCamera.CameraPerspective.FirstPerson)
		{
			if (frostOverlay == null)
			{
				frostOverlay = Resources.Load<Texture2D>("MinecraftUI/powder_snow_outline");
			}
			if (!(frostOverlay == null))
			{
				Color color = GUI.color;
				int depth = GUI.depth;
				GUI.depth = 100;
				GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01((float)stats.frozenTicks / 140f));
				GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), frostOverlay);
				GUI.color = color;
				GUI.depth = depth;
			}
		}
	}

	public static bool IsNetherVine(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:weeping_vines_plant";
		case "minecraft:twisting_vines":
		case "minecraft:twisting_vines_plant":
		case "minecraft:weeping_vines":
			return true;
		}
	}

	private static string VineHead(string id)
	{
		return id.Replace("_plant", "");
	}

	private static Vector3Int VineGrowth(string id)
	{
		if (!id.StartsWith("minecraft:twisting", StringComparison.Ordinal))
		{
			return Vector3Int.down;
		}
		return Vector3Int.up;
	}

	private void TrackSourceInteraction(Vector3Int cell)
	{
		if (IsNetherVine(BlockAt(cell)?.blockId))
		{
			netherVineCells.Add(cell);
		}
		else
		{
			netherVineCells.Remove(cell);
		}
	}

	private string ResolveVinePlacement(Vector3Int cell, string id)
	{
		if (!IsNetherVine(id))
		{
			return id;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = BlockAt(cell + VineGrowth(id));
		if (!(minecraftPlacedBlock != null) || !(VineHead(minecraftPlacedBlock.blockId) == VineHead(id)))
		{
			return VineHead(id);
		}
		return VineHead(id) + "_plant";
	}

	public void RefreshNetherVine(MinecraftPlacedBlock block)
	{
		if (block == null || !IsNetherVine(block.blockId))
		{
			return;
		}
		string text = ResolveVinePlacement(block.cell, block.blockId);
		if (!(text == block.blockId))
		{
			Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(text);
			if (!text.EndsWith("_plant", StringComparison.Ordinal))
			{
				dictionary["age"] = UnityEngine.Random.Range(0, 25).ToString();
			}
			Vector3Int cell = block.cell;
			RemoveForPriming(block, dropContents: false);
			PlaceFromFalling(cell, text, dictionary);
		}
	}

	private void TickSourceInteractions()
	{
		float num = 1f - Mathf.Pow(0.99997556f, MinecraftCommandRules.GetInt("random_tick_speed"));
		if (num <= 0f || netherVineCells.Count == 0)
		{
			return;
		}
		vineTickCells.Clear();
		vineTickCells.AddRange(netherVineCells);
		foreach (Vector3Int vineTickCell in vineTickCells)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = BlockAt(vineTickCell);
			if (!(minecraftPlacedBlock == null) && !minecraftPlacedBlock.blockId.EndsWith("_plant", StringComparison.Ordinal) && VineAge(minecraftPlacedBlock) < 25 && UnityEngine.Random.value < num)
			{
				GrowVine(minecraftPlacedBlock, 1);
			}
		}
	}

	private static int VineAge(MinecraftPlacedBlock block)
	{
		if (!block.state.TryGetValue("age", out var value) || !int.TryParse(value, out var result))
		{
			return 0;
		}
		return result;
	}

	private bool GrowVine(MinecraftPlacedBlock start, int count)
	{
		string text = VineHead(start.blockId);
		Vector3Int vector3Int = VineGrowth(text);
		Vector3Int vector3Int2 = start.cell;
		int num = VineAge(start);
		bool result = false;
		for (int i = 0; i < count; i++)
		{
			Vector3Int vector3Int3 = vector3Int2 + vector3Int;
			if (BlockAt(vector3Int3) != null)
			{
				break;
			}
			Vector3 vector = CellOrigin(vector3Int2) + Vector3.one * 1.25f;
			Vector3 vector2 = CellOrigin(vector3Int3) + Vector3.one * 1.25f;
			bool flag = false;
			RaycastHit[] array = Physics.RaycastAll(vector, vector2 - vector, 2.5f, -1, QueryTriggerInteraction.Ignore);
			for (int j = 0; j < array.Length; j++)
			{
				RaycastHit raycastHit = array[j];
				if (!motor.IsSelf(raycastHit.collider) && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null)
				{
					flag = true;
					break;
				}
			}
			if (flag || !PlaceFromFalling(vector3Int3, text, new Dictionary<string, string> { 
			{
				"age",
				Mathf.Min(25, ++num).ToString()
			} }))
			{
				break;
			}
			RefreshNetherVine(BlockAt(vector3Int2));
			vector3Int2 = vector3Int3;
			result = true;
		}
		return result;
	}

	private bool TrySourceBlockInteraction(Target hit, int requestedSlot)
	{
		MinecraftPlacedBlock placed = hit.placed;
		int slot = ((requestedSlot >= 0) ? requestedSlot : inventory.selected);
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (IsNetherVine(placed.blockId))
		{
			MinecraftPlacedBlock minecraftPlacedBlock = placed;
			Vector3Int vector3Int = VineGrowth(placed.blockId);
			for (int i = 0; i < 256; i++)
			{
				if (!minecraftPlacedBlock.blockId.EndsWith("_plant", StringComparison.Ordinal))
				{
					break;
				}
				MinecraftPlacedBlock minecraftPlacedBlock2 = BlockAt(minecraftPlacedBlock.cell + vector3Int);
				if (minecraftPlacedBlock2 == null || VineHead(minecraftPlacedBlock2.blockId) != VineHead(minecraftPlacedBlock.blockId))
				{
					break;
				}
				minecraftPlacedBlock = minecraftPlacedBlock2;
			}
			if (slot2.id == "minecraft:shears" && VineAge(minecraftPlacedBlock) < 25)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
				dictionary["age"] = "25";
				UpdatePlacedState(minecraftPlacedBlock, dictionary);
				if (!manager.isCreative)
				{
					inventory.DamageSlot(slot, 1);
				}
				MinecraftAudio.PlayAt("block.growing_plant.crop", hit.point);
				motor.TriggerSwing();
				return true;
			}
			if (slot2.id != "minecraft:bone_meal" || BlockAt(minecraftPlacedBlock.cell + vector3Int) != null)
			{
				return false;
			}
			double num = 1.0;
			int num2 = 0;
			while (num2 < 256 && (double)UnityEngine.Random.value < num)
			{
				num2++;
				num *= 0.826;
			}
			if (!GrowVine(minecraftPlacedBlock, num2))
			{
				return false;
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			MinecraftAudio.PlayAt("item.bone_meal.use", hit.point);
			motor.TriggerSwing();
			return true;
		}
		bool flag = placed.blockId == "minecraft:cake";
		bool flag2 = placed.blockId.EndsWith("_candle_cake", StringComparison.Ordinal) || placed.blockId == "minecraft:candle_cake";
		if (!flag && !flag2)
		{
			return false;
		}
		string value;
		int result;
		int num3 = ((placed.state.TryGetValue("bites", out value) && int.TryParse(value, out result)) ? result : 0);
		if (flag && num3 == 0 && (slot2.id == "minecraft:candle" || slot2.id.EndsWith("_candle", StringComparison.Ordinal)))
		{
			Vector3Int cell = placed.cell;
			RemoveForPriming(placed, dropContents: false);
			if (!PlaceFromFalling(cell, slot2.id + "_cake"))
			{
				return false;
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			MinecraftAudio.PlayAt("block.cake.add_candle", hit.point);
			motor.TriggerSwing();
			return true;
		}
		if (flag2 && slot2.IsEmpty && placed.state.TryGetValue("lit", out var value2) && value2 == "true" && hit.point.y / 2.5f - (float)placed.cell.y > 0.5f)
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>(placed.state);
			dictionary2["lit"] = "false";
			UpdatePlacedState(placed, dictionary2);
			MinecraftAudio.PlayAt("block.candle.extinguish", hit.point);
			motor.TriggerSwing();
			return true;
		}
		if (!manager.isCreative && stats.hunger >= stats.maxHunger)
		{
			return false;
		}
		stats.AddHunger(2, 0.4f);
		if (flag2)
		{
			Vector3Int cell2 = placed.cell;
			string itemId = placed.blockId.Substring(0, placed.blockId.Length - 5);
			RemoveForPriming(placed, dropContents: false);
			PlaceFromFalling(cell2, "minecraft:cake", new Dictionary<string, string> { { "bites", "1" } });
			if (MinecraftCommandRules.GetBool("block_drops"))
			{
				MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack(itemId), hit.point);
			}
		}
		else if (num3 >= 6)
		{
			RemoveForPriming(placed, dropContents: false);
		}
		else
		{
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>(placed.state);
			dictionary3["bites"] = (num3 + 1).ToString();
			UpdatePlacedState(placed, dictionary3);
		}
		MinecraftSculk.Emit(8, hit.point, player: true);
		motor.TriggerSwing();
		return true;
	}

	public bool TryPowderSnowBucket(int slot)
	{
		Resolve();
		if (!active || manager.ActionInputBlocked || manager.isSpectator || manager.isAdventure)
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		bool flag = slot2.id == "minecraft:bucket";
		if (!flag && slot2.id != "minecraft:powder_snow_bucket")
		{
			return false;
		}
		Target target = FindTarget();
		if (target == null || (flag && (target.placed == null || target.placed.blockId != "minecraft:powder_snow")))
		{
			return false;
		}
		if (flag)
		{
			GetComponent<MinecraftTerrainParticles>()?.Emit(target, broken: true);
			RemoveForPriming(target.placed, dropContents: false);
		}
		else if (!Place(PlacementCell(target), "minecraft:powder_snow"))
		{
			return false;
		}
		string text = (flag ? "minecraft:powder_snow_bucket" : "minecraft:bucket");
		if (manager.isCreative)
		{
			if (flag)
			{
				bool flag2 = false;
				MinecraftItemStack[] slots = inventory.slots;
				foreach (MinecraftItemStack minecraftItemStack in slots)
				{
					if (minecraftItemStack.id == text && !minecraftItemStack.IsEmpty)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					inventory.Add(new MinecraftItemStack(text));
				}
			}
		}
		else
		{
			inventory.Remove(slot, 1);
			if (inventory.GetSlot(slot).IsEmpty)
			{
				inventory.SetSlotFromCommand(slot, new MinecraftItemStack(text));
			}
			else
			{
				MinecraftItemStack stack = new MinecraftItemStack(text);
				if (inventory.Add(stack) > 0)
				{
					inventory.Drop(stack);
				}
			}
		}
		MinecraftAudio.PlayAt(flag ? "item.bucket.fill_powder_snow" : "item.bucket.empty_powder_snow", target.point);
		MinecraftSculk.Emit(flag ? 12 : 13, target.point, player: true);
		motor.TriggerSwing();
		return true;
	}

	private void NotifyTargetChanged(Target selected)
	{
		if (selected.placed != null)
		{
			NotifyChanged(selected.placed.cell);
			return;
		}
		Vector3 vector = Vector3.one * 0.001f;
		Vector3Int vector3Int = WorldCell(selected.bounds.min - vector);
		Vector3Int vector3Int2 = WorldCell(selected.bounds.max + vector);
		for (int i = vector3Int.x; i <= vector3Int2.x; i++)
		{
			for (int j = vector3Int.y; j <= vector3Int2.y; j++)
			{
				for (int k = vector3Int.z; k <= vector3Int2.z; k++)
				{
					NotifyChanged(new Vector3Int(i, j, k));
				}
			}
		}
	}

	public void AppendPowderSnowCollision(DBox region, List<DBox> shapes)
	{
		if (motor?.Simulation != null)
		{
			MinecraftPhysics simulation = motor.Simulation;
			bool flag = inventory.GetSlot(36).id == "minecraft:leather_boots";
			AppendPowderSnowCollision(region, shapes, flag && !MinecraftOptions.GetKey("sneak"), simulation.position.y, (float)simulation.fallDistance);
		}
	}

	public void AppendPowderSnowCollision(DBox region, List<DBox> shapes, bool walkable, double feetY, float fallDistance)
	{
		bool flag = (double)fallDistance > 2.5;
		if (!flag && !walkable)
		{
			return;
		}
		for (int i = (int)Math.Floor(region.min.x); i <= (int)Math.Floor(region.max.x); i++)
		{
			for (int j = (int)Math.Floor(region.min.y); j <= (int)Math.Floor(region.max.y); j++)
			{
				for (int k = (int)Math.Floor(region.min.z); k <= (int)Math.Floor(region.max.z); k++)
				{
					if (!(BlockAt(new Vector3Int(i, j, k))?.blockId != "minecraft:powder_snow") && (flag || feetY >= (double)(j + 1) - 1E-05))
					{
						shapes.Add(new DBox(new DVec(i, j, k), new DVec(i + 1, (float)j + (flag ? 0.9f : 1f), k + 1)));
					}
				}
			}
		}
	}

	public bool PowderSnowOnSegment(DVec start, DVec movement)
	{
		DVec dVec = start + movement;
		float num = (float)Math.Sqrt(movement.LengthSquared);
		if (num <= 0f)
		{
			return false;
		}
		Ray ray = new Ray(new Vector3((float)start.x, (float)start.y, (float)start.z), new Vector3((float)movement.x, (float)movement.y, (float)movement.z));
		for (int i = (int)Math.Floor(Math.Min(start.x, dVec.x)); i <= (int)Math.Floor(Math.Max(start.x, dVec.x)); i++)
		{
			for (int j = (int)Math.Floor(Math.Min(start.y, dVec.y)); j <= (int)Math.Floor(Math.Max(start.y, dVec.y)); j++)
			{
				for (int k = (int)Math.Floor(Math.Min(start.z, dVec.z)); k <= (int)Math.Floor(Math.Max(start.z, dVec.z)); k++)
				{
					if (BlockAt(new Vector3Int(i, j, k))?.blockId == "minecraft:powder_snow" && new Bounds(new Vector3((float)i + 0.5f, (float)j + 0.5f, (float)k + 0.5f), Vector3.one).IntersectRay(ray, out var distance) && (double)distance <= (double)num + 1E-05)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void MeltPowderSnow(DBox bounds)
	{
		for (int i = (int)Math.Floor(bounds.min.x); i <= (int)Math.Floor(bounds.max.x); i++)
		{
			for (int j = (int)Math.Floor(bounds.min.y); j <= (int)Math.Floor(bounds.max.y); j++)
			{
				for (int k = (int)Math.Floor(bounds.min.z); k <= (int)Math.Floor(bounds.max.z); k++)
				{
					MinecraftPlacedBlock minecraftPlacedBlock = BlockAt(new Vector3Int(i, j, k));
					if (minecraftPlacedBlock?.blockId == "minecraft:powder_snow")
					{
						RemoveForPriming(minecraftPlacedBlock, dropContents: false);
					}
				}
			}
		}
	}

	internal bool QueueCommandChange(Vector3Int cell)
	{
		if (commandBatchDepth == 0)
		{
			return false;
		}
		RememberCommandChange(cell);
		return true;
	}

	private void RememberCommandChange(Vector3Int cell)
	{
		if (commandChanges.Add(cell))
		{
			commandChangeOrder.Add(cell);
		}
	}

	public void BeginCommandBatch(bool includeNative = true)
	{
		Resolve();
		if (!active)
		{
			throw new MinecraftCommandException("The school's block service is inactive");
		}
		if (commandBatchDepth++ != 0)
		{
			return;
		}
		commandChanges.Clear();
		commandChangeOrder.Clear();
		commandNativeCells.Clear();
		commandNativeChanged = false;
		if (!includeNative)
		{
			return;
		}
		foreach (MinecraftSchoolTiles.SectionTarget item in school.CommandTargets())
		{
			IndexNativeCommandCell(new NativeCommandCell
			{
				section = item
			});
		}
		if (!(doors != null))
		{
			return;
		}
		foreach (MinecraftSchoolDoors.DoorTarget item2 in doors.CommandTargets())
		{
			IndexNativeCommandCell(new NativeCommandCell
			{
				door = item2
			});
		}
	}

	public void EndCommandBatch(bool notify = true)
	{
		if (commandBatchDepth == 0 || --commandBatchDepth != 0)
		{
			return;
		}
		try
		{
			Physics.SyncTransforms();
			if (commandNativeChanged)
			{
				motor.RefreshWorld();
			}
			foreach (Vector3Int item in commandChangeOrder)
			{
				if (notify)
				{
					NotifyChanged(item);
					continue;
				}
				NotifyCommandVisualChanged(item);
				GetComponent<MinecraftSculk>()?.OnCellChanged(item);
				GetComponent<MinecraftBeacons>()?.OnCellChanged(item);
			}
		}
		finally
		{
			commandChanges.Clear();
			commandChangeOrder.Clear();
			commandNativeCells.Clear();
			commandNativeChanged = false;
		}
	}

	private void IndexNativeCommandCell(NativeCommandCell target)
	{
		Bounds bounds = target.Bounds;
		Vector3 center = bounds.center;
		center[(!(bounds.size.x <= bounds.size.y) || !(bounds.size.x <= bounds.size.z)) ? ((bounds.size.y <= bounds.size.z) ? 1 : 2) : 0] += ((target.section != null && target.section.sourceKind == "ceiling") ? 0.001f : (-0.001f));
		Vector3Int key = WorldCell(center);
		if (!commandNativeCells.TryGetValue(key, out var value))
		{
			value = (commandNativeCells[key] = new List<NativeCommandCell>());
		}
		value.Add(target);
	}

	public MinecraftCommandBlockSnapshot CommandBlockAt(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = BlockAt(cell);
		if (minecraftPlacedBlock != null)
		{
			return new MinecraftCommandBlockSnapshot
			{
				id = minecraftPlacedBlock.blockId,
				state = new Dictionary<string, string>(minecraftPlacedBlock.state)
			};
		}
		if (commandNativeCells.TryGetValue(cell, out var value))
		{
			NativeCommandCell nativeCommandCell = value.FirstOrDefault((NativeCommandCell n) => n.Present);
			if (nativeCommandCell != null)
			{
				return new MinecraftCommandBlockSnapshot
				{
					id = nativeCommandCell.Id,
					state = MinecraftBlockCatalog.State(nativeCommandCell.Id)
				};
			}
		}
		return new MinecraftCommandBlockSnapshot();
	}

	public bool CanSetBlockFromCommand(string id, Dictionary<string, string> state, out string reason)
	{
		reason = null;
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(id);
		if (minecraftBlockDefinition == null)
		{
			reason = "Unknown block '" + id + "'";
			return false;
		}
		if (minecraftBlockDefinition.blockClass == "SchoolDoor")
		{
			reason = "Native school doors occupy several cells; place their collected item to restore/place the linked door";
			return false;
		}
		if (IsCommandAir(id) || MinecraftFluids.IsFluid(id) || MinecraftContainerModels.Supports(id) || MinecraftBlockModels.HasGeometry(id, MinecraftBlockCatalog.State(id, state)))
		{
			return true;
		}
		reason = "Block '" + id + "' has no implemented school-world representation";
		return false;
	}

	private static bool IsCommandAir(string id)
	{
		if (!(id == "minecraft:air") && !(id == "minecraft:cave_air"))
		{
			return id == "minecraft:void_air";
		}
		return true;
	}

	private static bool SameCommandState(MinecraftPlacedBlock block, string id, Dictionary<string, string> state)
	{
		if (block == null || block.blockId != id || block.state.Count != state.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> item in state)
		{
			if (!block.state.TryGetValue(item.Key, out var value) || value != item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public bool SetBlockFromCommand(Vector3Int cell, string id, Dictionary<string, string> state = null, bool destroy = false, bool strict = false)
	{
		Resolve();
		if (!active)
		{
			return false;
		}
		bool flag = commandBatchDepth == 0;
		if (flag)
		{
			BeginCommandBatch();
		}
		try
		{
			if (!CanSetBlockFromCommand(id, state, out var reason))
			{
				throw new MinecraftCommandException(reason);
			}
			bool flag2 = IsCommandAir(id);
			Dictionary<string, string> state2 = MinecraftBlockCatalog.State(id, state);
			MinecraftPlacedBlock minecraftPlacedBlock = BlockAt(cell);
			if (!destroy && SameCommandState(minecraftPlacedBlock, id, state2))
			{
				return false;
			}
			if (!destroy && minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == id)
			{
				UpdatePlacedState(minecraftPlacedBlock, state2, notifyNeighbors: false);
				NotifyChanged(cell);
				return true;
			}
			bool flag3 = false;
			if (minecraftPlacedBlock != null)
			{
				if (destroy)
				{
					bool @bool = MinecraftCommandRules.GetBool("block_drops");
					List<MinecraftItemStack> list = (@bool ? MinecraftBlockCatalog.GetDrops(minecraftPlacedBlock.blockId, new MinecraftItemStack("minecraft:air", 0), minecraftPlacedBlock.state) : new List<MinecraftItemStack>());
					GetComponent<MinecraftContainers>()?.CollectRemovalDrops(minecraftPlacedBlock, list, creative: false, @bool);
					MinecraftEntityWorld.CopperStatueDrops(minecraftPlacedBlock, list);
					foreach (MinecraftItemStack item in list)
					{
						MinecraftDroppedItem.SpawnAt(inventory, item, CellOrigin(cell) + Vector3.one * 2.5f / 2f);
					}
				}
				flag3 = RemoveForPriming(minecraftPlacedBlock, dropContents: false);
			}
			if (commandNativeCells.TryGetValue(cell, out var value))
			{
				foreach (NativeCommandCell target in value)
				{
					if (!target.Present || !((target.section != null) ? school.BreakTarget(target.section, out var drop) : doors.BreakTarget(target.door, out drop)))
					{
						continue;
					}
					flag3 = (commandNativeChanged = true);
					if (destroy && MinecraftCommandRules.GetBool("block_drops") && drop != null && !drop.IsEmpty)
					{
						MinecraftDroppedItem.SpawnAt(inventory, drop, target.Bounds.center);
					}
					if (target.door == null)
					{
						continue;
					}
					foreach (KeyValuePair<Vector3Int, List<NativeCommandCell>> commandNativeCell in commandNativeCells)
					{
						if (commandNativeCell.Value.Any((NativeCommandCell n) => n.door != null && n.door.door == target.door.door))
						{
							RememberCommandChange(commandNativeCell.Key);
						}
					}
				}
			}
			if (!flag2)
			{
				Vector3Int vector3Int = cell;
				GameObject obj = new GameObject("Block " + id + " " + vector3Int.ToString());
				obj.transform.SetParent(root.transform, worldPositionStays: false);
				obj.transform.position = CellOrigin(cell);
				MinecraftPlacedBlock minecraftPlacedBlock2 = obj.AddComponent<MinecraftPlacedBlock>();
				minecraftPlacedBlock2.cell = cell;
				minecraftPlacedBlock2.blockId = id;
				minecraftPlacedBlock2.state = state2;
				blocks[cell] = minecraftPlacedBlock2;
				RebuildPlacedBlock(minecraftPlacedBlock2);
				GetComponent<MinecraftContainers>()?.OnPlaced(minecraftPlacedBlock2, null, updateConnections: false);
				GetComponent<MinecraftBeacons>()?.OnPlaced(minecraftPlacedBlock2);
				RefreshPlacedCollision(minecraftPlacedBlock2);
				flag3 = true;
			}
			if (flag3)
			{
				NotifyChanged(cell);
			}
			return flag3;
		}
		finally
		{
			if (flag)
			{
				EndCommandBatch(!strict);
			}
		}
	}
}
