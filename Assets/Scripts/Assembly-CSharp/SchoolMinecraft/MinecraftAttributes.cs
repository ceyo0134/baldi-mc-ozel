using System;

namespace SchoolMinecraft
{
	[Serializable]
	public class MinecraftAttributes
	{
		public float movementSpeed = 0.1f;

		public float flyingSpeed = 0.05f;

		public float sneakingSpeed = 0.3f;

		public float jumpStrength = 0.42f;

		public float stepHeight = 0.6f;

		public float airDragModifier = 1f;

		public float frictionModifier = 1f;

		public double gravity = 0.08;

		public double safeFallDistance = 3.0;

		public float waterEfficiency;

		public float movementEfficiency;

		public float bounciness;

		public float knockbackResistance;

		public int jumpBoost;

		public int speedLevel;

		public int slownessLevel;

		public int levitationLevel;

		public bool slowFalling;

		public bool dolphinsGrace;

		public bool blindness;

		public bool elytraEquipped;

		public float itemUseMultiplier = 1f;

		public bool usingItem;

		public bool itemAllowsSprint;
	}
}
