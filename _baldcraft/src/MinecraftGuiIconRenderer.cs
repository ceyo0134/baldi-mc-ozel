using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class MinecraftGuiIconRenderer
{
	private sealed class Entry
	{
		public RenderTexture texture;

		public LinkedListNode<string> node;

		public int frame;

		public long bytes;
	}

	private static readonly Dictionary<string, Entry> cache = new Dictionary<string, Entry>();

	private static readonly LinkedList<string> recent = new LinkedList<string>();

	private static readonly Dictionary<int, RenderTexture> targets = new Dictionary<int, RenderTexture>();

	private static CommandBuffer commands;

	private static Material straightAlpha;

	private static long bytes;

	private const long Budget = 67108864L;

	public static int Resolution => Mathf.Clamp(Mathf.NextPowerOfTwo(16 * MinecraftDeathScreen.GuiScale(Screen.width, Screen.height)), 64, 256);

	public static long CachedBytes => bytes;

	public static int CachedCount => cache.Count;

	public static int DrawCount { get; private set; }

	public static int ResourceBuildCount { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetSession()
	{
		commands?.Release();
		commands = null;
		foreach (Entry value in cache.Values)
		{
			if (value.texture != null)
			{
				value.texture.Release();
				UnityEngine.Object.Destroy(value.texture);
			}
		}
		foreach (RenderTexture value2 in targets.Values)
		{
			if (value2 != null)
			{
				value2.Release();
				UnityEngine.Object.Destroy(value2);
			}
		}
		if (straightAlpha != null)
		{
			UnityEngine.Object.Destroy(straightAlpha);
		}
		straightAlpha = null;
		cache.Clear();
		recent.Clear();
		targets.Clear();
		bytes = 0L;
		DrawCount = (ResourceBuildCount = 0);
	}

	public static void Touch(string key)
	{
		if (cache.TryGetValue(key, out var value))
		{
			value.frame = Time.frameCount;
			recent.Remove(value.node);
			recent.AddFirst(value.node);
		}
	}

	public static bool TryGet(string key, out Texture icon, int pixels = 0)
	{
		icon = null;
		if (!cache.TryGetValue(key, out var value) || value.texture == null || !value.texture.IsCreated())
		{
			return false;
		}
		Touch(key);
		icon = value.texture;
		return value.texture.width >= ((pixels > 0) ? pixels : Resolution);
	}

	private static void Ensure()
	{
		if (commands == null)
		{
			ResourceBuildCount++;
			commands = new CommandBuffer
			{
				name = "Minecraft inventory icon draw"
			};
			straightAlpha = new Material(Resources.Load<Shader>("MinecraftIconStraightAlpha"))
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
	}

	public static Texture Render(string key, Mesh mesh, Material[] materials, Matrix4x4 pose, bool javaView = true, int pixels = 0)
	{
		pixels = ((pixels > 0) ? Mathf.Clamp(Mathf.NextPowerOfTwo(pixels), 64, 256) : Resolution);
		if (TryGet(key, out var icon, pixels))
		{
			return icon;
		}
		if (mesh == null || materials == null || materials.Length == 0)
		{
			return null;
		}
		Ensure();
		if (!targets.TryGetValue(pixels, out var value) || value == null)
		{
			value = new RenderTexture(pixels, pixels, 16, RenderTextureFormat.ARGB32)
			{
				name = "Minecraft icon scratch " + pixels,
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp,
				hideFlags = HideFlags.HideAndDontSave
			};
			value.Create();
			targets[pixels] = value;
		}
		if (!value.IsCreated())
		{
			value.Create();
		}
		RenderTexture renderTexture = new RenderTexture(pixels, pixels, 0, RenderTextureFormat.ARGB32)
		{
			name = "Minecraft GUI " + key,
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp,
			hideFlags = HideFlags.HideAndDontSave
		};
		renderTexture.Create();
		commands.Clear();
		commands.SetRenderTarget(value);
		commands.ClearRenderTarget(clearDepth: true, clearColor: true, Color.clear);
		Matrix4x4 view = (javaView ? Matrix4x4.Translate(new Vector3(0f, 0f, -3f)) : (Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * Matrix4x4.Translate(new Vector3(0f, 0f, 3f))));
		commands.SetViewProjectionMatrices(view, Matrix4x4.Ortho(-0.5f, 0.5f, -0.5f, 0.5f, 0.01f, 10f));
		commands.SetInvertCulling(javaView);
		for (int i = 0; i < Math.Min(mesh.subMeshCount, materials.Length); i++)
		{
			if (materials[i] != null)
			{
				commands.DrawMesh(mesh, pose, materials[i], i, 0);
			}
		}
		commands.SetInvertCulling(GL.invertCulling);
		commands.Blit(value, renderTexture, straightAlpha);
		commands.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		RenderTexture active = RenderTexture.active;
		try
		{
			Graphics.ExecuteCommandBuffer(commands);
			DrawCount++;
		}
		catch
		{
			renderTexture.Release();
			UnityEngine.Object.Destroy(renderTexture);
			throw;
		}
		finally
		{
			RenderTexture.active = active;
			commands.Clear();
		}
		Remove(key);
		LinkedListNode<string> node = recent.AddFirst(key);
		long num = (long)pixels * (long)pixels * 4;
		cache[key] = new Entry
		{
			texture = renderTexture,
			node = node,
			frame = Time.frameCount,
			bytes = num
		};
		bytes += num;
		Trim();
		return renderTexture;
	}

	private static void Trim()
	{
		LinkedListNode<string> linkedListNode = recent.Last;
		while (bytes > 67108864 && linkedListNode != null)
		{
			LinkedListNode<string> previous = linkedListNode.Previous;
			if (Time.frameCount - cache[linkedListNode.Value].frame > 3)
			{
				Remove(linkedListNode.Value);
			}
			linkedListNode = previous;
		}
	}

	private static void Remove(string key)
	{
		if (cache.TryGetValue(key, out var value))
		{
			recent.Remove(value.node);
			cache.Remove(key);
			bytes -= value.bytes;
			if (value.texture != null)
			{
				UnityEngine.Object.Destroy(value.texture);
			}
		}
	}

	public static void Invalidate(string appearance)
	{
		foreach (string item in new List<string>(cache.Keys))
		{
			if (item == "block|" + appearance || item.StartsWith("block|" + appearance + ":", StringComparison.Ordinal) || item.StartsWith("block|" + appearance + "|", StringComparison.Ordinal))
			{
				Remove(item);
			}
		}
	}
}
