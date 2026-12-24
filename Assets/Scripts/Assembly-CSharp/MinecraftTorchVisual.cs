using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftTorchVisual : MonoBehaviour
{
	private sealed class Particle
	{
		public GameObject go;

		public Vector3 position;

		public Vector3 velocity;

		public int age;

		public int lifetime;

		public float size;

		public float color;

		public bool smoke;

		public bool dust;
	}

	private readonly List<Particle> particles = new List<Particle>();

	private readonly System.Random random = new System.Random();

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static Mesh quad;

	private MinecraftPlacedBlock block;

	private Light sourceLight;

	public int ParticleCount => particles.Count;

	public int EmissionLevel
	{
		get
		{
			if (!(block != null))
			{
				return 0;
			}
			return LightLevel(block.blockId, block.state);
		}
	}

	public static int LightLevel(string id, Dictionary<string, string> state = null)
	{
		if (!id.Contains("redstone"))
		{
			if (!id.Contains("soul"))
			{
				return 14;
			}
			return 10;
		}
		if (!(MinecraftBlockConnections.Value(state, "lit", "true") == "true"))
		{
			return 0;
		}
		return 7;
	}

	public static Vector3 EmissionPosition(string id, Dictionary<string, string> state = null)
	{
		Vector3 vector = new Vector3(0.5f, 0.7f, 0.5f);
		if (id.EndsWith("wall_torch", StringComparison.Ordinal))
		{
			return vector + (Vector3.up * 0.22f - (Vector3)MinecraftBlockConnections.Facing(MinecraftBlockConnections.Value(state, "facing", "north")) * 0.27f);
		}
		return vector;
	}

	public static MinecraftTorchVisual Create(MinecraftPlacedBlock block)
	{
		GameObject gameObject = new GameObject("Minecraft torch light and particles");
		gameObject.transform.SetParent(block.transform, worldPositionStays: false);
		MinecraftTorchVisual minecraftTorchVisual = gameObject.AddComponent<MinecraftTorchVisual>();
		minecraftTorchVisual.block = block;
		GameObject gameObject2 = new GameObject("Source torch emission");
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		gameObject2.transform.localPosition = EmissionPosition(block.blockId, block.state) * 2.5f;
		minecraftTorchVisual.sourceLight = gameObject2.AddComponent<Light>();
		minecraftTorchVisual.sourceLight.type = LightType.Point;
		minecraftTorchVisual.sourceLight.shadows = LightShadows.None;
		minecraftTorchVisual.RefreshLight();
		return minecraftTorchVisual;
	}

	private void RefreshLight()
	{
		int emissionLevel = EmissionLevel;
		sourceLight.enabled = emissionLevel > 0;
		sourceLight.range = (float)emissionLevel * 2.5f;
		sourceLight.intensity = (float)emissionLevel / 14f * 1.4f;
		sourceLight.color = (block.blockId.Contains("soul") ? new Color(0.3f, 0.85f, 1f) : (block.blockId.Contains("copper") ? new Color(0.3f, 1f, 0.7f) : (block.blockId.Contains("redstone") ? new Color(1f, 0.12f, 0.05f) : new Color(1f, 0.78f, 0.45f))));
		sourceLight.transform.localPosition = EmissionPosition(block.blockId, block.state) * 2.5f;
	}

	private static Material Material(string key)
	{
		if (materials.TryGetValue(key, out var value) && value != null)
		{
			return value;
		}
		value = new Material(Resources.Load<Shader>("MinecraftBlock"))
		{
			name = "26.3 torch particle " + key,
			mainTexture = Resources.Load<Texture2D>("MinecraftDecorations/" + key)
		};
		if (value.mainTexture != null)
		{
			value.mainTexture.filterMode = FilterMode.Point;
			value.mainTexture.wrapMode = TextureWrapMode.Clamp;
		}
		materials[key] = value;
		return value;
	}

	private static Mesh Quad()
	{
		if (quad != null)
		{
			return quad;
		}
		quad = new Mesh
		{
			name = "Minecraft source particle billboard"
		};
		quad.vertices = new Vector3[4]
		{
			new Vector3(-0.5f, -0.5f, 0f),
			new Vector3(0.5f, -0.5f, 0f),
			new Vector3(0.5f, 0.5f, 0f),
			new Vector3(-0.5f, 0.5f, 0f)
		};
		quad.uv = new Vector2[4]
		{
			Vector2.zero,
			Vector2.right,
			Vector2.one,
			Vector2.up
		};
		quad.colors = new Color[4]
		{
			Color.white,
			Color.white,
			Color.white,
			Color.white
		};
		quad.triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
		quad.RecalculateBounds();
		return quad;
	}

	private float RandomFloat()
	{
		return (float)random.NextDouble();
	}

	private void Emit(bool smoke, bool dust)
	{
		if (MinecraftVideoOptions.ShouldSpawnParticle() && particles.Count < 48)
		{
			Particle particle = new Particle
			{
				smoke = smoke,
				dust = dust,
				age = 0,
				lifetime = (int)(8.0 / (random.NextDouble() * 0.8 + 0.2)) + ((!smoke) ? 4 : 0),
				size = (0.1f + RandomFloat() * 0.1f) * (smoke ? 0.75f : 1f),
				color = (smoke ? (RandomFloat() * 0.3f) : 1f)
			};
			particle.position = EmissionPosition(block.blockId, block.state);
			particle.velocity = new Vector3(RandomFloat() - 0.5f, RandomFloat() * 0.5f, RandomFloat() - 0.5f) * (smoke ? 0.01f : 0.002f);
			if (!smoke)
			{
				particle.position += new Vector3(RandomFloat() - RandomFloat(), RandomFloat() - RandomFloat(), RandomFloat() - RandomFloat()) * 0.05f;
			}
			particle.go = new GameObject(smoke ? "Source smoke" : "Source flame");
			particle.go.transform.SetParent(base.transform, worldPositionStays: false);
			particle.go.AddComponent<MeshFilter>().sharedMesh = Quad();
			particle.go.AddComponent<MeshRenderer>();
			particles.Add(particle);
			Render(particle);
		}
	}

	public void Tick(int tick)
	{
		if (block == null)
		{
			return;
		}
		RefreshLight();
		for (int num = particles.Count - 1; num >= 0; num--)
		{
			Particle particle = particles[num];
			if (particle.age++ >= particle.lifetime)
			{
				UnityEngine.Object.Destroy(particle.go);
				particles.RemoveAt(num);
			}
			else
			{
				if (particle.smoke)
				{
					particle.velocity.y += 0.004f;
				}
				particle.position += particle.velocity;
				particle.velocity *= 0.96f;
				Render(particle);
			}
		}
		if (EmissionLevel > 0 && random.Next(4) == 0)
		{
			if (block.blockId.Contains("redstone"))
			{
				Emit(smoke: false, dust: true);
				return;
			}
			Emit(smoke: false, dust: false);
			Emit(smoke: true, dust: false);
		}
	}

	private void Render(Particle p)
	{
		float num = (float)p.age / (float)p.lifetime;
		string key = (p.smoke ? ("generic_" + (7 - Mathf.Clamp(p.age * 8 / p.lifetime, 0, 7))) : (block.blockId.Contains("soul") ? "soul_fire_flame" : (block.blockId.Contains("copper") ? "copper_fire_flame" : "flame")));
		MeshRenderer component = p.go.GetComponent<MeshRenderer>();
		component.sharedMaterial = Material(key);
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetColor("_Color", p.dust ? new Color(1f, 0.05f, 0.01f) : new Color(p.color, p.color, p.color));
		component.SetPropertyBlock(materialPropertyBlock);
		p.go.transform.localPosition = p.position * 2.5f;
		float num2 = p.size * (p.smoke ? Mathf.Clamp01(num * 32f) : (1f - num * num * 0.5f));
		p.go.transform.localScale = Vector3.one * (num2 * 2f * 2.5f);
	}

	private void LateUpdate()
	{
		Camera camera = MinecraftIntegrationManager.Instance?.minecraftCamera;
		if (!(camera != null))
		{
			return;
		}
		foreach (Particle particle in particles)
		{
			if (particle.go != null)
			{
				particle.go.transform.rotation = camera.transform.rotation;
			}
		}
	}
}
