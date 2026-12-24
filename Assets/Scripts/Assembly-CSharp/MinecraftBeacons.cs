using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftBeacons : MonoBehaviour
{
	private sealed class Section
	{
		public Color color;

		public int height = 1;
	}

	private sealed class BeamVisual
	{
		public GameObject inner;

		public GameObject glow;

		public Mesh innerMesh;

		public Mesh glowMesh;

		public Material innerMaterial;

		public Material glowMaterial;
	}

	private sealed class Beacon
	{
		public MinecraftPlacedBlock block;

		public int levels;

		public int lastY = -65;

		public int top;

		public int nativeCeiling = int.MaxValue;

		public bool columnDirty = true;

		public string primary;

		public string secondary;

		public List<Section> sections = new List<Section>();

		public List<Section> checking = new List<Section>();

		public readonly List<BeamVisual> visuals = new List<BeamVisual>();
	}

	private static readonly string[][] Effects = new string[4][]
	{
		new string[2] { "speed", "haste" },
		new string[2] { "resistance", "jump_boost" },
		new string[1] { "strength" },
		new string[1] { "regeneration" }
	};

	private static readonly string[] PaymentIds = new string[5] { "netherite_ingot", "emerald", "diamond", "gold_ingot", "iron_ingot" };

	private readonly Dictionary<Vector3Int, Beacon> beacons = new Dictionary<Vector3Int, Beacon>();

	private readonly Dictionary<Vector2Int, SortedSet<int>> columnHeights = new Dictionary<Vector2Int, SortedSet<int>>();

	private readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private MinecraftInventory inventory;

	private MinecraftInventoryUI ui;

	private Beacon session;

	private MinecraftItemStack payment = new MinecraftItemStack();

	private string selectedPrimary;

	private string selectedSecondary;

	private bool initialized;

	private long ticks;

	public bool IsOpen => session != null;

	public int ActiveLevels
	{
		get
		{
			if (session == null)
			{
				return 0;
			}
			return session.levels;
		}
	}

	private void Awake()
	{
		Resolve();
		if (world != null)
		{
			world.Changed += Changed;
		}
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
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (ui == null)
		{
			ui = GetComponent<MinecraftInventoryUI>();
		}
	}

	private void Initialize()
	{
		Resolve();
		if (initialized)
		{
			return;
		}
		initialized = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			if (placedBlock != null)
			{
				Index(placedBlock.cell, placedBlock);
			}
		}
	}

	private void Index(Vector3Int cell, MinecraftPlacedBlock block)
	{
		Vector2Int key = new Vector2Int(cell.x, cell.z);
		if (!columnHeights.TryGetValue(key, out var value))
		{
			value = (columnHeights[key] = new SortedSet<int>());
		}
		if (block == null)
		{
			value.Remove(cell.y);
		}
		else
		{
			value.Add(cell.y);
		}
		Beacon value3;
		if (block != null && block.blockId == "minecraft:beacon")
		{
			if (!beacons.TryGetValue(cell, out var value2) || value2.block != block)
			{
				if (value2 != null)
				{
					Sound(cell, "block.beacon.deactivate");
					Dispose(value2);
				}
				beacons[cell] = new Beacon
				{
					block = block
				};
			}
		}
		else if (beacons.TryGetValue(cell, out value3))
		{
			if (session == value3)
			{
				inventory.Close();
			}
			Sound(cell, "block.beacon.deactivate");
			Dispose(value3);
			beacons.Remove(cell);
		}
		foreach (KeyValuePair<Vector3Int, Beacon> beacon in beacons)
		{
			if (beacon.Key.x == cell.x && beacon.Key.z == cell.z)
			{
				beacon.Value.columnDirty = true;
			}
		}
	}

	private void Changed(Vector3Int cell)
	{
		if (initialized)
		{
			Index(cell, world.BlockAt(cell));
		}
	}

	public void OnCellChanged(Vector3Int cell)
	{
		Initialize();
		Index(cell, world.BlockAt(cell));
	}

	public void OnPlaced(MinecraftPlacedBlock block)
	{
		if (!(block == null))
		{
			Initialize();
			Index(block.cell, block);
		}
	}

	public void Tick()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		Initialize();
		ticks++;
		Beacon[] array = beacons.Values.ToArray();
		foreach (Beacon beacon in array)
		{
			if (beacon.block == null || world.BlockAt(beacon.block.cell) != beacon.block)
			{
				Vector3Int[] array2 = (from p in beacons
					where p.Value == beacon
					select p.Key).ToArray();
				if (session == beacon)
				{
					inventory.Close();
				}
				Dispose(beacon);
				Vector3Int[] array3 = array2;
				foreach (Vector3Int vector3Int in array3)
				{
					Sound(vector3Int, "block.beacon.deactivate");
					beacons.Remove(vector3Int);
				}
			}
			else
			{
				Scan(beacon);
			}
		}
	}

	private void Scan(Beacon beacon)
	{
		Vector3Int cell = beacon.block.cell;
		if (beacon.columnDirty)
		{
			beacon.columnDirty = false;
			beacon.nativeCeiling = NativeCeiling(cell);
			beacon.top = ((columnHeights.TryGetValue(new Vector2Int(cell.x, cell.z), out var value) && value.Count > 0) ? Math.Max(cell.y, value.Max) : cell.y);
			if (beacon.nativeCeiling != int.MaxValue)
			{
				beacon.top = Math.Max(beacon.top, beacon.nativeCeiling);
			}
			beacon.lastY = cell.y - 1;
		}
		int num;
		if (beacon.lastY < cell.y)
		{
			num = cell.y;
			beacon.checking = new List<Section>();
			beacon.lastY = num - 1;
		}
		else
		{
			num = beacon.lastY + 1;
		}
		Section section = ((beacon.checking.Count == 0) ? null : beacon.checking[beacon.checking.Count - 1]);
		for (int i = 0; i < 10; i++)
		{
			if (num > beacon.top)
			{
				break;
			}
			MinecraftPlacedBlock block = world.BlockAt(new Vector3Int(cell.x, num, cell.z));
			if (num >= beacon.nativeCeiling)
			{
				beacon.checking.Clear();
				beacon.lastY = beacon.top;
				break;
			}
			if (TryBeamColor(block, out var color))
			{
				if (beacon.checking.Count <= 1)
				{
					section = new Section
					{
						color = color
					};
					beacon.checking.Add(section);
				}
				else if (section.color == color)
				{
					section.height++;
				}
				else
				{
					section = new Section
					{
						color = Average(section.color, color)
					};
					beacon.checking.Add(section);
				}
			}
			else
			{
				if (section == null || StopsBeam(block))
				{
					beacon.checking.Clear();
					beacon.lastY = beacon.top;
					break;
				}
				section.height++;
			}
			num++;
			beacon.lastY++;
		}
		int levels = beacon.levels;
		if (ticks % 80 == 0L)
		{
			if (beacon.sections.Count > 0)
			{
				beacon.levels = PyramidLevels(cell);
			}
			if (beacon.levels > 0 && beacon.sections.Count > 0)
			{
				ApplyEffects(beacon);
				Sound(cell, "block.beacon.ambient");
			}
		}
		if (levels != beacon.levels && beacon.lastY < beacon.top)
		{
			RebuildBeam(beacon);
		}
		if (beacon.lastY >= beacon.top)
		{
			beacon.lastY = -65;
			bool flag = beacon.sections.Count != beacon.checking.Count;
			int num2 = 0;
			while (!flag && num2 < beacon.sections.Count)
			{
				flag = beacon.sections[num2].color != beacon.checking[num2].color || beacon.sections[num2].height != beacon.checking[num2].height;
				num2++;
			}
			beacon.sections = beacon.checking;
			if (flag || levels != beacon.levels)
			{
				RebuildBeam(beacon);
			}
			if (levels == 0 && beacon.levels > 0)
			{
				Sound(cell, "block.beacon.activate");
			}
			else if (levels > 0 && beacon.levels == 0)
			{
				Sound(cell, "block.beacon.deactivate");
			}
		}
	}

	private int NativeCeiling(Vector3Int cell)
	{
		float num = 2.5f;
		Vector3 origin = MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0.001f, 0.5f) * num;
		int num2 = int.MaxValue;
		MinecraftSchoolTiles component = GetComponent<MinecraftSchoolTiles>();
		RaycastHit[] array = Physics.RaycastAll(origin, Vector3.up, Mathf.Max(0f, (float)(320 - cell.y) * num), -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit hit = array[i];
			if (!(hit.collider.GetComponentInParent<MinecraftPlacedBlock>() != null) && !(component == null) && component.TryGetTarget(hit, out var _))
			{
				num2 = Math.Min(num2, Mathf.FloorToInt(hit.point.y / num));
			}
		}
		return num2;
	}

	private static bool StopsBeam(MinecraftPlacedBlock block)
	{
		if (block == null || block.blockId == "minecraft:bedrock")
		{
			return false;
		}
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(block.blockId);
		if (minecraftBlockDefinition == null)
		{
			return false;
		}
		if (minecraftBlockDefinition.blockClass == "TintedGlassBlock")
		{
			return true;
		}
		if (minecraftBlockDefinition.noOcclusion || MinecraftBlockCatalog.HasTag(block.blockId, "leaves"))
		{
			return false;
		}
		Vector3Int[] array = new Vector3Int[6]
		{
			Vector3Int.down,
			Vector3Int.up,
			Vector3Int.left,
			Vector3Int.right,
			Vector3Int.back,
			Vector3Int.forward
		};
		foreach (Vector3Int direction in array)
		{
			if (!MinecraftBlockConnections.IsFaceSolid(block.blockId, block.state, direction))
			{
				return false;
			}
		}
		return true;
	}

	private static bool TryBeamColor(MinecraftPlacedBlock block, out Color color)
	{
		color = Color.white;
		if (block == null)
		{
			return false;
		}
		if (block.blockId == "minecraft:beacon")
		{
			color = MinecraftBanner.DyeColor("white");
			return true;
		}
		string text = block.blockId.Replace("minecraft:", "");
		string text2 = null;
		if (text.EndsWith("_stained_glass_pane", StringComparison.Ordinal))
		{
			text2 = text.Substring(0, text.Length - 19);
		}
		else if (text.EndsWith("_stained_glass", StringComparison.Ordinal))
		{
			text2 = text.Substring(0, text.Length - 14);
		}
		if (text2 == null)
		{
			return false;
		}
		color = MinecraftBanner.DyeColor(text2);
		return true;
	}

	private static Color Average(Color a, Color b)
	{
		return new Color(Mathf.Floor((a.r + b.r) * 255f / 2f) / 255f, Mathf.Floor((a.g + b.g) * 255f / 2f) / 255f, Mathf.Floor((a.b + b.b) * 255f / 2f) / 255f, 1f);
	}

	private int PyramidLevels(Vector3Int cell)
	{
		int result = 0;
		for (int i = 1; i <= 4 && cell.y - i >= -64; i++)
		{
			bool flag = true;
			for (int j = -i; (j <= i) & flag; j++)
			{
				for (int k = -i; k <= i; k++)
				{
					MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + new Vector3Int(j, -i, k));
					if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "beacon_base_blocks"))
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				break;
			}
			result = i;
		}
		return result;
	}

	private void ApplyEffects(Beacon beacon)
	{
		if (beacon.primary == null)
		{
			return;
		}
		MinecraftPlayerController minecraftController = manager.minecraftController;
		if (minecraftController == null || minecraftController.Simulation == null)
		{
			return;
		}
		float num = beacon.levels * 10 + 10;
		float num2 = 2.5f;
		Vector3 vector = beacon.block.cell - Vector3.one * num;
		Vector3 vector2 = beacon.block.cell + Vector3.one * (num + 1f) + Vector3.up * 384f;
		Bounds bounds = new Bounds(minecraftController.transform.position / num2 + Vector3.up * (float)minecraftController.Simulation.Height / 2f, new Vector3(0.6f, (float)minecraftController.Simulation.Height, 0.6f));
		if (new Bounds((vector + vector2) / 2f, vector2 - vector).Intersects(bounds))
		{
			int durationTicks = (9 + beacon.levels * 2) * 20;
			MinecraftPlayerEffects component = GetComponent<MinecraftPlayerEffects>();
			component.Give(beacon.primary, durationTicks, (beacon.levels >= 4 && beacon.primary == beacon.secondary) ? 1 : 0, hideParticles: false, ambient: true);
			if (beacon.levels >= 4 && beacon.secondary != null && beacon.secondary != beacon.primary)
			{
				component.Give(beacon.secondary, durationTicks, 0, hideParticles: false, ambient: true);
			}
		}
	}

	public bool TryInteract(MinecraftPlacedBlock block)
	{
		Resolve();
		if (block == null || block.blockId != "minecraft:beacon" || manager == null || !manager.isMinecraftMode || manager.InputBlocked || manager.isSpectator)
		{
			return false;
		}
		Initialize();
		Index(block.cell, block);
		inventory.Close();
		session = beacons[block.cell];
		selectedPrimary = session.primary;
		selectedSecondary = session.secondary;
		inventory.Open();
		ui?.SetRecipeBook(open: false);
		return true;
	}

	public void CloseSession()
	{
		session = null;
		selectedPrimary = (selectedSecondary = null);
		if (!payment.IsEmpty)
		{
			MinecraftItemStack stack = payment;
			payment = new MinecraftItemStack();
			inventory?.Drop(stack);
		}
	}

	public void ExitMode()
	{
		CloseSession();
		foreach (Beacon value in beacons.Values)
		{
			SetBeamVisible(value, visible: false);
		}
	}

	private void Update()
	{
		if (!IsOpen)
		{
			return;
		}
		Resolve();
		if (!manager.isMinecraftMode || !inventory.IsOpen || session.block == null || world.BlockAt(session.block.cell) != session.block)
		{
			inventory.Close();
			return;
		}
		MinecraftPlayerController minecraftController = manager.minecraftController;
		Vector3 vector = minecraftController.transform.position / 2.5f + Vector3.up * minecraftController.EyeHeight;
		Bounds bounds = new Bounds(session.block.cell + Vector3.one * 0.5f, Vector3.one);
		float num = world.EffectiveInteractionRange + 4f;
		if ((bounds.ClosestPoint(vector) - vector).sqrMagnitude >= num * num)
		{
			inventory.Close();
		}
	}

	public void DrawGUI()
	{
		Resolve();
		if (session == null)
		{
			return;
		}
		float scale = MinecraftDeathScreen.GuiScale(Screen.width, Screen.height);
		float left = Mathf.Floor(((float)Screen.width - 230f * scale) / 2f);
		float top = Mathf.Floor(((float)Screen.height - 219f * scale) / 2f);
		Func<float, float, float, float, Rect> func = (float x, float y, float w, float h) => new Rect(left + x * scale, top + y * scale, w * scale, h * scale);
		MinecraftInventoryUI.Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.6f));
		Texture2D texture2D = Texture("beacon");
		if (texture2D != null)
		{
			GUI.DrawTextureWithTexCoords(func(0f, 0f, 230f, 219f), texture2D, new Rect(0f, 37f / 256f, 115f / 128f, 219f / 256f));
		}
		CenterText("Primary Power", left + 62f * scale, top + 10f * scale, scale, new Color(0.88f, 0.88f, 0.88f));
		CenterText("Secondary Power", left + 169f * scale, top + 10f * scale, scale, new Color(0.88f, 0.88f, 0.88f));
		string tooltip = null;
		for (int num = 0; num < 3; num++)
		{
			string[] array = Effects[num];
			int num2 = array.Length * 22 + (array.Length - 1) * 2;
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				string text = array[num3];
				bool flag = num < session.levels;
				if (Button(func(76 + num3 * 24 - num2 / 2, 22 + num * 25, 22f, 22f), text, flag, selectedPrimary == text, scale, ref tooltip, EffectName(text)))
				{
					selectedPrimary = text;
					if (selectedSecondary != text)
					{
						selectedSecondary = null;
					}
				}
			}
		}
		if (Button(func(144f, 47f, 22f, 22f), "regeneration", session.levels >= 4, selectedSecondary == "regeneration", scale, ref tooltip, "Regeneration"))
		{
			selectedSecondary = "regeneration";
		}
		if (selectedPrimary != null && Button(func(168f, 47f, 22f, 22f), selectedPrimary, session.levels >= 4, selectedSecondary == selectedPrimary, scale, ref tooltip, EffectName(selectedPrimary) + " II"))
		{
			selectedSecondary = selectedPrimary;
		}
		float[] array2 = new float[5] { 20f, 41f, 63f, 86f, 108f };
		for (int num4 = 0; num4 < PaymentIds.Length; num4++)
		{
			MinecraftInventoryUI.DrawStack(new MinecraftItemStack(PaymentIds[num4]), func(array2[num4], 109f, 16f, 16f), scale, count: false);
		}
		Rect rect = func(136f, 110f, 16f, 16f);
		MinecraftInventoryUI.DrawStack(payment, rect, scale);
		if (rect.Contains(Event.current.mousePosition))
		{
			MinecraftInventoryUI.Fill(rect, new Color(1f, 1f, 1f, 0.35f));
			if (!payment.IsEmpty)
			{
				tooltip = payment.DisplayName;
			}
			HandlePayment();
		}
		if (Button(func(164f, 107f, 22f, 22f), "confirm", !payment.IsEmpty && selectedPrimary != null, selected: false, scale, ref tooltip, "Done"))
		{
			Confirm();
			inventory.Close();
			return;
		}
		if (Button(func(190f, 107f, 22f, 22f), "cancel", enabled: true, selected: false, scale, ref tooltip, "Cancel"))
		{
			inventory.Close();
			return;
		}
		int num5 = ui.DrawPlayerSlots(left + 28f * scale, top + 53f * scale, scale);
		Event current = Event.current;
		if (num5 >= 0 && current.type == EventType.MouseDown && current.shift)
		{
			MinecraftItemStack slot = inventory.GetSlot(num5);
			if (payment.IsEmpty && IsPayment(slot) && slot.count == 1)
			{
				payment = inventory.Remove(num5, 1);
			}
			else
			{
				MoveStack(slot, (num5 < 9) ? Enumerable.Range(9, 27) : Enumerable.Range(0, 9));
			}
			inventory.NotifyChanged();
			current.Use();
		}
		else if (num5 >= 0 && current.type == EventType.MouseDown && current.clickCount == 2 && !inventory.carried.IsEmpty)
		{
			MinecraftItemStack carried = inventory.carried;
			for (int num6 = 0; num6 < 36; num6++)
			{
				if (carried.count >= carried.MaxStack)
				{
					break;
				}
				if (inventory.GetSlot(num6).CanStackWith(carried))
				{
					carried.count += inventory.Remove(num6, carried.MaxStack - carried.count).count;
				}
			}
			if (payment.CanStackWith(carried) && carried.count < carried.MaxStack)
			{
				carried.count++;
				payment = new MinecraftItemStack();
			}
			inventory.NotifyChanged();
			current.Use();
		}
		ui.HandlePlayerSlots(num5, !func(0f, 0f, 230f, 219f).Contains(current.mousePosition));
		if (!inventory.carried.IsEmpty)
		{
			MinecraftInventoryUI.DrawStack(inventory.carried, new Rect(current.mousePosition.x - 8f * scale, current.mousePosition.y - 8f * scale, 16f * scale, 16f * scale), scale);
		}
		else
		{
			if (num5 >= 0 && !inventory.GetSlot(num5).IsEmpty)
			{
				tooltip = MinecraftInventoryUI.BasicTooltip(inventory.GetSlot(num5));
			}
			if (tooltip != null)
			{
				Tooltip(tooltip, current.mousePosition, scale);
			}
		}
		inventory.TextFieldFocused = false;
	}

	private static bool IsPayment(MinecraftItemStack stack)
	{
		if (stack != null && !stack.IsEmpty)
		{
			return PaymentIds.Contains(stack.id.Replace("minecraft:", ""));
		}
		return false;
	}

	private void HandlePayment()
	{
		Event current = Event.current;
		if (current.type == EventType.MouseDown && (current.button == 0 || current.button == 1))
		{
			if (current.shift)
			{
				if (!payment.IsEmpty)
				{
					MoveStack(payment, Enumerable.Range(0, 36));
					if (payment.IsEmpty)
					{
						payment = new MinecraftItemStack();
					}
				}
			}
			else if (inventory.carried.IsEmpty)
			{
				inventory.carried = payment;
				payment = new MinecraftItemStack();
			}
			else if (IsPayment(inventory.carried) && payment.IsEmpty)
			{
				payment = inventory.carried.Clone();
				payment.count = 1;
				inventory.carried.count--;
				if (inventory.carried.IsEmpty)
				{
					inventory.carried = new MinecraftItemStack();
				}
			}
			else if (IsPayment(inventory.carried) && inventory.carried.count == 1)
			{
				MinecraftItemStack carried = payment;
				payment = inventory.carried;
				inventory.carried = carried;
			}
			inventory.NotifyChanged();
			current.Use();
		}
		else if (current.type == EventType.MouseDown && current.button == 2 && manager.isCreative && !payment.IsEmpty && inventory.carried.IsEmpty)
		{
			inventory.carried = payment.Clone();
			inventory.carried.count = payment.MaxStack;
			inventory.NotifyChanged();
			current.Use();
		}
		else
		{
			if (current.type != EventType.KeyDown)
			{
				return;
			}
			if (MinecraftOptions.MatchesKey("drop", current.keyCode))
			{
				if (!payment.IsEmpty)
				{
					inventory.Drop(payment);
					payment = new MinecraftItemStack();
				}
				current.Use();
				return;
			}
			int num = MinecraftOptions.HotbarIndex(current.keyCode);
			int num2 = ((num >= 0) ? num : (MinecraftOptions.MatchesKey("swap_offhand", current.keyCode) ? 40 : (-1)));
			if (num2 < 0)
			{
				return;
			}
			MinecraftItemStack slot = inventory.GetSlot(num2);
			if (slot.IsEmpty || (IsPayment(slot) && slot.count == 1))
			{
				inventory.SetSlotFromCommand(num2, payment);
				payment = slot;
			}
			else if (IsPayment(slot))
			{
				MinecraftItemStack minecraftItemStack = payment;
				payment = inventory.Remove(num2, 1);
				if (!minecraftItemStack.IsEmpty)
				{
					int num3 = inventory.Add(minecraftItemStack);
					if (num3 > 0)
					{
						minecraftItemStack.count = num3;
						inventory.Drop(minecraftItemStack);
					}
				}
			}
			current.Use();
		}
	}

	private void MoveStack(MinecraftItemStack stack, IEnumerable<int> targetSlots)
	{
		if (stack.IsEmpty)
		{
			return;
		}
		int[] array = targetSlots.ToArray();
		int[] array2 = array;
		foreach (int slot in array2)
		{
			MinecraftItemStack slot2 = inventory.GetSlot(slot);
			if (!slot2.IsEmpty && slot2.CanStackWith(stack))
			{
				int num = Math.Min(stack.count, slot2.MaxStack - slot2.count);
				slot2.count += num;
				stack.count -= num;
				if (stack.IsEmpty)
				{
					break;
				}
			}
		}
		array2 = array;
		foreach (int slot3 in array2)
		{
			if (!stack.IsEmpty)
			{
				if (inventory.GetSlot(slot3).IsEmpty)
				{
					MinecraftItemStack minecraftItemStack = stack.Clone();
					minecraftItemStack.count = Math.Min(stack.count, stack.MaxStack);
					inventory.SetSlotFromCommand(slot3, minecraftItemStack);
					stack.count -= minecraftItemStack.count;
				}
				continue;
			}
			break;
		}
	}

	private void Confirm()
	{
		if (session != null && !payment.IsEmpty && selectedPrimary != null && RequiredLevel(selectedPrimary) <= session.levels && RequiredLevel(selectedPrimary) < 4 && (selectedSecondary == null || (session.levels >= 4 && (!(selectedSecondary != "regeneration") || !(selectedSecondary != selectedPrimary)))))
		{
			session.primary = selectedPrimary;
			session.secondary = selectedSecondary;
			payment = new MinecraftItemStack();
			if (session.sections.Count > 0)
			{
				Sound(session.block.cell, "block.beacon.power_select");
			}
			inventory.NotifyChanged();
		}
	}

	private static int RequiredLevel(string effect)
	{
		if (effect == null)
		{
			return 0;
		}
		for (int i = 0; i < Effects.Length; i++)
		{
			if (Effects[i].Contains(effect))
			{
				return i + 1;
			}
		}
		return int.MaxValue;
	}

	private Texture2D Texture(string name)
	{
		if (!textures.TryGetValue(name, out var value))
		{
			value = Resources.Load<Texture2D>("MinecraftBeacons/" + name);
			if (value != null)
			{
				value.filterMode = FilterMode.Point;
			}
			textures[name] = value;
		}
		return value;
	}

	private bool Button(Rect bounds, string icon, bool enabled, bool selected, float scale, ref string tooltip, string label)
	{
		bool flag = bounds.Contains(Event.current.mousePosition);
		Texture2D texture2D = Texture((!enabled) ? "button_disabled" : (selected ? "button_selected" : (flag ? "button_highlighted" : "button")));
		if (texture2D != null)
		{
			GUI.DrawTexture(bounds, texture2D);
		}
		Texture2D texture2D2 = Texture(icon);
		if (texture2D2 != null)
		{
			GUI.DrawTexture(new Rect(bounds.x + 2f * scale, bounds.y + 2f * scale, 18f * scale, 18f * scale), texture2D2);
		}
		if (flag)
		{
			tooltip = label;
		}
		if ((enabled & flag) && Event.current.type == EventType.MouseDown && Event.current.button == 0)
		{
			MinecraftAudio.PlayAt("ui.button.click", (manager.minecraftCamera != null) ? manager.minecraftCamera.transform.position : base.transform.position);
			Event.current.Use();
			return !selected;
		}
		return false;
	}

	private static string EffectName(string id)
	{
		if (!(id == "jump_boost"))
		{
			return char.ToUpperInvariant(id[0]) + id.Substring(1);
		}
		return "Jump Boost";
	}

	private static void CenterText(string text, float x, float y, float scale, Color color)
	{
		MinecraftGuiFont.Draw(text, x - MinecraftGuiFont.Width(text, scale) / 2f, y, scale, color, shadow: false);
	}

	private static void Tooltip(string text, Vector2 mouse, float scale)
	{
		float num = MinecraftGuiFont.Width(text, scale);
		float num2 = (float)(5 + 9 * (text.Count((char c) => c == '\n') + 1)) * scale;
		Rect rect = new Rect(Mathf.Min(mouse.x + 12f * scale, (float)Screen.width - num - 8f * scale), Mathf.Clamp(mouse.y - 12f * scale, 2f * scale, Mathf.Max(2f * scale, (float)Screen.height - num2 - 2f * scale)), num + 6f * scale, num2);
		MinecraftInventoryUI.Fill(rect, new Color(0.05f, 0f, 0.1f, 0.95f));
		MinecraftGuiFont.Draw(text, rect.x + 3f * scale, rect.y + 3f * scale, scale, Color.white);
	}

	private static void Sound(Vector3Int cell, string id)
	{
		MinecraftAudio.PlayAt(id, MinecraftBlockWorld.CellOrigin(cell) + Vector3.one * 2.5f / 2f);
	}

	private void RebuildBeam(Beacon beacon)
	{
		foreach (BeamVisual visual in beacon.visuals)
		{
			Dispose(visual);
		}
		beacon.visuals.Clear();
		if (beacon.levels <= 0 || beacon.sections.Count == 0)
		{
			return;
		}
		Shader shader = Resources.Load<Shader>("MinecraftBeaconBeam");
		if (!(shader == null))
		{
			Texture2D texture2D = Texture("beacon_beam");
			if (texture2D != null)
			{
				texture2D.wrapMode = TextureWrapMode.Repeat;
				texture2D.filterMode = FilterMode.Point;
			}
			int num = 0;
			for (int i = 0; i < beacon.sections.Count; i++)
			{
				Section section = beacon.sections[i];
				int height = ((i == beacon.sections.Count - 1) ? 2048 : section.height);
				BeamVisual beamVisual = new BeamVisual();
				beamVisual.innerMaterial = new Material(shader)
				{
					mainTexture = texture2D,
					color = section.color,
					renderQueue = 2450
				};
				beamVisual.innerMaterial.SetFloat("_ZWrite", 1f);
				beamVisual.innerMaterial.SetFloat("_SrcBlend", 1f);
				beamVisual.innerMaterial.SetFloat("_DstBlend", 0f);
				Color color = section.color;
				color.a = 32f / 255f;
				beamVisual.glowMaterial = new Material(shader)
				{
					mainTexture = texture2D,
					color = color,
					renderQueue = 3000
				};
				beamVisual.glowMaterial.SetFloat("_ZWrite", 0f);
				beamVisual.glowMaterial.SetFloat("_SrcBlend", 5f);
				beamVisual.glowMaterial.SetFloat("_DstBlend", 10f);
				beamVisual.innerMesh = BeamMesh(height, 0.2f, inner: true);
				beamVisual.glowMesh = BeamMesh(height, 0.25f, inner: false);
				beamVisual.inner = BeamObject(beacon.block.transform, beamVisual.innerMesh, beamVisual.innerMaterial, num, "Beacon beam core");
				beamVisual.glow = BeamObject(beacon.block.transform, beamVisual.glowMesh, beamVisual.glowMaterial, num, "Beacon beam glow");
				beacon.visuals.Add(beamVisual);
				num += section.height;
			}
		}
	}

	private static GameObject BeamObject(Transform parent, Mesh mesh, Material material, int start, string name)
	{
		GameObject obj = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
		obj.transform.SetParent(parent, worldPositionStays: false);
		obj.transform.localPosition = new Vector3(0.5f, start, 0.5f) * 2.5f;
		obj.GetComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer component = obj.GetComponent<MeshRenderer>();
		component.sharedMaterial = material;
		component.shadowCastingMode = ShadowCastingMode.Off;
		component.receiveShadows = false;
		return obj;
	}

	private static Mesh BeamMesh(int height, float radius, bool inner)
	{
		Vector2[] array = ((!inner) ? new Vector2[4]
		{
			new Vector2(0f - radius, 0f - radius),
			new Vector2(radius, 0f - radius),
			new Vector2(radius, radius),
			new Vector2(0f - radius, radius)
		} : new Vector2[4]
		{
			new Vector2(0f, radius),
			new Vector2(radius, 0f),
			new Vector2(0f, 0f - radius),
			new Vector2(0f - radius, 0f)
		});
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<int> list3 = new List<int>();
		float num = 2.5f;
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector = array[i];
			Vector2 vector2 = array[(i + 1) % 4];
			int count = list.Count;
			list.Add(new Vector3(vector.x, height, vector.y) * num);
			list.Add(new Vector3(vector.x, 0f, vector.y) * num);
			list.Add(new Vector3(vector2.x, 0f, vector2.y) * num);
			list.Add(new Vector3(vector2.x, height, vector2.y) * num);
			float y = (float)height * (inner ? (0.5f / radius) : 1f) - 1f;
			list2.Add(new Vector2(1f, y));
			list2.Add(new Vector2(1f, -1f));
			list2.Add(new Vector2(0f, -1f));
			list2.Add(new Vector2(0f, y));
			list3.AddRange(inner ? new int[6]
			{
				count,
				count + 1,
				count + 2,
				count,
				count + 2,
				count + 3
			} : new int[6]
			{
				count,
				count + 2,
				count + 1,
				count,
				count + 3,
				count + 2
			});
		}
		Mesh mesh = new Mesh();
		mesh.name = "Java beacon beam";
		mesh.SetVertices(list);
		mesh.SetUVs(0, list2);
		mesh.SetTriangles(list3, 0);
		mesh.RecalculateBounds();
		return mesh;
	}

	private void LateUpdate()
	{
		if (manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		float num = (float)(ticks % 40) + ((manager.minecraftController != null) ? manager.minecraftController.RenderAlpha : 0f);
		float num2 = Mathf.Repeat((0f - num) * 0.2f - Mathf.Floor((0f - num) * 0.1f), 1f);
		foreach (Beacon value in beacons.Values)
		{
			SetBeamVisible(value, value.levels > 0 && value.sections.Count > 0);
			if (value.block == null)
			{
				continue;
			}
			Vector3 vector = ((manager.minecraftCamera != null) ? (manager.minecraftCamera.transform.position - value.block.transform.position) : Vector3.zero);
			vector.y = 0f;
			float num3 = Mathf.Max(1f, vector.magnitude / 2.5f / 96f);
			foreach (BeamVisual visual in value.visuals)
			{
				if (!(visual.inner == null))
				{
					visual.inner.transform.localRotation = Quaternion.Euler(0f, 0f - (num * 2.25f - 45f), 0f);
					Transform obj = visual.inner.transform;
					Vector3 localScale = (visual.glow.transform.localScale = new Vector3(num3, 1f, num3));
					obj.localScale = localScale;
					visual.innerMaterial.mainTextureScale = new Vector2(1f, 1f / num3);
					visual.innerMaterial.mainTextureOffset = new Vector2(0f, num2 - 1f + 1f / num3);
					visual.glowMaterial.mainTextureOffset = new Vector2(0f, num2);
				}
			}
		}
	}

	private static void SetBeamVisible(Beacon beacon, bool visible)
	{
		foreach (BeamVisual visual in beacon.visuals)
		{
			if (visual.inner != null)
			{
				visual.inner.SetActive(visible);
			}
			if (visual.glow != null)
			{
				visual.glow.SetActive(visible);
			}
		}
	}

	private static void Dispose(BeamVisual visual)
	{
		if (visual.inner != null)
		{
			UnityEngine.Object.Destroy(visual.inner);
		}
		if (visual.glow != null)
		{
			UnityEngine.Object.Destroy(visual.glow);
		}
		if (visual.innerMesh != null)
		{
			UnityEngine.Object.Destroy(visual.innerMesh);
		}
		if (visual.glowMesh != null)
		{
			UnityEngine.Object.Destroy(visual.glowMesh);
		}
		if (visual.innerMaterial != null)
		{
			UnityEngine.Object.Destroy(visual.innerMaterial);
		}
		if (visual.glowMaterial != null)
		{
			UnityEngine.Object.Destroy(visual.glowMaterial);
		}
	}

	private static void Dispose(Beacon beacon)
	{
		foreach (BeamVisual visual in beacon.visuals)
		{
			Dispose(visual);
		}
		beacon.visuals.Clear();
	}

	private void OnDestroy()
	{
		if (world != null)
		{
			world.Changed -= Changed;
		}
		foreach (Beacon value in beacons.Values)
		{
			Dispose(value);
		}
	}
}
