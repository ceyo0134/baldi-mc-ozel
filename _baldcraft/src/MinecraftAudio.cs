using System;
using System.Collections;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftAudio : MonoBehaviour
{
	[Serializable]
	public sealed class Sound
	{
		public string path;

		public float volume = 1f;

		public float pitch = 1f;

		public int weight = 1;
	}

	[Serializable]
	public sealed class Event
	{
		public string id;

		public Sound[] sounds;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Event[] events;
	}

	[Serializable]
	private sealed class BlockSoundType
	{
		public string id;

		public float volume = 1f;

		public float pitch = 1f;

		public string[] events;
	}

	[Serializable]
	private sealed class BlockSoundAssignment
	{
		public string id;

		public string type;
	}

	[Serializable]
	private sealed class BlockSoundCatalog
	{
		public BlockSoundType[] types;

		public BlockSoundAssignment[] blocks;
	}

	private static readonly Dictionary<string, BlockSoundType> blockTypes = new Dictionary<string, BlockSoundType>();

	private static readonly Dictionary<string, string> blockSounds = new Dictionary<string, string>();

	private static bool blockSoundsLoaded;

	private static readonly Dictionary<string, Event> events = new Dictionary<string, Event>();

	private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

	private static bool loaded;

	private readonly List<AudioSource> voices = new List<AudioSource>();

	private Transform voiceRoot;

	private MinecraftIntegrationManager manager;

	private int nextVoice;

	private bool paused;

	private double stepDistance;

	private double nextStep = 1.0;

	public static int EventCount
	{
		get
		{
			LoadCatalog();
			return events.Count;
		}
	}

	public static int PlayedCount { get; private set; }

	public static bool HasEvent(string id)
	{
		LoadCatalog();
		return events.ContainsKey(Normalize(id));
	}

	private static string Normalize(string id)
	{
		if (!id.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			return id;
		}
		return id.Substring(10);
	}

	private static void LoadCatalog()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/audio-catalog");
		if (textAsset == null)
		{
			return;
		}
		Event[] array = JsonUtility.FromJson<Catalog>(textAsset.text).events;
		foreach (Event @event in array)
		{
			if (@event.sounds != null && @event.sounds.Length != 0)
			{
				events[@event.id] = @event;
			}
		}
	}

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		LoadCatalog();
	}

	private IEnumerator Start()
	{
		string[] array = new string[13]
		{
			"entity.firework_rocket.launch", "entity.firework_rocket.blast", "entity.firework_rocket.blast_far", "entity.firework_rocket.large_blast", "entity.firework_rocket.large_blast_far", "entity.firework_rocket.twinkle", "entity.firework_rocket.twinkle_far", "item.totem.use", "entity.generic.explode", "entity.tnt.primed",
			"entity.player.hurt", "entity.player.attack.strong", "entity.zombie.ambient"
		};
		foreach (string key in array)
		{
			if (!events.TryGetValue(key, out var value))
			{
				continue;
			}
			Sound[] sounds = value.sounds;
			foreach (Sound sound in sounds)
			{
				if (!clips.ContainsKey(sound.path))
				{
					ResourceRequest request = Resources.LoadAsync<AudioClip>(sound.path);
					yield return request;
					if (request.asset != null)
					{
						clips[sound.path] = (AudioClip)request.asset;
					}
				}
			}
		}
	}

	private void Update()
	{
		if (manager == null || !manager.isMinecraftMode)
		{
			StopAll();
			return;
		}
		bool worldPaused = manager.WorldPaused;
		if (worldPaused == paused)
		{
			return;
		}
		paused = worldPaused;
		foreach (AudioSource voice in voices)
		{
			if (voice != null)
			{
				if (worldPaused)
				{
					voice.Pause();
				}
				else
				{
					voice.UnPause();
				}
			}
		}
	}

	public void StopAll()
	{
		foreach (AudioSource voice in voices)
		{
			if (voice != null)
			{
				voice.Stop();
			}
		}
		paused = false;
	}

	public void TickFootsteps()
	{
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		MinecraftPlayerController minecraftController = manager.minecraftController;
		MinecraftPhysics minecraftPhysics = ((minecraftController != null) ? minecraftController.Simulation : null);
		if (minecraftPhysics == null || !minecraftPhysics.onGround || minecraftPhysics.flying || minecraftPhysics.spectator || minecraftPhysics.pose == PlayerPose.Crouching)
		{
			return;
		}
		MinecraftBoats component = GetComponent<MinecraftBoats>();
		if ((object)component != null && component.IsRiding)
		{
			return;
		}
		MinecraftRails component2 = GetComponent<MinecraftRails>();
		if ((object)component2 != null && component2.IsRiding)
		{
			return;
		}
		stepDistance += Math.Sqrt(minecraftPhysics.lastMovement.HorizontalSquared) * 0.6;
		if (!(stepDistance <= nextStep))
		{
			nextStep = Math.Floor(stepDistance) + 1.0;
			MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(base.transform.position - Vector3.up * 0.01f));
			PlayBlock((minecraftPlacedBlock != null) ? minecraftPlacedBlock.blockId : "school:floor", "step", base.transform.position, null, MinecraftSoundOptions.Category.Players);
			if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "dampens_vibrations"))
			{
				MinecraftSculk.Emit(1, base.transform.position, player: true);
			}
		}
	}

	public static bool PlayAt(string eventId, Vector3 position, float volume = 1f, float pitch = 1f, MinecraftSoundOptions.Category? category = null)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode)
		{
			return false;
		}
		MinecraftAudio minecraftAudio = instance.GetComponent<MinecraftAudio>();
		if (minecraftAudio == null)
		{
			minecraftAudio = instance.gameObject.AddComponent<MinecraftAudio>();
		}
		return minecraftAudio.Play(eventId, position, volume, pitch, category);
	}

	private bool Play(string id, Vector3 position, float volume, float pitch, MinecraftSoundOptions.Category? category)
	{
		LoadCatalog();
		if (!events.TryGetValue(Normalize(id), out var value))
		{
			return false;
		}
		int num = 0;
		Sound[] sounds = value.sounds;
		foreach (Sound sound in sounds)
		{
			num += Math.Max(1, sound.weight);
		}
		int num2 = UnityEngine.Random.Range(0, num);
		Sound sound2 = value.sounds[0];
		sounds = value.sounds;
		foreach (Sound sound3 in sounds)
		{
			num2 -= Math.Max(1, sound3.weight);
			if (num2 < 0)
			{
				sound2 = sound3;
				break;
			}
		}
		if (!clips.TryGetValue(sound2.path, out var value2))
		{
			value2 = Resources.Load<AudioClip>(sound2.path);
			if (value2 == null)
			{
				return false;
			}
			clips[sound2.path] = value2;
		}
		AudioSource audioSource = null;
		foreach (AudioSource voice in voices)
		{
			if (!voice.isPlaying)
			{
				audioSource = voice;
				break;
			}
		}
		if (audioSource == null && voices.Count < 32)
		{
			if (voiceRoot == null)
			{
				voiceRoot = new GameObject("Minecraft sounds").transform;
			}
			GameObject obj = new GameObject("Minecraft sound");
			obj.transform.SetParent(voiceRoot, worldPositionStays: false);
			audioSource = obj.AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			voices.Add(audioSource);
		}
		if (audioSource == null)
		{
			audioSource = voices[nextVoice++ % voices.Count];
		}
		audioSource.Stop();
		audioSource.dopplerLevel = 0f;
		audioSource.transform.position = position;
		audioSource.clip = value2;
		MinecraftSoundOptions.SetSource(audioSource, category ?? MinecraftSoundOptions.ForEvent(id), Mathf.Clamp01(volume * sound2.volume));
		audioSource.pitch = Mathf.Clamp(pitch * sound2.pitch, 0.25f, 4f);
		audioSource.spatialBlend = ((!(Normalize(id) == "item.totem.use") && !Normalize(id).StartsWith("ui.", StringComparison.Ordinal)) ? 1 : 0);
		audioSource.rolloffMode = AudioRolloffMode.Linear;
		audioSource.minDistance = 2.5f;
		audioSource.maxDistance = Mathf.Max(16f, 16f * volume) * 2.5f;
		audioSource.Play();
		PlayedCount++;
		return true;
	}

	private void OnDestroy()
	{
		if (voiceRoot != null)
		{
			UnityEngine.Object.Destroy(voiceRoot.gameObject);
		}
	}

	private static BlockSoundType SoundType(string blockId, Dictionary<string, string> state = null)
	{
		if (!blockSoundsLoaded)
		{
			blockSoundsLoaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/block_sounds26_3");
			if (textAsset != null)
			{
				BlockSoundCatalog blockSoundCatalog = JsonUtility.FromJson<BlockSoundCatalog>(textAsset.text);
				BlockSoundType[] types = blockSoundCatalog.types;
				foreach (BlockSoundType blockSoundType in types)
				{
					blockTypes[blockSoundType.id] = blockSoundType;
				}
				BlockSoundAssignment[] blocks = blockSoundCatalog.blocks;
				foreach (BlockSoundAssignment blockSoundAssignment in blocks)
				{
					blockSounds[blockSoundAssignment.id] = blockSoundAssignment.type;
				}
			}
		}
		blockId = blockId ?? "minecraft:stone";
		if (!blockId.Contains(":"))
		{
			blockId = "minecraft:" + blockId;
		}
		string value2;
		if (blockId == "minecraft:decorated_pot" && state != null && state.TryGetValue("cracked", out var value) && value == "true")
		{
			value2 = "DECORATED_POT_CRACKED";
		}
		else if (!blockSounds.TryGetValue(blockId, out value2))
		{
			MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.ForItem(blockId);
			value2 = ((minecraftBlockDefinition != null && blockSounds.TryGetValue(minecraftBlockDefinition.id, out var value3)) ? value3 : ((!blockId.StartsWith("school:", StringComparison.Ordinal)) ? "STONE" : ((blockId.Contains("desk") || blockId.Contains("chair") || blockId.Contains("table") || blockId.Contains("door")) ? "WOOD" : ((blockId.Contains("locker") || blockId.Contains("machine")) ? "METAL" : "STONE"))));
		}
		if (!blockTypes.TryGetValue(value2, out var value4))
		{
			return null;
		}
		return value4;
	}

	private static int ActionIndex(string action)
	{
		return action switch
		{
			"hit" => 3, 
			"place" => 2, 
			"step" => 1, 
			"break" => 0, 
			_ => 4, 
		};
	}

	public static string BlockEvent(string blockId, string action)
	{
		BlockSoundType blockSoundType = SoundType(blockId);
		return ((blockSoundType != null) ? blockSoundType.events[ActionIndex(action)] : null) ?? ("block.stone." + action);
	}

	public static bool PlayBlock(string blockId, string action, Vector3 position, Dictionary<string, string> state = null, MinecraftSoundOptions.Category? category = null)
	{
		BlockSoundType blockSoundType = SoundType(blockId, state);
		float num = blockSoundType?.volume ?? 1f;
		float num2 = blockSoundType?.pitch ?? 1f;
		switch (action)
		{
		case "hit":
			num = (num + 1f) / 8f;
			num2 *= 0.5f;
			break;
		case "break":
		case "place":
			num = (num + 1f) / 2f;
			num2 *= 0.8f;
			break;
		case "step":
			num *= 0.15f;
			break;
		}
		return PlayAt(((blockSoundType != null) ? blockSoundType.events[ActionIndex(action)] : null) ?? ("block.stone." + action), position, num, num2, category);
	}
}
