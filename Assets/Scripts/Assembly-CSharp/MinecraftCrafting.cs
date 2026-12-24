using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class MinecraftCrafting : MonoBehaviour
{
	[Serializable]
	public sealed class Ingredient
	{
		public string[] items = new string[0];

		private HashSet<string> lookup;

		public bool Empty
		{
			get
			{
				if (items != null)
				{
					return items.Length == 0;
				}
				return true;
			}
		}

		public bool Matches(MinecraftItemStack stack)
		{
			if (!Empty)
			{
				if (stack != null && !stack.IsEmpty)
				{
					return (lookup ?? (lookup = new HashSet<string>(items))).Contains(stack.id);
				}
				return false;
			}
			return stack?.IsEmpty ?? true;
		}
	}

	[Serializable]
	public sealed class Component
	{
		public string id;

		public string value;
	}

	[Serializable]
	public sealed class StackTemplate
	{
		public string id;

		public int count = 1;

		public Component[] components;

		public MinecraftItemStack Create(string fallback = null)
		{
			MinecraftItemStack minecraftItemStack = new MinecraftItemStack(string.IsNullOrEmpty(id) ? (fallback ?? "minecraft:air") : id, count);
			if (components != null)
			{
				Component[] array = components;
				foreach (Component component in array)
				{
					minecraftItemStack.components[component.id] = component.value;
				}
			}
			return minecraftItemStack;
		}
	}

	[Serializable]
	public sealed class ShapeIngredient
	{
		public string name;

		public Ingredient ingredient;
	}

	[Serializable]
	public sealed class Recipe
	{
		public string id;

		public string kind;

		public string category;

		public string group;

		public int width;

		public int height;

		public bool book;

		public Ingredient[] ingredients = new Ingredient[0];

		public StackTemplate outputData;

		public Ingredient target;

		public Ingredient dye;

		public Ingredient banner;

		public Ingredient shell;

		public Ingredient fuel;

		public Ingredient star;

		public Ingredient trail;

		public Ingredient twinkle;

		public Ingredient input;

		public Ingredient material;

		public Ingredient source;

		public ShapeIngredient[] shapes;

		public int minMaterial = 1;

		public int maxMaterial = 1;

		public int minGeneration;

		public int maxGeneration = 1;

		public bool addMaterialCount;

		[NonSerialized]
		public MinecraftItemStack output;

		public string displayName
		{
			get
			{
				if (output == null || output.IsEmpty)
				{
					return id;
				}
				return output.DisplayName;
			}
		}

		public bool shaped => kind == "crafting_shaped";
	}

	[Serializable]
	public sealed class Dye
	{
		public string id;

		public string name;

		public int diffuse;

		public int firework;
	}

	[Serializable]
	private sealed class Remainder
	{
		public string id;

		public string remainder;
	}

	[Serializable]
	private sealed class Data
	{
		public Recipe[] recipes;

		public Remainder[] remainders;

		public Dye[] colors;

		public string[] curses;
	}

	public MinecraftItemStack[] Grid = new MinecraftItemStack[4];

	private MinecraftItemStack preview = new MinecraftItemStack();

	private MinecraftItemStack[] snapshot;

	private Recipe matched;

	private MinecraftInventory inventory;

	private static Recipe[] catalog;

	private static Dictionary<string, string> remainders;

	private static Dictionary<string, Dye> dyes;

	private static HashSet<string> curses;

	public int GridWidth { get; private set; } = 2;

	public int GridSize => GridWidth * GridWidth;

	public MinecraftItemStack Preview
	{
		get
		{
			Recompute();
			return preview;
		}
	}

	public MinecraftItemStack Result => Preview;

	public Recipe MatchedRecipe
	{
		get
		{
			Recompute();
			return matched;
		}
	}

	public int LastCraftCount { get; private set; }

	public static IReadOnlyList<Recipe> Catalog
	{
		get
		{
			Load();
			return catalog;
		}
	}

	public IEnumerable<Recipe> Recipes => Catalog.Where((Recipe r) => r.book && FitsGrid(r, GridWidth));

	public void SetGridWidth(int width)
	{
		if (width != 2 && width != 3)
		{
			throw new ArgumentOutOfRangeException("width");
		}
		if (width == GridWidth)
		{
			Ensure();
			return;
		}
		Close();
		GridWidth = width;
		Grid = new MinecraftItemStack[GridSize];
		Changed();
	}

	private void Awake()
	{
		inventory = GetComponent<MinecraftInventory>();
		Ensure();
	}

	private void Ensure()
	{
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (Grid == null || Grid.Length != GridSize)
		{
			Array.Resize(ref Grid, GridSize);
		}
		for (int i = 0; i < GridSize; i++)
		{
			if (Grid[i] == null)
			{
				Grid[i] = new MinecraftItemStack();
			}
		}
	}

	private static MinecraftItemStack[] Copy(MinecraftItemStack[] stacks)
	{
		return stacks.Select((MinecraftItemStack s) => (s != null) ? s.Clone() : new MinecraftItemStack()).ToArray();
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
		Ensure();
		if (snapshot != null && Enumerable.Range(0, GridSize).All((int i) => Same(Grid[i], snapshot[i])))
		{
			return;
		}
		if (matched == null || !Matches(matched, Grid))
		{
			matched = Catalog.FirstOrDefault((Recipe r) => Matches(r, Grid));
		}
		preview = ((matched != null) ? Assemble(matched, Grid, out var _) : new MinecraftItemStack());
		snapshot = Copy(Grid);
	}

	private void Changed()
	{
		snapshot = null;
		Recompute();
		inventory?.NotifyChanged();
	}

	public MinecraftItemStack GetSlot(int i)
	{
		Ensure();
		if (i < 0 || i >= GridSize)
		{
			return new MinecraftItemStack();
		}
		return Grid[i];
	}

	public void SetSlot(int i, MinecraftItemStack stack)
	{
		SetGridSlot(i, stack);
	}

	public void SetGridSlot(int i, MinecraftItemStack stack)
	{
		if (i < 0 || i >= GridSize)
		{
			throw new ArgumentOutOfRangeException("i");
		}
		Ensure();
		Grid[i] = ((stack == null) ? new MinecraftItemStack() : stack.Clone());
		Grid[i].count = Math.Min(Grid[i].count, Grid[i].MaxStack);
		Changed();
	}

	public void ClickGrid(int i, bool right)
	{
		if (i < 0 || i >= GridSize)
		{
			return;
		}
		Ensure();
		inventory.EnsureSlots();
		MinecraftItemStack minecraftItemStack = Grid[i];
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
		else if (minecraftItemStack.IsEmpty || minecraftItemStack.CanStackWith(carried))
		{
			int num2 = Math.Min(right ? 1 : carried.count, Math.Max(0, carried.MaxStack - minecraftItemStack.count));
			if (minecraftItemStack.IsEmpty)
			{
				Grid[i] = carried.Clone();
				Grid[i].count = 0;
			}
			Grid[i].count += num2;
			carried.count -= num2;
		}
		else if (carried.count <= carried.MaxStack)
		{
			Grid[i] = carried;
			inventory.carried = minecraftItemStack;
		}
		if (Grid[i].IsEmpty)
		{
			Grid[i] = new MinecraftItemStack();
		}
		if (inventory.carried.IsEmpty)
		{
			inventory.carried = new MinecraftItemStack();
		}
		Changed();
	}

	public void SwapGridWithHotbar(int i, int hotbar)
	{
		if (i >= 0 && i < GridSize && hotbar >= 0 && hotbar < 9)
		{
			Ensure();
			MinecraftItemStack slot = inventory.GetSlot(hotbar);
			if (slot.count <= slot.MaxStack)
			{
				inventory.slots[hotbar] = Grid[i];
				Grid[i] = slot;
				Changed();
			}
		}
	}

	public void QuickMoveGrid(int i)
	{
		if (i < 0 || i >= GridSize)
		{
			return;
		}
		Ensure();
		MinecraftItemStack minecraftItemStack = Grid[i];
		if (!minecraftItemStack.IsEmpty)
		{
			int count = Insert(inventory.slots, minecraftItemStack, 2, inventory.selected);
			minecraftItemStack.count = count;
			if (minecraftItemStack.IsEmpty)
			{
				Grid[i] = new MinecraftItemStack();
			}
			Changed();
		}
	}

	public bool TakeResult(bool quickMove = false)
	{
		return TryTake(quickMove);
	}

	public bool TryTake(bool quickMove = false)
	{
		return Take(quickMove, -1, dropAll: false);
	}

	public bool TakeToSlot(int slot)
	{
		Ensure();
		LastCraftCount = 0;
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
				return Take(quickMove: false, slot, dropAll: false);
			}
			goto default;
		default:
			return false;
		}
	}

	public bool DropResult(bool all = false)
	{
		Ensure();
		LastCraftCount = 0;
		if (!inventory.carried.IsEmpty)
		{
			return false;
		}
		return Take(quickMove: false, -2, all);
	}

	private bool Take(bool quickMove, int destination, bool dropAll)
	{
		Ensure();
		inventory.EnsureSlots();
		Recompute();
		LastCraftCount = 0;
		if (matched == null || preview.IsEmpty)
		{
			return false;
		}
		string id = preview.id;
		do
		{
			Recompute();
			if (matched == null || preview.IsEmpty || preview.id != id)
			{
				break;
			}
			MinecraftItemStack[] array = Copy(inventory.slots);
			MinecraftItemStack[] array2 = Copy(Grid);
			MinecraftItemStack minecraftItemStack = inventory.carried.Clone();
			List<MinecraftItemStack> list = new List<MinecraftItemStack>();
			MinecraftItemStack minecraftItemStack2 = Assemble(matched, Grid, out var remaining);
			if (minecraftItemStack2.IsEmpty)
			{
				break;
			}
			if (destination >= 0)
			{
				if (!array[destination].IsEmpty)
				{
					break;
				}
				array[destination] = minecraftItemStack2.Clone();
			}
			else if (destination == -2)
			{
				list.Add(minecraftItemStack2.Clone());
			}
			else if (quickMove)
			{
				int num = Insert(array, minecraftItemStack2, 1, inventory.selected);
				if (num == minecraftItemStack2.count)
				{
					break;
				}
				if (num > 0)
				{
					MinecraftItemStack minecraftItemStack3 = minecraftItemStack2.Clone();
					minecraftItemStack3.count = num;
					list.Add(minecraftItemStack3);
				}
			}
			else
			{
				if (!minecraftItemStack.IsEmpty && (!minecraftItemStack.CanStackWith(minecraftItemStack2) || minecraftItemStack.MaxStack - minecraftItemStack.count < minecraftItemStack2.count))
				{
					break;
				}
				if (minecraftItemStack.IsEmpty)
				{
					minecraftItemStack = minecraftItemStack2.Clone();
				}
				else
				{
					minecraftItemStack.count += minecraftItemStack2.count;
				}
			}
			for (int i = 0; i < GridSize; i++)
			{
				if (!array2[i].IsEmpty)
				{
					array2[i].count--;
				}
				MinecraftItemStack minecraftItemStack4 = remaining[i];
				if (minecraftItemStack4.IsEmpty)
				{
					continue;
				}
				if (array2[i].IsEmpty)
				{
					array2[i] = minecraftItemStack4.Clone();
					continue;
				}
				if (array2[i].CanStackWith(minecraftItemStack4))
				{
					array2[i].count += minecraftItemStack4.count;
					continue;
				}
				int num2 = Insert(array, minecraftItemStack4, 0, inventory.selected);
				if (num2 > 0)
				{
					MinecraftItemStack minecraftItemStack5 = minecraftItemStack4.Clone();
					minecraftItemStack5.count = num2;
					list.Add(minecraftItemStack5);
				}
			}
			Grid = array2;
			inventory.slots = array;
			inventory.carried = minecraftItemStack;
			int lastCraftCount = LastCraftCount + 1;
			LastCraftCount = lastCraftCount;
			Changed();
			foreach (MinecraftItemStack item in list)
			{
				inventory.Drop(item);
			}
		}
		while ((quickMove | dropAll) && LastCraftCount < 1024);
		return LastCraftCount > 0;
	}

	internal static int Insert(MinecraftItemStack[] slots, MinecraftItemStack stack, int mode, int selected)
	{
		if (stack == null || stack.IsEmpty)
		{
			return 0;
		}
		int num = stack.count;
		int[] array = mode switch
		{
			2 => Enumerable.Range(9, 27).Concat(Enumerable.Range(0, 9)).ToArray(), 
			1 => Enumerable.Range(0, 36).ToArray(), 
			_ => new int[2]
			{
				Mathf.Clamp(selected, 0, 8),
				40
			}.Concat(from i in Enumerable.Range(0, 36)
				where i != selected
				select i).ToArray(), 
		};
		int[] array2 = array;
		foreach (int num3 in array2)
		{
			if (num > 0 && !slots[num3].IsEmpty && slots[num3].CanStackWith(stack))
			{
				int num4 = Math.Min(num, Math.Max(0, slots[num3].MaxStack - slots[num3].count));
				slots[num3].count += num4;
				num -= num4;
			}
		}
		foreach (int item in (mode == 0) ? Enumerable.Range(0, 36) : array.Where((int i) => i < 36))
		{
			if (num > 0 && slots[item].IsEmpty)
			{
				slots[item] = stack.Clone();
				slots[item].count = Math.Min(num, stack.MaxStack);
				num -= slots[item].count;
			}
		}
		return num;
	}

	public void Close()
	{
		Ensure();
		if (inventory == null || Grid.All((MinecraftItemStack s) => s.IsEmpty))
		{
			return;
		}
		MinecraftItemStack[] grid = Grid;
		Grid = (from _ in Enumerable.Range(0, GridSize)
			select new MinecraftItemStack()).ToArray();
		MinecraftItemStack[] array = grid;
		foreach (MinecraftItemStack minecraftItemStack in array)
		{
			if (!minecraftItemStack.IsEmpty)
			{
				int num2 = inventory.Add(minecraftItemStack);
				if (num2 > 0)
				{
					MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
					minecraftItemStack2.count = num2;
					inventory.Drop(minecraftItemStack2);
				}
			}
		}
		Changed();
	}

	private static bool Usable(MinecraftItemStack stack)
	{
		if (!stack.IsEmpty && stack.damage == 0 && stack.enchantments.Count == 0)
		{
			return !stack.components.ContainsKey("minecraft:custom_name");
		}
		return false;
	}

	public bool CanCraft(Recipe recipe)
	{
		Ensure();
		if (recipe == null || !recipe.book)
		{
			return false;
		}
		inventory.EnsureSlots();
		MinecraftItemStack[] pool = inventory.slots.Take(36).Concat(Grid).Where(Usable)
			.ToArray();
		MinecraftItemStack[] selection;
		if (FitsGrid(recipe, GridWidth))
		{
			return Choose(recipe, pool, 1, GridWidth, out selection);
		}
		return false;
	}

	public Dictionary<Recipe, bool> GetCraftability()
	{
		Ensure();
		inventory.EnsureSlots();
		List<MinecraftItemStack> groups = GroupItems(inventory.slots.Take(36).Concat(Grid).Where(Usable));
		Dictionary<Recipe, bool> dictionary = new Dictionary<Recipe, bool>();
		foreach (Recipe recipe in Recipes)
		{
			dictionary[recipe] = ChooseAt(recipe, groups, 1, 0, new MinecraftItemStack[recipe.ingredients.Length], GridWidth);
		}
		return dictionary;
	}

	public bool PlaceRecipe(Recipe recipe, bool maximum = false)
	{
		Ensure();
		if (recipe == null || !recipe.book || !FitsGrid(recipe, GridWidth))
		{
			return false;
		}
		inventory.EnsureSlots();
		MinecraftItemStack[] array = Copy(inventory.slots);
		MinecraftItemStack[] selection = Grid;
		foreach (MinecraftItemStack minecraftItemStack in selection)
		{
			if (!minecraftItemStack.IsEmpty && Insert(array, minecraftItemStack, 0, inventory.selected) > 0)
			{
				return false;
			}
		}
		MinecraftItemStack[] pool = array.Take(36).Where(Usable).ToArray();
		int biggest = 0;
		int num = 1;
		int num2 = 99;
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			if (Choose(recipe, pool, num3, GridWidth, out selection))
			{
				biggest = num3;
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		if (biggest == 0)
		{
			inventory.slots = array;
			Grid = (from _ in Enumerable.Range(0, GridSize)
				select new MinecraftItemStack()).ToArray();
			Changed();
			return false;
		}
		bool flag = Matches(recipe, Grid);
		if (flag && Grid.Any((MinecraftItemStack s) => !s.IsEmpty && Math.Min(biggest, s.MaxStack) < s.count + 1))
		{
			return true;
		}
		int num4 = (maximum ? biggest : ((!flag) ? 1 : (Grid.Where((MinecraftItemStack s) => !s.IsEmpty).Min((MinecraftItemStack s) => s.count) + 1)));
		if (num4 > biggest)
		{
			return false;
		}
		if (!Choose(recipe, pool, num4, GridWidth, out var selection2))
		{
			return false;
		}
		MinecraftItemStack[] array2 = (from _ in Enumerable.Range(0, GridSize)
			select new MinecraftItemStack()).ToArray();
		for (int num5 = 0; num5 < recipe.ingredients.Length; num5++)
		{
			if (recipe.ingredients[num5].Empty)
			{
				continue;
			}
			MinecraftItemStack minecraftItemStack2 = selection2[num5];
			int num6 = num4;
			MinecraftItemStack minecraftItemStack3 = minecraftItemStack2.Clone();
			minecraftItemStack3.count = 0;
			for (int num7 = 0; num7 < 36; num7++)
			{
				if (num6 <= 0)
				{
					break;
				}
				if (Usable(array[num7]) && array[num7].CanStackWith(minecraftItemStack2))
				{
					int num8 = Math.Min(num6, array[num7].count);
					minecraftItemStack3.count += num8;
					array[num7].count -= num8;
					num6 -= num8;
				}
			}
			if (num6 > 0)
			{
				return false;
			}
			int num9 = IngredientSlot(recipe, num5, GridWidth);
			array2[num9] = minecraftItemStack3;
		}
		inventory.slots = array;
		Grid = array2;
		Changed();
		return true;
	}

	private static bool Choose(Recipe recipe, MinecraftItemStack[] pool, int amount, int width, out MinecraftItemStack[] selection)
	{
		selection = new MinecraftItemStack[recipe.ingredients.Length];
		return ChooseAt(recipe, GroupItems(pool), amount, 0, selection, width);
	}

	private static List<MinecraftItemStack> GroupItems(IEnumerable<MinecraftItemStack> pool)
	{
		List<MinecraftItemStack> list = new List<MinecraftItemStack>();
		foreach (MinecraftItemStack item in pool)
		{
			MinecraftItemStack minecraftItemStack = list.FirstOrDefault((MinecraftItemStack g) => g.CanStackWith(item));
			if (minecraftItemStack == null)
			{
				list.Add(item.Clone());
			}
			else
			{
				minecraftItemStack.count += item.count;
			}
		}
		return list;
	}

	private static bool ChooseAt(Recipe recipe, List<MinecraftItemStack> groups, int amount, int index, MinecraftItemStack[] selected, int width)
	{
		Ingredient[] ingredients = recipe.ingredients;
		if (index == ingredients.Length)
		{
			MinecraftItemStack[] array = (from _ in Enumerable.Range(0, width * width)
				select new MinecraftItemStack()).ToArray();
			for (int num = 0; num < selected.Length; num++)
			{
				if (!ingredients[num].Empty)
				{
					int num2 = IngredientSlot(recipe, num, width);
					array[num2] = selected[num].Clone();
					array[num2].count = amount;
				}
			}
			return Matches(recipe, array);
		}
		if (ingredients[index].Empty)
		{
			return ChooseAt(recipe, groups, amount, index + 1, selected, width);
		}
		foreach (MinecraftItemStack group in groups)
		{
			if (group.count >= amount && group.MaxStack >= amount && ingredients[index].Matches(group))
			{
				selected[index] = group.Clone();
				group.count -= amount;
				if (ChooseAt(recipe, groups, amount, index + 1, selected, width))
				{
					group.count += amount;
					return true;
				}
				group.count += amount;
			}
		}
		return false;
	}

	public static bool FitsGrid(Recipe recipe, int width)
	{
		if (recipe != null)
		{
			if (!recipe.shaped)
			{
				return recipe.ingredients.Length <= width * width;
			}
			if (recipe.width <= width)
			{
				return recipe.height <= width;
			}
			return false;
		}
		return false;
	}

	public static int IngredientSlot(Recipe recipe, int index, int width)
	{
		if (!recipe.shaped)
		{
			return index;
		}
		int num = (((float)recipe.width < (float)width / 2f) ? ((int)Math.Floor((float)width / 2f - (float)recipe.width / 2f)) : 0);
		int num2 = (((float)recipe.height < (float)width / 2f) ? ((int)Math.Floor((float)width / 2f - (float)recipe.height / 2f)) : 0);
		return num + index % recipe.width + (num2 + index / recipe.width) * width;
	}

	public static Recipe FindRecipe(string id)
	{
		return Catalog.FirstOrDefault((Recipe r) => r.id == MinecraftItemRegistry.NormalizeId(id));
	}

	private static void Load()
	{
		if (catalog != null)
		{
			return;
		}
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/crafting26_3");
		if (textAsset == null)
		{
			catalog = new Recipe[0];
			remainders = new Dictionary<string, string>();
			dyes = new Dictionary<string, Dye>();
			curses = new HashSet<string>();
			return;
		}
		Data data = JsonUtility.FromJson<Data>(textAsset.text);
		catalog = data.recipes;
		remainders = data.remainders.ToDictionary((Remainder r) => r.id, (Remainder r) => r.remainder);
		dyes = data.colors.ToDictionary((Dye d) => d.id);
		curses = new HashSet<string>(data.curses ?? new string[0]);
		if (!catalog.Any((Recipe r) => r.id == "minecraft:decorated_pot"))
		{
			catalog = catalog.Concat(new Recipe[1]
			{
				new Recipe
				{
					id = "minecraft:decorated_pot",
					kind = "crafting_decorated_pot",
					width = 3,
					height = 3,
					outputData = new StackTemplate
					{
						id = "minecraft:decorated_pot"
					},
					book = false
				}
			}).ToArray();
		}
		Recipe[] array = catalog;
		foreach (Recipe recipe in array)
		{
			recipe.output = ((recipe.outputData != null) ? recipe.outputData.Create((recipe.input != null && !recipe.input.Empty) ? recipe.input.items[0] : null) : new MinecraftItemStack());
			if (recipe.addMaterialCount)
			{
				recipe.output.count += recipe.minMaterial;
			}
		}
	}

	public static MinecraftItemStack CraftingRemainder(MinecraftItemStack stack)
	{
		Load();
		if (stack == null || stack.IsEmpty || !remainders.TryGetValue(stack.id, out var value))
		{
			return new MinecraftItemStack();
		}
		return new MinecraftItemStack(value);
	}

	public static bool Matches(Recipe recipe, MinecraftItemStack[] grid)
	{
		if (recipe == null || grid == null || (grid.Length != 4 && grid.Length != 9))
		{
			return false;
		}
		int num = ((grid.Length == 9) ? 3 : 2);
		if (!FitsGrid(recipe, num))
		{
			return false;
		}
		MinecraftItemStack output;
		MinecraftItemStack[] remaining;
		if (recipe.kind != "crafting_shaped" && recipe.kind != "crafting_shapeless")
		{
			return Special(recipe, grid, out output, out remaining);
		}
		if (grid.Count((MinecraftItemStack s) => s != null && !s.IsEmpty) != recipe.ingredients.Count((Ingredient i) => !i.Empty))
		{
			return false;
		}
		if (recipe.shaped)
		{
			int num2 = num;
			int num3 = -1;
			int num4 = num;
			int num5 = -1;
			for (int num6 = 0; num6 < grid.Length; num6++)
			{
				if (grid[num6] != null && !grid[num6].IsEmpty)
				{
					num2 = Math.Min(num2, num6 % num);
					num3 = Math.Max(num3, num6 % num);
					num4 = Math.Min(num4, num6 / num);
					num5 = Math.Max(num5, num6 / num);
				}
			}
			if (num3 - num2 + 1 != recipe.width || num5 - num4 + 1 != recipe.height)
			{
				return false;
			}
			for (int num7 = 0; num7 < 2; num7++)
			{
				bool flag = true;
				for (int num8 = 0; num8 < recipe.height; num8++)
				{
					for (int num9 = 0; num9 < recipe.width; num9++)
					{
						if (!recipe.ingredients[((num7 == 1) ? (recipe.width - num9 - 1) : num9) + num8 * recipe.width].Matches(grid[num2 + num9 + (num4 + num8) * num]))
						{
							flag = false;
						}
					}
				}
				if (flag)
				{
					return true;
				}
			}
			return false;
		}
		return MatchShapeless(recipe.ingredients, grid, 0, 0);
	}

	private static bool MatchShapeless(Ingredient[] ingredients, MinecraftItemStack[] grid, int index, int used)
	{
		if (index == ingredients.Length)
		{
			return true;
		}
		for (int i = 0; i < grid.Length; i++)
		{
			if ((used & (1 << i)) == 0 && ingredients[index].Matches(grid[i]) && MatchShapeless(ingredients, grid, index + 1, used | (1 << i)))
			{
				return true;
			}
		}
		return false;
	}

	public static MinecraftItemStack Assemble(Recipe recipe, MinecraftItemStack[] grid, out MinecraftItemStack[] remaining)
	{
		if (!Matches(recipe, grid))
		{
			remaining = (from _ in Enumerable.Range(0, (grid != null) ? grid.Length : 4)
				select new MinecraftItemStack()).ToArray();
			return new MinecraftItemStack();
		}
		if (recipe.kind != "crafting_shaped" && recipe.kind != "crafting_shapeless")
		{
			if (!Special(recipe, grid, out var output, out remaining))
			{
				return new MinecraftItemStack();
			}
			return output;
		}
		remaining = grid.Select(CraftingRemainder).ToArray();
		MinecraftItemStack minecraftItemStack = recipe.output.Clone();
		if (minecraftItemStack.id == "minecraft:decorated_pot" && grid.Length == 9)
		{
			minecraftItemStack.components["minecraft:pot_decorations"] = MinecraftPotDecorations.Encode(new MinecraftItemStack[4]
			{
				grid[1],
				grid[3],
				grid[5],
				grid[7]
			});
		}
		return minecraftItemStack;
	}

	private static bool Special(Recipe recipe, MinecraftItemStack[] grid, out MinecraftItemStack output, out MinecraftItemStack[] remaining)
	{
		Load();
		output = new MinecraftItemStack();
		remaining = grid.Select(CraftingRemainder).ToArray();
		int[] array = (from i in Enumerable.Range(0, grid.Length)
			where grid[i] != null && !grid[i].IsEmpty
			select i).ToArray();
		if (array.Length < 2)
		{
			return false;
		}
		try
		{
			switch (recipe.kind)
			{
			case "crafting_decorated_pot":
			{
				if (grid.Length != 9 || array.Length != 4 || array.Any((int i) => i != 1 && i != 3 && i != 5 && i != 7))
				{
					return false;
				}
				int[] array2 = array;
				foreach (int num7 in array2)
				{
					if (grid[num7].id != "minecraft:brick" && !grid[num7].id.EndsWith("_pottery_sherd", StringComparison.Ordinal))
					{
						return false;
					}
				}
				output = new MinecraftItemStack("minecraft:decorated_pot");
				output.components["minecraft:pot_decorations"] = MinecraftPotDecorations.Encode(new MinecraftItemStack[4]
				{
					grid[1],
					grid[3],
					grid[5],
					grid[7]
				});
				return true;
			}
			case "crafting_special_repairitem":
			{
				if (array.Length != 2)
				{
					return false;
				}
				MinecraftItemStack minecraftItemStack9 = grid[array[0]];
				MinecraftItemStack minecraftItemStack10 = grid[array[1]];
				if (minecraftItemStack9.id != minecraftItemStack10.id || minecraftItemStack9.count != 1 || minecraftItemStack10.count != 1 || minecraftItemStack9.MaxDamage <= 0 || minecraftItemStack10.MaxDamage <= 0)
				{
					return false;
				}
				int num23 = Math.Max(minecraftItemStack9.MaxDamage, minecraftItemStack10.MaxDamage);
				int num24 = minecraftItemStack9.MaxDamage - minecraftItemStack9.damage + minecraftItemStack10.MaxDamage - minecraftItemStack10.damage + num23 * 5 / 100;
				output = new MinecraftItemStack(minecraftItemStack9.id)
				{
					damage = Math.Max(num23 - num24, 0)
				};
				output.components["minecraft:max_damage"] = Number(num23);
				foreach (string curse in curses)
				{
					int num25 = Math.Max(minecraftItemStack9.GetEnchantment(curse), minecraftItemStack10.GetEnchantment(curse));
					if (num25 > 0)
					{
						output.enchantments[curse] = num25;
					}
				}
				return true;
			}
			case "crafting_dye":
			{
				int num5 = -1;
				List<int> list = new List<int>();
				int[] array2 = array;
				foreach (int num6 in array2)
				{
					if (Test(recipe.target, grid[num6]))
					{
						if (num5 >= 0)
						{
							return false;
						}
						num5 = num6;
					}
					else
					{
						if (!Test(recipe.dye, grid[num6]) || !dyes.TryGetValue(grid[num6].id, out var value4))
						{
							return false;
						}
						list.Add(value4.diffuse);
					}
				}
				if (num5 < 0 || list.Count == 0)
				{
					return false;
				}
				MinecraftItemStack minecraftItemStack = grid[num5];
				if (minecraftItemStack.components.TryGetValue("minecraft:dyed_color", out var value5) && MinecraftItemTintTextures.TryRgbColor(value5, out var color))
				{
					list.Insert(0, color);
				}
				output = Transmute(recipe.outputData, minecraftItemStack, 0);
				output.components["minecraft:dyed_color"] = Number(MixDyeColors(list));
				return true;
			}
			case "crafting_special_bannerduplicate":
			{
				if (array.Length != 2)
				{
					return false;
				}
				int num20 = -1;
				int num21 = -1;
				string text = null;
				int[] array2 = array;
				foreach (int num22 in array2)
				{
					MinecraftItemStack minecraftItemStack8 = grid[num22];
					if (!Test(recipe.banner, minecraftItemStack8) || !minecraftItemStack8.id.EndsWith("_banner", StringComparison.Ordinal) || (text != null && text != minecraftItemStack8.id))
					{
						return false;
					}
					text = minecraftItemStack8.id;
					switch (PatternCount(minecraftItemStack8))
					{
					default:
						return false;
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
						if (num20 >= 0)
						{
							return false;
						}
						num20 = num22;
						break;
					case 0:
						if (num21 >= 0)
						{
							return false;
						}
						num21 = num22;
						break;
					}
				}
				if (num20 < 0 || num21 < 0)
				{
					return false;
				}
				output = Transmute(recipe.outputData, grid[num20], 0);
				remaining[num20] = grid[num20].Clone();
				remaining[num20].count = 1;
				return true;
			}
			case "crafting_special_shielddecoration":
			{
				if (array.Length != 2)
				{
					return false;
				}
				MinecraftItemStack minecraftItemStack3 = null;
				MinecraftItemStack minecraftItemStack4 = null;
				int[] array2 = array;
				foreach (int num14 in array2)
				{
					MinecraftItemStack minecraftItemStack5 = grid[num14];
					if (Test(recipe.banner, minecraftItemStack5) && minecraftItemStack5.id.EndsWith("_banner", StringComparison.Ordinal))
					{
						if (minecraftItemStack3 != null)
						{
							return false;
						}
						minecraftItemStack3 = minecraftItemStack5;
						continue;
					}
					if (Test(recipe.target, minecraftItemStack5) && PatternCount(minecraftItemStack5) == 0)
					{
						if (minecraftItemStack4 != null)
						{
							return false;
						}
						minecraftItemStack4 = minecraftItemStack5;
						continue;
					}
					return false;
				}
				if (minecraftItemStack3 == null || minecraftItemStack4 == null)
				{
					return false;
				}
				output = Transmute(recipe.outputData, minecraftItemStack4, 0);
				if (minecraftItemStack3.components.TryGetValue("minecraft:banner_patterns", out var value10))
				{
					output.components["minecraft:banner_patterns"] = value10;
				}
				else
				{
					output.components.Remove("minecraft:banner_patterns");
				}
				output.components["minecraft:base_color"] = Quote(minecraftItemStack3.id.Substring(minecraftItemStack3.id.IndexOf(':') + 1).Replace("_banner", ""));
				return true;
			}
			case "crafting_special_firework_rocket":
			{
				int num17 = 0;
				int num18 = 0;
				List<string> list4 = new List<string>();
				int[] array2 = array;
				foreach (int num19 in array2)
				{
					MinecraftItemStack minecraftItemStack7 = grid[num19];
					if (Test(recipe.shell, minecraftItemStack7))
					{
						num18++;
						continue;
					}
					if (Test(recipe.fuel, minecraftItemStack7))
					{
						num17++;
						continue;
					}
					if (Test(recipe.star, minecraftItemStack7))
					{
						if (minecraftItemStack7.components.TryGetValue("minecraft:firework_explosion", out var value11))
						{
							list4.Add(value11);
						}
						continue;
					}
					return false;
				}
				if (num18 != 1 || num17 < 1 || num17 > 3)
				{
					return false;
				}
				output = recipe.outputData.Create();
				output.components["minecraft:fireworks"] = "{flight_duration:" + num17 + ",explosions:[" + string.Join(",", list4) + "]}";
				return true;
			}
			case "crafting_special_firework_star":
			{
				int num8 = 0;
				int num9 = 0;
				int num10 = 0;
				int num11 = 0;
				string value6 = "small_ball";
				List<int> list2 = new List<int>();
				int[] array2 = array;
				foreach (int num12 in array2)
				{
					MinecraftItemStack item = grid[num12];
					if (Test(recipe.twinkle, item))
					{
						num10++;
						continue;
					}
					if (Test(recipe.trail, item))
					{
						num9++;
						continue;
					}
					if (Test(recipe.fuel, item))
					{
						num8++;
						continue;
					}
					if (Test(recipe.dye, item) && dyes.TryGetValue(item.id, out var value7))
					{
						list2.Add(value7.firework);
						continue;
					}
					ShapeIngredient shapeIngredient = recipe.shapes?.FirstOrDefault((ShapeIngredient s) => Test(s.ingredient, item));
					if (shapeIngredient == null)
					{
						return false;
					}
					value6 = shapeIngredient.name;
					num11++;
				}
				if (num8 != 1 || list2.Count == 0 || num9 > 1 || num10 > 1 || num11 > 1)
				{
					return false;
				}
				output = recipe.outputData.Create();
				output.components["minecraft:firework_explosion"] = "{shape:" + Quote(value6) + ",colors:[" + string.Join(",", list2) + "],fade_colors:[],has_trail:" + ((num9 == 1) ? "true" : "false") + ",has_twinkle:" + ((num10 == 1) ? "true" : "false") + "}";
				return true;
			}
			case "crafting_special_firework_star_fade":
			{
				MinecraftItemStack minecraftItemStack2 = null;
				List<int> list3 = new List<int>();
				int[] array2 = array;
				foreach (int num13 in array2)
				{
					if (Test(recipe.target, grid[num13]))
					{
						if (minecraftItemStack2 != null)
						{
							return false;
						}
						minecraftItemStack2 = grid[num13];
					}
					else
					{
						if (!Test(recipe.dye, grid[num13]) || !dyes.TryGetValue(grid[num13].id, out var value8))
						{
							return false;
						}
						list3.Add(value8.firework);
					}
				}
				if (minecraftItemStack2 == null || list3.Count == 0)
				{
					return false;
				}
				output = Transmute(recipe.outputData, minecraftItemStack2, 0);
				Dictionary<string, string> dictionary2 = (minecraftItemStack2.components.TryGetValue("minecraft:firework_explosion", out var value9) ? MinecraftCommandDispatcher.ComponentMap(value9) : new Dictionary<string, string> { 
				{
					"shape",
					Quote("small_ball")
				} });
				dictionary2["fade_colors"] = "[" + string.Join(",", list3) + "]";
				output.components["minecraft:firework_explosion"] = Compound(dictionary2);
				return true;
			}
			case "crafting_transmute":
			{
				MinecraftItemStack minecraftItemStack6 = null;
				int num15 = 0;
				int[] array2 = array;
				foreach (int num16 in array2)
				{
					if (Test(recipe.input, grid[num16]))
					{
						if (minecraftItemStack6 != null)
						{
							return false;
						}
						minecraftItemStack6 = grid[num16];
					}
					else
					{
						if (!Test(recipe.material, grid[num16]))
						{
							return false;
						}
						num15++;
					}
				}
				if (minecraftItemStack6 == null || num15 < recipe.minMaterial || num15 > recipe.maxMaterial)
				{
					return false;
				}
				output = Transmute(recipe.outputData, minecraftItemStack6, recipe.addMaterialCount ? num15 : 0);
				return !output.IsEmpty && (output.count != 1 || !output.CanStackWith(minecraftItemStack6));
			}
			case "crafting_special_bookcloning":
			{
				int num = -1;
				int num2 = 0;
				int value = 0;
				Dictionary<string, string> dictionary = null;
				int[] array2 = array;
				foreach (int num4 in array2)
				{
					if (Test(recipe.source, grid[num4]))
					{
						if (num >= 0 || !grid[num4].components.TryGetValue("minecraft:written_book_content", out var value2))
						{
							return false;
						}
						dictionary = MinecraftCommandDispatcher.ComponentMap(value2);
						if (dictionary.TryGetValue("generation", out var value3) && !MinecraftCommandDispatcher.TrySnbtInt(value3, out value))
						{
							return false;
						}
						if (value < recipe.minGeneration || value > recipe.maxGeneration)
						{
							return false;
						}
						num = num4;
					}
					else
					{
						if (!Test(recipe.material, grid[num4]))
						{
							return false;
						}
						num2++;
					}
				}
				if (num < 0 || num2 == 0)
				{
					return false;
				}
				output = Transmute(recipe.outputData, grid[num], num2 - 1);
				dictionary["generation"] = Number(value + 1);
				output.components["minecraft:written_book_content"] = Compound(dictionary);
				remaining[num] = grid[num].Clone();
				remaining[num].count = 1;
				return true;
			}
			}
		}
		catch (MinecraftCommandException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		return false;
	}

	private static bool Test(Ingredient ingredient, MinecraftItemStack stack)
	{
		if (ingredient != null && !ingredient.Empty)
		{
			return ingredient.Matches(stack);
		}
		return false;
	}

	private static int PatternCount(MinecraftItemStack stack)
	{
		if (!stack.components.TryGetValue("minecraft:banner_patterns", out var value))
		{
			return 0;
		}
		return MinecraftBanner.ParsePatterns(value).Count;
	}

	private static MinecraftItemStack Transmute(StackTemplate template, MinecraftItemStack input, int extra)
	{
		if (template == null || input == null || input.IsEmpty)
		{
			return new MinecraftItemStack();
		}
		MinecraftItemStack minecraftItemStack = input.Clone();
		if (!string.IsNullOrEmpty(template.id))
		{
			minecraftItemStack.id = template.id;
		}
		minecraftItemStack.count = template.count + extra;
		if (template.components != null)
		{
			Component[] components = template.components;
			foreach (Component component in components)
			{
				minecraftItemStack.components[component.id] = component.value;
			}
		}
		return minecraftItemStack;
	}

	public static int MixDyeColors(IEnumerable<int> colors)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (int color in colors)
		{
			int num6 = (color >> 16) & 0xFF;
			int num7 = (color >> 8) & 0xFF;
			int num8 = color & 0xFF;
			num += num6;
			num2 += num7;
			num3 += num8;
			num4 += Math.Max(num6, Math.Max(num7, num8));
			num5++;
		}
		if (num5 == 0)
		{
			return 0;
		}
		num /= num5;
		num2 /= num5;
		num3 /= num5;
		float num9 = (float)num4 / (float)num5;
		float num10 = Math.Max(num, Math.Max(num2, num3));
		if (num10 > 0f)
		{
			num = (int)((float)num * num9 / num10);
			num2 = (int)((float)num2 * num9 / num10);
			num3 = (int)((float)num3 * num9 / num10);
		}
		return (num << 16) | (num2 << 8) | num3;
	}

	private static string Number(int value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	private static string Quote(string value)
	{
		return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n")
			.Replace("\r", "\\r") + "\"";
	}

	private static string Compound(Dictionary<string, string> fields)
	{
		return "{" + string.Join(",", fields.Select((KeyValuePair<string, string> pair) => Quote(pair.Key) + ":" + pair.Value)) + "}";
	}
}
