using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftDecoratedPotModels
{
	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static readonly Dictionary<string, MinecraftBlockModels.Geometry> cache = new Dictionary<string, MinecraftBlockModels.Geometry>();

	public static Matrix4x4 GuiTransform => Matrix4x4.Rotate(Quaternion.Euler(30f, 45f, 0f)) * Matrix4x4.Scale(Vector3.one * 0.6f);

	public static bool Supports(string id)
	{
		return id == "minecraft:decorated_pot";
	}

	private static string Value(Dictionary<string, string> state, string key, string fallback)
	{
		if (state == null || !state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static string Pattern(MinecraftItemStack side)
	{
		if (side == null || side.IsEmpty)
		{
			return "decorated_pot_side";
		}
		if (side.components.TryGetValue("minecraft:provides_pottery_pattern", out var value))
		{
			return MinecraftCommandDispatcher.SnbtString(value).Replace("minecraft:", "") + "_pottery_pattern";
		}
		string text = side.id.Replace("minecraft:", "");
		if (!text.EndsWith("_pottery_sherd", StringComparison.Ordinal))
		{
			return "decorated_pot_side";
		}
		return text.Replace("_pottery_sherd", "_pottery_pattern");
	}

	private static Material Material(string name)
	{
		if (materials.TryGetValue(name, out var value))
		{
			return value;
		}
		Texture2D texture2D = MinecraftGuiAssets.Load<Texture2D>("MinecraftContainers/Textures/decorated_pot/" + name);
		if (texture2D == null)
		{
			texture2D = MinecraftGuiAssets.Load<Texture2D>("MinecraftContainers/Textures/decorated_pot/decorated_pot_side");
		}
		if (texture2D != null)
		{
			texture2D.filterMode = FilterMode.Point;
			texture2D.wrapMode = TextureWrapMode.Clamp;
		}
		value = new Material(Resources.Load<Shader>("MinecraftBlock"))
		{
			name = "26.3 pot " + name,
			mainTexture = texture2D
		};
		materials[name] = value;
		return value;
	}

	public static bool PrepareIcon(Dictionary<string, string> state)
	{
		bool flag = MinecraftGuiAssets.Prepare<Texture2D>("MinecraftContainers/Textures/decorated_pot/decorated_pot_base");
		MinecraftItemStack[] array = MinecraftPotDecorations.Parse(Value(state, "minecraft:pot_decorations", "{}"));
		foreach (MinecraftItemStack side in array)
		{
			flag = MinecraftGuiAssets.Prepare<Texture2D>("MinecraftContainers/Textures/decorated_pot/" + Pattern(side)) && flag;
		}
		return flag;
	}

	private static Mesh Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector4 uv, Color color)
	{
		Mesh mesh = new Mesh
		{
			name = "26.3 pot face"
		};
		mesh.vertices = new Vector3[4]
		{
			a / 16f,
			b / 16f,
			c / 16f,
			d / 16f
		};
		mesh.uv = new Vector2[4]
		{
			new Vector2(uv.x, uv.y),
			new Vector2(uv.z, uv.y),
			new Vector2(uv.z, uv.w),
			new Vector2(uv.x, uv.w)
		};
		mesh.triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
		mesh.colors = new Color[4] { color, color, color, color };
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	public static MinecraftBlockModels.Geometry Build(Dictionary<string, string> state = null, bool item = false)
	{
		string text = Value(state, "minecraft:pot_decorations", "{}");
		string text2 = (item ? "north" : Value(state, "horizontal_facing", Value(state, "facing", "north")));
		string key = text2 + text;
		if (cache.TryGetValue(key, out var value))
		{
			return value;
		}
		MinecraftItemStack[] array = MinecraftPotDecorations.Parse(text);
		Mesh mesh = MinecraftEntityModels.Build(new MinecraftEntityModels.Model
		{
			id = "decorated_pot",
			width = 32,
			height = 32
		}, new MinecraftEntityModels.Part
		{
			name = "neck",
			cubes = new MinecraftEntityModels.Cube[2]
			{
				new MinecraftEntityModels.Cube
				{
					uv = new float[2],
					min = new float[3] { 4f, 17f, 4f },
					size = new float[3] { 8f, 3f, 8f },
					inflate = -0.1f
				},
				new MinecraftEntityModels.Cube
				{
					uv = new float[2] { 0f, 5f },
					min = new float[3] { 5f, 20f, 5f },
					size = new float[3] { 6f, 1f, 6f },
					inflate = 0.2f
				}
			}
		});
		Vector3[] vertices = mesh.vertices;
		Color[] array2 = new Color[vertices.Length];
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] += new Vector3(0f, 2.3125f, 1f);
			array2[i] = Color.white;
		}
		mesh.vertices = vertices;
		mesh.colors = array2;
		mesh.RecalculateBounds();
		Color white = Color.white;
		List<CombineInstance> list = new List<CombineInstance>
		{
			new CombineInstance
			{
				mesh = mesh,
				transform = Matrix4x4.identity
			},
			new CombineInstance
			{
				mesh = Quad(new Vector3(1f, 16f, 15f), new Vector3(15f, 16f, 15f), new Vector3(15f, 16f, 1f), new Vector3(1f, 16f, 1f), new Vector4(0.4375f, 19f / 32f, 0.875f, 5f / 32f), white),
				transform = Matrix4x4.identity
			},
			new CombineInstance
			{
				mesh = Quad(new Vector3(1f, 0f, 1f), new Vector3(15f, 0f, 1f), new Vector3(15f, 0f, 15f), new Vector3(1f, 0f, 15f), new Vector4(0f, 5f / 32f, 0.4375f, 19f / 32f), white),
				transform = Matrix4x4.identity
			}
		};
		Mesh mesh2 = new Mesh();
		mesh2.CombineMeshes(list.ToArray(), mergeSubMeshes: true, useMatrices: true);
		float y = FacingAngle(text2);
		Matrix4x4 transform = Matrix4x4.Translate(Vector3.one * 0.5f) * Matrix4x4.Rotate(Quaternion.Euler(0f, y, 0f)) * Matrix4x4.Translate(-Vector3.one * 0.5f);
		Vector4 uv = new Vector4(0.0625f, 0f, 0.9375f, 1f);
		Mesh[] array3 = new Mesh[5]
		{
			mesh2,
			Quad(new Vector3(15f, 0f, 1f), new Vector3(1f, 0f, 1f), new Vector3(1f, 16f, 1f), new Vector3(15f, 16f, 1f), uv, new Color(0.8f, 0.8f, 0.8f)),
			Quad(new Vector3(1f, 0f, 1f), new Vector3(1f, 0f, 15f), new Vector3(1f, 16f, 15f), new Vector3(1f, 16f, 1f), uv, new Color(0.6f, 0.6f, 0.6f)),
			Quad(new Vector3(15f, 0f, 15f), new Vector3(15f, 0f, 1f), new Vector3(15f, 16f, 1f), new Vector3(15f, 16f, 15f), uv, new Color(0.6f, 0.6f, 0.6f)),
			Quad(new Vector3(1f, 0f, 15f), new Vector3(15f, 0f, 15f), new Vector3(15f, 16f, 15f), new Vector3(1f, 16f, 15f), uv, new Color(0.8f, 0.8f, 0.8f))
		};
		CombineInstance[] array4 = new CombineInstance[array3.Length];
		for (int j = 0; j < array3.Length; j++)
		{
			array4[j] = new CombineInstance
			{
				mesh = array3[j],
				transform = transform
			};
		}
		Mesh mesh3 = new Mesh
		{
			name = "26.3 decorated pot"
		};
		mesh3.CombineMeshes(array4, mergeSubMeshes: false, useMatrices: true);
		mesh3.RecalculateNormals();
		mesh3.RecalculateBounds();
		MinecraftBlockModels.Geometry geometry = new MinecraftBlockModels.Geometry();
		geometry.mesh = mesh3;
		geometry.materials = new Material[5]
		{
			Material("decorated_pot_base"),
			Material(Pattern(array[0])),
			Material(Pattern(array[1])),
			Material(Pattern(array[2])),
			Material(Pattern(array[3]))
		};
		value = geometry;
		cache[key] = value;
		foreach (CombineInstance item2 in list)
		{
			UnityEngine.Object.Destroy(item2.mesh);
		}
		Mesh[] array5 = array3;
		for (int k = 0; k < array5.Length; k++)
		{
			UnityEngine.Object.Destroy(array5[k]);
		}
		return value;
	}

	public static GameObject Create(Transform parent, Dictionary<string, string> state, float units)
	{
		GameObject gameObject = new GameObject("26.3 decorated pot");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one * units;
		GameObject gameObject2 = new GameObject("Pot body");
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		MinecraftBlockModels.Geometry geometry = Build(state);
		gameObject2.AddComponent<MeshFilter>().sharedMesh = geometry.mesh;
		gameObject2.AddComponent<MeshRenderer>().sharedMaterials = geometry.materials;
		gameObject.AddComponent<MinecraftDecoratedPotVisual>().Initialize(gameObject2.transform, Rotation(state));
		return gameObject;
	}

	private static float FacingAngle(string facing)
	{
		return facing switch
		{
			"west" => 90, 
			"east" => 270, 
			"south" => 180, 
			_ => 0, 
		};
	}

	public static Quaternion Rotation(Dictionary<string, string> state)
	{
		return Quaternion.Euler(0f, FacingAngle(Value(state, "horizontal_facing", Value(state, "facing", "north"))), 0f);
	}

	public static Matrix4x4 HandTransform(bool left, bool firstPerson)
	{
		return Matrix4x4.Translate(firstPerson ? Vector3.zero : new Vector3(0f, 0.125f, 1f / 32f)) * Matrix4x4.Rotate(Quaternion.Euler(0f, left ? (-90) : 90, 0f)) * Matrix4x4.Scale(Vector3.one * 0.375f);
	}
}
