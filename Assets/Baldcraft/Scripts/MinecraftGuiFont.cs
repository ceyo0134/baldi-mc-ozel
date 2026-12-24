using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class MinecraftGuiFont
{
	[Serializable]
	private sealed class FontData
	{
		public Provider[] providers;
	}

	[Serializable]
	private sealed class Provider
	{
		public string texture;

		public string chars;

		public int columns;

		public int rows;

		public int height;

		public int ascent;

		public float width;

		public int[] advances;

		[NonSerialized]
		public Texture2D image;
	}

	private struct Glyph
	{
		public Provider provider;

		public int index;
	}

	public struct BitmapGlyph
	{
		public Texture2D texture;

		public Rect uv;

		public float width;

		public float height;

		public float ascent;

		public float advance;
	}

	private struct FormatState
	{
		public string color;

		public bool bold;

		public bool italic;

		public bool underlined;

		public bool strikethrough;

		public bool obfuscated;

		public string Codes => color + (bold ? "§l" : "") + (italic ? "§o" : "") + (underlined ? "§n" : "") + (strikethrough ? "§m" : "") + (obfuscated ? "§k" : "");
	}

	private static readonly Dictionary<char, Glyph> glyphs = new Dictionary<char, Glyph>();

	private static bool loaded;

	public const float LineHeight = 9f;

	private static void Load()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftUI/font");
		if (textAsset == null)
		{
			return;
		}
		Provider[] providers = JsonUtility.FromJson<FontData>(textAsset.text).providers;
		foreach (Provider provider in providers)
		{
			provider.image = Resources.Load<Texture2D>("MinecraftUI/" + provider.texture);
			if (provider.image != null)
			{
				provider.image.filterMode = FilterMode.Point;
			}
			for (int j = 0; j < provider.chars.Length; j++)
			{
				if (provider.chars[j] != 0 && provider.chars[j] != '\uffff' && !glyphs.ContainsKey(provider.chars[j]))
				{
					glyphs.Add(provider.chars[j], new Glyph
					{
						provider = provider,
						index = j
					});
				}
			}
		}
	}

	private static Glyph Find(char c)
	{
		Load();
		if (glyphs.TryGetValue(c, out var value))
		{
			return value;
		}
		glyphs.TryGetValue('?', out value);
		return value;
	}

	public static BitmapGlyph GetBitmapGlyph(char character)
	{
		Glyph glyph = Find(character);
		Provider provider = glyph.provider;
		BitmapGlyph result;
		if (provider == null)
		{
			result = default(BitmapGlyph);
			result.advance = ((character == ' ') ? 4 : 6);
			return result;
		}
		result = default(BitmapGlyph);
		result.texture = provider.image;
		result.width = provider.width;
		result.height = provider.height;
		result.ascent = provider.ascent;
		result.advance = ((character == ' ') ? 4 : provider.advances[glyph.index]);
		result.uv = new Rect((float)(glyph.index % provider.columns) / (float)provider.columns, 1f - (float)(glyph.index / provider.columns + 1) / (float)provider.rows, 1f / (float)provider.columns, 1f / (float)provider.rows);
		return result;
	}

	public static Color BitmapColor(char code, Color fallback)
	{
		return Format(code, fallback);
	}

	private static bool ReadFormat(string text, ref int i, ref FormatState state)
	{
		if (text[i] != '§' || i + 1 >= text.Length)
		{
			return false;
		}
		char c = char.ToLowerInvariant(text[++i]);
		if (c == '#' && i + 6 < text.Length && uint.TryParse(text.Substring(i + 1, 6), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var _))
		{
			state = default(FormatState);
			state.color = "§#" + text.Substring(i + 1, 6);
			i += 6;
		}
		else if (c == 'r')
		{
			state = default(FormatState);
		}
		else if ("0123456789abcdef".IndexOf(c) >= 0)
		{
			state = default(FormatState);
			state.color = "§" + c;
		}
		else
		{
			switch (c)
			{
			case 'l':
				state.bold = true;
				break;
			case 'o':
				state.italic = true;
				break;
			case 'n':
				state.underlined = true;
				break;
			case 'm':
				state.strikethrough = true;
				break;
			case 'k':
				state.obfuscated = true;
				break;
			}
		}
		return true;
	}

	public static float Width(string text, float scale = 1f)
	{
		if (text == null)
		{
			return 0f;
		}
		float num = 0f;
		float a = 0f;
		FormatState state = default(FormatState);
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (!ReadFormat(text, ref i, ref state))
			{
				if (c == '\n')
				{
					a = Mathf.Max(a, num);
					num = 0f;
				}
				else
				{
					Glyph glyph = Find(c);
					num += (float)(((c == ' ') ? 4 : ((glyph.provider != null) ? glyph.provider.advances[glyph.index] : 6)) + (state.bold ? 1 : 0));
				}
			}
		}
		return Mathf.Max(a, num) * scale;
	}

	public static IEnumerable<string> Wrap(string text, float width)
	{
		if (string.IsNullOrEmpty(text))
		{
			yield break;
		}
		string prefix = "";
		int start = 0;
		while (start < text.Length)
		{
			FormatState state = default(FormatState);
			for (int i = 0; i < prefix.Length; i++)
			{
				ReadFormat(prefix, ref i, ref state);
			}
			float num = 0f;
			int end = start;
			int num2 = -1;
			bool newline = false;
			for (int j = start; j < text.Length; j++)
			{
				int num3 = j;
				if (ReadFormat(text, ref j, ref state))
				{
					end = j + 1;
					continue;
				}
				char c = text[j];
				if (c == '\n')
				{
					end = j;
					newline = true;
					break;
				}
				Glyph glyph = Find(c);
				float num4 = ((c == ' ') ? 4 : ((glyph.provider != null) ? glyph.provider.advances[glyph.index] : 6)) + (state.bold ? 1 : 0);
				if (num + num4 > width && num > 0f)
				{
					end = ((num2 >= start) ? num2 : num3);
					break;
				}
				if (c == ' ')
				{
					num2 = j;
				}
				num += num4;
				end = j + 1;
			}
			if (end <= start && !newline)
			{
				end = start + 1;
			}
			yield return prefix + text.Substring(start, end - start);
			FormatState state2 = default(FormatState);
			string text2 = prefix + text.Substring(start, end - start);
			for (int k = 0; k < text2.Length; k++)
			{
				ReadFormat(text2, ref k, ref state2);
			}
			prefix = state2.Codes;
			start = end;
			if (newline)
			{
				int num5 = start + 1;
				start = num5;
				continue;
			}
			while (start < text.Length && text[start] == ' ')
			{
				int num5 = start + 1;
				start = num5;
			}
		}
	}

	private static Color Format(char c, Color fallback)
	{
		int num = "0123456789abcdef".IndexOf(char.ToLowerInvariant(c));
		if (num < 0)
		{
			return fallback;
		}
		int num2 = ((num >> 3) & 1) * 85;
		return new Color((float)(((num >> 2) & 1) * 170 + num2 + ((num == 6) ? 85 : 0)) / 255f, (float)(((num >> 1) & 1) * 170 + num2) / 255f, (float)((num & 1) * 170 + num2) / 255f, fallback.a);
	}

	public static void Draw(string text, float x, float y, float scale, Color color, bool shadow = true)
	{
		if (!string.IsNullOrEmpty(text))
		{
			Color color2 = GUI.color;
			if (shadow)
			{
				DrawPass(text, x + scale, y + scale, scale, color, shadow: true);
			}
			DrawPass(text, x, y, scale, color, shadow: false);
			GUI.color = color2;
		}
	}

	private static void DrawPass(string text, float startX, float y, float scale, Color initial, bool shadow)
	{
		float num = startX;
		Color color = initial;
		FormatState state = default(FormatState);
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (ReadFormat(text, ref i, ref state))
			{
				color = initial;
				if (state.color != null)
				{
					color = ((state.color.Length != 8 || !ColorUtility.TryParseHtmlString(state.color.Substring(1), out var color2)) ? Format(state.color[1], initial) : new Color(color2.r, color2.g, color2.b, initial.a));
				}
				continue;
			}
			if (c == '\n')
			{
				num = startX;
				y += 9f * scale;
				continue;
			}
			Glyph glyph = Find(c);
			Provider provider = glyph.provider;
			float num2 = (float)(((c == ' ') ? 4 : ((provider != null) ? provider.advances[glyph.index] : 6)) + (state.bold ? 1 : 0)) * scale;
			if (state.obfuscated && c != ' ' && provider != null)
			{
				int num3 = (i * 31 + Mathf.FloorToInt(Time.unscaledTime * 20f)) % 94;
				for (int j = 0; j < 94; j++)
				{
					Glyph glyph2 = Find((char)(33 + (num3 + j) % 94));
					if (glyph2.provider != null && glyph2.provider.advances[glyph2.index] == provider.advances[glyph.index])
					{
						glyph = glyph2;
						provider = glyph.provider;
						break;
					}
				}
			}
			if (c != ' ' && provider != null && provider.image != null)
			{
				GUI.color = (shadow ? new Color(color.r * 0.25f, color.g * 0.25f, color.b * 0.25f, color.a) : color);
				Rect position = new Rect(num, y + (float)(7 - provider.ascent) * scale, provider.width * scale, (float)provider.height * scale);
				Rect texCoords = new Rect((float)(glyph.index % provider.columns) / (float)provider.columns, 1f - (float)(glyph.index / provider.columns + 1) / (float)provider.rows, 1f / (float)provider.columns, 1f / (float)provider.rows);
				Matrix4x4 matrix = GUI.matrix;
				if (state.italic)
				{
					Matrix4x4 identity = Matrix4x4.identity;
					identity.m01 = -0.25f;
					identity.m03 = 0.25f * (position.y + position.height * 0.5f);
					GUI.matrix = matrix * identity;
				}
				GUI.DrawTextureWithTexCoords(position, provider.image, texCoords);
				if (state.bold)
				{
					position.x += scale;
					GUI.DrawTextureWithTexCoords(position, provider.image, texCoords);
				}
				GUI.matrix = matrix;
			}
			GUI.color = (shadow ? new Color(color.r * 0.25f, color.g * 0.25f, color.b * 0.25f, color.a) : color);
			if (state.underlined)
			{
				GUI.DrawTexture(new Rect(num, y + 8f * scale, num2, scale), Texture2D.whiteTexture);
			}
			if (state.strikethrough)
			{
				GUI.DrawTexture(new Rect(num, y + 4.5f * scale, num2, scale), Texture2D.whiteTexture);
			}
			num += num2;
		}
	}
}
