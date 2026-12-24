using System;
using System.Collections.Generic;
using SchoolMinecraft;

public sealed class MinecraftOrientedShape : IMinecraftDetailedShape
{
	private readonly DVec center;

	private readonly DVec half;

	private readonly DVec[] basis;

	private readonly List<DVec> axes = new List<DVec>();

	public MinecraftOrientedShape(DVec center, DVec half, DVec x, DVec y, DVec z)
	{
		this.center = center;
		this.half = half;
		basis = new DVec[3] { x, y, z };
		DVec[] array = new DVec[3]
		{
			new DVec(1.0, 0.0, 0.0),
			new DVec(0.0, 1.0, 0.0),
			new DVec(0.0, 0.0, 1.0)
		};
		axes.AddRange(array);
		axes.AddRange(basis);
		DVec[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			DVec dVec = array2[i];
			DVec[] array3 = basis;
			for (int j = 0; j < array3.Length; j++)
			{
				DVec dVec2 = array3[j];
				DVec dVec3 = new DVec(dVec.y * dVec2.z - dVec.z * dVec2.y, dVec.z * dVec2.x - dVec.x * dVec2.z, dVec.x * dVec2.y - dVec.y * dVec2.x);
				if (dVec3.LengthSquared > 1E-16)
				{
					axes.Add(dVec3 * (1.0 / Math.Sqrt(dVec3.LengthSquared)));
				}
			}
		}
	}

	private static double Dot(DVec a, DVec b)
	{
		return a.x * b.x + a.y * b.y + a.z * b.z;
	}

	private double Radius(DVec axis, DVec boxHalf)
	{
		return Math.Abs(axis.x) * boxHalf.x + Math.Abs(axis.y) * boxHalf.y + Math.Abs(axis.z) * boxHalf.z + Math.Abs(Dot(axis, basis[0])) * half.x + Math.Abs(Dot(axis, basis[1])) * half.y + Math.Abs(Dot(axis, basis[2])) * half.z;
	}

	public bool Intersects(DBox box)
	{
		DVec a = (box.min + box.max) * 0.5 - center;
		DVec boxHalf = (box.max - box.min) * 0.5;
		foreach (DVec axis in axes)
		{
			if (Math.Abs(Dot(a, axis)) >= Radius(axis, boxHalf) - 1E-07)
			{
				return false;
			}
		}
		return true;
	}

	public double ClipAxis(DBox box, int direction, double amount)
	{
		DVec a = (box.min + box.max) * 0.5 - center;
		DVec boxHalf = (box.max - box.min) * 0.5;
		double num = double.NegativeInfinity;
		double num2 = double.PositiveInfinity;
		foreach (DVec axis in axes)
		{
			double num3 = Dot(a, axis);
			double num4 = Radius(axis, boxHalf);
			double num5 = axis.Get(direction) * amount;
			if (Math.Abs(num5) < 1E-12)
			{
				if (Math.Abs(num3) >= num4 - 1E-07)
				{
					return amount;
				}
				continue;
			}
			double num6 = (0.0 - num4 - num3) / num5;
			double num7 = (num4 - num3) / num5;
			if (num6 > num7)
			{
				double num8 = num6;
				num6 = num7;
				num7 = num8;
			}
			num = Math.Max(num, num6);
			num2 = Math.Min(num2, num7);
			if (num > num2)
			{
				return amount;
			}
		}
		if (num < -1E-07 || num > 1.0 || num2 < 0.0)
		{
			return amount;
		}
		return amount * Math.Max(0.0, num);
	}

	public double CameraSweepFraction(DBox box, DVec movement)
	{
		DVec a = (box.min + box.max) * 0.5 - center;
		DVec boxHalf = (box.max - box.min) * 0.5;
		double num = double.NegativeInfinity;
		double num2 = double.PositiveInfinity;
		foreach (DVec axis in axes)
		{
			double num3 = Dot(a, axis);
			double num4 = Radius(axis, boxHalf);
			double num5 = Dot(movement, axis);
			if (Math.Abs(num5) < 1E-12)
			{
				if (Math.Abs(num3) >= num4 - 1E-07)
				{
					return 1.0;
				}
				continue;
			}
			double num6 = (0.0 - num4 - num3) / num5;
			double num7 = (num4 - num3) / num5;
			if (num6 > num7)
			{
				double num8 = num6;
				num6 = num7;
				num7 = num8;
			}
			num = Math.Max(num, num6);
			num2 = Math.Min(num2, num7);
			if (num > num2)
			{
				return 1.0;
			}
		}
		if (num2 < 0.0 || num > 1.0)
		{
			return 1.0;
		}
		if (num < 0.0)
		{
			return (!Intersects(box.Move(movement))) ? 1 : 0;
		}
		return Math.Max(0.0, num);
	}

	public void GetStepCoordinates(List<double> coordinates)
	{
		for (int i = 0; i < 8; i++)
		{
			coordinates.Add(center.y + basis[0].y * half.x * (double)((((uint)i & (true ? 1u : 0u)) != 0) ? 1 : (-1)) + basis[1].y * half.y * (double)((((uint)i & 2u) != 0) ? 1 : (-1)) + basis[2].y * half.z * (double)((((uint)i & 4u) != 0) ? 1 : (-1)));
		}
	}
}
