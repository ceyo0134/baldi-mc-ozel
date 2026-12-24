using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public sealed class MinecraftSigns : MonoBehaviour
{
	[Serializable]
	public sealed class FaceText
	{
		public string[] lines = new string[4] { "", "", "", "" };

		public string color = "black";

		public bool glowing;
	}

	private static readonly string[] dyeNames = new string[16]
	{
		"white", "orange", "magenta", "light_blue", "yellow", "lime", "pink", "gray", "light_gray", "cyan",
		"purple", "blue", "brown", "green", "red", "black"
	};

	private static readonly int[] dyeColors = new int[16]
	{
		16777215, 16738335, 16711935, 10141901, 16776960, 12582656, 16738740, 8421504, 13882323, 65535,
		10494192, 255, 9127187, 65280, 16711680, 0
	};

	private static readonly Vector3Int[] neighbours = new Vector3Int[6]
	{
		Vector3Int.up,
		Vector3Int.down,
		Vector3Int.left,
		Vector3Int.right,
		Vector3Int.back,
		Vector3Int.forward
	};

	private readonly Queue<Vector3Int> dirty = new Queue<Vector3Int>();

	private readonly HashSet<Vector3Int> queued = new HashSet<Vector3Int>();

	private readonly Dictionary<string, Texture2D> guiTextures = new Dictionary<string, Texture2D>();

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private MinecraftInventory inventory;

	private MinecraftPlacedBlock editing;

	private FaceText draft;

	private bool front;

	private bool subscribed;

	private int line;

	private int cursor;

	private int anchor;

	private int openedFrame;

	private bool doneFocused;

	public float lastCloseTime = -1f;

	public bool IsEditing => editing != null;

	public static bool IsSign(string id)
	{
		if (!string.IsNullOrEmpty(id) && id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			return id.EndsWith("_sign", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool IsHanging(string id)
	{
		if (IsSign(id))
		{
			return id.EndsWith("_hanging_sign", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool IsWallHanging(string id)
	{
		if (IsHanging(id))
		{
			return id.Contains("_wall_hanging_sign");
		}
		return false;
	}

	public static bool IsWall(string id)
	{
		if (IsSign(id))
		{
			return id.Contains("_wall_sign");
		}
		return false;
	}

	private static string Value(Dictionary<string, string> state, string key, string fallback)
	{
		if (state == null || !state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static string FaceKey(bool front)
	{
		if (!front)
		{
			return "school:sign_back";
		}
		return "school:sign_front";
	}

	public static int LineHeight(string id)
	{
		if (!IsHanging(id))
		{
			return 10;
		}
		return 9;
	}

	public static int LineWidth(string id)
	{
		if (!IsHanging(id))
		{
			return 90;
		}
		return 60;
	}

	private static bool HasText(FaceText text)
	{
		string[] lines = text.lines;
		for (int i = 0; i < lines.Length; i++)
		{
			if (!string.IsNullOrEmpty(lines[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static FaceText ReadFace(MinecraftPlacedBlock block, bool front)
	{
		FaceText faceText = null;
		if (block != null && block.state.TryGetValue(FaceKey(front), out var value))
		{
			try
			{
				faceText = JsonUtility.FromJson<FaceText>(value);
			}
			catch (ArgumentException)
			{
			}
		}
		if (faceText == null)
		{
			faceText = new FaceText();
		}
		if (faceText.lines == null)
		{
			faceText.lines = new string[4];
		}
		else if (faceText.lines.Length != 4)
		{
			Array.Resize(ref faceText.lines, 4);
		}
		for (int i = 0; i < 4; i++)
		{
			faceText.lines[i] = faceText.lines[i] ?? "";
		}
		if (Array.IndexOf(dyeNames, faceText.color) < 0)
		{
			faceText.color = "black";
		}
		return faceText;
	}

	public static Color TextColor(FaceText text, bool outline = false)
	{
		int num = Array.IndexOf(dyeNames, text.color);
		int num2 = dyeColors[(num < 0) ? 15 : num];
		if (outline && text.glowing && num2 == 0)
		{
			num2 = -988212;
		}
		Color result = new Color32((byte)(num2 >> 16), (byte)(num2 >> 8), (byte)num2, byte.MaxValue);
		if (!text.glowing || (outline && num != 15))
		{
			result = new Color(result.r * 0.4f, result.g * 0.4f, result.b * 0.4f, 1f);
		}
		return result;
	}

	public static float Angle(string id, Dictionary<string, string> state)
	{
		if (IsWall(id) || IsWallHanging(id))
		{
			return Value(state, "facing", "north") switch
			{
				"north" => 180, 
				"west" => 90, 
				"south" => 0, 
				_ => 270, 
			};
		}
		int.TryParse(Value(state, "rotation", "0"), out var result);
		return (float)result * 22.5f;
	}

	public static Matrix4x4 TextTransform(string id, Dictionary<string, string> state, bool front)
	{
		bool flag = IsHanging(id);
		Matrix4x4 matrix4x = Matrix4x4.TRS(new Vector3(0.5f, flag ? 0.9375f : 0.5f, 0.5f), Quaternion.AngleAxis(0f - Angle(id, state), Vector3.up), Vector3.one);
		if (flag)
		{
			matrix4x *= Matrix4x4.Translate(new Vector3(0f, -0.3125f, 0f));
		}
		else if (IsWall(id))
		{
			matrix4x *= Matrix4x4.Translate(new Vector3(0f, -0.3125f, -0.4375f));
		}
		if (!front)
		{
			matrix4x *= Matrix4x4.Rotate(Quaternion.AngleAxis(180f, Vector3.up));
		}
		matrix4x *= Matrix4x4.Translate(flag ? new Vector3(0f, -0.32f, 0.073f) : new Vector3(0f, 1f / 3f, 7f / 150f));
		float num = (flag ? 0.0140625f : (1f / 96f));
		return matrix4x * Matrix4x4.Scale(new Vector3(0f - num, 0f - num, num));
	}

	private static bool FrontFacing(MinecraftPlacedBlock block, Vector3 position)
	{
		Quaternion quaternion = Quaternion.AngleAxis(0f - Angle(block.blockId, block.state), Vector3.up);
		Vector3 vector = Vector3.one * 0.5f;
		if (IsWall(block.blockId))
		{
			vector += quaternion * new Vector3(0f, 0f, -0.4375f);
		}
		return Vector3.Dot(position / 2.5f - block.cell - vector, quaternion * Vector3.forward) >= 0f;
	}

	public static List<Bounds> CollisionBoxes(string id, Dictionary<string, string> state)
	{
		if (!IsWallHanging(id))
		{
			return new List<Bounds>();
		}
		bool flag = Value(state, "facing", "north") == "east" || Value(state, "facing", "north") == "west";
		return new List<Bounds>
		{
			new Bounds(new Vector3(0.5f, 0.9375f, 0.5f), new Vector3(flag ? 0.25f : 1f, 0.125f, flag ? 1f : 0.25f))
		};
	}

	private static bool SideSupport(MinecraftBlockWorld world, Vector3Int cell, Vector3Int toward, string facing)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + toward);
		if (minecraftPlacedBlock != null && IsWallHanging(minecraftPlacedBlock.blockId))
		{
			return MinecraftPlacementStates.Axis(Value(minecraftPlacedBlock.state, "facing", "north")) == MinecraftPlacementStates.Axis(facing);
		}
		return MinecraftDecorations.Support(world, cell, toward, center: false);
	}

	public static bool CanSurvive(MinecraftBlockWorld world, Vector3Int cell, string id, Dictionary<string, string> state)
	{
		if (!IsSign(id) || world == null)
		{
			return true;
		}
		if (IsWallHanging(id))
		{
			string text = Value(state, "facing", "north");
			Vector3Int vector3Int = MinecraftPlacementStates.Direction(MinecraftPlacementStates.Clockwise(text));
			if (!SideSupport(world, cell, vector3Int, text))
			{
				return SideSupport(world, cell, -vector3Int, text);
			}
			return true;
		}
		if (IsHanging(id))
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + Vector3Int.up);
			if (!(minecraftPlacedBlock != null) || !IsHanging(minecraftPlacedBlock.blockId))
			{
				return MinecraftDecorations.Support(world, cell, Vector3Int.up, center: true);
			}
			return true;
		}
		if (IsWall(id))
		{
			return MinecraftDecorations.Support(world, cell, -MinecraftPlacementStates.Direction(Value(state, "facing", "north")), center: true);
		}
		return MinecraftDecorations.Support(world, cell, Vector3Int.down, center: true);
	}

	public static Dictionary<string, string> ResolvePlacement(string id, Dictionary<string, string> state, Vector3 forward, Vector3 look, Vector3 hitNormal, Vector3Int cell, MinecraftBlockWorld world)
	{
		if (!IsSign(id))
		{
			return state;
		}
		if (IsWallHanging(id))
		{
			state = MinecraftBlockCatalog.State(id);
			string text = MinecraftPlacementStates.Face(hitNormal);
			string[] array = MinecraftPlacementStates.NearestLookingDirections(look, text);
			foreach (string direction in array)
			{
				if (!(MinecraftPlacementStates.Axis(direction) == "y") && !(MinecraftPlacementStates.Axis(direction) == MinecraftPlacementStates.Axis(text)))
				{
					state["facing"] = MinecraftPlacementStates.Opposite(direction);
					if (CanSurvive(world, cell, id, state))
					{
						return state;
					}
				}
			}
			return null;
		}
		if (state == null)
		{
			return null;
		}
		if (IsHanging(id))
		{
			bool flag = world != null && (world.GetComponent<MinecraftPlayerController>()?.isSneaking ?? false);
			bool flag2 = flag || !MinecraftDecorations.Support(world, cell, Vector3Int.up, center: false);
			string direction2 = MinecraftPairedBlocks.Facing(forward);
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + Vector3Int.up);
			if (minecraftPlacedBlock != null && IsHanging(minecraftPlacedBlock.blockId) && !flag)
			{
				float num = Angle(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state);
				if (Mathf.Approximately(num % 90f, 0f) && Mathf.Abs((Quaternion.AngleAxis(0f - num, Vector3.up) * Vector3.forward).x) > 0.5f == (MinecraftPlacementStates.Axis(direction2) == "x"))
				{
					flag2 = false;
				}
			}
			state["attached"] = (flag2 ? "true" : "false");
			state["rotation"] = MinecraftPlacementStates.RotationSegment(MinecraftPlacementStates.JavaYaw(flag2 ? forward : ((Vector3)MinecraftPlacementStates.Direction(direction2))) + 180f).ToString();
		}
		if (!CanSurvive(world, cell, id, state))
		{
			return null;
		}
		return state;
	}

	private void Resolve()
	{
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (world == null)
		{
			world = GetComponent<MinecraftBlockWorld>();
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
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			if (IsSign(placedBlock.blockId))
			{
				BuildVisual(placedBlock);
			}
		}
	}

	public void ExitMode()
	{
		CloseEditor();
		dirty.Clear();
		queued.Clear();
	}

	private void Queue(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && IsSign(minecraftPlacedBlock.blockId) && queued.Add(cell))
		{
			dirty.Enqueue(cell);
		}
	}

	private void Changed(Vector3Int cell)
	{
		Queue(cell);
		Vector3Int[] array = neighbours;
		foreach (Vector3Int vector3Int in array)
		{
			Queue(cell + vector3Int);
		}
	}

	private void Update()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode)
		{
			if (IsEditing)
			{
				CloseEditor();
			}
			return;
		}
		if (IsEditing && (world.BlockAt(editing.cell) != editing || manager.WorldPaused || manager.isSpectator || GetComponent<MinecraftPlayerStats>().IsDead || Vector3.Distance(base.transform.position, editing.transform.position + Vector3.one * 2.5f / 2f) > (world.EffectiveInteractionRange + 4f) * 2.5f))
		{
			CloseEditor();
		}
		if (manager.WorldPaused)
		{
			return;
		}
		for (int i = 0; i < 128; i++)
		{
			if (dirty.Count <= 0)
			{
				break;
			}
			Vector3Int vector3Int = dirty.Dequeue();
			queued.Remove(vector3Int);
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int);
			if (minecraftPlacedBlock == null || !IsSign(minecraftPlacedBlock.blockId))
			{
				continue;
			}
			if (!CanSurvive(world, vector3Int, minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
			{
				List<MinecraftItemStack> drops = MinecraftBlockCatalog.GetDrops(minecraftPlacedBlock.blockId, new MinecraftItemStack(), minecraftPlacedBlock.state);
				Vector3 worldPosition = minecraftPlacedBlock.transform.position + Vector3.one * 2.5f / 2f;
				bool num = Value(minecraftPlacedBlock.state, "waterlogged", "false") == "true";
				world.RemoveForPriming(minecraftPlacedBlock);
				if (num)
				{
					world.PlaceFromFalling(vector3Int, "minecraft:water", new Dictionary<string, string> { { "level", "0" } });
				}
				if (!MinecraftCommandRules.GetBool("block_drops"))
				{
					continue;
				}
				foreach (MinecraftItemStack item in drops)
				{
					MinecraftDroppedItem.SpawnAt(inventory, item, worldPosition);
				}
			}
			else
			{
				BuildVisual(minecraftPlacedBlock);
			}
		}
	}

	public static void BuildVisual(MinecraftPlacedBlock block)
	{
		if (!(block == null) && IsSign(block.blockId))
		{
			MinecraftSignVisual minecraftSignVisual = block.GetComponent<MinecraftSignVisual>();
			if (minecraftSignVisual == null)
			{
				minecraftSignVisual = block.gameObject.AddComponent<MinecraftSignVisual>();
			}
			minecraftSignVisual.Refresh(block);
		}
	}

	public void OnPlayerPlaced(MinecraftPlacedBlock block)
	{
		Resolve();
		if (!(block == null) && IsSign(block.blockId))
		{
			BuildVisual(block);
			if (Value(block.state, "school:sign_waxed", "false") != "true")
			{
				OpenEditor(block, isFront: true);
			}
		}
	}

	public bool TryInteract(MinecraftPlacedBlock block, int requestedSlot = -1)
	{
		Resolve();
		if (block == null || !IsSign(block.blockId) || manager == null || !manager.isMinecraftMode || manager.isSpectator)
		{
			return false;
		}
		if (IsEditing)
		{
			return true;
		}
		int slot = ((requestedSlot < 0) ? inventory.selected : requestedSlot);
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (IsHanging(slot2.id))
		{
			MinecraftBlockWorld.Target target = world.FindTarget();
			if (target?.placed == block && (IsWallHanging(block.blockId) ? (MinecraftPlacementStates.Axis(MinecraftPlacementStates.Face(target.normal)) != MinecraftPlacementStates.Axis(Value(block.state, "facing", "north"))) : (target.normal.y < -0.5f)))
			{
				return false;
			}
		}
		if (Value(block.state, "school:sign_waxed", "false") == "true")
		{
			MinecraftAudio.PlayAt(IsHanging(block.blockId) ? "block.hanging_sign.waxed_interact_fail" : "block.sign.waxed_interact_fail", block.transform.position);
			return true;
		}
		if (manager.isAdventure)
		{
			return false;
		}
		bool isFront = FrontFacing(block, base.transform.position);
		FaceText faceText = ReadFace(block, isFront);
		string text = null;
		if (slot2.id == "minecraft:honeycomb")
		{
			block.state["school:sign_waxed"] = "true";
			text = "item.honeycomb.wax_on";
		}
		else if (HasText(faceText))
		{
			string text2 = ((slot2.id.StartsWith("minecraft:", StringComparison.Ordinal) && slot2.id.EndsWith("_dye", StringComparison.Ordinal)) ? slot2.id.Substring(10, slot2.id.Length - 14) : "");
			if (Array.IndexOf(dyeNames, text2) >= 0 && faceText.color != text2)
			{
				faceText.color = text2;
				text = "item.dye.use";
			}
			else if (slot2.id == "minecraft:glow_ink_sac" && !faceText.glowing)
			{
				faceText.glowing = true;
				text = "item.glow_ink_sac.use";
			}
			else if (slot2.id == "minecraft:ink_sac" && faceText.glowing)
			{
				faceText.glowing = false;
				text = "item.ink_sac.use";
			}
		}
		if (text != null)
		{
			block.state[FaceKey(isFront)] = JsonUtility.ToJson(faceText);
			BuildVisual(block);
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			MinecraftAudio.PlayAt(text, block.transform.position);
			MinecraftSculk.Emit(11, block.transform.position, player: true);
			manager.minecraftController.TriggerSwing();
			return true;
		}
		OpenEditor(block, isFront);
		return true;
	}

	private void OpenEditor(MinecraftPlacedBlock block, bool isFront)
	{
		if (!(manager == null) && !manager.isAdventure && !manager.isSpectator && !manager.WorldPaused)
		{
			inventory.Close();
			MinecraftChatSystem.Instance?.CloseChat();
			editing = block;
			front = isFront;
			draft = ReadFace(block, isFront);
			line = (cursor = (anchor = 0));
			doneFocused = false;
			openedFrame = Time.frameCount;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
	}

	public void CloseEditor()
	{
		if (!(editing == null))
		{
			manager?.ConsumeGuiCloseInput();
			if (world != null && world.BlockAt(editing.cell) == editing)
			{
				editing.state[FaceKey(front)] = JsonUtility.ToJson(draft);
				BuildVisual(editing);
			}
			editing = null;
			draft = null;
			lastCloseTime = Time.unscaledTime;
		}
	}

	private void SetCaret(int value, bool selecting)
	{
		cursor = Mathf.Clamp(value, 0, draft.lines[line].Length);
		if (!selecting)
		{
			anchor = cursor;
		}
	}

	private void Insert(string value)
	{
		int num = Math.Min(cursor, anchor);
		int startIndex = Math.Max(cursor, anchor);
		string text = draft.lines[line];
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = value ?? "";
		foreach (char c in text2)
		{
			if (c >= ' ' && c != '\u007f' && c != '§' && c != '\r' && c != '\n')
			{
				stringBuilder.Append(c);
			}
		}
		string text3 = stringBuilder.ToString();
		while (text3.Length > 0 && MinecraftGuiFont.Width(text.Substring(0, num) + text3 + text.Substring(startIndex)) > (float)LineWidth(editing.blockId))
		{
			text3 = text3.Substring(0, text3.Length - 1);
		}
		draft.lines[line] = text.Substring(0, num) + text3 + text.Substring(startIndex);
		SetCaret(num + text3.Length, selecting: false);
	}

	private int WordEnd(int at, int direction)
	{
		string text = draft.lines[line];
		if (direction < 0)
		{
			while (at > 0 && text[at - 1] == ' ')
			{
				at--;
			}
			while (at > 0 && text[at - 1] != ' ')
			{
				at--;
			}
		}
		else
		{
			while (at < text.Length && text[at] != ' ')
			{
				at++;
			}
			while (at < text.Length && text[at] == ' ')
			{
				at++;
			}
		}
		return at;
	}

	private void HandleKeys(Event e)
	{
		if (e.type != EventType.KeyDown || Time.frameCount == openedFrame)
		{
			return;
		}
		if (e.keyCode == KeyCode.Tab)
		{
			doneFocused = true;
			e.Use();
		}
		else
		{
			if (doneFocused && e.keyCode == KeyCode.Space)
			{
				return;
			}
			string text = draft.lines[line];
			bool flag = e.control || e.command;
			if (e.keyCode == KeyCode.Escape)
			{
				CloseEditor();
				e.Use();
				return;
			}
			if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.DownArrow || e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
			{
				line = (line + ((e.keyCode != KeyCode.UpArrow) ? 1 : 3)) & 3;
				SetCaret(draft.lines[line].Length, selecting: false);
			}
			else if (flag && e.keyCode == KeyCode.A)
			{
				anchor = 0;
				cursor = text.Length;
			}
			else if (flag && (e.keyCode == KeyCode.C || e.keyCode == KeyCode.X))
			{
				GUIUtility.systemCopyBuffer = text.Substring(Math.Min(cursor, anchor), Math.Abs(cursor - anchor));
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
				int num = ((e.keyCode != KeyCode.LeftArrow) ? 1 : (-1));
				SetCaret(flag ? WordEnd(cursor, num) : ((!e.shift && cursor != anchor) ? ((num < 0) ? Math.Min(cursor, anchor) : Math.Max(cursor, anchor)) : (cursor + num)), e.shift);
			}
			else if (e.keyCode == KeyCode.Home || e.keyCode == KeyCode.End)
			{
				SetCaret((e.keyCode != KeyCode.Home) ? text.Length : 0, e.shift);
			}
			else if (e.keyCode == KeyCode.Backspace || e.keyCode == KeyCode.Delete)
			{
				if (cursor == anchor)
				{
					anchor = (flag ? WordEnd(cursor, (e.keyCode != KeyCode.Backspace) ? 1 : (-1)) : Mathf.Clamp(cursor + ((e.keyCode != KeyCode.Backspace) ? 1 : (-1)), 0, text.Length));
				}
				Insert("");
			}
			else if (!flag && e.character >= ' ' && e.character != '\u007f')
			{
				Insert(e.character.ToString());
			}
			e.Use();
		}
	}

	private static void Fill(Rect rect, Color color)
	{
		Color color2 = GUI.color;
		GUI.color = color;
		GUI.DrawTexture(rect, Texture2D.whiteTexture);
		GUI.color = color2;
	}

	private static string Wood(string id)
	{
		return id.Substring(10).Replace("_wall_hanging_sign", "").Replace("_hanging_sign", "")
			.Replace("_wall_sign", "")
			.Replace("_sign", "");
	}

	private void OnGUI()
	{
		if (!IsEditing || manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		Event current = Event.current;
		HandleKeys(current);
		if (!IsEditing)
		{
			return;
		}
		int depth = GUI.depth;
		GUI.depth = -400;
		Matrix4x4 matrix = GUI.matrix;
		float num = MinecraftVideoOptions.GetGuiScale(Screen.width, Screen.height);
		float num2 = (float)Screen.width / num;
		float num3 = (float)Screen.height / num;
		GUI.matrix = Matrix4x4.Scale(new Vector3(num, num, 1f));
		try
		{
			Fill(new Rect(0f, 0f, num2, num3), new Color(0f, 0f, 0f, 0.4f));
			bool flag = IsHanging(editing.blockId);
			string text = (flag ? "Edit Hanging Sign Message" : "Edit Sign Message");
			MinecraftGuiFont.Draw(text, (num2 - MinecraftGuiFont.Width(text)) / 2f, 40f, 1f, Color.white);
			string text2 = (flag ? "hanging_signs/" : "signs/") + Wood(editing.blockId);
			if (!guiTextures.TryGetValue(text2, out var value))
			{
				value = Resources.Load<Texture2D>("MinecraftSigns/" + text2);
				guiTextures[text2] = value;
			}
			float num4 = (flag ? 125 : 90);
			float num5 = (flag ? 1f : 0.9765628f);
			if (value != null)
			{
				if (flag)
				{
					GUI.DrawTexture(new Rect(num2 / 2f - 36f, num4 - 49f, 72f, 72f), value);
				}
				else
				{
					float num6 = (IsWall(editing.blockId) ? 12 : 26);
					GUI.DrawTextureWithTexCoords(new Rect(num2 / 2f - 46.8f, num4 - 23.7f, 93.6f, num6 * 3.9f), value, new Rect(0f, 1f - num6 / 26f, 1f, num6 / 26f));
				}
			}
			Color color = TextColor(draft);
			int num7 = LineHeight(editing.blockId);
			for (int i = 0; i < 4; i++)
			{
				string text3 = draft.lines[i];
				float num8 = num2 / 2f - MinecraftGuiFont.Width(text3, num5) / 2f;
				float y = num4 + (float)(i * num7 - 2 * num7) * num5;
				if (i == line && cursor != anchor)
				{
					int num9 = Math.Min(cursor, anchor);
					int num10 = Math.Max(cursor, anchor);
					Fill(new Rect(num8 + MinecraftGuiFont.Width(text3.Substring(0, num9), num5), y, MinecraftGuiFont.Width(text3.Substring(num9, num10 - num9), num5), 9f * num5), new Color(0.25f, 0.35f, 0.9f, 0.55f));
				}
				MinecraftGuiFont.Draw(text3, num8, y, num5, color, shadow: false);
				if (i == line && ((int)(Time.unscaledTime * 2f) & 1) == 0)
				{
					Fill(new Rect(num8 + MinecraftGuiFont.Width(text3.Substring(0, cursor), num5), y, 1f, 9f * num5), color);
				}
				if (current.type == EventType.MouseDown && new Rect(num2 / 2f - (float)LineWidth(editing.blockId) / 2f, y, LineWidth(editing.blockId), (float)num7 * num5).Contains(current.mousePosition))
				{
					doneFocused = false;
					line = i;
					int j;
					for (j = 0; j < text3.Length && num8 + MinecraftGuiFont.Width(text3.Substring(0, j + 1), num5) <= current.mousePosition.x; j++)
					{
					}
					SetCaret(j, current.shift);
					current.Use();
				}
			}
			if (MinecraftGuiWidgets.Button(new Rect(num2 / 2f - 100f, num3 / 4f + 144f, 200f, 20f), "Done", enabled: true, doneFocused))
			{
				CloseEditor();
			}
		}
		finally
		{
			GUI.matrix = matrix;
			GUI.depth = depth;
		}
	}
}
