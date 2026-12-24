using System;
using System.Collections.Generic;

[Serializable]
public sealed class MinecraftItemStack
{
	public string id = "minecraft:air";

	public int count;

	public int damage;

	public Dictionary<string, int> enchantments = new Dictionary<string, int>();

	public Dictionary<string, string> components = new Dictionary<string, string>();

	public bool IsEmpty
	{
		get
		{
			if (count > 0 && !string.IsNullOrEmpty(id))
			{
				return id == "minecraft:air";
			}
			return true;
		}
	}

	public MinecraftItemDefinition Definition => MinecraftItemRegistry.Get(id);

	public int MaxStack
	{
		get
		{
			if (components != null && components.TryGetValue("minecraft:max_stack_size", out var value) && int.TryParse(value, out var result))
			{
				return Math.Max(1, Math.Min(99, result));
			}
			if (Definition == null)
			{
				return 64;
			}
			return Definition.maxStack;
		}
	}

	public int MaxDamage
	{
		get
		{
			if (components != null && components.TryGetValue("minecraft:max_damage", out var value) && int.TryParse(value, out var result))
			{
				return Math.Max(1, result);
			}
			if (Definition == null)
			{
				return 0;
			}
			return Definition.maxDamage;
		}
	}

	public bool Unbreakable
	{
		get
		{
			if (components != null)
			{
				return components.ContainsKey("minecraft:unbreakable");
			}
			return false;
		}
	}

	public string DisplayName
	{
		get
		{
			if (components != null && (components.TryGetValue("minecraft:custom_name", out var value) || components.TryGetValue("minecraft:item_name", out value)))
			{
				try
				{
					return MinecraftCommandDispatcher.TextComponent(value);
				}
				catch (Exception)
				{
					return value.Trim('"', '\'');
				}
			}
			string text = MinecraftCreativeCatalog.VariantName(this);
			if (text != null)
			{
				return text;
			}
			MinecraftItemDefinition definition = Definition;
			if (definition == null)
			{
				return id;
			}
			return definition.displayName;
		}
	}

	public MinecraftItemStack()
	{
	}

	public MinecraftItemStack(string itemId, int amount = 1)
	{
		id = MinecraftItemRegistry.NormalizeId(itemId);
		count = Math.Max(0, amount);
	}

	public int GetEnchantment(string key)
	{
		if (enchantments == null)
		{
			return 0;
		}
		if (!enchantments.TryGetValue(MinecraftItemRegistry.NormalizeId(key), out var value) && !enchantments.TryGetValue(key, out value))
		{
			return 0;
		}
		return value;
	}

	public MinecraftItemStack Clone()
	{
		return new MinecraftItemStack(id, count)
		{
			damage = damage,
			enchantments = ((enchantments == null) ? new Dictionary<string, int>() : new Dictionary<string, int>(enchantments)),
			components = ((components == null) ? new Dictionary<string, string>() : new Dictionary<string, string>(components))
		};
	}

	public bool CanStackWith(MinecraftItemStack other)
	{
		if (other == null || IsEmpty || other.IsEmpty || id != other.id || damage != other.damage)
		{
			return false;
		}
		MinecraftBlockCatalog.NormalizeSchoolTile(this);
		MinecraftBlockCatalog.NormalizeSchoolTile(other);
		if (Same(enchantments, other.enchantments))
		{
			return Same(components, other.components);
		}
		return false;
	}

	private static bool Same<T>(Dictionary<string, T> a, Dictionary<string, T> b)
	{
		int num = a?.Count ?? 0;
		int num2 = b?.Count ?? 0;
		if (num != num2)
		{
			return false;
		}
		if (num == 0)
		{
			return true;
		}
		foreach (KeyValuePair<string, T> item in a)
		{
			if (!b.TryGetValue(item.Key, out var value) || !EqualityComparer<T>.Default.Equals(item.Value, value))
			{
				return false;
			}
		}
		return true;
	}
}
