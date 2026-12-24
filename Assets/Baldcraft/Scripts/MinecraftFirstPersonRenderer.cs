using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(500)]
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera), typeof(MinecraftCamera))]
public sealed class MinecraftFirstPersonRenderer : MonoBehaviour
{
	private sealed class Shadows
	{
		public ShadowCastingMode casting;

		public bool receive;
	}

	public const int Layer = 30;

	private const int Mask = 1073741824;

	private MinecraftCamera view;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftPlayerStats stats;

	private Camera levelCamera;

	private Camera itemCamera;

	private RenderTexture target;

	private Material compositeMaterial;

	private Mesh screenQuad;

	private CommandBuffer composite;

	private Rect compositeViewport;

	private bool compositeAttached;

	private bool rendering;

	private bool ownsMask;

	private bool originalLayerVisible;

	private readonly HashSet<Transform> roots = new HashSet<Transform>();

	private readonly Dictionary<GameObject, int> originalLayers = new Dictionary<GameObject, int>();

	private readonly Dictionary<Renderer, Shadows> originalShadows = new Dictionary<Renderer, Shadows>();

	public static MinecraftFirstPersonRenderer Ensure(MinecraftCamera camera)
	{
		if (camera == null || !Application.isPlaying)
		{
			return null;
		}
		MinecraftFirstPersonRenderer minecraftFirstPersonRenderer = camera.GetComponent<MinecraftFirstPersonRenderer>();
		if (minecraftFirstPersonRenderer == null)
		{
			minecraftFirstPersonRenderer = camera.gameObject.AddComponent<MinecraftFirstPersonRenderer>();
		}
		minecraftFirstPersonRenderer.Initialize(camera);
		return minecraftFirstPersonRenderer;
	}

	private void Initialize(MinecraftCamera camera)
	{
		view = camera;
		if (levelCamera == null)
		{
			levelCamera = GetComponent<Camera>();
		}
		if (manager == null && view.playerBody != null)
		{
			manager = view.playerBody.GetComponent<MinecraftIntegrationManager>();
			motor = view.playerBody.GetComponent<MinecraftPlayerController>();
			stats = view.playerBody.GetComponent<MinecraftPlayerStats>();
		}
		if (!ownsMask)
		{
			originalLayerVisible = (levelCamera.cullingMask & 0x40000000) != 0;
			ownsMask = true;
		}
		levelCamera.cullingMask &= -1073741825;
		if (itemCamera == null)
		{
			GameObject gameObject = new GameObject("Minecraft first-person depth pass")
			{
				hideFlags = HideFlags.DontSave
			};
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			itemCamera = gameObject.AddComponent<Camera>();
			itemCamera.enabled = false;
		}
	}

	public void Register(Transform root)
	{
		if (root == null || !roots.Add(root))
		{
			return;
		}
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			GameObject gameObject = componentsInChildren[i].gameObject;
			if (!originalLayers.ContainsKey(gameObject))
			{
				originalLayers.Add(gameObject, gameObject.layer);
			}
			gameObject.layer = 30;
		}
		Renderer[] componentsInChildren2 = root.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren2)
		{
			if (!originalShadows.ContainsKey(renderer))
			{
				originalShadows.Add(renderer, new Shadows
				{
					casting = renderer.shadowCastingMode,
					receive = renderer.receiveShadows
				});
			}
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
		}
	}

	private void Prepare()
	{
		if (view == null)
		{
			view = GetComponent<MinecraftCamera>();
		}
		Initialize(view);
		Register(base.transform.Find("HandProjection"));
		Register(base.transform.Find("HeldItemProjection"));
		Register(base.transform.Find("Minecraft first-person fire"));
		Transform root = base.transform.Find("Totem activation");
		Register(root);
	}

	private bool ShouldCapture()
	{
		bool flag = view.currentPerspective == MinecraftCamera.CameraPerspective.FirstPerson;
		Transform transform = base.transform.Find("Totem activation");
		if (view.isActiveAndEnabled && levelCamera.isActiveAndEnabled && manager != null && manager.isMinecraftMode && motor != null && motor.isActive && (stats == null || !stats.IsDead) && (manager.GameController == null || !manager.GameController.IsLearningActive))
		{
			if (!flag || manager.isSpectator)
			{
				if (transform != null)
				{
					return transform.gameObject.activeInHierarchy;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void LateUpdate()
	{
		Prepare();
		if (!ShouldCapture())
		{
			DetachComposite();
		}
	}

	private void OnPreCull()
	{
		if (rendering)
		{
			return;
		}
		Prepare();
		if (!ShouldCapture() || !EnsureTarget())
		{
			DetachComposite();
			return;
		}
		itemCamera.CopyFrom(levelCamera);
		itemCamera.enabled = false;
		itemCamera.transform.localPosition = Vector3.zero;
		itemCamera.transform.localRotation = Quaternion.identity;
		itemCamera.clearFlags = CameraClearFlags.Color;
		itemCamera.backgroundColor = Color.clear;
		itemCamera.targetTexture = target;
		itemCamera.rect = new Rect(0f, 0f, 1f, 1f);
		itemCamera.aspect = levelCamera.aspect;
		itemCamera.cullingMask = 1073741824;
		itemCamera.nearClipPlane = 0.01f;
		itemCamera.farClipPlane = Mathf.Max(16f, motor.unitsPerBlock * 8f);
		itemCamera.ResetProjectionMatrix();
		itemCamera.useOcclusionCulling = false;
		itemCamera.renderingPath = RenderingPath.Forward;
		itemCamera.depthTextureMode = DepthTextureMode.None;
		itemCamera.allowHDR = false;
		rendering = true;
		try
		{
			itemCamera.Render();
		}
		finally
		{
			rendering = false;
		}
		MinecraftDarknessView component = GetComponent<MinecraftDarknessView>();
		compositeMaterial.SetFloat("_DarknessPulse", (component != null) ? component.Pulse : 0f);
		MinecraftBrightnessView component2 = GetComponent<MinecraftBrightnessView>();
		float num = ((component2 != null && component2.isActiveAndEnabled) ? MinecraftVideoOptions.Brightness : 0.5f);
		compositeMaterial.SetFloat("_Gamma", (num < 0.5f) ? Mathf.Lerp(1.6f, 1f, num * 2f) : Mathf.Lerp(1f, 0.5f, (num - 0.5f) * 2f));
		AttachComposite();
	}

	private bool EnsureTarget()
	{
		if (compositeMaterial == null)
		{
			Shader shader = Resources.Load<Shader>("MinecraftFirstPersonComposite");
			if (shader == null || !shader.isSupported)
			{
				return false;
			}
			compositeMaterial = new Material(shader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		int pixelWidth = levelCamera.pixelWidth;
		int pixelHeight = levelCamera.pixelHeight;
		if (pixelWidth < 1 || pixelHeight < 1)
		{
			return false;
		}
		int num = ((!levelCamera.allowMSAA) ? 1 : Mathf.Max(1, QualitySettings.antiAliasing));
		if (target != null && target.width == pixelWidth && target.height == pixelHeight && target.antiAliasing == num)
		{
			return true;
		}
		DetachComposite();
		ReleaseTarget();
		target = new RenderTexture(pixelWidth, pixelHeight, 24, RenderTextureFormat.ARGB32)
		{
			name = "Minecraft first-person color",
			antiAliasing = num,
			filterMode = FilterMode.Bilinear,
			hideFlags = HideFlags.HideAndDontSave
		};
		target.Create();
		compositeMaterial.mainTexture = target;
		return target.IsCreated();
	}

	private void AttachComposite()
	{
		Rect pixelRect = levelCamera.pixelRect;
		if (!compositeAttached || !(compositeViewport == pixelRect))
		{
			DetachComposite();
			if (screenQuad == null)
			{
				screenQuad = new Mesh
				{
					name = "Minecraft first-person composite",
					hideFlags = HideFlags.HideAndDontSave
				};
				screenQuad.vertices = new Vector3[4]
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(-1f, 1f, 0f),
					new Vector3(1f, 1f, 0f),
					new Vector3(1f, -1f, 0f)
				};
				screenQuad.uv = new Vector2[4]
				{
					Vector2.zero,
					Vector2.up,
					Vector2.one,
					Vector2.right
				};
				screenQuad.triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
				screenQuad.RecalculateBounds();
			}
			if (composite == null)
			{
				composite = new CommandBuffer
				{
					name = "Minecraft first-person after image effects"
				};
			}
			composite.Clear();
			composite.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
			composite.SetViewport(pixelRect);
			composite.DrawMesh(screenQuad, Matrix4x4.identity, compositeMaterial);
			levelCamera.AddCommandBuffer(CameraEvent.AfterImageEffects, composite);
			compositeAttached = true;
			compositeViewport = pixelRect;
		}
	}

	private void DetachComposite()
	{
		if (compositeAttached && levelCamera != null)
		{
			levelCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, composite);
		}
		compositeAttached = false;
	}

	private void ReleaseTarget()
	{
		if (itemCamera != null)
		{
			itemCamera.targetTexture = null;
		}
		if (!(target == null))
		{
			target.Release();
			Object.Destroy(target);
			target = null;
		}
	}

	private void OnDisable()
	{
		if (itemCamera != null)
		{
			itemCamera.enabled = false;
		}
		DetachComposite();
		ReleaseTarget();
		if (composite != null)
		{
			composite.Release();
			composite = null;
		}
		if (compositeMaterial != null)
		{
			Object.Destroy(compositeMaterial);
			compositeMaterial = null;
		}
		if (screenQuad != null)
		{
			Object.Destroy(screenQuad);
			screenQuad = null;
		}
		if (ownsMask && levelCamera != null)
		{
			levelCamera.cullingMask = (originalLayerVisible ? (levelCamera.cullingMask | 0x40000000) : (levelCamera.cullingMask & -1073741825));
		}
		ownsMask = false;
		foreach (KeyValuePair<GameObject, int> originalLayer in originalLayers)
		{
			if (originalLayer.Key != null)
			{
				originalLayer.Key.layer = originalLayer.Value;
			}
		}
		foreach (KeyValuePair<Renderer, Shadows> originalShadow in originalShadows)
		{
			if (originalShadow.Key != null)
			{
				originalShadow.Key.shadowCastingMode = originalShadow.Value.casting;
				originalShadow.Key.receiveShadows = originalShadow.Value.receive;
			}
		}
		originalLayers.Clear();
		originalShadows.Clear();
		roots.Clear();
	}

	private void OnDestroy()
	{
		OnDisable();
		if (itemCamera != null)
		{
			Object.Destroy(itemCamera.gameObject);
		}
	}
}
