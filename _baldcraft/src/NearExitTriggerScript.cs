using UnityEngine;

public class NearExitTriggerScript : MonoBehaviour
{
	public GameControllerScript gc;

	public EntranceScript es;

	private void OnTriggerEnter(Collider other)
	{
		TryReach(other);
	}

	private void OnTriggerStay(Collider other)
	{
		TryReach(other);
	}

	private void TryReach(Collider other)
	{
		if (gc != null && gc.TryReachExit(es, other))
		{
			es.Lower();
			if (gc.baldiScrpt.isActiveAndEnabled)
			{
				gc.baldiScrpt.Hear(base.transform.position, 8f);
			}
		}
	}
}
