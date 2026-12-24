using System;

public sealed class MinecraftCommandException : Exception
{
	public readonly int Cursor;

	public MinecraftCommandException(string message, int cursor = -1)
		: base(message)
	{
		Cursor = cursor;
	}
}
