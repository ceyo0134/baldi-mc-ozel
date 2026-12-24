using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Baldcraft'in School sahnesindeki Minecraft oyuncusunu Zaaa'nin sahnesinde kodla kurar.
// Yalnizca "School" sahnesinde calisir; School2 ve SchoolBlur degismez.
public static class BaldcraftBootstrap
{
	private static Material skin;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		SceneManager.sceneLoaded -= OnScene;
		SceneManager.sceneLoaded += OnScene;
	}

	private static void OnScene(Scene scene, LoadSceneMode mode)
	{
		if (scene.name != "School")
		{
			return;
		}
		PlayerScript player = Object.FindObjectOfType<PlayerScript>();
		if (player == null || player.GetComponent<MinecraftIntegrationManager>() != null)
		{
			return;
		}
		Setup(player);
	}

	private static void Setup(PlayerScript player)
	{
		GameObject p = player.gameObject;
		// Awake/OnEnable'lar her sey baglandiktan sonra calissin
		p.SetActive(false);
		skin = new Material(Resources.Load<Shader>("MinecraftEntity"));
		skin.mainTexture = Resources.Load<Texture2D>("MinecraftHUD/scene/steve");

		GameObject rig = new GameObject("MinecraftRig");
		rig.SetActive(false);
		rig.transform.localScale = Vector3.one * 2.5f;
		MinecraftRigFollower follower = rig.AddComponent<MinecraftRigFollower>();
		follower.target = p.transform;

		GameObject model = Child("MinecraftPlayerModel", rig.transform, Vector3.zero);
		Part("Head", model.transform, new Vector3(0f, 1.5f, 0f), new Vector3(8, 8, 8), new Vector3(0f, 4f, 0f), 0, 0);
		Part("Body", model.transform, new Vector3(0f, 1.5f, 0f), new Vector3(8, 12, 4), new Vector3(0f, -6f, 0f), 16, 16);
		Part("RightArm", model.transform, new Vector3(-0.375f, 1.5f, 0f), new Vector3(4, 12, 4), new Vector3(0f, -6f, 0f), 40, 16);
		Part("LeftArm", model.transform, new Vector3(0.375f, 1.5f, 0f), new Vector3(4, 12, 4), new Vector3(0f, -6f, 0f), 32, 48);
		Part("RightLeg", model.transform, new Vector3(-0.125f, 0.75f, 0f), new Vector3(4, 12, 4), new Vector3(0f, -6f, 0f), 0, 16);
		Part("LeftLeg", model.transform, new Vector3(0.125f, 0.75f, 0f), new Vector3(4, 12, 4), new Vector3(0f, -6f, 0f), 16, 48);
		model.AddComponent<MinecraftModelAnimator>();

		GameObject camera = Child("MinecraftCamera", rig.transform, new Vector3(0f, 1.62f, 0f));
		Camera cam = camera.AddComponent<Camera>();
		cam.clearFlags = CameraClearFlags.Skybox;
		cam.nearClipPlane = 0.3f;
		cam.farClipPlane = 1000f;
		cam.fieldOfView = 60f;
		GameObject hand = Part("FirstPersonHand", camera.transform, new Vector3(0.3f, -0.2f, 0.4f), new Vector3(4, 12, 4), new Vector3(0f, -6f, 0f), 40, 16);
		hand.transform.localRotation = new Quaternion(-0.25f, -0.17f, -0.04f, 0.95f);
		MinecraftCamera view = camera.AddComponent<MinecraftCamera>();
		view.playerBody = p.transform;

		MinecraftPlayerController controller = p.AddComponent<MinecraftPlayerController>();
		controller.unitsPerBlock = 2.5f;
		MinecraftPlayerStats stats = p.AddComponent<MinecraftPlayerStats>();
		BuildHud(stats);
		MinecraftIntegrationManager manager = p.AddComponent<MinecraftIntegrationManager>();
		manager.baldiPlayerScript = player;
		manager.minecraftController = controller;
		manager.baldiCamera = p.GetComponentInChildren<Camera>(true);
		manager.minecraftCamera = cam;

		p.SetActive(true);
		rig.SetActive(true);
		BaldcraftTouch.Create(manager);
	}

	private static GameObject Child(string name, Transform parent, Vector3 pos)
	{
		GameObject go = new GameObject(name);
		go.transform.SetParent(parent, false);
		go.transform.localPosition = pos;
		return go;
	}

	// 64x64 skin duzeninde kutu (olculer piksel, 16 piksel = 1 blok)
	private static GameObject Part(string name, Transform parent, Vector3 pos, Vector3 size, Vector3 center, int u, int v)
	{
		GameObject go = Child(name, parent, pos);
		float w = size.x, h = size.y, d = size.z;
		Vector3 a = (center - size * 0.5f) / 16f, b = (center + size * 0.5f) / 16f;
		Vector3[] vs = new Vector3[24];
		Vector2[] uv = new Vector2[24];
		int[] tri = new int[36];
		// yuz: sol-alt, sag-alt, sag-ust, sol-ust (disaridan bakista)
		Face(vs, uv, tri, 0, new Vector3(b.x, a.y, b.z), new Vector3(a.x, a.y, b.z), new Vector3(a.x, b.y, b.z), new Vector3(b.x, b.y, b.z), u + d, v + d, w, h);
		Face(vs, uv, tri, 1, new Vector3(a.x, a.y, a.z), new Vector3(b.x, a.y, a.z), new Vector3(b.x, b.y, a.z), new Vector3(a.x, b.y, a.z), u + d * 2 + w, v + d, w, h);
		Face(vs, uv, tri, 2, new Vector3(b.x, a.y, a.z), new Vector3(b.x, a.y, b.z), new Vector3(b.x, b.y, b.z), new Vector3(b.x, b.y, a.z), u, v + d, d, h);
		Face(vs, uv, tri, 3, new Vector3(a.x, a.y, b.z), new Vector3(a.x, a.y, a.z), new Vector3(a.x, b.y, a.z), new Vector3(a.x, b.y, b.z), u + d + w, v + d, d, h);
		Face(vs, uv, tri, 4, new Vector3(b.x, b.y, b.z), new Vector3(a.x, b.y, b.z), new Vector3(a.x, b.y, a.z), new Vector3(b.x, b.y, a.z), u + d, v, w, d);
		Face(vs, uv, tri, 5, new Vector3(b.x, a.y, a.z), new Vector3(a.x, a.y, a.z), new Vector3(a.x, a.y, b.z), new Vector3(b.x, a.y, b.z), u + d + w, v, w, d);
		Mesh m = new Mesh { name = name, vertices = vs, uv = uv, triangles = tri };
		m.RecalculateNormals();
		m.RecalculateBounds();
		go.AddComponent<MeshFilter>().sharedMesh = m;
		go.AddComponent<MeshRenderer>().sharedMaterial = skin;
		return go;
	}

	private static void Face(Vector3[] vs, Vector2[] uv, int[] tri, int f, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float u, float v, float w, float h)
	{
		int i = f * 4, t = f * 6;
		vs[i] = p0; vs[i + 1] = p1; vs[i + 2] = p2; vs[i + 3] = p3;
		float l = u / 64f, r = (u + w) / 64f, top = 1f - v / 64f, bottom = 1f - (v + h) / 64f;
		uv[i] = new Vector2(l, bottom); uv[i + 1] = new Vector2(r, bottom); uv[i + 2] = new Vector2(r, top); uv[i + 3] = new Vector2(l, top);
		tri[t] = i; tri[t + 1] = i + 2; tri[t + 2] = i + 1; tri[t + 3] = i; tri[t + 4] = i + 3; tri[t + 5] = i + 2;
	}

	private static Sprite Icon(string name)
	{
		Texture2D t = Resources.Load<Texture2D>("MinecraftHUD/scene/" + name);
		return t == null ? null : Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 1f);
	}

	private static Image Box(string name, Transform parent, Sprite sprite, Vector2 size)
	{
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		((RectTransform)go.transform).sizeDelta = size;
		if (sprite == null)
		{
			return null;
		}
		Image img = go.AddComponent<Image>();
		img.sprite = sprite;
		img.raycastTarget = false;
		return img;
	}

	private static void BuildHud(MinecraftPlayerStats stats)
	{
		GameObject go = new GameObject("MinecraftCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
		Canvas canvas = go.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 5;
		CanvasScaler scaler = go.GetComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 1f;
		stats.minecraftCanvas = canvas;
		stats.heartFull = Icon("heart_full");
		stats.heartHalf = Icon("heart_half");
		stats.heartEmpty = Icon("heart_empty");
		stats.heartFullBlink = Icon("heart_full_blink");
		stats.heartHalfBlink = Icon("heart_half_blink");
		stats.heartEmptyBlink = Icon("heart_empty_blink");
		stats.foodFull = Icon("food_full");
		stats.foodHalf = Icon("food_half");
		stats.foodEmpty = Icon("food_empty");
		Image bar = Box("Hotbar", go.transform, Icon("hotbar"), new Vector2(728f, 88f));
		stats.hotbarSelectionRect = Box("HotbarSelection", bar.transform, Icon("hotbar_selection"), new Vector2(96f, 92f)).rectTransform;
		Box("HealthBar", go.transform, null, new Vector2(324f, 36f));
		Box("HungerBar", go.transform, null, new Vector2(324f, 36f));
		stats.heartImages = new Image[10];
		stats.heartBgImages = new Image[10];
		stats.hungerImages = new Image[10];
		for (int i = 0; i < 10; i++)
		{
			stats.heartBgImages[i] = Box("HeartBg_" + i, go.transform.Find("HealthBar"), stats.heartEmpty, Vector2.one * 36f);
			stats.heartImages[i] = Box("HeartFg", stats.heartBgImages[i].transform, stats.heartFull, Vector2.one * 36f);
			Image food = Box("FoodBg_" + i, go.transform.Find("HungerBar"), stats.foodEmpty, Vector2.one * 36f);
			stats.hungerImages[i] = Box("FoodFg", food.transform, stats.foodFull, Vector2.one * 36f);
		}
		MinecraftHud.ApplyPlayerBarLayout(stats);
	}
}
