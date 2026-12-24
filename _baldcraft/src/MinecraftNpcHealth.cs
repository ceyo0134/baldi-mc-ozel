using System;
using System.Collections.Generic;
using System.Reflection;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.AI;

public class MinecraftNpcHealth : MonoBehaviour
{
	private sealed class FieldState
	{
		public MonoBehaviour target;

		public FieldInfo field;

		public object value;
	}

	private struct ChildState
	{
		public Transform target;

		public Vector3 position;

		public Vector3 scale;

		public Quaternion rotation;

		public bool active;
	}

	private struct AudioState
	{
		public AudioSource source;

		public AudioClip clip;

		public float time;

		public float pitch;

		public bool playing;

		public bool loop;
	}

	private sealed class Effect
	{
		public int ticks;

		public int amplifier;

		public Effect hidden;

		public Effect Clone()
		{
			return new Effect
			{
				ticks = ticks,
				amplifier = amplifier,
				hidden = ((hidden != null) ? hidden.Clone() : null)
			};
		}
	}

	private struct UniverseMotion
	{
		public bool saved;

		public bool moving;

		public bool bodyReady;

		public bool resync;

		public int delay;

		public DVec velocity;

		public DVec position;

		public DBox box;

		public Vector3 lastPosition;

		public float floor;

		public float feet;

		public float baseAgentSpeed;

		public Bounds fallback;

		public bool hasFallback;

		public bool updateAgentPosition;
	}

	private static readonly List<MinecraftNpcHealth> all = new List<MinecraftNpcHealth>();

	private string defaultDisplayName;

	public bool IsRuntimeSpawned;

	private bool mounted;

	public float armor;

	public float toughness;

	public float knockbackResistance;

	public float attackDamage;

	public bool undead;

	public bool arthropod;

	public bool aquatic;

	public bool naturallyHostile;

	public int experienceReward;

	public bool ExperienceConsumed;

	private readonly Dictionary<Behaviour, bool> behaviours = new Dictionary<Behaviour, bool>();

	private readonly Dictionary<Collider, bool> colliders = new Dictionary<Collider, bool>();

	private readonly Dictionary<Renderer, bool> renderers = new Dictionary<Renderer, bool>();

	private readonly Dictionary<Renderer, Color> untintedColors = new Dictionary<Renderer, Color>();

	private readonly Dictionary<SpriteRenderer, Sprite> originalSprites = new Dictionary<SpriteRenderer, Sprite>();

	private static readonly int ColorProperty = Shader.PropertyToID("_Color");

	private readonly List<FieldState> originalFields = new List<FieldState>();

	private readonly List<ChildState> originalChildren = new List<ChildState>();

	private readonly List<AudioState> originalAudio = new List<AudioState>();

	private readonly List<DBox> shapes = new List<DBox>();

	private MaterialPropertyBlock flashBlock;

	private readonly Dictionary<string, Effect> effects = new Dictionary<string, Effect>();

	private readonly List<string> expired = new List<string>();

	private NavMeshAgent agent;

	private bool inMode;

	private bool captured;

	private bool originalActive;

	private bool agentUpdatePosition;

	private bool knockbackMoving;

	private bool leashMotion;

	private bool wasInvisible;

	private Vector3 originalPosition;

	private Quaternion originalRotation;

	private float baseMaximum;

	private float absorption;

	private float lastDamage;

	private float originalAgentSpeed;

	private int damageCooldown;

	private int fireTicks;

	private int deathTicks;

	private int contactCooldown;

	private int angryTicks;

	private int recentPlayerHit;

	private int effectTick;

	private DVec velocity;

	private DVec knockbackPosition;

	private DBox knockbackBox;

	private Vector3 lastKnockbackPosition;

	private Bounds fallbackBodyLocal;

	private bool hasFallbackBody;

	private bool knockbackBodyReady;

	private bool agentResyncPending;

	private int agentResyncDelay;

	private float floorY;

	private float feetOffset;

	private MinecraftCombat owner;

	private bool agentHadPath;

	private bool agentWasStopped;

	private Vector3 agentDestination;

	private UniverseMotion universeMotion;

	private bool powderSpeedApplied;

	private float powderBaseSpeed;

	private float powderLastSpeed;

	private MinecraftEntityWorld.Actor powderActor;

	private MinecraftPlayerController snowMotor;

	private MinecraftBlockWorld snowWorld;

	public static IReadOnlyList<MinecraftNpcHealth> All => all;

	public string DisplayName { get; private set; }

	public string CustomName { get; private set; }

	public bool CustomNameVisible { get; private set; }

	public bool PersistenceRequired { get; set; }

	public bool CommandInvulnerable { get; set; }

	public string EntityId { get; private set; }

	public string TypeId { get; private set; }

	public float Health { get; private set; }

	public float MaxHealth { get; private set; }

	public bool IsDead => Health <= 0f;

	public bool IsMounted
	{
		get
		{
			return mounted;
		}
		set
		{
			mounted = value;
			knockbackMoving = false;
			leashMotion = false;
			velocity = default(DVec);
			agentResyncPending = false;
		}
	}

	public bool PhysicsOwnsMotion
	{
		get
		{
			if (!knockbackMoving)
			{
				return IsMounted;
			}
			return true;
		}
	}

	public bool IsSchoolNpc
	{
		get
		{
			if (EntityId != null)
			{
				return EntityId.StartsWith("school:", StringComparison.Ordinal);
			}
			return false;
		}
	}

	public bool IsAvailable
	{
		get
		{
			if (inMode && base.gameObject.activeInHierarchy)
			{
				return !IsDead;
			}
			return false;
		}
	}

	public bool RecentlyHitByPlayer => recentPlayerHit > 0;

	public int HurtTicks { get; private set; }

	public bool LastHitWasFullDamage { get; private set; }

	public string LastDamageType { get; private set; }

	public int DamageRevision { get; private set; }

	public int LastDamageAge { get; private set; } = 41;


	public Vector3? LastDamageSourcePosition { get; private set; }

	public bool IsBurning => fireTicks > 0;

	public Vector3 FeetPosition
	{
		get
		{
			MinecraftNativeNpcClone minecraftNativeNpcClone = (IsRuntimeSpawned ? GetComponent<MinecraftNativeNpcClone>() : null);
			if (minecraftNativeNpcClone != null)
			{
				return minecraftNativeNpcClone.FeetPosition;
			}
			Vector3 position = base.transform.position;
			position.y = (IsDead ? (position.y - feetOffset) : BodyBounds.min.y);
			return position;
		}
	}

	public Bounds HitBounds
	{
		get
		{
			if (EntityId == "minecraft:ender_dragon" && owner != null)
			{
				return owner.GetComponent<MinecraftEntityWorld>().DragonBounds(this);
			}
			Bounds bodyBounds = BodyBounds;
			foreach (KeyValuePair<Renderer, bool> renderer in renderers)
			{
				Renderer key = renderer.Key;
				if (!(key == null) && key.gameObject.activeInHierarchy && (key.enabled || (wasInvisible && renderer.Value)))
				{
					bodyBounds.Encapsulate(TransformBounds(key.transform, key.localBounds));
				}
			}
			return bodyBounds;
		}
	}

	public Bounds BodyBounds
	{
		get
		{
			bool flag = false;
			Bounds result = new Bounds(base.transform.position, Vector3.zero);
			foreach (KeyValuePair<Collider, bool> collider in colliders)
			{
				Collider key = collider.Key;
				if (!(key == null) && key.enabled && key.gameObject.activeInHierarchy)
				{
					Bounds bounds = ColliderBounds(key);
					if (!flag)
					{
						result = bounds;
						flag = true;
					}
					else
					{
						result.Encapsulate(bounds);
					}
				}
			}
			if (!flag && hasFallbackBody)
			{
				return TransformBounds(base.transform, fallbackBodyLocal);
			}
			if (!flag)
			{
				foreach (KeyValuePair<Renderer, bool> renderer in renderers)
				{
					Renderer key2 = renderer.Key;
					if (!(key2 == null) && key2.enabled && key2.gameObject.activeInHierarchy)
					{
						Bounds bounds2 = TransformBounds(key2.transform, key2.localBounds);
						if (!flag)
						{
							result = bounds2;
							flag = true;
						}
						else
						{
							result.Encapsulate(bounds2);
						}
					}
				}
			}
			if (!flag)
			{
				return new Bounds(base.transform.position + Vector3.up * 2.7f, new Vector3(1.8f, 5.4f, 1.8f));
			}
			return result;
		}
	}

	private bool FireImmune
	{
		get
		{
			if (!MinecraftEntityWorld.IsFireImmune(EntityId))
			{
				if (owner != null)
				{
					return owner.GetComponent<MinecraftEntityWorld>()?.CreakingFireImmune(this) ?? false;
				}
				return false;
			}
			return true;
		}
	}

	public DVec LeashMotionVelocity
	{
		get
		{
			if (knockbackMoving)
			{
				return velocity;
			}
			if (agent != null && agent.enabled && agent.isOnNavMesh && owner != null)
			{
				Vector3 vector = agent.velocity * (0.05f / owner.GetComponent<MinecraftPlayerController>().unitsPerBlock);
				return new DVec(vector.x, vector.y, vector.z);
			}
			return default(DVec);
		}
	}

	public int FrozenTicks { get; private set; }

	public bool InPowderSnow { get; private set; }

	public bool SnowFeetInside { get; private set; }

	public bool CanWalkOnPowderSnow { get; private set; }

	public float FrostSpeedPenalty => 0.05f * Mathf.Clamp01((float)FrozenTicks / 140f);

	internal void SetBsodaHorizontalMotion(DVec motion)
	{
		if (knockbackMoving)
		{
			velocity.x = motion.x;
			velocity.z = motion.z;
			knockbackBodyReady = false;
		}
	}

	public void SetCommandHealth(float value)
	{
		Health = Mathf.Clamp(value, 0f, MaxHealth);
		if (IsDead)
		{
			deathTicks = 0;
			DisableDeadNpc();
		}
	}

	public void SetCommandFire(int ticks)
	{
		fireTicks = ((!FireImmune) ? ticks : 0);
	}

	public void SetCustomName(string name, bool visible = false)
	{
		if (defaultDisplayName == null)
		{
			defaultDisplayName = DisplayName;
		}
		CustomName = name;
		CustomNameVisible = visible;
		DisplayName = name ?? defaultDisplayName;
	}

	public void CaptureUniverseMotion()
	{
		if (inMode)
		{
			universeMotion = new UniverseMotion
			{
				saved = true,
				moving = knockbackMoving,
				bodyReady = knockbackBodyReady,
				resync = agentResyncPending,
				delay = agentResyncDelay,
				velocity = velocity,
				position = knockbackPosition,
				box = knockbackBox,
				lastPosition = lastKnockbackPosition,
				floor = floorY,
				feet = feetOffset,
				fallback = fallbackBodyLocal,
				hasFallback = hasFallbackBody,
				baseAgentSpeed = originalAgentSpeed,
				updateAgentPosition = agentUpdatePosition
			};
		}
	}

	public void RestoreUniverseMotion()
	{
		if (inMode && universeMotion.saved)
		{
			knockbackMoving = universeMotion.moving;
			knockbackBodyReady = universeMotion.bodyReady;
			agentResyncPending = universeMotion.resync;
			agentResyncDelay = universeMotion.delay;
			velocity = universeMotion.velocity;
			knockbackPosition = universeMotion.position;
			knockbackBox = universeMotion.box;
			lastKnockbackPosition = universeMotion.lastPosition;
			floorY = universeMotion.floor;
			feetOffset = universeMotion.feet;
			fallbackBodyLocal = universeMotion.fallback;
			hasFallbackBody = universeMotion.hasFallback;
			originalAgentSpeed = universeMotion.baseAgentSpeed;
			agentUpdatePosition = universeMotion.updateAgentPosition;
			if (agent != null && (knockbackMoving || agentResyncPending))
			{
				agent.updatePosition = false;
			}
		}
	}

	public void PushByPiston(Vector3 movement)
	{
		if (!IsAvailable || owner == null)
		{
			return;
		}
		MinecraftPlayerController component = owner.GetComponent<MinecraftPlayerController>();
		if (!(component == null) && component.World != null)
		{
			bool num = knockbackMoving;
			if (!knockbackBodyReady || lastKnockbackPosition != base.transform.position)
			{
				BeginKnockback();
				Bounds bodyBounds = BodyBounds;
				knockbackBox = new DBox(component.ToBlocks(bodyBounds.min), component.ToBlocks(bodyBounds.max));
				knockbackPosition = component.ToBlocks(base.transform.position);
				knockbackBodyReady = true;
			}
			DVec dVec = component.ToBlocks(movement);
			shapes.Clear();
			component.World.GetShapes(knockbackBox.Expand(dVec), shapes);
			DVec dVec2 = MinecraftPhysics.Resolve(knockbackBox, dVec, shapes);
			knockbackPosition += dVec2;
			knockbackBox = knockbackBox.Move(dVec2);
			base.transform.position = (lastKnockbackPosition = component.ToWorld(knockbackPosition));
			if (!num)
			{
				floorY = base.transform.position.y;
				ResumeNavigation();
			}
			Physics.SyncTransforms();
		}
	}

	private void Awake()
	{
		flashBlock = new MaterialPropertyBlock();
	}

	public bool IntersectAttackRay(Ray ray, float margin, out float distance)
	{
		if (EntityId == "minecraft:ender_dragon" && owner != null)
		{
			return owner.GetComponent<MinecraftEntityWorld>().RaycastDragon(this, ray, margin, out distance);
		}
		Bounds hitBounds = HitBounds;
		hitBounds.Expand(margin * 2f);
		return hitBounds.IntersectRay(ray, out distance);
	}

	private static Bounds TransformBounds(Transform target, Bounds local)
	{
		Vector3 vector = target.TransformVector(new Vector3(local.extents.x, 0f, 0f));
		Vector3 vector2 = target.TransformVector(new Vector3(0f, local.extents.y, 0f));
		Vector3 vector3 = target.TransformVector(new Vector3(0f, 0f, local.extents.z));
		return new Bounds(target.TransformPoint(local.center), new Vector3(Mathf.Abs(vector.x) + Mathf.Abs(vector2.x) + Mathf.Abs(vector3.x), Mathf.Abs(vector.y) + Mathf.Abs(vector2.y) + Mathf.Abs(vector3.y), Mathf.Abs(vector.z) + Mathf.Abs(vector2.z) + Mathf.Abs(vector3.z)) * 2f);
	}

	private static Bounds ColliderBounds(Collider collider)
	{
		BoxCollider boxCollider = collider as BoxCollider;
		if (boxCollider != null)
		{
			return TransformBounds(collider.transform, new Bounds(boxCollider.center, boxCollider.size));
		}
		CapsuleCollider capsuleCollider = collider as CapsuleCollider;
		if (capsuleCollider != null)
		{
			Vector3 lossyScale = collider.transform.lossyScale;
			lossyScale = new Vector3(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z));
			int direction = capsuleCollider.direction;
			float num = capsuleCollider.radius * Mathf.Max(lossyScale[(direction + 1) % 3], lossyScale[(direction + 2) % 3]);
			float num2 = Mathf.Max(0f, capsuleCollider.height * lossyScale[direction] / 2f - num);
			Vector3 zero = Vector3.zero;
			zero[direction] = 1f;
			zero = collider.transform.TransformDirection(zero);
			Vector3 vector = new Vector3(Mathf.Abs(zero.x), Mathf.Abs(zero.y), Mathf.Abs(zero.z)) * num2 + Vector3.one * num;
			return new Bounds(collider.transform.TransformPoint(capsuleCollider.center), vector * 2f);
		}
		SphereCollider sphereCollider = collider as SphereCollider;
		if (sphereCollider != null)
		{
			Vector3 lossyScale2 = collider.transform.lossyScale;
			float num3 = sphereCollider.radius * Mathf.Max(Mathf.Abs(lossyScale2.x), Mathf.Abs(lossyScale2.y), Mathf.Abs(lossyScale2.z));
			return new Bounds(collider.transform.TransformPoint(sphereCollider.center), Vector3.one * num3 * 2f);
		}
		MeshCollider meshCollider = collider as MeshCollider;
		if (!(meshCollider != null) || !(meshCollider.sharedMesh != null))
		{
			return collider.bounds;
		}
		return TransformBounds(collider.transform, meshCollider.sharedMesh.bounds);
	}

	private void CaptureFallbackBody()
	{
		hasFallbackBody = false;
		foreach (KeyValuePair<Renderer, bool> renderer in renderers)
		{
			Renderer key = renderer.Key;
			if (key == null || !renderer.Value)
			{
				continue;
			}
			bool flag = true;
			Transform parent = key.transform;
			while (parent != null && parent != base.transform)
			{
				if (!parent.gameObject.activeSelf)
				{
					flag = false;
					break;
				}
				parent = parent.parent;
			}
			if (!flag)
			{
				continue;
			}
			Bounds localBounds = key.localBounds;
			for (int i = 0; i < 8; i++)
			{
				Vector3 position = localBounds.center + Vector3.Scale(localBounds.extents, new Vector3((((uint)i & (true ? 1u : 0u)) != 0) ? 1 : (-1), (((uint)i & 2u) != 0) ? 1 : (-1), (((uint)i & 4u) != 0) ? 1 : (-1)));
				Vector3 vector = base.transform.InverseTransformPoint(key.transform.TransformPoint(position));
				if (!hasFallbackBody)
				{
					fallbackBodyLocal = new Bounds(vector, Vector3.zero);
					hasFallbackBody = true;
				}
				else
				{
					fallbackBodyLocal.Encapsulate(vector);
				}
			}
		}
	}

	public void Configure(string kind)
	{
		MinecraftEntityNames.ClearClonedRenderOverrides(base.gameObject);
		ExperienceConsumed = false;
		if (!all.Contains(this))
		{
			all.Add(this);
		}
		DisplayName = base.gameObject.name;
		EntityId = "school:" + kind;
		TypeId = "minecraft:villager";
		baseMaximum = 200f;
		attackDamage = 2f;
		experienceReward = 0;
		switch (kind)
		{
		case "baldi":
			TypeId = "minecraft:vindicator";
			baseMaximum = 400f;
			attackDamage = 5f;
			naturallyHostile = true;
			experienceReward = 5;
			break;
		case "baldi_tutor":
			DisplayName = "Baldi";
			baseMaximum = 300f;
			attackDamage = 0f;
			break;
		case "principal":
			baseMaximum = 300f;
			attackDamage = 3f;
			break;
		case "playtime":
			baseMaximum = 200f;
			attackDamage = 1f;
			break;
		case "bully":
			TypeId = "minecraft:pillager";
			baseMaximum = 300f;
			attackDamage = 3f;
			experienceReward = 5;
			break;
		case "first_prize":
			TypeId = "minecraft:iron_golem";
			baseMaximum = 600f;
			attackDamage = 7f;
			knockbackResistance = 1f;
			break;
		case "sweep":
			TypeId = "school:sweep";
			baseMaximum = 400f;
			attackDamage = 3f;
			armor = 8f;
			knockbackResistance = 0.6f;
			break;
		case "crafters":
			TypeId = "minecraft:enderman";
			baseMaximum = 400f;
			attackDamage = 7f;
			experienceReward = 5;
			break;
		}
		float maxHealth = (Health = baseMaximum);
		MaxHealth = maxHealth;
		defaultDisplayName = DisplayName;
		CustomName = null;
		CustomNameVisible = false;
		PersistenceRequired = false;
	}

	public void RestoreClonePresentation(GameObject clone)
	{
		if (IsDead)
		{
			clone.transform.rotation = originalRotation;
		}
		foreach (KeyValuePair<Behaviour, bool> behaviour2 in behaviours)
		{
			Behaviour behaviour = CopyComponent(behaviour2.Key, clone) as Behaviour;
			if (behaviour != null)
			{
				behaviour.enabled = behaviour2.Value;
			}
		}
		foreach (KeyValuePair<Collider, bool> collider2 in colliders)
		{
			Collider collider = CopyComponent(collider2.Key, clone) as Collider;
			if (collider != null)
			{
				collider.enabled = collider2.Value;
			}
		}
		foreach (KeyValuePair<Renderer, bool> renderer2 in renderers)
		{
			Renderer renderer = CopyComponent(renderer2.Key, clone) as Renderer;
			if (!(renderer == null))
			{
				renderer.enabled = renderer2.Value;
				if (renderer is SpriteRenderer && untintedColors.TryGetValue(renderer2.Key, out var value))
				{
					((SpriteRenderer)renderer).color = value;
				}
				if (renderer is SpriteRenderer && renderer2.Key is SpriteRenderer && originalSprites.TryGetValue((SpriteRenderer)renderer2.Key, out var value2))
				{
					((SpriteRenderer)renderer).sprite = value2;
				}
			}
		}
		foreach (ChildState originalChild in originalChildren)
		{
			Transform transform = CopyTransform(originalChild.target, clone.transform);
			if (!(transform == null))
			{
				transform.localPosition = originalChild.position;
				transform.localRotation = originalChild.rotation;
				transform.localScale = originalChild.scale;
				transform.gameObject.SetActive(originalChild.active);
			}
		}
	}

	public static Bounds SpawnGeometry(GameObject root)
	{
		bool flag = false;
		Bounds result = new Bounds(root.transform.position, Vector3.zero);
		Collider[] componentsInChildren = root.GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren)
		{
			if (!collider.enabled)
			{
				continue;
			}
			bool flag2 = true;
			Transform parent = collider.transform;
			while (parent != root.transform)
			{
				if (!parent.gameObject.activeSelf)
				{
					flag2 = false;
					break;
				}
				parent = parent.parent;
			}
			if (flag2)
			{
				Bounds bounds = ColliderBounds(collider);
				if (flag)
				{
					result.Encapsulate(bounds);
					continue;
				}
				result = bounds;
				flag = true;
			}
		}
		if (!flag)
		{
			Renderer[] componentsInChildren2 = root.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren2)
			{
				if (renderer.enabled && !(renderer is ParticleSystemRenderer) && !(renderer is TrailRenderer))
				{
					Bounds bounds2 = TransformBounds(renderer.transform, renderer.localBounds);
					if (flag)
					{
						result.Encapsulate(bounds2);
						continue;
					}
					result = bounds2;
					flag = true;
				}
			}
		}
		return result;
	}

	private Component CopyComponent(Component source, GameObject clone)
	{
		if (source == null)
		{
			return null;
		}
		Transform transform = CopyTransform(source.transform, clone.transform);
		if (transform == null)
		{
			return null;
		}
		Component[] components = source.GetComponents(source.GetType());
		Component[] components2 = transform.GetComponents(source.GetType());
		int num = Array.IndexOf(components, source);
		if (num < 0 || num >= components2.Length)
		{
			return null;
		}
		return components2[num];
	}

	private Transform CopyTransform(Transform source, Transform copyRoot)
	{
		if (source == null)
		{
			return null;
		}
		Stack<int> stack = new Stack<int>();
		Transform transform = source;
		while (transform != base.transform)
		{
			if (transform == null)
			{
				return null;
			}
			stack.Push(transform.GetSiblingIndex());
			transform = transform.parent;
		}
		Transform transform2 = copyRoot;
		while (stack.Count > 0)
		{
			int num = stack.Pop();
			if (num >= transform2.childCount)
			{
				return null;
			}
			transform2 = transform2.GetChild(num);
		}
		return transform2;
	}

	public void ConfigureEntity(string entityId, string displayName, float maxHealth, float attackDamage, float armor = 0f, int xp = 0, bool undead = false, bool hostile = false)
	{
		ExperienceConsumed = false;
		if (!all.Contains(this))
		{
			all.Add(this);
		}
		string entityId2 = (TypeId = (entityId.Contains(":") ? entityId : ("minecraft:" + entityId)));
		EntityId = entityId2;
		defaultDisplayName = displayName;
		CustomName = null;
		CustomNameVisible = false;
		PersistenceRequired = false;
		DisplayName = displayName;
		baseMaximum = Mathf.Clamp(maxHealth, 1f, 1024f);
		float maxHealth2 = (Health = baseMaximum);
		MaxHealth = maxHealth2;
		this.attackDamage = attackDamage;
		this.armor = armor;
		experienceReward = xp;
		this.undead = undead;
		naturallyHostile = hostile;
		IsRuntimeSpawned = true;
	}

	public void EnterMode(MinecraftCombat combat)
	{
		if (inMode)
		{
			return;
		}
		owner = combat;
		inMode = (captured = true);
		originalActive = base.gameObject.activeSelf;
		originalPosition = base.transform.position;
		originalRotation = base.transform.rotation;
		RestoreTints();
		behaviours.Clear();
		colliders.Clear();
		renderers.Clear();
		originalSprites.Clear();
		originalFields.Clear();
		originalChildren.Clear();
		originalAudio.Clear();
		Behaviour[] componentsInChildren = GetComponentsInChildren<Behaviour>(includeInactive: true);
		foreach (Behaviour behaviour in componentsInChildren)
		{
			if (behaviour != this)
			{
				behaviours[behaviour] = behaviour.enabled;
			}
		}
		MonoBehaviour[] componentsInChildren2 = GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren2)
		{
			if (monoBehaviour == this || monoBehaviour.GetType().Assembly != typeof(MinecraftNpcHealth).Assembly)
			{
				continue;
			}
			Type type = monoBehaviour.GetType();
			while (type != null && type != typeof(MonoBehaviour))
			{
				FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (!fieldInfo.IsInitOnly && !fieldInfo.IsLiteral)
					{
						Type fieldType = fieldInfo.FieldType;
						if (fieldType.IsPrimitive || fieldType.IsEnum || fieldType == typeof(string) || fieldType == typeof(Vector2) || fieldType == typeof(Vector3) || fieldType == typeof(Quaternion) || fieldType == typeof(Color))
						{
							originalFields.Add(new FieldState
							{
								target = monoBehaviour,
								field = fieldInfo,
								value = fieldInfo.GetValue(monoBehaviour)
							});
						}
					}
				}
				type = type.BaseType;
			}
		}
		Transform[] componentsInChildren3 = GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren3)
		{
			if (transform != base.transform)
			{
				originalChildren.Add(new ChildState
				{
					target = transform,
					position = transform.localPosition,
					rotation = transform.localRotation,
					scale = transform.localScale,
					active = transform.gameObject.activeSelf
				});
			}
		}
		AudioSource[] componentsInChildren4 = GetComponentsInChildren<AudioSource>(includeInactive: true);
		foreach (AudioSource audioSource in componentsInChildren4)
		{
			originalAudio.Add(new AudioState
			{
				source = audioSource,
				clip = audioSource.clip,
				time = audioSource.time,
				pitch = audioSource.pitch,
				playing = audioSource.isPlaying,
				loop = audioSource.loop
			});
		}
		Collider[] componentsInChildren5 = GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren5)
		{
			colliders[collider] = collider.enabled;
		}
		Renderer[] componentsInChildren6 = GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren6)
		{
			renderers[renderer] = renderer.enabled;
			if (renderer is SpriteRenderer)
			{
				originalSprites[(SpriteRenderer)renderer] = ((SpriteRenderer)renderer).sprite;
			}
		}
		CaptureFallbackBody();
		knockbackBodyReady = (agentResyncPending = false);
		feetOffset = base.transform.position.y - BodyBounds.min.y;
		agent = GetComponent<NavMeshAgent>();
		if (agent != null)
		{
			agentUpdatePosition = agent.updatePosition;
			originalAgentSpeed = agent.speed;
			if (agent.enabled && agent.isOnNavMesh)
			{
				agentHadPath = agent.hasPath;
				agentDestination = agent.destination;
				agentWasStopped = agent.isStopped;
			}
		}
		velocity = default(DVec);
		floorY = base.transform.position.y;
		if (!IsDead)
		{
			return;
		}
		DisableDeadNpc();
		deathTicks = 20;
		foreach (KeyValuePair<Renderer, bool> renderer2 in renderers)
		{
			if (renderer2.Key != null)
			{
				renderer2.Key.enabled = false;
			}
		}
	}

	public void ExitMode()
	{
		if (!captured)
		{
			inMode = false;
			return;
		}
		inMode = false;
		knockbackMoving = (leashMotion = false);
		knockbackBodyReady = (agentResyncPending = false);
		velocity = default(DVec);
		if (IsRuntimeSpawned)
		{
			RestoreTints();
			captured = false;
			return;
		}
		base.transform.SetPositionAndRotation(originalPosition, originalRotation);
		foreach (FieldState originalField in originalFields)
		{
			if (originalField.target != null)
			{
				originalField.field.SetValue(originalField.target, originalField.value);
			}
		}
		foreach (ChildState originalChild in originalChildren)
		{
			if (originalChild.target != null)
			{
				originalChild.target.localPosition = originalChild.position;
				originalChild.target.localRotation = originalChild.rotation;
				originalChild.target.localScale = originalChild.scale;
				originalChild.target.gameObject.SetActive(originalChild.active);
			}
		}
		foreach (KeyValuePair<Behaviour, bool> behaviour in behaviours)
		{
			if (behaviour.Key != null)
			{
				behaviour.Key.enabled = behaviour.Value;
			}
		}
		foreach (KeyValuePair<Collider, bool> collider in colliders)
		{
			if (collider.Key != null)
			{
				collider.Key.enabled = collider.Value;
			}
		}
		foreach (KeyValuePair<Renderer, bool> renderer in renderers)
		{
			if (renderer.Key != null)
			{
				renderer.Key.enabled = renderer.Value;
			}
		}
		RestoreTints();
		if (agent != null)
		{
			agent.updatePosition = agentUpdatePosition;
			agent.speed = originalAgentSpeed;
			if (agent.enabled && base.gameObject.activeInHierarchy && agent.isOnNavMesh)
			{
				agent.Warp(originalPosition);
				if (agentHadPath)
				{
					agent.SetDestination(agentDestination);
				}
				else
				{
					agent.ResetPath();
				}
				agent.isStopped = agentWasStopped;
			}
		}
		foreach (AudioState item in originalAudio)
		{
			if (!(item.source != null))
			{
				continue;
			}
			item.source.Stop();
			item.source.clip = item.clip;
			item.source.pitch = item.pitch;
			item.source.loop = item.loop;
			if (item.clip != null)
			{
				item.source.time = Mathf.Clamp(item.time, 0f, item.clip.length);
				if (item.playing && item.source.isActiveAndEnabled)
				{
					item.source.Play();
				}
			}
		}
		captured = false;
	}

	public bool Damage(float amount, Vector3 sourcePosition, bool bypassArmor = false, bool bypassCooldown = false, float armorModifier = 0f, bool bypassResistance = false, bool noKnockback = false, bool playerSource = true)
	{
		return DamageCore(amount, sourcePosition, bypassArmor, bypassCooldown, armorModifier, bypassResistance, noKnockback, playerSource, playerSource ? "minecraft:player_attack" : "minecraft:mob_attack", null);
	}

	private bool DamageCore(float amount, Vector3? source, bool bypassArmor, bool bypassCooldown, float armorModifier, bool bypassResistance, bool noKnockback, bool playerSource, string damageType, MinecraftNpcHealth attacker)
	{
		if (!IsAvailable || amount < 0f || float.IsNaN(amount))
		{
			return false;
		}
		if (CommandInvulnerable)
		{
			MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(damageType);
			if ((definition == null || !definition.Has("bypasses_invulnerability")) && (!playerSource || !(owner != null) || !owner.GetComponent<MinecraftIntegrationManager>().isCreative))
			{
				return false;
			}
		}
		MinecraftEntityWorld minecraftEntityWorld = ((owner != null) ? owner.GetComponent<MinecraftEntityWorld>() : null);
		if (minecraftEntityWorld != null && minecraftEntityWorld.HandleShulkerShotDamage(this))
		{
			return true;
		}
		bool? flag = minecraftEntityWorld?.HandleCreakingDamage(this, amount, source, damageType, playerSource, attacker);
		if (flag.HasValue)
		{
			return flag.Value;
		}
		if (minecraftEntityWorld != null && minecraftEntityWorld.HandleSulfurDamage(this, amount, source, damageType, playerSource, attacker))
		{
			return true;
		}
		if (minecraftEntityWorld != null && !minecraftEntityWorld.WildPassiveCanBeHurt(this, playerSource))
		{
			return false;
		}
		if (minecraftEntityWorld != null && !minecraftEntityWorld.FilterWardenEndermanDamage(this, damageType, source, playerSource, attacker))
		{
			return false;
		}
		if (minecraftEntityWorld != null && !minecraftEntityWorld.FilterBreezeDamage(this, damageType, attacker))
		{
			return false;
		}
		if (minecraftEntityWorld != null && !minecraftEntityWorld.FilterShulkerDamage(this, damageType))
		{
			return false;
		}
		if (minecraftEntityWorld != null && !minecraftEntityWorld.FilterBossDamage(this, ref amount, damageType, source, playerSource, attacker))
		{
			return false;
		}
		if (EntityId == "minecraft:witch" && attacker == this)
		{
			return false;
		}
		Vector3 vector = source ?? base.transform.position;
		float num = amount;
		LastHitWasFullDamage = true;
		if (!bypassCooldown && damageCooldown > 10)
		{
			if (num <= lastDamage)
			{
				return false;
			}
			amount -= lastDamage;
			LastHitWasFullDamage = false;
		}
		else
		{
			damageCooldown = 20;
			HurtTicks = 10;
		}
		lastDamage = num;
		if (minecraftEntityWorld != null)
		{
			amount = minecraftEntityWorld.AbsorbCompanionDamage(this, amount, damageType);
		}
		if (!bypassArmor)
		{
			amount = MinecraftCombatRules.ArmorReduction(amount, armor, toughness, armorModifier);
		}
		if (!bypassResistance)
		{
			amount = MinecraftCombatRules.ResistanceReduction(amount, Amplifier("resistance") + 1);
		}
		if (minecraftEntityWorld != null)
		{
			amount = minecraftEntityWorld.FilterSimpleMobDamage(this, amount, damageType, attacker);
		}
		if (minecraftEntityWorld != null)
		{
			amount = minecraftEntityWorld.FilterWildPassiveDamage(this, amount, damageType, playerSource, attacker);
		}
		float num2 = Mathf.Min(absorption, amount);
		absorption -= num2;
		amount -= num2;
		Health = Mathf.Max(0f, Health - amount);
		LastDamageType = damageType;
		LastDamageAge = 0;
		int damageRevision = DamageRevision + 1;
		DamageRevision = damageRevision;
		LastDamageSourcePosition = source;
		if ((IsDead || LastHitWasFullDamage) && ((object)minecraftEntityWorld == null || !minecraftEntityWorld.PlayMobVoice(this, IsDead ? "death" : "hurt")))
		{
			string text = (IsSchoolNpc ? "player" : ((TypeId != null && TypeId.StartsWith("minecraft:", StringComparison.Ordinal)) ? TypeId.Substring(10) : "generic"));
			MinecraftEntityWorld.Actor actor = minecraftEntityWorld?.FindActor(this);
			if (text == "happy_ghast" && actor != null && actor.IsBaby)
			{
				text = "ghastling";
			}
			MinecraftSoundOptions.Category value = (IsSchoolNpc ? MinecraftSoundOptions.Category.Voice : (naturallyHostile ? MinecraftSoundOptions.Category.Hostile : MinecraftSoundOptions.Category.Friendly));
			string eventId = "entity." + text + (IsDead ? ".death" : ".hurt");
			Vector3 position = base.transform.position;
			int num3;
			switch (text)
			{
			default:
				num3 = 1;
				break;
			case "warden":
			case "happy_ghast":
				num3 = 4;
				break;
			case "ghast":
				num3 = 5;
				break;
			}
			if (!MinecraftAudio.PlayAt(eventId, position, num3, 1f, value))
			{
				MinecraftAudio.PlayAt("entity.generic." + (IsDead ? "death" : "hurt"), base.transform.position, 1f, 1f, value);
			}
		}
		if (playerSource && owner != null && (double)(vector - base.transform.position).sqrMagnitude > 1E-06)
		{
			recentPlayerHit = 100;
			angryTicks = 600;
		}
		if (amount > 0f && (LastHitWasFullDamage || IsDead))
		{
			MinecraftVisualEffects.NpcDamaged(this, amount);
		}
		if (LastHitWasFullDamage && !noKnockback)
		{
			Knockback(0.4, base.transform.position - vector);
		}
		minecraftEntityWorld?.OnWardenEndermanDamage(this, damageType, source, playerSource, attacker);
		minecraftEntityWorld?.OnGolemDamage(this, source, playerSource, attacker);
		minecraftEntityWorld?.OnMobRetaliation(this, source, playerSource, attacker);
		minecraftEntityWorld?.OnBossDamaged(this, damageType, source, playerSource, attacker);
		minecraftEntityWorld?.OnElementalDamaged(this, source, playerSource, attacker);
		minecraftEntityWorld?.OnPassiveMobDamaged(this, source, playerSource, attacker);
		minecraftEntityWorld?.OnCompanionDamaged(this, damageType, source, playerSource, attacker);
		minecraftEntityWorld?.OnVillagerDamaged(this, playerSource);
		minecraftEntityWorld?.AfterWildPassiveDamage(this, damageType, source, playerSource, attacker);
		minecraftEntityWorld?.OnAquaticDamaged(this, attacker, playerSource, damageType, amount);
		minecraftEntityWorld?.OnHoglinDamaged(this, source, playerSource, attacker);
		minecraftEntityWorld?.OnSchoolWildlifeDamaged(this, damageType, playerSource, attacker);
		minecraftEntityWorld?.OnRaidMobDamaged(this, playerSource, attacker);
		minecraftEntityWorld?.OnPiglinDamaged(this, playerSource, attacker);
		minecraftEntityWorld?.OnShulkerDamaged(this, playerSource, attacker);
		minecraftEntityWorld?.OnBreezeDamaged(this, playerSource, attacker);
		if (IsDead)
		{
			deathTicks = 0;
			DisableDeadNpc();
		}
		return true;
	}

	public bool DamageByType(float amount, Vector3? sourcePosition, string type, bool playerSource = true, MinecraftNpcHealth attacker = null, float armorModifier = 0f)
	{
		MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(type);
		if (definition == null || (definition.Has("is_fire") && (Amplifier("fire_resistance") >= 0 || FireImmune)) || (definition.id == "minecraft:fall" && MinecraftEntityWorld.IsFallImmune(EntityId)))
		{
			return false;
		}
		int num = recentPlayerHit;
		int num2 = angryTicks;
		bool num3 = DamageCore(amount, sourcePosition, definition.Has("bypasses_armor"), definition.Has("bypasses_cooldown"), armorModifier, definition.Has("bypasses_effects") || definition.Has("bypasses_resistance"), !sourcePosition.HasValue || definition.Has("no_knockback"), playerSource, definition.id, attacker);
		if (num3)
		{
			LastDamageType = definition.id;
			LastDamageSourcePosition = sourcePosition;
		}
		if (!playerSource)
		{
			recentPlayerHit = num;
			angryTicks = num2;
		}
		return num3;
	}

	public void Kill()
	{
		if (!IsAvailable)
		{
			return;
		}
		if (EntityId == "minecraft:ender_dragon" && owner != null)
		{
			owner.GetComponent<MinecraftEntityWorld>()?.Remove(this);
			return;
		}
		Health = 0f;
		recentPlayerHit = 0;
		deathTicks = 0;
		MinecraftSculk.Emit(15, FeetPosition, player: false);
		if (owner != null)
		{
			owner.GetComponent<MinecraftSculk>()?.TryConsumeExperience(this);
		}
		DisableDeadNpc();
	}

	public void SetMaxHealth(float maximum)
	{
		baseMaximum = Mathf.Clamp(maximum, 1f, 1024f);
		MaxHealth = baseMaximum + (float)(4 * (Amplifier("health_boost") + 1));
		Health = Mathf.Min(Health, MaxHealth);
	}

	public void Heal(float amount)
	{
		if (IsAvailable && amount > 0f)
		{
			Health = Mathf.Min(MaxHealth, Health + amount);
		}
	}

	internal void SetConvertedHealth(float value)
	{
		if (!float.IsNaN(value) && !float.IsInfinity(value))
		{
			Health = Mathf.Clamp(value, 0f, MaxHealth);
			if (IsDead)
			{
				deathTicks = 0;
				DisableDeadNpc();
			}
		}
	}

	internal void SetBossHealth(float value)
	{
		if (MinecraftEntityWorld.IsBoss(EntityId) && !float.IsNaN(value))
		{
			Health = Mathf.Clamp(value, 0f, MaxHealth);
			if (IsDead)
			{
				deathTicks = 0;
				DisableDeadNpc();
			}
		}
	}

	public void RegisterVisualRenderer(Renderer renderer)
	{
		if (!(renderer == null) && !renderers.ContainsKey(renderer))
		{
			renderers[renderer] = renderer.enabled;
			if (renderer is SpriteRenderer spriteRenderer)
			{
				originalSprites[spriteRenderer] = spriteRenderer.sprite;
			}
		}
	}

	public void Teleport(Vector3 worldPosition)
	{
		if (inMode)
		{
			base.transform.position = worldPosition;
			floorY = worldPosition.y;
			velocity = default(DVec);
			knockbackMoving = (leashMotion = (knockbackBodyReady = (agentResyncPending = false)));
			if (agent != null)
			{
				agent.updatePosition = agentUpdatePosition;
			}
			if (agent != null && agent.enabled && agent.isOnNavMesh)
			{
				agent.Warp(worldPosition);
			}
		}
	}

	public void TeleportFeet(Vector3 worldFeet)
	{
		Teleport(worldFeet + base.transform.position - FeetPosition);
	}

	public void Ignite(int ticks)
	{
		if (!FireImmune && Amplifier("fire_resistance") < 0)
		{
			fireTicks = Mathf.Max(fireTicks, ticks);
		}
	}

	public void Extinguish()
	{
		fireTicks = 0;
	}

	public void RefreshBodyDimensions()
	{
		knockbackBodyReady = false;
	}

	public void ApplyBubbleColumn(bool down, bool surface)
	{
		if (IsAvailable)
		{
			if (!knockbackMoving)
			{
				BeginKnockback();
			}
			velocity.y = MinecraftFluids.BubbleVelocity(velocity.y, down, surface);
			knockbackMoving = true;
		}
	}

	public void Knockback(double strength, Vector3 away)
	{
		if (owner != null)
		{
			MinecraftEntityWorld component = owner.GetComponent<MinecraftEntityWorld>();
			if ((object)component != null && component.CreakingStopsMotion(this))
			{
				return;
			}
		}
		strength *= (double)(1f - knockbackResistance);
		double num = Math.Sqrt((double)away.x * (double)away.x + (double)away.z * (double)away.z);
		if (strength <= 0.0 || num < 1E-05)
		{
			return;
		}
		if (owner != null)
		{
			MinecraftEntityWorld component2 = owner.GetComponent<MinecraftEntityWorld>();
			if ((object)component2 != null && component2.AddFlyingImpulse(this, new DVec((double)away.x / num * strength, 0.0, (double)away.z / num * strength)))
			{
				return;
			}
		}
		if (!knockbackMoving)
		{
			BeginKnockback();
		}
		velocity = new DVec(velocity.x / 2.0 + (double)away.x / num * strength, Math.Min(0.4, velocity.y / 2.0 + strength), velocity.z / 2.0 + (double)away.z / num * strength);
		knockbackMoving = true;
	}

	public void Push(DVec delta)
	{
		if (owner != null)
		{
			MinecraftEntityWorld component = owner.GetComponent<MinecraftEntityWorld>();
			if ((object)component != null && component.CreakingStopsMotion(this))
			{
				return;
			}
		}
		if (owner != null)
		{
			MinecraftEntityWorld component2 = owner.GetComponent<MinecraftEntityWorld>();
			if ((object)component2 != null && component2.AddFlyingImpulse(this, delta))
			{
				return;
			}
		}
		if (!knockbackMoving)
		{
			BeginKnockback();
		}
		velocity += delta;
		knockbackMoving = true;
	}

	public void ApplyLeashPull(DVec delta)
	{
		if (!IsAvailable || IsMounted || owner == null)
		{
			return;
		}
		MinecraftEntityWorld component = owner.GetComponent<MinecraftEntityWorld>();
		if ((object)component == null || !component.AddFlyingImpulse(this, delta))
		{
			if (!knockbackMoving)
			{
				BeginKnockback();
			}
			leashMotion = true;
			velocity += delta;
			knockbackMoving = true;
		}
	}

	public void ReleaseLeashMotion()
	{
		if (!knockbackMoving)
		{
			leashMotion = false;
			if (agentResyncPending)
			{
				ResumeNavigation();
			}
		}
	}

	private void BeginKnockback()
	{
		floorY = base.transform.position.y;
		agentResyncPending = false;
		if (agent != null)
		{
			agent.updatePosition = false;
		}
		if (lastKnockbackPosition != base.transform.position)
		{
			knockbackBodyReady = false;
		}
	}

	public bool TryContactAttack(MinecraftCombat combat)
	{
		if (!IsAvailable || IsMounted || contactCooldown > 0 || (!naturallyHostile && angryTicks <= 0))
		{
			return false;
		}
		contactCooldown = 20;
		float damage = Mathf.Max(0f, attackDamage + (float)(3 * (Amplifier("strength") + 1)) - (float)(4 * (Amplifier("weakness") + 1)));
		return combat.ReceiveNpcAttack(this, damage);
	}

	public void Tick()
	{
		if (!inMode)
		{
			return;
		}
		if (LastDamageAge < 41)
		{
			int lastDamageAge = LastDamageAge + 1;
			LastDamageAge = lastDamageAge;
		}
		if (!IsMounted && agentResyncPending && !knockbackMoving && --agentResyncDelay <= 0)
		{
			ResumeNavigation();
		}
		if (damageCooldown > 0)
		{
			damageCooldown--;
		}
		if (HurtTicks > 0)
		{
			int lastDamageAge = HurtTicks - 1;
			HurtTicks = lastDamageAge;
		}
		if (contactCooldown > 0)
		{
			contactCooldown--;
		}
		if (angryTicks > 0)
		{
			angryTicks--;
		}
		if (recentPlayerHit > 0)
		{
			recentPlayerHit--;
		}
		if (IsDead)
		{
			if (EntityId == "minecraft:ender_dragon" || ++deathTicks != 20)
			{
				return;
			}
			foreach (KeyValuePair<Renderer, bool> renderer in renderers)
			{
				if (renderer.Key != null)
				{
					renderer.Key.enabled = false;
				}
			}
			if (recentPlayerHit > 0 && owner != null && !ExperienceConsumed)
			{
				owner.RewardKill(this);
			}
			return;
		}
		TickEffects();
		TickPowderSnow();
		if (fireTicks > 0)
		{
			if (fireTicks % 20 == 0 && Amplifier("fire_resistance") < 0)
			{
				DamageByType(1f, null, "on_fire", playerSource: false);
			}
			fireTicks--;
		}
		if (!IsMounted && knockbackMoving && owner != null)
		{
			TickKnockback();
		}
	}

	private void TickKnockback()
	{
		MinecraftPlayerController component = owner.GetComponent<MinecraftPlayerController>();
		if (component == null || component.World == null)
		{
			return;
		}
		float unitsPerBlock = component.unitsPerBlock;
		if (!knockbackBodyReady || lastKnockbackPosition != base.transform.position)
		{
			knockbackBox = MotionBounds(component);
			knockbackPosition = component.ToBlocks(base.transform.position);
			knockbackBodyReady = true;
		}
		DVec dVec = (SnowFeetInside ? velocity.Multiply(0.9, 1.5, 0.9) : velocity);
		shapes.Clear();
		component.World.GetEntityShapes(knockbackBox.Expand(dVec), shapes, this);
		DVec dVec2 = MinecraftPhysics.Resolve(knockbackBox, dVec, shapes);
		double num = (double)floorY / (double)unitsPerBlock;
		bool flag = (!IsRuntimeSpawned && !leashMotion && knockbackPosition.y + dVec2.y <= num) || (dVec2.y != dVec.y && dVec.y < 0.0);
		if (!IsRuntimeSpawned && !leashMotion && knockbackPosition.y + dVec2.y < num)
		{
			dVec2.y = num - knockbackPosition.y;
		}
		knockbackPosition += dVec2;
		knockbackBox = knockbackBox.Move(dVec2);
		base.transform.position = (lastKnockbackPosition = component.ToWorld(knockbackPosition));
		if (dVec2.x != dVec.x)
		{
			velocity.x = 0.0;
		}
		if (dVec2.z != dVec.z)
		{
			velocity.z = 0.0;
		}
		if (SnowFeetInside)
		{
			velocity = default(DVec);
		}
		int num2 = Amplifier("levitation");
		if (owner.GetComponent<MinecraftFluids>()?.At(MinecraftBlockWorld.WorldCell(BodyBounds.center)).kind == "minecraft:water")
		{
			bool flag2 = velocity.y <= 0.0;
			velocity = velocity.Multiply(0.800000011920929, 0.800000011920929, 0.800000011920929);
			double num3 = ((Amplifier("slow_falling") >= 0 && flag2) ? 0.01 : 0.08);
			velocity.y = (flag ? 0.0 : ((flag2 && Math.Abs(velocity.y - 0.005) >= 0.003 && Math.Abs(velocity.y - num3 / 16.0) < 0.003) ? (-0.003) : (velocity.y - num3 / 16.0)));
		}
		else
		{
			if (num2 >= 0)
			{
				velocity.y += (0.05 * (double)(num2 + 1) - velocity.y) * 0.2;
			}
			else if (flag)
			{
				velocity.y = 0.0;
			}
			else
			{
				velocity.y -= ((Amplifier("slow_falling") >= 0 && velocity.y <= 0.0) ? 0.01 : 0.08);
			}
			velocity = velocity.Multiply(flag ? 0.54600006f : 0.91f, 0.9800000190734863, flag ? 0.54600006f : 0.91f);
		}
		if (flag && num2 < 0 && velocity.HorizontalSquared < 9E-06)
		{
			knockbackMoving = (leashMotion = false);
			velocity = default(DVec);
			ResumeNavigation();
		}
	}

	private DBox MotionBounds(MinecraftPlayerController motor)
	{
		MinecraftEntityWorld component = motor.GetComponent<MinecraftEntityWorld>();
		if (IsRuntimeSpawned && component != null && component.TryGetMotionBox(this, out var box))
		{
			return box;
		}
		BoxCollider boxCollider = ((IsRuntimeSpawned && GetComponent<MinecraftNativeNpcClone>() == null) ? GetComponentInChildren<BoxCollider>() : null);
		if (boxCollider != null)
		{
			DVec dVec = motor.ToBlocks(base.transform.position);
			Vector3 vector = Vector3.Scale(boxCollider.size, boxCollider.transform.lossyScale) / motor.unitsPerBlock;
			return new DBox(dVec - new DVec((double)vector.x * 0.5, 0.0, (double)vector.z * 0.5), dVec + new DVec((double)vector.x * 0.5, vector.y, (double)vector.z * 0.5));
		}
		MinecraftNativeNpcClone minecraftNativeNpcClone = (IsRuntimeSpawned ? GetComponent<MinecraftNativeNpcClone>() : null);
		Bounds bounds = ((minecraftNativeNpcClone != null) ? minecraftNativeNpcClone.MovementBounds : BodyBounds);
		return new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max));
	}

	private void ResumeNavigation()
	{
		if (agent == null || !agentUpdatePosition)
		{
			agentResyncPending = false;
			return;
		}
		agent.updatePosition = false;
		agentResyncPending = true;
		agentResyncDelay = 20;
		if (!agent.enabled || !agent.gameObject.activeInHierarchy || !agent.isOnNavMesh)
		{
			return;
		}
		Vector3 position = base.transform.position;
		if (!agent.Warp(position))
		{
			base.transform.position = position;
			return;
		}
		MinecraftPlayerController minecraftPlayerController = ((owner != null) ? owner.GetComponent<MinecraftPlayerController>() : null);
		Vector3 position2 = base.transform.position;
		if (minecraftPlayerController != null && minecraftPlayerController.World != null && knockbackBodyReady)
		{
			DVec dVec = minecraftPlayerController.ToBlocks(position2) - knockbackPosition;
			shapes.Clear();
			minecraftPlayerController.World.GetShapes(knockbackBox.Expand(dVec), shapes);
			if ((MinecraftPhysics.Resolve(knockbackBox, dVec, shapes) - dVec).LengthSquared > 1E-10)
			{
				base.transform.position = (lastKnockbackPosition = position);
				return;
			}
		}
		if (position2 != position)
		{
			knockbackBodyReady = false;
		}
		agent.updatePosition = true;
		agentResyncPending = false;
	}

	private void DisableDeadNpc()
	{
		foreach (KeyValuePair<Behaviour, bool> behaviour in behaviours)
		{
			if (behaviour.Key != null)
			{
				behaviour.Key.enabled = false;
			}
		}
		foreach (KeyValuePair<Collider, bool> collider in colliders)
		{
			if (collider.Key != null)
			{
				collider.Key.enabled = false;
			}
		}
		AudioSource[] componentsInChildren = GetComponentsInChildren<AudioSource>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Stop();
		}
	}

	private void LateUpdate()
	{
		if (!inMode)
		{
			return;
		}
		if (IsDead && EntityId != "minecraft:ender_dragon")
		{
			float z = Mathf.Min(1f, Mathf.Sqrt((float)Mathf.Max(0, deathTicks - 1) / 20f * 1.6f)) * 90f;
			base.transform.rotation = originalRotation * Quaternion.Euler(0f, 0f, z);
		}
		if (agent != null && agent.enabled && !IsDead && (Amplifier("speed") >= 0 || Amplifier("slowness") >= 0))
		{
			agent.speed = originalAgentSpeed * Mathf.Max(0f, (1f + 0.2f * (float)(Amplifier("speed") + 1)) * (1f - 0.15f * (float)(Amplifier("slowness") + 1)));
		}
		bool flag = Amplifier("invisibility") >= 0;
		ApplyNativePowderSpeed();
		foreach (KeyValuePair<Renderer, bool> renderer in renderers)
		{
			Renderer key = renderer.Key;
			if (key == null)
			{
				continue;
			}
			if (flag && !IsDead)
			{
				key.enabled = false;
			}
			else if (wasInvisible && !IsDead)
			{
				key.enabled = renderer.Value;
			}
			Color value;
			if (HurtTicks > 0)
			{
				SpriteRenderer spriteRenderer = key as SpriteRenderer;
				if (spriteRenderer != null)
				{
					if (!untintedColors.ContainsKey(key))
					{
						untintedColors[key] = spriteRenderer.color;
					}
					Color color = untintedColors[key];
					spriteRenderer.color = new Color(color.r, color.g * 0.35f, color.b * 0.35f, color.a);
					continue;
				}
				key.GetPropertyBlock(flashBlock);
				if (!untintedColors.ContainsKey(key))
				{
					untintedColors[key] = (flashBlock.HasColor(ColorProperty) ? flashBlock.GetColor(ColorProperty) : ((key.sharedMaterial != null && key.sharedMaterial.HasProperty(ColorProperty)) ? key.sharedMaterial.GetColor(ColorProperty) : Color.white));
				}
				flashBlock.SetColor(ColorProperty, new Color(1f, 0.35f, 0.35f, 1f));
				key.SetPropertyBlock(flashBlock);
			}
			else if (untintedColors.TryGetValue(key, out value))
			{
				RestoreTint(key, value);
				untintedColors.Remove(key);
			}
		}
		wasInvisible = flag;
	}

	private void RestoreTint(Renderer renderer, Color color)
	{
		if (!(renderer == null))
		{
			SpriteRenderer spriteRenderer = renderer as SpriteRenderer;
			if (spriteRenderer != null)
			{
				spriteRenderer.color = color;
				return;
			}
			renderer.GetPropertyBlock(flashBlock);
			flashBlock.SetColor(ColorProperty, color);
			renderer.SetPropertyBlock(flashBlock);
		}
	}

	private void RestoreTints()
	{
		foreach (KeyValuePair<Renderer, Color> untintedColor in untintedColors)
		{
			RestoreTint(untintedColor.Key, untintedColor.Value);
		}
		untintedColors.Clear();
	}

	private static string EffectId(string id)
	{
		if (!id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			return id;
		}
		return id.Substring(10);
	}

	public int Amplifier(string id)
	{
		if (!effects.TryGetValue(EffectId(id), out var value))
		{
			return -1;
		}
		return value.amplifier;
	}

	public bool GiveEffect(string id, int durationTicks, int amplifier, bool hideParticles = false)
	{
		id = EffectId(id);
		amplifier = Mathf.Clamp(amplifier, 0, 255);
		if (!inMode || IsDead || (id == "weakness" && EntityId == "minecraft:parched") || MinecraftEntityWorld.IsBoss(EntityId) || (id == "poison" && MinecraftEntityWorld.IsSpider(EntityId)) || (id == "wither" && EntityId == "minecraft:wither_skeleton"))
		{
			return false;
		}
		if (id == "instant_health")
		{
			if (undead)
			{
				Damage(6 << amplifier, base.transform.position, bypassArmor: true);
			}
			else
			{
				Heal(Math.Max(4 << amplifier, 0));
			}
			return true;
		}
		if (id == "instant_damage")
		{
			if (undead)
			{
				Heal(Math.Max(4 << amplifier, 0));
			}
			else
			{
				Damage(6 << amplifier, base.transform.position, bypassArmor: true);
			}
			return true;
		}
		switch (id)
		{
		default:
			return false;
		case "regeneration":
		case "poison":
		case "wither":
		case "resistance":
		case "fire_resistance":
		case "strength":
		case "weakness":
		case "speed":
		case "slowness":
		case "health_boost":
		case "absorption":
		case "invisibility":
		case "levitation":
		case "slow_falling":
		case "water_breathing":
		case "nausea":
		case "hunger":
		{
			if ((id == "poison" || id == "regeneration") && undead)
			{
				return false;
			}
			Effect effect = new Effect
			{
				ticks = ((durationTicks == -1) ? (-1) : Math.Max(1, durationTicks)),
				amplifier = amplifier
			};
			if (!effects.TryGetValue(id, out var value))
			{
				effects[id] = effect;
			}
			else
			{
				MergeEffect(value, effect);
			}
			if (id == "health_boost")
			{
				MaxHealth = baseMaximum + (float)(4 * (Amplifier(id) + 1));
			}
			if (id == "absorption")
			{
				absorption = Mathf.Max(absorption, 4 * (amplifier + 1));
			}
			if (id == "levitation")
			{
				knockbackMoving = true;
				floorY = base.transform.position.y;
				if (agent != null)
				{
					agent.updatePosition = false;
				}
			}
			return true;
		}
		}
	}

	public int ClearEffects(string id = null)
	{
		int result;
		if (id == null)
		{
			result = effects.Count;
			effects.Clear();
		}
		else
		{
			result = (effects.Remove(EffectId(id)) ? 1 : 0);
		}
		MaxHealth = baseMaximum + (float)(4 * (Amplifier("health_boost") + 1));
		Health = Mathf.Min(Health, MaxHealth);
		if (Amplifier("absorption") < 0)
		{
			absorption = 0f;
		}
		if (agent != null && Amplifier("speed") < 0 && Amplifier("slowness") < 0)
		{
			agent.speed = originalAgentSpeed;
		}
		return result;
	}

	private void TickEffects()
	{
		effectTick++;
		expired.Clear();
		foreach (KeyValuePair<string, Effect> effect in effects)
		{
			Effect value = effect.Value;
			int num = ((effect.Key == "regeneration") ? 50 : ((effect.Key == "poison") ? 25 : ((effect.Key == "wither") ? 40 : 0)));
			if (num != 0)
			{
				num >>= value.amplifier & 0x1F;
				if (num == 0 || ((value.ticks == -1) ? effectTick : value.ticks) % num == 0)
				{
					if (effect.Key == "regeneration")
					{
						Heal(1f);
					}
					else if (effect.Key != "poison" || Health > 1f)
					{
						Damage(1f, base.transform.position, bypassArmor: true);
					}
				}
			}
			DecrementEffect(value);
			if (value.ticks == 0)
			{
				if (value.hidden != null)
				{
					Effect hidden = value.hidden;
					value.ticks = hidden.ticks;
					value.amplifier = hidden.amplifier;
					value.hidden = hidden.hidden;
				}
				if (value.ticks == 0)
				{
					expired.Add(effect.Key);
				}
			}
		}
		foreach (string item in expired)
		{
			ClearEffects(item);
		}
		MaxHealth = baseMaximum + (float)(4 * (Amplifier("health_boost") + 1));
		Health = Mathf.Min(Health, MaxHealth);
	}

	private static bool Shorter(Effect a, Effect b)
	{
		if (a.ticks != -1)
		{
			if (b.ticks != -1)
			{
				return a.ticks < b.ticks;
			}
			return true;
		}
		return false;
	}

	private static void MergeEffect(Effect a, Effect b)
	{
		if (b.amplifier > a.amplifier)
		{
			if (Shorter(b, a))
			{
				a.hidden = a.Clone();
			}
			a.amplifier = b.amplifier;
			a.ticks = b.ticks;
		}
		else if (Shorter(a, b))
		{
			if (b.amplifier == a.amplifier)
			{
				a.ticks = b.ticks;
			}
			else if (a.hidden == null)
			{
				a.hidden = b.Clone();
			}
			else
			{
				MergeEffect(a.hidden, b);
			}
		}
	}

	private static void DecrementEffect(Effect e)
	{
		if (e.hidden != null)
		{
			DecrementEffect(e.hidden);
		}
		if (e.ticks > 0)
		{
			e.ticks--;
		}
	}

	private void OnDestroy()
	{
		all.Remove(this);
	}

	private void TickPowderSnow()
	{
		if (owner == null)
		{
			return;
		}
		if (snowMotor == null)
		{
			snowMotor = owner.GetComponent<MinecraftPlayerController>();
		}
		if (snowWorld == null)
		{
			snowWorld = owner.GetComponent<MinecraftBlockWorld>();
		}
		if (snowMotor == null || snowWorld == null)
		{
			return;
		}
		MinecraftPlayerController minecraftPlayerController = snowMotor;
		MinecraftBlockWorld minecraftBlockWorld = snowWorld;
		Bounds bodyBounds = BodyBounds;
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(bodyBounds.min + Vector3.one * 0.0001f);
		Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(bodyBounds.max - Vector3.one * 0.0001f);
		InPowderSnow = false;
		for (int i = vector3Int.x; i <= vector3Int2.x; i++)
		{
			if (InPowderSnow)
			{
				break;
			}
			for (int j = vector3Int.y; j <= vector3Int2.y; j++)
			{
				if (InPowderSnow)
				{
					break;
				}
				for (int k = vector3Int.z; k <= vector3Int2.z; k++)
				{
					if (minecraftBlockWorld.BlockAt(new Vector3Int(i, j, k))?.blockId == "minecraft:powder_snow")
					{
						InPowderSnow = true;
						break;
					}
				}
			}
		}
		SnowFeetInside = minecraftBlockWorld.BlockAt(MinecraftBlockWorld.WorldCell(FeetPosition + Vector3.up * 0.0001f))?.blockId == "minecraft:powder_snow";
		if (powderActor == null && IsRuntimeSpawned)
		{
			powderActor = owner.GetComponent<MinecraftEntityWorld>()?.FindActor(this);
		}
		MinecraftEntityWorld.Actor actor = powderActor;
		CanWalkOnPowderSnow = EntityId == "minecraft:rabbit" || EntityId == "minecraft:endermite" || EntityId == "minecraft:silverfish" || EntityId == "minecraft:fox";
		bool flag = false;
		if (actor != null)
		{
			foreach (MinecraftItemStack item in actor.piglinArmor)
			{
				if (item != null && !item.IsEmpty && item.id.StartsWith("minecraft:leather_", StringComparison.Ordinal))
				{
					flag = true;
					if (item.id == "minecraft:leather_boots")
					{
						CanWalkOnPowderSnow = true;
					}
				}
			}
			if (actor.mountArmor != null && !actor.mountArmor.IsEmpty && actor.mountArmor.id == "minecraft:leather_horse_armor")
			{
				flag = true;
			}
		}
		bool flag2 = flag || EntityId == "minecraft:skeleton" || EntityId == "minecraft:stray" || EntityId == "minecraft:polar_bear" || EntityId == "minecraft:snow_golem" || EntityId == "minecraft:wither";
		FrozenTicks = ((InPowderSnow && !flag2) ? Mathf.Min(140, FrozenTicks + 1) : Mathf.Max(0, FrozenTicks - 2));
		if (!flag2 && FrozenTicks >= 140 && effectTick % 40 == 0)
		{
			int num = ((!(EntityId == "minecraft:strider") && !(EntityId == "minecraft:blaze") && !(EntityId == "minecraft:magma_cube")) ? 1 : 5);
			DamageByType(num, null, "minecraft:freeze", playerSource: false);
		}
		if (InPowderSnow && IsBurning)
		{
			if (MinecraftCommandRules.GetBool("mob_griefing"))
			{
				minecraftBlockWorld.MeltPowderSnow(new DBox(minecraftPlayerController.ToBlocks(bodyBounds.min), minecraftPlayerController.ToBlocks(bodyBounds.max)));
			}
			Extinguish();
		}
	}

	private void ApplyNativePowderSpeed()
	{
		if (agent == null || !agent.enabled || IsDead)
		{
			return;
		}
		if (!SnowFeetInside && FrozenTicks <= 0)
		{
			if (powderSpeedApplied && Mathf.Approximately(agent.speed, powderLastSpeed))
			{
				agent.speed = powderBaseSpeed;
			}
			powderSpeedApplied = false;
			return;
		}
		if (!powderSpeedApplied || !Mathf.Approximately(agent.speed, powderLastSpeed))
		{
			powderBaseSpeed = agent.speed;
		}
		float num = ((snowMotor != null) ? snowMotor.unitsPerBlock : 2.5f);
		agent.speed = (powderLastSpeed = Mathf.Max(0f, powderBaseSpeed - FrostSpeedPenalty * 20f * num) * (SnowFeetInside ? 0.9f : 1f));
		powderSpeedApplied = true;
	}
}
