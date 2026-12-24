using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(-2000)]
public sealed class MinecraftNativeNpcClone : MonoBehaviour
{
	private static readonly List<MinecraftNativeNpcClone> clones = new List<MinecraftNativeNpcClone>();

	private MinecraftIntegrationManager manager;

	private MinecraftEntityWorld world;

	private MinecraftEntityWorld.Actor actor;

	private NavMeshAgent agent;

	private GameObject wanderObject;

	private readonly List<Behaviour> logic = new List<Behaviour>();

	private Vector3 pivot;

	private bool initialized;

	private PlaytimeScript playtime;

	private BullyScript bully;

	private PlaytimeScript originalPlaytime;

	private NavMeshAgent originalSweep;

	private NavMeshAgent originalPrize;

	private Transform originalPrizeTransform;

	private JumpRopeScript rope;

	public MinecraftNpcHealth Health { get; private set; }

	public bool NavigationReady { get; private set; }

	public Vector3 FeetPosition => base.transform.position - pivot;

	public Bounds MovementBounds
	{
		get
		{
			Bounds bodyBounds = Health.BodyBounds;
			Vector3 min = bodyBounds.min;
			Vector3 max = bodyBounds.max;
			min.y = FeetPosition.y;
			max.y = Mathf.Max(max.y, min.y + 0.01f);
			bodyBounds.SetMinMax(min, max);
			return bodyBounds;
		}
	}

	public static MinecraftNativeNpcClone Create(MinecraftEntityWorld world, MinecraftNpcHealth template, Transform parent, Vector3 feet)
	{
		GameObject gameObject = new GameObject("Native NPC initialization");
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		gameObject.SetActive(value: false);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(template.gameObject, gameObject.transform);
		gameObject2.name = template.gameObject.name;
		gameObject2.SetActive(value: false);
		template.RestoreClonePresentation(gameObject2);
		if (!gameObject2.TryGetComponent<MinecraftNativeNpcClone>(out var component))
		{
			component = gameObject2.AddComponent<MinecraftNativeNpcClone>();
		}
		if (!gameObject2.TryGetComponent<MinecraftNpcHealth>(out var component2))
		{
			component2 = gameObject2.AddComponent<MinecraftNpcHealth>();
		}
		component.world = world;
		component.manager = world.GetComponent<MinecraftIntegrationManager>();
		component.Health = component2;
		component.Health.Configure(template.EntityId.Substring(7));
		component.Health.IsRuntimeSpawned = true;
		component.agent = gameObject2.GetComponent<NavMeshAgent>();
		if (component.agent != null)
		{
			component.agent.enabled = false;
			component.pivot = Vector3.up * component.agent.baseOffset * Mathf.Abs(gameObject2.transform.lossyScale.y);
			component.agent.updatePosition = true;
		}
		else
		{
			component.pivot = Vector3.up * (gameObject2.transform.position.y - MinecraftNpcHealth.SpawnGeometry(gameObject2).min.y);
		}
		MonoBehaviour[] componentsInChildren = gameObject2.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren)
		{
			if (IsNativeLogic(monoBehaviour))
			{
				component.logic.Add(monoBehaviour);
				monoBehaviour.enabled = false;
			}
		}
		component.ConfigureReferences(template, parent);
		gameObject2.transform.SetParent(parent, worldPositionStays: true);
		gameObject2.transform.position = feet + component.pivot;
		component.initialized = true;
		gameObject2.SetActive(value: true);
		component.TryBindNavigation();
		if (component.agent == null)
		{
			component.SetLogic(value: true);
		}
		UnityEngine.Object.Destroy(gameObject);
		return component;
	}

	private static bool IsNativeLogic(MonoBehaviour behaviour)
	{
		if (!(behaviour is BaldiScript) && !(behaviour is PrincipalScript) && !(behaviour is PlaytimeScript) && !(behaviour is BullyScript) && !(behaviour is FirstPrizeScript) && !(behaviour is SweepScript))
		{
			return behaviour is CraftersScript;
		}
		return true;
	}

	public static Vector3 PlayerSightDirection(Transform player, Vector3 origin, Vector3 nativeDirection)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode || player != instance.transform || instance.minecraftController == null || instance.minecraftController.Simulation == null)
		{
			return nativeDirection;
		}
		return player.position + Vector3.up * (float)instance.minecraftController.Simulation.Height * instance.minecraftController.unitsPerBlock * 0.5f - origin;
	}

	private void ConfigureReferences(MinecraftNpcHealth template, Transform parent)
	{
		PlayerScript baldiPlayer = manager.BaldiPlayer;
		GameControllerScript gameController = manager.GameController;
		originalPlaytime = gameController.playtimeScript;
		originalSweep = gameController.gottaSweep.GetComponent<NavMeshAgent>();
		originalPrize = gameController.firstPrize.GetComponent<NavMeshAgent>();
		originalPrizeTransform = gameController.firstPrize.transform;
		rope = baldiPlayer.jumpRopeScreen.GetComponentInChildren<JumpRopeScript>(includeInactive: true);
		AILocationSelectorScript aILocationSelectorScript = null;
		foreach (Behaviour item in logic)
		{
			FieldInfo field = item.GetType().GetField("wanderer");
			if (field != null)
			{
				aILocationSelectorScript = field.GetValue(item) as AILocationSelectorScript;
				if (aILocationSelectorScript != null)
				{
					break;
				}
			}
		}
		AILocationSelectorScript aILocationSelectorScript2 = null;
		if (aILocationSelectorScript != null)
		{
			wanderObject = new GameObject(base.gameObject.name + " private wander target");
			wanderObject.transform.SetParent(parent, worldPositionStays: false);
			aILocationSelectorScript2 = wanderObject.AddComponent<AILocationSelectorScript>();
			aILocationSelectorScript2.newLocation = (Transform[])aILocationSelectorScript.newLocation.Clone();
			aILocationSelectorScript2.ambience = aILocationSelectorScript.ambience;
			wanderObject.transform.position = aILocationSelectorScript.transform.position;
		}
		foreach (Behaviour item2 in logic)
		{
			Type type = item2.GetType();
			FieldInfo field2 = type.GetField("player");
			if (field2 != null && field2.FieldType == typeof(Transform))
			{
				field2.SetValue(item2, manager.transform);
			}
			FieldInfo field3 = type.GetField("gc");
			if (field3 != null)
			{
				field3.SetValue(item2, gameController);
			}
			FieldInfo field4 = type.GetField("ps");
			if (field4 != null)
			{
				field4.SetValue(item2, baldiPlayer);
			}
			FieldInfo field5 = type.GetField("playerScript");
			if (field5 != null)
			{
				field5.SetValue(item2, baldiPlayer);
			}
			FieldInfo field6 = type.GetField("wanderer");
			if (field6 != null && aILocationSelectorScript2 != null)
			{
				field6.SetValue(item2, aILocationSelectorScript2);
			}
			FieldInfo field7 = type.GetField("wanderTarget");
			if (field7 != null && aILocationSelectorScript2 != null)
			{
				field7.SetValue(item2, aILocationSelectorScript2.transform);
			}
		}
		BaldiScript component = GetComponent<BaldiScript>();
		if (component != null)
		{
			component.endless = false;
			component.db = false;
			component.coolDown = 0f;
		}
		playtime = GetComponent<PlaytimeScript>();
		bully = GetComponent<BullyScript>();
		if (playtime != null)
		{
			playtime.playerSeen = (playtime.playerSpotted = (playtime.jumpRopeStarted = (playtime.disappointed = false)));
			playtime.coolDown = (playtime.playCool = 0f);
		}
		if (bully != null)
		{
			bully.guilt = 0f;
			bully.activeTime = 0f;
			bully.spoken = false;
		}
		PrincipalScript component2 = GetComponent<PrincipalScript>();
		if (component2 != null)
		{
			component2.angry = (component2.seesRuleBreak = (component2.bullySeen = (component2.inOffice = false)));
			component2.coolDown = (component2.timeSeenRuleBreak = 0f);
		}
		FirstPrizeScript component3 = GetComponent<FirstPrizeScript>();
		if (component3 != null)
		{
			component3.playerSeen = (component3.hugAnnounced = false);
			component3.crazyTime = (component3.autoBrakeCool = 0f);
			component3.currentSpeed = component3.normSpeed;
		}
		SweepScript component4 = GetComponent<SweepScript>();
		if (component4 != null)
		{
			component4.active = false;
			component4.wanders = 0;
			component4.coolDown = 0f;
		}
		CraftersScript component5 = GetComponent<CraftersScript>();
		if (component5 != null)
		{
			component5.cc = baldiPlayer.cc;
			component5.playerCamera = manager.minecraftCamera.transform;
			component5.angry = (component5.gettingAngry = false);
			component5.anger = 0f;
		}
	}

	public void BindActor(MinecraftEntityWorld.Actor value)
	{
		actor = value;
	}

	private void OnEnable()
	{
		if (!clones.Contains(this))
		{
			clones.Add(this);
		}
		NavigationReady = false;
	}

	private IEnumerator Start()
	{
		yield return null;
		if (bully != null)
		{
			bully.active = true;
			bully.activeTime = 0f;
			bully.waitTime = 0f;
			bully.spoken = false;
		}
	}

	private void Update()
	{
		if (initialized && !(manager == null))
		{
			bool flag = manager.isMinecraftMode && !manager.WorldPaused && !Health.IsDead && !Health.PhysicsOwnsMotion && !(actor?.CommandNoAI ?? false);
			if (actor != null && actor.CommandNoAI && agent != null && agent.enabled && agent.isOnNavMesh)
			{
				agent.isStopped = true;
			}
			if (flag && agent != null && !NavigationReady)
			{
				TryBindNavigation();
			}
			SetLogic(flag && (agent == null || NavigationReady));
			if (playtime != null && manager.BaldiPlayer.playtime == playtime && !manager.BaldiPlayer.jumpRope)
			{
				RestorePlayerReferences();
			}
		}
	}

	private void SetLogic(bool value)
	{
		value &= !(actor?.CommandNoAI ?? false);
		foreach (Behaviour item in logic)
		{
			if (item != null && item.enabled != value)
			{
				item.enabled = value;
			}
		}
	}

	public void TryBindNavigation()
	{
		if (!initialized || agent == null || Health.IsMounted || Health.IsDead)
		{
			return;
		}
		if (agent.enabled && agent.isOnNavMesh)
		{
			NavigationReady = true;
			SetLogic(manager.isMinecraftMode && !manager.WorldPaused && !Health.PhysicsOwnsMotion);
			return;
		}
		NavigationReady = false;
		Vector3 feetPosition = FeetPosition;
		float unitsPerBlock = manager.minecraftController.unitsPerBlock;
		NavMeshQueryFilter navMeshQueryFilter = default(NavMeshQueryFilter);
		navMeshQueryFilter.agentTypeID = agent.agentTypeID;
		navMeshQueryFilter.areaMask = agent.areaMask;
		NavMeshQueryFilter filter = navMeshQueryFilter;
		if (!NavMesh.SamplePosition(feetPosition, out var hit, unitsPerBlock * 0.5f, filter) || Mathf.Abs(hit.position.y - feetPosition.y) > 0.12f * unitsPerBlock)
		{
			return;
		}
		Vector3 position = base.transform.position;
		base.transform.position = hit.position + pivot;
		agent.enabled = true;
		if (!agent.isOnNavMesh || !agent.Warp(base.transform.position))
		{
			agent.enabled = false;
			base.transform.position = position;
			return;
		}
		agent.updatePosition = true;
		agent.isStopped = false;
		if (actor != null)
		{
			actor.motionReady = false;
			actor.vertical = 0f;
			actor.vx = (actor.vz = 0f);
		}
		NavigationReady = true;
		SetLogic(manager.isMinecraftMode && !manager.WorldPaused && !Health.PhysicsOwnsMotion);
	}

	public void SimulateTick()
	{
		if (initialized && base.gameObject.activeInHierarchy && !Health.IsDead && !Health.PhysicsOwnsMotion)
		{
			if (agent != null && (!agent.enabled || !agent.isOnNavMesh))
			{
				NavigationReady = false;
				SetLogic(value: false);
				world.TickNativeGravity(actor);
			}
			else if (agent == null && bully == null)
			{
				world.TickNativeGravity(actor);
			}
		}
	}

	private void OnDisable()
	{
		clones.Remove(this);
		RestorePlayerReferences(force: true);
	}

	private void OnDestroy()
	{
		clones.Remove(this);
		if (wanderObject != null)
		{
			UnityEngine.Object.Destroy(wanderObject);
		}
		RestorePlayerReferences(force: true);
	}

	private void RestorePlayerReferences(bool force = false)
	{
		if (manager == null || manager.BaldiPlayer == null)
		{
			return;
		}
		PlayerScript baldiPlayer = manager.BaldiPlayer;
		if (playtime != null && baldiPlayer.playtime == playtime && (force || !baldiPlayer.jumpRope))
		{
			if (force && manager.isMinecraftMode && baldiPlayer.jumpRope)
			{
				baldiPlayer.DeactivateJumpRope();
			}
			baldiPlayer.playtime = originalPlaytime;
			if (rope != null && rope.playtime == playtime)
			{
				rope.playtime = originalPlaytime;
			}
		}
		if (agent != null && baldiPlayer.gottaSweep == agent)
		{
			baldiPlayer.sweeping = false;
			baldiPlayer.gottaSweep = originalSweep;
		}
		if (agent != null && baldiPlayer.firstPrize == agent)
		{
			baldiPlayer.hugging = false;
			baldiPlayer.firstPrize = originalPrize;
			baldiPlayer.firstPrizeTransform = originalPrizeTransform;
		}
	}

	public static bool PlayerContact(PlayerScript player, Collider other, int phase)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode || other == null)
		{
			return false;
		}
		MinecraftNativeNpcClone componentInParent = other.GetComponentInParent<MinecraftNativeNpcClone>();
		if (componentInParent == null)
		{
			return false;
		}
		if (phase == 2)
		{
			componentInParent.RestorePlayerReferences();
			return true;
		}
		if (!componentInParent.Health.IsAvailable || componentInParent.Health.IsMounted || instance.isCreative || instance.isSpectator)
		{
			return true;
		}
		if (componentInParent.Health.EntityId == "school:baldi")
		{
			return MinecraftCombat.HandleContact(other);
		}
		if (phase == 0 && componentInParent.playtime != null && !player.jumpRope && componentInParent.playtime.playCool <= 0f)
		{
			player.playtime = componentInParent.playtime;
			if (componentInParent.rope != null)
			{
				componentInParent.rope.playtime = componentInParent.playtime;
			}
			player.ActivateJumpRope();
			return true;
		}
		if (phase == 1 && componentInParent.GetComponent<SweepScript>() != null)
		{
			player.gottaSweep = componentInParent.agent;
			player.sweeping = true;
			player.sweepingFailsave = 1f;
		}
		if (phase == 1 && componentInParent.GetComponent<FirstPrizeScript>() != null && componentInParent.agent != null && componentInParent.agent.velocity.magnitude > 5f)
		{
			player.firstPrize = componentInParent.agent;
			player.firstPrizeTransform = componentInParent.transform;
			player.hugging = true;
			player.sweepingFailsave = 1f;
		}
		return true;
	}

	public static void ForwardBaldi(BaldiScript source, string action, float value = 0f, Vector3 location = default(Vector3))
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode || source.GetComponent<MinecraftNativeNpcClone>() != null)
		{
			return;
		}
		foreach (MinecraftNativeNpcClone clone in clones)
		{
			if (clone == null || !clone.Health.IsAvailable)
			{
				continue;
			}
			BaldiScript component = clone.GetComponent<BaldiScript>();
			if (component == null)
			{
				continue;
			}
			switch (action)
			{
			case "anger":
				component.GetAngry(value);
				break;
			case "temporary":
				component.GetTempAngry(value);
				break;
			case "hear":
				if (clone.NavigationReady)
				{
					component.Hear(location, value);
				}
				break;
			case "silence":
				if (clone.NavigationReady)
				{
					component.ActivateAntiHearing(value);
				}
				break;
			}
		}
	}

	public static void ForwardCrafters(Vector3 position, bool flee)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode)
		{
			return;
		}
		foreach (MinecraftNativeNpcClone clone in clones)
		{
			if (clone != null && clone.NavigationReady && clone.Health.IsAvailable)
			{
				clone.GetComponent<CraftersScript>()?.GiveLocation(position, flee);
			}
		}
	}

	public static BullyScript VisibleGuiltyBully(PrincipalScript principal)
	{
		BullyScript result = null;
		float num = float.PositiveInfinity;
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item == null || !item.IsAvailable || item.IsMounted || item.EntityId != "school:bully")
			{
				continue;
			}
			BullyScript component = item.GetComponent<BullyScript>();
			if (!(component == null) && component.active && !(component.guilt <= 0f))
			{
				Vector3 direction = component.transform.position - principal.transform.position;
				float sqrMagnitude = direction.sqrMagnitude;
				if (!(sqrMagnitude >= num) && Physics.Raycast(principal.transform.position, direction, out var hitInfo, Mathf.Sqrt(sqrMagnitude) + 0.01f, 769, QueryTriggerInteraction.Collide) && hitInfo.collider.GetComponentInParent<BullyScript>() == component)
				{
					result = component;
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}

	public static void AppendBlockingShapes(DBox region, List<DBox> shapes)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode)
		{
			return;
		}
		GameObject gameObject = ((instance.GameController != null) ? instance.GameController.bully : null);
		if (gameObject != null)
		{
			AppendBully(gameObject, instance.minecraftController, region, shapes);
		}
		foreach (MinecraftNativeNpcClone clone in clones)
		{
			if (clone != null && clone.bully != null)
			{
				AppendBully(clone.gameObject, instance.minecraftController, region, shapes);
			}
		}
	}

	private static void AppendBully(GameObject root, MinecraftPlayerController motor, DBox region, List<DBox> shapes)
	{
		if (!root.activeInHierarchy)
		{
			return;
		}
		MinecraftNpcHealth component = root.GetComponent<MinecraftNpcHealth>();
		if (component != null && (component.IsDead || component.IsMounted))
		{
			return;
		}
		BoxCollider[] componentsInChildren = root.GetComponentsInChildren<BoxCollider>();
		foreach (BoxCollider boxCollider in componentsInChildren)
		{
			if (boxCollider.enabled && !boxCollider.isTrigger)
			{
				Bounds bounds = new Bounds(boxCollider.center, boxCollider.size);
				Bounds bounds2 = new Bounds(boxCollider.transform.TransformPoint(bounds.center), Vector3.zero);
				for (int j = 0; j < 8; j++)
				{
					bounds2.Encapsulate(boxCollider.transform.TransformPoint(bounds.center + Vector3.Scale(bounds.extents, new Vector3((((uint)j & (true ? 1u : 0u)) != 0) ? 1 : (-1), (((uint)j & 2u) != 0) ? 1 : (-1), (((uint)j & 4u) != 0) ? 1 : (-1)))));
				}
				DBox dBox = new DBox(motor.ToBlocks(bounds2.min), motor.ToBlocks(bounds2.max));
				if (region.Intersects(dBox))
				{
					shapes.Add(dBox);
				}
			}
		}
	}
}
