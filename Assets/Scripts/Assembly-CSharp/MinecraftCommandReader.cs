using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

public sealed class MinecraftCommandReader
{
	public readonly string Input;

	public readonly List<MinecraftCommandToken> Tokens;

	public int Index;

	public bool Has => Index < Tokens.Count;

	public int Cursor
	{
		get
		{
			if (!Has)
			{
				return Input.Length;
			}
			return Tokens[Index].start;
		}
	}

	public string Peek
	{
		get
		{
			if (!Has)
			{
				return "";
			}
			return Tokens[Index].text;
		}
	}

	public MinecraftCommandReader(string input)
	{
		Input = input ?? "";
		Tokens = Tokenize(Input);
	}

	public MinecraftCommandToken Read()
	{
		if (!Has)
		{
			throw new MinecraftCommandException("Unknown or incomplete command, see below for error", Input.Length);
		}
		return Tokens[Index++];
	}

	public string String()
	{
		return Unquote(Read().text);
	}

	public void Literal(string value)
	{
		MinecraftCommandToken minecraftCommandToken = Read();
		if (minecraftCommandToken.text != value)
		{
			throw new MinecraftCommandException("Expected literal " + value, minecraftCommandToken.start);
		}
	}

	public int Int(int min = int.MinValue, int max = int.MaxValue)
	{
		MinecraftCommandToken minecraftCommandToken = Read();
		if (!Regex.IsMatch(minecraftCommandToken.text, "^-?\\d+$") || !int.TryParse(minecraftCommandToken.text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result))
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text("parsing.int.invalid", minecraftCommandToken.text), minecraftCommandToken.start);
		}
		if (result < min)
		{
			throw new MinecraftCommandException("Integer must not be less than " + min + ", found " + result, minecraftCommandToken.start);
		}
		if (result > max)
		{
			throw new MinecraftCommandException("Integer must not be more than " + max + ", found " + result, minecraftCommandToken.start);
		}
		return result;
	}

	public double Double(double min = double.NegativeInfinity, double max = double.PositiveInfinity)
	{
		MinecraftCommandToken minecraftCommandToken = Read();
		if (!NumberSyntax(minecraftCommandToken.text) || !double.TryParse(minecraftCommandToken.text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || double.IsInfinity(result) || double.IsNaN(result))
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text("parsing.double.invalid", minecraftCommandToken.text), minecraftCommandToken.start);
		}
		if (result < min || result > max)
		{
			throw new MinecraftCommandException("Double must be between " + min + " and " + max + ", found " + result, minecraftCommandToken.start);
		}
		return result;
	}

	public bool Bool()
	{
		MinecraftCommandToken minecraftCommandToken = Read();
		if (minecraftCommandToken.text == "true")
		{
			return true;
		}
		if (minecraftCommandToken.text == "false")
		{
			return false;
		}
		throw new MinecraftCommandException(MinecraftCommandLanguage.Text("parsing.bool.invalid", minecraftCommandToken.text), minecraftCommandToken.start);
	}

	public void End()
	{
		if (Has)
		{
			throw new MinecraftCommandException("Incorrect argument for command", Cursor);
		}
	}

	public static List<MinecraftCommandToken> Tokenize(string input, bool tolerateIncomplete = false)
	{
		List<MinecraftCommandToken> list = new List<MinecraftCommandToken>();
		int i = (input.StartsWith("/") ? 1 : 0);
		while (i < input.Length)
		{
			for (; i < input.Length && char.IsWhiteSpace(input[i]); i++)
			{
			}
			if (i >= input.Length)
			{
				break;
			}
			int num = i;
			Stack<char> stack = new Stack<char>();
			char c = '\0';
			bool flag = false;
			for (; i < input.Length; i++)
			{
				char c2 = input[i];
				if (c != 0)
				{
					if (flag)
					{
						flag = false;
					}
					else if (c2 == '\\')
					{
						flag = true;
					}
					else if (c2 == c)
					{
						c = '\0';
					}
					continue;
				}
				switch (c2)
				{
				case '"':
				case '\'':
					c = c2;
					continue;
				case '(':
				case '[':
				case '{':
					stack.Push(c2 switch
					{
						'{' => '}', 
						'[' => ']', 
						_ => ')', 
					});
					continue;
				case ')':
				case ']':
				case '}':
					if (stack.Count != 0 && stack.Pop() == c2)
					{
						continue;
					}
					throw new MinecraftCommandException("Unexpected '" + c2 + "'", i);
				}
				if (char.IsWhiteSpace(c2) && stack.Count == 0)
				{
					break;
				}
			}
			if (!tolerateIncomplete && (c != 0 || stack.Count > 0))
			{
				throw new MinecraftCommandException((c != 0) ? "Unclosed quoted string" : ("Expected '" + stack.Peek() + "'"), i);
			}
			list.Add(new MinecraftCommandToken(input.Substring(num, i - num), num, i));
		}
		return list;
	}

	public static string Unquote(string text)
	{
		if (text.Length < 2 || (text[0] != '"' && text[0] != '\''))
		{
			return text;
		}
		if (text[text.Length - 1] != text[0])
		{
			throw new MinecraftCommandException("Unclosed quoted string");
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 1; i < text.Length - 1; i++)
		{
			char c = text[i];
			if (flag)
			{
				if (c != '\\' && c != text[0])
				{
					throw new MinecraftCommandException("Invalid escape sequence '\\" + c + "'");
				}
				stringBuilder.Append(c);
				flag = false;
			}
			else if (c == '\\')
			{
				flag = true;
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static List<string> SplitTopLevel(string input, char delimiter)
	{
		List<string> list = new List<string>();
		int num = 0;
		int num2 = 0;
		char c = '\0';
		bool flag = false;
		for (int i = 0; i < input.Length; i++)
		{
			char c2 = input[i];
			if (c != 0)
			{
				if (flag)
				{
					flag = false;
				}
				else if (c2 == '\\')
				{
					flag = true;
				}
				else if (c2 == c)
				{
					c = '\0';
				}
				continue;
			}
			switch (c2)
			{
			case '"':
			case '\'':
				c = c2;
				continue;
			case '(':
			case '[':
			case '{':
				num2++;
				continue;
			case ')':
			case ']':
			case '}':
				num2--;
				continue;
			}
			if (c2 == delimiter && num2 == 0)
			{
				list.Add(input.Substring(num, i - num).Trim());
				num = i + 1;
			}
		}
		list.Add(input.Substring(num).Trim());
		return list;
	}

	public static string NormalizeId(string id)
	{
		if (string.IsNullOrEmpty(id) || !Regex.IsMatch(id, "^[a-z0-9_.-]+(?::[a-z0-9_./-]+)?$"))
		{
			throw new MinecraftCommandException("Non [a-z0-9/._-] character in location of resource");
		}
		if (!id.Contains(":"))
		{
			return "minecraft:" + id;
		}
		return id;
	}

	public static double Coordinate(string text, double origin, bool center = false)
	{
		int num;
		string text2;
		if (!text.StartsWith("~"))
		{
			num = (text.StartsWith("^") ? 1 : 0);
			if (num == 0)
			{
				text2 = text;
				goto IL_0028;
			}
		}
		else
		{
			num = 1;
		}
		text2 = text.Substring(1);
		goto IL_0028;
		IL_0028:
		string text3 = text2;
		double result = 0.0;
		if ((num == 0 && text3.Length == 0) || (text3.Length > 0 && (!NumberSyntax(text3) || !double.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out result) || double.IsNaN(result) || double.IsInfinity(result))))
		{
			throw new MinecraftCommandException("Invalid coordinate '" + text + "'");
		}
		if (((num == 0) & center) && text3.IndexOf('.') < 0)
		{
			result += 0.5;
		}
		return result + (text.StartsWith("~") ? origin : 0.0);
	}

	public static bool NumberSyntax(string value)
	{
		return Regex.IsMatch(value, "^-?(?:[0-9]+(?:\\.[0-9]*)?|\\.[0-9]+)$");
	}
}
