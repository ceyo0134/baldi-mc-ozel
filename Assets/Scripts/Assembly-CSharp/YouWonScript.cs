using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonScript : MonoBehaviour
{
	private float delay;

	private bool returningToMenu;

	private void Start()
	{
		delay = 10f;
		Time.timeScale = 1f;
	}

	private void Update()
	{
		if (!returningToMenu)
		{
			delay -= Time.unscaledDeltaTime;
			if (delay <= 0f)
			{
				returningToMenu = true;
				Time.timeScale = 1f;
				AudioListener.pause = false;
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				SceneManager.LoadSceneAsync("MainMenu");
			}
		}
	}
}
