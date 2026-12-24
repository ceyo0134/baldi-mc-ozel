using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftSchoolFurniture : MonoBehaviour
{
	public sealed class Piece
	{
		public GameObject root;

		public string itemId;

		public Bounds bounds;

		public Material material;

		public Collider[] colliders;

		public bool runtime;
	}

	private sealed class Template
	{
		public GameObject source;

		public Vector3 scale;

		public Vector3 pivotFromBottom;

		public Quaternion tilt;

		public Bounds localBounds;

		public MinecraftBlockModels.Geometry geometry;
	}

	private readonly Dictionary<Collider, Piece> pieces = new Dictionary<Collider, Piece>();

	private readonly Dictionary<string, Template> templates = new Dictionary<string, Template>();

	private readonly HashSet<Piece> runtimePieces = new HashSet<Piece>();

	private MinecraftPlayerController motor;

	private bool initialized;

	private static string ItemId(string name)
	{
		int num = name.IndexOf(" (");
		if (num >= 0)
		{
			name = name.Substring(0, num);
		}
		switch (name)
		{
		case "StudentDesk":
			return "school:student_desk";
		case "Desk":
			return "school:desk";
		case "Chair":
			return "school:chair";
		case "LunchTable":
		case "Table":
			return "school:lunch_table";
		case "Locker":
			return "school:locker";
		case "BSODAMachine":
			return "school:bsoda_machine";
		case "ZestyMachine":
			return "school:zesty_machine";
		default:
			return null;
		}
	}

	private static string Title(string id)
	{
		return id switch
		{
			"school:student_desk" => "Student Desk", 
			"school:lunch_table" => "Lunch Table", 
			"school:chair" => "Chair", 
			"school:locker" => "Locker", 
			"school:bsoda_machine" => "BSODA Vending Machine", 
			"school:zesty_machine" => "Zesty Bar Vending Machine", 
			_ => "Teacher's Desk", 
		};
	}

	public void Initialize()
	{
		if (initialized)
		{
			return;
		}
		initialized = true;
		motor = GetComponent<MinecraftPlayerController>();
		Transform[] array = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: true);
		foreach (Transform transform in array)
		{
			string text = ItemId(transform.name);
			if (text == null || transform.GetComponentInParent<MinecraftNpcHealth>() != null)
			{
				continue;
			}
			Piece piece = Register(transform.gameObject, text);
			if (piece == null || templates.ContainsKey(text))
			{
				continue;
			}
			Quaternion quaternion = Quaternion.Euler(0f, 0f - transform.eulerAngles.y, 0f);
			quaternion = PlacementFrame(text, transform, quaternion) * quaternion;
			Template template = new Template
			{
				source = transform.gameObject,
				scale = transform.lossyScale,
				tilt = quaternion * transform.rotation
			};
			bool flag = false;
			Bounds bounds = default(Bounds);
			MeshRenderer[] componentsInChildren = transform.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
				if (component == null || component.sharedMesh == null)
				{
					continue;
				}
				Bounds bounds2 = component.sharedMesh.bounds;
				for (int k = 0; k < 8; k++)
				{
					Vector3 vector = quaternion * (meshRenderer.transform.TransformPoint(Corner(bounds2, k)) - transform.position);
					if (!flag)
					{
						bounds = new Bounds(vector, Vector3.zero);
						flag = true;
					}
					else
					{
						bounds.Encapsulate(vector);
					}
				}
			}
			if (flag)
			{
				template.localBounds = bounds;
				template.pivotFromBottom = new Vector3(0f - bounds.center.x, 0f - bounds.min.y, 0f - bounds.center.z);
				template.geometry = BuildItem(transform, quaternion, bounds);
				templates[text] = template;
				string displayName = Title(text);
				bool flag2 = text == "school:locker" || text == "school:bsoda_machine" || text == "school:zesty_machine";
				MinecraftBlockDefinition minecraftBlockDefinition = new MinecraftBlockDefinition();
				minecraftBlockDefinition.id = text;
				minecraftBlockDefinition.itemId = text;
				minecraftBlockDefinition.displayName = displayName;
				minecraftBlockDefinition.blockClass = "SchoolFurniture";
				minecraftBlockDefinition.hardness = (flag2 ? 3 : 2);
				minecraftBlockDefinition.blastResistance = (flag2 ? 6 : 3);
				minecraftBlockDefinition.collisionKind = "full";
				minecraftBlockDefinition.defaultState = Array.Empty<MinecraftBlockProperty>();
				minecraftBlockDefinition.parts = Array.Empty<MinecraftBlockPart>();
				minecraftBlockDefinition.tags = new string[1] { flag2 ? "minecraft:mineable/pickaxe" : "minecraft:mineable/axe" };
				MinecraftBlockCatalog.RegisterCustom(minecraftBlockDefinition, piece.material);
				MinecraftItemRegistry.RegisterCustom(new MinecraftItemDefinition
				{
					id = text,
					displayName = displayName,
					maxStack = 64
				});
			}
		}
	}

	private static Quaternion PlacementFrame(string id, Transform source, Quaternion unrotate)
	{
		if (id != "school:chair" && id != "school:student_desk")
		{
			return Quaternion.identity;
		}
		Vector3 from = Vector3.left;
		if (id == "school:chair")
		{
			List<Vector3> list = new List<Vector3>();
			Bounds bounds = default(Bounds);
			bool flag = false;
			MeshFilter[] componentsInChildren = source.GetComponentsInChildren<MeshFilter>(includeInactive: true);
			foreach (MeshFilter meshFilter in componentsInChildren)
			{
				if (meshFilter.sharedMesh == null || !meshFilter.sharedMesh.isReadable)
				{
					continue;
				}
				Vector3[] vertices = meshFilter.sharedMesh.vertices;
				foreach (Vector3 position in vertices)
				{
					Vector3 vector = unrotate * (meshFilter.transform.TransformPoint(position) - source.position);
					list.Add(vector);
					if (!flag)
					{
						bounds = new Bounds(vector, Vector3.zero);
						flag = true;
					}
					else
					{
						bounds.Encapsulate(vector);
					}
				}
			}
			if (flag)
			{
				Vector3 zero = Vector3.zero;
				int num = 0;
				float num2 = bounds.min.y + bounds.size.y * 0.75f;
				foreach (Vector3 item in list)
				{
					if (item.y >= num2)
					{
						zero += item;
						num++;
					}
				}
				if (num > 0)
				{
					Vector3 vector2 = zero / num - bounds.center;
					vector2.y = 0f;
					if (vector2.sqrMagnitude > 0.01f)
					{
						from = -vector2.normalized;
					}
				}
			}
		}
		return Quaternion.AngleAxis(Vector3.SignedAngle(from, Vector3.back, Vector3.up), Vector3.up);
	}

	private static Vector3 Corner(Bounds b, int i)
	{
		return new Vector3(((i & 1) == 0) ? b.min.x : b.max.x, ((i & 2) == 0) ? b.min.y : b.max.y, ((i & 4) == 0) ? b.min.z : b.max.z);
	}

	private Piece Register(GameObject go, string id, bool runtime = false)
	{
		Collider[] componentsInChildren = go.GetComponentsInChildren<Collider>(includeInactive: true);
		if (componentsInChildren.Length == 0)
		{
			return null;
		}
		bool flag = false;
		Bounds bounds = default(Bounds);
		Material material = null;
		MeshRenderer[] componentsInChildren2 = go.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer meshRenderer in componentsInChildren2)
		{
			if (!flag)
			{
				bounds = meshRenderer.bounds;
				flag = true;
				material = meshRenderer.sharedMaterial;
			}
			else
			{
				bounds.Encapsulate(meshRenderer.bounds);
			}
		}
		if (!flag)
		{
			return null;
		}
		Piece piece = new Piece
		{
			root = go,
			itemId = id,
			bounds = bounds,
			material = material,
			colliders = componentsInChildren,
			runtime = runtime
		};
		if (runtime)
		{
			runtimePieces.Add(piece);
		}
		Collider[] array = componentsInChildren;
		foreach (Collider key in array)
		{
			pieces[key] = piece;
		}
		return piece;
	}

	public bool TryGetTarget(Collider collider, out Piece piece)
	{
		if (pieces.TryGetValue(collider, out piece) && piece.root != null)
		{
			return piece.root.activeInHierarchy;
		}
		return false;
	}

	public bool Break(Piece piece, out MinecraftItemStack drop)
	{
		drop = null;
		if (piece == null || piece.root == null || !piece.root.activeInHierarchy)
		{
			return false;
		}
		Collider[] colliders = piece.colliders;
		foreach (Collider collider in colliders)
		{
			motor.World?.RemoveCollider(collider);
			pieces.Remove(collider);
		}
		piece.root.SetActive(value: false);
		if (piece.runtime)
		{
			runtimePieces.Remove(piece);
			UnityEngine.Object.Destroy(piece.root);
		}
		drop = new MinecraftItemStack(piece.itemId);
		return true;
	}

	public bool IsItem(string id)
	{
		return templates.ContainsKey(id);
	}

	public bool TryPlace(string id, Vector3 surface, Vector3 normal, float yaw)
	{
		if (normal.y < 0.5f || !templates.TryGetValue(id, out var value) || value.source == null)
		{
			return false;
		}
		Quaternion quaternion = Quaternion.Euler(0f, Mathf.Round(yaw / 90f) * 90f, 0f);
		Vector3 vector = new Vector3(Mathf.Round(surface.x / 1.25f) * 1.25f, surface.y, Mathf.Round(surface.z / 1.25f) * 1.25f) + quaternion * value.pivotFromBottom;
		Bounds localBounds = value.localBounds;
		Vector3 center = vector + quaternion * localBounds.center;
		Collider[] array = Physics.OverlapBox(center, Vector3.Max(localBounds.extents - Vector3.one * 0.02f, Vector3.one * 0.005f), quaternion, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].enabled)
			{
				return false;
			}
		}
		if (motor.Simulation != null)
		{
			DBox bounds = motor.Simulation.Bounds;
			Bounds bounds2 = new Bounds(motor.ToWorld((bounds.min + bounds.max) * 0.5), motor.ToWorld(bounds.max - bounds.min));
			Vector3 vector2 = quaternion * Vector3.right;
			Vector3 vector3 = quaternion * Vector3.forward;
			if (new Bounds(center, new Vector3(Mathf.Abs(vector2.x) * localBounds.size.x + Mathf.Abs(vector3.x) * localBounds.size.z, localBounds.size.y, Mathf.Abs(vector2.z) * localBounds.size.x + Mathf.Abs(vector3.z) * localBounds.size.z)).Intersects(bounds2))
			{
				return false;
			}
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable)
			{
				Vector3 vector4 = quaternion * Vector3.right;
				Vector3 vector5 = quaternion * Vector3.forward;
				if (new Bounds(center, new Vector3(Mathf.Abs(vector4.x) * localBounds.size.x + Mathf.Abs(vector5.x) * localBounds.size.z, localBounds.size.y, Mathf.Abs(vector4.z) * localBounds.size.x + Mathf.Abs(vector5.z) * localBounds.size.z)).Intersects(item.HitBounds))
				{
					return false;
				}
			}
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(value.source, vector, quaternion * value.tilt);
		gameObject.SetActive(value: false);
		gameObject.name = value.source.name;
		if (id == "school:bsoda_machine")
		{
			gameObject.name = "BSODAMachine";
		}
		else if (id == "school:zesty_machine")
		{
			gameObject.name = "ZestyMachine";
		}
		gameObject.transform.SetParent(null, worldPositionStays: true);
		gameObject.transform.localScale = value.scale;
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].lightmapIndex = -1;
		}
		gameObject.SetActive(value: true);
		Physics.SyncTransforms();
		Piece piece = Register(gameObject, id, runtime: true);
		if (piece != null)
		{
			array = piece.colliders;
			foreach (Collider collider in array)
			{
				motor.World?.UpdateCollider(collider);
			}
		}
		return piece != null;
	}

	private static MinecraftBlockModels.Geometry BuildItem(Transform source, Quaternion unrotate, Bounds bounds)
	{
		float num = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
		Matrix4x4 matrix4x = Matrix4x4.Translate(Vector3.one * 0.5f) * Matrix4x4.Scale(Vector3.one / num) * Matrix4x4.Translate(-bounds.center) * Matrix4x4.Rotate(unrotate) * Matrix4x4.Translate(-source.position);
		List<CombineInstance> list = new List<CombineInstance>();
		List<Material> list2 = new List<Material>();
		MeshFilter[] componentsInChildren = source.GetComponentsInChildren<MeshFilter>(includeInactive: true);
		foreach (MeshFilter meshFilter in componentsInChildren)
		{
			MeshRenderer component = meshFilter.GetComponent<MeshRenderer>();
			if (!(component == null) && !(meshFilter.sharedMesh == null))
			{
				Material[] sharedMaterials = component.sharedMaterials;
				for (int j = 0; j < meshFilter.sharedMesh.subMeshCount && j < sharedMaterials.Length; j++)
				{
					list.Add(new CombineInstance
					{
						mesh = meshFilter.sharedMesh,
						subMeshIndex = j,
						transform = matrix4x * meshFilter.transform.localToWorldMatrix
					});
					list2.Add(sharedMaterials[j]);
				}
			}
		}
		Mesh mesh = new Mesh
		{
			name = "School furniture item " + source.name
		};
		mesh.CombineMeshes(list.ToArray(), mergeSubMeshes: false, useMatrices: true);
		return new MinecraftBlockModels.Geometry
		{
			mesh = mesh,
			materials = list2.ToArray()
		};
	}

	public static MinecraftBlockModels.Geometry ItemGeometry(string id)
	{
		MinecraftSchoolFurniture minecraftSchoolFurniture = MinecraftIntegrationManager.Instance?.GetComponent<MinecraftSchoolFurniture>();
		if (!(minecraftSchoolFurniture != null) || !minecraftSchoolFurniture.templates.TryGetValue(id, out var value))
		{
			return null;
		}
		return value.geometry;
	}

	private void OnDestroy()
	{
		foreach (Piece runtimePiece in runtimePieces)
		{
			if (runtimePiece.root != null)
			{
				UnityEngine.Object.Destroy(runtimePiece.root);
			}
		}
		foreach (Template value in templates.Values)
		{
			if (value.geometry?.mesh != null)
			{
				UnityEngine.Object.Destroy(value.geometry.mesh);
			}
		}
	}
}
