using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftBannerMotion : MonoBehaviour
{
	private Transform cloth;

	private MinecraftPlacedBlock block;

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private bool dirty;

	public void Initialize(Transform flag, MinecraftPlacedBlock placed)
	{
		cloth = flag;
		block = placed;
		manager = MinecraftIntegrationManager.Instance;
		world = ((manager != null) ? manager.GetComponent<MinecraftBlockWorld>() : null);
		if (world != null)
		{
			world.Changed += Changed;
		}
	}

	private void Changed(Vector3Int cell)
	{
		if (!(block == null))
		{
			Vector3Int vector3Int = SupportCell();
			if (cell == vector3Int)
			{
				dirty = true;
			}
		}
	}

	private Vector3Int SupportCell()
	{
		return block.cell + (MinecraftBanner.IsWall(block.blockId) ? (-MinecraftPlacementStates.Direction(MinecraftBanner.Value(block.state, "facing", "north"))) : Vector3Int.down);
	}

	public void RefreshPose()
	{
		if (!(cloth == null) && !(block == null) && !(manager == null))
		{
			MinecraftPlayerController minecraftController = manager.minecraftController;
			long ticks = ((minecraftController != null && minecraftController.Simulation != null) ? minecraftController.Simulation.ticks : 0);
			cloth.localRotation = Quaternion.AngleAxis(MinecraftBanner.ClothAngle(MinecraftBanner.Phase(block.cell, ticks, (minecraftController != null) ? minecraftController.RenderAlpha : 0f)), Vector3.right);
		}
	}

	private void LateUpdate()
	{
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		RefreshPose();
		if (!dirty || block == null || world == null)
		{
			return;
		}
		dirty = false;
		if (Supported())
		{
			return;
		}
		List<MinecraftItemStack> drops = MinecraftBlockCatalog.GetDrops(block.blockId, new MinecraftItemStack("minecraft:air", 0), block.state);
		Vector3 worldPosition = MinecraftBlockWorld.CellOrigin(block.cell) + Vector3.one * 2.5f / 2f;
		world.RemoveForPriming(block);
		if (!MinecraftCommandRules.GetBool("block_drops"))
		{
			return;
		}
		foreach (MinecraftItemStack item in drops)
		{
			MinecraftDroppedItem.SpawnAt(manager.GetComponent<MinecraftInventory>(), item, worldPosition);
		}
	}

	private bool Supported()
	{
		Vector3Int vector3Int = SupportCell();
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int);
		if (minecraftPlacedBlock != null)
		{
			return MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state).Count > 0;
		}
		Vector3 origin = MinecraftBlockWorld.CellOrigin(block.cell) + Vector3.one * 2.5f / 2f;
		Vector3 direction = vector3Int - block.cell;
		RaycastHit[] array = Physics.RaycastAll(origin, direction, 1.29f, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null && raycastHit.collider.GetComponentInParent<PlayerScript>() == null && raycastHit.collider.GetComponentInParent<MinecraftBodyProxy>() == null)
			{
				return true;
			}
		}
		return false;
	}

	private void OnDestroy()
	{
		if (world != null)
		{
			world.Changed -= Changed;
		}
	}
}
