using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.UI;

public class MinecraftPlayerStats : MonoBehaviour
{
	public enum Difficulty
	{
		Peaceful = 0,
		Easy = 1,
		Normal = 2,
		Hard = 3
	}

	public enum DamageKind
	{
		Generic = 0,
		Fall = 1,
		Drowning = 2,
		Starvation = 3,
		Fire = 4,
		Lava = 5,
		Freeze = 6,
		Void = 7,
		Suffocation = 8,
		Magic = 9,
		Wither = 10,
		Melee = 11,
		Projectile = 12,
		Explosion = 13,
		FireContact = 14
	}

	public float health = 20f;

	public float maxHealth = 20f;

	public int hunger = 20;

	public int maxHunger = 20;

	public float saturation = 5f;

	public float exhaustion;

	public Difficulty difficulty = Difficulty.Normal;

	public bool naturalRegeneration = true;

	public bool waterBreathing;

	public bool fireResistance;

	public bool holdAirOnly;

	[Range(0f, 30f)]
	public float armor;

	[Range(0f, 20f)]
	public float toughness;

	[Range(0f, 20f)]
	public float protection;

	public int resistanceLevel;

	public float absorption;

	public float oxygenBonus;

	public int air = 300;

	public int fireTicks;

	public int frozenTicks;

	public Canvas minecraftCanvas;

	public Image[] heartImages;

	public Image[] hungerImages;

	public Image[] heartBgImages;

	public Sprite heartFull;

	public Sprite heartHalf;

	public Sprite heartEmpty;

	public Sprite foodFull;

	public Sprite foodHalf;

	public Sprite foodEmpty;

	public Sprite heartFullBlink;

	public Sprite heartHalfBlink;

	public Sprite heartEmptyBlink;

	public AudioClip hurtSound;

	public float hurtTime;

	public float healthUpdateCounter;

	public int selectedSlot;

	public RectTransform hotbarSelectionRect;

	private MinecraftIntegrationManager integrationManager;

	private MinecraftPlayerController controller;

	private AudioSource audioSource;

	private bool isBlinking;

	private MinecraftPlayerEffects heartEffects;

	private readonly Dictionary<string, Sprite> heartVariants = new Dictionary<string, Sprite>();

	private int foodTimer;

	private int ticks;

	private int damageCooldown;

	private int nativeCatchProtectionTicks;

	private float lastDamage;

	private bool deathHandled;

	private Vector3 spawnPosition;

	private bool spawnCaptured;

	private string deathMessage = "You died!";

	public readonly MinecraftDeathTracker DeathTracker = new MinecraftDeathTracker();

	public readonly MinecraftDeathScreen DeathScreen = new MinecraftDeathScreen();

	private string lastClimbableLocation;

	public bool IsDead => health <= 0f;

	public bool IsHardcoreSpectating { get; private set; }

	public Sprite HeartBackgroundSprite => HeartSprite("container" + (MinecraftSessionOptions.IsHardcore ? "_hardcore" : "") + (isBlinking ? "_blinking" : ""), (isBlinking && heartEmptyBlink != null) ? heartEmptyBlink : heartEmpty);

	public Sprite HeartFullSprite => PlayerHeart(half: false);

	public Sprite HeartHalfSprite => PlayerHeart(half: true);

	public Sprite AbsorptionFullSprite => EffectHeart((HeartKind() == "withered") ? "withered" : "absorbing", half: false, blinking: false, heartFull);

	public Sprite AbsorptionHalfSprite => EffectHeart((HeartKind() == "withered") ? "withered" : "absorbing", half: true, blinking: false, heartHalf);

	public Vector3 OriginalSchoolSpawn { get; private set; }

	public Vector3 DefaultRespawnPoint => spawnPosition;

	public bool LastDamageUsedTotem { get; private set; }

	public bool LastDamageWasBlocked { get; private set; }

	public string DeathMessage => deathMessage;

	private bool Active
	{
		get
		{
			if (integrationManager != null)
			{
				return integrationManager.isMinecraftMode;
			}
			return false;
		}
	}

	private bool HudActive
	{
		get
		{
			if (Active)
			{
				if (integrationManager.GameController != null)
				{
					return !integrationManager.GameController.IsLearningActive;
				}
				return true;
			}
			return false;
		}
	}

	private bool Invulnerable
	{
		get
		{
			if (integrationManager != null)
			{
				if (!integrationManager.isCreative)
				{
					return integrationManager.isSpectator;
				}
				return true;
			}
			return false;
		}
	}

	private void OnDestroy()
	{
		foreach (Sprite value in heartVariants.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
	}

	private string HeartKind()
	{
		if (heartEffects == null)
		{
			heartEffects = GetComponent<MinecraftPlayerEffects>();
		}
		if (heartEffects != null && heartEffects.Has("poison"))
		{
			return "poisoned";
		}
		if (heartEffects != null && heartEffects.Has("wither"))
		{
			return "withered";
		}
		if (frozenTicks < 140)
		{
			return "";
		}
		return "frozen";
	}

	private Sprite PlayerHeart(bool half)
	{
		Sprite fallback = ((!half) ? ((isBlinking && heartFullBlink != null) ? heartFullBlink : heartFull) : ((isBlinking && heartHalfBlink != null) ? heartHalfBlink : heartHalf));
		return EffectHeart(HeartKind(), half, isBlinking, fallback);
	}

	private Sprite EffectHeart(string kind, bool half, bool blinking, Sprite fallback)
	{
		string text = ((kind.Length > 0) ? (kind + "_") : "") + (MinecraftSessionOptions.IsHardcore ? "hardcore_" : "") + (half ? "half" : "full") + (blinking ? "_blinking" : "");
		return HeartSprite(text, fallback);
	}

	private Sprite HeartSprite(string name, Sprite fallback)
	{
		if (heartVariants.TryGetValue(name, out var value))
		{
			if (!(value != null))
			{
				return fallback;
			}
			return value;
		}
		Texture2D texture2D = Resources.Load<Texture2D>("MinecraftHUD/Heart/" + name);
		if (texture2D != null)
		{
			texture2D.filterMode = FilterMode.Point;
			value = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), texture2D.width);
		}
		heartVariants[name] = value;
		if (!(value != null))
		{
			return fallback;
		}
		return value;
	}

	private void Awake()
	{
		integrationManager = GetComponent<MinecraftIntegrationManager>();
		controller = GetComponent<MinecraftPlayerController>();
		audioSource = GetComponent<AudioSource>();
		CharacterController component = GetComponent<CharacterController>();
		OriginalSchoolSpawn = base.transform.position;
		if (component != null)
		{
			OriginalSchoolSpawn += Vector3.up * (component.center.y - component.height * 0.5f) * base.transform.lossyScale.y;
		}
	}

	public void CaptureSpawn(Vector3 feet)
	{
		if (!spawnCaptured)
		{
			spawnPosition = feet;
			spawnCaptured = true;
		}
	}

	public void CaptureSchoolRespawn()
	{
		GameObject gameObject = ((integrationManager.GameController != null) ? integrationManager.GameController.baldiTutor : null);
		if (gameObject == null)
		{
			CaptureSpawn(OriginalSchoolSpawn);
			return;
		}
		Vector3 position = gameObject.transform.position;
		foreach (RaycastHit item in from h in Physics.RaycastAll(position + Vector3.up, Vector3.down, 6f, -1, QueryTriggerInteraction.Ignore)
			orderby h.distance
			select h)
		{
			if (!(item.normal.y < 0.5f) && !item.collider.transform.IsChildOf(gameObject.transform) && !(item.collider.GetComponentInParent<PlayerScript>() != null))
			{
				position.y = item.point.y;
				break;
			}
		}
		spawnPosition = position;
		spawnCaptured = true;
	}

	public Vector3 ResolveRespawnPosition()
	{
		if (TryResolveRespawnPosition(out var position))
		{
			return position;
		}
		throw new InvalidOperationException("No supported, clear respawn position remains inside the school.");
	}

	public bool TryResolveRespawnPosition(out Vector3 position)
	{
		position = spawnPosition;
		if (controller == null || controller.World == null)
		{
			return false;
		}
		controller.RefreshWorld();
		float size = controller.unitsPerBlock;
		List<DBox> shapes = new List<DBox>();
		List<Bounds> floors = new List<Bounds>();
		MeshCollider[] array = UnityEngine.Object.FindObjectsOfType<MeshCollider>(includeInactive: true);
		foreach (MeshCollider meshCollider in array)
		{
			if (meshCollider.gameObject.activeInHierarchy && string.Equals(meshCollider.name, "Floor", StringComparison.OrdinalIgnoreCase) && !(meshCollider.sharedMesh == null))
			{
				Mesh sharedMesh = meshCollider.sharedMesh;
				Bounds item = new Bounds(meshCollider.transform.TransformPoint(sharedMesh.vertices[0]), Vector3.zero);
				Vector3[] vertices = sharedMesh.vertices;
				foreach (Vector3 position2 in vertices)
				{
					item.Encapsulate(meshCollider.transform.TransformPoint(position2));
				}
				if (item.size.y < 0.01f && Mathf.Abs(item.center.y - spawnPosition.y) < size)
				{
					floors.Add(item);
				}
			}
		}
		for (int k = 0; k <= 8; k++)
		{
			for (int l = -k; l <= k; l++)
			{
				for (int m = -k; m <= k; m++)
				{
					if (Mathf.Max(Mathf.Abs(l), Mathf.Abs(m)) == k && Probe(spawnPosition + new Vector3((float)l * size, 0f, (float)m * size), out position))
					{
						return true;
					}
				}
			}
		}
		int num = 0;
		Vector3 origin = spawnPosition;
		foreach (Bounds item2 in floors.OrderBy((Bounds f) => (f.center - origin).sqrMagnitude))
		{
			for (float num2 = item2.min.x + size * 0.5f; num2 < item2.max.x; num2 += size)
			{
				for (float num3 = item2.min.z + size * 0.5f; num3 < item2.max.z; num3 += size)
				{
					if (++num > 8192)
					{
						return false;
					}
					if (Probe(new Vector3(num2, item2.center.y, num3), out position))
					{
						return true;
					}
				}
			}
		}
		return false;
		bool Probe(Vector3 candidate, out Vector3 found)
		{
			found = default;
			for (int n = 0; n < 4; n++)
			{
				float px = candidate.x + (((n & 1) == 0) ? (-0.3f) : 0.3f) * size;
				float pz = candidate.z + (((n & 2) == 0) ? (-0.3f) : 0.3f) * size;
				if (!floors.Any((Bounds f) => px >= f.min.x - 0.001f && px <= f.max.x + 0.001f && pz >= f.min.z - 0.001f && pz <= f.max.z + 0.001f))
				{
					return false;
				}
			}
			foreach (RaycastHit item3 in from h in Physics.RaycastAll(candidate + Vector3.up * size, Vector3.down, size * 3f, -1, QueryTriggerInteraction.Ignore)
				orderby h.distance
				select h)
			{
				if (!(item3.normal.y < 0.5f) && !controller.IsSelf(item3.collider) && !(item3.collider.GetComponentInParent<MinecraftNpcHealth>() != null))
				{
					candidate.y = item3.point.y;
					DVec dVec = controller.ToBlocks(candidate);
					DBox body = new DBox(dVec + new DVec(-0.3, 0.0, -0.3), dVec + new DVec(0.3, 1.8, 0.3)).Deflate(1E-06);
					shapes.Clear();
					controller.World.GetShapes(body, shapes);
					if (!shapes.Any((DBox s) => body.Intersects(s)))
					{
						Bounds worldBody = new Bounds(candidate + Vector3.up * 0.9f * size, new Vector3(0.6f, 1.8f, 0.6f) * size);
						if (!MinecraftEnvironmentVolume.Active.Any((MinecraftEnvironmentVolume v) => v != null && v.Volume != null && v.Volume.enabled && v.gameObject.activeInHierarchy && (v.kind == MinecraftEnvironmentVolume.Kind.Water || v.kind == MinecraftEnvironmentVolume.Kind.Lava || v.kind == MinecraftEnvironmentVolume.Kind.Fire || v.kind == MinecraftEnvironmentVolume.Kind.PowderSnow || v.kind == MinecraftEnvironmentVolume.Kind.BubbleUp || v.kind == MinecraftEnvironmentVolume.Kind.BubbleDown) && v.Volume.bounds.Intersects(worldBody)))
						{
							MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>()?.BlockAt(MinecraftBlockWorld.WorldCell(candidate - Vector3.up * 0.01f));
							if (!(minecraftPlacedBlock != null) || (!(minecraftPlacedBlock.blockId == "minecraft:magma_block") && !(minecraftPlacedBlock.blockId == "minecraft:cactus") && !(minecraftPlacedBlock.blockId == "minecraft:campfire") && !(minecraftPlacedBlock.blockId == "minecraft:soul_campfire")))
							{
								found = candidate;
								return true;
							}
						}
					}
				}
			}
			return false;
		}
	}

	private void Update()
	{
		if (minecraftCanvas != null && minecraftCanvas.gameObject.activeSelf != HudActive)
		{
			minecraftCanvas.gameObject.SetActive(HudActive);
		}
		if (Active && !integrationManager.WorldPaused)
		{
			if (IsDead)
			{
				DeathScreen.Advance(Time.deltaTime);
			}
			CaptureSpawn(base.transform.position);
			MinecraftInventory component = GetComponent<MinecraftInventory>();
			if (component != null)
			{
				selectedSlot = component.selected;
			}
			UpdateHotbarUI();
		}
	}

	public void SimulateTick()
	{
		if (!Active || IsDead)
		{
			return;
		}
		ticks++;
		DeathTracker.Tick(ticks);
		if (damageCooldown > 0)
		{
			damageCooldown--;
		}
		if (nativeCatchProtectionTicks > 0)
		{
			nativeCatchProtectionTicks--;
		}
		hurtTime = Mathf.Max(0f, hurtTime - 0.05f);
		healthUpdateCounter = Mathf.Max(0f, healthUpdateCounter - 0.05f);
		isBlinking = healthUpdateCounter > 0f && ticks / 3 % 2 == 0;
		if (base.transform.position.y < -192f * controller.unitsPerBlock && ticks % 10 == 0)
		{
			Damage(4f, DamageKind.Void);
		}
		if (Invulnerable)
		{
			air = Mathf.Min(air + 4, 300);
			fireTicks = (frozenTicks = 0);
			UpdateUI();
			return;
		}
		if (controller.HeadObstructed)
		{
			Damage(1f, DamageKind.Suffocation);
		}
		if (exhaustion > 4f)
		{
			exhaustion -= 4f;
			if (saturation > 0f)
			{
				saturation = Mathf.Max(saturation - 1f, 0f);
			}
			else if (difficulty != Difficulty.Peaceful)
			{
				hunger = Mathf.Max(0, hunger - 1);
			}
		}
		bool flag = naturalRegeneration && MinecraftCommandRules.GetBool("natural_health_regeneration");
		if (flag && saturation > 0f && health < maxHealth && hunger >= 20)
		{
			if (++foodTimer >= 10)
			{
				float num = Mathf.Min(saturation, 6f);
				Heal(num / 6f);
				AddExhaustion(num);
				foodTimer = 0;
			}
		}
		else if (flag && hunger >= 18 && health < maxHealth)
		{
			if (++foodTimer >= 80)
			{
				Heal(1f);
				AddExhaustion(6f);
				foodTimer = 0;
			}
		}
		else if (hunger <= 0)
		{
			if (++foodTimer >= 80)
			{
				if (health > 10f || difficulty == Difficulty.Hard || (health > 1f && difficulty == Difficulty.Normal))
				{
					Damage(1f, DamageKind.Starvation);
				}
				foodTimer = 0;
			}
		}
		else
		{
			foodTimer = 0;
		}
		if ((difficulty == Difficulty.Peaceful) & flag)
		{
			if (ticks % 10 == 0)
			{
				hunger = Mathf.Min(20, hunger + 1);
			}
			if (ticks % 20 == 0)
			{
				Heal(1f);
				saturation = Mathf.Min(20f, saturation + 1f);
			}
		}
		bool flag2 = GetComponent<MinecraftFluids>() != null && GetComponent<MinecraftFluids>().EyesInBubbleColumn;
		if (controller.HeadUnderwater && !waterBreathing && !flag2)
		{
			if (oxygenBonus <= 0f || (double)UnityEngine.Random.value < 1.0 / (double)(oxygenBonus + 1f))
			{
				air--;
			}
			if (air <= -20)
			{
				air = 0;
				Damage(2f, DamageKind.Drowning);
			}
		}
		else if (flag2 || !controller.HeadUnderwater || !holdAirOnly)
		{
			air = Mathf.Min(air + 4, 300);
		}
		if (controller.InPowderSnow && fireTicks > 0)
		{
			GetComponent<MinecraftBlockWorld>()?.MeltPowderSnow(controller.Simulation.Bounds);
		}
		if (controller.InPowderSnow || controller.HeadUnderwater || (controller.Simulation != null && controller.Simulation.environment.fluid == FluidKind.Water))
		{
			fireTicks = 0;
		}
		if (controller.InLava)
		{
			Ignite(300);
			Damage(4f, DamageKind.Lava);
		}
		else if (controller.InFire)
		{
			Ignite(160);
			Damage(1f, DamageKind.FireContact);
		}
		if (fireTicks > 0)
		{
			if (fireTicks % 20 == 0)
			{
				Damage(1f, DamageKind.Fire);
			}
			fireTicks--;
		}
		bool flag3 = true;
		MinecraftInventory component = GetComponent<MinecraftInventory>();
		for (int i = 36; i < 40; i++)
		{
			if (component.GetSlot(i).id.StartsWith("minecraft:leather_", StringComparison.Ordinal))
			{
				flag3 = false;
				break;
			}
		}
		frozenTicks = ((controller.InPowderSnow & flag3) ? Mathf.Min(140, frozenTicks + 1) : Mathf.Max(0, frozenTicks - 2));
		if (flag3 && frozenTicks == 140 && ticks % 40 == 0)
		{
			Damage(1f, DamageKind.Freeze);
		}
		UpdateUI();
	}

	public void TakeDamage(int amount)
	{
		Damage(amount);
	}

	public void Ignite(int durationTicks)
	{
		MinecraftInventory component = GetComponent<MinecraftInventory>();
		double num = 1.0;
		if (component != null)
		{
			for (int i = 36; i < 40; i++)
			{
				int enchantment = component.GetSlot(i).GetEnchantment("fire_protection");
				if (enchantment > 0)
				{
					float num2 = -0.15f + -0.15f * (float)(enchantment - 1);
					num += (double)num2;
				}
			}
		}
		fireTicks = Mathf.Max(fireTicks, (int)Math.Ceiling((double)durationTicks * Math.Max(0.0, num)));
	}

	public bool Damage(float amount, DamageKind kind = DamageKind.Generic)
	{
		return DamageByType(amount, MinecraftDamageTypes.ForKind(kind));
	}

	public bool DamageByType(float amount, string type, Vector3? sourcePosition = null, bool livingNonPlayerSource = false, float disableBlockingSeconds = 0f, bool suppressKnockback = false, bool bypassShield = false)
	{
		MinecraftDeathMessageContext.Source source = MinecraftDeathMessageContext.Consume(type);
		LastDamageUsedTotem = false;
		LastDamageWasBlocked = false;
		MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(type);
		if (definition == null || !Active || IsDead || amount <= 0f || (Invulnerable && !definition.Has("bypasses_invulnerability")) || (fireResistance && definition.Has("is_fire")))
		{
			return false;
		}
		if ((definition.Has("is_fall") && !MinecraftCommandRules.GetBool("fall_damage")) || (definition.Has("is_drowning") && !MinecraftCommandRules.GetBool("drowning_damage")) || (definition.Has("is_freezing") && !MinecraftCommandRules.GetBool("freeze_damage")) || (definition.Has("is_fire") && !MinecraftCommandRules.GetBool("fire_damage")))
		{
			return false;
		}
		GetComponent<MinecraftEntityWorld>()?.ReleaseShoulderParrots();
		if (definition.scaling == "always" || ((definition.scaling == "when_caused_by_living_non_player") & livingNonPlayerSource))
		{
			if (difficulty == Difficulty.Peaceful)
			{
				return false;
			}
			if (difficulty == Difficulty.Easy)
			{
				amount = Mathf.Min(amount / 2f + 1f, amount);
			}
			if (difficulty == Difficulty.Hard)
			{
				amount = amount * 3f / 2f;
			}
		}
		bool flag = (LastDamageWasBlocked = !bypassShield && amount > 0f && sourcePosition.HasValue && !definition.Has("bypasses_shield") && GetComponent<MinecraftCombat>() != null && GetComponent<MinecraftCombat>().TryBlock(amount, sourcePosition.Value, disableBlockingSeconds));
		if (flag)
		{
			amount = 0f;
		}
		MinecraftInventory component = GetComponent<MinecraftInventory>();
		MinecraftEquipment component2 = GetComponent<MinecraftEquipment>();
		if (definition.Has("damages_helmet") && component != null && !component.GetSlot(39).IsEmpty)
		{
			MinecraftItemStack slot = component.GetSlot(39);
			if (amount > 0f && slot.Definition.equipmentSlot == 39)
			{
				component.DamageSlot(39, Mathf.Max(1, Mathf.FloorToInt(amount / 4f)));
			}
			amount *= 0.75f;
		}
		if (float.IsNaN(amount) || float.IsInfinity(amount))
		{
			amount = float.MaxValue;
		}
		float num = amount;
		bool flag3 = true;
		if (damageCooldown > 10 && !definition.Has("bypasses_cooldown"))
		{
			if (num <= lastDamage)
			{
				return false;
			}
			amount -= lastDamage;
			lastDamage = num;
			flag3 = false;
		}
		else
		{
			lastDamage = num;
			damageCooldown = 20;
			hurtTime = 0.5f;
			healthUpdateCounter = 1f;
		}
		if (!definition.Has("bypasses_armor"))
		{
			component2?.HurtArmor(amount, definition.Has("is_fire") ? DamageKind.FireContact : DamageKind.Melee);
			component2?.Apply();
			amount = MinecraftCombatRules.ArmorReduction(amount, armor, toughness);
		}
		if (!definition.Has("bypasses_effects"))
		{
			if (!definition.Has("bypasses_resistance"))
			{
				amount = MinecraftCombatRules.ResistanceReduction(amount, resistanceLevel);
			}
			if (!definition.Has("bypasses_enchantments") && !definition.Has("bypasses_invulnerability"))
			{
				float num2 = protection;
				if (component != null)
				{
					num2 += (float)component.GetArmorEnchantment("protection");
					if (definition.Has("is_fall"))
					{
						num2 += (float)(component.GetArmorEnchantment("feather_falling") * 3);
					}
					if (definition.Has("is_fire"))
					{
						num2 += (float)(component.GetArmorEnchantment("fire_protection") * 2);
					}
					if (definition.Has("is_projectile"))
					{
						num2 += (float)(component.GetArmorEnchantment("projectile_protection") * 2);
					}
					if (definition.Has("is_explosion"))
					{
						num2 += (float)(component.GetArmorEnchantment("blast_protection") * 2);
					}
				}
				float num3 = 1f - Mathf.Clamp(num2, 0f, 20f) / 25f;
				amount *= num3;
			}
		}
		float num4 = Mathf.Min(absorption, amount);
		absorption -= num4;
		amount -= num4;
		health = Mathf.Max(0f, health - amount);
		if (!flag && amount + num4 > 0f)
		{
			float fallDistance = ((controller.Simulation != null) ? Mathf.Max((float)controller.Simulation.fallDistance, controller.Simulation.landingFallDistanceThisTick) : 0f);
			string fallLocation = ((controller.Simulation != null && controller.Simulation.environment.fluid == FluidKind.Water) ? "water" : lastClimbableLocation);
			DeathTracker.Accept(source, definition, amount, fallDistance, fallLocation, ticks, !IsDead);
		}
		if (amount > 0f)
		{
			AddExhaustion(definition.exhaustion);
		}
		if (flag3 && !flag && !suppressKnockback && !definition.Has("no_knockback") && sourcePosition.HasValue && controller.Simulation != null)
		{
			Vector3 vector = sourcePosition.Value - base.transform.position;
			controller.Simulation.Knockback(0.4, vector.x, vector.z);
		}
		if (IsDead)
		{
			if (!definition.Has("bypasses_invulnerability") && component2 != null && component2.TryTotem())
			{
				LastDamageUsedTotem = true;
				deathHandled = false;
				UpdateUI();
				return true;
			}
			deathMessage = DeathTracker.Message((MinecraftChatSystem.Instance != null) ? MinecraftChatSystem.Instance.playerName : "Player");
			MinecraftChatSystem.Instance?.CloseChat();
			MinecraftAudio.PlayAt("entity.player.death", base.transform.position);
			HandleDeath();
		}
		else if (flag3 && !flag)
		{
			MinecraftAudio.PlayAt("entity.player.hurt", base.transform.position);
		}
		UpdateUI();
		return !flag;
	}

	public void RecoverFromBaldiCatch()
	{
		if (Active && !IsDead)
		{
			deathHandled = false;
			nativeCatchProtectionTicks = 20;
			if (integrationManager.BaldiPlayer != null)
			{
				integrationManager.BaldiPlayer.gameOver = false;
				integrationManager.BaldiPlayer.DeactivateJumpRope();
			}
			GetComponent<MinecraftItemUse>()?.Cancel();
			GetComponent<MinecraftCombat>()?.ReleaseUse();
			if (controller.Simulation != null)
			{
				controller.Simulation.fallDistance = 0.0;
				controller.Simulation.sprinting = false;
			}
			integrationManager.minecraftCamera.GetComponent<MinecraftCamera>()?.SnapToTarget();
			UpdateUI();
		}
	}

	public bool TryProtectNativeBaldiCatch()
	{
		if (!Active || Invulnerable)
		{
			return false;
		}
		if (nativeCatchProtectionTicks > 0)
		{
			return true;
		}
		MinecraftEquipment component = GetComponent<MinecraftEquipment>();
		if (component == null || !component.TryTotem())
		{
			return false;
		}
		LastDamageUsedTotem = true;
		RecoverFromBaldiCatch();
		return true;
	}

	public void Heal(float amount)
	{
		if (amount > 0f && !IsDead)
		{
			health = Mathf.Min(maxHealth, health + amount);
		}
		UpdateUI();
	}

	public void AddHunger(int amount, float sat)
	{
		hunger = Mathf.Clamp(hunger + amount, 0, maxHunger);
		saturation = Mathf.Clamp(saturation + sat, 0f, hunger);
		UpdateUI();
	}

	public void AddExhaustion(float amount)
	{
		if (Active && !Invulnerable && !(amount <= 0f))
		{
			exhaustion = Mathf.Min(exhaustion + amount, 40f);
		}
	}

	public void Respawn()
	{
		if (MinecraftSessionOptions.IsHardcore)
		{
			return;
		}
		integrationManager?.ConsumeGuiCloseInput();
		if (!TryResolveRespawnPosition(out var position))
		{
			MinecraftChatSystem.Instance?.AddMessage("No safe respawn space remains inside the school.");
			return;
		}
		deathHandled = false;
		DeathTracker.Clear();
		MinecraftDeathMessageContext.Clear();
		lastClimbableLocation = null;
		if (!MinecraftCommandRules.GetBool("keep_inventory") && !integrationManager.isSpectator)
		{
			GetComponent<MinecraftExperience>()?.ResetScore();
		}
		GetComponent<MinecraftPlayerEffects>()?.Clear();
		health = maxHealth;
		hunger = maxHunger;
		saturation = 5f;
		exhaustion = 0f;
		absorption = 0f;
		air = 300;
		fireTicks = (frozenTicks = (foodTimer = (damageCooldown = 0)));
		hurtTime = (healthUpdateCounter = 0f);
		if (controller.Simulation != null)
		{
			controller.Simulation.flying = (controller.Simulation.gliding = (controller.Simulation.sprinting = false));
		}
		GetComponent<MinecraftCushions>()?.Dismount();
		GetComponent<MinecraftBoats>()?.Dismount();
		GetComponent<MinecraftRails>()?.Dismount();
		GetComponent<MinecraftEntityWorld>()?.DismountHappyGhast();
		GetComponent<MinecraftEntityWorld>()?.DismountLlama();
		GetComponent<MinecraftEntityWorld>()?.DismountAnimal();
		controller.Teleport(position);
		integrationManager.GameController?.LockMouse();
		UpdateUI();
	}

	public void SpectateHardcore()
	{
		if (MinecraftSessionOptions.IsHardcore && IsDead && !(integrationManager == null))
		{
			integrationManager.ConsumeGuiCloseInput();
			IsHardcoreSpectating = true;
			integrationManager.SetGameMode("spectator");
			deathHandled = false;
			health = maxHealth;
			air = 300;
			absorption = 0f;
			fireTicks = (frozenTicks = (foodTimer = (damageCooldown = 0)));
			hurtTime = (healthUpdateCounter = 0f);
			DeathTracker.Clear();
			MinecraftDeathMessageContext.Clear();
			GetComponent<MinecraftPlayerEffects>()?.Clear();
			if (integrationManager.BaldiPlayer != null)
			{
				integrationManager.BaldiPlayer.gameOver = false;
			}
			if (controller.Simulation != null)
			{
				controller.Simulation.fallDistance = 0.0;
			}
			integrationManager.GameController?.LockMouse();
			UpdateUI();
		}
	}

	private void HandleDeath()
	{
		if (deathHandled)
		{
			return;
		}
		deathHandled = true;
		GetComponent<MinecraftCushions>()?.Dismount();
		GetComponent<MinecraftBoats>()?.Dismount();
		GetComponent<MinecraftRails>()?.Dismount();
		GetComponent<MinecraftEntityWorld>()?.DismountHappyGhast();
		GetComponent<MinecraftEntityWorld>()?.DismountLlama();
		GetComponent<MinecraftEntityWorld>()?.DismountAnimal();
		DeathScreen.Begin(deathMessage, (GetComponent<MinecraftExperience>() != null) ? GetComponent<MinecraftExperience>().Score : 0);
		GetComponent<MinecraftInventory>()?.Close();
		GetComponent<MinecraftItemUse>()?.Cancel();
		if (!MinecraftCommandRules.GetBool("keep_inventory"))
		{
			GetComponent<MinecraftInventory>()?.DropAllOnDeath();
			MinecraftExperience component = GetComponent<MinecraftExperience>();
			if (component != null)
			{
				GetComponent<MinecraftCombat>()?.SpawnExperience(base.transform.position, (int)Math.Min((long)component.Level * 7L, 100L));
			}
			GetComponent<MinecraftExperience>()?.Clear();
		}
		GetComponent<MinecraftPlayerEffects>()?.Clear();
		integrationManager.GameController?.UnlockMouse();
		if (MinecraftCommandRules.GetBool("show_death_messages"))
		{
			MinecraftChatSystem.Instance?.AddMessage(deathMessage);
		}
		if (!MinecraftSessionOptions.IsHardcore && MinecraftCommandRules.GetBool("immediate_respawn"))
		{
			Respawn();
		}
	}

	private void OnGUI()
	{
		if (HudActive && IsDead)
		{
			DeathScreen.Draw(this);
		}
	}

	public void TrackFallLocation()
	{
		if (controller.Simulation != null)
		{
			MinecraftPhysics simulation = controller.Simulation;
			if (simulation.environment.climbable)
			{
				MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>()?.BlockAt(MinecraftBlockWorld.WorldCell(base.transform.position + Vector3.up * 0.1f));
				string text = ((minecraftPlacedBlock != null) ? minecraftPlacedBlock.blockId : "");
				lastClimbableLocation = ((text == "minecraft:vine") ? "vines" : (text.Contains("weeping_vines") ? "weeping_vines" : (text.Contains("twisting_vines") ? "twisting_vines" : ((text == "minecraft:scaffolding") ? "scaffolding" : ((text == "minecraft:ladder" || text.EndsWith("_trapdoor")) ? "ladder" : "other_climbable")))));
			}
			else if (simulation.onGround)
			{
				lastClimbableLocation = null;
			}
		}
	}

	public void UpdateUI()
	{
		if (integrationManager == null)
		{
			integrationManager = GetComponent<MinecraftIntegrationManager>();
		}
		if (minecraftCanvas != null)
		{
			minecraftCanvas.gameObject.SetActive(HudActive);
		}
		if (heartImages == null || heartImages.Length != 10 || hungerImages == null || hungerImages.Length != 10)
		{
			return;
		}
		bool flag = integrationManager != null && (integrationManager.isCreative || integrationManager.isSpectator);
		if (minecraftCanvas != null)
		{
			Transform transform = minecraftCanvas.transform.Find("HealthBar");
			if (transform != null)
			{
				transform.gameObject.SetActive(!flag);
			}
			else if (heartImages != null && heartImages.Length != 0 && heartImages[0] != null && heartImages[0].transform.parent != minecraftCanvas.transform)
			{
				heartImages[0].transform.parent.gameObject.SetActive(!flag);
			}
			Transform transform2 = minecraftCanvas.transform.Find("HungerBar");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(!flag);
			}
			else if (hungerImages != null && hungerImages.Length != 0 && hungerImages[0] != null && hungerImages[0].transform.parent != minecraftCanvas.transform)
			{
				hungerImages[0].transform.parent.gameObject.SetActive(!flag);
			}
		}
		Sprite heartFullSprite = HeartFullSprite;
		Sprite heartHalfSprite = HeartHalfSprite;
		Sprite heartBackgroundSprite = HeartBackgroundSprite;
		for (int i = 0; i < 10; i++)
		{
			if (flag)
			{
				if (heartBgImages != null && i < heartBgImages.Length && heartBgImages[i] != null)
				{
					heartBgImages[i].enabled = false;
				}
				if (heartImages != null && i < heartImages.Length && heartImages[i] != null)
				{
					heartImages[i].enabled = false;
				}
				continue;
			}
			if (heartBgImages != null && i < heartBgImages.Length && heartBgImages[i] != null)
			{
				heartBgImages[i].enabled = true;
				heartBgImages[i].sprite = heartBackgroundSprite;
			}
			int num = (i + 1) * 2;
			if (Mathf.CeilToInt(health) >= num)
			{
				heartImages[i].enabled = true;
				heartImages[i].sprite = heartFullSprite;
			}
			else if (Mathf.CeilToInt(health) == num - 1)
			{
				heartImages[i].enabled = true;
				heartImages[i].sprite = heartHalfSprite;
			}
			else
			{
				heartImages[i].enabled = false;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			if (flag)
			{
				hungerImages[j].enabled = false;
				continue;
			}
			int num2 = (j + 1) * 2;
			if (hunger >= num2)
			{
				hungerImages[j].enabled = true;
				hungerImages[j].sprite = foodFull;
			}
			else if (hunger == num2 - 1)
			{
				hungerImages[j].enabled = true;
				hungerImages[j].sprite = foodHalf;
			}
			else
			{
				hungerImages[j].enabled = false;
			}
		}
	}

	public void UpdateHotbarUI()
	{
		if (hotbarSelectionRect != null)
		{
			float x = -320f + (float)selectedSlot * 80f;
			hotbarSelectionRect.anchoredPosition = new Vector2(x, hotbarSelectionRect.anchoredPosition.y);
		}
	}
}
