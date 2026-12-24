using UnityEngine;
using UnityEngine.SceneManagement;

public class Script : MonoBehaviour
{
	private static int returningSceneHandle = -1;

	public AudioSource audioDevice;

	private bool played;

	private bool returningToMenu;

	private bool playbackStarted;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetReturnState()
	{
		returningSceneHandle = -1;
	}

	private void Start()
	{
		Camera main = Camera.main;
		if (main != null && main.gameObject.scene == base.gameObject.scene)
		{
			main.GetComponent<CameraScript>()?.EnableSecretLook();
		}
	}

	private void Update()
	{
		if (played && !returningToMenu && returningSceneHandle != base.gameObject.scene.handle && !(audioDevice == null) && audioDevice.isActiveAndEnabled && !AudioListener.pause && !(Time.timeScale <= 0f))
		{
			if (audioDevice.isPlaying)
			{
				playbackStarted = true;
			}
			else if (playbackStarted)
			{
				returningToMenu = true;
				returningSceneHandle = base.gameObject.scene.handle;
				Time.timeScale = 1f;
				AudioListener.pause = false;
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				SceneManager.LoadSceneAsync("MainMenu");
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.name == "Player" && !played && audioDevice != null)
		{
			audioDevice.Play();
			playbackStarted = audioDevice.isPlaying;
			played = true;
		}
	}
}
