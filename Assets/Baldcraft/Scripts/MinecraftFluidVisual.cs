using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftFluidVisual : MonoBehaviour
{
	private MinecraftPlacedBlock block;

	private BoxCollider volume;

	private MeshFilter filter;

	private Mesh mesh;

	private MeshRenderer meshRenderer;

	private readonly List<Vector3> vertices = new List<Vector3>(24);

	private readonly List<Vector2> uv = new List<Vector2>(24);

	private readonly List<Color> colors = new List<Color>(24);

	private readonly List<int>[] triangles = new List<int>[2]
	{
		new List<int>(36),
		new List<int>(36)
	};

	private readonly Material[] sharedMaterials = new Material[2];

	private readonly float[] previousShape = new float[6];

	private bool hasShape;

	private int previousFaces;

	private string previousPrefix;

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static readonly Vector3Int[] directions = new Vector3Int[6]
	{
		Vector3Int.back,
		Vector3Int.forward,
		Vector3Int.left,
		Vector3Int.right,
		Vector3Int.up,
		Vector3Int.down
	};

	public static int RefreshCount { get; private set; }

	public static int MeshUpdateCount { get; private set; }

	public static int ColliderUpdateCount { get; private set; }

	public static bool TexturesReady
	{
		get
		{
			if (Resources.Load<Texture2D>("MinecraftBlocks/Textures/block/water_flow") != null)
			{
				return Resources.Load<Texture2D>("MinecraftBlocks/Textures/block/lava_flow") != null;
			}
			return false;
		}
	}

	public static void Build(MinecraftPlacedBlock block, MinecraftFluids fluids, bool selectable)
	{
		GameObject gameObject = new GameObject("Minecraft fluid");
		gameObject.transform.SetParent(block.transform, worldPositionStays: false);
		MinecraftFluidVisual minecraftFluidVisual = gameObject.AddComponent<MinecraftFluidVisual>();
		minecraftFluidVisual.block = block;
		minecraftFluidVisual.volume = gameObject.AddComponent<BoxCollider>();
		minecraftFluidVisual.volume.isTrigger = true;
		gameObject.AddComponent<MinecraftFluidVolume>();
		gameObject.AddComponent<MinecraftEnvironmentVolume>().kind = ((block.blockId == "minecraft:lava") ? MinecraftEnvironmentVolume.Kind.Lava : MinecraftEnvironmentVolume.Kind.Water);
		minecraftFluidVisual.filter = gameObject.AddComponent<MeshFilter>();
		minecraftFluidVisual.meshRenderer = gameObject.AddComponent<MeshRenderer>();
		minecraftFluidVisual.Refresh(fluids);
	}

	private static Material Material(string key)
	{
		if (materials.TryGetValue(key, out var value) && value != null)
		{
			return value;
		}
		Texture2D texture2D = Resources.Load<Texture2D>("MinecraftBlocks/Textures/block/" + key);
		Shader shader = Resources.Load<Shader>(key.StartsWith("water", StringComparison.Ordinal) ? "MinecraftBlockTranslucent" : "MinecraftBlock");
		if (shader == null)
		{
			shader = Shader.Find("Unlit/Transparent");
		}
		value = new Material(shader)
		{
			name = "Source fluid " + key,
			mainTexture = texture2D
		};
		if (value.HasProperty("_Cull"))
		{
			value.SetFloat("_Cull", 2f);
		}
		if (texture2D != null)
		{
			texture2D.filterMode = FilterMode.Point;
			texture2D.wrapMode = TextureWrapMode.Clamp;
		}
		materials[key] = value;
		SetFrame(key, value, 0);
		return value;
	}

	public static void Animate(int tick)
	{
		foreach (KeyValuePair<string, Material> material in materials)
		{
			if (material.Value != null)
			{
				SetFrame(material.Key, material.Value, tick);
			}
		}
	}

	private static void SetFrame(string key, Material material, int tick)
	{
		Texture mainTexture = material.mainTexture;
		if (!(mainTexture == null))
		{
			int num = Math.Max(1, mainTexture.height / mainTexture.width);
			int num3;
			if (key == "lava_still")
			{
				int num2 = tick / 2 % 38;
				num3 = ((num2 <= 19) ? num2 : (38 - num2));
			}
			else
			{
				num3 = tick / ((key == "water_still") ? 2 : ((!(key == "lava_flow")) ? 1 : 3));
			}
			num3 %= num;
			float num4 = 1f / (float)num;
			material.mainTextureScale = new Vector2(1f, num4);
			material.mainTextureOffset = new Vector2(0f, 1f - (float)(num3 + 1) * num4);
		}
	}

	public static float AverageHeight(float self, float a, float b, float diagonal)
	{
		if (a >= 1f || b >= 1f || ((a > 0f || b > 0f) && diagonal >= 1f))
		{
			return 1f;
		}
		float sum = 0f;
		float weight = 0f;
		if (a > 0f || b > 0f)
		{
			AddHeight(diagonal, ref sum, ref weight);
		}
		AddHeight(self, ref sum, ref weight);
		AddHeight(a, ref sum, ref weight);
		AddHeight(b, ref sum, ref weight);
		if (!(weight > 0f))
		{
			return 0f;
		}
		return sum / weight;
	}

	private static void AddHeight(float height, ref float sum, ref float weight)
	{
		if (!(height < 0f))
		{
			float num = ((!(height >= 0.8f)) ? 1 : 10);
			sum += height * num;
			weight += num;
		}
	}

	private float Height(MinecraftFluids fluids, Vector3Int cell, string kind)
	{
		if (fluids.At(cell).kind == kind)
		{
			return fluids.Height(cell);
		}
		MinecraftPlacedBlock minecraftPlacedBlock = MinecraftIntegrationManager.Instance.GetComponent<MinecraftBlockWorld>().BlockAt(cell);
		return (!(minecraftPlacedBlock == null) && !MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId).noCollision) ? (-1) : 0;
	}

	private bool Face(MinecraftFluids fluids, Vector3Int direction, string kind)
	{
		if (fluids.At(block.cell + direction).kind == kind)
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = MinecraftIntegrationManager.Instance.GetComponent<MinecraftBlockWorld>().BlockAt(block.cell + direction);
		if (minecraftPlacedBlock != null && !MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId).noOcclusion && MinecraftBlockConnections.IsFaceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, -direction))
		{
			return false;
		}
		if (!MinecraftBlockCatalog.Get(block.blockId).noOcclusion)
		{
			return !MinecraftBlockConnections.IsFaceSolid(block.blockId, block.state, direction);
		}
		return true;
	}

	private bool BackwardTop(MinecraftFluids fluids, string kind)
	{
		MinecraftBlockWorld component = MinecraftIntegrationManager.Instance.GetComponent<MinecraftBlockWorld>();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Vector3Int cell = block.cell + new Vector3Int(i, 1, j);
				if (fluids.At(cell).kind == kind)
				{
					continue;
				}
				MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(cell);
				MinecraftBlockDefinition minecraftBlockDefinition = ((minecraftPlacedBlock != null) ? MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId) : null);
				if (minecraftBlockDefinition == null || minecraftBlockDefinition.noOcclusion)
				{
					return true;
				}
				Vector3Int[] array = directions;
				foreach (Vector3Int direction in array)
				{
					if (!MinecraftBlockConnections.IsFaceSolid(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state, direction))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool Refresh(MinecraftFluids fluids, bool syncPhysics = true)
	{
		if (block == null)
		{
			return false;
		}
		MinecraftFluids.Cell cell = fluids.At(block.cell);
		if (cell.Empty)
		{
			return false;
		}
		RefreshCount++;
		float size = 2.5f;
		float num = fluids.Height(block.cell);
		Vector3 vector = new Vector3(0.5f, num * 0.5f, 0.5f) * size;
		Vector3 vector2 = new Vector3(1f, num, 1f) * size;
		bool flag = volume.center != vector || volume.size != vector2;
		if (flag)
		{
			volume.center = vector;
			volume.size = vector2;
			ColliderUpdateCount++;
		}
		string text = ((cell.kind == "minecraft:lava") ? "lava" : "water");
		float a = Height(fluids, block.cell + Vector3Int.back, cell.kind);
		float a2 = Height(fluids, block.cell + Vector3Int.forward, cell.kind);
		float b = Height(fluids, block.cell + Vector3Int.right, cell.kind);
		float b2 = Height(fluids, block.cell + Vector3Int.left, cell.kind);
		float num2 = ((num >= 1f) ? 1f : AverageHeight(num, a, b2, Height(fluids, block.cell + Vector3Int.back + Vector3Int.left, cell.kind)));
		float num3 = ((num >= 1f) ? 1f : AverageHeight(num, a, b, Height(fluids, block.cell + Vector3Int.back + Vector3Int.right, cell.kind)));
		float num4 = ((num >= 1f) ? 1f : AverageHeight(num, a2, b2, Height(fluids, block.cell + Vector3Int.forward + Vector3Int.left, cell.kind)));
		float num5 = ((num >= 1f) ? 1f : AverageHeight(num, a2, b, Height(fluids, block.cell + Vector3Int.forward + Vector3Int.right, cell.kind)));
		int faceMask = 0;
		for (int i = 0; i < directions.Length; i++)
		{
			if (Face(fluids, directions[i], cell.kind))
			{
				faceMask |= 1 << i;
			}
		}
		if (((uint)faceMask & 0x10u) != 0 && BackwardTop(fluids, cell.kind))
		{
			faceMask |= 64;
		}
		Vector3 vector3 = ((((uint)faceMask & 0x10u) != 0) ? fluids.Flow(block.cell) : Vector3.zero);
		if (hasShape && previousPrefix == text && previousFaces == faceMask && previousShape[0].Equals(num2) && previousShape[1].Equals(num3) && previousShape[2].Equals(num4) && previousShape[3].Equals(num5) && previousShape[4].Equals(vector3.x) && previousShape[5].Equals(vector3.z))
		{
			if (flag && syncPhysics)
			{
				Physics.SyncTransforms();
			}
			return flag;
		}
		vertices.Clear();
		uv.Clear();
		colors.Clear();
		triangles[0].Clear();
		triangles[1].Clear();
		Color tint = ((text == "water") ? new Color(21f / 85f, 0.4627451f, 76f / 85f, 1f) : Color.white);
		Action<Vector3[], Vector2[], int, float, bool> add = delegate(Vector3[] v, Vector2[] u, int material, float shade, bool backFace)
		{
			int count = vertices.Count;
			for (int j = 0; j < 4; j++)
			{
				vertices.Add(v[j] * size);
				uv.Add(new Vector2(u[j].x, 1f - u[j].y));
				colors.Add(new Color(tint.r * shade, tint.g * shade, tint.b * shade, tint.a));
			}
			triangles[material].AddRange(new int[6]
			{
				count,
				count + 1,
				count + 2,
				count,
				count + 2,
				count + 3
			});
			if (backFace)
			{
				triangles[material].AddRange(new int[6]
				{
					count,
					count + 3,
					count + 2,
					count,
					count + 2,
					count + 1
				});
			}
		};
		if (((uint)faceMask & 0x10u) != 0)
		{
			Vector2[] arg = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			};
			int arg2 = 0;
			if (vector3.x != 0f || vector3.z != 0f)
			{
				float f = Mathf.Atan2(vector3.z, vector3.x) - MathF.PI / 2f;
				float num6 = Mathf.Sin(f) * 0.25f;
				float num7 = Mathf.Cos(f) * 0.25f;
				arg = new Vector2[4]
				{
					new Vector2(0.5f - num7 - num6, 0.5f - num7 + num6),
					new Vector2(0.5f - num7 + num6, 0.5f + num7 + num6),
					new Vector2(0.5f + num7 + num6, 0.5f + num7 - num6),
					new Vector2(0.5f + num7 - num6, 0.5f - num7 - num6)
				};
				arg2 = 1;
			}
			add(new Vector3[4]
			{
				new Vector3(0f, num2 - 0.001f, 0f),
				new Vector3(0f, num4 - 0.001f, 1f),
				new Vector3(1f, num5 - 0.001f, 1f),
				new Vector3(1f, num3 - 0.001f, 0f)
			}, arg, arg2, 1f, (faceMask & 0x40) != 0);
		}
		if (((uint)faceMask & 0x20u) != 0)
		{
			add(new Vector3[4]
			{
				new Vector3(0f, 0.001f, 0f),
				new Vector3(1f, 0.001f, 0f),
				new Vector3(1f, 0.001f, 1f),
				new Vector3(0f, 0.001f, 1f)
			}, new Vector2[4]
			{
				Vector2.zero,
				Vector2.right,
				Vector2.one,
				Vector2.up
			}, 0, 0.5f, arg5: false);
		}
		Action<int, float, float, Vector2, Vector2, float> obj = delegate(int face, float h0, float h1, Vector2 p0, Vector2 p1, float shade)
		{
			if ((faceMask & (1 << face)) != 0)
			{
				add(new Vector3[4]
				{
					new Vector3(p0.x, h0, p0.y),
					new Vector3(p1.x, h1, p1.y),
					new Vector3(p1.x, 0.001f, p1.y),
					new Vector3(p0.x, 0.001f, p0.y)
				}, new Vector2[4]
				{
					new Vector2(0f, (1f - h0) * 0.5f),
					new Vector2(0.5f, (1f - h1) * 0.5f),
					new Vector2(0.5f, 0.5f),
					new Vector2(0f, 0.5f)
				}, 1, shade, arg5: true);
			}
		};
		obj(0, num2, num3, new Vector2(0f, 0.001f), new Vector2(1f, 0.001f), 0.8f);
		obj(1, num5, num4, new Vector2(1f, 0.999f), new Vector2(0f, 0.999f), 0.8f);
		obj(2, num4, num2, new Vector2(0.001f, 1f), new Vector2(0.001f, 0f), 0.6f);
		obj(3, num3, num5, new Vector2(0.999f, 0f), new Vector2(0.999f, 1f), 0.6f);
		if (mesh == null)
		{
			mesh = new Mesh
			{
				name = "26.3 " + text + " fluid surface"
			};
			mesh.MarkDynamic();
			filter.sharedMesh = mesh;
		}
		else
		{
			mesh.Clear();
		}
		mesh.SetVertices(vertices);
		mesh.SetUVs(0, uv);
		mesh.SetColors(colors);
		mesh.subMeshCount = 2;
		mesh.SetTriangles(triangles[0], 0);
		mesh.SetTriangles(triangles[1], 1);
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		MeshUpdateCount++;
		if (previousPrefix != text)
		{
			sharedMaterials[0] = Material(text + "_still");
			sharedMaterials[1] = Material(text + "_flow");
			meshRenderer.sharedMaterials = sharedMaterials;
		}
		hasShape = true;
		previousPrefix = text;
		previousFaces = faceMask;
		previousShape[0] = num2;
		previousShape[1] = num3;
		previousShape[2] = num4;
		previousShape[3] = num5;
		previousShape[4] = vector3.x;
		previousShape[5] = vector3.z;
		if (flag && syncPhysics)
		{
			Physics.SyncTransforms();
		}
		return flag;
	}

	private void OnDestroy()
	{
		if (mesh != null)
		{
			UnityEngine.Object.Destroy(mesh);
		}
	}
}
