using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftDroppedItemVisuals : IDisposable
{
	[Serializable]
	private sealed class Entry
	{
		public string id;

		public string model;

		public string texture;

		public int seed;

		public float[] ground;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Entry[] entries;
	}

	private sealed class JavaRandom
	{
		private long value;

		public JavaRandom(int seed)
		{
			value = (seed ^ 0x5DEECE66DL) & 0xFFFFFFFFFFFFL;
		}

		public float NextFloat()
		{
			value = (value * 25214903917L + 11) & 0xFFFFFFFFFFFFL;
			return (float)(value >> 24) / 16777216f;
		}
	}

	private static Dictionary<string, Entry> entries;

	private readonly Transform root;

	private readonly List<GameObject> copies = new List<GameObject>();

	private Mesh mesh;

	private Material ownMaterial;

	private Material[] materials;

	private Bounds modelBounds;

	private int visibleCount = -1;

	private int seed;

	private readonly MinecraftItemStack sourceStack;

	private bool schoolTile;

	private float nextRetry;

	public MinecraftDroppedItemVisuals(Transform parent, MinecraftItemStack stack, float units)
	{
		root = new GameObject("Ground item models").transform;
		root.SetParent(parent, worldPositionStays: false);
		root.localScale = Vector3.one * units;
		sourceStack = stack.Clone();
		if (!Build(sourceStack))
		{
			root.gameObject.SetActive(value: false);
		}
	}

	private bool Build(MinecraftItemStack stack)
	{
		Entry entry = Get(stack.id);
		seed = (entry?.seed ?? 187) + stack.damage;
		schoolTile = MinecraftBlockCatalog.Get(stack.id)?.blockClass == "SchoolTile";
		if (schoolTile && (!MinecraftBlockCatalog.TryGetCustomMaterial(stack.id, out var material) || material == null || material.mainTexture == null))
		{
			return false;
		}
		MinecraftBlockModels.Geometry geometry = MinecraftBlockItemVisuals.Geometry(stack);
		if (schoolTile && geometry != null && !MaterialsReady(geometry.materials))
		{
			MinecraftBlockItemVisuals.Invalidate(stack.id);
			geometry = MinecraftBlockItemVisuals.Geometry(stack);
		}
		if (schoolTile && (geometry == null || !MaterialsReady(geometry.materials)))
		{
			return false;
		}
		bool flag = geometry != null;
		bool flag2 = !flag && stack.Definition != null && stack.Definition.shield;
		if (flag)
		{
			mesh = UnityEngine.Object.Instantiate(geometry.mesh);
			materials = geometry.materials;
		}
		else
		{
			string modelId = ((entry != null) ? entry.model : stack.Definition?.modelId);
			Texture texture = (flag2 ? MinecraftItemTintTextures.ShieldTexture(stack) : MinecraftItemTintTextures.Texture(stack, modelId));
			if (texture == null && entry != null && !string.IsNullOrEmpty(entry.texture))
			{
				texture = Resources.Load<Texture2D>("MinecraftItems/" + entry.texture);
			}
			if (texture == null)
			{
				texture = MinecraftItemRegistry.WorldSprite(stack);
			}
			if (texture == null)
			{
				return false;
			}
			mesh = (flag2 ? UnityEngine.Object.Instantiate(MinecraftSpecialItemModels.ShieldMesh) : MinecraftHeldItemView.BuildMesh(texture as Texture2D));
			ownMaterial = new Material(Resources.Load<Shader>("MinecraftHeldItem") ?? Shader.Find("Sprites/Default"))
			{
				mainTexture = texture
			};
			materials = new Material[1] { ownMaterial };
		}
		mesh.name = "Minecraft ground item " + stack.id;
		float[] array = entry?.ground;
		if (array == null || array.Length != 9)
		{
			array = ((!flag) ? new float[9] { 0f, 0f, 0f, 0f, 0.125f, 0f, 0.5f, 0.5f, 0.5f } : new float[9] { 0f, 0f, 0f, 0f, 0.1875f, 0f, 0.25f, 0.25f, 0.25f });
		}
		Matrix4x4 matrix4x = Matrix4x4.Translate(new Vector3(array[3], array[4], array[5])) * Matrix4x4.Rotate(Quaternion.AngleAxis(array[0], Vector3.right) * Quaternion.AngleAxis(array[1], Vector3.up) * Quaternion.AngleAxis(array[2], Vector3.forward)) * Matrix4x4.Scale(new Vector3(array[6], array[7], array[8]));
		if (flag)
		{
			matrix4x *= Matrix4x4.Translate(-Vector3.one * 0.5f);
		}
		Vector3[] vertices = mesh.vertices;
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] = matrix4x.MultiplyPoint3x4(vertices[i]);
		}
		mesh.vertices = vertices;
		if (flag)
		{
			MinecraftBlockModels.ConvertSourceItemToWorld(mesh);
		}
		else
		{
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();
		}
		modelBounds = mesh.bounds;
		SetCount(stack.count);
		return true;
	}

	private static Entry Get(string id)
	{
		if (entries == null)
		{
			entries = new Dictionary<string, Entry>();
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/dropped_items26_3");
			if (textAsset != null)
			{
				Entry[] array = JsonUtility.FromJson<Catalog>(textAsset.text).entries;
				foreach (Entry entry in array)
				{
					entries[entry.id] = entry;
				}
			}
		}
		if (!entries.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public void SetActive(bool active)
	{
		if (root != null && root.gameObject.activeSelf != active)
		{
			root.gameObject.SetActive(active);
		}
	}

	public void Present(int count, float age, float bobOffset)
	{
		if (schoolTile && mesh != null && !MaterialsReady(materials))
		{
			root.gameObject.SetActive(value: false);
			foreach (GameObject copy in copies)
			{
				UnityEngine.Object.Destroy(copy);
			}
			copies.Clear();
			visibleCount = -1;
			UnityEngine.Object.Destroy(mesh);
			mesh = null;
			materials = null;
			nextRetry = 0f;
		}
		if (mesh == null)
		{
			if (Time.unscaledTime < nextRetry)
			{
				return;
			}
			nextRetry = Time.unscaledTime + 0.25f;
			if (!Build(sourceStack))
			{
				root.gameObject.SetActive(value: false);
				return;
			}
			root.gameObject.SetActive(value: true);
		}
		SetCount(count);
		root.localPosition = Vector3.up * (Mathf.Sin(age / 10f + bobOffset) * 0.1f + 0.1f - modelBounds.min.y + 0.0625f) * root.localScale.x;
		root.localRotation = Quaternion.Euler(0f, (age / 20f + bobOffset) * 57.29578f, 0f);
	}

	private static bool MaterialsReady(Material[] source)
	{
		if (source == null || source.Length == 0)
		{
			return false;
		}
		foreach (Material material in source)
		{
			if (material == null || material.mainTexture == null)
			{
				return false;
			}
		}
		return true;
	}

	private void SetCount(int count)
	{
		int num = ((count <= 1) ? 1 : ((count <= 16) ? 2 : ((count <= 32) ? 3 : ((count <= 48) ? 4 : 5))));
		if (num == visibleCount)
		{
			return;
		}
		visibleCount = num;
		while (copies.Count < num)
		{
			GameObject gameObject = new GameObject("Stack copy", typeof(MeshFilter), typeof(MeshRenderer));
			gameObject.transform.SetParent(root, worldPositionStays: false);
			gameObject.GetComponent<MeshFilter>().sharedMesh = mesh;
			gameObject.GetComponent<MeshRenderer>().sharedMaterials = materials;
			copies.Add(gameObject);
		}
		JavaRandom javaRandom = new JavaRandom(seed);
		float z = modelBounds.size.z;
		float num2 = z * 1.5f;
		bool flag = z <= 0.0625f;
		for (int i = 0; i < copies.Count; i++)
		{
			copies[i].SetActive(i < num);
			if (i >= num)
			{
				continue;
			}
			Vector3 localPosition = Vector3.zero;
			if (flag)
			{
				localPosition.z = 0f - num2 * (float)(num - 1) / 2f + num2 * (float)i;
				if (i > 0)
				{
					localPosition.x = (javaRandom.NextFloat() * 2f - 1f) * 0.075f;
					localPosition.y = (javaRandom.NextFloat() * 2f - 1f) * 0.075f;
				}
			}
			else if (i > 0)
			{
				localPosition = new Vector3((javaRandom.NextFloat() * 2f - 1f) * 0.15f, (javaRandom.NextFloat() * 2f - 1f) * 0.15f, (javaRandom.NextFloat() * 2f - 1f) * 0.15f);
			}
			copies[i].transform.localPosition = localPosition;
		}
	}

	public void Dispose()
	{
		if (root != null)
		{
			UnityEngine.Object.Destroy(root.gameObject);
		}
		if (mesh != null)
		{
			UnityEngine.Object.Destroy(mesh);
		}
		if (ownMaterial != null)
		{
			UnityEngine.Object.Destroy(ownMaterial);
		}
	}
}
