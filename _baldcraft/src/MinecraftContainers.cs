using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftContainers : MonoBehaviour
{
	[Serializable]
	private sealed class BrewIngredient
	{
		public string[] items;

		public string[] potions;

		public bool Matches(MinecraftItemStack stack, string potion)
		{
			if (stack != null && !stack.IsEmpty && Array.IndexOf(items, stack.id) >= 0)
			{
				if (potions != null && potions.Length != 0)
				{
					return Array.IndexOf(potions, potion) >= 0;
				}
				return true;
			}
			return false;
		}
	}

	[Serializable]
	private sealed class BrewRecipe
	{
		public string id;

		public string output;

		public BrewIngredient input;

		public BrewIngredient reagent;

		[NonSerialized]
		public MinecraftItemStack result;
	}

	[Serializable]
	private sealed class BrewCatalog
	{
		public BrewRecipe[] recipes;
	}

	public enum Kind
	{
		None,
		Chest,
		EnderChest,
		Barrel,
		Shulker,
		Hopper,
		Dispenser,
		Dropper,
		Furnace,
		Jukebox,
		Pot,
		Bookshelf,
		Shelf,
		Brewing
	}

	private struct Slot
	{
		public MinecraftItemStack[] items;

		public int index;

		public MinecraftContainerBlock owner;

		public MinecraftItemStack Value
		{
			get
			{
				return items[index];
			}
			set
			{
				items[index] = value;
			}
		}
	}

	private static BrewRecipe[] brewingRecipes;

	private static readonly Dictionary<string, List<BrewRecipe>> brewByInput = new Dictionary<string, List<BrewRecipe>>();

	private static readonly HashSet<string> brewingReagents = new HashSet<string>();

	private static readonly HashSet<string> brewingInputs = new HashSet<string> { "minecraft:potion", "minecraft:splash_potion", "minecraft:lingering_potion", "minecraft:glass_bottle" };

	private readonly HashSet<MinecraftContainerBlock> blocks = new HashSet<MinecraftContainerBlock>();

	private readonly MinecraftItemStack[] ender = MinecraftContainerContents.Empty(27);

	private readonly List<MinecraftContainerBlock> session = new List<MinecraftContainerBlock>();

	private MinecraftItemStack[] externalItems;

	private string externalTitle;

	private Func<Vector3> externalPosition;

	private Func<bool> externalValid;

	private MinecraftIntegrationManager manager;

	private MinecraftInventory inventory;

	private MinecraftBlockWorld world;

	private MinecraftRedstoneWorld redstone;

	private int ticks;

	public IEnumerable<MinecraftContainerBlock> GolemContainers => blocks;

	public bool IsOpen
	{
		get
		{
			if (externalItems == null)
			{
				return session.Count > 0;
			}
			return true;
		}
	}

	public Kind Current
	{
		get
		{
			if (externalItems == null)
			{
				if (session.Count <= 0)
				{
					return Kind.None;
				}
				return GetKind(session[0].Block.blockId);
			}
			return Kind.Chest;
		}
	}

	public MinecraftContainerBlock Active
	{
		get
		{
			if (session.Count <= 0)
			{
				return null;
			}
			return session[0];
		}
	}

	public int SlotCount
	{
		get
		{
			if (externalItems == null)
			{
				if (IsOpen)
				{
					if (Current != Kind.EnderChest)
					{
						return session.Sum((MinecraftContainerBlock b) => b.items.Length);
					}
					return 27;
				}
				return 0;
			}
			return externalItems.Length;
		}
	}

	public string Title
	{
		get
		{
			object obj;
			if (externalItems == null)
			{
				if (!IsOpen)
				{
					return "";
				}
				if (!string.IsNullOrEmpty(Active.customName))
				{
					return Active.customName;
				}
				if (session.Count == 2)
				{
					return "Large Chest";
				}
				if (Current == Kind.EnderChest)
				{
					return "Ender Chest";
				}
				obj = MinecraftItemRegistry.Get(Active.Block.blockId)?.displayName;
				if (obj == null)
				{
					return "Container";
				}
			}
			else
			{
				obj = externalTitle;
			}
			return (string)obj;
		}
	}

	private void DispenserTick(MinecraftContainerBlock d)
	{
		bool flag = redstone != null && (redstone.GetSignal(d.Block.cell) > 0 || redstone.GetSignal(d.Block.cell + Vector3Int.up) > 0);
		if (flag && !d.powered)
		{
			d.scheduled = 4;
			Change(d, "triggered", "true");
		}
		else if (!flag && d.powered)
		{
			Change(d, "triggered", "false");
		}
		d.powered = flag;
		if (d.scheduled >= 0 && d.scheduled-- <= 0)
		{
			d.scheduled = -1;
			Dispense(d);
		}
	}

	private void Dispense(MinecraftContainerBlock d)
	{
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < d.items.Length; i++)
		{
			if (!d.items[i].IsEmpty && UnityEngine.Random.Range(0, ++num2) == 0)
			{
				num = i;
			}
		}
		if (num < 0)
		{
			MinecraftAudio.PlayAt("block.dispenser.fail", d.transform.position);
			return;
		}
		MinecraftItemStack minecraftItemStack = d.items[num];
		Vector3Int vector3Int = Direction(State(d.Block, "facing", "north"));
		Vector3Int vector3Int2 = d.Block.cell + vector3Int;
		Vector3 vector = (d.Block.cell + Vector3.one * 0.5f + (Vector3)vector3Int * 0.7f) * 2.5f;
		bool flag = GetKind(d.Block.blockId) == Kind.Dropper;
		if (flag)
		{
			MinecraftContainerBlock minecraftContainerBlock = At(vector3Int2);
			if (minecraftContainerBlock != null)
			{
				MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
				minecraftItemStack2.count = 1;
				if (InsertAutomation(minecraftContainerBlock, minecraftItemStack2, -vector3Int) == 0)
				{
					minecraftItemStack.count--;
				}
				MinecraftAudio.PlayAt("block.dispenser.dispense", d.transform.position);
				NotifyChanged();
				return;
			}
		}
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = true;
		string text = null;
		if (!flag)
		{
			string id = minecraftItemStack.id;
			switch (id)
			{
			case "minecraft:arrow":
			case "minecraft:tipped_arrow":
			case "minecraft:spectral_arrow":
			case "minecraft:snowball":
			case "minecraft:splash_potion":
			case "minecraft:lingering_potion":
				flag3 = (flag2 = GetComponent<MinecraftCombat>().DispenseProjectile(minecraftItemStack, new Ray(vector + Vector3.up * 0.1f * 2.5f, vector3Int)));
				break;
			case "minecraft:egg":
			case "minecraft:blue_egg":
			case "minecraft:brown_egg":
			{
				Vector3 vector5 = vector3Int;
				vector5 += new Vector3(Spread(6f), Spread(6f), Spread(6f));
				GetComponent<MinecraftEntityWorld>().SpawnEggProjectile(vector + Vector3.up * 0.1f * 2.5f, new DVec(vector5.x, vector5.y, vector5.z) * 1.1, minecraftItemStack);
				flag3 = (flag2 = true);
				break;
			}
			default:
				if (id.EndsWith("_spawn_egg", StringComparison.Ordinal))
				{
					string id2 = id.Substring(0, id.Length - 10);
					GameObject obj = GetComponent<MinecraftEntityWorld>().Summon(id2, (vector3Int2 + new Vector3(0.5f, 0f, 0.5f)) * 2.5f);
					flag3 = true;
					flag4 = (flag2 = obj != null);
					break;
				}
				switch (id)
				{
				case "minecraft:tnt":
					flag3 = true;
					flag4 = (flag2 = MinecraftExplosives.Prime((vector3Int2 + new Vector3(0.5f, 0f, 0.5f)) * 2.5f) != null);
					break;
				case "minecraft:water_bucket":
				case "minecraft:lava_bucket":
				{
					MinecraftFluids component2 = GetComponent<MinecraftFluids>();
					if (component2 != null && component2.PlaceSource(vector3Int2, (id == "minecraft:water_bucket") ? "minecraft:water" : "minecraft:lava"))
					{
						flag3 = (flag2 = true);
						text = "minecraft:bucket";
						MinecraftAudio.PlayAt((id == "minecraft:water_bucket") ? "item.bucket.empty" : "item.bucket.empty_lava", vector);
					}
					break;
				}
				case "minecraft:bucket":
				{
					MinecraftFluids component3 = GetComponent<MinecraftFluids>();
					if (component3 != null && component3.ScoopSource(vector3Int2, out var kind))
					{
						flag3 = (flag2 = true);
						text = ((kind == "minecraft:water") ? "minecraft:water_bucket" : "minecraft:lava_bucket");
						MinecraftAudio.PlayAt((kind == "minecraft:water") ? "item.bucket.fill" : "item.bucket.fill_lava", vector);
					}
					break;
				}
				case "minecraft:flint_and_steel":
				{
					flag3 = true;
					MinecraftPlacedBlock minecraftPlacedBlock3 = world.BlockAt(vector3Int2);
					flag4 = ((!(minecraftPlacedBlock3 != null) || !(minecraftPlacedBlock3.blockId == "minecraft:tnt")) ? (GetComponent<MinecraftFire>()?.Ignite(vector3Int2) ?? false) : (MinecraftExplosives.PrimeBlock(minecraftPlacedBlock3) != null));
					if (flag4 && !minecraftItemStack.Unbreakable && UnityEngine.Random.Range(0, minecraftItemStack.GetEnchantment("unbreaking") + 1) == 0)
					{
						minecraftItemStack.damage++;
						if (minecraftItemStack.damage >= minecraftItemStack.MaxDamage)
						{
							minecraftItemStack.count--;
						}
					}
					break;
				}
				default:
					if (MinecraftBoats.IsBoat(id))
					{
						MinecraftFluids component = GetComponent<MinecraftFluids>();
						MinecraftFluids.Cell cell = component.At(vector3Int2);
						bool flag5 = cell.kind == "minecraft:water" && !cell.Empty;
						bool flag6 = world.BlockAt(vector3Int2) == null && component.At(vector3Int2 + Vector3Int.down).kind == "minecraft:water";
						if (flag5 || flag6)
						{
							Vector3 vector2 = d.Block.cell + Vector3.one * 0.5f;
							float num3 = 1.25f;
							Vector3 worldFeet = new Vector3(vector2.x + (float)vector3Int.x * num3, vector2.y + (float)vector3Int.y * 1.125f + (float)(flag5 ? 1 : 0), vector2.z + (float)vector3Int.z * num3) * 2.5f;
							GetComponent<MinecraftBoats>().Spawn(id, worldFeet, Mathf.Atan2(vector3Int.x, vector3Int.z) * 57.29578f);
							flag3 = (flag2 = true);
						}
					}
					else if (id == "minecraft:minecart")
					{
						MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int2);
						MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(vector3Int2 + Vector3Int.down);
						bool flag7 = minecraftPlacedBlock != null && MinecraftRails.IsRail(minecraftPlacedBlock.blockId);
						bool flag8 = minecraftPlacedBlock == null && minecraftPlacedBlock2 != null && MinecraftRails.IsRail(minecraftPlacedBlock2.blockId);
						if (flag7 || flag8)
						{
							bool flag9 = MinecraftRails.Shape(flag7 ? minecraftPlacedBlock : minecraftPlacedBlock2).StartsWith("ascending_", StringComparison.Ordinal);
							float num4 = ((!flag7) ? ((vector3Int != Vector3Int.down && flag9) ? (-0.4f) : (-0.9f)) : (flag9 ? 0.6f : 0.1f));
							Vector3 vector3 = d.Block.cell + Vector3.one * 0.5f;
							Vector3 worldPosition = new Vector3(vector3.x + (float)vector3Int.x * 1.125f, (float)(d.Block.cell.y + vector3Int.y) + num4, vector3.z + (float)vector3Int.z * 1.125f) * 2.5f;
							GetComponent<MinecraftRails>().SpawnCart(worldPosition);
							flag3 = (flag2 = true);
						}
					}
					else if (minecraftItemStack.Definition != null && minecraftItemStack.Definition.equipmentSlot >= 36 && minecraftItemStack.Definition.equipmentSlot <= 39)
					{
						int equipmentSlot = minecraftItemStack.Definition.equipmentSlot;
						MinecraftPhysics simulation = manager.minecraftController.Simulation;
						Vector3 vector4 = manager.minecraftController.ToWorld(simulation.position);
						Bounds bounds = new Bounds(vector4 + Vector3.up * (float)simulation.Height * 0.5f * 2.5f, new Vector3(0.6f, (float)simulation.Height, 0.6f) * 2.5f);
						if (inventory.GetSlot(equipmentSlot).IsEmpty && bounds.Intersects(new Bounds((vector3Int2 + Vector3.one * 0.5f) * 2.5f, Vector3.one * 2.5f)))
						{
							MinecraftItemStack minecraftItemStack3 = minecraftItemStack.Clone();
							minecraftItemStack3.count = 1;
							inventory.SetSlot(equipmentSlot, minecraftItemStack3);
							flag3 = (flag2 = true);
						}
					}
					else if (IsShulker(id))
					{
						flag3 = true;
						Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(id);
						dictionary["facing"] = ((vector3Int == Vector3Int.down) ? "down" : ((vector3Int == Vector3Int.up) ? "up" : ((world.BlockAt(vector3Int2 + Vector3Int.down) == null) ? State(d.Block, "facing", "north") : "up")));
						flag4 = world.PlaceFromFalling(vector3Int2, id, dictionary);
						if (flag4)
						{
							OnPlaced(world.BlockAt(vector3Int2), minecraftItemStack);
							flag2 = true;
						}
					}
					break;
				}
				break;
			}
		}
		if (!flag3)
		{
			MinecraftItemStack minecraftItemStack4 = minecraftItemStack.Clone();
			minecraftItemStack4.count = 1;
			EjectItem(minecraftItemStack4, vector, vector3Int);
			flag2 = true;
		}
		if (flag2)
		{
			minecraftItemStack.count--;
			if (text != null)
			{
				MinecraftItemStack minecraftItemStack5 = new MinecraftItemStack(text);
				if (minecraftItemStack.IsEmpty)
				{
					d.items[num] = minecraftItemStack5;
				}
				else
				{
					InsertAutomation(d, minecraftItemStack5, Vector3Int.zero);
					if (!minecraftItemStack5.IsEmpty)
					{
						EjectItem(minecraftItemStack5, vector, vector3Int);
					}
				}
			}
		}
		if (d.items[num].IsEmpty)
		{
			d.items[num] = new MinecraftItemStack();
		}
		MinecraftAudio.PlayAt((!flag4) ? "block.dispenser.fail" : (flag3 ? "block.dispenser.launch" : "block.dispenser.dispense"), d.transform.position);
		NotifyChanged();
	}

	private static float Spread(float uncertainty)
	{
		return 0.0172275f * uncertainty * (UnityEngine.Random.value - UnityEngine.Random.value);
	}

	private void EjectItem(MinecraftItemStack item, Vector3 muzzle, Vector3Int direction)
	{
		float num = UnityEngine.Random.value * 0.1f + 0.2f;
		Vector3 worldPosition = muzzle - Vector3.up * ((direction.y == 0) ? (5f / 32f) : 0.125f) * 2.5f;
		MinecraftDroppedItem.SpawnAt(inventory, item, worldPosition).SetVelocity(new DVec((float)direction.x * num + Spread(6f), 0.2 + (double)Spread(6f), (float)direction.z * num + Spread(6f)));
	}

	private static void LoadBrewing()
	{
		if (brewingRecipes != null)
		{
			return;
		}
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/brewing26_3");
		brewingRecipes = ((textAsset == null) ? new BrewRecipe[0] : JsonUtility.FromJson<BrewCatalog>(textAsset.text).recipes);
		BrewRecipe[] array = brewingRecipes;
		foreach (BrewRecipe brewRecipe in array)
		{
			brewRecipe.result = MinecraftContainerContents.DecodeItem(brewRecipe.output);
			string[] items = brewRecipe.input.items;
			foreach (string text in items)
			{
				brewingInputs.Add(text);
				string[] items2 = brewRecipe.reagent.items;
				foreach (string text2 in items2)
				{
					string key = text + "\n" + text2;
					if (!brewByInput.TryGetValue(key, out var value))
					{
						value = new List<BrewRecipe>();
						brewByInput[key] = value;
					}
					value.Add(brewRecipe);
				}
			}
			items = brewRecipe.reagent.items;
			foreach (string item in items)
			{
				brewingReagents.Add(item);
			}
		}
	}

	private static BrewRecipe RecipeFor(MinecraftItemStack bottle, MinecraftItemStack ingredient)
	{
		LoadBrewing();
		if (bottle == null || bottle.IsEmpty || ingredient == null || ingredient.IsEmpty || !brewByInput.TryGetValue(bottle.id + "\n" + ingredient.id, out var value))
		{
			return null;
		}
		string potion = MinecraftProjectile.PotionId(bottle);
		string potion2 = MinecraftProjectile.PotionId(ingredient);
		foreach (BrewRecipe item in value)
		{
			if (item.input.Matches(bottle, potion) && item.reagent.Matches(ingredient, potion2))
			{
				return item;
			}
		}
		return null;
	}

	private static bool IsBrewingInput(MinecraftItemStack stack)
	{
		LoadBrewing();
		if (stack != null && !stack.IsEmpty)
		{
			return brewingInputs.Contains(stack.id);
		}
		return false;
	}

	private static bool IsBrewingReagent(MinecraftItemStack stack)
	{
		LoadBrewing();
		if (stack != null && !stack.IsEmpty)
		{
			return brewingReagents.Contains(stack.id);
		}
		return false;
	}

	public static void DecodeBrewingFuel(string raw, out int uses, out float speed)
	{
		Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(raw);
		if (!dictionary.TryGetValue("uses", out var value) || !dictionary.TryGetValue("speed_multiplier", out var value2))
		{
			throw new MinecraftCommandException("Brewing fuel requires uses and speed_multiplier");
		}
		if (!MinecraftCommandDispatcher.TrySnbtInt(value, out uses))
		{
			string text = MinecraftCommandReader.NormalizeId(MinecraftCommandDispatcher.SnbtString(value));
			uses = ((text == "minecraft:brewing/uses_default") ? 20 : 0);
		}
		if (!float.TryParse(value2.TrimEnd('f', 'F', 'd', 'D'), NumberStyles.Float, CultureInfo.InvariantCulture, out speed))
		{
			MinecraftCommandReader.NormalizeId(MinecraftCommandDispatcher.SnbtString(value2));
			speed = 1f;
		}
		if (float.IsNaN(speed) || float.IsInfinity(speed))
		{
			throw new MinecraftCommandException("Brewing speed must be finite");
		}
	}

	private static bool BrewingFuel(MinecraftItemStack stack, out int uses, out float speed)
	{
		uses = 20;
		speed = 1f;
		if (stack == null || stack.IsEmpty)
		{
			return false;
		}
		if (stack.components.TryGetValue("minecraft:brewing_fuel", out var value))
		{
			try
			{
				DecodeBrewingFuel(value, out uses, out speed);
				return true;
			}
			catch (MinecraftCommandException)
			{
				return false;
			}
		}
		return stack.id == "minecraft:blaze_powder";
	}

	private void InitializeBrewing(MinecraftContainerBlock data, bool first, bool applying)
	{
		if (GetKind(data.Block.blockId) == Kind.Brewing)
		{
			if (first)
			{
				data.totalBrewTime = 400;
				data.totalBrewFuel = 20;
				data.brewSpeed = 1f;
			}
			if (first || applying)
			{
				UpdateBrewingBottles(data);
			}
		}
	}

	private void UpdateBrewingBottles(MinecraftContainerBlock data)
	{
		Dictionary<string, string> dictionary = null;
		for (int i = 0; i < 3; i++)
		{
			string key = "has_bottle_" + i;
			string text = (data.items[i].IsEmpty ? "false" : "true");
			if (State(data.Block, key) != text)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, string>(data.Block.state);
				}
				dictionary[key] = text;
			}
		}
		if (dictionary != null)
		{
			world.UpdatePlacedState(data.Block, dictionary);
		}
	}

	private void BrewTick(MinecraftContainerBlock data)
	{
		if (data.brewFuel <= 0 && BrewingFuel(data.items[4], out var uses, out var speed))
		{
			data.brewFuel = Math.Max(0, uses);
			data.totalBrewFuel = data.brewFuel;
			data.brewSpeed = speed;
			ConsumeBrewingItem(data, 4);
			NotifyChanged();
		}
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (RecipeFor(data.items[i], data.items[3]) != null)
			{
				flag = true;
				break;
			}
		}
		if (data.brewTime > 0)
		{
			data.brewTime--;
			if (data.brewTime == 0 && flag)
			{
				for (int j = 0; j < 3; j++)
				{
					BrewRecipe brewRecipe = RecipeFor(data.items[j], data.items[3]);
					if (brewRecipe != null)
					{
						data.items[j] = brewRecipe.result.Clone();
					}
				}
				ConsumeBrewingItem(data, 3);
				MinecraftAudio.PlayAt("block.brewing_stand.brew", data.transform.position + Vector3.one * 1.25f);
				NotifyChanged();
				redstone?.NotifyAnalogChanged();
			}
			else if (!flag || data.items[3].id != data.brewIngredient)
			{
				data.brewTime = 0;
			}
		}
		else if (flag && data.brewFuel > 0)
		{
			data.brewFuel--;
			data.brewTime = Mathf.CeilToInt(400f / ((data.brewSpeed > 0f) ? data.brewSpeed : 1f));
			data.totalBrewTime = data.brewTime;
			data.brewIngredient = data.items[3].id;
		}
		UpdateBrewingBottles(data);
	}

	private void ConsumeBrewingItem(MinecraftContainerBlock data, int slot)
	{
		MinecraftItemStack minecraftItemStack = data.items[slot];
		string text = ((minecraftItemStack.id == "minecraft:dragon_breath") ? "minecraft:glass_bottle" : MinecraftContainerData.CookingFuel(minecraftItemStack)?.remainder);
		minecraftItemStack.count--;
		if (minecraftItemStack.IsEmpty)
		{
			data.items[slot] = new MinecraftItemStack();
		}
		if (!string.IsNullOrEmpty(text))
		{
			MinecraftItemStack minecraftItemStack2 = new MinecraftItemStack(text);
			if (data.items[slot].IsEmpty)
			{
				data.items[slot] = minecraftItemStack2;
			}
			else
			{
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack2, data.transform.position + Vector3.one * 1.25f);
			}
		}
	}

	private bool AcceptsBrewing(MinecraftContainerBlock data, int index, MinecraftItemStack stack, Vector3Int? face)
	{
		if (face.HasValue)
		{
			if (face.Value == Vector3Int.up && index != 3)
			{
				return false;
			}
			if (face.Value == Vector3Int.down && index == 4)
			{
				return false;
			}
			if (face.Value.y == 0 && index == 3)
			{
				return false;
			}
		}
		switch (index)
		{
		case 4:
		{
			int uses;
			float speed;
			return BrewingFuel(stack, out uses, out speed);
		}
		case 3:
			return IsBrewingReagent(stack);
		default:
			if (IsBrewingInput(stack))
			{
				if (face.HasValue)
				{
					return data.items[index].IsEmpty;
				}
				return true;
			}
			return false;
		}
	}

	private static bool ExtractsBrewing(int index, MinecraftItemStack stack, Vector3Int face)
	{
		if (face == Vector3Int.up)
		{
			if (index == 3)
			{
				return stack.id == "minecraft:glass_bottle";
			}
			return false;
		}
		if (face == Vector3Int.down)
		{
			if (index >= 3)
			{
				if (index == 3)
				{
					return stack.id == "minecraft:glass_bottle";
				}
				return false;
			}
			return true;
		}
		if (index >= 3)
		{
			return index == 4;
		}
		return true;
	}

	private int[] BrewingQuickMove(MinecraftItemStack item)
	{
		if (BrewingFuel(item, out var _, out var _))
		{
			if (IsBrewingReagent(item))
			{
				return new int[2] { 4, 3 };
			}
			return new int[1] { 4 };
		}
		if (IsBrewingReagent(item))
		{
			return new int[1] { 3 };
		}
		if (!IsBrewingInput(item))
		{
			return new int[0];
		}
		return new int[3] { 0, 1, 2 };
	}

	private int ContainerCapacity(MinecraftContainerBlock data, int slot, MinecraftItemStack item)
	{
		Kind kind = ((!(data == null)) ? GetKind(data.Block.blockId) : Kind.None);
		if (kind != Kind.Jukebox && kind != Kind.Bookshelf && (kind != Kind.Brewing || slot >= 3))
		{
			return Math.Min(64, item.MaxStack);
		}
		return 1;
	}

	private void ContainerSlotChanged(MinecraftContainerBlock data, int index)
	{
		if (!(data == null) && !(data.Block == null))
		{
			ShelfContentsChanged(data, index);
			if (GetKind(data.Block.blockId) == Kind.Brewing)
			{
				UpdateBrewingBottles(data);
			}
			redstone?.NotifyAnalogChanged();
		}
	}

	public IEnumerable<MinecraftContainerBlock> GolemHalves(MinecraftContainerBlock d)
	{
		if (d == null || d.removed || d.Block == null)
		{
			yield break;
		}
		MinecraftContainerBlock other = Partner(d);
		if (other != null && State(d.Block, "type") == "left")
		{
			yield return other;
			yield return d;
			yield break;
		}
		yield return d;
		if (other != null)
		{
			yield return other;
		}
	}

	public bool GolemCanReach(MinecraftContainerBlock d)
	{
		if (d != null && !d.removed && d.Block != null && !Blocked(d))
		{
			return GolemHalves(d).All((MinecraftContainerBlock h) => !Blocked(h));
		}
		return false;
	}

	public bool GolemBusy(MinecraftContainerBlock d)
	{
		return GolemHalves(d).Any((MinecraftContainerBlock h) => h.openers > 0);
	}

	public bool GolemMatches(MinecraftContainerBlock d, MinecraftItemStack held)
	{
		IEnumerable<MinecraftItemStack> source = GolemHalves(d).SelectMany((MinecraftContainerBlock h) => h.items);
		if (held != null && !held.IsEmpty)
		{
			if (source.Any((MinecraftItemStack s) => !s.IsEmpty))
			{
				return source.Any((MinecraftItemStack s) => !s.IsEmpty && s.id == held.id);
			}
			return true;
		}
		return source.Any((MinecraftItemStack s) => !s.IsEmpty);
	}

	public void GolemOpen(MinecraftContainerBlock d, bool opening)
	{
		foreach (MinecraftContainerBlock item in GolemHalves(d))
		{
			item.openers = Mathf.Max(0, item.openers + (opening ? 1 : (-1)));
			OpenSound(item, opening);
		}
		if (d != null && d.Block != null)
		{
			MinecraftSculk.Emit(opening ? 10 : 9, d.Block.transform.position + Vector3.one * 1.25f, player: false);
		}
	}

	public MinecraftItemStack GolemTransfer(MinecraftContainerBlock d, MinecraftItemStack hand)
	{
		if (!GolemMatches(d, hand))
		{
			return hand;
		}
		MinecraftContainerBlock[] array = GolemHalves(d).ToArray();
		MinecraftContainerBlock[] array2;
		if (hand == null || hand.IsEmpty)
		{
			array2 = array;
			foreach (MinecraftContainerBlock minecraftContainerBlock in array2)
			{
				for (int j = 0; j < minecraftContainerBlock.items.Length; j++)
				{
					if (!minecraftContainerBlock.items[j].IsEmpty)
					{
						MinecraftItemStack minecraftItemStack = minecraftContainerBlock.items[j].Clone();
						minecraftItemStack.count = Mathf.Min(16, minecraftItemStack.count);
						minecraftContainerBlock.items[j].count -= minecraftItemStack.count;
						if (minecraftContainerBlock.items[j].IsEmpty)
						{
							minecraftContainerBlock.items[j] = new MinecraftItemStack();
						}
						world.NotifyChanged(minecraftContainerBlock.Block.cell);
						return minecraftItemStack;
					}
				}
			}
			return new MinecraftItemStack();
		}
		array2 = array;
		foreach (MinecraftContainerBlock minecraftContainerBlock2 in array2)
		{
			for (int k = 0; k < minecraftContainerBlock2.items.Length; k++)
			{
				MinecraftItemStack minecraftItemStack2 = minecraftContainerBlock2.items[k];
				if (minecraftItemStack2.IsEmpty)
				{
					minecraftContainerBlock2.items[k] = hand.Clone();
					world.NotifyChanged(minecraftContainerBlock2.Block.cell);
					return new MinecraftItemStack();
				}
				if (minecraftItemStack2.CanStackWith(hand) && minecraftItemStack2.count < minecraftItemStack2.MaxStack)
				{
					int num = Mathf.Min(hand.count, minecraftItemStack2.MaxStack - minecraftItemStack2.count);
					minecraftItemStack2.count += num;
					hand.count -= num;
					world.NotifyChanged(minecraftContainerBlock2.Block.cell);
					if (hand.IsEmpty)
					{
						return new MinecraftItemStack();
					}
				}
			}
		}
		return hand;
	}

	public bool OpenExternal(string title, MinecraftItemStack[] items, Func<Vector3> position, Func<bool> valid)
	{
		Resolve();
		if (manager == null || manager.isSpectator || items == null || position == null || valid == null || !valid())
		{
			return false;
		}
		inventory.Close();
		externalItems = items;
		externalTitle = title;
		externalPosition = position;
		externalValid = valid;
		for (int i = 0; i < items.Length; i++)
		{
			if (items[i] == null)
			{
				items[i] = new MinecraftItemStack();
			}
		}
		MinecraftAudio.PlayAt("block.chest.open", position());
		inventory.Open();
		GetComponent<MinecraftInventoryUI>()?.SetRecipeBook(open: false);
		if (!inventory.IsOpen)
		{
			CloseSession();
		}
		return inventory.IsOpen;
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
		if (world == null)
		{
			world = GetComponent<MinecraftBlockWorld>();
		}
		if (redstone == null)
		{
			redstone = GetComponent<MinecraftRedstoneWorld>();
		}
	}

	public static bool IsShulker(string id)
	{
		if (!(id == "minecraft:shulker_box"))
		{
			return id.EndsWith("_shulker_box", StringComparison.Ordinal);
		}
		return true;
	}

	public static Kind GetKind(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return Kind.None;
		}
		if (id == "minecraft:decorated_pot")
		{
			return Kind.Pot;
		}
		if (id == "minecraft:chiseled_bookshelf")
		{
			return Kind.Bookshelf;
		}
		if (id.EndsWith("_shelf", StringComparison.Ordinal))
		{
			return Kind.Shelf;
		}
		if (id == "minecraft:brewing_stand")
		{
			return Kind.Brewing;
		}
		if (IsShulker(id))
		{
			return Kind.Shulker;
		}
		switch (id)
		{
		case "minecraft:ender_chest":
			return Kind.EnderChest;
		default:
			if (!id.EndsWith("_copper_chest", StringComparison.Ordinal) && !(id == "minecraft:copper_chest"))
			{
				switch (id)
				{
				case "minecraft:barrel":
					return Kind.Barrel;
				case "minecraft:hopper":
					return Kind.Hopper;
				case "minecraft:dispenser":
					return Kind.Dispenser;
				case "minecraft:dropper":
					return Kind.Dropper;
				case "minecraft:furnace":
				case "minecraft:smoker":
				case "minecraft:blast_furnace":
					return Kind.Furnace;
				case "minecraft:jukebox":
					return Kind.Jukebox;
				default:
					return Kind.None;
				}
			}
			goto case "minecraft:chest";
		case "minecraft:chest":
		case "minecraft:trapped_chest":
			return Kind.Chest;
		}
	}

	public static Vector3Int Direction(string value)
	{
		return value switch
		{
			"south" => Vector3Int.forward, 
			"east" => Vector3Int.right, 
			"west" => Vector3Int.left, 
			"up" => Vector3Int.up, 
			"down" => Vector3Int.down, 
			_ => Vector3Int.back, 
		};
	}

	public static string State(MinecraftPlacedBlock b, string key, string fallback = "")
	{
		if (!b.state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	public void OnPlaced(MinecraftPlacedBlock block, MinecraftItemStack source = null, bool updateConnections = true)
	{
		Resolve();
		if (block == null)
		{
			return;
		}
		Kind kind = GetKind(block.blockId);
		if (kind == Kind.None)
		{
			return;
		}
		if (!block.TryGetComponent<MinecraftContainerBlock>(out var component))
		{
			component = block.gameObject.AddComponent<MinecraftContainerBlock>();
		}
		component.Owner = this;
		component.Block = block;
		blocks.Add(component);
		bool flag = !component.initialized;
		if (flag)
		{
			component.initialized = true;
			MinecraftContainerBlock minecraftContainerBlock = component;
			int size;
			switch (kind)
			{
			default:
				size = 27;
				break;
			case Kind.Jukebox:
			case Kind.Pot:
				size = 1;
				break;
			case Kind.Bookshelf:
				size = 6;
				break;
			case Kind.Furnace:
			case Kind.Shelf:
				size = 3;
				break;
			case Kind.Dispenser:
			case Kind.Dropper:
				size = 9;
				break;
			case Kind.Hopper:
			case Kind.Brewing:
				size = 5;
				break;
			}
			minecraftContainerBlock.items = MinecraftContainerContents.Empty(size);
		}
		bool flag2 = source != null && !component.sourceApplied;
		if (flag2)
		{
			component.sourceApplied = true;
			if (source.components.TryGetValue("minecraft:container", out var value) && kind != Kind.EnderChest)
			{
				try
				{
					component.items = MinecraftContainerContents.Parse(value, component.items.Length);
				}
				catch (MinecraftCommandException ex)
				{
					Debug.LogWarning("Container component: " + ex.Message);
				}
			}
			if (source.components.TryGetValue("minecraft:custom_name", out var value2))
			{
				try
				{
					component.customName = MinecraftCommandDispatcher.TextComponent(value2);
				}
				catch (MinecraftCommandException)
				{
					component.customName = null;
				}
			}
		}
		if (flag && updateConnections && kind == Kind.Chest)
		{
			PairChest(component);
		}
		if ((flag || flag2) && kind == Kind.Jukebox && !component.items[0].IsEmpty)
		{
			StartMusic(component);
		}
		if (kind == Kind.Bookshelf || kind == Kind.Shelf)
		{
			InitializeShelf(component, flag, flag2);
		}
		if (kind == Kind.Pot)
		{
			InitializePot(component, source, flag, flag2);
		}
		if (kind == Kind.Brewing)
		{
			InitializeBrewing(component, flag, flag2);
		}
	}

	public void Forget(MinecraftContainerBlock data)
	{
		blocks.Remove(data);
		if (session.Contains(data))
		{
			inventory?.Close();
		}
	}

	private MinecraftContainerBlock At(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null || GetKind(minecraftPlacedBlock.blockId) == Kind.None)
		{
			return null;
		}
		MinecraftContainerBlock component = minecraftPlacedBlock.GetComponent<MinecraftContainerBlock>();
		if (component == null)
		{
			OnPlaced(minecraftPlacedBlock);
			component = minecraftPlacedBlock.GetComponent<MinecraftContainerBlock>();
		}
		return component;
	}

	private void Change(MinecraftContainerBlock d, string key, string value)
	{
		if (!(d == null) && !(d.Block == null) && !(State(d.Block, key) == value))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(d.Block.state);
			dictionary[key] = value;
			world.UpdatePlacedState(d.Block, dictionary);
		}
	}

	private Vector3Int Connected(MinecraftContainerBlock d)
	{
		Vector3Int vector3Int = Direction(State(d.Block, "facing", "north"));
		Vector3Int vector3Int2 = new Vector3Int(-vector3Int.z, 0, vector3Int.x);
		return d.Block.cell + ((State(d.Block, "type", "single") == "left") ? vector3Int2 : (-vector3Int2));
	}

	private MinecraftContainerBlock Partner(MinecraftContainerBlock d)
	{
		if (GetKind(d.Block.blockId) != Kind.Chest || State(d.Block, "type", "single") == "single")
		{
			return null;
		}
		MinecraftContainerBlock minecraftContainerBlock = At(Connected(d));
		if (!(minecraftContainerBlock != null) || !(minecraftContainerBlock.Block.blockId == d.Block.blockId) || !(State(minecraftContainerBlock.Block, "facing") == State(d.Block, "facing")) || !(State(minecraftContainerBlock.Block, "type", "single") != State(d.Block, "type", "single")) || !(State(minecraftContainerBlock.Block, "type", "single") != "single"))
		{
			return null;
		}
		return minecraftContainerBlock;
	}

	private void PairChest(MinecraftContainerBlock d)
	{
		string text = State(d.Block, "type", "single");
		if (text == "single")
		{
			return;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(Connected(d));
		if (!(minecraftPlacedBlock == null) && !(minecraftPlacedBlock.blockId != d.Block.blockId) && !(State(minecraftPlacedBlock, "type", "single") != "single") && !(State(minecraftPlacedBlock, "facing") != State(d.Block, "facing")))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
			dictionary["type"] = ((text == "left") ? "right" : "left");
			world.UpdatePlacedState(minecraftPlacedBlock, dictionary);
			if (minecraftPlacedBlock.GetComponent<MinecraftContainerBlock>() == null)
			{
				OnPlaced(minecraftPlacedBlock);
			}
		}
	}

	public static void ResolveChestPlacement(MinecraftBlockWorld world, string id, Dictionary<string, string> state, Vector3Int cell, string face, bool secondary)
	{
		if (world == null || GetKind(id) != Kind.Chest)
		{
			return;
		}
		string text = state["facing"];
		state["type"] = "single";
		Func<Vector3Int, MinecraftPlacedBlock> func = delegate(Vector3Int offset)
		{
			MinecraftPlacedBlock minecraftPlacedBlock4 = world.BlockAt(cell + offset);
			return (!(minecraftPlacedBlock4 != null) || !(minecraftPlacedBlock4.blockId == id) || !(State(minecraftPlacedBlock4, "type", "single") == "single")) ? null : minecraftPlacedBlock4;
		};
		if (secondary && face != "up" && face != "down")
		{
			Vector3Int vector3Int = -Direction(face);
			MinecraftPlacedBlock minecraftPlacedBlock = func(vector3Int);
			if (minecraftPlacedBlock != null)
			{
				Vector3Int vector3Int2 = Direction(State(minecraftPlacedBlock, "facing", "north"));
				if (vector3Int2.x == 0 != (vector3Int.x == 0))
				{
					text = (state["facing"] = State(minecraftPlacedBlock, "facing", "north"));
					Vector3Int vector3Int3 = new Vector3Int(-vector3Int2.z, 0, vector3Int2.x);
					state["type"] = ((vector3Int == -vector3Int3) ? "right" : "left");
				}
			}
		}
		if (state["type"] == "single" && !secondary)
		{
			Vector3Int vector3Int4 = Direction(text);
			Vector3Int vector3Int5 = new Vector3Int(-vector3Int4.z, 0, vector3Int4.x);
			MinecraftPlacedBlock minecraftPlacedBlock2 = func(vector3Int5);
			MinecraftPlacedBlock minecraftPlacedBlock3 = func(-vector3Int5);
			if (minecraftPlacedBlock2 != null && State(minecraftPlacedBlock2, "facing") == text)
			{
				state["type"] = "left";
			}
			else if (minecraftPlacedBlock3 != null && State(minecraftPlacedBlock3, "facing") == text)
			{
				state["type"] = "right";
			}
		}
	}

	private bool Blocked(MinecraftContainerBlock d)
	{
		Kind kind = GetKind(d.Block.blockId);
		if (kind != Kind.Chest && kind != Kind.EnderChest && kind != Kind.Shulker)
		{
			return false;
		}
		Vector3Int cell = d.Block.cell;
		Vector3 vector2;
		Vector3 vector3;
		if (kind == Kind.Shulker)
		{
			Vector3 vector = Direction(State(d.Block, "facing", "up"));
			vector2 = cell + Vector3.one * 0.5f + vector * 0.75f;
			vector3 = Vector3.one * 0.49f;
			vector3 -= new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z)) * 0.25f;
		}
		else
		{
			vector2 = cell + new Vector3(0.5f, 1.5f, 0.5f);
			vector3 = Vector3.one * 0.49f;
		}
		Collider[] array = Physics.OverlapBox(vector2 * 2.5f, vector3 * 2.5f, Quaternion.identity, -1, QueryTriggerInteraction.Ignore);
		foreach (Collider collider in array)
		{
			if (collider.GetComponentInParent<MinecraftContainerBlock>() == d || manager.minecraftController.IsSelf(collider) || collider.GetComponentInParent<MinecraftNpcHealth>() != null)
			{
				continue;
			}
			if (kind != Kind.Shulker)
			{
				MinecraftPlacedBlock componentInParent = collider.GetComponentInParent<MinecraftPlacedBlock>();
				if (componentInParent != null)
				{
					MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(componentInParent.blockId);
					if (minecraftBlockDefinition == null || minecraftBlockDefinition.noOcclusion || !MinecraftBlockCatalog.GetCollisionBoxes(componentInParent.blockId, componentInParent.state).Any((Bounds b) => b.size.x >= 0.999f && b.size.y >= 0.999f && b.size.z >= 0.999f))
					{
						continue;
					}
				}
			}
			if (collider.enabled && collider.gameObject.activeInHierarchy)
			{
				return true;
			}
		}
		return false;
	}

	public bool TryInteract(MinecraftPlacedBlock block, int requestedSlot = -1)
	{
		Resolve();
		if (block == null || manager == null || !manager.isMinecraftMode || manager.isSpectator)
		{
			return false;
		}
		Kind kind = GetKind(block.blockId);
		if (kind == Kind.None)
		{
			return false;
		}
		OnPlaced(block);
		MinecraftContainerBlock component = block.GetComponent<MinecraftContainerBlock>();
		switch (kind)
		{
		case Kind.Bookshelf:
		case Kind.Shelf:
			return InteractShelf(component, requestedSlot);
		case Kind.Pot:
			return InteractPot(component, requestedSlot);
		case Kind.Jukebox:
		{
			if (!component.items[0].IsEmpty)
			{
				EjectRecord(component);
				return true;
			}
			int slot = ((requestedSlot < 0) ? inventory.selected : requestedSlot);
			MinecraftItemStack slot2 = inventory.GetSlot(slot);
			if (MinecraftContainerData.GetSong(slot2) == null)
			{
				return false;
			}
			component.items[0] = slot2.Clone();
			component.items[0].count = 1;
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			StartMusic(component);
			return true;
		}
		default:
		{
			MinecraftContainerBlock minecraftContainerBlock = Partner(component);
			if (Blocked(component) || (minecraftContainerBlock != null && Blocked(minecraftContainerBlock)))
			{
				return true;
			}
			if (MinecraftBlockCatalog.HasTag(block.blockId, "minecraft:guarded_by_piglins"))
			{
				GetComponent<MinecraftEntityWorld>()?.AngerPiglinsAtPlayer(base.transform.position, requireSight: true);
			}
			inventory.Close();
			if (minecraftContainerBlock != null && State(component.Block, "type") == "left")
			{
				session.Add(minecraftContainerBlock);
				session.Add(component);
			}
			else
			{
				session.Add(component);
				if (minecraftContainerBlock != null)
				{
					session.Add(minecraftContainerBlock);
				}
			}
			foreach (MinecraftContainerBlock item in session)
			{
				item.openers++;
				OpenSound(item, opening: true);
				if (GetKind(item.Block.blockId) == Kind.Barrel)
				{
					Change(item, "open", "true");
				}
			}
			MinecraftSculk.Emit(10, block.transform.position + Vector3.one * 1.25f, player: true);
			inventory.Open();
			GetComponent<MinecraftInventoryUI>()?.SetRecipeBook(open: false);
			return true;
		}
		}
	}

	private void OpenSound(MinecraftContainerBlock d, bool opening)
	{
		Kind kind = GetKind(d.Block.blockId);
		if (kind != Kind.Chest || !(State(d.Block, "type") == "left"))
		{
			string text = kind switch
			{
				Kind.Barrel => "block.barrel.", 
				Kind.EnderChest => "block.ender_chest.", 
				Kind.Shulker => "block.shulker_box.", 
				Kind.Chest => d.Block.blockId.Contains("copper") ? "block.copper_chest." : "block.chest.", 
				_ => null, 
			};
			if (text != null)
			{
				MinecraftContainerData.Play(text + (opening ? "open" : "close"), d.transform.position + Vector3.one * 1.25f);
			}
		}
	}

	public void CloseSession()
	{
		if (externalItems != null)
		{
			if (externalValid != null && externalValid())
			{
				MinecraftAudio.PlayAt("block.chest.close", externalPosition());
			}
			externalItems = null;
			externalTitle = null;
			externalPosition = null;
			externalValid = null;
		}
		if (!IsOpen)
		{
			return;
		}
		MinecraftContainerBlock[] array = session.ToArray();
		session.Clear();
		MinecraftContainerBlock[] array2 = array;
		foreach (MinecraftContainerBlock minecraftContainerBlock in array2)
		{
			if (minecraftContainerBlock != null && !minecraftContainerBlock.removed)
			{
				minecraftContainerBlock.openers = Math.Max(0, minecraftContainerBlock.openers - 1);
				OpenSound(minecraftContainerBlock, opening: false);
				MinecraftSculk.Emit(9, minecraftContainerBlock.transform.position + Vector3.one * 1.25f, player: true);
				if (GetKind(minecraftContainerBlock.Block.blockId) == Kind.Barrel)
				{
					Change(minecraftContainerBlock, "open", "false");
				}
			}
		}
	}

	public void ExitMode()
	{
		CloseSession();
		foreach (MinecraftContainerBlock block in blocks)
		{
			if (block != null && block.music != null)
			{
				block.music.Pause();
			}
		}
	}

	private void Update()
	{
		Resolve();
		if (manager == null)
		{
			return;
		}
		foreach (MinecraftContainerBlock block in blocks)
		{
			if (block != null && block.music != null && block.playing)
			{
				if (!manager.isMinecraftMode || manager.WorldPaused)
				{
					block.music.Pause();
				}
				else if (!block.music.isPlaying)
				{
					block.music.UnPause();
				}
			}
		}
		if (!IsOpen)
		{
			return;
		}
		if (externalItems != null)
		{
			if (!manager.isMinecraftMode || !inventory.IsOpen || !externalValid() || (externalPosition() - base.transform.position).sqrMagnitude > 400f)
			{
				inventory.Close();
			}
			return;
		}
		if (!manager.isMinecraftMode || !inventory.IsOpen || session.Any((MinecraftContainerBlock d) => d == null || d.removed || d.Block == null || world.BlockAt(d.Block.cell) != d.Block))
		{
			inventory.Close();
			return;
		}
		MinecraftPlayerController minecraftController = manager.minecraftController;
		DVec position = minecraftController.Simulation.position;
		double x = position.x;
		double num = position.y + (double)minecraftController.EyeHeight;
		double z = position.z;
		Vector3Int cell = Active.Block.cell;
		double num2 = Math.Max(Math.Max((double)cell.x - x, x - (double)cell.x - 1.0), 0.0);
		double num3 = Math.Max(Math.Max((double)cell.y - num, num - (double)cell.y - 1.0), 0.0);
		double num4 = Math.Max(Math.Max((double)cell.z - z, z - (double)cell.z - 1.0), 0.0);
		double num5 = world.EffectiveInteractionRange + 4f;
		if (num2 * num2 + num3 * num3 + num4 * num4 >= num5 * num5)
		{
			inventory.Close();
		}
	}

	public void CollectRemovalDrops(MinecraftPlacedBlock block, List<MinecraftItemStack> drops, bool creative, bool allowDrops = true)
	{
		Resolve();
		MinecraftContainerBlock component = block.GetComponent<MinecraftContainerBlock>();
		if (component == null || component.removed)
		{
			return;
		}
		if (session.Contains(component))
		{
			inventory.Close();
		}
		MinecraftContainerBlock minecraftContainerBlock = Partner(component);
		if (minecraftContainerBlock != null)
		{
			Change(minecraftContainerBlock, "type", "single");
		}
		if (GetKind(block.blockId) == Kind.Shelf || GetKind(block.blockId) == Kind.Bookshelf)
		{
			BeforeShelfRemoval(component);
		}
		if (GetKind(block.blockId) == Kind.Pot)
		{
			CollectPotDrop(component, drops, creative, allowDrops);
		}
		component.removed = true;
		blocks.Remove(component);
		StopMusic(component);
		Kind kind = GetKind(block.blockId);
		if (allowDrops && kind != Kind.EnderChest)
		{
			if (kind == Kind.Shulker)
			{
				bool flag = component.items.Any((MinecraftItemStack s) => !s.IsEmpty);
				MinecraftItemStack minecraftItemStack = drops.FirstOrDefault((MinecraftItemStack s) => s.id == block.blockId);
				if (minecraftItemStack == null && (!creative || flag))
				{
					minecraftItemStack = new MinecraftItemStack(block.blockId);
					drops.Add(minecraftItemStack);
				}
				if (minecraftItemStack != null)
				{
					if (flag)
					{
						minecraftItemStack.components["minecraft:container"] = MinecraftContainerContents.Encode(component.items);
					}
					if (!string.IsNullOrEmpty(component.customName))
					{
						minecraftItemStack.components["minecraft:custom_name"] = MinecraftContainerContents.Quote(component.customName);
					}
				}
			}
			else
			{
				MinecraftItemStack[] items = component.items;
				foreach (MinecraftItemStack minecraftItemStack2 in items)
				{
					if (!minecraftItemStack2.IsEmpty)
					{
						drops.Add(minecraftItemStack2.Clone());
					}
				}
			}
			if (kind == Kind.Furnace)
			{
				AwardExperience(component);
			}
		}
		component.items = MinecraftContainerContents.Empty(component.items.Length);
	}

	public void CopyPick(MinecraftPlacedBlock block, MinecraftItemStack item, bool includeData = false)
	{
		MinecraftContainerBlock component = block.GetComponent<MinecraftContainerBlock>();
		if (component == null || GetKind(block.blockId) == Kind.EnderChest)
		{
			return;
		}
		if (GetKind(block.blockId) == Kind.Pot)
		{
			CopyPotDecorations(component, item);
		}
		if (includeData)
		{
			if (component.items.Any((MinecraftItemStack s) => !s.IsEmpty))
			{
				item.components["minecraft:container"] = MinecraftContainerContents.Encode(component.items);
			}
			if (!string.IsNullOrEmpty(component.customName))
			{
				item.components["minecraft:custom_name"] = MinecraftContainerContents.Quote(component.customName);
			}
		}
	}

	public int ComparatorOutput(MinecraftPlacedBlock block, Vector3Int? towards = null)
	{
		Resolve();
		MinecraftContainerBlock component = block.GetComponent<MinecraftContainerBlock>();
		if (component == null || component.removed)
		{
			return 0;
		}
		switch (GetKind(block.blockId))
		{
		case Kind.EnderChest:
			return 0;
		case Kind.Jukebox:
			return MinecraftContainerData.GetSong(component.items[0])?.signal ?? 0;
		case Kind.Bookshelf:
		case Kind.Shelf:
			return ShelfComparator(component, towards);
		default:
		{
			List<MinecraftItemStack> list = Storage(component);
			float num = 0f;
			int num2 = 0;
			foreach (MinecraftItemStack item in list)
			{
				if (!item.IsEmpty)
				{
					num2++;
					num += (float)item.count / (float)Math.Min(64, item.MaxStack);
				}
			}
			return Mathf.FloorToInt(num / (float)list.Count * 14f) + ((num2 > 0) ? 1 : 0);
		}
		}
	}

	public int DirectSignal(MinecraftPlacedBlock block)
	{
		MinecraftContainerBlock component = block.GetComponent<MinecraftContainerBlock>();
		if (component == null)
		{
			return 0;
		}
		if (GetKind(block.blockId) != Kind.Jukebox || !component.playing)
		{
			if (!(block.blockId == "minecraft:trapped_chest"))
			{
				return 0;
			}
			return Math.Min(15, component.openers);
		}
		return 15;
	}

	public void Tick()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		MinecraftContainerBlock[] array = blocks.ToArray();
		foreach (MinecraftContainerBlock minecraftContainerBlock in array)
		{
			if (minecraftContainerBlock == null || minecraftContainerBlock.removed || minecraftContainerBlock.Block == null)
			{
				blocks.Remove(minecraftContainerBlock);
				continue;
			}
			minecraftContainerBlock.previousOpen = minecraftContainerBlock.open;
			minecraftContainerBlock.open = Mathf.MoveTowards(minecraftContainerBlock.open, (minecraftContainerBlock.openers > 0) ? 1 : 0, 0.1f);
			switch (GetKind(minecraftContainerBlock.Block.blockId))
			{
			case Kind.Shulker:
				UpdateShulkerCollision(minecraftContainerBlock);
				break;
			case Kind.Furnace:
				Cook(minecraftContainerBlock);
				break;
			case Kind.Hopper:
				HopperTick(minecraftContainerBlock);
				break;
			case Kind.Shelf:
				TickShelf(minecraftContainerBlock);
				break;
			case Kind.Brewing:
				BrewTick(minecraftContainerBlock);
				break;
			case Kind.Dispenser:
			case Kind.Dropper:
				DispenserTick(minecraftContainerBlock);
				break;
			case Kind.Jukebox:
			{
				if (!minecraftContainerBlock.playing)
				{
					break;
				}
				MinecraftContainerData.Song song = MinecraftContainerData.GetSong(minecraftContainerBlock.items[0]);
				if (song == null || minecraftContainerBlock.songTicks >= Mathf.CeilToInt(song.seconds * 20f) + 20)
				{
					StopMusic(minecraftContainerBlock);
					break;
				}
				if (minecraftContainerBlock.songTicks % 20 == 0)
				{
					MinecraftSculk.Emit(10, minecraftContainerBlock.transform.position + Vector3.one * 1.25f, player: false);
				}
				minecraftContainerBlock.songTicks++;
				break;
			}
			}
		}
	}

	private void StartMusic(MinecraftContainerBlock d)
	{
		StopMusic(d);
		MinecraftContainerData.Song song = MinecraftContainerData.GetSong(d.items[0]);
		Change(d, "has_record", (!d.items[0].IsEmpty).ToString().ToLowerInvariant());
		if (song != null)
		{
			d.playing = true;
			d.songTicks = 0;
			if (d.music == null)
			{
				d.music = d.gameObject.AddComponent<AudioSource>();
				d.music.playOnAwake = false;
				d.music.dopplerLevel = 0f;
				d.music.spatialBlend = 1f;
				d.music.rolloffMode = AudioRolloffMode.Linear;
				d.music.minDistance = 10f;
				d.music.maxDistance = 160f;
			}
			MinecraftContainerData.Sound sound = MinecraftContainerData.GetSound(song.@event);
			d.music.clip = MinecraftContainerData.Clip(sound);
			MinecraftSoundOptions.SetSource(d.music, MinecraftSoundOptions.Category.Records, 1f);
			d.music.pitch = sound?.pitch ?? 1f;
			if (d.music.clip != null)
			{
				d.music.Play();
			}
			GetComponent<MinecraftChatSystem>()?.AddMessage("Now playing: " + song.title);
		}
	}

	private void StopMusic(MinecraftContainerBlock d)
	{
		d.playing = false;
		if (d.music != null)
		{
			d.music.Stop();
		}
	}

	private void EjectRecord(MinecraftContainerBlock d)
	{
		if (!d.items[0].IsEmpty)
		{
			MinecraftItemStack item = d.items[0];
			d.items[0] = new MinecraftItemStack();
			StopMusic(d);
			Change(d, "has_record", "false");
			MinecraftDroppedItem.SpawnAt(inventory, item, (d.Block.cell + new Vector3(0.5f, 1.01f, 0.5f)) * 2.5f);
		}
	}

	private void UpdateShulkerCollision(MinecraftContainerBlock d)
	{
		if (Mathf.Approximately(d.open, d.previousOpen) && d.extension != null)
		{
			return;
		}
		MinecraftPlayerController minecraftController = manager.minecraftController;
		Vector3 vector = Direction(State(d.Block, "facing", "up"));
		float num = d.open * 0.5f;
		if (d.open > d.previousOpen)
		{
			float num2 = d.previousOpen * 0.5f;
			float num3 = num - num2;
			Vector3 vector2 = new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
			Bounds bounds = new Bounds((d.Block.cell + Vector3.one * 0.5f + vector * (0.5f + (num + num2) * 0.5f)) * 2.5f, (Vector3.one - vector2 + vector2 * num3) * 2.5f);
			Vector3 vector3 = vector * (num3 + 0.01f);
			MinecraftPhysics simulation = minecraftController.Simulation;
			Bounds bounds2 = new Bounds(minecraftController.ToWorld(simulation.position) + Vector3.up * (float)simulation.Height * 0.5f * minecraftController.unitsPerBlock, new Vector3(0.6f, (float)simulation.Height, 0.6f) * minecraftController.unitsPerBlock);
			if (bounds.Intersects(bounds2))
			{
				minecraftController.ApplyPistonPush(new DVec(vector3.x, vector3.y, vector3.z));
			}
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (item != null && item.IsAvailable && bounds.Intersects(item.BodyBounds))
				{
					item.PushByPiston(vector3 * 2.5f);
				}
			}
		}
		if (d.extension == null)
		{
			GameObject gameObject = new GameObject("Shulker lid collision");
			gameObject.transform.SetParent(d.transform, worldPositionStays: false);
			d.extension = gameObject.AddComponent<BoxCollider>();
		}
		Vector3 vector4 = new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
		d.extension.center = (Vector3.one * 0.5f + vector * (0.5f + num * 0.5f)) * 2.5f;
		d.extension.size = (Vector3.one - vector4 + vector4 * Mathf.Max(0.0001f, num)) * 2.5f;
		d.extension.enabled = num > 0f;
		minecraftController.World?.UpdateCollider(d.extension);
	}

	private void InitializePot(MinecraftContainerBlock data, MinecraftItemStack source, bool first, bool applying)
	{
		if (applying || first)
		{
			string value = "{}";
			if (applying && !source.components.TryGetValue("minecraft:pot_decorations", out value))
			{
				value = "{back:'minecraft:brick',left:'minecraft:brick',right:'minecraft:brick',front:'minecraft:brick'}";
			}
			string text = MinecraftPotDecorations.Encode(MinecraftPotDecorations.Parse(value));
			if (State(data.Block, "minecraft:pot_decorations") != text)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(data.Block.state);
				dictionary["minecraft:pot_decorations"] = text;
				world.UpdatePlacedState(data.Block, dictionary, notifyNeighbors: false);
			}
		}
	}

	private bool InteractPot(MinecraftContainerBlock data, int requestedSlot)
	{
		int slot = ((requestedSlot < 0) ? inventory.selected : requestedSlot);
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		MinecraftItemStack minecraftItemStack = data.items[0];
		bool flag = !slot2.IsEmpty && (minecraftItemStack.IsEmpty || (minecraftItemStack.CanStackWith(slot2) && minecraftItemStack.count < minecraftItemStack.MaxStack));
		Vector3 position = data.Block.cell + new Vector3(0.5f, 1.2f, 0.5f);
		position *= 2.5f;
		if (flag)
		{
			if (minecraftItemStack.IsEmpty)
			{
				minecraftItemStack = slot2.Clone();
				minecraftItemStack.count = 0;
				data.items[0] = minecraftItemStack;
			}
			minecraftItemStack.count++;
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			MinecraftAudio.PlayAt("block.decorated_pot.insert", position, 1f, 0.7f + 0.5f * (float)minecraftItemStack.count / (float)minecraftItemStack.MaxStack);
			for (int i = 0; i < 7; i++)
			{
				MinecraftVisualEffects.SourceParticle("dust_plume", position, Vector3.zero);
			}
			NotifyChanged();
		}
		else
		{
			MinecraftAudio.PlayAt("block.decorated_pot.insert_fail", position);
		}
		data.Block.GetComponentInChildren<MinecraftDecoratedPotVisual>()?.Wobble(flag);
		MinecraftSculk.Emit(10, position, player: true);
		return true;
	}

	private static void CopyPotDecorations(MinecraftContainerBlock data, MinecraftItemStack item)
	{
		item.components["minecraft:pot_decorations"] = State(data.Block, "minecraft:pot_decorations", "{}");
	}

	private static void CollectPotDrop(MinecraftContainerBlock data, List<MinecraftItemStack> drops, bool creative, bool allowDrops)
	{
		if (!allowDrops || creative)
		{
			return;
		}
		if (State(data.Block, "cracked", "false") == "true")
		{
			drops.RemoveAll((MinecraftItemStack s) => s.id == "minecraft:decorated_pot");
			MinecraftItemStack[] array = MinecraftPotDecorations.Parse(State(data.Block, "minecraft:pot_decorations", "{}"));
			foreach (MinecraftItemStack minecraftItemStack in array)
			{
				if (!minecraftItemStack.IsEmpty)
				{
					drops.Add(minecraftItemStack.Clone());
				}
			}
		}
		else
		{
			MinecraftItemStack minecraftItemStack2 = drops.FirstOrDefault((MinecraftItemStack s) => s.id == "minecraft:decorated_pot");
			if (minecraftItemStack2 != null)
			{
				CopyPotDecorations(data, minecraftItemStack2);
			}
		}
	}

	public static void PreparePotBreak(MinecraftPlacedBlock block, MinecraftItemStack tool)
	{
		if (!(block == null) && !(block.blockId != "minecraft:decorated_pot") && tool != null && tool.GetEnchantment("silk_touch") <= 0)
		{
			string id = tool.id;
			MinecraftItemDefinition definition = tool.Definition;
			if ((definition != null && (definition.sword || definition.axe || definition.trident || definition.mace)) || id.EndsWith("_pickaxe", StringComparison.Ordinal) || id.EndsWith("_shovel", StringComparison.Ordinal) || id.EndsWith("_hoe", StringComparison.Ordinal))
			{
				block.state["cracked"] = "true";
			}
		}
	}

	private static bool ImpactProjectile(string id)
	{
		switch (id)
		{
		case "minecraft:arrow":
		case "minecraft:tipped_arrow":
		case "minecraft:spectral_arrow":
		case "minecraft:firework_rocket":
		case "minecraft:snowball":
		case "minecraft:fireball":
		case "minecraft:small_fireball":
		case "minecraft:egg":
		case "minecraft:trident":
		case "minecraft:dragon_fireball":
		case "minecraft:wither_skull":
		case "minecraft:wind_charge":
		case "minecraft:breeze_wind_charge":
			return true;
		default:
			return false;
		}
	}

	private static bool CanBreakPot(MinecraftItemStack source, MinecraftPlacedBlock block)
	{
		if (source == null || !source.components.TryGetValue("minecraft:can_break", out var value))
		{
			return false;
		}
		value = value.Trim();
		foreach (string item in value.StartsWith("[", StringComparison.Ordinal) ? MinecraftCommandReader.SplitTopLevel(value.Substring(1, value.Length - 2), ',') : new List<string> { value })
		{
			Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(item);
			bool flag = true;
			if (dictionary.TryGetValue("blocks", out var value2))
			{
				List<string> obj = (value2.StartsWith("[", StringComparison.Ordinal) ? MinecraftCommandReader.SplitTopLevel(value2.Substring(1, value2.Length - 2), ',') : new List<string> { value2 });
				flag = false;
				foreach (string item2 in obj)
				{
					string text = MinecraftCommandDispatcher.SnbtString(item2);
					if (text.StartsWith("#", StringComparison.Ordinal) ? MinecraftBlockCatalog.HasTag(block.blockId, text.Substring(1)) : (MinecraftItemRegistry.NormalizeId(text) == block.blockId))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag && dictionary.TryGetValue("state", out var value3))
			{
				foreach (KeyValuePair<string, string> item3 in MinecraftCommandDispatcher.ComponentMap(value3))
				{
					string text2 = State(block, item3.Key);
					if (item3.Value.StartsWith("{", StringComparison.Ordinal))
					{
						Dictionary<string, string> dictionary2 = MinecraftCommandDispatcher.ComponentMap(item3.Value);
						if (!double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || (dictionary2.TryGetValue("min", out var value4) && result < double.Parse(MinecraftCommandDispatcher.SnbtString(value4), CultureInfo.InvariantCulture)) || (dictionary2.TryGetValue("max", out var value5) && result > double.Parse(MinecraftCommandDispatcher.SnbtString(value5), CultureInfo.InvariantCulture)))
						{
							flag = false;
						}
					}
					else if (text2 != MinecraftCommandDispatcher.SnbtString(item3.Value))
					{
						flag = false;
					}
				}
			}
			if (flag && !dictionary.ContainsKey("nbt") && !dictionary.ContainsKey("components") && !dictionary.ContainsKey("predicates"))
			{
				return true;
			}
		}
		return false;
	}

	public bool PotProjectileHit(MinecraftPlacedBlock block, bool mob, string projectileId = "minecraft:arrow", MinecraftItemStack source = null, bool playerOwned = true)
	{
		Resolve();
		if (block == null || block.blockId != "minecraft:decorated_pot" || !MinecraftCommandRules.GetBool("projectiles_can_break_blocks") || (mob && !MinecraftCommandRules.GetBool("mob_griefing")))
		{
			return false;
		}
		if (!ImpactProjectile(projectileId) || ((mob || (playerOwned && manager.isAdventure)) && !CanBreakPot(source, block)))
		{
			return false;
		}
		OnPlaced(block);
		block.state["cracked"] = "true";
		MinecraftBlockWorld.Target target = new MinecraftBlockWorld.Target
		{
			placed = block,
			itemId = block.blockId,
			bounds = new Bounds(block.transform.position + Vector3.one * 2.5f * 0.5f, Vector3.one * 2.5f)
		};
		GetComponent<MinecraftTerrainParticles>()?.Emit(target, broken: true);
		MinecraftAudio.PlayBlock(block.blockId, "break", target.bounds.center, block.state);
		return world.RemoveForPriming(block);
	}

	public static bool IsBookshelfBook(MinecraftItemStack item)
	{
		if (item == null || item.IsEmpty)
		{
			return false;
		}
		switch (item.id)
		{
		case "minecraft:book":
		case "minecraft:written_book":
		case "minecraft:enchanted_book":
		case "minecraft:writable_book":
		case "minecraft:knowledge_book":
			return true;
		default:
			return false;
		}
	}

	private void InitializeShelf(MinecraftContainerBlock data, bool first, bool applying)
	{
		Kind kind = GetKind(data.Block.blockId);
		if (kind != Kind.Bookshelf && kind != Kind.Shelf)
		{
			return;
		}
		if (kind == Kind.Bookshelf)
		{
			if (first || applying)
			{
				UpdateBookshelfState(data, -1);
			}
			return;
		}
		MinecraftShelfDisplay minecraftShelfDisplay = data.GetComponent<MinecraftShelfDisplay>();
		if (minecraftShelfDisplay == null)
		{
			minecraftShelfDisplay = data.gameObject.AddComponent<MinecraftShelfDisplay>();
		}
		minecraftShelfDisplay.Container = data;
		if (first)
		{
			data.powered = State(data.Block, "powered") == "true";
			if (data.powered)
			{
				ConnectShelf(data);
			}
		}
		if (first || applying)
		{
			minecraftShelfDisplay.Refresh();
		}
	}

	private int ShelfHitSlot(MinecraftContainerBlock data, int rows)
	{
		MinecraftBlockWorld.Target target = world.FindTarget();
		if (target?.placed != data.Block)
		{
			return -1;
		}
		Vector3Int vector3Int = Direction(State(data.Block, "facing", "north"));
		if (Vector3.Dot(target.normal, vector3Int) < 0.9f)
		{
			return -1;
		}
		Vector3 vector = target.point / 2.5f - data.Block.cell;
		return Mathf.Clamp(Mathf.FloorToInt(((vector3Int == Vector3Int.back) ? (1f - vector.x) : ((vector3Int == Vector3Int.forward) ? vector.x : ((vector3Int == Vector3Int.left) ? vector.z : (1f - vector.z)))) * 3f), 0, 2) + Mathf.Clamp(Mathf.FloorToInt((1f - vector.y) * (float)rows), 0, rows - 1) * 3;
	}

	private bool InteractShelf(MinecraftContainerBlock data, int requestedSlot)
	{
		Kind kind = GetKind(data.Block.blockId);
		int num = ((requestedSlot < 0) ? inventory.selected : requestedSlot);
		if (kind == Kind.Shelf && num == 40)
		{
			return false;
		}
		int num2 = ShelfHitSlot(data, (kind != Kind.Bookshelf) ? 1 : 2);
		if (num2 < 0)
		{
			return false;
		}
		MinecraftItemStack slot = inventory.GetSlot(num);
		MinecraftItemStack minecraftItemStack = data.items[num2];
		if (kind == Kind.Bookshelf)
		{
			if (minecraftItemStack.IsEmpty)
			{
				if (!IsBookshelfBook(slot))
				{
					return true;
				}
				data.items[num2] = slot.Clone();
				data.items[num2].count = 1;
				if (!manager.isCreative)
				{
					inventory.Remove(num, 1);
				}
				ShelfSound(data, (slot.id == "minecraft:enchanted_book") ? "block.chiseled_bookshelf.insert.enchanted" : "block.chiseled_bookshelf.insert");
			}
			else
			{
				data.items[num2] = new MinecraftItemStack();
				int num3 = inventory.Add(minecraftItemStack);
				if (num3 > 0)
				{
					MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
					minecraftItemStack2.count = num3;
					inventory.Drop(minecraftItemStack2);
				}
				ShelfSound(data, (minecraftItemStack.id == "minecraft:enchanted_book") ? "block.chiseled_bookshelf.pickup.enchanted" : "block.chiseled_bookshelf.pickup");
			}
			UpdateBookshelfState(data, num2);
			manager.minecraftController.TriggerSwing();
			return true;
		}
		TickShelf(data);
		if (State(data.Block, "powered") == "true")
		{
			List<MinecraftContainerBlock> list = ShelfChain(data);
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				MinecraftContainerBlock minecraftContainerBlock = list[i];
				for (int j = 0; j < 3; j++)
				{
					int slot2 = 9 - (list.Count - i) * 3 + j;
					MinecraftItemStack minecraftItemStack3 = inventory.GetSlot(slot2).Clone();
					MinecraftItemStack minecraftItemStack4 = minecraftContainerBlock.items[j];
					if (!minecraftItemStack3.IsEmpty || !minecraftItemStack4.IsEmpty)
					{
						minecraftContainerBlock.items[j] = minecraftItemStack3;
						inventory.SetSlotFromCommand(slot2, minecraftItemStack4);
						flag = true;
					}
				}
				ShelfContentsChanged(minecraftContainerBlock, -1);
			}
			if (!flag)
			{
				return false;
			}
			ShelfSound(data, "block.shelf.multi_swap");
		}
		else
		{
			if (minecraftItemStack.IsEmpty && slot.IsEmpty)
			{
				return false;
			}
			data.items[num2] = slot.Clone();
			inventory.SetSlotFromCommand(num, (manager.isCreative && minecraftItemStack.IsEmpty) ? slot : minecraftItemStack);
			ShelfSound(data, minecraftItemStack.IsEmpty ? "block.shelf.place_item" : (slot.IsEmpty ? "block.shelf.take_item" : "block.shelf.single_swap"));
			ShelfContentsChanged(data, num2);
		}
		manager.minecraftController.TriggerSwing();
		return true;
	}

	private static void ShelfSound(MinecraftContainerBlock data, string sound)
	{
		MinecraftAudio.PlayAt(sound, (data.Block.cell + Vector3.one * 0.5f) * 2.5f);
	}

	private void UpdateBookshelfState(MinecraftContainerBlock data, int slot)
	{
		if (slot >= 0)
		{
			data.lastInteractedSlot = slot;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(data.Block.state);
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			string key = "slot_" + i + "_occupied";
			string text = (data.items[i].IsEmpty ? "false" : "true");
			if (!dictionary.TryGetValue(key, out var value) || value != text)
			{
				dictionary[key] = text;
				flag = true;
			}
		}
		if (flag)
		{
			world.UpdatePlacedState(data.Block, dictionary);
		}
		redstone?.NotifyAnalogChanged();
		if (slot >= 0)
		{
			MinecraftSculk.Emit(11, data.transform.position + Vector3.one * 1.25f, player: true);
		}
	}

	private void ShelfContentsChanged(MinecraftContainerBlock data, int slot)
	{
		if (!(data == null) && !(data.Block == null))
		{
			switch (GetKind(data.Block.blockId))
			{
			case Kind.Bookshelf:
				UpdateBookshelfState(data, slot);
				break;
			case Kind.Shelf:
				data.GetComponent<MinecraftShelfDisplay>()?.Refresh();
				redstone?.NotifyAnalogChanged();
				MinecraftSculk.Emit(10, data.transform.position + Vector3.one * 1.25f, player: true);
				break;
			}
		}
	}

	private int ShelfComparator(MinecraftContainerBlock data, Vector3Int? towards = null)
	{
		if (GetKind(data.Block.blockId) == Kind.Bookshelf)
		{
			return data.lastInteractedSlot + 1;
		}
		if (towards.HasValue && towards.Value != -Direction(State(data.Block, "facing", "north")))
		{
			return 0;
		}
		return ((!data.items[0].IsEmpty) ? 1 : 0) | ((!data.items[1].IsEmpty) ? 2 : 0) | ((!data.items[2].IsEmpty) ? 4 : 0);
	}

	private static Vector3Int ShelfLeft(MinecraftContainerBlock data)
	{
		Vector3Int vector3Int = Direction(State(data.Block, "facing", "north"));
		return new Vector3Int(-vector3Int.z, 0, vector3Int.x);
	}

	private MinecraftContainerBlock ShelfNeighbor(MinecraftContainerBlock data, int offset)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(data.Block.cell + ShelfLeft(data) * offset);
		if (minecraftPlacedBlock == null || GetKind(minecraftPlacedBlock.blockId) != Kind.Shelf || State(minecraftPlacedBlock, "powered") != "true" || State(minecraftPlacedBlock, "facing") != State(data.Block, "facing"))
		{
			return null;
		}
		return minecraftPlacedBlock.GetComponent<MinecraftContainerBlock>();
	}

	private List<MinecraftContainerBlock> ShelfChain(MinecraftContainerBlock data)
	{
		List<MinecraftContainerBlock> list = new List<MinecraftContainerBlock> { data };
		for (int num = 1; num >= -1; num -= 2)
		{
			for (int i = 1; i < 3; i++)
			{
				MinecraftContainerBlock minecraftContainerBlock = ShelfNeighbor(data, num * i);
				if (minecraftContainerBlock == null)
				{
					break;
				}
				string text = State(minecraftContainerBlock.Block, "side_chain_part", "unconnected");
				if (text == "center" || text == ((num > 0) ? "left" : "right"))
				{
					if (num > 0)
					{
						list.Insert(0, minecraftContainerBlock);
					}
					else
					{
						list.Add(minecraftContainerBlock);
					}
				}
				if (text != "center")
				{
					break;
				}
			}
		}
		return list;
	}

	private void ConnectShelf(MinecraftContainerBlock data)
	{
		if (!(State(data.Block, "side_chain_part", "unconnected") != "unconnected"))
		{
			MinecraftContainerBlock minecraftContainerBlock = ShelfNeighbor(data, 1);
			MinecraftContainerBlock minecraftContainerBlock2 = ShelfNeighbor(data, -1);
			int num = ((!(minecraftContainerBlock == null)) ? ShelfChain(minecraftContainerBlock).Count : 0);
			int num2 = ((!(minecraftContainerBlock2 == null)) ? ShelfChain(minecraftContainerBlock2).Count : 0);
			int num3 = 1;
			string text = "unconnected";
			if (num > 0 && num + num3 <= 3)
			{
				text = "right";
				ConnectShelfSide(minecraftContainerBlock, left: false);
				num3 += num;
			}
			if (num2 > 0 && num2 + num3 <= 3)
			{
				text = ((text == "right") ? "center" : "left");
				ConnectShelfSide(minecraftContainerBlock2, left: true);
			}
			Change(data, "side_chain_part", text);
		}
	}

	private void ConnectShelfSide(MinecraftContainerBlock data, bool left)
	{
		string text = State(data.Block, "side_chain_part", "unconnected");
		Change(data, "side_chain_part", (!left) ? ((text == "unconnected" || text == "left") ? "left" : "center") : ((text == "unconnected" || text == "right") ? "right" : "center"));
	}

	private void DisconnectShelfSide(MinecraftContainerBlock data, bool left)
	{
		if (!(data == null))
		{
			string text = State(data.Block, "side_chain_part", "unconnected");
			Change(data, "side_chain_part", (!left) ? ((text == "unconnected" || text == "left") ? "unconnected" : "right") : ((text == "unconnected" || text == "right") ? "unconnected" : "left"));
		}
	}

	private void BeforeShelfRemoval(MinecraftContainerBlock data)
	{
		if (!(data == null) && GetKind(data.Block.blockId) == Kind.Shelf)
		{
			DisconnectShelfSide(ShelfNeighbor(data, 1), left: false);
			DisconnectShelfSide(ShelfNeighbor(data, -1), left: true);
		}
	}

	private void TickShelf(MinecraftContainerBlock data)
	{
		bool flag = redstone != null && redstone.GetSignal(data.Block.cell) > 0;
		if (State(data.Block, "powered") == "true" != flag)
		{
			if (!flag)
			{
				BeforeShelfRemoval(data);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(data.Block.state);
			dictionary["powered"] = (flag ? "true" : "false");
			dictionary["side_chain_part"] = "unconnected";
			world.UpdatePlacedState(data.Block, dictionary);
			data.powered = flag;
			if (flag)
			{
				ConnectShelf(data);
			}
			ShelfSound(data, flag ? "block.shelf.activate" : "block.shelf.deactivate");
			MinecraftSculk.Emit(flag ? 10 : 9, data.transform.position + Vector3.one * 1.25f, player: false);
		}
	}

	private List<MinecraftItemStack> Storage(MinecraftContainerBlock data)
	{
		return (from s in StorageSlots(data)
			select s.Value).ToList();
	}

	private List<Slot> StorageSlots(MinecraftContainerBlock data)
	{
		List<Slot> list = new List<Slot>();
		if (data == null || data.removed || GetKind(data.Block.blockId) == Kind.EnderChest)
		{
			return list;
		}
		MinecraftContainerBlock minecraftContainerBlock = Partner(data);
		MinecraftContainerBlock[] array = ((!(minecraftContainerBlock == null)) ? ((!(State(data.Block, "type") == "left")) ? new MinecraftContainerBlock[2] { data, minecraftContainerBlock } : new MinecraftContainerBlock[2] { minecraftContainerBlock, data }) : new MinecraftContainerBlock[1] { data });
		foreach (MinecraftContainerBlock minecraftContainerBlock2 in array)
		{
			for (int j = 0; j < minecraftContainerBlock2.items.Length; j++)
			{
				list.Add(new Slot
				{
					owner = minecraftContainerBlock2,
					items = minecraftContainerBlock2.items,
					index = j
				});
			}
		}
		return list;
	}

	private Slot SessionSlot(int index)
	{
		if (externalItems != null)
		{
			Slot result = default(Slot);
			result.items = externalItems;
			result.index = index;
			return result;
		}
		if (Current == Kind.EnderChest)
		{
			Slot result = default(Slot);
			result.items = ender;
			result.index = index;
			result.owner = Active;
			return result;
		}
		foreach (MinecraftContainerBlock item in session)
		{
			if (index < item.items.Length)
			{
				Slot result = default(Slot);
				result.items = item.items;
				result.index = index;
				result.owner = item;
				return result;
			}
			index -= item.items.Length;
		}
		throw new ArgumentOutOfRangeException("index");
	}

	public MinecraftItemStack GetSlot(int index)
	{
		if (index < 0 || index >= SlotCount)
		{
			return new MinecraftItemStack();
		}
		return SessionSlot(index).Value;
	}

	public bool CanPlace(int index, MinecraftItemStack item)
	{
		if (index < 0 || index >= SlotCount)
		{
			return false;
		}
		Slot slot = SessionSlot(index);
		return Accepts(slot.owner, slot.index, item, null);
	}

	public int SlotLimit(int index, MinecraftItemStack item)
	{
		if (index < 0 || index >= SlotCount)
		{
			return 0;
		}
		Slot slot = SessionSlot(index);
		return ContainerCapacity(slot.owner, slot.index, item);
	}

	private bool Accepts(MinecraftContainerBlock d, int index, MinecraftItemStack item, Vector3Int? face)
	{
		if (item == null || item.IsEmpty || d == null)
		{
			return true;
		}
		Kind kind = GetKind(d.Block.blockId);
		if (kind == Kind.Shulker && IsShulker(item.id))
		{
			return false;
		}
		switch (kind)
		{
		case Kind.Jukebox:
			if (index == 0 && MinecraftContainerData.GetSong(item) != null)
			{
				return d.items[0].IsEmpty;
			}
			return false;
		case Kind.Bookshelf:
			return IsBookshelfBook(item);
		case Kind.Brewing:
			return AcceptsBrewing(d, index, item, face);
		case Kind.Furnace:
			if (index == 2)
			{
				return false;
			}
			if (face.HasValue && index != ((!(face.Value == Vector3Int.up)) ? 1 : 0))
			{
				return false;
			}
			if (index != 1)
			{
				break;
			}
			if (MinecraftContainerData.CookingFuel(item) == null)
			{
				if (item.id == "minecraft:bucket")
				{
					return d.items[1].id != "minecraft:bucket";
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private bool CanExtract(Slot slot, Vector3Int face)
	{
		switch (GetKind(slot.owner.Block.blockId))
		{
		case Kind.Jukebox:
			return true;
		case Kind.Brewing:
			return ExtractsBrewing(slot.index, slot.Value, face);
		default:
			return true;
		case Kind.Furnace:
			if (face == Vector3Int.down)
			{
				if (slot.index != 2)
				{
					if (slot.index == 1)
					{
						if (!(slot.Value.id == "minecraft:bucket"))
						{
							return slot.Value.id == "minecraft:water_bucket";
						}
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public void SetSlot(int index, MinecraftItemStack stack)
	{
		if (index < 0 || index >= SlotCount)
		{
			return;
		}
		Slot slot = SessionSlot(index);
		MinecraftItemStack value = slot.Value;
		if (stack == null || stack.IsEmpty || Accepts(slot.owner, slot.index, stack, null))
		{
			slot.Value = ((stack == null || stack.IsEmpty) ? new MinecraftItemStack() : stack.Clone());
			if (!slot.Value.IsEmpty)
			{
				slot.Value.count = Math.Min(slot.Value.count, ContainerCapacity(slot.owner, slot.index, slot.Value));
			}
			if (Current == Kind.Furnace && slot.index == 2 && value.count > slot.Value.count)
			{
				AwardExperience(slot.owner);
			}
			ContainerSlotChanged(slot.owner, slot.index);
			NotifyChanged();
		}
	}

	public void NotifyChanged()
	{
		inventory?.NotifyChanged();
		redstone?.NotifyAnalogChanged();
	}

	public void Click(int index, bool right, bool shift = false)
	{
		if (index < 0 || index >= SlotCount)
		{
			return;
		}
		if (shift)
		{
			QuickMove(index + 41);
			return;
		}
		Slot slot = SessionSlot(index);
		MinecraftItemStack minecraftItemStack = slot.Value;
		MinecraftItemStack carried = inventory.carried;
		bool flag = false;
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
			flag = true;
		}
		else if (!CanPlace(index, carried))
		{
			if (!minecraftItemStack.IsEmpty && minecraftItemStack.CanStackWith(carried) && minecraftItemStack.count <= carried.MaxStack - carried.count)
			{
				carried.count += minecraftItemStack.count;
				minecraftItemStack.count = 0;
				flag = true;
			}
		}
		else if (minecraftItemStack.IsEmpty || minecraftItemStack.CanStackWith(carried))
		{
			int num2 = Math.Min(right ? 1 : carried.count, ContainerCapacity(slot.owner, slot.index, carried) - minecraftItemStack.count);
			if (num2 > 0)
			{
				if (minecraftItemStack.IsEmpty)
				{
					minecraftItemStack = carried.Clone();
					minecraftItemStack.count = 0;
					slot.Value = minecraftItemStack;
				}
				minecraftItemStack.count += num2;
				carried.count -= num2;
			}
		}
		else if (carried.count <= ContainerCapacity(slot.owner, slot.index, carried))
		{
			slot.Value = carried;
			inventory.carried = minecraftItemStack;
			flag = true;
		}
		if (slot.Value.IsEmpty)
		{
			slot.Value = new MinecraftItemStack();
		}
		if (inventory.carried.IsEmpty)
		{
			inventory.carried = new MinecraftItemStack();
		}
		if (flag && Current == Kind.Furnace && index == 2)
		{
			AwardExperience(slot.owner);
		}
		ContainerSlotChanged(slot.owner, slot.index);
		NotifyChanged();
	}

	public void QuickMove(int guiSlot)
	{
		if (guiSlot >= 41)
		{
			int num = guiSlot - 41;
			if (num < 0 || num >= SlotCount)
			{
				return;
			}
			Slot slot = SessionSlot(num);
			MinecraftItemStack value = slot.Value;
			if (!value.IsEmpty)
			{
				int count = value.count;
				int[] order = Enumerable.Range(0, 36).ToArray();
				InsertPlayer(value, order);
				if (Current == Kind.Furnace && num == 2 && count != value.count)
				{
					AwardExperience(slot.owner);
				}
				if (value.IsEmpty)
				{
					slot.Value = new MinecraftItemStack();
				}
				if (count != value.count)
				{
					ContainerSlotChanged(slot.owner, slot.index);
				}
				NotifyChanged();
			}
		}
		else
		{
			if (guiSlot < 0 || guiSlot >= 36)
			{
				return;
			}
			MinecraftItemStack slot2 = inventory.GetSlot(guiSlot);
			if (!slot2.IsEmpty)
			{
				int count2 = slot2.count;
				IEnumerable<int> source = Enumerable.Range(0, SlotCount);
				if (Current == Kind.Furnace)
				{
					source = ((MinecraftContainerData.Cooking(Active.Block.blockId, slot2) != null) ? new int[1] : ((MinecraftContainerData.CookingFuel(slot2) == null) ? new int[0] : new int[1] { 1 }));
				}
				else if (Current == Kind.Brewing)
				{
					source = BrewingQuickMove(slot2);
				}
				InsertSession(slot2, source.ToArray());
				if (count2 == slot2.count && (Current == Kind.Furnace || Current == Kind.Brewing))
				{
					InsertPlayer(slot2, ((guiSlot < 9) ? Enumerable.Range(9, 27) : Enumerable.Range(0, 9)).ToArray());
				}
				if (slot2.IsEmpty)
				{
					inventory.slots[guiSlot] = new MinecraftItemStack();
				}
				NotifyChanged();
			}
		}
	}

	private void InsertPlayer(MinecraftItemStack item, int[] order)
	{
		int[] array = order;
		foreach (int num in array)
		{
			MinecraftItemStack minecraftItemStack = inventory.slots[num];
			if (!minecraftItemStack.IsEmpty && minecraftItemStack.CanStackWith(item))
			{
				int num2 = Math.Min(item.count, Math.Max(0, minecraftItemStack.MaxStack - minecraftItemStack.count));
				minecraftItemStack.count += num2;
				item.count -= num2;
			}
		}
		array = order;
		foreach (int num3 in array)
		{
			if (!item.IsEmpty && inventory.slots[num3].IsEmpty)
			{
				inventory.slots[num3] = item.Clone();
				inventory.slots[num3].count = Math.Min(item.count, item.MaxStack);
				item.count -= inventory.slots[num3].count;
			}
		}
	}

	private void InsertSession(MinecraftItemStack item, int[] order)
	{
		for (int i = 0; i < 2; i++)
		{
			foreach (int index in order)
			{
				if (item.IsEmpty || !CanPlace(index, item))
				{
					continue;
				}
				Slot slot = SessionSlot(index);
				MinecraftItemStack minecraftItemStack = slot.Value;
				if ((i == 0 && (minecraftItemStack.IsEmpty || !minecraftItemStack.CanStackWith(item))) || (i == 1 && !minecraftItemStack.IsEmpty))
				{
					continue;
				}
				int num = Math.Min(item.count, Math.Max(0, ContainerCapacity(slot.owner, slot.index, item) - minecraftItemStack.count));
				if (num > 0)
				{
					if (minecraftItemStack.IsEmpty)
					{
						minecraftItemStack = item.Clone();
						minecraftItemStack.count = 0;
						slot.Value = minecraftItemStack;
					}
					minecraftItemStack.count += num;
					item.count -= num;
					ContainerSlotChanged(slot.owner, slot.index);
				}
			}
		}
	}

	public void Swap(int index, int playerSlot)
	{
		if (index < 0 || index >= SlotCount || playerSlot < 0 || playerSlot >= 41)
		{
			return;
		}
		Slot slot = SessionSlot(index);
		MinecraftItemStack slot2 = inventory.GetSlot(playerSlot);
		if (!CanPlace(index, slot2))
		{
			return;
		}
		MinecraftItemStack value = slot.Value;
		if (!slot2.IsEmpty && slot2.count > ContainerCapacity(slot.owner, slot.index, slot2))
		{
			if (!value.IsEmpty)
			{
				return;
			}
			MinecraftItemStack minecraftItemStack = slot2.Clone();
			minecraftItemStack.count = ContainerCapacity(slot.owner, slot.index, slot2);
			slot.Value = minecraftItemStack;
			inventory.Remove(playerSlot, minecraftItemStack.count);
		}
		else
		{
			slot.Value = slot2;
			inventory.SetSlotFromCommand(playerSlot, value);
		}
		if (Current == Kind.Furnace && index == 2 && !value.IsEmpty)
		{
			AwardExperience(slot.owner);
		}
		ContainerSlotChanged(slot.owner, slot.index);
		NotifyChanged();
	}

	public void DropSlot(int index, bool all)
	{
		if (index < 0 || index >= SlotCount)
		{
			return;
		}
		Slot slot = SessionSlot(index);
		MinecraftItemStack value = slot.Value;
		if (!value.IsEmpty)
		{
			MinecraftItemStack minecraftItemStack = value.Clone();
			minecraftItemStack.count = ((!all) ? 1 : value.count);
			value.count -= minecraftItemStack.count;
			if (value.IsEmpty)
			{
				slot.Value = new MinecraftItemStack();
			}
			inventory.Drop(minecraftItemStack);
			if (Current == Kind.Furnace && index == 2)
			{
				AwardExperience(slot.owner);
			}
			ContainerSlotChanged(slot.owner, slot.index);
			NotifyChanged();
		}
	}

	public void CollectMatching()
	{
		inventory.CollectMatching();
		MinecraftItemStack carried = inventory.carried;
		if (carried.IsEmpty)
		{
			return;
		}
		for (int i = 0; i < SlotCount; i++)
		{
			if (carried.count >= carried.MaxStack)
			{
				break;
			}
			Slot slot = SessionSlot(i);
			MinecraftItemStack value = slot.Value;
			if (!value.IsEmpty && value.CanStackWith(carried))
			{
				int num = Math.Min(value.count, carried.MaxStack - carried.count);
				value.count -= num;
				carried.count += num;
				if (value.IsEmpty)
				{
					slot.Value = new MinecraftItemStack();
				}
				if (num > 0 && Current == Kind.Furnace && i == 2)
				{
					AwardExperience(slot.owner);
				}
				if (num > 0)
				{
					ContainerSlotChanged(slot.owner, slot.index);
				}
			}
		}
		NotifyChanged();
	}

	private int InsertAutomation(MinecraftContainerBlock destination, MinecraftItemStack item, Vector3Int face)
	{
		if (destination == null || GetKind(destination.Block.blockId) == Kind.EnderChest)
		{
			return item.count;
		}
		List<Slot> list = StorageSlots(destination);
		bool flag = list.All((Slot s) => s.Value.IsEmpty);
		int count = item.count;
		for (int i = 0; i < 2; i++)
		{
			foreach (Slot item2 in list)
			{
				if (item.IsEmpty || !Accepts(item2.owner, item2.index, item, face))
				{
					continue;
				}
				MinecraftItemStack minecraftItemStack = item2.Value;
				if ((i == 0 && (minecraftItemStack.IsEmpty || !minecraftItemStack.CanStackWith(item))) || (i == 1 && !minecraftItemStack.IsEmpty))
				{
					continue;
				}
				int num = ContainerCapacity(item2.owner, item2.index, item);
				int num2 = Math.Min(item.count, Math.Max(0, num - minecraftItemStack.count));
				if (num2 > 0)
				{
					if (minecraftItemStack.IsEmpty)
					{
						minecraftItemStack = item.Clone();
						minecraftItemStack.count = 0;
						Slot slot = item2;
						slot.Value = minecraftItemStack;
					}
					minecraftItemStack.count += num2;
					item.count -= num2;
					if (GetKind(item2.owner.Block.blockId) == Kind.Jukebox)
					{
						StartMusic(item2.owner);
					}
					ContainerSlotChanged(item2.owner, item2.index);
				}
			}
		}
		if (count != item.count && flag && GetKind(destination.Block.blockId) == Kind.Hopper)
		{
			destination.cooldown = Math.Max(destination.cooldown, (destination.ticked >= ticks) ? 7 : 8);
		}
		return item.count;
	}

	private void HopperTick(MinecraftContainerBlock d)
	{
		d.ticked = ticks;
		d.cooldown--;
		bool flag = redstone == null || redstone.GetSignal(d.Block.cell) == 0;
		Change(d, "enabled", flag ? "true" : "false");
		if (d.cooldown > 0 || !flag)
		{
			return;
		}
		bool flag2 = false;
		Vector3Int vector3Int = Direction(State(d.Block, "facing", "down"));
		MinecraftContainerBlock minecraftContainerBlock = At(d.Block.cell + vector3Int);
		if (minecraftContainerBlock != null)
		{
			foreach (Slot item in StorageSlots(d))
			{
				if (!item.Value.IsEmpty)
				{
					MinecraftItemStack minecraftItemStack = item.Value.Clone();
					minecraftItemStack.count = 1;
					if (InsertAutomation(minecraftContainerBlock, minecraftItemStack, -vector3Int) == 0)
					{
						item.Value.count--;
						flag2 = true;
						break;
					}
				}
			}
		}
		if (!d.items.All((MinecraftItemStack s) => !s.IsEmpty && s.count >= Math.Min(64, s.MaxStack)))
		{
			MinecraftContainerBlock minecraftContainerBlock2 = At(d.Block.cell + Vector3Int.up);
			if (minecraftContainerBlock2 != null)
			{
				foreach (Slot item2 in StorageSlots(minecraftContainerBlock2))
				{
					if (item2.Value.IsEmpty || !CanExtract(item2, Vector3Int.down))
					{
						continue;
					}
					MinecraftItemStack minecraftItemStack2 = item2.Value.Clone();
					minecraftItemStack2.count = 1;
					if (InsertAutomation(d, minecraftItemStack2, Vector3Int.up) == 0)
					{
						item2.Value.count--;
						if (GetKind(minecraftContainerBlock2.Block.blockId) == Kind.Jukebox)
						{
							StopMusic(minecraftContainerBlock2);
							Change(minecraftContainerBlock2, "has_record", "false");
						}
						ContainerSlotChanged(item2.owner, item2.index);
						flag2 = true;
						break;
					}
				}
			}
			else
			{
				MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(d.Block.cell + Vector3Int.up);
				if (!(minecraftPlacedBlock != null) || !MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state).Any((Bounds b) => b.size.x >= 0.999f && b.size.y >= 0.999f && b.size.z >= 0.999f))
				{
					Bounds bounds = new Bounds((d.Block.cell + new Vector3(0.5f, 1.125f, 0.5f)) * 2.5f, new Vector3(1f, 1.75f, 1f) * 2.5f);
					MinecraftDroppedItem[] array = MinecraftDroppedItem.All.ToArray();
					foreach (MinecraftDroppedItem minecraftDroppedItem in array)
					{
						if (!(minecraftDroppedItem == null) && !minecraftDroppedItem.stack.IsEmpty && bounds.Intersects(new Bounds(minecraftDroppedItem.transform.position + Vector3.up * 0.125f * 2.5f, Vector3.one * 0.25f * 2.5f)))
						{
							int count = minecraftDroppedItem.stack.count;
							InsertAutomation(d, minecraftDroppedItem.stack, Vector3Int.up);
							if (minecraftDroppedItem.stack.count != count)
							{
								flag2 = true;
							}
							if (minecraftDroppedItem.stack.IsEmpty)
							{
								minecraftDroppedItem.gameObject.SetActive(value: false);
								UnityEngine.Object.Destroy(minecraftDroppedItem.gameObject);
							}
							if (flag2)
							{
								break;
							}
						}
					}
				}
			}
		}
		if (flag2)
		{
			d.cooldown = 8;
			NotifyChanged();
		}
	}

	private void Cook(MinecraftContainerBlock d)
	{
		bool num = d.burn > 0;
		if (num)
		{
			d.burn--;
		}
		MinecraftItemStack minecraftItemStack = d.items[0];
		MinecraftItemStack minecraftItemStack2 = d.items[1];
		MinecraftContainerData.Recipe recipe = MinecraftContainerData.Cooking(d.Block.blockId, minecraftItemStack);
		if (d.lastRecipe != recipe?.id)
		{
			d.lastRecipe = recipe?.id;
			d.cook = 0;
			d.cookTotal = ((recipe == null) ? 200 : Mathf.CeilToInt((float)recipe.time / ((d.Block.blockId == "minecraft:furnace") ? 1f : 2f)));
		}
		bool flag = !minecraftItemStack.IsEmpty;
		bool flag2 = !minecraftItemStack2.IsEmpty;
		if (d.burn > 0 || (flag && flag2))
		{
			MinecraftItemStack minecraftItemStack3 = recipe?.Result();
			bool flag3 = minecraftItemStack3 != null && (d.items[2].IsEmpty || (d.items[2].CanStackWith(minecraftItemStack3) && d.items[2].count + minecraftItemStack3.count <= Math.Min(64, minecraftItemStack3.MaxStack)));
			if (flag && flag3)
			{
				if (d.burn == 0)
				{
					MinecraftContainerData.Fuel fuel = MinecraftContainerData.CookingFuel(minecraftItemStack2);
					d.burn = (d.burnTotal = ((fuel != null) ? ((d.Block.blockId == "minecraft:furnace") ? fuel.normal : fuel.fast) : 0));
					if (d.burn > 0)
					{
						minecraftItemStack2.count--;
						if (!string.IsNullOrEmpty(fuel.remainder))
						{
							MinecraftItemStack minecraftItemStack4 = new MinecraftItemStack(fuel.remainder);
							if (minecraftItemStack2.IsEmpty)
							{
								d.items[1] = minecraftItemStack4;
							}
							else
							{
								MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack4, d.transform.position + Vector3.one * 1.25f);
							}
						}
						else if (minecraftItemStack2.IsEmpty)
						{
							d.items[1] = new MinecraftItemStack();
						}
					}
				}
				if (d.burn > 0)
				{
					if (++d.cook >= d.cookTotal)
					{
						d.cook = 0;
						if (d.items[2].IsEmpty)
						{
							d.items[2] = minecraftItemStack3;
						}
						else
						{
							d.items[2].count += minecraftItemStack3.count;
						}
						if (minecraftItemStack.id == "minecraft:wet_sponge" && d.items[1].id == "minecraft:bucket")
						{
							d.items[1] = new MinecraftItemStack("minecraft:water_bucket");
						}
						minecraftItemStack.count--;
						d.earnedExperience += recipe.experience;
						d.recipeExperience.TryGetValue(recipe.id, out var value);
						d.recipeExperience[recipe.id] = value + recipe.experience;
						d.cookedRecipes.TryGetValue(recipe.id, out var value2);
						d.cookedRecipes[recipe.id] = value2 + 1;
						NotifyChanged();
					}
				}
				else
				{
					d.cook = 0;
				}
			}
			else
			{
				d.cook = 0;
			}
		}
		else if (d.cook > 0)
		{
			d.cook = Math.Max(0, d.cook - 2);
		}
		if (num != d.burn > 0)
		{
			Change(d, "lit", (d.burn > 0) ? "true" : "false");
		}
	}

	private void AwardExperience(MinecraftContainerBlock d)
	{
		int num = 0;
		foreach (float value in d.recipeExperience.Values)
		{
			int num2 = Mathf.FloorToInt(value);
			num += num2;
			if (UnityEngine.Random.value < value - (float)num2)
			{
				num++;
			}
		}
		d.earnedExperience = 0f;
		d.recipeExperience.Clear();
		d.cookedRecipes.Clear();
		if (num > 0)
		{
			GetComponent<MinecraftCombat>()?.SpawnExperience(d.transform.position + Vector3.one * 1.25f, num);
		}
	}
}
