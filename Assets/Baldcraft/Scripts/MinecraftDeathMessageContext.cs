public static class MinecraftDeathMessageContext
{
	public sealed class Source
	{
		public string type;

		public string attackerName;

		public string directEntityName;

		public MinecraftItemStack weapon;
	}

	private static Source pending;

	public static void Record(string damageType, string attackerName = null, string directEntityName = null, MinecraftItemStack weapon = null)
	{
		pending = new Source
		{
			type = MinecraftItemRegistry.NormalizeId(damageType),
			attackerName = attackerName,
			directEntityName = directEntityName,
			weapon = weapon?.Clone()
		};
	}

	public static Source Consume(string damageType)
	{
		Source source = pending;
		pending = null;
		if (source == null || !(source.type == MinecraftItemRegistry.NormalizeId(damageType)))
		{
			return new Source
			{
				type = MinecraftItemRegistry.NormalizeId(damageType)
			};
		}
		return source;
	}

	public static void Clear()
	{
		pending = null;
	}
}
