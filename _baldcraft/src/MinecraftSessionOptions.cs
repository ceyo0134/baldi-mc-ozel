using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class MinecraftSessionOptions
{
	private struct Launch
	{
		public string mode;

		public bool cheats;

		public bool starterChest;

		public bool hardcore;

		public MinecraftPlayerStats.Difficulty difficulty;

		public Dictionary<string, string> rules;
	}

	private static string selectedMode = "survival";

	private static MinecraftPlayerStats.Difficulty selectedDifficulty = MinecraftPlayerStats.Difficulty.Normal;

	private static Launch queued;

	private static bool pending;

	private static bool activeCheats;

	private static bool activeHardcore;

	private static bool selectedHardcore;

	private static bool selectedCheats;

	private static Dictionary<string, string> defaults;

	private static Dictionary<string, string> selectedRules;

	private static MinecraftIntegrationManager activeManager;

	public static readonly string[] GameModes = new string[4] { "survival", "creative", "adventure", "spectator" };

	public static string SelectedGameMode
	{
		get
		{
			if (!selectedHardcore)
			{
				return selectedMode;
			}
			return "survival";
		}
		set
		{
			if (Array.IndexOf(GameModes, value) < 0)
			{
				throw new ArgumentException("Unknown Minecraft game mode", "value");
			}
			selectedMode = value;
		}
	}

	public static bool SelectedAllowCheats
	{
		get
		{
			if (!selectedHardcore)
			{
				return selectedCheats;
			}
			return false;
		}
		set
		{
			selectedCheats = value;
		}
	}

	public static bool SelectedHardcore
	{
		get
		{
			return selectedHardcore;
		}
		set
		{
			selectedHardcore = value;
		}
	}

	public static bool IsHardcore
	{
		get
		{
			if (activeManager != null)
			{
				return activeHardcore;
			}
			return false;
		}
	}

	public static bool SelectedKeepInventory
	{
		get
		{
			return GetSelectedRuleBool("keep_inventory");
		}
		set
		{
			SetSelectedRuleBool("keep_inventory", value);
		}
	}

	public static bool SelectedMobGriefing
	{
		get
		{
			return GetSelectedRuleBool("mob_griefing");
		}
		set
		{
			SetSelectedRuleBool("mob_griefing", value);
		}
	}

	public static bool SelectedStarterChest { get; set; }

	public static MinecraftPlayerStats.Difficulty SelectedDifficulty
	{
		get
		{
			if (!selectedHardcore)
			{
				return selectedDifficulty;
			}
			return MinecraftPlayerStats.Difficulty.Hard;
		}
		set
		{
			if (!Enum.IsDefined(typeof(MinecraftPlayerStats.Difficulty), value))
			{
				throw new ArgumentOutOfRangeException("value");
			}
			selectedDifficulty = value;
		}
	}

	public static bool ActiveAllowCheats
	{
		get
		{
			if (activeManager != null && activeCheats)
			{
				return !activeHardcore;
			}
			return false;
		}
	}

	public static bool CanUsePlayerCommands => ActiveAllowCheats;

	public static int PlayerPermissionLevel
	{
		get
		{
			if (!ActiveAllowCheats)
			{
				return 0;
			}
			return 2;
		}
	}

	public static IEnumerable<string> GameRuleKeys
	{
		get
		{
			EnsureRules();
			return MinecraftCommandRules.Keys;
		}
	}

	public static int PermissionLevel(MinecraftIntegrationManager manager)
	{
		if (!(manager != null) || !(manager == activeManager) || !activeCheats || activeHardcore)
		{
			return 0;
		}
		return 2;
	}

	public static bool CanUseGameMasterBlocks(MinecraftIntegrationManager manager)
	{
		if (manager != null && manager.isCreative)
		{
			return PermissionLevel(manager) >= 2;
		}
		return false;
	}

	public static bool IsGameMasterBlock(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:test_instance_block";
		case "minecraft:command_block":
		case "minecraft:chain_command_block":
		case "minecraft:repeating_command_block":
		case "minecraft:structure_block":
		case "minecraft:jigsaw":
		case "minecraft:test_block":
			return true;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetRuntime()
	{
		activeManager = null;
		activeCheats = (activeHardcore = false);
		defaults = null;
		selectedRules = null;
		ResetSelection();
	}

	public static void ResetSelection()
	{
		selectedMode = "survival";
		selectedDifficulty = MinecraftPlayerStats.Difficulty.Normal;
		selectedCheats = (selectedHardcore = false);
		SelectedStarterChest = false;
		pending = false;
		EnsureRules();
		selectedRules = new Dictionary<string, string>(defaults);
	}

	public static void QueueLaunch()
	{
		EnsureRules();
		Launch launch = default(Launch);
		launch.mode = SelectedGameMode;
		launch.cheats = SelectedAllowCheats;
		launch.difficulty = SelectedDifficulty;
		launch.starterChest = SelectedStarterChest;
		launch.hardcore = selectedHardcore;
		launch.rules = new Dictionary<string, string>(selectedRules);
		queued = launch;
		pending = true;
	}

	public static void ApplyLaunchTo(MinecraftIntegrationManager manager)
	{
		if (manager == null || activeManager == manager)
		{
			return;
		}
		EnsureRules();
		Launch launch2;
		if (!pending)
		{
			Launch launch = default(Launch);
			launch.mode = "survival";
			launch.difficulty = MinecraftPlayerStats.Difficulty.Normal;
			launch.rules = new Dictionary<string, string>(defaults);
			launch2 = launch;
		}
		else
		{
			launch2 = queued;
		}
		Launch launch3 = launch2;
		pending = false;
		activeManager = manager;
		activeHardcore = launch3.hardcore;
		activeCheats = launch3.cheats && !launch3.hardcore;
		MinecraftControlOptions.ResetInput();
		manager.isCreative = !launch3.hardcore && launch3.mode == "creative";
		manager.isAdventure = !launch3.hardcore && launch3.mode == "adventure";
		manager.isSpectator = !launch3.hardcore && launch3.mode == "spectator";
		MinecraftPlayerStats component = manager.GetComponent<MinecraftPlayerStats>();
		if (component != null)
		{
			component.difficulty = (launch3.hardcore ? MinecraftPlayerStats.Difficulty.Hard : launch3.difficulty);
		}
		MinecraftCommandRules.Reset();
		ApplyRules(launch3.rules);
		if (launch3.starterChest)
		{
			MinecraftStarterChest minecraftStarterChest = manager.GetComponent<MinecraftStarterChest>();
			if (minecraftStarterChest == null)
			{
				minecraftStarterChest = manager.gameObject.AddComponent<MinecraftStarterChest>();
			}
			minecraftStarterChest.Queue();
		}
	}

	public static int RuleMinimum(string id)
	{
		if (!(NormalizeRule(id) == "max_block_modifications"))
		{
			return 0;
		}
		return 1;
	}

	public static string GetSelectedRuleValue(string id)
	{
		EnsureRules();
		id = NormalizeRule(id);
		return selectedRules[id];
	}

	public static string GetDefaultRuleValue(string id)
	{
		EnsureRules();
		return defaults[NormalizeRule(id)];
	}

	public static bool GetSelectedRuleBool(string id)
	{
		return bool.Parse(GetSelectedRuleValue(id));
	}

	public static int GetSelectedRuleInt(string id)
	{
		return int.Parse(GetSelectedRuleValue(id), CultureInfo.InvariantCulture);
	}

	public static void SetSelectedRuleBool(string id, bool value)
	{
		EnsureRules();
		id = NormalizeRule(id);
		if (!selectedRules.ContainsKey(id) || MinecraftCommandRules.IsInteger(id))
		{
			throw new ArgumentException("Unknown boolean game rule", "id");
		}
		selectedRules[id] = (value ? "true" : "false");
	}

	public static void SetSelectedRuleInt(string id, int value)
	{
		EnsureRules();
		id = NormalizeRule(id);
		if (!selectedRules.ContainsKey(id) || !MinecraftCommandRules.IsInteger(id))
		{
			throw new ArgumentException("Unknown integer game rule", "id");
		}
		if (value < RuleMinimum(id))
		{
			throw new ArgumentOutOfRangeException("value");
		}
		selectedRules[id] = value.ToString(CultureInfo.InvariantCulture);
	}

	public static void ResetSelectedRules()
	{
		EnsureRules();
		selectedRules = new Dictionary<string, string>(defaults);
	}

	private static string NormalizeRule(string id)
	{
		return id.Replace("minecraft:", "");
	}

	private static Dictionary<string, string> SnapshotRules()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string key in MinecraftCommandRules.Keys)
		{
			dictionary[key] = (MinecraftCommandRules.IsInteger(key) ? MinecraftCommandRules.GetInt(key).ToString(CultureInfo.InvariantCulture) : (MinecraftCommandRules.GetBool(key) ? "true" : "false"));
		}
		return dictionary;
	}

	private static void ApplyRules(Dictionary<string, string> values)
	{
		if (values == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> value in values)
		{
			if (MinecraftCommandRules.IsInteger(value.Key))
			{
				MinecraftCommandRules.SetInt(value.Key, int.Parse(value.Value, CultureInfo.InvariantCulture));
			}
			else
			{
				MinecraftCommandRules.SetBool(value.Key, bool.Parse(value.Value));
			}
		}
	}

	private static void EnsureRules()
	{
		if (defaults == null)
		{
			Dictionary<string, string> values = SnapshotRules();
			MinecraftCommandRules.Reset();
			defaults = SnapshotRules();
			ApplyRules(values);
		}
		if (selectedRules == null)
		{
			selectedRules = new Dictionary<string, string>(defaults);
		}
	}
}
