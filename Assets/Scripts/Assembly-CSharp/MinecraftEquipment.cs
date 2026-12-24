using UnityEngine;

public class MinecraftEquipment : MonoBehaviour
{
	public float BaseArmor;

	public float BaseToughness;

	public float BaseKnockbackResistance;

	public float BaseWaterEfficiency;

	public float BaseSneakingSpeed = 0.3f;

	public float BaseOxygenBonus;

	private MinecraftInventory inventory;

	private MinecraftPlayerController motor;

	private MinecraftPlayerStats stats;

	private int glidingTicks;

	private void Resolve()
	{
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (motor == null)
		{
			motor = GetComponent<MinecraftPlayerController>();
		}
		if (stats == null)
		{
			stats = GetComponent<MinecraftPlayerStats>();
		}
	}

	public void Apply()
	{
		Resolve();
		if (!(inventory == null) && !(motor == null) && !(stats == null))
		{
			stats.armor = Mathf.Clamp(BaseArmor + inventory.Armor, 0f, 30f);
			stats.toughness = Mathf.Clamp(BaseToughness + inventory.Toughness, 0f, 20f);
			motor.attributes.knockbackResistance = Mathf.Clamp(BaseKnockbackResistance + inventory.KnockbackResistance, -2f, 1f);
			motor.attributes.waterEfficiency = Mathf.Clamp01(BaseWaterEfficiency + (float)inventory.slots[36].GetEnchantment("depth_strider") * (1f / 3f));
			motor.attributes.sneakingSpeed = Mathf.Clamp01(BaseSneakingSpeed + (float)inventory.slots[37].GetEnchantment("swift_sneak") * 0.15f);
			stats.oxygenBonus = BaseOxygenBonus + (float)inventory.slots[39].GetEnchantment("respiration");
			MinecraftItemStack minecraftItemStack = inventory.slots[38];
			motor.attributes.elytraEquipped = !minecraftItemStack.IsEmpty && (minecraftItemStack.Definition.elytra || minecraftItemStack.components.ContainsKey("minecraft:glider")) && (minecraftItemStack.MaxDamage == 0 || minecraftItemStack.damage < minecraftItemStack.MaxDamage - 1);
		}
	}

	public void Tick()
	{
		Apply();
		if (motor.Simulation != null && motor.Simulation.gliding)
		{
			if (++glidingTicks % 20 == 0)
			{
				inventory.DamageSlot(38, 1);
			}
		}
		else
		{
			glidingTicks = 0;
		}
	}

	public float ProtectionFor(MinecraftPlayerStats.DamageKind kind)
	{
		Resolve();
		if (inventory == null)
		{
			return 0f;
		}
		int num = inventory.GetArmorEnchantment("protection");
		if (kind == MinecraftPlayerStats.DamageKind.Fall)
		{
			num += 3 * inventory.GetArmorEnchantment("feather_falling");
		}
		if (kind == MinecraftPlayerStats.DamageKind.Fire || kind == MinecraftPlayerStats.DamageKind.FireContact || kind == MinecraftPlayerStats.DamageKind.Lava)
		{
			num += 2 * inventory.GetArmorEnchantment("fire_protection");
		}
		if (kind == MinecraftPlayerStats.DamageKind.Projectile)
		{
			num += 2 * inventory.GetArmorEnchantment("projectile_protection");
		}
		if (kind == MinecraftPlayerStats.DamageKind.Explosion)
		{
			num += 2 * inventory.GetArmorEnchantment("blast_protection");
		}
		return num;
	}

	public void HurtArmor(float amount, MinecraftPlayerStats.DamageKind kind)
	{
		Resolve();
		if (inventory == null || amount <= 0f)
		{
			return;
		}
		int amount2 = Mathf.Max(1, Mathf.FloorToInt(amount / 4f));
		for (int i = 36; i < 40; i++)
		{
			MinecraftItemStack minecraftItemStack = inventory.slots[i];
			MinecraftItemDefinition definition = minecraftItemStack.Definition;
			if (!minecraftItemStack.IsEmpty && definition != null && definition.equippable && definition.damageOnHurt && minecraftItemStack.MaxDamage > 0 && ((kind != MinecraftPlayerStats.DamageKind.Fire && kind != MinecraftPlayerStats.DamageKind.FireContact && kind != MinecraftPlayerStats.DamageKind.Lava) || !(definition.damageResistantTag == "minecraft:is_fire")) && (kind != MinecraftPlayerStats.DamageKind.Explosion || !(definition.damageResistantTag == "minecraft:is_explosion")))
			{
				inventory.DamageSlot(i, amount2);
			}
		}
	}

	public bool TryTotem()
	{
		Resolve();
		MinecraftIntegrationManager component = GetComponent<MinecraftIntegrationManager>();
		if (inventory == null || component == null || !component.isMinecraftMode || component.isCreative || component.isSpectator)
		{
			return false;
		}
		int num = ((!inventory.Held.IsEmpty && inventory.Held.id == "minecraft:totem_of_undying") ? inventory.selected : ((!inventory.Offhand.IsEmpty && inventory.Offhand.id == "minecraft:totem_of_undying") ? 40 : (-1)));
		if (num < 0)
		{
			return false;
		}
		MinecraftItemStack consumed = inventory.GetSlot(num).Clone();
		inventory.Remove(num, 1);
		stats.health = 1f;
		MinecraftPlayerEffects component2 = GetComponent<MinecraftPlayerEffects>();
		component2.Clear();
		component2.Give("regeneration", 900, 1);
		component2.Give("absorption", 100, 1);
		component2.Give("fire_resistance", 800, 0);
		MinecraftTotemPresentation minecraftTotemPresentation = GetComponent<MinecraftTotemPresentation>();
		if (minecraftTotemPresentation == null)
		{
			minecraftTotemPresentation = base.gameObject.AddComponent<MinecraftTotemPresentation>();
		}
		minecraftTotemPresentation.Activate(consumed);
		return true;
	}
}
