using System;
using UnityEngine;

[ExecuteAlways]
[DefaultExecutionOrder(-10000)]
[DisallowMultipleComponent]
public sealed class MinecraftMenuMusic : MonoBehaviour
{
	[Serializable]
	private sealed class Track
	{
		public string resource;

		public int weight = 1;

		public float volume = 1f;
	}

	[Serializable]
	private sealed class Playlist
	{
		public Track[] tracks;
	}

	private AudioSource source;

	private Playlist playlist;

	private ResourceRequest loading;

	private Track requested;

	private float nextSongAt;

	private float checkEndAt;

	private bool initialized;

	private bool stopped;

	private bool playing;

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			initialized = false;
			stopped = false;
		}
		Initialize();
	}

	public void Initialize()
	{
		if (base.gameObject.scene.name != "MainMenu" || (Application.isPlaying && (MinecraftStartupLoading.IsBlocking || MinecraftStartupLoading.IsVisible)))
		{
			return;
		}
		AudioSource[] array = UnityEngine.Object.FindObjectsOfType<AudioSource>(includeInactive: true);
		foreach (AudioSource audioSource in array)
		{
			if (!(audioSource.gameObject.scene != base.gameObject.scene) && !audioSource.transform.IsChildOf(base.transform))
			{
				if (Application.isPlaying)
				{
					audioSource.Stop();
				}
				audioSource.playOnAwake = false;
				audioSource.enabled = false;
			}
		}
		if (Application.isPlaying && !initialized)
		{
			initialized = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftMenu/menu_music");
			if (textAsset != null)
			{
				playlist = JsonUtility.FromJson<Playlist>(textAsset.text);
			}
			if (playlist == null || playlist.tracks == null || playlist.tracks.Length == 0)
			{
				Debug.LogWarning("Minecraft menu music playlist is missing.", this);
				stopped = true;
				return;
			}
			GameObject gameObject = new GameObject("Minecraft menu music");
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			source = gameObject.AddComponent<AudioSource>();
			source.playOnAwake = false;
			source.loop = false;
			source.spatialBlend = 0f;
			source.dopplerLevel = 0f;
			source.bypassReverbZones = true;
			source.priority = 0;
			nextSongAt = Time.unscaledTime + 5f;
		}
	}

	private void Update()
	{
		if (!Application.isPlaying || !initialized || stopped || source == null)
		{
			return;
		}
		if (loading != null)
		{
			if (loading.isDone)
			{
				AudioClip audioClip = loading.asset as AudioClip;
				loading = null;
				if (audioClip == null)
				{
					Debug.LogWarning("Missing Minecraft menu track: " + requested.resource, this);
					ScheduleNext();
					return;
				}
				source.clip = audioClip;
				MinecraftSoundOptions.SetSource(source, MinecraftSoundOptions.Category.Music, requested.volume);
				source.Play();
				playing = true;
				checkEndAt = Time.unscaledTime + 0.25f;
			}
			return;
		}
		if (playing)
		{
			if (Time.unscaledTime < checkEndAt || source.isPlaying || source.clip.loadState == AudioDataLoadState.Loading)
			{
				return;
			}
			ReleaseTrack();
			ScheduleNext();
		}
		if (Time.unscaledTime < nextSongAt)
		{
			return;
		}
		int num = 0;
		Track[] tracks = playlist.tracks;
		foreach (Track track in tracks)
		{
			num += Mathf.Max(1, track.weight);
		}
		int num2 = UnityEngine.Random.Range(0, num);
		requested = playlist.tracks[playlist.tracks.Length - 1];
		tracks = playlist.tracks;
		foreach (Track track2 in tracks)
		{
			num2 -= Mathf.Max(1, track2.weight);
			if (num2 < 0)
			{
				requested = track2;
				break;
			}
		}
		loading = Resources.LoadAsync<AudioClip>(requested.resource);
	}

	private void ScheduleNext()
	{
		playing = false;
		nextSongAt = Time.unscaledTime + (float)UnityEngine.Random.Range(20, 601) / 20f;
	}

	private void ReleaseTrack()
	{
		if (!(source == null))
		{
			AudioClip clip = source.clip;
			source.Stop();
			source.clip = null;
			if (clip != null)
			{
				Resources.UnloadAsset(clip);
			}
			playing = false;
		}
	}

	public void StopForGameplay()
	{
		stopped = true;
		if (Application.isPlaying)
		{
			ReleaseTrack();
		}
	}

	private void OnDisable()
	{
		if (Application.isPlaying)
		{
			StopForGameplay();
			loading = null;
			if (source != null)
			{
				UnityEngine.Object.Destroy(source.gameObject);
			}
			source = null;
			initialized = false;
		}
	}
}
