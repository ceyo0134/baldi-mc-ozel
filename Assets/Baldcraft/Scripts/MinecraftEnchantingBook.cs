using System;
using UnityEngine;

public sealed class MinecraftEnchantingBook : MonoBehaviour
{
	private static readonly string[] names = new string[7] { "left_lid", "right_lid", "seam", "left_pages", "right_pages", "flip_page1", "flip_page2" };

	private static readonly Vector3[] minima = new Vector3[7]
	{
		new Vector3(-6f, -5f, -0.005f),
		new Vector3(0f, -5f, -0.005f),
		new Vector3(-1f, -5f, 0f),
		new Vector3(0f, -4f, -0.99f),
		new Vector3(0f, -4f, -0.01f),
		new Vector3(0f, -4f, 0f),
		new Vector3(0f, -4f, 0f)
	};

	private static readonly Vector3[] sizes = new Vector3[7]
	{
		new Vector3(6f, 10f, 0.005f),
		new Vector3(6f, 10f, 0.005f),
		new Vector3(2f, 10f, 0.005f),
		new Vector3(5f, 8f, 1f),
		new Vector3(5f, 8f, 1f),
		new Vector3(5f, 8f, 0.005f),
		new Vector3(5f, 8f, 0.005f)
	};

	private static readonly Vector2[] uvs = new Vector2[7]
	{
		new Vector2(0f, 0f),
		new Vector2(16f, 0f),
		new Vector2(12f, 0f),
		new Vector2(0f, 10f),
		new Vector2(12f, 10f),
		new Vector2(24f, 10f),
		new Vector2(24f, 10f)
	};

	private static Mesh[] meshes;

	private static Material material;

	private readonly Transform[] parts = new Transform[7];

	private MinecraftPlacedBlock block;

	private MinecraftIntegrationManager manager;

	private bool preview;

	private float time;

	private float open;

	private float oldOpen;

	private float flip;

	private float oldFlip;

	private float flipTarget;

	private float flipSpeed;

	private float rotation;

	private float oldRotation;

	private float targetRotation;

	private float accumulator;

	public float Open => open;

	public static void Attach(MinecraftPlacedBlock placed)
	{
		if (!(placed == null) && !(placed.blockId != "minecraft:enchanting_table"))
		{
			MinecraftEnchantingBook minecraftEnchantingBook = Create(placed.transform, forPreview: false);
			minecraftEnchantingBook.block = placed;
			minecraftEnchantingBook.transform.localScale = Vector3.one * 2.5f;
			minecraftEnchantingBook.transform.localPosition = new Vector3(0.5f, 0.85f, 0.5f) * 2.5f;
			minecraftEnchantingBook.transform.localRotation = WorldRotation(0f);
		}
	}

	public static MinecraftEnchantingBook Create(Transform parent, bool forPreview)
	{
		EnsureResources();
		GameObject gameObject = new GameObject("Enchanting book");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		MinecraftEnchantingBook minecraftEnchantingBook = gameObject.AddComponent<MinecraftEnchantingBook>();
		minecraftEnchantingBook.preview = forPreview;
		for (int i = 0; i < 7; i++)
		{
			GameObject gameObject2 = new GameObject(names[i]);
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			gameObject2.layer = (forPreview ? 31 : gameObject.layer);
			gameObject2.AddComponent<MeshFilter>().sharedMesh = meshes[i];
			gameObject2.AddComponent<MeshRenderer>().sharedMaterial = material;
			minecraftEnchantingBook.parts[i] = gameObject2.transform;
		}
		minecraftEnchantingBook.Pose(0f, 0f, 0f);
		return minecraftEnchantingBook;
	}

	private static float[] V(Vector3 p)
	{
		return new float[3] { p.x, p.y, p.z };
	}

	private static void EnsureResources()
	{
		if (meshes == null)
		{
			meshes = new Mesh[7];
			MinecraftEntityModels.Model model = new MinecraftEntityModels.Model
			{
				id = "enchanting_book",
				width = 64,
				height = 32
			};
			for (int i = 0; i < 7; i++)
			{
				meshes[i] = MinecraftEntityModels.Build(model, new MinecraftEntityModels.Part
				{
					name = names[i],
					cubes = new MinecraftEntityModels.Cube[1]
					{
						new MinecraftEntityModels.Cube
						{
							uv = new float[2]
							{
								uvs[i].x,
								uvs[i].y
							},
							min = V(minima[i]),
							size = V(sizes[i])
						}
					}
				});
			}
			material = new Material(Resources.Load<Shader>("MinecraftEntity"))
			{
				name = "26.3 enchanting book",
				mainTexture = Resources.Load<Texture2D>("MinecraftEnchanting/book")
			};
		}
	}

	public void Pose(float age, float pageFlip, float openness)
	{
		float num = (Mathf.Sin(age * 0.02f) * 0.1f + 1.25f) * openness;
		float num2 = Mathf.Clamp01(Mathf.Repeat(pageFlip + 0.25f, 1f) * 1.6f - 0.3f);
		float num3 = Mathf.Clamp01(Mathf.Repeat(pageFlip + 0.75f, 1f) * 1.6f - 0.3f);
		for (int i = 0; i < 7; i++)
		{
			parts[i].localRotation = Quaternion.AngleAxis((0f - i switch
			{
				5 => num - num * 2f * num2, 
				4 => 0f - num, 
				3 => num, 
				2 => Mathf.PI / 2f, 
				1 => 0f - num, 
				0 => Mathf.PI + num, 
				_ => num - num * 2f * num3, 
			}) * 57.29578f, Vector3.up);
			parts[i].localPosition = ((i == 0) ? (Vector3.forward / 16f) : ((i == 1) ? (Vector3.back / 16f) : ((i >= 3) ? (Vector3.right * (Mathf.Sin(num) / 16f)) : Vector3.zero)));
		}
	}

	private static Quaternion WorldRotation(float yaw)
	{
		return Quaternion.AngleAxis(0f - yaw, Vector3.up) * Quaternion.AngleAxis(80f, Vector3.forward) * Quaternion.AngleAxis(180f, Vector3.right);
	}

	private void Update()
	{
		if (preview || block == null)
		{
			return;
		}
		if (manager == null)
		{
			manager = UnityEngine.Object.FindObjectOfType<MinecraftIntegrationManager>();
		}
		if (!(manager == null) && manager.isMinecraftMode && !manager.WorldPaused)
		{
			accumulator += Time.deltaTime;
			while (accumulator >= 0.05f)
			{
				accumulator -= 0.05f;
				TickWorld();
			}
			float num = accumulator / 0.05f;
			float num2 = time + num;
			base.transform.localPosition = new Vector3(0.5f, 0.85f + Mathf.Sin(num2 * 0.1f) * 0.01f, 0.5f) * 2.5f;
			base.transform.localRotation = WorldRotation(Mathf.LerpAngle(oldRotation * 57.29578f, rotation * 57.29578f, num));
			Pose(num2, Mathf.Lerp(oldFlip, flip, num), Mathf.Lerp(oldOpen, open, num));
		}
	}

	private void TickWorld()
	{
		oldOpen = open;
		oldRotation = rotation;
		oldFlip = flip;
		time += 1f;
		Vector3 vector = MinecraftBlockWorld.CellOrigin(block.cell) + Vector3.one * 1.25f;
		Vector3 vector2 = manager.transform.position - vector;
		if (vector2.sqrMagnitude < 56.25f)
		{
			targetRotation = Mathf.Atan2(vector2.z, vector2.x);
			open += 0.1f;
			if (open < 0.5f || UnityEngine.Random.Range(0, 40) == 0)
			{
				float num = flipTarget;
				do
				{
					flipTarget += UnityEngine.Random.Range(0, 4) - UnityEngine.Random.Range(0, 4);
				}
				while (num == flipTarget);
			}
		}
		else
		{
			targetRotation += 0.02f;
			open -= 0.1f;
		}
		rotation += Mathf.DeltaAngle(rotation * 57.29578f, targetRotation * 57.29578f) * (Mathf.PI / 180f) * 0.4f;
		open = Mathf.Clamp01(open);
		float num2 = Mathf.Clamp((flipTarget - flip) * 0.4f, -0.2f, 0.2f);
		flipSpeed += (num2 - flipSpeed) * 0.9f;
		flip += flipSpeed;
	}
}
