using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(1200)]
[DisallowMultipleComponent]
public sealed class MinecraftSchoolRenderBatches : MonoBehaviour
{
	private sealed class Source
	{
		public MinecraftSchoolTiles.Surface surface;

		public Matrix4x4 matrix;

		public State state;

		public Batch batch;

		public bool released;

		public bool visible;

		public bool checkState;

		public bool mirrored;

		public readonly Dictionary<Renderer, bool> hidden = new Dictionary<Renderer, bool>();
	}

	private struct State : IEquatable<State>
	{
		public Material material;

		public int layer;

		public int lightmap;

		public int realtimeLightmap;

		public int sortingLayer;

		public int sortingOrder;

		public uint renderingLayer;

		public ShadowCastingMode shadows;

		public LightProbeUsage probes;

		public ReflectionProbeUsage reflections;

		public MotionVectorGenerationMode motion;

		public bool receiveShadows;

		public bool dynamicOcclusion;

		public Transform probeAnchor;

		public GameObject proxy;

		public Vector4 lightmapST;

		public Vector4 realtimeST;

		public bool Equals(State b)
		{
			if (material == b.material && layer == b.layer && lightmap == b.lightmap && realtimeLightmap == b.realtimeLightmap && sortingLayer == b.sortingLayer && sortingOrder == b.sortingOrder && renderingLayer == b.renderingLayer && shadows == b.shadows && probes == b.probes && reflections == b.reflections && motion == b.motion && receiveShadows == b.receiveShadows && dynamicOcclusion == b.dynamicOcclusion && probeAnchor == b.probeAnchor && proxy == b.proxy && lightmapST == b.lightmapST)
			{
				return realtimeST == b.realtimeST;
			}
			return false;
		}
	}

	private struct Key : IEquatable<Key>
	{
		public Vector3Int chunk;

		public State state;

		public bool Equals(Key other)
		{
			State state = this.state;
			State b = other.state;
			state.lightmapST = (b.lightmapST = default(Vector4));
			state.realtimeST = (b.realtimeST = default(Vector4));
			if (chunk == other.chunk)
			{
				return state.Equals(b);
			}
			return false;
		}

		public override bool Equals(object value)
		{
			if (value is Key)
			{
				return Equals((Key)value);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)(((((((((((((((((uint)(((((((((((((chunk.GetHashCode() * 397) ^ ((state.material != null) ? state.material.GetInstanceID() : 0)) * 397) ^ state.layer) * 397) ^ state.lightmap) * 397) ^ state.realtimeLightmap) * 397) ^ state.sortingLayer) * 397) ^ state.sortingOrder) * 397) ^ state.renderingLayer) * 397) ^ (uint)state.shadows) * 397) ^ (uint)state.probes) * 397) ^ (uint)state.reflections) * 397) ^ (uint)state.motion) * 397) ^ (uint)(state.receiveShadows ? 1 : 0)) * 397) ^ (uint)(state.dynamicOcclusion ? 1 : 0)) * 397) ^ (uint)((state.probeAnchor != null) ? state.probeAnchor.GetInstanceID() : 0)) * 397) ^ ((state.proxy != null) ? state.proxy.GetInstanceID() : 0);
		}
	}

	private sealed class Batch
	{
		public Key key;

		public GameObject gameObject;

		public MeshRenderer renderer;

		public Mesh mesh;

		public readonly List<Source> sources = new List<Source>();
	}

	[Serializable]
	private sealed class Analysis
	{
		public string scene;

		public int schoolSurfaces;

		public int batchableSurfaces;

		public int independentSurfaces;

		public int spatialBatches;
	}

	private const float ChunkSize = 40f;

	private GameObject root;

	private bool active;

	private bool flushing;

	private int lastScanFrame = -1;

	private readonly List<Source> sources = new List<Source>();

	private readonly Dictionary<MinecraftSchoolTiles.Surface, Source> indexed = new Dictionary<MinecraftSchoolTiles.Surface, Source>();

	private readonly Dictionary<Key, Batch> batches = new Dictionary<Key, Batch>();

	private readonly HashSet<Batch> dirty = new HashSet<Batch>();

	private readonly List<Batch> rebuild = new List<Batch>();

	private readonly List<Vector3> vertices = new List<Vector3>();

	private readonly List<Vector3> normals = new List<Vector3>();

	private readonly List<Vector2> uv = new List<Vector2>();

	private readonly List<Vector2> uv2 = new List<Vector2>();

	private readonly List<Color> colors = new List<Color>();

	private readonly List<int> triangles = new List<int>();

	public int SourceCount
	{
		get
		{
			int num = 0;
			foreach (Source source in sources)
			{
				if (!source.released)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int BatchCount
	{
		get
		{
			int num = 0;
			foreach (Batch value in batches.Values)
			{
				if (value.renderer != null && value.renderer.enabled)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int LastRebuiltBatchCount { get; private set; }

	public static string AnalyzeScene()
	{
		Analysis analysis = new Analysis
		{
			scene = SceneManager.GetActiveScene().path
		};
		HashSet<Key> hashSet = new HashSet<Key>();
		MeshRenderer[] array = UnityEngine.Object.FindObjectsOfType<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer meshRenderer in array)
		{
			if (meshRenderer.gameObject.scene != SceneManager.GetActiveScene() || MinecraftSchoolTiles.SurfaceKind(meshRenderer.gameObject) == null)
			{
				continue;
			}
			MeshCollider component = meshRenderer.GetComponent<MeshCollider>();
			MeshFilter component2 = meshRenderer.GetComponent<MeshFilter>();
			if (!(component == null) && !component.isTrigger && !(component2 == null) && !(component.sharedMesh == null) && !(component2.sharedMesh != component.sharedMesh) && component.sharedMesh.vertexCount == 4 && component.sharedMesh.subMeshCount == 1)
			{
				analysis.schoolSurfaces++;
				if (!Eligible(new MinecraftSchoolTiles.Surface
				{
					transform = meshRenderer.transform,
					renderer = meshRenderer,
					source = component.sharedMesh
				}))
				{
					analysis.independentSurfaces++;
					continue;
				}
				analysis.batchableSurfaces++;
				Vector3 vector = meshRenderer.transform.TransformPoint(component.sharedMesh.bounds.center);
				hashSet.Add(new Key
				{
					state = Capture(meshRenderer),
					chunk = new Vector3Int(Mathf.FloorToInt(vector.x / 40f), Mathf.FloorToInt(vector.y / 40f), Mathf.FloorToInt(vector.z / 40f))
				});
			}
		}
		analysis.spatialBatches = hashSet.Count;
		return JsonUtility.ToJson(analysis, prettyPrint: true);
	}

	public void Initialize(MinecraftSchoolTiles tiles)
	{
		Shutdown();
		if (tiles == null)
		{
			return;
		}
		active = true;
		try
		{
			root = new GameObject("Minecraft school render batches");
			if (tiles.gameObject.scene.IsValid())
			{
				SceneManager.MoveGameObjectToScene(root, tiles.gameObject.scene);
			}
			foreach (MinecraftSchoolTiles.Surface renderSurface in tiles.RenderSurfaces)
			{
				Track(renderSurface);
			}
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(BeforeCamera));
			Flush();
		}
		catch (Exception ex)
		{
			Shutdown();
			Debug.LogWarning("School mesh batching kept the original renderers: " + ex.Message, this);
		}
	}

	internal void Invalidate(MinecraftSchoolTiles.Surface surface)
	{
		if (active && surface != null)
		{
			if (!indexed.TryGetValue(surface, out var value))
			{
				Track(surface);
			}
			else if (!value.released && value.batch != null)
			{
				value.checkState = true;
				dirty.Add(value.batch);
			}
		}
	}

	private void Track(MinecraftSchoolTiles.Surface surface)
	{
		if (surface != null && !indexed.ContainsKey(surface) && Eligible(surface))
		{
			Matrix4x4 localToWorldMatrix = surface.transform.localToWorldMatrix;
			Source source = new Source
			{
				surface = surface,
				matrix = localToWorldMatrix,
				mirrored = (localToWorldMatrix.determinant < 0f),
				state = Capture(surface.renderer),
				checkState = true
			};
			indexed.Add(surface, source);
			sources.Add(source);
			Attach(source);
		}
	}

	private static bool Eligible(MinecraftSchoolTiles.Surface surface)
	{
		if (surface.transform == null || surface.renderer == null || surface.source == null || surface.source.vertexCount != 4)
		{
			return false;
		}
		if (Mathf.Abs(surface.transform.localToWorldMatrix.determinant) < 1E-08f || surface.renderer.additionalVertexStreams != null)
		{
			return false;
		}
		if (surface.transform.GetComponentInParent<EntranceScript>() != null || surface.transform.GetComponentInParent<Animator>() != null || surface.transform.GetComponentInParent<Rigidbody>() != null)
		{
			return false;
		}
		MinecraftSchoolBackface component = surface.transform.GetComponent<MinecraftSchoolBackface>();
		if (component != null && component.source != null && component.source.GetComponentInParent<EntranceScript>() != null)
		{
			return false;
		}
		Material sharedMaterial = surface.renderer.sharedMaterial;
		if (sharedMaterial == null || sharedMaterial.renderQueue >= 2500 || surface.renderer.forceRenderingOff)
		{
			return false;
		}
		return !HasRealtimeLightmap(surface.renderer);
	}

	private static bool HasRealtimeLightmap(Renderer renderer)
	{
		int realtimeLightmapIndex = renderer.realtimeLightmapIndex;
		if (realtimeLightmapIndex >= 0)
		{
			return realtimeLightmapIndex < 65534;
		}
		return false;
	}

	private static State Capture(MeshRenderer renderer)
	{
		State result = default(State);
		result.material = renderer.sharedMaterial;
		result.layer = renderer.gameObject.layer;
		result.lightmap = renderer.lightmapIndex;
		result.realtimeLightmap = renderer.realtimeLightmapIndex;
		result.lightmapST = renderer.lightmapScaleOffset;
		result.realtimeST = renderer.realtimeLightmapScaleOffset;
		result.shadows = renderer.shadowCastingMode;
		result.receiveShadows = renderer.receiveShadows;
		result.probes = renderer.lightProbeUsage;
		result.reflections = renderer.reflectionProbeUsage;
		result.probeAnchor = renderer.probeAnchor;
		result.proxy = renderer.lightProbeProxyVolumeOverride;
		result.dynamicOcclusion = renderer.allowOcclusionWhenDynamic;
		result.motion = renderer.motionVectorGenerationMode;
		result.renderingLayer = renderer.renderingLayerMask;
		result.sortingLayer = renderer.sortingLayerID;
		result.sortingOrder = renderer.sortingOrder;
		return result;
	}

	private void Attach(Source source)
	{
		Vector3 vector = source.surface.transform.TransformPoint(source.surface.source.bounds.center);
		Key key = default(Key);
		key.chunk = new Vector3Int(Mathf.FloorToInt(vector.x / 40f), Mathf.FloorToInt(vector.y / 40f), Mathf.FloorToInt(vector.z / 40f));
		key.state = source.state;
		Key key2 = key;
		if (!batches.TryGetValue(key2, out var value))
		{
			value = new Batch
			{
				key = key2
			};
			batches.Add(key2, value);
		}
		source.batch = value;
		value.sources.Add(source);
		dirty.Add(value);
	}

	private static bool Visible(MinecraftSchoolTiles.Surface surface)
	{
		if (surface.transform == null || surface.renderer == null || !surface.transform.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (!surface.altered)
		{
			return surface.renderer.enabled;
		}
		if (surface.generated == null || !surface.generated.activeInHierarchy)
		{
			return false;
		}
		foreach (KeyValuePair<int, GameObject> cell in surface.cells)
		{
			if (cell.Value != null && cell.Value.activeInHierarchy && cell.Value.TryGetComponent<Renderer>(out var component) && component.enabled)
			{
				return true;
			}
		}
		return false;
	}

	private void BeforeCamera(Camera camera)
	{
		if (active)
		{
			Flush();
		}
	}

	private void LateUpdate()
	{
		if (active)
		{
			Flush();
		}
	}

	public void Flush()
	{
		if (!active || flushing)
		{
			return;
		}
		flushing = true;
		try
		{
			bool flag = lastScanFrame != Time.frameCount;
			lastScanFrame = Time.frameCount;
			foreach (Source source in sources)
			{
				if (source.released || (!flag && !source.checkState))
				{
					continue;
				}
				MinecraftSchoolTiles.Surface surface = source.surface;
				if (surface.transform == null || surface.renderer == null || surface.source == null || !SameMatrix(source.matrix, surface.transform.localToWorldMatrix))
				{
					Release(source);
					continue;
				}
				if (source.checkState || ((Time.frameCount + surface.id) & 0xF) == 0)
				{
					State state = Capture(surface.renderer);
					if (state.material == null || state.material.renderQueue >= 2500 || HasRealtimeLightmap(surface.renderer))
					{
						Release(source);
						continue;
					}
					if (!source.state.Equals(state))
					{
						if (source.batch != null)
						{
							source.batch.sources.Remove(source);
							dirty.Add(source.batch);
						}
						source.state = state;
						Attach(source);
					}
				}
				source.checkState = false;
				bool flag2 = Visible(surface);
				if (source.visible != flag2)
				{
					source.visible = flag2;
					dirty.Add(source.batch);
				}
			}
			rebuild.Clear();
			foreach (Batch item in dirty)
			{
				rebuild.Add(item);
			}
			dirty.Clear();
			if (rebuild.Count > 0)
			{
				LastRebuiltBatchCount = rebuild.Count;
			}
			foreach (Batch item2 in rebuild)
			{
				Rebuild(item2);
			}
		}
		catch (Exception ex)
		{
			Shutdown();
			Debug.LogWarning("School mesh batching kept the original renderers: " + ex.Message, this);
		}
		finally
		{
			flushing = false;
		}
	}

	private static bool SameMatrix(Matrix4x4 a, Matrix4x4 b)
	{
		for (int i = 0; i < 16; i++)
		{
			if (Mathf.Abs(a[i] - b[i]) > 1E-05f)
			{
				return false;
			}
		}
		return true;
	}

	private void Release(Source source)
	{
		source.released = true;
		Restore(source);
		if (source.batch != null)
		{
			source.batch.sources.Remove(source);
			dirty.Add(source.batch);
		}
	}

	private void Rebuild(Batch batch)
	{
		vertices.Clear();
		normals.Clear();
		uv.Clear();
		uv2.Clear();
		colors.Clear();
		triangles.Clear();
		Vector3 vector = (Vector3)batch.key.chunk * 40f;
		foreach (Source source in batch.sources)
		{
			if (source.released)
			{
				continue;
			}
			Hide(source, source.surface.renderer);
			foreach (GameObject value2 in source.surface.cells.Values)
			{
				if (value2 != null && value2.TryGetComponent<Renderer>(out var component))
				{
					Hide(source, component);
				}
			}
			if (!source.visible)
			{
				continue;
			}
			MinecraftSchoolTiles.Surface surface = source.surface;
			if (!surface.altered)
			{
				AddQuad(source, vector, 0f, 0f, 1f, 1f);
				continue;
			}
			for (int i = 0; i < surface.rows; i++)
			{
				for (int j = 0; j < surface.columns; j++)
				{
					int num = i * surface.columns + j;
					if (!surface.removed.Contains(num) && surface.cells.TryGetValue(num, out var value) && !(value == null) && value.activeInHierarchy && value.TryGetComponent<Renderer>(out var component2) && component2.enabled)
					{
						float u = (float)j * surface.stepU / surface.worldWidth;
						float u2 = Mathf.Min(1f, (float)(j + 1) * surface.stepU / surface.worldWidth);
						float v = (float)i * surface.stepV / surface.worldHeight;
						float v2 = Mathf.Min(1f, (float)(i + 1) * surface.stepV / surface.worldHeight);
						AddQuad(source, vector, u, v, u2, v2);
					}
				}
			}
		}
		if (vertices.Count == 0)
		{
			if (batch.renderer != null)
			{
				batch.renderer.enabled = false;
			}
			return;
		}
		if (batch.gameObject == null)
		{
			Vector3Int chunk = batch.key.chunk;
			batch.gameObject = new GameObject("School mesh " + chunk.ToString(), typeof(MeshFilter), typeof(MeshRenderer));
			batch.gameObject.transform.SetParent(root.transform, worldPositionStays: false);
			batch.gameObject.transform.position = vector;
			batch.renderer = batch.gameObject.GetComponent<MeshRenderer>();
			batch.mesh = new Mesh
			{
				name = batch.gameObject.name
			};
			batch.mesh.MarkDynamic();
			batch.gameObject.GetComponent<MeshFilter>().sharedMesh = batch.mesh;
		}
		Mesh mesh = batch.mesh;
		mesh.Clear();
		mesh.indexFormat = ((vertices.Count > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16);
		mesh.SetVertices(vertices);
		mesh.SetNormals(normals);
		mesh.SetUVs(0, uv);
		mesh.SetUVs(1, uv2);
		mesh.SetColors(colors);
		mesh.SetTriangles(triangles, 0);
		mesh.RecalculateBounds();
		mesh.RecalculateTangents();
		State state = batch.key.state;
		MeshRenderer renderer = batch.renderer;
		batch.gameObject.layer = state.layer;
		renderer.sharedMaterial = state.material;
		renderer.lightmapIndex = state.lightmap;
		renderer.lightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
		renderer.realtimeLightmapIndex = state.realtimeLightmap;
		renderer.realtimeLightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
		renderer.shadowCastingMode = state.shadows;
		renderer.receiveShadows = state.receiveShadows;
		renderer.lightProbeUsage = state.probes;
		renderer.reflectionProbeUsage = state.reflections;
		renderer.probeAnchor = state.probeAnchor;
		renderer.lightProbeProxyVolumeOverride = state.proxy;
		renderer.allowOcclusionWhenDynamic = state.dynamicOcclusion;
		renderer.motionVectorGenerationMode = state.motion;
		renderer.renderingLayerMask = state.renderingLayer;
		renderer.sortingLayerID = state.sortingLayer;
		renderer.sortingOrder = state.sortingOrder;
		renderer.enabled = true;
	}

	private void AddQuad(Source source, Vector3 origin, float u0, float v0, float u1, float v1)
	{
		MinecraftSchoolTiles.Surface surface = source.surface;
		int count = vertices.Count;
		AddVertex(source, origin, u0, v0);
		AddVertex(source, origin, u1, v0);
		AddVertex(source, origin, u0, v1);
		AddVertex(source, origin, u1, v1);
		bool flag = surface.forwardWinding != source.mirrored;
		Vector3 vector = Vector3.Cross(vertices[count + 1] - vertices[count], vertices[count + 2] - vertices[count]).normalized;
		if (!flag)
		{
			vector = -vector;
		}
		for (int i = 0; i < 4; i++)
		{
			normals.Add(vector);
		}
		if (flag)
		{
			triangles.Add(count);
			triangles.Add(count + 1);
			triangles.Add(count + 2);
			triangles.Add(count + 2);
			triangles.Add(count + 1);
			triangles.Add(count + 3);
		}
		else
		{
			triangles.Add(count);
			triangles.Add(count + 2);
			triangles.Add(count + 1);
			triangles.Add(count + 2);
			triangles.Add(count + 3);
			triangles.Add(count + 1);
		}
	}

	private void AddVertex(Source source, Vector3 origin, float u, float v)
	{
		MinecraftSchoolTiles.Surface surface = source.surface;
		Vector3 point = Vector3.LerpUnclamped(Vector3.LerpUnclamped(surface.corners[0], surface.corners[1], u), Vector3.LerpUnclamped(surface.corners[2], surface.corners[3], u), v);
		vertices.Add(source.matrix.MultiplyPoint3x4(point) - origin);
		uv.Add(Interpolate(surface.uv, u, v));
		Vector2 vector = Interpolate(surface.uv2, u, v);
		Vector4 lightmapST = source.state.lightmapST;
		uv2.Add(new Vector2(vector.x * lightmapST.x + lightmapST.z, vector.y * lightmapST.y + lightmapST.w));
		colors.Add(Color.LerpUnclamped(Color.LerpUnclamped(surface.colors[0], surface.colors[1], u), Color.LerpUnclamped(surface.colors[2], surface.colors[3], u), v));
	}

	private static Vector2 Interpolate(Vector2[] points, float u, float v)
	{
		return Vector2.LerpUnclamped(Vector2.LerpUnclamped(points[0], points[1], u), Vector2.LerpUnclamped(points[2], points[3], u), v);
	}

	private static void Hide(Source source, Renderer renderer)
	{
		if (!(renderer == null))
		{
			if (!source.hidden.ContainsKey(renderer))
			{
				source.hidden.Add(renderer, renderer.forceRenderingOff);
			}
			renderer.forceRenderingOff = true;
		}
	}

	private static void Restore(Source source)
	{
		foreach (KeyValuePair<Renderer, bool> item in source.hidden)
		{
			if (item.Key != null)
			{
				item.Key.forceRenderingOff = item.Value;
			}
		}
		source.hidden.Clear();
	}

	public void Shutdown()
	{
		active = false;
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(BeforeCamera));
		if (root != null)
		{
			root.SetActive(value: false);
		}
		foreach (Source source in sources)
		{
			Restore(source);
		}
		foreach (Batch value in batches.Values)
		{
			if (value.mesh != null)
			{
				UnityEngine.Object.Destroy(value.mesh);
			}
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
		root = null;
		sources.Clear();
		indexed.Clear();
		batches.Clear();
		dirty.Clear();
		rebuild.Clear();
		LastRebuiltBatchCount = 0;
		lastScanFrame = -1;
	}

	private void OnDisable()
	{
		Shutdown();
	}

	private void OnDestroy()
	{
		Shutdown();
	}
}
