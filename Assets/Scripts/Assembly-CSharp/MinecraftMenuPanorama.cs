using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[ExecuteAlways]
public sealed class MinecraftMenuPanorama : MonoBehaviour
{
	public bool Blurred;

	[SerializeField]
	private RawImage image;

	private Cubemap cube;

	private Material material;

	private RenderTexture target;

	private double previousTime = -1.0;

	private double nextFrame;

	private float spin;

	private int renderedWidth;

	private int renderedHeight;

	public void Initialize(RawImage destination)
	{
		image = destination;
		if (image != null)
		{
			image.raycastTarget = false;
			image.color = Color.white;
		}
		Present(force: true);
	}

	private void OnEnable()
	{
		previousTime = -1.0;
		nextFrame = 0.0;
		if (image != null)
		{
			Present(force: true);
		}
	}

	private void Update()
	{
		if (Application.isPlaying)
		{
			Present(force: false);
		}
	}

	private bool ResourcesReady()
	{
		if (material != null && cube != null)
		{
			return true;
		}
		Shader shader = Resources.Load<Shader>("MinecraftMenu/Panorama");
		if (shader == null)
		{
			return false;
		}
		if (material == null)
		{
			material = new Material(shader)
			{
				name = "26.3 menu panorama",
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		if (cube == null)
		{
			int[] array = new int[6] { 1, 3, 5, 4, 0, 2 };
			Texture2D[] array2 = new Texture2D[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = Resources.Load<Texture2D>("MinecraftMenu/panorama_" + array[i]);
				if (array2[i] == null)
				{
					return false;
				}
			}
			for (int j = 0; j < array.Length; j++)
			{
				Texture2D texture2D = array2[j];
				if (cube == null)
				{
					cube = new Cubemap(texture2D.width, TextureFormat.RGBA32, mipChain: false)
					{
						name = "26.3 menu cubemap",
						filterMode = FilterMode.Bilinear,
						wrapMode = TextureWrapMode.Clamp,
						hideFlags = HideFlags.HideAndDontSave
					};
				}
				if ((SystemInfo.copyTextureSupport & CopyTextureSupport.DifferentTypes) != CopyTextureSupport.None)
				{
					Graphics.CopyTexture(texture2D, 0, 0, cube, j, 0);
				}
				else
				{
					CopyFaceThroughReadback(texture2D, (CubemapFace)j);
				}
			}
			if ((SystemInfo.copyTextureSupport & CopyTextureSupport.DifferentTypes) == 0)
			{
				cube.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			}
		}
		material.SetTexture("_Cube", cube);
		material.SetTexture("_Overlay", Resources.Load<Texture2D>("MinecraftMenu/panorama_overlay"));
		return true;
	}

	private void CopyFaceThroughReadback(Texture2D texture, CubemapFace face)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
		RenderTexture active = RenderTexture.active;
		Texture2D texture2D = null;
		try
		{
			Graphics.Blit(texture, temporary);
			RenderTexture.active = temporary;
			texture2D = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, mipChain: false);
			texture2D.ReadPixels(new Rect(0f, 0f, texture.width, texture.height), 0, 0, recalculateMipMaps: false);
			cube.SetPixels(texture2D.GetPixels(), face);
		}
		finally
		{
			RenderTexture.active = active;
			if (texture2D != null)
			{
				Dispose(texture2D);
			}
			RenderTexture.ReleaseTemporary(temporary);
		}
	}

	private void Present(bool force)
	{
		if ((Application.isPlaying && MinecraftStartupLoading.IsBlocking) || image == null || !image.enabled || !image.gameObject.activeInHierarchy)
		{
			return;
		}
		double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
		if (previousTime < 0.0)
		{
			previousTime = realtimeSinceStartupAsDouble;
		}
		spin = Mathf.Repeat(spin + (float)(realtimeSinceStartupAsDouble - previousTime) * 2f, 360f);
		previousTime = realtimeSinceStartupAsDouble;
		if (!force && !Application.isPlaying && realtimeSinceStartupAsDouble < nextFrame)
		{
			return;
		}
		nextFrame = realtimeSinceStartupAsDouble + 1.0 / 30.0;
		if (ResourcesReady())
		{
			int num = Mathf.Max(1, Screen.width);
			int num2 = Mathf.Max(1, Screen.height);
			if (target == null || num != renderedWidth || num2 != renderedHeight)
			{
				ReleaseTarget();
				renderedWidth = num;
				renderedHeight = num2;
				target = new RenderTexture(num, num2, 0, RenderTextureFormat.ARGB32)
				{
					name = "26.3 menu panorama image",
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					hideFlags = HideFlags.HideAndDontSave
				};
				target.Create();
				image.texture = target;
			}
			if (image.texture != target)
			{
				image.texture = target;
			}
			material.SetMatrix("_InverseView", Matrix4x4.Rotate(Quaternion.AngleAxis(190f, Vector3.right) * Quaternion.AngleAxis(0f - spin, Vector3.up)).inverse);
			material.SetFloat("_Aspect", (float)num / (float)num2);
			material.SetFloat("_TanHalfFov", Mathf.Tan(0.7417649f));
			material.SetVector("_BlurStep", Blurred ? new Vector4(2.5f / (float)num, 2.5f / (float)num2, 0f, 0f) : Vector4.zero);
			Graphics.Blit(null, target, material);
		}
	}

	private void ReleaseTarget()
	{
		if (!(target == null))
		{
			if (image != null && image.texture == target)
			{
				image.texture = null;
			}
			target.Release();
			Dispose(target);
			target = null;
		}
	}

	private static void Dispose(Object value)
	{
		if (!(value == null))
		{
			if (Application.isPlaying)
			{
				Object.Destroy(value);
			}
			else
			{
				Object.DestroyImmediate(value);
			}
		}
	}

	private void OnDisable()
	{
		ReleaseTarget();
		Dispose(material);
		material = null;
		Dispose(cube);
		cube = null;
	}

	private void OnDestroy()
	{
		OnDisable();
	}
}
