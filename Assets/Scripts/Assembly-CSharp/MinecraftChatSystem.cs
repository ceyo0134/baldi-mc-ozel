using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class MinecraftChatSystem : MonoBehaviour
{
	private struct Line
	{
		public string text;

		public float time;
	}

	public static MinecraftChatSystem Instance;

	public bool isChatOpen;

	public string playerName = "Player";

	public float lastCloseTime = -1f;

	public bool saveChatDrafts;

	private readonly List<Line> messages = new List<Line>();

	private readonly List<string> history = new List<string>();

	private string input = "";

	private string historyDraft = "";

	private string savedDraft = "";

	private int cursor;

	private int anchor;

	private int historyIndex;

	private int scroll;

	private int openedFrame;

	private int suggestionIndex = -1;

	private string completionInput;

	private MinecraftCommandSuggestionList suggestions;

	private MinecraftCommandSuggestionList completionSuggestions;

	private bool suggestionsHidden;

	private bool tabCycles;

	private MinecraftCommandResult syntax;

	private bool syntaxChecked;

	private MinecraftIntegrationManager manager;

	private Texture2D background;

	public string InputText => input;

	public int Cursor => cursor;

	public IReadOnlyList<string> SentHistory => history;

	private bool SuggestionsVisible
	{
		get
		{
			if (!suggestionsHidden && suggestions != null)
			{
				return suggestions.values.Count > 0;
			}
			return false;
		}
	}

	private void Awake()
	{
		Instance = this;
		manager = GetComponent<MinecraftIntegrationManager>();
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
		if (background != null)
		{
			UnityEngine.Object.Destroy(background);
		}
	}

	private void Update()
	{
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (manager == null || !manager.isMinecraftMode)
		{
			if (isChatOpen)
			{
				CloseChat();
			}
			return;
		}
		MinecraftSigns component = GetComponent<MinecraftSigns>();
		if ((object)component != null && component.IsEditing)
		{
			return;
		}
		MinecraftCommandBlockEntities component2 = GetComponent<MinecraftCommandBlockEntities>();
		if ((object)component2 != null && component2.IsEditing)
		{
			return;
		}
		MinecraftInventory component3 = GetComponent<MinecraftInventory>();
		if (!manager.WorldPaused && !GetComponent<MinecraftPlayerStats>().IsDead && (!(component3 != null) || !component3.IsOpen) && !isChatOpen)
		{
			if (MinecraftOptions.GetKeyDown("chat"))
			{
				OpenChat(saveChatDrafts ? savedDraft : "");
			}
			else if (MinecraftOptions.GetKeyDown("command"))
			{
				OpenChat("/");
			}
		}
	}

	public void OpenChat(string initial = "")
	{
		MinecraftSigns component = GetComponent<MinecraftSigns>();
		if ((object)component != null && component.IsEditing)
		{
			return;
		}
		MinecraftCommandBlockEntities component2 = GetComponent<MinecraftCommandBlockEntities>();
		if ((object)component2 == null || !component2.IsEditing)
		{
			MinecraftInventory component3 = GetComponent<MinecraftInventory>();
			if ((!(manager != null) || (manager.isMinecraftMode && !manager.WorldPaused)) && (!(component3 != null) || !component3.IsOpen))
			{
				isChatOpen = true;
				SetInput(initial);
				historyIndex = history.Count;
				historyDraft = input;
				scroll = 0;
				openedFrame = Time.frameCount;
				CursorState(locked: false);
			}
		}
	}

	private static void CursorState(bool locked)
	{
		UnityEngine.Cursor.lockState = (locked ? CursorLockMode.Locked : CursorLockMode.None);
		UnityEngine.Cursor.visible = !locked;
	}

	public void CloseChat()
	{
		if (isChatOpen)
		{
			manager?.ConsumeGuiCloseInput();
			savedDraft = (saveChatDrafts ? input : "");
			isChatOpen = false;
			lastCloseTime = Time.unscaledTime;
			scroll = 0;
			completionInput = null;
			CursorState(locked: true);
		}
	}

	public void SetInput(string value, int caret = -1)
	{
		input = value ?? "";
		if (input.Length > 256)
		{
			input = input.Substring(0, 256);
		}
		cursor = (anchor = ((caret < 0) ? input.Length : Mathf.Clamp(caret, 0, input.Length)));
		Edited();
	}

	private void Edited()
	{
		completionInput = null;
		suggestionIndex = -1;
		suggestionsHidden = false;
		tabCycles = false;
		suggestions = MinecraftCommandSuggestions.Get(input, cursor);
		CheckSyntax();
	}

	private void CheckSyntax()
	{
		syntaxChecked = input.StartsWith("/") && manager != null && manager.isMinecraftMode;
		if (syntaxChecked)
		{
			syntax = new MinecraftCommandDispatcher(manager).ValidateCommandSyntax(input);
		}
	}

	public void AddMessage(string text)
	{
		string[] array = (text ?? "").Replace("\r", "").Split('\n');
		foreach (string text2 in array)
		{
			messages.Add(new Line
			{
				text = text2,
				time = Time.unscaledTime
			});
		}
		while (messages.Count > 100)
		{
			messages.RemoveAt(0);
		}
		if (!isChatOpen)
		{
			scroll = 0;
		}
	}

	public MinecraftCommandResult ExecuteCommand(string command)
	{
		MinecraftCommandResult result = new MinecraftCommandDispatcher(manager).Execute(command);
		if (!result.success)
		{
			AddMessage("§c" + result.message);
			if (result.cursor >= 0)
			{
				int num = Mathf.Clamp(result.cursor, 0, command.Length);
				string text = ((num > 10) ? "..." : "") + command.Substring(Mathf.Max(0, num - 10), Mathf.Min(num, 10));
				AddMessage("§7" + text + "§c" + command.Substring(num) + "§c<--[HERE]");
			}
		}
		else if (MinecraftCommandRules.GetBool("send_command_feedback") && !string.IsNullOrEmpty(result.message))
		{
			AddMessage(result.message);
		}
		return result;
	}

	public void Submit()
	{
		string text = Regex.Replace(input.Trim(), "\\s+", " ");
		if (text.Length > 256)
		{
			text = text.Substring(0, 256);
		}
		if (text.Length > 0)
		{
			if (history.Count == 0 || history[history.Count - 1] != text)
			{
				history.Add(text);
			}
			while (history.Count > 100)
			{
				history.RemoveAt(0);
			}
			if (text.StartsWith("/"))
			{
				ExecuteCommand(text);
			}
			else
			{
				AddMessage("<" + playerName + "> " + text);
			}
		}
		input = "";
		savedDraft = "";
		CloseChat();
	}

	private void MoveHistory(int amount)
	{
		int num = Mathf.Clamp(historyIndex + amount, 0, history.Count);
		if (num != historyIndex)
		{
			if (historyIndex == history.Count)
			{
				historyDraft = input;
			}
			historyIndex = num;
			SetInput((num == history.Count) ? historyDraft : history[num]);
		}
	}

	public bool Complete(bool backwards = false)
	{
		if (completionInput == null)
		{
			suggestions = MinecraftCommandSuggestions.Get(input, cursor);
			if (suggestions.values.Count == 0)
			{
				return false;
			}
			completionInput = input;
			completionSuggestions = suggestions;
			suggestionIndex = Math.Max(0, suggestionIndex);
		}
		else if (tabCycles)
		{
			suggestionIndex = (suggestionIndex + ((!backwards) ? 1 : (-1)) + completionSuggestions.values.Count) % completionSuggestions.values.Count;
		}
		MinecraftCommandSuggestionList minecraftCommandSuggestionList = completionSuggestions;
		string text = minecraftCommandSuggestionList.values[suggestionIndex];
		input = completionInput.Substring(0, minecraftCommandSuggestionList.start) + text + completionInput.Substring(minecraftCommandSuggestionList.end);
		cursor = (anchor = minecraftCommandSuggestionList.start + text.Length);
		suggestions = minecraftCommandSuggestionList;
		suggestionsHidden = false;
		tabCycles = true;
		CheckSyntax();
		return true;
	}

	private void NavigateSuggestions(int delta)
	{
		suggestionIndex = (Math.Max(0, suggestionIndex) + delta + suggestions.values.Count) % suggestions.values.Count;
		tabCycles = false;
	}

	private void Insert(string value)
	{
		value = new string(value.Where((char c) => c >= ' ' && c != '\u007f' && c != '§' && c != '\r' && c != '\n').ToArray());
		int num = Math.Min(cursor, anchor);
		int num2 = Math.Max(cursor, anchor);
		int num3 = 256 - (input.Length - (num2 - num));
		if (value.Length > num3)
		{
			value = value.Substring(0, Math.Max(0, num3));
		}
		input = input.Substring(0, num) + value + input.Substring(num2);
		cursor = (anchor = num + value.Length);
		Edited();
	}

	private void Delete(bool backwards, bool word)
	{
		if (cursor != anchor)
		{
			Insert("");
		}
		else if ((!backwards || cursor != 0) && (backwards || cursor != input.Length))
		{
			anchor = (word ? Word(cursor, (!backwards) ? 1 : (-1)) : (cursor + ((!backwards) ? 1 : (-1))));
			Insert("");
		}
	}

	private int Word(int from, int direction)
	{
		int i = from;
		if (direction < 0)
		{
			while (i > 0 && input[i - 1] == ' ')
			{
				i--;
			}
			while (i > 0 && input[i - 1] != ' ')
			{
				i--;
			}
		}
		else
		{
			for (; i < input.Length && input[i] != ' '; i++)
			{
			}
			for (; i < input.Length && input[i] == ' '; i++)
			{
			}
		}
		return i;
	}

	private void Key(Event e)
	{
		bool flag = e.control || e.command;
		switch (e.keyCode)
		{
		case KeyCode.Return:
		case KeyCode.KeypadEnter:
			Submit();
			e.Use();
			return;
		case KeyCode.Escape:
			if (SuggestionsVisible)
			{
				suggestionsHidden = true;
				completionInput = null;
			}
			else
			{
				CloseChat();
			}
			e.Use();
			return;
		case KeyCode.Tab:
			Complete(e.shift);
			e.Use();
			return;
		case KeyCode.UpArrow:
			if (SuggestionsVisible)
			{
				NavigateSuggestions(-1);
			}
			else
			{
				MoveHistory(-1);
			}
			e.Use();
			return;
		case KeyCode.DownArrow:
			if (SuggestionsVisible)
			{
				NavigateSuggestions(1);
			}
			else
			{
				MoveHistory(1);
			}
			e.Use();
			return;
		case KeyCode.PageUp:
			scroll += 19;
			e.Use();
			return;
		case KeyCode.PageDown:
			scroll = Math.Max(0, scroll - 19);
			e.Use();
			return;
		case KeyCode.Home:
			cursor = 0;
			if (!e.shift)
			{
				anchor = cursor;
			}
			Edited();
			e.Use();
			return;
		case KeyCode.End:
			cursor = input.Length;
			if (!e.shift)
			{
				anchor = cursor;
			}
			Edited();
			e.Use();
			return;
		case KeyCode.LeftArrow:
			cursor = (flag ? Word(cursor, -1) : Math.Max(0, cursor - 1));
			if (!e.shift)
			{
				anchor = cursor;
			}
			Edited();
			e.Use();
			return;
		case KeyCode.RightArrow:
			if (cursor == input.Length && !e.shift && !flag && suggestions != null && suggestions.values.Count > 0)
			{
				Complete();
			}
			else
			{
				cursor = (flag ? Word(cursor, 1) : Math.Min(input.Length, cursor + 1));
				if (!e.shift)
				{
					anchor = cursor;
				}
				Edited();
			}
			e.Use();
			return;
		case KeyCode.Backspace:
			Delete(backwards: true, flag);
			e.Use();
			return;
		case KeyCode.Delete:
			Delete(backwards: false, flag);
			e.Use();
			return;
		}
		if (flag)
		{
			if (e.keyCode == KeyCode.A)
			{
				anchor = 0;
				cursor = input.Length;
				e.Use();
				return;
			}
			if (e.keyCode == KeyCode.C || e.keyCode == KeyCode.X)
			{
				if (cursor != anchor)
				{
					GUIUtility.systemCopyBuffer = input.Substring(Math.Min(cursor, anchor), Math.Abs(cursor - anchor));
				}
				if (e.keyCode == KeyCode.X)
				{
					Insert("");
				}
				e.Use();
				return;
			}
			if (e.keyCode == KeyCode.V)
			{
				Insert(GUIUtility.systemCopyBuffer);
				e.Use();
				return;
			}
		}
		if (e.character >= ' ' && e.character != '\u007f' && !flag)
		{
			Insert(e.character.ToString());
			e.Use();
		}
	}

	private void OnGUI()
	{
		if (manager == null || !manager.isMinecraftMode || (manager.GameController != null && manager.GameController.IsLearningActive))
		{
			return;
		}
		GUI.depth = -1500;
		int guiScale = MinecraftVideoOptions.GetGuiScale(Screen.width, Screen.height);
		float num = (float)Screen.width / (float)guiScale;
		float num2 = (float)Screen.height / (float)guiScale;
		Matrix4x4 matrix = GUI.matrix;
		GUI.matrix = Matrix4x4.Scale(new Vector3(guiScale, guiScale, 1f));
		if (background == null)
		{
			background = new Texture2D(1, 1);
			background.SetPixel(0, 0, Color.white);
			background.Apply();
		}
		Event current = Event.current;
		if (isChatOpen && current.type == EventType.KeyDown)
		{
			if (Time.frameCount == openedFrame && (MinecraftOptions.MatchesKey("chat", current.keyCode) || MinecraftOptions.MatchesKey("command", current.keyCode)))
			{
				current.Use();
			}
			else
			{
				Key(current);
			}
		}
		if (isChatOpen && current.type == EventType.ScrollWheel)
		{
			if (SuggestionsVisible)
			{
				NavigateSuggestions((int)Mathf.Sign(current.delta.y));
			}
			else
			{
				scroll = Math.Max(0, scroll + (int)Mathf.Sign(current.delta.y) * (current.shift ? 1 : 7));
			}
			current.Use();
		}
		DrawMessages(Mathf.Min(320f, num - 4f), num2 - 40f, isChatOpen ? 20 : 10);
		if (isChatOpen)
		{
			float num3 = num2 - 12f;
			Fill(new Rect(2f, num2 - 14f, num - 4f, 12f), new Color(0f, 0f, 0f, 0.5f));
			string text = input;
			int i = 0;
			float num4;
			for (num4 = num - 8f; i < cursor && MinecraftGuiFont.Width(input.Substring(i, cursor - i)) > num4 - 3f; i++)
			{
			}
			text = input.Substring(i);
			while (text.Length > 0 && MinecraftGuiFont.Width(text) > num4)
			{
				text = text.Substring(0, text.Length - 1);
			}
			int num5 = Math.Max(i, Math.Min(cursor, anchor));
			int num6 = Math.Min(i + text.Length, Math.Max(cursor, anchor));
			if (num6 > num5)
			{
				Fill(new Rect(4f + MinecraftGuiFont.Width(input.Substring(i, num5 - i)), num3 - 1f, MinecraftGuiFont.Width(input.Substring(num5, num6 - num5)), 10f), new Color(0.2f, 0.3f, 0.8f, 0.7f));
			}
			MinecraftGuiFont.Draw(ColorSyntax(i, text.Length), 4f, num3, 1f, Color.white);
			if (((int)(Time.unscaledTime * 2f) & 1) == 0)
			{
				float x = 4f + MinecraftGuiFont.Width(input.Substring(i, cursor - i));
				Fill(new Rect(x, num3 - 1f, 1f, 9f), Color.white);
			}
			if ((current.type == EventType.MouseDown && current.mousePosition.y >= num2 - 15f) || (current.type == EventType.MouseDrag && current.button == 0))
			{
				int num7 = i;
				float num8 = current.mousePosition.x - 4f;
				for (int j = i; j <= i + text.Length && !(MinecraftGuiFont.Width(input.Substring(i, j - i)) > num8); j++)
				{
					num7 = j;
				}
				cursor = num7;
				if (current.type == EventType.MouseDown && !current.shift)
				{
					anchor = cursor;
				}
				Edited();
				current.Use();
			}
			DrawSuggestions(num, num2, i);
		}
		GUI.color = Color.white;
		GUI.matrix = matrix;
	}

	private void DrawMessages(float maxWidth, float bottom, int count)
	{
		List<Line> list = new List<Line>();
		foreach (Line message in messages)
		{
			foreach (string item in MinecraftGuiFont.Wrap(message.text, maxWidth - 4f))
			{
				list.Add(new Line
				{
					text = item,
					time = message.time
				});
			}
		}
		scroll = Mathf.Clamp(scroll, 0, Math.Max(0, list.Count - count));
		int num = 0;
		int num2 = list.Count - 1 - scroll;
		while (num2 >= 0 && num < count)
		{
			Line line = list[num2];
			float num3 = Time.unscaledTime - line.time;
			if (isChatOpen || !(num3 >= 10f))
			{
				float num4 = (isChatOpen ? 1f : Mathf.Clamp01((1f - num3 / 10f) * 10f));
				num4 *= num4;
				float num5 = bottom - (float)(num * 9);
				Fill(new Rect(0f, num5 - 1f, maxWidth + 4f, 9f), new Color(0f, 0f, 0f, 0.5f * num4));
				MinecraftGuiFont.Draw(line.text, 2f, num5, 1f, new Color(1f, 1f, 1f, num4));
				num++;
			}
			num2--;
		}
		if (isChatOpen && list.Count > count)
		{
			float num6 = count * 9;
			float num7 = num6 * (float)count / (float)list.Count;
			Fill(new Rect(maxWidth + 4f, bottom - num6 + 9f + num6 * (1f - (float)scroll / (float)Math.Max(1, list.Count - count)) - num7, 2f, num7), new Color(0.8f, 0.8f, 0.8f, 0.7f));
		}
	}

	private static bool KnownCommand(string value)
	{
		int num = value.IndexOf(' ');
		string command = ((num < 0) ? value.Substring(1) : value.Substring(1, num - 1));
		return MinecraftCommandDispatcher.Usage.Keys.Any((string k) => k.StartsWith(command, StringComparison.Ordinal));
	}

	private string ColorSyntax(int first, int length)
	{
		if (!input.StartsWith("/"))
		{
			return input.Substring(first, length);
		}
		List<MinecraftCommandToken> list;
		try
		{
			list = MinecraftCommandReader.Tokenize(input, tolerateIncomplete: true);
		}
		catch (MinecraftCommandException)
		{
			return "§c" + input.Substring(first, length);
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = "bead6";
		char c = '\0';
		for (int i = first; i < first + length; i++)
		{
			char c2 = 'f';
			for (int j = 1; j < list.Count; j++)
			{
				if (i >= list[j].start && i < list[j].end)
				{
					c2 = text[(j - 1) % text.Length];
					break;
				}
			}
			if (syntaxChecked && !syntax.success && syntax.cursor >= 0 && i >= syntax.cursor)
			{
				c2 = 'c';
			}
			if (!KnownCommand(input))
			{
				c2 = 'c';
			}
			if (c2 != c)
			{
				stringBuilder.Append('§').Append(c2);
				c = c2;
			}
			stringBuilder.Append(input[i]);
		}
		return stringBuilder.ToString();
	}

	private void DrawSuggestions(float width, float height, int first)
	{
		if (suggestionsHidden || suggestions == null || !input.StartsWith("/"))
		{
			return;
		}
		int num = Math.Min(10, suggestions.values.Count);
		float a = Mathf.Max(2f, 4f + MinecraftGuiFont.Width(input.Substring(first, Math.Max(0, Math.Min(suggestions.start, input.Length) - first))));
		if (num == 0)
		{
			bool flag = syntaxChecked && !syntax.success;
			string text = (flag ? syntax.message : suggestions.usage);
			if (!string.IsNullOrEmpty(text))
			{
				Fill(new Rect(2f, height - 28f, Mathf.Min(width - 4f, MinecraftGuiFont.Width(text) + 4f), 12f), new Color(0f, 0f, 0f, 0.7f));
				MinecraftGuiFont.Draw(text, 4f, height - 26f, 1f, flag ? new Color(1f, 0.33f, 0.33f) : Color.gray);
			}
			return;
		}
		int num2 = Math.Max(0, suggestionIndex - num + 1);
		float num3 = Mathf.Min(width - 4f, suggestions.values.Skip(num2).Take(num).Max((string v) => MinecraftGuiFont.Width(v)) + 4f);
		a = Mathf.Min(a, width - num3 - 2f);
		float num4 = height - 16f - (float)(num * 12);
		Fill(new Rect(a, num4, num3, num * 12), new Color(0f, 0f, 0f, 0.8f));
		for (int num5 = 0; num5 < num; num5++)
		{
			int num6 = num5 + num2;
			bool flag2 = num6 == Math.Max(0, suggestionIndex);
			Rect rect = new Rect(a, num4 + (float)(num5 * 12), num3, 12f);
			if (flag2)
			{
				Fill(rect, new Color(0.25f, 0.25f, 0.25f, 1f));
			}
			MinecraftGuiFont.Draw(suggestions.values[num6], a + 2f, rect.y + 2f, 1f, flag2 ? Color.yellow : new Color(0.67f, 0.67f, 0.67f), shadow: false);
			if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
			{
				completionInput = input;
				completionSuggestions = suggestions;
				suggestionIndex = num6;
				tabCycles = false;
				Complete();
				Event.current.Use();
			}
		}
	}

	private void Fill(Rect rect, Color color)
	{
		GUI.color = color;
		GUI.DrawTexture(rect, background);
		GUI.color = Color.white;
	}
}
