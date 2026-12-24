using UnityEngine;

public class MinecraftBodyProxy : MonoBehaviour
{
	public MinecraftPlayerController owner;

	public Vector3 lastSyncedPosition;

	private void OnTriggerEnter(Collider other)
	{
		if (owner != null && owner.isActive)
		{
			owner.gameObject.SendMessage("OnTriggerEnter", other, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (owner != null && owner.isActive)
		{
			owner.gameObject.SendMessage("OnTriggerStay", other, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (owner != null && owner.isActive)
		{
			owner.gameObject.SendMessage("OnTriggerExit", other, SendMessageOptions.DontRequireReceiver);
		}
	}
}
