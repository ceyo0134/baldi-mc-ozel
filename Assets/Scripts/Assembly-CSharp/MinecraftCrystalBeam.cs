using System;
using UnityEngine;

public sealed class MinecraftCrystalBeam : IDisposable
{
	private static Material material;

	private readonly GameObject root;

	private readonly Mesh mesh;

	private readonly Vector3[] vertices = new Vector3[32];

	private readonly Vector2[] uv = new Vector2[32];

	private readonly Color[] colors = new Color[32];

	public MinecraftCrystalBeam(Transform parent)
	{
		if (material == null)
		{
			material = new Material(Resources.Load<Shader>("MinecraftCrystalBeam"))
			{
				name = "26.3 crystal beam",
				mainTexture = MinecraftEndCrystals.LoadTexture("end_crystal_beam")
			};
		}
		root = new GameObject("Crystal beam");
		root.transform.SetParent(parent, worldPositionStays: false);
		mesh = new Mesh
		{
			name = "26.3 eight-sided crystal beam"
		};
		mesh.MarkDynamic();
		int[] array = new int[48];
		for (int i = 0; i < 8; i++)
		{
			int num = i * 4;
			int num2 = i * 6;
			array[num2] = num;
			array[num2 + 1] = num + 1;
			array[num2 + 2] = num + 2;
			array[num2 + 3] = num;
			array[num2 + 4] = num + 2;
			array[num2 + 5] = num + 3;
			colors[num] = (colors[num + 3] = Color.black);
			colors[num + 1] = (colors[num + 2] = Color.white);
		}
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.colors = colors;
		mesh.triangles = array;
		root.AddComponent<MeshFilter>().sharedMesh = mesh;
		root.AddComponent<MeshRenderer>().sharedMaterial = material;
	}

	public void Present(Vector3 from, Vector3 to, float age, float unit)
	{
		Vector3 forward = to - from;
		if ((double)forward.sqrMagnitude < 1E-08)
		{
			SetActive(value: false);
			return;
		}
		root.SetActive(value: true);
		root.transform.position = from;
		root.transform.rotation = Quaternion.LookRotation(forward);
		root.transform.localScale = Vector3.one;
		float magnitude = forward.magnitude;
		float num = (0f - age) * 0.01f;
		for (int i = 0; i < 8; i++)
		{
			float f = (float)i * MathF.PI / 4f;
			float f2 = (float)(i + 1) * MathF.PI / 4f;
			Vector3 vector = new Vector3(Mathf.Sin(f), Mathf.Cos(f), 0f) * 0.75f * unit;
			Vector3 vector2 = new Vector3(Mathf.Sin(f2), Mathf.Cos(f2), 0f) * 0.75f * unit;
			int num2 = i * 4;
			vertices[num2] = vector * 0.2f;
			vertices[num2 + 1] = vector + Vector3.forward * magnitude;
			vertices[num2 + 2] = vector2 + Vector3.forward * magnitude;
			vertices[num2 + 3] = vector2 * 0.2f;
			uv[num2] = new Vector2((float)i / 8f, num);
			uv[num2 + 1] = new Vector2((float)i / 8f, magnitude / unit / 32f + num);
			uv[num2 + 2] = new Vector2((float)(i + 1) / 8f, magnitude / unit / 32f + num);
			uv[num2 + 3] = new Vector2((float)(i + 1) / 8f, num);
		}
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.RecalculateBounds();
	}

	public void SetActive(bool value)
	{
		if (root != null)
		{
			root.SetActive(value);
		}
	}

	public void Dispose()
	{
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
		if (mesh != null)
		{
			UnityEngine.Object.Destroy(mesh);
		}
	}
}
