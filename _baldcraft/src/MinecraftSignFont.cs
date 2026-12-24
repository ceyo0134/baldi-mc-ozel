using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal static class MinecraftSignFont
{
	[Serializable]
	private sealed class FontData
	{
		public Provider[] providers;
	}

	[Serializable]
	private sealed class Provider
	{
		public string texture;

		public string chars;

		public int columns;

		public int rows;

		public int height;

		public int ascent;

		public float width;

		public int[] advances;

		[NonSerialized]
		public Texture2D image;

		[NonSerialized]
		public Material material;
	}

	private struct Glyph
	{
		public Provider provider;

		public int index;
	}

	public sealed class Result
	{
		public Mesh mesh;

		public Material material;
	}

	private sealed class Batch
	{
		public Material material;

		public List<Vector3> vertices = new List<Vector3>();

		public List<Vector2> uv = new List<Vector2>();

		public List<Color> colors = new List<Color>();

		public List<int> indices = new List<int>();
	}

	private static readonly Dictionary<char, Glyph> glyphs = new Dictionary<char, Glyph>();

	private static bool loaded;

	private static void Load()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		TextAsset textAsset = Resources.Load<TextAsset>("MinecraftUI/font");
		if (textAsset == null)
		{
			return;
		}
		Provider[] providers = JsonUtility.FromJson<FontData>(textAsset.text).providers;
		foreach (Provider provider in providers)
		{
			provider.image = Resources.Load<Texture2D>("MinecraftUI/" + provider.texture);
			if (provider.image != null)
			{
				provider.image.filterMode = FilterMode.Point;
				provider.material = new Material(Resources.Load<Shader>("MinecraftBlock"))
				{
					name = "Minecraft sign font " + provider.texture,
					mainTexture = provider.image
				};
			}
			for (int j = 0; j < provider.chars.Length; j++)
			{
				if (provider.chars[j] != 0 && provider.chars[j] != '\uffff' && !glyphs.ContainsKey(provider.chars[j]))
				{
					glyphs[provider.chars[j]] = new Glyph
					{
						provider = provider,
						index = j
					};
				}
			}
		}
	}

	public static List<Result> Build(MinecraftSigns.FaceText text, int lineHeight, int maxWidth, Matrix4x4 matrix)
	{
		Load();
		Dictionary<Material, Batch> dictionary = new Dictionary<Material, Batch>();
		for (int i = 0; i < 4; i++)
		{
			string text2 = text.lines[i];
			while (text2.Length > 0 && MinecraftGuiFont.Width(text2) > (float)maxWidth)
			{
				text2 = text2.Substring(0, text2.Length - 1);
			}
			float num = (0f - MinecraftGuiFont.Width(text2)) / 2f;
			float num2 = i * lineHeight - 2 * lineHeight;
			string text3 = text2;
			foreach (char c in text3)
			{
				if (!glyphs.TryGetValue(c, out var value))
				{
					glyphs.TryGetValue('?', out value);
				}
				Provider provider = value.provider;
				if (c != ' ' && provider != null && provider.image != null)
				{
					if (!dictionary.TryGetValue(provider.material, out var value2))
					{
						value2 = new Batch
						{
							material = provider.material
						};
						dictionary.Add(provider.material, value2);
					}
					if (text.glowing)
					{
						for (int k = -1; k <= 1; k++)
						{
							for (int l = -1; l <= 1; l++)
							{
								if (k != 0 || l != 0)
								{
									Quad(value2, provider, value.index, num + (float)k, num2 + 7f - (float)provider.ascent + (float)l, -0.01f, MinecraftSigns.TextColor(text, outline: true), matrix);
								}
							}
						}
					}
					Quad(value2, provider, value.index, num, num2 + 7f - (float)provider.ascent, 0f, MinecraftSigns.TextColor(text), matrix);
				}
				num += (float)((c == ' ') ? 4 : ((provider != null) ? provider.advances[value.index] : 6));
			}
		}
		List<Result> list = new List<Result>();
		foreach (Batch value3 in dictionary.Values)
		{
			Mesh mesh = new Mesh
			{
				name = "Minecraft sign text"
			};
			if (value3.vertices.Count > 65535)
			{
				mesh.indexFormat = IndexFormat.UInt32;
			}
			mesh.SetVertices(value3.vertices);
			mesh.SetUVs(0, value3.uv);
			mesh.SetColors(value3.colors);
			mesh.SetTriangles(value3.indices, 0);
			mesh.RecalculateBounds();
			list.Add(new Result
			{
				mesh = mesh,
				material = value3.material
			});
		}
		return list;
	}

	private static void Quad(Batch batch, Provider p, int glyph, float x, float y, float z, Color color, Matrix4x4 matrix)
	{
		int count = batch.vertices.Count;
		float num = (float)(glyph % p.columns) / (float)p.columns;
		float num2 = 1f - (float)(glyph / p.columns + 1) / (float)p.rows;
		float num3 = 1f / (float)p.columns;
		float num4 = 1f / (float)p.rows;
		batch.vertices.Add(matrix.MultiplyPoint3x4(new Vector3(x, y, z)));
		batch.vertices.Add(matrix.MultiplyPoint3x4(new Vector3(x, y + (float)p.height, z)));
		batch.vertices.Add(matrix.MultiplyPoint3x4(new Vector3(x + p.width, y + (float)p.height, z)));
		batch.vertices.Add(matrix.MultiplyPoint3x4(new Vector3(x + p.width, y, z)));
		batch.uv.Add(new Vector2(num, num2 + num4));
		batch.uv.Add(new Vector2(num, num2));
		batch.uv.Add(new Vector2(num + num3, num2));
		batch.uv.Add(new Vector2(num + num3, num2 + num4));
		for (int i = 0; i < 4; i++)
		{
			batch.colors.Add(color);
		}
		batch.indices.AddRange(new int[6]
		{
			count,
			count + 2,
			count + 1,
			count,
			count + 3,
			count + 2
		});
	}
}
