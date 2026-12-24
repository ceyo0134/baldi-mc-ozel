using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftEntityModels
{
	[Serializable]
	public sealed class Cube
	{
		public float[] uv;

		public float[] min;

		public float[] size;

		public float inflate;

		public bool mirror;
	}

	[Serializable]
	public sealed class Part
	{
		public string name;

		public string parent;

		public float[] offset;

		public float[] rotation;

		public float scale = 1f;

		public Cube[] cubes;
	}

	[Serializable]
	public sealed class Model
	{
		public string id;

		public int width;

		public int height;

		public float scale = 1f;

		public float rootScale = 1f;

		public float[] rootOffset;

		public Part[] parts;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Model[] models;
	}

	private static readonly Dictionary<string, Model> models = new Dictionary<string, Model>();

	private static readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static bool loaded;

	public static Model Get(string id)
	{
		if (!loaded)
		{
			loaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEntities/models26_3");
			if (textAsset != null)
			{
				Model[] array = JsonUtility.FromJson<Catalog>(textAsset.text).models;
				foreach (Model model in array)
				{
					models[model.id] = model;
				}
			}
		}
		models.TryGetValue(id, out var value);
		return value;
	}

	public static Material Material(string texture, string overlay = null)
	{
		string key = texture + "/" + overlay;
		if (materials.TryGetValue(key, out var value))
		{
			return value;
		}
		value = new Material(Resources.Load<Shader>("MinecraftEntity") ?? Shader.Find("Minecraft/Entity"))
		{
			name = "Minecraft entity " + texture,
			mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + texture)
		};
		if (overlay != null)
		{
			value.SetTexture("_Overlay", Resources.Load<Texture2D>("MinecraftEntities/Textures/" + overlay));
			value.SetFloat("_UseOverlay", 1f);
		}
		materials[key] = value;
		return value;
	}

	private static Vector3 V(float[] v)
	{
		return new Vector3(v[0], 0f - v[1], 0f - v[2]) / 16f;
	}

	private static Quaternion Rotation(float[] r)
	{
		return Quaternion.AngleAxis((0f - r[2]) * 57.29578f, Vector3.forward) * Quaternion.AngleAxis((0f - r[1]) * 57.29578f, Vector3.up) * Quaternion.AngleAxis(r[0] * 57.29578f, Vector3.right);
	}

	public static MinecraftEntityPose Create(Transform parent, string id, float units)
	{
		MinecraftEntityPose minecraftEntityPose = new GameObject("26.3 " + id).AddComponent<MinecraftEntityPose>();
		minecraftEntityPose.transform.SetParent(parent, worldPositionStays: false);
		AddLayer(minecraftEntityPose, id, units, id switch
		{
			"zombie_villager_baby" => "zombie_villager_baby_type_plains", 
			"zombie_villager" => "zombie_villager_type_plains", 
			"villager_baby" => "villager_baby_type_plains", 
			"villager" => "villager_type_plains", 
			_ => null, 
		});
		if (id == "sheep")
		{
			AddLayer(minecraftEntityPose, "sheep_wool", units, null);
		}
		if (id == "sheep_baby")
		{
			AddLayer(minecraftEntityPose, "sheep_wool_baby", units, null);
		}
		if (id == "slime")
		{
			AddLayer(minecraftEntityPose, "slime_outer", units, null);
		}
		if (id == "stray")
		{
			AddLayer(minecraftEntityPose, "stray_overlay", units, null);
		}
		if (id == "spider" || id == "cave_spider")
		{
			if (!materials.TryGetValue("spider_eyes_emissive", out var value))
			{
				value = new Material(Resources.Load<Shader>("MinecraftEntityEmissive"))
				{
					mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/spider_eyes")
				};
				value.SetFloat("_SrcBlend", 1f);
				value.SetFloat("_DstBlend", 1f);
				materials["spider_eyes_emissive"] = value;
			}
			MeshFilter[] componentsInChildren = minecraftEntityPose.GetComponentsInChildren<MeshFilter>();
			foreach (MeshFilter meshFilter in componentsInChildren)
			{
				GameObject gameObject = new GameObject("Spider eyes");
				gameObject.transform.SetParent(meshFilter.transform, worldPositionStays: false);
				gameObject.AddComponent<MeshFilter>().sharedMesh = meshFilter.sharedMesh;
				gameObject.AddComponent<MeshRenderer>().sharedMaterial = value;
			}
		}
		minecraftEntityPose.Kind = id.Replace("_baby", "");
		return minecraftEntityPose;
	}

	private static void AddLayer(MinecraftEntityPose pose, string id, float units, string overlay)
	{
		Model model = Get(id);
		if (model == null)
		{
			return;
		}
		Transform transform = new GameObject(id + " mesh").transform;
		transform.SetParent(pose.transform, worldPositionStays: false);
		transform.localScale = Vector3.one * units * model.scale * model.rootScale;
		transform.localPosition = (Vector3.up * ((id == "minecart") ? 0.375f : 1.5f) + ((model.rootOffset != null) ? V(model.rootOffset) : Vector3.zero)) * units * model.scale;
		Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
		Part[] parts = model.parts;
		foreach (Part part in parts)
		{
			Transform transform2 = new GameObject(part.name).transform;
			transform2.SetParent((part.parent != null && dictionary.TryGetValue(part.parent, out var value)) ? value : transform, worldPositionStays: false);
			transform2.localPosition = V(part.offset);
			transform2.localRotation = Rotation(part.rotation);
			transform2.localScale = Vector3.one * part.scale;
			dictionary[part.name] = transform2;
			pose.Add(part.name, transform2);
			if (part.cubes.Length == 0)
			{
				continue;
			}
			string key = id + "/" + part.name;
			if (!meshes.TryGetValue(key, out var value2))
			{
				value2 = Build(model, part);
				meshes[key] = value2;
			}
			transform2.gameObject.AddComponent<MeshFilter>().sharedMesh = value2;
			if (id == "slime_outer")
			{
				if (!materials.TryGetValue("slime_outer", out var value3))
				{
					value3 = new Material(Resources.Load<Shader>("MinecraftEntityTranslucent"))
					{
						mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/slime"),
						name = "26.3 translucent slime shell"
					};
					materials["slime_outer"] = value3;
				}
				transform2.gameObject.AddComponent<MeshRenderer>().sharedMaterial = materials["slime_outer"];
			}
			else
			{
				transform2.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Material(id, overlay);
			}
		}
		if ((id == "skeleton" || id == "stray") && dictionary.ContainsKey("right_arm"))
		{
			AddBow(dictionary["right_arm"]);
		}
	}

	private static void AddBow(Transform hand)
	{
		Texture2D texture2D = MinecraftItemModels.Texture("item/bow") ?? (MinecraftItemRegistry.WorldSprite(new MinecraftItemStack("minecraft:bow")) as Texture2D);
		if (texture2D == null)
		{
			return;
		}
		if (!meshes.TryGetValue("held_bow", out var value))
		{
			value = MinecraftHeldItemView.BuildMesh(texture2D);
			if (value == null || value.vertexCount == 0)
			{
				return;
			}
			Vector3[] vertices = value.vertices;
			Matrix4x4 matrix4x = Matrix4x4.Rotate(Quaternion.Euler(-90f, 180f, 0f)) * MinecraftItemModels.DisplayTransform("item/bow", left: false, firstPerson: false);
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] = matrix4x.MultiplyPoint3x4(vertices[i]);
			}
			value.vertices = vertices;
			value.RecalculateBounds();
			value.RecalculateNormals();
			meshes["held_bow"] = value;
		}
		if (!materials.TryGetValue("held_bow", out var value2))
		{
			value2 = new Material(Resources.Load<Shader>("MinecraftEntity"))
			{
				name = "Minecraft skeleton bow",
				mainTexture = texture2D
			};
			materials["held_bow"] = value2;
		}
		GameObject gameObject = new GameObject("Bow");
		gameObject.transform.SetParent(hand, worldPositionStays: false);
		gameObject.transform.localPosition = new Vector3(0f, -0.625f, 0f);
		gameObject.AddComponent<MeshFilter>().sharedMesh = value;
		gameObject.AddComponent<MeshRenderer>().sharedMaterial = value2;
	}

	public static Mesh Build(Model model, Part part)
	{
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<int> list3 = new List<int>();
		Cube[] cubes = part.cubes;
		foreach (Cube cube in cubes)
		{
			float num = cube.min[0] - cube.inflate;
			float y = cube.min[1] - cube.inflate;
			float z = cube.min[2] - cube.inflate;
			float num2 = cube.min[0] + cube.size[0] + cube.inflate;
			float y2 = cube.min[1] + cube.size[1] + cube.inflate;
			float z2 = cube.min[2] + cube.size[2] + cube.inflate;
			if (cube.mirror)
			{
				float num3 = num;
				num = num2;
				num2 = num3;
			}
			Vector3[] p = new Vector3[8]
			{
				new Vector3(num, y, z),
				new Vector3(num2, y, z),
				new Vector3(num2, y2, z),
				new Vector3(num, y2, z),
				new Vector3(num, y, z2),
				new Vector3(num2, y, z2),
				new Vector3(num2, y2, z2),
				new Vector3(num, y2, z2)
			};
			float num4 = cube.uv[0];
			float num5 = num4 + cube.size[2];
			float num6 = num5 + cube.size[0];
			float u = num6 + cube.size[0];
			float num7 = num6 + cube.size[2];
			float u2 = num7 + cube.size[0];
			float num8 = cube.uv[1];
			float num9 = num8 + cube.size[2];
			float v = num9 + cube.size[1];
			Face(p, new int[4] { 5, 4, 0, 1 }, num5, num8, num6, num9, cube.mirror, model, list, list2, list3);
			Face(p, new int[4] { 2, 3, 7, 6 }, num6, num9, u, num8, cube.mirror, model, list, list2, list3);
			Face(p, new int[4] { 0, 4, 7, 3 }, num4, num9, num5, v, cube.mirror, model, list, list2, list3);
			Face(p, new int[4] { 1, 0, 3, 2 }, num5, num9, num6, v, cube.mirror, model, list, list2, list3);
			Face(p, new int[4] { 5, 1, 2, 6 }, num6, num9, num7, v, cube.mirror, model, list, list2, list3);
			Face(p, new int[4] { 4, 5, 6, 7 }, num7, num9, u2, v, cube.mirror, model, list, list2, list3);
		}
		Mesh mesh = new Mesh();
		mesh.name = "26.3 " + model.id + "/" + part.name;
		mesh.SetVertices(list);
		mesh.SetUVs(0, list2);
		mesh.SetTriangles(list3, 0);
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	private static void Face(Vector3[] p, int[] order, float u0, float v0, float u1, float v1, bool mirror, Model model, List<Vector3> verts, List<Vector2> uv, List<int> indices)
	{
		Vector2[] array = new Vector2[4]
		{
			new Vector2(u1, v0),
			new Vector2(u0, v0),
			new Vector2(u0, v1),
			new Vector2(u1, v1)
		};
		int count = verts.Count;
		for (int i = 0; i < 4; i++)
		{
			int num = (mirror ? (3 - i) : i);
			Vector3 vector = p[order[num]];
			verts.Add(new Vector3(vector.x, 0f - vector.y, 0f - vector.z) / 16f);
			uv.Add(new Vector2(array[num].x / (float)model.width, 1f - array[num].y / (float)model.height));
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
	}
}
