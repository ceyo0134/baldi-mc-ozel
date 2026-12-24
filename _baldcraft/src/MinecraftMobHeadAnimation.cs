using UnityEngine;

public sealed class MinecraftMobHeadAnimation : MonoBehaviour
{
	private string id;

	private MinecraftPlacedBlock block;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private int lastTick;

	private int phase;

	private bool powered;

	public void Initialize(string headId, MinecraftPlacedBlock placed)
	{
		id = headId;
		block = placed;
		manager = MinecraftIntegrationManager.Instance;
		motor = ((manager != null) ? manager.GetComponent<MinecraftPlayerController>() : null);
		lastTick = (motor?.Simulation?.ticks).GetValueOrDefault();
	}

	private void LateUpdate()
	{
		if (manager == null || motor == null || motor.Simulation == null || manager.WorldPaused || !manager.isMinecraftMode)
		{
			return;
		}
		int ticks = motor.Simulation.ticks;
		powered = ((block == null) ? (new Vector2(motor.Velocity.x, motor.Velocity.z).sqrMagnitude > 0.01f) : (block.state.TryGetValue("powered", out var value) && value == "true"));
		if (ticks != lastTick)
		{
			if (powered)
			{
				phase += Mathf.Clamp(ticks - lastTick, 0, 20);
			}
			lastTick = ticks;
		}
		MinecraftMobHeads.Animate(base.transform, id, (float)phase + (powered ? motor.RenderAlpha : 0f));
	}
}
