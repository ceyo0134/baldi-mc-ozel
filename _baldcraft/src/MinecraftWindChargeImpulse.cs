using System;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftWindChargeImpulse : MonoBehaviour
{
	private bool active;

	private double launchY;

	private int graceUntil;

	public static void Begin(MinecraftPlayerController motor, bool preserveLowerImpact = false)
	{
		if (!(motor == null) && motor.Simulation != null)
		{
			MinecraftWindChargeImpulse minecraftWindChargeImpulse = motor.GetComponent<MinecraftWindChargeImpulse>();
			if (minecraftWindChargeImpulse == null)
			{
				minecraftWindChargeImpulse = motor.gameObject.AddComponent<MinecraftWindChargeImpulse>();
			}
			minecraftWindChargeImpulse.launchY = ((preserveLowerImpact && minecraftWindChargeImpulse.active) ? Math.Min(minecraftWindChargeImpulse.launchY, motor.Simulation.position.y) : motor.Simulation.position.y);
			minecraftWindChargeImpulse.active = true;
			minecraftWindChargeImpulse.graceUntil = motor.Simulation.ticks + 40;
		}
	}

	public void ApplyLanding(MinecraftPhysics simulation)
	{
		if (active && simulation != null && simulation.onGround && !(simulation.landingFallDistanceThisTick <= 0f))
		{
			double num = Math.Min(simulation.landingFallDistanceThisTick, launchY - simulation.position.y);
			simulation.fallDamageThisTick = Math.Min(simulation.fallDamageThisTick, Math.Max(0f, (float)Math.Floor(num + 1E-06 - simulation.attributes.safeFallDistance)));
			if (num <= 0.0 || simulation.ticks >= graceUntil || simulation.fallDamageThisTick > 0f)
			{
				ResetContext();
			}
		}
	}

	public void ResetContext()
	{
		active = false;
	}
}
