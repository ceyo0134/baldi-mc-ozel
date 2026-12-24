using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftCopperStatueModels
{
	private static readonly Dictionary<string, MinecraftBlockModels.Geometry> cache = new Dictionary<string, MinecraftBlockModels.Geometry>();

	public static bool Supports(string id)
	{
		return id?.EndsWith("copper_golem_statue", StringComparison.Ordinal) ?? false;
	}

	private static string Value(Dictionary<string, string> state, string name, string fallback)
	{
		if (state == null || !state.TryGetValue(name, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static Vector3 V(float[] v)
	{
		if (v != null)
		{
			return new Vector3(v[0], 0f - v[1], 0f - v[2]) / 16f;
		}
		return Vector3.zero;
	}

	private static Quaternion R(float[] r)
	{
		if (r != null)
		{
			return Quaternion.AngleAxis((0f - r[2]) * 57.29578f, Vector3.forward) * Quaternion.AngleAxis((0f - r[1]) * 57.29578f, Vector3.up) * Quaternion.AngleAxis(r[0] * 57.29578f, Vector3.right);
		}
		return Quaternion.identity;
	}

	public static string Texture(string id)
	{
		return "copper_golem" + (id.Contains("oxidized") ? "_oxidized" : (id.Contains("weathered") ? "_weathered" : (id.Contains("exposed") ? "_exposed" : "")));
	}

	public static bool PrepareIcon(string id)
	{
		return MinecraftGuiAssets.Prepare<Texture2D>("MinecraftEntities/Textures/" + Texture(id));
	}

	public static MinecraftBlockModels.Geometry Build(string id, Dictionary<string, string> state = null, bool item = false)
	{
		string text = Value(state, "copper_golem_pose", "standing");
		string text2 = (item ? "south" : Value(state, "facing", "north"));
		string text3 = id + "/" + text + "/" + text2;
		if (cache.TryGetValue(text3, out var value))
		{
			return value;
		}
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get("copper_golem" + ((text == "standing") ? "" : ("_" + text)));
		if (model == null)
		{
			return new MinecraftBlockModels.Geometry
			{
				materials = new Material[0]
			};
		}
		Dictionary<string, Matrix4x4> dictionary = new Dictionary<string, Matrix4x4>();
		List<CombineInstance> list = new List<CombineInstance>();
		Matrix4x4 matrix4x = Matrix4x4.TRS(new Vector3(0.5f, 0f, 0.5f), Quaternion.LookRotation(MinecraftContainers.Direction(text2)), Vector3.one * model.scale * model.rootScale);
		MinecraftEntityModels.Part[] parts = model.parts;
		foreach (MinecraftEntityModels.Part part in parts)
		{
			Matrix4x4 value2;
			Matrix4x4 matrix4x2 = ((part.parent != null && dictionary.TryGetValue(part.parent, out value2)) ? value2 : matrix4x) * Matrix4x4.TRS(V(part.offset), R(part.rotation), Vector3.one * part.scale);
			dictionary[part.name] = matrix4x2;
			if (part.cubes.Length != 0)
			{
				list.Add(new CombineInstance
				{
					mesh = MinecraftEntityModels.Build(model, part),
					transform = matrix4x2
				});
			}
		}
		Mesh mesh = new Mesh
		{
			name = "26.3 copper statue " + text3
		};
		mesh.CombineMeshes(list.ToArray(), mergeSubMeshes: true, useMatrices: true);
		foreach (CombineInstance item2 in list)
		{
			UnityEngine.Object.Destroy(item2.mesh);
		}
		MinecraftBlockModels.Geometry geometry = new MinecraftBlockModels.Geometry();
		geometry.mesh = mesh;
		geometry.materials = new Material[1] { MinecraftEntityModels.Material(Texture(id)) };
		value = geometry;
		cache[text3] = value;
		return value;
	}
}
