using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftContainerModels
{
	private static readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static readonly Dictionary<string, MinecraftBlockModels.Geometry> geometry = new Dictionary<string, MinecraftBlockModels.Geometry>();

	public static Matrix4x4 GuiTransform => Matrix4x4.Rotate(Quaternion.AngleAxis(30f, Vector3.right) * Quaternion.AngleAxis(45f, Vector3.up)) * Matrix4x4.Scale(Vector3.one * 0.625f);

	public static bool Supports(string id)
	{
		MinecraftContainers.Kind kind = MinecraftContainers.GetKind(id);
		if (kind != MinecraftContainers.Kind.Chest && kind != MinecraftContainers.Kind.EnderChest)
		{
			return kind == MinecraftContainers.Kind.Shulker;
		}
		return true;
	}

	public static Matrix4x4 HandTransform(bool left, bool firstPerson)
	{
		float num = ((!left) ? 1 : (-1));
		return Matrix4x4.Translate(firstPerson ? Vector3.zero : new Vector3(0f, 5f / 32f, 0f)) * Matrix4x4.Rotate(Quaternion.AngleAxis((!firstPerson) ? 75 : 0, Vector3.right) * Quaternion.AngleAxis(num * 315f, Vector3.up)) * Matrix4x4.Scale(Vector3.one * (firstPerson ? 0.4f : 0.375f));
	}

	private static string Value(Dictionary<string, string> state, string key, string fallback)
	{
		if (state == null || !state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static string TextureName(string id, string type)
	{
		string text = id.Substring(id.IndexOf(':') + 1);
		if (MinecraftContainers.IsShulker(id))
		{
			return "shulker/" + ((text == "shulker_box") ? "shulker" : ("shulker_" + text.Substring(0, text.Length - 12)));
		}
		string text2 = ((text == "ender_chest") ? "ender" : ((text == "trapped_chest") ? "trapped" : ((!text.Contains("copper")) ? "normal" : (text.Contains("oxidized") ? "copper_oxidized" : (text.Contains("weathered") ? "copper_weathered" : (text.Contains("exposed") ? "copper_exposed" : "copper"))))));
		return "chest/" + text2 + ((text2 != "ender" && type != "single") ? ("_" + type) : "");
	}

	private static Material Material(string id, string type)
	{
		string text = TextureName(id, type);
		if (materials.TryGetValue(text, out var value))
		{
			return value;
		}
		Texture2D texture2D = MinecraftGuiAssets.Load<Texture2D>("MinecraftContainers/Textures/" + text);
		if (texture2D != null)
		{
			texture2D.filterMode = FilterMode.Point;
			texture2D.wrapMode = TextureWrapMode.Clamp;
		}
		value = new Material(Resources.Load<Shader>("MinecraftBlock") ?? Shader.Find("Minecraft/SourceBlock"))
		{
			name = "26.3 container " + text,
			mainTexture = texture2D
		};
		materials[text] = value;
		return value;
	}

	public static bool PrepareIcon(string id)
	{
		if (!materials.ContainsKey(TextureName(id, "single")))
		{
			return MinecraftGuiAssets.Prepare<Texture2D>("MinecraftContainers/Textures/" + TextureName(id, "single"));
		}
		return true;
	}

	private static Mesh Cube(string name, float x, float y, float z, float width, float height, float depth, float u, float v, bool chest)
	{
		if (meshes.TryGetValue(name, out var value))
		{
			return value;
		}
		MinecraftEntityModels.Model model = new MinecraftEntityModels.Model
		{
			id = name,
			width = 64,
			height = 64
		};
		MinecraftEntityModels.Part part = new MinecraftEntityModels.Part();
		part.name = name;
		part.cubes = new MinecraftEntityModels.Cube[1]
		{
			new MinecraftEntityModels.Cube
			{
				uv = new float[2] { u, v },
				min = new float[3] { x, y, z },
				size = new float[3] { width, height, depth }
			}
		};
		MinecraftEntityModels.Part part2 = part;
		value = MinecraftEntityModels.Build(model, part2);
		if (name.StartsWith("chest_left_", StringComparison.Ordinal) || name.StartsWith("chest_right_", StringComparison.Ordinal))
		{
			int num = (name.StartsWith("chest_left_", StringComparison.Ordinal) ? 2 : 4);
			List<int> list = new List<int>(value.triangles);
			list.RemoveRange(num * 6, 6);
			value.SetTriangles(list, 0);
		}
		if (chest)
		{
			Vector3[] vertices = value.vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] = Vector3.Scale(vertices[i], new Vector3(1f, -1f, -1f));
			}
			value.vertices = vertices;
			value.RecalculateNormals();
			value.RecalculateBounds();
		}
		meshes[name] = value;
		return value;
	}

	private static Mesh Piece(bool shulker, string type, string piece)
	{
		if (shulker)
		{
			if (!(piece == "base"))
			{
				return Cube("shulker_lid", -8f, -16f, -8f, 16f, 12f, 16f, 0f, 0f, chest: false);
			}
			return Cube("shulker_base", -8f, -8f, -8f, 16f, 8f, 16f, 0f, 28f, chest: false);
		}
		float x = ((!(type == "left")) ? 1 : 0);
		float width = ((type == "single") ? 14 : 15);
		if (piece == "base")
		{
			return Cube("chest_" + type + "_base", x, 0f, 1f, width, 10f, 14f, 0f, 19f, chest: true);
		}
		if (piece == "lid")
		{
			return Cube("chest_" + type + "_lid", x, 0f, 0f, width, 5f, 14f, 0f, 0f, chest: true);
		}
		return Cube("chest_" + type + "_lock", (type == "single") ? 7 : ((!(type == "left")) ? 15 : 0), -2f, 14f, (!(type == "single")) ? 1 : 2, 4f, 1f, 0f, 0f, chest: true);
	}

	private static Quaternion Facing(string facing, bool shulker)
	{
		Vector3Int vector3Int = MinecraftContainers.Direction(facing);
		if (shulker)
		{
			return Quaternion.FromToRotation(Vector3.up, vector3Int);
		}
		return Quaternion.LookRotation(vector3Int, Vector3.up);
	}

	public static MinecraftBlockModels.Geometry Build(string id, Dictionary<string, string> state = null, bool item = false)
	{
		bool flag = MinecraftContainers.IsShulker(id);
		string text = (item ? "single" : Value(state, "type", "single"));
		string text2 = ((!item) ? Value(state, "facing", flag ? "up" : "north") : (flag ? "up" : "south"));
		string text3 = id + "/" + text + "/" + text2;
		if (MinecraftContainerModels.geometry.TryGetValue(text3, out var value))
		{
			return value;
		}
		Quaternion q = Facing(text2, flag);
		Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.one * 0.5f, q, Vector3.one) * Matrix4x4.Translate(-Vector3.one * 0.5f);
		List<CombineInstance> list = new List<CombineInstance>();
		string[] array = ((!flag) ? new string[3] { "base", "lid", "lock" } : new string[2] { "base", "lid" });
		foreach (string text4 in array)
		{
			Vector3 vector = (flag ? new Vector3(0.5f, 0f, 0.5f) : ((text4 == "base") ? Vector3.zero : new Vector3(0f, 0.5625f, 0.0625f)));
			list.Add(new CombineInstance
			{
				mesh = Piece(flag, text, text4),
				transform = matrix4x * Matrix4x4.Translate(vector)
			});
		}
		Mesh mesh = new Mesh
		{
			name = "26.3 container " + text3
		};
		mesh.CombineMeshes(list.ToArray(), mergeSubMeshes: true, useMatrices: true);
		MinecraftBlockModels.Geometry geometry = new MinecraftBlockModels.Geometry();
		geometry.mesh = mesh;
		geometry.materials = new Material[1] { Material(id, text) };
		value = geometry;
		MinecraftContainerModels.geometry[text3] = value;
		return value;
	}

	public static GameObject Create(Transform parent, string id, Dictionary<string, string> state, float units)
	{
		bool flag = MinecraftContainers.IsShulker(id);
		string type = Value(state, "type", "single");
		string facing = Value(state, "facing", flag ? "up" : "north");
		GameObject gameObject = new GameObject("26.3 container model");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one * units;
		Transform transform = new GameObject("Facing").transform;
		transform.SetParent(gameObject.transform, worldPositionStays: false);
		transform.localPosition = Vector3.one * 0.5f;
		transform.localRotation = Facing(facing, flag);
		Transform lidTransform = null;
		Transform lockTransform = null;
		string[] array = ((!flag) ? new string[3] { "base", "lid", "lock" } : new string[2] { "base", "lid" });
		foreach (string text in array)
		{
			GameObject gameObject2 = new GameObject(text);
			gameObject2.transform.SetParent(transform, worldPositionStays: false);
			gameObject2.transform.localPosition = (flag ? new Vector3(0.5f, 0f, 0.5f) : ((text == "base") ? Vector3.zero : new Vector3(0f, 0.5625f, 0.0625f))) - Vector3.one * 0.5f;
			gameObject2.AddComponent<MeshFilter>().sharedMesh = Piece(flag, type, text);
			gameObject2.AddComponent<MeshRenderer>().sharedMaterial = Material(id, type);
			if (text == "lid")
			{
				lidTransform = gameObject2.transform;
			}
			if (text == "lock")
			{
				lockTransform = gameObject2.transform;
			}
		}
		gameObject.AddComponent<MinecraftContainerVisual>().Initialize(parent.GetComponentInParent<MinecraftContainerBlock>(), lidTransform, lockTransform, flag);
		return gameObject;
	}
}
