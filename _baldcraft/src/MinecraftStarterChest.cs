using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(1000)]
[DisallowMultipleComponent]
public sealed class MinecraftStarterChest : MonoBehaviour
{
	private bool queued;

	private bool captured;

	private bool finished;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftBlockWorld world;

	private Vector3Int preferred;

	private Vector3Int forward;

	private float deadline;

	private float nextAttempt;

	private readonly List<DBox> supports = new List<DBox>();

	private static readonly Vector3Int[] Directions = new Vector3Int[4]
	{
		Vector3Int.forward,
		Vector3Int.right,
		Vector3Int.back,
		Vector3Int.left
	};

	private static readonly string[] Logs = new string[7] { "oak_log", "spruce_log", "birch_log", "jungle_log", "acacia_log", "dark_oak_log", "mangrove_log" };

	public void Queue()
	{
		if (!finished)
		{
			queued = true;
			base.enabled = true;
		}
	}

	private void Start()
	{
		CaptureSpawn();
	}

	private bool CaptureSpawn()
	{
		if (!queued || captured)
		{
			return captured;
		}
		manager = GetComponent<MinecraftIntegrationManager>();
		motor = GetComponent<MinecraftPlayerController>();
		world = GetComponent<MinecraftBlockWorld>();
		if (manager == null || manager.IsSwitching || motor == null || !motor.isActive || motor.Simulation == null || motor.World == null || world == null)
		{
			return false;
		}
		DVec position = motor.Simulation.position;
		Vector3Int vector3Int = new Vector3Int((int)Math.Floor(position.x), (int)Math.Floor(position.y + 0.0001), (int)Math.Floor(position.z));
		int num = Mathf.FloorToInt(base.transform.eulerAngles.y / 90f + 0.5f) & 3;
		forward = Directions[num];
		preferred = vector3Int + forward + Directions[(num + 1) & 3];
		captured = true;
		deadline = Time.unscaledTime + 5f;
		return true;
	}

	private void Update()
	{
		if (!queued || finished || !CaptureSpawn() || Time.unscaledTime < nextAttempt)
		{
			return;
		}
		nextAttempt = Time.unscaledTime + 0.25f;
		if (TryPlace(preferred))
		{
			Finish();
			return;
		}
		for (int i = 1; i <= 3; i++)
		{
			for (int j = -i; j <= i; j++)
			{
				for (int k = -i; k <= i; k++)
				{
					if (Mathf.Max(Mathf.Abs(j), Mathf.Abs(k)) == i && TryPlace(preferred + new Vector3Int(j, 0, k)))
					{
						Finish();
						return;
					}
				}
			}
		}
		if (Time.unscaledTime >= deadline)
		{
			Debug.LogWarning("No clear supported space was available for the starter chest.", this);
			MinecraftChatSystem.Instance?.AddMessage("No clear space was available for the starter chest.");
			Finish();
		}
	}

	private void Finish()
	{
		finished = true;
		queued = false;
		base.enabled = false;
	}

	private bool TryPlace(Vector3Int cell)
	{
		if (world.BlockAt(cell) != null || !Supported(cell))
		{
			return false;
		}
		Dictionary<string, string> state = new Dictionary<string, string>
		{
			{
				"facing",
				Facing(-forward)
			},
			{ "type", "single" },
			{ "waterlogged", "false" }
		};
		List<Bounds> collisionBoxes = MinecraftBlockCatalog.GetCollisionBoxes("minecraft:chest", state);
		if (!world.CanPlace(cell, collisionBoxes) || !world.CanPlace(cell + Vector3Int.up, new List<Bounds>
		{
			new Bounds(Vector3.one * 0.5f, Vector3.one)
		}))
		{
			return false;
		}
		if (!world.PlaceFromFalling(cell, "minecraft:chest", state))
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		MinecraftContainerBlock minecraftContainerBlock = ((minecraftPlacedBlock != null) ? minecraftPlacedBlock.GetComponent<MinecraftContainerBlock>() : null);
		if (minecraftContainerBlock == null)
		{
			return false;
		}
		Fill(minecraftContainerBlock.items);
		return true;
	}

	private bool Supported(Vector3Int cell)
	{
		DBox region = new DBox(new DVec((double)cell.x + 0.1, (double)cell.y - 0.02, (double)cell.z + 0.1), new DVec((double)cell.x + 0.9, (double)cell.y + 0.001, (double)cell.z + 0.9));
		supports.Clear();
		motor.World.GetBlockShapes(region, supports);
		foreach (DBox support in supports)
		{
			if (region.Intersects(support) && support.max.y >= (double)cell.y - 0.02 && support.min.y < (double)cell.y + 0.001)
			{
				return true;
			}
		}
		return false;
	}

	private static string Facing(Vector3Int direction)
	{
		if (direction.x <= 0)
		{
			if (direction.x >= 0)
			{
				if (direction.z <= 0)
				{
					return "north";
				}
				return "south";
			}
			return "west";
		}
		return "east";
	}

	private static void Fill(MinecraftItemStack[] slots)
	{
		List<MinecraftItemStack> list = new List<MinecraftItemStack>
		{
			new MinecraftItemStack((UnityEngine.Random.Range(0, 4) == 0) ? "stone_axe" : "wooden_axe"),
			new MinecraftItemStack((UnityEngine.Random.Range(0, 4) == 0) ? "stone_pickaxe" : "wooden_pickaxe")
		};
		for (int i = 0; i < 3; i++)
		{
			int num = UnityEngine.Random.Range(0, 11);
			list.Add(new MinecraftItemStack((num < 5) ? "apple" : ((num < 8) ? "bread" : "salmon"), UnityEngine.Random.Range(1, 3)));
		}
		for (int j = 0; j < 4; j++)
		{
			int num2 = UnityEngine.Random.Range(0, 41);
			string itemId = ((num2 < 10) ? "stick" : ((num2 < 20) ? "oak_planks" : Logs[(num2 - 20) / 3]));
			list.Add(new MinecraftItemStack(itemId, UnityEngine.Random.Range(1, (num2 < 20) ? 13 : 4)));
		}
		List<MinecraftItemStack> list2 = new List<MinecraftItemStack>();
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			if (list[num3].count > 1)
			{
				list2.Add(list[num3]);
				list.RemoveAt(num3);
			}
		}
		while (slots.Length - list.Count - list2.Count > 0 && list2.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list2.Count);
			MinecraftItemStack minecraftItemStack = list2[index];
			list2.RemoveAt(index);
			int num4 = UnityEngine.Random.Range(1, minecraftItemStack.count / 2 + 1);
			minecraftItemStack.count -= num4;
			MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
			minecraftItemStack2.count = num4;
			if (minecraftItemStack.count > 1 && UnityEngine.Random.Range(0, 2) == 0)
			{
				list2.Add(minecraftItemStack);
			}
			else
			{
				list.Add(minecraftItemStack);
			}
			if (minecraftItemStack2.count > 1 && UnityEngine.Random.Range(0, 2) == 0)
			{
				list2.Add(minecraftItemStack2);
			}
			else
			{
				list.Add(minecraftItemStack2);
			}
		}
		list.AddRange(list2);
		Shuffle(list);
		List<int> list3 = new List<int>();
		for (int k = 0; k < slots.Length; k++)
		{
			if (slots[k] == null || slots[k].IsEmpty)
			{
				list3.Add(k);
			}
		}
		Shuffle(list3);
		for (int l = 0; l < list.Count && l < list3.Count; l++)
		{
			slots[list3[l]] = list[l];
		}
	}

	private static void Shuffle<T>(List<T> list)
	{
		for (int num = list.Count - 1; num > 0; num--)
		{
			int index = UnityEngine.Random.Range(0, num + 1);
			T value = list[num];
			list[num] = list[index];
			list[index] = value;
		}
	}
}
