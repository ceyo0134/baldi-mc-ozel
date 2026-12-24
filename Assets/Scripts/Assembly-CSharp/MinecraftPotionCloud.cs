using System.Collections.Generic;
using UnityEngine;

public class MinecraftPotionCloud : MonoBehaviour
{
	private MinecraftCombat owner;

	private MinecraftItemStack payload;

	private float radius = 3f;

	private int ticks;

	private int playerLastHit = -100;

	private int lastSimTick;

	private bool playerOwned;

	private Color color;

	private readonly Dictionary<MinecraftNpcHealth, int> victims = new Dictionary<MinecraftNpcHealth, int>();

	public static void Create(MinecraftCombat owner, MinecraftItemStack payload, Vector3 position, bool playerOwned = true)
	{
		GameObject go = new GameObject("Minecraft lingering potion");
		go.transform.position = position;
		MinecraftPotionCloud minecraftPotionCloud = go.AddComponent<MinecraftPotionCloud>();
		minecraftPotionCloud.owner = owner;
		minecraftPotionCloud.payload = payload.Clone();
		minecraftPotionCloud.playerOwned = playerOwned;
		minecraftPotionCloud.lastSimTick = owner.GetComponent<MinecraftPlayerController>().Simulation.ticks;
		minecraftPotionCloud.color = MinecraftItemTintTextures.ColorOf(MinecraftItemTintTextures.PotionColor(payload));
		MinecraftCommandEntity.Register(go, "minecraft:area_effect_cloud", "Area Effect Cloud", 0.5f, () => go.transform.position, (Vector3 p) =>
		{
			go.transform.position = p;
		}, () =>
		{
			Object.Destroy(go);
		});
	}

	private void Update()
	{
		if (owner == null || MinecraftIntegrationManager.Instance == null || !MinecraftIntegrationManager.Instance.isMinecraftMode)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			if (MinecraftIntegrationManager.Instance.WorldPaused)
			{
				return;
			}
			int num = owner.GetComponent<MinecraftPlayerController>().Simulation.ticks;
			if (num < lastSimTick)
			{
				lastSimTick = num;
			}
			while (lastSimTick < num)
			{
				lastSimTick++;
				if (!Tick())
				{
					break;
				}
			}
		}
	}

	private bool Tick()
	{
		ticks++;
		bool flag = ticks < 10;
		MinecraftThrowableParticles.Cloud(base.transform.position, radius, flag, color);
		if (flag)
		{
			return true;
		}
		radius -= 0.005f;
		if (ticks >= 610 || radius < 0.5f)
		{
			Object.Destroy(base.gameObject);
			return false;
		}
		if (ticks % 5 != 0)
		{
			return true;
		}
		float unitsPerBlock = owner.GetComponent<MinecraftPlayerController>().unitsPerBlock;
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item == null || !item.IsAvailable || (victims.TryGetValue(item, out var value) && ticks - value < 20))
			{
				continue;
			}
			Vector3 vector = (item.FeetPosition - base.transform.position) / unitsPerBlock;
			Bounds hitBounds = item.HitBounds;
			if (hitBounds.max.y < base.transform.position.y || hitBounds.min.y > base.transform.position.y + 0.5f * unitsPerBlock || vector.x * vector.x + vector.z * vector.z > radius * radius)
			{
				continue;
			}
			bool flag2 = false;
			foreach (MinecraftItemUse.PotionEffect item2 in MinecraftProjectile.PotionEffects(payload))
			{
				if (!item.undead || (!item2.id.EndsWith("poison") && !item2.id.EndsWith("regeneration")))
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				victims[item] = ticks;
				MinecraftProjectile.ApplyPotion(item, payload, 1f, arrow: false, playerOwned ? new Vector3?(owner.transform.position) : ((Vector3?)null), 0.5f, playerOwned, cloud: true);
				radius -= 0.5f;
				if (radius < 0.5f)
				{
					Object.Destroy(base.gameObject);
					return false;
				}
			}
		}
		Vector3 vector2 = (owner.transform.position - base.transform.position) / unitsPerBlock;
		if (!MinecraftIntegrationManager.Instance.isSpectator && !owner.GetComponent<MinecraftPlayerStats>().IsDead && ticks - playerLastHit >= 20 && vector2.y <= 0.5f && (double)vector2.y + owner.GetComponent<MinecraftPlayerController>().Simulation.Height >= 0.0 && vector2.x * vector2.x + vector2.z * vector2.z <= radius * radius)
		{
			MinecraftProjectile.ApplyPotionPlayer(owner, payload, 1f, 0.5f, cloud: true);
			playerLastHit = ticks;
			radius -= 0.5f;
		}
		if (radius < 0.5f)
		{
			Object.Destroy(base.gameObject);
			return false;
		}
		return true;
	}
}
