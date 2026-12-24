using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(180)]
public class MinecraftItemUse : MonoBehaviour
{
	[Serializable]
	public class PotionEffect
	{
		public string id;

		public int duration;

		public int amplifier;

		public bool hideParticles;

		public bool ambient;

		public bool? showIcon;
	}

	[Serializable]
	public class Potion
	{
		public string id;

		public PotionEffect[] effects;
	}

	[Serializable]
	private class PotionFile
	{
		public Potion[] potions;
	}

	private static PotionFile potionData;

	private MinecraftInventory inventory;

	private MinecraftPlayerStats stats;

	private MinecraftPlayerEffects effects;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftCombat combat;

	private MinecraftItemStack usingStack;

	private int usingSlot = -1;

	private int useTicks;

	private int rocketTicks;

	private int repeatUseDelay;

	private int instrumentCooldown;

	private int instrumentCooldownDuration;

	private string usingKind;

	private MinecraftInstruments.Instrument playingInstrument;

	private float schoolPickupUseUntil;

	private int schoolPickupFrame = -1;

	public const float SchoolPickupUseDelay = 0.7f;

	public float SchoolPickupUseDelayRemaining => Mathf.Max(0f, schoolPickupUseUntil - Time.unscaledTime);

	public bool SchoolPickupHandledThisFrame => schoolPickupFrame == Time.frameCount;

	public bool IsConsuming => usingSlot >= 0;

	public int UsingSlot => usingSlot;

	public int UseTicks => useTicks;

	public string UsingKind => usingKind;

	public bool IsTootingInstrument
	{
		get
		{
			if (usingSlot >= 0)
			{
				return usingKind == "toot_horn";
			}
			return false;
		}
	}

	public int UseDurationTicks
	{
		get
		{
			if (playingInstrument == null)
			{
				if (usingStack == null || usingStack.Definition == null)
				{
					return 32;
				}
				return usingStack.Definition.useDurationTicks;
			}
			return playingInstrument.DurationTicks;
		}
	}

	public float UseProgress
	{
		get
		{
			if (usingSlot >= 0 && usingStack != null)
			{
				return (float)useTicks / (float)Math.Max(1, UseDurationTicks);
			}
			return 0f;
		}
	}

	public float InstrumentCooldownFraction(MinecraftItemStack stack)
	{
		if (stack == null || !(stack.id == "minecraft:goat_horn") || instrumentCooldownDuration <= 0)
		{
			return 0f;
		}
		return Mathf.Clamp01(((float)instrumentCooldown - ((motor != null) ? motor.RenderAlpha : 0f)) / (float)instrumentCooldownDuration);
	}

	private void Resolve()
	{
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (stats == null)
		{
			stats = GetComponent<MinecraftPlayerStats>();
		}
		if (effects == null)
		{
			effects = GetComponent<MinecraftPlayerEffects>();
		}
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (motor == null)
		{
			motor = GetComponent<MinecraftPlayerController>();
		}
		if (combat == null)
		{
			combat = GetComponent<MinecraftCombat>();
		}
	}

	private void Update()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		if (manager.ActionInputBlocked || manager.isSpectator)
		{
			Cancel();
			combat?.CancelUse();
			return;
		}
		if (MinecraftOptions.GetKeyDown("use"))
		{
			TryUse();
		}
		if (!MinecraftOptions.GetKey("use"))
		{
			Cancel();
			combat?.ReleaseUse();
		}
	}

	public bool TryUse()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.ActionInputBlocked || manager.isSpectator)
		{
			return false;
		}
		if (Time.unscaledTime < schoolPickupUseUntil)
		{
			return false;
		}
		repeatUseDelay = 4;
		if (!TryUseHand(inventory.selected))
		{
			return TryUseHand(40);
		}
		return true;
	}

	public bool TryUseRepeated()
	{
		if (repeatUseDelay <= 0)
		{
			return TryUse();
		}
		return false;
	}

	public void ProtectSchoolPickup()
	{
		Resolve();
		schoolPickupFrame = Time.frameCount;
		schoolPickupUseUntil = Mathf.Max(schoolPickupUseUntil, Time.unscaledTime + 0.7f);
		Cancel();
		combat?.CancelUse();
	}

	private bool TryUseHand(int slot)
	{
		MinecraftPaintings component = GetComponent<MinecraftPaintings>();
		if ((object)component != null && component.TryUse(slot))
		{
			return true;
		}
		MinecraftItemFrames component2 = GetComponent<MinecraftItemFrames>();
		if ((object)component2 != null && component2.TryUse(slot))
		{
			return true;
		}
		MinecraftCushions component3 = GetComponent<MinecraftCushions>();
		if ((object)component3 != null && component3.TryUse(slot))
		{
			return true;
		}
		MinecraftEndCrystals component4 = GetComponent<MinecraftEndCrystals>();
		if ((object)component4 != null && component4.TryUse(slot))
		{
			return true;
		}
		MinecraftEntityWorld component5 = GetComponent<MinecraftEntityWorld>();
		if ((object)component5 != null && component5.TryPlaceSulfurBucket(slot))
		{
			return true;
		}
		MinecraftEntityWorld component6 = GetComponent<MinecraftEntityWorld>();
		if ((object)component6 != null && component6.TryBoostAnimal(slot))
		{
			return true;
		}
		MinecraftEntityNames component7 = GetComponent<MinecraftEntityNames>();
		if ((object)component7 != null && component7.TryUse(slot))
		{
			return true;
		}
		MinecraftLeads component8 = GetComponent<MinecraftLeads>();
		if ((object)component8 != null && component8.TryUse(slot))
		{
			return true;
		}
		MinecraftBoats component9 = GetComponent<MinecraftBoats>();
		if ((object)component9 != null && component9.TryUse(slot))
		{
			return true;
		}
		MinecraftRails component10 = GetComponent<MinecraftRails>();
		if ((object)component10 != null && component10.TryUse(slot))
		{
			return true;
		}
		MinecraftEntityWorld component11 = GetComponent<MinecraftEntityWorld>();
		if ((object)component11 != null && component11.TryUseAquaticItem(slot))
		{
			return true;
		}
		MinecraftFluids component12 = GetComponent<MinecraftFluids>();
		if ((object)component12 != null && component12.TryUseBucket(slot))
		{
			return true;
		}
		if (GetComponent<MinecraftEntityWorld>() != null && GetComponent<MinecraftEntityWorld>().TryUse(slot))
		{
			return true;
		}
		if (GetComponent<MinecraftExplosives>() != null && GetComponent<MinecraftExplosives>().TryIgnite(slot))
		{
			return true;
		}
		MinecraftFire component13 = GetComponent<MinecraftFire>();
		if ((object)component13 != null && component13.TryUse(slot))
		{
			return true;
		}
		if (GetComponent<MinecraftBlockWorld>() != null && GetComponent<MinecraftBlockWorld>().TryUseBlock(slot))
		{
			return true;
		}
		if (TargetHandlesInteraction())
		{
			return false;
		}
		if (combat != null && combat.TryLaunchGroundFirework(slot))
		{
			return true;
		}
		if (TryInstrument(slot))
		{
			return true;
		}
		if (TryConsume(slot))
		{
			return true;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (!slot2.IsEmpty && slot2.Definition.equipmentSlot >= 36 && slot2.Definition.equipmentSlot <= 39)
		{
			int equipmentSlot = slot2.Definition.equipmentSlot;
			MinecraftItemStack minecraftItemStack = inventory.slots[equipmentSlot];
			if (!manager.isCreative && minecraftItemStack.GetEnchantment("binding_curse") > 0)
			{
				return false;
			}
			if (minecraftItemStack.IsEmpty || slot2.count == 1)
			{
				inventory.slots[equipmentSlot] = inventory.Remove(slot, 1);
				if (!minecraftItemStack.IsEmpty)
				{
					inventory.SetSlot(slot, minecraftItemStack);
				}
				GetComponent<MinecraftEquipment>()?.Apply();
				return true;
			}
		}
		if (!slot2.IsEmpty && slot2.id == "minecraft:firework_rocket" && motor.Simulation != null && motor.Simulation.gliding)
		{
			int result = 1;
			if (slot2.components.TryGetValue("minecraft:fireworks", out var value))
			{
				Match match = Regex.Match(value, "flight_duration\\s*:\\s*(\\d+)");
				if (match.Success)
				{
					int.TryParse(match.Groups[1].Value, out result);
				}
			}
			rocketTicks = 10 * (1 + result) + UnityEngine.Random.Range(0, 6) + UnityEngine.Random.Range(0, 7);
			MinecraftAudio.PlayAt("entity.firework_rocket.launch", base.transform.position, 3f);
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			motor.TriggerSwing();
			return true;
		}
		if (combat != null && combat.TryUse(slot))
		{
			return true;
		}
		if (!slot2.IsEmpty && slot2.Definition.schoolItemId > 0)
		{
			bool num = manager.GameController.UseMinecraftSchoolItem(slot2.Definition.schoolItemId);
			if (num && !manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			if (num)
			{
				motor.TriggerSwing();
			}
			return num;
		}
		return false;
	}

	public bool TargetHandlesInteraction()
	{
		if (MinecraftInteract.SneakHoldingItem())
		{
			return false;
		}
		if (!MinecraftInteract.Raycast(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), out var hit))
		{
			return false;
		}
		MinecraftSchoolDoors component = GetComponent<MinecraftSchoolDoors>();
		if ((!(component != null) || !component.IsClassroomCollider(hit.collider)) && !(hit.collider.GetComponentInParent<DoorScript>() != null) && !(hit.collider.GetComponentInParent<NotebookScript>() != null) && !(hit.collider.GetComponentInParent<EndlessNotebookScript>() != null))
		{
			return hit.collider.GetComponentInParent<PickupScript>() != null;
		}
		return true;
	}

	private bool TryConsume(int slot)
	{
		if (usingSlot >= 0)
		{
			return true;
		}
		MinecraftItemStack minecraftItemStack = inventory.slots[slot];
		if (minecraftItemStack.IsEmpty)
		{
			return false;
		}
		MinecraftItemDefinition definition = minecraftItemStack.Definition;
		if (!(minecraftItemStack.id == "minecraft:potion") && !(minecraftItemStack.id == "minecraft:milk_bucket") && !(minecraftItemStack.id == "minecraft:ominous_bottle") && (!definition.edible || (!definition.alwaysEat && stats.hunger >= stats.maxHunger && !manager.isCreative)))
		{
			return false;
		}
		usingSlot = slot;
		usingStack = minecraftItemStack;
		usingKind = "eat";
		useTicks = 0;
		motor.attributes.usingItem = true;
		motor.attributes.itemUseMultiplier = 0.2f;
		return true;
	}

	private bool TryInstrument(int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2 == null || slot2.IsEmpty || slot2.id != "minecraft:goat_horn" || instrumentCooldown > 0)
		{
			return false;
		}
		MinecraftInstruments.Instrument instrument = MinecraftInstruments.Resolve(slot2);
		if (instrument == null)
		{
			return false;
		}
		usingSlot = slot;
		usingStack = slot2;
		usingKind = "toot_horn";
		playingInstrument = instrument;
		useTicks = 0;
		motor.attributes.usingItem = true;
		motor.attributes.itemUseMultiplier = 0.2f;
		instrumentCooldown = (instrumentCooldownDuration = instrument.DurationTicks);
		MinecraftAudio.PlayAt(instrument.sound, base.transform.position, instrument.range / 16f);
		MinecraftSculk.Emit(3, base.transform.position, player: true);
		if (instrument.durabilityDamage > 0 && !manager.isCreative)
		{
			inventory.DamageSlot(slot, instrument.durabilityDamage);
		}
		return true;
	}

	public void Cancel()
	{
		usingSlot = -1;
		usingStack = null;
		usingKind = null;
		playingInstrument = null;
		useTicks = 0;
		if (motor != null && (!(combat != null) || !combat.IsUsing))
		{
			motor.attributes.usingItem = false;
		}
	}

	public void Tick()
	{
		if (repeatUseDelay > 0)
		{
			repeatUseDelay--;
		}
		if (instrumentCooldown > 0)
		{
			instrumentCooldown--;
		}
		Resolve();
		if (rocketTicks > 0 && motor.Simulation != null)
		{
			rocketTicks--;
			if (motor.Simulation.gliding)
			{
				Vector3 direction = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay().direction;
				DVec dVec = new DVec(direction.x, direction.y, direction.z);
				DVec velocity = motor.Simulation.velocity;
				motor.Simulation.velocity = velocity + dVec * 0.1 + (dVec * 1.5 - velocity) * 0.5;
			}
		}
		if (usingSlot < 0)
		{
			return;
		}
		if (manager.InputBlocked || inventory.slots[usingSlot] != usingStack || usingStack.IsEmpty)
		{
			Cancel();
			return;
		}
		useTicks++;
		if (IsTootingInstrument)
		{
			if (useTicks >= UseDurationTicks)
			{
				Cancel();
			}
			return;
		}
		if (useTicks > 7 && useTicks % 4 == 0)
		{
			MinecraftAudio.PlayAt(usingStack.Definition.edible ? "entity.generic.eat" : "entity.generic.drink", base.transform.position, 0.5f, 0.9f + UnityEngine.Random.value * 0.2f);
		}
		if (useTicks >= Math.Max(1, usingStack.Definition.useDurationTicks))
		{
			Consume(usingSlot, usingStack);
			Cancel();
		}
	}

	public void Consume(int slot, MinecraftItemStack stack)
	{
		Resolve();
		MinecraftItemDefinition definition = stack.Definition;
		MinecraftSculk.Emit(8, base.transform.position, player: true);
		if (definition.edible)
		{
			stats.AddHunger(definition.nutrition, (float)definition.nutrition * definition.saturationModifier * 2f);
		}
		switch (stack.id)
		{
		case "minecraft:milk_bucket":
			effects.Clear();
			break;
		case "minecraft:honey_bottle":
			effects.Clear("poison");
			break;
		case "minecraft:potion":
			ApplyPotion(stack);
			break;
		case "minecraft:golden_apple":
			effects.Give("regeneration", 100, 1);
			effects.Give("absorption", 2400, 0);
			break;
		case "minecraft:enchanted_golden_apple":
			effects.Give("regeneration", 400, 1);
			effects.Give("resistance", 6000, 0);
			effects.Give("fire_resistance", 6000, 0);
			effects.Give("absorption", 2400, 3);
			break;
		case "minecraft:chicken":
			if (UnityEngine.Random.value < 0.3f)
			{
				effects.Give("hunger", 600, 0);
			}
			break;
		case "minecraft:rotten_flesh":
			if (UnityEngine.Random.value < 0.8f)
			{
				effects.Give("hunger", 600, 0);
			}
			break;
		case "minecraft:poisonous_potato":
			if (UnityEngine.Random.value < 0.6f)
			{
				effects.Give("poison", 100, 0);
			}
			break;
		case "minecraft:spider_eye":
			effects.Give("poison", 100, 0);
			break;
		case "minecraft:pufferfish":
			effects.Give("poison", 1200, 1);
			effects.Give("hunger", 300, 2);
			effects.Give("nausea", 300, 0);
			break;
		case "minecraft:ominous_bottle":
			effects.Give("bad_omen", 120000, 0);
			break;
		case "minecraft:chorus_fruit":
			TeleportChorus();
			break;
		}
		foreach (PotionEffect item in StewEffects(stack))
		{
			effects.Give(item.id, item.duration, 0);
		}
		if (manager.isCreative)
		{
			return;
		}
		inventory.Remove(slot, 1);
		string text = definition.useRemainder;
		if (string.IsNullOrEmpty(text))
		{
			text = ((stack.id == "minecraft:potion" || stack.id == "minecraft:honey_bottle") ? "minecraft:glass_bottle" : ((stack.id == "minecraft:milk_bucket") ? "minecraft:bucket" : null));
		}
		if (!string.IsNullOrEmpty(text))
		{
			MinecraftItemStack stack2 = new MinecraftItemStack(text);
			if (inventory.slots[slot].IsEmpty)
			{
				inventory.SetSlot(slot, stack2);
			}
			else if (inventory.Add(stack2) > 0)
			{
				inventory.Drop(stack2);
			}
		}
	}

	public static Potion FindPotion(string id)
	{
		if (potionData == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/potions26_3");
			potionData = ((textAsset != null) ? JsonUtility.FromJson<PotionFile>(textAsset.text) : new PotionFile
			{
				potions = new Potion[0]
			});
		}
		id = id.Replace("minecraft:", "");
		return Array.Find(potionData.potions, (Potion p) => p.id == id);
	}

	public static IEnumerable<PotionEffect> StewEffects(MinecraftItemStack stack)
	{
		if (stack == null || !stack.components.TryGetValue("minecraft:suspicious_stew_effects", out var value))
		{
			yield break;
		}
		if (value.Length < 2 || value[0] != '[' || value[value.Length - 1] != ']')
		{
			throw new MinecraftCommandException("Expected suspicious stew effect list");
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(value.Substring(1, value.Length - 2), ','))
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(item.Trim());
				if (!dictionary.TryGetValue("id", out var value2))
				{
					throw new MinecraftCommandException("Missing suspicious stew effect id");
				}
				value2 = MinecraftCommandDispatcher.SnbtString(value2);
				if (!MinecraftPlayerEffects.IsValid(value2))
				{
					throw new MinecraftCommandException("Unknown effect '" + value2 + "'");
				}
				int result = 160;
				if (dictionary.TryGetValue("duration", out var value3) && !int.TryParse(value3.TrimEnd('b', 'B', 's', 'S', 'l', 'L'), out result))
				{
					throw new MinecraftCommandException("Invalid suspicious stew effect duration");
				}
				yield return new PotionEffect
				{
					id = value2,
					duration = result,
					amplifier = 0
				};
			}
		}
	}

	public void ApplyPotion(MinecraftItemStack stack)
	{
		if (!stack.components.TryGetValue("minecraft:potion_contents", out var value))
		{
			return;
		}
		Dictionary<string, string> dictionary = PotionContents(value);
		string value2;
		Potion potion = (dictionary.TryGetValue("potion", out value2) ? FindPotion(MinecraftCommandReader.Unquote(value2)) : null);
		if (potion != null)
		{
			PotionEffect[] array = potion.effects;
			foreach (PotionEffect potionEffect in array)
			{
				effects.Give(potionEffect.id, potionEffect.duration, potionEffect.amplifier);
			}
		}
		if (!dictionary.TryGetValue("custom_effects", out var value3) || value3.Length < 2 || value3[0] != '[')
		{
			return;
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(value3.Substring(1, value3.Length - 2), ','))
		{
			Dictionary<string, string> dictionary2 = MinecraftCommandDispatcher.ComponentMap(item.Trim());
			if (dictionary2.TryGetValue("id", out var value4))
			{
				int result = 0;
				int result2 = 0;
				if (dictionary2.TryGetValue("duration", out var value5))
				{
					int.TryParse(value5.TrimEnd('b', 's', 'B', 'S'), out result);
				}
				if (dictionary2.TryGetValue("amplifier", out value5))
				{
					int.TryParse(value5.TrimEnd('b', 's', 'B', 'S'), out result2);
				}
				bool hideParticles = dictionary2.TryGetValue("show_particles", out value5) && (value5 == "false" || value5 == "0b");
				bool ambient = dictionary2.TryGetValue("ambient", out value5) && (value5 == "true" || value5 == "1b");
				bool? showIcon = (dictionary2.TryGetValue("show_icon", out value5) ? new bool?(value5 == "true" || value5 == "1b") : null);
				effects.Give(MinecraftCommandReader.Unquote(value4), result, result2, hideParticles, ambient, showIcon);
			}
		}
	}

	public static Dictionary<string, string> PotionContents(string raw)
	{
		raw = raw.Trim();
		if (raw.StartsWith("{"))
		{
			return MinecraftCommandDispatcher.ComponentMap(raw);
		}
		MinecraftCommandDispatcher.SnbtString(raw);
		return new Dictionary<string, string> { { "potion", raw } };
	}

	private void TeleportChorus()
	{
		if (motor.Simulation == null)
		{
			return;
		}
		DVec position = motor.Simulation.position;
		for (int i = 0; i < 16; i++)
		{
			DVec p = position + new DVec(((double)UnityEngine.Random.value - 0.5) * 16.0, UnityEngine.Random.Range(-8, 8), ((double)UnityEngine.Random.value - 0.5) * 16.0);
			if (Physics.Raycast(motor.ToWorld(p), Vector3.down, out var hitInfo, 32f * motor.unitsPerBlock, -1, QueryTriggerInteraction.Ignore) && !motor.IsSelf(hitInfo.collider))
			{
				DVec position2 = motor.Simulation.position;
				motor.Simulation.position = motor.ToBlocks(hitInfo.point);
				bool num = motor.Simulation.Fits(motor.World, motor.Simulation.Height);
				motor.Simulation.position = position2;
				if (num)
				{
					motor.Teleport(hitInfo.point);
					break;
				}
			}
		}
	}
}
