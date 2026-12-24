using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftSchoolDoors : MonoBehaviour
{
	public sealed class DoorTarget
	{
		public int cellID;

		public Bounds cellWorldBounds;

		public Bounds wholeBounds;

		public Vector3 normal;

		public string itemId;

		public Material material;

		public bool isSwinging;

		public bool upperHalf;

		public bool blocksPassage;

		internal Door door;
	}

	internal sealed class Door
	{
		public int id;

		public Behaviour script;

		public MeshRenderer inside;

		public MeshRenderer outside;

		public Material closedInside;

		public Material closedOutside;

		public readonly List<GameObject> objects = new List<GameObject>();

		public readonly Dictionary<GameObject, bool> activeStates = new Dictionary<GameObject, bool>();

		public readonly List<Collider> colliders = new List<Collider>();

		public Bounds bounds;

		public Vector3 normal;

		public string itemId;

		public bool swinging;

		public bool removed;

		public bool hidden;

		public GameObject placedRoot;
	}

	private readonly Dictionary<int, Door> doors = new Dictionary<int, Door>();

	private readonly Dictionary<int, Door> colliderOwners = new Dictionary<int, Door>();

	private readonly Dictionary<string, Door> itemTemplates = new Dictionary<string, Door>();

	private bool active;

	private const float MobDoorCellSize = 10f;

	private readonly Dictionary<Vector3Int, List<Door>> mobDoorGrid = new Dictionary<Vector3Int, List<Door>>();

	private readonly Dictionary<Door, Bounds> mobDoorBounds = new Dictionary<Door, Bounds>();

	private readonly Dictionary<Door, Dictionary<int, long>> mobDoorContacts = new Dictionary<Door, Dictionary<int, long>>();

	private readonly HashSet<Door> nearbyMobDoors = new HashSet<Door>();

	private readonly List<int> expiredMobContacts = new List<int>();

	private MinecraftIntegrationManager mobDoorManager;

	public int RegisteredDoorCount => doors.Count;

	public int RemovedDoorCount
	{
		get
		{
			int num = 0;
			foreach (Door value in doors.Values)
			{
				if (value.removed)
				{
					num++;
				}
			}
			return num;
		}
	}

	private void Update()
	{
		if (!active)
		{
			return;
		}
		foreach (Door value in doors.Values)
		{
			if (value.script != null && value.script is DoorScript { isActiveAndEnabled: false } doorScript)
			{
				doorScript.AdvanceLockTimer();
			}
		}
	}

	public void EnterMode()
	{
		if (active)
		{
			return;
		}
		active = true;
		DoorScript[] array = UnityEngine.Object.FindObjectsOfType<DoorScript>(includeInactive: true);
		foreach (DoorScript script in array)
		{
			Register(script);
		}
		SwingingDoorScript[] array2 = UnityEngine.Object.FindObjectsOfType<SwingingDoorScript>(includeInactive: true);
		foreach (SwingingDoorScript script2 in array2)
		{
			Register(script2);
		}
		foreach (Door value in doors.Values)
		{
			if (value.placedRoot != null)
			{
				value.placedRoot.SetActive(value: true);
			}
			if (value.removed)
			{
				Hide(value);
			}
		}
	}

	public void ExitMode()
	{
		if (!active)
		{
			return;
		}
		active = false;
		foreach (Door value in doors.Values)
		{
			Reveal(value);
			if (value.placedRoot != null)
			{
				value.placedRoot.SetActive(value: false);
			}
		}
	}

	public void Register(DoorScript script)
	{
		if (!(script == null) && !doors.ContainsKey(script.GetInstanceID()))
		{
			Door door = NewDoor(script, script.inside, script.outside, script.closed, script.closedOutside, swinging: false);
			if (door != null)
			{
				Own(door, script.barrier);
				Own(door, script.trigger);
				Own(door, script.invisibleBarrier);
				Finish(door);
			}
		}
	}

	public void Register(SwingingDoorScript script)
	{
		if (!(script == null) && !doors.ContainsKey(script.GetInstanceID()))
		{
			Door door = NewDoor(script, script.inside, script.outside, script.closed, script.closedOutside, swinging: true);
			if (door != null)
			{
				Own(door, script.barrier);
				Own(door, script.trigger);
				Own(door, script.obstacle);
				Finish(door);
			}
		}
	}

	private Door NewDoor(Behaviour script, MeshRenderer inside, MeshRenderer outside, Material closedInside, Material closedOutside, bool swinging)
	{
		if (inside == null || outside == null)
		{
			return null;
		}
		MeshFilter component = outside.GetComponent<MeshFilter>();
		if (component == null || component.sharedMesh == null)
		{
			return null;
		}
		Bounds bounds = component.sharedMesh.bounds;
		if (bounds.size.y <= 0f)
		{
			return null;
		}
		Door door = new Door
		{
			id = script.GetInstanceID(),
			script = script,
			inside = inside,
			outside = outside,
			closedInside = closedInside,
			closedOutside = closedOutside,
			swinging = swinging
		};
		Vector3 center = outside.transform.TransformPoint(bounds.center);
		door.bounds = new Bounds(center, Vector3.zero);
		for (int i = 0; i < 8; i++)
		{
			door.bounds.Encapsulate(outside.transform.TransformPoint(bounds.center + Vector3.Scale(bounds.extents, new Vector3((((uint)i & (true ? 1u : 0u)) != 0) ? 1 : (-1), (((uint)i & 2u) != 0) ? 1 : (-1), (((uint)i & 4u) != 0) ? 1 : (-1)))));
		}
		int index = ((!(bounds.size.x < bounds.size.z)) ? 2 : 0);
		Vector3 zero = Vector3.zero;
		zero[index] = 1f;
		door.normal = outside.transform.TransformDirection(zero).normalized;
		Own(door, script.gameObject);
		Own(door, inside.gameObject);
		Own(door, outside.gameObject);
		return door;
	}

	private void Finish(Door door)
	{
		string text = (door.swinging ? "swinging" : "classroom") + ":" + MaterialKey(door.closedInside) + ":" + MaterialKey(door.closedOutside);
		uint num = 2166136261u;
		string text2 = text;
		foreach (char c in text2)
		{
			num ^= c;
			num *= 16777619;
		}
		door.itemId = "school:" + (door.swinging ? "swinging" : "classroom") + "_door_" + num.ToString("x8");
		string displayName = (door.swinging ? "School Swinging Door" : "School Door");
		if (door.closedOutside != null && door.closedOutside.name.IndexOf("Faculty", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			displayName = "Faculty Door";
		}
		MinecraftBlockCatalog.RegisterCustom(new MinecraftBlockDefinition
		{
			id = door.itemId,
			itemId = door.itemId,
			displayName = displayName,
			hardness = 3f,
			blastResistance = 3f,
			friction = 0.6f,
			speedFactor = 1f,
			jumpFactor = 1f,
			blockClass = "SchoolDoor",
			collisionKind = "none",
			noCollision = true,
			propertiesKnown = true,
			defaultState = new MinecraftBlockProperty[0],
			parts = new MinecraftBlockPart[0],
			tags = new string[0]
		}, door.closedOutside);
		MinecraftItemRegistry.RegisterCustom(new MinecraftItemDefinition
		{
			id = door.itemId,
			displayName = displayName,
			maxStack = 64
		}, (door.closedOutside != null) ? door.closedOutside.mainTexture : null);
		doors.Add(door.id, door);
		itemTemplates[door.itemId] = door;
		foreach (Collider collider in door.colliders)
		{
			if (collider != null)
			{
				colliderOwners[collider.GetInstanceID()] = door;
			}
		}
		IndexMobDoor(door);
	}

	private static string MaterialKey(Material material)
	{
		if (!(material == null))
		{
			return material.name + ":" + ((material.mainTexture != null) ? material.mainTexture.name : "none");
		}
		return "none";
	}

	private static void Own(Door door, Component component)
	{
		if (component != null)
		{
			Own(door, component.gameObject);
		}
	}

	private static void Own(Door door, GameObject obj)
	{
		if (obj == null || door.objects.Contains(obj))
		{
			return;
		}
		door.objects.Add(obj);
		Collider[] componentsInChildren = obj.GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider item in componentsInChildren)
		{
			if (!door.colliders.Contains(item))
			{
				door.colliders.Add(item);
			}
		}
	}

	private static void Hide(Door door)
	{
		if (door.hidden)
		{
			return;
		}
		door.activeStates.Clear();
		foreach (GameObject @object in door.objects)
		{
			if (@object != null)
			{
				door.activeStates[@object] = @object.activeSelf;
			}
		}
		foreach (GameObject object2 in door.objects)
		{
			if (object2 != null)
			{
				object2.SetActive(value: false);
			}
		}
		door.hidden = true;
	}

	private static void Reveal(Door door)
	{
		if (!door.hidden)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, bool> activeState in door.activeStates)
		{
			if (activeState.Key != null)
			{
				activeState.Key.SetActive(activeState.Value);
			}
		}
		door.hidden = false;
	}

	public bool IsDoorItem(string itemId)
	{
		if (itemId != null)
		{
			return itemTemplates.ContainsKey(itemId);
		}
		return false;
	}

	public bool OwnsCollider(Collider collider)
	{
		if (collider != null && colliderOwners.TryGetValue(collider.GetInstanceID(), out var value))
		{
			return !value.removed;
		}
		return false;
	}

	public bool IsClassroomCollider(Collider collider)
	{
		if (collider != null && colliderOwners.TryGetValue(collider.GetInstanceID(), out var value) && !value.removed)
		{
			return !value.swinging;
		}
		return false;
	}

	public bool IsColliderFor(Collider collider, DoorScript script)
	{
		if (collider != null && script != null && colliderOwners.TryGetValue(collider.GetInstanceID(), out var value) && !value.removed)
		{
			return value.script == script;
		}
		return false;
	}

	public bool TryGetTarget(RaycastHit hit, out DoorTarget target)
	{
		target = null;
		if (!active || hit.collider == null)
		{
			return false;
		}
		if (!colliderOwners.TryGetValue(hit.collider.GetInstanceID(), out var value) || value.removed || value.script == null)
		{
			return false;
		}
		target = Target(value, hit.point, hit.normal);
		return true;
	}

	private DoorTarget Target(Door door, Vector3 point, Vector3 normal)
	{
		Bounds bounds = door.bounds;
		Vector3 size = bounds.size;
		Vector3 min = bounds.min;
		bool upperHalf = point.y >= bounds.center.y;
		int index = ((!(size.x > size.z)) ? 2 : 0);
		int num = Mathf.Clamp(Mathf.FloorToInt((point[index] - min[index]) / 2.5f), 0, Mathf.Max(0, Mathf.CeilToInt(size[index] / 2.5f) - 1));
		int num2 = Mathf.Clamp(Mathf.FloorToInt((point.y - min.y) / 2.5f), 0, Mathf.Max(0, Mathf.CeilToInt(size.y / 2.5f) - 1));
		min[index] += (float)num * 2.5f;
		min.y += (float)num2 * 2.5f;
		size[index] = Mathf.Min(2.5f, bounds.max[index] - min[index]);
		size.y = Mathf.Min(2.5f, bounds.max.y - min.y);
		int num3 = num2 * 16 + num;
		bool blocksPassage = false;
		foreach (Collider collider in door.colliders)
		{
			if (collider != null && collider.enabled && collider.gameObject.activeInHierarchy && !collider.isTrigger)
			{
				blocksPassage = true;
			}
		}
		return new DoorTarget
		{
			door = door,
			cellID = door.id * 256 + num3,
			cellWorldBounds = new Bounds(min + size / 2f, size),
			wholeBounds = door.bounds,
			blocksPassage = blocksPassage,
			normal = ((normal.sqrMagnitude > 0.1f) ? normal : door.normal),
			itemId = door.itemId,
			material = door.closedOutside,
			isSwinging = door.swinging,
			upperHalf = upperHalf
		};
	}

	public bool BreakTarget(DoorTarget target, out MinecraftItemStack drop)
	{
		drop = null;
		if (!active || target == null || target.door == null || target.door.script == null || target.door.removed)
		{
			return false;
		}
		target.door.removed = true;
		Hide(target.door);
		drop = new MinecraftItemStack(target.itemId);
		return true;
	}

	public IEnumerable<DoorTarget> CommandTargets()
	{
		if (!active)
		{
			yield break;
		}
		foreach (Door door in doors.Values)
		{
			if (door.removed || door.script == null || !door.script.gameObject.activeInHierarchy)
			{
				continue;
			}
			int widthAxis = ((!(door.bounds.size.x > door.bounds.size.z)) ? 2 : 0);
			int columns = Mathf.CeilToInt(door.bounds.size[widthAxis] / 2.5f);
			int rows = Mathf.CeilToInt(door.bounds.size.y / 2.5f);
			int row = 0;
			while (row < rows)
			{
				int num;
				for (int column = 0; column < columns; column = num)
				{
					Vector3 center = door.bounds.center;
					center[widthAxis] = Mathf.Min(door.bounds.max[widthAxis] - 0.001f, door.bounds.min[widthAxis] + ((float)column + 0.5f) * 2.5f);
					center.y = Mathf.Min(door.bounds.max.y - 0.001f, door.bounds.min.y + ((float)row + 0.5f) * 2.5f);
					yield return Target(door, center, door.normal);
					num = column + 1;
				}
				num = row + 1;
				row = num;
			}
		}
	}

	public static bool CommandTargetPresent(DoorTarget target)
	{
		if (target != null && target.door != null && target.door.script != null)
		{
			return !target.door.removed;
		}
		return false;
	}

	public bool TryGetRemovedTarget(Ray ray, float maxDistance, out DoorTarget target)
	{
		target = null;
		if (!active)
		{
			return false;
		}
		MinecraftPlayerController component = GetComponent<MinecraftPlayerController>();
		RaycastHit[] array = Physics.RaycastAll(ray, maxDistance, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if ((component == null || !component.IsSelf(raycastHit.collider)) && raycastHit.collider.transform.root.name != "MinecraftRig")
			{
				maxDistance = Mathf.Min(maxDistance, raycastHit.distance);
			}
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && item.HitBounds.IntersectRay(ray, out var distance))
			{
				maxDistance = Mathf.Min(maxDistance, distance);
			}
		}
		foreach (Door value in doors.Values)
		{
			if (!value.removed || value.script == null || (value.script.transform.parent != null && !value.script.transform.parent.gameObject.activeInHierarchy))
			{
				continue;
			}
			float num = Vector3.Dot(ray.direction, value.normal);
			if (Mathf.Abs(num) < 1E-05f)
			{
				continue;
			}
			float num2 = Vector3.Dot(value.bounds.center - ray.origin, value.normal) / num;
			if (!(num2 < 0f) && !(num2 > maxDistance + 0.0001f))
			{
				Vector3 point = ray.GetPoint(num2);
				Bounds bounds = value.bounds;
				bounds.Expand(0.002f);
				if (bounds.Contains(point))
				{
					target = Target(value, point, (num < 0f) ? value.normal : (-value.normal));
					maxDistance = num2;
				}
			}
		}
		return target != null;
	}

	public bool RestoreTarget(DoorTarget target)
	{
		if (!active || target == null || target.door == null || target.door.script == null || !target.door.removed)
		{
			return false;
		}
		target.door.removed = false;
		Reveal(target.door);
		return true;
	}

	public bool TryRestore(Ray ray, float maxDistance, string itemId)
	{
		if (IsDoorItem(itemId) && TryGetRemovedTarget(ray, maxDistance, out var target) && target.itemId == itemId)
		{
			return RestoreTarget(target);
		}
		return false;
	}

	public bool TryGetPlacementSize(string itemId, out Vector3 size)
	{
		size = Vector3.zero;
		if (itemId == null || !itemTemplates.TryGetValue(itemId, out var value) || value.script == null)
		{
			return false;
		}
		size = new Vector3(Mathf.Max(value.bounds.size.x, value.bounds.size.z), value.bounds.size.y, 0.05f);
		return true;
	}

	public bool TryPlace(string itemId, Vector3 groundPoint, Quaternion rotation)
	{
		if (!active || !itemTemplates.TryGetValue(itemId, out var value) || value.script == null)
		{
			return false;
		}
		GameObject gameObject = new GameObject("Minecraft placed school door");
		gameObject.SetActive(value: false);
		gameObject.transform.SetPositionAndRotation(groundPoint, rotation);
		Vector3 center = value.bounds.center;
		center.y = value.bounds.min.y;
		Quaternion quaternion = Quaternion.Inverse(Quaternion.LookRotation(value.normal, Vector3.up));
		Dictionary<GameObject, GameObject> dictionary = new Dictionary<GameObject, GameObject>();
		try
		{
			foreach (GameObject @object in value.objects)
			{
				if (@object == null)
				{
					continue;
				}
				bool flag = false;
				foreach (GameObject object2 in value.objects)
				{
					if (object2 != null && object2 != @object && @object.transform.IsChildOf(object2.transform))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(@object, gameObject.transform, worldPositionStays: false);
					gameObject2.name = @object.name;
					gameObject2.transform.localPosition = quaternion * (@object.transform.position - center);
					gameObject2.transform.localRotation = quaternion * @object.transform.rotation;
					gameObject2.transform.localScale = @object.transform.lossyScale;
					MapHierarchy(@object.transform, gameObject2.transform, dictionary);
				}
			}
			foreach (KeyValuePair<GameObject, GameObject> item in dictionary)
			{
				item.Value.SetActive((value.hidden && value.activeStates.TryGetValue(item.Key, out var value2)) ? value2 : item.Key.activeSelf);
			}
			DoorScript doorScript = value.script as DoorScript;
			Behaviour behaviour;
			if (doorScript != null)
			{
				DoorScript doorScript2 = Mapped(doorScript, dictionary);
				doorScript2.inside = Mapped(doorScript.inside, dictionary);
				doorScript2.outside = Mapped(doorScript.outside, dictionary);
				doorScript2.barrier = Mapped(doorScript.barrier, dictionary);
				doorScript2.trigger = Mapped(doorScript.trigger, dictionary);
				doorScript2.invisibleBarrier = Mapped(doorScript.invisibleBarrier, dictionary);
				doorScript2.silentOpens = 0;
				doorScript2.lockTime = 0f;
				if (doorScript2.barrier != null)
				{
					doorScript2.barrier.enabled = true;
				}
				if (doorScript2.invisibleBarrier != null)
				{
					doorScript2.invisibleBarrier.enabled = true;
				}
				if (doorScript2.trigger != null)
				{
					doorScript2.trigger.enabled = true;
				}
				doorScript2.inside.sharedMaterial = doorScript2.closed;
				doorScript2.outside.sharedMaterial = doorScript2.closedOutside;
				Register(doorScript2);
				behaviour = doorScript2;
			}
			else
			{
				SwingingDoorScript swingingDoorScript = (SwingingDoorScript)value.script;
				SwingingDoorScript swingingDoorScript2 = Mapped(swingingDoorScript, dictionary);
				swingingDoorScript2.inside = Mapped(swingingDoorScript.inside, dictionary);
				swingingDoorScript2.outside = Mapped(swingingDoorScript.outside, dictionary);
				swingingDoorScript2.barrier = Mapped(swingingDoorScript.barrier, dictionary);
				swingingDoorScript2.trigger = Mapped(swingingDoorScript.trigger, dictionary);
				swingingDoorScript2.obstacle = ((swingingDoorScript.obstacle != null && dictionary.TryGetValue(swingingDoorScript.obstacle, out var value3)) ? value3 : null);
				if (swingingDoorScript2.trigger != null)
				{
					swingingDoorScript2.trigger.enabled = true;
				}
				swingingDoorScript2.InitializeMinecraftPlaced();
				Register(swingingDoorScript2);
				behaviour = swingingDoorScript2;
			}
			if (!doors.TryGetValue(behaviour.GetInstanceID(), out var value4))
			{
				UnityEngine.Object.Destroy(gameObject);
				return false;
			}
			value4.placedRoot = gameObject;
			gameObject.SetActive(value: true);
			return true;
		}
		catch
		{
			UnityEngine.Object.Destroy(gameObject);
			throw;
		}
	}

	private static void MapHierarchy(Transform source, Transform copy, Dictionary<GameObject, GameObject> mapping)
	{
		mapping[source.gameObject] = copy.gameObject;
		for (int i = 0; i < source.childCount && i < copy.childCount; i++)
		{
			MapHierarchy(source.GetChild(i), copy.GetChild(i), mapping);
		}
	}

	private static T Mapped<T>(T component, Dictionary<GameObject, GameObject> mapping) where T : Component
	{
		if (component == null)
		{
			return null;
		}
		if (!mapping.TryGetValue(component.gameObject, out var value))
		{
			return null;
		}
		return value.GetComponent<T>();
	}

	private void OnDestroy()
	{
		ExitMode();
		foreach (Door value in doors.Values)
		{
			if (value.placedRoot != null)
			{
				UnityEngine.Object.Destroy(value.placedRoot);
			}
		}
	}

	private static Vector3Int MobDoorCell(Vector3 point)
	{
		return new Vector3Int(Mathf.FloorToInt(point.x / 10f), Mathf.FloorToInt(point.y / 10f), Mathf.FloorToInt(point.z / 10f));
	}

	private void IndexMobDoor(Door door)
	{
		MeshCollider meshCollider = ((door.script is DoorScript doorScript) ? doorScript.trigger : ((SwingingDoorScript)door.script).trigger);
		Bounds value = door.bounds;
		if (meshCollider != null && meshCollider.sharedMesh != null)
		{
			Bounds bounds = meshCollider.sharedMesh.bounds;
			value = new Bounds(meshCollider.transform.TransformPoint(bounds.center), Vector3.zero);
			for (int i = 0; i < 8; i++)
			{
				value.Encapsulate(meshCollider.transform.TransformPoint(bounds.center + Vector3.Scale(bounds.extents, new Vector3((((uint)i & (true ? 1u : 0u)) != 0) ? 1 : (-1), (((uint)i & 2u) != 0) ? 1 : (-1), (((uint)i & 4u) != 0) ? 1 : (-1)))));
			}
		}
		value.Expand(0.099999994f);
		mobDoorBounds[door] = value;
		mobDoorContacts[door] = new Dictionary<int, long>();
		Vector3Int vector3Int = MobDoorCell(value.min);
		Vector3Int vector3Int2 = MobDoorCell(value.max);
		for (int j = vector3Int.x; j <= vector3Int2.x; j++)
		{
			for (int k = vector3Int.y; k <= vector3Int2.y; k++)
			{
				for (int l = vector3Int.z; l <= vector3Int2.z; l++)
				{
					Vector3Int key = new Vector3Int(j, k, l);
					if (!mobDoorGrid.TryGetValue(key, out var value2))
					{
						value2 = new List<Door>();
						mobDoorGrid[key] = value2;
					}
					value2.Add(door);
				}
			}
		}
	}

	public void TouchMob(MinecraftNpcHealth npc, Bounds sweptBody)
	{
		if (!active || npc == null || !npc.IsAvailable)
		{
			return;
		}
		if (mobDoorManager == null)
		{
			mobDoorManager = GetComponent<MinecraftIntegrationManager>();
		}
		if (mobDoorManager == null || !mobDoorManager.isMinecraftMode || mobDoorManager.WorldPaused || mobDoorManager.minecraftController == null)
		{
			return;
		}
		long num = mobDoorManager.minecraftController.WorldTickCount;
		int instanceID = npc.GetInstanceID();
		nearbyMobDoors.Clear();
		Vector3Int vector3Int = MobDoorCell(sweptBody.min);
		Vector3Int vector3Int2 = MobDoorCell(sweptBody.max);
		for (int i = vector3Int.x; i <= vector3Int2.x; i++)
		{
			for (int j = vector3Int.y; j <= vector3Int2.y; j++)
			{
				for (int k = vector3Int.z; k <= vector3Int2.z; k++)
				{
					if (!mobDoorGrid.TryGetValue(new Vector3Int(i, j, k), out var value))
					{
						continue;
					}
					foreach (Door item in value)
					{
						nearbyMobDoors.Add(item);
					}
				}
			}
		}
		foreach (Door nearbyMobDoor in nearbyMobDoors)
		{
			if (nearbyMobDoor.removed || nearbyMobDoor.hidden || nearbyMobDoor.script == null || !nearbyMobDoor.script.isActiveAndEnabled || !mobDoorBounds[nearbyMobDoor].Intersects(sweptBody))
			{
				continue;
			}
			Dictionary<int, long> dictionary = mobDoorContacts[nearbyMobDoor];
			long value2;
			bool entering = !dictionary.TryGetValue(instanceID, out value2) || value2 < num - 1;
			if (!((nearbyMobDoor.script is DoorScript doorScript) ? doorScript.OpenForNpc() : ((SwingingDoorScript)nearbyMobDoor.script).OpenForNpc(entering)))
			{
				continue;
			}
			dictionary[instanceID] = num;
			if (dictionary.Count <= 64 && num % 100 != 0L)
			{
				continue;
			}
			expiredMobContacts.Clear();
			foreach (KeyValuePair<int, long> item2 in dictionary)
			{
				if (item2.Value < num - 2)
				{
					expiredMobContacts.Add(item2.Key);
				}
			}
			foreach (int expiredMobContact in expiredMobContacts)
			{
				dictionary.Remove(expiredMobContact);
			}
		}
	}
}
