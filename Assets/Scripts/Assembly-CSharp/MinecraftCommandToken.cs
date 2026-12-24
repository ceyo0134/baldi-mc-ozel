public struct MinecraftCommandToken
{
	public string text;

	public int start;

	public int end;

	public MinecraftCommandToken(string text, int start, int end)
	{
		this.text = text;
		this.start = start;
		this.end = end;
	}
}
