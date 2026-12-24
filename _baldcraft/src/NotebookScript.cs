using UnityEngine;

public class NotebookScript : MonoBehaviour
{
	public float openingDistance;

	public GameControllerScript gc;

	public BaldiScript bsc;

	public float respawnTime;

	public bool up;

	public Transform player;

	public GameObject learningGame;

	public AudioSource audioDevice;

	private void Start()
	{
		up = true;
	}

	private void Update()
	{
		if (gc.mode == "endless")
		{
			if (respawnTime > 0f)
			{
				if ((base.transform.position - player.position).magnitude > 60f)
				{
					respawnTime -= Time.deltaTime;
				}
			}
			else if (!up)
			{
				base.transform.position = new Vector3(base.transform.position.x, 4f, base.transform.position.z);
				up = true;
				audioDevice.Play();
			}
		}
		if (MinecraftInteract.InteractPressed(held: true) && Time.timeScale != 0f && MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit))
		{
			TryCollect(hit);
		}
	}

	public bool TryCollect(RaycastHit hit)
	{
		if (!base.isActiveAndEnabled || !up || gc == null || gc.IsLearningActive || Time.timeScale == 0f || hit.collider == null || hit.collider.GetComponentInParent<NotebookScript>() != this || player == null || learningGame == null || learningGame.GetComponent<MathGameScript>() == null || !MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, openingDistance))
		{
			return false;
		}
		if (!gc.TryBeginNotebook(this))
		{
			return false;
		}
		up = false;
		base.transform.position = new Vector3(base.transform.position.x, -20f, base.transform.position.z);
		respawnTime = 120f;
		MathGameScript component = Object.Instantiate(learningGame).GetComponent<MathGameScript>();
		component.gc = gc;
		component.baldiScript = bsc;
		component.playerPosition = player.position;
		return true;
	}
}
