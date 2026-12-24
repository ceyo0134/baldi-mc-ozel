using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

internal sealed class MinecraftBlockJson
{
	private readonly string source;

	private int cursor;

	private MinecraftBlockJson(string value)
	{
		source = value;
	}

	public static object Read(string value)
	{
		MinecraftBlockJson minecraftBlockJson = new MinecraftBlockJson(value);
		object result = minecraftBlockJson.Value();
		minecraftBlockJson.Space();
		if (minecraftBlockJson.cursor != value.Length)
		{
			throw new FormatException("Trailing JSON data");
		}
		return result;
	}

	private void Space()
	{
		while (cursor < source.Length && char.IsWhiteSpace(source[cursor]))
		{
			cursor++;
		}
	}

	private char Take()
	{
		if (cursor >= source.Length)
		{
			throw new FormatException("Unexpected end of JSON");
		}
		return source[cursor++];
	}

	private object Value()
	{
		Space();
		if (cursor >= source.Length)
		{
			throw new FormatException("Expected JSON value");
		}
		switch (source[cursor])
		{
		case '{':
		{
			cursor++;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Space();
			if (source[cursor] == '}')
			{
				cursor++;
				return dictionary;
			}
			while (true)
			{
				Space();
				string key = Quoted();
				Space();
				if (Take() != ':')
				{
					break;
				}
				dictionary[key] = Value();
				Space();
				switch (Take())
				{
				case ',':
					break;
				case '}':
					return dictionary;
				default:
					throw new FormatException("Expected comma");
				}
			}
			throw new FormatException("Expected colon");
		}
		case '[':
		{
			cursor++;
			List<object> list = new List<object>();
			Space();
			if (source[cursor] == ']')
			{
				cursor++;
				return list;
			}
			while (true)
			{
				list.Add(Value());
				Space();
				switch (Take())
				{
				case ',':
					break;
				case ']':
					return list;
				default:
					throw new FormatException("Expected comma");
				}
			}
		}
		case '"':
			return Quoted();
		default:
		{
			string[] array = new string[3] { "true", "false", "null" };
			foreach (string text in array)
			{
				if (source.Substring(cursor).StartsWith(text, StringComparison.Ordinal))
				{
					cursor += text.Length;
					if (!(text == "null"))
					{
						return text == "true";
					}
					return null;
				}
			}
			int num = cursor;
			while (cursor < source.Length && "0123456789eE+-.".IndexOf(source[cursor]) >= 0)
			{
				cursor++;
			}
			if (num == cursor || !double.TryParse(source.Substring(num, cursor - num), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				throw new FormatException("Invalid JSON value");
			}
			return result;
		}
		}
	}

	private string Quoted()
	{
		if (Take() != '"')
		{
			throw new FormatException("Expected string");
		}
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			char c = Take();
			switch (c)
			{
			case '"':
				return stringBuilder.ToString();
			default:
				stringBuilder.Append(c);
				break;
			case '\\':
				c = Take();
				switch (c)
				{
				case '"':
				case '/':
				case '\\':
					stringBuilder.Append(c);
					break;
				case 'b':
					stringBuilder.Append('\b');
					break;
				case 'f':
					stringBuilder.Append('\f');
					break;
				case 'n':
					stringBuilder.Append('\n');
					break;
				case 'r':
					stringBuilder.Append('\r');
					break;
				case 't':
					stringBuilder.Append('\t');
					break;
				case 'u':
					stringBuilder.Append((char)int.Parse(source.Substring(cursor, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
					cursor += 4;
					break;
				default:
					throw new FormatException("Invalid JSON escape");
				}
				break;
			}
		}
	}
}
