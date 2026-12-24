using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class MinecraftBanner
{
	[Serializable]
	public sealed class Pattern
	{
		public string id;

		public string asset;

		public string translation;
	}

	[Serializable]
	public sealed class Dye
	{
		public string id;

		public int rgb;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Pattern[] patterns;

		public Dye[] colors;
	}

	public sealed class Layer
	{
		public string pattern;

		public string color;
	}

	private static readonly Dictionary<string, Pattern> patterns = new Dictionary<string, Pattern>();

	private static readonly Dictionary<string, int> colors = new Dictionary<string, int>();

	private static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static readonly Dictionary<string, MinecraftBlockModels.Geometry> geometry = new Dictionary<string, MinecraftBlockModels.Geometry>();

	private static Mesh standingBody;

	private static Mesh wallBody;

	private static Mesh flag;

	private static bool loaded;

	public static readonly string[] StoredComponents = new string[5] { "minecraft:banner_patterns", "minecraft:custom_name", "minecraft:item_name", "minecraft:tooltip_display", "minecraft:rarity" };

	public static int PatternCount
	{
		get
		{
			Load();
			return patterns.Count;
		}
	}

	public static Matrix4x4 GuiTransform => Matrix4x4.Translate(new Vector3(0f, -13f / 64f, 0f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(30f, Vector3.right) * Quaternion.AngleAxis(20f, Vector3.up)) * Matrix4x4.Scale(Vector3.one * 0.5325f);

	private static void Load()
	{
		if (!loaded)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftBanners/catalog");
			if (textAsset == null)
			{
				throw new InvalidOperationException("Source banner catalog is missing");
			}
			Catalog catalog = JsonUtility.FromJson<Catalog>(textAsset.text);
			Pattern[] array = catalog.patterns;
			foreach (Pattern pattern in array)
			{
				patterns[pattern.id] = pattern;
			}
			Dye[] array2 = catalog.colors;
			foreach (Dye dye in array2)
			{
				colors[dye.id] = dye.rgb;
			}
			loaded = true;
		}
	}

	public static bool IsBanner(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return false;
		}
		id = MinecraftItemRegistry.NormalizeId(id);
		if (id.StartsWith("minecraft:", StringComparison.Ordinal) && id.EndsWith("_banner", StringComparison.Ordinal))
		{
			return MinecraftBlockCatalog.Get(id) != null;
		}
		return false;
	}

	public static bool IsWall(string id)
	{
		return id.Contains("_wall_banner");
	}

	public static string BaseColor(string id)
	{
		return id.Replace("minecraft:", "").Replace("_wall_banner", "").Replace("_banner", "");
	}

	public static string ParseColor(string raw)
	{
		Load();
		string text = MinecraftCommandDispatcher.SnbtString(raw);
		if (!colors.ContainsKey(text))
		{
			throw new MinecraftCommandException("Unknown dye color '" + text + "'");
		}
		return text;
	}

	public static List<Layer> ParsePatterns(string raw)
	{
		Load();
		List<Layer> list = new List<Layer>();
		raw = raw.Trim();
		if (raw.Length < 2 || raw[0] != '[' || raw[raw.Length - 1] != ']')
		{
			throw new MinecraftCommandException("Expected list of banner pattern layers");
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(raw.Substring(1, raw.Length - 2), ','))
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(item);
				if (!dictionary.TryGetValue("pattern", out var value) || !dictionary.TryGetValue("color", out var value2))
				{
					throw new MinecraftCommandException("Banner layers require pattern and color");
				}
				string text = MinecraftItemRegistry.NormalizeId(MinecraftCommandDispatcher.SnbtString(value));
				if (!patterns.ContainsKey(text))
				{
					throw new MinecraftCommandException("Unknown banner pattern '" + text + "'");
				}
				list.Add(new Layer
				{
					pattern = text,
					color = ParseColor(value2)
				});
			}
		}
		return list;
	}

	public static string Value(Dictionary<string, string> state, string key, string fallback)
	{
		if (state == null || !state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	public static string PatternKey(Dictionary<string, string> state)
	{
		return Value(state, "minecraft:banner_patterns", "[]");
	}

	public static void CopyToState(MinecraftItemStack item, Dictionary<string, string> state)
	{
		if (item == null || item.components == null || !IsBanner(item.id))
		{
			return;
		}
		string[] storedComponents = StoredComponents;
		foreach (string key in storedComponents)
		{
			if (item.components.TryGetValue(key, out var value))
			{
				state[key] = value;
			}
		}
	}

	public static void CopyToItem(Dictionary<string, string> state, MinecraftItemStack item)
	{
		if (state == null || item == null || !IsBanner(item.id))
		{
			return;
		}
		string[] storedComponents = StoredComponents;
		foreach (string key in storedComponents)
		{
			if (state.TryGetValue(key, out var value))
			{
				item.components[key] = value;
			}
		}
	}

	public static float ClothAngle(float phase)
	{
		return (-0.0125f + 0.01f * Mathf.Cos(Mathf.PI * 2f * phase)) * 180f;
	}

	public static Texture ClothTexture(MinecraftItemStack item)
	{
		return Material(item.id, item.components, cloth: true).mainTexture;
	}

	public static float Phase(Vector3Int cell, long ticks, float partial)
	{
		return ((float)((((long)cell.x * 7L + (long)cell.y * 9L + (long)cell.z * 13L + ticks) % 100 + 100) % 100) + partial) / 100f;
	}

	public static float Yaw(string id, Dictionary<string, string> state)
	{
		if (!IsWall(id))
		{
			int.TryParse(Value(state, "rotation", "8"), out var result);
			return (float)(-result) * 22.5f;
		}
		return Value(state, "facing", "north") switch
		{
			"north" => -180, 
			"west" => -90, 
			"south" => 0, 
			_ => -270, 
		};
	}

	private static Matrix4x4 SourceTransform(string id, Dictionary<string, string> state, bool item)
	{
		return Matrix4x4.TRS(new Vector3(0.5f, 0f, 0.5f), Quaternion.AngleAxis(item ? 0f : Yaw(id, state), Vector3.up), new Vector3(2f / 3f, -2f / 3f, -2f / 3f));
	}

	public static Bounds SelectionBounds(string id, Dictionary<string, string> state)
	{
		if (!IsWall(id))
		{
			return new Bounds(new Vector3(0.5f, 0.5f, 0.5f), new Vector3(0.5f, 1f, 0.5f));
		}
		string text = Value(state, "facing", "north");
		return new Bounds(new Vector3((text == "east") ? 0.0625f : ((text == "west") ? 0.9375f : 0.5f), 25f / 64f, (text == "south") ? 0.0625f : ((text == "north") ? 0.9375f : 0.5f)), new Vector3((text == "east" || text == "west") ? 0.125f : 1f, 25f / 32f, (text == "north" || text == "south") ? 0.125f : 1f));
	}

	public static Matrix4x4 HandTransform(bool left, bool firstPerson)
	{
		return Matrix4x4.Translate(firstPerson ? Vector3.zero : (new Vector3(0f, 2f, 0.5f) / 16f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(left ? (-90) : 90, Vector3.up)) * Matrix4x4.Scale(Vector3.one * 0.375f);
	}

	private static Texture2D Texture(string asset)
	{
		if (textures.TryGetValue(asset, out var value))
		{
			return value;
		}
		TextAsset textAsset = MinecraftGuiAssets.Load<TextAsset>("MinecraftBanners/Textures/" + asset);
		if (textAsset == null)
		{
			throw new InvalidOperationException("Missing source banner texture " + asset);
		}
		value = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false)
		{
			name = "26.3 banner " + asset,
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		value.LoadImage(textAsset.bytes);
		textures[asset] = value;
		return value;
	}

	public static bool PrepareIcon(string id, Dictionary<string, string> state)
	{
		Load();
		bool flag = MinecraftGuiAssets.Prepare<TextAsset>("MinecraftBanners/Textures/banner_base");
		flag = MinecraftGuiAssets.Prepare<TextAsset>("MinecraftBanners/Textures/base") && flag;
		List<Layer> list = ParsePatterns(PatternKey(state));
		for (int i = 0; i < Math.Min(16, list.Count); i++)
		{
			flag = MinecraftGuiAssets.Prepare<TextAsset>("MinecraftBanners/Textures/" + patterns[list[i].pattern].asset) && flag;
		}
		return flag;
	}

	public static Color DyeColor(string id)
	{
		Load();
		int num = colors[id];
		return new Color((float)((num >> 16) & 0xFF) / 255f, (float)((num >> 8) & 0xFF) / 255f, (float)(num & 0xFF) / 255f, 1f);
	}

	private static Material Material(string id, Dictionary<string, string> state, bool cloth)
	{
		Load();
		string text = (cloth ? (BaseColor(id) + ":" + PatternKey(state)) : "pole");
		if (materials.TryGetValue(text, out var value))
		{
			return value;
		}
		Texture2D texture2D = Texture("banner_base");
		if (cloth)
		{
			Color[] pixels = texture2D.GetPixels();
			Overlay(pixels, Texture("base").GetPixels(), DyeColor(BaseColor(id)));
			List<Layer> list = ParsePatterns(PatternKey(state));
			for (int i = 0; i < Math.Min(16, list.Count); i++)
			{
				Overlay(pixels, Texture(patterns[list[i].pattern].asset).GetPixels(), DyeColor(list[i].color));
			}
			texture2D = new Texture2D(64, 64, TextureFormat.RGBA32, mipChain: false)
			{
				name = "26.3 banner cloth " + text,
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
			texture2D.SetPixels(pixels);
			texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		}
		value = new Material(Resources.Load<Shader>("MinecraftBlock"))
		{
			name = "26.3 banner " + text,
			mainTexture = texture2D
		};
		materials[text] = value;
		return value;
	}

	private static void Overlay(Color[] target, Color[] mask, Color dye)
	{
		for (int i = 0; i < target.Length; i++)
		{
			Color color = mask[i] * dye;
			float a = color.a;
			target[i] = new Color(color.r * a + target[i].r * (1f - a), color.g * a + target[i].g * (1f - a), color.b * a + target[i].b * (1f - a), a + target[i].a * (1f - a));
		}
	}

	private static Mesh Body(bool standing)
	{
		if (standing && standingBody != null)
		{
			return standingBody;
		}
		if (!standing && wallBody != null)
		{
			return wallBody;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector2> uv = new List<Vector2>();
		List<int> indices = new List<int>();
		if (standing)
		{
			Cube(list, uv, indices, new Vector3(-1f, -42f, -1f), new Vector3(2f, 42f, 2f), 44f, 0f);
		}
		Cube(list, uv, indices, new Vector3(-10f, standing ? (-44f) : (-20.5f), standing ? (-1f) : 9.5f), new Vector3(20f, 2f, 2f), 0f, 42f);
		Mesh result = Mesh(list, uv, indices, "26.3 banner " + (standing ? "standing" : "wall") + " body");
		if (standing)
		{
			standingBody = result;
		}
		else
		{
			wallBody = result;
		}
		return result;
	}

	private static Mesh Flag()
	{
		if (flag != null)
		{
			return flag;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector2> uv = new List<Vector2>();
		List<int> indices = new List<int>();
		Cube(list, uv, indices, new Vector3(-10f, 0f, -2f), new Vector3(20f, 40f, 1f), 0f, 0f);
		flag = Mesh(list, uv, indices, "26.3 banner cloth20x40x1");
		return flag;
	}

	private static Mesh Mesh(List<Vector3> vertices, List<Vector2> uv, List<int> indices, string name)
	{
		Mesh mesh = new Mesh
		{
			name = name
		};
		mesh.SetVertices(vertices);
		mesh.SetUVs(0, uv);
		mesh.SetTriangles(indices, 0);
		Color32[] array = new Color32[vertices.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		mesh.colors32 = array;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	private static void Cube(List<Vector3> v, List<Vector2> uv, List<int> indices, Vector3 p, Vector3 size, float u, float w)
	{
		Vector3 vector = p + size;
		Vector3 vector2 = p;
		Vector3 vector3 = new Vector3(vector.x, p.y, p.z);
		Vector3 vector4 = new Vector3(vector.x, vector.y, p.z);
		Vector3 vector5 = new Vector3(p.x, vector.y, p.z);
		Vector3 vector6 = new Vector3(p.x, p.y, vector.z);
		Vector3 vector7 = new Vector3(vector.x, p.y, vector.z);
		Vector3 vector8 = vector;
		Vector3 vector9 = new Vector3(p.x, vector.y, vector.z);
		float num = u + size.z;
		float num2 = num + size.x;
		float u2 = num2 + size.x;
		float num3 = num2 + size.z;
		float u3 = num3 + size.x;
		float num4 = w + size.z;
		float v2 = num4 + size.y;
		Face(v, uv, indices, new Vector3[4] { vector7, vector6, vector2, vector3 }, num, w, num2, num4);
		Face(v, uv, indices, new Vector3[4] { vector4, vector5, vector9, vector8 }, num2, num4, u2, w);
		Face(v, uv, indices, new Vector3[4] { vector2, vector6, vector9, vector5 }, u, num4, num, v2);
		Face(v, uv, indices, new Vector3[4] { vector3, vector2, vector5, vector4 }, num, num4, num2, v2);
		Face(v, uv, indices, new Vector3[4] { vector7, vector3, vector4, vector8 }, num2, num4, num3, v2);
		Face(v, uv, indices, new Vector3[4] { vector6, vector7, vector8, vector9 }, num3, num4, u3, v2);
	}

	private static void Face(List<Vector3> v, List<Vector2> uv, List<int> indices, Vector3[] points, float u0, float v0, float u1, float v1)
	{
		int count = v.Count;
		foreach (Vector3 vector in points)
		{
			v.Add(vector / 16f);
		}
		uv.Add(new Vector2(u1 / 64f, 1f - v0 / 64f));
		uv.Add(new Vector2(u0 / 64f, 1f - v0 / 64f));
		uv.Add(new Vector2(u0 / 64f, 1f - v1 / 64f));
		uv.Add(new Vector2(u1 / 64f, 1f - v1 / 64f));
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

	public static MinecraftBlockModels.Geometry Build(string id, Dictionary<string, string> state = null, bool item = false)
	{
		id = MinecraftItemRegistry.NormalizeId(id);
		string text = id + "|" + (item ? "item" : Yaw(id, state).ToString(CultureInfo.InvariantCulture)) + "|" + PatternKey(state);
		if (MinecraftBanner.geometry.TryGetValue(text, out var value))
		{
			return value;
		}
		bool flag = item || !IsWall(id);
		Mesh mesh = Body(flag);
		Mesh mesh2 = Flag();
		Matrix4x4 matrix4x = SourceTransform(id, state, item);
		Matrix4x4 matrix4x2 = Matrix4x4.Translate(new Vector3(0f, flag ? (-44f) : (-20.5f), flag ? 0f : 10.5f) / 16f) * Matrix4x4.Rotate(Quaternion.AngleAxis(ClothAngle(0f), Vector3.right));
		Mesh mesh3 = new Mesh
		{
			name = "26.3 banner " + text
		};
		mesh3.CombineMeshes(new CombineInstance[2]
		{
			new CombineInstance
			{
				mesh = mesh,
				transform = matrix4x
			},
			new CombineInstance
			{
				mesh = mesh2,
				transform = matrix4x * matrix4x2
			}
		}, mergeSubMeshes: false, useMatrices: true);
		mesh3.RecalculateBounds();
		MinecraftBlockModels.Geometry geometry = new MinecraftBlockModels.Geometry();
		geometry.mesh = mesh3;
		geometry.materials = new Material[2]
		{
			Material(id, state, cloth: false),
			Material(id, state, cloth: true)
		};
		value = geometry;
		MinecraftBanner.geometry[text] = value;
		return value;
	}

	public static GameObject Create(Transform parent, string id, Dictionary<string, string> state, float units)
	{
		bool flag = !IsWall(id);
		GameObject gameObject = new GameObject("26.3 banner source model");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one * units;
		GameObject gameObject2 = new GameObject("Source transformation");
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		gameObject2.transform.localPosition = new Vector3(0.5f, 0f, 0.5f);
		gameObject2.transform.localRotation = Quaternion.AngleAxis(Yaw(id, state), Vector3.up);
		gameObject2.transform.localScale = new Vector3(2f / 3f, -2f / 3f, -2f / 3f);
		gameObject2.AddComponent<MeshFilter>().sharedMesh = Body(flag);
		gameObject2.AddComponent<MeshRenderer>().sharedMaterial = Material(id, state, cloth: false);
		GameObject gameObject3 = new GameObject("flag");
		gameObject3.transform.SetParent(gameObject2.transform, worldPositionStays: false);
		gameObject3.transform.localPosition = new Vector3(0f, flag ? (-44f) : (-20.5f), flag ? 0f : 10.5f) / 16f;
		gameObject3.AddComponent<MeshFilter>().sharedMesh = Flag();
		gameObject3.AddComponent<MeshRenderer>().sharedMaterial = Material(id, state, cloth: true);
		gameObject3.transform.localRotation = Quaternion.AngleAxis(ClothAngle(0f), Vector3.right);
		gameObject.AddComponent<MinecraftBannerMotion>().Initialize(gameObject3.transform, parent.GetComponent<MinecraftPlacedBlock>());
		return gameObject;
	}
}
