using System;

public static class MinecraftCombatRules
{
	public static float AttackStrength(int ticks, float attackSpeed, float partial = 0.5f)
	{
		if (attackSpeed <= 0f)
		{
			return 0f;
		}
		float num = (float)(1.0 / (double)attackSpeed * 20.0);
		return Math.Min(1f, Math.Max(0f, ((float)ticks + partial) / num));
	}

	public static float DamageScale(float strength)
	{
		return 0.2f + strength * strength * 0.8f;
	}

	public static float Sharpness(int level)
	{
		if (level > 0)
		{
			return 1f + (float)(level - 1) * 0.5f;
		}
		return 0f;
	}

	public static float EnchantedDamage(float baseDamage, float bonus, float strength, bool critical, float itemBonus = 0f)
	{
		float num = baseDamage * DamageScale(strength) + itemBonus;
		if (critical)
		{
			num *= 1.5f;
		}
		return num + bonus * strength;
	}

	public static float ArmorReduction(float damage, float armor, float toughness, float armorEffectiveness = 0f)
	{
		float num = 2f + toughness / 4f;
		float num2 = Math.Min(20f, Math.Max(armor * 0.2f, armor - damage / num)) / 25f;
		float num3 = Math.Min(1f, Math.Max(0f, num2 + armorEffectiveness));
		float num4 = 1f - num3;
		return damage * num4;
	}

	public static float ResistanceReduction(float damage, int level)
	{
		return damage * (float)Math.Max(0, 25 - level * 5) / 25f;
	}

	public static int ShieldWear(float damage)
	{
		if (!(damage < 3f))
		{
			return (int)Math.Floor(1f + damage);
		}
		return 0;
	}

	public static float BowPower(int useTicks)
	{
		float num = (float)useTicks / 20f;
		return Math.Min(1f, (num * num + num * 2f) / 3f);
	}

	public static float MaceBonus(double fallDistance, int density)
	{
		return (float)(((fallDistance <= 3.0) ? (4.0 * fallDistance) : ((fallDistance <= 8.0) ? (12.0 + 2.0 * (fallDistance - 3.0)) : (22.0 + fallDistance - 8.0))) + (double)density * 0.5 * fallDistance);
	}
}
