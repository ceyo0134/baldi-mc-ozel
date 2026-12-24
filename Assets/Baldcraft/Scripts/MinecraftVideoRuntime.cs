using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(1000)]
[DisallowMultipleComponent]
public sealed class MinecraftVideoRuntime : MonoBehaviour
{
	private sealed class ActorView
	{
		public MinecraftNpcHealth actor;

		public readonly List<Renderer> renderers = new List<Renderer>();
	}

	private static MinecraftVideoRuntime instance;

	private bool dirty = true;

	private float nextSceneScan;

	private float nextCull;

	private int lastWidth;

	private int lastHeight;

	private readonly List<ActorView> actors = new List<ActorView>();

	private readonly Dictionary<MinecraftNpcHealth, ActorView> actorViews = new Dictionary<MinecraftNpcHealth, ActorView>();

	private readonly HashSet<MinecraftNpcHealth> currentActors = new HashSet<MinecraftNpcHealth>();

	public static void EnsureInstance()
	{
		if (Application.isPlaying && !(instance != null))
		{
			GameObject obj = new GameObject("Minecraft video options");
			instance = obj.AddComponent<MinecraftVideoRuntime>();
			Object.DontDestroyOnLoad(obj);
		}
	}

	public static void MarkDirty()
	{
		if (Application.isPlaying)
		{
			EnsureInstance();
			instance.dirty = true;
		}
	}

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		SceneManager.sceneLoaded += SceneLoaded;
	}

	private void SceneLoaded(Scene scene, LoadSceneMode mode)
	{
		dirty = true;
		nextSceneScan = 0f;
	}

	private void LateUpdate()
	{
		if (instance != this)
		{
			return;
		}
		if (!MinecraftMainMenu.IsCapturingBinding && MinecraftOptions.GetKeyDown("fullscreen"))
		{
			MinecraftVideoOptions.Fullscreen = !MinecraftVideoOptions.Fullscreen;
		}
		int num = ((MinecraftVideoOptions.MaxFrameRate == 0) ? (-1) : MinecraftVideoOptions.MaxFrameRate);
		int num2 = ((MinecraftVideoOptions.VSync && MinecraftVideoOptions.VSyncSupported) ? 1 : 0);
		if (Application.targetFrameRate != num)
		{
			Application.targetFrameRate = num;
		}
		if (QualitySettings.vSyncCount != num2)
		{
			QualitySettings.vSyncCount = num2;
		}
		if (Screen.width != lastWidth || Screen.height != lastHeight)
		{
			lastWidth = Screen.width;
			lastHeight = Screen.height;
			dirty = true;
		}
		if (dirty || Time.unscaledTime >= nextSceneScan)
		{
			bool num3 = dirty;
			dirty = false;
			nextSceneScan = Time.unscaledTime + 2f;
			if (num3)
			{
				QualitySettings.antiAliasing = MinecraftVideoOptions.AntiAliasing;
				QualitySettings.pixelLightCount = ((MinecraftVideoOptions.Graphics != 0) ? 4 : 0);
				QualitySettings.softParticles = MinecraftVideoOptions.Graphics != 0;
				QualitySettings.shadows = (MinecraftVideoOptions.Shadows ? ((MinecraftVideoOptions.Graphics == 0) ? ShadowQuality.HardOnly : ShadowQuality.All) : ShadowQuality.Disable);
				QualitySettings.shadowDistance = Mathf.Min(160f, (float)(MinecraftVideoOptions.RenderDistance * 16) * 2.5f);
			}
			if (num3)
			{
				ApplyScene();
			}
			RefreshActors();
		}
		if (Time.unscaledTime < nextCull)
		{
			return;
		}
		nextCull = Time.unscaledTime + 0.2f;
		MinecraftIntegrationManager minecraftIntegrationManager = MinecraftIntegrationManager.Instance;
		Camera camera = ((minecraftIntegrationManager != null && minecraftIntegrationManager.isMinecraftMode) ? minecraftIntegrationManager.minecraftCamera : null);
		foreach (ActorView actor in actors)
		{
			bool forceRenderingOff = false;
			if (camera != null && actor.actor != null)
			{
				Bounds hitBounds = actor.actor.HitBounds;
				float num4 = (hitBounds.size.x + hitBounds.size.y + hitBounds.size.z) / 3f;
				if (float.IsNaN(num4) || float.IsInfinity(num4))
				{
					num4 = 2.5f;
				}
				float num5 = Mathf.Max(0.25f, num4) * 64f * MinecraftVideoOptions.EntityDistance;
				forceRenderingOff = (hitBounds.center - camera.transform.position).sqrMagnitude > num5 * num5;
			}
			foreach (Renderer renderer in actor.renderers)
			{
				if (renderer != null)
				{
					renderer.forceRenderingOff = forceRenderingOff;
				}
			}
		}
	}

	private void ApplyScene()
	{
		MinecraftCamera[] array = Object.FindObjectsOfType<MinecraftCamera>(includeInactive: true);
		foreach (MinecraftCamera minecraftCamera in array)
		{
			Camera component = minecraftCamera.GetComponent<Camera>();
			if (!(component == null))
			{
				component.farClipPlane = Mathf.Max(component.nearClipPlane + 1f, (float)(MinecraftVideoOptions.RenderDistance * 16) * 2.5f);
				component.allowMSAA = MinecraftVideoOptions.AntiAliasing > 0;
				minecraftCamera.viewBobbing = MinecraftVideoOptions.ViewBobbing;
				MinecraftBrightnessView minecraftBrightnessView = minecraftCamera.GetComponent<MinecraftBrightnessView>();
				if (minecraftBrightnessView == null)
				{
					minecraftBrightnessView = minecraftCamera.gameObject.AddComponent<MinecraftBrightnessView>();
				}
				minecraftBrightnessView.enabled = !Mathf.Approximately(MinecraftVideoOptions.Brightness, 0.5f);
			}
		}
		MinecraftPlayerStats[] array2 = Object.FindObjectsOfType<MinecraftPlayerStats>(includeInactive: true);
		foreach (MinecraftPlayerStats minecraftPlayerStats in array2)
		{
			if (!(minecraftPlayerStats.minecraftCanvas == null))
			{
				CanvasScaler canvasScaler = minecraftPlayerStats.minecraftCanvas.GetComponent<CanvasScaler>();
				if (canvasScaler == null)
				{
					canvasScaler = minecraftPlayerStats.minecraftCanvas.gameObject.AddComponent<CanvasScaler>();
				}
				canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
				canvasScaler.scaleFactor = (float)MinecraftVideoOptions.GetGuiScale(Screen.width, Screen.height) / 4f;
			}
		}
	}

	private void RefreshActors()
	{
		currentActors.Clear();
		IReadOnlyList<MinecraftNpcHealth> all = MinecraftNpcHealth.All;
		for (int i = 0; i < all.Count; i++)
		{
			MinecraftNpcHealth minecraftNpcHealth = all[i];
			if (minecraftNpcHealth == null)
			{
				continue;
			}
			currentActors.Add(minecraftNpcHealth);
			if (!actorViews.TryGetValue(minecraftNpcHealth, out var value))
			{
				value = new ActorView
				{
					actor = minecraftNpcHealth
				};
				actorViews.Add(minecraftNpcHealth, value);
				actors.Add(value);
			}
			foreach (Renderer renderer in value.renderers)
			{
				if (renderer != null)
				{
					renderer.forceRenderingOff = false;
				}
			}
			minecraftNpcHealth.GetComponentsInChildren(includeInactive: true, value.renderers);
		}
		for (int num = actors.Count - 1; num >= 0; num--)
		{
			ActorView actorView = actors[num];
			if (!(actorView.actor != null) || !currentActors.Contains(actorView.actor))
			{
				foreach (Renderer renderer2 in actorView.renderers)
				{
					if (renderer2 != null)
					{
						renderer2.forceRenderingOff = false;
					}
				}
				actorViews.Remove(actorView.actor);
				actors.RemoveAt(num);
			}
		}
	}

	private void OnApplicationQuit()
	{
		MinecraftVideoOptions.Save();
	}

	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= SceneLoaded;
		foreach (ActorView actor in actors)
		{
			foreach (Renderer renderer in actor.renderers)
			{
				if (renderer != null)
				{
					renderer.forceRenderingOff = false;
				}
			}
		}
		if (instance == this)
		{
			instance = null;
		}
	}
}
