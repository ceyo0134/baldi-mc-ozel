using System;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftBossProjectile : MonoBehaviour
{
	private MinecraftEntityWorld world;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftNpcHealth owner;

	private MinecraftNpcHealth lastDeflectedBy;

	private DVec position;

	private DVec previous;

	private DVec velocity;

	private double acceleration = 0.1;

	private int ticks;

	private bool leftOwner;

	private Transform visual;

	private Mesh mesh;

	private Material material;

	public string EntityId { get; private set; }

	public bool Dangerous { get; private set; }

	public bool Discarded { get; private set; }

	public MinecraftNpcHealth OwnerNpc => owner;

	public DVec CommandMotion => velocity;

	public double CommandAcceleration => acceleration;

	public void Initialize(MinecraftEntityWorld world, MinecraftIntegrationManager manager, string id, Vector3 at, Vector3 direction, MinecraftNpcHealth owner, bool dangerous)
	{
		this.world = world;
		this.manager = manager;
		motor = manager.minecraftController;
		this.owner = owner;
		EntityId = id;
		Dangerous = dangerous;
		position = (previous = motor.ToBlocks(at));
		Vector3 normalized = direction.normalized;
		velocity = new DVec(normalized.x, normalized.y, normalized.z) * 0.1;
		base.transform.position = at;
		visual = new GameObject("26.3 projectile appearance").transform;
		visual.SetParent(base.transform, worldPositionStays: false);
		if (id == "minecraft:wither_skull")
		{
			mesh = MinecraftEntityModels.Build(new MinecraftEntityModels.Model
			{
				id = "wither_skull",
				width = 64,
				height = 64
			}, new MinecraftEntityModels.Part
			{
				name = "head",
				cubes = new MinecraftEntityModels.Cube[1]
				{
					new MinecraftEntityModels.Cube
					{
						uv = new float[2],
						min = new float[3] { -4f, -8f, -4f },
						size = new float[3] { 8f, 8f, 8f }
					}
				}
			});
			visual.localScale = Vector3.one * motor.unitsPerBlock;
			material = new Material(Resources.Load<Shader>("MinecraftBlock"))
			{
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + (dangerous ? "wither_invulnerable" : "wither"))
			};
		}
		else
		{
			mesh = new Mesh
			{
				name = "26.3 DragonFireballRenderer"
			};
			mesh.vertices = new Vector3[4]
			{
				new Vector3(-0.5f, -0.25f, 0f),
				new Vector3(0.5f, -0.25f, 0f),
				new Vector3(0.5f, 0.75f, 0f),
				new Vector3(-0.5f, 0.75f, 0f)
			};
			mesh.uv = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(1f, 1f),
				new Vector2(0f, 1f)
			};
			mesh.triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
			mesh.RecalculateNormals();
			visual.localScale = Vector3.one * 2f * motor.unitsPerBlock;
			material = new Material(Resources.Load<Shader>("MinecraftBlock"))
			{
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/dragon_fireball")
			};
		}
		visual.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = visual.gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = material;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		MinecraftCommandEntity.Register(base.gameObject, id, (id == "minecraft:wither_skull") ? "Wither Skull" : "Dragon Fireball", (id == "minecraft:wither_skull") ? 0.3125f : 1f, () => motor.ToWorld(position), delegate(Vector3 p)
		{
			position = (previous = motor.ToBlocks(p));
			base.transform.position = p;
		}, Discard);
		MinecraftSculk.Emit(3, at, player: false, sneaking: false, owner, projectile: true);
	}

	public void ConfigureCommandMotion(DVec motion, double power = 0.1, bool? dangerous = null)
	{
		if (double.IsNaN(motion.x) || double.IsNaN(motion.y) || double.IsNaN(motion.z) || double.IsInfinity(motion.x) || double.IsInfinity(motion.y) || double.IsInfinity(motion.z) || double.IsNaN(power) || double.IsInfinity(power))
		{
			throw new MinecraftCommandException("Projectile motion and acceleration must be finite");
		}
		velocity = new DVec((Math.Abs(motion.x) <= 10.0) ? motion.x : 0.0, (Math.Abs(motion.y) <= 10.0) ? motion.y : 0.0, (Math.Abs(motion.z) <= 10.0) ? motion.z : 0.0);
		acceleration = power;
		if (dangerous.HasValue)
		{
			Dangerous = dangerous.Value;
			if (EntityId == "minecraft:wither_skull")
			{
				material.mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + (Dangerous ? "wither_invulnerable" : "wither"));
			}
		}
	}

	public void Tick()
	{
		if (Discarded || manager.WorldPaused)
		{
			return;
		}
		previous = position;
		Vector3 vector = motor.ToWorld(position);
		Vector3Int cell = MinecraftBlockWorld.WorldCell(vector);
		MinecraftFluids component = manager.GetComponent<MinecraftFluids>();
		bool flag = component != null && component.At(cell).kind == "minecraft:water" && position.y < (double)((float)cell.y + component.Height(cell));
		double num = Math.Sqrt(velocity.LengthSquared);
		velocity = (velocity + ((num > 1E-08) ? (velocity * (acceleration / num)) : default(DVec))) * (flag ? 0.8 : ((Dangerous && EntityId == "minecraft:wither_skull") ? 0.73 : 0.95));
		Vector3 vector2 = motor.ToWorld(velocity);
		float magnitude = vector2.magnitude;
		float num2 = magnitude;
		Ray ray = new Ray(vector, ((double)magnitude > 1E-08) ? (vector2 / magnitude) : Vector3.forward);
		RaycastHit nearest = default(RaycastHit);
		bool flag2 = (double)magnitude > 1E-08 && MinecraftLargeFireball.RaycastSolid(motor, ray, magnitude, out nearest);
		if (flag2)
		{
			num2 = nearest.distance;
		}
		MinecraftNpcHealth minecraftNpcHealth = null;
		bool flag3 = false;
		if (!leftOwner)
		{
			Bounds bounds = ((owner != null) ? owner.BodyBounds : default(Bounds));
			bounds.Expand(2f * motor.unitsPerBlock);
			leftOwner = owner == null || !bounds.Contains(vector);
		}
		float num3 = Mathf.Clamp((float)(ticks - 2) / 20f, 0f, 0.3f) * 2f * motor.unitsPerBlock;
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable && (leftOwner || !(item == owner)))
			{
				float distance;
				float num4 = (item.IntersectAttackRay(ray, num3 * 0.5f, out distance) ? distance : float.PositiveInfinity);
				if (num4 <= num2)
				{
					num2 = num4;
					minecraftNpcHealth = item;
					flag3 = false;
					flag2 = true;
				}
			}
		}
		MinecraftPlayerStats component2 = manager.GetComponent<MinecraftPlayerStats>();
		if (!manager.isCreative && !manager.isSpectator && !component2.IsDead)
		{
			float num5 = (float)motor.Simulation.Height;
			Bounds bounds2 = new Bounds(manager.transform.position + Vector3.up * num5 * 0.5f * motor.unitsPerBlock, new Vector3(0.6f, num5, 0.6f) * motor.unitsPerBlock);
			bounds2.Expand(num3);
			float distance2;
			float num6 = (bounds2.Contains(vector) ? 0f : (((double)magnitude > 1E-08 && bounds2.IntersectRay(ray, out distance2)) ? distance2 : float.PositiveInfinity));
			if (num6 <= num2)
			{
				num2 = num6;
				minecraftNpcHealth = null;
				flag3 = (flag2 = true);
			}
		}
		MinecraftPaintings component3 = manager.GetComponent<MinecraftPaintings>();
		float distance3 = num2;
		MinecraftPaintings.Painting painting = component3?.FindProjectileTarget(ray, num2, out distance3);
		if (painting != null)
		{
			num2 = distance3;
			flag2 = true;
			minecraftNpcHealth = null;
			flag3 = false;
		}
		MinecraftItemFrames component4 = manager.GetComponent<MinecraftItemFrames>();
		float distance4 = num2;
		MinecraftItemFrames.Frame frame = component4?.FindProjectileTarget(ray, num2, out distance4);
		if (frame != null)
		{
			num2 = distance4;
			painting = null;
			flag2 = true;
			minecraftNpcHealth = null;
			flag3 = false;
		}
		MinecraftEndCrystals component5 = manager.GetComponent<MinecraftEndCrystals>();
		float distance5 = num2;
		MinecraftEndCrystals.Crystal crystal = component5?.FindProjectileTarget(ray, num2, out distance5);
		if (crystal != null)
		{
			num2 = distance5;
			frame = null;
			painting = null;
			flag2 = true;
			minecraftNpcHealth = null;
			flag3 = false;
		}
		position += (((double)magnitude > 1E-08) ? (velocity * (num2 / magnitude)) : default(DVec));
		base.transform.position = motor.ToWorld(position);
		ticks++;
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
				manager.GetComponent<MinecraftContainers>()?.PotProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), owner != null, EntityId, null, playerOwned: false);
			}
			if (EntityId == "minecraft:wither_skull")
			{
				string text = ((owner != null) ? "minecraft:wither_skull" : "minecraft:magic");
				float amount = ((owner != null) ? 8 : 5);
				bool flag4 = false;
				if (crystal != null)
				{
					if (component5.DamageCrystal(crystal, explosion: false, owner, player: false))
					{
						owner?.Heal(5f);
					}
				}
				else if (frame != null)
				{
					if (component4.DamageFrame(frame, creative: false, owner != null))
					{
						owner?.Heal(5f);
					}
				}
				else if (painting != null)
				{
					if (component3.DamagePainting(painting, creative: false, owner != null))
					{
						owner?.Heal(5f);
					}
				}
				else if (minecraftNpcHealth != null)
				{
					flag4 = minecraftNpcHealth.DamageByType(amount, vector, text, playerSource: false, owner);
					if (flag4 && minecraftNpcHealth.IsDead)
					{
						owner?.Heal(5f);
					}
				}
				else if (flag3)
				{
					MinecraftDeathMessageContext.Record(text, owner?.DisplayName, "Wither Skull");
					flag4 = component2.DamageByType(amount, text, vector, owner != null);
					if (flag4 && component2.IsDead)
					{
						owner?.Heal(5f);
					}
				}
				int num7 = ((component2.difficulty == MinecraftPlayerStats.Difficulty.Normal) ? 200 : ((component2.difficulty == MinecraftPlayerStats.Difficulty.Hard) ? 800 : 0));
				if (flag4 && num7 > 0)
				{
					if (minecraftNpcHealth != null)
					{
						minecraftNpcHealth.GiveEffect("wither", num7, 1);
					}
					else
					{
						manager.GetComponent<MinecraftPlayerEffects>().Give("wither", num7, 1);
					}
				}
				MinecraftExplosives.Explode(base.transform.position, 1f, base.gameObject, MinecraftCommandRules.GetBool("mob_griefing"));
			}
			else
			{
				Vector3 feetPosition = base.transform.position;
				if (flag3)
				{
					feetPosition = manager.transform.position;
				}
				else
				{
					foreach (MinecraftNpcHealth item2 in MinecraftNpcHealth.All)
					{
						if (item2 != null && item2.IsAvailable && (item2.FeetPosition - feetPosition).sqrMagnitude < 16f * motor.unitsPerBlock * motor.unitsPerBlock)
						{
							feetPosition = item2.FeetPosition;
							break;
						}
					}
				}
				MinecraftDragonBreathCloud.Create(manager, owner, feetPosition, 3f, 600, 1, 1f / 150f);
				MinecraftAudio.PlayAt("entity.dragon_fireball.explode", base.transform.position);
			}
			MinecraftSculk.Emit(2, base.transform.position, player: false, sneaking: false, owner, projectile: true);
			Discard();
		}
		else
		{
			MinecraftVisualEffects.SourceParticle((EntityId == "minecraft:wither_skull") ? "smoke" : "dragon_breath", base.transform.position + Vector3.up * 0.5f * motor.unitsPerBlock, Vector3.zero);
			if (position.y < -128.0)
			{
				Discard();
			}
		}
	}

	public void Render(float alpha)
	{
		if (!Discarded)
		{
			base.transform.position = Vector3.Lerp(motor.ToWorld(previous), motor.ToWorld(position), alpha);
			if (EntityId == "minecraft:dragon_fireball" && manager.minecraftCamera != null)
			{
				visual.rotation = manager.minecraftCamera.transform.rotation;
			}
			else if (velocity.LengthSquared > 1E-07)
			{
				visual.rotation = Quaternion.LookRotation(motor.ToWorld(velocity));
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
