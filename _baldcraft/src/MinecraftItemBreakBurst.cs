using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftItemBreakBurst : MonoBehaviour
{
	private sealed class Piece
	{
		public SpriteRenderer renderer;

		public Sprite sprite;

		public Vector3 position;

		public Vector3 old;

		public Vector3 velocity;

		public int age;

		public int life;
	}

	private readonly List<Piece> pieces = new List<Piece>();

	private Material material;

	private float accumulator;

	public static void Create(Vector3 point, MinecraftItemStack item)
	{
		Texture2D texture2D = MinecraftItemTintTextures.Texture(item) ?? (MinecraftItemRegistry.WorldSprite(item) as Texture2D);
		if (!(texture2D == null))
		{
			GameObject gameObject = new GameObject("Minecraft item fragments");
			gameObject.transform.position = point;
			MinecraftItemBreakBurst minecraftItemBreakBurst = gameObject.AddComponent<MinecraftItemBreakBurst>();
			minecraftItemBreakBurst.material = new Material(Resources.Load<Shader>("MinecraftBlockTranslucent"))
			{
				mainTexture = texture2D
			};
			float num = 2.5f;
			for (int i = 0; i < 8; i++)
			{
				float num2 = (float)texture2D.width * 0.25f;
				float num3 = (float)texture2D.height * 0.25f;
				Sprite sprite = Sprite.Create(texture2D, new Rect(Random.value * ((float)texture2D.width - num2), Random.value * ((float)texture2D.height - num3), num2, num3), new Vector2(0.5f, 0.5f), num2);
				GameObject obj = new GameObject("Item fragment", typeof(SpriteRenderer));
				obj.transform.SetParent(gameObject.transform, worldPositionStays: false);
				SpriteRenderer component = obj.GetComponent<SpriteRenderer>();
				component.sprite = sprite;
				component.sharedMaterial = minecraftItemBreakBurst.material;
				obj.transform.localScale = Vector3.one * 0.1f * num;
				minecraftItemBreakBurst.pieces.Add(new Piece
				{
					renderer = component,
					sprite = sprite,
					position = point,
					old = point,
					velocity = new Vector3(Random.Range(-0.15f, 0.15f), Random.value * 0.2f, Random.Range(-0.15f, 0.15f)) * num,
					life = Random.Range(8, 18)
				});
			}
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
			accumulator += Time.deltaTime;
			while (accumulator >= 0.05f)
			{
				accumulator -= 0.05f;
				for (int num = pieces.Count - 1; num >= 0; num--)
				{
					Piece piece = pieces[num];
					if (++piece.age >= piece.life)
					{
						Object.Destroy(piece.renderer.gameObject);
						Object.Destroy(piece.sprite);
						pieces.RemoveAt(num);
					}
					else
					{
						piece.old = piece.position;
						piece.velocity.y -= 0.099999994f;
						piece.position += piece.velocity;
						piece.velocity *= 0.98f;
					}
				}
			}
			if (pieces.Count != 0)
			{
				foreach (Piece piece2 in pieces)
				{
					piece2.renderer.transform.position = Vector3.Lerp(piece2.old, piece2.position, accumulator / 0.05f);
					if (instance.minecraftCamera != null)
					{
						piece2.renderer.transform.rotation = instance.minecraftCamera.transform.rotation;
					}
				}
				return;
			}
			Object.Destroy(base.gameObject);
		}
	}

	private void OnDestroy()
	{
		foreach (Piece piece in pieces)
		{
			if (piece.sprite != null)
			{
				Object.Destroy(piece.sprite);
			}
		}
		if (material != null)
		{
			Object.Destroy(material);
		}
	}
}
