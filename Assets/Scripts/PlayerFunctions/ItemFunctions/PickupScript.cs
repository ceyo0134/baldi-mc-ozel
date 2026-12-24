using UnityEngine;

public class PickupScript : MonoBehaviour
{
	private void Update()
	{
		if (MinecraftInteract.InteractPressed() && Time.timeScale != 0f)
		{
			Ray ray = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
			RaycastHit raycastHit;
			if (MinecraftInteract.Raycast(ray, out raycastHit) && raycastHit.collider.GetComponentInParent<PickupScript>() == this)
			{
				if (raycastHit.transform.name == "Pickup_EnergyFlavoredZestyBar" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(1);
				}
				else if (raycastHit.transform.name == "Pickup_YellowDoorLock" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(2);
				}
				else if (raycastHit.transform.name == "Pickup_Key" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(3);
				}
				else if (raycastHit.transform.name == "Pickup_BSODA" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(4);
				}
				else if (raycastHit.transform.name == "Pickup_Quarter" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(5);
				}
				else if (raycastHit.transform.name == "Pickup_Tape" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(6);
				}
				else if (raycastHit.transform.name == "Pickup_AlarmClock" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(7);
				}
				else if (raycastHit.transform.name == "Pickup_WD-3D" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(8);
				}
				else if (raycastHit.transform.name == "Pickup_SafetyScissors" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(9);
				}
				else if (raycastHit.transform.name == "Pickup_BigBoots" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(10);
				}
				else if (raycastHit.transform.name == "Pickup_Teleporter" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, 10f))
				{
					raycastHit.transform.gameObject.SetActive(false);
					gc.CollectItem(11);
				}
			}
		}
	}
	public GameControllerScript gc;
	public Transform player;
}
