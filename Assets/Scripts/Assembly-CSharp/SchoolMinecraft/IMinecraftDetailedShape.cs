using System.Collections.Generic;

namespace SchoolMinecraft
{
	public interface IMinecraftDetailedShape
	{
		bool Intersects(DBox box);

		double ClipAxis(DBox box, int axis, double amount);

		void GetStepCoordinates(List<double> coordinates);
	}
}
