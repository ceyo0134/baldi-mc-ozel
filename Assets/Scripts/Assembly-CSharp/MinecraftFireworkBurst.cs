using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftFireworkBurst : MonoBehaviour
{
	public sealed class Explosion
	{
		public string shape = "small_ball";

		public int[] colors = new int[1] { 1973019 };

		public int[] fade = Array.Empty<int>();

		public bool trail;

		public bool twinkle;
	}

	private List<Explosion> explosions;

	private Vector3 movement;

	private int life;

	private int lifetime;

	private float accumulator;

	private bool twinkle;

	private static readonly Vector2[] star = new Vector2[6]
	{
		new Vector2(0f, 1f),
		new Vector2(0.3455f, 0.309f),
		new Vector2(0.9511f, 0.309f),
		new Vector2(0.37959185f, -0.1265306f),
		new Vector2(0.6122449f, -0.8040816f),
		new Vector2(0f, -0.35918367f)
	};

	private static readonly Vector2[] creeper = new Vector2[12]
	{
		new Vector2(0f, 0.2f),
		new Vector2(0.2f, 0.2f),
		new Vector2(0.2f, 0.6f),
		new Vector2(0.6f, 0.6f),
		new Vector2(0.6f, 0.2f),
		new Vector2(0.2f, 0.2f),
		new Vector2(0.2f, 0f),
		new Vector2(0.4f, 0f),
		new Vector2(0.4f, -0.6f),
		new Vector2(0.2f, -0.6f),
		new Vector2(0.2f, -0.4f),
		new Vector2(0f, -0.4f)
	};

	private bool Far
	{
		get
		{
			if (MinecraftIntegrationManager.Instance?.minecraftCamera != null)
			{
				return (MinecraftIntegrationManager.Instance.minecraftCamera.transform.position - base.transform.position).sqrMagnitude >= 1600f;
			}
			return false;
		}
	}

	public static List<Explosion> Read(MinecraftItemStack stack, ref int flight)
	{
		List<Explosion> list = new List<Explosion>();
		if (!stack.components.TryGetValue("minecraft:fireworks", out var value))
		{
			return list;
		}
		Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(value);
		flight = 0;
		if (dictionary.TryGetValue("flight_duration", out var value2) && MinecraftCommandDispatcher.TrySnbtInt(value2, out var value3))
		{
			flight = Mathf.Clamp(value3, 0, 255);
		}
		if (!dictionary.TryGetValue("explosions", out var value4) || value4.Length < 2)
		{
			return list;
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(value4.Substring(1, value4.Length - 2), ','))
		{
			if (string.IsNullOrWhiteSpace(item))
			{
				continue;
			}
			Dictionary<string, string> dictionary2 = MinecraftCommandDispatcher.ComponentMap(item);
			Explosion explosion = new Explosion();
			if (dictionary2.TryGetValue("shape", out var value5))
			{
				explosion.shape = MinecraftCommandReader.Unquote(value5);
			}
			if (dictionary2.TryGetValue("colors", out var value6))
			{
				int[] array = Ints(value6);
				if (array.Length != 0)
				{
					explosion.colors = array;
				}
			}
			if (dictionary2.TryGetValue("fade_colors", out var value7))
			{
				explosion.fade = Ints(value7);
			}
			explosion.trail = dictionary2.TryGetValue("has_trail", out var value8) && (value8 == "true" || value8 == "1b");
			explosion.twinkle = dictionary2.TryGetValue("has_twinkle", out var value9) && (value9 == "true" || value9 == "1b");
			list.Add(explosion);
		}
		return list;
	}

	private static int[] Ints(string raw)
	{
		List<int> list = new List<int>();
		if (raw.Length < 2)
		{
			return list.ToArray();
		}
		raw = raw.Substring(1, raw.Length - 2);
		if (raw.StartsWith("I;", StringComparison.OrdinalIgnoreCase))
		{
			raw = raw.Substring(2);
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(raw, ','))
		{
			if (MinecraftCommandDispatcher.TrySnbtInt(item, out var value))
			{
				list.Add(value);
			}
		}
		return list.ToArray();
	}

	public static void Create(Vector3 point, Vector3 movement, List<Explosion> explosions)
	{
		if (explosions.Count != 0)
		{
			GameObject obj = new GameObject("Minecraft firework burst");
			obj.transform.position = point;
			MinecraftFireworkBurst minecraftFireworkBurst = obj.AddComponent<MinecraftFireworkBurst>();
			minecraftFireworkBurst.explosions = explosions;
			minecraftFireworkBurst.movement = movement / 2.5f;
			minecraftFireworkBurst.twinkle = explosions.Exists((Explosion e) => e.twinkle);
			minecraftFireworkBurst.lifetime = explosions.Count * 2 - 1 + (minecraftFireworkBurst.twinkle ? 15 : 0);
		}
	}

	private void Update()
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			if (instance.WorldPaused)
			{
				return;
			}
			accumulator += Time.deltaTime;
			while (accumulator >= 0.05f)
			{
				accumulator -= 0.05f;
				if (life == 0)
				{
					bool flag = explosions.Count >= 3 || explosions.Exists((Explosion e) => e.shape == "large_ball");
					MinecraftAudio.PlayAt("entity.firework_rocket." + (flag ? "large_blast" : "blast") + (Far ? "_far" : ""), base.transform.position, 20f, 0.95f + UnityEngine.Random.value * 0.1f);
				}
				if (life % 2 == 0 && life / 2 < explosions.Count)
				{
					Emit(explosions[life / 2]);
				}
				if (++life > lifetime)
				{
					if (twinkle)
					{
						MinecraftAudio.PlayAt("entity.firework_rocket.twinkle" + (Far ? "_far" : ""), base.transform.position, 20f, 0.9f + UnityEngine.Random.value * 0.15f);
					}
					UnityEngine.Object.Destroy(base.gameObject);
					break;
				}
			}
		}
	}

	private static float Gaussian()
	{
		return Mathf.Sqrt(-2f * Mathf.Log(Mathf.Max(1E-07f, UnityEngine.Random.value))) * Mathf.Cos(MathF.PI * 2f * UnityEngine.Random.value);
	}

	private void Particle(Explosion e, Vector3 velocity)
	{
		Color value = MinecraftItemTintTextures.ColorOf(e.colors[UnityEngine.Random.Range(0, e.colors.Length)]);
		value.a = 0.99f;
		Color? fade = ((e.fade.Length != 0) ? new Color?(MinecraftItemTintTextures.ColorOf(e.fade[UnityEngine.Random.Range(0, e.fade.Length)])) : ((Color?)null));
		MinecraftVisualEffects.SourceParticle("firework", base.transform.position, velocity * 2.5f, 0, value, 1f, fade, e.trail, e.twinkle);
	}

	private void Emit(Explosion e)
	{
		MinecraftVisualEffects.SourceParticle("flash", base.transform.position, Vector3.zero, 0, MinecraftItemTintTextures.ColorOf(e.colors[0]));
		if (e.shape == "star" || e.shape == "creeper")
		{
			Vector2[] array = ((e.shape == "star") ? star : creeper);
			Particle(e, new Vector3(array[0].x, array[0].y, 0f) * 0.5f);
			float num = UnityEngine.Random.value * MathF.PI;
			float num2 = ((e.shape == "creeper") ? 0.034f : 0.34f);
			for (int i = 0; i < 3; i++)
			{
				float f = num + (float)i * MathF.PI * num2;
				for (int j = 1; j < array.Length; j++)
				{
					for (int k = 1; k <= 4; k++)
					{
						Vector2 vector = Vector2.Lerp(array[j - 1], array[j], (float)k / 4f) * 0.5f;
						int[] array2 = new int[2] { -1, 1 };
						foreach (int num3 in array2)
						{
							Particle(e, new Vector3(vector.x * Mathf.Cos(f) * (float)num3, vector.y, vector.x * Mathf.Sin(f) * (float)num3));
						}
					}
				}
			}
			return;
		}
		if (e.shape == "burst")
		{
			float num4 = Gaussian() * 0.05f;
			float num5 = Gaussian() * 0.05f;
			for (int m = 0; m < 70; m++)
			{
				Particle(e, movement * 0.5f + new Vector3(Gaussian() * 0.15f + num4, UnityEngine.Random.value * 0.5f, Gaussian() * 0.15f + num5));
			}
			return;
		}
		int num6 = ((e.shape == "large_ball") ? 4 : 2);
		float num7 = ((e.shape == "large_ball") ? 0.5f : 0.25f);
		for (int n = -num6; n <= num6; n++)
		{
			for (int num8 = -num6; num8 <= num6; num8++)
			{
				for (int num9 = -num6; num9 <= num6; num9++)
				{
					Vector3 vector2 = new Vector3((float)num8 + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.5f, (float)n + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.5f, (float)num9 + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.5f);
					float num10 = vector2.magnitude / num7 + Gaussian() * 0.05f;
					if ((double)Mathf.Abs(num10) > 1E-07)
					{
						Particle(e, vector2 / num10);
					}
					if (n != -num6 && n != num6 && num8 != -num6 && num8 != num6)
					{
						num9 += num6 * 2 - 1;
					}
				}
			}
		}
	}
}
