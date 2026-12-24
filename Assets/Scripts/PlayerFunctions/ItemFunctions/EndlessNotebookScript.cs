using UnityEngine;

public class EndlessNotebookScript : MonoBehaviour
{
	private void Start()
	{
		gc = GameObject.Find("Game Controller").GetComponent<GameControllerScript>(); //Find the game controller object
		player = GameObject.Find("Player").GetComponent<Transform>(); //Find the player object
	}
	private void Update()
	{
		if (((MinecraftIntegrationManager.Instance != null && MinecraftIntegrationManager.Instance.isMinecraftMode) ? MinecraftInteract.InteractPressed() : ControlFreak2.CF2Input.GetMouseButtonDown(0))) //If left clicked
		{
			Ray ray = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
			RaycastHit raycastHit;
			if (MinecraftInteract.Raycast(ray, out raycastHit) && (raycastHit.transform.tag == "Notebook" & MinecraftInteract.WithinLegacyRange(player.position, transform.position, openingDistance))) //If it is a notebook
			{
				gameObject.SetActive(false); //Disable the object being clicked
				gc.CollectNotebook(); //Collect the notebook
				learningGame.SetActive(true); //Activate the learning game
			}
		}
	}
	public float openingDistance;
	public GameControllerScript gc;
	public Transform player;
	public GameObject learningGame;
}
