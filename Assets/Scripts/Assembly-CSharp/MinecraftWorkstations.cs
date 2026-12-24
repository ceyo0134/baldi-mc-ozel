using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftWorkstations : MonoBehaviour
{
	public enum Kind
	{
		None = 0,
		CraftingTable = 1,
		Anvil = 2,
		Stonecutter = 3,
		EnchantingTable = 4,
		Loom = 5
	}

	[Serializable]
	private sealed class LoomPatternItem
	{
		public string item;

		public string[] patterns;
	}

	[Serializable]
	private sealed class LoomCatalog
	{
		public string[] basic;

		public LoomPatternItem[] items;
	}

	public MinecraftItemStack[] Inputs = new MinecraftItemStack[3]
	{
		new MinecraftItemStack(),
		new MinecraftItemStack(),
		new MinecraftItemStack()
	};

	private MinecraftIntegrationManager manager;

	private MinecraftInventory inventory;

	private MinecraftCrafting crafting;

	private MinecraftExperience experience;

	private MinecraftBlockWorld world;

	private MinecraftAnvil.Result result = new MinecraftAnvil.Result();

	private MinecraftItemStack[] snapshot;

	private string previousName;

	private bool previousCreative;

	[SerializeField]
	private int enchantmentSeed;

	[SerializeField]
	private bool enchantmentSeedInitialized;

	private MinecraftItemStack enchantingInput;

	private MinecraftEnchanting.Offer[] enchantingOffers = new MinecraftEnchanting.Offer[3]
	{
		new MinecraftEnchanting.Offer(),
		new MinecraftEnchanting.Offer(),
		new MinecraftEnchanting.Offer()
	};

	private static LoomCatalog loomCatalog;

	private string loomKey;

	private string[] loomPatterns = Array.Empty<string>();

	private MinecraftItemStack loomResult = new MinecraftItemStack();

	private long lastLoomSound = -1L;

	private string stonecutterInput;

	private int lastStonecutterSound = -1;

	private IReadOnlyList<MinecraftStonecutterData.Recipe> stonecutterRecipes = Array.Empty<MinecraftStonecutterData.Recipe>();

	public Kind Current { get; private set; }

	public bool IsOpen => Current != Kind.None;

	public bool IsAnvil => Current == Kind.Anvil;

	public Vector3Int Cell { get; private set; }

	public int InputCount
	{
		get
		{
			if (!IsLoom)
			{
				if (!IsStonecutter)
				{
					return 2;
				}
				return 1;
			}
			return 3;
		}
	}

	public string Name { get; private set; } = "";

	public int NameRevision { get; private set; }

	public int LastPaidLevels { get; private set; }

	public MinecraftAnvil.Result AnvilResult
	{
		get
		{
			Recompute();
			return result;
		}
	}

	public bool CanTake
	{
		get
		{
			if (IsAnvil && !AnvilResult.stack.IsEmpty && AnvilResult.cost > 0)
			{
				if (!manager.isCreative)
				{
					return experience.Level >= AnvilResult.cost;
				}
				return true;
			}
			return false;
		}
	}

	public bool IsEnchanting => Current == Kind.EnchantingTable;

	public int EnchantmentSeed => enchantmentSeed;

	public int BookshelfCount { get; private set; }

	public int EnchantingRevision { get; private set; }

	public MinecraftEnchanting.Offer[] EnchantingOffers
	{
		get
		{
			RefreshEnchanting();
			return enchantingOffers;
		}
	}

	private static LoomCatalog LoomData
	{
		get
		{
			if (loomCatalog == null)
			{
				loomCatalog = JsonUtility.FromJson<LoomCatalog>(Resources.Load<TextAsset>("MinecraftBanners/loom").text);
			}
			return loomCatalog;
		}
	}

	public bool IsLoom => Current == Kind.Loom;

	public int LoomSelection { get; private set; } = -1;

	public int LoomRevision { get; private set; }

	public IReadOnlyList<string> LoomPatterns
	{
		get
		{
			RefreshLoom();
			return loomPatterns;
		}
	}

	public MinecraftItemStack LoomResult
	{
		get
		{
			RefreshLoom();
			return loomResult;
		}
	}

	public bool LoomAtLimit
	{
		get
		{
			if (!Inputs[0].IsEmpty)
			{
				return MinecraftBanner.ParsePatterns(MinecraftBanner.PatternKey(Inputs[0].components)).Count >= 6;
			}
			return false;
		}
	}

	public bool IsStonecutter => Current == Kind.Stonecutter;

	public int StonecutterSelection { get; private set; } = -1;

	public int StonecutterRevision { get; private set; }

	public IReadOnlyList<MinecraftStonecutterData.Recipe> StonecutterRecipes
	{
		get
		{
			RefreshStonecutter();
			return stonecutterRecipes;
		}
	}

	public MinecraftItemStack StonecutterResult
	{
		get
		{
			RefreshStonecutter();
			if (StonecutterSelection < 0 || StonecutterSelection >= stonecutterRecipes.Count || Inputs[0].IsEmpty)
			{
				return new MinecraftItemStack();
			}
			return stonecutterRecipes[StonecutterSelection].Output;
		}
	}

	private void Resolve()
	{
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (crafting == null)
		{
			crafting = GetComponent<MinecraftCrafting>();
		}
		if (experience == null)
		{
			experience = GetComponent<MinecraftExperience>();
		}
		if (world == null)
		{
			world = GetComponent<MinecraftBlockWorld>();
		}
		if (Inputs.Length < 3)
		{
			Array.Resize(ref Inputs, 3);
		}
		for (int i = 0; i < Inputs.Length; i++)
		{
			if (Inputs[i] == null)
			{
				Inputs[i] = new MinecraftItemStack();
			}
		}
	}

	public static bool IsAnvilId(string id)
	{
		if (!(id == "minecraft:anvil") && !(id == "minecraft:chipped_anvil"))
		{
			return id == "minecraft:damaged_anvil";
		}
		return true;
	}

	public bool TryInteract(MinecraftPlacedBlock block)
	{
		Resolve();
		if (block == null || manager == null || !manager.isMinecraftMode || manager.isSpectator)
		{
			return false;
		}
		Kind kind = ((block.blockId == "minecraft:crafting_table") ? Kind.CraftingTable : (IsAnvilId(block.blockId) ? Kind.Anvil : ((block.blockId == "minecraft:stonecutter") ? Kind.Stonecutter : ((block.blockId == "minecraft:enchanting_table") ? Kind.EnchantingTable : ((block.blockId == "minecraft:loom") ? Kind.Loom : Kind.None)))));
		if (kind == Kind.None)
		{
			return false;
		}
		inventory.Close();
		Current = kind;
		Cell = block.cell;
		crafting.SetGridWidth((kind == Kind.CraftingTable) ? 3 : 2);
		Name = "";
		int nameRevision = NameRevision + 1;
		NameRevision = nameRevision;
		snapshot = null;
		ResetStonecutter();
		ResetEnchanting();
		ResetLoom();
		inventory.Open();
		GetComponent<MinecraftInventoryUI>()?.SetRecipeBook(open: false);
		return true;
	}

	private void Update()
	{
		if (!IsOpen)
		{
			return;
		}
		Resolve();
		if (!manager.isMinecraftMode || !inventory.IsOpen)
		{
			CloseSession();
			return;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(Cell);
		bool num = minecraftPlacedBlock != null && (IsAnvil ? IsAnvilId(minecraftPlacedBlock.blockId) : (minecraftPlacedBlock.blockId == (IsStonecutter ? "minecraft:stonecutter" : (IsEnchanting ? "minecraft:enchanting_table" : (IsLoom ? "minecraft:loom" : "minecraft:crafting_table")))));
		MinecraftPlayerController minecraftController = manager.minecraftController;
		double num2 = ((minecraftController != null) ? minecraftController.unitsPerBlock : 2.5f);
		MinecraftPhysics minecraftPhysics = ((minecraftController != null) ? minecraftController.Simulation : null);
		double num3 = minecraftPhysics?.position.x ?? ((double)base.transform.position.x / num2);
		double num4 = (minecraftPhysics?.position.y ?? ((double)base.transform.position.y / num2)) + (double)((minecraftController != null) ? minecraftController.EyeHeight : 1.62f);
		double num5 = minecraftPhysics?.position.z ?? ((double)base.transform.position.z / num2);
		double num6 = Math.Max(Math.Max((double)Cell.x - num3, num3 - (double)(Cell.x + 1)), 0.0);
		double num7 = Math.Max(Math.Max((double)Cell.y - num4, num4 - (double)(Cell.y + 1)), 0.0);
		double num8 = Math.Max(Math.Max((double)Cell.z - num5, num5 - (double)(Cell.z + 1)), 0.0);
		double num9 = world.EffectiveInteractionRange + 4f;
		if (!num || num6 * num6 + num7 * num7 + num8 * num8 >= num9 * num9)
		{
			inventory.Close();
		}
	}

	public void CloseSession()
	{
		if (!IsOpen)
		{
			return;
		}
		Resolve();
		Current = Kind.None;
		crafting.Close();
		crafting.SetGridWidth(2);
		for (int i = 0; i < Inputs.Length; i++)
		{
			MinecraftItemStack minecraftItemStack = Inputs[i];
			Inputs[i] = new MinecraftItemStack();
			if (!minecraftItemStack.IsEmpty)
			{
				int num = inventory.Add(minecraftItemStack);
				if (num > 0)
				{
					minecraftItemStack = minecraftItemStack.Clone();
					minecraftItemStack.count = num;
					inventory.Drop(minecraftItemStack);
				}
			}
		}
		Name = "";
		int nameRevision = NameRevision + 1;
		NameRevision = nameRevision;
		snapshot = null;
		result = new MinecraftAnvil.Result();
		ResetStonecutter();
		ResetEnchanting();
		ResetLoom();
	}

	public MinecraftItemStack GetSlot(int index)
	{
		Resolve();
		if (!IsLoom)
		{
			if (!IsStonecutter || index != 1)
			{
				switch (index)
				{
				default:
					return new MinecraftItemStack();
				case 0:
				case 1:
					return Inputs[index];
				case 2:
					return AnvilResult.stack;
				}
			}
			return StonecutterResult;
		}
		switch (index)
		{
		default:
			return new MinecraftItemStack();
		case 0:
		case 1:
		case 2:
			return Inputs[index];
		case 3:
			return LoomResult;
		}
	}

	public void SetSlot(int index, MinecraftItemStack stack)
	{
		if (index < 0 || index >= InputCount)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		Resolve();
		if (CanPlaceInput(index, stack))
		{
			Inputs[index] = ((stack == null) ? new MinecraftItemStack() : stack.Clone());
			Inputs[index].count = Math.Min(Inputs[index].count, InputLimit(index, Inputs[index]));
			Changed(index == 0);
		}
	}

	public void SetName(string value)
	{
		string text = MinecraftAnvil.ValidName(value);
		if (text != null && !(text == Name))
		{
			Name = text;
			snapshot = null;
			inventory?.NotifyChanged();
		}
	}

	public void NotifyInputsChanged(bool firstInputChanged = false)
	{
		Changed(firstInputChanged);
	}

	private void Changed(bool inputChanged = false)
	{
		if (inputChanged)
		{
			Name = (Inputs[0].IsEmpty ? "" : Inputs[0].DisplayName);
			int nameRevision = NameRevision + 1;
			NameRevision = nameRevision;
		}
		snapshot = null;
		if (IsStonecutter)
		{
			RefreshStonecutter();
		}
		if (IsEnchanting)
		{
			RefreshEnchanting(force: true);
		}
		if (IsLoom)
		{
			RefreshLoom();
		}
		inventory?.NotifyChanged();
	}

	private static bool Same(MinecraftItemStack a, MinecraftItemStack b)
	{
		if (!a.IsEmpty || !b.IsEmpty)
		{
			if (a.count == b.count)
			{
				return a.CanStackWith(b);
			}
			return false;
		}
		return true;
	}

	public void Recompute()
	{
		Resolve();
		bool flag = manager != null && manager.isCreative;
		if (snapshot == null || !(Name == previousName) || flag != previousCreative || !Same(Inputs[0], snapshot[0]) || !Same(Inputs[1], snapshot[1]))
		{
			result = MinecraftAnvil.Evaluate(Inputs[0], Inputs[1], Name, flag);
			snapshot = Inputs.Select((MinecraftItemStack s) => s.Clone()).ToArray();
			previousName = Name;
			previousCreative = flag;
		}
	}

	public void Click(int index, bool right)
	{
		Resolve();
		if (index == InputCount)
		{
			Take();
		}
		else
		{
			if (index < 0 || index >= InputCount)
			{
				return;
			}
			MinecraftItemStack minecraftItemStack = Inputs[index];
			MinecraftItemStack carried = inventory.carried;
			if (carried.IsEmpty)
			{
				if (minecraftItemStack.IsEmpty)
				{
					return;
				}
				int num = (right ? ((minecraftItemStack.count + 1) / 2) : minecraftItemStack.count);
				inventory.carried = minecraftItemStack.Clone();
				inventory.carried.count = num;
				minecraftItemStack.count -= num;
			}
			else
			{
				if (!CanPlaceInput(index, carried))
				{
					return;
				}
				if (minecraftItemStack.IsEmpty || minecraftItemStack.CanStackWith(carried))
				{
					int num2 = Math.Min(right ? 1 : carried.count, Math.Max(0, InputLimit(index, carried) - ((!minecraftItemStack.IsEmpty) ? minecraftItemStack.count : 0)));
					if (minecraftItemStack.IsEmpty)
					{
						Inputs[index] = carried.Clone();
						Inputs[index].count = 0;
					}
					Inputs[index].count += num2;
					carried.count -= num2;
				}
				else if (carried.count <= InputLimit(index, carried))
				{
					Inputs[index] = carried;
					inventory.carried = minecraftItemStack;
				}
			}
			if (Inputs[index].IsEmpty)
			{
				Inputs[index] = new MinecraftItemStack();
			}
			if (inventory.carried.IsEmpty)
			{
				inventory.carried = new MinecraftItemStack();
			}
			Changed(index == 0);
		}
	}

	public void QuickMoveInput(int index)
	{
		Resolve();
		if (index == InputCount)
		{
			Take(quickMove: true);
		}
		else if (index >= 0 && index < InputCount && !Inputs[index].IsEmpty)
		{
			MinecraftItemStack minecraftItemStack = Inputs[index];
			minecraftItemStack.count = MinecraftCrafting.Insert(inventory.slots, minecraftItemStack, 2, inventory.selected);
			if (minecraftItemStack.IsEmpty)
			{
				Inputs[index] = new MinecraftItemStack();
			}
			Changed(index == 0);
		}
	}

	public void QuickMovePlayer(int slot)
	{
		Resolve();
		if (IsLoom)
		{
			QuickMoveLoomPlayer(slot);
			return;
		}
		if (IsStonecutter)
		{
			QuickMoveStonecutterPlayer(slot);
			return;
		}
		if (IsEnchanting)
		{
			QuickMoveEnchantingPlayer(slot);
			return;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2.IsEmpty)
		{
			return;
		}
		int count = slot2.count;
		MinecraftItemStack a = Inputs[0].Clone();
		MinecraftItemStack[] array = (IsAnvil ? Inputs : crafting.Grid);
		foreach (MinecraftItemStack item in array.Take(IsAnvil ? 2 : array.Length))
		{
			if (!item.IsEmpty && item.CanStackWith(slot2))
			{
				int num = Math.Min(slot2.count, item.MaxStack - item.count);
				if (num > 0)
				{
					item.count += num;
					slot2.count -= num;
				}
			}
		}
		for (int i = 0; i < (IsAnvil ? 2 : array.Length); i++)
		{
			if (slot2.IsEmpty)
			{
				break;
			}
			if (array[i].IsEmpty)
			{
				array[i] = slot2.Clone();
				array[i].count = Math.Min(slot2.count, slot2.MaxStack);
				slot2.count -= array[i].count;
			}
		}
		if (slot2.count == count && !IsAnvil)
		{
			IEnumerable<int> enumerable = ((slot < 9) ? Enumerable.Range(9, 27) : Enumerable.Range(0, 9));
			foreach (int item2 in enumerable)
			{
				if (!inventory.slots[item2].IsEmpty && inventory.slots[item2].CanStackWith(slot2))
				{
					int num2 = Math.Min(slot2.count, Math.Max(0, slot2.MaxStack - inventory.slots[item2].count));
					inventory.slots[item2].count += num2;
					slot2.count -= num2;
				}
			}
			foreach (int item3 in enumerable)
			{
				if (!slot2.IsEmpty && inventory.slots[item3].IsEmpty)
				{
					inventory.slots[item3] = slot2.Clone();
					inventory.slots[item3].count = Math.Min(slot2.count, slot2.MaxStack);
					slot2.count -= inventory.slots[item3].count;
				}
			}
		}
		if (slot2.IsEmpty)
		{
			inventory.slots[slot] = new MinecraftItemStack();
		}
		if (IsAnvil)
		{
			Changed(!Same(a, Inputs[0]));
			return;
		}
		crafting.Recompute();
		inventory.NotifyChanged();
	}

	public void SwapInput(int index, int slot)
	{
		Resolve();
		if (index == InputCount)
		{
			TakeToSlot(slot);
		}
		else if (index >= 0 && index < InputCount && slot >= 0 && slot < 41)
		{
			if (IsEnchanting || IsLoom)
			{
				SwapEnchantingInput(index, slot);
				return;
			}
			MinecraftItemStack stack = Inputs[index];
			Inputs[index] = inventory.GetSlot(slot);
			inventory.SetSlotFromCommand(slot, stack);
			Changed(index == 0);
		}
	}

	public void DropInput(int index, bool all)
	{
		if (index == InputCount)
		{
			if (inventory.carried.IsEmpty)
			{
				Take(quickMove: false, -2);
			}
		}
		else if (index >= 0 && index < InputCount && !Inputs[index].IsEmpty)
		{
			MinecraftItemStack minecraftItemStack = Inputs[index].Clone();
			minecraftItemStack.count = ((!all) ? 1 : minecraftItemStack.count);
			Inputs[index].count -= minecraftItemStack.count;
			inventory.Drop(minecraftItemStack);
			Changed(index == 0);
		}
	}

	public bool TakeToSlot(int slot)
	{
		Resolve();
		switch (slot)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 40:
			if (inventory.GetSlot(slot).IsEmpty)
			{
				return Take(quickMove: false, slot);
			}
			break;
		}
		return false;
	}

	public bool Take(bool quickMove = false, int destination = -1)
	{
		Resolve();
		if (IsLoom)
		{
			return TakeLoom(quickMove, destination);
		}
		if (IsStonecutter)
		{
			return TakeStonecutter(quickMove, destination);
		}
		LastPaidLevels = 0;
		if (!CanTake)
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = AnvilResult.stack.Clone();
		MinecraftAnvil.Result anvilResult = AnvilResult;
		MinecraftItemStack[] array = inventory.slots.Select((MinecraftItemStack s) => s.Clone()).ToArray();
		MinecraftItemStack minecraftItemStack2 = inventory.carried.Clone();
		MinecraftItemStack minecraftItemStack3 = null;
		if (destination >= 0)
		{
			if (!array[destination].IsEmpty)
			{
				return false;
			}
			array[destination] = minecraftItemStack.Clone();
		}
		else if (destination == -2)
		{
			minecraftItemStack3 = minecraftItemStack.Clone();
		}
		else if (quickMove)
		{
			int num = MinecraftCrafting.Insert(array, minecraftItemStack, 1, inventory.selected);
			if (num == minecraftItemStack.count)
			{
				return false;
			}
			if (num > 0)
			{
				minecraftItemStack3 = minecraftItemStack.Clone();
				minecraftItemStack3.count = num;
			}
		}
		else
		{
			if (!minecraftItemStack2.IsEmpty && (!minecraftItemStack2.CanStackWith(minecraftItemStack) || minecraftItemStack2.MaxStack - minecraftItemStack2.count < minecraftItemStack.count))
			{
				return false;
			}
			if (minecraftItemStack2.IsEmpty)
			{
				minecraftItemStack2 = minecraftItemStack.Clone();
			}
			else
			{
				minecraftItemStack2.count += minecraftItemStack.count;
			}
		}
		if (!manager.isCreative)
		{
			experience.AddLevels(-anvilResult.cost);
			LastPaidLevels = anvilResult.cost;
		}
		Inputs[0] = new MinecraftItemStack();
		if (anvilResult.repairItemCount > 0)
		{
			Inputs[1].count -= anvilResult.repairItemCount;
			if (Inputs[1].IsEmpty)
			{
				Inputs[1] = new MinecraftItemStack();
			}
		}
		else if (!anvilResult.onlyRenaming)
		{
			Inputs[1] = new MinecraftItemStack();
		}
		inventory.slots = array;
		inventory.carried = minecraftItemStack2;
		Changed(inputChanged: true);
		if (minecraftItemStack3 != null)
		{
			inventory.Drop(minecraftItemStack3);
		}
		CompleteAnvilUse(UnityEngine.Random.value);
		return true;
	}

	public void CompleteAnvilUse(float roll)
	{
		Resolve();
		MinecraftPlacedBlock minecraftPlacedBlock = ((world != null) ? world.BlockAt(Cell) : null);
		if (minecraftPlacedBlock == null || !IsAnvilId(minecraftPlacedBlock.blockId))
		{
			return;
		}
		string eventId = "block.anvil.use";
		if (!manager.isCreative && roll < 0.12f)
		{
			string text = ((minecraftPlacedBlock.blockId == "minecraft:anvil") ? "minecraft:chipped_anvil" : ((minecraftPlacedBlock.blockId == "minecraft:chipped_anvil") ? "minecraft:damaged_anvil" : null));
			Dictionary<string, string> state = new Dictionary<string, string>(minecraftPlacedBlock.state);
			world.RemoveForPriming(minecraftPlacedBlock);
			if (text != null)
			{
				world.PlaceFromFalling(Cell, text, state);
			}
			else
			{
				eventId = "block.anvil.destroy";
			}
		}
		MinecraftAudio.PlayAt(eventId, MinecraftBlockWorld.CellOrigin(Cell));
	}

	private void ResetEnchanting()
	{
		enchantingInput = null;
		if (IsEnchanting)
		{
			RefreshEnchanting();
		}
	}

	private void RefreshEnchanting(bool force = false)
	{
		if (IsEnchanting)
		{
			Resolve();
			if (!enchantmentSeedInitialized)
			{
				enchantmentSeed = (int)DateTime.UtcNow.Ticks ^ GetInstanceID();
				enchantmentSeedInitialized = true;
			}
			if (force || enchantingInput == null || !Same(Inputs[0], enchantingInput))
			{
				enchantingInput = Inputs[0].Clone();
				BookshelfCount = (MinecraftEnchanting.CanEnchant(Inputs[0]) ? CountBookshelves() : 0);
				enchantingOffers = MinecraftEnchanting.Offers(Inputs[0], BookshelfCount, enchantmentSeed);
				int enchantingRevision = EnchantingRevision + 1;
				EnchantingRevision = enchantingRevision;
			}
		}
	}

	private int CountBookshelves()
	{
		if (world == null)
		{
			return 0;
		}
		int num = 0;
		world.BeginCommandBatch();
		try
		{
			for (int i = 0; i <= 1; i++)
			{
				for (int j = -2; j <= 2; j++)
				{
					for (int k = -2; k <= 2; k++)
					{
						if ((Math.Abs(k) == 2 || Math.Abs(j) == 2) && MinecraftEnchanting.ProvidesPower(world.CommandBlockAt(Cell + new Vector3Int(k, i, j)).id) && MinecraftEnchanting.TransmitsPower(world.CommandBlockAt(Cell + new Vector3Int(k / 2, i, j / 2)).id))
						{
							num++;
						}
					}
				}
			}
			return num;
		}
		finally
		{
			world.EndCommandBatch(notify: false);
		}
	}

	public bool CanPlaceInput(int index, MinecraftItemStack stack)
	{
		if (index >= 0 && index < InputCount && (!IsLoom || CanPlaceLoom(index, stack)))
		{
			if (IsEnchanting && index != 0 && stack != null && !stack.IsEmpty)
			{
				return stack.id == "minecraft:lapis_lazuli";
			}
			return true;
		}
		return false;
	}

	public int InputLimit(int index, MinecraftItemStack stack)
	{
		if (!IsEnchanting || index != 0)
		{
			return stack.MaxStack;
		}
		return 1;
	}

	public bool CanEnchantOption(int index)
	{
		RefreshEnchanting();
		if (!IsEnchanting || index < 0 || index > 2)
		{
			return false;
		}
		MinecraftEnchanting.Offer offer = enchantingOffers[index];
		if (offer.cost > 0 && offer.enchantments.Count > 0 && !Inputs[0].IsEmpty)
		{
			if (!manager.isCreative)
			{
				if (experience.Level >= offer.cost && experience.Level >= index + 1 && Inputs[1].id == "minecraft:lapis_lazuli")
				{
					return Inputs[1].count >= index + 1;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public bool EnchantOption(int index)
	{
		Resolve();
		if (!CanEnchantOption(index))
		{
			return false;
		}
		MinecraftEnchanting.Offer offer = enchantingOffers[index];
		MinecraftItemStack minecraftItemStack = Inputs[0];
		int num = index + 1;
		LastPaidLevels = 0;
		experience.AddLevels(-num);
		LastPaidLevels = num;
		if (!manager.isCreative)
		{
			Inputs[1].count -= num;
			if (Inputs[1].IsEmpty)
			{
				Inputs[1] = new MinecraftItemStack();
			}
		}
		if (minecraftItemStack.id == "minecraft:book")
		{
			minecraftItemStack.id = "minecraft:enchanted_book";
			minecraftItemStack.components["minecraft:stored_enchantments"] = "{" + string.Join(",", offer.enchantments.Select((KeyValuePair<string, int> p) => "\"" + p.Key + "\":" + p.Value)) + "}";
		}
		else
		{
			foreach (KeyValuePair<string, int> enchantment in offer.enchantments)
			{
				minecraftItemStack.enchantments[enchantment.Key] = enchantment.Value;
			}
		}
		if (minecraftItemStack.components.ContainsKey("minecraft:enchantments"))
		{
			minecraftItemStack.components["minecraft:enchantments"] = "{" + string.Join(",", minecraftItemStack.enchantments.Select((KeyValuePair<string, int> p) => "\"" + p.Key + "\":" + p.Value)) + "}";
		}
		enchantmentSeed = new MinecraftEnchanting.JavaRandom(enchantmentSeed ^ (int)DateTime.UtcNow.Ticks).NextInt();
		RefreshEnchanting(force: true);
		inventory.NotifyChanged();
		MinecraftAudio.PlayAt("block.enchantment_table.use", MinecraftBlockWorld.CellOrigin(Cell), 1f, 0.9f + UnityEngine.Random.value * 0.1f);
		return true;
	}

	private void QuickMoveEnchantingPlayer(int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2.IsEmpty)
		{
			return;
		}
		int num = ((slot2.id == "minecraft:lapis_lazuli") ? 1 : 0);
		MinecraftItemStack minecraftItemStack = Inputs[num];
		if ((num == 0 && !minecraftItemStack.IsEmpty) || (!minecraftItemStack.IsEmpty && !minecraftItemStack.CanStackWith(slot2)))
		{
			return;
		}
		int num2 = Math.Min(slot2.count, InputLimit(num, slot2) - ((!minecraftItemStack.IsEmpty) ? minecraftItemStack.count : 0));
		if (num2 > 0)
		{
			if (minecraftItemStack.IsEmpty)
			{
				Inputs[num] = slot2.Clone();
				Inputs[num].count = num2;
			}
			else
			{
				minecraftItemStack.count += num2;
			}
			slot2.count -= num2;
			if (slot2.IsEmpty)
			{
				inventory.SetSlotFromCommand(slot, new MinecraftItemStack());
			}
			Changed(num == 0);
		}
	}

	private void SwapEnchantingInput(int index, int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (!CanPlaceInput(index, slot2))
		{
			return;
		}
		MinecraftItemStack minecraftItemStack = Inputs[index];
		if (!slot2.IsEmpty && slot2.count > InputLimit(index, slot2))
		{
			Inputs[index] = slot2.Clone();
			Inputs[index].count = InputLimit(index, slot2);
			slot2.count -= Inputs[index].count;
			if (!minecraftItemStack.IsEmpty)
			{
				int num = inventory.Add(minecraftItemStack);
				if (num > 0)
				{
					minecraftItemStack = minecraftItemStack.Clone();
					minecraftItemStack.count = num;
					inventory.Drop(minecraftItemStack);
				}
			}
		}
		else
		{
			Inputs[index] = slot2;
			inventory.SetSlotFromCommand(slot, minecraftItemStack);
		}
		Changed(index == 0);
	}

	private static string Dye(MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			return null;
		}
		if (stack.components.TryGetValue("minecraft:dye", out var value))
		{
			return MinecraftBanner.ParseColor(value);
		}
		if (!stack.id.EndsWith("_dye", StringComparison.Ordinal))
		{
			return null;
		}
		return stack.id.Substring(10, stack.id.Length - 14);
	}

	private static string[] Patterns(MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			return LoomData.basic;
		}
		if (stack.components.TryGetValue("minecraft:provides_banner_patterns", out var value))
		{
			value = MinecraftCommandReader.Unquote(value);
			if (value.StartsWith("#minecraft:pattern_item/", StringComparison.Ordinal))
			{
				string id = "minecraft:" + value.Substring(24) + "_banner_pattern";
				return LoomData.items.FirstOrDefault((LoomPatternItem p) => p.item == id)?.patterns ?? Array.Empty<string>();
			}
		}
		return LoomData.items.FirstOrDefault((LoomPatternItem p) => p.item == stack.id)?.patterns ?? Array.Empty<string>();
	}

	public static bool CanPlaceLoom(int index, MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			return true;
		}
		return index switch
		{
			2 => Patterns(stack).Length != 0, 
			1 => Dye(stack) != null, 
			0 => MinecraftBanner.IsBanner(stack.id), 
			_ => false, 
		};
	}

	private void ResetLoom()
	{
		loomKey = null;
		LoomSelection = -1;
		loomPatterns = Array.Empty<string>();
		loomResult = new MinecraftItemStack();
		int loomRevision = LoomRevision + 1;
		LoomRevision = loomRevision;
	}

	private void RefreshLoom()
	{
		if (!IsLoom)
		{
			return;
		}
		Resolve();
		string text = string.Join("|", Inputs.Select((MinecraftItemStack s) => s.id + ":" + s.count + ":" + string.Join(";", from p in s.components
			orderby p.Key
			select p.Key + "=" + p.Value)));
		if (!(text == loomKey))
		{
			loomKey = text;
			string value = ((LoomSelection >= 0 && LoomSelection < loomPatterns.Length) ? loomPatterns[LoomSelection] : null);
			loomPatterns = ((CanPlaceLoom(0, Inputs[0]) && !Inputs[0].IsEmpty && Dye(Inputs[1]) != null) ? Patterns(Inputs[2]) : Array.Empty<string>());
			LoomSelection = ((loomPatterns.Length != 1) ? Array.IndexOf(loomPatterns, value) : 0);
			if (LoomAtLimit)
			{
				LoomSelection = -1;
			}
			BuildLoomResult();
			int loomRevision = LoomRevision + 1;
			LoomRevision = loomRevision;
		}
	}

	private void BuildLoomResult()
	{
		loomResult = new MinecraftItemStack();
		if (LoomSelection >= 0 && LoomSelection < loomPatterns.Length && !Inputs[0].IsEmpty && Dye(Inputs[1]) != null && !LoomAtLimit)
		{
			loomResult = Inputs[0].Clone();
			loomResult.count = 1;
			List<MinecraftBanner.Layer> list = MinecraftBanner.ParsePatterns(MinecraftBanner.PatternKey(loomResult.components));
			list.Add(new MinecraftBanner.Layer
			{
				pattern = loomPatterns[LoomSelection],
				color = Dye(Inputs[1])
			});
			loomResult.components["minecraft:banner_patterns"] = "[" + string.Join(",", list.Select((MinecraftBanner.Layer p) => "{pattern:\"" + p.pattern + "\",color:\"" + p.color + "\"}")) + "]";
		}
	}

	public bool SelectLoomPattern(int index)
	{
		RefreshLoom();
		if (!IsLoom || LoomAtLimit || index < 0 || index >= loomPatterns.Length)
		{
			return false;
		}
		LoomSelection = index;
		BuildLoomResult();
		inventory.NotifyChanged();
		MinecraftAudio.PlayAt("ui.loom.select_pattern", MinecraftBlockWorld.CellOrigin(Cell));
		return true;
	}

	private bool TakeLoom(bool quickMove, int destination)
	{
		bool flag = false;
		do
		{
			MinecraftItemStack minecraftItemStack = LoomResult;
			if (minecraftItemStack.IsEmpty)
			{
				break;
			}
			MinecraftItemStack minecraftItemStack2 = null;
			if (destination >= 0)
			{
				if (!inventory.GetSlot(destination).IsEmpty)
				{
					break;
				}
				inventory.SetSlot(destination, minecraftItemStack.Clone());
			}
			else if (destination == -2)
			{
				minecraftItemStack2 = minecraftItemStack.Clone();
			}
			else if (quickMove)
			{
				if (MinecraftCrafting.Insert(inventory.slots, minecraftItemStack, 1, inventory.selected) > 0)
				{
					break;
				}
			}
			else
			{
				MinecraftItemStack carried = inventory.carried;
				if (!carried.IsEmpty && (!carried.CanStackWith(minecraftItemStack) || carried.count >= carried.MaxStack))
				{
					break;
				}
				if (carried.IsEmpty)
				{
					inventory.carried = minecraftItemStack.Clone();
				}
				else
				{
					carried.count++;
				}
			}
			for (int i = 0; i < 2; i++)
			{
				Inputs[i].count--;
				if (Inputs[i].IsEmpty)
				{
					Inputs[i] = new MinecraftItemStack();
				}
			}
			flag = true;
			long num = manager.minecraftController.WorldTickCount;
			if (lastLoomSound != num)
			{
				lastLoomSound = num;
				MinecraftAudio.PlayAt("ui.loom.take_result", MinecraftBlockWorld.CellOrigin(Cell));
			}
			Changed();
			if (minecraftItemStack2 != null)
			{
				inventory.Drop(minecraftItemStack2);
			}
		}
		while (destination == -1 && quickMove);
		return flag;
	}

	private void QuickMoveLoomPlayer(int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2.IsEmpty)
		{
			return;
		}
		int num = ((!CanPlaceLoom(0, slot2)) ? (CanPlaceLoom(1, slot2) ? 1 : (CanPlaceLoom(2, slot2) ? 2 : (-1))) : 0);
		if (num >= 0)
		{
			MinecraftItemStack minecraftItemStack = Inputs[num];
			if (!minecraftItemStack.IsEmpty && !minecraftItemStack.CanStackWith(slot2))
			{
				return;
			}
			int num2 = Math.Min(slot2.count, slot2.MaxStack - ((!minecraftItemStack.IsEmpty) ? minecraftItemStack.count : 0));
			if (num2 == 0)
			{
				return;
			}
			if (minecraftItemStack.IsEmpty)
			{
				Inputs[num] = slot2.Clone();
				Inputs[num].count = 0;
			}
			Inputs[num].count += num2;
			slot2.count -= num2;
		}
		else
		{
			IEnumerable<int> enumerable = ((slot < 9) ? Enumerable.Range(9, 27) : Enumerable.Range(0, 9));
			foreach (int item in enumerable)
			{
				if (!inventory.slots[item].IsEmpty && inventory.slots[item].CanStackWith(slot2))
				{
					int num3 = Math.Min(slot2.count, Math.Max(0, slot2.MaxStack - inventory.slots[item].count));
					inventory.slots[item].count += num3;
					slot2.count -= num3;
				}
			}
			foreach (int item2 in enumerable)
			{
				if (!slot2.IsEmpty && inventory.slots[item2].IsEmpty)
				{
					inventory.slots[item2] = slot2.Clone();
					inventory.slots[item2].count = Math.Min(slot2.count, slot2.MaxStack);
					slot2.count -= inventory.slots[item2].count;
				}
			}
		}
		if (slot2.IsEmpty)
		{
			inventory.slots[slot] = new MinecraftItemStack();
		}
		Changed();
	}

	private void RefreshStonecutter()
	{
		Resolve();
		string text = (Inputs[0].IsEmpty ? null : Inputs[0].id);
		if (!(text == stonecutterInput))
		{
			stonecutterInput = text;
			stonecutterRecipes = MinecraftStonecutterData.ForInput(Inputs[0]);
			StonecutterSelection = -1;
			int stonecutterRevision = StonecutterRevision + 1;
			StonecutterRevision = stonecutterRevision;
		}
	}

	private void ResetStonecutter()
	{
		stonecutterInput = null;
		stonecutterRecipes = Array.Empty<MinecraftStonecutterData.Recipe>();
		StonecutterSelection = -1;
		int stonecutterRevision = StonecutterRevision + 1;
		StonecutterRevision = stonecutterRevision;
	}

	public bool SelectStonecutterRecipe(int index)
	{
		RefreshStonecutter();
		if (!IsStonecutter || index < 0 || index >= stonecutterRecipes.Count || index == StonecutterSelection)
		{
			return false;
		}
		StonecutterSelection = index;
		inventory.NotifyChanged();
		MinecraftAudio.PlayAt("ui.stonecutter.select_recipe", MinecraftBlockWorld.CellOrigin(Cell));
		return true;
	}

	private bool TakeStonecutter(bool quickMove = false, int destination = -1)
	{
		Resolve();
		bool flag = false;
		MinecraftItemStack minecraftItemStack;
		do
		{
			MinecraftItemStack stonecutterResult = StonecutterResult;
			if (!IsStonecutter || stonecutterResult.IsEmpty)
			{
				break;
			}
			minecraftItemStack = null;
			if (destination >= 0)
			{
				if (!inventory.GetSlot(destination).IsEmpty)
				{
					break;
				}
				inventory.SetSlot(destination, stonecutterResult.Clone());
			}
			else if (destination == -2)
			{
				minecraftItemStack = stonecutterResult.Clone();
			}
			else if (quickMove)
			{
				int num = MinecraftCrafting.Insert(inventory.slots, stonecutterResult, 1, inventory.selected);
				if (num == stonecutterResult.count)
				{
					break;
				}
				if (num > 0)
				{
					minecraftItemStack = stonecutterResult.Clone();
					minecraftItemStack.count = num;
				}
			}
			else
			{
				MinecraftItemStack carried = inventory.carried;
				if (!carried.IsEmpty && (!carried.CanStackWith(stonecutterResult) || carried.MaxStack - carried.count < stonecutterResult.count))
				{
					break;
				}
				if (carried.IsEmpty)
				{
					inventory.carried = stonecutterResult.Clone();
				}
				else
				{
					carried.count += stonecutterResult.count;
				}
			}
			Inputs[0].count--;
			if (Inputs[0].IsEmpty)
			{
				Inputs[0] = new MinecraftItemStack();
			}
			flag = true;
			int num2 = ((manager.minecraftController?.Simulation != null) ? manager.minecraftController.Simulation.ticks : Time.frameCount);
			if (lastStonecutterSound != num2)
			{
				lastStonecutterSound = num2;
				MinecraftAudio.PlayAt("ui.stonecutter.take_result", MinecraftBlockWorld.CellOrigin(Cell));
			}
			if (minecraftItemStack != null)
			{
				inventory.Drop(minecraftItemStack);
			}
			RefreshStonecutter();
			inventory.NotifyChanged();
		}
		while (destination == -1 && minecraftItemStack == null && quickMove);
		return flag;
	}

	private void QuickMoveStonecutterPlayer(int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2.IsEmpty)
		{
			return;
		}
		if (MinecraftStonecutterData.ForInput(slot2).Count > 0)
		{
			if (Inputs[0].IsEmpty)
			{
				Inputs[0] = slot2.Clone();
				inventory.slots[slot] = new MinecraftItemStack();
			}
			else if (Inputs[0].CanStackWith(slot2))
			{
				int num = Math.Min(slot2.count, Inputs[0].MaxStack - Inputs[0].count);
				Inputs[0].count += num;
				slot2.count -= num;
				if (slot2.IsEmpty)
				{
					inventory.slots[slot] = new MinecraftItemStack();
				}
			}
		}
		else
		{
			IEnumerable<int> enumerable = ((slot < 9) ? Enumerable.Range(9, 27) : Enumerable.Range(0, 9));
			foreach (int item in enumerable)
			{
				if (!inventory.slots[item].IsEmpty && inventory.slots[item].CanStackWith(slot2))
				{
					int num2 = Math.Min(slot2.count, Math.Max(0, slot2.MaxStack - inventory.slots[item].count));
					inventory.slots[item].count += num2;
					slot2.count -= num2;
				}
			}
			foreach (int item2 in enumerable)
			{
				if (!slot2.IsEmpty && inventory.slots[item2].IsEmpty)
				{
					inventory.slots[item2] = slot2.Clone();
					inventory.slots[item2].count = Math.Min(slot2.count, slot2.MaxStack);
					slot2.count -= inventory.slots[item2].count;
				}
			}
			if (slot2.IsEmpty)
			{
				inventory.slots[slot] = new MinecraftItemStack();
			}
		}
		RefreshStonecutter();
		inventory.NotifyChanged();
	}
}
