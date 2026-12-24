using System.Collections.Generic;

namespace SchoolMinecraft
{
	public interface IMinecraftCollisionWorld
	{
		void GetShapes(DBox region, List<DBox> shapes);
	}
}
