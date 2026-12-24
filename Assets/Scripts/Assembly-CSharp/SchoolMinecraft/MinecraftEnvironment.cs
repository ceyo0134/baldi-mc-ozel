using System;

namespace SchoolMinecraft
{
	[Serializable]
	public class MinecraftEnvironment
	{
		public float friction = 0.6f;

		public float speedFactor = 1f;

		public float jumpFactor = 1f;

		public float bounce;

		public FluidKind fluid;

		public double fluidDepth;

		public bool eyesInWater;

		public bool waterAtSwimHeight;

		public bool climbable;

		public bool scaffolding;

		public bool web;

		public bool powderSnow;

		public float frostSlowdown;

		public DVec flow;
	}
}
