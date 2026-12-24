using UnityEngine;

public static class MinecraftControlOptions
{
	private const string Prefix = "Minecraft.Controls.";

	private static bool loaded;

	private static bool invertMouse;

	private static bool toggleSneak;

	private static bool toggleSprint;

	private static bool sneakLatched;

	private static bool sprintLatched;

	private static float wheelSensitivity = 1f;

	private static float wheelRemainder;

	private static int inputFrame = -1;

	public static bool InvertMouse
	{
		get
		{
			Ensure();
			return invertMouse;
		}
		set
		{
			Ensure();
			invertMouse = value;
			PlayerPrefs.SetInt("Minecraft.Controls.InvertMouse", value ? 1 : 0);
		}
	}

	public static bool ToggleSneak
	{
		get
		{
			Ensure();
			return toggleSneak;
		}
		set
		{
			Ensure();
			toggleSneak = value;
			sneakLatched = false;
			PlayerPrefs.SetInt("Minecraft.Controls.ToggleSneak", value ? 1 : 0);
		}
	}

	public static bool ToggleSprint
	{
		get
		{
			Ensure();
			return toggleSprint;
		}
		set
		{
			Ensure();
			toggleSprint = value;
			sprintLatched = false;
			PlayerPrefs.SetInt("Minecraft.Controls.ToggleSprint", value ? 1 : 0);
		}
	}

	public static float WheelSensitivity
	{
		get
		{
			Ensure();
			return wheelSensitivity;
		}
		set
		{
			Ensure();
			if (!float.IsNaN(value) && !float.IsInfinity(value))
			{
				wheelSensitivity = Mathf.Clamp(value, 0.1f, 2f);
				wheelRemainder = 0f;
				PlayerPrefs.SetFloat("Minecraft.Controls.WheelSensitivity", wheelSensitivity);
			}
		}
	}

	private static void Ensure()
	{
		if (!loaded)
		{
			loaded = true;
			invertMouse = PlayerPrefs.GetInt("Minecraft.Controls.InvertMouse", 0) != 0;
			toggleSneak = PlayerPrefs.GetInt("Minecraft.Controls.ToggleSneak", 0) != 0;
			toggleSprint = PlayerPrefs.GetInt("Minecraft.Controls.ToggleSprint", 0) != 0;
			wheelSensitivity = PlayerPrefs.GetFloat("Minecraft.Controls.WheelSensitivity", 1f);
			if (float.IsNaN(wheelSensitivity) || float.IsInfinity(wheelSensitivity))
			{
				wheelSensitivity = 1f;
			}
			wheelSensitivity = Mathf.Clamp(wheelSensitivity, 0.1f, 2f);
		}
	}

	public static void Movement(bool blocked, out bool sneak, out bool sprint)
	{
		Ensure();
		if (blocked)
		{
			sneak = (sprint = false);
			return;
		}
		if (inputFrame != Time.frameCount)
		{
			inputFrame = Time.frameCount;
			if (toggleSneak && MinecraftOptions.GetKeyDown("sneak"))
			{
				sneakLatched = !sneakLatched;
			}
			if (toggleSprint && MinecraftOptions.GetKeyDown("sprint"))
			{
				sprintLatched = !sprintLatched;
			}
		}
		sneak = (toggleSneak ? sneakLatched : MinecraftOptions.GetKey("sneak"));
		sprint = (toggleSprint ? sprintLatched : MinecraftOptions.GetKey("sprint"));
	}

	public static int ScrollSteps(float unityWheel)
	{
		if (unityWheel == 0f)
		{
			return 0;
		}
		Ensure();
		wheelRemainder += unityWheel * 10f * wheelSensitivity;
		int num = ((wheelRemainder > 0f) ? Mathf.FloorToInt(wheelRemainder + 0.0001f) : Mathf.CeilToInt(wheelRemainder - 0.0001f));
		wheelRemainder -= num;
		return num;
	}

	public static void ResetInput()
	{
		sneakLatched = (sprintLatched = false);
		inputFrame = -1;
		wheelRemainder = 0f;
	}

	public static void Save()
	{
		PlayerPrefs.Save();
	}

	public static void Reset()
	{
		bool num = (ToggleSprint = false);
		ToggleSneak = num;
		InvertMouse = num;
		WheelSensitivity = 1f;
		ResetInput();
		Save();
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void Boot()
	{
		loaded = false;
		ResetInput();
	}
}
