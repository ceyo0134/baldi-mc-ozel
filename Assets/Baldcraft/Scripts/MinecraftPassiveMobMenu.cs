using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class MinecraftPassiveMobMenu : MonoBehaviour
{
	[Serializable]
	public sealed class ComponentValue
	{
		public string key;

		public string value;
	}

	[Serializable]
	public sealed class StackData
	{
		public string id;

		public int count = 1;

		public ComponentValue[] components;
	}

	[Serializable]
	public sealed class TradeData
	{
		public string id;

		public StackData want;

		public StackData wantB;

		public StackData give;

		public int maxUses;

		public int enchantMin;

		public int enchantMax;
	}

	[Serializable]
	public sealed class Group
	{
		public string name;

		public int count;

		public TradeData[] entries;
	}

	[Serializable]
	public sealed class Flower
	{
		public string id;

		public string effects;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Group[] groups;

		public Flower[] flowers;
	}

	public sealed class Offer
	{
		public MinecraftItemStack cost;

		public MinecraftItemStack costB = new MinecraftItemStack();

		public MinecraftItemStack result;

		public int uses;

		public int maxUses;

		public int baseCost;

		public int xp;

		public int demand;

		public int specialPriceDiff;

		public int loadedSpecialPrice;

		public float priceMultiplier;

		public string sourceId;

		public bool rewardExp = true;
	}

	private static Catalog data;

	private const int PaymentA = 41;

	private const int PaymentB = 42;

	private const int Result = 43;

	private const int Carpet = 44;

	private const int Storage = 45;

	private const int Saddle = 60;

	private readonly MinecraftItemStack[] payments = new MinecraftItemStack[2]
	{
		new MinecraftItemStack(),
		new MinecraftItemStack()
	};

	private readonly List<int> dragSlots = new List<int>();

	private MinecraftInventory inventory;

	private MinecraftIntegrationManager manager;

	private MinecraftEntityWorld world;

	private int selected;

	private int scrollRow;

	private int pressedSlot;

	private int focusedOffer = -1;

	private bool dragging;

	private bool dragRight;

	private bool dragMoved;

	private bool scrolling;

	private Texture2D merchantTexture;

	private Texture2D horseTexture;

	private string tooltip;

	private MinecraftMountPreview mountPreview;

	private static readonly Dictionary<string, Texture2D> merchantSprites = new Dictionary<string, Texture2D>();

	public MinecraftEntityWorld.Actor Actor { get; private set; }

	public bool IsOpen => Actor != null;

	private bool Villager
	{
		get
		{
			if (Actor != null)
			{
				return Actor.definition.id == "minecraft:villager";
			}
			return false;
		}
	}

	private bool Trader
	{
		get
		{
			if (Actor != null)
			{
				if (!(Actor.definition.id == "minecraft:wandering_trader"))
				{
					return Villager;
				}
				return true;
			}
			return false;
		}
	}

	private bool Animal
	{
		get
		{
			if (Actor != null)
			{
				return MinecraftEntityWorld.IsRideableAnimal(Actor.definition.id);
			}
			return false;
		}
	}

	private int StorageColumns
	{
		get
		{
			if (!Animal)
			{
				return Actor.llamaStrength;
			}
			return 5;
		}
	}

	private int StorageCount
	{
		get
		{
			if (Actor != null && !Trader)
			{
				if (!Animal)
				{
					if (!Actor.llamaChest || Actor.llamaStorage == null)
					{
						return 0;
					}
					return Math.Min(Actor.llamaStorage.Length, Actor.llamaStrength * 3);
				}
				if (!Actor.mountChest || Actor.mountStorage == null)
				{
					return 0;
				}
				return 15;
			}
			return 0;
		}
	}

	public MinecraftItemStack Output
	{
		get
		{
			int first;
			return ActiveOffer(out first)?.result ?? new MinecraftItemStack();
		}
	}

	private static void Load()
	{
		if (data == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftPassiveMobs/catalog");
			data = ((textAsset != null) ? JsonUtility.FromJson<Catalog>(textAsset.text) : new Catalog
			{
				groups = Array.Empty<Group>(),
				flowers = Array.Empty<Flower>()
			});
		}
	}

	private static MinecraftItemStack Stack(StackData source)
	{
		if (source == null)
		{
			return new MinecraftItemStack();
		}
		MinecraftItemStack minecraftItemStack = new MinecraftItemStack(source.id, source.count);
		ComponentValue[] array = source.components ?? Array.Empty<ComponentValue>();
		foreach (ComponentValue componentValue in array)
		{
			minecraftItemStack.components[componentValue.key] = componentValue.value;
		}
		return minecraftItemStack;
	}

	public static List<Offer> CreateTraderOffers()
	{
		Load();
		List<Offer> list = new List<Offer>();
		Group[] groups = data.groups;
		foreach (Group group in groups)
		{
			List<TradeData> list2 = new List<TradeData>(group.entries);
			for (int j = 0; j < group.count && list2.Count > 0; j++)
			{
				int index = UnityEngine.Random.Range(0, list2.Count);
				TradeData tradeData = list2[index];
				list2.RemoveAt(index);
				Offer offer = new Offer
				{
					cost = Stack(tradeData.want),
					costB = Stack(tradeData.wantB),
					result = Stack(tradeData.give),
					maxUses = tradeData.maxUses
				};
				if (tradeData.enchantMin > 0)
				{
					int num = UnityEngine.Random.Range(tradeData.enchantMin, tradeData.enchantMax + 1);
					foreach (KeyValuePair<string, int> item in MinecraftEnchanting.EnchantAtLevel(offer.result, num, UnityEngine.Random.Range(0, int.MaxValue)))
					{
						offer.result.enchantments[item.Key] = item.Value;
					}
					if (offer.result.enchantments.Count == 0)
					{
						j--;
						continue;
					}
					offer.cost.count = Mathf.Min(64, offer.cost.count + num);
				}
				list.Add(offer);
			}
		}
		return list;
	}

	public static bool FlowerStew(string id, out string effects)
	{
		Load();
		Flower[] flowers = data.flowers;
		foreach (Flower flower in flowers)
		{
			if (flower.id == id)
			{
				effects = flower.effects;
				return true;
			}
		}
		effects = null;
		return false;
	}

	private void Resolve()
	{
		inventory = GetComponent<MinecraftInventory>();
		manager = GetComponent<MinecraftIntegrationManager>();
		world = GetComponent<MinecraftEntityWorld>();
	}

	public void Open(MinecraftEntityWorld.Actor actor)
	{
		Resolve();
		if (!(actor?.health == null) && actor.health.IsAvailable && !manager.isSpectator)
		{
			inventory.Close();
			Actor = actor;
			if (Villager)
			{
				world.PrepareVillagerTrades(actor);
			}
			selected = (scrollRow = 0);
			focusedOffer = -1;
			dragging = (scrolling = false);
			inventory.Open();
			if (!inventory.IsOpen)
			{
				CloseSession();
			}
		}
	}

	public void CloseSession()
	{
		if (inventory == null)
		{
			Resolve();
		}
		world?.CloseVillagerTrades(Actor);
		Actor = null;
		dragging = (scrolling = false);
		dragSlots.Clear();
		mountPreview?.Dispose();
		mountPreview = null;
		for (int i = 0; i < 2; i++)
		{
			MinecraftItemStack minecraftItemStack = payments[i];
			payments[i] = new MinecraftItemStack();
			if (!minecraftItemStack.IsEmpty && !(inventory == null))
			{
				int num = inventory.Add(minecraftItemStack);
				if (num > 0)
				{
					minecraftItemStack.count = num;
					inventory.Drop(minecraftItemStack);
				}
			}
		}
	}

	private void Update()
	{
		if (IsOpen)
		{
			Resolve();
			if (!inventory.IsOpen)
			{
				CloseSession();
			}
			else if (Actor.health == null || !Actor.health.IsAvailable || manager.isSpectator || (Actor.health.FeetPosition - base.transform.position).sqrMagnitude > 400f)
			{
				inventory.Close();
			}
		}
	}

	private static bool Matches(MinecraftItemStack stack, MinecraftItemStack cost)
	{
		if (cost == null || cost.IsEmpty)
		{
			return stack?.IsEmpty ?? true;
		}
		if (stack == null || stack.IsEmpty || stack.id != cost.id)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> component in cost.components)
		{
			if (!stack.components.TryGetValue(component.Key, out var value) || !EqualCostComponent(component.Key, value, component.Value))
			{
				return false;
			}
		}
		foreach (KeyValuePair<string, int> enchantment in cost.enchantments)
		{
			if (stack.GetEnchantment(enchantment.Key) != enchantment.Value)
			{
				return false;
			}
		}
		return true;
	}

	private static bool EqualCostComponent(string key, string actual, string expected)
	{
		if (actual == expected)
		{
			return true;
		}
		if (key != "minecraft:potion_contents")
		{
			return false;
		}
		try
		{
			Dictionary<string, string> dictionary = MinecraftItemUse.PotionContents(actual);
			Dictionary<string, string> dictionary2 = MinecraftItemUse.PotionContents(expected);
			string[] array = new string[4] { "potion", "custom_color", "custom_effects", "custom_name" };
			foreach (string text in array)
			{
				string value;
				string text2 = (dictionary.TryGetValue(text, out value) ? value.Trim() : null);
				string value2;
				string text3 = (dictionary2.TryGetValue(text, out value2) ? value2.Trim() : null);
				switch (text)
				{
				case "custom_effects":
					text2 = ((string.IsNullOrEmpty(text2) || text2 == "[ ]") ? "[]" : text2);
					text3 = ((string.IsNullOrEmpty(text3) || text3 == "[ ]") ? "[]" : text3);
					break;
				case "potion":
					if (text2 != null)
					{
						text2 = MinecraftItemRegistry.NormalizeId(MinecraftCommandDispatcher.SnbtString(text2));
					}
					if (text3 != null)
					{
						text3 = MinecraftItemRegistry.NormalizeId(MinecraftCommandDispatcher.SnbtString(text3));
					}
					break;
				case "custom_name":
					if (text2 != null)
					{
						text2 = MinecraftCommandDispatcher.SnbtString(text2);
					}
					if (text3 != null)
					{
						text3 = MinecraftCommandDispatcher.SnbtString(text3);
					}
					break;
				}
				if (text2 != text3)
				{
					return false;
				}
			}
			return true;
		}
		catch (MinecraftCommandException)
		{
			return false;
		}
	}

	private bool Satisfied(Offer offer, int first)
	{
		if (Matches(payments[first], offer.cost) && payments[first].count >= offer.cost.count && Matches(payments[1 - first], offer.costB))
		{
			if (offer.costB != null && !offer.costB.IsEmpty)
			{
				return payments[1 - first].count >= offer.costB.count;
			}
			return true;
		}
		return false;
	}

	private Offer ActiveOffer(out int first)
	{
		first = 0;
		if (!Trader || Actor.traderOffers == null)
		{
			return null;
		}
		for (int i = 0; i < 2; i++)
		{
			first = i;
			if (selected > 0 && selected < Actor.traderOffers.Count)
			{
				Offer offer = Actor.traderOffers[selected];
				if (offer.uses < offer.maxUses && Satisfied(offer, first))
				{
					return offer;
				}
				continue;
			}
			foreach (Offer traderOffer in Actor.traderOffers)
			{
				if (Satisfied(traderOffer, first))
				{
					if (traderOffer.uses < traderOffer.maxUses)
					{
						return traderOffer;
					}
					break;
				}
			}
		}
		return null;
	}

	public MinecraftItemStack Payment(int index)
	{
		if (index < 0 || index >= 2)
		{
			return new MinecraftItemStack();
		}
		return payments[index];
	}

	private int PlayerSlot(int order, bool hotbarFirst)
	{
		if (!hotbarFirst)
		{
			if (order >= 27)
			{
				return order - 27;
			}
			return 9 + order;
		}
		return order;
	}

	private int CapacityInPlayer(MinecraftItemStack stack)
	{
		int num = 0;
		for (int i = 0; i < 36; i++)
		{
			MinecraftItemStack slot = inventory.GetSlot(i);
			if (slot.IsEmpty)
			{
				num += stack.MaxStack;
			}
			else if (slot.CanStackWith(stack))
			{
				num += Math.Max(0, slot.MaxStack - slot.count);
			}
		}
		return num;
	}

	private void MoveToPlayer(MinecraftItemStack stack, bool hotbarFirst = false, int area = 0)
	{
		for (int i = 0; i < 2; i++)
		{
			if (stack.IsEmpty)
			{
				break;
			}
			for (int j = 0; j < 36 && !stack.IsEmpty; j++)
			{
				int num = PlayerSlot(j, hotbarFirst);
				if ((area == 1 && num >= 9) || (area == 2 && num < 9))
				{
					continue;
				}
				MinecraftItemStack minecraftItemStack = inventory.GetSlot(num);
				bool num2;
				if (i != 0)
				{
					num2 = !minecraftItemStack.IsEmpty;
				}
				else
				{
					if (minecraftItemStack.IsEmpty)
					{
						continue;
					}
					num2 = !minecraftItemStack.CanStackWith(stack);
				}
				if (num2)
				{
					continue;
				}
				int num3 = Math.Min(stack.count, minecraftItemStack.IsEmpty ? stack.MaxStack : Math.Max(0, minecraftItemStack.MaxStack - minecraftItemStack.count));
				if (num3 > 0)
				{
					if (minecraftItemStack.IsEmpty)
					{
						minecraftItemStack = stack.Clone();
						minecraftItemStack.count = 0;
						inventory.slots[num] = minecraftItemStack;
					}
					minecraftItemStack.count += num3;
					stack.count -= num3;
				}
			}
		}
	}

	public void SelectOffer(int index)
	{
		if (!Trader || index < 0 || index >= Actor.traderOffers.Count)
		{
			return;
		}
		selected = index;
		for (int i = 0; i < 2; i++)
		{
			MoveToPlayer(payments[i], hotbarFirst: true);
			if (!payments[i].IsEmpty)
			{
				inventory.NotifyChanged();
				return;
			}
			payments[i] = new MinecraftItemStack();
		}
		Offer offer = Actor.traderOffers[index];
		FillPayment(0, offer.cost);
		FillPayment(1, offer.costB);
		inventory.NotifyChanged();
	}

	private void FillPayment(int payment, MinecraftItemStack cost)
	{
		if (cost == null || cost.IsEmpty)
		{
			return;
		}
		for (int i = 0; i < 36; i++)
		{
			int num = PlayerSlot(i, hotbarFirst: false);
			MinecraftItemStack slot = inventory.GetSlot(num);
			if (Matches(slot, cost) && (payments[payment].IsEmpty || payments[payment].CanStackWith(slot)))
			{
				int num2 = Math.Min(slot.count, slot.MaxStack - payments[payment].count);
				if (num2 <= 0)
				{
					break;
				}
				if (payments[payment].IsEmpty)
				{
					payments[payment] = slot.Clone();
					payments[payment].count = 0;
				}
				payments[payment].count += num2;
				slot.count -= num2;
				if (slot.IsEmpty)
				{
					inventory.slots[num] = new MinecraftItemStack();
				}
				if (payments[payment].count >= payments[payment].MaxStack)
				{
					break;
				}
			}
		}
	}

	private bool TakeResult(bool shift = false, int destination = -1, bool drop = false)
	{
		int first;
		Offer offer = ActiveOffer(out first);
		if (offer == null)
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = offer.result.Clone();
		if (shift)
		{
			if (CapacityInPlayer(minecraftItemStack) < minecraftItemStack.count)
			{
				return false;
			}
			MoveToPlayer(minecraftItemStack, hotbarFirst: true);
		}
		else if (drop)
		{
			inventory.Drop(minecraftItemStack);
		}
		else
		{
			MinecraftItemStack minecraftItemStack2 = ((destination >= 0) ? inventory.GetSlot(destination) : inventory.carried);
			if (!minecraftItemStack2.IsEmpty && (!minecraftItemStack2.CanStackWith(minecraftItemStack) || minecraftItemStack2.count + minecraftItemStack.count > minecraftItemStack2.MaxStack))
			{
				return false;
			}
			if (minecraftItemStack2.IsEmpty)
			{
				if (destination >= 0)
				{
					inventory.slots[destination] = minecraftItemStack;
				}
				else
				{
					inventory.carried = minecraftItemStack;
				}
			}
			else
			{
				minecraftItemStack2.count += minecraftItemStack.count;
			}
		}
		payments[first].count -= offer.cost.count;
		if (offer.costB != null && !offer.costB.IsEmpty)
		{
			payments[1 - first].count -= offer.costB.count;
		}
		for (int i = 0; i < 2; i++)
		{
			if (payments[i].IsEmpty)
			{
				payments[i] = new MinecraftItemStack();
			}
		}
		offer.uses++;
		int num = (Villager ? world.VillagerTraded(Actor, offer) : UnityEngine.Random.Range(3, 7));
		if (num > 0)
		{
			GetComponent<MinecraftCombat>()?.SpawnExperience(Actor.health.FeetPosition + Vector3.up * 2.5f * 0.5f, num);
		}
		MinecraftAudio.PlayAt(Villager ? "entity.villager.yes" : "entity.wandering_trader.yes", Actor.health.FeetPosition);
		return true;
	}

	public void Trade(int index, bool repeat)
	{
		if (!Trader || index < 0 || index >= Actor.traderOffers.Count)
		{
			return;
		}
		selected = index;
		bool flag = false;
		for (int i = 0; i < ((!repeat) ? 1 : 64); i++)
		{
			if (!TakeResult(repeat))
			{
				break;
			}
			flag = true;
		}
		if (flag)
		{
			inventory.NotifyChanged();
		}
	}

	private MinecraftItemStack SlotItem(int slot)
	{
		if (slot >= 0 && slot < 41)
		{
			return inventory.GetSlot(slot);
		}
		if (Trader)
		{
			switch (slot)
			{
			case 41:
			case 42:
				return payments[slot - 41];
			case 43:
				return Output;
			}
		}
		else
		{
			if (Animal && slot == 60)
			{
				if (!Actor.mountSaddle)
				{
					return new MinecraftItemStack();
				}
				return new MinecraftItemStack("saddle");
			}
			if (Animal && slot == 44)
			{
				return Actor.mountArmor;
			}
			if (slot == 44)
			{
				if (!string.IsNullOrEmpty(Actor.llamaCarpet))
				{
					return new MinecraftItemStack(Actor.llamaCarpet);
				}
				return new MinecraftItemStack();
			}
			if (slot >= 45 && slot < 45 + StorageCount)
			{
				if (!Animal)
				{
					return Actor.llamaStorage[slot - 45];
				}
				return Actor.mountStorage[slot - 45];
			}
		}
		return new MinecraftItemStack();
	}

	private bool MayPlace(int slot, MinecraftItemStack item)
	{
		if ((slot < 0 || slot >= 36) && (!Trader || (slot != 41 && slot != 42)))
		{
			if (!Trader)
			{
				if (!Animal || slot != 60 || (item != null && !item.IsEmpty && !(item.id == "minecraft:saddle")))
				{
					if (slot == 44)
					{
						bool num;
						if (!Animal)
						{
							if (item == null || item.IsEmpty)
							{
								goto IL_00c5;
							}
							num = MinecraftBlockCatalog.HasTag(item.id, "wool_carpets");
						}
						else
						{
							if (!MinecraftEntityWorld.AnimalHasArmorSlot(Actor.definition.id))
							{
								goto IL_00b1;
							}
							num = MinecraftEntityWorld.AnimalArmorFits(Actor, item);
						}
						if (num)
						{
							goto IL_00c5;
						}
					}
					goto IL_00b1;
				}
				goto IL_00c5;
			}
			return false;
		}
		return true;
		IL_00b1:
		if (slot >= 45)
		{
			return slot < 45 + StorageCount;
		}
		return false;
		IL_00c5:
		return true;
	}

	private int SlotLimit(int slot, MinecraftItemStack stack)
	{
		if (slot != 44 && slot != 60)
		{
			return stack.MaxStack;
		}
		return 1;
	}

	private void SetMenuSlot(int slot, MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			stack = new MinecraftItemStack();
		}
		if (slot >= 0 && slot < 41)
		{
			inventory.slots[slot] = stack;
		}
		else if (Trader && (slot == 41 || slot == 42))
		{
			payments[slot - 41] = stack;
		}
		else if (Animal && (slot == 44 || slot == 60))
		{
			bool num = ((slot == 60) ? (Actor.mountSaddle != !stack.IsEmpty) : (Actor.mountArmor.id != stack.id));
			world.SetAnimalEquipment(Actor, (slot == 60) ? (!stack.IsEmpty) : Actor.mountSaddle, (slot == 44) ? stack : Actor.mountArmor);
			if (num && !stack.IsEmpty)
			{
				MinecraftAudio.PlayAt((slot == 60) ? "entity.horse.saddle" : "entity.horse.armor", Actor.health.FeetPosition);
			}
		}
		else if (!Trader && slot == 44)
		{
			bool num2 = Actor.llamaCarpet != (stack.IsEmpty ? null : stack.id);
			Actor.llamaCarpet = (stack.IsEmpty ? null : stack.id);
			if (num2 && !stack.IsEmpty)
			{
				MinecraftAudio.PlayAt("entity.llama.swag", Actor.health.FeetPosition);
			}
		}
		else if (!Trader && slot >= 45 && slot < 45 + StorageCount)
		{
			if (Animal)
			{
				Actor.mountStorage[slot - 45] = stack;
			}
			else
			{
				Actor.llamaStorage[slot - 45] = stack;
			}
		}
	}

	public void ClickSlot(int slot, bool right, bool shift = false)
	{
		if (!IsOpen)
		{
			return;
		}
		if (slot < 0)
		{
			inventory.Click(-1, right);
			return;
		}
		if (shift)
		{
			QuickMove(slot);
			return;
		}
		if (slot == 43 && Trader)
		{
			Trade(selected, repeat: false);
			return;
		}
		MinecraftItemStack minecraftItemStack = SlotItem(slot);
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
			SetMenuSlot(slot, minecraftItemStack);
		}
		else if (MayPlace(slot, carried))
		{
			if (minecraftItemStack.IsEmpty || minecraftItemStack.CanStackWith(carried))
			{
				int num2 = Math.Min(right ? 1 : carried.count, Math.Max(0, SlotLimit(slot, carried) - minecraftItemStack.count));
				if (minecraftItemStack.IsEmpty)
				{
					minecraftItemStack = carried.Clone();
					minecraftItemStack.count = 0;
				}
				minecraftItemStack.count += num2;
				carried.count -= num2;
				SetMenuSlot(slot, minecraftItemStack);
			}
			else if (carried.count <= SlotLimit(slot, carried))
			{
				SetMenuSlot(slot, carried);
				inventory.carried = minecraftItemStack;
			}
		}
		if (inventory.carried.IsEmpty)
		{
			inventory.carried = new MinecraftItemStack();
		}
		inventory.NotifyChanged();
	}

	private void QuickMove(int slot)
	{
		if (Trader && slot == 43)
		{
			Trade(selected, repeat: true);
			return;
		}
		MinecraftItemStack minecraftItemStack = SlotItem(slot);
		if (minecraftItemStack.IsEmpty)
		{
			return;
		}
		if (slot >= 41)
		{
			MoveToPlayer(minecraftItemStack);
		}
		else
		{
			int count = minecraftItemStack.count;
			if (!Trader)
			{
				if (Animal && SlotItem(60).IsEmpty && MayPlace(60, minecraftItemStack))
				{
					MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
					minecraftItemStack2.count = 1;
					SetMenuSlot(60, minecraftItemStack2);
					minecraftItemStack.count--;
				}
				else if (SlotItem(44).IsEmpty && MayPlace(44, minecraftItemStack))
				{
					MinecraftItemStack minecraftItemStack3 = minecraftItemStack.Clone();
					minecraftItemStack3.count = 1;
					SetMenuSlot(44, minecraftItemStack3);
					minecraftItemStack.count--;
				}
				else
				{
					for (int i = 0; i < 2; i++)
					{
						if (minecraftItemStack.IsEmpty)
						{
							break;
						}
						for (int j = 0; j < StorageCount && !minecraftItemStack.IsEmpty; j++)
						{
							int slot2 = 45 + j;
							MinecraftItemStack minecraftItemStack4 = SlotItem(slot2);
							bool num;
							if (i != 0)
							{
								num = !minecraftItemStack4.IsEmpty;
							}
							else
							{
								if (minecraftItemStack4.IsEmpty)
								{
									continue;
								}
								num = !minecraftItemStack4.CanStackWith(minecraftItemStack);
							}
							if (!num)
							{
								int num2 = Math.Min(minecraftItemStack.count, minecraftItemStack4.IsEmpty ? minecraftItemStack.MaxStack : Math.Max(0, minecraftItemStack4.MaxStack - minecraftItemStack4.count));
								if (minecraftItemStack4.IsEmpty)
								{
									minecraftItemStack4 = minecraftItemStack.Clone();
									minecraftItemStack4.count = 0;
								}
								minecraftItemStack4.count += num2;
								minecraftItemStack.count -= num2;
								SetMenuSlot(slot2, minecraftItemStack4);
							}
						}
					}
				}
			}
			if (Trader || minecraftItemStack.count == count)
			{
				MoveToPlayer(minecraftItemStack, hotbarFirst: false, (slot >= 9) ? 1 : 2);
			}
		}
		SetMenuSlot(slot, minecraftItemStack);
		inventory.NotifyChanged();
	}

	private void Swap(int slot, int destination)
	{
		if (slot == destination)
		{
			return;
		}
		if (Trader && slot == 43)
		{
			if (TakeResult(shift: false, destination))
			{
				MinecraftAudio.PlayAt("entity.wandering_trader.yes", Actor.health.FeetPosition);
			}
			inventory.NotifyChanged();
			return;
		}
		MinecraftItemStack minecraftItemStack = SlotItem(slot);
		MinecraftItemStack slot2 = inventory.GetSlot(destination);
		if (MayPlace(slot, slot2))
		{
			if (slot2.IsEmpty || slot2.count <= SlotLimit(slot, slot2))
			{
				SetMenuSlot(slot, slot2);
				inventory.slots[destination] = minecraftItemStack;
			}
			else if (minecraftItemStack.IsEmpty)
			{
				MinecraftItemStack minecraftItemStack2 = slot2.Clone();
				minecraftItemStack2.count = SlotLimit(slot, slot2);
				slot2.count -= minecraftItemStack2.count;
				SetMenuSlot(slot, minecraftItemStack2);
			}
			inventory.NotifyChanged();
		}
	}

	private void DropSlot(int slot, bool all)
	{
		if (Trader && slot == 43)
		{
			TakeResult(shift: false, -1, drop: true);
			inventory.NotifyChanged();
			return;
		}
		MinecraftItemStack minecraftItemStack = SlotItem(slot);
		if (!minecraftItemStack.IsEmpty)
		{
			MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
			minecraftItemStack2.count = ((!all) ? 1 : minecraftItemStack.count);
			minecraftItemStack.count -= minecraftItemStack2.count;
			SetMenuSlot(slot, minecraftItemStack);
			inventory.Drop(minecraftItemStack2);
			inventory.NotifyChanged();
		}
	}

	private IEnumerable<int> EditableSlots()
	{
		int j = 0;
		while (j < 36)
		{
			yield return j;
			int num = j + 1;
			j = num;
		}
		if (Trader)
		{
			yield return 41;
			yield return 42;
			yield break;
		}
		if (Animal)
		{
			yield return 60;
		}
		if (!Animal || MinecraftEntityWorld.AnimalHasArmorSlot(Actor.definition.id))
		{
			yield return 44;
		}
		j = 0;
		while (j < StorageCount)
		{
			yield return 45 + j;
			int num = j + 1;
			j = num;
		}
	}

	private bool DragEligible(int slot)
	{
		if (slot >= 0 && MayPlace(slot, inventory.carried) && (SlotItem(slot).IsEmpty || SlotItem(slot).CanStackWith(inventory.carried)))
		{
			return SlotItem(slot).count < SlotLimit(slot, inventory.carried);
		}
		return false;
	}

	private void Distribute()
	{
		int val = (dragRight ? 1 : (inventory.carried.count / Math.Max(1, dragSlots.Count)));
		foreach (int dragSlot in dragSlots)
		{
			if (inventory.carried.IsEmpty)
			{
				break;
			}
			MinecraftItemStack minecraftItemStack = SlotItem(dragSlot);
			int num = Math.Min(inventory.carried.count, Math.Min(val, SlotLimit(dragSlot, inventory.carried) - minecraftItemStack.count));
			if (num > 0)
			{
				if (minecraftItemStack.IsEmpty)
				{
					minecraftItemStack = inventory.carried.Clone();
					minecraftItemStack.count = 0;
				}
				minecraftItemStack.count += num;
				inventory.carried.count -= num;
				SetMenuSlot(dragSlot, minecraftItemStack);
			}
		}
		if (inventory.carried.IsEmpty)
		{
			inventory.carried = new MinecraftItemStack();
		}
		inventory.NotifyChanged();
	}

	private void HandleInput(int hovered, bool outside)
	{
		Event current = Event.current;
		if (current.type == EventType.KeyDown && hovered >= 0)
		{
			if (MinecraftOptions.HotbarIndex(current.keyCode) >= 0)
			{
				Swap(hovered, MinecraftOptions.HotbarIndex(current.keyCode));
				current.Use();
			}
			else if (MinecraftOptions.MatchesKey("swap_offhand", current.keyCode))
			{
				Swap(hovered, 40);
				current.Use();
			}
			else if (MinecraftOptions.MatchesKey("drop", current.keyCode))
			{
				DropSlot(hovered, current.control);
				current.Use();
			}
		}
		if (current.type == EventType.MouseDown && (current.button == 0 || current.button == 1))
		{
			if (current.shift && hovered >= 0)
			{
				QuickMove(hovered);
				current.Use();
			}
			else if (current.clickCount == 2 && !inventory.carried.IsEmpty)
			{
				foreach (int item in EditableSlots())
				{
					MinecraftItemStack minecraftItemStack = SlotItem(item);
					if (minecraftItemStack.CanStackWith(inventory.carried))
					{
						int num = Math.Min(minecraftItemStack.count, inventory.carried.MaxStack - inventory.carried.count);
						inventory.carried.count += num;
						minecraftItemStack.count -= num;
						SetMenuSlot(item, minecraftItemStack);
						if (inventory.carried.count >= inventory.carried.MaxStack)
						{
							break;
						}
					}
				}
				inventory.NotifyChanged();
				current.Use();
			}
			else
			{
				if (hovered < 0 && (!outside || inventory.carried.IsEmpty))
				{
					return;
				}
				if (!inventory.carried.IsEmpty && hovered >= 0 && (!Trader || hovered != 43))
				{
					dragging = true;
					dragRight = current.button == 1;
					dragMoved = false;
					pressedSlot = hovered;
					dragSlots.Clear();
					if (DragEligible(hovered))
					{
						dragSlots.Add(hovered);
					}
				}
				else
				{
					ClickSlot(hovered, current.button == 1);
				}
				current.Use();
			}
		}
		else if (current.type == EventType.MouseDrag && dragging)
		{
			if (hovered >= 0 && !dragSlots.Contains(hovered) && DragEligible(hovered) && (dragRight || inventory.carried.count > dragSlots.Count))
			{
				dragSlots.Add(hovered);
				dragMoved = true;
			}
			current.Use();
		}
		else if (current.type == EventType.MouseUp && dragging)
		{
			if (dragMoved)
			{
				Distribute();
			}
			else
			{
				ClickSlot(pressedSlot, dragRight);
			}
			dragging = false;
			dragSlots.Clear();
			current.Use();
		}
		else if (current.type == EventType.MouseDown && current.button == 2 && manager.isCreative && hovered >= 0 && !SlotItem(hovered).IsEmpty && inventory.carried.IsEmpty)
		{
			inventory.carried = SlotItem(hovered).Clone();
			inventory.carried.count = inventory.carried.MaxStack;
			current.Use();
		}
	}

	private static void Fill(Rect rect, Color color)
	{
		Color color2 = GUI.color;
		GUI.color = color;
		GUI.DrawTexture(rect, Texture2D.whiteTexture);
		GUI.color = color2;
	}

	private static void Text(float x, float y, string value, Color color)
	{
		MinecraftGuiFont.Draw(value, x, y, 1f, color, shadow: false);
	}

	private void DrawItem(Rect rect, MinecraftItemStack stack)
	{
		MinecraftInventoryUI.DrawStack(stack, rect, 1f);
		if (rect.Contains(Event.current.mousePosition) && stack != null && !stack.IsEmpty)
		{
			tooltip = MinecraftInventoryUI.BasicTooltip(stack);
		}
	}

	private void DrawSlot(int slot, float x, float y, ref int hovered, bool background = false)
	{
		Rect rect = new Rect(x, y, 16f, 16f);
		if (background)
		{
			Fill(new Rect(x - 1f, y - 1f, 18f, 18f), new Color(0.22f, 0.22f, 0.22f));
			Fill(rect, new Color(0.55f, 0.55f, 0.55f));
		}
		DrawItem(rect, SlotItem(slot));
		if (rect.Contains(Event.current.mousePosition))
		{
			hovered = slot;
			Fill(rect, new Color(1f, 1f, 1f, 0.3f));
		}
	}

	private static void MerchantSprite(string name, Rect rect)
	{
		if (Event.current.type == EventType.Repaint)
		{
			if (!merchantSprites.TryGetValue(name, out var value))
			{
				value = Resources.Load<Texture2D>("MinecraftGUI/Merchant/" + name);
				merchantSprites[name] = value;
			}
			if (value != null)
			{
				GUI.DrawTexture(rect, value);
			}
		}
	}

	private void DrawVillagerProgress(float left, float top)
	{
		if (Villager && Actor.VillagerLevel < 5)
		{
			MerchantSprite("experience_bar_background", new Rect(left + 136f, top + 16f, 102f, 5f));
			int num = MinecraftVillagerTrades.MinimumXp(Actor.VillagerLevel);
			if (Actor.VillagerXp >= num)
			{
				float num2 = 102f / (float)(MinecraftVillagerTrades.MaximumXp(Actor.VillagerLevel) - num);
				int num3 = Math.Min(102, Mathf.FloorToInt((float)(Actor.VillagerXp - num) * num2));
				DrawProgressSlice("experience_bar_current", left + 136f, top + 16f, 0, num3);
				int first;
				int width = Math.Min(102 - num3, Mathf.FloorToInt((float)(ActiveOffer(out first)?.xp ?? 0) * num2));
				DrawProgressSlice("experience_bar_result", left + 136f, top + 16f, num3, width);
			}
		}
	}

	private static void DrawProgressSlice(string name, float left, float top, int offset, int width)
	{
		if (width > 0 && Event.current.type == EventType.Repaint)
		{
			if (!merchantSprites.TryGetValue(name, out var value))
			{
				value = Resources.Load<Texture2D>("MinecraftGUI/Merchant/" + name);
				merchantSprites[name] = value;
			}
			if (value != null)
			{
				GUI.DrawTextureWithTexCoords(new Rect(left + (float)offset, top, width, 5f), value, new Rect((float)offset / 102f, 0f, (float)width / 102f, 1f));
			}
		}
	}

	private void DrawOfferPrice(Offer offer, float x, float y)
	{
		if (!Villager || offer.baseCost == offer.cost.count)
		{
			DrawItem(new Rect(x, y, 16f, 16f), offer.cost);
			return;
		}
		MinecraftItemStack minecraftItemStack = offer.cost.Clone();
		minecraftItemStack.count = 1;
		DrawItem(new Rect(x, y, 16f, 16f), minecraftItemStack);
		string text = offer.baseCost.ToString();
		string text2 = offer.cost.count.ToString();
		MinecraftGuiFont.Draw(text, x + 17f - MinecraftGuiFont.Width(text), y + 9f, 1f, Color.white);
		MinecraftGuiFont.Draw(text2, x + 31f - MinecraftGuiFont.Width(text2), y + 9f, 1f, Color.white);
		MerchantSprite("discount_strikethrough", new Rect(x + 7f, y + 12f, 9f, 2f));
	}

	private string MerchantTitle()
	{
		if (!Villager)
		{
			return Actor.health.DisplayName;
		}
		string text = Actor.health.DisplayName;
		if (string.IsNullOrEmpty(Actor.health.CustomName) && Actor.VillagerProfession != "none" && Actor.VillagerProfession != "nitwit")
		{
			text = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Actor.VillagerProfession.Replace('_', ' '));
		}
		string[] array = new string[5] { "Novice", "Apprentice", "Journeyman", "Expert", "Master" };
		return text + " - " + array[Mathf.Clamp(Actor.VillagerLevel, 1, 5) - 1];
	}

	private void DrawOffers(float left, float top)
	{
		List<Offer> traderOffers = Actor.traderOffers;
		Event current = Event.current;
		int num = Math.Max(0, traderOffers.Count - 7);
		scrollRow = Mathf.Clamp(scrollRow, 0, num);
		Rect rect = new Rect(left + 94f, top + 18f, 6f, 140f);
		if (current.type == EventType.ScrollWheel)
		{
			scrollRow = Mathf.Clamp(scrollRow + (int)current.delta.y, 0, num);
			current.Use();
		}
		if (current.type == EventType.MouseDown && rect.Contains(current.mousePosition) && current.button == 0)
		{
			scrolling = num > 0;
			current.Use();
		}
		if (scrolling && current.type == EventType.MouseDrag)
		{
			scrollRow = Mathf.Clamp((int)((current.mousePosition.y - top - 18f - 13.5f) / 112f * (float)num + 0.5f), 0, num);
			current.Use();
		}
		if (current.type == EventType.MouseUp)
		{
			scrolling = false;
		}
		if (current.type == EventType.KeyDown && (current.keyCode == KeyCode.Tab || current.keyCode == KeyCode.DownArrow || current.keyCode == KeyCode.UpArrow))
		{
			int num2 = ((current.keyCode != KeyCode.UpArrow && !current.shift) ? 1 : (-1));
			int num3 = Math.Min(7, traderOffers.Count - scrollRow);
			if (num3 > 0)
			{
				focusedOffer = (focusedOffer + num2 + num3) % num3;
				current.Use();
			}
		}
		int num4 = 0;
		if (num > 0)
		{
			int num5 = traderOffers.Count + 1 - 7;
			int num6 = 139 - (27 + (num5 - 1) * 139 / num5);
			int num7 = 1 + num6 / num5 + 139 / num5;
			num4 = ((scrollRow == num5 - 1) ? 113 : Math.Min(113, scrollRow * num7));
		}
		MerchantSprite((num > 0) ? "scroller" : "scroller_disabled", new Rect(left + 94f, top + 18f + (float)num4, 6f, 27f));
		for (int i = 0; i < 7 && i + scrollRow < traderOffers.Count; i++)
		{
			int index = i + scrollRow;
			Offer offer = traderOffers[index];
			Rect bounds = new Rect(left + 5f, top + 18f + (float)(i * 20), 88f, 20f);
			if (current.type == EventType.MouseDown && bounds.Contains(current.mousePosition))
			{
				focusedOffer = i;
			}
			if (MinecraftGuiWidgets.Button(bounds, "", enabled: true, focusedOffer == i))
			{
				SelectOffer(index);
			}
			float num8 = top + 19f + (float)(i * 20);
			DrawOfferPrice(offer, left + 10f, num8);
			DrawItem(new Rect(left + 40f, num8, 16f, 16f), offer.costB);
			DrawItem(new Rect(left + 73f, num8, 16f, 16f), offer.result);
			MerchantSprite((offer.uses >= offer.maxUses) ? "trade_arrow_out_of_stock" : "trade_arrow", new Rect(left + 60f, num8 + 3f, 10f, 9f));
		}
	}

	public void DrawGUI()
	{
		if (!IsOpen || Actor.health == null)
		{
			return;
		}
		Resolve();
		tooltip = null;
		int depth = GUI.depth;
		GUI.depth = -600;
		float num = MinecraftDeathScreen.GuiScale(Screen.width, Screen.height);
		Matrix4x4 matrix = GUI.matrix;
		try
		{
			GUI.matrix = Matrix4x4.Scale(Vector3.one * num);
			float num2 = (float)Screen.width / num;
			float num3 = (float)Screen.height / num;
			Fill(new Rect(0f, 0f, num2, num3), new Color(0f, 0f, 0f, 0.65f));
			float num4 = (Trader ? 276 : 176);
			float num5 = Mathf.Floor((num2 - num4) / 2f);
			float num6 = Mathf.Floor((num3 - 166f) / 2f);
			Rect rect = new Rect(num5, num6, num4, 166f);
			Color color = new Color(0.25f, 0.25f, 0.25f);
			if (Trader)
			{
				if (merchantTexture == null)
				{
					merchantTexture = Resources.Load<Texture2D>("MinecraftGUI/merchant");
				}
				if (merchantTexture != null)
				{
					GUI.DrawTextureWithTexCoords(rect, merchantTexture, new Rect(0f, 45f / 128f, 69f / 128f, 83f / 128f));
				}
				else
				{
					Fill(rect, new Color(0.78f, 0.78f, 0.78f));
				}
			}
			else
			{
				if (horseTexture == null)
				{
					horseTexture = Resources.Load<Texture2D>("MinecraftGUI/horse");
				}
				if (horseTexture != null)
				{
					GUI.DrawTextureWithTexCoords(rect, horseTexture, new Rect(0f, 45f / 128f, 0.6875f, 83f / 128f));
				}
				else
				{
					Fill(rect, new Color(0.78f, 0.78f, 0.78f));
				}
			}
			int hovered = -1;
			float num7 = num5 + (float)(Trader ? 108 : 8);
			string text = (Trader ? MerchantTitle() : Actor.health.DisplayName);
			Text(Trader ? (num5 + 187f - MinecraftGuiFont.Width(text) / 2f) : (num5 + 8f), num6 + 6f, text, color);
			Text(num7 - 1f, num6 + 72f, "Inventory", color);
			if (Trader)
			{
				Text(num5 + 53f - MinecraftGuiFont.Width("Trades") / 2f, num6 + 6f, "Trades", color);
				DrawOffers(num5, num6);
				DrawSlot(41, num5 + 136f, num6 + 37f, ref hovered);
				DrawSlot(42, num5 + 162f, num6 + 37f, ref hovered);
				DrawSlot(43, num5 + 220f, num6 + 37f, ref hovered);
				if (Actor.traderOffers.Count > 0 && Actor.traderOffers[Mathf.Clamp(selected, 0, Actor.traderOffers.Count - 1)].uses >= Actor.traderOffers[Mathf.Clamp(selected, 0, Actor.traderOffers.Count - 1)].maxUses)
				{
					MerchantSprite("out_of_stock", new Rect(num5 + 182f, num6 + 35f, 28f, 21f));
				}
			}
			if (Villager)
			{
				DrawVillagerProgress(num5, num6);
			}
			else if (!Trader)
			{
				if (Animal)
				{
					DrawSlot(60, num5 + 8f, num6 + 18f, ref hovered, background: true);
				}
				if (!Animal || MinecraftEntityWorld.AnimalHasArmorSlot(Actor.definition.id))
				{
					DrawSlot(44, num5 + 8f, num6 + 36f, ref hovered, background: true);
				}
				for (int i = 0; i < StorageCount; i++)
				{
					DrawSlot(45 + i, num5 + 80f + (float)(i % StorageColumns * 18), num6 + 18f + (float)(i / StorageColumns * 18), ref hovered, background: true);
				}
				if (Event.current.type == EventType.Repaint && Actor.pose != null)
				{
					if (mountPreview == null)
					{
						mountPreview = new MinecraftMountPreview();
					}
					Rect position = new Rect(num5 + 26f, num6 + 18f, 52f, 52f);
					Texture texture = mountPreview.Render(Actor, Event.current.mousePosition - position.center);
					if (texture != null)
					{
						GUI.DrawTexture(position, texture, ScaleMode.StretchToFill, alphaBlend: true);
					}
				}
			}
			for (int j = 0; j < 3; j++)
			{
				for (int k = 0; k < 9; k++)
				{
					DrawSlot(9 + j * 9 + k, num7 + (float)(k * 18), num6 + 84f + (float)(j * 18), ref hovered);
				}
			}
			for (int l = 0; l < 9; l++)
			{
				DrawSlot(l, num7 + (float)(l * 18), num6 + 142f, ref hovered);
			}
			HandleInput(hovered, !rect.Contains(Event.current.mousePosition));
			Vector2 mousePosition = Event.current.mousePosition;
			if (!inventory.carried.IsEmpty)
			{
				MinecraftInventoryUI.DrawStack(inventory.carried, new Rect(mousePosition.x - 8f, mousePosition.y - 8f, 16f, 16f), 1f);
			}
			else if (tooltip != null)
			{
				float width = MinecraftGuiFont.Width(tooltip) + 8f;
				int num8 = tooltip.Count((char c) => c == '\n') + 1;
				Fill(new Rect(mousePosition.x + 10f, mousePosition.y - 12f, width, 6 + num8 * 9), new Color(0.08f, 0.02f, 0.15f, 0.95f));
				Text(mousePosition.x + 14f, mousePosition.y - 9f, tooltip, Color.white);
			}
		}
		finally
		{
			GUI.matrix = matrix;
			GUI.depth = depth;
		}
	}
}
