using System.Collections.Generic;
using UnityEngine;

public static class MinecraftSpecialItemModels
{
	private static Mesh shieldMesh;

	private static Mesh shieldGuiMesh;

	private static Mesh tridentMesh;

	private static Texture2D shieldTexture;

	private static Texture2D tridentTexture;

	public static Mesh TridentMesh
	{
		get
		{
			if (tridentMesh != null)
			{
				return tridentMesh;
			}
			List<Vector3> vertices = new List<Vector3>();
			List<Vector2> list = new List<Vector2>();
			List<int> triangles = new List<int>();
			AddCube(vertices, list, triangles, new Vector3(-0.5f, 2f, -0.5f), new Vector3(1f, 25f, 1f), 0f, 6f);
			AddCube(vertices, list, triangles, new Vector3(-1.5f, 0f, -0.5f), new Vector3(3f, 2f, 1f), 4f, 0f);
			AddCube(vertices, list, triangles, new Vector3(-2.5f, -3f, -0.5f), new Vector3(1f, 4f, 1f), 4f, 3f);
			AddCube(vertices, list, triangles, new Vector3(-0.5f, -4f, -0.5f), new Vector3(1f, 4f, 1f), 0f, 0f);
			AddCube(vertices, list, triangles, new Vector3(1.5f, -3f, -0.5f), new Vector3(1f, 4f, 1f), 4f, 3f);
			for (int i = 0; i < list.Count; i++)
			{
				list[i] = new Vector2(list[i].x * 2f, list[i].y * 2f - 1f);
			}
			tridentMesh = new Mesh
			{
				name = "26.3 TridentModel"
			};
			tridentMesh.SetVertices(vertices);
			tridentMesh.SetUVs(0, list);
			tridentMesh.SetTriangles(triangles, 0);
			tridentMesh.RecalculateNormals();
			tridentMesh.RecalculateBounds();
			return tridentMesh;
		}
	}

	public static Texture2D TridentTexture
	{
		get
		{
			if (tridentTexture == null)
			{
				tridentTexture = Resources.Load<Texture2D>("MinecraftItems/entity_trident_trident");
			}
			return tridentTexture;
		}
	}

	public static Mesh ShieldMesh
	{
		get
		{
			if (shieldMesh != null)
			{
				return shieldMesh;
			}
			List<Vector3> vertices = new List<Vector3>();
			List<Vector2> list = new List<Vector2>();
			List<int> triangles = new List<int>();
			AddCube(vertices, list, triangles, new Vector3(-6f, -11f, -2f), new Vector3(12f, 22f, 1f), 0f, 0f);
			AddCube(vertices, list, triangles, new Vector3(-1f, -3f, -1f), new Vector3(2f, 6f, 6f), 26f, 0f);
			shieldMesh = new Mesh
			{
				name = "26.3 ShieldModel plate and handle"
			};
			shieldMesh.SetVertices(vertices);
			shieldMesh.SetUVs(0, list);
			shieldMesh.SetTriangles(triangles, 0);
			shieldMesh.RecalculateNormals();
			shieldMesh.RecalculateBounds();
			return shieldMesh;
		}
	}

	public static Mesh ShieldGuiMesh
	{
		get
		{
			if (shieldGuiMesh != null)
			{
				return shieldGuiMesh;
			}
			shieldGuiMesh = Object.Instantiate(ShieldMesh);
			shieldGuiMesh.name = "26.3 ShieldModel GUI local transformation";
			shieldGuiMesh.hideFlags = HideFlags.HideAndDontSave;
			Vector3[] vertices = shieldGuiMesh.vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i].z = 0f - vertices[i].z;
			}
			int[] triangles = shieldGuiMesh.triangles;
			for (int j = 0; j < triangles.Length; j += 3)
			{
				int num = triangles[j + 1];
				triangles[j + 1] = triangles[j + 2];
				triangles[j + 2] = num;
			}
			shieldGuiMesh.vertices = vertices;
			shieldGuiMesh.triangles = triangles;
			shieldGuiMesh.RecalculateNormals();
			shieldGuiMesh.RecalculateBounds();
			return shieldGuiMesh;
		}
	}

	public static Texture2D ShieldTexture
	{
		get
		{
			if (shieldTexture == null)
			{
				shieldTexture = MinecraftGuiAssets.Load<Texture2D>("MinecraftItems/entity_shield_base_nopattern");
				if (shieldTexture != null)
				{
					shieldTexture.filterMode = FilterMode.Point;
				}
			}
			return shieldTexture;
		}
	}

	private static void AddCube(List<Vector3> vertices, List<Vector2> uv, List<int> triangles, Vector3 min, Vector3 size, float u, float v)
	{
		Vector3 vector = min + size;
		float x = min.x;
		float y = min.y;
		float z = min.z;
		float x2 = vector.x;
		float y2 = vector.y;
		float z2 = vector.z;
		float x3 = size.x;
		float y3 = size.y;
		float z3 = size.z;
		Face(vertices, uv, triangles, new Vector3[4]
		{
			new Vector3(x, y, z),
			new Vector3(x2, y, z),
			new Vector3(x2, y2, z),
			new Vector3(x, y2, z)
		}, u + z3, v + z3, x3, y3);
		Face(vertices, uv, triangles, new Vector3[4]
		{
			new Vector3(x2, y, z2),
			new Vector3(x, y, z2),
			new Vector3(x, y2, z2),
			new Vector3(x2, y2, z2)
		}, u + z3 + x3 + z3, v + z3, x3, y3);
		Face(vertices, uv, triangles, new Vector3[4]
		{
			new Vector3(x, y, z2),
			new Vector3(x, y, z),
			new Vector3(x, y2, z),
			new Vector3(x, y2, z2)
		}, u, v + z3, z3, y3);
		Face(vertices, uv, triangles, new Vector3[4]
		{
			new Vector3(x2, y, z),
			new Vector3(x2, y, z2),
			new Vector3(x2, y2, z2),
			new Vector3(x2, y2, z)
		}, u + z3 + x3, v + z3, z3, y3);
		Face(vertices, uv, triangles, new Vector3[4]
		{
			new Vector3(x, y, z2),
			new Vector3(x2, y, z2),
			new Vector3(x2, y, z),
			new Vector3(x, y, z)
		}, u + z3, v, x3, z3);
		Face(vertices, uv, triangles, new Vector3[4]
		{
			new Vector3(x, y2, z),
			new Vector3(x2, y2, z),
			new Vector3(x2, y2, z2),
			new Vector3(x, y2, z2)
		}, u + z3 + x3, v, x3, z3);
	}

	private static void Face(List<Vector3> vertices, List<Vector2> uv, List<int> triangles, Vector3[] corners, float u, float v, float width, float height)
	{
		int count = vertices.Count;
		for (int i = 0; i < corners.Length; i++)
		{
			Vector3 vector = corners[i];
			vertices.Add(new Vector3(vector.x, 0f - vector.y, vector.z) / 16f);
		}
		uv.Add(new Vector2(u / 64f, 1f - v / 64f));
		uv.Add(new Vector2((u + width) / 64f, 1f - v / 64f));
		uv.Add(new Vector2((u + width) / 64f, 1f - (v + height) / 64f));
		uv.Add(new Vector2(u / 64f, 1f - (v + height) / 64f));
		triangles.Add(count);
		triangles.Add(count + 1);
		triangles.Add(count + 2);
		triangles.Add(count);
		triangles.Add(count + 2);
		triangles.Add(count + 3);
	}

	public static bool PrepareShieldIcon()
	{
		if (!(shieldTexture != null))
		{
			return MinecraftGuiAssets.Prepare<Texture2D>("MinecraftItems/entity_shield_base_nopattern");
		}
		return true;
	}

	public static Texture ShieldIcon()
	{
		return MinecraftItemTintTextures.ShieldIcon(new MinecraftItemStack("minecraft:shield"));
	}
}
