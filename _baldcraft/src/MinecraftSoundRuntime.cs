using UnityEngine;

public sealed class MinecraftSoundRuntime : MonoBehaviour
{
	private void OnApplicationFocus(bool focused)
	{
		MinecraftSoundOptions.Focus(focused);
	}

	private void OnApplicationPause(bool paused)
	{
		MinecraftSoundOptions.Focus(!paused && Application.isFocused);
	}

	private void OnApplicationQuit()
	{
		MinecraftSoundOptions.Save();
	}
}
