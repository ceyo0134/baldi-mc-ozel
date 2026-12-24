using System;

namespace SchoolMinecraft
{
	[Serializable]
	public struct DVec
	{
		public double x;

		public double y;

		public double z;

		public double HorizontalSquared => x * x + z * z;

		public double LengthSquared => HorizontalSquared + y * y;

		public DVec(double x, double y, double z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public static DVec operator +(DVec a, DVec b)
		{
			return new DVec(a.x + b.x, a.y + b.y, a.z + b.z);
		}

		public static DVec operator -(DVec a, DVec b)
		{
			return new DVec(a.x - b.x, a.y - b.y, a.z - b.z);
		}

		public static DVec operator *(DVec a, double b)
		{
			return new DVec(a.x * b, a.y * b, a.z * b);
		}

		public DVec Multiply(double a, double b, double c)
		{
			return new DVec(x * a, y * b, z * c);
		}

		public double Get(int axis)
		{
			return axis switch
			{
				1 => y, 
				0 => x, 
				_ => z, 
			};
		}

		public void Set(int axis, double value)
		{
			switch (axis)
			{
			case 0:
				x = value;
				break;
			case 1:
				y = value;
				break;
			default:
				z = value;
				break;
			}
		}
	}
}
