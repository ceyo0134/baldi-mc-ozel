using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class MinecraftInventory : MonoBehaviour
{
	public const int InventorySize = 36;

	public const int HotbarSize = 9;

	public const int BootsSlot = 36;

	public const int LegsSlot = 37;

	public const int ChestSlot = 38;

	public const int HelmetSlot = 39;

	public const int OffhandSlot = 40;

	public MinecraftItemStack[] slots = new MinecraftItemStack[41];

	public int selected;

	public MinecraftItemStack carried = new MinecraftItemStack();

	public bool TextFieldFocused;

	public float lastCloseTime = -1f;

	private MinecraftIntegrationManager manager;

	private bool importedSchoolItems;

	public bool IsOpen { get; private set; }

	public MinecraftItemStack Held => GetSlot(Mathf.Clamp(selected, 0, 8));

	public MinecraftItemStack Offhand => GetSlot(40);

	public bool Creative
	{
		get
		{
			if (manager != null)
			{
				return manager.isCreative;
			}
			return false;
		}
	}

	public bool Active
	{
		get
		{
			if (manager != null)
			{
				return manager.isMinecraftMode;
			}
			return false;
		}
	}

	public float Armor
	{
		get
		{
			float num = 0f;
			for (int i = 36; i < 40; i++)
			{
				if (!GetSlot(i).IsEmpty && slots[i].Definition != null && slots[i].Definition.equipmentSlot == i)
				{
					num += slots[i].Definition.armor;
				}
			}
			return num;
		}
	}

	public float Toughness
	{
		get
		{
			float num = 0f;
			for (int i = 36; i < 40; i++)
			{
				if (!GetSlot(i).IsEmpty && slots[i].Definition != null && slots[i].Definition.equipmentSlot == i)
				{
					num += slots[i].Definition.toughness;
				}
			}
			return num;
		}
	}

	public float KnockbackResistance
	{
		get
		{
			float num = 0f;
			for (int i = 36; i < 40; i++)
			{
				if (!GetSlot(i).IsEmpty && slots[i].Definition != null && slots[i].Definition.equipmentSlot == i)
				{
					num += slots[i].Definition.knockbackResistance;
				}
			}
			return num;
		}
	}

	public event Action Changed;

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		EnsureSlots();
		if (GetComponent<MinecraftInventoryUI>() == null)
		{
			base.gameObject.AddComponent<MinecraftInventoryUI>();
		}
		if (GetComponent<MinecraftCrafting>() == null)
		{
			base.gameObject.AddComponent<MinecraftCrafting>();
		}
		if (GetComponent<MinecraftSelectedItemName>() == null)
		{
			base.gameObject.AddComponent<MinecraftSelectedItemName>();
		}
	}

	public void EnsureSlots()
	{
		if (slots == null || slots.Length != 41)
		{
			Array.Resize(ref slots, 41);
		}
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i] == null || MinecraftItemRegistry.IsUnsupportedSpawnEgg(slots[i].id))
			{
				slots[i] = new MinecraftItemStack();
			}
		}
		if (carried == null || MinecraftItemRegistry.IsUnsupportedSpawnEgg(carried.id))
		{
			carried = new MinecraftItemStack();
		}
	}

	public MinecraftItemStack GetSlot(int slot)
	{
		if (slots == null || slots.Length != 41)
		{
			EnsureSlots();
		}
		if (carried == null)
		{
			carried = new MinecraftItemStack();
		}
		if (slot < 0 || slot >= 41)
		{
			return new MinecraftItemStack();
		}
		if (slots[slot] == null || MinecraftItemRegistry.IsUnsupportedSpawnEgg(slots[slot].id))
		{
			slots[slot] = new MinecraftItemStack();
		}
		return slots[slot];
	}

	public void NotifyChanged()
	{
		this.Changed?.Invoke();
	}

	public void EnterMode()
	{
		EnsureSlots();
		if (!importedSchoolItems)
		{
			GameControllerScript gameControllerScript = ((manager != null) ? manager.GameController : null);
			MinecraftUniverseState component = GetComponent<MinecraftUniverseState>();
			if (gameControllerScript != null && (component == null || !component.Initialized))
			{
				for (int i = 0; i < gameControllerScript.item.Length; i++)
				{
					if (gameControllerScript.item[i] > 0)
					{
						Add(new MinecraftItemStack(MinecraftItemRegistry.FromSchoolItem(gameControllerScript.item[i])));
					}
				}
			}
			importedSchoolItems = true;
		}
		IsOpen = false;
		NotifyChanged();
	}

	public void ExitMode()
	{
		Close();
	}

	public void Open()
	{
		if (Active && !manager.isSpectator)
		{
			IsOpen = true;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
	}

	public void Close()
	{
		GetComponent<MinecraftWorkstations>()?.CloseSession();
		GetComponent<MinecraftContainers>()?.CloseSession();
		GetComponent<MinecraftBeacons>()?.CloseSession();
		GetComponent<MinecraftPassiveMobMenu>()?.CloseSession();
		GetComponent<MinecraftCrafting>()?.Close();
		if (!IsOpen && carried.IsEmpty)
		{
			return;
		}
		manager?.ConsumeGuiCloseInput();
		IsOpen = false;
		lastCloseTime = Time.unscaledTime;
		TextFieldFocused = false;
		if (!carried.IsEmpty)
		{
			int num = Add(carried);
			if (num > 0)
			{
				MinecraftItemStack minecraftItemStack = carried.Clone();
				minecraftItemStack.count = num;
				Drop(minecraftItemStack);
			}
			carried = new MinecraftItemStack();
		}
		NotifyChanged();
	}

	private void Update()
	{
		if (!Active)
		{
			if (IsOpen)
			{
				Close();
			}
			return;
		}
		MinecraftSigns component = GetComponent<MinecraftSigns>();
		if ((object)component != null && component.IsEditing)
		{
			return;
		}
		MinecraftCommandBlockEntities component2 = GetComponent<MinecraftCommandBlockEntities>();
		if ((object)component2 != null && component2.IsEditing)
		{
			return;
		}
		bool flag = MinecraftChatSystem.Instance != null && MinecraftChatSystem.Instance.isChatOpen;
		if (IsOpen)
		{
			if ((!TextFieldFocused && MinecraftOptions.GetKeyDown("inventory")) || Input.GetKeyDown(KeyCode.Escape))
			{
				Close();
			}
		}
		else
		{
			if (flag || manager.WorldPaused || manager.GetComponent<MinecraftPlayerStats>().IsDead)
			{
				return;
			}
			if (MinecraftOptions.GetKeyDown("inventory"))
			{
				MinecraftEntityWorld component3 = GetComponent<MinecraftEntityWorld>();
				MinecraftBoats component4 = GetComponent<MinecraftBoats>();
				if (((object)component4 == null || !component4.OpenRidingInventory()) && ((object)component3 == null || !component3.OpenRidingAnimalInventory()) && ((object)component3 == null || !component3.OpenRidingLlamaInventory()))
				{
					Open();
				}
				return;
			}
			for (int i = 0; i < 9; i++)
			{
				if (MinecraftOptions.GetKeyDown("hotbar_" + (i + 1)))
				{
					if (Creative && MinecraftOptions.GetKey("save_toolbar"))
					{
						MinecraftSavedHotbars.Save(i, this);
					}
					else if (Creative && MinecraftOptions.GetKey("load_toolbar"))
					{
						MinecraftSavedHotbars.Load(i, this);
					}
					else
					{
						selected = i;
					}
				}
			}
			int num = MinecraftControlOptions.ScrollSteps((Application.isMobilePlatform ? 0f : Input.GetAxis("Mouse ScrollWheel")));
			if (num != 0)
			{
				selected = ((selected - num) % 9 + 9) % 9;
			}
			if (MinecraftOptions.GetKeyDown("swap_offhand"))
			{
				SwapOffhand();
			}
			if (MinecraftOptions.GetKeyDown("drop") && !manager.isSpectator)
			{
				DropSlot(selected, Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl));
			}
		}
	}

	public bool CanTake(int slot)
	{
		if (slot >= 36 && slot <= 39 && !Creative)
		{
			return GetSlot(slot).GetEnchantment("binding_curse") == 0;
		}
		return true;
	}

	public bool CanPlace(int slot, MinecraftItemStack stack)
	{
		if (slot < 0 || slot >= 41)
		{
			return false;
		}
		if (stack != null && !stack.IsEmpty && MinecraftItemRegistry.IsUnsupportedSpawnEgg(stack.id))
		{
			return false;
		}
		if (stack == null || stack.IsEmpty || slot < 36 || slot == 40)
		{
			return true;
		}
		if (stack.Definition != null)
		{
			return stack.Definition.equipmentSlot == slot;
		}
		return false;
	}

	private int Capacity(int slot, MinecraftItemStack stack)
	{
		if (slot < 36 || slot >= 40)
		{
			return stack.MaxStack;
		}
		return 1;
	}

	public void SetSlot(int slot, MinecraftItemStack stack)
	{
		if (slot < 0 || slot >= 41)
		{
			throw new ArgumentOutOfRangeException("slot");
		}
		if (!CanPlace(slot, stack))
		{
			throw new ArgumentException("Item cannot be placed in this equipment slot.");
		}
		EnsureSlots();
		slots[slot] = ((stack == null || stack.IsEmpty) ? new MinecraftItemStack() : stack.Clone());
		if (!slots[slot].IsEmpty)
		{
			slots[slot].count = Math.Min(slots[slot].count, Capacity(slot, slots[slot]));
		}
		NotifyChanged();
	}

	public void SetSlotFromCommand(int slot, MinecraftItemStack stack)
	{
		if (slot < 0 || slot >= 41)
		{
			throw new ArgumentOutOfRangeException("slot");
		}
		if (stack != null && !stack.IsEmpty && MinecraftItemRegistry.IsUnsupportedSpawnEgg(stack.id))
		{
			throw new ArgumentException("This spawn egg's entity is not implemented in the school.");
		}
		EnsureSlots();
		slots[slot] = ((stack == null || stack.IsEmpty) ? new MinecraftItemStack() : stack.Clone());
		NotifyChanged();
	}

	public MinecraftItemStack Remove(int slot, int count)
	{
		MinecraftItemStack slot2 = GetSlot(slot);
		if (count <= 0 || slot2.IsEmpty)
		{
			return new MinecraftItemStack();
		}
		MinecraftItemStack minecraftItemStack = slot2.Clone();
		minecraftItemStack.count = Math.Min(count, slot2.count);
		slot2.count -= minecraftItemStack.count;
		if (slot2.IsEmpty)
		{
			slots[slot] = new MinecraftItemStack();
		}
		NotifyChanged();
		return minecraftItemStack;
	}

	public int Add(MinecraftItemStack stack)
	{
		EnsureSlots();
		if (stack == null || stack.IsEmpty)
		{
			return 0;
		}
		MinecraftBlockCatalog.NormalizeSchoolTile(stack);
		if (MinecraftItemRegistry.IsUnsupportedSpawnEgg(stack.id))
		{
			return stack.count;
		}
		int remaining = stack.count;
		MergeInto(selected, stack, ref remaining);
		MergeInto(40, stack, ref remaining);
		for (int i = 0; i < 36; i++)
		{
			if (remaining <= 0)
			{
				break;
			}
			if (i != selected)
			{
				MergeInto(i, stack, ref remaining);
			}
		}
		for (int j = 0; j < 36; j++)
		{
			if (remaining <= 0)
			{
				break;
			}
			if (slots[j].IsEmpty)
			{
				slots[j] = stack.Clone();
				slots[j].count = Math.Min(stack.MaxStack, remaining);
				remaining -= slots[j].count;
			}
		}
		NotifyChanged();
		return remaining;
	}

	private void MergeInto(int slot, MinecraftItemStack stack, ref int remaining)
	{
		MinecraftItemStack minecraftItemStack = slots[slot];
		if (remaining > 0 && !minecraftItemStack.IsEmpty && minecraftItemStack.CanStackWith(stack))
		{
			int num = Math.Min(remaining, Math.Max(0, Capacity(slot, stack) - minecraftItemStack.count));
			minecraftItemStack.count += num;
			remaining -= num;
		}
	}

	public int Clear(Predicate<MinecraftItemStack> filter, int maxCount = -1)
	{
		EnsureSlots();
		int num = 0;
		for (int i = 0; i < slots.Length; i++)
		{
			MinecraftItemStack minecraftItemStack = slots[i];
			if (minecraftItemStack.IsEmpty || (filter != null && !filter(minecraftItemStack)))
			{
				continue;
			}
			int num2 = ((maxCount <= 0) ? minecraftItemStack.count : Math.Min(minecraftItemStack.count, maxCount - num));
			if (maxCount != 0)
			{
				minecraftItemStack.count -= num2;
				if (minecraftItemStack.IsEmpty)
				{
					slots[i] = new MinecraftItemStack();
				}
			}
			num += num2;
			if (maxCount > 0 && num >= maxCount)
			{
				break;
			}
		}
		if (!carried.IsEmpty && (filter == null || filter(carried)) && (maxCount <= 0 || num < maxCount))
		{
			int num3 = ((maxCount <= 0) ? carried.count : Math.Min(carried.count, maxCount - num));
			if (maxCount != 0)
			{
				carried.count -= num3;
			}
			num += num3;
		}
		if (maxCount != 0)
		{
			NotifyChanged();
		}
		return num;
	}

	public void SwapOffhand()
	{
		MinecraftItemStack held = Held;
		slots[selected] = Offhand;
		slots[40] = held;
		NotifyChanged();
	}

	public void SwapWithHotbar(int slot, int hotbar)
	{
		if (slot >= 0 && slot < 41 && hotbar >= 0 && hotbar < 9 && CanTake(slot) && CanPlace(slot, GetSlot(hotbar)) && (slot < 36 || slot >= 40 || GetSlot(hotbar).count <= 1))
		{
			MinecraftItemStack minecraftItemStack = slots[slot];
			slots[slot] = slots[hotbar];
			slots[hotbar] = minecraftItemStack;
			NotifyChanged();
		}
	}

	public void Click(int slot, bool right, bool shift = false)
	{
		EnsureSlots();
		if (slot < 0)
		{
			if (!carried.IsEmpty)
			{
				MinecraftItemStack minecraftItemStack = carried.Clone();
				minecraftItemStack.count = (right ? 1 : carried.count);
				carried.count -= minecraftItemStack.count;
				Drop(minecraftItemStack);
			}
			NotifyChanged();
		}
		else
		{
			if (slot >= 41)
			{
				return;
			}
			if (shift)
			{
				QuickMove(slot);
				return;
			}
			MinecraftItemStack minecraftItemStack2 = slots[slot];
			if (carried.IsEmpty)
			{
				if (minecraftItemStack2.IsEmpty || !CanTake(slot))
				{
					return;
				}
				carried = Remove(slot, right ? ((minecraftItemStack2.count + 1) / 2) : minecraftItemStack2.count);
			}
			else if (minecraftItemStack2.IsEmpty || minecraftItemStack2.CanStackWith(carried))
			{
				if (!CanPlace(slot, carried))
				{
					return;
				}
				int num = Math.Min(right ? 1 : carried.count, Math.Max(0, Capacity(slot, carried) - minecraftItemStack2.count));
				if (minecraftItemStack2.IsEmpty)
				{
					slots[slot] = carried.Clone();
					slots[slot].count = 0;
				}
				slots[slot].count += num;
				carried.count -= num;
			}
			else if (CanTake(slot) && CanPlace(slot, carried) && carried.count <= Capacity(slot, carried))
			{
				slots[slot] = carried;
				carried = minecraftItemStack2;
			}
			if (carried.IsEmpty)
			{
				carried = new MinecraftItemStack();
			}
			NotifyChanged();
		}
	}

	public void QuickMove(int slot)
	{
		if (!CanTake(slot))
		{
			return;
		}
		MinecraftItemStack slot2 = GetSlot(slot);
		if (slot2.IsEmpty)
		{
			return;
		}
		int num = slot2.Definition?.equipmentSlot ?? (-1);
		if (slot < 36 && num >= 36 && num <= 40 && GetSlot(num).IsEmpty)
		{
			slots[num] = Remove(slot, 1);
			NotifyChanged();
			return;
		}
		int num2 = ((slot < 9) ? 9 : 0);
		int num3 = ((slot < 9) ? 36 : ((slot < 36) ? 9 : 36));
		int remaining = slot2.count;
		for (int i = num2; i < num3; i++)
		{
			if (remaining <= 0)
			{
				break;
			}
			MergeInto(i, slot2, ref remaining);
		}
		for (int j = num2; j < num3; j++)
		{
			if (remaining <= 0)
			{
				break;
			}
			if (slots[j].IsEmpty)
			{
				slots[j] = slot2.Clone();
				slots[j].count = Math.Min(slot2.MaxStack, remaining);
				remaining -= slots[j].count;
			}
		}
		slot2.count = remaining;
		if (slot2.IsEmpty)
		{
			slots[slot] = new MinecraftItemStack();
		}
		NotifyChanged();
	}

	public void CollectMatching()
	{
		if (carried.IsEmpty)
		{
			return;
		}
		for (int i = 0; i < slots.Length; i++)
		{
			if (carried.count >= carried.MaxStack)
			{
				break;
			}
			if (CanTake(i) && slots[i].CanStackWith(carried))
			{
				carried.count += Remove(i, carried.MaxStack - carried.count).count;
			}
		}
		NotifyChanged();
	}

	public void Distribute(IList<int> targets, bool oneEach)
	{
		if (carried.IsEmpty || targets.Count == 0)
		{
			return;
		}
		int num = (oneEach ? 1 : (carried.count / targets.Count));
		if (num == 0)
		{
			return;
		}
		foreach (int target in targets)
		{
			if (carried.IsEmpty || !CanPlace(target, carried))
			{
				continue;
			}
			MinecraftItemStack slot = GetSlot(target);
			if (!slot.IsEmpty && !slot.CanStackWith(carried))
			{
				continue;
			}
			int num2 = Math.Min(carried.count, Math.Min(num, Capacity(target, carried) - slot.count));
			if (num2 > 0)
			{
				if (slot.IsEmpty)
				{
					slots[target] = carried.Clone();
					slots[target].count = 0;
				}
				slots[target].count += num2;
				carried.count -= num2;
			}
		}
		if (carried.IsEmpty)
		{
			carried = new MinecraftItemStack();
		}
		NotifyChanged();
	}

	public int GetArmorEnchantment(string id, bool sum = true)
	{
		int num = 0;
		for (int i = 36; i < 40; i++)
		{
			num = (sum ? (num + GetSlot(i).GetEnchantment(id)) : Math.Max(num, GetSlot(i).GetEnchantment(id)));
		}
		return num;
	}

	public int DamageSlot(int slot, int amount)
	{
		MinecraftItemStack slot2 = GetSlot(slot);
		if (amount <= 0 || slot2.IsEmpty || slot2.MaxDamage <= 0 || slot2.Unbreakable || Creative)
		{
			return 0;
		}
		int num = 0;
		int enchantment = slot2.GetEnchantment("unbreaking");
		for (int i = 0; i < amount; i++)
		{
			float num2 = ((slot2.Definition != null && slot2.Definition.armor > 0f) ? (2f * (float)enchantment / (5f * (float)enchantment + 5f)) : ((float)enchantment / (float)(enchantment + 1)));
			if (enchantment <= 0 || UnityEngine.Random.value >= num2)
			{
				num++;
			}
		}
		slot2.damage += num;
		if (slot2.damage >= slot2.MaxDamage)
		{
			slot2.count--;
			slot2.damage = 0;
			if (slot2.IsEmpty)
			{
				slots[slot] = new MinecraftItemStack();
			}
		}
		NotifyChanged();
		return num;
	}

	public void DropSlot(int slot, bool entireStack)
	{
		if (!CanTake(slot))
		{
			return;
		}
		MinecraftItemStack slot2 = GetSlot(slot);
		if (!slot2.IsEmpty)
		{
			Drop(Remove(slot, (!entireStack) ? 1 : slot2.count));
			if (!IsOpen)
			{
				GetComponent<MinecraftPlayerController>()?.TriggerSwing();
			}
		}
	}

	public void Drop(MinecraftItemStack stack)
	{
		if (stack != null && !stack.IsEmpty)
		{
			int num = stack.count;
			while (num > 0)
			{
				MinecraftItemStack minecraftItemStack = stack.Clone();
				minecraftItemStack.count = Math.Min(stack.MaxStack, num);
				num -= minecraftItemStack.count;
				MinecraftDroppedItem.Spawn(this, minecraftItemStack);
			}
		}
	}

	public void DropStack(MinecraftItemStack stack)
	{
		Drop(stack);
	}

	public void DropAllOnDeath()
	{
		GetComponent<MinecraftWorkstations>()?.CloseSession();
		GetComponent<MinecraftContainers>()?.CloseSession();
		GetComponent<MinecraftBeacons>()?.CloseSession();
		GetComponent<MinecraftPassiveMobMenu>()?.CloseSession();
		GetComponent<MinecraftCrafting>()?.Close();
		for (int i = 0; i < slots.Length; i++)
		{
			MinecraftItemStack minecraftItemStack = slots[i];
			if (!minecraftItemStack.IsEmpty)
			{
				if (minecraftItemStack.GetEnchantment("vanishing_curse") == 0)
				{
					Drop(minecraftItemStack);
				}
				slots[i] = new MinecraftItemStack();
			}
		}
		if (!carried.IsEmpty && carried.GetEnchantment("vanishing_curse") == 0)
		{
			Drop(carried);
		}
		carried = new MinecraftItemStack();
		IsOpen = false;
		NotifyChanged();
	}
}
