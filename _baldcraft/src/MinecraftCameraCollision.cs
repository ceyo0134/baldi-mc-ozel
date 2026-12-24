using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftCameraCollision
{
	private readonly List<DBox> shapes = new List<DBox>();

	public Vector3 Resolve(MinecraftPlayerController controller, Vector3 eye, Vector3 desired, float radius, int layerMask)
	{
		if (controller == null || controller.World == null)
		{
			return desired;
		}
		double num = Math.Max(0.01, controller.unitsPerBlock);
		double num2 = (double)radius / num;
		DVec dVec = new DVec((double)eye.x / num, (double)eye.y / num, (double)eye.z / num);
		DVec dVec2 = new DVec((double)(desired.x - eye.x) / num, (double)(desired.y - eye.y) / num, (double)(desired.z - eye.z) / num);
		DVec dVec3 = new DVec(num2, num2, num2);
		DBox box = new DBox(dVec - dVec3, dVec + dVec3);
		DBox region = box.Expand(dVec2);
		shapes.Clear();
		controller.World.GetCameraShapes(region, shapes, layerMask);
		double num3 = 1.0;
		foreach (DBox shape in shapes)
		{
			num3 = Math.Min(num3, (shape.detail as MinecraftOrientedShape)?.CameraSweepFraction(box, dVec2) ?? SweepFraction(dVec, dVec2, shape, num2));
		}
		double num4 = Math.Sqrt(dVec2.LengthSquared);
		if (num3 < 1.0 && num4 > 1E-10)
		{
			num3 = Math.Max(0.0, num3 - 0.002 / num4);
		}
		return eye + (desired - eye) * (float)num3;
	}

	private static double SweepFraction(DVec start, DVec movement, DBox shape, double radius)
	{
		double num = double.NegativeInfinity;
		double num2 = double.PositiveInfinity;
		bool flag = true;
		for (int i = 0; i < 3; i++)
		{
			double num3 = start.Get(i);
			double num4 = movement.Get(i);
			double num5 = shape.min.Get(i) - radius;
			double num6 = shape.max.Get(i) + radius;
			flag = flag && num3 > num5 + 1E-07 && num3 < num6 - 1E-07;
			if (Math.Abs(num4) < 1E-12)
			{
				if (num3 <= num5 || num3 >= num6)
				{
					return 1.0;
				}
				continue;
			}
			double num7 = (num5 - num3) / num4;
			double num8 = (num6 - num3) / num4;
			if (num7 > num8)
			{
				double num9 = num7;
				num7 = num8;
				num8 = num9;
			}
			num = Math.Max(num, num7);
			num2 = Math.Min(num2, num8);
			if (num > num2)
			{
				return 1.0;
			}
		}
		if (num2 < 0.0 || num > 1.0)
		{
			return 1.0;
		}
		if (flag)
		{
			DVec dVec = start + movement;
			return (!(dVec.x > shape.min.x - radius) || !(dVec.x < shape.max.x + radius) || !(dVec.y > shape.min.y - radius) || !(dVec.y < shape.max.y + radius) || !(dVec.z > shape.min.z - radius) || !(dVec.z < shape.max.z + radius)) ? 1 : 0;
		}
		if (!(num >= 0.0))
		{
			return 1.0;
		}
		return num;
	}
}
