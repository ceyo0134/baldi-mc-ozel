using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

public static class MinecraftItemTintTextures
{
	[Serializable]
	private sealed class Layer
	{
		public string texture;

		public string tint;

		public int color;
	}

	[Serializable]
	private sealed class Model
	{
		public string id;

		public Layer[] layers;
	}

	[Serializable]
	private sealed class Effect
	{
		public string id;

		public int color;
	}

	[Serializable]
	private sealed class Pattern
	{
		public string id;

		public string texture;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Model[] models;

		public Effect[] effects;

		public Pattern[] patterns;
	}

	private static readonly Dictionary<string, Model> models = new Dictionary<string, Model>();

	private static readonly Dictionary<string, int> effects = new Dictionary<string, int>();

	private static readonly Dictionary<string, string> patterns = new Dictionary<string, string>();

	private static readonly Dictionary<string, Texture2D> originals = new Dictionary<string, Texture2D>();

	private static readonly Dictionary<string, Texture2D> composites = new Dictionary<string, Texture2D>();

	private static readonly Dictionary<Texture2D, Material> shieldMaterials = new Dictionary<Texture2D, Material>();

	private static bool loaded;

	public const int DefaultPotionColor = 3694022;

	public const int DefaultLeatherColor = 10511680;

	public static int EffectCount
	{
		get
		{
			Load();
			return effects.Count;
		}
	}

	public static int PatternCount
	{
		get
		{
			Load();
			return patterns.Count;
		}
	}

	public static int ModelCount
	{
		get
		{
			Load();
			return models.Count;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetIconSession()
	{
		foreach (Material value in shieldMaterials.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		shieldMaterials.Clear();
	}

	private static void Load()
	{
		if (!loaded)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftItemTints/catalog");
			if (textAsset == null)
			{
				throw new InvalidOperationException("Source item tint catalog is missing");
			}
			Catalog catalog = JsonUtility.FromJson<Catalog>(textAsset.text);
			Model[] array = catalog.models;
			foreach (Model model in array)
			{
				models[model.id] = model;
			}
			Effect[] array2 = catalog.effects;
			foreach (Effect effect in array2)
			{
				effects[effect.id] = effect.color;
			}
			Pattern[] array3 = catalog.patterns;
			foreach (Pattern pattern in array3)
			{
				patterns[pattern.id] = pattern.texture;
			}
			loaded = true;
		}
	}

	private static string Value(MinecraftItemStack stack, string key)
	{
		if (stack == null || stack.components == null || !stack.components.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static string AppearanceKey(MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			return "";
		}
		string[] array = ((!(stack.id == "minecraft:shield")) ? ((!IsPotion(stack.id)) ? ((!stack.id.StartsWith("minecraft:leather_", StringComparison.Ordinal) && !(stack.id == "minecraft:wolf_armor")) ? null : new string[1] { "minecraft:dyed_color" }) : new string[1] { "minecraft:potion_contents" }) : new string[2] { "minecraft:base_color", "minecraft:banner_patterns" });
		if (array == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = Value(stack, text);
			if (text2 != null)
			{
				stringBuilder.Append('|').Append(text).Append('=')
					.Append(text2.Length)
					.Append(':')
					.Append(text2);
			}
		}
		return stringBuilder.ToString();
	}

	private static bool IsPotion(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:tipped_arrow";
		case "minecraft:potion":
		case "minecraft:splash_potion":
		case "minecraft:lingering_potion":
			return true;
		}
	}

	private static int Number(string text, int fallback)
	{
		if (text == null || !int.TryParse(text.Trim().TrimEnd('b', 'B', 's', 'S', 'l', 'L'), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return fallback;
		}
		return result;
	}

	public static bool TryRgbColor(string raw, out int color)
	{
		color = 0;
		if (string.IsNullOrWhiteSpace(raw))
		{
			return false;
		}
		raw = raw.Trim();
		if (int.TryParse(raw.TrimEnd('b', 'B', 's', 'S', 'l', 'L'), NumberStyles.Integer, CultureInfo.InvariantCulture, out color))
		{
			color &= 16777215;
			return true;
		}
		if (raw.Length < 2 || raw[0] != '[' || raw[raw.Length - 1] != ']')
		{
			return false;
		}
		List<string> list = MinecraftCommandReader.SplitTopLevel(raw.Substring(1, raw.Length - 2), ',');
		int num = 0;
		foreach (string item in list)
		{
			if (num >= 3 || !float.TryParse(item.Trim().TrimEnd('f', 'F', 'd', 'D'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return false;
			}
			double num2 = Math.Floor(result * 255f);
			int num3 = ((!double.IsNaN(num2)) ? ((num2 >= 2147483647.0) ? int.MaxValue : ((num2 <= -2147483648.0) ? int.MinValue : ((int)num2))) : 0);
			color |= (num3 & 0xFF) << 16 - num * 8;
			num++;
		}
		return num == 3;
	}

	public static int DyedColor(MinecraftItemStack stack, int fallback = 10511680)
	{
		if (!TryRgbColor(Value(stack, "minecraft:dyed_color"), out var color))
		{
			return fallback & 0xFFFFFF;
		}
		return color;
	}

	public static Color ColorOf(int rgb)
	{
		return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, byte.MaxValue);
	}

	public static int PotionColor(MinecraftItemStack stack, int fallback = 3694022)
	{
		Load();
		string text = Value(stack, "minecraft:potion_contents");
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback & 0xFFFFFF;
		}
		Dictionary<string, string> dictionary = MinecraftItemUse.PotionContents(text);
		if (dictionary.TryGetValue("custom_color", out var value))
		{
			return Number(value, fallback) & 0xFFFFFF;
		}
		int red = 0;
		int green = 0;
		int blue = 0;
		int weight = 0;
		if (dictionary.TryGetValue("potion", out var value2))
		{
			MinecraftItemUse.Potion potion = MinecraftItemUse.FindPotion(MinecraftCommandDispatcher.SnbtString(value2));
			if (potion != null)
			{
				MinecraftItemUse.PotionEffect[] array = potion.effects;
				foreach (MinecraftItemUse.PotionEffect potionEffect in array)
				{
					Accumulate(potionEffect.id, potionEffect.amplifier, ref red, ref green, ref blue, ref weight);
				}
			}
		}
		if (dictionary.TryGetValue("custom_effects", out var value3))
		{
			value3 = value3.Trim();
			if (value3.Length >= 2 && value3[0] == '[' && value3[value3.Length - 1] == ']')
			{
				foreach (string item in MinecraftCommandReader.SplitTopLevel(value3.Substring(1, value3.Length - 2), ','))
				{
					if (string.IsNullOrWhiteSpace(item))
					{
						continue;
					}
					Dictionary<string, string> dictionary2 = MinecraftCommandDispatcher.ComponentMap(item);
					if (!dictionary2.TryGetValue("id", out var value4))
					{
						continue;
					}
					if (dictionary2.TryGetValue("show_particles", out var value5))
					{
						switch (value5)
						{
						case "false":
						case "0b":
						case "0":
							continue;
						}
					}
					string value6;
					int value7 = (dictionary2.TryGetValue("amplifier", out value6) ? Number(value6, 0) : 0);
					Accumulate(MinecraftCommandDispatcher.SnbtString(value4), Mathf.Clamp(value7, 0, 255), ref red, ref green, ref blue, ref weight);
				}
			}
		}
		if (weight != 0)
		{
			return (red / weight << 16) | (green / weight << 8) | (blue / weight);
		}
		return fallback & 0xFFFFFF;
	}

	private static void Accumulate(string id, int amplifier, ref int red, ref int green, ref int blue, ref int weight)
	{
		if (effects.TryGetValue(MinecraftItemRegistry.NormalizeId(id), out var value))
		{
			int num = amplifier + 1;
			red += num * ((value >> 16) & 0xFF);
			green += num * ((value >> 8) & 0xFF);
			blue += num * (value & 0xFF);
			weight += num;
		}
	}

	private static Texture2D Original(string name)
	{
		if (originals.TryGetValue(name, out var value) && value != null)
		{
			return value;
		}
		TextAsset textAsset = MinecraftGuiAssets.Load<TextAsset>("MinecraftItemTints/Textures/" + name);
		if (textAsset == null)
		{
			throw new InvalidOperationException("Missing source item layer " + name);
		}
		value = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false)
		{
			name = "26.3 item layer " + name,
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp,
			hideFlags = HideFlags.HideAndDontSave
		};
		value.LoadImage(textAsset.bytes);
		originals[name] = value;
		return value;
	}

	private static Texture2D Result(string key, int width, int height, Color[] pixels)
	{
		Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false)
		{
			name = "26.3 item " + key,
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp,
			hideFlags = HideFlags.HideAndDontSave
		};
		texture2D.SetPixels(pixels);
		texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		composites[key] = texture2D;
		return texture2D;
	}

	private static void Overlay(Color[] destination, Color[] source, Color tint)
	{
		if (source.Length != destination.Length)
		{
			throw new InvalidOperationException("Source item layer size mismatch");
		}
		for (int i = 0; i < source.Length; i++)
		{
			Color color = source[i] * tint;
			Color color2 = destination[i];
			float num = color.a + color2.a * (1f - color.a);
			destination[i] = ((num <= 0f) ? Color.clear : new Color((color.r * color.a + color2.r * color2.a * (1f - color.a)) / num, (color.g * color.a + color2.g * color2.a * (1f - color.a)) / num, (color.b * color.a + color2.b * color2.a * (1f - color.a)) / num, num));
		}
	}

	public static Texture2D Texture(MinecraftItemStack stack, string modelId = null)
	{
		if (stack == null || stack.IsEmpty)
		{
			return null;
		}
		bool flag = stack.id == "minecraft:wolf_armor";
		if (!IsPotion(stack.id) && !stack.id.StartsWith("minecraft:leather_", StringComparison.Ordinal) && !flag)
		{
			return null;
		}
		Load();
		string text = (flag ? ("item/wolf_armor" + ((Value(stack, "minecraft:dyed_color") != null) ? "_dyed" : "")) : (string.IsNullOrEmpty(modelId) ? ("item/" + stack.id.Replace("minecraft:", "")) : modelId.Replace("minecraft:", "")));
		if (!models.TryGetValue(text, out var value))
		{
			return null;
		}
		string key = text + AppearanceKey(stack);
		if (composites.TryGetValue(key, out var value2) && value2 != null)
		{
			return value2;
		}
		Texture2D texture2D = Original(value.layers[0].texture);
		Color[] array = new Color[texture2D.width * texture2D.height];
		Layer[] layers = value.layers;
		foreach (Layer layer in layers)
		{
			int rgb = ((layer.tint == "potion") ? PotionColor(stack, layer.color) : ((layer.tint == "dye") ? DyedColor(stack, layer.color) : layer.color));
			Overlay(array, Original(layer.texture).GetPixels(), ColorOf(rgb));
		}
		return Result(key, texture2D.width, texture2D.height, array);
	}

	private static bool ShieldLayers(MinecraftItemStack stack, out string baseColor, out List<MinecraftBanner.Layer> layers)
	{
		string text = Value(stack, "minecraft:banner_patterns");
		layers = ((text == null) ? new List<MinecraftBanner.Layer>() : MinecraftBanner.ParsePatterns(text));
		string text2 = Value(stack, "minecraft:base_color");
		baseColor = ((text2 != null) ? MinecraftBanner.ParseColor(text2) : "white");
		if (text2 == null)
		{
			return layers.Count > 0;
		}
		return true;
	}

	public static Texture2D ShieldTexture(MinecraftItemStack stack)
	{
		if (stack == null || stack.id != "minecraft:shield")
		{
			return MinecraftSpecialItemModels.ShieldTexture;
		}
		string key = "shield" + AppearanceKey(stack);
		if (composites.TryGetValue(key, out var value) && value != null)
		{
			return value;
		}
		if (!ShieldLayers(stack, out var baseColor, out var layers))
		{
			return composites[key] = MinecraftSpecialItemModels.ShieldTexture;
		}
		Load();
		Texture2D texture2D = Original("entity_shield_shield_base");
		Color[] pixels = texture2D.GetPixels();
		Overlay(pixels, Original("entity_shield_base").GetPixels(), MinecraftBanner.DyeColor(baseColor));
		for (int i = 0; i < Math.Min(16, layers.Count); i++)
		{
			Overlay(pixels, Original(patterns[layers[i].pattern]).GetPixels(), MinecraftBanner.DyeColor(layers[i].color));
		}
		return Result(key, texture2D.width, texture2D.height, pixels);
	}

	public static bool HasIcon(MinecraftItemStack stack)
	{
		if (stack != null)
		{
			if (!(stack.id == "minecraft:shield") && !IsPotion(stack.id) && !stack.id.StartsWith("minecraft:leather_", StringComparison.Ordinal))
			{
				return stack.id == "minecraft:wolf_armor";
			}
			return true;
		}
		return false;
	}

	public static bool PrepareIcon(MinecraftItemStack stack)
	{
		if (!HasIcon(stack))
		{
			return true;
		}
		Load();
		bool flag = true;
		if (stack.id == "minecraft:shield")
		{
			if (!ShieldLayers(stack, out var _, out var layers))
			{
				return MinecraftSpecialItemModels.PrepareShieldIcon();
			}
			flag = MinecraftGuiAssets.Prepare<TextAsset>("MinecraftItemTints/Textures/entity_shield_shield_base");
			flag = MinecraftGuiAssets.Prepare<TextAsset>("MinecraftItemTints/Textures/entity_shield_base") && flag;
			for (int i = 0; i < Math.Min(16, layers.Count); i++)
			{
				flag = MinecraftGuiAssets.Prepare<TextAsset>("MinecraftItemTints/Textures/" + patterns[layers[i].pattern]) && flag;
			}
			return flag;
		}
		string key = "item/" + stack.id.Replace("minecraft:", "") + ((stack.id == "minecraft:wolf_armor" && Value(stack, "minecraft:dyed_color") != null) ? "_dyed" : "");
		if (models.TryGetValue(key, out var value))
		{
			Layer[] layers2 = value.layers;
			foreach (Layer layer in layers2)
			{
				flag = MinecraftGuiAssets.Prepare<TextAsset>("MinecraftItemTints/Textures/" + layer.texture) && flag;
			}
		}
		return flag;
	}

	public static Texture Icon(MinecraftItemStack stack, int pixels = 0)
	{
		if (stack == null || stack.IsEmpty)
		{
			return null;
		}
		if (!(stack.id == "minecraft:shield"))
		{
			return Texture(stack);
		}
		return ShieldIcon(stack, pixels);
	}

	public static Texture ShieldIcon(MinecraftItemStack stack, int pixels = 0)
	{
		string key = "shield|" + AppearanceKey(stack);
		if (MinecraftGuiIconRenderer.TryGet(key, out var icon, pixels))
		{
			return icon;
		}
		Texture2D texture2D = ShieldTexture(stack);
		if (texture2D == null)
		{
			return null;
		}
		if (!shieldMaterials.TryGetValue(texture2D, out var value))
		{
			value = new Material(Resources.Load<Shader>("MinecraftGuiShield"))
			{
				mainTexture = texture2D,
				hideFlags = HideFlags.HideAndDontSave
			};
			shieldMaterials[texture2D] = value;
		}
		Matrix4x4 pose = Matrix4x4.TRS(new Vector3(2f, 3f, 0f) / 16f, Quaternion.AngleAxis(15f, Vector3.right) * Quaternion.AngleAxis(-25f, Vector3.up) * Quaternion.AngleAxis(-5f, Vector3.forward), Vector3.one * 0.65f) * Matrix4x4.Translate(-Vector3.one * 0.5f);
		return MinecraftGuiIconRenderer.Render(key, MinecraftSpecialItemModels.ShieldGuiMesh, new Material[1] { value }, pose, javaView: true, pixels);
	}
}
