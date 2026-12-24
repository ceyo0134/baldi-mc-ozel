using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class MinecraftFire : MonoBehaviour
{
	[Serializable]
	public sealed class Rule
	{
		public string id;

		public int ignite;

		public int burn;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Rule[] blocks;
	}

	private static Dictionary<string, Rule> rules;

	private readonly Dictionary<Vector3Int, int> scheduled = new Dictionary<Vector3Int, int>();

	private readonly List<Vector3Int> scheduledWork = new List<Vector3Int>();

	private readonly List<MinecraftNpcHealth> npcWork = new List<MinecraftNpcHealth>();

	private readonly Dictionary<Vector3Int, MinecraftPlacedBlock> fires = new Dictionary<Vector3Int, MinecraftPlacedBlock>();

	private MinecraftPlacedBlock[] fireSnapshot = new MinecraftPlacedBlock[0];

	private bool firesChanged;

	private static readonly Vector3Int[] directions = new Vector3Int[6]
	{
		Vector3Int.up,
		Vector3Int.down,
		Vector3Int.right,
		Vector3Int.left,
		Vector3Int.forward,
		Vector3Int.back
	};

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private int ticks;

	private bool active;

	public int FireCount => fires.Count;

	public static bool IsFire(string id)
	{
		if (!(id == "minecraft:fire"))
		{
			return id == "minecraft:soul_fire";
		}
		return true;
	}

	public static Rule GetRule(string id)
	{
		if (rules == null)
		{
			rules = new Dictionary<string, Rule>();
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/fire26_3");
			if (textAsset != null)
			{
				Rule[] blocks = JsonUtility.FromJson<Catalog>(textAsset.text).blocks;
				foreach (Rule rule in blocks)
				{
					rules[rule.id] = rule;
				}
			}
		}
		if (!rules.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		world = GetComponent<MinecraftBlockWorld>();
		world.Changed += Changed;
	}

	private void OnDestroy()
	{
		if (world != null)
		{
			world.Changed -= Changed;
		}
	}

	public void EnterMode()
	{
		active = true;
		fires.Clear();
		firesChanged = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			Changed(placedBlock.cell);
		}
	}

	public void ExitMode()
	{
		active = false;
	}

	private void Changed(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && IsFire(minecraftPlacedBlock.blockId))
		{
			if (!fires.TryGetValue(cell, out var value) || value != minecraftPlacedBlock)
			{
				fires[cell] = minecraftPlacedBlock;
				firesChanged = true;
			}
			if (!scheduled.ContainsKey(cell))
			{
				scheduled[cell] = ticks + UnityEngine.Random.Range(30, 40);
			}
		}
		else
		{
			if (fires.Remove(cell))
			{
				firesChanged = true;
			}
			scheduled.Remove(cell);
		}
	}

	public bool TryUse(int slot)
	{
		if (!active || manager.InputBlocked || manager.isSpectator || manager.isAdventure)
		{
			return false;
		}
		MinecraftInventory component = GetComponent<MinecraftInventory>();
		MinecraftItemStack slot2 = component.GetSlot(slot);
		if (slot2.id != "minecraft:flint_and_steel" && slot2.id != "minecraft:fire_charge")
		{
			return false;
		}
		MinecraftBlockWorld.Target target = world.FindTarget();
		if (target == null)
		{
			return false;
		}
		bool flag = false;
		if (target.placed != null && (target.placed.blockId.EndsWith("campfire", StringComparison.Ordinal) || target.placed.blockId.Contains("candle")))
		{
			Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(target.placed.blockId, target.placed.state);
			if (dictionary.TryGetValue("lit", out var value) && value == "false" && (!dictionary.TryGetValue("waterlogged", out var value2) || value2 != "true"))
			{
				dictionary["lit"] = "true";
				flag = world.UpdatePlacedState(target.placed, dictionary);
			}
		}
		else
		{
			flag = Ignite(MinecraftBlockWorld.PlacementCell(target));
		}
		if (!flag)
		{
			return false;
		}
		if (!manager.isCreative)
		{
			if (slot2.id == "minecraft:fire_charge")
			{
				component.Remove(slot, 1);
			}
			else
			{
				component.DamageSlot(slot, 1);
			}
		}
		manager.minecraftController.TriggerSwing();
		MinecraftAudio.PlayAt("item.flintandsteel.use", target.point);
		return true;
	}

	public bool Ignite(Vector3Int cell, int age = 0)
	{
		if (!active || !manager.isMinecraftMode)
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && !MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId).replaceable)
		{
			return false;
		}
		if (minecraftPlacedBlock != null && IsFire(minecraftPlacedBlock.blockId))
		{
			return false;
		}
		bool flag = HasSupport(cell);
		bool flag2 = HasFuel(cell);
		if (!flag && !flag2)
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(cell + Vector3Int.down);
		string text = ((minecraftPlacedBlock2 != null && (minecraftPlacedBlock2.blockId == "minecraft:soul_sand" || minecraftPlacedBlock2.blockId == "minecraft:soul_soil")) ? "minecraft:soul_fire" : "minecraft:fire");
		Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(text);
		dictionary["age"] = Mathf.Clamp(age, 0, 15).ToString();
		if (!flag)
		{
			dictionary["north"] = (CanBurn(cell + Vector3Int.back) ? "true" : "false");
			dictionary["south"] = (CanBurn(cell + Vector3Int.forward) ? "true" : "false");
			dictionary["east"] = (CanBurn(cell + Vector3Int.right) ? "true" : "false");
			dictionary["west"] = (CanBurn(cell + Vector3Int.left) ? "true" : "false");
			dictionary["up"] = (CanBurn(cell + Vector3Int.up) ? "true" : "false");
		}
		return world.PlaceFromFalling(cell, text, dictionary);
	}

	private bool HasSupport(Vector3Int cell)
	{
		float num = 2.5f;
		RaycastHit[] array = Physics.RaycastAll(MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0.01f, 0.5f) * num, Vector3.down, 0.03f * num, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (!manager.minecraftController.IsSelf(raycastHit.collider) && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null)
			{
				return true;
			}
		}
		return false;
	}

	private bool CanBurn(Vector3Int cell)
	{
		return Odds(world.BlockAt(cell), burning: false) > 0;
	}

	private bool HasFuel(Vector3Int cell)
	{
		return directions.Any((Vector3Int d) => CanBurn(cell + d));
	}

	private int Odds(MinecraftPlacedBlock block, bool burning)
	{
		if (block == null || (block.state.TryGetValue("waterlogged", out var value) && value == "true"))
		{
			return 0;
		}
		Rule rule = GetRule(block.blockId);
		if (rule != null)
		{
			if (!burning)
			{
				return rule.ignite;
			}
			return rule.burn;
		}
		return 0;
	}

	public void Tick()
	{
		if (!active || manager.WorldPaused || !manager.isMinecraftMode)
		{
			return;
		}
		ticks++;
		if (fires.Count == 0 && scheduled.Count == 0)
		{
			fireSnapshot = Array.Empty<MinecraftPlacedBlock>();
			firesChanged = false;
			npcWork.Clear();
			scheduledWork.Clear();
			return;
		}
		if (firesChanged)
		{
			fireSnapshot = fires.Values.ToArray();
			firesChanged = false;
		}
		npcWork.Clear();
		if (fireSnapshot.Length != 0)
		{
			IReadOnlyList<MinecraftNpcHealth> all = MinecraftNpcHealth.All;
			for (int i = 0; i < all.Count; i++)
			{
				npcWork.Add(all[i]);
			}
		}
		MinecraftPlacedBlock[] array = fireSnapshot;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock in array)
		{
			if (minecraftPlacedBlock == null || world.BlockAt(minecraftPlacedBlock.cell) != minecraftPlacedBlock)
			{
				continue;
			}
			Bounds bounds = new Bounds(minecraftPlacedBlock.transform.position + Vector3.one * 2.5f / 2f, Vector3.one * 2.5f * 0.98f);
			foreach (MinecraftNpcHealth item in npcWork)
			{
				if (item != null && item.IsAvailable && item.BodyBounds.Intersects(bounds))
				{
					item.Ignite(160);
					if (ticks % 20 == 0)
					{
						item.DamageByType((!(minecraftPlacedBlock.blockId == "minecraft:soul_fire")) ? 1 : 2, null, "minecraft:in_fire", playerSource: false);
					}
				}
			}
			if (ticks % 80 == 0 && UnityEngine.Random.value < 0.5f)
			{
				MinecraftAudio.PlayAt("block.fire.ambient", bounds.center, 0.5f);
			}
			if (!scheduled.ContainsKey(minecraftPlacedBlock.cell))
			{
				Changed(minecraftPlacedBlock.cell);
			}
		}
		scheduledWork.Clear();
		if (scheduled.Count > 0)
		{
			foreach (KeyValuePair<Vector3Int, int> item2 in scheduled)
			{
				if (item2.Value <= ticks)
				{
					scheduledWork.Add(item2.Key);
				}
			}
		}
		foreach (Vector3Int item3 in scheduledWork)
		{
			scheduled.Remove(item3);
			MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(item3);
			if (minecraftPlacedBlock2 == null || !IsFire(minecraftPlacedBlock2.blockId))
			{
				continue;
			}
			Vector3Int cell = minecraftPlacedBlock2.cell;
			if (!HasSupport(cell) && !HasFuel(cell))
			{
				Extinguish(minecraftPlacedBlock2);
				continue;
			}
			if (minecraftPlacedBlock2.blockId == "minecraft:soul_fire")
			{
				Changed(cell);
				continue;
			}
			string value;
			int result;
			int num = ((minecraftPlacedBlock2.state.TryGetValue("age", out value) && int.TryParse(value, out result)) ? result : 0);
			MinecraftPlacedBlock minecraftPlacedBlock3 = world.BlockAt(cell + Vector3Int.down);
			bool flag = minecraftPlacedBlock3 != null && (minecraftPlacedBlock3.blockId == "minecraft:netherrack" || minecraftPlacedBlock3.blockId == "minecraft:magma_block");
			Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock2.state);
			dictionary["age"] = Mathf.Min(15, num + UnityEngine.Random.Range(0, 3) / 2).ToString();
			world.UpdatePlacedState(minecraftPlacedBlock2, dictionary);
			if (!flag && !HasFuel(cell))
			{
				if (!HasSupport(cell) || num > 3)
				{
					Extinguish(minecraftPlacedBlock2);
				}
				else
				{
					Changed(cell);
				}
				continue;
			}
			if (!flag && num == 15 && UnityEngine.Random.Range(0, 4) == 0 && !CanBurn(cell + Vector3Int.down))
			{
				Extinguish(minecraftPlacedBlock2);
				continue;
			}
			Vector3Int[] array2 = directions;
			for (int j = 0; j < array2.Length; j++)
			{
				Vector3Int vector3Int = array2[j];
				MinecraftPlacedBlock minecraftPlacedBlock4 = world.BlockAt(cell + vector3Int);
				if (!(minecraftPlacedBlock4 == null) && UnityEngine.Random.Range(0, (vector3Int.y == 0) ? 300 : 250) < Odds(minecraftPlacedBlock4, burning: true))
				{
					Vector3Int cell2 = minecraftPlacedBlock4.cell;
					if (minecraftPlacedBlock4.blockId == "minecraft:tnt")
					{
						MinecraftExplosives.PrimeBlock(minecraftPlacedBlock4);
					}
					else
					{
						world.RemoveForPriming(minecraftPlacedBlock4);
					}
					if (UnityEngine.Random.Range(0, num + 10) < 5)
					{
						Ignite(cell2, Mathf.Min(15, num + UnityEngine.Random.Range(0, 5) / 4));
					}
				}
			}
			for (int k = -1; k <= 1; k++)
			{
				for (int l = -1; l <= 1; l++)
				{
					for (int m = -1; m <= 4; m++)
					{
						Vector3Int vector3Int2 = cell + new Vector3Int(k, m, l);
						if (!(vector3Int2 == cell) && !(world.BlockAt(vector3Int2) != null))
						{
							int num2 = 0;
							array2 = directions;
							foreach (Vector3Int vector3Int3 in array2)
							{
								num2 = Mathf.Max(num2, Odds(world.BlockAt(vector3Int2 + vector3Int3), burning: false));
							}
							int num3 = (num2 + 40 + DifficultyId() * 7) / (num + 30);
							int maxExclusive = 100 + ((m > 1) ? ((m - 1) * 100) : 0);
							if (num2 > 0 && num3 > 0 && UnityEngine.Random.Range(0, maxExclusive) <= num3)
							{
								Ignite(vector3Int2, Mathf.Min(15, num + UnityEngine.Random.Range(0, 5) / 4));
							}
						}
					}
				}
			}
			Changed(cell);
		}
	}

	private int DifficultyId()
	{
		return GetComponent<MinecraftPlayerStats>().difficulty.ToString().ToLowerInvariant() switch
		{
			"hard" => 3, 
			"easy" => 1, 
			"peaceful" => 0, 
			_ => 2, 
		};
	}

	public void Extinguish(MinecraftPlacedBlock block)
	{
		if (!(block == null))
		{
			scheduled.Remove(block.cell);
			MinecraftAudio.PlayAt("block.fire.extinguish", block.transform.position);
			world.RemoveForPriming(block);
		}
	}
}
