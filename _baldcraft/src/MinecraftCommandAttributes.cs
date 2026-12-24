using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftCommandAttributes : MonoBehaviour
{
	private sealed class Value
	{
		public double original;

		public double baseValue;

		public readonly Dictionary<string, ModifierValue> modifiers = new Dictionary<string, ModifierValue>();
	}

	private sealed class ModifierValue
	{
		public double value;

		public string operation;
	}

	private readonly Dictionary<string, Value> values = new Dictionary<string, Value>();

	private MinecraftCommandTarget target;

	public static readonly string[] Ids = new string[24]
	{
		"armor", "armor_toughness", "attack_damage", "attack_speed", "attack_knockback", "entity_interaction_range", "knockback_resistance", "max_health", "movement_speed", "gravity",
		"jump_strength", "step_height", "safe_fall_distance", "sneaking_speed", "water_movement_efficiency", "movement_efficiency", "oxygen_bonus", "air_drag_modifier", "friction_modifier", "bounciness",
		"block_break_speed", "mining_efficiency", "submerged_mining_speed", "block_interaction_range"
	};

	public void Bind(MinecraftCommandTarget value)
	{
		target = value;
	}

	private static string Key(string id)
	{
		if (!id.StartsWith("minecraft:"))
		{
			return id;
		}
		return id.Substring(10);
	}

	public void Require(string id)
	{
		if (!target.IsLiving)
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text("commands.attribute.failed.entity", target.Name));
		}
		if (!Ids.Contains(Key(id)) || (!target.IsPlayer && Key(id) != "max_health"))
		{
			throw new MinecraftCommandException("Entity " + target.Name + " does not have attribute '" + id + "'");
		}
		if (!values.ContainsKey(id))
		{
			double num = Read(id, effective: false);
			values[id] = new Value
			{
				original = (target.IsPlayer ? PlayerDefault(Key(id)) : num),
				baseValue = num
			};
		}
	}

	public double GetBase(string id)
	{
		Require(id);
		return values[id].baseValue;
	}

	public double Get(string id)
	{
		Require(id);
		return Read(id, effective: true);
	}

	public void SetBase(string id, double value)
	{
		Require(id);
		values[id].baseValue = value;
		Apply(id);
	}

	public void ResetBase(string id)
	{
		Require(id);
		values[id].baseValue = values[id].original;
		Apply(id);
	}

	public void Add(string id, string modifier, double value, string operation)
	{
		Require(id);
		if (!new string[3] { "add_value", "add_multiplied_base", "add_multiplied_total" }.Contains(operation))
		{
			throw new MinecraftCommandException("Incorrect modifier operation");
		}
		if (values[id].modifiers.ContainsKey(modifier))
		{
			throw new MinecraftCommandException("Modifier '" + modifier + "' is already present");
		}
		values[id].modifiers[modifier] = new ModifierValue
		{
			value = value,
			operation = operation
		};
		Apply(id);
	}

	public void Remove(string id, string modifier)
	{
		Require(id);
		if (!values[id].modifiers.Remove(modifier))
		{
			throw new MinecraftCommandException("Modifier '" + modifier + "' was not found");
		}
		Apply(id);
	}

	public double Modifier(string id, string modifier)
	{
		Require(id);
		if (!values[id].modifiers.TryGetValue(modifier, out var value))
		{
			throw new MinecraftCommandException("Modifier '" + modifier + "' was not found");
		}
		return value.value;
	}

	private static double PlayerDefault(string key)
	{
		switch (key)
		{
		case "max_health":
			return 20.0;
		case "attack_damage":
			return 1.0;
		case "attack_speed":
			return 4.0;
		case "entity_interaction_range":
		case "safe_fall_distance":
			return 3.0;
		case "movement_speed":
			return 0.10000000149011612;
		case "gravity":
			return 0.08;
		case "jump_strength":
			return 0.41999998688697815;
		case "step_height":
			return 0.6;
		case "sneaking_speed":
			return 0.3;
		case "air_drag_modifier":
		case "friction_modifier":
		case "block_break_speed":
			return 1.0;
		case "submerged_mining_speed":
			return 0.2;
		case "block_interaction_range":
			return 4.5;
		default:
			return 0.0;
		}
	}

	private void Apply(string id)
	{
		Value value = values[id];
		double num = value.baseValue;
		foreach (ModifierValue value2 in value.modifiers.Values)
		{
			if (value2.operation == "add_value")
			{
				num += value2.value;
			}
		}
		double num2 = num;
		foreach (ModifierValue value3 in value.modifiers.Values)
		{
			if (value3.operation == "add_multiplied_base")
			{
				num2 += num * value3.value;
			}
		}
		foreach (ModifierValue value4 in value.modifiers.Values)
		{
			if (value4.operation == "add_multiplied_total")
			{
				num2 *= 1.0 + value4.value;
			}
		}
		Write(id, num2);
	}

	private double Read(string id, bool effective)
	{
		string text = Key(id);
		if (!target.IsPlayer)
		{
			return target.npc.MaxHealth;
		}
		MinecraftIntegrationManager player = target.player;
		MinecraftAttributes attributes = player.minecraftController.attributes;
		MinecraftPlayerStats component = player.GetComponent<MinecraftPlayerStats>();
		MinecraftEquipment component2 = player.GetComponent<MinecraftEquipment>();
		MinecraftCombat component3 = player.GetComponent<MinecraftCombat>();
		MinecraftPlayerEffects component4 = player.GetComponent<MinecraftPlayerEffects>();
		switch (text)
		{
		case "max_health":
			return component.maxHealth - (float)((!effective && !(component4 == null)) ? (4 * (component4.Amplifier("health_boost") + 1)) : 0);
		case "armor":
			return effective ? component.armor : component2.BaseArmor;
		case "armor_toughness":
			return effective ? component.toughness : component2.BaseToughness;
		case "attack_damage":
			return effective ? component3.AttackDamage : component3.BaseAttackDamage;
		case "attack_speed":
			return effective ? component3.AttackSpeed : component3.BaseAttackSpeed;
		case "attack_knockback":
			return component3.BaseAttackKnockback;
		case "entity_interaction_range":
			return component3.BaseAttackRange;
		case "movement_speed":
			return (effective && player.minecraftController.Simulation != null) ? player.minecraftController.Simulation.MovementSpeed : attributes.movementSpeed;
		case "knockback_resistance":
			return effective ? attributes.knockbackResistance : component2.BaseKnockbackResistance;
		case "water_movement_efficiency":
			return effective ? attributes.waterEfficiency : component2.BaseWaterEfficiency;
		case "sneaking_speed":
			return effective ? attributes.sneakingSpeed : component2.BaseSneakingSpeed;
		case "oxygen_bonus":
			return effective ? component.oxygenBonus : component2.BaseOxygenBonus;
		case "gravity":
			return attributes.gravity;
		case "jump_strength":
			return attributes.jumpStrength;
		case "step_height":
			return attributes.stepHeight;
		case "safe_fall_distance":
			return attributes.safeFallDistance - (double)((!effective && !(component4 == null)) ? (component4.Amplifier("jump_boost") + 1) : 0);
		case "movement_efficiency":
			return attributes.movementEfficiency;
		case "air_drag_modifier":
			return attributes.airDragModifier;
		case "friction_modifier":
			return attributes.frictionModifier;
		case "bounciness":
			return attributes.bounciness;
		case "block_break_speed":
			return player.GetComponent<MinecraftBlockWorld>().BaseBlockBreakSpeed;
		case "mining_efficiency":
		{
			MinecraftBlockWorld component5 = player.GetComponent<MinecraftBlockWorld>();
			int enchantment = player.GetComponent<MinecraftInventory>().Held.GetEnchantment("efficiency");
			return effective ? Mathf.Clamp(component5.BaseMiningEfficiency + (float)((enchantment > 0) ? (enchantment * enchantment + 1) : 0), 0f, 1024f) : component5.BaseMiningEfficiency;
		}
		case "submerged_mining_speed":
		{
			float baseSubmergedMiningSpeed = player.GetComponent<MinecraftBlockWorld>().BaseSubmergedMiningSpeed;
			return effective ? Mathf.Clamp(baseSubmergedMiningSpeed * (float)((player.GetComponent<MinecraftInventory>().GetSlot(39).GetEnchantment("aqua_affinity") <= 0) ? 1 : 5), 0f, 20f) : baseSubmergedMiningSpeed;
		}
		case "block_interaction_range":
		{
			float blockInteractionRange = player.GetComponent<MinecraftBlockWorld>().BlockInteractionRange;
			return effective ? Mathf.Clamp(blockInteractionRange + (player.isCreative ? 0.5f : 0f), 0f, 64f) : blockInteractionRange;
		}
		default:
			throw new MinecraftCommandException("Unsupported attribute " + id);
		}
	}

	private void Write(string id, double value)
	{
		string text = Key(id);
		if (!target.IsPlayer)
		{
			target.npc.SetMaxHealth((float)Math.Max(1.0, Math.Min(1024.0, value)));
			return;
		}
		MinecraftIntegrationManager player = target.player;
		MinecraftAttributes attributes = player.minecraftController.attributes;
		MinecraftPlayerStats component = player.GetComponent<MinecraftPlayerStats>();
		MinecraftEquipment component2 = player.GetComponent<MinecraftEquipment>();
		MinecraftCombat component3 = player.GetComponent<MinecraftCombat>();
		MinecraftPlayerEffects component4 = player.GetComponent<MinecraftPlayerEffects>();
		switch (text)
		{
		case "max_health":
			component.maxHealth = (float)Math.Max(1.0, Math.Min(1024.0, value + (double)((!(component4 == null)) ? (4 * (component4.Amplifier("health_boost") + 1)) : 0)));
			component.health = Math.Min(component.health, component.maxHealth);
			break;
		case "armor":
			component2.BaseArmor = (float)Math.Max(0.0, Math.Min(30.0, value));
			break;
		case "armor_toughness":
			component2.BaseToughness = (float)Math.Max(0.0, Math.Min(20.0, value));
			break;
		case "attack_damage":
			component3.BaseAttackDamage = (float)Math.Max(0.0, Math.Min(2048.0, value));
			break;
		case "attack_speed":
			component3.BaseAttackSpeed = (float)Math.Max(0.0, Math.Min(1024.0, value));
			break;
		case "attack_knockback":
			component3.BaseAttackKnockback = (float)Math.Max(0.0, Math.Min(5.0, value));
			break;
		case "entity_interaction_range":
			component3.BaseAttackRange = (float)Math.Max(0.0, Math.Min(64.0, value));
			break;
		case "movement_speed":
			attributes.movementSpeed = (float)Math.Max(0.0, Math.Min(1024.0, value));
			break;
		case "knockback_resistance":
			component2.BaseKnockbackResistance = (float)Math.Max(-2.0, Math.Min(1.0, value));
			break;
		case "water_movement_efficiency":
			component2.BaseWaterEfficiency = (float)Math.Max(0.0, Math.Min(1.0, value));
			break;
		case "sneaking_speed":
			component2.BaseSneakingSpeed = (float)Math.Max(0.0, Math.Min(1.0, value));
			break;
		case "oxygen_bonus":
			component2.BaseOxygenBonus = (float)Math.Max(0.0, Math.Min(1024.0, value));
			break;
		case "gravity":
			attributes.gravity = Math.Max(-1.0, Math.Min(1.0, value));
			break;
		case "jump_strength":
			attributes.jumpStrength = (float)Math.Max(0.0, Math.Min(32.0, value));
			break;
		case "step_height":
			attributes.stepHeight = (float)Math.Max(0.0, Math.Min(10.0, value));
			break;
		case "safe_fall_distance":
			attributes.safeFallDistance = Math.Max(-1024.0, Math.Min(1024.0, value + (double)((!(component4 == null)) ? (component4.Amplifier("jump_boost") + 1) : 0)));
			break;
		case "movement_efficiency":
			attributes.movementEfficiency = (float)Math.Max(0.0, Math.Min(1.0, value));
			break;
		case "air_drag_modifier":
			attributes.airDragModifier = (float)Math.Max(0.0, Math.Min(2048.0, value));
			break;
		case "friction_modifier":
			attributes.frictionModifier = (float)Math.Max(0.0, Math.Min(2048.0, value));
			break;
		case "bounciness":
			attributes.bounciness = (float)Math.Max(0.0, Math.Min(1.0, value));
			break;
		case "block_break_speed":
			player.GetComponent<MinecraftBlockWorld>().BaseBlockBreakSpeed = (float)Math.Max(0.0, Math.Min(1024.0, value));
			break;
		case "mining_efficiency":
			player.GetComponent<MinecraftBlockWorld>().BaseMiningEfficiency = (float)Math.Max(0.0, Math.Min(1024.0, value));
			break;
		case "submerged_mining_speed":
			player.GetComponent<MinecraftBlockWorld>().BaseSubmergedMiningSpeed = (float)Math.Max(0.0, Math.Min(20.0, value));
			break;
		case "block_interaction_range":
			player.GetComponent<MinecraftBlockWorld>().BlockInteractionRange = (float)Math.Max(0.0, Math.Min(64.0, value));
			break;
		}
		component2.Apply();
		component.UpdateUI();
	}
}
