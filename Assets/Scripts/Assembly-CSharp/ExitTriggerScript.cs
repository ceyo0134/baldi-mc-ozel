using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTriggerScript : MonoBehaviour
{
	private EntranceScript entrance;

	public GameControllerScript gc;

	public string ResultsScene;

	public string SecretScene;

	private void Awake()
	{
		entrance = GetComponentInParent<EntranceScript>();
	}

	private void OnTriggerEnter(Collider other)
	{
		TryEscape(other);
	}

	private void OnTriggerStay(Collider other)
	{
		TryEscape(other);
	}

	private void TryEscape(Collider other)
	{
		if (gc != null && gc.TryCompleteStory(entrance, other))
		{
			Time.timeScale = 1f;
			if (gc.failedNotebooks >= 7)
			{
				SceneManager.LoadScene(SecretScene);
			}
			else
			{
				SceneManager.LoadScene(ResultsScene);
			}
		}
	}
}
