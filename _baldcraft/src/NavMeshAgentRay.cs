using UnityEngine;
using UnityEngine.AI;

public class NavMeshAgentRay : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private NavMeshAgent agent;

	[Header("Settings")]
	[SerializeField]
	private bool showPath = true;

	[SerializeField]
	private Color pathColor = Color.red;

	[SerializeField]
	private float pathWidth = 15f;
}
