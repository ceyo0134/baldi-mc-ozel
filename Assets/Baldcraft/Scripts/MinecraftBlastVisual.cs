using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftBlastVisual : MonoBehaviour
{
	private static readonly Sprite[] frames = new Sprite[16];

	private float age;

	private float radius;

	private Material particleMaterial;

	private readonly List<SpriteRenderer> puffs = new List<SpriteRenderer>();

	public static void Spawn(Vector3 center, float radius)
	{
		GameObject obj = new GameObject("Minecraft explosion smoke");
		obj.transform.position = center;
		MinecraftBlastVisual minecraftBlastVisual = obj.AddComponent<MinecraftBlastVisual>();
		minecraftBlastVisual.radius = radius;
		minecraftBlastVisual.Build();
	}

	private void Build()
	{
		for (int i = 0; i < frames.Length; i++)
		{
			if (frames[i] == null)
			{
				Texture2D texture2D = Resources.Load<Texture2D>("MinecraftParticles/explosion_" + i);
				if (texture2D != null)
				{
					texture2D.filterMode = FilterMode.Point;
					texture2D.wrapMode = TextureWrapMode.Clamp;
					frames[i] = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), texture2D.width);
				}
			}
		}
		Shader shader = Resources.Load<Shader>("MinecraftExplosionParticle");
		if (shader != null)
		{
			particleMaterial = new Material(shader);
		}
		for (int j = 0; j < 12; j++)
		{
			GameObject obj = new GameObject("Explosion particle");
			obj.transform.SetParent(base.transform, worldPositionStays: false);
			obj.transform.localPosition = Random.insideUnitSphere * radius * 0.25f;
			SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = frames[0];
			if (particleMaterial != null)
			{
				spriteRenderer.sharedMaterial = particleMaterial;
			}
			float num = 0.4f + Random.value * 0.6f;
			spriteRenderer.color = new Color(num, num, num, 1f);
			puffs.Add(spriteRenderer);
		}
	}

	private void Update()
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			if (instance.WorldPaused)
			{
				return;
			}
			age += Time.deltaTime;
			if (!(age > 0.65f))
			{
				foreach (SpriteRenderer puff in puffs)
				{
					puff.sprite = frames[Mathf.Clamp((int)(age / 0.65f * 16f), 0, 15)];
					puff.transform.localPosition += Vector3.up * Time.deltaTime;
					puff.transform.localScale = Vector3.one * radius * 0.5f;
					if (instance.minecraftCamera != null)
					{
						puff.transform.rotation = instance.minecraftCamera.transform.rotation;
					}
				}
				return;
			}
			Object.Destroy(base.gameObject);
		}
	}

	private void OnDestroy()
	{
		if (particleMaterial != null)
		{
			Object.Destroy(particleMaterial);
		}
	}
}
