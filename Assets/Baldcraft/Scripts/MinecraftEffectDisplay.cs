using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftEffectDisplay
{
	[Serializable]
	private sealed class Definition
	{
		public string id;

		public string name;

		public string category;

		public int color;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Definition[] effects;

		public string infinite;

		public string[] levels;
	}

	private static Catalog catalog;

	private static readonly Dictionary<string, Definition> definitions = new Dictionary<string, Definition>();

	private static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();

	private static readonly List<MinecraftPlayerEffects.Effect> sorted = new List<MinecraftPlayerEffects.Effect>();

	private static void Load()
	{
		if (catalog == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEffects/catalog");
			catalog = ((textAsset != null) ? JsonUtility.FromJson<Catalog>(textAsset.text) : new Catalog
			{
				effects = Array.Empty<Definition>(),
				infinite = "∞",
				levels = Array.Empty<string>()
			});
			Definition[] effects = catalog.effects;
			foreach (Definition definition in effects)
			{
				definitions[definition.id] = definition;
			}
		}
	}

	private static Definition DefinitionFor(string id)
	{
		Load();
		if (!definitions.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	private static Texture2D Texture(string id)
	{
		if (!textures.TryGetValue(id, out var value) || value == null)
		{
			value = Resources.Load<Texture2D>("MinecraftEffects/" + id);
			if (value != null)
			{
				value.filterMode = FilterMode.Point;
				value.wrapMode = TextureWrapMode.Clamp;
			}
			textures[id] = value;
		}
		return value;
	}

	private static int Compare(MinecraftPlayerEffects.Effect a, MinecraftPlayerEffects.Effect b)
	{
		int num = a.ambient.CompareTo(b.ambient);
		if (num != 0)
		{
			return num;
		}
		if ((a.duration <= 32147 || b.duration <= 32147) && (!a.ambient || !b.ambient))
		{
			num = (a.duration == -1).CompareTo(b.duration == -1);
			if (num != 0)
			{
				return num;
			}
			num = a.duration.CompareTo(b.duration);
			if (num != 0)
			{
				return num;
			}
		}
		return (DefinitionFor(a.id)?.color ?? 0).CompareTo(DefinitionFor(b.id)?.color ?? 0);
	}

	private static void Sort(MinecraftPlayerEffects effects)
	{
		Load();
		sorted.Clear();
		if (effects != null)
		{
			foreach (MinecraftPlayerEffects.Effect entry in effects.Entries)
			{
				if (entry != null && entry.duration != 0)
				{
					sorted.Add(entry);
				}
			}
		}
		sorted.Sort(Compare);
	}

	public static string Name(MinecraftPlayerEffects.Effect effect)
	{
		string text = DefinitionFor(effect.id)?.name ?? effect.id;
		if (effect.amplifier >= 1 && effect.amplifier <= 9 && effect.amplifier < catalog.levels.Length)
		{
			text = text + " " + catalog.levels[effect.amplifier];
		}
		return text;
	}

	public static string Duration(MinecraftPlayerEffects.Effect effect)
	{
		Load();
		if (effect.duration == -1)
		{
			return catalog.infinite;
		}
		int num = Math.Max(0, effect.duration) / 20;
		if (num < 3600)
		{
			return (num / 60).ToString("00") + ":" + (num % 60).ToString("00");
		}
		return (num / 3600).ToString("00") + ":" + (num / 60 % 60).ToString("00") + ":" + (num % 60).ToString("00");
	}

	private static void Sprite(string name, Rect bounds, float alpha = 1f)
	{
		Texture2D texture2D = Texture(name);
		if (!(texture2D == null))
		{
			Color color = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, alpha);
			GUI.DrawTexture(bounds, texture2D);
			GUI.color = color;
		}
	}

	public static void DrawHud(MinecraftPlayerEffects effects)
	{
		if (effects == null || effects.Entries.Count == 0 || Event.current.type != EventType.Repaint)
		{
			return;
		}
		Sort(effects);
		Matrix4x4 matrix = GUI.matrix;
		Color color = GUI.color;
		int depth = GUI.depth;
		try
		{
			int num = MinecraftDeathScreen.GuiScale(Screen.width, Screen.height);
			float num2 = Mathf.Ceil((float)Screen.width / (float)num);
			GUI.matrix = Matrix4x4.Scale(Vector3.one * num);
			GUI.depth = -20;
			GUI.color = Color.white;
			int num3 = 0;
			int num4 = 0;
			for (int num5 = sorted.Count - 1; num5 >= 0; num5--)
			{
				MinecraftPlayerEffects.Effect effect = sorted[num5];
				if (effect.showIcon)
				{
					bool flag = DefinitionFor(effect.id)?.category == "beneficial";
					float num6 = num2 - (float)(25 * ((!flag) ? (++num4) : (++num3)));
					float num7 = (flag ? 1 : 27);
					Sprite(effect.ambient ? "hud_ambient" : "hud", new Rect(num6, num7, 24f, 24f));
					float alpha = 1f;
					if (!effect.ambient && effect.duration != -1 && effect.duration <= 200)
					{
						int num8 = 10 - effect.duration / 20;
						alpha = Mathf.Clamp01(Mathf.Clamp((float)effect.duration / 100f, 0f, 0.5f) + Mathf.Cos((float)effect.duration * Mathf.PI / 5f) * Mathf.Clamp((float)num8 / 40f, 0f, 0.25f));
					}
					Sprite(effect.id, new Rect(num6 + 3f, num7 + 3f, 18f, 18f), alpha);
				}
			}
		}
		finally
		{
			GUI.matrix = matrix;
			GUI.color = color;
			GUI.depth = depth;
		}
	}

	public static bool CanShowInventory(Rect menu, float scale)
	{
		return (float)Screen.width / scale - (menu.xMax / scale + 2f) >= 32f;
	}

	public static string DrawInventory(MinecraftPlayerEffects effects, Rect menu, float scale)
	{
		if (effects == null || effects.Entries.Count == 0 || !CanShowInventory(menu, scale))
		{
			return null;
		}
		Sort(effects);
		if (sorted.Count == 0)
		{
			return null;
		}
		Matrix4x4 matrix = GUI.matrix;
		Color color = GUI.color;
		string result = null;
		try
		{
			GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
			GUI.color = Color.white;
			float num = menu.xMax / scale + 2f;
			float num2 = menu.y / scale;
			float num3 = (float)Screen.width / scale - num;
			float a = ((num3 >= 120f) ? (num3 - 7f) : 32f);
			int num4 = ((sorted.Count > 5) ? (132 / (sorted.Count - 1)) : 33);
			Vector2 mousePosition = Event.current.mousePosition;
			foreach (MinecraftPlayerEffects.Effect item in sorted)
			{
				string text = Name(item);
				string text2 = Duration(item);
				float num5 = MinecraftGuiFont.Width(text);
				float num6 = Mathf.Min(a, 39f + Mathf.Max(num5, MinecraftGuiFont.Width(text2)));
				float num7 = num6 - 39f;
				MinecraftGuiWidgets.NineSlice(Texture(item.ambient ? "inventory_ambient" : "inventory"), new Rect(num, num2, num6, 32f), 4);
				Sprite(item.id, new Rect(num + 7f, num2 + 7f, 18f, 18f));
				bool flag = num7 <= 0f || num5 > num7;
				if (num7 > 0f)
				{
					string text3 = text;
					if (flag)
					{
						while (text3.Length > 0 && MinecraftGuiFont.Width(text3 + "...") > num7)
						{
							text3 = text3.Substring(0, text3.Length - 1);
						}
						text3 += "...";
					}
					MinecraftGuiFont.Draw(text3, num + 32f, num2 + 7f, 1f, Color.white);
					MinecraftGuiFont.Draw(text2, num + 32f, num2 + 16f, 1f, new Color32(128, 128, 128, byte.MaxValue));
				}
				if (flag && new Rect(num, num2, num6, num4).Contains(mousePosition))
				{
					result = text + "\n" + text2;
				}
				num2 += (float)num4;
			}
			return result;
		}
		finally
		{
			GUI.matrix = matrix;
			GUI.color = color;
		}
	}
}
