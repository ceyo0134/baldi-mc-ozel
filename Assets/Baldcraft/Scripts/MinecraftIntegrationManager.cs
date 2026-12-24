using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(100)]
public class MinecraftIntegrationManager : MonoBehaviour
{
	public MonoBehaviour baldiPlayerScript;

	public MinecraftPlayerController minecraftController;

	public Camera baldiCamera;

	public Camera minecraftCamera;

	public GameObject baldiCanvas;

	public bool isMinecraftMode = true;

	public bool isCreative;

	public bool isSpectator;

	public bool isAdventure;

	public static MinecraftIntegrationManager Instance;

	private bool applied;

	private bool initialized;

	private int closedGuiFrame = -10;

	private int consumedMouseButtons;

	private int consumedWorldActions;

	private float popupTimer;

	private CharacterController cc;

	private NavMeshObstacle obstacle;

	private readonly Dictionary<Collider, bool> colliderStates = new Dictionary<Collider, bool>();

	private readonly Dictionary<GameObject, bool> hudStates = new Dictionary<GameObject, bool>();

	public PlayerScript BaldiPlayer { get; private set; }

	public GameControllerScript GameController
	{
		get
		{
			if (!(BaldiPlayer != null))
			{
				return null;
			}
			return BaldiPlayer.gc;
		}
	}

	public bool WorldPaused
	{
		get
		{
			if (Time.timeScale != 0f && (!(BaldiPlayer != null) || !BaldiPlayer.gameOver))
			{
				if (GameController != null)
				{
					if (!GameController.IsLearningActive)
					{
						if (GameController.pauseMenu != null)
						{
							return GameController.pauseMenu.activeSelf;
						}
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}

	public bool InputBlocked
	{
		get
		{
			if (!WorldPaused && (!(GetComponent<MinecraftCommandBlockEntities>() != null) || (!GetComponent<MinecraftCommandBlockEntities>().IsEditing && !(Time.unscaledTime - GetComponent<MinecraftCommandBlockEntities>().lastCloseTime < 0.1f))) && (!(GetComponent<MinecraftSigns>() != null) || (!GetComponent<MinecraftSigns>().IsEditing && !(Time.unscaledTime - GetComponent<MinecraftSigns>().lastCloseTime < 0.1f))) && (!(MinecraftChatSystem.Instance != null) || !MinecraftChatSystem.Instance.isChatOpen) && (!(GetComponent<MinecraftInventory>() != null) || !GetComponent<MinecraftInventory>().IsOpen))
			{
				if (GetComponent<MinecraftPlayerStats>() != null)
				{
					return GetComponent<MinecraftPlayerStats>().IsDead;
				}
				return false;
			}
			return true;
		}
	}

	public bool PauseInputConsumed => Time.frameCount <= closedGuiFrame + 1;

	public bool ActionInputBlocked
	{
		get
		{
			if (InputBlocked)
			{
				return true;
			}
			if (Time.frameCount <= closedGuiFrame + 1)
			{
				return true;
			}
			for (int i = 0; i < 3; i++)
			{
				if (Application.isMobilePlatform || !Input.GetMouseButton(i))
				{
					consumedMouseButtons &= ~(1 << i);
				}
			}
			if (!MinecraftOptions.GetKey("attack"))
			{
				consumedWorldActions &= -2;
			}
			if (!MinecraftOptions.GetKey("use"))
			{
				consumedWorldActions &= -3;
			}
			if (!MinecraftOptions.GetKey("pick"))
			{
				consumedWorldActions &= -5;
			}
			if (consumedMouseButtons == 0)
			{
				return consumedWorldActions != 0;
			}
			return true;
		}
	}

	public bool IsSwitching { get; private set; }

	public string LastTransitionError { get; private set; }

	public void ConsumeGuiCloseInput()
	{
		closedGuiFrame = Time.frameCount;
		consumedMouseButtons = 7;
		consumedWorldActions = 7;
		GetComponent<MinecraftBlockWorld>()?.SuppressMiningUntilAttackReleased();
		GetComponent<MinecraftCombat>()?.CancelUse();
	}

	private void Awake()
	{
		Instance = this;
		isMinecraftMode = true;
		MinecraftCommandRules.Reset();
		MinecraftSessionOptions.ApplyLaunchTo(this);
		if (GetComponent<MinecraftPauseOptions>() == null)
		{
			base.gameObject.AddComponent<MinecraftPauseOptions>();
		}
		if (GetComponent<MinecraftChatSystem>() == null)
		{
			base.gameObject.AddComponent<MinecraftChatSystem>();
		}
		if (GetComponent<MinecraftHud>() == null)
		{
			base.gameObject.AddComponent<MinecraftHud>();
		}
		if (GetComponent<MinecraftInventory>() == null)
		{
			base.gameObject.AddComponent<MinecraftInventory>();
		}
		if (GetComponent<MinecraftWorkstations>() == null)
		{
			base.gameObject.AddComponent<MinecraftWorkstations>();
		}
		if (GetComponent<MinecraftSchoolFurniture>() == null)
		{
			base.gameObject.AddComponent<MinecraftSchoolFurniture>();
		}
		if (GetComponent<MinecraftTerrainParticles>() == null)
		{
			base.gameObject.AddComponent<MinecraftTerrainParticles>();
		}
		if (GetComponent<MinecraftSigns>() == null)
		{
			base.gameObject.AddComponent<MinecraftSigns>();
		}
		if (GetComponent<MinecraftCommandBlockEntities>() == null)
		{
			base.gameObject.AddComponent<MinecraftCommandBlockEntities>();
		}
		if (GetComponent<MinecraftSchoolTiles>() == null)
		{
			base.gameObject.AddComponent<MinecraftSchoolTiles>();
		}
		if (GetComponent<MinecraftSchoolDoors>() == null)
		{
			base.gameObject.AddComponent<MinecraftSchoolDoors>();
		}
		if (GetComponent<MinecraftBlockWorld>() == null)
		{
			base.gameObject.AddComponent<MinecraftBlockWorld>();
		}
		if (GetComponent<MinecraftContainers>() == null)
		{
			base.gameObject.AddComponent<MinecraftContainers>();
		}
		if (GetComponent<MinecraftBeacons>() == null)
		{
			base.gameObject.AddComponent<MinecraftBeacons>();
		}
		if (GetComponent<MinecraftSculk>() == null)
		{
			base.gameObject.AddComponent<MinecraftSculk>();
		}
		if (GetComponent<MinecraftDriedGhasts>() == null)
		{
			base.gameObject.AddComponent<MinecraftDriedGhasts>();
		}
		if (GetComponent<MinecraftVisualEffects>() == null)
		{
			base.gameObject.AddComponent<MinecraftVisualEffects>();
		}
		if (GetComponent<MinecraftDebugStick>() == null)
		{
			base.gameObject.AddComponent<MinecraftDebugStick>();
		}
		if (GetComponent<MinecraftExperience>() == null)
		{
			base.gameObject.AddComponent<MinecraftExperience>();
		}
		if (GetComponent<MinecraftPlayerEffects>() == null)
		{
			base.gameObject.AddComponent<MinecraftPlayerEffects>();
		}
		if (GetComponent<MinecraftEquipment>() == null)
		{
			base.gameObject.AddComponent<MinecraftEquipment>();
		}
		if (GetComponent<MinecraftEquipmentView>() == null)
		{
			base.gameObject.AddComponent<MinecraftEquipmentView>();
		}
		if (GetComponent<MinecraftCombat>() == null)
		{
			base.gameObject.AddComponent<MinecraftCombat>();
		}
		if (GetComponent<MinecraftItemUse>() == null)
		{
			base.gameObject.AddComponent<MinecraftItemUse>();
		}
		if (GetComponent<MinecraftHeldItemView>() == null)
		{
			base.gameObject.AddComponent<MinecraftHeldItemView>();
		}
		if (GetComponent<MinecraftAudio>() == null)
		{
			base.gameObject.AddComponent<MinecraftAudio>();
		}
		if (GetComponent<MinecraftExplosives>() == null)
		{
			base.gameObject.AddComponent<MinecraftExplosives>();
		}
		if (GetComponent<MinecraftFire>() == null)
		{
			base.gameObject.AddComponent<MinecraftFire>();
		}
		if (GetComponent<MinecraftFallingBlocks>() == null)
		{
			base.gameObject.AddComponent<MinecraftFallingBlocks>();
		}
		if (GetComponent<MinecraftFarming>() == null)
		{
			base.gameObject.AddComponent<MinecraftFarming>();
		}
		if (GetComponent<MinecraftPairedBlocks>() == null)
		{
			base.gameObject.AddComponent<MinecraftPairedBlocks>();
		}
		if (GetComponent<MinecraftBlockConnections>() == null)
		{
			base.gameObject.AddComponent<MinecraftBlockConnections>();
		}
		if (GetComponent<MinecraftRedstoneWorld>() == null)
		{
			base.gameObject.AddComponent<MinecraftRedstoneWorld>();
		}
		if (GetComponent<MinecraftPistons>() == null)
		{
			base.gameObject.AddComponent<MinecraftPistons>();
		}
		if (GetComponent<MinecraftRails>() == null)
		{
			base.gameObject.AddComponent<MinecraftRails>();
		}
		if (GetComponent<MinecraftFluids>() == null)
		{
			base.gameObject.AddComponent<MinecraftFluids>();
		}
		if (GetComponent<MinecraftDecorations>() == null)
		{
			base.gameObject.AddComponent<MinecraftDecorations>();
		}
		if (GetComponent<MinecraftTotemPresentation>() == null)
		{
			base.gameObject.AddComponent<MinecraftTotemPresentation>();
		}
		if (GetComponent<MinecraftSchoolDiscipline>() == null)
		{
			base.gameObject.AddComponent<MinecraftSchoolDiscipline>();
		}
		if (GetComponent<MinecraftEntityWorld>() == null)
		{
			base.gameObject.AddComponent<MinecraftEntityWorld>();
		}
		if (GetComponent<MinecraftBoats>() == null)
		{
			base.gameObject.AddComponent<MinecraftBoats>();
		}
		if (GetComponent<MinecraftLeads>() == null)
		{
			base.gameObject.AddComponent<MinecraftLeads>();
		}
		if (GetComponent<MinecraftEntityNames>() == null)
		{
			base.gameObject.AddComponent<MinecraftEntityNames>();
		}
		if (GetComponent<MinecraftPaintings>() == null)
		{
			base.gameObject.AddComponent<MinecraftPaintings>();
		}
		if (GetComponent<MinecraftItemFrames>() == null)
		{
			base.gameObject.AddComponent<MinecraftItemFrames>();
		}
		if (GetComponent<MinecraftCushions>() == null)
		{
			base.gameObject.AddComponent<MinecraftCushions>();
		}
		if (GetComponent<MinecraftEndCrystals>() == null)
		{
			base.gameObject.AddComponent<MinecraftEndCrystals>();
		}
	}

	private void Start()
	{
		BaldiPlayer = GetComponent<PlayerScript>();
		if (baldiPlayerScript == null)
		{
			baldiPlayerScript = BaldiPlayer;
		}
		minecraftController = GetComponent<MinecraftPlayerController>();
		cc = GetComponent<CharacterController>();
		obstacle = GetComponent<NavMeshObstacle>();
		if (baldiCamera == null)
		{
			baldiCamera = GetComponentInChildren<Camera>(includeInactive: true);
		}
		MinecraftCamera[] array = UnityEngine.Object.FindObjectsOfType<MinecraftCamera>(includeInactive: true);
		foreach (MinecraftCamera minecraftCamera in array)
		{
			if (minecraftCamera.playerBody == base.transform)
			{
				this.minecraftCamera = minecraftCamera.GetComponent<Camera>();
				break;
			}
		}
		initialized = true;
		GetComponent<MinecraftPlayerStats>()?.CaptureSchoolRespawn();
		applied = false;
		if (this.minecraftCamera != null && this.minecraftCamera.GetComponent<AudioListener>() == null)
		{
			this.minecraftCamera.gameObject.AddComponent<AudioListener>();
		}
		ApplyState();
	}

	private void Update()
	{
		popupTimer = Mathf.Max(0f, popupTimer - Time.unscaledDeltaTime);
		if (MinecraftSessionOptions.IsHardcore)
		{
			MinecraftPlayerStats component = GetComponent<MinecraftPlayerStats>();
			if (component != null)
			{
				component.difficulty = MinecraftPlayerStats.Difficulty.Hard;
			}
		}
	}

	private void LateUpdate()
	{
		if (!isMinecraftMode)
		{
			return;
		}
		foreach (KeyValuePair<Collider, bool> colliderState in colliderStates)
		{
			if (colliderState.Key != null)
			{
				colliderState.Key.enabled = false;
			}
		}
		bool inputBlocked = InputBlocked;
		Cursor.lockState = ((!inputBlocked) ? CursorLockMode.Locked : CursorLockMode.None);
		Cursor.visible = inputBlocked;
		if (GameController != null)
		{
			GameController.mouseLocked = !inputBlocked;
		}
	}

	public void SetMinecraftMode(bool value)
	{
		isMinecraftMode = true;
		ApplyState();
	}

	public void SetGameMode(string mode)
	{
		if (MinecraftSessionOptions.IsHardcore)
		{
			MinecraftPlayerStats component = GetComponent<MinecraftPlayerStats>();
			string text = ((component != null && component.IsHardcoreSpectating) ? "spectator" : "survival");
			if (mode != text)
			{
				throw new ArgumentException("Game mode is locked in Hardcore.");
			}
		}
		isSpectator = mode == "spectator";
		isCreative = mode == "creative";
		isAdventure = mode == "adventure";
		if (isSpectator)
		{
			GetComponent<MinecraftInventory>()?.Close();
		}
		ApplyState();
	}

	public void ApplyState()
	{
		isMinecraftMode = true;
		if (!initialized || IsSwitching)
		{
			return;
		}
		IsSwitching = true;
		LastTransitionError = null;
		try
		{
			ApplyStateCore();
			ApplyModePresentation();
		}
		catch (Exception ex)
		{
			LastTransitionError = ex.Message;
			popupTimer = 12f;
			Debug.LogError("Minecraft initialization failed: " + ex);
		}
		finally
		{
			IsSwitching = false;
			Physics.SyncTransforms();
		}
	}

	public static bool IsSharedSchoolHud(Transform branch)
	{
		if (branch != null)
		{
			if (!(branch.name == "NotebookCount"))
			{
				return branch.GetComponentInChildren<DetentionTextScript>(includeInactive: true) != null;
			}
			return true;
		}
		return false;
	}

	private void ApplyModePresentation()
	{
		if (BaldiPlayer != null)
		{
			BaldiPlayer.isMinecraftMode = isMinecraftMode;
		}
		if (GameController != null)
		{
			GameController.isMinecraftMode = isMinecraftMode;
		}
		if (isMinecraftMode)
		{
			if (minecraftController.Simulation != null)
			{
				minecraftController.Simulation.creative = isCreative;
				minecraftController.Simulation.spectator = isSpectator;
				if (!isCreative && !isSpectator)
				{
					minecraftController.Simulation.flying = false;
				}
			}
			foreach (KeyValuePair<Collider, bool> colliderState in colliderStates)
			{
				if (colliderState.Key != null)
				{
					colliderState.Key.enabled = false;
				}
			}
			if (obstacle != null)
			{
				obstacle.enabled = false;
			}
			foreach (KeyValuePair<GameObject, bool> hudState in hudStates)
			{
				if (hudState.Key != null && !IsSharedSchoolHud(hudState.Key.transform))
				{
					hudState.Key.SetActive(value: false);
				}
			}
			if (baldiCamera != null)
			{
				baldiCamera.gameObject.SetActive(value: false);
				baldiCamera.tag = "Untagged";
			}
			if (minecraftCamera != null)
			{
				minecraftCamera.gameObject.SetActive(value: true);
				minecraftCamera.tag = "MainCamera";
			}
			base.gameObject.tag = ((isCreative || isSpectator) ? "Untagged" : "Player");
			minecraftController.RefreshWorld();
			minecraftCamera.GetComponent<MinecraftCamera>()?.SnapToTarget();
		}
		GetComponent<MinecraftPlayerStats>()?.UpdateUI();
	}

	private void ApplyStateCore()
	{
		if (!initialized)
		{
			return;
		}
		if (applied != isMinecraftMode && isMinecraftMode)
		{
			GameObject gameObject = GameObject.Find("MinecraftRig");
			if (gameObject != null)
			{
				gameObject.transform.localScale = Vector3.one * 2.5f;
			}
			colliderStates.Clear();
			Collider[] components = GetComponents<Collider>();
			foreach (Collider collider in components)
			{
				colliderStates[collider] = collider.enabled;
			}
			if (obstacle != null)
			{
				obstacle.enabled = false;
			}
			Vector3 position = base.transform.position;
			position.y += cc.center.y * base.transform.lossyScale.y - cc.height * base.transform.lossyScale.y * 0.5f;
			foreach (Collider key in colliderStates.Keys)
			{
				key.enabled = false;
			}
			hudStates.Clear();
			GameObject gameObject2 = GameObject.Find("Hud");
			if (gameObject2 != null)
			{
				foreach (Transform item in gameObject2.transform)
				{
					if (!IsSharedSchoolHud(item))
					{
						hudStates[item.gameObject] = item.gameObject.activeSelf;
						item.gameObject.SetActive(value: false);
					}
				}
			}
			if (baldiCamera != null)
			{
				baldiCamera.gameObject.SetActive(value: false);
				baldiCamera.tag = "Untagged";
			}
			if (this.minecraftCamera != null)
			{
				this.minecraftCamera.gameObject.SetActive(value: true);
				this.minecraftCamera.tag = "MainCamera";
			}
			minecraftController.unitsPerBlock = 2.5f;
			GetComponent<MinecraftBlockWorld>()?.EnterMode();
			minecraftController.EnterMode(position);
			GetComponent<MinecraftInventory>()?.EnterMode();
			GetComponent<MinecraftEquipment>()?.Apply();
			GetComponent<MinecraftPlayerEffects>()?.ApplyAttributes();
			GetComponent<MinecraftCombat>()?.EnterMode();
			GetComponent<MinecraftSchoolDiscipline>()?.EnterMode();
			GetComponent<MinecraftEntityWorld>()?.EnterMode();
			GetComponent<MinecraftBoats>()?.EnterMode();
			GetComponent<MinecraftLeads>()?.EnterMode();
			GetComponent<MinecraftExplosives>()?.EnterMode();
			GetComponent<MinecraftFire>()?.EnterMode();
			GetComponent<MinecraftFallingBlocks>()?.EnterMode();
			GetComponent<MinecraftBlockConnections>()?.EnterMode();
			GetComponent<MinecraftRedstoneWorld>()?.EnterMode();
			GetComponent<MinecraftSculk>()?.EnterMode();
			GetComponent<MinecraftDriedGhasts>()?.EnterMode();
			GetComponent<MinecraftPistons>()?.EnterMode();
			GetComponent<MinecraftRails>()?.EnterMode();
			GetComponent<MinecraftFluids>()?.EnterMode();
			GetComponent<MinecraftDecorations>()?.EnterMode();
			GetComponent<MinecraftSigns>()?.EnterMode();
			GetComponent<MinecraftCommandBlockEntities>()?.EnterMode();
			minecraftController.RefreshWorld();
			MinecraftCamera minecraftCamera = ((this.minecraftCamera != null) ? this.minecraftCamera.GetComponent<MinecraftCamera>() : null);
			if (minecraftCamera != null)
			{
				minecraftCamera.mouseSensitivity = MinecraftOptions.LookSensitivity;
				float pitch = ((baldiCamera != null) ? Mathf.DeltaAngle(0f, baldiCamera.transform.eulerAngles.x) : 0f);
				minecraftCamera.SyncRotation(pitch);
				minecraftCamera.SnapToTarget();
			}
		}
		if (BaldiPlayer != null)
		{
			BaldiPlayer.isMinecraftMode = isMinecraftMode;
		}
		if (GameController != null)
		{
			GameController.isMinecraftMode = isMinecraftMode;
		}
		if (isMinecraftMode)
		{
			base.gameObject.tag = ((isCreative || isSpectator) ? "Untagged" : "Player");
		}
		if (minecraftController.Simulation != null)
		{
			minecraftController.Simulation.creative = isCreative;
			minecraftController.Simulation.spectator = isSpectator;
			if (!isCreative && !isSpectator)
			{
				minecraftController.Simulation.flying = false;
			}
		}
		applied = isMinecraftMode;
		GetComponent<MinecraftPlayerStats>()?.UpdateUI();
		Physics.SyncTransforms();
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	private void OnGUI()
	{
		if (!(popupTimer <= 0f) && (!(GameController != null) || !GameController.IsLearningActive))
		{
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 24,
				alignment = TextAnchor.MiddleCenter
			};
			bool flag = !string.IsNullOrEmpty(LastTransitionError);
			gUIStyle.normal.textColor = (flag ? new Color(1f, 0.4f, 0.4f) : Color.yellow);
			gUIStyle.wordWrap = true;
			string text = (flag ? ("Minecraft initialization failed.\n" + LastTransitionError) : "Minecraft 26.3");
			GUI.Label(new Rect(12f, 30f, Screen.width - 24, flag ? 120 : 50), text, gUIStyle);
		}
	}
}
