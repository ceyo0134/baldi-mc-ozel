using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftBellVisual : MonoBehaviour
{
	private static Mesh bodyMesh;

	private static Material material;

	private Transform pivot;

	public static bool TextureReady => Resources.Load<Texture2D>("MinecraftDecorations/bell_body") != null;

	public static MinecraftBellVisual Create(MinecraftPlacedBlock block)
	{
		GameObject gameObject = new GameObject("Source bell body");
		gameObject.transform.SetParent(block.transform, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one * 2.5f;
		MinecraftBellVisual minecraftBellVisual = gameObject.AddComponent<MinecraftBellVisual>();
		minecraftBellVisual.pivot = new GameObject("bell_body pivot").transform;
		minecraftBellVisual.pivot.SetParent(gameObject.transform, worldPositionStays: false);
		minecraftBellVisual.pivot.localPosition = new Vector3(8f, 12f, 8f) / 16f;
		if (bodyMesh == null)
		{
			bodyMesh = BuildMesh();
		}
		if (material == null)
		{
			material = new Material(Resources.Load<Shader>("MinecraftBlock"))
			{
				name = "26.3 bell body",
				mainTexture = Resources.Load<Texture2D>("MinecraftDecorations/bell_body")
			};
			if (material.mainTexture != null)
			{
				material.mainTexture.filterMode = FilterMode.Point;
			}
		}
		minecraftBellVisual.pivot.gameObject.AddComponent<MeshFilter>().sharedMesh = bodyMesh;
		minecraftBellVisual.pivot.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
		return minecraftBellVisual;
	}

	public static Vector3 SourceAngles(float ticks, Vector3Int direction)
	{
		float num = MinecraftPhysics.Sin(ticks / Mathf.PI) / (4f + ticks / 3f);
		if (!(direction == Vector3Int.back))
		{
			if (!(direction == Vector3Int.forward))
			{
				if (!(direction == Vector3Int.right))
				{
					if (!(direction == Vector3Int.left))
					{
						return Vector3.zero;
					}
					return new Vector3(0f, 0f, num);
				}
				return new Vector3(0f, 0f, 0f - num);
			}
			return new Vector3(num, 0f, 0f);
		}
		return new Vector3(0f - num, 0f, 0f);
	}

	public void SetRing(float ticks, Vector3Int direction)
	{
		if (pivot != null)
		{
			pivot.localRotation = Quaternion.Euler(SourceAngles(ticks, direction) * 57.29578f);
		}
	}

	public static Mesh BuildMesh()
	{
		List<Vector3> vertices = new List<Vector3>();
		List<Vector2> list = new List<Vector2>();
		List<Color> colors = new List<Color>();
		List<int> list2 = new List<int>();
		AddCube(new Vector3(-3f, -6f, -3f), new Vector3(6f, 7f, 6f), Vector2.zero, vertices, list, colors, list2);
		AddCube(new Vector3(-4f, -8f, -4f), new Vector3(8f, 2f, 8f), new Vector2(0f, 13f), vertices, list, colors, list2);
		Mesh mesh = new Mesh();
		mesh.name = "BellModel 26.3 body and base";
		mesh.SetVertices(vertices);
		mesh.SetUVs(0, list);
		mesh.SetColors(colors);
		mesh.SetTriangles(list2, 0);
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	private static void AddCube(Vector3 min, Vector3 size, Vector2 origin, List<Vector3> vertices, List<Vector2> uv, List<Color> colors, List<int> indices)
	{
		Vector3 vector = min + size;
		float x = min.x;
		float y = min.y;
		float z = min.z;
		float x2 = vector.x;
		float y2 = vector.y;
		float z2 = vector.z;
		Vector3[] p = new Vector3[8]
		{
			new Vector3(x, y, z),
			new Vector3(x2, y, z),
			new Vector3(x2, y2, z),
			new Vector3(x, y2, z),
			new Vector3(x, y, z2),
			new Vector3(x2, y, z2),
			new Vector3(x2, y2, z2),
			new Vector3(x, y2, z2)
		};
		float x3 = origin.x;
		float num = x3 + size.z;
		float num2 = num + size.x;
		float arg = num2 + size.x;
		float num3 = num2 + size.z;
		float arg2 = num3 + size.x;
		float y3 = origin.y;
		float num4 = y3 + size.z;
		float arg3 = num4 + size.y;
		Action<int[], float, float, float, float> action = delegate(int[] order, float a, float b, float c, float d)
		{
			int count = vertices.Count;
			Vector2[] array = new Vector2[4]
			{
				new Vector2(c, b),
				new Vector2(a, b),
				new Vector2(a, d),
				new Vector2(c, d)
			};
			for (int i = 0; i < 4; i++)
			{
				vertices.Add(p[order[i]] / 16f);
				uv.Add(new Vector2(array[i].x / 32f, 1f - array[i].y / 32f));
				colors.Add(Color.white);
			}
			indices.AddRange(new int[6]
			{
				count,
				count + 1,
				count + 2,
				count,
				count + 2,
				count + 3
			});
		};
		action(new int[4] { 5, 4, 0, 1 }, num, y3, num2, num4);
		action(new int[4] { 2, 3, 7, 6 }, num2, num4, arg, y3);
		action(new int[4] { 0, 4, 7, 3 }, x3, num4, num, arg3);
		action(new int[4] { 1, 0, 3, 2 }, num, num4, num2, arg3);
		action(new int[4] { 5, 1, 2, 6 }, num2, num4, num3, arg3);
		action(new int[4] { 4, 5, 6, 7 }, num3, num4, arg2, arg3);
	}
}
