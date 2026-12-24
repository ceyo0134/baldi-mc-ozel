public struct MinecraftCommandResult
{
	public bool success;

	public string message;

	public int value;

	public int cursor;

	public MinecraftCommandResult(bool success, string message, int value = 1, int cursor = -1)
	{
		this.success = success;
		this.message = message;
		this.value = value;
		this.cursor = cursor;
	}
}
