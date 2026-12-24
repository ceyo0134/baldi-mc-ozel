using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Minecraft tuslarinin dokunmatik karsiligi. Yurume ve bakis Zaaa'nin kendi joystick'inden gelir.
[DefaultExecutionOrder(-2500)]
public class BaldcraftTouch : MonoBehaviour
{
	private class Button : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
	{
		public string id;
		public bool toggle;
		public Image image;

		public void OnPointerDown(PointerEventData e)
		{
			if (toggle)
			{
				Set(id, !held.Contains(id));
				image.color = held.Contains(id) ? new Color(0.4f, 1f, 0.4f, 0.65f) : new Color(0f, 0f, 0f, 0.45f);
			}
			else
			{
				Set(id, true);
				image.color = new Color(1f, 1f, 1f, 0.5f);
			}
		}

		public void OnPointerUp(PointerEventData e)
		{
			if (!toggle)
			{
				Set(id, false);
				image.color = new Color(0f, 0f, 0f, 0.45f);
			}
		}

		private void OnDisable()
		{
			Set(id, false);
			if (image != null)
			{
				image.color = new Color(0f, 0f, 0f, 0.45f);
			}
		}
	}

	private static readonly HashSet<string> held = new HashSet<string>();
	private static readonly Dictionary<string, int> downFrame = new Dictionary<string, int>();
	private static readonly Dictionary<string, int> upFrame = new Dictionary<string, int>();
	private const float Dead = 0.25f;

	private MinecraftIntegrationManager manager;
	private GameObject play;
	private GameObject close;
	private readonly List<GameObject> hiddenZaaaButtons = new List<GameObject>();

	private static void Set(string id, bool on)
	{
		if (on && held.Add(id))
		{
			// Olay hangi sirada gelirse gelsin bir sonraki karede bir kez gorulsun
			downFrame[id] = Time.frameCount + 1;
		}
		else if (!on && held.Remove(id))
		{
			upFrame[id] = Time.frameCount + 1;
		}
	}

	public static bool GetKey(string id)
	{
		int f;
		if (held.Contains(id) || (downFrame.TryGetValue(id, out f) && f >= Time.frameCount))
		{
			return true;
		}
		if (!Application.isMobilePlatform)
		{
			return false;
		}
		switch (id)
		{
		case "forward": return ControlFreak2.CF2Input.GetAxis("Forward") > Dead;
		case "back": return ControlFreak2.CF2Input.GetAxis("Forward") < -Dead;
		case "right": return ControlFreak2.CF2Input.GetAxis("Strafe") > Dead;
		case "left": return ControlFreak2.CF2Input.GetAxis("Strafe") < -Dead;
		}
		return false;
	}

	public static bool GetKeyDown(string id)
	{
		int f;
		return downFrame.TryGetValue(id, out f) && f == Time.frameCount;
	}

	public static bool GetKeyUp(string id)
	{
		int f;
		return upFrame.TryGetValue(id, out f) && f == Time.frameCount;
	}

	// Telefonda her dokunus fare tiklamasi sayilir; bakis kaydirmasi blok kirmasin
	public static bool AllowKey(KeyCode key)
	{
		return !Application.isMobilePlatform || key < KeyCode.Mouse0 || key > KeyCode.Mouse6;
	}

	public static float LookX { get { return ControlFreak2.CF2Input.GetAxis("Mouse X"); } }

	public static float LookY { get { return ControlFreak2.CF2Input.GetAxis("Mouse Y"); } }

	public static void Create(MinecraftIntegrationManager owner)
	{
		held.Clear();
		downFrame.Clear();
		upFrame.Clear();
		if (!Application.isMobilePlatform)
		{
			return;
		}
		GameObject go = new GameObject("Baldcraft dokunmatik", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
		Canvas canvas = go.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 500;
		CanvasScaler scaler = go.GetComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 1f;
		BaldcraftTouch t = go.AddComponent<BaldcraftTouch>();
		t.manager = owner;
		t.Build();
	}

	private void Build()
	{
		play = Panel("Oyun");
		Vector2 br = new Vector2(1f, 0f);
		Vector2 tr = new Vector2(1f, 1f);
		Vector2 bl = new Vector2(0f, 0f);
		Add(play, "attack", "KIR", br, new Vector2(-150f, 380f), 170f, false);
		Add(play, "use", "KOY", br, new Vector2(-350f, 250f), 170f, false);
		Add(play, "jump", "ZIPLA", br, new Vector2(-150f, 160f), 170f, false);
		Add(play, "sprint", "KOŞ", bl, new Vector2(120f, 520f), 120f, true);
		Add(play, "sneak", "EĞİL", bl, new Vector2(270f, 520f), 120f, true);
		Add(play, "inventory", "ÇANTA", tr, new Vector2(-100f, -90f), 130f, false);
		Add(play, "drop", "AT", tr, new Vector2(-250f, -90f), 110f, false);
		Add(play, "perspective", "KAMERA", tr, new Vector2(-385f, -90f), 120f, false);
		// Alttaki 9 yuva: dokununca secilir (HUD ile ayni yerler, gorunmez)
		RectTransform bar = Rect("Yuvalar", play.transform, new Vector2(0.5f, 0f), new Vector2(0f, 44f), new Vector2(728f, 88f));
		for (int i = 0; i < 9; i++)
		{
			Button b = Make("hotbar_" + (i + 1), bar, new Vector2(0.5f, 0.5f), new Vector2(-320f + i * 80f, 0f), new Vector2(80f, 88f));
			b.image.color = Color.clear;
			Destroy(b);
			string id = "hotbar_" + (i + 1);
			EventTrigger trigger = b.gameObject.AddComponent<EventTrigger>();
			EventTrigger.Entry down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
			down.callback.AddListener(delegate { Set(id, true); });
			EventTrigger.Entry up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
			up.callback.AddListener(delegate { Set(id, false); });
			trigger.triggers.Add(down);
			trigger.triggers.Add(up);
		}
		close = Panel("Kapat");
		Add(close, "inventory", "KAPAT", tr, new Vector2(-110f, -100f), 160f, false);
	}

	private GameObject Panel(string name)
	{
		RectTransform r = Rect(name, transform, Vector2.zero, Vector2.zero, Vector2.zero);
		r.anchorMax = Vector2.one;
		return r.gameObject;
	}

	private static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
	{
		RectTransform r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
		r.SetParent(parent, false);
		r.anchorMin = r.anchorMax = anchor;
		r.anchoredPosition = pos;
		r.sizeDelta = size;
		return r;
	}

	private static Button Make(string id, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
	{
		RectTransform r = Rect(id, parent, anchor, pos, size);
		Image img = r.gameObject.AddComponent<Image>();
		img.color = new Color(0f, 0f, 0f, 0.45f);
		Button b = r.gameObject.AddComponent<Button>();
		b.id = id;
		b.image = img;
		return b;
	}

	private static void Add(GameObject parent, string id, string label, Vector2 anchor, Vector2 pos, float size, bool toggle)
	{
		Button b = Make(id, parent.transform, anchor, pos, Vector2.one * size);
		b.toggle = toggle;
		RectTransform r = Rect("Yazi", b.transform, Vector2.zero, Vector2.zero, Vector2.zero);
		r.anchorMax = Vector2.one;
		Text t = r.gameObject.AddComponent<Text>();
		t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		t.text = label;
		t.fontSize = Mathf.RoundToInt(size * 0.22f);
		t.alignment = TextAnchor.MiddleCenter;
		t.color = Color.white;
		t.raycastTarget = false;
	}

	private void Update()
	{
		if (manager == null)
		{
			Destroy(gameObject);
			return;
		}
		MinecraftInventory inventory = manager.GetComponent<MinecraftInventory>();
		bool open = inventory != null && inventory.IsOpen;
		play.SetActive(!open && !manager.InputBlocked);
		close.SetActive(open);
		HideZaaaButtons();
	}

	// Zaaa'nin eski esya/kos/etkilesim butonlari gizlenir; joystick, bakis alani ve duraklat kalir
	private void HideZaaaButtons()
	{
		if (hiddenZaaaButtons.Count > 0)
		{
			return;
		}
		GameObject rig = GameObject.Find("CF2-Rig");
		if (rig == null)
		{
			return;
		}
		foreach (Transform t in rig.GetComponentsInChildren<Transform>(true))
		{
			if (t.name == "Interaction" || t.name == "Run" || t.name == "Mirror" || (t.name.Length == 5 && t.name.StartsWith("Item")))
			{
				t.gameObject.SetActive(false);
				hiddenZaaaButtons.Add(t.gameObject);
			}
		}
	}

	private void OnDestroy()
	{
		foreach (GameObject b in hiddenZaaaButtons)
		{
			if (b != null)
			{
				b.SetActive(true);
			}
		}
		held.Clear();
	}
}
