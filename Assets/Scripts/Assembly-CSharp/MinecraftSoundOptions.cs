using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MinecraftSoundOptions
{
	public enum Category
	{
		Master = 0,
		Music = 1,
		Records = 2,
		Weather = 3,
		Blocks = 4,
		Hostile = 5,
		Friendly = 6,
		Players = 7,
		Ambient = 8,
		Voice = 9,
		UI = 10
	}

	private const string Prefix = "Baldcraft.Sound.";

	private static readonly float[] levels = new float[11];

	private static readonly HashSet<MinecraftSoundSource> sources = new HashSet<MinecraftSoundSource>();

	private static readonly Dictionary<string, Category> eventCategories = new Dictionary<string, Category>(StringComparer.Ordinal);

	private static bool loaded;

	private static bool muteOnLostFocus;

	private static bool focused = true;

	private static MinecraftSoundRuntime runtime;

	public static bool MuteOnLostFocus
	{
		get
		{
			Ensure();
			return muteOnLostFocus;
		}
		set
		{
			Ensure();
			if (value != muteOnLostFocus)
			{
				muteOnLostFocus = value;
				PlayerPrefs.SetInt("Baldcraft.Sound.MuteOnLostFocus", value ? 1 : 0);
				if (Application.isPlaying)
				{
					ApplyMaster();
				}
				Changed?.Invoke();
			}
		}
	}

	public static event Action Changed;

	public static float GetVolume(Category category)
	{
		Ensure();
		return levels[(int)category];
	}

	public static void SetVolume(Category category, float volume)
	{
		Ensure();
		if (float.IsNaN(volume) || float.IsInfinity(volume))
		{
			return;
		}
		volume = Mathf.Clamp01(volume);
		if (Mathf.Approximately(levels[(int)category], volume))
		{
			return;
		}
		levels[(int)category] = volume;
		PlayerPrefs.SetFloat("Baldcraft.Sound." + category, volume);
		if (Application.isPlaying)
		{
			ApplyMaster();
			foreach (MinecraftSoundSource source in sources)
			{
				if (source != null && source.Category == category)
				{
					source.Apply();
				}
			}
		}
		Changed?.Invoke();
	}

	public static void Save()
	{
		PlayerPrefs.Save();
	}

	public static void Reset()
	{
		foreach (Category value in Enum.GetValues(typeof(Category)))
		{
			SetVolume(value, 1f);
		}
		MuteOnLostFocus = false;
		Save();
	}

	private static void Ensure()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		foreach (Category value in Enum.GetValues(typeof(Category)))
		{
			float num = PlayerPrefs.GetFloat("Baldcraft.Sound." + value, 1f);
			levels[(int)value] = ((float.IsNaN(num) || float.IsInfinity(num)) ? 1f : Mathf.Clamp01(num));
		}
		muteOnLostFocus = PlayerPrefs.GetInt("Baldcraft.Sound.MuteOnLostFocus", 0) != 0;
	}

	internal static float Gain(Category category)
	{
		if (category != Category.Master)
		{
			return GetVolume(category);
		}
		return 1f;
	}

	internal static void Register(MinecraftSoundSource source)
	{
		if (source != null)
		{
			sources.Add(source);
		}
	}

	internal static void Unregister(MinecraftSoundSource source)
	{
		if ((object)source != null)
		{
			sources.Remove(source);
		}
	}

	internal static void Focus(bool value)
	{
		focused = value;
		ApplyMaster();
	}

	private static void ApplyMaster()
	{
		if (Application.isPlaying)
		{
			AudioListener.volume = GetVolume(Category.Master) * (float)((!MuteOnLostFocus || focused) ? 1 : 0);
		}
	}

	public static void SetSource(AudioSource source, Category category, float authoredVolume)
	{
		if (source == null)
		{
			return;
		}
		authoredVolume = ((float.IsNaN(authoredVolume) || float.IsInfinity(authoredVolume)) ? 1f : Mathf.Clamp01(authoredVolume));
		if (!Application.isPlaying)
		{
			source.volume = authoredVolume;
			return;
		}
		EnsureRuntime();
		MinecraftSoundSource minecraftSoundSource = null;
		MinecraftSoundSource[] components = source.GetComponents<MinecraftSoundSource>();
		foreach (MinecraftSoundSource minecraftSoundSource2 in components)
		{
			if (minecraftSoundSource2.Target == source)
			{
				minecraftSoundSource = minecraftSoundSource2;
				break;
			}
		}
		if (minecraftSoundSource == null)
		{
			minecraftSoundSource = source.gameObject.AddComponent<MinecraftSoundSource>();
		}
		minecraftSoundSource.Bind(source, category, authoredVolume);
	}

	public static void RegisterHierarchy(Transform root)
	{
		if (root == null || !Application.isPlaying)
		{
			return;
		}
		AudioSource[] componentsInChildren = root.GetComponentsInChildren<AudioSource>(includeInactive: true);
		foreach (AudioSource audioSource in componentsInChildren)
		{
			MinecraftSoundSource minecraftSoundSource = null;
			MinecraftSoundSource[] components = audioSource.GetComponents<MinecraftSoundSource>();
			foreach (MinecraftSoundSource minecraftSoundSource2 in components)
			{
				if (minecraftSoundSource2.Target == audioSource)
				{
					minecraftSoundSource = minecraftSoundSource2;
					break;
				}
			}
			if (minecraftSoundSource != null)
			{
				Register(minecraftSoundSource);
				minecraftSoundSource.Apply();
			}
			else
			{
				SetSource(audioSource, ClassifySource(audioSource), audioSource.volume);
			}
		}
	}

	private static Category ClassifySource(AudioSource source)
	{
		string text = source.name.ToLowerInvariant();
		string text2 = ((source.clip != null) ? source.clip.name.ToLowerInvariant() : "");
		if (text.Contains("music") || text2.StartsWith("mus_", StringComparison.Ordinal))
		{
			return Category.Music;
		}
		if (source.GetComponentInParent<AmbienceScript>() != null || text.Contains("ambien"))
		{
			return Category.Ambient;
		}
		if (source.GetComponentInParent<DoorScript>() != null || source.GetComponentInParent<SwingingDoorScript>() != null || source.GetComponentInParent<AlarmClockScript>() != null)
		{
			return Category.Blocks;
		}
		if (source.GetComponentInParent<TapePlayerScript>() != null)
		{
			return Category.Records;
		}
		Transform transform = source.transform;
		while (transform != null)
		{
			if (transform.name == "NPC")
			{
				return Category.Voice;
			}
			transform = transform.parent;
		}
		if (source.GetComponentInParent<GameControllerScript>() != null || source.GetComponentInParent<AudioQueueScript>() != null || source.GetComponentInParent<MathGameScript>() != null)
		{
			return Category.Voice;
		}
		if (text2.StartsWith("bal_", StringComparison.Ordinal) || text2.StartsWith("pri_", StringComparison.Ordinal) || text2.StartsWith("pt_", StringComparison.Ordinal))
		{
			return Category.Voice;
		}
		MinecraftNpcHealth componentInParent = source.GetComponentInParent<MinecraftNpcHealth>();
		if (componentInParent != null)
		{
			if (!componentInParent.IsSchoolNpc)
			{
				if (!componentInParent.naturallyHostile)
				{
					return Category.Friendly;
				}
				return Category.Hostile;
			}
			return Category.Voice;
		}
		if (source.GetComponentInParent<PlayerScript>() != null)
		{
			return Category.Players;
		}
		return Category.Ambient;
	}

	public static Category ForEvent(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return Category.Ambient;
		}
		if (id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			id = id.Substring(10);
		}
		if (eventCategories.TryGetValue(id, out var value))
		{
			return value;
		}
		Category category = Category.Players;
		if (id.StartsWith("music.", StringComparison.Ordinal))
		{
			category = Category.Music;
		}
		else if (id.StartsWith("music_disc.", StringComparison.Ordinal) || id.StartsWith("block.note_block.", StringComparison.Ordinal) || id.StartsWith("item.goat_horn.", StringComparison.Ordinal))
		{
			category = Category.Records;
		}
		else if (id.StartsWith("weather.", StringComparison.Ordinal) || id.StartsWith("entity.lightning_bolt.", StringComparison.Ordinal))
		{
			category = Category.Weather;
		}
		else if (id.StartsWith("ambient.", StringComparison.Ordinal))
		{
			category = Category.Ambient;
		}
		else if (id.StartsWith("ui.", StringComparison.Ordinal))
		{
			category = Category.UI;
		}
		else if (id.StartsWith("block.", StringComparison.Ordinal) || id.StartsWith("entity.tnt.", StringComparison.Ordinal) || id == "entity.generic.explode")
		{
			category = Category.Blocks;
		}
		else if (id.StartsWith("entity.", StringComparison.Ordinal))
		{
			int num = id.IndexOf('.', 7);
			if (num > 7)
			{
				string text = id.Substring(7, num - 7);
				if (text == "ghastling")
				{
					text = "happy_ghast";
				}
				MinecraftEntityWorld.Definition definition = MinecraftEntityWorld.GetDefinition("minecraft:" + text);
				if (definition != null)
				{
					category = (definition.hostile ? Category.Hostile : Category.Friendly);
				}
			}
		}
		eventCategories[id] = category;
		return category;
	}

	private static void SceneLoaded(Scene scene, LoadSceneMode mode)
	{
		EnsureRuntime();
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			RegisterHierarchy(rootGameObjects[i].transform);
		}
		ApplyMaster();
	}

	private static void EnsureRuntime()
	{
		if (Application.isPlaying)
		{
			Ensure();
			if (!(runtime != null))
			{
				GameObject gameObject = new GameObject("Minecraft sound settings");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				runtime = gameObject.AddComponent<MinecraftSoundRuntime>();
				focused = Application.isFocused;
				ApplyMaster();
			}
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetRuntime()
	{
		loaded = false;
		runtime = null;
		sources.Clear();
		eventCategories.Clear();
		SceneManager.sceneLoaded -= SceneLoaded;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Bootstrap()
	{
		EnsureRuntime();
		SceneManager.sceneLoaded -= SceneLoaded;
		SceneManager.sceneLoaded += SceneLoaded;
	}
}
