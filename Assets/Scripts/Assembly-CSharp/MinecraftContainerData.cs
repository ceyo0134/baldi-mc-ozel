using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftContainerData
{
	[Serializable]
	public sealed class Component
	{
		public string id;

		public string value;
	}

	[Serializable]
	public sealed class Recipe
	{
		public string id;

		public string kind;

		public string output;

		public string[] ingredients;

		public int count;

		public int time;

		public float experience;

		public Component[] components;

		public MinecraftItemStack Result()
		{
			MinecraftItemStack minecraftItemStack = new MinecraftItemStack(output, count);
			Component[] array = components ?? new Component[0];
			foreach (Component component in array)
			{
				minecraftItemStack.components[component.id] = component.value;
			}
			return minecraftItemStack;
		}
	}

	[Serializable]
	public sealed class Fuel
	{
		public string id;

		public string remainder;

		public int normal;

		public int fast;
	}

	[Serializable]
	public sealed class Song
	{
		public string id;

		public string @event;

		public string title;

		public float seconds;

		public int signal;
	}

	[Serializable]
	public sealed class Disc
	{
		public string id;

		public string song;
	}

	[Serializable]
	public sealed class Sound
	{
		public string path;

		public float volume = 1f;

		public float pitch = 1f;
	}

	[Serializable]
	public sealed class Audio
	{
		public string id;

		public Sound[] sounds;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Recipe[] recipes;

		public Fuel[] fuels;

		public Song[] songs;

		public Disc[] discs;

		public Audio[] audio;
	}

	private static Catalog catalog;

	private static readonly Dictionary<string, Recipe> recipes = new Dictionary<string, Recipe>();

	private static readonly Dictionary<string, Fuel> fuels = new Dictionary<string, Fuel>();

	private static readonly Dictionary<string, Song> songs = new Dictionary<string, Song>();

	private static readonly Dictionary<string, string> discs = new Dictionary<string, string>();

	private static readonly Dictionary<string, Audio> sounds = new Dictionary<string, Audio>();

	private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

	private static void Load()
	{
		if (catalog != null)
		{
			return;
		}
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftContainers/catalog");
		catalog = ((textAsset != null) ? JsonUtility.FromJson<Catalog>(textAsset.text) : new Catalog());
		Recipe[] array = catalog.recipes ?? new Recipe[0];
		foreach (Recipe recipe in array)
		{
			string[] ingredients = recipe.ingredients;
			foreach (string text in ingredients)
			{
				recipes[recipe.kind + "/" + text] = recipe;
			}
		}
		Fuel[] array2 = catalog.fuels ?? new Fuel[0];
		foreach (Fuel fuel in array2)
		{
			fuels[fuel.id] = fuel;
		}
		Song[] array3 = catalog.songs ?? new Song[0];
		foreach (Song song in array3)
		{
			songs[song.id] = song;
		}
		Disc[] array4 = catalog.discs ?? new Disc[0];
		foreach (Disc disc in array4)
		{
			discs[disc.id] = disc.song;
		}
		Audio[] array5 = catalog.audio ?? new Audio[0];
		foreach (Audio audio in array5)
		{
			sounds[audio.id] = audio;
		}
	}

	public static Recipe Cooking(string blockId, MinecraftItemStack item)
	{
		Load();
		if (item == null || item.IsEmpty)
		{
			return null;
		}
		string text = ((blockId == "minecraft:smoker") ? "smoking" : ((blockId == "minecraft:blast_furnace") ? "blasting" : "smelting"));
		recipes.TryGetValue(text + "/" + item.id, out var value);
		return value;
	}

	public static Fuel CookingFuel(MinecraftItemStack item)
	{
		Load();
		if (item == null || item.IsEmpty)
		{
			return null;
		}
		fuels.TryGetValue(item.id, out var value);
		return value;
	}

	public static Song GetSong(MinecraftItemStack item)
	{
		Load();
		if (item == null || item.IsEmpty)
		{
			return null;
		}
		string value2;
		if (item.components.TryGetValue("minecraft:jukebox_playable", out var value))
		{
			value2 = MinecraftCommandDispatcher.SnbtString(value);
		}
		else if (!discs.TryGetValue(item.id, out value2))
		{
			return null;
		}
		songs.TryGetValue(MinecraftItemRegistry.NormalizeId(value2), out var value3);
		return value3;
	}

	public static bool ValidSong(string raw)
	{
		Load();
		return songs.ContainsKey(MinecraftItemRegistry.NormalizeId(MinecraftCommandDispatcher.SnbtString(raw)));
	}

	public static Sound GetSound(string id)
	{
		Load();
		if (!sounds.TryGetValue(id, out var value) || value.sounds.Length == 0)
		{
			return null;
		}
		return value.sounds[UnityEngine.Random.Range(0, value.sounds.Length)];
	}

	public static AudioClip Clip(Sound sound)
	{
		if (sound == null)
		{
			return null;
		}
		if (!clips.TryGetValue(sound.path, out var value))
		{
			value = Resources.Load<AudioClip>(sound.path);
			clips[sound.path] = value;
		}
		return value;
	}

	public static void Play(string id, Vector3 position)
	{
		Sound sound = GetSound(id);
		AudioClip audioClip = Clip(sound);
		if (!(audioClip == null))
		{
			GameObject gameObject = new GameObject("Minecraft container sound");
			gameObject.transform.position = position;
			AudioSource audioSource = gameObject.AddComponent<AudioSource>();
			audioSource.clip = audioClip;
			audioSource.dopplerLevel = 0f;
			audioSource.spatialBlend = 1f;
			audioSource.minDistance = 2.5f;
			audioSource.maxDistance = 40f;
			MinecraftSoundOptions.SetSource(audioSource, MinecraftSoundOptions.ForEvent(id), sound.volume);
			audioSource.pitch = sound.pitch;
			audioSource.Play();
			UnityEngine.Object.Destroy(gameObject, audioClip.length + 1f);
		}
	}
}
