using System;
using UnityEngine;

public static class MinecraftThrowableParticles
{
	private static float Scale => 2.5f;

	private static float Gaussian()
	{
		return Mathf.Sqrt(-2f * Mathf.Log(Mathf.Max(1E-07f, UnityEngine.Random.value))) * Mathf.Cos(MathF.PI * 2f * UnityEngine.Random.value);
	}

	public static void Portal(Vector3 point)
	{
		for (int i = 0; i < 32; i++)
		{
			MinecraftVisualEffects.SourceParticle("portal", point + Vector3.up * UnityEngine.Random.value * 2f * Scale, new Vector3(Gaussian(), 0f, Gaussian()) * Scale);
		}
	}

	public static void Potion(Vector3 point, MinecraftItemStack payload)
	{
		Vector3 vector = MinecraftBlockWorld.CellOrigin(MinecraftBlockWorld.WorldCell(point)) + new Vector3(0.5f, 0f, 0.5f) * Scale;
		ItemBreak(vector, new MinecraftItemStack("minecraft:splash_potion"));
		Color color = MinecraftItemTintTextures.ColorOf(MinecraftItemTintTextures.PotionColor(payload));
		bool flag = false;
		MinecraftItemUse.Potion potion = MinecraftItemUse.FindPotion(MinecraftProjectile.PotionId(payload));
		if (potion != null)
		{
			MinecraftItemUse.PotionEffect[] effects = potion.effects;
			foreach (MinecraftItemUse.PotionEffect potionEffect in effects)
			{
				if (potionEffect.id.EndsWith("instant_health") || potionEffect.id.EndsWith("instant_damage"))
				{
					flag = true;
					break;
				}
			}
		}
		for (int j = 0; j < 100; j++)
		{
			float num = UnityEngine.Random.value * 4f;
			float f = UnityEngine.Random.value * MathF.PI * 2f;
			Vector3 vector2 = new Vector3(Mathf.Cos(f) * num, 0.01f + UnityEngine.Random.value * 0.5f, Mathf.Sin(f) * num);
			Color value = color * (0.75f + UnityEngine.Random.value * 0.25f);
			value.a = 1f;
			MinecraftVisualEffects.SourceParticle(flag ? "instant_effect" : "effect", vector + new Vector3(vector2.x * 0.1f, 0.3f, vector2.z * 0.1f) * Scale, vector2 * Scale, 0, value, num);
		}
	}

	public static void Cloud(Vector3 center, float radius, bool waiting, Color color)
	{
		if (!waiting || !(UnityEngine.Random.value < 0.5f))
		{
			int num = (waiting ? 2 : Mathf.CeilToInt(MathF.PI * radius * radius));
			float num2 = (waiting ? 0.2f : radius);
			for (int i = 0; i < num; i++)
			{
				float f = UnityEngine.Random.value * MathF.PI * 2f;
				float num3 = Mathf.Sqrt(UnityEngine.Random.value) * num2;
				Vector3 position = center + new Vector3(Mathf.Cos(f) * num3, 0f, Mathf.Sin(f) * num3) * Scale;
				MinecraftVisualEffects.SourceParticle("entity_effect", position, Vector3.zero, 0, (waiting && UnityEngine.Random.value < 0.5f) ? Color.white : color);
			}
		}
	}

	public static void Wind(Vector3 point)
	{
		for (int i = 0; i < 6; i++)
		{
			MinecraftVisualEffects.SourceParticle("gust", point + UnityEngine.Random.insideUnitSphere * 1.2f * Scale, Vector3.zero);
		}
	}

	public static void ItemBreak(Vector3 point, MinecraftItemStack item)
	{
		MinecraftItemBreakBurst.Create(point, item);
	}
}
