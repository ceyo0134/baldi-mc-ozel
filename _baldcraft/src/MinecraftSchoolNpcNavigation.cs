using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(250)]
[DisallowMultipleComponent]
public sealed class MinecraftSchoolNpcNavigation : MonoBehaviour
{
	private const int FloorArea = 0;

	private const int RouteArea = 3;

	private const float RouteCost = 1f;

	private const float DistantFloorCost = 30f;

	private const float CloseDistance = 15f;

	private const float LeaveDistance = 20f;

	private NavMeshAgent agent;

	private MinecraftNpcHealth health;

	private BaldiScript baldi;

	private PrincipalScript principal;

	private PlaytimeScript playtime;

	private FirstPrizeScript firstPrize;

	private CraftersScript crafters;

	private bool applied;

	private bool closePursuit;

	private int originalMask;

	private float originalFloorCost;

	private float originalRouteCost;

	public static void Ensure(MinecraftNpcHealth npc)
	{
		if (!(npc == null) && npc.IsSchoolNpc && !(npc.GetComponent<NavMeshAgent>() == null) && npc.GetComponent<MinecraftSchoolNpcNavigation>() == null)
		{
			npc.gameObject.AddComponent<MinecraftSchoolNpcNavigation>();
		}
	}

	private void Awake()
	{
		agent = GetComponent<NavMeshAgent>();
		health = GetComponent<MinecraftNpcHealth>();
		baldi = GetComponent<BaldiScript>();
		principal = GetComponent<PrincipalScript>();
		playtime = GetComponent<PlaytimeScript>();
		firstPrize = GetComponent<FirstPrizeScript>();
		crafters = GetComponent<CraftersScript>();
	}

	private void LateUpdate()
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (agent == null || health == null || !health.IsSchoolNpc || instance == null || !instance.isMinecraftMode || !MinecraftSchoolNavigationData.IsAvailable)
		{
			Restore();
		}
		else
		{
			if (instance.WorldPaused || !health.IsAvailable || health.IsDead || health.IsMounted || health.PhysicsOwnsMotion || !agent.isActiveAndEnabled || !agent.updatePosition)
			{
				return;
			}
			Vector3 vector = instance.transform.position - base.transform.position;
			vector.y = 0f;
			float num = (closePursuit ? 20f : 15f);
			bool flag = IsChasingPlayer() && vector.sqrMagnitude <= num * num;
			if (!applied || flag != closePursuit)
			{
				if (!applied)
				{
					originalMask = agent.areaMask;
					originalFloorCost = agent.GetAreaCost(0);
					originalRouteCost = agent.GetAreaCost(3);
					applied = true;
					agent.areaMask = originalMask | 1 | 8;
					agent.SetAreaCost(3, 1f);
				}
				closePursuit = flag;
				agent.SetAreaCost(0, closePursuit ? 1f : 30f);
				RepathCurrentDestination();
			}
		}
	}

	private bool IsChasingPlayer()
	{
		if (baldi != null && baldi.isActiveAndEnabled && baldi.db)
		{
			return true;
		}
		if (principal != null && principal.isActiveAndEnabled && principal.angry)
		{
			return true;
		}
		if (playtime != null && playtime.isActiveAndEnabled && playtime.playerSeen && playtime.playCool <= 0f && (playtime.ps == null || !playtime.ps.jumpRope))
		{
			return true;
		}
		if (firstPrize != null && firstPrize.isActiveAndEnabled && firstPrize.playerSeen && firstPrize.crazyTime <= 0f)
		{
			return true;
		}
		if (crafters != null && crafters.isActiveAndEnabled)
		{
			return crafters.angry;
		}
		return false;
	}

	private void RepathCurrentDestination()
	{
		if (agent.isActiveAndEnabled && agent.isOnNavMesh && agent.hasPath && !agent.pathPending)
		{
			Vector3 destination = agent.destination;
			if (!float.IsNaN(destination.x) && !float.IsInfinity(destination.x) && !float.IsNaN(destination.y) && !float.IsInfinity(destination.y) && !float.IsNaN(destination.z) && !float.IsInfinity(destination.z))
			{
				agent.SetDestination(destination);
			}
		}
	}

	private void Restore()
	{
		if (applied)
		{
			applied = false;
			closePursuit = false;
			if (!(agent == null))
			{
				agent.areaMask = originalMask;
				agent.SetAreaCost(0, originalFloorCost);
				agent.SetAreaCost(3, originalRouteCost);
			}
		}
	}

	private void OnDisable()
	{
		Restore();
	}

	private void OnDestroy()
	{
		Restore();
	}
}
