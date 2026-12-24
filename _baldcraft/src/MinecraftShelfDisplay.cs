using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftShelfDisplay : MonoBehaviour
{
	[Serializable]
	private sealed class Entry
	{
		public string id;

		public string model;

		public string texture;

		public float[] pose;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Entry[] entries;
	}

	private static Dictionary<string, Entry> entries;

	public MinecraftContainerBlock Container;

	private GameObject visual;

	private readonly List<Mesh> meshes = new List<Mesh>();

	private readonly List<Material> ownedMaterials = new List<Material>();

	private bool dirty = true;

	private string facing;

	private float nextRetry;

	public void Refresh()
	{
		dirty = true;
	}

	private void LateUpdate()
	{
		if (!(Container == null) && !Container.removed && !(Container.Block == null))
		{
			string text = MinecraftContainers.State(Container.Block, "facing", "north");
			if (visual == null || !visual.activeSelf || text != facing)
			{
				dirty = true;
			}
			if (dirty && !(Time.unscaledTime < nextRetry))
			{
				nextRetry = Time.unscaledTime + 0.1f;
				dirty = false;
				facing = text;
				Build();
			}
		}
	}

	private void Clear()
	{
		if (visual != null)
		{
			UnityEngine.Object.Destroy(visual);
		}
		foreach (Mesh mesh in meshes)
		{
			if (mesh != null)
			{
				UnityEngine.Object.Destroy(mesh);
			}
		}
		meshes.Clear();
		foreach (Material ownedMaterial in ownedMaterials)
		{
			if (ownedMaterial != null)
			{
				UnityEngine.Object.Destroy(ownedMaterial);
			}
		}
		ownedMaterials.Clear();
	}

	private void OnDestroy()
	{
		Clear();
	}

	private void Build()
	{
		Clear();
		if (entries == null)
		{
			entries = new Dictionary<string, Entry>();
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/shelf_items26_3");
			if (textAsset != null)
			{
				Entry[] array = JsonUtility.FromJson<Catalog>(textAsset.text).entries;
				foreach (Entry entry in array)
				{
					entries[entry.id] = entry;
				}
			}
		}
		visual = new GameObject("Shelf displayed items");
		visual.transform.SetParent(base.transform, worldPositionStays: false);
		visual.transform.localPosition = Vector3.one * 0.5f * 2.5f;
		float y = ((facing == "north") ? 180 : ((facing == "east") ? 90 : ((facing == "west") ? 270 : 0)));
		visual.transform.localRotation = Quaternion.Euler(0f, y, 0f);
		visual.transform.localScale = Vector3.one * 2.5f;
		for (int j = 0; j < Container.items.Length; j++)
		{
			MinecraftItemStack minecraftItemStack = Container.items[j];
			if (minecraftItemStack.IsEmpty)
			{
				continue;
			}
			entries.TryGetValue(minecraftItemStack.id, out var value);
			MinecraftBlockModels.Geometry geometry = MinecraftBlockItemVisuals.Geometry(minecraftItemStack);
			bool flag = geometry != null;
			Mesh mesh;
			Material[] sharedMaterials;
			if (flag)
			{
				mesh = UnityEngine.Object.Instantiate(geometry.mesh);
				sharedMaterials = geometry.materials;
			}
			else
			{
				bool flag2 = minecraftItemStack.Definition != null && minecraftItemStack.Definition.shield;
				Texture texture = (flag2 ? MinecraftItemTintTextures.ShieldTexture(minecraftItemStack) : MinecraftItemTintTextures.Texture(minecraftItemStack, value?.model));
				if (texture == null && !string.IsNullOrEmpty(value?.texture))
				{
					texture = Resources.Load<Texture2D>("MinecraftItems/" + value.texture);
				}
				if (texture == null)
				{
					texture = MinecraftItemRegistry.WorldSprite(minecraftItemStack);
				}
				if (texture == null)
				{
					dirty = true;
					continue;
				}
				mesh = (flag2 ? UnityEngine.Object.Instantiate(MinecraftSpecialItemModels.ShieldMesh) : MinecraftHeldItemView.BuildMesh(texture as Texture2D));
				Material material = new Material(Resources.Load<Shader>("MinecraftHeldItem") ?? Shader.Find("Sprites/Default"))
				{
					mainTexture = texture
				};
				ownedMaterials.Add(material);
				sharedMaterials = new Material[1] { material };
			}
			meshes.Add(mesh);
			float[] array2 = value?.pose;
			Matrix4x4 matrix4x = Matrix4x4.identity;
			if (array2 != null && array2.Length == 9)
			{
				matrix4x = Matrix4x4.TRS(new Vector3(array2[3], array2[4], array2[5]), Quaternion.AngleAxis(array2[0], Vector3.right) * Quaternion.AngleAxis(array2[1], Vector3.up) * Quaternion.AngleAxis(array2[2], Vector3.forward), new Vector3(array2[6], array2[7], array2[8]));
			}
			if (flag)
			{
				matrix4x *= Matrix4x4.Translate(-Vector3.one * 0.5f);
			}
			Vector3[] vertices = mesh.vertices;
			for (int k = 0; k < vertices.Length; k++)
			{
				vertices[k] = matrix4x.MultiplyPoint3x4(vertices[k]);
			}
			mesh.vertices = vertices;
			mesh.RecalculateBounds();
			mesh.RecalculateNormals();
			if (flag)
			{
				MinecraftBlockModels.ConvertSourceItemToWorld(mesh);
			}
			GameObject obj = new GameObject(minecraftItemStack.DisplayName, typeof(MeshFilter), typeof(MeshRenderer));
			obj.transform.SetParent(visual.transform, worldPositionStays: false);
			obj.transform.localPosition = new Vector3((float)(j - 1) * 0.3125f, (0f - mesh.bounds.center.y) * 0.25f, -0.25f);
			obj.transform.localScale = Vector3.one * 0.25f;
			obj.GetComponent<MeshFilter>().sharedMesh = mesh;
			obj.GetComponent<MeshRenderer>().sharedMaterials = sharedMaterials;
		}
	}
}
