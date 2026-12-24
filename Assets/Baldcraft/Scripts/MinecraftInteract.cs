using System;
using UnityEngine;

public static class MinecraftInteract
{
	public static bool HitsDoor(RaycastHit hit, DoorScript door)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode)
		{
			return hit.collider == door.trigger;
		}
		if (!(hit.collider == door.trigger) && !(hit.collider == door.barrier))
		{
			return hit.collider == door.invisibleBarrier;
		}
		return true;
	}

	public static bool SneakHoldingItem()
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode || !MinecraftOptions.GetKey("sneak"))
		{
			return false;
		}
		MinecraftInventory component = instance.GetComponent<MinecraftInventory>();
		if (component != null)
		{
			if (component.Held.IsEmpty)
			{
				return !component.Offhand.IsEmpty;
			}
			return true;
		}
		return false;
	}

	public static bool WithinLegacyRange(Vector3 origin, Vector3 target, float range, bool inclusive = false)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance != null && instance.isMinecraftMode)
		{
			return true;
		}
		float num = Vector3.Distance(origin, target);
		if (!inclusive)
		{
			return num < range;
		}
		return num <= range;
	}

	public static bool InteractPressed(bool held = false)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance != null && instance.isMinecraftMode)
		{
			if (!instance.ActionInputBlocked && !instance.isSpectator)
			{
				MinecraftItemUse component = instance.GetComponent<MinecraftItemUse>();
				if ((object)component == null || !component.SchoolPickupHandledThisFrame)
				{
					if (!held)
					{
						return MinecraftOptions.GetKeyDown("use");
					}
					return MinecraftOptions.GetKey("use");
				}
			}
			return false;
		}
		if (!held)
		{
			return Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact);
		}
		return Singleton<InputManager>.Instance.GetActionKey(InputAction.Interact);
	}

	public static bool Raycast(Ray originalRay, out RaycastHit hit)
	{
		if (MinecraftIntegrationManager.Instance != null && MinecraftIntegrationManager.Instance.isMinecraftMode)
		{
			MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
			if (instance.ActionInputBlocked || instance.isSpectator)
			{
				hit = default(RaycastHit);
				return false;
			}
			MinecraftPlayerController minecraftController = instance.minecraftController;
			MinecraftCamera minecraftCamera = ((instance.minecraftCamera != null) ? instance.minecraftCamera.GetComponent<MinecraftCamera>() : null);
			Ray ray = ((minecraftCamera != null) ? minecraftCamera.InteractionRay() : originalRay);
			MinecraftBlockWorld component = instance.GetComponent<MinecraftBlockWorld>();
			float maxDistance = ((component != null) ? component.EffectiveInteractionRange : (instance.isCreative ? 5f : 4.5f)) * minecraftController.unitsPerBlock;
			RaycastHit[] array = Physics.RaycastAll(ray, maxDistance, -1, QueryTriggerInteraction.Collide);
			Array.Sort(array, (RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance));
			RaycastHit[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RaycastHit raycastHit = array2[i];
				if (!minecraftController.IsSelf(raycastHit.collider) && raycastHit.collider.transform.root.name != "MinecraftRig" && (!raycastHit.collider.isTrigger || !(raycastHit.collider.GetComponent<MinecraftEnvironmentVolume>() != null)))
				{
					hit = raycastHit;
					return true;
				}
			}
			hit = default(RaycastHit);
			return false;
		}
		return Physics.Raycast(originalRay, out hit);
	}
}
