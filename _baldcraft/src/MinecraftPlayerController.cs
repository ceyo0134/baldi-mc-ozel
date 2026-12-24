using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(200)]
[RequireComponent(typeof(CharacterController))]
public class MinecraftPlayerController : MonoBehaviour
{
	[Header("Java 26.3 — one block in school units")]
	public float unitsPerBlock = 2.5f;

	public MinecraftAttributes attributes = new MinecraftAttributes();

	[Header("Runtime state")]
	public bool isActive;

	[Header("Runtime state")]
	public bool isGrounded;

	[Header("Runtime state")]
	public bool isSprinting;

	[Header("Runtime state")]
	public bool isSneaking;

	[Header("Runtime state")]
	public bool isFlying;

	[Header("Runtime state")]
	public bool isSwimming;

	[Header("Runtime state")]
	public bool isCrawling;

	[Header("Runtime state")]
	public bool isGliding;

	public float swingProgress;

	public float mcWalkSpeed = 4.317f;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerStats stats;

	private PlayerScript baldi;

	private MinecraftCamera view;

	private MinecraftBodyProxy proxy;

	private BoxCollider bodyBox;

	private double accumulator;

	private Vector3 previousPosition;

	private Vector3 lastAppliedPosition;

	private MinecraftInput sampled;

	private float landingMultiplier = 1f;

	private float oldSwing;

	private float currentSwing;

	private int swingTicks;

	private int swingDuration;

	private bool swinging;

	private readonly List<DBox> eyeShapes = new List<DBox>();

	public MinecraftPhysics Simulation { get; private set; }

	public MinecraftCollisionWorld World { get; private set; }

	public float EyeHeight
	{
		get
		{
			if (Simulation != null)
			{
				return Simulation.EyeHeight;
			}
			return 1.62f;
		}
	}

	public float RenderAlpha => Mathf.Clamp01((float)(accumulator / 0.05));

	public Vector3 RenderPosition
	{
		get
		{
			if (!isActive || Simulation == null)
			{
				return base.transform.position;
			}
			return Vector3.Lerp(previousPosition, base.transform.position, (float)(accumulator / 0.05));
		}
	}

	public Vector3 Velocity
	{
		get
		{
			if (Simulation != null)
			{
				return ToWorld(Simulation.velocity) * 20f;
			}
			return Vector3.zero;
		}
	}

	public bool HeadUnderwater { get; private set; }

	public bool HeadObstructed { get; private set; }

	public bool InLava { get; private set; }

	public bool InFire { get; private set; }

	public bool InPowderSnow { get; private set; }

	public float TickSwingProgress => currentSwing;

	public int WorldTickCount { get; private set; }

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		stats = GetComponent<MinecraftPlayerStats>();
		baldi = GetComponent<PlayerScript>();
	}

	public void EnterMode(Vector3 feet)
	{
		unitsPerBlock = Mathf.Max(0.01f, unitsPerBlock);
		World = new MinecraftCollisionWorld(base.transform, unitsPerBlock);
		Simulation = new MinecraftPhysics
		{
			position = ToBlocks(feet),
			attributes = attributes
		};
		accumulator = 0.0;
		sampled = default(MinecraftInput);
		swinging = false;
		oldSwing = (currentSwing = 0f);
		base.transform.position = feet;
		previousPosition = (lastAppliedPosition = feet);
		if (proxy == null)
		{
			GameObject gameObject = new GameObject("Player");
			gameObject.layer = base.gameObject.layer;
			proxy = gameObject.AddComponent<MinecraftBodyProxy>();
			proxy.owner = this;
			bodyBox = gameObject.AddComponent<BoxCollider>();
			Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
		}
		proxy.gameObject.SetActive(value: true);
		isActive = true;
		view = ((manager != null && manager.minecraftCamera != null) ? manager.minecraftCamera.GetComponent<MinecraftCamera>() : null);
		SampleEnvironment();
		stats?.TrackFallLocation();
		Simulation.Move(new DVec(0.0, -0.001, 0.0), sampled, World);
		ApplyTransform();
		SyncState();
		stats?.CaptureSpawn(base.transform.position);
	}

	public void ExitMode()
	{
		isActive = (isGrounded = (isSprinting = (isSneaking = (isFlying = (isSwimming = (isCrawling = (isGliding = false)))))));
		accumulator = 0.0;
		swingProgress = 0f;
		swinging = false;
		oldSwing = (currentSwing = 0f);
		if (proxy != null)
		{
			proxy.gameObject.SetActive(value: false);
		}
		Simulation = null;
	}

	private void OnDestroy()
	{
		if (proxy != null)
		{
			UnityEngine.Object.Destroy(proxy.gameObject);
		}
	}

	public void Teleport(Vector3 feet)
	{
		GetComponent<MinecraftEntityWorld>()?.ReleaseShoulderParrots(force: true);
		GetComponent<MinecraftWindChargeImpulse>()?.ResetContext();
		base.transform.position = feet;
		if (Simulation != null)
		{
			Simulation.position = ToBlocks(feet);
			Simulation.velocity = default(DVec);
			Simulation.fallDistance = 0.0;
		}
		previousPosition = (lastAppliedPosition = feet);
		accumulator = 0.0;
		ApplyTransform();
	}

	public void RefreshWorld()
	{
		World?.Refresh();
	}

	public void RefreshWorld(Transform movedRoot)
	{
		World?.UpdateHierarchy(movedRoot);
	}

	public void SetRidingPosition(Vector3 feet)
	{
		if (isActive && Simulation != null)
		{
			Simulation.position = ToBlocks(feet);
			Simulation.velocity = default(DVec);
			Simulation.fallDistance = 0.0;
			ApplyTransform();
			SyncState();
		}
	}

	public void ApplyPistonPush(DVec movement)
	{
		if (isActive && Simulation != null && World != null)
		{
			Simulation.Move(movement, default(MinecraftInput), World);
			ApplyTransform();
			SyncState();
		}
	}

	public void RestoreUniverseSimulation(MinecraftPhysics saved)
	{
		if (saved != null && isActive)
		{
			Simulation = saved;
			Simulation.attributes = attributes;
			accumulator = 0.0;
			sampled = default(MinecraftInput);
			previousPosition = (lastAppliedPosition = ToWorld(Simulation.position));
			ApplyTransform();
			SyncState();
		}
	}

	private void Update()
	{
		if (!isActive || Simulation == null)
		{
			return;
		}
		if (manager != null && manager.WorldPaused)
		{
			accumulator = 0.0;
			previousPosition = base.transform.position;
			return;
		}
		if (stats != null && stats.IsDead)
		{
			AdvanceSimulation(Time.deltaTime, default(MinecraftInput));
			return;
		}
		if (proxy != null && (proxy.transform.position - proxy.lastSyncedPosition).sqrMagnitude > 0.001f)
		{
			Teleport(proxy.transform.position - Vector3.up * ((baldi != null) ? baldi.height : 4f));
		}
		else if ((base.transform.position - lastAppliedPosition).sqrMagnitude > 0.001f)
		{
			Teleport(base.transform.position);
		}
		bool flag = manager != null && manager.InputBlocked;
		MinecraftControlOptions.Movement(flag, out var sneak, out var sprint);
		sampled = new MinecraftInput
		{
			forward = (!flag && MinecraftOptions.GetKey("forward")),
			backward = (!flag && MinecraftOptions.GetKey("back")),
			left = (!flag && MinecraftOptions.GetKey("left")),
			right = (!flag && MinecraftOptions.GetKey("right")),
			jump = (!flag && MinecraftOptions.GetKey("jump")),
			sneak = sneak,
			sprint = sprint,
			yaw = base.transform.eulerAngles.y,
			pitch = ((view != null) ? view.xRotation : 0f)
		};
		AdvanceSimulation(Time.deltaTime, sampled);
		swingProgress = Mathf.Lerp(oldSwing, (currentSwing >= oldSwing) ? currentSwing : (currentSwing + 1f), RenderAlpha);
	}

	public int AdvanceSimulation(double elapsedSeconds, MinecraftInput input)
	{
		if (double.IsNaN(elapsedSeconds) || double.IsInfinity(elapsedSeconds) || elapsedSeconds < 0.0)
		{
			throw new ArgumentOutOfRangeException("elapsedSeconds");
		}
		int num = 0;
		accumulator += elapsedSeconds;
		while (accumulator + 1E-09 >= 0.05)
		{
			accumulator -= 0.05;
			if (accumulator < 0.0)
			{
				accumulator = 0.0;
			}
			SimulateTick(input);
			num++;
		}
		return num;
	}

	private void SimulateWorldTick()
	{
		int worldTickCount = WorldTickCount + 1;
		WorldTickCount = worldTickCount;
		GetComponent<MinecraftBlockWorld>()?.Tick();
		GetComponent<MinecraftBoats>()?.Tick();
		GetComponent<MinecraftEntityWorld>()?.SimulateTick();
		GetComponent<MinecraftExplosives>()?.Tick();
		GetComponent<MinecraftFire>()?.Tick();
		GetComponent<MinecraftFallingBlocks>()?.Tick();
		GetComponent<MinecraftFarming>()?.Tick();
		GetComponent<MinecraftPairedBlocks>()?.Tick();
		GetComponent<MinecraftBlockConnections>()?.Tick();
		GetComponent<MinecraftContainers>()?.Tick();
		GetComponent<MinecraftBeacons>()?.Tick();
		GetComponent<MinecraftSculk>()?.Tick();
		GetComponent<MinecraftDriedGhasts>()?.Tick();
		GetComponent<MinecraftVisualEffects>()?.Tick();
		GetComponent<MinecraftTerrainParticles>()?.Tick();
		GetComponent<MinecraftRedstoneWorld>()?.Tick();
		GetComponent<MinecraftCommandBlockEntities>()?.Tick();
		GetComponent<MinecraftPistons>()?.Tick();
		GetComponent<MinecraftRails>()?.Tick();
		GetComponent<MinecraftFluids>()?.Tick();
		GetComponent<MinecraftDecorations>()?.Tick();
		GetComponent<MinecraftTotemPresentation>()?.Tick();
	}

	public void SimulateTick(MinecraftInput input)
	{
		if (Simulation == null)
		{
			return;
		}
		if (stats != null && stats.IsDead)
		{
			GetComponent<MinecraftLeads>()?.Tick();
			GetComponent<MinecraftCombat>()?.Tick();
			SimulateWorldTick();
			return;
		}
		previousPosition = base.transform.position;
		oldSwing = currentSwing;
		if (swinging)
		{
			if (swingDuration > 0)
			{
				currentSwing = Mathf.Min((float)swingTicks / (float)swingDuration, 1f);
			}
			if (swingTicks++ > swingDuration)
			{
				swinging = false;
				currentSwing = 0f;
			}
		}
		else
		{
			currentSwing = 0f;
		}
		GetComponent<MinecraftEquipment>()?.Tick();
		GetComponent<MinecraftPlayerEffects>()?.SimulateTick();
		GetComponent<MinecraftItemUse>()?.Tick();
		GetComponent<MinecraftLeads>()?.Tick();
		GetComponent<MinecraftCombat>()?.Tick();
		GetComponent<MinecraftEntityWorld>()?.SetAnimalRiderInput(input);
		SimulateWorldTick();
		SampleEnvironment();
		Simulation.creative = manager != null && manager.isCreative;
		Simulation.spectator = manager != null && manager.isSpectator;
		Simulation.canSprint = stats == null || stats.hunger > 6;
		if (baldi != null && baldi.jumpRope)
		{
			input.forward = (input.backward = (input.left = (input.right = false)));
		}
		MinecraftCushions component = GetComponent<MinecraftCushions>();
		if ((object)component == null || !component.IsRiding)
		{
			MinecraftRails component2 = GetComponent<MinecraftRails>();
			if ((object)component2 == null || !component2.IsRiding)
			{
				MinecraftBoats component3 = GetComponent<MinecraftBoats>();
				if ((object)component3 == null || !component3.IsRiding)
				{
					MinecraftEntityWorld component4 = GetComponent<MinecraftEntityWorld>();
					if ((object)component4 == null || !component4.IsRidingHappyGhast)
					{
						MinecraftEntityWorld component5 = GetComponent<MinecraftEntityWorld>();
						if ((object)component5 == null || !component5.IsRidingLlama)
						{
							MinecraftEntityWorld component6 = GetComponent<MinecraftEntityWorld>();
							if ((object)component6 == null || !component6.IsRidingAnimal)
							{
								Simulation.Tick(input, World);
								goto IL_02bd;
							}
						}
					}
				}
			}
		}
		Simulation.exhaustionThisTick = 0f;
		Simulation.fallDamageThisTick = 0f;
		Simulation.flyIntoWallDamageThisTick = 0f;
		goto IL_02bd;
		IL_02bd:
		if (baldi != null && !baldi.bootsActive && !Simulation.creative && !Simulation.spectator)
		{
			Vector3 p = Vector3.zero;
			if (baldi.sweeping && baldi.gottaSweep != null)
			{
				p = baldi.gottaSweep.velocity * 0.05f;
			}
			else if (baldi.hugging && baldi.firstPrize != null)
			{
				p = baldi.firstPrize.velocity * 0.06f;
			}
			if (p.sqrMagnitude > 0f)
			{
				Simulation.Move(ToBlocks(p), default(MinecraftInput), World);
			}
		}
		GetComponent<MinecraftWindChargeImpulse>()?.ApplyLanding(Simulation);
		ApplyTransform();
		SyncState();
		GetComponent<MinecraftRails>()?.UpdateRiderPosition();
		GetComponent<MinecraftBoats>()?.UpdateRiderPosition();
		GetComponent<MinecraftCushions>()?.UpdateRiderPosition();
		GetComponent<MinecraftEntityWorld>()?.UpdateHappyGhastRiderPosition();
		GetComponent<MinecraftEntityWorld>()?.UpdateLlamaRiderPosition();
		GetComponent<MinecraftEntityWorld>()?.UpdateAnimalRiderPosition();
		GetComponent<MinecraftAudio>()?.TickFootsteps();
		if (stats != null)
		{
			stats.AddExhaustion(Simulation.exhaustionThisTick);
			if (Simulation.fallDamageThisTick > 0f)
			{
				bool flag = GetComponent<MinecraftFluids>()?.TouchingWater(Simulation.Bounds) ?? false;
				if (!flag)
				{
					foreach (MinecraftEnvironmentVolume item in MinecraftEnvironmentVolume.Active)
					{
						if (item != null && item.kind == MinecraftEnvironmentVolume.Kind.Water && item.Volume != null && item.Volume.enabled && item.Volume.bounds.Intersects(new Bounds(ToWorld(Simulation.position + new DVec(0.0, Simulation.Height / 2.0, 0.0)), new Vector3(0.6f, (float)Simulation.Height, 0.6f) * unitsPerBlock)))
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					Simulation.fallDamageThisTick = 0f;
					Simulation.fallDistance = 0.0;
					Simulation.landingFallDistanceThisTick = 0f;
				}
				else
				{
					stats.Damage(Simulation.fallDamageThisTick * landingMultiplier, MinecraftPlayerStats.DamageKind.Fall);
				}
			}
			if (Simulation.flyIntoWallDamageThisTick > 0f)
			{
				stats.DamageByType(Simulation.flyIntoWallDamageThisTick, "minecraft:fly_into_wall");
			}
			stats.SimulateTick();
		}
		if (view != null)
		{
			view.TickView();
		}
		if (baldi != null && manager != null && manager.isMinecraftMode && manager.GameController != null && manager.GameController.spoopMode && isSprinting && Simulation.lastMovement.HorizontalSquared > 1E-06 && !Simulation.creative && !Simulation.spectator)
		{
			baldi.ResetGuilt("running", 0.1f);
		}
	}

	private void SyncState()
	{
		isGrounded = Simulation.onGround;
		isSprinting = Simulation.sprinting;
		isFlying = Simulation.flying;
		isSneaking = Simulation.pose == PlayerPose.Crouching;
		isSwimming = Simulation.swimming;
		isCrawling = Simulation.pose == PlayerPose.Swimming && !isSwimming;
		isGliding = Simulation.gliding;
	}

	private void ApplyTransform()
	{
		if (Simulation != null)
		{
			base.transform.position = ToWorld(Simulation.position);
			lastAppliedPosition = base.transform.position;
			if (!(proxy == null))
			{
				proxy.transform.SetPositionAndRotation(base.transform.position, Quaternion.identity);
				proxy.lastSyncedPosition = proxy.transform.position;
				proxy.gameObject.tag = ((manager != null && (manager.isCreative || manager.isSpectator)) ? "Untagged" : "Player");
				bodyBox.size = new Vector3(0.6f, (float)Simulation.Height, 0.6f) * unitsPerBlock;
				bodyBox.center = Vector3.up * bodyBox.size.y * 0.5f;
				bodyBox.enabled = manager == null || !manager.isSpectator;
				Physics.SyncTransforms();
			}
		}
	}

	private void SampleEnvironment()
	{
		MinecraftEnvironment minecraftEnvironment = new MinecraftEnvironment();
		landingMultiplier = 1f;
		bool flag2 = (InPowderSnow = false);
		bool flag4 = (InFire = flag2);
		bool headUnderwater = (InLava = flag4);
		HeadUnderwater = headUnderwater;
		Vector3 vector = ToWorld(Simulation.position);
		RaycastHit[] array = Physics.RaycastAll(vector + Vector3.up * 0.01f, Vector3.down, unitsPerBlock * 0.51f, -1, QueryTriggerInteraction.Ignore);
		float num = float.PositiveInfinity;
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit raycastHit = array2[i];
			if (!IsSelf(raycastHit.collider) && !(raycastHit.distance >= num))
			{
				num = raycastHit.distance;
				MinecraftSurface componentInParent = raycastHit.collider.GetComponentInParent<MinecraftSurface>();
				minecraftEnvironment.friction = ((componentInParent != null) ? componentInParent.friction : 0.6f);
				minecraftEnvironment.speedFactor = ((componentInParent != null) ? componentInParent.speedFactor : 1f);
				minecraftEnvironment.jumpFactor = ((componentInParent != null) ? componentInParent.jumpFactor : 1f);
				minecraftEnvironment.bounce = ((componentInParent != null) ? componentInParent.bounce : 0f);
				landingMultiplier = ((componentInParent != null) ? componentInParent.landingDamageMultiplier : 1f);
			}
		}
		Bounds bounds = new Bounds(vector + Vector3.up * (float)Simulation.Height * unitsPerBlock / 2f, new Vector3(0.6f, (float)Simulation.Height, 0.6f) * unitsPerBlock);
		foreach (MinecraftEnvironmentVolume item in MinecraftEnvironmentVolume.Active)
		{
			if (item == null || item.Volume == null || !item.Volume.enabled || !item.Volume.bounds.Intersects(bounds) || item.GetComponent<MinecraftFluidVolume>() != null)
			{
				continue;
			}
			switch (item.kind)
			{
			case MinecraftEnvironmentVolume.Kind.Water:
			case MinecraftEnvironmentVolume.Kind.Lava:
				minecraftEnvironment.fluid = ((item.kind == MinecraftEnvironmentVolume.Kind.Water) ? FluidKind.Water : FluidKind.Lava);
				minecraftEnvironment.fluidDepth = (item.Volume.bounds.max.y - vector.y) / unitsPerBlock;
				minecraftEnvironment.eyesInWater = minecraftEnvironment.fluid == FluidKind.Water && item.Volume.bounds.Contains(vector + Vector3.up * (Simulation.EyeHeight - 1f / 9f) * unitsPerBlock);
				minecraftEnvironment.waterAtSwimHeight = item.Volume.bounds.Contains(vector + Vector3.up * 0.9f * unitsPerBlock);
				minecraftEnvironment.flow += new DVec(item.flowBlocksPerTick.x, item.flowBlocksPerTick.y, item.flowBlocksPerTick.z);
				break;
			case MinecraftEnvironmentVolume.Kind.Ladder:
				minecraftEnvironment.climbable = true;
				break;
			case MinecraftEnvironmentVolume.Kind.Scaffolding:
				minecraftEnvironment.climbable = (minecraftEnvironment.scaffolding = true);
				break;
			case MinecraftEnvironmentVolume.Kind.Cobweb:
				minecraftEnvironment.web = true;
				break;
			case MinecraftEnvironmentVolume.Kind.Fire:
				InFire = true;
				break;
			case MinecraftEnvironmentVolume.Kind.PowderSnow:
				InPowderSnow = true;
				if (item.Volume.bounds.Contains(vector + Vector3.up * 0.001f))
				{
					minecraftEnvironment.powderSnow = true;
					minecraftEnvironment.climbable |= GetComponent<MinecraftInventory>().GetSlot(36).id == "minecraft:leather_boots";
				}
				break;
			case MinecraftEnvironmentVolume.Kind.BubbleUp:
				Simulation.velocity.y = Math.Min(0.7, Simulation.velocity.y + 0.06);
				Simulation.fallDistance = 0.0;
				break;
			case MinecraftEnvironmentVolume.Kind.BubbleDown:
				Simulation.velocity.y = Math.Max(-0.3, Simulation.velocity.y - 0.03);
				Simulation.fallDistance = 0.0;
				break;
			}
		}
		GetComponent<MinecraftFluids>()?.SamplePlayerEnvironment(minecraftEnvironment);
		if (stats != null && stats.frozenTicks > 0 && (num < float.PositiveInfinity || InPowderSnow))
		{
			minecraftEnvironment.frostSlowdown = 0.05f * Mathf.Clamp01((float)stats.frozenTicks / 140f);
		}
		HeadUnderwater = minecraftEnvironment.eyesInWater;
		InLava = minecraftEnvironment.fluid == FluidKind.Lava;
		DVec dVec = Simulation.position + new DVec(0.0, Simulation.EyeHeight, 0.0);
		double num2 = 0.24000000953674316;
		DBox region = new DBox(dVec - new DVec(num2, 5E-07, num2), dVec + new DVec(num2, 5E-07, num2));
		eyeShapes.Clear();
		World.GetShapes(region, eyeShapes);
		HeadObstructed = false;
		foreach (DBox eyeShape in eyeShapes)
		{
			if (region.Intersects(eyeShape))
			{
				HeadObstructed = true;
				break;
			}
		}
		Simulation.environment = minecraftEnvironment;
	}

	public bool IsSelf(Collider c)
	{
		if (!c.transform.IsChildOf(base.transform))
		{
			if (proxy != null)
			{
				return c.gameObject == proxy.gameObject;
			}
			return false;
		}
		return true;
	}

	public void TriggerSwing()
	{
		if (!swinging || swingTicks > swingDuration / 2 || swingTicks <= 0)
		{
			MinecraftItemDefinition minecraftItemDefinition = GetComponent<MinecraftInventory>()?.Held.Definition;
			int num = ((minecraftItemDefinition != null && minecraftItemDefinition.spear && minecraftItemDefinition.spearParameters != null) ? ((int)(minecraftItemDefinition.spearParameters[0] * 20f)) : 6);
			MinecraftPlayerEffects component = GetComponent<MinecraftPlayerEffects>();
			int num2 = ((component != null) ? Mathf.Max(component.Amplifier("haste"), component.Amplifier("conduit_power")) : (-1));
			int num3 = ((component != null) ? component.Amplifier("mining_fatigue") : (-1));
			if (num2 >= 0)
			{
				num -= 1 + num2;
			}
			else if (num3 >= 0)
			{
				num += (1 + num3) * 2;
			}
			if (!swinging || num != swingDuration)
			{
				oldSwing = (currentSwing = 0f);
			}
			swinging = true;
			swingDuration = num;
			swingTicks = 0;
		}
	}

	public DVec ToBlocks(Vector3 p)
	{
		return new DVec((double)p.x / (double)unitsPerBlock, (double)p.y / (double)unitsPerBlock, (double)p.z / (double)unitsPerBlock);
	}

	public Vector3 ToWorld(DVec p)
	{
		return new Vector3((float)(p.x * (double)unitsPerBlock), (float)(p.y * (double)unitsPerBlock), (float)(p.z * (double)unitsPerBlock));
	}
}
