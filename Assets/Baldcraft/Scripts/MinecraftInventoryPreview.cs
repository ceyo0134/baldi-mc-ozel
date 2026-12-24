using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftInventoryPreview : IDisposable
{
	private sealed class RendererLink
	{
		public MeshRenderer source;

		public MeshRenderer copy;

		public MeshFilter sourceFilter;

		public MeshFilter copyFilter;

		public Material[] originals;

		public Material[] copies;
	}

	private GameObject root;

	private Transform model;

	private Camera camera;

	private RenderTexture target;

	private readonly List<KeyValuePair<Transform, Transform>> transforms = new List<KeyValuePair<Transform, Transform>>();

	private readonly List<RendererLink> renderers = new List<RendererLink>();

	private readonly Dictionary<Material, Material> previewMaterials = new Dictionary<Material, Material>();

	private int version = -1;

	private Transform sourceModel;

	private Transform previewHead;

	private float lastRender = -1f;

	public int BuildCount { get; private set; }

	public int RenderCount { get; private set; }

	public double LastRenderMilliseconds { get; private set; }

	public Texture Render(MinecraftEquipmentView equipment, Vector2 look, bool force = false)
	{
		if (equipment == null)
		{
			return null;
		}
		equipment.Refresh();
		Transform transform = equipment.Model;
		if (transform == null)
		{
			return null;
		}
		if (root == null || sourceModel != transform)
		{
			Build(transform);
		}
		bool flag = version != equipment.VisualVersion;
		if (!force && !flag && Time.unscaledTime - lastRender < 1f / 30f)
		{
			return target;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		version = equipment.VisualVersion;
		foreach (KeyValuePair<Transform, Transform> transform2 in transforms)
		{
			if (!(transform2.Value == null))
			{
				if (transform2.Key == null)
				{
					transform2.Value.gameObject.SetActive(value: false);
					continue;
				}
				transform2.Value.localPosition = transform2.Key.localPosition;
				transform2.Value.localRotation = transform2.Key.localRotation;
				transform2.Value.localScale = transform2.Key.localScale;
				transform2.Value.gameObject.SetActive(transform2.Key == transform || transform2.Key.gameObject.activeSelf);
			}
		}
		foreach (RendererLink renderer in renderers)
		{
			if (renderer.copy == null)
			{
				continue;
			}
			MeshFilter sourceFilter = renderer.sourceFilter;
			MeshFilter copyFilter = renderer.copyFilter;
			Mesh mesh = ((sourceFilter != null) ? sourceFilter.sharedMesh : null);
			if (copyFilter != null)
			{
				copyFilter.sharedMesh = mesh;
			}
			renderer.copy.enabled = renderer.source != null && renderer.source.enabled && mesh != null && copyFilter != null && renderer.copy.gameObject.activeInHierarchy;
			if (!renderer.copy.enabled || (!flag && renderer.originals != null))
			{
				continue;
			}
			Material[] sharedMaterials = renderer.source.sharedMaterials;
			Material[] array = new Material[sharedMaterials.Length];
			bool flag2 = mesh.HasVertexAttribute(VertexAttribute.Color);
			for (int i = 0; i < array.Length; i++)
			{
				Material material = sharedMaterials[i];
				if (!(material == null))
				{
					if (!previewMaterials.TryGetValue(material, out var value))
					{
						Shader shader = ((material.shader != null && material.shader.name.StartsWith("Minecraft/SourceBlock")) ? material.shader : Resources.Load<Shader>(flag2 ? "MinecraftBlock" : "MinecraftHeldItem"));
						value = new Material((shader != null) ? shader : Shader.Find("Sprites/Default"))
						{
							hideFlags = HideFlags.HideAndDontSave
						};
						previewMaterials[material] = value;
					}
					array[i] = value;
				}
			}
			renderer.originals = sharedMaterials;
			renderer.copies = array;
			renderer.copy.sharedMaterials = array;
		}
		foreach (KeyValuePair<Material, Material> previewMaterial in previewMaterials)
		{
			if (!(previewMaterial.Key == null) && !(previewMaterial.Value == null))
			{
				previewMaterial.Value.mainTexture = previewMaterial.Key.mainTexture;
				previewMaterial.Value.mainTextureScale = previewMaterial.Key.mainTextureScale;
				previewMaterial.Value.mainTextureOffset = previewMaterial.Key.mainTextureOffset;
				previewMaterial.Value.color = (previewMaterial.Key.HasProperty("_Color") ? previewMaterial.Key.color : Color.white);
			}
		}
		model.localPosition = Vector3.zero;
		model.localScale = Vector3.one;
		float num = Mathf.Atan(look.x / 40f);
		float num2 = Mathf.Atan(look.y / 40f);
		model.localRotation = Quaternion.AngleAxis(num2 * 20f, Vector3.right) * Quaternion.AngleAxis(180f + num * 20f, Vector3.up);
		if (previewHead != null)
		{
			previewHead.localRotation = Quaternion.AngleAxis(num * 20f, Vector3.up) * Quaternion.AngleAxis((0f - num2) * 20f, Vector3.right);
		}
		camera.Render();
		int renderCount = RenderCount + 1;
		RenderCount = renderCount;
		lastRender = Time.unscaledTime;
		LastRenderMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
		return target;
	}

	private void Build(Transform source)
	{
		Dispose();
		sourceModel = source;
		int buildCount = BuildCount + 1;
		BuildCount = buildCount;
		root = new GameObject("Minecraft inventory preview")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		root.transform.position = Vector3.one * 20000f;
		model = CloneVisual(source, root.transform);
		previewHead = model.Find("Head");
		GameObject gameObject = new GameObject("Preview camera")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		camera = gameObject.AddComponent<Camera>();
		camera.enabled = false;
		camera.orthographic = true;
		camera.orthographicSize = 1.06f;
		camera.nearClipPlane = 0.01f;
		camera.farClipPlane = 8f;
		camera.transform.localPosition = new Vector3(0f, 1f, -3f);
		camera.cullingMask = int.MinValue;
		camera.clearFlags = CameraClearFlags.Color;
		camera.backgroundColor = Color.clear;
		target = new RenderTexture(204, 280, 16, RenderTextureFormat.ARGB32)
		{
			name = "Minecraft inventory preview",
			filterMode = FilterMode.Point
		};
		camera.targetTexture = target;
	}

	private Transform CloneVisual(Transform source, Transform parent)
	{
		GameObject gameObject = new GameObject(source.name)
		{
			hideFlags = HideFlags.HideAndDontSave,
			layer = 31
		};
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		transforms.Add(new KeyValuePair<Transform, Transform>(source, gameObject.transform));
		MeshFilter component = source.GetComponent<MeshFilter>();
		MeshRenderer component2 = source.GetComponent<MeshRenderer>();
		if (component != null && component2 != null)
		{
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			meshFilter.sharedMesh = component.sharedMesh;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterials = component2.sharedMaterials;
			renderers.Add(new RendererLink
			{
				source = component2,
				copy = meshRenderer,
				sourceFilter = component,
				copyFilter = meshFilter
			});
		}
		foreach (Transform item in source)
		{
			CloneVisual(item, gameObject.transform);
		}
		return gameObject.transform;
	}

	public void Dispose()
	{
		if (camera != null)
		{
			camera.targetTexture = null;
		}
		if (target != null)
		{
			target.Release();
			UnityEngine.Object.DestroyImmediate(target);
		}
		if (root != null)
		{
			UnityEngine.Object.DestroyImmediate(root);
		}
		foreach (Material value in previewMaterials.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.DestroyImmediate(value);
			}
		}
		previewMaterials.Clear();
		target = null;
		root = null;
		sourceModel = null;
		previewHead = null;
		version = -1;
		lastRender = -1f;
		transforms.Clear();
		renderers.Clear();
	}
}
