using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class MinecraftInventoryUI : MonoBehaviour
{
	private static readonly int[] brewingBubbles = new int[7] { 29, 24, 20, 16, 11, 6, 0 };

	private readonly MinecraftEnchantingBookPreview enchantingBook = new MinecraftEnchantingBookPreview();

	private Texture enchantingBookTexture;

	private int enchantingRevision = -1;

	private string[] enchantingNames;

	private bool bookOpen;

	private bool bookFilter;

	private bool bookDirty = true;

	private int bookCategory;

	private int bookPage;

	private float bookLeft;

	private Vector2 recipeChoicePosition;

	private string bookGridFingerprint;

	private string bookSearchText;

	private readonly MinecraftInventorySearch recipeSearch = new MinecraftInventorySearch();

	private readonly List<List<MinecraftCrafting.Recipe>> bookGroups = new List<List<MinecraftCrafting.Recipe>>();

	private readonly Dictionary<MinecraftCrafting.Recipe, bool> craftable = new Dictionary<MinecraftCrafting.Recipe, bool>();

	private MinecraftCrafting.Recipe ghostRecipe;

	private List<MinecraftCrafting.Recipe> recipeChoices;

	private MinecraftItemStack bookHover;

	private MinecraftInventory inventory;

	private MinecraftIntegrationManager manager;

	private MinecraftCrafting crafting;

	private MinecraftWorkstations workstations;

	private MinecraftContainers containers;

	private MinecraftBeacons beacons;

	private readonly MinecraftInventoryPreview preview = new MinecraftInventoryPreview();

	private Texture previewTexture;

	private Vector2 previewLook;

	private readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();

	private readonly List<int> draggedSlots = new List<int>();

	private bool dragging;

	private bool dragRight;

	private bool dragCreative;

	private bool dragMoved;

	private bool scrolling;

	private bool wasOpen;

	private int mouseDownSlot = -1;

	private static string selectedTab = "building_blocks";

	private readonly MinecraftInventorySearch searchBox = new MinecraftInventorySearch();

	private float scroll;

	private int catalogRevision = -1;

	private string catalogTab;

	private string catalogSearch;

	private List<MinecraftItemStack> catalog = new List<MinecraftItemStack>();

	private readonly MinecraftItemStack emptyCatalogSlot = new MinecraftItemStack();

	private float CurrentScale = 1f;

	private float stonecutterScroll;

	private bool stonecutterScrolling;

	private int stonecutterRevision = -1;

	private float loomScroll;

	private bool loomScrolling;

	private int loomRevision = -1;

	private readonly MinecraftInventorySearch anvilName = new MinecraftInventorySearch();

	private int anvilNameRevision = -1;

	private int ContainerHeight
	{
		get
		{
			if (containers.Current != MinecraftContainers.Kind.Hopper)
			{
				if (containers.Current != MinecraftContainers.Kind.Chest && containers.Current != MinecraftContainers.Kind.EnderChest && containers.Current != MinecraftContainers.Kind.Barrel)
				{
					return 166;
				}
				return 114 + containers.SlotCount / 9 * 18;
			}
			return 133;
		}
	}

	public bool RecipeSearchFocused
	{
		get
		{
			if (bookOpen && recipeSearch.focused && manager != null)
			{
				if (manager.isCreative)
				{
					return StationOpen;
				}
				return true;
			}
			return false;
		}
	}

	private bool ContainerOpen
	{
		get
		{
			if (containers != null)
			{
				return containers.IsOpen;
			}
			return false;
		}
	}

	private bool StationOpen
	{
		get
		{
			if (workstations != null)
			{
				return workstations.IsOpen;
			}
			return false;
		}
	}

	private bool AnvilOpen
	{
		get
		{
			if (StationOpen)
			{
				return workstations.IsAnvil;
			}
			return false;
		}
	}

	private bool StonecutterOpen
	{
		get
		{
			if (StationOpen)
			{
				return workstations.IsStonecutter;
			}
			return false;
		}
	}

	private bool EnchantingOpen
	{
		get
		{
			if (StationOpen)
			{
				return workstations.IsEnchanting;
			}
			return false;
		}
	}

	private bool LoomOpen
	{
		get
		{
			if (StationOpen)
			{
				return workstations.IsLoom;
			}
			return false;
		}
	}

	private bool InputStationOpen
	{
		get
		{
			if (!AnvilOpen && !StonecutterOpen && !EnchantingOpen)
			{
				return LoomOpen;
			}
			return true;
		}
	}

	private int ResultSlot
	{
		get
		{
			if (!ContainerOpen)
			{
				if (!LoomOpen)
				{
					if (!StonecutterOpen)
					{
						if (!AnvilOpen && !EnchantingOpen)
						{
							return 41 + crafting.GridSize;
						}
						return 43;
					}
					return 42;
				}
				return 44;
			}
			return 41 + containers.SlotCount;
		}
	}

	public int LastCreativeSlotsVisited { get; private set; }

	public string SelectedCreativeTab => selectedTab;

	public int CreativeRow => Mathf.Max(0, Mathf.FloorToInt(scroll * (float)ExtraRows(catalog.Count) + 0.5f));

	public IReadOnlyList<MinecraftItemStack> VisibleCatalog => catalog;

	public bool PlayerInventoryLayout
	{
		get
		{
			Resolve();
			if (inventory != null && inventory.IsOpen && !StationOpen && !ContainerOpen && (!(beacons != null) || !beacons.IsOpen))
			{
				MinecraftPassiveMobMenu component = GetComponent<MinecraftPassiveMobMenu>();
				if ((object)component == null)
				{
					return true;
				}
				return !component.IsOpen;
			}
			return false;
		}
	}

	public bool ShowsActiveEffects
	{
		get
		{
			if (!PlayerInventoryLayout || manager == null)
			{
				return false;
			}
			float num = MinecraftDeathScreen.GuiScale(Screen.width, Screen.height);
			float num2 = (manager.isCreative ? 195 : 176);
			float num3 = (manager.isCreative ? 136 : 166);
			float left = Mathf.Floor(((float)Screen.width - num2 * num) / 2f);
			float num4 = Mathf.Floor(((float)Screen.height - num3 * num) / 2f);
			if (!manager.isCreative)
			{
				AdjustForRecipeBook(ref left, num4, num);
			}
			return MinecraftEffectDisplay.CanShowInventory(new Rect(left, num4, num2 * num, num3 * num), num);
		}
	}

	private static Rect BrewingSlotRect(int slot)
	{
		return slot switch
		{
			0 => new Rect(56f, 51f, 16f, 16f), 
			1 => new Rect(79f, 58f, 16f, 16f), 
			2 => new Rect(102f, 51f, 16f, 16f), 
			3 => new Rect(79f, 17f, 16f, 16f), 
			_ => new Rect(17f, 17f, 16f, 16f), 
		};
	}

	private void DrawBrewingProgress(float left, float top, float scale)
	{
		MinecraftContainerBlock active = containers.Active;
		int num = ((active.totalBrewFuel > 0) ? Mathf.Clamp(Mathf.CeilToInt(18f * (float)active.brewFuel / (float)active.totalBrewFuel), 0, 18) : 0);
		if (num > 0)
		{
			ContainerSprite("brewing_stand_fuel_length", R(left, top, scale, 60f, 44f, num, 4f), new Rect(0f, 0f, num, 4f));
		}
		if (active.brewTime > 0 && active.totalBrewTime > 0)
		{
			int num2 = (int)(28f * (1f - (float)active.brewTime / (float)active.totalBrewTime));
			if (num2 > 0)
			{
				ContainerSprite("brewing_stand_brew_progress", R(left, top, scale, 97f, 16f, 9f, num2), new Rect(0f, 0f, 9f, num2));
			}
			int num3 = brewingBubbles[active.brewTime / 2 % 7];
			if (num3 > 0)
			{
				ContainerSprite("brewing_stand_bubbles", R(left, top, scale, 63f, 43 - num3, 12f, num3), new Rect(0f, 29 - num3, 12f, num3));
			}
		}
		for (int i = 0; i < 5; i++)
		{
			if (i != 3 && containers.GetSlot(i).IsEmpty)
			{
				Rect rect = BrewingSlotRect(i);
				Texture2D texture2D = ContainerTexture((i == 4) ? "brewing_slot_brewing_fuel" : "brewing_slot_potion");
				if (texture2D != null)
				{
					GUI.DrawTexture(R(left, top, scale, rect.x, rect.y, 16f, 16f), texture2D);
				}
			}
		}
	}

	public int DrawPlayerSlots(float left, float top, float scale)
	{
		Resolve();
		int hovered = -1;
		for (int i = 0; i < 36; i++)
		{
			Rect rect = LogicalSlotRect(i);
			DrawSlot(i, R(left, top, scale, rect.x, rect.y, 16f, 16f), scale, ref hovered);
		}
		return hovered;
	}

	public void HandlePlayerSlots(int hovered, bool outside = false)
	{
		Resolve();
		HandleInput(hovered, outside);
	}

	private Rect ContainerSlotRect(int slot)
	{
		int containerHeight = ContainerHeight;
		int num = ((containers.Current == MinecraftContainers.Kind.Chest || containers.Current == MinecraftContainers.Kind.EnderChest || containers.Current == MinecraftContainers.Kind.Barrel) ? (31 + containers.SlotCount / 9 * 18) : (containerHeight - 82));
		if (slot < 9)
		{
			return new Rect(8 + slot * 18, num + 58, 16f, 16f);
		}
		if (slot < 36)
		{
			return new Rect(8 + (slot - 9) % 9 * 18, num + (slot - 9) / 9 * 18, 16f, 16f);
		}
		int num2 = slot - 41;
		switch (containers.Current)
		{
		case MinecraftContainers.Kind.Hopper:
			return new Rect(44 + num2 * 18, 20f, 16f, 16f);
		case MinecraftContainers.Kind.Dispenser:
		case MinecraftContainers.Kind.Dropper:
			return new Rect(62 + num2 % 3 * 18, 17 + num2 / 3 * 18, 16f, 16f);
		case MinecraftContainers.Kind.Furnace:
			return new Rect((num2 == 2) ? 116 : 56, num2 switch
			{
				1 => 53, 
				0 => 17, 
				_ => 35, 
			}, 16f, 16f);
		case MinecraftContainers.Kind.Brewing:
			return BrewingSlotRect(num2);
		default:
			return new Rect(8 + num2 % 9 * 18, 18 + num2 / 9 * 18, 16f, 16f);
		}
	}

	private Texture2D ContainerTexture(string name)
	{
		string key = "container/" + name;
		if (!textures.TryGetValue(key, out var value))
		{
			value = Resources.Load<Texture2D>("MinecraftContainers/GUI/" + name);
			if (value != null)
			{
				value.filterMode = FilterMode.Point;
			}
			textures[key] = value;
		}
		return value;
	}

	private void ContainerSprite(string name, Rect screen, Rect pixels)
	{
		Texture2D texture2D = ContainerTexture(name);
		if (texture2D != null)
		{
			GUI.DrawTextureWithTexCoords(screen, texture2D, new Rect(pixels.x / (float)texture2D.width, 1f - pixels.yMax / (float)texture2D.height, pixels.width / (float)texture2D.width, pixels.height / (float)texture2D.height));
		}
	}

	private void DrawContainer(float scale)
	{
		int containerHeight = ContainerHeight;
		float num = Mathf.Floor(((float)Screen.width - 176f * scale) / 2f);
		float num2 = Mathf.Floor(((float)Screen.height - (float)containerHeight * scale) / 2f);
		Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.6f));
		MinecraftContainers.Kind current = containers.Current;
		object obj;
		switch (current)
		{
		default:
			obj = "generic_54";
			break;
		case MinecraftContainers.Kind.Brewing:
			obj = "brewing_stand";
			break;
		case MinecraftContainers.Kind.Furnace:
			obj = containers.Active.Block.blockId.Substring(10);
			break;
		case MinecraftContainers.Kind.Dispenser:
		case MinecraftContainers.Kind.Dropper:
			obj = "dispenser";
			break;
		case MinecraftContainers.Kind.Shulker:
			obj = "shulker_box";
			break;
		case MinecraftContainers.Kind.Hopper:
			obj = "hopper";
			break;
		}
		string text = (string)obj;
		if (text == "generic_54")
		{
			int num3 = containers.SlotCount / 9 * 18 + 17;
			ContainerSprite(text, R(num, num2, scale, 0f, 0f, 176f, num3), new Rect(0f, 0f, 176f, num3));
			ContainerSprite(text, R(num, num2, scale, 0f, num3, 176f, 96f), new Rect(0f, 126f, 176f, 96f));
		}
		else
		{
			ContainerSprite(text, R(num, num2, scale, 0f, 0f, 176f, containerHeight), new Rect(0f, 0f, 176f, containerHeight));
		}
		float num4 = ((current == MinecraftContainers.Kind.Furnace || current == MinecraftContainers.Kind.Brewing) ? (88f - MinecraftGuiFont.Width(containers.Title) / 2f) : 8f);
		MinecraftGuiFont.Draw(containers.Title, num + num4 * scale, num2 + 6f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		MinecraftGuiFont.Draw("Inventory", num + 8f * scale, num2 + (float)(containerHeight - 94) * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		if (current == MinecraftContainers.Kind.Furnace)
		{
			MinecraftContainerBlock active = containers.Active;
			if (active.burn > 0)
			{
				float num5 = Mathf.Ceil((float)active.burn * 13f / (float)Mathf.Max(1, active.burnTotal)) + 1f;
				Texture2D texture2D = ContainerTexture(text + "_lit_progress");
				if (texture2D != null)
				{
					GUI.DrawTextureWithTexCoords(R(num, num2, scale, 56f, 50f - num5, 14f, num5), texture2D, new Rect(0f, 0f, 1f, num5 / 14f));
				}
			}
			float num6 = Mathf.Ceil((float)active.cook * 24f / (float)Mathf.Max(1, active.cookTotal));
			Texture2D texture2D2 = ContainerTexture(text + "_burn_progress");
			if (texture2D2 != null && num6 > 0f)
			{
				GUI.DrawTextureWithTexCoords(R(num, num2, scale, 79f, 34f, num6, 16f), texture2D2, new Rect(0f, 0f, num6 / 24f, 1f));
			}
		}
		if (current == MinecraftContainers.Kind.Brewing)
		{
			DrawBrewingProgress(num, num2, scale);
		}
		int hovered = -1;
		for (int i = 0; i < 36; i++)
		{
			DrawSlot(i, SlotRect(i, num, num2, scale), scale, ref hovered);
		}
		for (int j = 41; j < ResultSlot; j++)
		{
			DrawSlot(j, SlotRect(j, num, num2, scale), scale, ref hovered);
		}
		inventory.TextFieldFocused = false;
		HandleInput(hovered, !R(num, num2, scale, 0f, 0f, 176f, containerHeight).Contains(Event.current.mousePosition));
		if (!inventory.carried.IsEmpty)
		{
			DrawStack(inventory.carried, new Rect(Event.current.mousePosition.x - 8f * scale, Event.current.mousePosition.y - 8f * scale, 16f * scale, 16f * scale), scale);
		}
		else if (hovered >= 0 && !Stack(hovered).IsEmpty)
		{
			DrawTooltip(Stack(hovered), scale);
		}
	}

	private Texture2D EnchantingTexture(string name)
	{
		string key = "enchanting/" + name;
		if (!textures.TryGetValue(key, out var value))
		{
			value = Resources.Load<Texture2D>("MinecraftEnchanting/" + name);
			if (value != null)
			{
				value.filterMode = FilterMode.Point;
			}
			textures[key] = value;
		}
		return value;
	}

	private void EnchantingSprite(string name, Rect rect, bool crop = false)
	{
		Texture2D texture2D = EnchantingTexture(name);
		if (!(texture2D == null))
		{
			if (crop)
			{
				GUI.DrawTextureWithTexCoords(rect, texture2D, new Rect(0f, 45f / 128f, 0.6875f, 83f / 128f));
			}
			else
			{
				GUI.DrawTexture(rect, texture2D);
			}
		}
	}

	private void DrawEnchantmentGlyphs(string text, float x, float y, float scale, Color color)
	{
		Texture2D texture2D = EnchantingTexture("glyphs");
		if (texture2D == null)
		{
			return;
		}
		Color color2 = GUI.color;
		GUI.color = color;
		foreach (char c in text)
		{
			if (c != ' ')
			{
				GUI.DrawTextureWithTexCoords(new Rect(x, y, 8f * scale, 8f * scale), texture2D, new Rect((float)(c % 16) / 16f, 1f - (float)(c / 16 + 1) / 16f, 0.0625f, 0.0625f));
			}
			x += (float)MinecraftEnchanting.GlyphWidth(c) * scale;
		}
		GUI.color = color2;
	}

	private void DrawEnchanting(float scale)
	{
		MinecraftEnchanting.Offer[] enchantingOffers = workstations.EnchantingOffers;
		if (enchantingRevision != workstations.EnchantingRevision)
		{
			enchantingRevision = workstations.EnchantingRevision;
			enchantingNames = MinecraftEnchanting.Names(workstations.EnchantmentSeed, enchantingOffers);
		}
		inventory.TextFieldFocused = false;
		float num = Mathf.Floor(((float)Screen.width - 176f * scale) / 2f);
		float num2 = Mathf.Floor(((float)Screen.height - 166f * scale) / 2f);
		Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.6f));
		EnchantingSprite("table", R(num, num2, scale, 0f, 0f, 176f, 166f), crop: true);
		MinecraftGuiFont.Draw("Enchant", num + 12f * scale, num2 + 6f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		MinecraftGuiFont.Draw("Inventory", num + 8f * scale, num2 + 72f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		if (enchantingBookTexture != null)
		{
			GUI.DrawTexture(R(num, num2, scale, 14f, 14f, 38f, 31f), enchantingBookTexture);
		}
		int hovered = -1;
		int num3 = -1;
		Event current = Event.current;
		for (int i = 0; i < 3; i++)
		{
			MinecraftEnchanting.Offer offer = enchantingOffers[i];
			Rect rect = R(num, num2, scale, 60f, 14 + 19 * i, 108f, 19f);
			bool flag = rect.Contains(current.mousePosition);
			bool flag2 = workstations.CanEnchantOption(i);
			EnchantingSprite((offer.cost == 0 || !flag2) ? "enchantment_slot_disabled" : (flag ? "enchantment_slot_highlighted" : "enchantment_slot"), rect);
			if (offer.cost == 0)
			{
				continue;
			}
			EnchantingSprite("level_" + (i + 1) + (flag2 ? "" : "_disabled"), R(num, num2, scale, 61f, 15 + 19 * i, 16f, 16f));
			Color color = ((!flag2) ? new Color32(52, 47, 37, byte.MaxValue) : (flag ? new Color32(byte.MaxValue, byte.MaxValue, 128, byte.MaxValue) : new Color32(104, 95, 74, byte.MaxValue)));
			DrawEnchantmentGlyphs(enchantingNames[i], num + 80f * scale, num2 + (float)(16 + 19 * i) * scale, scale, color);
			string text = offer.cost.ToString();
			MinecraftGuiFont.Draw(text, num + (166f - MinecraftGuiFont.Width(text)) * scale, num2 + (float)(23 + 19 * i) * scale, scale, flag2 ? new Color32(128, byte.MaxValue, 32, byte.MaxValue) : new Color32(64, 127, 16, byte.MaxValue));
			if (flag)
			{
				num3 = i;
				if (current.type == EventType.MouseDown && current.button == 0)
				{
					workstations.EnchantOption(i);
					current.Use();
				}
			}
		}
		if (workstations.Inputs[1].IsEmpty)
		{
			EnchantingSprite("empty_lapis", SlotRect(42, num, num2, scale));
		}
		for (int j = 0; j < 36; j++)
		{
			DrawSlot(j, SlotRect(j, num, num2, scale), scale, ref hovered);
		}
		DrawSlot(41, SlotRect(41, num, num2, scale), scale, ref hovered);
		DrawSlot(42, SlotRect(42, num, num2, scale), scale, ref hovered);
		HandleInput(hovered, !R(num, num2, scale, 0f, 0f, 176f, 166f).Contains(current.mousePosition));
		if (!inventory.carried.IsEmpty)
		{
			DrawStack(inventory.carried, new Rect(current.mousePosition.x - 8f * scale, current.mousePosition.y - 8f * scale, 16f * scale, 16f * scale), scale);
		}
		else if (hovered >= 0 && !Stack(hovered).IsEmpty)
		{
			DrawTooltip(Stack(hovered), scale);
		}
		else if (num3 >= 0 && enchantingOffers[num3].clue != null)
		{
			MinecraftEnchanting.Offer offer2 = enchantingOffers[num3];
			int num4 = num3 + 1;
			string text2 = MinecraftItemRegistry.EnchantmentLabel(offer2.clue, offer2.clueLevel) + " . . . ?";
			if (!manager.isCreative)
			{
				text2 += "\n\n";
				text2 = ((GetComponent<MinecraftExperience>().Level >= offer2.cost) ? (text2 + ((workstations.Inputs[1].count >= num4) ? "§7" : "§c") + num4 + " Lapis Lazuli\n§7" + num4 + " Enchantment Level" + ((num4 == 1) ? "" : "s")) : (text2 + "§cLevel requirement: " + offer2.cost));
			}
			DrawTooltipText(text2, scale);
		}
	}

	public void SetRecipeBook(bool open)
	{
		bookOpen = open;
		bookDirty = true;
		recipeChoices = null;
		recipeSearch.focused = false;
	}

	private void BookChanged()
	{
		bookDirty = true;
	}

	private void AdjustForRecipeBook(ref float left, float top, float scale)
	{
		float num = (float)Screen.width / scale;
		bool flag = num < 379f;
		bookLeft = Mathf.Floor((num - 147f) / 2f) - (float)((!flag) ? 86 : 0);
		bookLeft *= scale;
		if (bookOpen && !flag)
		{
			left = Mathf.Floor(177f + (num - 176f - 200f) / 2f) * scale;
		}
	}

	private bool OverRecipeBook(Vector2 mouse, float top, float scale)
	{
		if (bookOpen && (!manager.isCreative || StationOpen))
		{
			return new Rect(bookLeft - 30f * scale, top, 177f * scale, 166f * scale).Contains(mouse);
		}
		return false;
	}

	private void RefreshRecipes()
	{
		string text = string.Join("|", crafting.Grid.Select((MinecraftItemStack x) => MinecraftCreativeCatalog.StackKey(x) + ":" + x.count));
		if (text != bookGridFingerprint)
		{
			bookGridFingerprint = text;
			bookDirty = true;
		}
		if (!bookDirty && bookSearchText == recipeSearch.text)
		{
			return;
		}
		bookDirty = false;
		bookSearchText = recipeSearch.text;
		bookGroups.Clear();
		craftable.Clear();
		string[] categories = new string[5] { "", "equipment", "building", "misc", "redstone" };
		foreach (KeyValuePair<MinecraftCrafting.Recipe, bool> item in crafting.GetCraftability())
		{
			craftable[item.Key] = item.Value;
		}
		foreach (IGrouping<string, MinecraftCrafting.Recipe> item2 in from r in crafting.Recipes
			where (bookCategory == 0 || r.category == categories[bookCategory]) && (!bookFilter || craftable[r]) && (string.IsNullOrWhiteSpace(recipeSearch.text) || r.output.DisplayName.IndexOf(recipeSearch.text, StringComparison.OrdinalIgnoreCase) >= 0 || r.id.IndexOf(recipeSearch.text, StringComparison.OrdinalIgnoreCase) >= 0)
			group r by r.category + ":" + (string.IsNullOrEmpty(r.@group) ? r.id : r.@group))
		{
			bookGroups.Add(item2.ToList());
		}
		bookPage = Mathf.Clamp(bookPage, 0, Mathf.Max(0, (bookGroups.Count + 19) / 20 - 1));
	}

	private void SelectRecipe(MinecraftCrafting.Recipe recipe, bool maximum)
	{
		if (!crafting.PlaceRecipe(recipe, maximum))
		{
			ghostRecipe = recipe;
		}
		else
		{
			ghostRecipe = null;
		}
		if ((float)Screen.width / CurrentScale < 379f)
		{
			bookOpen = false;
		}
		bookDirty = true;
		recipeChoices = null;
	}

	private void DrawRecipeBook(float left, float top, float scale, ref int hovered)
	{
		bookHover = null;
		Event current = Event.current;
		Rect rect = R(left, top, scale, StationOpen ? 5 : 104, StationOpen ? 34 : 61, 20f, 18f);
		Sprite(rect.Contains(current.mousePosition) ? "recipe_button_highlighted" : "recipe_button", rect);
		if (current.type == EventType.MouseDown && rect.Contains(current.mousePosition))
		{
			bookOpen = !bookOpen;
			bookDirty = true;
			recipeChoices = null;
			recipeSearch.focused = false;
			current.Use();
		}
		if (!bookOpen)
		{
			return;
		}
		if ((float)Screen.width / scale < 379f)
		{
			hovered = -1;
		}
		RefreshRecipes();
		Sprite("recipe_book", new Rect(bookLeft, top, 147f * scale, 166f * scale), crop: true);
		Rect rect2 = R(bookLeft, top, scale, 25f, 13f, 81f, 14f);
		recipeSearch.Draw(rect2, scale);
		if (recipeSearch.focused && current.type == EventType.KeyDown)
		{
			string text = recipeSearch.text;
			recipeSearch.Key(current);
			if (text != recipeSearch.text)
			{
				bookPage = 0;
				bookDirty = true;
			}
		}
		Rect rect3 = R(bookLeft, top, scale, 110f, 12f, 26f, 16f);
		Sprite("recipe_filter_" + (bookFilter ? "enabled" : "disabled") + (rect3.Contains(current.mousePosition) ? "_highlighted" : ""), rect3);
		if (current.type == EventType.MouseDown && rect3.Contains(current.mousePosition))
		{
			bookFilter = !bookFilter;
			bookDirty = true;
			bookPage = 0;
			current.Use();
		}
		string[] array = new string[5] { "compass", "iron_axe", "bricks", "lava_bucket", "redstone" };
		for (int i = 0; i < 5; i++)
		{
			Rect rect4 = R(bookLeft, top, scale, -30 - ((i == bookCategory) ? 2 : 0), 3 + 27 * i, 35f, 27f);
			Sprite((i == bookCategory) ? "recipe_tab_selected" : "recipe_tab", rect4);
			DrawStack(new MinecraftItemStack(array[i]), new Rect(rect4.x + 9f * scale, rect4.y + 5f * scale, 16f * scale, 16f * scale), scale, count: false);
			if (current.type == EventType.MouseDown && rect4.Contains(current.mousePosition))
			{
				bookCategory = i;
				bookPage = 0;
				bookDirty = true;
				recipeChoices = null;
				current.Use();
			}
		}
		for (int j = 0; j < 20; j++)
		{
			int num = bookPage * 20 + j;
			if (num >= bookGroups.Count)
			{
				break;
			}
			List<MinecraftCrafting.Recipe> list = bookGroups[num];
			int index = (int)(Time.unscaledTime / 1.5f) % list.Count;
			MinecraftCrafting.Recipe recipe = list[index];
			Rect rect5 = R(bookLeft, top, scale, 11 + 25 * (j % 5), 31 + 25 * (j / 5), 25f, 25f);
			Sprite("recipe_slot_" + ((list.Count > 1) ? "many_" : "") + (list.Any((MinecraftCrafting.Recipe r) => craftable[r]) ? "craftable" : "uncraftable"), rect5);
			DrawStack(recipe.output, new Rect(rect5.x + 4f * scale, rect5.y + 4f * scale, 16f * scale, 16f * scale), scale, count: false);
			if (!rect5.Contains(current.mousePosition))
			{
				continue;
			}
			bookHover = recipe.output;
			if (current.type != EventType.MouseDown)
			{
				continue;
			}
			if (current.button == 1 && list.Count > 1)
			{
				recipeChoices = list.OrderByDescending((MinecraftCrafting.Recipe r) => craftable[r]).ToList();
				recipeChoicePosition = rect5.position;
			}
			else if (current.button == 0)
			{
				SelectRecipe(recipe, current.shift);
			}
			current.Use();
		}
		int num2 = (bookGroups.Count + 19) / 20;
		if (num2 > 1)
		{
			string text2 = bookPage + 1 + "/" + num2;
			MinecraftGuiFont.Draw(text2, bookLeft + (73f - MinecraftGuiFont.Width(text2) / 2f) * scale, top + 141f * scale, scale, Color.white);
			for (int num3 = 0; num3 < 2; num3++)
			{
				if ((num3 != 0 || bookPage != 0) && (num3 != 1 || bookPage != num2 - 1))
				{
					Rect rect6 = R(bookLeft, top, scale, (num3 == 0) ? 38 : 93, 137f, 12f, 17f);
					Sprite("recipe_page_" + ((num3 == 0) ? "backward" : "forward") + (rect6.Contains(current.mousePosition) ? "_highlighted" : ""), rect6);
					if (current.type == EventType.MouseDown && rect6.Contains(current.mousePosition))
					{
						bookPage += ((num3 != 0) ? 1 : (-1));
						current.Use();
					}
				}
			}
		}
		if (ghostRecipe != null && (float)Screen.width / scale >= 379f)
		{
			for (int num4 = 0; num4 < ghostRecipe.ingredients.Length; num4++)
			{
				MinecraftCrafting.Ingredient ingredient = ghostRecipe.ingredients[num4];
				if (!ingredient.Empty && ingredient.items.Length != 0)
				{
					int num5 = MinecraftCrafting.IngredientSlot(ghostRecipe, num4, crafting.GridWidth);
					Rect rect7 = SlotRect(41 + num5, left, top, scale);
					Color color = GUI.color;
					GUI.color = new Color(1f, 1f, 1f, 0.5f);
					DrawStack(new MinecraftItemStack(ingredient.items[(int)(Time.unscaledTime / 1.5f) % ingredient.items.Length]), rect7, scale, count: false);
					GUI.color = color;
					Fill(rect7, new Color(1f, 0f, 0f, 0.2f));
				}
			}
			DrawStack(ghostRecipe.output, SlotRect(ResultSlot, left, top, scale), scale, count: false);
		}
		if (recipeChoices != null)
		{
			int num6 = Math.Min((recipeChoices.Count <= 16) ? 4 : 5, recipeChoices.Count);
			int num7 = (recipeChoices.Count + num6 - 1) / num6;
			float num8 = recipeChoicePosition.x;
			float num9 = recipeChoicePosition.y;
			float num10 = bookLeft + 123f * scale;
			float num11 = top + 133f * scale;
			if (num8 + (float)(num6 * 25) * scale > num10)
			{
				num8 -= 25f * scale * (float)Mathf.FloorToInt((num8 + (float)(num6 * 25) * scale - num10) / (25f * scale));
			}
			if (num9 + (float)(num7 * 25) * scale > num11)
			{
				num9 -= 25f * scale * (float)Mathf.CeilToInt((num9 + (float)(num7 * 25) * scale - num11) / (25f * scale));
			}
			num9 = Mathf.Max(top - 17f * scale, num9);
			Rect rect8 = new Rect(num8, num9, (float)(num6 * 25 + 8) * scale, (float)(num7 * 25 + 8) * scale);
			NineSlice("recipe_overlay_recipe", rect8, 4, scale);
			for (int num12 = 0; num12 < recipeChoices.Count; num12++)
			{
				MinecraftCrafting.Recipe recipe2 = recipeChoices[num12];
				Rect rect9 = R(rect8.x, rect8.y, scale, 4 + num12 % num6 * 25, 5 + num12 / num6 * 25, 24f, 24f);
				bool flag = rect9.Contains(current.mousePosition);
				Sprite("recipe_crafting_overlay" + (craftable[recipe2] ? "" : "_disabled") + (flag ? "_highlighted" : ""), rect9);
				for (int num13 = 0; num13 < recipe2.ingredients.Length; num13++)
				{
					MinecraftCrafting.Ingredient ingredient2 = recipe2.ingredients[num13];
					if (!ingredient2.Empty)
					{
						int num14 = (recipe2.shaped ? (num13 % recipe2.width) : (num13 % 3));
						int num15 = (recipe2.shaped ? (num13 / recipe2.width) : (num13 / 3));
						if (recipe2.shaped && recipe2.width == 1)
						{
							num14++;
						}
						if (recipe2.shaped && recipe2.height == 1)
						{
							num15++;
						}
						DrawStack(new MinecraftItemStack(ingredient2.items[(int)(Time.unscaledTime / 1.5f) % ingredient2.items.Length]), new Rect(rect9.x + (float)(2 + num14 * 7) * scale, rect9.y + (float)(2 + num15 * 7) * scale, 6f * scale, 6f * scale), scale * 0.375f, count: false);
					}
				}
				if (flag)
				{
					bookHover = recipe2.output;
					if (current.type == EventType.MouseDown)
					{
						SelectRecipe(recipe2, current.shift);
						current.Use();
						break;
					}
				}
			}
			if (current.type == EventType.MouseDown && !rect8.Contains(current.mousePosition))
			{
				recipeChoices = null;
				current.Use();
			}
		}
		if (current.type == EventType.MouseDown && OverRecipeBook(current.mousePosition, top, scale))
		{
			current.Use();
		}
	}

	public static int ExtraRows(int count)
	{
		return Mathf.Max(0, (count + 8) / 9 - 5);
	}

	private void Resolve()
	{
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (crafting == null)
		{
			crafting = GetComponent<MinecraftCrafting>();
		}
		if (workstations == null)
		{
			workstations = GetComponent<MinecraftWorkstations>();
		}
		if (containers == null)
		{
			containers = GetComponent<MinecraftContainers>();
		}
		if (beacons == null)
		{
			beacons = GetComponent<MinecraftBeacons>();
		}
	}

	private void Start()
	{
		Resolve();
		if (inventory != null)
		{
			inventory.Changed += BookChanged;
		}
	}

	private void Update()
	{
		Resolve();
		if (inventory == null || manager == null || !manager.isMinecraftMode || (manager.GameController != null && manager.GameController.IsLearningActive))
		{
			return;
		}
		if (inventory.IsOpen)
		{
			if (!wasOpen)
			{
				dragging = (scrolling = false);
				draggedSlots.Clear();
				ghostRecipe = null;
				recipeChoices = null;
				bookDirty = true;
				RefreshCatalog();
			}
			if (!ContainerOpen && (!(beacons != null) || !beacons.IsOpen) && !StationOpen)
			{
				MinecraftPassiveMobMenu component = GetComponent<MinecraftPassiveMobMenu>();
				if (((object)component == null || !component.IsOpen) && (!manager.isCreative || selectedTab == "inventory"))
				{
					previewTexture = preview.Render(GetComponent<MinecraftEquipmentView>(), previewLook);
				}
			}
			if (EnchantingOpen)
			{
				enchantingBookTexture = enchantingBook.Render(workstations.Inputs[0], workstations.EnchantingOffers.Any((MinecraftEnchanting.Offer o) => o.cost > 0));
			}
		}
		else
		{
			LastCreativeSlotsVisited = 0;
			searchBox.focused = false;
		}
		PrepareIconWindow();
		MinecraftItemRegistry.ProcessGuiIcons();
		wasOpen = inventory.IsOpen;
	}

	private void PrepareIconWindow()
	{
		for (int i = 0; i < 9; i++)
		{
			MinecraftItemRegistry.PrewarmGuiIcon(inventory.GetSlot(i));
		}
		MinecraftItemRegistry.PrewarmGuiIcon(inventory.Offhand);
		if (!manager.isCreative || StationOpen || ContainerOpen || (beacons != null && beacons.IsOpen))
		{
			return;
		}
		MinecraftPassiveMobMenu component = GetComponent<MinecraftPassiveMobMenu>();
		if ((object)component != null && component.IsOpen)
		{
			return;
		}
		RefreshCatalog();
		MinecraftCreativeCatalog.Tab[] tabs = MinecraftCreativeCatalog.Tabs;
		for (int j = 0; j < tabs.Length; j++)
		{
			MinecraftItemRegistry.PrewarmGuiIcon(tabs[j].IconStack);
		}
		if (selectedTab == "inventory" || catalog == null)
		{
			return;
		}
		int num = CreativeRow * 9;
		int num2 = Math.Min(catalog.Count, num + 45);
		for (int k = num; k < num2; k++)
		{
			if (inventory.IsOpen)
			{
				MinecraftItemRegistry.RequestGuiIcon(catalog[k]);
			}
			else
			{
				MinecraftItemRegistry.PrewarmGuiIcon(catalog[k]);
			}
		}
		for (int l = Math.Max(0, num - 18); l < Math.Min(catalog.Count, num2 + 18); l++)
		{
			if (l < num || l >= num2)
			{
				MinecraftItemRegistry.PrewarmGuiIcon(catalog[l]);
			}
		}
	}

	private void OnDestroy()
	{
		if (inventory != null)
		{
			inventory.Changed -= BookChanged;
		}
		preview.Dispose();
		enchantingBook.Dispose();
	}

	public static void Fill(Rect rect, Color color)
	{
		Color color2 = GUI.color;
		GUI.color = color;
		GUI.DrawTexture(rect, Texture2D.whiteTexture);
		GUI.color = color2;
	}

	private Texture2D Texture(string name)
	{
		if (!textures.TryGetValue(name, out var value))
		{
			value = Resources.Load<Texture2D>((name == "inventory") ? "MinecraftUI/inventory" : ("MinecraftUI/creative/" + name));
			if (value != null)
			{
				value.filterMode = FilterMode.Point;
			}
			textures[name] = value;
		}
		return value;
	}

	private void Sprite(string name, Rect rect, bool crop = false)
	{
		Texture2D texture2D = Texture(name);
		if (!(texture2D == null))
		{
			if (crop)
			{
				GUI.DrawTextureWithTexCoords(rect, texture2D, new Rect(0f, 1f - rect.height / ((float)texture2D.height * CurrentScale), rect.width / ((float)texture2D.width * CurrentScale), rect.height / ((float)texture2D.height * CurrentScale)));
			}
			else
			{
				GUI.DrawTexture(rect, texture2D, ScaleMode.StretchToFill);
			}
		}
	}

	private void NineSlice(string name, Rect rect, int border, float scale)
	{
		Texture2D texture2D = Texture(name);
		if (texture2D == null)
		{
			return;
		}
		float[] array = new float[4]
		{
			rect.x,
			rect.x + (float)border * scale,
			rect.xMax - (float)border * scale,
			rect.xMax
		};
		float[] array2 = new float[4]
		{
			rect.y,
			rect.y + (float)border * scale,
			rect.yMax - (float)border * scale,
			rect.yMax
		};
		float[] array3 = new float[4]
		{
			0f,
			(float)border / (float)texture2D.width,
			1f - (float)border / (float)texture2D.width,
			1f
		};
		float[] array4 = new float[4]
		{
			1f,
			1f - (float)border / (float)texture2D.height,
			(float)border / (float)texture2D.height,
			0f
		};
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				GUI.DrawTextureWithTexCoords(new Rect(array[j], array2[i], array[j + 1] - array[j], array2[i + 1] - array2[i]), texture2D, new Rect(array3[j], array4[i + 1], array3[j + 1] - array3[j], array4[i] - array4[i + 1]));
			}
		}
	}

	private static Rect R(float left, float top, float scale, float x, float y, float width, float height)
	{
		return new Rect(left + x * scale, top + y * scale, width * scale, height * scale);
	}

	public static Rect LogicalSlotRect(int slot, bool creativeInventory = false)
	{
		float x;
		float y;
		if (slot < 9)
		{
			x = (creativeInventory ? 9 : 8) + slot * 18;
			y = (creativeInventory ? 112 : 142);
		}
		else if (slot < 36)
		{
			x = (creativeInventory ? 9 : 8) + (slot - 9) % 9 * 18;
			y = (creativeInventory ? 54 : 84) + (slot - 9) / 9 * 18;
		}
		else if (slot < 40)
		{
			int num = 39 - slot;
			x = (creativeInventory ? (54 + num / 2 * 54) : 8);
			y = (creativeInventory ? (6 + num % 2 * 27) : (8 + num * 18));
		}
		else if (slot == 40)
		{
			x = (creativeInventory ? 35 : 77);
			y = (creativeInventory ? 20 : 62);
		}
		else if (slot < 45)
		{
			x = 98 + (slot - 41) % 2 * 18;
			y = 18 + (slot - 41) / 2 * 18;
		}
		else
		{
			x = 154f;
			y = 28f;
		}
		return new Rect(x, y, 16f, 16f);
	}

	private Rect SlotRect(int slot, float left, float top, float scale, bool creativeInventory = false)
	{
		Rect rect = (ContainerOpen ? ContainerSlotRect(slot) : ((StationOpen && slot >= 41) ? (LoomOpen ? LoomSlotRect(slot) : (EnchantingOpen ? new Rect((slot == 41) ? 15 : 35, 47f, 16f, 16f) : (StonecutterOpen ? StonecutterSlotRect(slot) : WorkstationSlotRect(slot, AnvilOpen)))) : LogicalSlotRect(slot, creativeInventory)));
		return R(left, top, scale, rect.x, rect.y, rect.width, rect.height);
	}

	public static void DrawStack(MinecraftItemStack stack, Rect rect, float scale, bool count = true)
	{
		if (stack != null && !stack.IsEmpty && (Event.current == null || Event.current.type == EventType.Repaint))
		{
			Texture texture = MinecraftItemRegistry.RequestGuiIcon(stack);
			if (texture != null)
			{
				GUI.DrawTexture(rect, texture, ScaleMode.ScaleToFit);
			}
			if ((stack.enchantments != null && stack.enchantments.Count > 0) || stack.components.ContainsKey("minecraft:stored_enchantments"))
			{
				Fill(rect, new Color(0.5f, 0.2f, 0.8f, 0.15f));
			}
			if (stack.MaxDamage > 0 && stack.damage > 0)
			{
				int b = Mathf.RoundToInt(13f - (float)stack.damage * 13f / (float)stack.MaxDamage);
				Fill(new Rect(rect.x + 2f * scale, rect.y + 13f * scale, 13f * scale, 2f * scale), Color.black);
				Fill(new Rect(rect.x + 2f * scale, rect.y + 13f * scale, (float)Mathf.Max(0, b) * scale, scale), Color.HSVToRGB(Mathf.Max(0f, 1f - (float)stack.damage / (float)stack.MaxDamage) / 3f, 1f, 1f));
			}
			DrawItemCooldown(stack, rect);
			if (count && stack.count > 1)
			{
				string text = stack.count.ToString();
				MinecraftGuiFont.Draw(text, rect.xMax - MinecraftGuiFont.Width(text, scale) + scale, rect.yMax - 7f * scale, scale, Color.white);
			}
		}
	}

	public static void DrawItemCooldown(MinecraftItemStack stack, Rect rect)
	{
		if (stack != null && !stack.IsEmpty && !(stack.id != "minecraft:goat_horn"))
		{
			float valueOrDefault = (MinecraftIntegrationManager.Instance?.GetComponent<MinecraftItemUse>()?.InstrumentCooldownFraction(stack)).GetValueOrDefault();
			if (!(valueOrDefault <= 0f))
			{
				float num = rect.height / 16f;
				Fill(new Rect(rect.x, rect.y + Mathf.Floor(16f * (1f - valueOrDefault)) * num, rect.width, Mathf.Ceil(16f * valueOrDefault) * num), new Color(1f, 1f, 1f, 127f / 255f));
			}
		}
	}

	public static string BasicTooltip(MinecraftItemStack stack)
	{
		string text = (stack.components.ContainsKey("minecraft:custom_name") ? "§o" : "") + stack.DisplayName;
		MinecraftInstruments.Instrument instrument = MinecraftInstruments.Resolve(stack);
		if (instrument != null)
		{
			text = text + "\n§7" + instrument.description;
		}
		return text + MinecraftPaintings.Tooltip(stack);
	}

	private MinecraftItemStack Stack(int slot)
	{
		if (slot >= 0)
		{
			if (slot >= 41)
			{
				if (!ContainerOpen)
				{
					if (!InputStationOpen)
					{
						if (slot >= ResultSlot)
						{
							return crafting.Result;
						}
						return crafting.GetSlot(slot - 41);
					}
					return workstations.GetSlot(slot - 41);
				}
				return containers.GetSlot(slot - 41);
			}
			return inventory.GetSlot(slot);
		}
		return new MinecraftItemStack();
	}

	private bool CanTake(int slot)
	{
		if (slot < 41)
		{
			return inventory.CanTake(slot);
		}
		return true;
	}

	private bool CanPlace(int slot, MinecraftItemStack stack)
	{
		if (slot < 41)
		{
			return inventory.CanPlace(slot, stack);
		}
		if (!ContainerOpen)
		{
			if (slot < ResultSlot)
			{
				if (InputStationOpen)
				{
					return workstations.CanPlaceInput(slot - 41, stack);
				}
				return true;
			}
			return false;
		}
		return containers.CanPlace(slot - 41, stack);
	}

	private int SlotLimit(int slot, MinecraftItemStack stack)
	{
		if (slot < 36 || slot >= 40)
		{
			if (slot < 41 || !ContainerOpen)
			{
				if (slot < 41 || !InputStationOpen)
				{
					return stack.MaxStack;
				}
				return workstations.InputLimit(slot - 41, stack);
			}
			return containers.SlotLimit(slot - 41, stack);
		}
		return 1;
	}

	private void SetSlot(int slot, MinecraftItemStack stack)
	{
		if (slot < 41)
		{
			inventory.SetSlot(slot, stack);
		}
		else if (slot < ResultSlot)
		{
			if (ContainerOpen)
			{
				containers.SetSlot(slot - 41, stack);
			}
			else if (InputStationOpen)
			{
				workstations.SetSlot(slot - 41, stack);
			}
			else
			{
				crafting.SetSlot(slot - 41, stack);
			}
		}
	}

	public void ClickSlot(int slot, bool right, bool shift = false)
	{
		Resolve();
		if (ContainerOpen)
		{
			if (slot >= 41)
			{
				containers.Click(slot - 41, right, shift);
			}
			else if (shift)
			{
				containers.QuickMove(slot);
			}
			else
			{
				inventory.Click(slot, right);
			}
		}
		else if (slot < 41)
		{
			if (shift && StationOpen)
			{
				workstations.QuickMovePlayer(slot);
			}
			else
			{
				inventory.Click(slot, right, shift);
			}
		}
		else if (InputStationOpen)
		{
			if (shift)
			{
				workstations.QuickMoveInput(slot - 41);
			}
			else
			{
				workstations.Click(slot - 41, right);
			}
		}
		else if (slot == ResultSlot)
		{
			crafting.TakeResult(shift);
		}
		else if (shift)
		{
			crafting.QuickMoveGrid(slot - 41);
		}
		else
		{
			crafting.ClickGrid(slot - 41, right);
		}
	}

	private void QuickMove(int slot)
	{
		if (ContainerOpen)
		{
			containers.QuickMove(slot);
		}
		else if (InputStationOpen && slot >= 41)
		{
			workstations.QuickMoveInput(slot - 41);
		}
		else if (StationOpen && slot < 41)
		{
			workstations.QuickMovePlayer(slot);
		}
		else if (slot >= 41)
		{
			if (slot == ResultSlot)
			{
				crafting.TakeResult(quickMove: true);
			}
			else
			{
				crafting.QuickMoveGrid(slot - 41);
			}
		}
		else if (manager.isCreative && selectedTab != "inventory")
		{
			inventory.SetSlot(slot, new MinecraftItemStack());
		}
		else
		{
			inventory.QuickMove(slot);
		}
	}

	private void SwapNumber(int slot, int hotbar)
	{
		if (ContainerOpen && slot >= 41)
		{
			containers.Swap(slot - 41, hotbar);
		}
		else if (InputStationOpen && slot >= 41)
		{
			workstations.SwapInput(slot - 41, hotbar);
		}
		else if (slot == ResultSlot)
		{
			crafting.TakeToSlot(hotbar);
		}
		else if (slot < 41)
		{
			inventory.SwapWithHotbar(slot, hotbar);
		}
		else if (slot < ResultSlot)
		{
			crafting.SwapGridWithHotbar(slot - 41, hotbar);
		}
	}

	private void DropSlot(int slot, bool all)
	{
		if (slot < 41)
		{
			inventory.DropSlot(slot, all);
			return;
		}
		if (ContainerOpen)
		{
			containers.DropSlot(slot - 41, all);
			return;
		}
		if (InputStationOpen)
		{
			workstations.DropInput(slot - 41, all);
			return;
		}
		if (slot == ResultSlot)
		{
			crafting.DropResult(all);
			return;
		}
		MinecraftItemStack minecraftItemStack = Stack(slot);
		if (!minecraftItemStack.IsEmpty)
		{
			MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
			minecraftItemStack2.count = ((!all) ? 1 : minecraftItemStack.count);
			minecraftItemStack.count -= minecraftItemStack2.count;
			crafting.Recompute();
			inventory.Drop(minecraftItemStack2);
		}
	}

	private void CollectMatching()
	{
		if (ContainerOpen)
		{
			containers.CollectMatching();
			return;
		}
		inventory.CollectMatching();
		MinecraftItemStack carried = inventory.carried;
		if (carried.IsEmpty)
		{
			return;
		}
		for (int i = 41; i < ResultSlot; i++)
		{
			if (carried.count >= carried.MaxStack)
			{
				break;
			}
			MinecraftItemStack minecraftItemStack = Stack(i);
			if (minecraftItemStack.CanStackWith(carried))
			{
				int num = Math.Min(minecraftItemStack.count, carried.MaxStack - carried.count);
				minecraftItemStack.count -= num;
				carried.count += num;
			}
		}
		if (InputStationOpen)
		{
			workstations.NotifyInputsChanged(firstInputChanged: true);
		}
		else
		{
			crafting.Recompute();
		}
	}

	private bool DragEligible(int slot)
	{
		MinecraftItemStack minecraftItemStack = Stack(slot);
		if (slot >= 0 && slot < ResultSlot && CanPlace(slot, inventory.carried) && (minecraftItemStack.IsEmpty || minecraftItemStack.CanStackWith(inventory.carried)))
		{
			return minecraftItemStack.count < SlotLimit(slot, inventory.carried);
		}
		return false;
	}

	public void DistributeSlots(IList<int> slots, bool oneEach, bool fillCreative = false)
	{
		Resolve();
		MinecraftItemStack carried = inventory.carried;
		if (carried.IsEmpty || slots.Count == 0)
		{
			return;
		}
		List<int> list = slots.Distinct().Where(DragEligible).ToList();
		if (list.Count == 0)
		{
			return;
		}
		int val = (fillCreative ? carried.MaxStack : (oneEach ? 1 : (carried.count / list.Count)));
		foreach (int item in list)
		{
			MinecraftItemStack minecraftItemStack = Stack(item);
			if (carried.IsEmpty || !CanPlace(item, carried) || (!minecraftItemStack.IsEmpty && !minecraftItemStack.CanStackWith(carried)))
			{
				continue;
			}
			int num = SlotLimit(item, carried);
			int num2 = Math.Min(fillCreative ? num : carried.count, Math.Min(val, num - minecraftItemStack.count));
			if (num2 > 0)
			{
				if (minecraftItemStack.IsEmpty)
				{
					minecraftItemStack = carried.Clone();
					minecraftItemStack.count = num2;
					SetSlot(item, minecraftItemStack);
				}
				else
				{
					minecraftItemStack.count += num2;
				}
				if (!fillCreative)
				{
					carried.count -= num2;
				}
			}
		}
		if (carried.IsEmpty)
		{
			inventory.carried = new MinecraftItemStack();
		}
		if (ContainerOpen)
		{
			containers.NotifyChanged();
		}
		else if (InputStationOpen)
		{
			workstations.NotifyInputsChanged(list.Contains(41));
		}
		else
		{
			crafting.Recompute();
		}
		inventory.NotifyChanged();
	}

	public void SelectCreativeTab(string tab)
	{
		if (MinecraftCreativeCatalog.Tabs.Any((MinecraftCreativeCatalog.Tab t) => t.id == tab))
		{
			selectedTab = tab;
			searchBox.Set("");
			searchBox.focused = tab == "search";
			scroll = 0f;
			dragging = (scrolling = false);
			RefreshCatalog(force: true);
		}
	}

	public void SetCreativeSearch(string text)
	{
		if (selectedTab != "search")
		{
			SelectCreativeTab("search");
		}
		searchBox.Set(text);
		RefreshCatalog(force: true);
	}

	private void RefreshCatalog(bool force = false)
	{
		if (force || catalogRevision != MinecraftItemRegistry.Revision || !(catalogTab == selectedTab) || !(catalogSearch == searchBox.text))
		{
			catalog = ((selectedTab == "hotbar") ? MinecraftSavedHotbars.Display() : MinecraftCreativeCatalog.Items(selectedTab, (selectedTab == "search") ? searchBox.text : ""));
			catalogTab = selectedTab;
			catalogSearch = searchBox.text;
			catalogRevision = MinecraftItemRegistry.Revision;
			scroll = 0f;
		}
	}

	public void PickCreative(MinecraftItemStack clicked, int button, bool shift = false)
	{
		Resolve();
		if (clicked == null || clicked.components.ContainsKey("minecraft:creative_slot_lock"))
		{
			return;
		}
		MinecraftItemStack carried = inventory.carried;
		if (button == 2)
		{
			if (carried.IsEmpty && !clicked.IsEmpty)
			{
				inventory.carried = clicked.Clone();
				inventory.carried.count = clicked.MaxStack;
			}
			return;
		}
		if (!carried.IsEmpty && carried.CanStackWith(clicked))
		{
			if (button == 0)
			{
				carried.count = (shift ? carried.MaxStack : Math.Min(carried.MaxStack, carried.count + 1));
			}
			else
			{
				carried.count--;
			}
		}
		else if (carried.IsEmpty)
		{
			inventory.carried = clicked.Clone();
			inventory.carried.count = (shift ? clicked.MaxStack : clicked.count);
		}
		else if (button == 0)
		{
			inventory.carried = new MinecraftItemStack();
		}
		else
		{
			carried.count--;
		}
		inventory.NotifyChanged();
	}

	private void OnGUI()
	{
		Resolve();
		if (inventory == null || !inventory.IsOpen || manager == null || !manager.isMinecraftMode || (manager.GameController != null && manager.GameController.IsLearningActive))
		{
			return;
		}
		MinecraftPassiveMobMenu component = GetComponent<MinecraftPassiveMobMenu>();
		if (component != null && component.IsOpen)
		{
			component.DrawGUI();
			return;
		}
		GUI.depth = -600;
		float num = (CurrentScale = MinecraftDeathScreen.GuiScale(Screen.width, Screen.height));
		if (beacons != null && beacons.IsOpen)
		{
			beacons.DrawGUI();
			return;
		}
		if (ContainerOpen)
		{
			DrawContainer(num);
			return;
		}
		if (LoomOpen)
		{
			DrawLoom(num);
			return;
		}
		if (EnchantingOpen)
		{
			DrawEnchanting(num);
			return;
		}
		if (StonecutterOpen)
		{
			DrawStonecutter(num);
			return;
		}
		if (StationOpen)
		{
			DrawWorkstation(num);
			return;
		}
		bool isCreative = manager.isCreative;
		float num2 = (isCreative ? 195 : 176);
		float num3 = (isCreative ? 136 : 166);
		float left = Mathf.Floor(((float)Screen.width - num2 * num) / 2f);
		float num4 = Mathf.Floor(((float)Screen.height - num3 * num) / 2f);
		if (!isCreative)
		{
			AdjustForRecipeBook(ref left, num4, num);
		}
		Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.6f));
		string text = MinecraftEffectDisplay.DrawInventory(GetComponent<MinecraftPlayerEffects>(), new Rect(left, num4, num2 * num, num3 * num), num);
		int hovered = -1;
		MinecraftItemStack hovered2 = null;
		string tooltip = null;
		if (isCreative)
		{
			RefreshCatalog();
			MinecraftCreativeCatalog.Tab[] tabs = MinecraftCreativeCatalog.Tabs;
			foreach (MinecraftCreativeCatalog.Tab tab in tabs)
			{
				if (tab.id != selectedTab)
				{
					DrawTab(tab, left, num4, num, ref tooltip);
				}
			}
			string text2 = ((selectedTab == "inventory") ? "tab_inventory" : ((selectedTab == "search") ? "tab_item_search" : "tab_items"));
			Sprite(text2, R(left, num4, num, 0f, 0f, 195f, 136f), crop: true);
			DrawTab(MinecraftCreativeCatalog.Tabs.First((MinecraftCreativeCatalog.Tab t) => t.id == selectedTab), left, num4, num, ref tooltip);
			if (selectedTab != "inventory")
			{
				MinecraftGuiFont.Draw(MinecraftCreativeCatalog.Tabs.First((MinecraftCreativeCatalog.Tab t) => t.id == selectedTab).title, left + 8f * num, num4 + 6f * num, num, new Color(0.25f, 0.25f, 0.25f), shadow: false);
				DrawCatalog(left, num4, num, ref hovered2);
				for (int num5 = 0; num5 < 9; num5++)
				{
					DrawSlot(num5, R(left, num4, num, 9 + num5 * 18, 112f, 16f, 16f), num, ref hovered);
				}
				if (selectedTab == "search")
				{
					searchBox.Draw(R(left, num4, num, 82f, 6f, 80f, 9f), num, permanentFocus: true);
				}
			}
			else
			{
				for (int num6 = 0; num6 < 41; num6++)
				{
					DrawSlot(num6, SlotRect(num6, left, num4, num, creativeInventory: true), num, ref hovered);
				}
				DrawPreview(R(left, num4, num, 73f, 6f, 32f, 43f), num);
				Rect rect = R(left, num4, num, 173f, 112f, 16f, 16f);
				if (rect.Contains(Event.current.mousePosition))
				{
					Fill(rect, new Color(1f, 1f, 1f, 0.35f));
					tooltip = "Destroy Item";
					if (Event.current.type == EventType.MouseDown)
					{
						if (Event.current.shift)
						{
							inventory.Clear(null);
						}
						inventory.carried = new MinecraftItemStack();
						Event.current.Use();
					}
				}
			}
		}
		else
		{
			Sprite("inventory", R(left, num4, num, 0f, 0f, 176f, 166f), crop: true);
			MinecraftGuiFont.Draw("Crafting", left + 97f * num, num4 + 6f * num, num, new Color(0.25f, 0.25f, 0.25f), shadow: false);
			DrawPreview(R(left, num4, num, 26f, 8f, 49f, 70f), num);
			for (int num7 = 0; num7 < 46; num7++)
			{
				DrawSlot(num7, SlotRect(num7, left, num4, num), num, ref hovered);
			}
			DrawRecipeBook(left, num4, num, ref hovered);
		}
		bool flag = isCreative && selectedTab == "search";
		inventory.TextFieldFocused = flag || RecipeSearchFocused;
		if (Event.current.type == EventType.KeyDown)
		{
			Event current = Event.current;
			int num8 = MinecraftOptions.HotbarIndex(current.keyCode);
			bool flag2 = num8 >= 0;
			if ((isCreative & flag2) && (MinecraftOptions.GetKey("save_toolbar") || MinecraftOptions.GetKey("load_toolbar")))
			{
				if (MinecraftOptions.GetKey("save_toolbar"))
				{
					MinecraftSavedHotbars.Save(num8, inventory);
				}
				else
				{
					MinecraftSavedHotbars.Load(num8, inventory);
				}
				RefreshCatalog(force: true);
				current.Use();
			}
			else if (hovered2 != null && (!flag || !hovered2.IsEmpty) && (flag2 || (!flag && (MinecraftOptions.MatchesKey("swap_offhand", current.keyCode) || MinecraftOptions.MatchesKey("drop", current.keyCode)))))
			{
				MinecraftItemStack minecraftItemStack = hovered2.Clone();
				minecraftItemStack.count = minecraftItemStack.MaxStack;
				if (!minecraftItemStack.components.ContainsKey("minecraft:creative_slot_lock"))
				{
					if (flag2)
					{
						inventory.SetSlotFromCommand(num8, minecraftItemStack);
					}
					else if (MinecraftOptions.MatchesKey("swap_offhand", current.keyCode))
					{
						inventory.SetSlotFromCommand(40, minecraftItemStack);
					}
					else
					{
						minecraftItemStack.count = ((!current.control) ? 1 : minecraftItemStack.MaxStack);
						inventory.Drop(minecraftItemStack);
					}
				}
				current.Use();
			}
			else if (flag && (!flag2 || hovered < 0))
			{
				string text3 = searchBox.text;
				searchBox.Key(current);
				if (text3 != searchBox.text)
				{
					RefreshCatalog(force: true);
				}
			}
			else if (isCreative && MinecraftOptions.MatchesKey("chat", current.keyCode))
			{
				SelectCreativeTab("search");
				current.Use();
			}
		}
		HandleInput(hovered, !R(left, num4, num, 0f, 0f, num2, num3).Contains(Event.current.mousePosition) && !OverRecipeBook(Event.current.mousePosition, num4, num));
		if (!inventory.carried.IsEmpty)
		{
			DrawStack(inventory.carried, new Rect(Event.current.mousePosition.x - 8f * num, Event.current.mousePosition.y - 8f * num, 16f * num, 16f * num), num);
		}
		else if (hovered2 != null && !hovered2.IsEmpty)
		{
			DrawTooltip(hovered2, num);
		}
		else if (hovered >= 0 && !Stack(hovered).IsEmpty)
		{
			DrawTooltip(Stack(hovered), num);
		}
		else if (bookHover != null && !isCreative)
		{
			DrawTooltip(bookHover, num);
		}
		else if (tooltip != null)
		{
			DrawTooltipText(tooltip, num);
		}
		else if (text != null)
		{
			DrawTooltipText(text, num);
		}
	}

	private void DrawPreview(Rect rect, float scale)
	{
		if (Event.current.type == EventType.Repaint)
		{
			previewLook = (rect.center - Event.current.mousePosition) / scale;
		}
		if (previewTexture != null)
		{
			GUI.DrawTexture(rect, previewTexture, ScaleMode.StretchToFill);
		}
	}

	private void DrawSlot(int slot, Rect rect, float scale, ref int hovered)
	{
		MinecraftItemStack minecraftItemStack = Stack(slot);
		if (minecraftItemStack.IsEmpty && slot >= 36 && slot <= 40)
		{
			Sprite("slot_" + slot switch
			{
				36 => "boots", 
				37 => "leggings", 
				38 => "chestplate", 
				39 => "helmet", 
				_ => "shield", 
			}, rect);
		}
		DrawStack(minecraftItemStack, rect, scale);
		if (rect.Contains(Event.current.mousePosition))
		{
			hovered = slot;
			Fill(rect, new Color(1f, 1f, 1f, 0.35f));
		}
	}

	private void DrawTab(MinecraftCreativeCatalog.Tab tab, float left, float top, float scale, ref string tooltip)
	{
		float num = (tab.alignedRight ? (195 - 27 * (7 - tab.column) + 1) : (27 * tab.column));
		float num2 = ((tab.row == 0) ? (-28) : 132);
		Rect rect = R(left, top, scale, num, num2, 26f, 32f);
		Sprite("tab_" + ((tab.row == 0) ? "top" : "bottom") + "_" + ((tab.id == selectedTab) ? "selected" : "unselected") + "_" + (tab.column + 1), rect);
		DrawStack(tab.IconStack, R(left, top, scale, num + 5f, num2 + 8f + (float)((tab.row == 0) ? 1 : (-1)), 16f, 16f), scale, count: false);
		if (R(left, top, scale, num, (tab.row == 0) ? (-32) : 136, 26f, 32f).Contains(Event.current.mousePosition))
		{
			tooltip = tab.title;
			if (Event.current.type == EventType.MouseDown)
			{
				SelectCreativeTab(tab.id);
				Event.current.Use();
			}
		}
	}

	private void DrawCatalog(float left, float top, float scale, ref MinecraftItemStack hovered)
	{
		Event current = Event.current;
		int num = ExtraRows(catalog.Count);
		Rect rect = R(left, top, scale, 175f, 18f, 14f, 112f);
		if (current.type == EventType.ScrollWheel)
		{
			if (num > 0)
			{
				scroll = Mathf.Clamp01(scroll + current.delta.y / 3f / (float)num);
			}
			current.Use();
		}
		if (current.type == EventType.MouseDown && current.button == 0 && rect.Contains(current.mousePosition))
		{
			scrolling = num > 0;
			current.Use();
		}
		if (scrolling && (current.type == EventType.MouseDrag || current.type == EventType.MouseDown))
		{
			scroll = Mathf.Clamp01(((current.mousePosition.y - top) / scale - 18f - 7.5f) / 97f);
			current.Use();
		}
		if (current.type == EventType.MouseUp)
		{
			scrolling = false;
		}
		Sprite((num > 0) ? "scroller" : "scroller_disabled", R(left, top, scale, 175f, 18 + Mathf.FloorToInt(95f * scroll), 12f, 15f));
		int num2 = CreativeRow * 9;
		LastCreativeSlotsVisited = 0;
		for (int i = 0; i < 45; i++)
		{
			int num3 = num2 + i;
			int lastCreativeSlotsVisited = LastCreativeSlotsVisited + 1;
			LastCreativeSlotsVisited = lastCreativeSlotsVisited;
			MinecraftItemStack minecraftItemStack = ((num3 < catalog.Count) ? catalog[num3] : emptyCatalogSlot);
			Rect rect2 = R(left, top, scale, 9 + i % 9 * 18, 18 + i / 9 * 18, 16f, 16f);
			DrawStack(minecraftItemStack, rect2, scale, count: false);
			if (!rect2.Contains(current.mousePosition))
			{
				continue;
			}
			hovered = minecraftItemStack;
			Fill(rect2, new Color(1f, 1f, 1f, 0.35f));
			if (current.type == EventType.MouseDown && current.button <= 2)
			{
				PickCreative(minecraftItemStack, current.button, current.shift);
				if (selectedTab == "search")
				{
					searchBox.cursor = searchBox.text.Length;
					searchBox.anchor = 0;
				}
				current.Use();
			}
		}
	}

	private void HandleInput(int hovered, bool outside)
	{
		Event current = Event.current;
		if (current.type == EventType.KeyDown && hovered >= 0 && !RecipeSearchFocused)
		{
			if (MinecraftOptions.HotbarIndex(current.keyCode) >= 0)
			{
				SwapNumber(hovered, MinecraftOptions.HotbarIndex(current.keyCode));
				current.Use();
			}
			else if (!inventory.TextFieldFocused && MinecraftOptions.MatchesKey("drop", current.keyCode))
			{
				DropSlot(hovered, current.control);
				current.Use();
			}
			else if (!inventory.TextFieldFocused && MinecraftOptions.MatchesKey("swap_offhand", current.keyCode) && hovered == ResultSlot)
			{
				if (InputStationOpen)
				{
					workstations.TakeToSlot(40);
				}
				else
				{
					crafting.TakeToSlot(40);
				}
				current.Use();
			}
			else if (!inventory.TextFieldFocused && MinecraftOptions.MatchesKey("swap_offhand", current.keyCode) && ContainerOpen && hovered >= 41)
			{
				containers.Swap(hovered - 41, 40);
				current.Use();
			}
			else if (!inventory.TextFieldFocused && MinecraftOptions.MatchesKey("swap_offhand", current.keyCode) && InputStationOpen && hovered >= 41 && hovered < ResultSlot)
			{
				workstations.SwapInput(hovered - 41, 40);
				current.Use();
			}
			else if (!inventory.TextFieldFocused && MinecraftOptions.MatchesKey("swap_offhand", current.keyCode) && hovered < ResultSlot && CanTake(hovered) && CanPlace(hovered, inventory.Offhand))
			{
				MinecraftItemStack stack = Stack(hovered).Clone();
				SetSlot(hovered, inventory.Offhand);
				inventory.SetSlot(40, stack);
				current.Use();
			}
		}
		if (current.type == EventType.MouseDown && (current.button == 0 || current.button == 1 || (current.button == 2 && manager.isCreative && !inventory.carried.IsEmpty)))
		{
			if (current.shift && hovered >= 0)
			{
				QuickMove(hovered);
				current.Use();
			}
			else if (current.clickCount == 2 && !inventory.carried.IsEmpty)
			{
				CollectMatching();
				current.Use();
			}
			else
			{
				if (hovered < 0 && (!outside || inventory.carried.IsEmpty))
				{
					return;
				}
				if (!inventory.carried.IsEmpty && hovered >= 0 && hovered != ResultSlot)
				{
					dragging = true;
					dragRight = current.button == 1;
					dragCreative = current.button == 2;
					dragMoved = false;
					mouseDownSlot = hovered;
					draggedSlots.Clear();
					if (DragEligible(hovered))
					{
						draggedSlots.Add(hovered);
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
			if (hovered >= 0 && !draggedSlots.Contains(hovered) && DragEligible(hovered) && (dragCreative || dragRight || inventory.carried.count > draggedSlots.Count))
			{
				draggedSlots.Add(hovered);
				dragMoved = true;
			}
			current.Use();
		}
		else if (current.type == EventType.MouseUp && dragging)
		{
			if (dragMoved || dragCreative)
			{
				DistributeSlots(draggedSlots, dragRight, dragCreative);
			}
			else
			{
				ClickSlot(mouseDownSlot, dragRight);
			}
			dragging = false;
			draggedSlots.Clear();
			current.Use();
		}
		else if (current.type == EventType.MouseDown && current.button == 2 && manager.isCreative && hovered >= 0 && !Stack(hovered).IsEmpty && inventory.carried.IsEmpty)
		{
			inventory.carried = Stack(hovered).Clone();
			inventory.carried.count = inventory.carried.MaxStack;
			current.Use();
		}
	}

	private void DrawTooltip(MinecraftItemStack stack, float scale)
	{
		string text = BasicTooltip(stack);
		if (stack.enchantments != null)
		{
			foreach (KeyValuePair<string, int> enchantment in stack.enchantments)
			{
				text = text + "\n" + (enchantment.Key.EndsWith("curse") ? "§c" : "§7") + MinecraftItemRegistry.EnchantmentLabel(enchantment.Key, enchantment.Value);
			}
		}
		if (stack.components.TryGetValue("minecraft:stored_enchantments", out var value))
		{
			try
			{
				foreach (KeyValuePair<string, string> item in MinecraftCommandDispatcher.ComponentMap(value))
				{
					if (int.TryParse(item.Value, out var result))
					{
						text = text + "\n§7" + MinecraftItemRegistry.EnchantmentLabel(item.Key, result);
					}
				}
			}
			catch (MinecraftCommandException)
			{
			}
		}
		MinecraftItemDefinition definition = stack.Definition;
		if (definition != null && definition.attackDamage != 1f)
		{
			text = text + "\n\n§7When in Main Hand:\n§2 " + definition.attackDamage.ToString("0.##") + " Attack Damage\n§2 " + definition.attackSpeed.ToString("0.##") + " Attack Speed";
		}
		DrawTooltipText(text, scale, MinecraftCreativeCatalog.RarityColor(stack));
	}

	private void DrawTooltipText(string label, float scale, Color? color = null)
	{
		int num = label.Count((char c) => c == '\n') + 1;
		float num2 = MinecraftGuiFont.Width(label, scale);
		float num3 = Mathf.Min((float)Screen.width - num2 - 8f * scale, Event.current.mousePosition.x + 12f * scale);
		float num4 = Mathf.Min((float)Screen.height - (float)(num * 9) * scale - 8f * scale, Event.current.mousePosition.y - 12f * scale);
		Fill(new Rect(num3 - 3f * scale, num4 - 3f * scale, num2 + 6f * scale, (float)(num * 9 + 6) * scale), new Color(16f / 255f, 0f, 16f / 255f, 240f / 255f));
		Fill(new Rect(num3 - 3f * scale, num4 - 4f * scale, num2 + 6f * scale, scale), new Color(16f / 255f, 0f, 16f / 255f, 240f / 255f));
		Fill(new Rect(num3 - 3f * scale, num4 - 3f * scale, num2 + 6f * scale, scale), new Color(80f / 255f, 0f, 1f, 80f / 255f));
		MinecraftGuiFont.Draw(label, num3, num4, scale, color ?? Color.white);
	}

	public static void VisibleRange(int count, int columns, float rowHeight, float scroll, float height, out int first, out int last)
	{
		columns = Mathf.Max(1, columns);
		rowHeight = Mathf.Max(1f, rowHeight);
		first = Mathf.Clamp(Mathf.FloorToInt(Mathf.Max(0f, scroll) / rowHeight) * columns, 0, count);
		last = Mathf.Clamp((Mathf.CeilToInt((Mathf.Max(0f, scroll) + height) / rowHeight) + 1) * columns, first, count);
	}

	private static Rect StonecutterSlotRect(int slot)
	{
		return new Rect((slot == 41) ? 20 : 143, 33f, 16f, 16f);
	}

	private void DrawStonecutter(float scale)
	{
		IReadOnlyList<MinecraftStonecutterData.Recipe> stonecutterRecipes = workstations.StonecutterRecipes;
		if (stonecutterRevision != workstations.StonecutterRevision)
		{
			stonecutterRevision = workstations.StonecutterRevision;
			stonecutterScroll = 0f;
			stonecutterScrolling = false;
		}
		inventory.TextFieldFocused = false;
		float num = Mathf.Floor(((float)Screen.width - 176f * scale) / 2f);
		float num2 = Mathf.Floor(((float)Screen.height - 166f * scale) / 2f);
		Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.6f));
		StationSprite("stonecutter", R(num, num2, scale, 0f, 0f, 176f, 166f), crop: true);
		MinecraftGuiFont.Draw("Stonecutter", num + 8f * scale, num2 + 5f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		MinecraftGuiFont.Draw("Inventory", num + 8f * scale, num2 + 72f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		Event current = Event.current;
		int num3 = Mathf.Max(0, (stonecutterRecipes.Count + 3) / 4 - 3);
		Rect rect = R(num, num2, scale, 119f, 9f, 12f, 54f);
		if (current.type == EventType.ScrollWheel)
		{
			if (num3 > 0)
			{
				stonecutterScroll = Mathf.Clamp01(stonecutterScroll + current.delta.y / 3f / (float)num3);
			}
			current.Use();
		}
		if (current.type == EventType.MouseDown && current.button == 0 && rect.Contains(current.mousePosition))
		{
			stonecutterScrolling = num3 > 0;
			current.Use();
		}
		if (stonecutterScrolling && (current.type == EventType.MouseDrag || current.type == EventType.MouseDown))
		{
			stonecutterScroll = Mathf.Clamp01(((current.mousePosition.y - num2) / scale - 14f - 7.5f) / 39f);
			current.Use();
		}
		if (current.type == EventType.MouseUp)
		{
			stonecutterScrolling = false;
		}
		StationSprite((num3 > 0) ? "stonecutter_scroller" : "stonecutter_scroller_disabled", R(num, num2, scale, 119f, 15 + Mathf.FloorToInt(41f * stonecutterScroll), 12f, 15f));
		int num4 = Mathf.FloorToInt(stonecutterScroll * (float)num3 + 0.5f) * 4;
		MinecraftItemStack minecraftItemStack = null;
		for (int i = num4; i < Mathf.Min(num4 + 12, stonecutterRecipes.Count); i++)
		{
			int num5 = i - num4;
			Rect rect2 = R(num, num2, scale, 52 + num5 % 4 * 16, 15 + num5 / 4 * 18, 16f, 18f);
			bool flag = rect2.Contains(current.mousePosition);
			StationSprite((i == workstations.StonecutterSelection) ? "stonecutter_recipe_selected" : (flag ? "stonecutter_recipe_highlighted" : "stonecutter_recipe"), rect2);
			MinecraftItemStack output = stonecutterRecipes[i].Output;
			DrawStack(output, R(num, num2, scale, 52 + num5 % 4 * 16, 16 + num5 / 4 * 18, 16f, 16f), scale, count: false);
			if (flag)
			{
				minecraftItemStack = output;
				if (current.type == EventType.MouseDown && current.button == 0)
				{
					workstations.SelectStonecutterRecipe(i);
					current.Use();
				}
			}
		}
		int hovered = -1;
		for (int j = 0; j < 36; j++)
		{
			DrawSlot(j, SlotRect(j, num, num2, scale), scale, ref hovered);
		}
		DrawSlot(41, SlotRect(41, num, num2, scale), scale, ref hovered);
		DrawSlot(42, SlotRect(42, num, num2, scale), scale, ref hovered);
		HandleInput(hovered, !R(num, num2, scale, 0f, 0f, 176f, 166f).Contains(current.mousePosition));
		if (!inventory.carried.IsEmpty)
		{
			DrawStack(inventory.carried, new Rect(current.mousePosition.x - 8f * scale, current.mousePosition.y - 8f * scale, 16f * scale, 16f * scale), scale);
		}
		else if (hovered >= 0 && !Stack(hovered).IsEmpty)
		{
			DrawTooltip(Stack(hovered), scale);
		}
		else if (minecraftItemStack != null)
		{
			DrawTooltip(minecraftItemStack, scale);
		}
	}

	private static Rect LoomSlotRect(int slot)
	{
		return slot switch
		{
			43 => new Rect(23f, 45f, 16f, 16f), 
			42 => new Rect(33f, 26f, 16f, 16f), 
			41 => new Rect(13f, 26f, 16f, 16f), 
			_ => new Rect(143f, 57f, 16f, 16f), 
		};
	}

	private void DrawLoom(float scale)
	{
		inventory.TextFieldFocused = false;
		IReadOnlyList<string> loomPatterns = workstations.LoomPatterns;
		if (loomRevision != workstations.LoomRevision)
		{
			loomRevision = workstations.LoomRevision;
			loomScroll = 0f;
			loomScrolling = false;
		}
		float num = Mathf.Floor(((float)Screen.width - 176f * scale) / 2f);
		float num2 = Mathf.Floor(((float)Screen.height - 166f * scale) / 2f);
		Event current = Event.current;
		Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.6f));
		StationSprite("loom", R(num, num2, scale, 0f, 0f, 176f, 166f), crop: true);
		MinecraftGuiFont.Draw("Loom", num + 8f * scale, num2 + 4f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		MinecraftGuiFont.Draw("Inventory", num + 8f * scale, num2 + 72f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		for (int i = 0; i < 3; i++)
		{
			if (workstations.Inputs[i].IsEmpty)
			{
				StationSprite("loom_slot_" + i switch
				{
					1 => "dye", 
					0 => "banner", 
					_ => "banner_pattern", 
				}, SlotRect(41 + i, num, num2, scale));
			}
		}
		int num3 = Mathf.Max(0, (loomPatterns.Count + 3) / 4 - 4);
		Rect rect = R(num, num2, scale, 119f, 13f, 12f, 56f);
		if (current.type == EventType.ScrollWheel)
		{
			if (num3 > 0)
			{
				loomScroll = Mathf.Clamp01(loomScroll + current.delta.y / 3f / (float)num3);
			}
			current.Use();
		}
		if (current.type == EventType.MouseDown && current.button == 0 && rect.Contains(current.mousePosition))
		{
			loomScrolling = num3 > 0;
			current.Use();
		}
		if (loomScrolling && (current.type == EventType.MouseDrag || current.type == EventType.MouseDown))
		{
			loomScroll = Mathf.Clamp01(((current.mousePosition.y - num2) / scale - 13f - 7.5f) / 41f);
			current.Use();
		}
		if (current.type == EventType.MouseUp)
		{
			loomScrolling = false;
		}
		StationSprite((num3 > 0) ? "loom_scroller" : "loom_scroller_disabled", R(num, num2, scale, 119f, 13 + Mathf.FloorToInt(41f * loomScroll), 12f, 15f));
		int num4 = Mathf.FloorToInt(loomScroll * (float)num3 + 0.5f) * 4;
		if (!workstations.LoomAtLimit)
		{
			for (int j = num4; j < Mathf.Min(num4 + 16, loomPatterns.Count); j++)
			{
				int num5 = j - num4;
				Rect rect2 = R(num, num2, scale, 60 + num5 % 4 * 14, 13 + num5 / 4 * 14, 14f, 14f);
				bool flag = rect2.Contains(current.mousePosition);
				StationSprite((j == workstations.LoomSelection) ? "loom_pattern_selected" : (flag ? "loom_pattern_highlighted" : "loom_pattern"), rect2);
				DrawBannerCloth(new MinecraftItemStack("gray_banner")
				{
					components = { ["minecraft:banner_patterns"] = "[{pattern:\"" + loomPatterns[j] + "\",color:\"white\"}]" }
				}, R(num, num2, scale, 63 + num5 % 4 * 14, 14 + num5 / 4 * 14, 7f, 12f));
				if (flag && current.type == EventType.MouseDown && current.button == 0)
				{
					workstations.SelectLoomPattern(j);
					current.Use();
				}
			}
		}
		MinecraftItemStack loomResult = workstations.LoomResult;
		if (!loomResult.IsEmpty)
		{
			DrawBannerCloth(loomResult, R(num, num2, scale, 141f, 8f, 20f, 40f));
		}
		else if (workstations.LoomAtLimit)
		{
			StationSprite("loom_error", R(num, num2, scale, 138f, 52f, 26f, 26f));
		}
		int hovered = -1;
		for (int k = 0; k < 36; k++)
		{
			DrawSlot(k, SlotRect(k, num, num2, scale), scale, ref hovered);
		}
		for (int l = 41; l <= 44; l++)
		{
			DrawSlot(l, SlotRect(l, num, num2, scale), scale, ref hovered);
		}
		HandleInput(hovered, !R(num, num2, scale, 0f, 0f, 176f, 166f).Contains(current.mousePosition));
		if (!inventory.carried.IsEmpty)
		{
			DrawStack(inventory.carried, new Rect(current.mousePosition.x - 8f * scale, current.mousePosition.y - 8f * scale, 16f * scale, 16f * scale), scale);
		}
		else if (hovered >= 0 && !Stack(hovered).IsEmpty)
		{
			DrawTooltip(Stack(hovered), scale);
		}
	}

	private static void DrawBannerCloth(MinecraftItemStack item, Rect rect)
	{
		if (Event.current.type == EventType.Repaint)
		{
			GUI.DrawTextureWithTexCoords(rect, MinecraftBanner.ClothTexture(item), new Rect(1f / 64f, 23f / 64f, 0.3125f, 0.625f));
		}
	}

	public static Rect WorkstationSlotRect(int slot, bool anvil)
	{
		int num = slot - 41;
		if (anvil)
		{
			return new Rect(num switch
			{
				1 => 76, 
				0 => 27, 
				_ => 134, 
			}, 47f, 16f, 16f);
		}
		if (num != 9)
		{
			return new Rect(30 + num % 3 * 18, 17 + num / 3 * 18, 16f, 16f);
		}
		return new Rect(124f, 35f, 16f, 16f);
	}

	private Texture2D WorkstationTexture(string name)
	{
		string key = "workstation/" + name;
		if (!textures.TryGetValue(key, out var value))
		{
			value = Resources.Load<Texture2D>("MinecraftUI/workstations/" + name);
			if (value != null)
			{
				value.filterMode = FilterMode.Point;
			}
			textures[key] = value;
		}
		return value;
	}

	private void StationSprite(string name, Rect rect, bool crop = false)
	{
		Texture2D texture2D = WorkstationTexture(name);
		if (!(texture2D == null))
		{
			if (crop)
			{
				GUI.DrawTextureWithTexCoords(rect, texture2D, new Rect(0f, 45f / 128f, 0.6875f, 83f / 128f));
			}
			else
			{
				GUI.DrawTexture(rect, texture2D);
			}
		}
	}

	private void DrawWorkstation(float scale)
	{
		bool anvilOpen = AnvilOpen;
		float left = Mathf.Floor(((float)Screen.width - 176f * scale) / 2f);
		float num = Mathf.Floor(((float)Screen.height - 166f * scale) / 2f);
		if (!anvilOpen)
		{
			AdjustForRecipeBook(ref left, num, scale);
		}
		Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.6f));
		StationSprite(anvilOpen ? "anvil" : "crafting_table", R(left, num, scale, 0f, 0f, 176f, 166f), crop: true);
		MinecraftGuiFont.Draw(anvilOpen ? "Repair & Name" : "Crafting", left + (float)(anvilOpen ? 60 : 29) * scale, num + 6f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		MinecraftGuiFont.Draw("Inventory", left + 8f * scale, num + 72f * scale, scale, new Color(0.25f, 0.25f, 0.25f), shadow: false);
		if (anvilOpen)
		{
			if (anvilNameRevision != workstations.NameRevision)
			{
				anvilName.Set(workstations.Name);
				anvilNameRevision = workstations.NameRevision;
				anvilName.focused = true;
			}
			bool flag = !workstations.Inputs[0].IsEmpty;
			StationSprite(flag ? "anvil_text_field" : "anvil_text_field_disabled", R(left, num, scale, 59f, 20f, 110f, 16f));
			anvilName.Draw(R(left, num, scale, 62f, 24f, 103f, 12f), scale, permanentFocus: true);
			inventory.TextFieldFocused = flag;
			if (flag && Event.current.type == EventType.KeyDown)
			{
				string text = anvilName.text;
				anvilName.Key(Event.current);
				if (text != anvilName.text)
				{
					workstations.SetName(anvilName.text);
				}
				if (Event.current.type == EventType.KeyDown && Event.current.keyCode != KeyCode.Escape)
				{
					Event.current.Use();
				}
			}
		}
		int hovered = -1;
		for (int i = 0; i < 36; i++)
		{
			DrawSlot(i, SlotRect(i, left, num, scale), scale, ref hovered);
		}
		for (int j = 41; j <= ResultSlot; j++)
		{
			DrawSlot(j, SlotRect(j, left, num, scale), scale, ref hovered);
		}
		if (anvilOpen)
		{
			MinecraftAnvil.Result anvilResult = workstations.AnvilResult;
			if ((!workstations.Inputs[0].IsEmpty || !workstations.Inputs[1].IsEmpty) && anvilResult.stack.IsEmpty)
			{
				StationSprite("anvil_error", R(left, num, scale, 99f, 45f, 28f, 21f));
			}
			if (anvilResult.cost > 0)
			{
				string text2 = ((anvilResult.cost >= 40 && !manager.isCreative) ? "Too Expensive!" : (anvilResult.stack.IsEmpty ? null : ("Enchantment Cost: " + anvilResult.cost)));
				if (text2 != null)
				{
					float num2 = 166f - MinecraftGuiFont.Width(text2);
					Fill(R(left, num, scale, num2 - 2f, 67f, 170f - num2, 12f), new Color(0f, 0f, 0f, 79f / 255f));
					MinecraftGuiFont.Draw(text2, left + num2 * scale, num + 69f * scale, scale, workstations.CanTake ? new Color32(128, byte.MaxValue, 32, byte.MaxValue) : new Color32(byte.MaxValue, 96, 96, byte.MaxValue));
				}
			}
		}
		else
		{
			DrawRecipeBook(left, num, scale, ref hovered);
			inventory.TextFieldFocused = RecipeSearchFocused;
		}
		HandleInput(hovered, !R(left, num, scale, 0f, 0f, 176f, 166f).Contains(Event.current.mousePosition) && (anvilOpen || !OverRecipeBook(Event.current.mousePosition, num, scale)));
		if (!inventory.carried.IsEmpty)
		{
			DrawStack(inventory.carried, new Rect(Event.current.mousePosition.x - 8f * scale, Event.current.mousePosition.y - 8f * scale, 16f * scale, 16f * scale), scale);
		}
		else if (hovered >= 0 && !Stack(hovered).IsEmpty)
		{
			DrawTooltip(Stack(hovered), scale);
		}
		else if (!anvilOpen && bookHover != null)
		{
			DrawTooltip(bookHover, scale);
		}
	}
}
