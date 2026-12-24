using System;
using SchoolMinecraft;
using UnityEngine;

public static class MinecraftHandPose
{
	private static Matrix4x4 Translate(float x, float y, float z)
	{
		return Matrix4x4.Translate(new Vector3(x, y, z));
	}

	private static Matrix4x4 Rotate(float degrees, Vector3 axis)
	{
		return Matrix4x4.Rotate(Quaternion.AngleAxis(degrees, axis));
	}

	public static Matrix4x4 Evaluate(float attack)
	{
		float num = Mathf.Sqrt(attack);
		float num2 = -0.3f * MinecraftPhysics.Sin(num * Mathf.PI);
		float num3 = 0.4f * MinecraftPhysics.Sin(num * (Mathf.PI * 2f));
		float num4 = -0.4f * MinecraftPhysics.Sin(attack * Mathf.PI);
		Matrix4x4 matrix4x = Translate(num2 + 0.64000005f, num3 - 0.6f, num4 - 0.71999997f) * Rotate(45f, Vector3.up) * Rotate(MinecraftPhysics.Sin(num * Mathf.PI) * 70f, Vector3.up) * Rotate(MinecraftPhysics.Sin(attack * attack * Mathf.PI) * -20f, Vector3.forward) * Translate(-1f, 3.6f, 3.5f) * Rotate(120f, Vector3.forward) * Rotate(200f, Vector3.right) * Rotate(-135f, Vector3.up) * Translate(5.6f, 0f, 0f) * Translate(-0.3125f, 0.125f, 0f) * Rotate(18f / Mathf.PI, Vector3.forward);
		Matrix4x4 matrix4x2 = Translate(-0.0625f, -0.125f, 0f) * Matrix4x4.Scale(new Vector3(1f, -1f, 1f));
		return Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * matrix4x * matrix4x2;
	}
}
