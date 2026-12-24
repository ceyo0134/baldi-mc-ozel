using System;

[Serializable]
public sealed class MinecraftItemDefinition
{
	public string id;

	public string displayName;

	public string icon;

	public string remainder;

	public string damageResistantTag;

	public string modelId;

	public int maxStack = 64;

	public int maxDamage;

	public int equipmentSlot = -1;

	public int nutrition;

	public int useDurationTicks = 32;

	public int schoolItemId;

	public float attackDamage = 1f;

	public float attackSpeed = 4f;

	public float armor;

	public float toughness;

	public float knockbackResistance;

	public float saturationModifier;

	public float disableBlockingSeconds;

	public float minAttackCharge;

	public int durabilityPerAttack;

	public bool edible;

	public bool alwaysEdible;

	public bool sword;

	public bool axe;

	public bool shield;

	public bool elytra;

	public bool bow;

	public bool crossbow;

	public bool trident;

	public bool mace;

	public bool spear;

	public bool sourceProperties;

	public bool equippable;

	public bool damageOnHurt;

	public float[] spearParameters;

	public float swapAnimationScale = 1f;

	public bool alwaysEat => alwaysEdible;

	public string useRemainder => remainder;
}
