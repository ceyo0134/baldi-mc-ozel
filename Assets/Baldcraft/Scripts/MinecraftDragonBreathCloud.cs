using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class MinecraftDragonBreathCloud : MonoBehaviour
{
	private MinecraftIntegrationManager manager;

	private MinecraftNpcHealth owner;

	private float radius;

	private float growth;

	private int duration;

	private int amplifier;

	private int ticks;

	private int lastTick;

	private int lastPlayer = -20;

	private readonly Dictionary<MinecraftNpcHealth, int> victims = new Dictionary<MinecraftNpcHealth, int>();

	public static MinecraftDragonBreathCloud Create(MinecraftIntegrationManager manager, MinecraftNpcHealth owner, Vector3 point, float radius, int duration, int amplifier, float growth = 0f)
	{
		GameObject go = new GameObject("Minecraft dragon breath cloud");
		go.transform.position = point;
		MinecraftDragonBreathCloud minecraftDragonBreathCloud = go.AddComponent<MinecraftDragonBreathCloud>();
		minecraftDragonBreathCloud.manager = manager;
		minecraftDragonBreathCloud.owner = owner;
		minecraftDragonBreathCloud.radius = radius;
		minecraftDragonBreathCloud.duration = duration;
		minecraftDragonBreathCloud.amplifier = amplifier;
		minecraftDragonBreathCloud.growth = growth;
		minecraftDragonBreathCloud.lastTick = manager.minecraftController.Simulation.ticks;
		MinecraftCommandEntity.Register(go, "minecraft:area_effect_cloud", "Dragon Breath", 0.5f, () => go.transform.position, delegate(Vector3 p)
		{
			go.transform.position = p;
		}, delegate
		{
			UnityEngine.Object.Destroy(go);
		});
		return minecraftDragonBreathCloud;
	}

	private void Update()
	{
		if (manager == null || !manager.isMinecraftMode)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			if (manager.WorldPaused)
			{
				return;
			}
			int num = manager.minecraftController.Simulation.ticks;
			while (lastTick < num)
			{
				lastTick++;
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
		if (ticks >= duration + 20)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return false;
		}
		float unitsPerBlock = manager.minecraftController.unitsPerBlock;
		bool flag = ticks < 20;
		int num = (flag ? 2 : Mathf.CeilToInt(Mathf.PI * radius * radius));
		for (int i = 0; i < num; i++)
		{
			Vector2 vector = UnityEngine.Random.insideUnitCircle * (flag ? 0.2f : radius) * unitsPerBlock;
			MinecraftVisualEffects.SourceParticle("dragon_breath", base.transform.position + new Vector3(vector.x, 0f, vector.y), Vector3.zero);
		}
		if (flag)
		{
			return true;
		}
		radius += growth;
		if (ticks % 5 != 0)
		{
			return true;
		}
		MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
		foreach (MinecraftNpcHealth minecraftNpcHealth in array)
		{
			if (minecraftNpcHealth == null || !minecraftNpcHealth.IsAvailable || MinecraftEntityWorld.IsBoss(minecraftNpcHealth.EntityId) || (victims.TryGetValue(minecraftNpcHealth, out var value) && ticks - value < 20))
			{
				continue;
			}
			Vector3 vector2 = (minecraftNpcHealth.FeetPosition - base.transform.position) / unitsPerBlock;
			Bounds bodyBounds = minecraftNpcHealth.BodyBounds;
			if (!(vector2.x * vector2.x + vector2.z * vector2.z > radius * radius) && !(bodyBounds.max.y < base.transform.position.y) && !(bodyBounds.min.y > base.transform.position.y + 0.5f * unitsPerBlock))
			{
				victims[minecraftNpcHealth] = ticks;
				if (minecraftNpcHealth.undead)
				{
					minecraftNpcHealth.Heal((float)(4 << amplifier) * 0.5f);
				}
				else
				{
					minecraftNpcHealth.DamageByType((float)(6 << amplifier) * 0.5f, base.transform.position, "minecraft:indirect_magic", playerSource: false, owner);
				}
			}
		}
		Vector3 vector3 = (manager.transform.position - base.transform.position) / unitsPerBlock;
		MinecraftPlayerStats component = manager.GetComponent<MinecraftPlayerStats>();
		if (!manager.isCreative && !manager.isSpectator && !component.IsDead && ticks - lastPlayer >= 20 && vector3.x * vector3.x + vector3.z * vector3.z <= radius * radius && vector3.y <= 0.5f && (double)vector3.y + manager.minecraftController.Simulation.Height >= 0.0)
		{
			lastPlayer = ticks;
			MinecraftDeathMessageContext.Record("minecraft:indirect_magic", owner?.DisplayName, "Dragon's Breath");
			component.DamageByType((float)(6 << amplifier) * 0.5f, "minecraft:indirect_magic", base.transform.position, owner != null);
		}
		return true;
	}
}
