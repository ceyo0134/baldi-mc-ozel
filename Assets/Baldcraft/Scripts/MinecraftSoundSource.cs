using System;
using UnityEngine;

[DefaultExecutionOrder(32000)]
public sealed class MinecraftSoundSource : MonoBehaviour
{
	[Serializable]
	private sealed class RouteState
	{
		public MinecraftSoundOptions.Category category;

		public float authored = 1f;

		public float applied = -1f;

		public bool initialized;
	}

	[SerializeField]
	private AudioSource target;

	[SerializeField]
	private RouteState state = new RouteState();

	public AudioSource Target => target;

	public MinecraftSoundOptions.Category Category => state.category;

	public void Bind(AudioSource source, MinecraftSoundOptions.Category category, float authored)
	{
		target = source;
		state.category = category;
		state.authored = authored;
		state.initialized = true;
		MinecraftSoundOptions.Register(this);
		WriteGain();
	}

	private void Awake()
	{
		if (Application.isPlaying && target != null)
		{
			MinecraftSoundOptions.Register(this);
			Apply();
		}
	}

	private void OnEnable()
	{
		if (Application.isPlaying && target != null)
		{
			MinecraftSoundOptions.Register(this);
			Apply();
		}
	}

	public void Apply()
	{
		if (Application.isPlaying && !(target == null))
		{
			float volume = target.volume;
			if (!state.initialized || !Mathf.Approximately(volume, state.applied))
			{
				state.authored = volume;
				state.initialized = true;
			}
			float num = Mathf.Clamp01(state.authored * MinecraftSoundOptions.Gain(state.category));
			state.applied = num;
			if (!Mathf.Approximately(volume, num))
			{
				target.volume = num;
			}
		}
	}

	private void WriteGain()
	{
		if (!(target == null))
		{
			state.applied = Mathf.Clamp01(state.authored * MinecraftSoundOptions.Gain(state.category));
			target.volume = state.applied;
		}
	}

	private void LateUpdate()
	{
		if (target != null && !Mathf.Approximately(target.volume, state.applied))
		{
			Apply();
		}
	}

	private void OnDestroy()
	{
		MinecraftSoundOptions.Unregister(this);
	}
}
