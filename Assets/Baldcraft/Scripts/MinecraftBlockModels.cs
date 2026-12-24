using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

public static class MinecraftBlockModels
{
	[Serializable]
	public sealed class Face
	{
		public string direction;

		public string texture;

		public string cullface;

		public float[] uv;

		public int rotation;

		public int tintIndex = -1;
	}

	[Serializable]
	public sealed class Element
	{
		public float[] from_;

		public float[] to;

		public float[] rotationOrigin;

		public bool shade;

		public bool rotationRescale;

		public string rotationAxis;

		public float rotationAngle;

		public Face[] faces;
	}

	[Serializable]
	public sealed class Model
	{
		public string id;

		public string guiLight;

		public string particle;

		public bool ambientOcclusion;

		public bool specialRenderer;

		public bool generated;

		public Element[] elements;

		public float[] guiTransform;

		public float[] firstRight;

		public float[] firstLeft;

		public float[] thirdRight;

		public float[] thirdLeft;
	}

	[Serializable]
	private sealed class TextureInfo
	{
		public string id;

		public string resource;

		public int width;

		public int height;

		public int frameTime;

		public int[] frames;

		public bool forceTranslucent;

		public bool translucent;
	}

	[Serializable]
	private sealed class ModelFile
	{
		public Model[] models;

		public TextureInfo[] textures;
	}

	public sealed class Geometry
	{
		public Mesh mesh;

		public Material[] materials;

		public bool IsEmpty
		{
			get
			{
				if (!(mesh == null))
				{
					return mesh.vertexCount == 0;
				}
				return true;
			}
		}
	}

	private sealed class Batch
	{
		public Material material;

		public readonly List<Vector3> vertices = new List<Vector3>();

		public readonly List<Vector2> uv = new List<Vector2>();

		public readonly List<Color> colors = new List<Color>();

		public readonly List<int> triangles = new List<int>();
	}

	private sealed class Animation
	{
		public Material material;

		public TextureInfo info;
	}

	private static readonly Dictionary<string, Model> models = new Dictionary<string, Model>();

	private static readonly Dictionary<string, TextureInfo> textures = new Dictionary<string, TextureInfo>();

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static readonly Dictionary<string, Texture2D> loadedTextures = new Dictionary<string, Texture2D>();

	private static readonly Dictionary<string, Geometry> geometries = new Dictionary<string, Geometry>();

	private static readonly Dictionary<string, Material> croppedMaterials = new Dictionary<string, Material>();

	private static readonly List<Animation> animations = new List<Animation>();

	private static bool loaded;

	private static Task<ModelFile> iconCatalogTask;

	private static ModelFile iconCatalog;

	private static int iconModelsAdded;

	private static int iconTexturesAdded;

	private static readonly Dictionary<string, string[]> modelTextureNames = new Dictionary<string, string[]>();

	public static int MeshBuildCount { get; private set; }

	public static int GeometryCacheHits { get; private set; }

	public static int TextureLoadCount { get; private set; }

	public static int ModelCatalogLoadCount { get; private set; }

	public static bool PrepareCatalog()
	{
		if (loaded)
		{
			return true;
		}
		if (iconCatalog == null && iconCatalogTask == null)
		{
			if (!MinecraftGuiAssets.Prepare<TextAsset>("MinecraftBlocks/models"))
			{
				return false;
			}
			TextAsset textAsset = MinecraftGuiAssets.Load<TextAsset>("MinecraftBlocks/models");
			if (textAsset == null)
			{
				return false;
			}
			string json = textAsset.text;
			iconCatalogTask = Task.Run(() => JsonUtility.FromJson<ModelFile>(json));
			return false;
		}
		if (iconCatalog == null)
		{
			if (!iconCatalogTask.IsCompleted)
			{
				return false;
			}
			iconCatalog = iconCatalogTask.GetAwaiter().GetResult();
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		int num = 0;
		while (iconModelsAdded < iconCatalog.models.Length && num++ < 512 && stopwatch.Elapsed.TotalMilliseconds < 0.5)
		{
			Model model = iconCatalog.models[iconModelsAdded++];
			models[model.id] = model;
		}
		while (iconTexturesAdded < iconCatalog.textures.Length && num++ < 512 && stopwatch.Elapsed.TotalMilliseconds < 0.5)
		{
			TextureInfo textureInfo = iconCatalog.textures[iconTexturesAdded++];
			textures[textureInfo.id] = textureInfo;
		}
		if (iconModelsAdded < iconCatalog.models.Length || iconTexturesAdded < iconCatalog.textures.Length)
		{
			return false;
		}
		loaded = true;
		ModelCatalogLoadCount++;
		iconCatalog = null;
		iconCatalogTask = null;
		return true;
	}

	private static void Load()
	{
		if (loaded)
		{
			return;
		}
		ModelFile modelFile = iconCatalog;
		if (modelFile == null && iconCatalogTask != null && iconCatalogTask.Status == TaskStatus.RanToCompletion)
		{
			modelFile = iconCatalogTask.Result;
		}
		if (modelFile == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftBlocks/models");
			if (textAsset == null)
			{
				return;
			}
			modelFile = JsonUtility.FromJson<ModelFile>(textAsset.text);
		}
		loaded = true;
		ModelCatalogLoadCount++;
		iconCatalog = null;
		iconCatalogTask = null;
		Model[] array = modelFile.models;
		foreach (Model model in array)
		{
			models[model.id] = model;
		}
		TextureInfo[] array2 = modelFile.textures;
		foreach (TextureInfo textureInfo in array2)
		{
			textures[textureInfo.id] = textureInfo;
		}
	}

	public static Model GetModel(string id)
	{
		Load();
		if (!models.TryGetValue(MinecraftItemRegistry.NormalizeId(id), out var value))
		{
			return null;
		}
		return value;
	}

	private static string Key(string id, Dictionary<string, string> state)
	{
		if (state == null || state.Count == 0)
		{
			return id;
		}
		List<string> list = new List<string>(state.Keys);
		list.Sort(StringComparer.Ordinal);
		foreach (string item in list)
		{
			id = id + ";" + item + "=" + state[item];
		}
		return id;
	}

	public static bool HasGeometry(string id, Dictionary<string, string> state = null)
	{
		if (MinecraftDecoratedPotModels.Supports(id) || MinecraftCopperStatueModels.Supports(id) || MinecraftBanner.IsBanner(id) || MinecraftContainerModels.Supports(id) || MinecraftMobHeads.Supports(id))
		{
			return true;
		}
		if (MinecraftBlockCatalog.TryGetCustomMaterial(id, out var material))
		{
			return material != null;
		}
		foreach (MinecraftBlockModelReference item in MinecraftBlockCatalog.ModelInstances(id, state))
		{
			Model model = GetModel(item.model);
			if (model != null && model.elements != null && model.elements.Length != 0)
			{
				return true;
			}
		}
		return false;
	}

	public static GameObject Create(Transform parent, string blockId, Dictionary<string, string> state = null, float units = 1f, int hiddenFaces = 0, bool worldSpace = true)
	{
		if (MinecraftDecoratedPotModels.Supports(blockId))
		{
			return MinecraftDecoratedPotModels.Create(parent, state, units);
		}
		if (MinecraftMobHeads.Supports(blockId))
		{
			return MinecraftMobHeads.Create(parent, blockId, state, units);
		}
		if (MinecraftBanner.IsBanner(blockId))
		{
			return MinecraftBanner.Create(parent, blockId, state, units);
		}
		if (MinecraftContainerModels.Supports(blockId))
		{
			return MinecraftContainerModels.Create(parent, blockId, state, units);
		}
		Geometry geometry = (worldSpace ? BuildWorld(blockId, state, hiddenFaces) : Build(blockId, state, hiddenFaces));
		GameObject gameObject = new GameObject("Minecraft block visual " + blockId);
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one * units;
		if (!geometry.IsEmpty)
		{
			gameObject.AddComponent<MeshFilter>().sharedMesh = geometry.mesh;
			gameObject.AddComponent<MeshRenderer>().sharedMaterials = geometry.materials;
		}
		return gameObject;
	}

	public static Geometry Build(string blockId, Dictionary<string, string> state = null, int hiddenFaces = 0)
	{
		return BuildGeometry(blockId, state, hiddenFaces, worldSpace: false);
	}

	public static Geometry BuildWorld(string blockId, Dictionary<string, string> state = null, int hiddenFaces = 0)
	{
		return BuildGeometry(blockId, state, hiddenFaces, worldSpace: true);
	}

	private static Geometry BuildGeometry(string blockId, Dictionary<string, string> state, int hiddenFaces, bool worldSpace)
	{
		if (!MinecraftDecoratedPotModels.Supports(blockId))
		{
			if (!MinecraftCopperStatueModels.Supports(blockId))
			{
				if (!MinecraftMobHeads.Supports(blockId))
				{
					if (!MinecraftContainerModels.Supports(blockId))
					{
						if (!MinecraftBanner.IsBanner(blockId))
						{
							return BuildInternal(blockId, state, null, hiddenFaces, worldSpace);
						}
						return MinecraftBanner.Build(blockId, state);
					}
					return MinecraftContainerModels.Build(blockId, state);
				}
				return MinecraftMobHeads.Build(blockId, state);
			}
			return MinecraftCopperStatueModels.Build(blockId, state);
		}
		return MinecraftDecoratedPotModels.Build(state);
	}

	public static Geometry BuildItem(string blockId, Dictionary<string, string> state = null)
	{
		if (MinecraftDecoratedPotModels.Supports(blockId))
		{
			return MinecraftDecoratedPotModels.Build(state, item: true);
		}
		if (MinecraftCopperStatueModels.Supports(blockId))
		{
			return MinecraftCopperStatueModels.Build(blockId, state, item: true);
		}
		if (MinecraftMobHeads.Supports(blockId))
		{
			return MinecraftMobHeads.Build(blockId, state, item: true);
		}
		if (MinecraftBanner.IsBanner(blockId))
		{
			return MinecraftBanner.Build(blockId, state, item: true);
		}
		if (MinecraftContainerModels.Supports(blockId))
		{
			return MinecraftContainerModels.Build(blockId, state, item: true);
		}
		if (MinecraftPairedBlocks.IsBed(MinecraftItemRegistry.NormalizeId(blockId)))
		{
			return BuildBedItem(blockId);
		}
		if (MinecraftBlockCatalog.TryGetCustomMaterial(blockId, out var _))
		{
			return Build(blockId, state);
		}
		MinecraftItemDefinition minecraftItemDefinition = MinecraftItemRegistry.Get(blockId);
		Model model = ((minecraftItemDefinition != null) ? GetModel(minecraftItemDefinition.modelId) : null);
		if (model != null && model.generated)
		{
			return new Geometry
			{
				materials = new Material[0]
			};
		}
		return BuildInternal(blockId, state, model?.id);
	}

	public static bool PrepareItemIcon(string blockId, Dictionary<string, string> state = null)
	{
		if (MinecraftDecoratedPotModels.Supports(blockId))
		{
			return MinecraftDecoratedPotModels.PrepareIcon(state);
		}
		if (MinecraftBlockCatalog.TryGetCustomMaterial(blockId, out var material) && material != null)
		{
			return true;
		}
		if (MinecraftCopperStatueModels.Supports(blockId))
		{
			return MinecraftCopperStatueModels.PrepareIcon(blockId);
		}
		if (MinecraftMobHeads.Supports(blockId))
		{
			return MinecraftMobHeads.PrepareIcon(blockId);
		}
		if (MinecraftContainerModels.Supports(blockId))
		{
			return MinecraftContainerModels.PrepareIcon(blockId);
		}
		if (MinecraftBanner.IsBanner(blockId))
		{
			return MinecraftBanner.PrepareIcon(blockId, state);
		}
		if (!PrepareCatalog())
		{
			return false;
		}
		bool flag = true;
		if (MinecraftPairedBlocks.IsBed(blockId))
		{
			string[] array = new string[2] { "head", "foot" };
			foreach (string value in array)
			{
				foreach (MinecraftBlockModelReference item in MinecraftBlockCatalog.ModelInstances(blockId, new Dictionary<string, string>
				{
					{ "facing", "north" },
					{ "part", value },
					{ "occupied", "false" }
				}))
				{
					flag = PrepareModelTextures(GetModel(item.model)) && flag;
				}
			}
		}
		else
		{
			Model model = FirstModel(blockId);
			if (model != null && model.generated)
			{
				return true;
			}
			if (model != null)
			{
				flag = PrepareModelTextures(model);
			}
			else
			{
				foreach (MinecraftBlockModelReference item2 in MinecraftBlockCatalog.ModelInstances(blockId, state))
				{
					flag = PrepareModelTextures(GetModel(item2.model)) && flag;
				}
			}
		}
		return flag;
	}

	private static bool PrepareModelTextures(Model model)
	{
		if (model?.elements == null)
		{
			return true;
		}
		bool flag = true;
		if (!modelTextureNames.TryGetValue(model.id, out var value))
		{
			HashSet<string> hashSet = new HashSet<string>();
			Element[] elements = model.elements;
			for (int i = 0; i < elements.Length; i++)
			{
				Face[] faces = elements[i].faces;
				foreach (Face face in faces)
				{
					if (!string.IsNullOrEmpty(face.texture))
					{
						hashSet.Add(face.texture);
					}
				}
			}
			value = new string[hashSet.Count];
			hashSet.CopyTo(value);
			modelTextureNames[model.id] = value;
		}
		string[] array = value;
		for (int i = 0; i < array.Length; i++)
		{
			flag = PrepareTexture(array[i]) && flag;
		}
		return flag;
	}

	private static bool PrepareTexture(string id)
	{
		if (string.IsNullOrEmpty(id) || materials.ContainsKey(id) || loadedTextures.ContainsKey(id) || !textures.TryGetValue(id, out var value))
		{
			return true;
		}
		if (!MinecraftGuiAssets.Prepare<Texture2D>(value.resource))
		{
			return false;
		}
		loadedTextures[id] = MinecraftGuiAssets.Load<Texture2D>(value.resource);
		TextureLoadCount++;
		return true;
	}

	public static bool ItemUsesGeometry(string id)
	{
		if (MinecraftDecoratedPotModels.Supports(id))
		{
			return true;
		}
		string text = MinecraftBlockCatalog.Get(id)?.blockClass;
		if (text == "SchoolDoor")
		{
			return false;
		}
		if (text == "SchoolFurniture")
		{
			return true;
		}
		if (MinecraftCopperStatueModels.Supports(id) || MinecraftMobHeads.Supports(id) || MinecraftContainerModels.Supports(id) || MinecraftBanner.IsBanner(id) || MinecraftPairedBlocks.IsBed(id) || MinecraftBlockCatalog.TryGetCustomMaterial(id, out var _))
		{
			return true;
		}
		Model model = FirstModel(id);
		if (model != null && !model.generated && model.elements != null)
		{
			return model.elements.Length != 0;
		}
		return false;
	}

	private static Geometry BuildBedItem(string id)
	{
		id = MinecraftItemRegistry.NormalizeId(id);
		string key = "bed-item|" + id;
		if (geometries.TryGetValue(key, out var value))
		{
			return value;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<Vector2> list3 = new List<Vector2>();
		List<Color> list4 = new List<Color>();
		List<Material> list5 = new List<Material>();
		List<int[]> list6 = new List<int[]>();
		string[] array = new string[2] { "head", "foot" };
		foreach (string text in array)
		{
			Geometry geometry = Build(id, new Dictionary<string, string>
			{
				{ "facing", "north" },
				{ "part", text },
				{ "occupied", "false" }
			});
			if (geometry.IsEmpty)
			{
				continue;
			}
			int count = list.Count;
			Matrix4x4 matrix4x = ((id == "minecraft:straw_bed") ? Matrix4x4.TRS(new Vector3(1f, 0f, (text == "head") ? 1 : 2), Quaternion.AngleAxis(180f, Vector3.up), Vector3.one) : Matrix4x4.Translate((text == "foot") ? Vector3.forward : Vector3.zero));
			Vector3[] vertices = geometry.mesh.vertices;
			foreach (Vector3 point in vertices)
			{
				list.Add(matrix4x.MultiplyPoint3x4(point));
			}
			vertices = geometry.mesh.normals;
			foreach (Vector3 vector in vertices)
			{
				list2.Add(matrix4x.MultiplyVector(vector));
			}
			list3.AddRange(geometry.mesh.uv);
			list4.AddRange(geometry.mesh.colors);
			for (int k = 0; k < geometry.mesh.subMeshCount; k++)
			{
				int[] triangles = geometry.mesh.GetTriangles(k);
				for (int l = 0; l < triangles.Length; l++)
				{
					triangles[l] += count;
				}
				list6.Add(triangles);
				list5.Add(geometry.materials[k]);
			}
		}
		Mesh mesh = new Mesh
		{
			name = "26.3 composite bed item " + id
		};
		mesh.SetVertices(list);
		mesh.SetNormals(list2);
		mesh.SetUVs(0, list3);
		mesh.SetColors(list4);
		mesh.subMeshCount = list6.Count;
		for (int m = 0; m < list6.Count; m++)
		{
			mesh.SetTriangles(list6[m], m);
		}
		mesh.RecalculateBounds();
		value = new Geometry
		{
			mesh = mesh,
			materials = list5.ToArray()
		};
		geometries[key] = value;
		return value;
	}

	private static Geometry BuildInternal(string blockId, Dictionary<string, string> state, string itemModel, int hiddenFaces = 0, bool worldSpace = false)
	{
		blockId = MinecraftItemRegistry.NormalizeId(blockId);
		Material material;
		bool flag = MinecraftBlockCatalog.TryGetCustomMaterial(blockId, out material) && material != null;
		if (!flag)
		{
			Load();
		}
		IReadOnlyList<MinecraftBlockModelReference> readOnlyList;
		if (!flag)
		{
			if (itemModel == null)
			{
				readOnlyList = MinecraftBlockCatalog.ModelInstances(blockId, state);
			}
			else
			{
				IReadOnlyList<MinecraftBlockModelReference> readOnlyList2 = new MinecraftBlockModelReference[1]
				{
					new MinecraftBlockModelReference
					{
						model = itemModel
					}
				};
				readOnlyList = readOnlyList2;
			}
		}
		else
		{
			IReadOnlyList<MinecraftBlockModelReference> readOnlyList2 = Array.Empty<MinecraftBlockModelReference>();
			readOnlyList = readOnlyList2;
		}
		IReadOnlyList<MinecraftBlockModelReference> readOnlyList3 = readOnlyList;
		StringBuilder stringBuilder = new StringBuilder(blockId);
		stringBuilder.Append((itemModel != null) ? ";item" : ";world");
		stringBuilder.Append(worldSpace ? ";unity-camera" : ";source-camera");
		stringBuilder.Append(";hidden=").Append(hiddenFaces);
		if (flag)
		{
			if (state == null || !state.TryGetValue("school_uv", out var value))
			{
				value = "0,0,0.25,0.25";
			}
			stringBuilder.Append(";school_uv=").Append(value);
		}
		else
		{
			foreach (MinecraftBlockModelReference item in readOnlyList3)
			{
				stringBuilder.Append(';').Append(item.model).Append(':')
					.Append(item.x)
					.Append(':')
					.Append(item.y)
					.Append(':')
					.Append(item.uvlock ? '1' : '0');
			}
			if (blockId == "minecraft:redstone_wire")
			{
				if (state == null || !state.TryGetValue("power", out var value2))
				{
					value2 = "0";
				}
				stringBuilder.Append(";power=").Append(value2);
			}
			if (blockId == "minecraft:melon_stem" || blockId == "minecraft:pumpkin_stem")
			{
				stringBuilder.Append(";age=").Append(MinecraftBlockConnections.Value(state, "age", "0"));
			}
		}
		string text = stringBuilder.ToString();
		if (geometries.TryGetValue(text, out var value3))
		{
			GeometryCacheHits++;
			return value3;
		}
		Dictionary<Material, Batch> dictionary = new Dictionary<Material, Batch>();
		bool reflectWorldUv = worldSpace && !MinecraftPairedBlocks.IsDoor(blockId) && !MinecraftPairedBlocks.IsTrapdoor(blockId) && !MinecraftPairedBlocks.IsBed(blockId);
		if (flag)
		{
			if (state == null || !state.TryGetValue("school_uv", out var value4))
			{
				value4 = "0,0,0.25,0.25";
			}
			string key = blockId + ":" + value4;
			if (!croppedMaterials.TryGetValue(key, out var value5) || value5 == null || value5.mainTexture != material.mainTexture)
			{
				string[] array = value4.Split(',');
				float[] array2 = new float[4] { 0f, 0f, 0.25f, 0.25f };
				if (array.Length == 4)
				{
					for (int i = 0; i < 4; i++)
					{
						if (float.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
						{
							array2[i] = result;
						}
					}
				}
				value5 = new Material(Resources.Load<Shader>("MinecraftBlock") ?? material.shader)
				{
					name = "School tile " + value4,
					mainTexture = material.mainTexture
				};
				if (material.HasProperty("_Color") && value5.HasProperty("_Color"))
				{
					value5.color = material.color;
				}
				value5.mainTextureScale = Vector2.Scale(material.mainTextureScale, new Vector2(array2[2] - array2[0], array2[3] - array2[1]));
				value5.mainTextureOffset = material.mainTextureOffset + Vector2.Scale(material.mainTextureScale, new Vector2(array2[0], array2[1]));
				croppedMaterials[key] = value5;
			}
			material = value5;
			Batch batch2 = (dictionary[material] = new Batch
			{
				material = material
			});
			string[] array3 = new string[6] { "down", "up", "north", "south", "west", "east" };
			foreach (string direction in array3)
			{
				if ((hiddenFaces & FaceBit(Normal(direction))) == 0)
				{
					AddFace(batch2, Vector3.zero, Vector3.one * 16f, new Face
					{
						direction = direction,
						rotation = 0,
						tintIndex = -1
					}, Matrix4x4.identity, Matrix4x4.identity, uvLock: false, shade: true, Color.white, worldSpace);
				}
			}
		}
		else
		{
			foreach (MinecraftBlockModelReference item2 in readOnlyList3)
			{
				Model model = GetModel(item2.model);
				if (model == null || model.elements == null)
				{
					continue;
				}
				Matrix4x4 rotation = Matrix4x4.Rotate(Quaternion.AngleAxis(-item2.y, Vector3.up) * Quaternion.AngleAxis(-item2.x, Vector3.right));
				Element[] elements = model.elements;
				foreach (Element element in elements)
				{
					Vector3 from = V(element.from_);
					Vector3 to = V(element.to);
					Vector3 vector = V(element.rotationOrigin) / 16f;
					Matrix4x4 matrix4x = ElementRotation(element);
					Matrix4x4 element2 = Matrix4x4.Translate(vector) * matrix4x * Matrix4x4.Translate(-vector);
					Face[] faces = element.faces;
					foreach (Face face in faces)
					{
						if (!string.IsNullOrEmpty(face.cullface) && (hiddenFaces & FaceBit(rotation.MultiplyVector(Normal(face.cullface)))) != 0)
						{
							continue;
						}
						Material material2 = MaterialFor(face.texture);
						if (!(material2 == null))
						{
							if (!dictionary.TryGetValue(material2, out var value6))
							{
								value6 = (dictionary[material2] = new Batch
								{
									material = material2
								});
							}
							AddFace(value6, from, to, face, element2, rotation, item2.uvlock, element.shade, Tint(blockId, face.tintIndex, state), reflectWorldUv);
						}
					}
				}
			}
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<Color> list3 = new List<Color>();
		List<int[]> list4 = new List<int[]>();
		List<Material> list5 = new List<Material>();
		foreach (Batch value7 in dictionary.Values)
		{
			int count = list.Count;
			list.AddRange(value7.vertices);
			list2.AddRange(value7.uv);
			list3.AddRange(value7.colors);
			int[] array4 = value7.triangles.ToArray();
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] += count;
			}
			list4.Add(array4);
			list5.Add(value7.material);
		}
		Mesh mesh = null;
		if (list.Count > 0)
		{
			MeshBuildCount++;
			mesh = new Mesh
			{
				name = "26.3 block " + text
			};
			if (list.Count > 65535)
			{
				mesh.indexFormat = IndexFormat.UInt32;
			}
			mesh.SetVertices(list);
			mesh.SetUVs(0, list2);
			mesh.SetColors(list3);
			mesh.subMeshCount = list4.Count;
			for (int m = 0; m < list4.Count; m++)
			{
				mesh.SetTriangles(list4[m], m);
			}
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();
		}
		value3 = new Geometry
		{
			mesh = mesh,
			materials = list5.ToArray()
		};
		geometries[text] = value3;
		return value3;
	}

	private static Matrix4x4 ElementRotation(Element element)
	{
		Vector3 axis = ((element.rotationAxis == "x") ? Vector3.right : ((element.rotationAxis == "y") ? Vector3.up : Vector3.forward));
		Matrix4x4 rotation = Matrix4x4.Rotate(Quaternion.AngleAxis(element.rotationAngle, axis));
		if (element.rotationRescale)
		{
			Func<Vector3, float> func = delegate(Vector3 v)
			{
				Vector3 vector = rotation.MultiplyVector(v);
				return 1f / Mathf.Max(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
			};
			rotation *= Matrix4x4.Scale(new Vector3(func(Vector3.right), func(Vector3.up), func(Vector3.forward)));
		}
		return rotation;
	}

	public static Material ParticleMaterial(string id, Dictionary<string, string> state = null)
	{
		Load();
		if (MinecraftBlockCatalog.TryGetCustomMaterial(id, out var material))
		{
			return material;
		}
		foreach (MinecraftBlockModelReference item in MinecraftBlockCatalog.ModelInstances(id, state))
		{
			Model model = GetModel(item.model);
			Material material2 = ((model != null) ? MaterialFor(model.particle) : null);
			if (material2 != null)
			{
				return material2;
			}
		}
		Geometry geometry = Build(id, state);
		if (geometry.materials == null || geometry.materials.Length == 0)
		{
			return null;
		}
		return geometry.materials[0];
	}

	public static Color ParticleTint(string id, Dictionary<string, string> state = null)
	{
		if (id == "minecraft:grass_block")
		{
			return Color.white;
		}
		foreach (MinecraftBlockModelReference item in MinecraftBlockCatalog.ModelInstances(id, state))
		{
			Model model = GetModel(item.model);
			if (model?.elements == null)
			{
				continue;
			}
			Element[] elements = model.elements;
			for (int i = 0; i < elements.Length; i++)
			{
				Face[] faces = elements[i].faces;
				foreach (Face face in faces)
				{
					if (face.tintIndex >= 0)
					{
						return Tint(id, face.tintIndex, state);
					}
				}
			}
		}
		return Color.white;
	}

	private static Material MaterialFor(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		if (materials.TryGetValue(id, out var value))
		{
			return value;
		}
		if (!textures.TryGetValue(id, out var value2))
		{
			return null;
		}
		if (!loadedTextures.TryGetValue(id, out var value3))
		{
			TextureLoadCount++;
			value3 = Resources.Load<Texture2D>(value2.resource);
			loadedTextures[id] = value3;
		}
		if (value3 == null)
		{
			return null;
		}
		value3.filterMode = FilterMode.Point;
		value3.wrapMode = TextureWrapMode.Clamp;
		Shader shader = Resources.Load<Shader>((value2.forceTranslucent || value2.translucent) ? "MinecraftBlockTranslucent" : "MinecraftBlock");
		value = new Material((shader != null) ? shader : Shader.Find("Sprites/Default"))
		{
			name = "26.3 " + id,
			mainTexture = value3
		};
		materials[id] = value;
		if (value2.frames != null && value2.frames.Length != 0 && value2.height > value2.width)
		{
			animations.Add(new Animation
			{
				material = value,
				info = value2
			});
			SetFrame(value, value2, value2.frames[0]);
		}
		return value;
	}

	private static void SetFrame(Material material, TextureInfo info, int frame)
	{
		float num = (float)info.width / (float)info.height;
		material.mainTextureScale = new Vector2(1f, num);
		material.mainTextureOffset = new Vector2(0f, 1f - (float)(frame + 1) * num);
	}

	public static void UpdateAnimations(int ticks)
	{
		foreach (Animation animation in animations)
		{
			int frame = animation.info.frames[ticks / Math.Max(1, animation.info.frameTime) % animation.info.frames.Length];
			SetFrame(animation.material, animation.info, frame);
		}
	}

	private static void AddFace(Batch batch, Vector3 from, Vector3 to, Face face, Matrix4x4 element, Matrix4x4 rotation, bool uvLock, bool shade, Color tint, bool reflectWorldUv)
	{
		Vector3[] array = Corners(from / 16f, to / 16f, face.direction);
		float[] array2 = ((face.uv != null && face.uv.Length == 4) ? face.uv : DefaultUV(from, to, face.direction));
		Matrix4x4 matrix4x = FaceBasis(face.direction);
		Matrix4x4 matrix4x2 = rotation * matrix4x;
		Matrix4x4 inverse = (FaceBasis(Direction(matrix4x2.MultiplyVector(Vector3.forward))).inverse * matrix4x2).inverse;
		Vector3 normalized = rotation.MultiplyVector(element.inverse.transpose.MultiplyVector(Normal(face.direction))).normalized;
		float num = ((!shade) ? 1f : ((!(Mathf.Abs(normalized.y) > 0.9f)) ? ((Mathf.Abs(normalized.z) > 0.9f) ? 0.8f : 0.6f) : ((normalized.y > 0f) ? 1f : 0.5f)));
		Color item = new Color(tint.r * num, tint.g * num, tint.b * num, 1f);
		int count = batch.vertices.Count;
		for (int i = 0; i < 4; i++)
		{
			int num2 = (i + face.rotation / 90) % 4;
			if (reflectWorldUv)
			{
				num2 = 3 - num2;
			}
			float num3 = array2[(num2 != 0 && num2 != 1) ? 2 : 0] / 16f;
			float num4 = array2[(num2 == 0 || num2 == 3) ? 1 : 3] / 16f;
			if (uvLock)
			{
				Vector3 vector = inverse.MultiplyPoint3x4(new Vector3(num3 - 0.5f, num4 - 0.5f, 0f));
				num3 = vector.x + 0.5f;
				num4 = vector.y + 0.5f;
			}
			Vector3 item2 = rotation.MultiplyPoint3x4(element.MultiplyPoint3x4(array[i]) - Vector3.one * 0.5f) + Vector3.one * 0.5f;
			batch.vertices.Add(item2);
			batch.uv.Add(new Vector2(num3, 1f - num4));
			batch.colors.Add(item);
		}
		batch.triangles.AddRange(new int[6]
		{
			count,
			count + 1,
			count + 2,
			count,
			count + 2,
			count + 3
		});
	}

	private static Vector3[] Corners(Vector3 a, Vector3 b, string side)
	{
		float x = a.x;
		float y = a.y;
		float z = a.z;
		float x2 = b.x;
		float y2 = b.y;
		float z2 = b.z;
		return side switch
		{
			"down" => new Vector3[4]
			{
				new Vector3(x, y, z2),
				new Vector3(x, y, z),
				new Vector3(x2, y, z),
				new Vector3(x2, y, z2)
			}, 
			"up" => new Vector3[4]
			{
				new Vector3(x, y2, z),
				new Vector3(x, y2, z2),
				new Vector3(x2, y2, z2),
				new Vector3(x2, y2, z)
			}, 
			"north" => new Vector3[4]
			{
				new Vector3(x2, y2, z),
				new Vector3(x2, y, z),
				new Vector3(x, y, z),
				new Vector3(x, y2, z)
			}, 
			"south" => new Vector3[4]
			{
				new Vector3(x, y2, z2),
				new Vector3(x, y, z2),
				new Vector3(x2, y, z2),
				new Vector3(x2, y2, z2)
			}, 
			"west" => new Vector3[4]
			{
				new Vector3(x, y2, z),
				new Vector3(x, y, z),
				new Vector3(x, y, z2),
				new Vector3(x, y2, z2)
			}, 
			_ => new Vector3[4]
			{
				new Vector3(x2, y2, z2),
				new Vector3(x2, y, z2),
				new Vector3(x2, y, z),
				new Vector3(x2, y2, z)
			}, 
		};
	}

	private static float[] DefaultUV(Vector3 a, Vector3 b, string direction)
	{
		return direction switch
		{
			"down" => new float[4]
			{
				a.x,
				16f - b.z,
				b.x,
				16f - a.z
			}, 
			"up" => new float[4] { a.x, a.z, b.x, b.z }, 
			"north" => new float[4]
			{
				16f - b.x,
				16f - b.y,
				16f - a.x,
				16f - a.y
			}, 
			"south" => new float[4]
			{
				a.x,
				16f - b.y,
				b.x,
				16f - a.y
			}, 
			"west" => new float[4]
			{
				a.z,
				16f - b.y,
				b.z,
				16f - a.y
			}, 
			_ => new float[4]
			{
				16f - b.z,
				16f - b.y,
				16f - a.z,
				16f - a.y
			}, 
		};
	}

	private static Vector3 Normal(string direction)
	{
		return direction switch
		{
			"west" => Vector3.left, 
			"south" => Vector3.forward, 
			"north" => Vector3.back, 
			"down" => Vector3.down, 
			"up" => Vector3.up, 
			_ => Vector3.right, 
		};
	}

	public static int FaceBit(Vector3 n)
	{
		if (!(Mathf.Abs(n.y) > 0.5f))
		{
			if (!(Mathf.Abs(n.z) > 0.5f))
			{
				if (!(n.x > 0f))
				{
					return 16;
				}
				return 32;
			}
			if (!(n.z > 0f))
			{
				return 4;
			}
			return 8;
		}
		if (!(n.y > 0f))
		{
			return 1;
		}
		return 2;
	}

	private static string Direction(Vector3 n)
	{
		if (!(Mathf.Abs(n.y) > 0.5f))
		{
			if (!(Mathf.Abs(n.z) > 0.5f))
			{
				if (!(n.x > 0f))
				{
					return "west";
				}
				return "east";
			}
			if (!(n.z > 0f))
			{
				return "north";
			}
			return "south";
		}
		if (!(n.y > 0f))
		{
			return "down";
		}
		return "up";
	}

	private static Matrix4x4 FaceBasis(string face)
	{
		return Matrix4x4.Rotate(face switch
		{
			"down" => Quaternion.AngleAxis(90f, Vector3.right), 
			"up" => Quaternion.AngleAxis(-90f, Vector3.right), 
			"north" => Quaternion.AngleAxis(180f, Vector3.up), 
			"west" => Quaternion.AngleAxis(-90f, Vector3.up), 
			"east" => Quaternion.AngleAxis(90f, Vector3.up), 
			_ => Quaternion.identity, 
		});
	}

	private static Vector3 V(float[] value)
	{
		if (value == null || value.Length < 3)
		{
			return Vector3.zero;
		}
		return new Vector3(value[0], value[1], value[2]);
	}

	private static Color Rgb(int rgb)
	{
		return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, byte.MaxValue);
	}

	private static Color Tint(string id, int layer, Dictionary<string, string> state)
	{
		if (layer < 0)
		{
			return Color.white;
		}
		if (id == "minecraft:pink_petals" || id == "minecraft:wildflowers")
		{
			if (layer != 1)
			{
				return Color.white;
			}
			return Rgb(8174955);
		}
		if (layer != 0)
		{
			return Color.white;
		}
		switch (id)
		{
		case "minecraft:spruce_leaves":
			return Rgb(-10380959);
		case "minecraft:birch_leaves":
			return Rgb(-8345771);
		case "minecraft:oak_leaves":
		case "minecraft:jungle_leaves":
		case "minecraft:acacia_leaves":
		case "minecraft:dark_oak_leaves":
		case "minecraft:mangrove_leaves":
		case "minecraft:vine":
			return Rgb(-12012264);
		case "minecraft:leaf_litter":
			return Rgb(-10732494);
		case "minecraft:attached_melon_stem":
		case "minecraft:attached_pumpkin_stem":
			return Rgb(-2046180);
		case "minecraft:melon_stem":
		case "minecraft:pumpkin_stem":
		{
			int result2 = 0;
			if (state != null && state.TryGetValue("age", out var value2))
			{
				int.TryParse(value2, out result2);
			}
			result2 = Mathf.Clamp(result2, 0, 7);
			return new Color32((byte)(result2 * 32), (byte)(255 - result2 * 8), (byte)(result2 * 4), byte.MaxValue);
		}
		case "minecraft:lily_pad":
			return Rgb(-14647248);
		case "minecraft:water":
		case "minecraft:water_cauldron":
		case "minecraft:bubble_column":
			return Rgb(4159204);
		case "minecraft:redstone_wire":
		{
			int result = 0;
			if (state != null && state.TryGetValue("power", out var value))
			{
				int.TryParse(value, out result);
			}
			float num = (float)result / 15f;
			return new Color(num * 0.6f + ((num > 0f) ? 0.4f : 0.3f), Mathf.Clamp01(num * num * 0.7f - 0.5f), Mathf.Clamp01(num * num * 0.6f - 0.7f), 1f);
		}
		case "minecraft:grass_block":
		case "minecraft:large_fern":
		case "minecraft:tall_grass":
		case "minecraft:fern":
		case "minecraft:short_grass":
		case "minecraft:potted_fern":
		case "minecraft:bush":
		case "minecraft:sugar_cane":
			return Rgb(8174955);
		default:
			return Color.white;
		}
	}

	private static Model FirstModel(string id)
	{
		MinecraftItemDefinition minecraftItemDefinition = MinecraftItemRegistry.Get(id);
		if (minecraftItemDefinition != null && !string.IsNullOrEmpty(minecraftItemDefinition.modelId))
		{
			Model model = GetModel(minecraftItemDefinition.modelId);
			if (model != null)
			{
				return model;
			}
		}
		foreach (MinecraftBlockModelReference item in MinecraftBlockCatalog.ModelInstances(id))
		{
			Model model2 = GetModel(item.model);
			if (model2 != null)
			{
				return model2;
			}
		}
		return null;
	}

	public static Matrix4x4 GetGuiTransform(string id)
	{
		if (MinecraftDecoratedPotModels.Supports(id))
		{
			return MinecraftDecoratedPotModels.GuiTransform;
		}
		if (MinecraftCopperStatueModels.Supports(id))
		{
			return Matrix4x4.Translate(new Vector3(0f, 0.125f, 0f)) * Matrix4x4.Rotate(Quaternion.Euler(30f, 45f, 0f)) * Matrix4x4.Scale(Vector3.one * 0.55f);
		}
		if (MinecraftMobHeads.Supports(id))
		{
			return MinecraftMobHeads.GuiTransform(id);
		}
		if (MinecraftBanner.IsBanner(id))
		{
			return MinecraftBanner.GuiTransform;
		}
		if (MinecraftContainerModels.Supports(id))
		{
			return MinecraftContainerModels.GuiTransform;
		}
		Material material;
		return DisplayMatrix((MinecraftBlockCatalog.TryGetCustomMaterial(id, out material) ? null : FirstModel(id))?.guiTransform, left: false, new float[9] { 30f, 225f, 0f, 0f, 0f, 0f, 0.625f, 0.625f, 0.625f });
	}

	public static Matrix4x4 GetHandTransform(string id, bool left, bool firstPerson = true)
	{
		if (MinecraftDecoratedPotModels.Supports(id))
		{
			return MinecraftDecoratedPotModels.HandTransform(left, firstPerson);
		}
		if (MinecraftCopperStatueModels.Supports(id))
		{
			return Matrix4x4.Translate(new Vector3(0f, 0.3125f, 0f)) * Matrix4x4.Rotate(Quaternion.Euler(0f, left ? 45 : (-45), 0f)) * Matrix4x4.Scale(Vector3.one * 0.5f);
		}
		if (MinecraftMobHeads.Supports(id))
		{
			return MinecraftMobHeads.HandTransform(id, left, firstPerson);
		}
		if (MinecraftBanner.IsBanner(id))
		{
			return MinecraftBanner.HandTransform(left, firstPerson);
		}
		if (MinecraftContainerModels.Supports(id))
		{
			return MinecraftContainerModels.HandTransform(left, firstPerson);
		}
		Material material;
		Model model = (MinecraftBlockCatalog.TryGetCustomMaterial(id, out material) ? null : FirstModel(id));
		float[] p = ((model == null) ? null : ((!firstPerson) ? (left ? model.thirdLeft : model.thirdRight) : (left ? model.firstLeft : model.firstRight)));
		object obj;
		if (!firstPerson)
		{
			obj = new float[9]
			{
				75f,
				45f,
				0f,
				0f,
				5f / 32f,
				0f,
				0.375f,
				0.375f,
				0.375f
			};
		}
		else
		{
			obj = new float[9] { 0f, 0f, 0f, 0f, 0f, 0f, 0.4f, 0.4f, 0.4f };
			((float[])obj)[1] = (left ? 225 : 45);
		}
		return DisplayMatrix(p, left, (float[])obj);
	}

	private static Matrix4x4 DisplayMatrix(float[] p, bool left, float[] fallback)
	{
		if (p == null || p.Length != 9)
		{
			p = fallback;
		}
		float num = ((!left) ? 1 : (-1));
		return Matrix4x4.Translate(new Vector3(num * p[3], p[4], p[5])) * Matrix4x4.Rotate(Quaternion.AngleAxis(p[0], Vector3.right) * Quaternion.AngleAxis(num * p[1], Vector3.up) * Quaternion.AngleAxis(num * p[2], Vector3.forward)) * Matrix4x4.Scale(new Vector3(p[6], p[7], p[8]));
	}

	public static void ConvertSourceItemToWorld(Mesh mesh)
	{
		Vector3[] vertices = mesh.vertices;
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i].z = 0f - vertices[i].z;
		}
		mesh.vertices = vertices;
		for (int j = 0; j < mesh.subMeshCount; j++)
		{
			int[] triangles = mesh.GetTriangles(j);
			for (int k = 0; k < triangles.Length; k += 3)
			{
				int num = triangles[k + 1];
				triangles[k + 1] = triangles[k + 2];
				triangles[k + 2] = num;
			}
			mesh.SetTriangles(triangles, j);
		}
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
	}

	public static void Invalidate(string blockId)
	{
		string text = MinecraftItemRegistry.NormalizeId(blockId);
		foreach (string item in new List<string>(geometries.Keys))
		{
			if (item == text || item.StartsWith(text + ";"))
			{
				geometries.Remove(item);
			}
		}
		if (!MinecraftBlockCatalog.TryGetCustomMaterial(text, out var material) || material == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Material> croppedMaterial in croppedMaterials)
		{
			if (!croppedMaterial.Key.StartsWith(text + ":", StringComparison.Ordinal) || croppedMaterial.Value == null)
			{
				continue;
			}
			Material value = croppedMaterial.Value;
			value.mainTexture = material.mainTexture;
			if (material.HasProperty("_Color") && value.HasProperty("_Color"))
			{
				value.color = material.color;
			}
			string[] array = croppedMaterial.Key.Substring(text.Length + 1).Split(',');
			float[] array2 = new float[4] { 0f, 0f, 0.25f, 0.25f };
			if (array.Length == 4)
			{
				for (int i = 0; i < 4; i++)
				{
					if (float.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						array2[i] = result;
					}
				}
			}
			value.mainTextureScale = Vector2.Scale(material.mainTextureScale, new Vector2(array2[2] - array2[0], array2[3] - array2[1]));
			value.mainTextureOffset = material.mainTextureOffset + Vector2.Scale(material.mainTextureScale, new Vector2(array2[0], array2[1]));
		}
	}
}
