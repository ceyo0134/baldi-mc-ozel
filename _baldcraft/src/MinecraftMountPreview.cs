using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftMountPreview : IDisposable
{
	private sealed class Link
	{
		public Transform source;

		public Transform copy;

		public MeshRenderer renderer;

		public MeshRenderer clone;

		public MeshFilter filter;

		public MeshFilter target;
	}

	private readonly List<Link> links = new List<Link>();

	private GameObject root;

	private Transform model;

	private Transform source;

	private Camera camera;

	private RenderTexture texture;

	private float nextRender;

	private Vector2 previousLook;

	private int childCount;

	private MaterialPropertyBlock properties;

	public Texture Render(MinecraftEntityWorld.Actor actor, Vector2 look)
	{
		if (actor?.pose == null)
		{
			return null;
		}
		Transform transform = actor.pose.transform;
		if (root == null || source != transform || childCount != transform.GetComponentsInChildren<Transform>(includeInactive: true).Length)
		{
			Build(transform);
		}
		if (Time.unscaledTime < nextRender && (look - previousLook).sqrMagnitude < 0.01f)
		{
			return texture;
		}
		previousLook = look;
		nextRender = Time.unscaledTime + 1f / 30f;
		foreach (Link link in links)
		{
			if (link.source == null)
			{
				link.copy.gameObject.SetActive(value: false);
				continue;
			}
			link.copy.localPosition = link.source.localPosition;
			link.copy.localRotation = link.source.localRotation;
			link.copy.localScale = link.source.localScale;
			link.copy.gameObject.SetActive(link.source == source || link.source.gameObject.activeSelf);
			if (!(link.renderer == null) && !(link.clone == null))
			{
				link.clone.enabled = link.renderer.enabled;
				link.target.sharedMesh = link.filter.sharedMesh;
				link.clone.sharedMaterials = link.renderer.sharedMaterials;
				link.renderer.GetPropertyBlock(properties);
				link.clone.SetPropertyBlock(properties);
			}
		}
		model.localPosition = Vector3.zero;
		model.localRotation = Quaternion.Euler((0f - Mathf.Atan(look.y / 40f)) * 20f, 180f - Mathf.Atan(look.x / 40f) * 20f, 0f);
		float num = 2.5f;
		camera.orthographicSize = 1.5294118f * num;
		camera.transform.localPosition = new Vector3(0f, actor.definition.height * num * 0.5f, -5f * num);
		camera.farClipPlane = 12f * num;
		camera.Render();
		return texture;
	}

	private void Build(Transform pose)
	{
		Dispose();
		source = pose;
		root = new GameObject("Minecraft mount inventory preview")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		root.transform.position = Vector3.one * 22000f;
		properties = new MaterialPropertyBlock();
		model = Clone(pose, root.transform);
		childCount = pose.GetComponentsInChildren<Transform>(includeInactive: true).Length;
		GameObject gameObject = new GameObject("Mount preview camera")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		camera = gameObject.AddComponent<Camera>();
		camera.enabled = false;
		camera.orthographic = true;
		camera.nearClipPlane = 0.01f;
		camera.cullingMask = int.MinValue;
		camera.clearFlags = CameraClearFlags.Color;
		camera.backgroundColor = Color.clear;
		texture = new RenderTexture(208, 208, 24, RenderTextureFormat.ARGB32)
		{
			name = "Minecraft horse inventory model",
			filterMode = FilterMode.Point
		};
		camera.targetTexture = texture;
	}

	private Transform Clone(Transform original, Transform parent)
	{
		GameObject gameObject = new GameObject(original.name)
		{
			hideFlags = HideFlags.HideAndDontSave,
			layer = 31
		};
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		Link link = new Link
		{
			source = original,
			copy = gameObject.transform
		};
		links.Add(link);
		link.filter = original.GetComponent<MeshFilter>();
		link.renderer = original.GetComponent<MeshRenderer>();
		if (link.filter != null && link.renderer != null)
		{
			link.target = gameObject.AddComponent<MeshFilter>();
			link.clone = gameObject.AddComponent<MeshRenderer>();
			link.clone.shadowCastingMode = ShadowCastingMode.Off;
			link.clone.receiveShadows = false;
		}
		foreach (Transform item in original)
		{
			Clone(item, gameObject.transform);
		}
		return gameObject.transform;
	}

	public void Dispose()
	{
		if (camera != null)
		{
			camera.targetTexture = null;
		}
		if (texture != null)
		{
			texture.Release();
			UnityEngine.Object.DestroyImmediate(texture);
		}
		if (root != null)
		{
			UnityEngine.Object.DestroyImmediate(root);
		}
		root = null;
		texture = null;
		camera = null;
		source = null;
		links.Clear();
		nextRender = 0f;
	}
}
