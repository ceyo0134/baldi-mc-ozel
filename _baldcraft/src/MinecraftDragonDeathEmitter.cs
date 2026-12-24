using UnityEngine;

public sealed class MinecraftDragonDeathEmitter : MonoBehaviour
{
	private MinecraftIntegrationManager manager;

	private long nextTick;

	private int age;

	public static void Spawn(MinecraftIntegrationManager owner, Vector3 position)
	{
		if (!(owner == null) && !(owner.minecraftController == null))
		{
			GameObject obj = new GameObject("Dragon death explosion emitter");
			obj.transform.position = position;
			MinecraftDragonDeathEmitter minecraftDragonDeathEmitter = obj.AddComponent<MinecraftDragonDeathEmitter>();
			minecraftDragonDeathEmitter.manager = owner;
			minecraftDragonDeathEmitter.nextTick = owner.minecraftController.WorldTickCount + 1;
			minecraftDragonDeathEmitter.Emit();
		}
	}

	private void Emit()
	{
		float unitsPerBlock = manager.minecraftController.unitsPerBlock;
		for (int i = 0; i < 6; i++)
		{
			Vector3 vector = new Vector3(Random.value - Random.value, Random.value - Random.value, Random.value - Random.value) * 4f * unitsPerBlock;
			MinecraftVisualEffects.SourceParticle("explosion", base.transform.position + vector, Vector3.right * ((float)age / 8f) * unitsPerBlock);
		}
		age++;
	}

	private void Update()
	{
		if (manager == null || !manager.isMinecraftMode)
		{
			Object.Destroy(base.gameObject);
		}
		else if (!manager.WorldPaused && !(manager.minecraftController == null))
		{
			long num = manager.minecraftController.WorldTickCount;
			while (age < 8 && num >= nextTick)
			{
				Emit();
				nextTick++;
			}
			if (age >= 8)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
