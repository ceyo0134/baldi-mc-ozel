using System.Collections.Generic;

public sealed class MinecraftCommandSuggestionList
{
	public int start;

	public int end;

	public readonly List<string> values = new List<string>();

	public string usage = "";
}
