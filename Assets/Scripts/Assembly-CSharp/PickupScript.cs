using UnityEngine;

public class PickupScript : MonoBehaviour
{
	public GameControllerScript gc;

	public Transform player;

	private void Update()
	{
		if (MinecraftInteract.InteractPressed() && Time.timeScale != 0f && MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit) && hit.collider.GetComponentInParent<PickupScript>() == this)
		{
			if ((hit.transform.name == "Pickup_EnergyFlavoredZestyBar") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(1);
			}
			else if ((hit.transform.name == "Pickup_YellowDoorLock") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(2);
			}
			else if ((hit.transform.name == "Pickup_Key") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(3);
			}
			else if ((hit.transform.name == "Pickup_BSODA") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(4);
			}
			else if ((hit.transform.name == "Pickup_Quarter") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(5);
			}
			else if ((hit.transform.name == "Pickup_Tape") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(6);
			}
			else if ((hit.transform.name == "Pickup_AlarmClock") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(7);
			}
			else if ((hit.transform.name == "Pickup_WD-3D") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(8);
			}
			else if ((hit.transform.name == "Pickup_SafetyScissors") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(9);
			}
			else if ((hit.transform.name == "Pickup_BigBoots") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(10);
			}
			else if ((hit.transform.name == "Pickup_Teleporter") & MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, 10f))
			{
				hit.transform.gameObject.SetActive(value: false);
				gc.CollectItem(11);
			}
		}
	}
}
