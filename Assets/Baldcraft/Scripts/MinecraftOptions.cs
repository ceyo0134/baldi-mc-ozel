using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftOptions
{
	public sealed class Binding
	{
		public readonly string id;

		public readonly string label;

		public readonly string category;

		public readonly KeyCode defaultKey;

		internal KeyCode key;

		public KeyCode Key
		{
			get
			{
				Ensure();
				return key;
			}
		}

		public bool IsDefault => Key == defaultKey;

		internal Binding(string id, string label, string category, KeyCode key)
		{
			this.id = id;
			this.label = label;
			this.category = category;
			defaultKey = (this.key = key);
		}
	}

	private const string Prefix = "Minecraft.Options.";

	private static readonly Binding[] bindings = new Binding[28]
	{
		new Binding("attack", "Attack/Destroy", "Gameplay", KeyCode.Mouse0),
		new Binding("pick", "Pick Block", "Gameplay", KeyCode.Mouse2),
		new Binding("use", "Use Item/Place Block", "Gameplay", KeyCode.Mouse1),
		new Binding("forward", "Walk Forwards", "Movement", KeyCode.W),
		new Binding("left", "Strafe Left", "Movement", KeyCode.A),
		new Binding("back", "Walk Backwards", "Movement", KeyCode.S),
		new Binding("right", "Strafe Right", "Movement", KeyCode.D),
		new Binding("jump", "Jump", "Movement", KeyCode.Space),
		new Binding("sneak", "Sneak/Dismount", "Movement", KeyCode.LeftShift),
		new Binding("sprint", "Sprint", "Movement", KeyCode.LeftControl),
		new Binding("drop", "Drop Selected Item", "Inventory", KeyCode.Q),
		new Binding("inventory", "Open/Close Inventory", "Inventory", KeyCode.E),
		new Binding("swap_offhand", "Swap Item With Off Hand", "Inventory", KeyCode.F),
		new Binding("hotbar_1", "Hotbar Slot 1", "Inventory", KeyCode.Alpha1),
		new Binding("hotbar_2", "Hotbar Slot 2", "Inventory", KeyCode.Alpha2),
		new Binding("hotbar_3", "Hotbar Slot 3", "Inventory", KeyCode.Alpha3),
		new Binding("hotbar_4", "Hotbar Slot 4", "Inventory", KeyCode.Alpha4),
		new Binding("hotbar_5", "Hotbar Slot 5", "Inventory", KeyCode.Alpha5),
		new Binding("hotbar_6", "Hotbar Slot 6", "Inventory", KeyCode.Alpha6),
		new Binding("hotbar_7", "Hotbar Slot 7", "Inventory", KeyCode.Alpha7),
		new Binding("hotbar_8", "Hotbar Slot 8", "Inventory", KeyCode.Alpha8),
		new Binding("hotbar_9", "Hotbar Slot 9", "Inventory", KeyCode.Alpha9),
		new Binding("chat", "Open Chat", "Multiplayer", KeyCode.T),
		new Binding("command", "Open Command", "Multiplayer", KeyCode.Slash),
		new Binding("perspective", "Toggle Perspective", "Miscellaneous", KeyCode.F5),
		new Binding("fullscreen", "Toggle Fullscreen", "Miscellaneous", KeyCode.F11),
		new Binding("save_toolbar", "Save Hotbar Activator", "Creative Mode", KeyCode.C),
		new Binding("load_toolbar", "Load Hotbar Activator", "Creative Mode", KeyCode.X)
	};

	private static readonly Dictionary<string, Binding> byId = new Dictionary<string, Binding>();

	private static bool loaded;

	private static float sensitivity = 0.5f;

	private static float fieldOfView = 70f;

	public static IReadOnlyList<Binding> Bindings
	{
		get
		{
			Ensure();
			return bindings;
		}
	}

	public static float Sensitivity
	{
		get
		{
			Ensure();
			return sensitivity;
		}
		set
		{
			Ensure();
			value = Mathf.Clamp01(value);
			if (!float.IsNaN(value) && !Mathf.Approximately(value, sensitivity))
			{
				sensitivity = value;
				PlayerPrefs.SetFloat("Minecraft.Options.Sensitivity", value);
				MinecraftOptions.Changed?.Invoke();
			}
		}
	}

	public static float FieldOfView
	{
		get
		{
			Ensure();
			return fieldOfView;
		}
		set
		{
			Ensure();
			value = Mathf.Clamp(value, 30f, 110f);
			if (!float.IsNaN(value) && !Mathf.Approximately(value, fieldOfView))
			{
				fieldOfView = value;
				PlayerPrefs.SetFloat("Minecraft.Options.FieldOfView", value);
				MinecraftOptions.Changed?.Invoke();
			}
		}
	}

	public static float LookSensitivity
	{
		get
		{
			float num = Sensitivity * 0.6f + 0.2f;
			return num * num * num * 16f;
		}
	}

	public static event Action Changed;

	private static void Ensure()
	{
		if (!loaded)
		{
			loaded = true;
			sensitivity = Mathf.Clamp01(PlayerPrefs.GetFloat("Minecraft.Options.Sensitivity", 0.5f));
			fieldOfView = Mathf.Clamp(PlayerPrefs.GetFloat("Minecraft.Options.FieldOfView", 70f), 30f, 110f);
			if (float.IsNaN(sensitivity))
			{
				sensitivity = 0.5f;
			}
			if (float.IsNaN(fieldOfView))
			{
				fieldOfView = 70f;
			}
			Binding[] array = bindings;
			foreach (Binding binding in array)
			{
				byId[binding.id] = binding;
				int @int = PlayerPrefs.GetInt("Minecraft.Options.Key." + binding.id, (int)binding.defaultKey);
				binding.key = (Enum.IsDefined(typeof(KeyCode), @int) ? ((KeyCode)@int) : binding.defaultKey);
			}
		}
	}

	public static KeyCode GetBinding(string id)
	{
		Ensure();
		if (!byId.TryGetValue(id, out var value))
		{
			return KeyCode.None;
		}
		return value.key;
	}

	public static void SetBinding(string id, KeyCode key)
	{
		Ensure();
		if (!byId.TryGetValue(id, out var value))
		{
			throw new ArgumentException("Unknown Minecraft binding '" + id + "'");
		}
		if (!Enum.IsDefined(typeof(KeyCode), key))
		{
			throw new ArgumentOutOfRangeException("key");
		}
		if (value.key != key)
		{
			value.key = key;
			PlayerPrefs.SetInt("Minecraft.Options.Key." + id, (int)key);
			MinecraftOptions.Changed?.Invoke();
		}
	}

	public static void ResetBinding(string id)
	{
		Ensure();
		if (byId.TryGetValue(id, out var value))
		{
			SetBinding(id, value.defaultKey);
		}
	}

	public static void ResetBindings()
	{
		Ensure();
		Binding[] array = bindings;
		foreach (Binding binding in array)
		{
			SetBinding(binding.id, binding.defaultKey);
		}
		Save();
	}

	public static void ResetAll()
	{
		Sensitivity = 0.5f;
		FieldOfView = 70f;
		MinecraftControlOptions.Reset();
		MinecraftVideoOptions.Reset();
		MinecraftSoundOptions.Reset();
		ResetBindings();
		Save();
	}

	public static bool HasConflict(string id)
	{
		Ensure();
		KeyCode binding = GetBinding(id);
		if (binding == KeyCode.None)
		{
			return false;
		}
		Binding[] array = bindings;
		foreach (Binding binding2 in array)
		{
			if (binding2.id != id && binding2.key == binding)
			{
				return true;
			}
		}
		return false;
	}

	public static void Save()
	{
		PlayerPrefs.Save();
	}

	public static bool GetKey(string id)
	{
		if (BaldcraftTouch.GetKey(id))
		{
			return true;
		}
		KeyCode binding = GetBinding(id);
		if (binding != 0 && BaldcraftTouch.AllowKey(binding))
		{
			return Input.GetKey(binding);
		}
		return false;
	}

	public static bool GetKeyDown(string id)
	{
		if (BaldcraftTouch.GetKeyDown(id))
		{
			return true;
		}
		KeyCode binding = GetBinding(id);
		if (binding != 0 && BaldcraftTouch.AllowKey(binding))
		{
			return Input.GetKeyDown(binding);
		}
		return false;
	}

	public static bool GetKeyUp(string id)
	{
		if (BaldcraftTouch.GetKeyUp(id))
		{
			return true;
		}
		KeyCode binding = GetBinding(id);
		if (binding != 0 && BaldcraftTouch.AllowKey(binding))
		{
			return Input.GetKeyUp(binding);
		}
		return false;
	}

	public static int HotbarIndex(KeyCode key)
	{
		if (key == KeyCode.None)
		{
			return -1;
		}
		for (int i = 0; i < 9; i++)
		{
			if (GetBinding("hotbar_" + (i + 1)) == key)
			{
				return i;
			}
		}
		return -1;
	}

	public static bool MatchesKey(string id, KeyCode key)
	{
		if (key != 0)
		{
			return GetBinding(id) == key;
		}
		return false;
	}

	public static string KeyName(KeyCode key)
	{
		switch (key)
		{
		case KeyCode.None:
			return "Not Bound";
		case KeyCode.Alpha0:
		case KeyCode.Alpha1:
		case KeyCode.Alpha2:
		case KeyCode.Alpha3:
		case KeyCode.Alpha4:
		case KeyCode.Alpha5:
		case KeyCode.Alpha6:
		case KeyCode.Alpha7:
		case KeyCode.Alpha8:
		case KeyCode.Alpha9:
			return ((int)(key - 48)).ToString();
		default:
			if (key >= KeyCode.A && key <= KeyCode.Z)
			{
				return key.ToString();
			}
			if (key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6)
			{
				int num = (int)(key - 323);
				return num switch
				{
					2 => "Middle Button", 
					1 => "Right Button", 
					0 => "Left Button", 
					_ => "Button " + (num + 1), 
				};
			}
			return key switch
			{
				KeyCode.LeftShift => "Left Shift", 
				KeyCode.RightShift => "Right Shift", 
				KeyCode.LeftControl => "Left Control", 
				KeyCode.RightControl => "Right Control", 
				KeyCode.LeftAlt => "Left Alt", 
				KeyCode.RightAlt => "Right Alt", 
				KeyCode.Return => "Enter", 
				KeyCode.KeypadEnter => "Keypad Enter", 
				KeyCode.UpArrow => "Up Arrow", 
				KeyCode.DownArrow => "Down Arrow", 
				KeyCode.LeftArrow => "Left Arrow", 
				KeyCode.RightArrow => "Right Arrow", 
				KeyCode.Slash => "/", 
				KeyCode.Backslash => "\\", 
				KeyCode.BackQuote => "`", 
				KeyCode.Minus => "-", 
				KeyCode.Equals => "=", 
				KeyCode.LeftBracket => "[", 
				KeyCode.RightBracket => "]", 
				KeyCode.Semicolon => ";", 
				KeyCode.Quote => "'", 
				KeyCode.Comma => ",", 
				KeyCode.Period => ".", 
				_ => key.ToString(), 
			};
		}
	}
}
