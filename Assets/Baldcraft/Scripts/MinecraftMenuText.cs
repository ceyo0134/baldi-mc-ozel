using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class MinecraftMenuText : MaskableGraphic
{
	private struct TextState
	{
		public Color color;

		public bool bold;

		public bool italic;
	}

	[SerializeField]
	[TextArea]
	private string content = "";

	[SerializeField]
	private TextAnchor textAlignment = TextAnchor.MiddleCenter;

	[SerializeField]
	private bool drawShadow = true;

	[SerializeField]
	private float textScale = 1f;

	[SerializeField]
	private bool scrollOverflow;

	[SerializeField]
	private bool pixelAligned = true;

	private readonly Dictionary<Texture2D, MinecraftMenuGlyphLayer> layers = new Dictionary<Texture2D, MinecraftMenuGlyphLayer>();

	private readonly Dictionary<Texture2D, List<UIVertex>> vertices = new Dictionary<Texture2D, List<UIVertex>>();

	private bool pending = true;

	private bool hasOverflow;

	private Vector2 lastPivot;

	public string Text
	{
		get
		{
			return content;
		}
		set
		{
			SetText(value);
		}
	}

	public string text
	{
		get
		{
			return content;
		}
		set
		{
			SetText(value);
		}
	}

	public TextAnchor Alignment
	{
		get
		{
			return textAlignment;
		}
		set
		{
			if (textAlignment != value)
			{
				textAlignment = value;
				Invalidate();
			}
		}
	}

	public bool Shadow
	{
		get
		{
			return drawShadow;
		}
		set
		{
			if (drawShadow != value)
			{
				drawShadow = value;
				Invalidate();
			}
		}
	}

	public float Scale
	{
		get
		{
			return textScale;
		}
		set
		{
			if (!Mathf.Approximately(textScale, value))
			{
				textScale = Mathf.Max(0.01f, value);
				Invalidate();
			}
		}
	}

	public bool ScrollOverflow
	{
		get
		{
			return scrollOverflow;
		}
		set
		{
			if (scrollOverflow != value)
			{
				scrollOverflow = value;
				Invalidate();
			}
		}
	}

	public bool PixelAligned
	{
		get
		{
			return pixelAligned;
		}
		set
		{
			if (pixelAligned != value)
			{
				pixelAligned = value;
				Invalidate();
			}
		}
	}

	public void SetText(string value)
	{
		value = value ?? "";
		if (!(content == value))
		{
			content = value;
			Invalidate();
		}
	}

	public void SetColor(Color value)
	{
		color = value;
		Invalidate();
	}

	public void Refresh()
	{
		if (base.isActiveAndEnabled)
		{
			pending = false;
			Build();
		}
	}

	private void Invalidate()
	{
		pending = true;
		SetVerticesDirty();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		raycastTarget = false;
		Invalidate();
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		Invalidate();
	}

	protected override void OnDidApplyAnimationProperties()
	{
		base.OnDidApplyAnimationProperties();
		Invalidate();
	}

	public override void SetVerticesDirty()
	{
		base.SetVerticesDirty();
		pending = true;
	}

	private void LateUpdate()
	{
		if (lastPivot != base.rectTransform.pivot)
		{
			pending = true;
		}
		if (pending || (scrollOverflow && hasOverflow))
		{
			Refresh();
		}
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
	}

	private void Build()
	{
		lastPivot = base.rectTransform.pivot;
		foreach (List<UIVertex> value2 in vertices.Values)
		{
			value2.Clear();
		}
		hasOverflow = false;
		string[] array = (content ?? "").Replace("\r", "").Split('\n');
		float num = (float)array.Length * 9f * textScale;
		Rect rect = (pixelAligned ? GetPixelAdjustedRect() : base.rectTransform.rect);
		int num2 = (int)textAlignment / 3;
		int num3 = (int)textAlignment % 3;
		float num4 = rect.yMax - num2 switch
		{
			1 => Mathf.Floor((rect.height - num) / 2f), 
			0 => 0f, 
			_ => rect.height - num, 
		};
		if (num2 == 1)
		{
			num4 -= textScale;
		}
		TextState textState = default(TextState);
		textState.color = color;
		TextState state = textState;
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			float num5 = MinecraftGuiFont.Width(text, textScale);
			float num6 = rect.xMin + num3 switch
			{
				1 => Mathf.Floor((rect.width - num5) / 2f), 
				0 => 0f, 
				_ => rect.width - num5, 
			};
			if (scrollOverflow && num5 > rect.width)
			{
				hasOverflow = true;
				double num7 = num5 - rect.width;
				double num8 = Math.Max(num7 * 0.5, 3.0);
				double num9 = Math.Sin(Math.PI / 2.0 * Math.Cos(Math.PI * 2.0 * Time.unscaledTimeAsDouble / num8)) * 0.5 + 0.5;
				num6 = rect.xMin - (float)(int)(num9 * num7);
			}
			float num10 = num4 - (float)i * 9f * textScale;
			for (int j = 0; j < text.Length; j++)
			{
				char c = text[j];
				if (ReadFormat(text, ref j, ref state))
				{
					continue;
				}
				MinecraftGuiFont.BitmapGlyph bitmapGlyph = MinecraftGuiFont.GetBitmapGlyph(c);
				float num11 = (bitmapGlyph.advance + (float)(state.bold ? 1 : 0)) * textScale;
				if (c != ' ' && bitmapGlyph.texture != null)
				{
					float num12 = num10 - (7f - bitmapGlyph.ascent) * textScale;
					float width = bitmapGlyph.width * textScale;
					float height = bitmapGlyph.height * textScale;
					if (drawShadow)
					{
						Color tint = new Color(state.color.r * 0.25f, state.color.g * 0.25f, state.color.b * 0.25f, state.color.a);
						AddGlyph(bitmapGlyph, num6 + textScale, num12 - textScale, width, height, tint, state.italic);
						if (state.bold)
						{
							AddGlyph(bitmapGlyph, num6 + 2f * textScale, num12 - textScale, width, height, tint, state.italic);
						}
					}
					AddGlyph(bitmapGlyph, num6, num12, width, height, state.color, state.italic);
					if (state.bold)
					{
						AddGlyph(bitmapGlyph, num6 + textScale, num12, width, height, state.color, state.italic);
					}
				}
				num6 += num11;
			}
		}
		foreach (KeyValuePair<Texture2D, List<UIVertex>> vertex in vertices)
		{
			Vector2 offsetMin;
			if (!layers.TryGetValue(vertex.Key, out var value) || value == null)
			{
				GameObject obj = new GameObject("Bitmap font atlas", typeof(RectTransform), typeof(CanvasRenderer), typeof(MinecraftMenuGlyphLayer));
				RectTransform obj2 = (RectTransform)obj.transform;
				obj2.SetParent(base.transform, worldPositionStays: false);
				obj2.anchorMin = Vector2.zero;
				obj2.anchorMax = Vector2.one;
				offsetMin = (obj2.offsetMax = Vector2.zero);
				obj2.offsetMin = offsetMin;
				obj2.pivot = base.rectTransform.pivot;
				value = obj.GetComponent<MinecraftMenuGlyphLayer>();
				value.raycastTarget = false;
				value.maskable = base.maskable;
				layers[vertex.Key] = value;
			}
			RectTransform obj3 = value.rectTransform;
			obj3.pivot = base.rectTransform.pivot;
			offsetMin = (obj3.offsetMax = Vector2.zero);
			obj3.offsetMin = offsetMin;
			value.SetGlyphs(vertex.Key, vertex.Value);
		}
	}

	private void AddGlyph(MinecraftGuiFont.BitmapGlyph glyph, float x, float top, float width, float height, Color tint, bool italic)
	{
		if (!vertices.TryGetValue(glyph.texture, out var value))
		{
			value = new List<UIVertex>();
			vertices[glyph.texture] = value;
		}
		float num = (italic ? (height * 0.125f) : 0f);
		Rect uv = glyph.uv;
		AddVertex(value, x - num, top - height, uv.xMin, uv.yMin, tint);
		AddVertex(value, x + width - num, top - height, uv.xMax, uv.yMin, tint);
		AddVertex(value, x + width + num, top, uv.xMax, uv.yMax, tint);
		AddVertex(value, x + num, top, uv.xMin, uv.yMax, tint);
	}

	private static void AddVertex(List<UIVertex> list, float x, float y, float u, float v, Color tint)
	{
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = new Vector3(x, y);
		simpleVert.uv0 = new Vector2(u, v);
		simpleVert.color = tint;
		list.Add(simpleVert);
	}

	private bool ReadFormat(string value, ref int index, ref TextState state)
	{
		if (value[index] != '§' || index + 1 >= value.Length)
		{
			return false;
		}
		char c = char.ToLowerInvariant(value[++index]);
		if (c == '#' && index + 6 < value.Length && ColorUtility.TryParseHtmlString("#" + value.Substring(index + 1, 6), out var color))
		{
			state = new TextState
			{
				color = new Color(color.r, color.g, color.b, this.color.a)
			};
			index += 6;
		}
		else if (c == 'r')
		{
			state = new TextState
			{
				color = this.color
			};
		}
		else if ("0123456789abcdef".IndexOf(c) >= 0)
		{
			state = new TextState
			{
				color = MinecraftGuiFont.BitmapColor(c, this.color)
			};
		}
		else
		{
			switch (c)
			{
			case 'l':
				state.bold = true;
				break;
			case 'o':
				state.italic = true;
				break;
			}
		}
		return true;
	}
}
