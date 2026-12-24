using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class MinecraftMenuWidgets
{
	private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

	public static Action PlayClick;

	public static RectTransform Rect(Transform parent, string name, Rect bounds)
	{
		RectTransform obj = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
		obj.SetParent(parent, worldPositionStays: false);
		Vector2 anchorMin = (obj.anchorMax = new Vector2(0f, 1f));
		obj.anchorMin = anchorMin;
		obj.pivot = new Vector2(0f, 1f);
		obj.anchoredPosition = new Vector2(bounds.x, 0f - bounds.y);
		obj.sizeDelta = new Vector2(bounds.width, bounds.height);
		return obj;
	}

	public static MinecraftMenuText Label(Transform parent, string name, Rect bounds, string text, TextAnchor alignment = TextAnchor.MiddleCenter, Color? color = null, bool shadow = true)
	{
		MinecraftMenuText minecraftMenuText = Rect(parent, name, bounds).gameObject.AddComponent<MinecraftMenuText>();
		minecraftMenuText.Alignment = alignment;
		minecraftMenuText.Shadow = shadow;
		minecraftMenuText.SetColor(color ?? Color.white);
		minecraftMenuText.SetText(text);
		minecraftMenuText.raycastTarget = false;
		minecraftMenuText.Refresh();
		return minecraftMenuText;
	}

	private static Sprite Sprite(string name, int border = 3)
	{
		string key = name + "/" + border;
		if (sprites.TryGetValue(key, out var value))
		{
			return value;
		}
		Texture2D texture2D = Resources.Load<Texture2D>("MinecraftMenu/" + name);
		if (texture2D == null)
		{
			texture2D = Resources.Load<Texture2D>("MinecraftUI/" + name switch
			{
				"button_disabled" => "death_button_disabled", 
				"button_highlighted" => "death_button_highlighted", 
				"button" => "death_button", 
				_ => name, 
			});
		}
		if (texture2D == null)
		{
			return null;
		}
		texture2D.filterMode = FilterMode.Point;
		texture2D.wrapMode = TextureWrapMode.Clamp;
		int num = Mathf.Min(border, Mathf.Min(texture2D.width, texture2D.height) / 2);
		Vector4 border2 = new Vector4(num, num, num, num);
		if (border > 0 && name.StartsWith("slider_handle", StringComparison.Ordinal))
		{
			border2 = new Vector4(2f, 3f, 2f, 2f);
		}
		else if (border > 0 && name.StartsWith("slider", StringComparison.Ordinal))
		{
			border2 = Vector4.one;
		}
		value = UnityEngine.Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, border2);
		value.name = "Minecraft menu " + name;
		sprites[key] = value;
		return value;
	}

	public static Image Image(Transform parent, string name, Rect bounds, string resource, Color? color = null)
	{
		Image image = Rect(parent, name, bounds).gameObject.AddComponent<Image>();
		image.sprite = Sprite(resource, 0);
		image.color = color ?? Color.white;
		image.raycastTarget = false;
		return image;
	}

	private static Image Background(RectTransform root, string spriteName)
	{
		Image image = root.gameObject.AddComponent<Image>();
		image.sprite = Sprite(spriteName);
		image.type = UnityEngine.UI.Image.Type.Tiled;
		image.raycastTarget = true;
		return image;
	}

	public static Button Button(Transform parent, string name, Rect bounds, string text, UnityAction click, bool enabled = true)
	{
		RectTransform rectTransform = Rect(parent, name, bounds);
		Image targetGraphic = Background(rectTransform, "button");
		Button button = rectTransform.gameObject.AddComponent<Button>();
		button.targetGraphic = targetGraphic;
		button.transition = Selectable.Transition.SpriteSwap;
		button.spriteState = new SpriteState
		{
			highlightedSprite = Sprite("button_highlighted"),
			selectedSprite = Sprite("button_highlighted"),
			pressedSprite = Sprite("button_highlighted"),
			disabledSprite = Sprite("button_disabled")
		};
		MinecraftMenuText minecraftMenuText = Label(rectTransform, "Label", new Rect(2f, 0f, bounds.width - 4f, bounds.height), text);
		minecraftMenuText.ScrollOverflow = true;
		minecraftMenuText.gameObject.AddComponent<RectMask2D>();
		button.interactable = enabled;
		rectTransform.gameObject.AddComponent<MinecraftMenuSelectableVisual>().Initialize(button, minecraftMenuText, null, null, null);
		button.onClick.AddListener(delegate
		{
			PlayClick?.Invoke();
			click?.Invoke();
		});
		return button;
	}

	public static MinecraftMenuText ButtonLabel(Button button)
	{
		return button.GetComponentInChildren<MinecraftMenuText>(includeInactive: true);
	}

	public static MinecraftMenuSlider Slider(Transform parent, string name, Rect bounds, float value, UnityAction<float> changed, Func<float, string> label)
	{
		RectTransform rectTransform = Rect(parent, name, bounds);
		Image image = Background(rectTransform, "slider");
		if (image.sprite == null)
		{
			image.sprite = Sprite("button_disabled");
		}
		MinecraftMenuSlider minecraftMenuSlider = rectTransform.gameObject.AddComponent<MinecraftMenuSlider>();
		minecraftMenuSlider.minValue = 0f;
		minecraftMenuSlider.maxValue = 1f;
		minecraftMenuSlider.wholeNumbers = false;
		minecraftMenuSlider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
		minecraftMenuSlider.targetGraphic = image;
		minecraftMenuSlider.transition = Selectable.Transition.SpriteSwap;
		minecraftMenuSlider.spriteState = new SpriteState
		{
			highlightedSprite = Sprite("slider_highlighted"),
			selectedSprite = Sprite("slider_highlighted"),
			pressedSprite = Sprite("slider_highlighted"),
			disabledSprite = Sprite("button_disabled")
		};
		RectTransform rectTransform2 = Rect(rectTransform, "Handle area", new Rect(4f, 0f, bounds.width - 8f, bounds.height));
		rectTransform2.anchorMin = new Vector2(0f, 0f);
		rectTransform2.anchorMax = Vector2.one;
		rectTransform2.offsetMin = new Vector2(4f, 0f);
		rectTransform2.offsetMax = new Vector2(-4f, 0f);
		RectTransform rectTransform3 = Rect(rectTransform2, "Handle", new Rect(0f, 0f, 8f, bounds.height));
		rectTransform3.pivot = new Vector2(0.5f, 0.5f);
		rectTransform3.anchorMin = new Vector2(0f, 0f);
		rectTransform3.anchorMax = new Vector2(0f, 1f);
		rectTransform3.anchoredPosition = Vector2.zero;
		rectTransform3.sizeDelta = new Vector2(8f, 0f);
		Image image2 = rectTransform3.gameObject.AddComponent<Image>();
		image2.sprite = Sprite("slider_handle");
		image2.type = UnityEngine.UI.Image.Type.Tiled;
		image2.raycastTarget = false;
		if (image2.sprite == null)
		{
			image2.sprite = Sprite("button");
		}
		minecraftMenuSlider.handleRect = rectTransform3;
		minecraftMenuSlider.fillRect = null;
		minecraftMenuSlider.SetValueWithoutNotify(value);
		MinecraftMenuText text = Label(rectTransform, "Label", new Rect(2f, 0f, bounds.width - 4f, bounds.height), (label != null) ? label(value) : "");
		text.ScrollOverflow = true;
		text.gameObject.AddComponent<RectMask2D>();
		rectTransform.gameObject.AddComponent<MinecraftMenuSelectableVisual>().Initialize(minecraftMenuSlider, text, image2, Sprite("slider_handle"), Sprite("slider_handle_highlighted"));
		minecraftMenuSlider.onValueChanged.AddListener(delegate(float next)
		{
			text.SetText((label != null) ? label(next) : "");
			changed?.Invoke(next);
		});
		return minecraftMenuSlider;
	}

	public static MinecraftMenuText SliderLabel(Slider slider)
	{
		return slider.GetComponentInChildren<MinecraftMenuText>(includeInactive: true);
	}
}
