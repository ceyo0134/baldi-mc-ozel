using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class MinecraftSchoolTiles : MonoBehaviour
{
	public sealed class SectionTarget
	{
		public int cellID;

		public Bounds cellWorldBounds;

		public Vector3 normal;

		public string sourceKind;

		public string itemId;

		public Material material;

		public Vector2 worldSize;

		public Vector4 uvRect;

		public bool isDoorwayFiller;

		internal Surface surface;

		internal int column;

		internal int row;
	}

	internal sealed class Surface
	{
		public int id;

		public int columns;

		public int rows;

		public int axisU;

		public int axisV;

		public Transform transform;

		public MeshCollider collider;

		public MeshRenderer renderer;

		public Mesh source;

		public Vector3 min;

		public Vector3 max;

		public Vector3 normal;

		public Vector3[] corners;

		public Vector2[] uv;

		public Vector2[] uv2;

		public Color[] colors;

		public float worldWidth;

		public float worldHeight;

		public float stepU;

		public float stepV;

		public bool forwardWinding;

		public bool originalRendererEnabled;

		public bool originalColliderEnabled;

		public bool altered;

		public bool isDoorwayFiller;

		public string kind;

		public string itemId;

		public string planeKey;

		public GameObject generated;

		public readonly Dictionary<int, GameObject> cells = new Dictionary<int, GameObject>();

		public readonly HashSet<int> removed = new HashSet<int>();
	}

	public const float CellSize = 2.5f;

	private const float PairTolerance = 0.01f;

	private readonly Dictionary<int, Surface> sources = new Dictionary<int, Surface>();

	private readonly Dictionary<int, SectionTarget> generatedColliders = new Dictionary<int, SectionTarget>();

	private readonly Dictionary<string, List<Surface>> planes = new Dictionary<string, List<Surface>>();

	private readonly List<Mesh> generatedMeshes = new List<Mesh>();

	private MinecraftSchoolRenderBatches renderBatches;

	private bool active;

	private int nextSurfaceId;

	internal IEnumerable<Surface> RenderSurfaces => sources.Values;

	public int AlteredSurfaceCount
	{
		get
		{
			int num = 0;
			foreach (Surface value in sources.Values)
			{
				if (value.altered)
				{
					num++;
				}
			}
			return num;
		}
	}

	public void EnterMode()
	{
		if (active)
		{
			return;
		}
		active = true;
		MeshCollider[] array = UnityEngine.Object.FindObjectsOfType<MeshCollider>(includeInactive: true);
		foreach (MeshCollider collider in array)
		{
			Register(collider);
		}
		foreach (Surface value in sources.Values)
		{
			if (!(value.collider == null) && !(value.renderer == null))
			{
				value.originalColliderEnabled = value.collider.enabled;
				value.originalRendererEnabled = value.renderer.enabled;
				if (value.altered)
				{
					ApplyAltered(value);
				}
			}
		}
		if (renderBatches == null)
		{
			renderBatches = GetComponent<MinecraftSchoolRenderBatches>();
		}
		if (renderBatches == null)
		{
			renderBatches = base.gameObject.AddComponent<MinecraftSchoolRenderBatches>();
		}
		renderBatches.Initialize(this);
	}

	public void ExitMode()
	{
		if (!active)
		{
			return;
		}
		active = false;
		if (renderBatches != null)
		{
			renderBatches.Shutdown();
		}
		foreach (Surface value in sources.Values)
		{
			if (value.altered)
			{
				if (value.generated != null)
				{
					value.generated.SetActive(value: false);
				}
				if (value.renderer != null)
				{
					value.renderer.enabled = value.originalRendererEnabled;
				}
				if (value.collider != null)
				{
					value.collider.enabled = value.originalColliderEnabled;
				}
			}
		}
	}

	public bool TryGetTarget(RaycastHit hit, out SectionTarget target)
	{
		target = null;
		if (!active || hit.collider == null)
		{
			return false;
		}
		if (generatedColliders.TryGetValue(hit.collider.GetInstanceID(), out target))
		{
			if (target.surface == null || target.surface.removed.Contains(Index(target.surface, target.column, target.row)))
			{
				return false;
			}
			target = MakeTarget(target.surface, target.column, target.row);
			return true;
		}
		MeshCollider meshCollider = hit.collider as MeshCollider;
		if (meshCollider == null)
		{
			return false;
		}
		Surface surface = Register(meshCollider);
		if (surface == null)
		{
			return false;
		}
		target = TargetAt(surface, hit.point);
		if (target != null)
		{
			return !surface.removed.Contains(Index(surface, target.column, target.row));
		}
		return false;
	}

	public bool BreakTarget(SectionTarget target, out MinecraftItemStack drop)
	{
		drop = null;
		if (!active || target == null || target.surface == null || target.surface.collider == null)
		{
			return false;
		}
		Surface surface = target.surface;
		if (!RemoveCell(surface, target.column, target.row))
		{
			return false;
		}
		foreach (SectionTarget item in PairedTargets(target))
		{
			RemoveCell(item.surface, item.column, item.row);
		}
		drop = new MinecraftItemStack(target.itemId);
		drop.components["school:tile_uv"] = string.Join(",", target.uvRect.x.ToString("R", CultureInfo.InvariantCulture), target.uvRect.y.ToString("R", CultureInfo.InvariantCulture), target.uvRect.z.ToString("R", CultureInfo.InvariantCulture), target.uvRect.w.ToString("R", CultureInfo.InvariantCulture));
		MinecraftBlockCatalog.NormalizeSchoolTile(drop);
		return true;
	}

	public IEnumerable<SectionTarget> CommandTargets()
	{
		if (!active)
		{
			yield break;
		}
		foreach (Surface surface in sources.Values)
		{
			if (surface.collider == null || surface.renderer == null || !surface.transform.gameObject.activeInHierarchy)
			{
				continue;
			}
			int row = 0;
			while (row < surface.rows)
			{
				int num;
				for (int column = 0; column < surface.columns; column = num)
				{
					if (!surface.removed.Contains(Index(surface, column, row)))
					{
						yield return MakeTarget(surface, column, row);
					}
					num = column + 1;
				}
				num = row + 1;
				row = num;
			}
		}
	}

	public static bool CommandTargetPresent(SectionTarget target)
	{
		if (target != null && target.surface != null && target.surface.collider != null)
		{
			return !target.surface.removed.Contains(Index(target.surface, target.column, target.row));
		}
		return false;
	}

	public bool TryGetRemovedTarget(Ray ray, float maxDistance, out SectionTarget target)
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
			if (component == null || !component.IsSelf(raycastHit.collider))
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
		float num = maxDistance;
		foreach (Surface value in sources.Values)
		{
			if (value.removed.Count == 0 || value.collider == null || !value.transform.gameObject.activeInHierarchy)
			{
				continue;
			}
			float num2 = Vector3.Dot(ray.direction, value.normal);
			if (num2 >= -1E-05f)
			{
				continue;
			}
			float num3 = Vector3.Dot(value.transform.TransformPoint(value.corners[0]) - ray.origin, value.normal) / num2;
			if (!(num3 < 0f) && !(num3 > num))
			{
				SectionTarget sectionTarget = TargetAt(value, ray.GetPoint(num3), requireInside: true);
				if (sectionTarget != null && value.removed.Contains(Index(value, sectionTarget.column, sectionTarget.row)))
				{
					target = sectionTarget;
					num = num3;
				}
			}
		}
		return target != null;
	}

	public bool RestoreTarget(SectionTarget target)
	{
		if (!active || target == null || target.surface == null || target.surface.collider == null)
		{
			return false;
		}
		Surface surface = target.surface;
		if (!RestoreCell(surface, target.column, target.row))
		{
			return false;
		}
		foreach (SectionTarget item in PairedTargets(target))
		{
			RestoreCell(item.surface, item.column, item.row);
		}
		return true;
	}

	private IEnumerable<SectionTarget> PairedTargets(SectionTarget target)
	{
		Surface source = target.surface;
		if (!planes.TryGetValue(source.planeKey, out var value))
		{
			yield break;
		}
		foreach (Surface item in value)
		{
			if (item != source && !(item.collider == null) && !(Mathf.Abs(Vector3.Dot(source.normal, item.normal)) < 0.999f) && !(Mathf.Abs(Vector3.Dot(item.transform.TransformPoint(item.corners[0]) - target.cellWorldBounds.center, source.normal)) > 0.01f))
			{
				SectionTarget sectionTarget = TargetAt(item, target.cellWorldBounds.center, requireInside: true);
				if (sectionTarget != null && (sectionTarget.cellWorldBounds.center - target.cellWorldBounds.center).sqrMagnitude < 0.0001f && (sectionTarget.cellWorldBounds.size - target.cellWorldBounds.size).sqrMagnitude < 0.0001f)
				{
					yield return sectionTarget;
				}
			}
		}
	}

	private bool RestoreCell(Surface surface, int column, int row)
	{
		int num = Index(surface, column, row);
		if (!surface.removed.Remove(num))
		{
			return false;
		}
		if (surface.cells.TryGetValue(num, out var value) && value != null)
		{
			value.SetActive(value: true);
		}
		renderBatches?.Invalidate(surface);
		return true;
	}

	public static string SurfaceKind(GameObject surface)
	{
		if (surface == null)
		{
			return null;
		}
		string text = surface.name.ToLowerInvariant();
		switch (text)
		{
		case "wallentrance":
			return "wall";
		default:
			return null;
		case "floor":
		case "wall":
		case "ceiling":
			return text;
		}
	}

	private Surface Register(MeshCollider collider)
	{
		if (collider == null || collider.isTrigger)
		{
			return null;
		}
		int instanceID = collider.GetInstanceID();
		if (sources.TryGetValue(instanceID, out var value))
		{
			return value;
		}
		string text = SurfaceKind(collider.gameObject);
		if (text == null)
		{
			return null;
		}
		MeshRenderer component = collider.GetComponent<MeshRenderer>();
		MeshFilter component2 = collider.GetComponent<MeshFilter>();
		Mesh sharedMesh = collider.sharedMesh;
		if (component == null || component2 == null || sharedMesh == null || component2.sharedMesh != sharedMesh || sharedMesh.vertexCount != 4 || sharedMesh.subMeshCount != 1 || component.sharedMaterial == null)
		{
			return null;
		}
		Vector3[] vertices = sharedMesh.vertices;
		Vector2[] uv = sharedMesh.uv;
		if (uv.Length != 4)
		{
			return null;
		}
		Bounds bounds = sharedMesh.bounds;
		Vector3 size = bounds.size;
		int num = ((!(size.x <= size.y) || !(size.x <= size.z)) ? ((size.y <= size.z) ? 1 : 2) : 0);
		if (size[num] > 0.0001f)
		{
			return null;
		}
		int num2 = ((num == 0) ? 1 : 0);
		int num3 = ((num == 2) ? 1 : 2);
		Surface surface = new Surface
		{
			id = ++nextSurfaceId,
			collider = collider,
			renderer = component,
			source = sharedMesh,
			transform = collider.transform,
			axisU = num2,
			axisV = num3,
			min = bounds.min,
			max = bounds.max,
			kind = text,
			originalColliderEnabled = collider.enabled,
			originalRendererEnabled = component.enabled,
			corners = new Vector3[4],
			uv = new Vector2[4],
			uv2 = new Vector2[4],
			colors = new Color[4]
		};
		Vector2[] uv2 = sharedMesh.uv2;
		Color[] colors = sharedMesh.colors;
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < 4; i++)
		{
			int num4 = ((vertices[i][num2] > bounds.center[num2]) ? 1 : 0) + ((vertices[i][num3] > bounds.center[num3]) ? 2 : 0);
			if (!hashSet.Add(num4))
			{
				return null;
			}
			surface.corners[num4] = vertices[i];
			surface.uv[num4] = uv[i];
			surface.uv2[num4] = ((uv2.Length == 4) ? uv2[i] : uv[i]);
			surface.colors[num4] = ((colors.Length == 4) ? colors[i] : Color.white);
		}
		Vector3 lhs = surface.transform.TransformVector(surface.corners[1] - surface.corners[0]);
		Vector3 rhs = surface.transform.TransformVector(surface.corners[2] - surface.corners[0]);
		if (lhs.magnitude < 0.001f || rhs.magnitude < 0.001f || Mathf.Abs(Vector3.Dot(lhs.normalized, rhs.normalized)) > 0.001f)
		{
			return null;
		}
		surface.worldWidth = lhs.magnitude;
		surface.worldHeight = rhs.magnitude;
		surface.stepU = (surface.stepV = 2.5f);
		bool num5 = Mathf.Abs(Vector3.Dot(lhs.normalized, Vector3.up)) > 0.999f;
		bool flag = Mathf.Abs(Vector3.Dot(rhs.normalized, Vector3.up)) > 0.999f;
		float num6 = (num5 ? surface.worldWidth : (flag ? surface.worldHeight : 0f));
		float num7 = (num5 ? surface.worldHeight : surface.worldWidth);
		bool flag2 = surface.transform.parent != null && surface.transform.parent.name.IndexOf("door", StringComparison.OrdinalIgnoreCase) >= 0;
		surface.isDoorwayFiller = ((text == "wall") & flag2) && Mathf.Abs(num7 - 5f) < 0.01f && Mathf.Abs(num6 - 10f) < 0.01f;
		surface.columns = Mathf.Max(1, Mathf.CeilToInt(surface.worldWidth / surface.stepU - 0.0001f));
		surface.rows = Mathf.Max(1, Mathf.CeilToInt(surface.worldHeight / surface.stepV - 0.0001f));
		int[] triangles = sharedMesh.triangles;
		if (triangles.Length != 6)
		{
			return null;
		}
		Vector3 normalized = Vector3.Cross(vertices[triangles[1]] - vertices[triangles[0]], vertices[triangles[2]] - vertices[triangles[0]]).normalized;
		surface.forwardWinding = Vector3.Dot(normalized, Vector3.Cross(surface.corners[1] - surface.corners[0], surface.corners[2] - surface.corners[0])) > 0f;
		surface.normal = Vector3.Cross(lhs, rhs).normalized * (surface.forwardWinding ? 1 : (-1));
		surface.planeKey = PlaneKey(surface.normal);
		surface.itemId = MinecraftBlockCatalog.RegisterSchoolTile(text, component.sharedMaterial);
		sources.Add(instanceID, surface);
		if (!planes.TryGetValue(surface.planeKey, out var value2))
		{
			value2 = new List<Surface>();
			planes.Add(surface.planeKey, value2);
		}
		value2.Add(surface);
		renderBatches?.Invalidate(surface);
		return surface;
	}

	private static int Index(Surface surface, int column, int row)
	{
		return row * surface.columns + column;
	}

	private SectionTarget TargetAt(Surface surface, Vector3 world, bool requireInside = false)
	{
		Vector3 vector = surface.transform.InverseTransformPoint(world);
		float num = (vector[surface.axisU] - surface.min[surface.axisU]) / (surface.max[surface.axisU] - surface.min[surface.axisU]);
		float num2 = (vector[surface.axisV] - surface.min[surface.axisV]) / (surface.max[surface.axisV] - surface.min[surface.axisV]);
		if (requireInside && (num < -0.0001f || num > 1.0001f || num2 < -0.0001f || num2 > 1.0001f))
		{
			return null;
		}
		int column = Mathf.Clamp(Mathf.FloorToInt(num * surface.worldWidth / surface.stepU), 0, surface.columns - 1);
		int row = Mathf.Clamp(Mathf.FloorToInt(num2 * surface.worldHeight / surface.stepV), 0, surface.rows - 1);
		return MakeTarget(surface, column, row);
	}

	private SectionTarget MakeTarget(Surface surface, int column, int row)
	{
		float num = (float)column * surface.stepU / surface.worldWidth;
		float num2 = Mathf.Min(1f, (float)(column + 1) * surface.stepU / surface.worldWidth);
		float num3 = (float)row * surface.stepV / surface.worldHeight;
		float num4 = Mathf.Min(1f, (float)(row + 1) * surface.stepV / surface.worldHeight);
		Bounds cellWorldBounds = new Bounds(surface.transform.TransformPoint(Point(surface, num, num3)), Vector3.zero);
		cellWorldBounds.Encapsulate(surface.transform.TransformPoint(Point(surface, num2, num3)));
		cellWorldBounds.Encapsulate(surface.transform.TransformPoint(Point(surface, num, num4)));
		cellWorldBounds.Encapsulate(surface.transform.TransformPoint(Point(surface, num2, num4)));
		Vector2 vector = UV(surface.uv, num, num3);
		Vector2 lhs = vector;
		Vector2[] array = new Vector2[3]
		{
			UV(surface.uv, num2, num3),
			UV(surface.uv, num, num4),
			UV(surface.uv, num2, num4)
		};
		foreach (Vector2 rhs in array)
		{
			vector = Vector2.Min(vector, rhs);
			lhs = Vector2.Max(lhs, rhs);
		}
		return new SectionTarget
		{
			surface = surface,
			column = column,
			row = row,
			cellID = surface.id * 65536 + Index(surface, column, row),
			cellWorldBounds = cellWorldBounds,
			normal = surface.normal,
			sourceKind = surface.kind,
			itemId = surface.itemId,
			material = surface.renderer.sharedMaterial,
			uvRect = new Vector4(vector.x, vector.y, lhs.x, lhs.y),
			isDoorwayFiller = surface.isDoorwayFiller,
			worldSize = new Vector2((num2 - num) * surface.worldWidth, (num4 - num3) * surface.worldHeight)
		};
	}

	private bool RemoveCell(Surface surface, int column, int row)
	{
		int num = Index(surface, column, row);
		if (surface.removed.Contains(num))
		{
			return false;
		}
		EnsureGenerated(surface);
		surface.removed.Add(num);
		surface.cells[num].SetActive(value: false);
		renderBatches?.Invalidate(surface);
		return true;
	}

	private void EnsureGenerated(Surface surface)
	{
		if (surface.altered)
		{
			return;
		}
		surface.generated = new GameObject("Minecraft school sections");
		surface.generated.transform.SetParent(surface.transform, worldPositionStays: false);
		for (int i = 0; i < surface.rows; i++)
		{
			for (int j = 0; j < surface.columns; j++)
			{
				SectionTarget value = MakeTarget(surface, j, i);
				GameObject gameObject = new GameObject("Section " + j + "," + i);
				gameObject.layer = surface.collider.gameObject.layer;
				gameObject.transform.SetParent(surface.generated.transform, worldPositionStays: false);
				float u = (float)j * surface.stepU / surface.worldWidth;
				float u2 = Mathf.Min(1f, (float)(j + 1) * surface.stepU / surface.worldWidth);
				float v = (float)i * surface.stepV / surface.worldHeight;
				float v2 = Mathf.Min(1f, (float)(i + 1) * surface.stepV / surface.worldHeight);
				Mesh mesh = new Mesh();
				mesh.name = surface.kind + " section " + j + "," + i;
				Mesh mesh2 = mesh;
				mesh2.vertices = new Vector3[4]
				{
					Point(surface, u, v),
					Point(surface, u2, v),
					Point(surface, u, v2),
					Point(surface, u2, v2)
				};
				mesh2.uv = new Vector2[4]
				{
					UV(surface.uv, u, v),
					UV(surface.uv, u2, v),
					UV(surface.uv, u, v2),
					UV(surface.uv, u2, v2)
				};
				mesh2.uv2 = new Vector2[4]
				{
					UV(surface.uv2, u, v),
					UV(surface.uv2, u2, v),
					UV(surface.uv2, u, v2),
					UV(surface.uv2, u2, v2)
				};
				mesh2.colors = new Color[4]
				{
					ColorAt(surface.colors, u, v),
					ColorAt(surface.colors, u2, v),
					ColorAt(surface.colors, u, v2),
					ColorAt(surface.colors, u2, v2)
				};
				mesh2.triangles = (surface.forwardWinding ? new int[6] { 0, 1, 2, 2, 1, 3 } : new int[6] { 0, 2, 1, 2, 3, 1 });
				mesh2.RecalculateNormals();
				mesh2.RecalculateBounds();
				mesh2.RecalculateTangents();
				generatedMeshes.Add(mesh2);
				gameObject.AddComponent<MeshFilter>().sharedMesh = mesh2;
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterials = surface.renderer.sharedMaterials;
				meshRenderer.shadowCastingMode = surface.renderer.shadowCastingMode;
				meshRenderer.receiveShadows = surface.renderer.receiveShadows;
				meshRenderer.lightProbeUsage = surface.renderer.lightProbeUsage;
				meshRenderer.reflectionProbeUsage = surface.renderer.reflectionProbeUsage;
				meshRenderer.lightmapIndex = surface.renderer.lightmapIndex;
				meshRenderer.lightmapScaleOffset = surface.renderer.lightmapScaleOffset;
				meshRenderer.renderingLayerMask = surface.renderer.renderingLayerMask;
				meshRenderer.sortingLayerID = surface.renderer.sortingLayerID;
				meshRenderer.sortingOrder = surface.renderer.sortingOrder;
				meshRenderer.enabled = surface.originalRendererEnabled;
				MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
				meshCollider.sharedMesh = mesh2;
				meshCollider.sharedMaterial = surface.collider.sharedMaterial;
				meshCollider.enabled = surface.originalColliderEnabled;
				generatedColliders[meshCollider.GetInstanceID()] = value;
				surface.cells[Index(surface, j, i)] = gameObject;
			}
		}
		surface.altered = true;
		ApplyAltered(surface);
	}

	private void ApplyAltered(Surface surface)
	{
		surface.renderer.enabled = false;
		surface.collider.enabled = false;
		if (surface.generated != null)
		{
			surface.generated.SetActive(value: true);
		}
		foreach (KeyValuePair<int, GameObject> cell in surface.cells)
		{
			if (cell.Value != null)
			{
				cell.Value.SetActive(!surface.removed.Contains(cell.Key));
				cell.Value.GetComponent<Renderer>().enabled = surface.originalRendererEnabled;
				cell.Value.GetComponent<Collider>().enabled = surface.originalColliderEnabled;
			}
		}
	}

	private static Vector3 Point(Surface surface, float u, float v)
	{
		return Vector3.LerpUnclamped(Vector3.LerpUnclamped(surface.corners[0], surface.corners[1], u), Vector3.LerpUnclamped(surface.corners[2], surface.corners[3], u), v);
	}

	private static Vector2 UV(Vector2[] corners, float u, float v)
	{
		return Vector2.LerpUnclamped(Vector2.LerpUnclamped(corners[0], corners[1], u), Vector2.LerpUnclamped(corners[2], corners[3], u), v);
	}

	private static Color ColorAt(Color[] corners, float u, float v)
	{
		return Color.LerpUnclamped(Color.LerpUnclamped(corners[0], corners[1], u), Color.LerpUnclamped(corners[2], corners[3], u), v);
	}

	private static string PlaneKey(Vector3 normal)
	{
		int index = ((!(Mathf.Abs(normal.x) > Mathf.Abs(normal.y))) ? ((Mathf.Abs(normal.y) > Mathf.Abs(normal.z)) ? 1 : 2) : ((!(Mathf.Abs(normal.x) > Mathf.Abs(normal.z))) ? 2 : 0));
		if (normal[index] < 0f)
		{
			normal = -normal;
		}
		return Mathf.RoundToInt(normal.x * 1000f) + ":" + Mathf.RoundToInt(normal.y * 1000f) + ":" + Mathf.RoundToInt(normal.z * 1000f);
	}

	private void OnDestroy()
	{
		ExitMode();
		foreach (Surface value in sources.Values)
		{
			if (value.generated != null)
			{
				UnityEngine.Object.Destroy(value.generated);
			}
		}
		foreach (Mesh generatedMesh in generatedMeshes)
		{
			if (generatedMesh != null)
			{
				UnityEngine.Object.Destroy(generatedMesh);
			}
		}
	}
}
