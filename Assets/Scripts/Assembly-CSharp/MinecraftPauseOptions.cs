using UnityEngine;

[DefaultExecutionOrder(-1000)]
[DisallowMultipleComponent]
public sealed class MinecraftPauseOptions : MonoBehaviour
{
	private static MinecraftPauseOptions current;

	private MinecraftIntegrationManager manager;

	private GameControllerScript owner;

	private GameObject menuRoot;

	private MinecraftMainMenu menu;

	private CanvasGroup legacyGroup;

	private float originalAlpha;

	private bool originalInteractable;

	private bool originalBlocksRaycasts;

	private bool masked;

	private int blockedPauseFrame = -10;

	private bool ShouldShow
	{
		get
		{
			if (manager != null && manager.isMinecraftMode && owner != null && owner.IsGamePaused)
			{
				return !owner.IsLearningActive;
			}
			return false;
		}
	}

	private void Awake()
	{
		current = this;
		manager = GetComponent<MinecraftIntegrationManager>();
		ResolveOwner();
	}

	private void ResolveOwner()
	{
		if (!(owner != null))
		{
			if (manager == null)
			{
				manager = GetComponent<MinecraftIntegrationManager>();
			}
			if (manager != null)
			{
				owner = manager.GameController ?? manager.GetComponent<PlayerScript>()?.gc;
			}
		}
	}

	public static bool IsVisible(GameControllerScript controller)
	{
		if (current == null)
		{
			return false;
		}
		current.ResolveOwner();
		if (current.owner == controller)
		{
			return current.ShouldShow;
		}
		return false;
	}

	public static bool BlocksLegacyPauseKey(GameControllerScript controller)
	{
		if (!IsVisible(controller))
		{
			return false;
		}
		if (Time.frameCount > current.blockedPauseFrame + 1)
		{
			if (current.menu != null)
			{
				return current.menu.PauseSubpageOpen;
			}
			return false;
		}
		return true;
	}

	private void Update()
	{
		ResolveOwner();
		if (ShouldShow && menu != null && menu.PauseSubpageOpen)
		{
			blockedPauseFrame = Time.frameCount;
		}
	}

	private void LateUpdate()
	{
		ResolveOwner();
		if (!ShouldShow)
		{
			if (menuRoot != null && menuRoot.activeSelf)
			{
				menuRoot.SetActive(value: false);
			}
			RestoreLegacy();
			return;
		}
		MaskLegacy();
		if (menuRoot == null)
		{
			menuRoot = new GameObject("Minecraft pause options", typeof(RectTransform));
			menuRoot.transform.SetParent(base.transform, worldPositionStays: false);
			menu = menuRoot.AddComponent<MinecraftMainMenu>();
			menu.InitializePause(owner);
		}
		else if (!menuRoot.activeSelf)
		{
			menuRoot.SetActive(value: true);
			menu.InitializePause(owner);
		}
	}

	private void MaskLegacy()
	{
		if (!masked && !(owner.pauseMenu == null))
		{
			legacyGroup = owner.pauseMenu.GetComponent<CanvasGroup>();
			if (legacyGroup == null)
			{
				legacyGroup = owner.pauseMenu.AddComponent<CanvasGroup>();
			}
			originalAlpha = legacyGroup.alpha;
			originalInteractable = legacyGroup.interactable;
			originalBlocksRaycasts = legacyGroup.blocksRaycasts;
			legacyGroup.alpha = 0f;
			legacyGroup.interactable = false;
			legacyGroup.blocksRaycasts = false;
			masked = true;
		}
	}

	private void RestoreLegacy()
	{
		if (masked)
		{
			if (legacyGroup != null)
			{
				legacyGroup.alpha = originalAlpha;
				legacyGroup.interactable = originalInteractable;
				legacyGroup.blocksRaycasts = originalBlocksRaycasts;
			}
			legacyGroup = null;
			masked = false;
		}
	}

	private void OnDisable()
	{
		RestoreLegacy();
		if (menuRoot != null)
		{
			menuRoot.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		if (current == this)
		{
			current = null;
		}
		RestoreLegacy();
		if (menuRoot != null)
		{
			Object.Destroy(menuRoot);
		}
	}
}
