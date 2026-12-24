using System.Collections.Generic;
using System.Linq;

public static class MinecraftCommandRules
{
	private static readonly Dictionary<string, bool> rules = new Dictionary<string, bool>();

	private static int maxBlockModifications = 32768;

	private static int maxCommandSequenceLength = 65536;

	private static int randomTickSpeed = 3;

	public static IEnumerable<string> Keys
	{
		get
		{
			Ensure();
			return rules.Keys.Concat(new string[3] { "max_block_modifications", "max_command_sequence_length", "random_tick_speed" });
		}
	}

	private static void Ensure()
	{
		if (rules.Count == 0)
		{
			Reset();
		}
	}

	public static void Reset()
	{
		maxBlockModifications = 32768;
		maxCommandSequenceLength = 65536;
		randomTickSpeed = 3;
		rules.Clear();
		string[] array = new string[17]
		{
			"spawn_wardens", "spawn_mobs", "natural_health_regeneration", "send_command_feedback", "fall_damage", "drowning_damage", "fire_damage", "freeze_damage", "show_death_messages", "mob_drops",
			"entity_drops", "block_drops", "tnt_explodes", "mob_griefing", "block_explosion_drop_decay", "mob_explosion_drop_decay", "water_source_conversion"
		};
		foreach (string key in array)
		{
			rules[key] = true;
		}
		Dictionary<string, bool> dictionary = rules;
		Dictionary<string, bool> dictionary2 = rules;
		Dictionary<string, bool> dictionary3 = rules;
		bool flag2 = (rules["lava_source_conversion"] = false);
		bool flag4 = (dictionary3["tnt_explosion_drop_decay"] = flag2);
		bool value = (dictionary2["immediate_respawn"] = flag4);
		dictionary["keep_inventory"] = value;
		rules["command_block_output"] = true;
		rules["projectiles_can_break_blocks"] = true;
	}

	public static bool GetBool(string id)
	{
		Ensure();
		id = id.Replace("minecraft:", "");
		if (rules.ContainsKey(id))
		{
			return rules[id];
		}
		return false;
	}

	public static bool IsInteger(string id)
	{
		id = id.Replace("minecraft:", "");
		if (!(id == "max_block_modifications") && !(id == "max_command_sequence_length"))
		{
			return id == "random_tick_speed";
		}
		return true;
	}

	public static int GetInt(string id)
	{
		Ensure();
		id = id.Replace("minecraft:", "");
		if (!IsInteger(id))
		{
			throw new MinecraftCommandException("Unknown integer game rule '" + id + "'");
		}
		if (!(id == "random_tick_speed"))
		{
			if (!(id == "max_command_sequence_length"))
			{
				return maxBlockModifications;
			}
			return maxCommandSequenceLength;
		}
		return randomTickSpeed;
	}

	public static void SetInt(string id, int value)
	{
		Ensure();
		id = id.Replace("minecraft:", "");
		if (!IsInteger(id))
		{
			throw new MinecraftCommandException("Unknown integer game rule '" + id + "'");
		}
		int num = ((id == "max_block_modifications") ? 1 : 0);
		if (value < num)
		{
			throw new MinecraftCommandException("Integer must not be less than " + num + ", found " + value);
		}
		if (id == "random_tick_speed")
		{
			randomTickSpeed = value;
		}
		else if (id == "max_command_sequence_length")
		{
			maxCommandSequenceLength = value;
		}
		else
		{
			maxBlockModifications = value;
		}
	}

	public static void SetBool(string id, bool value)
	{
		Ensure();
		id = id.Replace("minecraft:", "");
		if (!rules.ContainsKey(id))
		{
			throw new MinecraftCommandException("Unknown or unavailable game rule '" + id + "'");
		}
		rules[id] = value;
	}
}
