using System;
using UnityEngine;

public sealed class MinecraftCommandSource
{
	public MinecraftCommandTarget Executor;

	public Vector3 Position;

	public float Yaw;

	public float Pitch;

	public bool Eyes;

	public string Name = "Server";

	public int PermissionLevel = 4;

	public Action<MinecraftCommandResult> ResultCallback;

	public Action<string> MessageSink;

	public MinecraftCommandSource Copy()
	{
		return new MinecraftCommandSource
		{
			Executor = Executor,
			Position = Position,
			Yaw = Yaw,
			Pitch = Pitch,
			Eyes = Eyes,
			Name = Name,
			PermissionLevel = PermissionLevel,
			ResultCallback = ResultCallback,
			MessageSink = MessageSink
		};
	}

	public static MinecraftCommandSource Player(MinecraftIntegrationManager manager)
	{
		MinecraftCommandTarget minecraftCommandTarget = new MinecraftCommandTarget
		{
			player = manager
		};
		return new MinecraftCommandSource
		{
			Executor = minecraftCommandTarget,
			Position = minecraftCommandTarget.FeetPosition,
			Yaw = minecraftCommandTarget.Transform.eulerAngles.y,
			Pitch = PitchOf(minecraftCommandTarget),
			Name = minecraftCommandTarget.Name,
			PermissionLevel = MinecraftSessionOptions.PermissionLevel(manager)
		};
	}

	public static float PitchOf(MinecraftCommandTarget target)
	{
		if (!target.IsPlayer)
		{
			return Mathf.DeltaAngle(0f, target.Transform.eulerAngles.x);
		}
		return target.player.minecraftCamera.GetComponent<MinecraftCamera>().xRotation;
	}

	public static float YawOf(MinecraftCommandTarget target)
	{
		MinecraftBoat component = target.Transform.GetComponent<MinecraftBoat>();
		if (component != null && component.Data != null)
		{
			return component.Data.yaw;
		}
		MinecraftMinecart component2 = target.Transform.GetComponent<MinecraftMinecart>();
		if (component2 != null && component2.Data != null)
		{
			return component2.Data.yaw;
		}
		return target.Transform.eulerAngles.y;
	}

	public static float EyeHeight(MinecraftCommandTarget target)
	{
		if (target.IsPlayer)
		{
			return target.player.minecraftController.EyeHeight;
		}
		if (target.entity != null)
		{
			return target.entity.HeightBlocks * 0.85f;
		}
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		float num = ((instance != null && instance.minecraftController != null) ? instance.minecraftController.unitsPerBlock : 2.5f);
		return Mathf.Max(0f, target.npc.HitBounds.size.y / num) * 0.85f;
	}

	public Vector3 AnchoredPosition(float scale)
	{
		return Position + ((Eyes && Executor != null) ? (Vector3.up * EyeHeight(Executor) * scale) : Vector3.zero);
	}
}
