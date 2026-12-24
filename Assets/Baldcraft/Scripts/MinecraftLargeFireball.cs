using System;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftLargeFireball : MonoBehaviour
{
	private MinecraftEntityWorld world;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftNpcHealth owner;

	private MinecraftNpcHealth lastDeflectedBy;

	private bool hadNpcOwner;

	private bool leftOwner;

	private DVec position;

	private DVec previous;

	private DVec velocity;

	private double accelerationPower = 0.1;

	private int age;

	private int explosionPower = 1;

	private Transform visual;

	private Mesh mesh;

	private Material material;

	public bool Discarded { get; private set; }

	public bool PlayerOwned { get; private set; }

	public DVec CommandMotion => velocity;

	public double CommandAcceleration => accelerationPower;

	public int CommandExplosionPower => explosionPower;

	public MinecraftNpcHealth OwnerNpc => owner;

	public string OwnerName
	{
		get
		{
			if (!PlayerOwned)
			{
				if (!(owner != null))
				{
					return null;
				}
				return owner.DisplayName;
			}
			return MinecraftChatSystem.Instance?.playerName ?? "Player";
		}
	}

	public Bounds HitBounds => new Bounds(motor.ToWorld(position) + Vector3.up * 0.5f * motor.unitsPerBlock, Vector3.one * motor.unitsPerBlock);

	public void ConfigureCommandMotion(DVec motion, double acceleration = 0.1, int? power = null)
	{
		if (double.IsNaN(motion.x) || double.IsNaN(motion.y) || double.IsNaN(motion.z) || double.IsInfinity(motion.x) || double.IsInfinity(motion.y) || double.IsInfinity(motion.z) || double.IsNaN(acceleration) || double.IsInfinity(acceleration))
		{
			throw new MinecraftCommandException("Projectile motion and acceleration must be finite");
		}
		velocity = new DVec((Math.Abs(motion.x) <= 10.0) ? motion.x : 0.0, (Math.Abs(motion.y) <= 10.0) ? motion.y : 0.0, (Math.Abs(motion.z) <= 10.0) ? motion.z : 0.0);
		accelerationPower = acceleration;
		if (power.HasValue)
		{
			explosionPower = Mathf.Clamp(power.Value, 0, 127);
		}
	}

	public void Initialize(MinecraftEntityWorld world, MinecraftIntegrationManager manager, Vector3 feet, Vector3 direction, MinecraftNpcHealth owner, int power)
	{
		this.world = world;
		this.manager = manager;
		motor = manager.minecraftController;
		this.owner = owner;
		hadNpcOwner = owner != null;
		explosionPower = Mathf.Clamp(power, 0, 127);
		position = (previous = motor.ToBlocks(feet));
		base.transform.position = feet;
		Vector3 normalized = direction.normalized;
		velocity = new DVec(normalized.x, normalized.y, normalized.z) * 0.1;
		GameObject gameObject = new GameObject("Source fire charge");
		visual = gameObject.transform;
		visual.SetParent(base.transform, worldPositionStays: false);
		visual.localPosition = Vector3.up * 0.375f * motor.unitsPerBlock;
		visual.localScale = Vector3.one * 1.5f * motor.unitsPerBlock;
		Texture2D texture2D = MinecraftItemRegistry.WorldSprite(new MinecraftItemStack("minecraft:fire_charge")) as Texture2D;
		if (texture2D != null)
		{
			mesh = MinecraftHeldItemView.BuildMesh(texture2D);
			if (mesh != null)
			{
				material = new Material(Resources.Load<Shader>("MinecraftBlock"))
				{
					mainTexture = texture2D,
					name = "Source fireball item"
				};
				gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = material;
				meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				meshRenderer.receiveShadows = false;
			}
		}
		MinecraftCommandEntity.Register(base.gameObject, "minecraft:fireball", "Fireball", 1f, () => motor.ToWorld(position), delegate(Vector3 destination)
		{
			position = (previous = motor.ToBlocks(destination));
			base.transform.position = destination;
		}, Discard);
	}

	public static DVec TickVelocity(DVec movement, double acceleration, bool water)
	{
		double num = Math.Sqrt(movement.LengthSquared);
		return (movement + ((num > 1E-08) ? (movement * (acceleration / num)) : default(DVec))) * (water ? 0.800000011920929 : 0.949999988079071);
	}

	public void Deflect(Vector3 aim, bool playerCredit, MinecraftNpcHealth newOwner)
	{
		if (!Discarded)
		{
			Vector3 normalized = aim.normalized;
			if ((double)normalized.sqrMagnitude > 1E-10)
			{
				velocity = new DVec(normalized.x, normalized.y, normalized.z);
			}
			accelerationPower = 0.1;
			PlayerOwned = playerCredit;
			owner = newOwner;
			hadNpcOwner = newOwner != null;
			leftOwner = true;
		}
	}

	public void CheckLaunchPath(Vector3 bodyMouth, Vector3 muzzle)
	{
		Vector3 vector = muzzle - bodyMouth;
		if (RaycastSolid(motor, new Ray(bodyMouth, vector.normalized), vector.magnitude, out var nearest))
		{
			position = (previous = motor.ToBlocks(nearest.point));
			base.transform.position = nearest.point;
			Explode();
		}
	}

	public void SimulateTick()
	{
		if (Discarded || manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		if (hadNpcOwner && owner == null)
		{
			Discard();
			return;
		}
		previous = position;
		Vector3 vector = motor.ToWorld(position);
		bool flag = false;
		MinecraftFluids component = manager.GetComponent<MinecraftFluids>();
		Vector3Int cell = MinecraftBlockWorld.WorldCell(vector);
		if (component != null)
		{
			flag = component.At(cell).kind == "minecraft:water" && vector.y / motor.unitsPerBlock < (float)cell.y + component.Height(cell);
		}
		velocity = TickVelocity(velocity, accelerationPower, flag);
		Vector3 vector2 = motor.ToWorld(velocity);
		float magnitude = vector2.magnitude;
		float num = magnitude;
		Ray ray = new Ray(vector, ((double)magnitude > 1E-08) ? (vector2 / magnitude) : Vector3.forward);
		bool flag2 = false;
		bool flag3 = false;
		MinecraftNpcHealth minecraftNpcHealth = null;
		RaycastHit nearest = default(RaycastHit);
		if ((double)magnitude > 1E-08 && RaycastSolid(motor, ray, magnitude, out nearest))
		{
			flag2 = true;
			num = nearest.distance;
		}
		if (!leftOwner)
		{
			Bounds hitBounds = HitBounds;
			hitBounds.Expand(2f * motor.unitsPerBlock);
			hitBounds.Encapsulate(hitBounds.center + vector2);
			leftOwner = owner == null || !hitBounds.Intersects(owner.HitBounds);
		}
		float num2 = Mathf.Clamp((float)(age - 2) / 20f, 0f, 0.3f) * motor.unitsPerBlock;
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable && (leftOwner || !(item == owner)))
			{
				float distance;
				float num3 = (item.IntersectAttackRay(ray, num2, out distance) ? distance : float.PositiveInfinity);
				if (num3 <= num)
				{
					num = num3;
					flag2 = true;
					minecraftNpcHealth = item;
					flag3 = false;
				}
			}
		}
		MinecraftPlayerStats component2 = manager.GetComponent<MinecraftPlayerStats>();
		if (!manager.isCreative && !manager.isSpectator && !component2.IsDead)
		{
			float num4 = ((motor.Simulation != null) ? ((float)motor.Simulation.Height) : 1.8f);
			float unitsPerBlock = motor.unitsPerBlock;
			Bounds bounds = new Bounds(manager.transform.position + Vector3.up * num4 * unitsPerBlock / 2f, new Vector3(0.6f, num4, 0.6f) * unitsPerBlock);
			bounds.Expand(2f * num2);
			float distance2;
			float num5 = (bounds.Contains(vector) ? 0f : (((double)magnitude > 1E-08 && bounds.IntersectRay(ray, out distance2)) ? distance2 : float.PositiveInfinity));
			if (num5 <= num)
			{
				num = num5;
				flag2 = true;
				minecraftNpcHealth = null;
				flag3 = true;
			}
		}
		MinecraftPaintings component3 = manager.GetComponent<MinecraftPaintings>();
		float distance3 = num;
		MinecraftPaintings.Painting painting = component3?.FindProjectileTarget(ray, num, out distance3);
		if (painting != null)
		{
			num = distance3;
			flag2 = true;
			minecraftNpcHealth = null;
			flag3 = false;
		}
		MinecraftItemFrames component4 = manager.GetComponent<MinecraftItemFrames>();
		float distance4 = num;
		MinecraftItemFrames.Frame frame = component4?.FindProjectileTarget(ray, num, out distance4);
		if (frame != null)
		{
			num = distance4;
			painting = null;
			flag2 = true;
			minecraftNpcHealth = null;
			flag3 = false;
		}
		MinecraftEndCrystals component5 = manager.GetComponent<MinecraftEndCrystals>();
		float distance5 = num;
		MinecraftEndCrystals.Crystal crystal = component5?.FindProjectileTarget(ray, num, out distance5);
		if (crystal != null)
		{
			num = distance5;
			frame = null;
			painting = null;
			flag2 = true;
			minecraftNpcHealth = null;
			flag3 = false;
		}
		position += (((double)magnitude > 1E-08) ? (velocity * (num / magnitude)) : default(DVec));
		base.transform.position = motor.ToWorld(position);
		age++;
		if (flag2)
		{
			if (minecraftNpcHealth != null && minecraftNpcHealth.EntityId == "minecraft:breeze")
			{
				if (lastDeflectedBy != minecraftNpcHealth)
				{
					lastDeflectedBy = minecraftNpcHealth;
					velocity *= -0.5;
					accelerationPower *= 0.5;
					MinecraftAudio.PlayAt("entity.breeze.deflect", base.transform.position);
				}
				return;
			}
			if (crystal == null)
			{
				if (frame != null)
				{
					component4.DamageFrame(frame, PlayerOwned && manager.isCreative, owner != null);
				}
				else if (painting != null)
				{
					component3.DamagePainting(painting, PlayerOwned && manager.isCreative, owner != null);
				}
				else if (minecraftNpcHealth != null)
				{
					Vector3 vector3 = (PlayerOwned ? manager.transform.position : ((owner != null) ? owner.FeetPosition : vector));
					if (((PlayerOwned && minecraftNpcHealth.EntityId == "minecraft:ghast") ? minecraftNpcHealth.Damage(1000f, vector3) : minecraftNpcHealth.DamageByType(6f, vector3, "minecraft:fireball", PlayerOwned, owner)) && PlayerOwned)
					{
						manager.GetComponent<MinecraftCombat>()?.NotifyPlayerAttack(minecraftNpcHealth);
					}
				}
				else if (flag3)
				{
					MinecraftDeathMessageContext.Record("minecraft:fireball", OwnerName, "Fireball");
					component2.DamageByType(6f, "minecraft:fireball", vector, owner != null);
				}
				else if (nearest.collider != null)
				{
					manager.GetComponent<MinecraftDecorations>()?.ProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), nearest.point, nearest.normal);
					manager.GetComponent<MinecraftContainers>()?.PotProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), owner != null, "minecraft:fireball", null, PlayerOwned);
				}
			}
			MinecraftSculk.Emit(2, base.transform.position, PlayerOwned, sneaking: false, owner, projectile: true);
			Explode();
		}
		else
		{
			for (int i = 0; i < ((!flag) ? 1 : 4); i++)
			{
				MinecraftVisualEffects.SourceParticle(flag ? "bubble" : "smoke", flag ? (vector - vector2 * 0.25f) : (base.transform.position + Vector3.up * 0.5f * motor.unitsPerBlock), flag ? vector2 : Vector3.zero);
			}
			if (position.y < -128.0)
			{
				Discard();
			}
		}
	}

	private void Explode()
	{
		if (!Discarded)
		{
			bool @bool = MinecraftCommandRules.GetBool("mob_griefing");
			MinecraftExplosives.Explode(motor.ToWorld(position), explosionPower, base.gameObject, @bool, @bool);
			Discard();
		}
	}

	public void Render(float alpha)
	{
		if (!Discarded && !(visual == null))
		{
			base.transform.position = Vector3.Lerp(motor.ToWorld(previous), motor.ToWorld(position), Mathf.Clamp01(alpha));
			if (!(manager.minecraftCamera == null))
			{
				visual.rotation = manager.minecraftCamera.transform.rotation;
				visual.gameObject.SetActive(age >= 2 || (manager.minecraftCamera.transform.position - base.transform.position).sqrMagnitude >= 12.25f * motor.unitsPerBlock * motor.unitsPerBlock);
			}
		}
	}

	public static bool RaycastSolid(MinecraftPlayerController motor, Ray ray, float distance, out RaycastHit nearest)
	{
		nearest = default(RaycastHit);
		bool flag = false;
		bool queriesHitBackfaces = Physics.queriesHitBackfaces;
		try
		{
			Physics.queriesHitBackfaces = true;
			RaycastHit[] array = Physics.RaycastAll(ray, distance, -1, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < array.Length; i++)
			{
				RaycastHit raycastHit = array[i];
				Collider collider = raycastHit.collider;
				if (!motor.IsSelf(collider) && !(collider.GetComponentInParent<MinecraftNpcHealth>() != null) && !(collider.GetComponentInParent<MinecraftProjectile>() != null) && !(collider.GetComponentInParent<MinecraftLargeFireball>() != null) && !(collider.GetComponentInParent<MinecraftBossProjectile>() != null) && (!flag || raycastHit.distance < nearest.distance))
				{
					nearest = raycastHit;
					flag = true;
				}
			}
			return flag;
		}
		finally
		{
			Physics.queriesHitBackfaces = queriesHitBackfaces;
		}
	}

	public void Discard()
	{
		if (!Discarded)
		{
			Discarded = true;
			base.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void OnDestroy()
	{
		if (mesh != null)
		{
			UnityEngine.Object.Destroy(mesh);
		}
		if (material != null)
		{
			UnityEngine.Object.Destroy(material);
		}
	}
}
