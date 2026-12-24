using System;

namespace SchoolMinecraft
{
	public struct DBox
	{
		public DVec min;

		public DVec max;

		public IMinecraftDetailedShape detail;

		public DBox(DVec min, DVec max)
		{
			this.min = min;
			this.max = max;
			detail = null;
		}

		public DBox Move(DVec d)
		{
			return new DBox(min + d, max + d);
		}

		public DBox Expand(DVec d)
		{
			return new DBox(new DVec(min.x + Math.Min(0.0, d.x), min.y + Math.Min(0.0, d.y), min.z + Math.Min(0.0, d.z)), new DVec(max.x + Math.Max(0.0, d.x), max.y + Math.Max(0.0, d.y), max.z + Math.Max(0.0, d.z)));
		}

		public DBox Deflate(double n)
		{
			return new DBox(min + new DVec(n, n, n), max - new DVec(n, n, n));
		}

		public bool Intersects(DBox b)
		{
			if (min.x < b.max.x && max.x > b.min.x && min.y < b.max.y && max.y > b.min.y && min.z < b.max.z && max.z > b.min.z)
			{
				if (b.detail != null)
				{
					return b.detail.Intersects(this);
				}
				return true;
			}
			return false;
		}
	}
}
