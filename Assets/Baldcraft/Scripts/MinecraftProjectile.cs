using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.Rendering;

public class MinecraftProjectile : MonoBehaviour
{
	private MinecraftCombat owner;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private MinecraftItemStack weapon;

	private MinecraftItemStack pickupStack;

	private string itemId;

	private DVec position;

	private DVec velocity;

	private Vector3 oldPosition;

	private bool critical;

	private bool collectible;

	private bool stopped;

	private bool dealtDamage;

	private bool discarded;

	private bool dispenser;

	private bool breezeWind;

	private Vector3 dispenserOrigin;

	private MinecraftNpcHealth npcOwner;

	private MinecraftNpcHealth lastDeflectedBy;

	private int age;

	private int stuckTicks;

	private int loyalty;

	private int piercing;

	private readonly HashSet<int> piercedCrystals = new HashSet<int>();

	private readonly HashSet<int> piercedFrames = new HashSet<int>();

	private readonly HashSet<int> piercedPaintings = new HashSet<int>();

	private readonly HashSet<MinecraftNpcHealth> pierced = new HashSet<MinecraftNpcHealth>();

	private Material material;

	private bool fireworkAngled = true;

	private bool rocketHorizontalCollision;

	private int fireworkLifetime;

	private List<MinecraftFireworkBurst.Explosion> fireworks;

	private readonly List<DBox> rocketShapes = new List<DBox>();

	private static readonly List<MinecraftProjectile> redirectable = new List<MinecraftProjectile>();

	private Transform projectileVisual;

	private Transform windOuter;

	private Transform windCore;

	private readonly List<Mesh> visualMeshes = new List<Mesh>();

	private readonly List<Material> visualMaterials = new List<Material>();

	private Vector3 DamageOrigin
	{
		get
		{
			if (!(npcOwner != null))
			{
				if (!dispenser)
				{
					return owner.transform.position;
				}
				return dispenserOrigin;
			}
			return npcOwner.FeetPosition;
		}
	}

	private int PiercedEntityCount => pierced.Count + piercedPaintings.Count + piercedFrames.Count + piercedCrystals.Count;

	private bool IsTrident => itemId == "minecraft:trident";

	private bool IsArrow
	{
		get
		{
			if (!(itemId == "minecraft:arrow") && !(itemId == "minecraft:tipped_arrow"))
			{
				return itemId == "minecraft:spectral_arrow";
			}
			return true;
		}
	}

	private bool IsPotion
	{
		get
		{
			if (!(itemId == "minecraft:splash_potion"))
			{
				return itemId == "minecraft:lingering_potion";
			}
			return true;
		}
	}

	private bool IsWind => itemId == "minecraft:wind_charge";

	private bool IsFirework => itemId == "minecraft:firework_rocket";

	private bool IsThrown
	{
		get
		{
			if (!IsArrow && !IsTrident && !IsWind)
			{
				return !IsFirework;
			}
			return false;
		}
	}

	public static MinecraftProjectile Spawn(MinecraftCombat owner, MinecraftItemStack weapon, string itemId, Ray aim, float speed, bool critical, bool collectible, MinecraftItemStack payload = null, bool dispenser = false, float uncertainty = 1f, MinecraftNpcHealth npcOwner = null)
	{
		GameObject go = new GameObject("Minecraft " + itemId.Substring(itemId.IndexOf(':') + 1));
		MinecraftProjectile p = go.AddComponent<MinecraftProjectile>();
		p.owner = owner;
		p.motor = owner.GetComponent<MinecraftPlayerController>();
		p.inventory = owner.GetComponent<MinecraftInventory>();
		p.dispenser = dispenser;
		p.dispenserOrigin = aim.origin;
		p.npcOwner = npcOwner;
		p.breezeWind = itemId == "minecraft:wind_charge" && npcOwner != null && npcOwner.EntityId == "minecraft:breeze";
		p.weapon = weapon.Clone();
		p.itemId = itemId;
		p.critical = critical;
		p.collectible = collectible;
		p.pickupStack = ((payload != null) ? payload.Clone() : ((itemId == "minecraft:trident") ? weapon.Clone() : new MinecraftItemStack(itemId)));
		p.pickupStack.count = 1;
		p.position = p.motor.ToBlocks(aim.origin - Vector3.up * ((dispenser || p.IsWind) ? 0f : 0.1f) * p.motor.unitsPerBlock);
		Vector3 normalized = aim.direction.normalized;
		p.velocity = new DVec((double)normalized.x + Triangle() * (double)uncertainty, (double)normalized.y + Triangle() * (double)uncertainty, (double)normalized.z + Triangle() * (double)uncertainty) * speed;
		if (!dispenser && p.motor.Simulation != null)
		{
			DVec lastMovement = p.motor.Simulation.lastMovement;
			p.velocity += new DVec(lastMovement.x, p.motor.Simulation.onGround ? 0.0 : lastMovement.y, lastMovement.z);
		}
		p.loyalty = ((itemId == "minecraft:trident") ? weapon.GetEnchantment("loyalty") : 0);
		p.piercing = ((itemId != "minecraft:trident" && weapon.Definition != null && weapon.Definition.crossbow) ? weapon.GetEnchantment("piercing") : 0);
		go.transform.position = (p.oldPosition = p.motor.ToWorld(p.position));
		p.BuildVisual();
		if (p.IsWind)
		{
			redirectable.Add(p);
		}
		if (p.IsFirework)
		{
			p.InitializeFirework();
		}
		MinecraftCommandEntity.Register(go, p.breezeWind ? "minecraft:breeze_wind_charge" : itemId, p.pickupStack.DisplayName, (p.IsArrow || p.IsTrident) ? 0.5f : 0.25f, () => p.motor.ToWorld(p.position), delegate(Vector3 destination)
		{
			p.position = p.motor.ToBlocks(destination);
			p.oldPosition = destination;
			go.transform.position = destination;
		}, p.Discard);
		MinecraftSculk.Emit(3, aim.origin, !dispenser, sneaking: false, null, projectile: true);
		return p;
	}

	private static double Triangle()
	{
		return 0.0172275 * (double)(UnityEngine.Random.value - UnityEngine.Random.value);
	}

	public void Tick()
	{
		if (discarded)
		{
			return;
		}
		if (owner == null || motor == null || !motor.isActive)
		{
			Discard();
			return;
		}
		age++;
		oldPosition = motor.ToWorld(position);
		if (position.y < -128.0 || (stopped && stuckTicks >= 1200))
		{
			Discard();
			return;
		}
		if (itemId == "minecraft:ender_pearl" && !dispenser && owner.GetComponent<MinecraftPlayerStats>().IsDead && MinecraftCommandRules.GetBool("ender_pearls_vanish_on_death"))
		{
			Discard();
			return;
		}
		if (IsFirework)
		{
			TickFirework();
			return;
		}
		if (IsTrident && loyalty > 0 && (dealtDamage || stopped))
		{
			if (owner.GetComponent<MinecraftPlayerStats>().IsDead)
			{
				stopped = true;
				loyalty = 0;
				return;
			}
			DVec dVec = motor.ToBlocks(owner.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock) - position;
			if (dVec.LengthSquared < 1.0)
			{
				if (!collectible || inventory.Add(pickupStack.Clone()) == 0)
				{
					Discard();
				}
			}
			else
			{
				position.y += dVec.y * 0.015 * (double)loyalty;
				velocity = velocity * 0.95 + dVec * (0.05 * (double)loyalty / Math.Sqrt(dVec.LengthSquared));
				position += velocity;
			}
			return;
		}
		if (stopped)
		{
			stuckTicks++;
			if (collectible && stuckTicks > 5 && Vector3.Distance(motor.ToWorld(position), owner.transform.position + Vector3.up * motor.unitsPerBlock * 0.6f) < motor.unitsPerBlock * 1.3f && inventory.Add(pickupStack.Clone()) == 0)
			{
				Discard();
			}
			return;
		}
		bool flag = InWater(position);
		if (IsThrown)
		{
			velocity = (velocity - new DVec(0.0, IsPotion ? 0.05 : ((itemId == "minecraft:experience_bottle") ? 0.07 : 0.03), 0.0)) * (flag ? 0.800000011920929 : 0.9900000095367432);
		}
		Vector3 vector = motor.ToWorld(position);
		Vector3 vector2 = motor.ToWorld(velocity);
		float magnitude = vector2.magnitude;
		if ((double)magnitude < 1E-07)
		{
			return;
		}
		Ray ray = new Ray(vector, vector2 / magnitude);
		float blockDistance = magnitude;
		RaycastHit raycastHit = default(RaycastHit);
		bool flag2 = false;
		bool queriesHitBackfaces = Physics.queriesHitBackfaces;
		RaycastHit[] array;
		try
		{
			Physics.queriesHitBackfaces = true;
			array = Physics.RaycastAll(ray, magnitude, -1, QueryTriggerInteraction.Ignore);
		}
		finally
		{
			Physics.queriesHitBackfaces = queriesHitBackfaces;
		}
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit raycastHit2 = array2[i];
			if (!motor.IsSelf(raycastHit2.collider) && !(raycastHit2.collider.GetComponentInParent<MinecraftProjectile>() != null) && !(raycastHit2.collider.GetComponentInParent<MinecraftNpcHealth>() != null) && (!flag2 || raycastHit2.distance < blockDistance))
			{
				blockDistance = raycastHit2.distance;
				raycastHit = raycastHit2;
				flag2 = true;
			}
		}
		float num = float.PositiveInfinity;
		if ((dispenser || lastDeflectedBy != null) && (!IsTrident || !dealtDamage) && !owner.GetComponent<MinecraftIntegrationManager>().isSpectator && !owner.GetComponent<MinecraftIntegrationManager>().isCreative)
		{
			MinecraftPhysics simulation = motor.Simulation;
			Vector3 vector3 = motor.ToWorld(simulation.position);
			Bounds bounds = new Bounds(vector3 + Vector3.up * (float)simulation.Height * 0.5f * motor.unitsPerBlock, new Vector3(0.6f, (float)simulation.Height, 0.6f) * motor.unitsPerBlock);
			bounds.Expand(0.6f * motor.unitsPerBlock);
			if (bounds.IntersectRay(ray, out var distance) && distance <= blockDistance)
			{
				num = distance;
				blockDistance = distance;
			}
		}
		float num2 = ((IsThrown || IsWind) ? Mathf.Clamp((float)(age - 3) / 20f, 0f, 0.3f) : 0.3f);
		List<MinecraftNpcHealth> list = owner.FindTargets(ray, magnitude / motor.unitsPerBlock, 0f, num2);
		MinecraftPaintings paintings = owner.GetComponent<MinecraftPaintings>();
		float paintingDistance = float.PositiveInfinity;
		MinecraftPaintings.Painting painting = (((!IsTrident || !dealtDamage) && paintings != null) ? paintings.FindProjectileTarget(ray, blockDistance, out paintingDistance, piercedPaintings) : null);
		MinecraftItemFrames frames = owner.GetComponent<MinecraftItemFrames>();
		float frameDistance = float.PositiveInfinity;
		MinecraftItemFrames.Frame frame = (((!IsTrident || !dealtDamage) && frames != null) ? frames.FindProjectileTarget(ray, blockDistance, out frameDistance, piercedFrames) : null);
		MinecraftEndCrystals crystals = owner.GetComponent<MinecraftEndCrystals>();
		float crystalDistance = float.PositiveInfinity;
		MinecraftEndCrystals.Crystal crystal = ((!IsWind && (!IsTrident || !dealtDamage) && crystals != null) ? crystals.FindProjectileTarget(ray, blockDistance, out crystalDistance, piercedCrystals) : null);
		MinecraftEntityWorld entities = owner.GetComponent<MinecraftEntityWorld>();
		Camera minecraftCamera = owner.GetComponent<MinecraftIntegrationManager>().minecraftCamera;
		Vector3 deflectorAim = ((!dispenser && minecraftCamera != null) ? minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay().direction : ray.direction);
		float passedDistance = 0f;
		foreach (MinecraftNpcHealth item in list)
		{
			if (item == npcOwner || pierced.Contains(item) || (IsTrident && dealtDamage))
			{
				continue;
			}
			item.HitBounds.Expand(2f * num2 * motor.unitsPerBlock);
			if (item.IntersectAttackRay(ray, num2 * motor.unitsPerBlock, out var distance2) && !(distance2 > blockDistance))
			{
				if (!PaintingsBefore(distance2))
				{
					return;
				}
				position = motor.ToBlocks(ray.GetPoint(distance2));
				MinecraftSculk.Emit(2, ray.GetPoint(distance2), !dispenser, sneaking: false, npcOwner, projectile: true);
				if (!HitEntity(item))
				{
					return;
				}
				passedDistance = distance2 + 0.0001f * motor.unitsPerBlock;
			}
		}
		if (!PaintingsBefore(blockDistance))
		{
			return;
		}
		if (num < float.PositiveInfinity)
		{
			position = motor.ToBlocks(ray.GetPoint(num));
			MinecraftSculk.Emit(2, ray.GetPoint(num), !dispenser, sneaking: false, npcOwner, projectile: true);
			if (IsArrow)
			{
				float amount = Mathf.Ceil((float)Math.Sqrt(velocity.LengthSquared) * 2f);
				MinecraftDeathMessageContext.Record("minecraft:arrow", (npcOwner != null) ? npcOwner.DisplayName : (dispenser ? null : MinecraftChatSystem.Instance?.playerName), "Arrow");
				bool num3 = owner.GetComponent<MinecraftPlayerStats>().DamageByType(amount, "minecraft:arrow", vector);
				if (num3 && itemId == "minecraft:tipped_arrow")
				{
					ApplyPotionPlayer(owner, pickupStack, 1f, -1f, cloud: false, arrow: true);
				}
				if (num3)
				{
					Discard();
					return;
				}
				position = motor.ToBlocks(ray.GetPoint(num) - ray.direction * 0.05f * motor.unitsPerBlock);
				velocity *= -0.1;
				critical = false;
			}
			else if (IsWind)
			{
				MinecraftDeathMessageContext.Record("minecraft:wind_charge", (npcOwner != null) ? npcOwner.DisplayName : null, "Wind Charge");
				owner.GetComponent<MinecraftPlayerStats>().DamageByType(1f, "minecraft:wind_charge", DamageOrigin, npcOwner != null);
				Impact(ray.GetPoint(num), null);
			}
			else if (IsTrident)
			{
				dealtDamage = true;
				MinecraftDeathMessageContext.Record("minecraft:trident", (npcOwner != null) ? npcOwner.DisplayName : null, "Trident");
				owner.GetComponent<MinecraftPlayerStats>().DamageByType(8f, "minecraft:trident", DamageOrigin, npcOwner != null);
				MinecraftAudio.PlayAt("item.trident.hit", motor.ToWorld(position));
				velocity = velocity.Multiply(-0.01, -0.1, -0.01);
				if (loyalty <= 0)
				{
					stopped = true;
				}
			}
			else
			{
				Impact(ray.GetPoint(num), null);
			}
		}
		else if (flag2)
		{
			MinecraftSculk.Emit(2, raycastHit.point, !dispenser, sneaking: false, null, projectile: true);
			owner.GetComponent<MinecraftDecorations>()?.ProjectileHit(raycastHit.collider.GetComponentInParent<MinecraftPlacedBlock>(), raycastHit.point, raycastHit.normal);
			owner.GetComponent<MinecraftContainers>()?.PotProjectileHit(raycastHit.collider.GetComponentInParent<MinecraftPlacedBlock>(), npcOwner != null, breezeWind ? "minecraft:breeze_wind_charge" : itemId, pickupStack, !dispenser && npcOwner == null);
			position = motor.ToBlocks(raycastHit.point - ray.direction * 0.05f * motor.unitsPerBlock);
			if (IsArrow && weapon.GetEnchantment("flame") > 0)
			{
				MinecraftPlacedBlock componentInParent = raycastHit.collider.GetComponentInParent<MinecraftPlacedBlock>();
				if (componentInParent != null && componentInParent.blockId == "minecraft:tnt" && MinecraftExplosives.PrimeBlock(componentInParent) != null)
				{
					Discard();
					return;
				}
			}
			if (!IsArrow && !IsTrident)
			{
				Impact(raycastHit.point, null, raycastHit.normal);
				return;
			}
			MinecraftAudio.PlayAt(IsTrident ? "item.trident.hit_ground" : "entity.arrow.hit", raycastHit.point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
			stopped = true;
			velocity = default(DVec);
			critical = false;
		}
		else
		{
			position = motor.ToBlocks(vector) + velocity;
			if (IsArrow || IsTrident)
			{
				velocity *= (double)((!InWater(position)) ? 0.99f : (IsArrow ? 0.6f : 0.99f));
				velocity.y -= 0.05;
			}
		}
		bool PaintingsBefore(float limit)
		{
			while ((painting != null && paintingDistance <= limit) || (frame != null && frameDistance <= limit) || (crystal != null && crystalDistance <= limit))
			{
				bool flag3 = frame != null && (painting == null || frameDistance <= paintingDistance);
				float num4 = (flag3 ? frameDistance : ((painting != null) ? paintingDistance : float.PositiveInfinity));
				bool flag4 = crystal != null && crystalDistance <= num4;
				if (flag4)
				{
					num4 = crystalDistance;
				}
				if (!RedirectBefore(num4))
				{
					return false;
				}
				position = motor.ToBlocks(ray.GetPoint(num4));
				MinecraftSculk.Emit(2, motor.ToWorld(position), !dispenser, sneaking: false, npcOwner, projectile: true);
				if (flag4 ? (!HitCrystal(crystals, crystal)) : (flag3 ? (!HitFrame(frames, frame)) : (!HitPainting(paintings, painting))))
				{
					return false;
				}
				passedDistance = num4 + 0.0001f * motor.unitsPerBlock;
				if (flag4)
				{
					crystal = crystals.FindProjectileTarget(ray, blockDistance, out crystalDistance, piercedCrystals);
				}
				else if (flag3)
				{
					frame = frames.FindProjectileTarget(ray, blockDistance, out frameDistance, piercedFrames);
				}
				else
				{
					painting = paintings.FindProjectileTarget(ray, blockDistance, out paintingDistance, piercedPaintings);
				}
			}
			return RedirectBefore(limit);
		}
		bool RedirectBefore(float limit)
		{
			Ray ray2 = new Ray(ray.GetPoint(passedDistance), ray.direction);
			if (entities == null || limit < passedDistance || !entities.TryDeflectFireballByProjectile(ray2, limit - passedDistance, deflectorAim, !dispenser, npcOwner, out var distance3, IsWind))
			{
				return true;
			}
			position = motor.ToBlocks(ray2.GetPoint(distance3));
			MinecraftSculk.Emit(2, motor.ToWorld(position), !dispenser, sneaking: false, npcOwner, projectile: true);
			if (IsArrow)
			{
				velocity *= -0.1;
				critical = false;
				if (velocity.LengthSquared < 1E-07)
				{
					stopped = true;
				}
			}
			else if (IsTrident)
			{
				dealtDamage = true;
				velocity = velocity.Multiply(-0.01, -0.1, -0.01);
				if (loyalty <= 0)
				{
					stopped = true;
				}
			}
			else
			{
				Impact(motor.ToWorld(position), null);
			}
			return false;
		}
	}

	private bool HitCrystal(MinecraftEndCrystals service, MinecraftEndCrystals.Crystal crystal)
	{
		if (IsArrow && piercing > 0)
		{
			if (PiercedEntityCount >= piercing + 1)
			{
				Discard();
				return false;
			}
			piercedCrystals.Add(crystal.root.GetInstanceID());
		}
		bool flag = !dispenser && npcOwner == null;
		bool bypassInvulnerable = flag && owner.GetComponent<MinecraftIntegrationManager>().isCreative;
		bool flag2 = (IsArrow || IsTrident || IsWind || itemId == "minecraft:ender_pearl" || itemId == "minecraft:snowball") && service.DamageCrystal(crystal, explosion: false, npcOwner, flag, bypassInvulnerable);
		if (IsArrow)
		{
			if (flag2)
			{
				MinecraftAudio.PlayAt("entity.arrow.hit", motor.ToWorld(position));
				if (piercing > 0)
				{
					return true;
				}
				Discard();
			}
			else
			{
				velocity *= -0.1;
				critical = false;
				if (velocity.LengthSquared < 1E-07)
				{
					stopped = true;
				}
			}
		}
		else if (IsTrident)
		{
			dealtDamage = true;
			MinecraftAudio.PlayAt("item.trident.hit", motor.ToWorld(position));
			velocity = velocity.Multiply(-0.01, -0.1, -0.01);
			if (loyalty <= 0)
			{
				stopped = true;
			}
		}
		else
		{
			Impact(motor.ToWorld(position), null);
		}
		return false;
	}

	private bool HitFrame(MinecraftItemFrames service, MinecraftItemFrames.Frame frame)
	{
		if (IsArrow && piercing > 0)
		{
			if (PiercedEntityCount >= piercing + 1)
			{
				Discard();
				return false;
			}
			piercedFrames.Add(frame.root.GetInstanceID());
		}
		bool creative = !dispenser && npcOwner == null && owner.GetComponent<MinecraftIntegrationManager>().isCreative;
		bool flag = (IsArrow || IsTrident || IsWind || itemId == "minecraft:ender_pearl" || itemId == "minecraft:snowball") && service.DamageFrame(frame, creative, npcOwner != null);
		if (IsArrow)
		{
			if (flag)
			{
				MinecraftAudio.PlayAt("entity.arrow.hit", motor.ToWorld(position));
				if (piercing > 0)
				{
					return true;
				}
				Discard();
			}
			else
			{
				velocity *= -0.1;
				critical = false;
				if (velocity.LengthSquared < 1E-07)
				{
					stopped = true;
				}
			}
		}
		else if (IsTrident)
		{
			dealtDamage = true;
			MinecraftAudio.PlayAt("item.trident.hit", motor.ToWorld(position));
			velocity = velocity.Multiply(-0.01, -0.1, -0.01);
			if (loyalty <= 0)
			{
				stopped = true;
			}
		}
		else
		{
			Impact(motor.ToWorld(position), null);
		}
		return false;
	}

	private bool HitPainting(MinecraftPaintings service, MinecraftPaintings.Painting painting)
	{
		if (IsArrow && piercing > 0)
		{
			if (PiercedEntityCount >= piercing + 1)
			{
				Discard();
				return false;
			}
			piercedPaintings.Add(painting.root.GetInstanceID());
		}
		bool creative = !dispenser && npcOwner == null && owner.GetComponent<MinecraftIntegrationManager>().isCreative;
		bool flag = (IsArrow || IsTrident || IsWind || itemId == "minecraft:ender_pearl" || itemId == "minecraft:snowball") && service.DamagePainting(painting, creative, npcOwner != null);
		if (IsArrow)
		{
			if (flag)
			{
				MinecraftAudio.PlayAt("entity.arrow.hit", motor.ToWorld(position));
				if (piercing > 0)
				{
					return true;
				}
				Discard();
			}
			else
			{
				velocity *= -0.1;
				critical = false;
				if (velocity.LengthSquared < 1E-07)
				{
					stopped = true;
				}
			}
		}
		else if (IsTrident)
		{
			dealtDamage = true;
			MinecraftAudio.PlayAt("item.trident.hit", motor.ToWorld(position));
			velocity = velocity.Multiply(-0.01, -0.1, -0.01);
			if (loyalty <= 0)
			{
				stopped = true;
			}
		}
		else
		{
			Impact(motor.ToWorld(position), null);
		}
		return false;
	}

	private bool HitEntity(MinecraftNpcHealth target)
	{
		if (target.EntityId == "minecraft:breeze" && !IsWind)
		{
			if (lastDeflectedBy != target)
			{
				velocity *= -0.5;
				lastDeflectedBy = target;
				MinecraftAudio.PlayAt("entity.breeze.deflect", target.FeetPosition);
			}
			position += velocity * (0.01 / Math.Max(0.0001, Math.Sqrt(velocity.LengthSquared)));
			return false;
		}
		if (!IsArrow && !IsTrident)
		{
			if (!IsPotion && itemId != "minecraft:experience_bottle")
			{
				float amount = (IsWind ? 1 : ((itemId == "minecraft:snowball" && target.EntityId == "minecraft:blaze") ? 3 : 0));
				if (target.DamageByType(amount, DamageOrigin, IsWind ? "minecraft:wind_charge" : "minecraft:thrown", !dispenser, npcOwner) && !dispenser)
				{
					owner.NotifyPlayerAttack(target);
				}
			}
			Impact(motor.ToWorld(position), target);
			return false;
		}
		if (IsArrow && piercing > 0)
		{
			if (PiercedEntityCount >= piercing + 1)
			{
				Discard();
				return false;
			}
			pierced.Add(target);
		}
		float num;
		if (IsTrident)
		{
			num = 8f + (target.aquatic ? (2.5f * (float)weapon.GetEnchantment("impaling")) : 0f);
		}
		else
		{
			float num2 = 2f + MinecraftCombatRules.Sharpness(weapon.GetEnchantment("power"));
			num = Mathf.Ceil((float)(Math.Sqrt(velocity.LengthSquared) * (double)num2));
			if (critical)
			{
				num += (float)UnityEngine.Random.Range(0, (int)num / 2 + 2);
			}
		}
		bool flag = target.DamageByType(num, DamageOrigin, IsTrident ? "minecraft:trident" : "minecraft:arrow", !dispenser, npcOwner);
		bool flag2 = !flag && target.EntityId == "minecraft:enderman";
		if (flag && !dispenser)
		{
			owner.NotifyPlayerAttack(target);
		}
		if (flag)
		{
			int enchantment = weapon.GetEnchantment("punch");
			if (enchantment > 0 && velocity.HorizontalSquared > 0.0)
			{
				double num3 = (double)enchantment * 0.6 * (double)Math.Max(0f, 1f - target.knockbackResistance) / Math.Sqrt(velocity.HorizontalSquared);
				if (num3 > 0.0)
				{
					target.Push(new DVec(velocity.x * num3, 0.1, velocity.z * num3));
				}
			}
			if (weapon.GetEnchantment("flame") > 0)
			{
				target.Ignite(100);
			}
			if (itemId == "minecraft:tipped_arrow")
			{
				ApplyPotion(target, pickupStack, 1f, arrow: true, DamageOrigin);
			}
		}
		if (IsTrident)
		{
			dealtDamage = true;
			if (flag2)
			{
				return false;
			}
			MinecraftAudio.PlayAt("item.trident.hit", motor.ToWorld(position));
			velocity = velocity.Multiply(-0.01, -0.1, -0.01);
			if (loyalty <= 0)
			{
				stopped = true;
			}
		}
		else
		{
			if (flag2)
			{
				return true;
			}
			if (flag)
			{
				MinecraftAudio.PlayAt("entity.arrow.hit", motor.ToWorld(position));
				if (piercing > 0)
				{
					return true;
				}
				Discard();
			}
			else
			{
				velocity *= -0.1;
				critical = false;
				if (velocity.LengthSquared < 1E-07)
				{
					stopped = true;
				}
			}
		}
		return false;
	}

	private void Impact(Vector3 point, MinecraftNpcHealth direct, Vector3? blockNormal = null)
	{
		if (itemId == "minecraft:ender_pearl")
		{
			MinecraftThrowableParticles.Portal(point);
			MinecraftPlayerStats component = owner.GetComponent<MinecraftPlayerStats>();
			if (!dispenser && !component.IsDead)
			{
				MinecraftEntityWorld component2 = owner.GetComponent<MinecraftEntityWorld>();
				if (UnityEngine.Random.value < 0.05f && component.difficulty != 0 && MinecraftCommandRules.GetBool("spawn_mobs"))
				{
					component2?.SpawnPearlEndermite(owner.transform.position, owner.transform.rotation);
				}
				owner.GetComponent<MinecraftCushions>()?.Dismount();
				owner.GetComponent<MinecraftBoats>()?.Dismount();
				owner.GetComponent<MinecraftRails>()?.Dismount();
				component2?.DismountHappyGhast();
				component2?.DismountLlama();
				component2?.DismountAnimal();
				Vector3 feet = PearlLanding(point, blockNormal);
				motor.Teleport(feet);
				motor.Simulation.fallDistance = 0.0;
				MinecraftDeathMessageContext.Record("minecraft:ender_pearl", null, "Ender Pearl");
				component.DamageByType(5f, "minecraft:ender_pearl");
				MinecraftAudio.PlayAt("entity.player.teleport", feet);
			}
		}
		else if (IsPotion)
		{
			DousePotion(point, blockNormal);
			if (itemId == "minecraft:lingering_potion" && HasPotionEffects(pickupStack))
			{
				MinecraftPotionCloud.Create(owner, pickupStack, (direct != null) ? direct.FeetPosition : point, !dispenser);
			}
			else
			{
				foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
				{
					if (!(item == null) && item.IsAvailable)
					{
						float num = SplashFactor(point, item.HitBounds);
						if (num > 0f)
						{
							ApplyPotion(item, pickupStack, num, arrow: false, DamageOrigin, -1f, !dispenser, cloud: false, npcOwner);
						}
					}
				}
				DBox bounds = motor.Simulation.Bounds;
				float num2 = SplashFactor(point, new Bounds(motor.ToWorld((bounds.min + bounds.max) * 0.5), motor.ToWorld(bounds.max - bounds.min)));
				if (num2 > 0f && !owner.GetComponent<MinecraftIntegrationManager>().isSpectator)
				{
					ApplyPotionPlayer(owner, pickupStack, num2, -1f, cloud: false, arrow: false, npcOwner);
				}
			}
			MinecraftThrowableParticles.Potion(point, pickupStack);
			MinecraftAudio.PlayAt("entity.splash_potion.break", point, 1f, UnityEngine.Random.Range(0.9f, 1f));
		}
		else if (itemId == "minecraft:experience_bottle")
		{
			MinecraftThrowableParticles.Potion(point, pickupStack);
			MinecraftAudio.PlayAt("entity.splash_potion.break", point);
			owner.SpawnExperience(point, 3 + UnityEngine.Random.Range(0, 5) + UnityEngine.Random.Range(0, 5));
		}
		else if (IsWind)
		{
			WindImpact(point + (blockNormal ?? Vector3.zero) * 0.25f * motor.unitsPerBlock);
		}
		else if (itemId == "minecraft:snowball")
		{
			MinecraftThrowableParticles.ItemBreak(point, pickupStack);
		}
		Discard();
	}

	public static string PotionId(MinecraftItemStack stack)
	{
		if (stack == null || !stack.components.TryGetValue("minecraft:potion_contents", out var value))
		{
			return "minecraft:water";
		}
		if (!value.TrimStart().StartsWith("{"))
		{
			return MinecraftCommandDispatcher.TextComponent(value);
		}
		if (!MinecraftCommandDispatcher.ComponentMap(value).TryGetValue("potion", out var value2))
		{
			return "minecraft:water";
		}
		return MinecraftCommandDispatcher.TextComponent(value2);
	}

	public static void ApplyPotion(MinecraftNpcHealth npc, MinecraftItemStack stack, float factor, bool arrow, Vector3? source = null, float instantFactor = -1f, bool playerSource = true, bool cloud = false, MinecraftNpcHealth attacker = null)
	{
		foreach (MinecraftItemUse.PotionEffect item in PotionEffects(stack))
		{
			float num = PotionDurationScale(stack, arrow ? 0.125f : 1f) * factor;
			int num2 = ((item.duration == -1) ? (-1) : Math.Max(arrow ? 1 : 0, (int)Math.Floor((float)item.duration * num + 0.5f)));
			if (item.id.EndsWith("instant_health") || item.id.EndsWith("instant_damage"))
			{
				bool flag = item.id.EndsWith("instant_health") != npc.undead;
				float num3 = (float)Math.Floor((double)(((instantFactor >= 0f) ? instantFactor : factor) * (float)((flag ? 4 : 6) << item.amplifier)) + 0.5);
				if (flag)
				{
					npc.Heal(num3);
					continue;
				}
				if (!cloud && !arrow && npc.EntityId == "minecraft:enderman")
				{
					MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
					if ((object)instance != null && instance.GetComponent<MinecraftEntityWorld>()?.HandleEndermanPotionHit(npc, cleanWater: false, num3, source, playerSource) == true)
					{
						continue;
					}
				}
				npc.DamageByType(num3, source, "minecraft:indirect_magic", playerSource, attacker);
			}
			else if (arrow || cloud || num2 == -1 || num2 > 20)
			{
				npc.GiveEffect(item.id, num2, item.amplifier, item.hideParticles);
			}
		}
	}

	public static void ApplyPotionPlayer(MinecraftCombat player, MinecraftItemStack stack, float factor, float instantFactor = -1f, bool cloud = false, bool arrow = false, MinecraftNpcHealth caster = null)
	{
		MinecraftPlayerStats component = player.GetComponent<MinecraftPlayerStats>();
		MinecraftPlayerEffects component2 = player.GetComponent<MinecraftPlayerEffects>();
		foreach (MinecraftItemUse.PotionEffect item in PotionEffects(stack))
		{
			if (item.id.EndsWith("instant_health"))
			{
				component.Heal((float)Math.Floor((double)(((instantFactor >= 0f) ? instantFactor : factor) * (float)(4 << item.amplifier)) + 0.5));
				continue;
			}
			if (item.id.EndsWith("instant_damage"))
			{
				MinecraftDeathMessageContext.Record("minecraft:indirect_magic", (caster != null) ? caster.DisplayName : null, "Splash Potion");
				component.DamageByType((float)Math.Floor((double)(((instantFactor >= 0f) ? instantFactor : factor) * (float)(6 << item.amplifier)) + 0.5), "minecraft:indirect_magic", (caster != null) ? new Vector3?(caster.FeetPosition) : null);
				continue;
			}
			int num = ((item.duration == -1) ? (-1) : Math.Max(arrow ? 1 : 0, (int)Math.Floor((float)item.duration * factor * PotionDurationScale(stack, arrow ? 0.125f : 1f) + 0.5f)));
			if (arrow || cloud || num == -1 || num > 20)
			{
				component2.Give(item.id, num, item.amplifier, item.hideParticles, item.ambient, item.showIcon);
			}
		}
	}

	public static IEnumerable<MinecraftItemUse.PotionEffect> PotionEffects(MinecraftItemStack stack)
	{
		MinecraftItemUse.Potion potion = MinecraftItemUse.FindPotion(PotionId(stack));
		if (potion != null && potion.effects != null)
		{
			MinecraftItemUse.PotionEffect[] effects = potion.effects;
			for (int i = 0; i < effects.Length; i++)
			{
				yield return effects[i];
			}
		}
		if (stack == null || !stack.components.TryGetValue("minecraft:potion_contents", out var value) || !value.TrimStart().StartsWith("{") || !MinecraftCommandDispatcher.ComponentMap(value).TryGetValue("custom_effects", out var value2) || value2.Length < 2 || value2[0] != '[')
		{
			yield break;
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(value2.Substring(1, value2.Length - 2), ','))
		{
			if (string.IsNullOrWhiteSpace(item))
			{
				continue;
			}
			Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(item);
			if (dictionary.TryGetValue("id", out var value3))
			{
				int value4 = 0;
				int value5 = 0;
				if (dictionary.TryGetValue("duration", out var value6))
				{
					MinecraftCommandDispatcher.TrySnbtInt(value6, out value4);
				}
				if (dictionary.TryGetValue("amplifier", out var value7))
				{
					MinecraftCommandDispatcher.TrySnbtInt(value7, out value5);
				}
				string value8;
				bool hideParticles = dictionary.TryGetValue("show_particles", out value8) && (value8 == "false" || value8 == "0b");
				string value9;
				bool ambient = dictionary.TryGetValue("ambient", out value9) && (value9 == "true" || value9 == "1b");
				string value10;
				bool? showIcon = (dictionary.TryGetValue("show_icon", out value10) ? new bool?(value10 == "true" || value10 == "1b") : null);
				yield return new MinecraftItemUse.PotionEffect
				{
					id = MinecraftCommandReader.Unquote(value3),
					duration = value4,
					amplifier = value5,
					hideParticles = hideParticles,
					ambient = ambient,
					showIcon = showIcon
				};
			}
		}
	}

	private void Discard()
	{
		if (!discarded)
		{
			discarded = true;
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void LateUpdate()
	{
		if (!(motor == null))
		{
			base.transform.position = Vector3.Lerp(oldPosition, motor.ToWorld(position), motor.RenderAlpha);
			RenderVisual();
		}
	}

	private void OnDestroy()
	{
		redirectable.Remove(this);
		if (material != null)
		{
			UnityEngine.Object.Destroy(material);
		}
		DisposeVisual();
	}

	private void InitializeFirework()
	{
		int flight = 1;
		fireworks = MinecraftFireworkBurst.Read(pickupStack, ref flight);
		fireworkLifetime = 10 * (1 + flight) + UnityEngine.Random.Range(0, 6) + UnityEngine.Random.Range(0, 7);
	}

	public static MinecraftProjectile SpawnGroundFirework(MinecraftCombat owner, MinecraftItemStack payload, Vector3 worldPoint)
	{
		float unitsPerBlock = owner.GetComponent<MinecraftPlayerController>().unitsPerBlock;
		MinecraftProjectile minecraftProjectile = Spawn(owner, payload, "minecraft:firework_rocket", new Ray(worldPoint + Vector3.up * 0.1f * unitsPerBlock, Vector3.up), 0f, critical: false, collectible: false, payload);
		minecraftProjectile.fireworkAngled = false;
		minecraftProjectile.velocity = new DVec((double)(UnityEngine.Random.value - UnityEngine.Random.value) * 0.002297, 0.05, (double)(UnityEngine.Random.value - UnityEngine.Random.value) * 0.002297);
		return minecraftProjectile;
	}

	private void TickFirework()
	{
		if (age == 1)
		{
			MinecraftAudio.PlayAt("entity.firework_rocket.launch", motor.ToWorld(position), 3f);
		}
		if (!fireworkAngled)
		{
			double num = (rocketHorizontalCollision ? 1.0 : 1.15);
			velocity = velocity.Multiply(num, 1.0, num) + new DVec(0.0, 0.04, 0.0);
		}
		Vector3 origin = motor.ToWorld(position);
		Vector3 vector = motor.ToWorld(velocity);
		float magnitude = vector.magnitude;
		Ray ray = new Ray(origin, ((double)magnitude > 1E-08) ? (vector / magnitude) : Vector3.up);
		RaycastHit nearest;
		bool flag = MinecraftLargeFireball.RaycastSolid(motor, ray, magnitude, out nearest);
		float num2 = (flag ? nearest.distance : magnitude);
		MinecraftNpcHealth minecraftNpcHealth = null;
		foreach (MinecraftNpcHealth item in owner.FindTargets(ray, magnitude / motor.unitsPerBlock, 0f, Mathf.Clamp((float)(age - 2) / 20f, 0f, 0.3f)))
		{
			if (item.HitBounds.IntersectRay(ray, out var distance) && distance <= num2)
			{
				num2 = distance;
				minecraftNpcHealth = item;
			}
		}
		MinecraftPaintings component = owner.GetComponent<MinecraftPaintings>();
		float distance2 = num2;
		MinecraftPaintings.Painting painting = component?.FindProjectileTarget(ray, num2, out distance2);
		if (painting != null)
		{
			num2 = distance2;
			minecraftNpcHealth = null;
		}
		MinecraftItemFrames component2 = owner.GetComponent<MinecraftItemFrames>();
		float distance3 = num2;
		MinecraftItemFrames.Frame frame = component2?.FindProjectileTarget(ray, num2, out distance3);
		if (frame != null)
		{
			num2 = distance3;
			minecraftNpcHealth = null;
			painting = null;
		}
		MinecraftEndCrystals component3 = owner.GetComponent<MinecraftEndCrystals>();
		float distance4 = num2;
		MinecraftEndCrystals.Crystal crystal = component3?.FindProjectileTarget(ray, num2, out distance4);
		if (crystal != null)
		{
			num2 = distance4;
			minecraftNpcHealth = null;
			painting = null;
			frame = null;
		}
		MinecraftEntityWorld component4 = owner.GetComponent<MinecraftEntityWorld>();
		Camera minecraftCamera = owner.GetComponent<MinecraftIntegrationManager>().minecraftCamera;
		Vector3 deflectorAim = ((!dispenser && minecraftCamera != null) ? minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay().direction : ray.direction);
		if (component4 != null && component4.TryDeflectFireballByProjectile(ray, num2, deflectorAim, !dispenser, null, out var distance5))
		{
			position = motor.ToBlocks(ray.GetPoint(distance5));
			ExplodeFirework();
			return;
		}
		DBox box = new DBox(position - new DVec(0.125, 0.0, 0.125), position + new DVec(0.125, 0.25, 0.125));
		rocketShapes.Clear();
		motor.World.GetShapes(box.Expand(velocity), rocketShapes);
		DVec dVec = MinecraftPhysics.Resolve(box, velocity, rocketShapes);
		rocketHorizontalCollision = dVec.x != velocity.x || dVec.z != velocity.z;
		position += dVec;
		if (minecraftNpcHealth != null && minecraftNpcHealth.EntityId == "minecraft:breeze")
		{
			if (lastDeflectedBy != minecraftNpcHealth)
			{
				lastDeflectedBy = minecraftNpcHealth;
				velocity *= -0.5;
				MinecraftAudio.PlayAt("entity.breeze.deflect", motor.ToWorld(position));
			}
			return;
		}
		if (minecraftNpcHealth == null && painting == null && frame == null && crystal == null && flag && nearest.collider != null)
		{
			owner.GetComponent<MinecraftContainers>()?.PotProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), npcOwner != null, "minecraft:firework_rocket", pickupStack, !dispenser && npcOwner == null);
		}
		if (minecraftNpcHealth != null || painting != null || frame != null || crystal != null || (flag && fireworks.Count > 0))
		{
			position = motor.ToBlocks(ray.GetPoint(num2));
			ExplodeFirework();
			return;
		}
		MinecraftVisualEffects.SourceParticle("firework", motor.ToWorld(position), new Vector3(UnityEngine.Random.Range(-0.05f, 0.05f), (float)(0.0 - velocity.y) * 0.5f, UnityEngine.Random.Range(-0.05f, 0.05f)) * motor.unitsPerBlock);
		if (age > fireworkLifetime)
		{
			ExplodeFirework();
		}
	}

	private void ExplodeFirework()
	{
		Vector3 vector = motor.ToWorld(position);
		float unitsPerBlock = motor.unitsPerBlock;
		if (fireworks.Count > 0)
		{
			float num = 5 + fireworks.Count * 2;
			MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
			foreach (MinecraftNpcHealth minecraftNpcHealth in array)
			{
				if (!(minecraftNpcHealth == null) && minecraftNpcHealth.IsAvailable)
				{
					float num2 = Vector3.Distance(vector, minecraftNpcHealth.FeetPosition) / unitsPerBlock;
					if (!(num2 > 5f) && RocketCanSee(vector, minecraftNpcHealth.FeetPosition, minecraftNpcHealth.BodyBounds.size.y) && minecraftNpcHealth.DamageByType(num * Mathf.Sqrt((5f - num2) / 5f), DamageOrigin, "minecraft:fireworks", !dispenser) && !dispenser)
					{
						owner.NotifyPlayerAttack(minecraftNpcHealth);
					}
				}
			}
			MinecraftIntegrationManager component = owner.GetComponent<MinecraftIntegrationManager>();
			float num3 = Vector3.Distance(vector, owner.transform.position) / unitsPerBlock;
			if (!component.isCreative && !component.isSpectator && num3 <= 5f && RocketCanSee(vector, owner.transform.position, (float)motor.Simulation.Height * unitsPerBlock))
			{
				MinecraftDeathMessageContext.Record("minecraft:fireworks", dispenser ? null : MinecraftChatSystem.Instance?.playerName, "Firework Rocket");
				owner.GetComponent<MinecraftPlayerStats>().DamageByType(num * Mathf.Sqrt((5f - num3) / 5f), "minecraft:fireworks", vector);
			}
			MinecraftFireworkBurst.Create(vector, motor.ToWorld(velocity), fireworks);
		}
		MinecraftSculk.Emit(15, vector, !dispenser, sneaking: false, null, projectile: true);
		Discard();
	}

	private bool RocketCanSee(Vector3 origin, Vector3 feet, float height)
	{
		for (int i = 0; i < 2; i++)
		{
			Vector3 vector = feet + Vector3.up * height * 0.5f * i - origin;
			if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(origin, vector.normalized), vector.magnitude, out var _))
			{
				return true;
			}
		}
		return false;
	}

	private Vector3 PearlLanding(Vector3 impact, Vector3? hitNormal)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		float num = 0.005f * unitsPerBlock;
		float num2 = (float)motor.Simulation.Height * unitsPerBlock;
		float num3 = 0.3f * unitsPerBlock;
		Vector3 vector = oldPosition;
		Vector3 vector2 = Vector3.zero;
		if (hitNormal.HasValue)
		{
			vector2 = hitNormal.Value.normalized;
			if (Vector3.Dot(vector2, impact - oldPosition) > 0f)
			{
				vector2 = -vector2;
			}
			vector = ((vector2.y < -0.5f) ? new Vector3(impact.x, impact.y - num2 - num, impact.z) : ((!(vector2.y > 0.5f)) ? (impact + vector2 * (num3 + num)) : (impact + Vector3.up * num)));
		}
		List<DBox> list = new List<DBox>();
		for (int i = 0; i <= 8; i++)
		{
			for (int j = 0; j <= 2; j++)
			{
				for (int k = 0; k < ((j == 0) ? 1 : 8); k++)
				{
					float f = (float)k * MathF.PI / 4f;
					Vector3 vector3 = vector + new Vector3(Mathf.Cos(f) * (float)j * 0.25f, (float)(-i) * 0.25f, Mathf.Sin(f) * (float)j * 0.25f) * unitsPerBlock;
					if ((vector2.y > 0.5f && i > 0) || (hitNormal.HasValue && Mathf.Abs(vector2.y) < 0.5f && Vector3.Dot(vector3 - impact, vector2) < num3 + num * 0.5f))
					{
						continue;
					}
					DBox region = MinecraftPhysics.BoxAt(motor.ToBlocks(vector3), motor.Simulation.Height).Deflate(1E-05);
					list.Clear();
					motor.World.GetShapes(region, list);
					bool flag = true;
					foreach (DBox item in list)
					{
						if (region.Intersects(item))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						Vector3 vector4 = (hitNormal.HasValue ? (impact + vector2 * num) : oldPosition);
						Vector3 vector5 = vector3 + Vector3.up * num2 * 0.5f - vector4;
						if (!(vector5.sqrMagnitude > num * num) || !MinecraftLargeFireball.RaycastSolid(motor, new Ray(vector4, vector5.normalized), vector5.magnitude, out var _))
						{
							return vector3;
						}
					}
				}
			}
		}
		return owner.transform.position;
	}

	private bool InWater(DVec at)
	{
		Vector3 point = motor.ToWorld(at);
		MinecraftFluids component = owner.GetComponent<MinecraftFluids>();
		if (component != null)
		{
			Vector3Int cell = MinecraftBlockWorld.WorldCell(point);
			if (component.At(cell).kind == "minecraft:water" && at.y < (double)((float)cell.y + component.Height(cell)))
			{
				return true;
			}
		}
		foreach (MinecraftEnvironmentVolume item in MinecraftEnvironmentVolume.Active)
		{
			if (item != null && item.kind == MinecraftEnvironmentVolume.Kind.Water && item.Volume != null && item.Volume.bounds.Contains(point))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasPotionEffects(MinecraftItemStack stack)
	{
		using (IEnumerator<MinecraftItemUse.PotionEffect> enumerator = PotionEffects(stack).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				return true;
			}
		}
		return false;
	}

	public static float PotionDurationScale(MinecraftItemStack stack, float fallback)
	{
		if (stack != null && stack.components.TryGetValue("minecraft:potion_duration_scale", out var value) && float.TryParse(value.TrimEnd('f', 'F', 'd', 'D'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return Mathf.Max(0f, result);
		}
		if (stack == null || !(stack.id == "minecraft:lingering_potion"))
		{
			return fallback;
		}
		return 0.25f;
	}

	private float SplashFactor(Vector3 impact, Bounds body)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		float num = Mathf.Clamp((float)(age - 2) / 20f, 0f, 0.3f) * unitsPerBlock;
		Bounds bounds = new Bounds(impact + Vector3.up * 0.125f * unitsPerBlock, Vector3.one * 0.25f * unitsPerBlock);
		Bounds bounds2 = bounds;
		bounds2.Expand(new Vector3(8f, 4f, 8f) * unitsPerBlock);
		if (!bounds2.Intersects(body))
		{
			return 0f;
		}
		body.Expand(num * 2f);
		float num2 = Mathf.Max(0f, Mathf.Max(bounds.min.x - body.max.x, body.min.x - bounds.max.x));
		float num3 = Mathf.Max(0f, Mathf.Max(bounds.min.y - body.max.y, body.min.y - bounds.max.y));
		float num4 = Mathf.Max(0f, Mathf.Max(bounds.min.z - body.max.z, body.min.z - bounds.max.z));
		return Mathf.Clamp01(1f - Mathf.Sqrt(num2 * num2 + num3 * num3 + num4 * num4) / (4f * unitsPerBlock));
	}

	private void DousePotion(Vector3 point, Vector3? normal)
	{
		if (PotionId(pickupStack) != "minecraft:water")
		{
			return;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		MinecraftBlockWorld component = owner.GetComponent<MinecraftBlockWorld>();
		if (normal.HasValue)
		{
			Vector3Int vector3Int = Vector3Int.RoundToInt(normal.Value);
			Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(point + normal.Value * 0.002f);
			Vector3Int[] array = new Vector3Int[6]
			{
				Vector3Int.zero,
				-vector3Int,
				Vector3Int.left,
				Vector3Int.right,
				Vector3Int.forward,
				Vector3Int.back
			};
			foreach (Vector3Int vector3Int3 in array)
			{
				MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int2 + vector3Int3);
				if (!(minecraftPlacedBlock == null))
				{
					if (minecraftPlacedBlock.blockId == "minecraft:fire" || minecraftPlacedBlock.blockId == "minecraft:soul_fire")
					{
						component.RemoveForPriming(minecraftPlacedBlock);
					}
					else if ((minecraftPlacedBlock.blockId.EndsWith("campfire", StringComparison.Ordinal) || minecraftPlacedBlock.blockId.Contains("candle")) && MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "lit") == "true")
					{
						Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
						dictionary["lit"] = "false";
						component.UpdatePlacedState(minecraftPlacedBlock, dictionary);
					}
				}
			}
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && (item.FeetPosition - point).sqrMagnitude < 16f * unitsPerBlock * unitsPerBlock)
			{
				if (item.EntityId == "minecraft:enderman")
				{
					owner.GetComponent<MinecraftEntityWorld>()?.HandleEndermanPotionHit(item, cleanWater: true, 1f, DamageOrigin, !dispenser);
				}
				item.Extinguish();
			}
		}
		if ((owner.transform.position - point).sqrMagnitude < 16f * unitsPerBlock * unitsPerBlock)
		{
			owner.GetComponent<MinecraftPlayerStats>().fireTicks = 0;
		}
	}

	private void WindImpact(Vector3 center)
	{
		TriggerWindExplosion(owner, motor, center, breezeWind ? 3f : 1.2f, breezeWind ? 1f : 1.22f, !breezeWind, !dispenser, breezeWind ? "entity.breeze.wind_burst" : "entity.wind_charge.wind_burst");
	}

	public static void TriggerWindExplosion(MinecraftCombat owner, MinecraftPlayerController motor, Vector3 center, float radius, float impulse, bool fallProtection, bool playerSource, string sound)
	{
		MinecraftIntegrationManager component = owner.GetComponent<MinecraftIntegrationManager>();
		float unitsPerBlock = motor.unitsPerBlock;
		float num = radius * 2f;
		if (!component.isSpectator && motor.Simulation != null && (!component.isCreative || !motor.Simulation.flying))
		{
			float num2 = Vector3.Distance(owner.transform.position, center) / unitsPerBlock / num;
			if (num2 <= 1f)
			{
				DBox bounds = motor.Simulation.Bounds;
				Bounds box = new Bounds(motor.ToWorld((bounds.min + bounds.max) * 0.5), motor.ToWorld(bounds.max - bounds.min));
				float num3 = (1f - num2) * MinecraftExplosives.Exposure(center, box, motor) * impulse;
				Vector3 normalized = (owner.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock - center).normalized;
				if (num3 > 0f)
				{
					motor.Simulation.velocity += new DVec(normalized.x, normalized.y, normalized.z) * num3;
					if (fallProtection)
					{
						MinecraftWindChargeImpulse.Begin(motor);
					}
				}
			}
		}
		MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
		foreach (MinecraftNpcHealth minecraftNpcHealth in array)
		{
			if (!(minecraftNpcHealth == null) && minecraftNpcHealth.IsAvailable)
			{
				float num4 = Vector3.Distance(minecraftNpcHealth.FeetPosition, center) / unitsPerBlock / num;
				if (!(num4 > 1f))
				{
					float num5 = (1f - num4) * MinecraftExplosives.Exposure(center, minecraftNpcHealth.HitBounds, motor) * impulse;
					MinecraftEntityWorld.Actor actor = owner.GetComponent<MinecraftEntityWorld>()?.FindActor(minecraftNpcHealth);
					Vector3 normalized2 = (((actor != null) ? (minecraftNpcHealth.FeetPosition + Vector3.up * MinecraftEntityWorld.SimpleMobEyeHeight(actor) * unitsPerBlock) : (minecraftNpcHealth.FeetPosition + Vector3.up * minecraftNpcHealth.BodyBounds.size.y * 0.85f)) - center).normalized;
					minecraftNpcHealth.Push(new DVec(normalized2.x, normalized2.y, normalized2.z) * num5);
				}
			}
		}
		MinecraftBlockWorld component2 = owner.GetComponent<MinecraftBlockWorld>();
		MinecraftRedstoneWorld component3 = owner.GetComponent<MinecraftRedstoneWorld>();
		MinecraftDecorations component4 = owner.GetComponent<MinecraftDecorations>();
		HashSet<Vector3Int> hashSet = new HashSet<Vector3Int>();
		for (int j = 0; j < 16; j++)
		{
			for (int k = 0; k < 16; k++)
			{
				for (int l = 0; l < 16; l++)
				{
					if (j != 0 && j != 15 && k != 0 && k != 15 && l != 0 && l != 15)
					{
						continue;
					}
					Vector3 normalized3 = new Vector3((float)j / 15f * 2f - 1f, (float)k / 15f * 2f - 1f, (float)l / 15f * 2f - 1f).normalized;
					float num6 = radius * (0.7f + UnityEngine.Random.value * 0.6f);
					float num7 = 0f;
					while (num6 > 0f)
					{
						Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(center + normalized3 * num7);
						MinecraftPlacedBlock minecraftPlacedBlock = component2.BlockAt(vector3Int);
						if (minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "blocks_wind_charge_explosions"))
						{
							break;
						}
						if (minecraftPlacedBlock != null)
						{
							hashSet.Add(vector3Int);
						}
						num7 += 0.3f * unitsPerBlock;
						num6 -= 0.22500001f;
					}
				}
			}
		}
		foreach (Vector3Int item in hashSet)
		{
			MinecraftPlacedBlock minecraftPlacedBlock2 = component2.BlockAt(item);
			if (minecraftPlacedBlock2 == null)
			{
				continue;
			}
			string blockId = minecraftPlacedBlock2.blockId;
			if (blockId == "minecraft:lever" || blockId.EndsWith("_button", StringComparison.Ordinal))
			{
				component3?.TryInteract(minecraftPlacedBlock2);
			}
			else if (blockId == "minecraft:bell")
			{
				component4?.Ring(minecraftPlacedBlock2);
			}
			else if (MinecraftPairedBlocks.IsInteractive(blockId) && blockId != "minecraft:iron_door" && blockId != "minecraft:iron_trapdoor" && MinecraftBlockConnections.Value(minecraftPlacedBlock2.state, "powered") != "true")
			{
				bool flag = MinecraftPairedBlocks.IsDoor(blockId);
				if (flag && MinecraftBlockConnections.Value(minecraftPlacedBlock2.state, "half") == "upper")
				{
					continue;
				}
				bool flag2 = MinecraftBlockConnections.Value(minecraftPlacedBlock2.state, "open") != "true";
				Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock2.state);
				dictionary["open"] = (flag2 ? "true" : "false");
				component2.UpdatePlacedState(minecraftPlacedBlock2, dictionary);
				if (flag)
				{
					MinecraftPlacedBlock minecraftPlacedBlock3 = component2.BlockAt(item + Vector3Int.up);
					if (minecraftPlacedBlock3 != null && minecraftPlacedBlock3.blockId == blockId)
					{
						Dictionary<string, string> dictionary2 = new Dictionary<string, string>(dictionary);
						dictionary2["half"] = "upper";
						component2.UpdatePlacedState(minecraftPlacedBlock3, dictionary2);
					}
				}
				MinecraftAudio.PlayAt(MinecraftPairedBlocks.ToggleSound(blockId, flag2), minecraftPlacedBlock2.transform.position);
				MinecraftSculk.Emit(flag2 ? 10 : 9, minecraftPlacedBlock2.transform.position, player: false);
			}
			else if ((blockId.EndsWith("candle", StringComparison.Ordinal) || blockId.EndsWith("campfire", StringComparison.Ordinal)) && MinecraftBlockConnections.Value(minecraftPlacedBlock2.state, "lit") == "true")
			{
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>(minecraftPlacedBlock2.state);
				dictionary3["lit"] = "false";
				component2.UpdatePlacedState(minecraftPlacedBlock2, dictionary3);
			}
		}
		MinecraftAudio.PlayAt(sound, center);
		MinecraftThrowableParticles.Wind(center);
		MinecraftSculk.Emit(15, center, playerSource, sneaking: false, null, projectile: true);
	}

	public static MinecraftProjectile NearestWindCharge(Ray ray, float maximum, float minimum, float margin, out float distance)
	{
		distance = maximum;
		MinecraftProjectile result = null;
		foreach (MinecraftProjectile item in redirectable)
		{
			if (!(item == null) && !item.discarded && item.gameObject.activeInHierarchy)
			{
				float unitsPerBlock = item.motor.unitsPerBlock;
				Bounds bounds = new Bounds(item.motor.ToWorld(item.position) + Vector3.up * (1f / 160f) * unitsPerBlock, Vector3.one * 0.3125f * unitsPerBlock);
				bounds.Expand(margin * 2f);
				float distance2;
				float num = (bounds.Contains(ray.origin) ? 0f : (bounds.IntersectRay(ray, out distance2) ? distance2 : float.PositiveInfinity));
				if (num >= minimum && num <= distance)
				{
					distance = num;
					result = item;
				}
			}
		}
		return result;
	}

	public bool DeflectWindCharge(Vector3 direction, bool playerOwned)
	{
		if (!IsWind || discarded || (!breezeWind && age < 5))
		{
			return false;
		}
		Vector3 normalized = direction.normalized;
		velocity = new DVec(normalized.x, normalized.y, normalized.z);
		dispenser = !playerOwned;
		if (playerOwned)
		{
			npcOwner = null;
		}
		return true;
	}

	public static bool HasWindChargeTarget(Ray ray, float blocks, float minimumBlocks = 0f, float marginBlocks = 0f)
	{
		return MeleeWind(ray, blocks, minimumBlocks, marginBlocks) != null;
	}

	public static bool TryDeflectWindCharge(Ray ray, float blocks, float minimumBlocks = 0f, float marginBlocks = 0f)
	{
		MinecraftProjectile minecraftProjectile = MeleeWind(ray, blocks, minimumBlocks, marginBlocks);
		if (minecraftProjectile != null)
		{
			return minecraftProjectile.DeflectWindCharge(ray.direction, playerOwned: true);
		}
		return false;
	}

	private static MinecraftProjectile MeleeWind(Ray ray, float blocks, float minimumBlocks, float marginBlocks)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || instance.isSpectator)
		{
			return null;
		}
		MinecraftPlayerController minecraftController = instance.minecraftController;
		float unitsPerBlock = minecraftController.unitsPerBlock;
		float num = blocks * unitsPerBlock;
		if (MinecraftLargeFireball.RaycastSolid(minecraftController, ray, num, out var nearest))
		{
			num = nearest.distance;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable)
			{
				Bounds hitBounds = item.HitBounds;
				hitBounds.Expand(marginBlocks * 2f * unitsPerBlock);
				if (hitBounds.IntersectRay(ray, out var distance) && distance >= minimumBlocks * unitsPerBlock && distance < num)
				{
					num = distance;
				}
			}
		}
		MinecraftEntityWorld component = instance.GetComponent<MinecraftEntityWorld>();
		if (component != null && component.FindFireball(ray, num, minimumBlocks * unitsPerBlock, marginBlocks * unitsPerBlock, out var distance2) != null)
		{
			num = distance2;
		}
		float distance3;
		return NearestWindCharge(ray, num, minimumBlocks * unitsPerBlock, marginBlocks * unitsPerBlock, out distance3);
	}

	private void BuildVisual()
	{
		projectileVisual = new GameObject("Source projectile appearance").transform;
		projectileVisual.SetParent(base.transform, worldPositionStays: false);
		projectileVisual.localScale = Vector3.one * motor.unitsPerBlock;
		if (IsArrow)
		{
			material = new Material(Resources.Load<Shader>("MinecraftBlock"))
			{
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + ((itemId == "minecraft:spectral_arrow") ? "spectral_arrow" : ((itemId == "minecraft:tipped_arrow" && HasPotionEffects(pickupStack)) ? "tipped_arrow" : "arrow")))
			};
			projectileVisual.localRotation = Quaternion.Euler(0f, -90f, 0f);
			projectileVisual.localScale *= 0.9f;
			AddModelPart(projectileVisual, "arrow_back", new MinecraftEntityModels.Cube[1] { Cube(0f, 0f, 0f, -2.5f, -2.5f, 0f, 5f, 5f) }, material, new Vector3(-0.6875f, 0f, 0f), Quaternion.Euler(45f, 0f, 0f), 0.8f);
			MinecraftEntityModels.Cube[] cubes = new MinecraftEntityModels.Cube[1] { Cube(0f, 0f, -12f, -2f, 0f, 16f, 4f, 0f) };
			Mesh mesh = AddModelPart(projectileVisual, "arrow_cross_1", cubes, material, Vector3.zero, Quaternion.Euler(45f, 0f, 0f));
			Mesh mesh2 = AddModelPart(projectileVisual, "arrow_cross_2", cubes, material, Vector3.zero, Quaternion.Euler(135f, 0f, 0f));
			Mesh[] array = new Mesh[2] { mesh, mesh2 };
			foreach (Mesh mesh3 in array)
			{
				Vector2[] uv = mesh3.uv;
				for (int j = 0; j < uv.Length; j++)
				{
					uv[j].y = 1f - (1f - uv[j].y) / 0.8f;
				}
				mesh3.uv = uv;
			}
			return;
		}
		if (IsTrident)
		{
			material = new Material(Resources.Load<Shader>("MinecraftBlock"))
			{
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/trident")
			};
			projectileVisual.localRotation = Quaternion.Euler(90f, 0f, 0f);
			AddModelPart(projectileVisual, "trident", new MinecraftEntityModels.Cube[5]
			{
				Cube(0f, 6f, -0.5f, 2f, -0.5f, 1f, 25f, 1f),
				Cube(4f, 0f, -1.5f, 0f, -0.5f, 3f, 2f, 1f),
				Cube(4f, 3f, -2.5f, -3f, -0.5f, 1f, 4f, 1f),
				Cube(0f, 0f, -0.5f, -4f, -0.5f, 1f, 4f, 1f),
				Cube(4f, 3f, 1.5f, -3f, -0.5f, 1f, 4f, 1f, mirror: true)
			}, material, Vector3.zero, Quaternion.identity);
			return;
		}
		if (IsWind)
		{
			material = new Material(Resources.Load<Shader>("MinecraftBlockTranslucent"))
			{
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/wind_charge"),
				name = "Wind charge source texture"
			};
			AddModelPart(projectileVisual, "wind", new MinecraftEntityModels.Cube[2]
			{
				Cube(15f, 20f, -4f, -1f, -4f, 8f, 2f, 8f),
				Cube(0f, 9f, -3f, -2f, -3f, 6f, 4f, 6f)
			}, material, Vector3.zero, Quaternion.identity, 1f, 64);
			AddModelPart(projectileVisual, "wind_charge", new MinecraftEntityModels.Cube[1] { Cube(0f, 0f, -2f, -2f, -2f, 4f, 4f, 4f) }, material, Vector3.zero, Quaternion.identity, 1f, 64);
			windOuter = projectileVisual.Find("wind");
			windCore = projectileVisual.Find("wind_charge");
			return;
		}
		Texture2D texture2D = MinecraftItemTintTextures.Texture(pickupStack) ?? (MinecraftItemRegistry.WorldSprite(pickupStack) as Texture2D);
		if (!(texture2D == null))
		{
			Mesh mesh4 = MinecraftHeldItemView.BuildMesh(texture2D);
			if (!(mesh4 == null))
			{
				visualMeshes.Add(mesh4);
				material = new Material(Resources.Load<Shader>("MinecraftBlock"))
				{
					mainTexture = texture2D,
					name = "Thrown " + itemId
				};
				projectileVisual.localPosition = Vector3.up * 0.125f * motor.unitsPerBlock;
				projectileVisual.localScale *= 0.5f;
				projectileVisual.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh4;
				MeshRenderer meshRenderer = projectileVisual.gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = material;
				meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			}
		}
	}

	private static MinecraftEntityModels.Cube Cube(float u, float v, float x, float y, float z, float w, float h, float d, bool mirror = false)
	{
		MinecraftEntityModels.Cube cube = new MinecraftEntityModels.Cube();
		cube.uv = new float[2] { u, v };
		cube.min = new float[3] { x, y, z };
		cube.size = new float[3] { w, h, d };
		cube.mirror = mirror;
		return cube;
	}

	public static GameObject CreateSourceArrowVisual(float units)
	{
		GameObject gameObject = new GameObject("Minecraft skeleton arrow");
		List<Mesh> list = new List<Mesh>();
		List<CombineInstance> list2 = new List<CombineInstance>();
		MinecraftEntityModels.Model model = new MinecraftEntityModels.Model
		{
			id = "arrow",
			width = 32,
			height = 32
		};
		Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, -90f, 0f), Vector3.one * 0.9f * units);
		for (int i = 0; i < 3; i++)
		{
			Mesh mesh = MinecraftEntityModels.Build(model, new MinecraftEntityModels.Part
			{
				name = "arrow",
				cubes = ((i != 0) ? new MinecraftEntityModels.Cube[1] { Cube(0f, 0f, -12f, -2f, 0f, 16f, 4f, 0f) } : new MinecraftEntityModels.Cube[1] { Cube(0f, 0f, 0f, -2.5f, -2.5f, 0f, 5f, 5f) })
			});
			list.Add(mesh);
			if (i > 0)
			{
				Vector2[] uv = mesh.uv;
				for (int j = 0; j < uv.Length; j++)
				{
					uv[j].y = 1f - (1f - uv[j].y) / 0.8f;
				}
				mesh.uv = uv;
			}
			list2.Add(new CombineInstance
			{
				mesh = mesh,
				transform = matrix4x * Matrix4x4.TRS((i == 0) ? new Vector3(-0.6875f, 0f, 0f) : Vector3.zero, Quaternion.Euler((i == 2) ? 135 : 45, 0f, 0f), Vector3.one * ((i == 0) ? 0.8f : 1f))
			});
		}
		Mesh mesh2 = new Mesh
		{
			name = "26.3 ArrowModel"
		};
		mesh2.CombineMeshes(list2.ToArray());
		foreach (Mesh item in list)
		{
			UnityEngine.Object.Destroy(item);
		}
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh2;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = MinecraftEntityModels.Material("arrow");
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		return gameObject;
	}

	private Mesh AddModelPart(Transform parent, string name, MinecraftEntityModels.Cube[] cubes, Material mat, Vector3 point, Quaternion rotation, float scale = 1f, int width = 32, int height = 32)
	{
		Mesh mesh = MinecraftEntityModels.Build(new MinecraftEntityModels.Model
		{
			id = name,
			width = width,
			height = height
		}, new MinecraftEntityModels.Part
		{
			name = name,
			cubes = cubes
		});
		visualMeshes.Add(mesh);
		GameObject obj = new GameObject(name);
		obj.transform.SetParent(parent, worldPositionStays: false);
		obj.transform.localPosition = point;
		obj.transform.localRotation = rotation;
		obj.transform.localScale = Vector3.one * scale;
		obj.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = mat;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		return mesh;
	}

	private void RenderVisual()
	{
		if (projectileVisual == null)
		{
			return;
		}
		MinecraftIntegrationManager component = owner.GetComponent<MinecraftIntegrationManager>();
		if (IsWind)
		{
			float num = (float)age + motor.RenderAlpha;
			windOuter.localRotation = Quaternion.Euler(0f, (0f - num) * 16f, 0f);
			windCore.localRotation = Quaternion.Euler(0f, num * 16f, 0f);
			material.mainTextureOffset = new Vector2(Mathf.Repeat(num * 0.03f, 1f), 0f);
		}
		else if (IsArrow || IsTrident)
		{
			Vector3 forward = motor.ToWorld(velocity);
			if ((double)forward.sqrMagnitude > 1E-07)
			{
				base.transform.rotation = Quaternion.LookRotation(forward);
			}
			if (IsArrow)
			{
				float num2 = (stopped ? Mathf.Max(0f, (float)(7 - stuckTicks) - motor.RenderAlpha) : 0f);
				projectileVisual.localRotation = Quaternion.Euler(0f, -90f, 0f) * Quaternion.Euler(0f, 0f, (0f - Mathf.Sin(num2 * 3f)) * num2);
			}
		}
		else if (component.minecraftCamera != null)
		{
			base.transform.rotation = component.minecraftCamera.transform.rotation;
			if (IsFirework && fireworkAngled)
			{
				base.transform.rotation *= Quaternion.Euler(0f, 0f, 180f) * Quaternion.Euler(0f, 180f, 0f) * Quaternion.Euler(90f, 0f, 0f);
			}
		}
		bool active = (!IsThrown && !IsWind) || age >= 2 || component.minecraftCamera == null || (component.minecraftCamera.transform.position - base.transform.position).sqrMagnitude >= 12.25f * motor.unitsPerBlock * motor.unitsPerBlock;
		projectileVisual.gameObject.SetActive(active);
	}

	private void DisposeVisual()
	{
		foreach (Mesh visualMesh in visualMeshes)
		{
			if (visualMesh != null)
			{
				UnityEngine.Object.Destroy(visualMesh);
			}
		}
		foreach (Material visualMaterial in visualMaterials)
		{
			if (visualMaterial != null)
			{
				UnityEngine.Object.Destroy(visualMaterial);
			}
		}
	}
}
