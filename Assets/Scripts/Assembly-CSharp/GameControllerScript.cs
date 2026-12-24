using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControllerScript : MonoBehaviour
{
	private readonly HashSet<UnityEngine.Object> collectedStoryNotebooks = new HashSet<UnityEngine.Object>();

	private readonly HashSet<EntranceScript> reachedExits = new HashSet<EntranceScript>();

	private bool storyCompletionStarted;

	private bool allNotebooksAnnounced;

	private readonly Dictionary<GameObject, bool> learningHudStates = new Dictionary<GameObject, bool>();

	public CursorControllerScript cursorController;

	public PlayerScript player;

	public Transform playerTransform;

	public CharacterController playerCharacter;

	public Collider playerCollider;

	public AILocationSelectorScript AILocationSelector;

	public Transform cameraTransform;

	public Camera playerCamera;

	private int cullingMask;

	public EntranceScript entrance_0;

	public EntranceScript entrance_1;

	public EntranceScript entrance_2;

	public EntranceScript entrance_3;

	public GameObject baldiTutor;

	public GameObject baldi;

	public BaldiScript baldiScrpt;

	public AudioClip aud_Prize;

	public AudioClip aud_PrizeMobile;

	public AudioClip aud_AllNotebooks;

	public AudioClip aud_Teleport;

	private bool flipped;

	public GameObject principal;

	public GameObject crafters;

	public GameObject playtime;

	public PlaytimeScript playtimeScript;

	public GameObject gottaSweep;

	public GameObject bully;

	public GameObject firstPrize;

	public GameObject TestEnemy;

	public FirstPrizeScript firstPrizeScript;

	public GameObject quarter;

	public AudioSource tutorBaldi;

	public RectTransform boots;

	public string mode;

	public int notebooks;

	public int failedNotebooks;

	public bool spoopMode;

	public bool finaleMode;

	public bool debugMode;

	public bool mouseLocked;

	public int exitsReached;

	public int itemSelected;

	public int[] item = new int[3];

	public RawImage[] itemSlot = new RawImage[3];

	private string[] itemNames = new string[12]
	{
		"Nothing", "Energy flavored Zesty Bar", "Yellow Door Lock", "Principal's Keys", "BSODA", "Quarter", "Baldi Anti Hearing and Disorienting Tape", "Alarm Clock", "WD-NoSquee (Door Type)", "Safety Scissors",
		"Big Ol' Boots", "Teleportation Teleporter"
	};

	public TMP_Text itemText;

	public Texture[] itemTextures = new Texture[10];

	public GameObject bsodaSpray;

	public GameObject alarmClock;

	public TMP_Text notebookCount;

	public GameObject pauseMenu;

	public string ExitGameScene;

	public GameObject highScoreText;

	public GameObject warning;

	public GameObject reticle;

	public RectTransform itemSelect;

	public int[] itemSelectOffset;

	public int itemSelectPosition;

	private bool gamePaused;

	public bool isMinecraftMode;

	private bool learningActive;

	private float gameOverDelay;

	public string GameOverScene;

	private AudioSource audioDevice;

	public AudioClip aud_Soda;

	public AudioClip aud_Spray;

	public AudioClip aud_buzz;

	public AudioClip aud_Hang;

	public AudioClip aud_MachineQuiet;

	public AudioClip aud_MachineStart;

	public AudioClip aud_MachineRev;

	public AudioClip aud_MachineLoop;

	public AudioClip aud_Switch;

	public AudioSource schoolMusic;

	public AudioSource learnMusic;

	public bool IsLearningActive => learningActive;

	public bool IsGamePaused => gamePaused;

	private void Start()
	{
		cullingMask = playerCamera.cullingMask;
		audioDevice = GetComponent<AudioSource>();
		mode = ((PlayerPrefs.GetString("CurrentMode", "story") == "endless") ? "endless" : "story");
		if (mode == "endless")
		{
			baldiScrpt.endless = true;
		}
		schoolMusic.Play();
		LockMouse();
		UpdateNotebookCount();
		itemSelected = 0;
		gameOverDelay = 0.5f;
	}

	private void Update()
	{
		if (!learningActive)
		{
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.PauseOrCancel) && !player.gameOver)
			{
				bool num = MinecraftChatSystem.Instance != null && MinecraftChatSystem.Instance.isChatOpen;
				MinecraftInventory minecraftInventory = ((isMinecraftMode && MinecraftIntegrationManager.Instance != null) ? MinecraftIntegrationManager.Instance.GetComponent<MinecraftInventory>() : null);
				MinecraftSigns minecraftSigns = ((isMinecraftMode && MinecraftIntegrationManager.Instance != null) ? MinecraftIntegrationManager.Instance.GetComponent<MinecraftSigns>() : null);
				bool num2 = num | (minecraftSigns != null && minecraftSigns.IsEditing);
				MinecraftCommandBlockEntities minecraftCommandBlockEntities = ((isMinecraftMode && MinecraftIntegrationManager.Instance != null) ? MinecraftIntegrationManager.Instance.GetComponent<MinecraftCommandBlockEntities>() : null);
				if (!(num2 | (minecraftCommandBlockEntities != null && minecraftCommandBlockEntities.IsEditing) | (minecraftInventory != null && minecraftInventory.IsOpen) | (isMinecraftMode && MinecraftIntegrationManager.Instance != null && MinecraftIntegrationManager.Instance.GetComponent<MinecraftPlayerStats>().IsDead) | (isMinecraftMode && MinecraftPauseOptions.BlocksLegacyPauseKey(this)) | (isMinecraftMode && MinecraftIntegrationManager.Instance != null && MinecraftIntegrationManager.Instance.PauseInputConsumed)))
				{
					if (!gamePaused)
					{
						PauseGame();
					}
					else
					{
						UnpauseGame();
					}
				}
			}
			if (!MinecraftPauseOptions.IsVisible(this) && Input.GetKeyDown(KeyCode.Y) && gamePaused)
			{
				ExitGame();
			}
			else if (!MinecraftPauseOptions.IsVisible(this) && Input.GetKeyDown(KeyCode.N) && gamePaused)
			{
				UnpauseGame();
			}
			if (!gamePaused & (Time.timeScale != 1f))
			{
				Time.timeScale = 1f;
			}
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.UseItem) && Time.timeScale != 0f && !isMinecraftMode)
			{
				UseItem();
			}
			if (Input.GetAxis("Mouse ScrollWheel") > 0f && Time.timeScale != 0f && !isMinecraftMode)
			{
				DecreaseItemSelection();
			}
			else if (Input.GetAxis("Mouse ScrollWheel") < 0f && Time.timeScale != 0f && !isMinecraftMode)
			{
				IncreaseItemSelection();
			}
			if (Time.timeScale != 0f && !isMinecraftMode)
			{
				if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot0))
				{
					itemSelected = 0;
					UpdateItemSelection();
				}
				else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot1))
				{
					itemSelected = 1;
					UpdateItemSelection();
				}
				else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot2))
				{
					itemSelected = 2;
					UpdateItemSelection();
				}
			}
		}
		else if (Time.timeScale != 0f)
		{
			Time.timeScale = 0f;
		}
		if ((player.stamina < 0f) & !warning.activeSelf)
		{
			warning.SetActive(value: true);
		}
		else if ((player.stamina > 0f) & warning.activeSelf)
		{
			warning.SetActive(value: false);
		}
		if (player.gameOver)
		{
			if (mode == "endless" && notebooks > PlayerPrefs.GetInt("HighBooks") && !highScoreText.activeSelf)
			{
				highScoreText.SetActive(value: true);
			}
			Time.timeScale = 0f;
			gameOverDelay -= Time.unscaledDeltaTime * 0.5f;
			playerCamera.farClipPlane = gameOverDelay * 400f;
			audioDevice.PlayOneShot(aud_buzz);
			if (gameOverDelay <= 0f)
			{
				if (mode == "endless")
				{
					if (notebooks > PlayerPrefs.GetInt("HighBooks"))
					{
						PlayerPrefs.SetInt("HighBooks", notebooks);
					}
					PlayerPrefs.SetInt("CurrentBooks", notebooks);
				}
				Time.timeScale = 1f;
				SceneManager.LoadScene(GameOverScene);
			}
		}
		if (finaleMode && !audioDevice.isPlaying && exitsReached == 3)
		{
			audioDevice.clip = aud_MachineLoop;
			audioDevice.loop = true;
			audioDevice.Play();
		}
	}

	private void UpdateNotebookCount()
	{
		if (mode == "story")
		{
			notebooks = Mathf.Clamp(notebooks, 0, 7);
		}
		if (notebookCount != null)
		{
			if (mode == "story")
			{
				notebookCount.text = notebooks + "/7 Notebooks";
			}
			else
			{
				notebookCount.text = notebooks + " Notebooks";
			}
		}
		if (notebooks >= 7 && mode == "story" && !finaleMode)
		{
			ActivateFinaleMode();
		}
	}

	public void CollectNotebook()
	{
		if (mode == "story" && notebooks >= 7)
		{
			UpdateNotebookCount();
			return;
		}
		notebooks++;
		UpdateNotebookCount();
	}

	public bool TryBeginNotebook(UnityEngine.Object notebook)
	{
		if (notebook == null || learningActive || gamePaused || Time.timeScale == 0f || (mode == "story" && (notebooks >= 7 || collectedStoryNotebooks.Contains(notebook))))
		{
			return false;
		}
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance != null && instance.GameController == this && instance.isMinecraftMode)
		{
			if (!instance.isSpectator)
			{
				MinecraftPlayerStats component = instance.GetComponent<MinecraftPlayerStats>();
				if ((object)component == null || !component.IsDead)
				{
					goto IL_0093;
				}
			}
			return false;
		}
		goto IL_0093;
		IL_0093:
		ActivateLearningGame();
		if (mode == "story")
		{
			collectedStoryNotebooks.Add(notebook);
		}
		CollectNotebook();
		return true;
	}

	public bool IsProgressionPlayer(Collider other)
	{
		if (other == null || player == null || player.gameOver)
		{
			return false;
		}
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance != null && instance.isMinecraftMode)
		{
			if (!(instance.GameController != this) && !instance.isSpectator)
			{
				MinecraftPlayerStats component = instance.GetComponent<MinecraftPlayerStats>();
				if ((object)component == null || !component.IsDead)
				{
					MinecraftBodyProxy componentInParent = other.GetComponentInParent<MinecraftBodyProxy>();
					if (componentInParent != null)
					{
						if (componentInParent.owner != null && componentInParent.owner == instance.minecraftController)
						{
							return componentInParent.owner.isActive;
						}
						return false;
					}
					return other.transform.IsChildOf(instance.transform);
				}
			}
			return false;
		}
		return other.transform.IsChildOf(player.transform);
	}

	public bool TryReachExit(EntranceScript entrance, Collider other)
	{
		if (mode != "story" || !finaleMode || notebooks < 7 || learningActive || gamePaused || exitsReached >= 3 || entrance == null || !IsProgressionPlayer(other) || !reachedExits.Add(entrance))
		{
			return false;
		}
		ExitReached();
		return true;
	}

	public bool TryCompleteStory(EntranceScript entrance, Collider other)
	{
		if (storyCompletionStarted || mode != "story" || !finaleMode || notebooks < 7 || exitsReached < 3 || entrance == null || reachedExits.Contains(entrance) || learningActive || gamePaused || !IsProgressionPlayer(other))
		{
			return false;
		}
		storyCompletionStarted = true;
		return true;
	}

	public void LockMouse()
	{
		if (!learningActive)
		{
			cursorController.LockCursor();
			mouseLocked = true;
			reticle.SetActive(value: true);
		}
	}

	public void UnlockMouse()
	{
		cursorController.UnlockCursor();
		mouseLocked = false;
		reticle.SetActive(value: false);
	}

	public void PauseGame()
	{
		if (!learningActive)
		{
			UnlockMouse();
			Time.timeScale = 0f;
			gamePaused = true;
			pauseMenu.SetActive(value: true);
		}
	}

	public void ExitGame()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(ExitGameScene);
	}

	public void UnpauseGame()
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if ((object)instance != null && instance.isMinecraftMode)
		{
			MinecraftIntegrationManager.Instance.ConsumeGuiCloseInput();
		}
		Time.timeScale = 1f;
		gamePaused = false;
		pauseMenu.SetActive(value: false);
		LockMouse();
	}

	public void ActivateSpoopMode()
	{
		spoopMode = true;
		entrance_0.Lower();
		entrance_1.Lower();
		entrance_2.Lower();
		entrance_3.Lower();
		baldiTutor.SetActive(value: false);
		baldi.SetActive(value: true);
		principal.SetActive(value: true);
		crafters.SetActive(value: true);
		playtime.SetActive(value: true);
		gottaSweep.SetActive(value: true);
		bully.SetActive(value: true);
		firstPrize.SetActive(value: true);
		audioDevice.PlayOneShot(aud_Hang);
		learnMusic.Stop();
		schoolMusic.Stop();
	}

	private void ActivateFinaleMode()
	{
		if (!(mode != "story") && !finaleMode && notebooks >= 7)
		{
			finaleMode = true;
			entrance_0.Raise();
			entrance_1.Raise();
			entrance_2.Raise();
			entrance_3.Raise();
		}
	}

	public void GetAngry(float value)
	{
		if (!spoopMode)
		{
			ActivateSpoopMode();
		}
		baldiScrpt.GetAngry(value);
	}

	private void HideLearningHud(GameObject root)
	{
		if (root == null)
		{
			return;
		}
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (!learningHudStates.ContainsKey(transform.gameObject))
			{
				learningHudStates[transform.gameObject] = transform.gameObject.activeSelf;
			}
		}
		root.SetActive(value: false);
	}

	private void RestoreLearningHud()
	{
		foreach (KeyValuePair<GameObject, bool> learningHudState in learningHudStates)
		{
			if (learningHudState.Key != null)
			{
				learningHudState.Key.SetActive(learningHudState.Value);
			}
		}
		learningHudStates.Clear();
	}

	public void ActivateLearningGame()
	{
		if (!learningActive)
		{
			learningActive = true;
			learningHudStates.Clear();
			Canvas canvas = ((notebookCount != null) ? notebookCount.GetComponentInParent<Canvas>(includeInactive: true) : null);
			HideLearningHud((canvas != null) ? canvas.gameObject : GameObject.Find("Hud"));
			MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
			MinecraftPlayerStats minecraftPlayerStats = ((instance != null) ? instance.GetComponent<MinecraftPlayerStats>() : null);
			if (minecraftPlayerStats != null && minecraftPlayerStats.minecraftCanvas != null)
			{
				HideLearningHud(minecraftPlayerStats.minecraftCanvas.gameObject);
			}
			UnlockMouse();
			tutorBaldi.Stop();
			if (!spoopMode)
			{
				schoolMusic.Stop();
				learnMusic.Play();
			}
		}
	}

	public void DeactivateLearningGame(GameObject subject)
	{
		if (!learningActive)
		{
			if (subject != null)
			{
				UnityEngine.Object.Destroy(subject);
			}
			return;
		}
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if ((object)instance != null && instance.isMinecraftMode)
		{
			MinecraftIntegrationManager.Instance.ConsumeGuiCloseInput();
		}
		playerCamera.cullingMask = cullingMask;
		learningActive = false;
		UnityEngine.Object.Destroy(subject);
		Time.timeScale = (gamePaused ? 0f : 1f);
		if (!gamePaused)
		{
			LockMouse();
		}
		RestoreLearningHud();
		UpdateNotebookCount();
		if (player.stamina < 100f)
		{
			player.stamina = 100f;
		}
		if (!spoopMode)
		{
			schoolMusic.Play();
			learnMusic.Stop();
		}
		if ((notebooks == 1) & !spoopMode)
		{
			quarter.SetActive(value: true);
			tutorBaldi.PlayOneShot(aud_Prize);
		}
		else if (finaleMode && mode == "story" && !allNotebooksAnnounced)
		{
			allNotebooksAnnounced = true;
			audioDevice.PlayOneShot(aud_AllNotebooks, 0.8f);
		}
	}

	private void IncreaseItemSelection()
	{
		itemSelected++;
		if (itemSelected > 2)
		{
			itemSelected = 0;
		}
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	private void DecreaseItemSelection()
	{
		itemSelected--;
		if (itemSelected < 0)
		{
			itemSelected = 2;
		}
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	private void UpdateItemSelection()
	{
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	public void CollectItem(int item_ID)
	{
		if (isMinecraftMode && MinecraftIntegrationManager.Instance != null)
		{
			MinecraftInventory component = MinecraftIntegrationManager.Instance.GetComponent<MinecraftInventory>();
			MinecraftItemStack stack = new MinecraftItemStack(MinecraftItemRegistry.FromSchoolItem(item_ID));
			if (component.Add(stack) > 0)
			{
				component.Drop(stack);
			}
			component.GetComponent<MinecraftItemUse>()?.ProtectSchoolPickup();
			return;
		}
		if (item[0] == 0)
		{
			item[0] = item_ID;
			itemSlot[0].texture = itemTextures[item_ID];
		}
		else if (item[1] == 0)
		{
			item[1] = item_ID;
			itemSlot[1].texture = itemTextures[item_ID];
		}
		else if (item[2] == 0)
		{
			item[2] = item_ID;
			itemSlot[2].texture = itemTextures[item_ID];
		}
		else
		{
			item[itemSelected] = item_ID;
			itemSlot[itemSelected].texture = itemTextures[item_ID];
		}
		UpdateItemName();
	}

	public bool UseMinecraftSchoolItem(int itemId)
	{
		if (!isMinecraftMode || itemId <= 0)
		{
			return false;
		}
		int num = itemSelected;
		int[] array = (int[])item.Clone();
		Transform transform = cameraTransform;
		itemSelected = 0;
		item[0] = itemId;
		if (Camera.main != null)
		{
			cameraTransform = Camera.main.transform;
		}
		try
		{
			UseItem();
			return item[0] == 0;
		}
		finally
		{
			Array.Copy(array, item, array.Length);
			itemSelected = num;
			cameraTransform = transform;
			for (int i = 0; i < item.Length && i < itemSlot.Length; i++)
			{
				itemSlot[i].texture = itemTextures[item[i]];
			}
			UpdateItemName();
		}
	}

	public void UseMinecraftItem(int slot)
	{
		if (!isMinecraftMode || slot < 0 || slot >= item.Length)
		{
			return;
		}
		int num = itemSelected;
		Transform transform = cameraTransform;
		itemSelected = slot;
		if (Camera.main != null)
		{
			cameraTransform = Camera.main.transform;
		}
		try
		{
			UseItem();
		}
		finally
		{
			itemSelected = num;
			cameraTransform = transform;
		}
	}

	public void ConsumeMinecraftItem(int slot)
	{
		if (isMinecraftMode && slot >= 0 && slot < item.Length)
		{
			int num = itemSelected;
			itemSelected = slot;
			ResetItem();
			itemSelected = num;
		}
	}

	private void UseItem()
	{
		if (item[itemSelected] == 0)
		{
			return;
		}
		if (item[itemSelected] == 1)
		{
			player.stamina = player.maxStamina * 2f;
			ResetItem();
		}
		else if (item[itemSelected] == 2)
		{
			if (MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit) && ((hit.collider.tag == "SwingingDoor") & MinecraftInteract.WithinLegacyRange(playerTransform.position, hit.transform.position, 10f, inclusive: true)))
			{
				hit.collider.gameObject.GetComponent<SwingingDoorScript>().LockDoor(15f);
				ResetItem();
			}
		}
		else if (item[itemSelected] == 3)
		{
			if (MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit2) && ((hit2.collider.tag == "Door") & MinecraftInteract.WithinLegacyRange(playerTransform.position, hit2.transform.position, 10f, inclusive: true)))
			{
				DoorScript component = hit2.collider.gameObject.GetComponent<DoorScript>();
				if (component.DoorLocked)
				{
					component.UnlockDoor();
					component.OpenDoor();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 4)
		{
			Vector3 position = playerTransform.position;
			Quaternion rotation = cameraTransform.rotation;
			if (isMinecraftMode)
			{
				MinecraftPlayerController component2 = playerTransform.GetComponent<MinecraftPlayerController>();
				if (component2 != null)
				{
					float num = component2.EyeHeight * component2.unitsPerBlock;
					position += Vector3.up * (num - Mathf.Min(1f, num * 0.5f));
				}
				rotation = Quaternion.Euler(0f, playerTransform.eulerAngles.y, 0f);
			}
			UnityEngine.Object.Instantiate(bsodaSpray, position, rotation);
			ResetItem();
			player.ResetGuilt("drink", 1f);
			audioDevice.PlayOneShot(aud_Soda);
		}
		else if (item[itemSelected] == 5)
		{
			if (MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit3))
			{
				if ((hit3.collider.name == "BSODAMachine") & MinecraftInteract.WithinLegacyRange(playerTransform.position, hit3.transform.position, 10f, inclusive: true))
				{
					ResetItem();
					CollectItem(4);
				}
				else if ((hit3.collider.name == "ZestyMachine") & MinecraftInteract.WithinLegacyRange(playerTransform.position, hit3.transform.position, 10f, inclusive: true))
				{
					ResetItem();
					CollectItem(1);
				}
				else if ((hit3.collider.name == "PayPhone") & MinecraftInteract.WithinLegacyRange(playerTransform.position, hit3.transform.position, 10f, inclusive: true))
				{
					hit3.collider.gameObject.GetComponent<TapePlayerScript>().Play();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 6)
		{
			if (MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit4) && ((hit4.collider.name == "TapePlayer") & MinecraftInteract.WithinLegacyRange(playerTransform.position, hit4.transform.position, 10f, inclusive: true)))
			{
				hit4.collider.gameObject.GetComponent<TapePlayerScript>().Play();
				ResetItem();
			}
		}
		else if (item[itemSelected] == 7)
		{
			UnityEngine.Object.Instantiate(alarmClock, playerTransform.position, cameraTransform.rotation).GetComponent<AlarmClockScript>().baldi = baldiScrpt;
			ResetItem();
		}
		else if (item[itemSelected] == 8)
		{
			if (MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit5) && ((hit5.collider.tag == "Door") & MinecraftInteract.WithinLegacyRange(playerTransform.position, hit5.transform.position, 10f, inclusive: true)))
			{
				hit5.collider.gameObject.GetComponent<DoorScript>().SilenceDoor();
				ResetItem();
				audioDevice.PlayOneShot(aud_Spray);
			}
		}
		else if (item[itemSelected] == 9)
		{
			Ray originalRay = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f));
			RaycastHit hit6;
			if (player.jumpRope)
			{
				player.DeactivateJumpRope();
				playtimeScript.Disappoint();
				ResetItem();
			}
			else if (MinecraftInteract.Raycast(originalRay, out hit6) && hit6.collider.name == "1st Prize")
			{
				firstPrizeScript.GoCrazy();
				ResetItem();
			}
		}
		else if (item[itemSelected] == 10)
		{
			player.ActivateBoots();
			StartCoroutine(BootAnimation());
			ResetItem();
		}
		else if (item[itemSelected] == 11)
		{
			StartCoroutine(Teleporter());
			ResetItem();
		}
	}

	private IEnumerator BootAnimation()
	{
		bool universe = isMinecraftMode;
		float time = 15f;
		float height = 375f;
		boots.gameObject.SetActive(value: true);
		Vector3 localPosition;
		while (height > -375f)
		{
			if (!MinecraftUniverseState.IsCurrent(universe))
			{
				yield return null;
				continue;
			}
			height -= 375f * Time.deltaTime;
			time -= Time.deltaTime;
			localPosition = boots.localPosition;
			localPosition.y = height;
			boots.localPosition = localPosition;
			yield return null;
		}
		while (!MinecraftUniverseState.IsCurrent(universe))
		{
			yield return null;
		}
		localPosition = boots.localPosition;
		localPosition.y = -375f;
		boots.localPosition = localPosition;
		boots.gameObject.SetActive(value: false);
		while (time > 0f)
		{
			if (!MinecraftUniverseState.IsCurrent(universe))
			{
				yield return null;
				continue;
			}
			time -= Time.deltaTime;
			yield return null;
		}
		while (!MinecraftUniverseState.IsCurrent(universe))
		{
			yield return null;
		}
		boots.gameObject.SetActive(value: true);
		while (height < 375f)
		{
			if (!MinecraftUniverseState.IsCurrent(universe))
			{
				yield return null;
				continue;
			}
			height += 375f * Time.deltaTime;
			localPosition = boots.localPosition;
			localPosition.y = height;
			boots.localPosition = localPosition;
			yield return null;
		}
		while (!MinecraftUniverseState.IsCurrent(universe))
		{
			yield return null;
		}
		localPosition = boots.localPosition;
		localPosition.y = 375f;
		boots.localPosition = localPosition;
		boots.gameObject.SetActive(value: false);
	}

	private IEnumerator Teleporter()
	{
		bool universe = isMinecraftMode;
		playerCharacter.enabled = false;
		playerCollider.enabled = false;
		int teleports = UnityEngine.Random.Range(12, 16);
		int teleportCount = 0;
		float baseTime = 0.2f;
		float currentTime = baseTime;
		float increaseFactor = 1.1f;
		while (teleportCount < teleports)
		{
			if (!MinecraftUniverseState.IsCurrent(universe))
			{
				yield return null;
				continue;
			}
			currentTime -= Time.deltaTime;
			if (currentTime < 0f)
			{
				Teleport();
				teleportCount++;
				baseTime *= increaseFactor;
				currentTime = baseTime;
			}
			if (flipped)
			{
				player.height = 6f;
			}
			else
			{
				player.height = 4f;
			}
			yield return null;
		}
		while (!MinecraftUniverseState.IsCurrent(universe))
		{
			yield return null;
		}
		playerCharacter.enabled = true;
		playerCollider.enabled = true;
	}

	private void Teleport()
	{
		AILocationSelector.GetNewTarget();
		if (isMinecraftMode && MinecraftIntegrationManager.Instance != null)
		{
			MinecraftIntegrationManager.Instance.minecraftController.Teleport(AILocationSelector.transform.position);
		}
		else
		{
			player.transform.position = AILocationSelector.transform.position + Vector3.up * player.height;
		}
		audioDevice.PlayOneShot(aud_Teleport);
	}

	private void ResetItem()
	{
		item[itemSelected] = 0;
		itemSlot[itemSelected].texture = itemTextures[0];
		UpdateItemName();
	}

	public void LoseItem(int id)
	{
		item[id] = 0;
		itemSlot[id].texture = itemTextures[0];
		UpdateItemName();
	}

	private void UpdateItemName()
	{
		itemText.text = itemNames[item[itemSelected]];
	}

	public void ExitReached()
	{
		if (!(mode != "story") && finaleMode && notebooks >= 7 && exitsReached < 3)
		{
			exitsReached++;
			if (exitsReached == 1)
			{
				RenderSettings.ambientLight = Color.red;
				audioDevice.PlayOneShot(aud_Switch, 0.8f);
				audioDevice.clip = aud_MachineQuiet;
				audioDevice.loop = true;
				audioDevice.Play();
			}
			if (exitsReached == 2)
			{
				MinecraftSoundOptions.SetSource(audioDevice, MinecraftSoundOptions.Category.Voice, 0.8f);
				audioDevice.clip = aud_MachineStart;
				audioDevice.loop = true;
				audioDevice.Play();
			}
			if (exitsReached == 3)
			{
				audioDevice.clip = aud_MachineRev;
				audioDevice.loop = false;
				audioDevice.Play();
			}
		}
	}

	public void Fliparoo()
	{
		flipped = true;
		player.height = 6f;
		player.fliparoo = 180f;
		player.flipaturn = -1f;
		Camera.main.GetComponent<CameraScript>().offset = new Vector3(0f, -1f, 0f);
	}
}
