using UnityEngine;

public class EndlessNotebookScript : MonoBehaviour
{
	public float openingDistance;

	public GameControllerScript gc;

	public Transform player;

	public GameObject learningGame;

	private void Start()
	{
		gc = GameObject.Find("Game Controller").GetComponent<GameControllerScript>();
		player = GameObject.Find("Player").GetComponent<Transform>();
	}

	private void Update()
	{
		if (((MinecraftIntegrationManager.Instance != null && MinecraftIntegrationManager.Instance.isMinecraftMode) ? MinecraftInteract.InteractPressed() : Input.GetMouseButtonDown(0)) && MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit))
		{
			TryCollect(hit);
		}
	}

	public bool TryCollect(RaycastHit hit)
	{
		if (!base.isActiveAndEnabled || gc == null || gc.IsLearningActive || Time.timeScale == 0f || hit.collider == null || hit.collider.GetComponentInParent<EndlessNotebookScript>() != this || player == null || learningGame == null || !MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, openingDistance))
		{
			return false;
		}
		if (!gc.TryBeginNotebook(this))
		{
			return false;
		}
		base.gameObject.SetActive(value: false);
		learningGame.SetActive(value: true);
		return true;
	}
}
