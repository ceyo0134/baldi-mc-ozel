using System;
using UnityEngine;

public sealed class MinecraftEnchantingBookPreview : IDisposable
{
	private GameObject root;

	private MinecraftEnchantingBook book;

	private Transform pivot;

	private Camera camera;

	private RenderTexture target;

	private MinecraftItemStack previous;

	private float accumulator;

	private float open;

	private float oldOpen;

	private float flip;

	private float oldFlip;

	private float flipTarget;

	private float flipSpeed;

	private float lastRender = -1f;

	public Texture Render(MinecraftItemStack item, bool shouldOpen)
	{
		if (root == null)
		{
			Build();
		}
		if (previous == null || ((!previous.IsEmpty || !item.IsEmpty) && (previous.count != item.count || !previous.CanStackWith(item))))
		{
			previous = item.Clone();
			do
			{
				flipTarget += UnityEngine.Random.Range(0, 4) - UnityEngine.Random.Range(0, 4);
			}
			while (flip <= flipTarget + 1f && flip >= flipTarget - 1f);
		}
		accumulator += Time.unscaledDeltaTime;
		while (accumulator >= 0.05f)
		{
			accumulator -= 0.05f;
			oldOpen = open;
			oldFlip = flip;
			open = Mathf.Clamp01(open + (shouldOpen ? 0.2f : (-0.2f)));
			float num = Mathf.Clamp((flipTarget - flip) * 0.4f, -0.2f, 0.2f);
			flipSpeed += (num - flipSpeed) * 0.9f;
			flip += flipSpeed;
		}
		if (Time.unscaledTime - lastRender < 1f / 30f)
		{
			return target;
		}
		lastRender = Time.unscaledTime;
		float t = accumulator / 0.05f;
		float num2 = Mathf.Lerp(oldOpen, open, t);
		pivot.localRotation = Quaternion.AngleAxis(-180f, Vector3.up) * Quaternion.AngleAxis(25f, Vector3.right);
		book.transform.localPosition = new Vector3((1f - num2) * 0.2f, (0f - (1f - num2)) * 0.1f, (0f - (1f - num2)) * 0.25f);
		book.transform.localRotation = Quaternion.AngleAxis((1f - num2) * 90f + 90f, Vector3.up) * Quaternion.AngleAxis(180f, Vector3.right);
		book.Pose(0f, Mathf.Lerp(oldFlip, flip, t), num2);
		camera.Render();
		return target;
	}

	private void Build()
	{
		root = new GameObject("Enchanting book GUI")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		root.transform.position = Vector3.one * 22000f;
		pivot = new GameObject("Book pose").transform;
		pivot.SetParent(root.transform, worldPositionStays: false);
		book = MinecraftEnchantingBook.Create(pivot, forPreview: true);
		GameObject gameObject = new GameObject("Book camera");
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		camera = gameObject.AddComponent<Camera>();
		camera.enabled = false;
		camera.orthographic = true;
		camera.orthographicSize = 0.3875f;
		camera.nearClipPlane = 0.01f;
		camera.farClipPlane = 8f;
		camera.cullingMask = int.MinValue;
		camera.clearFlags = CameraClearFlags.Color;
		camera.backgroundColor = Color.clear;
		camera.transform.localPosition = new Vector3(0f, 0.0375f, 3f);
		camera.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		target = new RenderTexture(152, 124, 16, RenderTextureFormat.ARGB32)
		{
			name = "Enchanting book",
			filterMode = FilterMode.Point
		};
		camera.targetTexture = target;
	}

	public void Dispose()
	{
		if (camera != null)
		{
			camera.targetTexture = null;
		}
		if (target != null)
		{
			target.Release();
			UnityEngine.Object.DestroyImmediate(target);
		}
		if (root != null)
		{
			UnityEngine.Object.DestroyImmediate(root);
		}
		root = null;
		target = null;
		previous = null;
	}
}
