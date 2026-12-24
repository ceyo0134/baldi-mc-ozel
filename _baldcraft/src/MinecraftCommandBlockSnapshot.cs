using System.Collections.Generic;

public sealed class MinecraftCommandBlockSnapshot
{
	public string id = "minecraft:air";

	public Dictionary<string, string> state = new Dictionary<string, string>();

	public bool IsAir
	{
		get
		{
			if (!(id == "minecraft:air") && !(id == "minecraft:cave_air"))
			{
				return id == "minecraft:void_air";
			}
			return true;
		}
	}
}
