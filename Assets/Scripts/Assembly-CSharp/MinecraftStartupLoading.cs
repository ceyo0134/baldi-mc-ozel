using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MinecraftStartupLoading : MonoBehaviour
{
	private sealed class MenuInput
	{
		public CanvasGroup group;

		public bool interactable;

		public bool raycasts;
	}

	private static MinecraftStartupLoading instance;

	private static bool booted;

	private static bool disclaimerShown;

	private readonly List<ResourceRequest> requests = new List<ResourceRequest>();

	private Canvas canvas;

	private CanvasGroup fade;

	private CanvasGroup barFade;

	private readonly List<MenuInput> menuInputs = new List<MenuInput>();

	private RectTransform content;

	private RectTransform fill;

	private float actualProgress;

	private float displayProgress;

	private float barWidth;

	private double finishedAt = -1.0;

	private int screenWidth;

	private int screenHeight;

	private int guiScale;

	private MinecraftStartupLogos logos;

	private Material wordmarkMaterial;

	private bool showingDisclaimer;

	private bool menuReady;

	private bool accepted;

	public const string LogoResource = "MinecraftMenu/Startup/logos";

	public static bool IsBlocking { get; private set; }

	public static bool IsVisible => instance != null;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetRuntime()
	{
		IsBlocking = false;
		instance = null;
		booted = false;
		disclaimerShown = false;
		SceneManager.sceneLoaded -= InitialSceneLoaded;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		if (!booted)
		{
			booted = true;
			IsBlocking = true;
			GameObject obj = new GameObject("Minecraft startup loading", typeof(RectTransform));
			Object.DontDestroyOnLoad(obj);
			instance = obj.AddComponent<MinecraftStartupLoading>();
			instance.Build();
			SceneManager.sceneLoaded += InitialSceneLoaded;
		}
	}

	private static void InitialSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		SceneManager.sceneLoaded -= InitialSceneLoaded;
		if (instance == null)
		{
			IsBlocking = false;
		}
		else if (scene.name != "MainMenu")
		{
			IsBlocking = false;
			Object.Destroy(instance.gameObject);
		}
		else
		{
			instance.StartCoroutine(instance.LoadMenu());
		}
	}

	private IEnumerator LoadMenu()
	{
		yield return null;
		List<string> list = new List<string>
		{
			"MinecraftMenu/baldcraft", "MinecraftMenu/csharp_edition", "MinecraftMenu/panorama_overlay", "MinecraftMenu/menu_background", "MinecraftMenu/button", "MinecraftMenu/button_highlighted", "MinecraftMenu/button_disabled", "MinecraftMenu/slider", "MinecraftMenu/slider_highlighted", "MinecraftMenu/slider_handle",
			"MinecraftMenu/slider_handle_highlighted", "MinecraftMenu/scroller", "MinecraftMenu/scroller_background", "MinecraftMenu/language", "MinecraftMenu/accessibility", "MinecraftMenu/friends", "MinecraftMenu/splashes", "MinecraftMenu/menu_music", "MinecraftMenu/click", "MinecraftUI/font",
			"MinecraftUI/ascii", "MinecraftUI/nonlatin_european", "MinecraftUI/accented"
		};
		for (int i = 0; i < 6; i++)
		{
			list.Add("MinecraftMenu/panorama_" + i);
		}
		foreach (string item in list)
		{
			requests.Add(Resources.LoadAsync(item));
		}
		bool done = false;
		while (!done)
		{
			done = true;
			float num = 0f;
			foreach (ResourceRequest request in requests)
			{
				num += request.progress;
				done &= request.isDone;
			}
			actualProgress = 0.9f * num / (float)Mathf.Max(1, requests.Count);
			yield return null;
		}
		IsBlocking = false;
		MinecraftMainMenu[] array = Object.FindObjectsOfType<MinecraftMainMenu>(includeInactive: true);
		foreach (MinecraftMainMenu minecraftMainMenu in array)
		{
			if (minecraftMainMenu.gameObject.scene.name == "MainMenu")
			{
				CanvasGroup canvasGroup = minecraftMainMenu.GetComponent<CanvasGroup>();
				if (canvasGroup == null)
				{
					canvasGroup = minecraftMainMenu.gameObject.AddComponent<CanvasGroup>();
				}
				menuInputs.Add(new MenuInput
				{
					group = canvasGroup,
					interactable = canvasGroup.interactable,
					raycasts = canvasGroup.blocksRaycasts
				});
				canvasGroup.interactable = false;
				canvasGroup.blocksRaycasts = false;
				minecraftMainMenu.Rebuild();
			}
		}
		menuReady = true;
		actualProgress = 1f;
		yield return null;
		displayProgress = 1f;
		UpdateBar();
		finishedAt = Time.realtimeSinceStartupAsDouble;
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (Screen.width != screenWidth || Screen.height != screenHeight || MinecraftVideoOptions.GetGuiScale(Screen.width, Screen.height) != guiScale)
		{
			Build();
		}
		if (showingDisclaimer)
		{
			return;
		}
		if (finishedAt < 0.0)
		{
			displayProgress = Mathf.Clamp01(displayProgress * 0.95f + actualProgress * 0.050000012f);
			UpdateBar();
			return;
		}
		double num = Time.realtimeSinceStartupAsDouble - finishedAt;
		barFade.alpha = 1f - Mathf.Clamp01((float)num);
		fade.alpha = 1f - Mathf.Clamp01((float)num - 1f);
		if (num >= 2.0)
		{
			if (disclaimerShown)
			{
				Dismiss();
				return;
			}
			disclaimerShown = true;
			showingDisclaimer = true;
			Build();
		}
	}

	public void BuildPreview(float progress = 0.65f)
	{
		displayProgress = (actualProgress = Mathf.Clamp01(progress));
		Build();
		UpdateBar();
	}

	public void BuildDisclaimerPreview()
	{
		showingDisclaimer = true;
		Build();
	}

	private void Build()
	{
		if (logos == null)
		{
			logos = Resources.Load<MinecraftStartupLogos>("MinecraftMenu/Startup/logos");
		}
		canvas = GetComponent<Canvas>();
		if (canvas == null)
		{
			canvas = base.gameObject.AddComponent<Canvas>();
		}
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 32000;
		canvas.pixelPerfect = false;
		if (GetComponent<GraphicRaycaster>() == null)
		{
			base.gameObject.AddComponent<GraphicRaycaster>();
		}
		fade = GetComponent<CanvasGroup>();
		if (fade == null)
		{
			fade = base.gameObject.AddComponent<CanvasGroup>();
		}
		screenWidth = Screen.width;
		screenHeight = Screen.height;
		guiScale = MinecraftVideoOptions.GetGuiScale(screenWidth, screenHeight);
		canvas.scaleFactor = guiScale;
		float num = (float)screenWidth / (float)guiScale;
		float num2 = (float)screenHeight / (float)guiScale;
		if (content != null)
		{
			content.gameObject.SetActive(value: false);
			if (Application.isPlaying)
			{
				Object.Destroy(content.gameObject);
			}
			else
			{
				Object.DestroyImmediate(content.gameObject);
			}
		}
		if (showingDisclaimer)
		{
			fade.alpha = 1f;
			content = MinecraftStartupDisclaimer.Build(base.transform, num, num2, Dismiss);
			return;
		}
		content = MinecraftMenuWidgets.Rect(base.transform, "Loading artwork", new Rect(0f, 0f, num, num2));
		Solid(content, "Mojang red", new Rect(0f, 0f, num, num2), new Color32(239, 50, 61, byte.MaxValue)).raycastTarget = true;
		float num3 = Mathf.Min(num * 0.75f, num2) * 0.25f;
		float num4 = num3 * 4f;
		float x = (num - num4) * 0.5f;
		float num5 = (num2 - num3) * 0.5f;
		float num6 = Mathf.Min(10f, num3 * 0.13f);
		float num7 = (int)(num2 * 0.8325f);
		bool flag = logos != null && logos.loadingArtwork != null;
		float num8 = num5;
		float num9 = num5 + num3;
		float num10 = num4;
		if (flag)
		{
			Texture2D loadingArtwork = logos.loadingArtwork;
			float num11 = Mathf.Min(num / (float)loadingArtwork.width, num2 / (float)loadingArtwork.height);
			float num12 = (float)loadingArtwork.width * num11;
			float num13 = (float)loadingArtwork.height * num11;
			Rect bounds = new Rect((num - num12) * 0.5f, (num2 - num13) * 0.5f, num12, num13);
			RawImage rawImage = Picture("JasenC4Plays", bounds, loadingArtwork);
			if (logos.loadingWordmarkShader != null)
			{
				if (wordmarkMaterial == null)
				{
					wordmarkMaterial = new Material(logos.loadingWordmarkShader)
					{
						name = "Loading wordmark",
						hideFlags = HideFlags.HideAndDontSave
					};
				}
				rawImage.material = wordmarkMaterial;
			}
			num8 = bounds.y + bounds.height * 0.418f;
			num9 = bounds.y + bounds.height * 0.554f;
			num10 = bounds.width;
			num6 = Mathf.Min(10f, (num9 - num8) * 0.15f);
		}
		else
		{
			RawImage rawImage2 = Picture("Mojang left", new Rect(x, num5, num4 * 0.5f, num3), (logos != null) ? logos.mojang : null);
			RawImage rawImage3 = Picture("Mojang right", new Rect(num * 0.5f, num5, num4 * 0.5f, num3), (logos != null) ? logos.mojang : null);
			rawImage2.uvRect = new Rect(-0.00052083336f, 0.5f, 1f, 0.5f);
			rawImage3.uvRect = new Rect(0.00052083336f, 0f, 1f, 0.5f);
		}
		if (logos != null)
		{
			FitLogo("MM12", logos.studio, flag ? (num10 * 0.18f) : (num3 * 1.55f), Mathf.Max(1f, num8 - num6 - 8f), num * 0.5f, num8 - num6, above: true);
			FitLogo("Decompile", logos.decompile, flag ? (num10 * 0.22f) : (num3 * 1.65f), Mathf.Max(1f, num7 - 10f - (num9 + num6)), num * 0.5f, num9 + num6, above: false);
		}
		RectTransform rectTransform = MinecraftMenuWidgets.Rect(content, "Resource progress", new Rect(x, num7 - 5f, num4, 10f));
		barFade = rectTransform.gameObject.AddComponent<CanvasGroup>();
		barWidth = num4;
		Solid(rectTransform, "Top", new Rect(1f, 0f, num4 - 2f, 1f), Color.white);
		Solid(rectTransform, "Bottom", new Rect(1f, 9f, num4 - 2f, 1f), Color.white);
		Solid(rectTransform, "Left", new Rect(0f, 1f, 1f, 8f), Color.white);
		Solid(rectTransform, "Right", new Rect(num4 - 1f, 1f, 1f, 8f), Color.white);
		fill = Solid(rectTransform, "Loaded", new Rect(2f, 2f, 0f, 6f), Color.white).rectTransform;
		UpdateBar();
	}

	private void FitLogo(string name, Texture2D texture, float preferredWidth, float maxHeight, float center, float y, bool above)
	{
		if (!(texture == null))
		{
			float num = (float)texture.width / (float)texture.height;
			float num2 = Mathf.Min(preferredWidth, maxHeight * num);
			float num3 = num2 / num;
			Picture(name, new Rect(center - num2 * 0.5f, above ? (y - num3) : y, num2, num3), texture);
		}
	}

	private RawImage Picture(string name, Rect bounds, Texture texture)
	{
		RawImage rawImage = MinecraftMenuWidgets.Rect(content, name, bounds).gameObject.AddComponent<RawImage>();
		rawImage.texture = texture;
		rawImage.raycastTarget = false;
		rawImage.enabled = texture != null;
		return rawImage;
	}

	private static Image Solid(Transform parent, string name, Rect bounds, Color color)
	{
		Image image = MinecraftMenuWidgets.Rect(parent, name, bounds).gameObject.AddComponent<Image>();
		image.color = color;
		image.raycastTarget = false;
		return image;
	}

	private void UpdateBar()
	{
		if (fill != null)
		{
			fill.sizeDelta = new Vector2(Mathf.Clamp(Mathf.Ceil((barWidth - 2f) * displayProgress) - 2f, 0f, barWidth - 4f), 6f);
		}
	}

	private void Dismiss()
	{
		if (!accepted)
		{
			accepted = true;
			if (EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
			Object.Destroy(base.gameObject);
		}
	}

	private void OnDestroy()
	{
		if (wordmarkMaterial != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(wordmarkMaterial);
			}
			else
			{
				Object.DestroyImmediate(wordmarkMaterial);
			}
			wordmarkMaterial = null;
		}
		if (instance != this)
		{
			return;
		}
		instance = null;
		IsBlocking = false;
		foreach (MenuInput menuInput in menuInputs)
		{
			if (menuInput.group != null)
			{
				menuInput.group.interactable = menuInput.interactable;
				menuInput.group.blocksRaycasts = menuInput.raycasts;
			}
		}
		if (!Application.isPlaying || !menuReady || !accepted)
		{
			return;
		}
		MinecraftMainMenu[] array = Object.FindObjectsOfType<MinecraftMainMenu>();
		foreach (MinecraftMainMenu minecraftMainMenu in array)
		{
			if (minecraftMainMenu.gameObject.scene.name == "MainMenu")
			{
				minecraftMainMenu.GetComponent<MinecraftMenuMusic>()?.Initialize();
			}
		}
	}
}
