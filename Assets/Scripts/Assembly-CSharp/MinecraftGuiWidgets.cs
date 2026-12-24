using System;
using UnityEngine;

public static class MinecraftGuiWidgets
{
	private static Texture2D normal;

	private static Texture2D highlighted;

	private static Texture2D disabled;

	private static Texture2D textField;

	private static Texture2D textFieldHighlighted;

	private static void Load()
	{
		if (normal != null)
		{
			return;
		}
		normal = Resources.Load<Texture2D>("MinecraftUI/death_button");
		highlighted = Resources.Load<Texture2D>("MinecraftUI/death_button_highlighted");
		disabled = Resources.Load<Texture2D>("MinecraftUI/death_button_disabled");
		textField = Resources.Load<Texture2D>("MinecraftUI/text_field");
		textFieldHighlighted = Resources.Load<Texture2D>("MinecraftUI/text_field_highlighted");
		Texture2D[] array = new Texture2D[5] { normal, highlighted, disabled, textField, textFieldHighlighted };
		foreach (Texture2D texture2D in array)
		{
			if (texture2D != null)
			{
				texture2D.filterMode = FilterMode.Point;
				texture2D.wrapMode = TextureWrapMode.Clamp;
			}
		}
	}

	private static void Slice(Texture2D texture, Rect destination, Rect source)
	{
		if (!(destination.width <= 0f) && !(destination.height <= 0f) && !(source.width <= 0f) && !(source.height <= 0f))
		{
			GUI.DrawTextureWithTexCoords(destination, texture, new Rect(source.x / (float)texture.width, 1f - source.yMax / (float)texture.height, source.width / (float)texture.width, source.height / (float)texture.height));
		}
	}

	private static void Tile(Texture2D texture, Rect destination, Rect source)
	{
		if (source.width <= 0f || source.height <= 0f)
		{
			return;
		}
		for (float num = 0f; num < destination.height; num += source.height)
		{
			for (float num2 = 0f; num2 < destination.width; num2 += source.width)
			{
				float width = Mathf.Min(source.width, destination.width - num2);
				float height = Mathf.Min(source.height, destination.height - num);
				Slice(texture, new Rect(destination.x + num2, destination.y + num, width, height), new Rect(source.x, source.y, width, height));
			}
		}
	}

	public static void NineSlice(Texture2D texture, Rect bounds, int border)
	{
		if (texture == null || bounds.width <= 0f || bounds.height <= 0f || Event.current.type != EventType.Repaint)
		{
			return;
		}
		float num = texture.width;
		float num2 = texture.height;
		float num3 = Mathf.Min(border, Mathf.Floor(bounds.width / 2f));
		float num4 = Mathf.Min(border, Mathf.Floor(bounds.height / 2f));
		if (bounds.width == num && bounds.height == num2)
		{
			Slice(texture, bounds, new Rect(0f, 0f, num, num2));
			return;
		}
		if (bounds.height == num2)
		{
			Slice(texture, new Rect(bounds.x, bounds.y, num3, num2), new Rect(0f, 0f, num3, num2));
			Tile(texture, new Rect(bounds.x + num3, bounds.y, bounds.width - 2f * num3, num2), new Rect(num3, 0f, num - 2f * num3, num2));
			Slice(texture, new Rect(bounds.xMax - num3, bounds.y, num3, num2), new Rect(num - num3, 0f, num3, num2));
			return;
		}
		if (bounds.width == num)
		{
			Slice(texture, new Rect(bounds.x, bounds.y, num, num4), new Rect(0f, 0f, num, num4));
			Tile(texture, new Rect(bounds.x, bounds.y + num4, num, bounds.height - 2f * num4), new Rect(0f, num4, num, num2 - 2f * num4));
			Slice(texture, new Rect(bounds.x, bounds.yMax - num4, num, num4), new Rect(0f, num2 - num4, num, num4));
			return;
		}
		float[] array = new float[4]
		{
			bounds.x,
			bounds.x + num3,
			bounds.xMax - num3,
			bounds.xMax
		};
		float[] array2 = new float[4]
		{
			bounds.y,
			bounds.y + num4,
			bounds.yMax - num4,
			bounds.yMax
		};
		float[] array3 = new float[4]
		{
			0f,
			num3,
			num - num3,
			num
		};
		float[] array4 = new float[4]
		{
			0f,
			num4,
			num2 - num4,
			num2
		};
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				Rect destination = new Rect(array[j], array2[i], array[j + 1] - array[j], array2[i + 1] - array2[i]);
				Rect source = new Rect(array3[j], array4[i], array3[j + 1] - array3[j], array4[i + 1] - array4[i]);
				if (i == 1 || j == 1)
				{
					Tile(texture, destination, source);
				}
				else
				{
					Slice(texture, destination, source);
				}
			}
		}
	}

	public static void TextField(Rect bounds, bool focused)
	{
		Load();
		NineSlice(focused ? textFieldHighlighted : textField, bounds, 1);
	}

	private static void Label(Rect bounds, string text, bool enabled)
	{
		float num = MinecraftGuiFont.Width(text);
		float num2 = bounds.width - 4f;
		float num3 = Mathf.Floor((bounds.height - 9f) / 2f) + 1f;
		Color color = (enabled ? Color.white : ((Color)new Color32(160, 160, 160, byte.MaxValue)));
		if (num <= num2)
		{
			MinecraftGuiFont.Draw(text, Mathf.Floor(bounds.center.x - num / 2f), bounds.y + num3, 1f, color);
			return;
		}
		double num4 = num - num2;
		double num5 = Math.Max(num4 * 0.5, 3.0);
		double num6 = Math.Sin(Math.PI / 2.0 * Math.Cos(Math.PI * 2.0 * Time.unscaledTimeAsDouble / num5)) * 0.5 + 0.5;
		GUI.BeginGroup(new Rect(bounds.x + 2f, bounds.y, num2, bounds.height));
		try
		{
			MinecraftGuiFont.Draw(text, -(int)(num6 * num4), num3, 1f, color);
		}
		finally
		{
			GUI.EndGroup();
		}
	}

	public static bool Button(Rect bounds, string text, bool enabled = true, bool focused = false)
	{
		Load();
		enabled &= GUI.enabled;
		Event current = Event.current;
		bool flag = bounds.Contains(current.mousePosition);
		if (current.type == EventType.Repaint)
		{
			Color color = GUI.color;
			GUI.color = Color.white;
			NineSlice((!enabled) ? disabled : ((flag | focused) ? highlighted : normal), bounds, 3);
			Label(bounds, text, enabled);
			GUI.color = color;
		}
		int num;
		if (enabled)
		{
			if (!flag || current.type != EventType.MouseDown || current.button != 0)
			{
				if (!focused || current.type != EventType.KeyDown)
				{
					num = 0;
					goto IL_0102;
				}
				if (current.keyCode != KeyCode.Return && current.keyCode != KeyCode.KeypadEnter)
				{
					num = ((current.keyCode == KeyCode.Space) ? 1 : 0);
					if (num == 0)
					{
						goto IL_0102;
					}
				}
				else
				{
					num = 1;
				}
			}
			else
			{
				num = 1;
			}
			current.Use();
			MinecraftAudio.PlayAt("ui.button.click", (MinecraftIntegrationManager.Instance != null) ? MinecraftIntegrationManager.Instance.transform.position : Vector3.zero);
		}
		else
		{
			num = 0;
		}
		goto IL_0102;
		IL_0102:
		return (byte)num != 0;
	}

	public static int CycleButton(Rect bounds, string text, bool enabled = true, bool focused = false)
	{
		Event current = Event.current;
		int result = ((!current.shift) ? 1 : (-1));
		if (enabled && GUI.enabled && current.type == EventType.ScrollWheel && bounds.Contains(current.mousePosition) && current.delta.y != 0f)
		{
			result = ((current.delta.y > 0f) ? 1 : (-1));
			current.Use();
			return result;
		}
		if (!Button(bounds, text, enabled, focused))
		{
			return 0;
		}
		return result;
	}
}
