using UnityEngine;

public class CraftersTriggerScript : MonoBehaviour
{
	public Transform goTarget;

	public Transform fleeTarget;

	public CraftersScript crafters;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			crafters.GiveLocation(goTarget.position, flee: false);
			MinecraftNativeNpcClone.ForwardCrafters(goTarget.position, flee: false);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			crafters.GiveLocation(fleeTarget.position, flee: true);
			MinecraftNativeNpcClone.ForwardCrafters(fleeTarget.position, flee: true);
		}
	}
}
