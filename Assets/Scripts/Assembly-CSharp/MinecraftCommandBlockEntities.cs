using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

public sealed class MinecraftCommandBlockEntities : MonoBehaviour
{
	public enum Mode
	{
		Sequence = 0,
		Auto = 1,
		Redstone = 2
	}

	public sealed class Data
	{
		public MinecraftPlacedBlock block;

		public string command = "";

		public string name = "@";

		public string lastOutput = "";

		public bool automatic;

		public bool powered;

		public bool conditionMet;

		public bool trackOutput = true;

		public bool updateLastExecution = true;

		public int successCount;

		public int due = -1;

		public int lastExecution = -1;

		internal long order;
	}

	private const string Prefix = "school:command_";

	private const int WorkPerTick = 65536;

	private static readonly Vector3Int[] neighbours = new Vector3Int[6]
	{
		Vector3Int.up,
		Vector3Int.down,
		Vector3Int.left,
		Vector3Int.right,
		Vector3Int.back,
		Vector3Int.forward
	};

	private readonly Dictionary<Vector3Int, Data> blocks = new Dictionary<Vector3Int, Data>();

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private MinecraftRedstoneWorld redstone;

	private bool active;

	private bool subscribed;

	private bool ticking;

	private int ticks;

	private int remainingWork;

	private int openedFrame;

	private long nextOrder;

	private Data editing;

	private string input = "";

	private string completionInput;

	private bool draftAutomatic;

	private bool draftConditional;

	private bool draftOutput;

	private Mode draftMode;

	private int cursor;

	private int anchor;

	private int firstVisible;

	private int suggestionIndex = -1;

	private int focusedControl;

	private MinecraftCommandSuggestionList completion;

	private MinecraftCommandSuggestionList cachedSuggestions;

	private string suggestionInput;

	private int suggestionCursor = -1;

	public float lastCloseTime = -1f;

	public bool IsEditing => editing != null;

	public int ExecutedThisTick { get; private set; }

	private int CurrentTick
	{
		get
		{
			if (!(redstone != null))
			{
				return ticks;
			}
			return redstone.TickCount;
		}
	}

	public static bool IsCommandBlock(string id)
	{
		if (!(id == "minecraft:command_block") && !(id == "minecraft:repeating_command_block"))
		{
			return id == "minecraft:chain_command_block";
		}
		return true;
	}

	public static Mode GetMode(string id)
	{
		if (!(id == "minecraft:chain_command_block"))
		{
			if (!(id == "minecraft:repeating_command_block"))
			{
				return Mode.Redstone;
			}
			return Mode.Auto;
		}
		return Mode.Sequence;
	}

	private static string BlockId(Mode mode)
	{
		return mode switch
		{
			Mode.Auto => "minecraft:repeating_command_block", 
			Mode.Sequence => "minecraft:chain_command_block", 
			_ => "minecraft:command_block", 
		};
	}

	private static string Value(MinecraftPlacedBlock block, string key, string fallback = "")
	{
		if (!(block != null) || !block.state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static bool Flag(MinecraftPlacedBlock block, string key, bool fallback = false)
	{
		return Value(block, key, fallback ? "true" : "false") == "true";
	}

	private static int Number(MinecraftPlacedBlock block, string key, int fallback = 0)
	{
		if (!int.TryParse(Value(block, key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return fallback;
		}
		return result;
	}

	private bool Valid(Data data)
	{
		if (data != null && data.block != null && world.BlockAt(data.block.cell) == data.block)
		{
			return IsCommandBlock(data.block.blockId);
		}
		return false;
	}

	private void Resolve()
	{
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (world == null)
		{
			world = GetComponent<MinecraftBlockWorld>();
		}
		if (redstone == null)
		{
			redstone = GetComponent<MinecraftRedstoneWorld>();
		}
		if (world != null && !subscribed)
		{
			world.Changed += Changed;
			subscribed = true;
		}
	}

	private void Awake()
	{
		Resolve();
	}

	private void OnDestroy()
	{
		if (subscribed && world != null)
		{
			world.Changed -= Changed;
		}
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			if (IsCommandBlock(placedBlock.blockId))
			{
				GetData(placedBlock);
			}
		}
		Data[] array = blocks.Values.ToArray();
		foreach (Data data in array)
		{
			if (Valid(data))
			{
				RefreshPower(data);
			}
		}
	}

	public void ExitMode()
	{
		CloseEditor();
		active = false;
	}

	public Data GetData(MinecraftPlacedBlock block)
	{
		if (block == null || !IsCommandBlock(block.blockId))
		{
			return null;
		}
		if (blocks.TryGetValue(block.cell, out var value) && value.block == block)
		{
			return value;
		}
		Data data = new Data
		{
			block = block,
			command = Value(block, "school:command_text"),
			name = Value(block, "school:command_name", "@"),
			lastOutput = Value(block, "school:command_output"),
			automatic = Flag(block, "school:command_auto", GetMode(block.blockId) == Mode.Sequence),
			powered = Flag(block, "school:command_powered"),
			conditionMet = Flag(block, "school:command_condition_met"),
			trackOutput = Flag(block, "school:command_track_output", MinecraftCommandRules.GetBool("send_command_feedback")),
			updateLastExecution = Flag(block, "school:command_update_last_execution", fallback: true),
			successCount = Number(block, "school:command_success"),
			lastExecution = Number(block, "school:command_last_execution", -1)
		};
		blocks[block.cell] = data;
		if (active && GetMode(block.blockId) != Mode.Sequence && (data.automatic || (GetMode(block.blockId) == Mode.Auto && data.powered)))
		{
			Schedule(data, sampleCondition: true);
		}
		RefreshPower(data);
		return data;
	}

	private static void Save(Data data)
	{
		if (!(data.block == null))
		{
			Dictionary<string, string> state = data.block.state;
			state["school:command_text"] = data.command;
			state["school:command_name"] = data.name;
			state["school:command_output"] = (data.trackOutput ? data.lastOutput : "");
			state["school:command_auto"] = (data.automatic ? "true" : "false");
			state["school:command_powered"] = (data.powered ? "true" : "false");
			state["school:command_condition_met"] = (data.conditionMet ? "true" : "false");
			state["school:command_track_output"] = (data.trackOutput ? "true" : "false");
			state["school:command_update_last_execution"] = (data.updateLastExecution ? "true" : "false");
			state["school:command_success"] = data.successCount.ToString(CultureInfo.InvariantCulture);
			state["school:command_last_execution"] = data.lastExecution.ToString(CultureInfo.InvariantCulture);
		}
	}

	private void Changed(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && IsCommandBlock(minecraftPlacedBlock.blockId))
		{
			RefreshPower(GetData(minecraftPlacedBlock));
		}
		else
		{
			blocks.Remove(cell);
		}
		Vector3Int[] array = neighbours;
		foreach (Vector3Int vector3Int in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(cell + vector3Int);
			if (minecraftPlacedBlock2 != null && IsCommandBlock(minecraftPlacedBlock2.blockId))
			{
				RefreshPower(GetData(minecraftPlacedBlock2));
			}
		}
	}

	private void RefreshPower(Data data)
	{
		if (!active || !Valid(data))
		{
			return;
		}
		bool flag = redstone != null && redstone.GetSignal(data.block.cell) > 0;
		if (flag != data.powered)
		{
			data.powered = flag;
			if (flag && !data.automatic && GetMode(data.block.blockId) != Mode.Sequence)
			{
				Schedule(data, sampleCondition: true);
			}
			Save(data);
		}
	}

	private bool MarkCondition(Data data)
	{
		data.conditionMet = true;
		if (Flag(data.block, "conditional"))
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(data.block.cell - MinecraftRedstoneWorld.Direction(Value(data.block, "facing", "north")));
			data.conditionMet = minecraftPlacedBlock != null && IsCommandBlock(minecraftPlacedBlock.blockId) && GetData(minecraftPlacedBlock).successCount > 0;
		}
		return data.conditionMet;
	}

	private void Schedule(Data data, bool sampleCondition)
	{
		if (sampleCondition)
		{
			MarkCondition(data);
		}
		if (data.due < 0)
		{
			data.due = CurrentTick + 1;
			data.order = nextOrder++;
		}
	}

	private void Success(Data data, int count)
	{
		count = Math.Max(0, count);
		if (data.successCount != count)
		{
			data.successCount = count;
			redstone?.NotifyAnalogChanged();
		}
	}

	public int ComparatorOutput(MinecraftPlacedBlock block)
	{
		Resolve();
		Data data = GetData(block);
		if (data != null)
		{
			return Mathf.Clamp(data.successCount, 0, 15);
		}
		return 0;
	}

	public void Tick()
	{
		Resolve();
		if (!active || manager == null || !manager.isMinecraftMode || manager.WorldPaused || ticking)
		{
			return;
		}
		ticks = ((redstone != null) ? redstone.TickCount : (ticks + 1));
		remainingWork = 65536;
		ExecutedThisTick = 0;
		ticking = true;
		try
		{
			Data[] array = (from d in blocks.Values
				where d.due >= 0 && d.due <= ticks
				orderby d.due, d.order
				select d).ToArray();
			foreach (Data data in array)
			{
				if (remainingWork <= 0)
				{
					break;
				}
				if (!Valid(data))
				{
					if (data.block != null)
					{
						blocks.Remove(data.block.cell);
					}
					continue;
				}
				remainingWork--;
				data.due = -1;
				Mode mode = GetMode(data.block.blockId);
				bool conditionMet = data.conditionMet;
				switch (mode)
				{
				case Mode.Auto:
					MarkCondition(data);
					if (conditionMet)
					{
						ExecuteHead(data);
					}
					else if (Flag(data.block, "conditional"))
					{
						Success(data, 0);
					}
					if (Valid(data) && (data.powered || data.automatic))
					{
						Schedule(data, sampleCondition: false);
					}
					break;
				case Mode.Redstone:
					if (conditionMet)
					{
						ExecuteHead(data);
					}
					else if (Flag(data.block, "conditional"))
					{
						Success(data, 0);
					}
					break;
				}
				Save(data);
			}
			if (remainingWork <= 0)
			{
				Debug.LogWarning("Command blocks reached the per-tick work limit; pending blocks resume next tick.");
			}
		}
		finally
		{
			ticking = false;
		}
	}

	private void ExecuteHead(Data data)
	{
		Vector3Int cell = data.block.cell;
		Vector3Int direction = MinecraftRedstoneWorld.Direction(Value(data.block, "facing", "north"));
		if (string.IsNullOrEmpty(data.command))
		{
			Success(data, 0);
		}
		else
		{
			Perform(data);
		}
		ExecuteChain(cell, direction);
	}

	private void ExecuteChain(Vector3Int cell, Vector3Int direction)
	{
		int num = MinecraftCommandRules.GetInt("max_command_sequence_length");
		int num2 = 0;
		while (num2 < num && remainingWork > 0)
		{
			num2++;
			remainingWork--;
			cell += direction;
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
			if (minecraftPlacedBlock == null || GetMode(minecraftPlacedBlock.blockId) != Mode.Sequence || !IsCommandBlock(minecraftPlacedBlock.blockId))
			{
				return;
			}
			Data data = GetData(minecraftPlacedBlock);
			Vector3Int vector3Int = MinecraftRedstoneWorld.Direction(Value(minecraftPlacedBlock, "facing", "north"));
			if (data.powered || data.automatic)
			{
				if (MarkCondition(data))
				{
					if (!Perform(data))
					{
						return;
					}
				}
				else if (Flag(minecraftPlacedBlock, "conditional"))
				{
					Success(data, 0);
				}
				Save(data);
			}
			direction = vector3Int;
		}
		if (num > 0)
		{
			Debug.LogWarning("Command block chain reached its maximum length (" + num + ").");
		}
	}

	private bool Perform(Data data)
	{
		if (data.lastExecution == ticks)
		{
			return false;
		}
		if (string.Equals(data.command, "Searge", StringComparison.OrdinalIgnoreCase))
		{
			data.lastOutput = "#itzlipofutzli";
			Success(data, 1);
			Save(data);
			return true;
		}
		int successCount = data.successCount;
		data.successCount = 0;
		if (!string.IsNullOrEmpty(data.command))
		{
			data.lastOutput = "";
			int executedThisTick = ExecutedThisTick + 1;
			ExecutedThisTick = executedThisTick;
			float num = Value(data.block, "facing", "north") switch
			{
				"north" => 180, 
				"west" => 90, 
				"south" => 0, 
				_ => 270, 
			};
			MinecraftCommandSource source = new MinecraftCommandSource
			{
				Position = MinecraftBlockWorld.CellOrigin(data.block.cell) + Vector3.one * 2.5f / 2f,
				Yaw = 0f - num,
				Pitch = 0f,
				Name = data.name,
				PermissionLevel = 2,
				ResultCallback = (MinecraftCommandResult result) =>
				{
					CaptureResult(data, result);
				},
				MessageSink = (string message) =>
				{
					MinecraftChatSystem.Instance?.AddMessage(message);
				}
			};
			try
			{
				new MinecraftCommandDispatcher(manager, source).Execute(data.command);
			}
			catch (Exception ex)
			{
				CaptureResult(data, new MinecraftCommandResult(success: false, "Command execution failed: " + ex.Message, 0));
				Debug.LogException(ex);
			}
		}
		if (successCount != data.successCount)
		{
			redstone?.NotifyAnalogChanged();
		}
		data.lastExecution = (data.updateLastExecution ? ticks : (-1));
		Save(data);
		return true;
	}

	private void CaptureResult(Data data, MinecraftCommandResult result)
	{
		if (result.success && data.successCount < int.MaxValue)
		{
			data.successCount++;
		}
		if (data.trackOutput && !string.IsNullOrEmpty(result.message))
		{
			if (!result.success || MinecraftCommandRules.GetBool("send_command_feedback"))
			{
				data.lastOutput = "[" + DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + "] " + result.message;
			}
			if (result.success && MinecraftCommandRules.GetBool("command_block_output"))
			{
				MinecraftChatSystem.Instance?.AddMessage("§7[" + data.name + ": " + result.message + "]");
			}
		}
	}

	public bool TryInteract(MinecraftPlacedBlock block, int requestedSlot = -1)
	{
		Resolve();
		if (block == null || !IsCommandBlock(block.blockId) || manager == null || !manager.isMinecraftMode || !MinecraftSessionOptions.CanUseGameMasterBlocks(manager) || manager.isSpectator)
		{
			return false;
		}
		if (IsEditing)
		{
			return true;
		}
		GetComponent<MinecraftInventory>()?.Close();
		GetComponent<MinecraftSigns>()?.CloseEditor();
		MinecraftChatSystem.Instance?.CloseChat();
		editing = GetData(block);
		input = ((editing.command.Length > 32500) ? editing.command.Substring(0, 32500) : editing.command);
		draftAutomatic = editing.automatic;
		draftConditional = Flag(block, "conditional");
		draftOutput = editing.trackOutput;
		draftMode = GetMode(block.blockId);
		cursor = (anchor = input.Length);
		firstVisible = 0;
		focusedControl = 0;
		openedFrame = Time.frameCount;
		Edited();
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		return true;
	}

	private void Update()
	{
		if (IsEditing)
		{
			Resolve();
			if (!Valid(editing) || manager == null || !manager.isMinecraftMode || !manager.isCreative || manager.isSpectator || manager.WorldPaused)
			{
				CloseEditor();
			}
		}
	}

	public void CloseEditor(bool save = false)
	{
		if (editing == null)
		{
			return;
		}
		manager?.ConsumeGuiCloseInput();
		Data data = editing;
		editing = null;
		lastCloseTime = Time.unscaledTime;
		if (!save || !Valid(data) || manager == null || !manager.isCreative)
		{
			return;
		}
		Mode mode = GetMode(data.block.blockId);
		bool automatic = data.automatic;
		int lastExecution = data.lastExecution;
		int due = data.due;
		long order = data.order;
		data.command = input;
		data.trackOutput = draftOutput;
		data.automatic = draftAutomatic;
		if (!data.trackOutput)
		{
			data.lastOutput = "";
		}
		Success(data, 0);
		Save(data);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(data.block.state);
		dictionary["conditional"] = (draftConditional ? "true" : "false");
		Vector3Int cell = data.block.cell;
		if (mode != draftMode)
		{
			world.SetBlockFromCommand(cell, BlockId(draftMode), dictionary);
			data = GetData(world.BlockAt(cell));
			if (data == null)
			{
				return;
			}
			data.due = -1;
			data.lastExecution = lastExecution;
		}
		else
		{
			world.UpdatePlacedState(data.block, dictionary);
			data.due = due;
			data.order = order;
		}
		if ((!automatic && data.automatic && !data.powered && draftMode != Mode.Sequence) || (mode != draftMode && draftMode == Mode.Auto && (data.powered || data.automatic)))
		{
			Schedule(data, sampleCondition: true);
		}
		Save(data);
		if (!string.IsNullOrEmpty(input))
		{
			MinecraftChatSystem.Instance?.AddMessage("Command set: " + input);
		}
	}

	private void Edited()
	{
		completion = null;
		completionInput = null;
		suggestionIndex = -1;
	}

	private void Caret(int value, bool selecting)
	{
		cursor = Mathf.Clamp(value, 0, input.Length);
		if (!selecting)
		{
			anchor = cursor;
		}
	}

	private void Insert(string text)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = text ?? "";
		foreach (char c in text2)
		{
			if (c >= ' ' && c != '\u007f' && c != '§')
			{
				stringBuilder.Append(c);
			}
		}
		int num = Math.Min(cursor, anchor);
		int num2 = Math.Max(cursor, anchor);
		string text3 = stringBuilder.ToString();
		int num3 = 32500 - (input.Length - num2 + num);
		if (text3.Length > num3)
		{
			text3 = text3.Substring(0, num3);
		}
		input = input.Substring(0, num) + text3 + input.Substring(num2);
		Caret(num + text3.Length, selecting: false);
		Edited();
	}

	private int WordEnd(int value, int direction)
	{
		if (direction < 0)
		{
			while (value > 0 && input[value - 1] == ' ')
			{
				value--;
			}
			while (value > 0 && input[value - 1] != ' ')
			{
				value--;
			}
		}
		else
		{
			while (value < input.Length && input[value] != ' ')
			{
				value++;
			}
			while (value < input.Length && input[value] == ' ')
			{
				value++;
			}
		}
		return value;
	}

	private MinecraftCommandSuggestionList Suggestions()
	{
		if (cachedSuggestions != null && suggestionInput == input && suggestionCursor == cursor)
		{
			return cachedSuggestions;
		}
		bool flag = input.StartsWith("/", StringComparison.Ordinal);
		MinecraftCommandSuggestionList minecraftCommandSuggestionList = MinecraftCommandSuggestions.Get(flag ? input : ("/" + input), cursor + ((!flag) ? 1 : 0), operatorSource: true);
		if (!flag)
		{
			minecraftCommandSuggestionList.start = Math.Max(0, minecraftCommandSuggestionList.start - 1);
			minecraftCommandSuggestionList.end = Math.Max(0, minecraftCommandSuggestionList.end - 1);
		}
		suggestionInput = input;
		suggestionCursor = cursor;
		cachedSuggestions = minecraftCommandSuggestionList;
		return minecraftCommandSuggestionList;
	}

	private void Complete(bool backwards)
	{
		if (completion == null)
		{
			completion = Suggestions();
			completionInput = input;
			suggestionIndex = (backwards ? completion.values.Count : (-1));
		}
		if (completion.values.Count != 0)
		{
			suggestionIndex = (suggestionIndex + ((!backwards) ? 1 : (-1)) + completion.values.Count) % completion.values.Count;
			string text = completion.values[suggestionIndex];
			input = completionInput.Substring(0, completion.start) + text + completionInput.Substring(completion.end);
			Caret(completion.start + text.Length, selecting: false);
		}
	}

	private void Keys(Event e)
	{
		if (e.type != EventType.KeyDown || Time.frameCount == openedFrame)
		{
			return;
		}
		bool flag = e.control || e.command;
		if (e.keyCode == KeyCode.Escape)
		{
			CloseEditor();
			e.Use();
			return;
		}
		if (e.keyCode == KeyCode.Tab)
		{
			if (focusedControl == 0 && Suggestions().values.Count > 0)
			{
				Complete(e.shift);
			}
			else
			{
				focusedControl = (focusedControl + ((!e.shift) ? 1 : 7)) % 8;
			}
			e.Use();
			return;
		}
		if (focusedControl >= 2)
		{
			if (e.keyCode == KeyCode.LeftArrow || e.keyCode == KeyCode.RightArrow)
			{
				int num = ((e.keyCode != KeyCode.LeftArrow) ? 1 : (-1));
				focusedControl = ((focusedControl >= 6) ? (6 + (focusedControl - 6 + num + 2) % 2) : ((focusedControl >= 3) ? (3 + (focusedControl - 3 + num + 3) % 3) : focusedControl));
				e.Use();
			}
			else if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.DownArrow)
			{
				bool flag2 = e.keyCode == KeyCode.DownArrow;
				focusedControl = ((!flag2) ? ((focusedControl >= 6) ? 3 : ((focusedControl < 3) ? 1 : 2)) : ((focusedControl == 2) ? 5 : ((focusedControl <= 5) ? 6 : 0)));
				e.Use();
			}
			return;
		}
		if (focusedControl == 1)
		{
			if (flag && e.keyCode == KeyCode.C)
			{
				GUIUtility.systemCopyBuffer = (draftOutput ? editing.lastOutput : "-");
			}
			else if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
			{
				CloseEditor(save: true);
			}
			e.Use();
			return;
		}
		if (e.keyCode == KeyCode.Escape)
		{
			CloseEditor();
		}
		else if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
		{
			CloseEditor(save: true);
		}
		else if (e.keyCode == KeyCode.Tab)
		{
			Complete(e.shift);
		}
		else if (flag && e.keyCode == KeyCode.A)
		{
			anchor = 0;
			cursor = input.Length;
		}
		else if (flag && (e.keyCode == KeyCode.C || e.keyCode == KeyCode.X))
		{
			GUIUtility.systemCopyBuffer = input.Substring(Math.Min(cursor, anchor), Math.Abs(cursor - anchor));
			if (e.keyCode == KeyCode.X)
			{
				Insert("");
			}
		}
		else if (flag && e.keyCode == KeyCode.V)
		{
			Insert(GUIUtility.systemCopyBuffer);
		}
		else if (e.keyCode == KeyCode.LeftArrow || e.keyCode == KeyCode.RightArrow)
		{
			int num2 = ((e.keyCode != KeyCode.LeftArrow) ? 1 : (-1));
			Caret(flag ? WordEnd(cursor, num2) : ((!e.shift && cursor != anchor) ? ((num2 < 0) ? Math.Min(cursor, anchor) : Math.Max(cursor, anchor)) : (cursor + num2)), e.shift);
			Edited();
		}
		else if (e.keyCode == KeyCode.Home || e.keyCode == KeyCode.End)
		{
			Caret((e.keyCode != KeyCode.Home) ? input.Length : 0, e.shift);
			Edited();
		}
		else if (e.keyCode == KeyCode.Backspace || e.keyCode == KeyCode.Delete)
		{
			if (cursor == anchor)
			{
				anchor = (flag ? WordEnd(cursor, (e.keyCode != KeyCode.Backspace) ? 1 : (-1)) : Mathf.Clamp(cursor + ((e.keyCode != KeyCode.Backspace) ? 1 : (-1)), 0, input.Length));
			}
			Insert("");
		}
		else if (!flag && e.character >= ' ' && e.character != '\u007f')
		{
			Insert(e.character.ToString());
		}
		e.Use();
	}

	private static void Fill(Rect rect, Color color)
	{
		Color color2 = GUI.color;
		GUI.color = color;
		GUI.DrawTexture(rect, Texture2D.whiteTexture);
		GUI.color = color2;
	}

	private static string Fit(string text, float width)
	{
		if (text.Length > 256)
		{
			text = text.Substring(0, 256);
		}
		while (text.Length > 0 && MinecraftGuiFont.Width(text) > width)
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text;
	}

	private void OnGUI()
	{
		if (!IsEditing || manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		Event current = Event.current;
		Keys(current);
		if (!IsEditing)
		{
			return;
		}
		int depth = GUI.depth;
		Matrix4x4 matrix = GUI.matrix;
		GUI.depth = -410;
		float num = MinecraftVideoOptions.GetGuiScale(Screen.width, Screen.height);
		float num2 = (float)Screen.width / num;
		float num3 = (float)Screen.height / num;
		GUI.matrix = Matrix4x4.Scale(new Vector3(num, num, 1f));
		try
		{
			Fill(new Rect(0f, 0f, num2, num3), new Color(0f, 0f, 0f, 0.7f));
			string text = "Set Console Command for Block";
			float num4 = num2 / 2f - 150f;
			MinecraftGuiFont.Draw(text, (num2 - MinecraftGuiFont.Width(text)) / 2f, 20f, 1f, Color.white);
			MinecraftGuiFont.Draw("Console Command", num4 + 1f, 40f, 1f, new Color32(160, 160, 160, byte.MaxValue), shadow: false);
			Rect bounds = new Rect(num4, 50f, 300f, 20f);
			MinecraftGuiWidgets.TextField(bounds, focusedControl == 0);
			firstVisible = Mathf.Clamp(firstVisible, Math.Max(0, cursor - 256), cursor);
			while (firstVisible < cursor && MinecraftGuiFont.Width(input.Substring(firstVisible, cursor - firstVisible)) > 288f)
			{
				firstVisible++;
			}
			string text2 = Fit(input.Substring(firstVisible), 290f);
			int num5 = Math.Max(firstVisible, Math.Min(cursor, anchor));
			int num6 = Math.Min(firstVisible + text2.Length, Math.Max(cursor, anchor));
			if (num6 > num5)
			{
				Fill(new Rect(num4 + 4f + MinecraftGuiFont.Width(input.Substring(firstVisible, num5 - firstVisible)), 55f, MinecraftGuiFont.Width(input.Substring(num5, num6 - num5)), 9f), new Color(0.25f, 0.35f, 0.9f));
			}
			MinecraftGuiFont.Draw(text2, num4 + 4f, 56f, 1f, new Color32(224, 224, 224, byte.MaxValue));
			if (focusedControl == 0 && ((int)(Time.unscaledTime * 2f) & 1) == 0)
			{
				Fill(new Rect(num4 + 4f + MinecraftGuiFont.Width(input.Substring(firstVisible, cursor - firstVisible)), 55f, 1f, 9f), Color.white);
			}
			if (current.type == EventType.MouseDown && bounds.Contains(current.mousePosition))
			{
				focusedControl = 0;
				int i;
				for (i = firstVisible; i < firstVisible + text2.Length && num4 + 4f + MinecraftGuiFont.Width(input.Substring(firstVisible, i - firstVisible + 1)) <= current.mousePosition.x; i++)
				{
				}
				Caret(i, current.shift);
				Edited();
				current.Use();
			}
			Rect bounds2 = new Rect(num4, 135f, 276f, 20f);
			MinecraftGuiFont.Draw("Previous Output", num4 + 1f, 125f, 1f, new Color32(160, 160, 160, byte.MaxValue), shadow: false);
			MinecraftGuiWidgets.TextField(bounds2, focusedControl == 1);
			MinecraftGuiFont.Draw(Fit(draftOutput ? editing.lastOutput : "-", 268f), num4 + 4f, 141f, 1f, new Color32(112, 112, 112, byte.MaxValue));
			if (current.type == EventType.MouseDown && bounds2.Contains(current.mousePosition))
			{
				focusedControl = 1;
				current.Use();
			}
			if (MinecraftGuiWidgets.CycleButton(new Rect(num2 / 2f + 130f, 135f, 20f, 20f), draftOutput ? "O" : "X", enabled: true, focusedControl == 2) != 0)
			{
				focusedControl = 2;
				draftOutput = !draftOutput;
			}
			int num7 = MinecraftGuiWidgets.CycleButton(new Rect(num2 / 2f - 154f, 165f, 100f, 20f), (draftMode == Mode.Sequence) ? "Chain" : ((draftMode == Mode.Auto) ? "Repeat" : "Impulse"), enabled: true, focusedControl == 3);
			if (num7 != 0)
			{
				focusedControl = 3;
				draftMode = (Mode)((int)(draftMode + num7 + 3) % 3);
			}
			if (MinecraftGuiWidgets.CycleButton(new Rect(num2 / 2f - 50f, 165f, 100f, 20f), draftConditional ? "Conditional" : "Unconditional", enabled: true, focusedControl == 4) != 0)
			{
				focusedControl = 4;
				draftConditional = !draftConditional;
			}
			if (MinecraftGuiWidgets.CycleButton(new Rect(num2 / 2f + 54f, 165f, 100f, 20f), draftAutomatic ? "Always Active" : "Needs Redstone", enabled: true, focusedControl == 5) != 0)
			{
				focusedControl = 5;
				draftAutomatic = !draftAutomatic;
			}
			float y = num3 / 4f + 132f;
			if (MinecraftGuiWidgets.Button(new Rect(num2 / 2f - 154f, y, 150f, 20f), "Done", enabled: true, focusedControl == 6))
			{
				CloseEditor(save: true);
				return;
			}
			if (MinecraftGuiWidgets.Button(new Rect(num2 / 2f + 4f, y, 150f, 20f), "Cancel", enabled: true, focusedControl == 7))
			{
				CloseEditor();
				return;
			}
			MinecraftCommandSuggestionList minecraftCommandSuggestionList = completion ?? Suggestions();
			int num8 = ((focusedControl == 0) ? Math.Min(5, minecraftCommandSuggestionList.values.Count) : 0);
			if (num8 > 0)
			{
				int num9 = Math.Max(0, suggestionIndex - num8 + 1);
				float num10 = Math.Min(290f, minecraftCommandSuggestionList.values.Skip(num9).Take(num8).Max((string s) => MinecraftGuiFont.Width(s)) + 4f);
				Fill(new Rect(num4 + 4f, 72f, num10, num8 * 10), new Color(0f, 0f, 0f, 0.95f));
				for (int num11 = 0; num11 < num8; num11++)
				{
					MinecraftGuiFont.Draw(Fit(minecraftCommandSuggestionList.values[num9 + num11], num10 - 4f), num4 + 6f, 73 + num11 * 10, 1f, (num9 + num11 == suggestionIndex) ? Color.yellow : new Color(0.7f, 0.7f, 0.7f), shadow: false);
				}
			}
		}
		finally
		{
			GUI.depth = depth;
			GUI.matrix = matrix;
		}
	}
}
