using System;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftSmallFireball : MonoBehaviour
{
	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftNpcHealth owner;

	private MinecraftNpcHealth lastDeflectedBy;

	private DVec position;

	private DVec previous;

	private DVec velocity;

	private double acceleration = 0.1;

	private bool leftOwner;

	private bool hadOwner;

	private int age;

	private Transform visual;

	private Mesh mesh;

	private Material material;

	public bool Discarded { get; private set; }

	public DVec CommandMotion => velocity;

	public double CommandAcceleration => acceleration;

	public void ConfigureCommandMotion(DVec motion, double acceleration = 0.1)
	{
		if (double.IsNaN(motion.x) || double.IsNaN(motion.y) || double.IsNaN(motion.z) || double.IsInfinity(motion.x) || double.IsInfinity(motion.y) || double.IsInfinity(motion.z) || double.IsNaN(acceleration) || double.IsInfinity(acceleration))
		{
			throw new MinecraftCommandException("Projectile motion and acceleration must be finite");
		}
		velocity = new DVec((Math.Abs(motion.x) <= 10.0) ? motion.x : 0.0, (Math.Abs(motion.y) <= 10.0) ? motion.y : 0.0, (Math.Abs(motion.z) <= 10.0) ? motion.z : 0.0);
		this.acceleration = acceleration;
	}

	public void Initialize(MinecraftIntegrationManager manager, Vector3 feet, Vector3 direction, MinecraftNpcHealth owner)
	{
		this.manager = manager;
		motor = manager.minecraftController;
		this.owner = owner;
		hadOwner = owner != null;
		position = (previous = motor.ToBlocks(feet));
		base.transform.position = feet;
		Vector3 normalized = direction.normalized;
		velocity = new DVec(normalized.x, normalized.y, normalized.z) * 0.1;
		visual = new GameObject("Small fire charge").transform;
		visual.SetParent(base.transform, worldPositionStays: false);
		visual.localPosition = Vector3.up * 0.125f * motor.unitsPerBlock;
		visual.localScale = Vector3.one * 0.5f * motor.unitsPerBlock;
		Texture2D texture2D = MinecraftItemRegistry.WorldSprite(new MinecraftItemStack("minecraft:fire_charge")) as Texture2D;
		if (texture2D != null)
		{
			mesh = MinecraftHeldItemView.BuildMesh(texture2D);
			if (mesh != null)
			{
				material = new Material(Resources.Load<Shader>("MinecraftBlock"))
				{
					name = "Source small fireball",
					mainTexture = texture2D
				};
				visual.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
				visual.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
			}
		}
		MinecraftCommandEntity.Register(base.gameObject, "minecraft:small_fireball", "Small Fireball", 0.3125f, () => motor.ToWorld(position), delegate(Vector3 destination)
		{
			position = (previous = motor.ToBlocks(destination));
			base.transform.position = destination;
		}, Discard);
	}

	public void SimulateTick()
	{
		if (Discarded || manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		if (hadOwner && owner == null)
		{
			Discard();
			return;
		}
		previous = position;
		Vector3 vector = motor.ToWorld(position);
		MinecraftFluids component = manager.GetComponent<MinecraftFluids>();
		Vector3Int cell = MinecraftBlockWorld.WorldCell(vector);
		bool flag = component != null && component.At(cell).kind == "minecraft:water" && position.y < (double)((float)cell.y + component.Height(cell));
		if (flag)
		{
			for (int i = 0; i < 4; i++)
			{
				MinecraftVisualEffects.SourceParticle("bubble", vector - motor.ToWorld(velocity) * 0.25f, motor.ToWorld(velocity));
			}
		}
		velocity = MinecraftLargeFireball.TickVelocity(velocity, acceleration, flag);
		Vector3 vector2 = motor.ToWorld(velocity);
		float magnitude = vector2.magnitude;
		float num = magnitude;
		Ray ray = new Ray(vector, ((double)magnitude > 1E-08) ? (vector2 / magnitude) : Vector3.forward);
		bool flag2 = false;
		bool flag3 = false;
		MinecraftNpcHealth minecraftNpcHealth = null;
		RaycastHit nearest = default(RaycastHit);
		if ((double)magnitude > 1E-08 && MinecraftLargeFireball.RaycastSolid(motor, ray, magnitude, out nearest))
		{
			num = nearest.distance;
			flag2 = true;
		}
		if (!leftOwner)
		{
			Bounds bounds = new Bounds(vector + Vector3.up * (5f / 32f) * motor.unitsPerBlock, Vector3.one * 0.3125f * motor.unitsPerBlock);
			bounds.Expand(2f * motor.unitsPerBlock);
			bounds.Encapsulate(bounds.center + vector2);
			leftOwner = owner == null || !bounds.Intersects(owner.HitBounds);
		}
		float num2 = Mathf.Clamp((float)(age - 2) / 20f, 0f, 0.3f) * motor.unitsPerBlock;
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable && (!(item == owner) || leftOwner) && item.IntersectAttackRay(ray, num2, out var distance) && distance <= num)
			{
				flag2 = true;
				num = distance;
				minecraftNpcHealth = item;
				flag3 = false;
			}
		}
		MinecraftPlayerStats component2 = manager.GetComponent<MinecraftPlayerStats>();
		if (!manager.isCreative && !manager.isSpectator && !component2.IsDead)
		{
			float num3 = (float)motor.Simulation.Height;
			float unitsPerBlock = motor.unitsPerBlock;
			Bounds bounds2 = new Bounds(manager.transform.position + Vector3.up * num3 * unitsPerBlock / 2f, new Vector3(0.6f, num3, 0.6f) * unitsPerBlock);
			bounds2.Expand(2f * num2);
			float distance2;
			float num4 = (bounds2.Contains(vector) ? 0f : (((double)magnitude > 1E-08 && bounds2.IntersectRay(ray, out distance2)) ? distance2 : float.PositiveInfinity));
			if (num4 <= num)
			{
				flag2 = true;
				num = num4;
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
					acceleration *= 0.5;
					MinecraftAudio.PlayAt("entity.breeze.deflect", base.transform.position);
				}
				return;
			}
			if (crystal == null && frame == null && painting == null && minecraftNpcHealth == null && !flag3 && nearest.collider != null)
			{
				manager.GetComponent<MinecraftContainers>()?.PotProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), owner != null, "minecraft:small_fireball", null, playerOwned: false);
			}
			if (crystal == null)
			{
				if (frame != null)
				{
					component4.DamageFrame(frame, creative: false, owner != null);
				}
				else if (painting != null)
				{
					component3.DamagePainting(painting, creative: false, owner != null);
				}
				else if (minecraftNpcHealth != null)
				{
					if (minecraftNpcHealth.DamageByType(5f, (owner != null) ? owner.FeetPosition : vector, "minecraft:fireball", playerSource: false, owner))
					{
						minecraftNpcHealth.Ignite(100);
					}
				}
				else if (flag3)
				{
					MinecraftDeathMessageContext.Record("minecraft:fireball", (owner != null) ? owner.DisplayName : null, "Small Fireball");
					if (component2.DamageByType(5f, "minecraft:fireball", vector, owner != null))
					{
						component2.Ignite(100);
					}
				}
				else if (nearest.collider != null && (owner == null || MinecraftCommandRules.GetBool("mob_griefing")))
				{
					Vector3 vector3 = MinecraftBlockWorld.FacingNormal(nearest.normal, ray);
					Vector3Int cell2 = MinecraftBlockWorld.WorldCell(nearest.point + vector3 * 0.002f);
					if (manager.GetComponent<MinecraftBlockWorld>().BlockAt(cell2) == null)
					{
						manager.GetComponent<MinecraftFire>()?.Ignite(cell2);
					}
				}
			}
			MinecraftSculk.Emit(2, base.transform.position, player: false, sneaking: false, owner, projectile: true);
			Discard();
		}
		else
		{
			MinecraftVisualEffects.SourceParticle("smoke", base.transform.position + Vector3.up * 0.5f * motor.unitsPerBlock, Vector3.zero);
			if (position.y < -128.0)
			{
				Discard();
			}
		}
	}

	public void Render(float alpha)
	{
		if (!Discarded && !(visual == null))
		{
			base.transform.position = Vector3.Lerp(motor.ToWorld(previous), motor.ToWorld(position), alpha);
			if (manager.minecraftCamera != null)
			{
				visual.rotation = manager.minecraftCamera.transform.rotation;
				visual.gameObject.SetActive(age >= 2 || (manager.minecraftCamera.transform.position - base.transform.position).sqrMagnitude >= 12.25f * motor.unitsPerBlock * motor.unitsPerBlock);
			}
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
