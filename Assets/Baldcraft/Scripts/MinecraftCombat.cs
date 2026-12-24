using System;
using System.Collections.Generic;
using System.Text;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(175)]
public class MinecraftCombat : MonoBehaviour
{
	public float BaseAttackDamage = 1f;

	public float BaseAttackSpeed = 4f;

	public float BaseAttackKnockback;

	public float BaseAttackRange = 3f;

	private MinecraftInventory inventory;

	private MinecraftPlayerController motor;

	private MinecraftPlayerStats stats;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerEffects effects;

	private MinecraftCamera view;

	private readonly List<MinecraftNpcHealth> npcs = new List<MinecraftNpcHealth>();

	private readonly List<MinecraftProjectile> projectiles = new List<MinecraftProjectile>();

	private readonly List<MinecraftExperienceOrb> experienceOrbs = new List<MinecraftExperienceOrb>();

	private readonly Dictionary<MinecraftNpcHealth, int> lastSpearContact = new Dictionary<MinecraftNpcHealth, int>();

	private int usingSlot = -1;

	private int ticks;

	private int spinTicks;

	private int lastThrowTick = -100;

	private int pearlCooldown;

	private int windChargeCooldown;

	private int missTicks;

	private int experiencePickupDelay;

	private string usingKind;

	private string lastHeldId;

	private MinecraftItemStack usingStack;

	private bool active;

	public int AttackTicks { get; private set; }

	public int UseTicks { get; private set; }

	public int ShieldCooldown { get; private set; }

	public int UsingSlot => usingSlot;

	public string UsingKind => usingKind;

	public bool IsUsing => usingSlot >= 0;

	public bool IsBlocking
	{
		get
		{
			if (IsUsing && usingKind == "shield" && UseTicks >= 5)
			{
				return ShieldCooldown == 0;
			}
			return false;
		}
	}

	public float AttackStrength => MinecraftCombatRules.AttackStrength(AttackTicks, AttackSpeed);

	public float ArmorEffectiveness { get; private set; }

	public float AttackDamage => Mathf.Max(0f, BaseAttackDamage + ((HeldDefinition == null) ? 0f : (HeldDefinition.attackDamage - 1f)) + (float)(3 * (Effect("strength") + 1)) - (float)(4 * (Effect("weakness") + 1)));

	public float AttackSpeed
	{
		get
		{
			double num = BaseAttackSpeed + ((HeldDefinition == null) ? 0f : (HeldDefinition.attackSpeed - 4f));
			num *= 1.0 + 0.10000000149011612 * (double)(Effect("haste") + 1);
			num *= 1.0 + -0.10000000149011612 * (double)(Effect("mining_fatigue") + 1);
			return (float)Math.Max(0.0, Math.Min(1024.0, num));
		}
	}

	public bool CanUseWeapon
	{
		get
		{
			if (!CanUse((inventory != null) ? inventory.Held : null))
			{
				return CanUse((inventory != null) ? inventory.Offhand : null);
			}
			return true;
		}
	}

	private MinecraftItemDefinition HeldDefinition
	{
		get
		{
			if (!(inventory != null) || inventory.Held == null || inventory.Held.IsEmpty)
			{
				return null;
			}
			return inventory.Held.Definition;
		}
	}

	private void Awake()
	{
		Resolve();
	}

	private void Resolve()
	{
		inventory = GetComponent<MinecraftInventory>();
		motor = GetComponent<MinecraftPlayerController>();
		stats = GetComponent<MinecraftPlayerStats>();
		manager = GetComponent<MinecraftIntegrationManager>();
		effects = GetComponent<MinecraftPlayerEffects>();
		if (manager != null && manager.minecraftCamera != null)
		{
			view = manager.minecraftCamera.GetComponent<MinecraftCamera>();
		}
	}

	private int Effect(string id)
	{
		if (!(effects != null))
		{
			return -1;
		}
		return effects.Amplifier(id);
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		AttackTicks = 0;
		lastHeldId = ((inventory != null && inventory.Held != null) ? inventory.Held.id : null);
		DiscoverNpcs();
		foreach (MinecraftNpcHealth npc in npcs)
		{
			if (npc != null && !npc.IsRuntimeSpawned)
			{
				npc.EnterMode(this);
			}
		}
		foreach (MinecraftProjectile projectile in projectiles)
		{
			if (projectile != null)
			{
				projectile.gameObject.SetActive(value: true);
			}
		}
		foreach (MinecraftExperienceOrb experienceOrb in experienceOrbs)
		{
			if (experienceOrb != null)
			{
				experienceOrb.gameObject.SetActive(value: true);
			}
		}
	}

	public void ExitMode()
	{
		CancelUse();
		active = false;
		spinTicks = 0;
		foreach (MinecraftNpcHealth npc in npcs)
		{
			if (npc != null)
			{
				npc.ExitMode();
			}
		}
		foreach (MinecraftProjectile projectile in projectiles)
		{
			if (projectile != null)
			{
				projectile.gameObject.SetActive(value: false);
			}
		}
		foreach (MinecraftExperienceOrb experienceOrb in experienceOrbs)
		{
			if (experienceOrb != null)
			{
				experienceOrb.gameObject.SetActive(value: false);
			}
		}
	}

	private void OnDestroy()
	{
		ExitMode();
		foreach (MinecraftProjectile projectile in projectiles)
		{
			if (projectile != null)
			{
				UnityEngine.Object.Destroy(projectile.gameObject);
			}
		}
		foreach (MinecraftExperienceOrb experienceOrb in experienceOrbs)
		{
			if (experienceOrb != null)
			{
				UnityEngine.Object.Destroy(experienceOrb.gameObject);
			}
		}
	}

	private void DiscoverNpcs()
	{
		if (manager != null && manager.GameController != null && manager.GameController.baldiTutor != null)
		{
			RegisterNpc(manager.GameController.baldiTutor, "baldi_tutor");
		}
		MonoBehaviour[] array = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if (monoBehaviour.gameObject.scene.IsValid())
			{
				string kind;
				switch (monoBehaviour.GetType().Name)
				{
				case "BaldiScript":
					kind = "baldi";
					break;
				case "PrincipalScript":
					kind = "principal";
					break;
				case "PlaytimeScript":
					kind = "playtime";
					break;
				case "BullyScript":
					kind = "bully";
					break;
				case "FirstPrizeScript":
					kind = "first_prize";
					break;
				case "SweepScript":
					kind = "sweep";
					break;
				case "CraftersScript":
					kind = "crafters";
					break;
				default:
					continue;
				}
				RegisterNpc(monoBehaviour.gameObject, kind);
			}
		}
	}

	private void RegisterNpc(GameObject actor, string kind)
	{
		MinecraftNpcHealth minecraftNpcHealth = actor.GetComponent<MinecraftNpcHealth>();
		if (minecraftNpcHealth == null)
		{
			minecraftNpcHealth = actor.AddComponent<MinecraftNpcHealth>();
			minecraftNpcHealth.Configure(kind);
		}
		if (!npcs.Contains(minecraftNpcHealth))
		{
			npcs.Add(minecraftNpcHealth);
			if (active)
			{
				minecraftNpcHealth.EnterMode(this);
			}
		}
		MinecraftSchoolNpcNavigation.Ensure(minecraftNpcHealth);
	}

	public void RegisterSpawnedNpc(MinecraftNpcHealth npc)
	{
		if (!(npc == null))
		{
			if (!npcs.Contains(npc))
			{
				npcs.Add(npc);
			}
			if (active)
			{
				npc.EnterMode(this);
			}
			MinecraftSchoolNpcNavigation.Ensure(npc);
		}
	}

	public void UnregisterSpawnedNpc(MinecraftNpcHealth npc)
	{
		if (!(npc == null))
		{
			npcs.Remove(npc);
			npc.ExitMode();
		}
	}

	private void Update()
	{
		if (!active || manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		if (!MinecraftOptions.GetKey("attack"))
		{
			missTicks = 0;
		}
		if (manager.ActionInputBlocked)
		{
			if (IsUsing)
			{
				CancelUse();
			}
			return;
		}
		bool flag = !inventory.Held.IsEmpty && inventory.Held.Definition.spear;
		if (MinecraftOptions.GetKeyDown("attack") && !IsUsing && !GetComponent<MinecraftItemUse>().IsConsuming)
		{
			MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
			if (flag || component == null || (!component.HandledBlockAttackThisFrame && component.FindTarget() == null))
			{
				TryAttack();
			}
		}
	}

	public void Tick()
	{
		if (!active || manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		if (AttackTicks < 1000000)
		{
			int attackTicks = AttackTicks + 1;
			AttackTicks = attackTicks;
		}
		if (ShieldCooldown > 0)
		{
			int attackTicks = ShieldCooldown - 1;
			ShieldCooldown = attackTicks;
		}
		if (pearlCooldown > 0)
		{
			pearlCooldown--;
		}
		if (windChargeCooldown > 0)
		{
			windChargeCooldown--;
		}
		if (missTicks > 0)
		{
			missTicks--;
		}
		if (experiencePickupDelay > 0)
		{
			experiencePickupDelay--;
		}
		string text = ((inventory != null && inventory.Held != null) ? inventory.Held.id : null);
		if (text != lastHeldId)
		{
			AttackTicks = 0;
			lastHeldId = text;
		}
		if (IsUsing)
		{
			if (inventory == null || inventory.slots[usingSlot] != usingStack || usingStack.IsEmpty || stats.IsDead || manager.InputBlocked)
			{
				CancelUse();
			}
			else
			{
				int attackTicks = UseTicks + 1;
				UseTicks = attackTicks;
				motor.attributes.usingItem = true;
				motor.attributes.itemUseMultiplier = ((usingKind == "spear") ? 1f : 0.2f);
				if (usingKind == "crossbow" && UseTicks >= Mathf.Max(1, 25 - 5 * usingStack.GetEnchantment("quick_charge")))
				{
					int num = FindAmmo();
					if (num >= 0 || manager.isCreative)
					{
						MinecraftItemStack item = ((num >= 0) ? inventory.slots[num] : new MinecraftItemStack("minecraft:arrow"));
						usingStack.components["minecraft:charged_projectiles"] = EncodeCharged(item);
						if (num >= 0 && !manager.isCreative)
						{
							inventory.Remove(num, 1);
						}
					}
					CancelUse();
				}
				else if (usingKind == "spear")
				{
					TickSpear();
				}
			}
		}
		if (spinTicks > 0)
		{
			spinTicks--;
			foreach (MinecraftNpcHealth npc in npcs)
			{
				if (npc != null && npc.IsAvailable && npc.BodyBounds.Intersects(new Bounds(base.transform.position + Vector3.up * 2f, new Vector3(2f, 5f, 2f))))
				{
					if (npc.Damage(8f, base.transform.position))
					{
						NotifyPlayerAttack(npc);
					}
					spinTicks = 0;
					if (motor.Simulation != null)
					{
						motor.Simulation.velocity *= -0.2;
					}
					break;
				}
			}
		}
		foreach (MinecraftNpcHealth npc2 in npcs)
		{
			if (npc2 != null)
			{
				npc2.Tick();
			}
		}
		for (int num2 = projectiles.Count - 1; num2 >= 0; num2--)
		{
			if (projectiles[num2] == null)
			{
				projectiles.RemoveAt(num2);
			}
			else
			{
				projectiles[num2].Tick();
			}
		}
		for (int num3 = experienceOrbs.Count - 1; num3 >= 0; num3--)
		{
			if (experienceOrbs[num3] == null)
			{
				experienceOrbs.RemoveAt(num3);
			}
			else
			{
				experienceOrbs[num3].Tick();
			}
		}
		if (ticks % 20 == 0)
		{
			DiscoverNpcs();
		}
	}

	private Ray Aim()
	{
		if (view == null)
		{
			Resolve();
		}
		if (!(view != null))
		{
			return new Ray(base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock, base.transform.forward);
		}
		return view.InteractionRay();
	}

	public bool HasAttackTarget()
	{
		if (!active || manager == null || manager.isSpectator || motor.Simulation == null)
		{
			return false;
		}
		bool flag = HeldDefinition != null && HeldDefinition.spear;
		float rangeBlocks = ((!flag) ? (BaseAttackRange + (float)(manager.isCreative ? 2 : 0)) : (manager.isCreative ? 6.5f : 4.5f));
		MinecraftPaintings component = GetComponent<MinecraftPaintings>();
		if ((object)component == null || !component.HasAttackTarget())
		{
			MinecraftItemFrames component2 = GetComponent<MinecraftItemFrames>();
			if ((object)component2 == null || !component2.HasAttackTarget())
			{
				MinecraftCushions component3 = GetComponent<MinecraftCushions>();
				if ((object)component3 == null || !component3.HasAttackTarget())
				{
					MinecraftEndCrystals component4 = GetComponent<MinecraftEndCrystals>();
					if ((object)component4 == null || !component4.HasAttackTarget())
					{
						MinecraftEntityWorld component5 = GetComponent<MinecraftEntityWorld>();
						if ((object)component5 == null || !component5.HasFireballTarget(Aim(), rangeBlocks, flag ? 2 : 0, flag ? 0.125f : 0f))
						{
							return FindTargets(Aim(), rangeBlocks, flag ? 2 : 0, flag ? 0.125f : 0f).Count > 0;
						}
					}
				}
			}
		}
		return true;
	}

	public bool TryAttack()
	{
		if (!active || manager.ActionInputBlocked || manager.isSpectator || stats.IsDead || motor.Simulation == null || missTicks > 0)
		{
			return false;
		}
		MinecraftLeads component = GetComponent<MinecraftLeads>();
		if ((object)component != null && component.TryAttack())
		{
			AttackTicks = 0;
			return true;
		}
		MinecraftPaintings component2 = GetComponent<MinecraftPaintings>();
		if ((object)component2 != null && component2.TryAttack())
		{
			AttackTicks = 0;
			return true;
		}
		MinecraftItemFrames component3 = GetComponent<MinecraftItemFrames>();
		if ((object)component3 != null && component3.TryAttack())
		{
			AttackTicks = 0;
			return true;
		}
		MinecraftCushions component4 = GetComponent<MinecraftCushions>();
		if ((object)component4 != null && component4.TryAttack())
		{
			AttackTicks = 0;
			return true;
		}
		MinecraftEndCrystals component5 = GetComponent<MinecraftEndCrystals>();
		if ((object)component5 != null && component5.TryAttack())
		{
			AttackTicks = 0;
			return true;
		}
		MinecraftRails component6 = GetComponent<MinecraftRails>();
		if ((object)component6 != null && component6.TryAttack())
		{
			AttackTicks = 0;
			return true;
		}
		MinecraftBoats component7 = GetComponent<MinecraftBoats>();
		if ((object)component7 != null && component7.TryAttack())
		{
			AttackTicks = 0;
			return true;
		}
		MinecraftItemStack minecraftItemStack = ((inventory != null) ? inventory.Held : null);
		MinecraftItemDefinition minecraftItemDefinition = ((minecraftItemStack != null && !minecraftItemStack.IsEmpty) ? minecraftItemStack.Definition : null);
		if (minecraftItemDefinition != null && minecraftItemDefinition.minAttackCharge > 0f && MinecraftCombatRules.AttackStrength(AttackTicks, AttackSpeed, 1f) < minecraftItemDefinition.minAttackCharge)
		{
			return false;
		}
		motor.TriggerSwing();
		bool flag = minecraftItemDefinition?.spear ?? false;
		float rangeBlocks = ((!flag) ? (BaseAttackRange + (float)(manager.isCreative ? 2 : 0)) : (manager.isCreative ? 6.5f : 4.5f));
		MinecraftEntityWorld component8 = GetComponent<MinecraftEntityWorld>();
		if ((object)component8 != null && component8.TryDeflectFireball(Aim(), rangeBlocks, flag ? 2 : 0, flag ? 0.125f : 0f))
		{
			AttackTicks = 0;
			MinecraftAudio.PlayAt("entity.player.attack.nodamage", base.transform.position);
			return true;
		}
		List<MinecraftNpcHealth> list = FindTargets(Aim(), rangeBlocks, flag ? 2 : 0, flag ? 0.125f : 0f);
		if (list.Count == 0)
		{
			if (!flag && GetComponent<MinecraftBlockWorld>()?.FindTarget() != null)
			{
				return false;
			}
			MinecraftAudio.PlayAt("entity.player.attack.nodamage", base.transform.position);
			AttackTicks = 0;
			if (!flag && !manager.isCreative)
			{
				missTicks = 10;
			}
			if (flag)
			{
				ApplyLunge();
			}
			return false;
		}
		float attackStrength = AttackStrength;
		AttackTicks = 0;
		bool flag2 = attackStrength > 0.9f;
		MinecraftPhysics simulation = motor.Simulation;
		bool flag3 = simulation.sprinting && flag2;
		bool flag4 = flag2 && simulation.fallDistance > 0.0 && !simulation.onGround && !simulation.environment.climbable && simulation.environment.fluid != FluidKind.Water && !simulation.attributes.blindness && !simulation.sprinting;
		bool flag5 = !flag && minecraftItemDefinition != null && minecraftItemDefinition.sword && flag2 && !flag4 && !flag3 && simulation.onGround && simulation.lastMovement.HorizontalSquared < Math.Pow((double)simulation.MovementSpeed * 2.5, 2.0);
		bool flag6 = false;
		MinecraftNpcHealth minecraftNpcHealth = null;
		for (int i = 0; i < list.Count && (flag || i == 0); i++)
		{
			MinecraftNpcHealth minecraftNpcHealth2 = list[i];
			float bonus = EnchantmentBonus(minecraftItemStack, minecraftNpcHealth2);
			float num = ((minecraftItemDefinition != null && minecraftItemDefinition.mace && simulation.fallDistance > 1.5 && !simulation.gliding) ? MinecraftCombatRules.MaceBonus(simulation.fallDistance, minecraftItemStack.GetEnchantment("density")) : 0f);
			float amount = MinecraftCombatRules.EnchantedDamage(AttackDamage, bonus, attackStrength, !flag && flag4, num);
			ArmorEffectiveness = ((minecraftItemStack != null) ? ((float)(-minecraftItemStack.GetEnchantment("breach")) * 0.15f) : 0f);
			bool num2 = ((num > 0f) ? minecraftNpcHealth2.DamageByType(amount, base.transform.position, "minecraft:mace_smash", playerSource: true, null, ArmorEffectiveness) : minecraftNpcHealth2.Damage(amount, base.transform.position, bypassArmor: false, bypassCooldown: false, ArmorEffectiveness, bypassResistance: false, flag));
			ArmorEffectiveness = 0f;
			if (!num2)
			{
				continue;
			}
			MinecraftVisualEffects.Attack(minecraftNpcHealth2, flag4, flag5);
			flag6 = true;
			if (minecraftNpcHealth2.IsSchoolNpc)
			{
				minecraftNpcHealth = minecraftNpcHealth2;
			}
			double num3 = (double)((BaseAttackKnockback + (float)(minecraftItemStack?.GetEnchantment("knockback") ?? 0)) / 2f) + (flag3 ? 0.5 : 0.0);
			if (flag)
			{
				num3 += 0.4;
			}
			if (num3 > 0.0)
			{
				minecraftNpcHealth2.Knockback(num3, base.transform.forward);
				simulation.velocity = simulation.velocity.Multiply(0.6, 1.0, 0.6);
				simulation.sprinting = false;
			}
			if (minecraftItemStack != null)
			{
				minecraftNpcHealth2.Ignite(80 * minecraftItemStack.GetEnchantment("fire_aspect"));
			}
			if (flag5)
			{
				MinecraftNpcHealth minecraftNpcHealth3 = Sweep(minecraftNpcHealth2, minecraftItemStack, AttackDamage * MinecraftCombatRules.DamageScale(attackStrength), attackStrength);
				if (minecraftNpcHealth3 != null)
				{
					minecraftNpcHealth = minecraftNpcHealth3;
				}
			}
			if (num > 0f)
			{
				MinecraftWindChargeImpulse.Begin(motor, preserveLowerImpact: true);
				Smash(minecraftNpcHealth2, simulation.fallDistance);
				simulation.fallDistance = 0.0;
				simulation.velocity.y = 0.009999999776482582;
				int enchantment = minecraftItemStack.GetEnchantment("wind_burst");
				if (enchantment > 0)
				{
					WindBurst(enchantment);
				}
			}
			if (minecraftItemDefinition != null && inventory != null)
			{
				inventory.DamageSlot(inventory.selected, Mathf.Max(0, minecraftItemDefinition.durabilityPerAttack));
			}
			stats.AddExhaustion(0.1f);
		}
		if (flag)
		{
			ApplyLunge();
		}
		MinecraftAudio.PlayAt((!flag6) ? "entity.player.attack.nodamage" : (flag4 ? "entity.player.attack.crit" : (flag5 ? "entity.player.attack.sweep" : (flag2 ? "entity.player.attack.strong" : "entity.player.attack.weak"))), base.transform.position);
		if (minecraftNpcHealth != null)
		{
			NotifyPlayerAttack(minecraftNpcHealth);
		}
		return flag6;
	}

	public void NotifyPlayerAttack(MinecraftNpcHealth npc)
	{
		if (!(npc == null) && npc.IsSchoolNpc && !(manager == null) && manager.isMinecraftMode && !manager.isCreative && !manager.isSpectator && !manager.isAdventure)
		{
			MinecraftSchoolDiscipline minecraftSchoolDiscipline = GetComponent<MinecraftSchoolDiscipline>();
			if (minecraftSchoolDiscipline == null)
			{
				minecraftSchoolDiscipline = base.gameObject.AddComponent<MinecraftSchoolDiscipline>();
			}
			minecraftSchoolDiscipline.ReportHit(npc);
		}
	}

	private void ApplyLunge()
	{
		MinecraftItemStack held = inventory.Held;
		int enchantment = held.GetEnchantment("lunge");
		MinecraftPhysics simulation = motor.Simulation;
		if (enchantment > 0 && !held.IsEmpty && !simulation.gliding && simulation.environment.fluid != FluidKind.Water && (manager.isCreative || stats.hunger >= 7))
		{
			Vector3 direction = Aim().direction;
			float num = 0.458f + 0.458f * (float)(enchantment - 1);
			simulation.velocity += new DVec((double)direction.x * (double)num, 0.0, (double)direction.z * (double)num);
			inventory.DamageSlot(inventory.selected, 1);
			stats.AddExhaustion(4 * enchantment);
		}
	}

	private float EnchantmentBonus(MinecraftItemStack weapon, MinecraftNpcHealth target)
	{
		if (weapon == null || weapon.IsEmpty)
		{
			return 0f;
		}
		float num = MinecraftCombatRules.Sharpness(weapon.GetEnchantment("sharpness"));
		if (target.undead)
		{
			num += (float)weapon.GetEnchantment("smite") * 2.5f;
		}
		if (target.arthropod)
		{
			num += (float)weapon.GetEnchantment("bane_of_arthropods") * 2.5f;
		}
		if (target.aquatic)
		{
			num += (float)weapon.GetEnchantment("impaling") * 2.5f;
		}
		return num;
	}

	private MinecraftNpcHealth Sweep(MinecraftNpcHealth target, MinecraftItemStack weapon, float physical, float strength)
	{
		MinecraftNpcHealth result = null;
		int enchantment = weapon.GetEnchantment("sweeping_edge");
		float num = 1f + (float)enchantment / (float)(enchantment + 1) * physical;
		Bounds hitBounds = target.HitBounds;
		hitBounds.Expand(new Vector3(2f, 0.5f, 2f) * motor.unitsPerBlock);
		foreach (MinecraftNpcHealth npc in npcs)
		{
			if (!(npc == null) && !(npc == target) && npc.IsAvailable && hitBounds.Intersects(npc.HitBounds) && !((npc.transform.position - base.transform.position).sqrMagnitude >= 9f * motor.unitsPerBlock * motor.unitsPerBlock) && npc.Damage((num + EnchantmentBonus(weapon, npc)) * strength, base.transform.position))
			{
				npc.Knockback(0.4000000059604645, base.transform.forward);
				npc.Ignite(80 * weapon.GetEnchantment("fire_aspect"));
				if (npc.IsSchoolNpc)
				{
					result = npc;
				}
			}
		}
		return result;
	}

	private void Smash(MinecraftNpcHealth target, double fallDistance)
	{
		MinecraftEntityWorld.Actor actor = GetComponent<MinecraftEntityWorld>()?.FindActor(target);
		Vector3 feetPosition = target.FeetPosition;
		RaycastHit hitInfo;
		bool flag = Physics.Raycast(feetPosition + Vector3.up * 0.02f * motor.unitsPerBlock, Vector3.down, out hitInfo, 0.15f * motor.unitsPerBlock, -1, QueryTriggerInteraction.Ignore);
		MinecraftAudio.PlayAt((!((actor != null && actor.NativeClone == null) ? actor.grounded : flag)) ? "item.mace.smash_air" : ((fallDistance > 5.0) ? "item.mace.smash_ground_heavy" : "item.mace.smash_ground"), base.transform.position);
		if (flag && GetComponent<MinecraftBlockWorld>().TryGetBlastTarget(hitInfo, out var selected))
		{
			GetComponent<MinecraftTerrainParticles>()?.EmitCrumble(selected.itemId, new Bounds(feetPosition, new Vector3(1f, 0.05f, 1f) * motor.unitsPerBlock), 40);
		}
		foreach (MinecraftNpcHealth npc in npcs)
		{
			if (npc == null || npc == target || !npc.IsAvailable)
			{
				continue;
			}
			Vector3 vector = (npc.FeetPosition - target.FeetPosition) / motor.unitsPerBlock;
			if ((double)vector.magnitude <= 3.5 && (double)vector.sqrMagnitude > 1E-07)
			{
				double num = (3.5 - (double)vector.magnitude) * 0.699999988079071 * (double)((!(fallDistance > 5.0)) ? 1 : 2) * (double)(1f - npc.knockbackResistance);
				if (num > 0.0)
				{
					vector.Normalize();
					npc.Push(new DVec((double)vector.x * num, 0.699999988079071, (double)vector.z * num));
				}
			}
		}
	}

	public List<MinecraftNpcHealth> FindTargets(Ray ray, float rangeBlocks, float minimumBlocks = 0f, float marginBlocks = 0f)
	{
		float num = rangeBlocks * motor.unitsPerBlock;
		RaycastHit[] array = Physics.RaycastAll(ray, num, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (!motor.IsSelf(raycastHit.collider) && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null && raycastHit.collider.GetComponentInParent<MinecraftProjectile>() == null)
			{
				num = Mathf.Min(num, raycastHit.distance);
			}
		}
		List<KeyValuePair<float, MinecraftNpcHealth>> list = new List<KeyValuePair<float, MinecraftNpcHealth>>();
		foreach (MinecraftNpcHealth npc in npcs)
		{
			if (!(npc == null) && npc.IsAvailable)
			{
				Bounds hitBounds = npc.HitBounds;
				hitBounds.Expand(2f * marginBlocks * motor.unitsPerBlock);
				if (npc.IntersectAttackRay(ray, marginBlocks * motor.unitsPerBlock, out var distance) && distance <= num && Vector3.Distance(ray.origin, hitBounds.ClosestPoint(ray.origin)) >= Mathf.Max(0f, minimumBlocks - marginBlocks) * motor.unitsPerBlock)
				{
					list.Add(new KeyValuePair<float, MinecraftNpcHealth>(distance, npc));
				}
			}
		}
		list.Sort((KeyValuePair<float, MinecraftNpcHealth> a, KeyValuePair<float, MinecraftNpcHealth> b) => a.Key.CompareTo(b.Key));
		List<MinecraftNpcHealth> list2 = new List<MinecraftNpcHealth>();
		foreach (KeyValuePair<float, MinecraftNpcHealth> item in list)
		{
			list2.Add(item.Value);
		}
		return list2;
	}

	private bool CanUse(MinecraftItemStack item)
	{
		if (item == null || item.IsEmpty || item.Definition == null)
		{
			return false;
		}
		MinecraftItemDefinition definition = item.Definition;
		if (!definition.shield && !definition.bow && !definition.crossbow && !definition.trident && !definition.spear)
		{
			return IsThrowable(item);
		}
		return true;
	}

	private static bool IsThrowable(MinecraftItemStack item)
	{
		if (item != null && !item.IsEmpty)
		{
			if (!(item.id == "minecraft:ender_pearl") && !(item.id == "minecraft:snowball") && !(item.id == "minecraft:splash_potion") && !(item.id == "minecraft:lingering_potion") && !(item.id == "minecraft:experience_bottle"))
			{
				return item.id == "minecraft:wind_charge";
			}
			return true;
		}
		return false;
	}

	public bool TryLaunchGroundFirework(int slot)
	{
		if (!active || manager.ActionInputBlocked || manager.isSpectator || motor.Simulation == null || motor.Simulation.gliding)
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2 == null || slot2.IsEmpty || slot2.id != "minecraft:firework_rocket")
		{
			return false;
		}
		Ray ray = Aim();
		float distance = GetComponent<MinecraftBlockWorld>().EffectiveInteractionRange * motor.unitsPerBlock;
		if (!MinecraftLargeFireball.RaycastSolid(motor, ray, distance, out var nearest))
		{
			return false;
		}
		projectiles.Add(MinecraftProjectile.SpawnGroundFirework(this, slot2, nearest.point + nearest.normal * 0.15f * motor.unitsPerBlock));
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		return true;
	}

	public bool TryUse(int requestedSlot = -1)
	{
		if (!active || manager.ActionInputBlocked || manager.isSpectator || inventory == null || IsUsing)
		{
			return false;
		}
		int num = ((requestedSlot >= 0) ? requestedSlot : (CanUse(inventory.Held) ? inventory.selected : (CanUse(inventory.Offhand) ? 40 : (-1))));
		if (num < 0 || !CanUse(inventory.GetSlot(num)))
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = inventory.slots[num];
		MinecraftItemDefinition definition = minecraftItemStack.Definition;
		if (IsThrowable(minecraftItemStack))
		{
			if (ticks - lastThrowTick < 4 || (minecraftItemStack.id == "minecraft:ender_pearl" && pearlCooldown > 0) || (minecraftItemStack.id == "minecraft:wind_charge" && windChargeCooldown > 0))
			{
				return false;
			}
			Ray aim = Aim();
			bool flag = minecraftItemStack.id.EndsWith("potion", StringComparison.Ordinal);
			bool flag2 = minecraftItemStack.id == "minecraft:experience_bottle";
			if (flag || flag2)
			{
				aim.direction = Quaternion.AngleAxis(-20f, manager.minecraftCamera.transform.right) * aim.direction;
			}
			projectiles.Add(MinecraftProjectile.Spawn(this, minecraftItemStack, minecraftItemStack.id, aim, flag ? 0.5f : (flag2 ? 0.7f : 1.5f), critical: false, collectible: false, minecraftItemStack));
			MinecraftAudio.PlayAt("entity." + minecraftItemStack.id.Substring(10) + ".throw", base.transform.position, 0.5f, 0.4f / (UnityEngine.Random.value * 0.4f + 0.8f));
			if (minecraftItemStack.id == "minecraft:ender_pearl")
			{
				pearlCooldown = 20;
			}
			if (minecraftItemStack.id == "minecraft:wind_charge")
			{
				windChargeCooldown = 10;
			}
			if (!manager.isCreative)
			{
				inventory.Remove(num, 1);
			}
			lastThrowTick = ticks;
			motor.TriggerSwing();
			return true;
		}
		if (definition.shield && ShieldCooldown > 0)
		{
			return false;
		}
		if ((definition.bow || definition.crossbow) && !manager.isCreative && FindAmmo() < 0 && !minecraftItemStack.components.ContainsKey("minecraft:charged_projectiles"))
		{
			return false;
		}
		if (definition.trident && (minecraftItemStack.damage >= definition.maxDamage - 1 || (minecraftItemStack.GetEnchantment("riptide") > 0 && motor.Simulation.environment.fluid != FluidKind.Water)))
		{
			return false;
		}
		if (definition.crossbow && minecraftItemStack.components.TryGetValue("minecraft:charged_projectiles", out var value))
		{
			MinecraftItemStack minecraftItemStack2 = DecodeCharged(value);
			bool flag3 = minecraftItemStack.GetEnchantment("multishot") > 0;
			FireProjectile(minecraftItemStack, minecraftItemStack2.id, 3.15f, critical: true, 0f, pickup: true, minecraftItemStack2);
			if (flag3)
			{
				FireProjectile(minecraftItemStack, minecraftItemStack2.id, 3.15f, critical: true, -10f, pickup: false, minecraftItemStack2);
				FireProjectile(minecraftItemStack, minecraftItemStack2.id, 3.15f, critical: true, 10f, pickup: false, minecraftItemStack2);
			}
			minecraftItemStack.components.Remove("minecraft:charged_projectiles");
			inventory.DamageSlot(num, (!flag3) ? 1 : 3);
			return true;
		}
		usingSlot = num;
		usingStack = minecraftItemStack;
		UseTicks = 0;
		usingKind = (definition.shield ? "shield" : (definition.bow ? "bow" : (definition.crossbow ? "crossbow" : (definition.trident ? "trident" : "spear"))));
		motor.attributes.usingItem = true;
		motor.attributes.itemUseMultiplier = ((usingKind == "spear") ? 1f : 0.2f);
		return true;
	}

	public void ReleaseUse()
	{
		if (!IsUsing)
		{
			return;
		}
		MinecraftItemStack minecraftItemStack = usingStack;
		int slot = usingSlot;
		int useTicks = UseTicks;
		string text = usingKind;
		CancelUse();
		if (manager.ActionInputBlocked || minecraftItemStack == null || minecraftItemStack.IsEmpty)
		{
			return;
		}
		if (text == "bow")
		{
			float num = MinecraftCombatRules.BowPower(useTicks);
			int num2 = FindAmmo();
			if (!(num < 0.1f) && (num2 >= 0 || manager.isCreative))
			{
				string text2 = ((num2 >= 0) ? inventory.slots[num2].id : "minecraft:arrow");
				bool flag = manager.isCreative || (minecraftItemStack.GetEnchantment("infinity") > 0 && text2 == "minecraft:arrow");
				FireProjectile(minecraftItemStack, text2, num * 3f, num == 1f, 0f, !flag, (num2 >= 0) ? inventory.slots[num2] : null);
				MinecraftAudio.PlayAt("entity.arrow.shoot", base.transform.position, 1f, 1f / (UnityEngine.Random.value * 0.4f + 1.2f) + num * 0.5f);
				if (!flag && num2 >= 0)
				{
					inventory.Remove(num2, 1);
				}
				inventory.DamageSlot(slot, 1);
			}
		}
		else
		{
			if (!(text == "trident") || useTicks < 10)
			{
				return;
			}
			int enchantment = minecraftItemStack.GetEnchantment("riptide");
			inventory.DamageSlot(slot, 1);
			if (enchantment > 0)
			{
				if (motor.Simulation.environment.fluid == FluidKind.Water)
				{
					Vector3 vector = Aim().direction * (1.5f + (float)(enchantment - 1) * 0.75f);
					motor.Simulation.velocity += new DVec(vector.x, vector.y, vector.z);
					spinTicks = 20;
					if (motor.Simulation.onGround)
					{
						motor.Simulation.Move(new DVec(0.0, 1.1999999284744263, 0.0), default(MinecraftInput), motor.World);
					}
					MinecraftAudio.PlayAt("item.trident.riptide_" + Mathf.Clamp(enchantment, 1, 3), base.transform.position);
				}
			}
			else
			{
				MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
				minecraftItemStack2.count = 1;
				FireProjectile(minecraftItemStack2, "minecraft:trident", 2.5f, critical: false, 0f, !manager.isCreative);
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
			}
		}
	}

	public void CancelUse()
	{
		bool isUsing = IsUsing;
		usingSlot = -1;
		usingStack = null;
		usingKind = null;
		UseTicks = 0;
		if (isUsing && motor != null)
		{
			motor.attributes.usingItem = false;
		}
	}

	public bool TryBlock(float amount, Vector3 sourcePosition, float disableSeconds = 0f)
	{
		if (!IsBlocking || manager.isSpectator)
		{
			return false;
		}
		Vector3 vector = sourcePosition - base.transform.position;
		vector.y = 0f;
		Vector3 direction = Aim().direction;
		direction.y = 0f;
		if ((double)vector.sqrMagnitude > 1E-08 && Vector3.Dot(direction.normalized, vector.normalized) < 0f)
		{
			return false;
		}
		inventory.DamageSlot(usingSlot, MinecraftCombatRules.ShieldWear(amount));
		MinecraftAudio.PlayAt("item.shield.block", base.transform.position, 1f, 0.8f + UnityEngine.Random.value * 0.4f);
		if (disableSeconds > 0f)
		{
			ShieldCooldown = Mathf.RoundToInt(disableSeconds * 20f);
			CancelUse();
		}
		return true;
	}

	public bool ReceiveNpcAttack(MinecraftNpcHealth npc, float damage)
	{
		if (!active || manager.isCreative || manager.isSpectator || stats.IsDead || stats.difficulty == MinecraftPlayerStats.Difficulty.Peaceful)
		{
			return false;
		}
		MinecraftDeathMessageContext.Record("minecraft:mob_attack", npc.DisplayName);
		if (!stats.DamageByType(damage, "minecraft:mob_attack", npc.transform.position, livingNonPlayerSource: true, (npc.EntityId == "school:baldi" || npc.EntityId == "minecraft:vindicator") ? 5 : 0))
		{
			return false;
		}
		manager.GetComponent<MinecraftEntityWorld>()?.OnCompanionOwnerHurt(npc);
		if (stats.LastDamageUsedTotem && npc.EntityId == "school:baldi")
		{
			stats.RecoverFromBaldiCatch();
		}
		if (inventory != null)
		{
			for (int i = 0; i < inventory.slots.Length; i++)
			{
				if (i == inventory.selected || i >= 36)
				{
					int enchantment = inventory.slots[i].GetEnchantment("thorns");
					if (enchantment > 0 && UnityEngine.Random.value < (float)enchantment * 0.15f)
					{
						npc.Damage(UnityEngine.Random.Range(1f, 5f), base.transform.position);
						inventory.DamageSlot(i, 2);
					}
				}
			}
		}
		return true;
	}

	public static bool HandleContact(Collider other)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode)
		{
			return false;
		}
		MinecraftCombat component = instance.GetComponent<MinecraftCombat>();
		MinecraftNpcHealth minecraftNpcHealth = ((other != null) ? other.GetComponentInParent<MinecraftNpcHealth>() : null);
		if (component == null)
		{
			return false;
		}
		if (minecraftNpcHealth == null && other != null)
		{
			BaldiScript componentInParent = other.GetComponentInParent<BaldiScript>();
			if (componentInParent != null)
			{
				component.RegisterNpc(componentInParent.gameObject, "baldi");
				minecraftNpcHealth = componentInParent.GetComponent<MinecraftNpcHealth>();
			}
		}
		if (minecraftNpcHealth == null)
		{
			if (!IsBaldiCollider(other))
			{
				return false;
			}
			MinecraftPlayerStats component2 = instance.GetComponent<MinecraftPlayerStats>();
			if (!component2.TryProtectNativeBaldiCatch() && !instance.isCreative && !instance.isSpectator)
			{
				MinecraftDeathMessageContext.Record("minecraft:mob_attack", "Baldi");
				component2.DamageByType(component2.health + component2.absorption + 100f, "minecraft:mob_attack", other.transform.position, livingNonPlayerSource: true);
			}
			return true;
		}
		if (minecraftNpcHealth.IsRuntimeSpawned && minecraftNpcHealth.GetComponent<MinecraftNativeNpcClone>() == null)
		{
			return true;
		}
		if (instance.BaldiPlayer != null && instance.BaldiPlayer.gc.debugMode)
		{
			return true;
		}
		if (!minecraftNpcHealth.IsMounted)
		{
			minecraftNpcHealth.TryContactAttack(component);
		}
		return true;
	}

	public static bool IsBaldiCollider(Collider collider)
	{
		if (collider == null)
		{
			return false;
		}
		MinecraftNpcHealth componentInParent = collider.GetComponentInParent<MinecraftNpcHealth>();
		if ((!(componentInParent != null) || !(componentInParent.EntityId == "school:baldi")) && !(collider.GetComponentInParent<BaldiScript>() != null))
		{
			return collider.transform.name == "Baldi";
		}
		return true;
	}

	public void RewardKill(MinecraftNpcHealth npc)
	{
		SpawnExperience(npc.FeetPosition, npc.experienceReward);
	}

	public void SpawnExperience(Vector3 worldPosition, int amount)
	{
		if (active)
		{
			int num = amount;
			while (num > 0)
			{
				int num2 = MinecraftExperienceOrb.OrbValue(num);
				num -= num2;
				experienceOrbs.Add(MinecraftExperienceOrb.Spawn(this, worldPosition, num2));
			}
		}
	}

	public bool TryCollectExperience(int value)
	{
		if (!active || experiencePickupDelay > 0)
		{
			return false;
		}
		experiencePickupDelay = 2;
		int num = ((inventory != null) ? MinecraftExperienceOrb.RepairWithExperience(inventory, value) : value);
		if (num > 0)
		{
			GetComponent<MinecraftExperience>()?.AddPoints(num);
		}
		return true;
	}

	private int FindAmmo()
	{
		if (inventory == null)
		{
			return -1;
		}
		if (IsArrow(inventory.Offhand))
		{
			return 40;
		}
		if (IsArrow(inventory.Held))
		{
			return inventory.selected;
		}
		for (int i = 0; i < 36; i++)
		{
			if (IsArrow(inventory.slots[i]))
			{
				return i;
			}
		}
		return -1;
	}

	private static bool IsArrow(MinecraftItemStack item)
	{
		if (item != null && !item.IsEmpty)
		{
			if (!(item.id == "minecraft:arrow") && !(item.id == "minecraft:tipped_arrow"))
			{
				return item.id == "minecraft:spectral_arrow";
			}
			return true;
		}
		return false;
	}

	private static string EncodeCharged(MinecraftItemStack item)
	{
		StringBuilder stringBuilder = new StringBuilder("[{id:\"").Append(item.id).Append("\",count:1,components:{");
		bool flag = true;
		foreach (KeyValuePair<string, string> component in item.components)
		{
			if (!flag)
			{
				stringBuilder.Append(',');
			}
			flag = false;
			stringBuilder.Append('"').Append(component.Key).Append("\":")
				.Append(component.Value);
		}
		return stringBuilder.Append("}}]").ToString();
	}

	private static MinecraftItemStack DecodeCharged(string raw)
	{
		if (!raw.StartsWith("[", StringComparison.Ordinal))
		{
			return new MinecraftItemStack(raw);
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(raw.Substring(1, raw.Length - 2), ','))
		{
			Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(item);
			if (!dictionary.TryGetValue("id", out var value))
			{
				continue;
			}
			MinecraftItemStack minecraftItemStack = new MinecraftItemStack(MinecraftCommandReader.Unquote(value));
			if (dictionary.TryGetValue("components", out var value2))
			{
				foreach (KeyValuePair<string, string> item2 in MinecraftCommandDispatcher.ComponentMap(value2))
				{
					minecraftItemStack.components[item2.Key] = item2.Value;
				}
			}
			return minecraftItemStack;
		}
		return new MinecraftItemStack("minecraft:arrow");
	}

	public void LaunchMobPotion(MinecraftNpcHealth caster, MinecraftItemStack payload, Ray aim, float speed, float uncertainty)
	{
		if (!(caster == null) && payload != null && !payload.IsEmpty)
		{
			projectiles.Add(MinecraftProjectile.Spawn(this, payload, payload.id, aim, speed, critical: false, collectible: false, payload, dispenser: true, uncertainty, caster));
		}
	}

	public bool DispenseProjectile(MinecraftItemStack payload, Ray aim)
	{
		if (payload == null || payload.IsEmpty)
		{
			return false;
		}
		bool flag = payload.id == "minecraft:splash_potion" || payload.id == "minecraft:lingering_potion";
		bool flag2 = payload.id == "minecraft:arrow" || payload.id == "minecraft:tipped_arrow" || payload.id == "minecraft:spectral_arrow";
		if (!flag && !flag2 && payload.id != "minecraft:snowball")
		{
			return false;
		}
		projectiles.Add(MinecraftProjectile.Spawn(this, new MinecraftItemStack("minecraft:bow"), payload.id, aim, flag ? 1.375f : 1.1f, critical: false, flag2, payload, dispenser: true, flag ? 3 : 6));
		return true;
	}

	private void FireProjectile(MinecraftItemStack weapon, string id, float speed, bool critical, float yaw, bool pickup = true, MinecraftItemStack payload = null)
	{
		Ray aim = Aim();
		aim.direction = Quaternion.AngleAxis(yaw, Vector3.up) * aim.direction;
		MinecraftProjectile item = MinecraftProjectile.Spawn(this, weapon, id, aim, speed, critical, pickup && !manager.isCreative, payload);
		projectiles.Add(item);
	}

	private void TickSpear()
	{
		MinecraftItemDefinition definition = usingStack.Definition;
		float[] spearParameters = definition.spearParameters;
		if (spearParameters == null || spearParameters.Length < 9 || UseTicks < (int)(spearParameters[2] * 20f))
		{
			return;
		}
		int num = UseTicks - (int)(spearParameters[2] * 20f);
		Ray ray = Aim();
		float num2 = Vector3.Dot(ray.direction, motor.ToWorld(motor.Simulation.lastMovement) * 20f / motor.unitsPerBlock);
		foreach (MinecraftNpcHealth item in FindTargets(ray, manager.isCreative ? 6.5f : 4.5f, 2f, 0.125f))
		{
			if (lastSpearContact.TryGetValue(item, out var value) && ticks - value < 10)
			{
				continue;
			}
			lastSpearContact[item] = ticks;
			NavMeshAgent component = item.GetComponent<NavMeshAgent>();
			float num3 = ((component != null) ? Vector3.Dot(ray.direction, component.velocity / motor.unitsPerBlock) : 0f);
			float num4 = Mathf.Max(0f, num2 - num3);
			bool flag = (float)num <= spearParameters[7] * 20f && num4 >= spearParameters[8];
			bool flag2 = (float)num <= spearParameters[5] * 20f && num2 >= spearParameters[6];
			int num5;
			if (flag)
			{
				num5 = (item.Damage(BaseAttackDamage + Mathf.Floor(num4 * spearParameters[1]) + EnchantmentBonus(usingStack, item), base.transform.position, bypassArmor: false, bypassCooldown: false, (float)(-usingStack.GetEnchantment("breach")) * 0.15f, bypassResistance: false, noKnockback: true) ? 1 : 0);
				if (num5 != 0)
				{
					item.Ignite(80 * usingStack.GetEnchantment("fire_aspect"));
					NotifyPlayerAttack(item);
				}
			}
			else
			{
				num5 = 0;
			}
			if (flag2)
			{
				item.Knockback(0.4, base.transform.forward);
				double num6 = (BaseAttackKnockback + (float)usingStack.GetEnchantment("knockback")) / 2f;
				if (num6 > 0.0)
				{
					item.Knockback(num6, base.transform.forward);
				}
			}
			if (((uint)num5 | (flag2 ? 1u : 0u)) != 0)
			{
				inventory.DamageSlot(usingSlot, definition.durabilityPerAttack);
				stats.AddExhaustion(0.1f);
			}
		}
	}

	private void WindBurst(int level)
	{
		MinecraftProjectile.TriggerWindExplosion(this, motor, base.transform.position, 3.5f, level switch
		{
			3 => 2.2f, 
			2 => 1.75f, 
			1 => 1.2f, 
			_ => 1.5f + (float)(level - 1) * 0.35f, 
		}, fallProtection: false, playerSource: true, "entity.wind_charge.wind_burst");
	}
}
