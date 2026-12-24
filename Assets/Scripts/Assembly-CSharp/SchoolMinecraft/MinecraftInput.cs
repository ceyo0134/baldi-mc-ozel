using System;

namespace SchoolMinecraft
{
	[Serializable]
	public struct MinecraftInput
	{
		public bool forward;

		public bool backward;

		public bool left;

		public bool right;

		public bool jump;

		public bool sneak;

		public bool sprint;

		public float yaw;

		public float pitch;
	}
}
