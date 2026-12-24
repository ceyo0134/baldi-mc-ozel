using System;
using UnityEngine;

public sealed class MinecraftDecoratedPotVisual : MonoBehaviour
{
	private Transform model;

	private float elapsed = 2f;

	private bool positive;

	private Quaternion facing = Quaternion.identity;

	public void Initialize(Transform body, Quaternion orientation)
	{
		model = body;
		facing = orientation;
	}

	public void Wobble(bool inserted)
	{
		positive = inserted;
		elapsed = 0f;
	}

	private void LateUpdate()
	{
		if (model == null)
		{
			return;
		}
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if ((object)instance != null && instance.WorldPaused)
		{
			return;
		}
		elapsed += Time.deltaTime;
		float num = elapsed / (positive ? 0.35f : 0.5f);
		Quaternion quaternion = Quaternion.identity;
		if (num < 1f)
		{
			if (positive)
			{
				float num2 = num * MathF.PI * 2f;
				quaternion = Quaternion.AngleAxis(-1.5f * (Mathf.Cos(num2) + 0.5f) * Mathf.Sin(num2 / 2f) * 57.29578f / 64f, Vector3.right) * Quaternion.AngleAxis(Mathf.Sin(num2) * 57.29578f / 64f, Vector3.forward);
			}
			else
			{
				quaternion = Quaternion.Euler(0f, Mathf.Sin((0f - num) * 3f * MathF.PI) * 0.125f * (1f - num) * 57.29578f, 0f);
			}
		}
		quaternion = facing * quaternion * Quaternion.Inverse(facing);
		Vector3 vector = new Vector3(0.5f, 0f, 0.5f);
		model.localRotation = quaternion;
		model.localPosition = vector - quaternion * vector;
	}
}
