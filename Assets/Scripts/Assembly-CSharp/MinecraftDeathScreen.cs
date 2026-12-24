using UnityEngine;

public sealed class MinecraftDeathScreen
{
	private static Texture2D gradient;

	private float accumulator;

	private int focused = -1;

	public int DelayTicks { get; private set; }

	public bool ConfirmingTitle { get; private set; }

	public bool ButtonsActive => DelayTicks >= 20;

	public string Cause { get; private set; }

	public int Score { get; private set; }

	public static int GuiScale(int width, int height)
	{
		return MinecraftVideoOptions.GetGuiScale(width, height);
	}

	public static Rect RespawnBounds(float width, float height)
	{
		return new Rect(Mathf.Floor(width / 2f) - 100f, Mathf.Floor(height / 4f) + 72f, 200f, 20f);
	}

	public static Rect TitleBounds(float width, float height)
	{
		return new Rect(Mathf.Floor(width / 2f) - 100f, Mathf.Floor(height / 4f) + 96f, 200f, 20f);
	}

	public void Begin(string cause, int score)
	{
		Cause = cause;
		Score = score;
		DelayTicks = 0;
		ConfirmingTitle = false;
		accumulator = 0f;
		focused = -1;
	}

	public void Tick()
	{
		if (DelayTicks < 20)
		{
			int delayTicks = DelayTicks + 1;
			DelayTicks = delayTicks;
		}
	}

	public void Advance(float elapsed)
	{
		accumulator += elapsed;
		while (accumulator >= 0.05f)
		{
			accumulator -= 0.05f;
			Tick();
		}
	}

	public void OpenTitleConfirmation()
	{
		ConfirmingTitle = true;
		DelayTicks = 0;
		focused = -1;
		accumulator = 0f;
	}

	private static void Load()
	{
		if (!(gradient != null))
		{
			gradient = new Texture2D(1, 2, TextureFormat.RGBA32, mipChain: false)
			{
				name = "Java death gradient",
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp
			};
			gradient.SetPixels32(new Color32[2]
			{
				new Color32(128, 48, 48, 160),
				new Color32(80, 0, 0, 96)
			});
			gradient.Apply(updateMipmaps: false, makeNoLongerReadable: true);
		}
	}

	private static void Center(string text, float middle, float y, float scale = 1f)
	{
		MinecraftGuiFont.Draw(text, middle - MinecraftGuiFont.Width(text, scale) / 2f, y, scale, Color.white);
	}

	private bool Button(Rect bounds, string text, int index)
	{
		return MinecraftGuiWidgets.Button(bounds, text, ButtonsActive, focused == index);
	}

	public void Draw(MinecraftPlayerStats stats)
	{
		Load();
		Matrix4x4 matrix = GUI.matrix;
		int depth = GUI.depth;
		Color color = GUI.color;
		int num = GuiScale(Screen.width, Screen.height);
		float num2 = Mathf.Ceil((float)Screen.width / (float)num);
		float num3 = Mathf.Ceil((float)Screen.height / (float)num);
		GUI.matrix = Matrix4x4.Scale(new Vector3(num, num, 1f));
		GUI.depth = -1000;
		GUI.color = Color.white;
		GUI.DrawTexture(new Rect(0f, 0f, num2, num3), gradient);
		Event current = Event.current;
		if (ButtonsActive && current.type == EventType.KeyDown && (current.keyCode == KeyCode.Tab || current.keyCode == KeyCode.DownArrow || current.keyCode == KeyCode.UpArrow))
		{
			focused = ((focused == 0) ? 1 : 0);
			current.Use();
		}
		if (MinecraftSessionOptions.IsHardcore)
		{
			Center(MinecraftDeathLanguage.Text("deathScreen.title.hardcore"), Mathf.Floor(num2 / 2f), 60f, 2f);
			Center(Cause, Mathf.Floor(num2 / 2f), 85f);
			Center(MinecraftDeathLanguage.Text("deathScreen.score.value", "§e" + Score + "§r"), Mathf.Floor(num2 / 2f), 100f);
			if (Button(RespawnBounds(num2, num3), MinecraftDeathLanguage.Text("deathScreen.spectate"), 0))
			{
				stats.SpectateHardcore();
			}
			if (Button(TitleBounds(num2, num3), MinecraftDeathLanguage.Text("deathScreen.titleScreen"), 1))
			{
				stats.GetComponent<MinecraftIntegrationManager>().GameController.ExitGame();
			}
			if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
			{
				current.Use();
			}
		}
		else if (ConfirmingTitle)
		{
			float num4 = Mathf.Floor((num3 - 61f) / 2f);
			Center(MinecraftDeathLanguage.Text("deathScreen.quit.confirm"), num2 / 2f, num4);
			if (Button(new Rect(num2 / 2f - 152f, num4 + 41f, 150f, 20f), MinecraftDeathLanguage.Text("deathScreen.titleScreen"), 0))
			{
				stats.GetComponent<MinecraftIntegrationManager>().GameController.ExitGame();
			}
			if (Button(new Rect(num2 / 2f + 2f, num4 + 41f, 150f, 20f), MinecraftDeathLanguage.Text("deathScreen.respawn"), 1))
			{
				stats.Respawn();
			}
			if (ButtonsActive && current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
			{
				current.Use();
				stats.Respawn();
			}
		}
		else
		{
			Center(MinecraftDeathLanguage.Text("deathScreen.title"), Mathf.Floor(num2 / 2f), 60f, 2f);
			Center(Cause, Mathf.Floor(num2 / 2f), 85f);
			Center(MinecraftDeathLanguage.Text("deathScreen.score.value", "§e" + Score + "§r"), Mathf.Floor(num2 / 2f), 100f);
			if (Button(RespawnBounds(num2, num3), MinecraftDeathLanguage.Text("deathScreen.respawn"), 0))
			{
				stats.Respawn();
			}
			if (Button(TitleBounds(num2, num3), MinecraftDeathLanguage.Text("deathScreen.titleScreen"), 1))
			{
				OpenTitleConfirmation();
			}
			if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
			{
				current.Use();
			}
		}
		GUI.matrix = matrix;
		GUI.depth = depth;
		GUI.color = color;
	}
}
