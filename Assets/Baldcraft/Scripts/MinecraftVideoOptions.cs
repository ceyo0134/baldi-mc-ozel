using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftVideoOptions
{
	private const string Prefix = "Minecraft.Video.";

	private static bool loaded;

	private static int renderDistance = 12;

	private static int maxFrameRate;

	private static int graphics = 1;

	private static int particles;

	private static int guiScale;

	private static int antiAliasing;

	private static int resolutionIndex;

	private static int fullscreenMode;

	private static float entityDistance = 1f;

	private static float brightness = 0.5f;

	private static float fovEffects = 1f;

	private static float damageTilt = 1f;

	private static bool vSync;

	private static bool shadows = true;

	private static bool viewBobbing = true;

	private static bool fullscreen;

	private static readonly List<Vector2Int> resolutions = new List<Vector2Int>();

	private static string[] resolutionNames;

	public static int RenderDistance
	{
		get
		{
			Ensure();
			return renderDistance;
		}
		set
		{
			Ensure();
			SetInt(ref renderDistance, Mathf.Clamp(value, 2, 32), "RenderDistance");
		}
	}

	public static float EntityDistance
	{
		get
		{
			Ensure();
			return entityDistance;
		}
		set
		{
			Ensure();
			SetFloat(ref entityDistance, Clamp(value, 0.5f, 5f, 1f), "EntityDistance");
		}
	}

	public static int MaxFrameRate
	{
		get
		{
			Ensure();
			return maxFrameRate;
		}
		set
		{
			Ensure();
			SetInt(ref maxFrameRate, (value > 0) ? Mathf.Clamp(value, 10, 260) : 0, "MaxFrameRate");
		}
	}

	public static bool VSync
	{
		get
		{
			Ensure();
			return vSync;
		}
		set
		{
			Ensure();
			SetBool(ref vSync, value, "VSync");
		}
	}

	public static int Graphics
	{
		get
		{
			Ensure();
			return graphics;
		}
		set
		{
			Ensure();
			SetInt(ref graphics, Mathf.Clamp(value, 0, 1), "Graphics");
		}
	}

	public static bool Shadows
	{
		get
		{
			Ensure();
			return shadows;
		}
		set
		{
			Ensure();
			SetBool(ref shadows, value, "Shadows");
		}
	}

	public static float Brightness
	{
		get
		{
			Ensure();
			return brightness;
		}
		set
		{
			Ensure();
			SetFloat(ref brightness, Clamp(value, 0f, 1f, 0.5f), "Brightness");
		}
	}

	public static int Particles
	{
		get
		{
			Ensure();
			return particles;
		}
		set
		{
			Ensure();
			SetInt(ref particles, Mathf.Clamp(value, 0, 2), "Particles");
		}
	}

	public static bool ViewBobbing
	{
		get
		{
			Ensure();
			return viewBobbing;
		}
		set
		{
			Ensure();
			SetBool(ref viewBobbing, value, "ViewBobbing");
		}
	}

	public static float FovEffects
	{
		get
		{
			Ensure();
			return fovEffects;
		}
		set
		{
			Ensure();
			SetFloat(ref fovEffects, Clamp(value, 0f, 1f, 1f), "FovEffects");
		}
	}

	public static float DamageTilt
	{
		get
		{
			Ensure();
			return damageTilt;
		}
		set
		{
			Ensure();
			SetFloat(ref damageTilt, Clamp(value, 0f, 1f, 1f), "DamageTilt");
		}
	}

	public static int AntiAliasing
	{
		get
		{
			Ensure();
			return antiAliasing;
		}
		set
		{
			Ensure();
			SetInt(ref antiAliasing, (value >= 8) ? 8 : ((value >= 4) ? 4 : ((value >= 2) ? 2 : 0)), "AntiAliasing");
		}
	}

	public static int GuiScale
	{
		get
		{
			Ensure();
			return guiScale;
		}
		set
		{
			Ensure();
			value = Mathf.Clamp(value, 0, 4);
			if (guiScale != value)
			{
				guiScale = value;
				PlayerPrefs.SetInt("Minecraft.Video.GuiScale", value);
				Notify();
				MinecraftVideoOptions.GuiScaleChanged?.Invoke();
			}
		}
	}

	public static bool Fullscreen
	{
		get
		{
			Ensure();
			return fullscreen;
		}
		set
		{
			Ensure();
			if (fullscreen != value)
			{
				fullscreen = value;
				PlayerPrefs.SetInt("Minecraft.Video.Fullscreen", value ? 1 : 0);
				ApplyDisplay();
				Notify();
			}
		}
	}

	public static int FullscreenMode
	{
		get
		{
			Ensure();
			return fullscreenMode;
		}
		set
		{
			Ensure();
			value = Mathf.Clamp(value, 0, 1);
			if (fullscreenMode != value)
			{
				fullscreenMode = value;
				PlayerPrefs.SetInt("Minecraft.Video.FullscreenMode", value);
				ApplyDisplay();
				Notify();
			}
		}
	}

	public static bool ActualFullscreen => Screen.fullScreen;

	public static bool IsBrowser => Application.platform == RuntimePlatform.WebGLPlayer;

	public static bool ResolutionSupported => !IsBrowser;

	public static bool VSyncSupported => !IsBrowser;

	public static string DisplayNote
	{
		get
		{
			if (!IsBrowser)
			{
				if (!Application.isEditor)
				{
					return "Display changes apply immediately in the desktop player.";
				}
				return "Resolution and fullscreen apply in a desktop player.";
			}
			return "The browser controls display resolution and VSync. Fullscreen needs a click.";
		}
	}

	public static string[] ResolutionChoices
	{
		get
		{
			Ensure();
			BuildResolutions();
			return (string[])resolutionNames.Clone();
		}
	}

	public static string ResolutionLabel
	{
		get
		{
			Ensure();
			BuildResolutions();
			if (!IsBrowser)
			{
				return resolutionNames[Mathf.Clamp(resolutionIndex, 0, resolutionNames.Length - 1)];
			}
			return "Browser controlled";
		}
	}

	public static int ResolutionIndex
	{
		get
		{
			Ensure();
			BuildResolutions();
			return resolutionIndex;
		}
		set
		{
			Ensure();
			BuildResolutions();
			value = Mathf.Clamp(value, 0, resolutions.Count - 1);
			if (resolutionIndex != value)
			{
				resolutionIndex = value;
				PlayerPrefs.SetInt("Minecraft.Video.Width", resolutions[value].x);
				PlayerPrefs.SetInt("Minecraft.Video.Height", resolutions[value].y);
				ApplyDisplay();
				Notify();
			}
		}
	}

	public static event Action Changed;

	public static event Action GuiScaleChanged;

	public static void CycleResolution(int direction = 1)
	{
		BuildResolutions();
		ResolutionIndex = (ResolutionIndex + direction + resolutions.Count) % resolutions.Count;
	}

	public static int GetGuiScale(int width, int height)
	{
		Ensure();
		int num = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min((float)width / 320f, (float)height / 240f)));
		if (guiScale != 0)
		{
			return Mathf.Clamp(guiScale, 1, num);
		}
		return num;
	}

	public static bool ShouldSpawnParticle(bool important = false)
	{
		int num = Particles;
		if (num == 0 || important)
		{
			return true;
		}
		return UnityEngine.Random.value < ((num == 1) ? 0.5f : 0.1f);
	}

	public static int ParticleCount(int count, bool important = false)
	{
		if (count > 0)
		{
			return Mathf.Max(important ? 1 : 0, Mathf.CeilToInt((float)count * ((Particles == 0) ? 1f : ((Particles == 1) ? 0.5f : 0.1f))));
		}
		return 0;
	}

	private static float Clamp(float value, float min, float max, float fallback)
	{
		if (!float.IsNaN(value) && !float.IsInfinity(value))
		{
			return Mathf.Clamp(value, min, max);
		}
		return fallback;
	}

	private static void Ensure()
	{
		if (!loaded)
		{
			loaded = true;
			renderDistance = Mathf.Clamp(PlayerPrefs.GetInt("Minecraft.Video.RenderDistance", IsBrowser ? 8 : 12), 2, 32);
			entityDistance = Clamp(PlayerPrefs.GetFloat("Minecraft.Video.EntityDistance", 1f), 0.5f, 5f, 1f);
			maxFrameRate = PlayerPrefs.GetInt("Minecraft.Video.MaxFrameRate", 0);
			if (maxFrameRate < 0)
			{
				maxFrameRate = 0;
			}
			else if (maxFrameRate > 0)
			{
				maxFrameRate = Mathf.Clamp(maxFrameRate, 10, 260);
			}
			graphics = Mathf.Clamp(PlayerPrefs.GetInt("Minecraft.Video.Graphics", (!IsBrowser) ? 1 : 0), 0, 1);
			particles = Mathf.Clamp(PlayerPrefs.GetInt("Minecraft.Video.Particles", 0), 0, 2);
			guiScale = Mathf.Clamp(PlayerPrefs.GetInt("Minecraft.Video.GuiScale", 0), 0, 4);
			brightness = Clamp(PlayerPrefs.GetFloat("Minecraft.Video.Brightness", 0.5f), 0f, 1f, 0.5f);
			fovEffects = Clamp(PlayerPrefs.GetFloat("Minecraft.Video.FovEffects", 1f), 0f, 1f, 1f);
			damageTilt = Clamp(PlayerPrefs.GetFloat("Minecraft.Video.DamageTilt", 1f), 0f, 1f, 1f);
			vSync = PlayerPrefs.GetInt("Minecraft.Video.VSync", 0) != 0;
			shadows = PlayerPrefs.GetInt("Minecraft.Video.Shadows", (!IsBrowser) ? 1 : 0) != 0;
			viewBobbing = PlayerPrefs.GetInt("Minecraft.Video.ViewBobbing", 1) != 0;
			int @int = PlayerPrefs.GetInt("Minecraft.Video.AntiAliasing", 0);
			antiAliasing = ((@int >= 8) ? 8 : ((@int >= 4) ? 4 : ((@int >= 2) ? 2 : 0)));
			fullscreen = PlayerPrefs.GetInt("Minecraft.Video.Fullscreen", Screen.fullScreen ? 1 : 0) != 0;
			fullscreenMode = Mathf.Clamp(PlayerPrefs.GetInt("Minecraft.Video.FullscreenMode", 0), 0, 1);
		}
	}

	private static void BuildResolutions()
	{
		Ensure();
		if (resolutionNames != null)
		{
			return;
		}
		resolutions.Add(Vector2Int.zero);
		Vector2Int[] array = new Vector2Int[6]
		{
			new Vector2Int(854, 480),
			new Vector2Int(1024, 576),
			new Vector2Int(1280, 720),
			new Vector2Int(1366, 768),
			new Vector2Int(1600, 900),
			new Vector2Int(1920, 1080)
		};
		foreach (Vector2Int item in array)
		{
			resolutions.Add(item);
		}
		Resolution[] array2 = Screen.resolutions;
		for (int i = 0; i < array2.Length; i++)
		{
			Resolution resolution = array2[i];
			Vector2Int item2 = new Vector2Int(resolution.width, resolution.height);
			if (item2.x >= 640 && item2.y >= 360 && !resolutions.Contains(item2))
			{
				resolutions.Add(item2);
			}
		}
		resolutions.Sort((Vector2Int a, Vector2Int b) => (a.x == b.x) ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
		int @int = PlayerPrefs.GetInt("Minecraft.Video.Width", 0);
		int int2 = PlayerPrefs.GetInt("Minecraft.Video.Height", 0);
		Vector2Int item3 = new Vector2Int(@int, int2);
		if (@int >= 640 && int2 >= 360 && !resolutions.Contains(item3))
		{
			resolutions.Add(item3);
		}
		resolutionNames = new string[resolutions.Count];
		for (int j = 0; j < resolutions.Count; j++)
		{
			resolutionNames[j] = ((resolutions[j] == Vector2Int.zero) ? "Current Display" : (resolutions[j].x + " x " + resolutions[j].y));
		}
		resolutionIndex = Mathf.Max(0, resolutions.IndexOf(item3));
	}

	private static void SetInt(ref int field, int value, string key)
	{
		if (field != value)
		{
			field = value;
			PlayerPrefs.SetInt("Minecraft.Video." + key, value);
			Notify();
		}
	}

	private static void SetFloat(ref float field, float value, string key)
	{
		if (!Mathf.Approximately(field, value))
		{
			field = value;
			PlayerPrefs.SetFloat("Minecraft.Video." + key, value);
			Notify();
		}
	}

	private static void SetBool(ref bool field, bool value, string key)
	{
		if (field != value)
		{
			field = value;
			PlayerPrefs.SetInt("Minecraft.Video." + key, value ? 1 : 0);
			Notify();
		}
	}

	private static void Notify()
	{
		MinecraftVideoRuntime.MarkDirty();
		MinecraftVideoOptions.Changed?.Invoke();
	}

	public static void Apply()
	{
		Ensure();
		MinecraftVideoRuntime.MarkDirty();
		ApplyDisplay();
	}

	public static void Save()
	{
		PlayerPrefs.Save();
	}

	public static void Reset()
	{
		RenderDistance = (IsBrowser ? 8 : 12);
		EntityDistance = 1f;
		MaxFrameRate = 0;
		VSync = false;
		Graphics = ((!IsBrowser) ? 1 : 0);
		Shadows = !IsBrowser;
		Brightness = 0.5f;
		Particles = 0;
		GuiScale = 0;
		ViewBobbing = true;
		FovEffects = 1f;
		DamageTilt = 1f;
		AntiAliasing = 0;
		FullscreenMode = 0;
		ResolutionIndex = 0;
		Fullscreen = false;
		Save();
	}

	private static void ApplyDisplay()
	{
		if (!Application.isPlaying || Application.isEditor)
		{
			return;
		}
		if (IsBrowser)
		{
			Screen.fullScreen = fullscreen;
			return;
		}
		BuildResolutions();
		Vector2Int vector2Int = resolutions[resolutionIndex];
		if (vector2Int == Vector2Int.zero)
		{
			vector2Int = (fullscreen ? new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height) : new Vector2Int(Screen.width, Screen.height));
		}
		FullScreenMode fullScreenMode = ((!fullscreen) ? FullScreenMode.Windowed : ((fullscreenMode != 1) ? FullScreenMode.FullScreenWindow : FullScreenMode.ExclusiveFullScreen));
		Screen.SetResolution(Mathf.Max(640, vector2Int.x), Mathf.Max(360, vector2Int.y), fullScreenMode);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Bootstrap()
	{
		Ensure();
		MinecraftVideoRuntime.EnsureInstance();
		Apply();
	}
}
