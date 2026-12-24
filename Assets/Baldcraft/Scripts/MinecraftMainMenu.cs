using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class MinecraftMainMenu : MonoBehaviour
{
	private enum Page
	{
		Title,
		Modes,
		WorldRules,
		Options,
		Controls,
		Mouse,
		Video,
		Sounds,
		Keys,
		Language,
		Accessibility,
		ResetConfirm,
		PauseRoot,
		Loading,
		Story,
		Credits
	}

	[SerializeField]
	private StartButton story;

	[SerializeField]
	private StartButton endless;

	[SerializeField]
	[HideInInspector]
	private RectTransform generated;

	private Page page;

	private Page returnPage;

	private Page keyReturnPage = Page.Controls;

	private Canvas canvas;

	private MinecraftMenuPanorama panorama;

	private AudioSource audioSource;

	private RectTransform splash;

	private MinecraftMenuText splashLabel;

	private Button resetAllButton;

	private readonly Dictionary<string, Button> bindButtons = new Dictionary<string, Button>();

	private readonly Dictionary<string, Button> resetButtons = new Dictionary<string, Button>();

	private string pendingBinding;

	private string splashText;

	private int bindFrame;

	private int lastWidth;

	private int lastHeight;

	private int resumeInputFrame;

	private bool resumeInput;

	private bool pauseContext;

	private GameControllerScript pauseOwner;

	private ScrollRect optionsScroller;

	private Page scrollPage;

	private readonly Dictionary<Page, float> scrollPositions = new Dictionary<Page, float>();

	private float width;

	private float height;

	private bool building;

	private static readonly KeyCode[] keys = (KeyCode[])Enum.GetValues(typeof(KeyCode));

	private static MinecraftMainMenu bindingOwner;

	private static int bindingInputFrame = -1;

	public static bool IsCapturingBinding
	{
		get
		{
			if (bindingInputFrame != Time.frameCount)
			{
				if (bindingOwner != null && bindingOwner.isActiveAndEnabled)
				{
					return bindingOwner.pendingBinding != null;
				}
				return false;
			}
			return true;
		}
	}

	public bool IsPauseContext => pauseContext;

	public bool PauseSubpageOpen
	{
		get
		{
			if (pauseContext)
			{
				return page != Page.PauseRoot;
			}
			return false;
		}
	}

	public void InitializePause(GameControllerScript owner)
	{
		pauseContext = true;
		pauseOwner = owner;
		page = Page.PauseRoot;
		returnPage = Page.Options;
		Rebuild();
	}

	private void OnEnable()
	{
		MinecraftVideoOptions.GuiScaleChanged += ScaleChanged;
		if (base.gameObject.scene.name == "MainMenu" && (!Application.isPlaying || !MinecraftStartupLoading.IsBlocking))
		{
			Rebuild();
		}
	}

	private void OnDisable()
	{
		MinecraftVideoOptions.GuiScaleChanged -= ScaleChanged;
		if (bindingOwner == this)
		{
			bindingOwner = null;
		}
		if (Application.isPlaying)
		{
			SaveSettings();
		}
		if (MinecraftMenuWidgets.PlayClick == new Action(Click))
		{
			MinecraftMenuWidgets.PlayClick = null;
		}
		resumeInput = false;
		if (Application.isPlaying && EventSystem.current != null)
		{
			StandaloneInputModule component = EventSystem.current.GetComponent<StandaloneInputModule>();
			if (component != null)
			{
				component.enabled = true;
			}
		}
	}

	private void OnDestroy()
	{
		if (MinecraftMenuWidgets.PlayClick == new Action(Click))
		{
			MinecraftMenuWidgets.PlayClick = null;
		}
	}

	private void ScaleChanged()
	{
		if (!building && base.isActiveAndEnabled)
		{
			Rebuild();
		}
	}

	private static void SaveSettings()
	{
		MinecraftOptions.Save();
	}

	public void Rebuild()
	{
		if (building || !base.gameObject.scene.IsValid())
		{
			return;
		}
		building = true;
		try
		{
			if (!pauseContext)
			{
				PrepareLegacy();
			}
			canvas = GetComponent<Canvas>();
			if (canvas == null)
			{
				canvas = base.gameObject.AddComponent<Canvas>();
			}
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 100;
			canvas.pixelPerfect = true;
			if (GetComponent<GraphicRaycaster>() == null)
			{
				base.gameObject.AddComponent<GraphicRaycaster>();
			}
			int guiScale = MinecraftVideoOptions.GetGuiScale(Screen.width, Screen.height);
			canvas.scaleFactor = guiScale;
			width = (float)Screen.width / (float)guiScale;
			height = (float)Screen.height / (float)guiScale;
			lastWidth = Screen.width;
			lastHeight = Screen.height;
			if (optionsScroller != null)
			{
				scrollPositions[scrollPage] = optionsScroller.verticalNormalizedPosition;
			}
			optionsScroller = null;
			if (generated != null)
			{
				generated.gameObject.SetActive(value: false);
				DisposeObject(generated.gameObject);
			}
			generated = MinecraftMenuWidgets.Rect(base.transform, "Minecraft menu content", new Rect(0f, 0f, width, height));
			if (!pauseContext)
			{
				RawImage destination = Raw(generated, "Panorama", new Rect(0f, 0f, width, height), null);
				panorama = GetComponent<MinecraftMenuPanorama>();
				if (panorama == null)
				{
					panorama = base.gameObject.AddComponent<MinecraftMenuPanorama>();
				}
				panorama.Blurred = page != Page.Title;
				panorama.Initialize(destination);
			}
			else
			{
				Shade(new Rect(0f, 0f, width, height), new Color(0f, 0f, 0f, 0.6f));
				if (Application.isPlaying)
				{
					Cursor.lockState = CursorLockMode.None;
					Cursor.visible = true;
				}
			}
			MinecraftMenuWidgets.PlayClick = Click;
			bindButtons.Clear();
			resetButtons.Clear();
			splash = null;
			splashLabel = null;
			if (page == Page.Title)
			{
				Title();
			}
			else if (page == Page.Loading)
			{
				Loading();
			}
			else if (page == Page.PauseRoot)
			{
				PauseRoot();
			}
			else
			{
				RawImage rawImage = Raw(generated, "Menu background", new Rect(0f, 0f, width, height), Resources.Load<Texture2D>("MinecraftMenu/menu_background"));
				if (rawImage.texture != null)
				{
					rawImage.texture.wrapMode = TextureWrapMode.Repeat;
					rawImage.uvRect = new Rect(0f, 0f, width / 32f, height / 32f);
				}
				if (page == Page.Modes)
				{
					Modes();
				}
				else if (page == Page.WorldRules)
				{
					WorldRules();
				}
				else if (page == Page.Options)
				{
					Options();
				}
				else if (page == Page.Controls)
				{
					Controls();
				}
				else if (page == Page.Mouse)
				{
					MouseOptions();
				}
				else if (page == Page.Video)
				{
					VideoOptions();
				}
				else if (page == Page.Keys)
				{
					KeyOptions();
				}
				else if (page == Page.Sounds)
				{
					SoundOptions();
				}
				else if (page == Page.ResetConfirm)
				{
					ResetConfirm();
				}
				else if (page == Page.Language)
				{
					Language();
				}
				else if (page == Page.Story)
				{
					Story();
				}
				else if (page == Page.Credits)
				{
					Credits();
				}
				else
				{
					Accessibility();
				}
			}
			if (Application.isPlaying && EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
		}
		finally
		{
			building = false;
		}
	}

	private void PrepareLegacy()
	{
		MinecraftMenuMusic minecraftMenuMusic = GetComponent<MinecraftMenuMusic>();
		if (minecraftMenuMusic == null)
		{
			minecraftMenuMusic = base.gameObject.AddComponent<MinecraftMenuMusic>();
		}
		minecraftMenuMusic.Initialize();
		StartButton[] array = UnityEngine.Object.FindObjectsOfType<StartButton>(includeInactive: true);
		foreach (StartButton startButton in array)
		{
			if (startButton.gameObject.scene == base.gameObject.scene)
			{
				if (startButton.currentMode == StartButton.Mode.Story)
				{
					story = startButton;
				}
				else
				{
					endless = startButton;
				}
			}
		}
		UIController[] array2 = UnityEngine.Object.FindObjectsOfType<UIController>(includeInactive: true);
		foreach (UIController uIController in array2)
		{
			if (uIController.gameObject.scene == base.gameObject.scene)
			{
				uIController.enabled = false;
			}
		}
		DefaultSettingsScript[] array3 = UnityEngine.Object.FindObjectsOfType<DefaultSettingsScript>(includeInactive: true);
		foreach (DefaultSettingsScript defaultSettingsScript in array3)
		{
			if (defaultSettingsScript.gameObject.scene == base.gameObject.scene)
			{
				defaultSettingsScript.enabled = false;
			}
		}
		MenuController[] array4 = UnityEngine.Object.FindObjectsOfType<MenuController>(includeInactive: true);
		foreach (MenuController menuController in array4)
		{
			if (menuController.gameObject.scene == base.gameObject.scene)
			{
				menuController.enabled = false;
			}
		}
		Canvas[] array5 = UnityEngine.Object.FindObjectsOfType<Canvas>(includeInactive: true);
		foreach (Canvas canvas in array5)
		{
			if (canvas.gameObject.scene == base.gameObject.scene && !canvas.transform.IsChildOf(base.transform))
			{
				canvas.gameObject.SetActive(value: false);
			}
		}
		if (Application.isPlaying)
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			Time.timeScale = 1f;
		}
	}

	private static void DisposeObject(UnityEngine.Object value)
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(value);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(value);
		}
	}

	private void Show(Page next)
	{
		if (next == Page.Modes && page == Page.Title)
		{
			MinecraftSessionOptions.ResetSelection();
		}
		pendingBinding = null;
		SetBindingCapture(capture: false);
		SaveSettings();
		page = next;
		Rebuild();
	}

	private RawImage Raw(Transform parent, string name, Rect rect, Texture texture)
	{
		RawImage rawImage = MinecraftMenuWidgets.Rect(parent, name, rect).gameObject.AddComponent<RawImage>();
		rawImage.texture = texture;
		rawImage.raycastTarget = false;
		return rawImage;
	}

	private void Shade(Rect rect, Color color)
	{
		Image image = MinecraftMenuWidgets.Rect(generated, "Screen shade", rect).gameObject.AddComponent<Image>();
		image.color = color;
		image.raycastTarget = false;
	}

	private MinecraftMenuText Text(string label, Rect rect, TextAnchor align = TextAnchor.MiddleCenter, Color? color = null)
	{
		return MinecraftMenuWidgets.Label(generated, label, rect, label, align, color);
	}

	private Button Button(string label, Rect rect, UnityAction action, bool enabled = true)
	{
		return MinecraftMenuWidgets.Button(generated, label, rect, label, action, enabled);
	}

	private void Header(string title)
	{
		Text(title, new Rect(0f, 12f, width, 12f));
	}

	private void Done(Page destination)
	{
		Button("Done", new Rect(width / 2f - 100f, height - 27f, 200f, 20f), delegate
		{
			Show(destination);
		});
	}

	private void Title()
	{
		Raw(generated, "BALDCRAFT logo", new Rect(width / 2f - 128f, 30f, 256f, 42.34496f), Resources.Load<Texture2D>("MinecraftMenu/baldcraft")).uvRect = new Rect(0.0069156294f, 0.35034484f, 0.978331f, 0.48413792f);
		Raw(generated, "C# Edition", new Rect(width / 2f - 52.923386f, 67f, 105.84677f, 14f), Resources.Load<Texture2D>("MinecraftMenu/csharp_edition")).uvRect = new Rect(0.0718894f, 0.34896553f, 0.8640553f, 0.34206897f);
		if (splashText == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftMenu/splashes");
			string[] array = ((textAsset != null) ? textAsset.text.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries) : new string[1] { "Also try Minecraft!" });
			splashText = array[UnityEngine.Random.Range(0, array.Length)];
		}
		splashLabel = Text(splashText, new Rect(0f, 0f, MinecraftGuiFont.Width(splashText) + 2f, 12f), TextAnchor.MiddleCenter, Color.yellow);
		splash = splashLabel.rectTransform;
		splashLabel.PixelAligned = false;
		Canvas obj = splash.gameObject.AddComponent<Canvas>();
		obj.overridePixelPerfect = true;
		obj.pixelPerfect = false;
		splash.pivot = new Vector2(0.5f, 0.5f);
		splash.anchoredPosition = new Vector2(width / 2f + 123f, -69f);
		splash.localRotation = Quaternion.Euler(0f, 0f, 20f);
		AnimateSplash();
		float num = Mathf.Floor(height / 4f) + 48f;
		Button("Play", new Rect(width / 2f - 100f, num, 200f, 20f), delegate
		{
			Show(Page.Modes);
		});
		Button("Story", new Rect(width / 2f - 100f, num + 24f, 200f, 20f), delegate
		{
			Show(Page.Story);
		});
		Button("Credits", new Rect(width / 2f - 100f, num + 48f, 200f, 20f), delegate
		{
			returnPage = Page.Title;
			Show(Page.Credits);
		});
		Icon("Friends", width / 2f - 34f, num + 72f, "friends", null, enabled: false);
		Icon("Language", width / 2f - 10f, num + 72f, "language", delegate
		{
			returnPage = Page.Title;
			Show(Page.Language);
		});
		Icon("Accessibility", width / 2f + 14f, num + 72f, "accessibility", delegate
		{
			returnPage = Page.Title;
			Show(Page.Accessibility);
		});
		Button("Options...", new Rect(width / 2f - 100f, num + 96f, 98f, 20f), delegate
		{
			Show(Page.Options);
		});
		Button("Quit Game", new Rect(width / 2f + 2f, num + 96f, 98f, 20f), Quit);
		Text("Baldi's Basics x Minecraft", new Rect(2f, height - 11f, 220f, 10f), TextAnchor.MiddleLeft);
		string text = "2026 JasenC4Plays";
		string text2 = "2018-2019 Basically Games";
		Text(text, new Rect(width - MinecraftGuiFont.Width(text) - 2f, height - 21f, MinecraftGuiFont.Width(text), 10f));
		Text(text2, new Rect(width - MinecraftGuiFont.Width(text2) - 2f, height - 11f, MinecraftGuiFont.Width(text2), 10f));
	}

	private void Icon(string label, float x, float y, string image, UnityAction action, bool enabled = true)
	{
		Button button = Button("", new Rect(x, y, 20f, 20f), action, enabled);
		button.name = label;
		MinecraftMenuWidgets.Image(button.transform, label, new Rect(2f, 2f, 16f, 16f), image, enabled ? Color.white : new Color(0.63f, 0.63f, 0.63f));
	}

	private void Story()
	{
		ReadingPage("Story", new string[5] { "§eHow Steve Got Here", "Steve found an unfinished portal inside an abandoned structure. When he activated it, he was sent to Baldi's schoolhouse instead of the Nether. The portal shut down before he could return.", "The damaged portal connected the two worlds. Minecraft blocks, tools, and mobs began appearing throughout the school. Steve can still build, craft, and use his equipment, but Baldi and the other school characters still enforce their own rules.", "Baldi treats Steve like a new student and expects him to complete the school's math lessons. Some of the problems cannot be solved, and wrong answers make Baldi increasingly aggressive. Meanwhile, the Minecraft creatures create problems of their own.", "The seven notebooks contain the information needed to reconnect the portal. Steve must collect them all and reach the last open exit. He can use Minecraft's tools to help him escape, but he still has to deal with the school and everything that came through the portal." }, Page.Title);
	}

	private void Credits()
	{
		ReadingPage("Credits", new string[10] { "§eBALDCRAFT", "§eJasenC4Plays", "Baldcraft integration, design, and development.", "§eMojang Studios", "Minecraft and its original game content, including characters, block and entity models, UI, fonts, textures, artwork, sounds, music, and other Minecraft assets.", "§eBasically Games", "Baldi's Basics, including its original game, characters, art, and audio.", "§ePSPLeafFox", "Baldi's Basics 1.4.3 decompile.", "§eThank you for playing!" }, returnPage);
	}

	private void ReadingPage(string title, string[] paragraphs, Page back)
	{
		Header(title);
		float num = Mathf.Min(380f, width - 24f);
		float num2 = Mathf.Max(30f, height - 72f);
		RectTransform rectTransform = MinecraftMenuWidgets.Rect(generated, title + " text", new Rect((width - num) / 2f, 32f, num, num2));
		ScrollRect scrollRect = rectTransform.gameObject.AddComponent<ScrollRect>();
		scrollRect.horizontal = false;
		scrollRect.vertical = true;
		scrollRect.movementType = ScrollRect.MovementType.Clamped;
		scrollRect.scrollSensitivity = 24f;
		RectTransform rectTransform2 = MinecraftMenuWidgets.Rect(rectTransform, "Viewport", new Rect(0f, 0f, num - 9f, num2));
		rectTransform2.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.4f);
		rectTransform2.gameObject.AddComponent<Mask>().showMaskGraphic = true;
		RectTransform rectTransform3 = MinecraftMenuWidgets.Rect(rectTransform2, "Content", new Rect(0f, 0f, num - 9f, 0f));
		VerticalLayoutGroup verticalLayoutGroup = rectTransform3.gameObject.AddComponent<VerticalLayoutGroup>();
		verticalLayoutGroup.padding = new RectOffset(8, 8, 8, 8);
		bool childControlWidth = (verticalLayoutGroup.childControlHeight = true);
		verticalLayoutGroup.childControlWidth = childControlWidth;
		verticalLayoutGroup.childForceExpandWidth = true;
		verticalLayoutGroup.childForceExpandHeight = false;
		rectTransform3.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		for (int i = 0; i < paragraphs.Length; i++)
		{
			List<string> list = new List<string>(MinecraftGuiFont.Wrap(paragraphs[i], num - 27f));
			MinecraftMenuWidgets.Label(rectTransform3, "Paragraph " + i, new Rect(0f, 0f, num - 27f, (float)list.Count * 9f), string.Join("\n", list), TextAnchor.UpperLeft).gameObject.AddComponent<LayoutElement>().preferredHeight = (float)list.Count * 9f + 8f;
		}
		scrollRect.viewport = rectTransform2;
		scrollRect.content = rectTransform3;
		RectTransform rectTransform4 = MinecraftMenuWidgets.Rect(rectTransform, "Scrollbar", new Rect(num - 6f, 0f, 6f, num2));
		rectTransform4.gameObject.AddComponent<Image>().color = Color.black;
		Scrollbar scrollbar = rectTransform4.gameObject.AddComponent<Scrollbar>();
		scrollbar.direction = Scrollbar.Direction.BottomToTop;
		RectTransform rectTransform5 = MinecraftMenuWidgets.Rect(rectTransform4, "Thumb", new Rect(0f, 0f, 6f, 20f));
		rectTransform5.pivot = new Vector2(0.5f, 0.5f);
		rectTransform5.sizeDelta = Vector2.zero;
		Image image = rectTransform5.gameObject.AddComponent<Image>();
		image.color = new Color32(128, 128, 128, byte.MaxValue);
		scrollbar.handleRect = rectTransform5;
		scrollbar.targetGraphic = image;
		scrollRect.verticalScrollbar = scrollbar;
		scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
		optionsScroller = scrollRect;
		scrollPage = page;
		Canvas.ForceUpdateCanvases();
		scrollRect.Rebuild(CanvasUpdate.PostLayout);
		scrollRect.verticalNormalizedPosition = (scrollPositions.TryGetValue(page, out var value) ? value : 1f);
		rectTransform4.gameObject.SetActive(rectTransform3.rect.height > rectTransform2.rect.height + 0.1f);
		Button("Back", new Rect(width / 2f - 100f, height - 27f, 200f, 20f), delegate
		{
			Show(back);
		});
	}

	private void Modes()
	{
		Header("Select Game Mode");
		float num = Mathf.Max(32f, Mathf.Floor(height / 2f) - 100f);
		Button("Story Mode", new Rect(width / 2f - 100f, num, 200f, 20f), delegate
		{
			StartSchool(isEndless: false);
		});
		Text("Collect all 7 notebooks and escape.", new Rect(0f, num + 23f, width, 10f), TextAnchor.MiddleCenter, new Color(0.63f, 0.63f, 0.63f));
		Button("Endless Mode", new Rect(width / 2f - 100f, num + 39f, 200f, 20f), delegate
		{
			StartSchool(isEndless: true);
		});
		Text("Collect as many notebooks as you can.", new Rect(0f, num + 62f, width, 10f), TextAnchor.MiddleCenter, new Color(0.63f, 0.63f, 0.63f));
		bool selectedHardcore = MinecraftSessionOptions.SelectedHardcore;
		Button("Hardcore: " + OnOff(selectedHardcore), new Rect(width / 2f - 150f, num + 78f, 300f, 20f), delegate
		{
			MinecraftSessionOptions.SelectedHardcore = !MinecraftSessionOptions.SelectedHardcore;
			Rebuild();
		});
		Button("Game Mode: " + (selectedHardcore ? "Hardcore" : GameModeName()), new Rect(width / 2f - 154f, num + 102f, 150f, 20f), delegate
		{
			string[] gameModes = MinecraftSessionOptions.GameModes;
			int num2 = Array.IndexOf(gameModes, MinecraftSessionOptions.SelectedGameMode);
			MinecraftSessionOptions.SelectedGameMode = gameModes[(num2 + 1) % gameModes.Length];
			Rebuild();
		}, !selectedHardcore);
		if (!selectedHardcore)
		{
			Button("Allow Cheats: " + OnOff(MinecraftSessionOptions.SelectedAllowCheats), new Rect(width / 2f + 4f, num + 102f, 150f, 20f), delegate
			{
				MinecraftSessionOptions.SelectedAllowCheats = !MinecraftSessionOptions.SelectedAllowCheats;
				Rebuild();
			});
		}
		else
		{
			Text("One life. No respawning.", new Rect(width / 2f + 4f, num + 102f, 150f, 20f), TextAnchor.MiddleCenter, new Color(0.63f, 0.63f, 0.63f));
		}
		Button("Difficulty: " + MinecraftSessionOptions.SelectedDifficulty.ToString() + (selectedHardcore ? " (Locked)" : ""), new Rect(width / 2f - 154f, num + 126f, 150f, 20f), delegate
		{
			MinecraftSessionOptions.SelectedDifficulty = (MinecraftPlayerStats.Difficulty)((int)(MinecraftSessionOptions.SelectedDifficulty + 1) % 4);
			Rebuild();
		}, !selectedHardcore);
		Button("Game Rules...", new Rect(width / 2f + 4f, num + 126f, 150f, 20f), delegate
		{
			Show(Page.WorldRules);
		});
		Button("Starter Chest: " + OnOff(MinecraftSessionOptions.SelectedStarterChest), new Rect(width / 2f - 150f, num + 150f, 300f, 20f), delegate
		{
			MinecraftSessionOptions.SelectedStarterChest = !MinecraftSessionOptions.SelectedStarterChest;
			Rebuild();
		});
		Button("Back", new Rect(width / 2f - 100f, height - 27f, 200f, 20f), delegate
		{
			Show(Page.Title);
		});
	}

	private string GameModeName()
	{
		string selectedGameMode = MinecraftSessionOptions.SelectedGameMode;
		return char.ToUpperInvariant(selectedGameMode[0]) + selectedGameMode.Substring(1);
	}

	private static string OnOff(bool value)
	{
		if (!value)
		{
			return "OFF";
		}
		return "ON";
	}

	private void WorldRules()
	{
		Header("Game Rules");
		Text("Applies to the next Story or Endless game.", new Rect(0f, 28f, width, 12f), TextAnchor.MiddleCenter, new Color(0.63f, 0.63f, 0.63f));
		List<string> list = new List<string>(MinecraftSessionOptions.GameRuleKeys);
		list.Sort(StringComparer.Ordinal);
		List<Action<Transform, Rect>> list2 = new List<Action<Transform, Rect>>();
		foreach (string item in list)
		{
			string id = item;
			string label = RuleLabel(id);
			if (!MinecraftCommandRules.IsInteger(id))
			{
				list2.Add(delegate(Transform parent, Rect rect)
				{
					MinecraftMenuWidgets.Button(parent, id, rect, label + ": " + OnOff(MinecraftSessionOptions.GetSelectedRuleBool(id)), delegate
					{
						MinecraftSessionOptions.SetSelectedRuleBool(id, !MinecraftSessionOptions.GetSelectedRuleBool(id));
						Rebuild();
					});
				});
				continue;
			}
			list2.Add(delegate(Transform parent, Rect rect)
			{
				MinecraftMenuText minecraftMenuText = MinecraftMenuWidgets.Label(parent, id + " label", new Rect(0f, 0f, 182f, 20f), label, TextAnchor.MiddleLeft);
				minecraftMenuText.ScrollOverflow = true;
				minecraftMenuText.gameObject.AddComponent<RectMask2D>();
				MinecraftMenuIntegerField.Create(parent, id, new Rect(186f, 0f, 72f, 20f), MinecraftSessionOptions.GetSelectedRuleInt(id), MinecraftSessionOptions.RuleMinimum(id), delegate(int value)
				{
					MinecraftSessionOptions.SetSelectedRuleInt(id, value);
				});
				MinecraftMenuWidgets.Button(parent, id + " reset", new Rect(264f, 0f, 36f, 20f), "Reset", delegate
				{
					MinecraftSessionOptions.SetSelectedRuleInt(id, int.Parse(MinecraftSessionOptions.GetDefaultRuleValue(id), CultureInfo.InvariantCulture));
					Rebuild();
				});
			});
		}
		SettingsGrid(new List<Action<Transform, Rect>>(), list2, 46f);
		Button("Reset All", new Rect(width / 2f - 154f, height - 27f, 150f, 20f), delegate
		{
			MinecraftSessionOptions.ResetSelectedRules();
			Rebuild();
		});
		Button("Done", new Rect(width / 2f + 4f, height - 27f, 150f, 20f), delegate
		{
			Show(Page.Modes);
		});
	}

	private static string RuleLabel(string id)
	{
		string[] array = id.Split('_');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length > 0)
			{
				array[i] = char.ToUpperInvariant(array[i][0]) + array[i].Substring(1);
			}
		}
		return string.Join(" ", array);
	}

	private void PauseRoot()
	{
		Header("Game Menu");
		float num = height / 2f - 48f;
		Button("Back to Game", new Rect(width / 2f - 100f, num, 200f, 20f), delegate
		{
			if (pauseOwner != null)
			{
				pauseOwner.UnpauseGame();
			}
		});
		Button("Options...", new Rect(width / 2f - 100f, num + 28f, 200f, 20f), delegate
		{
			Show(Page.Options);
		});
		Button("Quit to Title", new Rect(width / 2f - 100f, num + 64f, 200f, 20f), delegate
		{
			SaveSettings();
			if (pauseOwner != null)
			{
				pauseOwner.ExitGame();
			}
		});
	}

	private void Options()
	{
		Header("Options");
		Fov(new Rect(width / 2f - 154f, 32f, 150f, 20f));
		Button("Reset Settings...", new Rect(width / 2f + 4f, 32f, 150f, 20f), delegate
		{
			Show(Page.ResetConfirm);
		});
		string[] array = new string[10] { "Skin Customization...", "Music & Sounds...", "Video Settings...", "Controls...", "Language...", "Chat Settings...", "Resource Packs...", "Accessibility Settings...", "Telemetry Data...", "Credits & Attribution..." };
		float num = Mathf.Floor((61f + height - 33f - 116f) / 2f);
		for (int i = 0; i < array.Length; i++)
		{
			int index = i;
			bool flag = i == 1 || i == 2 || i == 3 || i == 4 || i == 7 || i == 9;
			Button(array[i], new Rect(width / 2f - 154f + (float)(i % 2 * 158), num + (float)(i / 2 * 24), 150f, 20f), delegate
			{
				returnPage = Page.Options;
				Show((index == 1) ? Page.Sounds : ((index == 2) ? Page.Video : ((index == 3) ? Page.Controls : ((index == 4) ? Page.Language : ((index == 9) ? Page.Credits : Page.Accessibility)))));
			}, flag);
		}
		Done(pauseContext ? Page.PauseRoot : Page.Title);
	}

	private void Fov(Rect rect)
	{
		MinecraftMenuWidgets.Slider(generated, "FOV", rect, (MinecraftOptions.FieldOfView - 30f) / 80f, delegate(float v)
		{
			MinecraftOptions.FieldOfView = Mathf.Round(30f + v * 80f);
		}, delegate(float v)
		{
			int num = Mathf.RoundToInt(30f + v * 80f);
			return "FOV: " + num switch
			{
				110 => "Quake Pro", 
				70 => "Normal", 
				_ => num.ToString(), 
			};
		}).Step = 0.0125f;
	}

	private void Sensitivity(Rect rect)
	{
		MinecraftMenuWidgets.Slider(generated, "Sensitivity", rect, MinecraftOptions.Sensitivity, delegate(float v)
		{
			MinecraftOptions.Sensitivity = v;
		}, (float v) => "Sensitivity: " + ((v <= 0f) ? "Yawn!" : ((v >= 1f) ? "HYPERSPEED!!!" : (Mathf.RoundToInt(v * 200f) + "%"))));
	}

	private void Controls()
	{
		Header("Controls");
		Button("Mouse Settings...", new Rect(width / 2f - 154f, 42f, 150f, 20f), delegate
		{
			Show(Page.Mouse);
		});
		Button("Key Binds...", new Rect(width / 2f + 4f, 42f, 150f, 20f), delegate
		{
			keyReturnPage = Page.Controls;
			Show(Page.Keys);
		});
		Button("Sneak: " + (MinecraftControlOptions.ToggleSneak ? "Toggle" : "Hold"), new Rect(width / 2f - 154f, 66f, 150f, 20f), delegate
		{
			MinecraftControlOptions.ToggleSneak = !MinecraftControlOptions.ToggleSneak;
			Rebuild();
		});
		Button("Sprint: " + (MinecraftControlOptions.ToggleSprint ? "Toggle" : "Hold"), new Rect(width / 2f + 4f, 66f, 150f, 20f), delegate
		{
			MinecraftControlOptions.ToggleSprint = !MinecraftControlOptions.ToggleSprint;
			Rebuild();
		});
		Done(Page.Options);
	}

	private void MouseOptions()
	{
		Header("Mouse Settings");
		Sensitivity(new Rect(width / 2f - 154f, 42f, 150f, 20f));
		Button("Invert Mouse: " + OnOff(MinecraftControlOptions.InvertMouse), new Rect(width / 2f + 4f, 42f, 150f, 20f), delegate
		{
			MinecraftControlOptions.InvertMouse = !MinecraftControlOptions.InvertMouse;
			Rebuild();
		});
		MinecraftMenuWidgets.Slider(generated, "Scroll Sensitivity", new Rect(width / 2f - 154f, 66f, 150f, 20f), (MinecraftControlOptions.WheelSensitivity - 0.1f) / 1.9f, delegate(float v)
		{
			MinecraftControlOptions.WheelSensitivity = 0.1f + v * 1.9f;
		}, (float v) => "Scroll: " + Mathf.RoundToInt((0.1f + v * 1.9f) * 100f) + "%");
		Button("Reset Mouse", new Rect(width / 2f + 4f, 66f, 150f, 20f), delegate
		{
			MinecraftOptions.Sensitivity = 0.5f;
			MinecraftControlOptions.InvertMouse = false;
			MinecraftControlOptions.WheelSensitivity = 1f;
			Rebuild();
		});
		Done(Page.Controls);
	}

	private void VideoOptions()
	{
		Header("Video Settings");
		List<Action<Transform, Rect>> list = new List<Action<Transform, Rect>>();
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Slider(p, "FOV", r, (MinecraftOptions.FieldOfView - 30f) / 80f, delegate(float v)
			{
				MinecraftOptions.FieldOfView = Mathf.Round(30f + v * 80f);
			}, (float v) => "FOV: " + Mathf.RoundToInt(30f + v * 80f));
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Slider(p, "Render Distance", r, (float)(MinecraftVideoOptions.RenderDistance - 2) / 30f, delegate(float v)
			{
				MinecraftVideoOptions.RenderDistance = Mathf.RoundToInt(2f + v * 30f);
			}, (float v) => "Render Distance: " + Mathf.RoundToInt(2f + v * 30f));
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "Fullscreen", r, "Fullscreen: " + OnOff(MinecraftVideoOptions.Fullscreen), delegate
			{
				MinecraftVideoOptions.Fullscreen = !MinecraftVideoOptions.Fullscreen;
				Rebuild();
			});
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "Resolution", r, "Resolution: " + MinecraftVideoOptions.ResolutionLabel, delegate
			{
				MinecraftVideoOptions.CycleResolution();
				Rebuild();
			}, MinecraftVideoOptions.ResolutionSupported);
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "Fullscreen Mode", r, (MinecraftVideoOptions.FullscreenMode == 0) ? "Fullscreen: Borderless" : "Fullscreen: Exclusive", delegate
			{
				MinecraftVideoOptions.FullscreenMode = 1 - MinecraftVideoOptions.FullscreenMode;
				Rebuild();
			}, MinecraftVideoOptions.ResolutionSupported);
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "VSync", r, "VSync: " + OnOff(MinecraftVideoOptions.VSync), delegate
			{
				MinecraftVideoOptions.VSync = !MinecraftVideoOptions.VSync;
				Rebuild();
			}, MinecraftVideoOptions.VSyncSupported);
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Slider(p, "Max Framerate", r, (MinecraftVideoOptions.MaxFrameRate == 0) ? 1f : ((float)(MinecraftVideoOptions.MaxFrameRate - 10) / 250f), delegate(float v)
			{
				MinecraftVideoOptions.MaxFrameRate = ((!(v >= 0.999f)) ? (Mathf.RoundToInt((10f + v * 250f) / 10f) * 10) : 0);
			}, (float v) => (!(v >= 0.999f)) ? ("Max Framerate: " + Mathf.RoundToInt((10f + v * 250f) / 10f) * 10) : "Max Framerate: Unlimited");
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Slider(p, "Brightness", r, MinecraftVideoOptions.Brightness, delegate(float v)
			{
				MinecraftVideoOptions.Brightness = v;
			}, (float v) => "Brightness: " + ((v <= 0f) ? "Moody" : ((v >= 1f) ? "Bright" : (Mathf.RoundToInt(v * 100f) + "%"))));
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "Graphics", r, "Graphics: " + ((MinecraftVideoOptions.Graphics == 0) ? "Fast" : "Fancy"), delegate
			{
				MinecraftVideoOptions.Graphics = 1 - MinecraftVideoOptions.Graphics;
				Rebuild();
			});
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "Shadows", r, "Realtime Shadows: " + OnOff(MinecraftVideoOptions.Shadows), delegate
			{
				MinecraftVideoOptions.Shadows = !MinecraftVideoOptions.Shadows;
				Rebuild();
			});
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "GUI Scale", r, "GUI Scale: " + ((MinecraftVideoOptions.GuiScale == 0) ? "Auto" : MinecraftVideoOptions.GuiScale.ToString()), delegate
			{
				MinecraftVideoOptions.GuiScale = (MinecraftVideoOptions.GuiScale + 1) % 5;
			});
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "Particles", r, "Particles: " + (new string[3] { "All", "Decreased", "Minimal" })[MinecraftVideoOptions.Particles], delegate
			{
				MinecraftVideoOptions.Particles = (MinecraftVideoOptions.Particles + 1) % 3;
				Rebuild();
			});
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Slider(p, "Entity Distance", r, (MinecraftVideoOptions.EntityDistance - 0.5f) / 4.5f, delegate(float v)
			{
				MinecraftVideoOptions.EntityDistance = 0.5f + v * 4.5f;
			}, (float v) => "Entity Distance: " + Mathf.RoundToInt((0.5f + v * 4.5f) * 100f) + "%");
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "View Bobbing", r, "View Bobbing: " + OnOff(MinecraftVideoOptions.ViewBobbing), delegate
			{
				MinecraftVideoOptions.ViewBobbing = !MinecraftVideoOptions.ViewBobbing;
				Rebuild();
			});
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Slider(p, "FOV Effects", r, MinecraftVideoOptions.FovEffects, delegate(float v)
			{
				MinecraftVideoOptions.FovEffects = v;
			}, (float v) => "FOV Effects: " + Mathf.RoundToInt(v * 100f) + "%");
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Slider(p, "Damage Tilt", r, MinecraftVideoOptions.DamageTilt, delegate(float v)
			{
				MinecraftVideoOptions.DamageTilt = v;
			}, (float v) => "Damage Tilt: " + Mathf.RoundToInt(v * 100f) + "%");
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "Anti-Aliasing", r, "Anti-Aliasing: " + ((MinecraftVideoOptions.AntiAliasing == 0) ? "OFF" : (MinecraftVideoOptions.AntiAliasing + "x")), delegate
			{
				int[] obj = new int[4] { 0, 2, 4, 8 };
				MinecraftVideoOptions.AntiAliasing = obj[(Array.IndexOf(obj, MinecraftVideoOptions.AntiAliasing) + 1) % 4];
				Rebuild();
			});
		});
		list.Add(delegate(Transform p, Rect r)
		{
			MinecraftMenuWidgets.Button(p, "Reset Video", r, "Reset Video Settings", delegate
			{
				MinecraftVideoOptions.Reset();
				Rebuild();
			});
		});
		SettingsGrid(list, null, 48f);
		Done(Page.Options);
	}

	private void SoundOptions()
	{
		Header("Music & Sound Options");
		VolumeSlider(generated, new Rect(width / 2f - 154f, 32f, 300f, 20f), MinecraftSoundOptions.Category.Master, "Master Volume");
		List<Action<Transform, Rect>> list = new List<Action<Transform, Rect>>();
		MinecraftSoundOptions.Category[] array = new MinecraftSoundOptions.Category[10]
		{
			MinecraftSoundOptions.Category.Music,
			MinecraftSoundOptions.Category.Records,
			MinecraftSoundOptions.Category.Weather,
			MinecraftSoundOptions.Category.Blocks,
			MinecraftSoundOptions.Category.Hostile,
			MinecraftSoundOptions.Category.Friendly,
			MinecraftSoundOptions.Category.Players,
			MinecraftSoundOptions.Category.Ambient,
			MinecraftSoundOptions.Category.Voice,
			MinecraftSoundOptions.Category.UI
		};
		string[] array2 = new string[10] { "Music", "Jukebox / Note Blocks", "Weather", "Blocks", "Hostile Creatures", "Friendly Creatures", "Players", "Ambient / Environment", "School / Voice", "Interface" };
		for (int i = 0; i < array.Length; i++)
		{
			MinecraftSoundOptions.Category category = array[i];
			string label = array2[i];
			list.Add(delegate(Transform p, Rect r)
			{
				VolumeSlider(p, r, category, label);
			});
		}
		List<Action<Transform, Rect>> full = new List<Action<Transform, Rect>>
		{
			delegate(Transform p, Rect r)
			{
				MinecraftMenuWidgets.Button(p, "Mute on Lost Focus", r, "Mute on Lost Focus: " + OnOff(MinecraftSoundOptions.MuteOnLostFocus), delegate
				{
					MinecraftSoundOptions.MuteOnLostFocus = !MinecraftSoundOptions.MuteOnLostFocus;
					Rebuild();
				});
			},
			delegate(Transform p, Rect r)
			{
				MinecraftMenuWidgets.Button(p, "Reset Volumes", r, "Reset Sound Settings", delegate
				{
					MinecraftSoundOptions.Reset();
					Rebuild();
				});
			}
		};
		SettingsGrid(list, full, 58f);
		Done(Page.Options);
	}

	private void VolumeSlider(Transform parent, Rect rect, MinecraftSoundOptions.Category category, string name)
	{
		MinecraftMenuWidgets.Slider(parent, name, rect, MinecraftSoundOptions.GetVolume(category), delegate(float v)
		{
			MinecraftSoundOptions.SetVolume(category, v);
		}, (float v) => name + ": " + ((v <= 0.0001f) ? "OFF" : (Mathf.RoundToInt(v * 100f) + "%")));
	}

	private void SettingsGrid(List<Action<Transform, Rect>> cells, List<Action<Transform, Rect>> full, float top)
	{
		RectTransform rectTransform = MinecraftMenuWidgets.Rect(generated, "Settings list", new Rect(width / 2f - 154f, top, 308f, Mathf.Max(30f, height - top - 33f)));
		ScrollRect scrollRect = rectTransform.gameObject.AddComponent<ScrollRect>();
		scrollRect.horizontal = false;
		scrollRect.vertical = true;
		scrollRect.movementType = ScrollRect.MovementType.Clamped;
		scrollRect.scrollSensitivity = 20f;
		RectTransform rectTransform2 = MinecraftMenuWidgets.Rect(rectTransform, "Viewport", new Rect(0f, 0f, 300f, Mathf.Max(30f, height - top - 33f)));
		rectTransform2.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.15f);
		rectTransform2.gameObject.AddComponent<Mask>().showMaskGraphic = true;
		RectTransform rectTransform3 = MinecraftMenuWidgets.Rect(rectTransform2, "Content", new Rect(0f, 0f, 300f, 0f));
		VerticalLayoutGroup verticalLayoutGroup = rectTransform3.gameObject.AddComponent<VerticalLayoutGroup>();
		verticalLayoutGroup.spacing = 4f;
		bool childControlWidth = (verticalLayoutGroup.childControlHeight = true);
		verticalLayoutGroup.childControlWidth = childControlWidth;
		verticalLayoutGroup.childForceExpandWidth = true;
		verticalLayoutGroup.childForceExpandHeight = false;
		rectTransform3.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		for (int i = 0; i < cells.Count; i += 2)
		{
			RectTransform arg = SettingsRow(rectTransform3, "Options " + i);
			cells[i](arg, new Rect(0f, 0f, 146f, 20f));
			if (i + 1 < cells.Count)
			{
				cells[i + 1](arg, new Rect(154f, 0f, 146f, 20f));
			}
		}
		if (full != null)
		{
			foreach (Action<Transform, Rect> item in full)
			{
				item(SettingsRow(rectTransform3, "Wide option"), new Rect(0f, 0f, 300f, 20f));
			}
		}
		scrollRect.content = rectTransform3;
		scrollRect.viewport = rectTransform2;
		RectTransform rectTransform4 = MinecraftMenuWidgets.Rect(rectTransform, "Scrollbar", new Rect(302f, 0f, 6f, Mathf.Max(30f, height - top - 33f)));
		rectTransform4.gameObject.AddComponent<Image>().color = Color.black;
		Scrollbar scrollbar = rectTransform4.gameObject.AddComponent<Scrollbar>();
		scrollbar.direction = Scrollbar.Direction.BottomToTop;
		RectTransform rectTransform5 = MinecraftMenuWidgets.Rect(rectTransform4, "Thumb", new Rect(0f, 0f, 6f, 20f));
		rectTransform5.pivot = new Vector2(0.5f, 0.5f);
		rectTransform5.sizeDelta = Vector2.zero;
		Image image = rectTransform5.gameObject.AddComponent<Image>();
		image.color = new Color32(128, 128, 128, byte.MaxValue);
		scrollbar.handleRect = rectTransform5;
		scrollbar.targetGraphic = image;
		scrollRect.verticalScrollbar = scrollbar;
		scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
		optionsScroller = scrollRect;
		scrollPage = page;
		Canvas.ForceUpdateCanvases();
		scrollRect.verticalNormalizedPosition = (scrollPositions.TryGetValue(page, out var value) ? value : 1f);
	}

	private static RectTransform SettingsRow(RectTransform content, string name)
	{
		RectTransform rectTransform = MinecraftMenuWidgets.Rect(content, name, new Rect(0f, 0f, 300f, 20f));
		rectTransform.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
		return rectTransform;
	}

	private void ResetConfirm()
	{
		Header("Reset all client settings?");
		Text("Video, sound, mouse and key binds will be reset.", new Rect(0f, height / 2f - 40f, width, 12f));
		Button("Reset", new Rect(width / 2f - 154f, height / 2f, 150f, 20f), delegate
		{
			MinecraftOptions.ResetAll();
			Show(Page.Options);
		});
		Button("Cancel", new Rect(width / 2f + 4f, height / 2f, 150f, 20f), delegate
		{
			Show(Page.Options);
		});
	}

	private void Accessibility()
	{
		Header("Accessibility Settings");
		Fov(new Rect(width / 2f - 154f, 42f, 150f, 20f));
		Sensitivity(new Rect(width / 2f + 4f, 42f, 150f, 20f));
		MinecraftMenuWidgets.Slider(generated, "FOV Effects", new Rect(width / 2f - 154f, 66f, 150f, 20f), MinecraftVideoOptions.FovEffects, delegate(float v)
		{
			MinecraftVideoOptions.FovEffects = v;
		}, (float v) => "FOV Effects: " + Mathf.RoundToInt(v * 100f) + "%");
		MinecraftMenuWidgets.Slider(generated, "Damage Tilt", new Rect(width / 2f + 4f, 66f, 150f, 20f), MinecraftVideoOptions.DamageTilt, delegate(float v)
		{
			MinecraftVideoOptions.DamageTilt = v;
		}, (float v) => "Damage Tilt: " + Mathf.RoundToInt(v * 100f) + "%");
		Button("Key Binds...", new Rect(width / 2f - 100f, 98f, 200f, 20f), delegate
		{
			keyReturnPage = Page.Accessibility;
			Show(Page.Keys);
		});
		Done(returnPage);
	}

	private void Language()
	{
		Header("Language");
		Button("English (US)", new Rect(width / 2f - 150f, 42f, 300f, 20f), delegate
		{
		});
		Done(returnPage);
	}

	private void KeyOptions()
	{
		Header("Key Binds");
		RectTransform rectTransform = MinecraftMenuWidgets.Rect(generated, "Key binds list", new Rect(0f, 32f, width, height - 65f));
		ScrollRect scrollRect = rectTransform.gameObject.AddComponent<ScrollRect>();
		scrollRect.horizontal = false;
		scrollRect.vertical = true;
		scrollRect.movementType = ScrollRect.MovementType.Clamped;
		scrollRect.scrollSensitivity = 20f;
		RectTransform rectTransform2 = MinecraftMenuWidgets.Rect(rectTransform, "Viewport", new Rect(0f, 0f, width, height - 65f));
		rectTransform2.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.4392157f);
		rectTransform2.gameObject.AddComponent<Mask>().showMaskGraphic = true;
		RectTransform rectTransform3 = MinecraftMenuWidgets.Rect(rectTransform2, "Content", new Rect(0f, 0f, width, 0f));
		VerticalLayoutGroup verticalLayoutGroup = rectTransform3.gameObject.AddComponent<VerticalLayoutGroup>();
		bool childControlWidth = (verticalLayoutGroup.childControlHeight = true);
		verticalLayoutGroup.childControlWidth = childControlWidth;
		verticalLayoutGroup.childForceExpandHeight = false;
		verticalLayoutGroup.childForceExpandWidth = true;
		rectTransform3.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		scrollRect.viewport = rectTransform2;
		scrollRect.content = rectTransform3;
		RectTransform rectTransform4 = MinecraftMenuWidgets.Rect(rectTransform, "Scrollbar", new Rect(width / 2f + 156f, 0f, 6f, height - 65f));
		rectTransform4.gameObject.AddComponent<Image>().color = Color.black;
		Scrollbar scrollbar = rectTransform4.gameObject.AddComponent<Scrollbar>();
		scrollbar.direction = Scrollbar.Direction.BottomToTop;
		RectTransform rectTransform5 = MinecraftMenuWidgets.Rect(rectTransform4, "Thumb", new Rect(0f, 0f, 6f, 20f));
		rectTransform5.pivot = new Vector2(0.5f, 0.5f);
		rectTransform5.sizeDelta = Vector2.zero;
		Image image = rectTransform5.gameObject.AddComponent<Image>();
		image.color = new Color32(128, 128, 128, byte.MaxValue);
		scrollbar.handleRect = rectTransform5;
		scrollbar.targetGraphic = image;
		scrollRect.verticalScrollbar = scrollbar;
		scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
		string text = null;
		foreach (MinecraftOptions.Binding binding in MinecraftOptions.Bindings)
		{
			if (text != binding.category)
			{
				text = binding.category;
				MinecraftMenuWidgets.Label(KeyRow(rectTransform3, text), "Category", new Rect(0f, 0f, width, 20f), text);
			}
			RectTransform parent = KeyRow(rectTransform3, binding.id);
			float num = width / 2f - 155f;
			MinecraftMenuWidgets.Label(parent, "Action", new Rect(num, 0f, 158f, 20f), binding.label, TextAnchor.MiddleLeft);
			string id = binding.id;
			bindButtons[id] = MinecraftMenuWidgets.Button(parent, "Key", new Rect(num + 159f, 0f, 75f, 20f), "", delegate
			{
				BeginBinding(id);
			});
			resetButtons[id] = MinecraftMenuWidgets.Button(parent, "Reset", new Rect(num + 238f, 0f, 50f, 20f), "Reset", delegate
			{
				MinecraftOptions.ResetBinding(id);
				MinecraftOptions.Save();
				RefreshBindings();
			});
		}
		resetAllButton = Button("Reset All", new Rect(width / 2f - 154f, height - 27f, 150f, 20f), delegate
		{
			MinecraftOptions.ResetBindings();
			RefreshBindings();
		});
		Button("Done", new Rect(width / 2f + 4f, height - 27f, 150f, 20f), delegate
		{
			Show(keyReturnPage);
		});
		RefreshBindings();
	}

	private static RectTransform KeyRow(RectTransform content, string name)
	{
		RectTransform rectTransform = MinecraftMenuWidgets.Rect(content, name, new Rect(0f, 0f, content.rect.width, 20f));
		rectTransform.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
		return rectTransform;
	}

	private void BeginBinding(string id)
	{
		pendingBinding = id;
		bindFrame = Time.frameCount;
		SetBindingCapture(capture: true);
		RefreshBindings();
	}

	private void RefreshBindings()
	{
		bool flag = false;
		foreach (MinecraftOptions.Binding binding in MinecraftOptions.Bindings)
		{
			flag |= !binding.IsDefault;
		}
		if (resetAllButton != null)
		{
			resetAllButton.interactable = flag;
		}
		foreach (MinecraftOptions.Binding binding2 in MinecraftOptions.Bindings)
		{
			if (bindButtons.TryGetValue(binding2.id, out var value))
			{
				string text = MinecraftOptions.KeyName(binding2.Key);
				if (pendingBinding == binding2.id)
				{
					text = "§e> " + text + " <";
				}
				else if (MinecraftOptions.HasConflict(binding2.id))
				{
					text = "§c" + text;
				}
				MinecraftMenuWidgets.ButtonLabel(value).SetText(text);
				resetButtons[binding2.id].interactable = !binding2.IsDefault;
			}
		}
	}

	private void SetBindingCapture(bool capture)
	{
		if (capture)
		{
			bindingOwner = this;
		}
		else if (bindingOwner == this)
		{
			bindingOwner = null;
			bindingInputFrame = Time.frameCount;
		}
		if (!Application.isPlaying || EventSystem.current == null)
		{
			return;
		}
		StandaloneInputModule component = EventSystem.current.GetComponent<StandaloneInputModule>();
		if (capture)
		{
			resumeInput = false;
			if (component != null)
			{
				component.enabled = false;
			}
		}
		else
		{
			EventSystem.current.SetSelectedGameObject(null);
			resumeInput = true;
			resumeInputFrame = Time.frameCount + 1;
		}
	}

	private void Update()
	{
		if (Application.isPlaying && (MinecraftStartupLoading.IsBlocking || MinecraftStartupLoading.IsVisible))
		{
			return;
		}
		if (Screen.width != lastWidth || Screen.height != lastHeight)
		{
			Rebuild();
		}
		AnimateSplash();
		if (!Application.isPlaying)
		{
			return;
		}
		if (resumeInput && Time.frameCount > resumeInputFrame)
		{
			resumeInput = false;
			if (EventSystem.current != null)
			{
				StandaloneInputModule component = EventSystem.current.GetComponent<StandaloneInputModule>();
				if (component != null)
				{
					component.enabled = true;
				}
			}
		}
		if (pendingBinding != null)
		{
			if (Time.frameCount <= bindFrame)
			{
				return;
			}
			KeyCode[] array = keys;
			foreach (KeyCode keyCode in array)
			{
				if (keyCode != 0 && Input.GetKeyDown(keyCode))
				{
					MinecraftOptions.SetBinding(pendingBinding, (keyCode != KeyCode.Escape) ? keyCode : KeyCode.None);
					pendingBinding = null;
					MinecraftOptions.Save();
					SetBindingCapture(capture: false);
					RefreshBindings();
					return;
				}
			}
		}
		else if (Input.GetKeyDown(KeyCode.Escape) && page != 0 && page != Page.Loading && page != Page.PauseRoot)
		{
			Show((page == Page.Keys) ? keyReturnPage : ((page == Page.Mouse) ? Page.Controls : ((page == Page.WorldRules) ? Page.Modes : ((page == Page.Controls || page == Page.Video || page == Page.Sounds || page == Page.ResetConfirm) ? Page.Options : ((page == Page.Accessibility || page == Page.Language || page == Page.Credits) ? returnPage : (pauseContext ? Page.PauseRoot : Page.Title))))));
		}
		if ((page == Page.Story || page == Page.Credits) && optionsScroller != null)
		{
			float num = Mathf.Max(0f, optionsScroller.content.rect.height - optionsScroller.viewport.rect.height);
			float num2 = Mathf.Max(12f, optionsScroller.viewport.rect.height - 12f);
			if (num > 0f)
			{
				if (Input.GetKeyDown(KeyCode.PageDown))
				{
					optionsScroller.verticalNormalizedPosition = Mathf.Clamp01(optionsScroller.verticalNormalizedPosition - num2 / num);
				}
				if (Input.GetKeyDown(KeyCode.PageUp))
				{
					optionsScroller.verticalNormalizedPosition = Mathf.Clamp01(optionsScroller.verticalNormalizedPosition + num2 / num);
				}
			}
			if (Input.GetKeyDown(KeyCode.Home))
			{
				optionsScroller.verticalNormalizedPosition = 1f;
			}
			if (Input.GetKeyDown(KeyCode.End))
			{
				optionsScroller.verticalNormalizedPosition = 0f;
			}
		}
		if (pendingBinding == null)
		{
			KeyboardFocus();
		}
	}

	private void KeyboardFocus()
	{
		if (EventSystem.current == null || generated == null)
		{
			return;
		}
		bool keyDown = Input.GetKeyDown(KeyCode.Tab);
		bool flag = Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.UpArrow);
		GameObject selected = EventSystem.current.currentSelectedGameObject;
		if (!keyDown && (!flag || !(selected == null)))
		{
			return;
		}
		List<Selectable> list = new List<Selectable>();
		Selectable[] componentsInChildren = generated.GetComponentsInChildren<Selectable>();
		foreach (Selectable selectable in componentsInChildren)
		{
			if (selectable.IsActive() && selectable.IsInteractable())
			{
				list.Add(selectable);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int num = list.FindIndex((Selectable s) => s.gameObject == selected);
		int num2 = ((!Input.GetKeyDown(KeyCode.UpArrow) && (!keyDown || (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift)))) ? 1 : (-1));
		int index = ((num >= 0) ? ((num + num2 + list.Count) % list.Count) : ((num2 <= 0) ? (list.Count - 1) : 0));
		list[index].Select();
		ScrollRect componentInParent = list[index].GetComponentInParent<ScrollRect>();
		if (componentInParent != null)
		{
			Canvas.ForceUpdateCanvases();
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(componentInParent.viewport, list[index].transform);
			Vector2 anchoredPosition = componentInParent.content.anchoredPosition;
			if (bounds.max.y > 0f)
			{
				anchoredPosition.y -= bounds.max.y;
			}
			else if (bounds.min.y < 0f - componentInParent.viewport.rect.height)
			{
				anchoredPosition.y += 0f - componentInParent.viewport.rect.height - bounds.min.y;
			}
			componentInParent.content.anchoredPosition = anchoredPosition;
		}
	}

	private void AnimateSplash()
	{
		if (!(splash == null) && !(splashLabel == null))
		{
			double a = Time.realtimeSinceStartupAsDouble % 1.0 * Math.PI * 2.0;
			float num = 1.8f - (float)Math.Abs(Math.Sin(a)) * 0.1f;
			splash.localScale = Vector3.one * (num * 100f / (MinecraftGuiFont.Width(splashText) + 32f));
		}
	}

	private void Click()
	{
		if (Application.isPlaying)
		{
			if (audioSource == null)
			{
				audioSource = base.gameObject.AddComponent<AudioSource>();
				audioSource.playOnAwake = false;
				audioSource.spatialBlend = 0f;
				audioSource.dopplerLevel = 0f;
			}
			MinecraftSoundOptions.SetSource(audioSource, MinecraftSoundOptions.Category.UI, 1f);
			AudioClip audioClip = Resources.Load<AudioClip>("MinecraftMenu/click");
			if (audioClip != null)
			{
				audioSource.PlayOneShot(audioClip);
			}
		}
	}

	private void StartSchool(bool isEndless)
	{
		if (Application.isPlaying)
		{
			SaveSettings();
			MinecraftSessionOptions.QueueLaunch();
			MinecraftMenuMusic component = GetComponent<MinecraftMenuMusic>();
			if (component != null)
			{
				component.StopForGameplay();
			}
			Show(Page.Loading);
			StartButton startButton = (isEndless ? endless : story);
			if (startButton != null)
			{
				startButton.StartGame();
				return;
			}
			PlayerPrefs.SetString("CurrentMode", isEndless ? "endless" : "story");
			SceneManager.LoadSceneAsync("School");
		}
	}

	private void Loading()
	{
		Shade(new Rect(0f, 0f, width, height), new Color(0f, 0f, 0f, 0.65f));
		Text("Loading terrain...", new Rect(0f, height / 2f - 5f, width, 12f));
	}

	private void Quit()
	{
		MinecraftOptions.Save();
		Application.Quit();
	}
}
