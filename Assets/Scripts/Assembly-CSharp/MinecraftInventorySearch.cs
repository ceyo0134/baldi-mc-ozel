using System;
using System.Linq;
using UnityEngine;

public sealed class MinecraftInventorySearch
{
	public string text = "";

	public int cursor;

	public int anchor;

	public bool focused;

	private float scroll;

	public void Set(string value)
	{
		text = value ?? "";
		cursor = (anchor = text.Length);
		scroll = 0f;
	}

	private void Insert(string value)
	{
		value = string.Concat(value.Where((char c) => c >= ' ' && c != '\u007f' && c != '§'));
		int num = Math.Min(cursor, anchor);
		int num2 = Math.Max(cursor, anchor);
		int num3 = 50 - (text.Length - num2 + num);
		if (value.Length > num3)
		{
			value = value.Substring(0, Math.Max(0, num3));
		}
		text = text.Substring(0, num) + value + text.Substring(num2);
		cursor = (anchor = num + value.Length);
	}

	private int Word(int from, int direction)
	{
		if (direction < 0)
		{
			while (from > 0 && text[from - 1] == ' ')
			{
				from--;
			}
			while (from > 0 && text[from - 1] != ' ')
			{
				from--;
			}
		}
		else
		{
			while (from < text.Length && text[from] != ' ')
			{
				from++;
			}
			while (from < text.Length && text[from] == ' ')
			{
				from++;
			}
		}
		return from;
	}

	public bool Key(Event e)
	{
		if (!focused || e.type != EventType.KeyDown)
		{
			return false;
		}
		bool flag = e.control || e.command;
		bool flag2 = true;
		if (flag && e.keyCode == KeyCode.A)
		{
			anchor = 0;
			cursor = text.Length;
		}
		else if (flag && (e.keyCode == KeyCode.C || e.keyCode == KeyCode.X))
		{
			GUIUtility.systemCopyBuffer = text.Substring(Math.Min(cursor, anchor), Math.Abs(cursor - anchor));
			if (e.keyCode == KeyCode.X)
			{
				Insert("");
			}
		}
		else if (flag && e.keyCode == KeyCode.V)
		{
			Insert(GUIUtility.systemCopyBuffer);
		}
		else
		{
			switch (e.keyCode)
			{
			case KeyCode.LeftArrow:
				cursor = (flag ? Word(cursor, -1) : Math.Max(0, cursor - 1));
				if (!e.shift)
				{
					anchor = cursor;
				}
				break;
			case KeyCode.RightArrow:
				cursor = (flag ? Word(cursor, 1) : Math.Min(text.Length, cursor + 1));
				if (!e.shift)
				{
					anchor = cursor;
				}
				break;
			case KeyCode.Home:
				cursor = 0;
				if (!e.shift)
				{
					anchor = cursor;
				}
				break;
			case KeyCode.End:
				cursor = text.Length;
				if (!e.shift)
				{
					anchor = cursor;
				}
				break;
			case KeyCode.Backspace:
				if (cursor == anchor)
				{
					anchor = (flag ? Word(cursor, -1) : Math.Max(0, cursor - 1));
				}
				Insert("");
				break;
			case KeyCode.Delete:
				if (cursor == anchor)
				{
					anchor = (flag ? Word(cursor, 1) : Math.Min(text.Length, cursor + 1));
				}
				Insert("");
				break;
			case KeyCode.Escape:
				flag2 = false;
				break;
			default:
				if (!flag && e.character >= ' ' && e.character != '\u007f')
				{
					Insert(e.character.ToString());
				}
				else
				{
					flag2 = false;
				}
				break;
			}
		}
		if (flag2)
		{
			e.Use();
		}
		return flag2;
	}

	public void Draw(Rect rect, float scale, bool permanentFocus = false)
	{
		if (permanentFocus)
		{
			focused = true;
		}
		Event current = Event.current;
		if (current.type == EventType.MouseDown)
		{
			if (rect.Contains(current.mousePosition))
			{
				focused = true;
				float num = (current.mousePosition.x - rect.x) / scale + scroll;
				int i;
				for (i = 0; i < text.Length && MinecraftGuiFont.Width(text.Substring(0, i + 1)) < num; i++)
				{
				}
				cursor = i;
				if (!current.shift)
				{
					anchor = cursor;
				}
				current.Use();
			}
			else if (!permanentFocus)
			{
				focused = false;
			}
		}
		float num2 = MinecraftGuiFont.Width(text.Substring(0, cursor));
		float num3 = rect.width / scale;
		if (num2 - scroll > num3 - 1f)
		{
			scroll = num2 - num3 + 1f;
		}
		if (num2 - scroll < 0f)
		{
			scroll = num2;
		}
		scroll = Mathf.Max(0f, scroll);
		GUI.BeginGroup(rect);
		if (cursor != anchor)
		{
			float num4 = MinecraftGuiFont.Width(text.Substring(0, Math.Min(cursor, anchor)));
			float num5 = MinecraftGuiFont.Width(text.Substring(0, Math.Max(cursor, anchor)));
			MinecraftInventoryUI.Fill(new Rect((num4 - scroll) * scale, 0f, (num5 - num4) * scale, 9f * scale), new Color(0f, 0f, 0.8f, 0.8f));
		}
		MinecraftGuiFont.Draw(text, (0f - scroll) * scale, 0f, scale, Color.white);
		if (focused && (int)(Time.unscaledTime / 0.3f) % 2 == 0)
		{
			MinecraftInventoryUI.Fill(new Rect((num2 - scroll) * scale, 0f, scale, 9f * scale), Color.white);
		}
		GUI.EndGroup();
	}
}
