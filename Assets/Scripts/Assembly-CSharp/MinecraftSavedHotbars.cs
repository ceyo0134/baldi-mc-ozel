using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class MinecraftSavedHotbars
{
	[Serializable]
	private sealed class StackData
	{
		public string id;

		public int count;

		public int damage;

		public MinecraftCreativeCatalog.Component[] components;

		public MinecraftCreativeCatalog.Component[] enchantments;
	}

	[Serializable]
	private sealed class Row
	{
		public StackData[] items;
	}

	[Serializable]
	private sealed class FileData
	{
		public Row[] rows = new Row[9];
	}

	private static FileData data;

	private static string PathName => Path.Combine(Application.persistentDataPath, "minecraft_hotbars.json");

	private static void Ensure()
	{
		if (data != null)
		{
			return;
		}
		data = new FileData();
		try
		{
			if (File.Exists(PathName))
			{
				data = JsonUtility.FromJson<FileData>(File.ReadAllText(PathName)) ?? new FileData();
			}
		}
		catch (Exception)
		{
			data = new FileData();
		}
		if (data.rows == null || data.rows.Length != 9)
		{
			data.rows = new Row[9];
		}
	}

	private static StackData Encode(MinecraftItemStack stack)
	{
		return new StackData
		{
			id = stack.id,
			count = stack.count,
			damage = stack.damage,
			components = stack.components.Select((KeyValuePair<string, string> p) => new MinecraftCreativeCatalog.Component
			{
				key = p.Key,
				value = p.Value
			}).ToArray(),
			enchantments = stack.enchantments.Select((KeyValuePair<string, int> p) => new MinecraftCreativeCatalog.Component
			{
				key = p.Key,
				value = p.Value.ToString()
			}).ToArray()
		};
	}

	private static MinecraftItemStack Decode(StackData source)
	{
		if (source == null || MinecraftItemRegistry.Get(source.id) == null)
		{
			return new MinecraftItemStack();
		}
		MinecraftItemStack minecraftItemStack = new MinecraftItemStack(source.id, source.count)
		{
			damage = source.damage
		};
		MinecraftCreativeCatalog.Component[] array = source.components ?? new MinecraftCreativeCatalog.Component[0];
		foreach (MinecraftCreativeCatalog.Component component in array)
		{
			minecraftItemStack.components[component.key] = component.value;
		}
		array = source.enchantments ?? new MinecraftCreativeCatalog.Component[0];
		foreach (MinecraftCreativeCatalog.Component component2 in array)
		{
			if (int.TryParse(component2.value, out var result))
			{
				minecraftItemStack.enchantments[component2.key] = result;
			}
		}
		return minecraftItemStack;
	}

	public static void Save(int row, MinecraftInventory inventory)
	{
		Ensure();
		if (row >= 0 && row < 9)
		{
			data.rows[row] = new Row
			{
				items = (from i in Enumerable.Range(0, 9)
					select Encode(inventory.GetSlot(i))).ToArray()
			};
			Directory.CreateDirectory(Application.persistentDataPath);
			File.WriteAllText(PathName, JsonUtility.ToJson(data));
		}
	}

	public static void Load(int row, MinecraftInventory inventory)
	{
		Ensure();
		if (row >= 0 && row < 9)
		{
			StackData[] array = data.rows[row]?.items;
			for (int i = 0; i < 9; i++)
			{
				inventory.SetSlotFromCommand(i, (array != null && i < array.Length) ? Decode(array[i]) : new MinecraftItemStack());
			}
		}
	}

	public static List<MinecraftItemStack> Display()
	{
		Ensure();
		List<MinecraftItemStack> list = new List<MinecraftItemStack>();
		for (int i = 0; i < 9; i++)
		{
			StackData[] array = data.rows[i]?.items;
			bool flag = array?.All((StackData s) => s == null || s.count == 0 || s.id == "minecraft:air") ?? true;
			for (int num = 0; num < 9; num++)
			{
				MinecraftItemStack minecraftItemStack = (flag ? new MinecraftItemStack() : ((num < array.Length) ? Decode(array[num]) : new MinecraftItemStack()));
				if (flag && num == i)
				{
					minecraftItemStack = new MinecraftItemStack("paper");
					minecraftItemStack.components["minecraft:creative_slot_lock"] = "{}";
					minecraftItemStack.components["minecraft:item_name"] = "\"Save hotbar with C + " + (i + 1) + "\"";
				}
				list.Add(minecraftItemStack);
			}
		}
		return list;
	}
}
