using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class MinecraftStartupDisclaimer
{
	public static RectTransform Build(Transform parent, float width, float height, Action dismissed)
	{
		RectTransform rectTransform = MinecraftMenuWidgets.Rect(parent, "Fan-made project disclaimer", new Rect(0f, 0f, width, height));
		Solid(rectTransform, "Background", new Rect(0f, 0f, width, height), new Color32(16, 16, 24, byte.MaxValue)).raycastTarget = true;
		MinecraftMenuWidgets.Label(rectTransform, "Notice heading", new Rect(8f, 18f, width - 16f, 12f), "§c§lFAN-MADE PROJECT");
		MinecraftMenuWidgets.Label(rectTransform, "Notice subtitle", new Rect(8f, 35f, width - 16f, 10f), "§ePlease read before playing");
		float num = Mathf.Min(430f, width - 24f);
		float num2 = Mathf.Max(40f, height - 96f);
		RectTransform rectTransform2 = MinecraftMenuWidgets.Rect(rectTransform, "Disclaimer text", new Rect((width - num) * 0.5f, 56f, num, num2));
		Solid(rectTransform2, "Panel", new Rect(0f, 0f, num, num2), new Color32(27, 28, 39, byte.MaxValue));
		Solid(rectTransform2, "Accent", new Rect(0f, 0f, num, 1f), new Color32(byte.MaxValue, 170, 0, byte.MaxValue));
		ScrollRect scrollRect = rectTransform2.gameObject.AddComponent<ScrollRect>();
		scrollRect.horizontal = false;
		scrollRect.vertical = true;
		scrollRect.movementType = ScrollRect.MovementType.Clamped;
		scrollRect.scrollSensitivity = 24f;
		RectTransform rectTransform3 = MinecraftMenuWidgets.Rect(rectTransform2, "Viewport", new Rect(0f, 2f, num - 9f, num2 - 3f));
		rectTransform3.gameObject.AddComponent<Image>().color = Color.white;
		rectTransform3.gameObject.AddComponent<Mask>().showMaskGraphic = false;
		RectTransform rectTransform4 = MinecraftMenuWidgets.Rect(rectTransform3, "Content", new Rect(0f, 0f, num - 9f, 0f));
		VerticalLayoutGroup verticalLayoutGroup = rectTransform4.gameObject.AddComponent<VerticalLayoutGroup>();
		verticalLayoutGroup.padding = new RectOffset(10, 10, 10, 10);
		verticalLayoutGroup.spacing = 7f;
		bool childControlWidth = (verticalLayoutGroup.childControlHeight = true);
		verticalLayoutGroup.childControlWidth = childControlWidth;
		verticalLayoutGroup.childForceExpandWidth = true;
		verticalLayoutGroup.childForceExpandHeight = false;
		rectTransform4.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		string[] array = new string[4] { "§fBALDCRAFT is a §eFAN-MADE§f crossover by §bJasenC4Plays§f.", "§fIts Minecraft-style gameplay is a custom §bC# implementation§f. This project does not run or include Minecraft's Java game code.", "§cNOT AN OFFICIAL MINECRAFT PRODUCT.§f This project is §eNOT AFFILIATED WITH§f, approved by, or endorsed by §eMojang Studios§f or §eMicrosoft§f.", "§7Minecraft artwork, audio, characters, and trademarks belong to their respective creators. The Baldi's Basics base and decompile are credited separately." };
		for (int i = 0; i < array.Length; i++)
		{
			List<string> list = new List<string>(MinecraftGuiFont.Wrap(array[i], num - 29f));
			MinecraftMenuWidgets.Label(rectTransform4, "Notice paragraph " + i, new Rect(0f, 0f, num - 29f, (float)list.Count * 9f), string.Join("\n", list), TextAnchor.UpperLeft).gameObject.AddComponent<LayoutElement>().preferredHeight = (float)list.Count * 9f;
		}
		scrollRect.viewport = rectTransform3;
		scrollRect.content = rectTransform4;
		RectTransform rectTransform5 = MinecraftMenuWidgets.Rect(rectTransform2, "Scrollbar", new Rect(num - 6f, 3f, 5f, num2 - 6f));
		rectTransform5.gameObject.AddComponent<Image>().color = new Color32(9, 10, 16, byte.MaxValue);
		Scrollbar scrollbar = rectTransform5.gameObject.AddComponent<Scrollbar>();
		scrollbar.direction = Scrollbar.Direction.BottomToTop;
		RectTransform rectTransform6 = MinecraftMenuWidgets.Rect(rectTransform5, "Thumb", new Rect(0f, 0f, 5f, 20f));
		rectTransform6.pivot = new Vector2(0.5f, 0.5f);
		rectTransform6.sizeDelta = Vector2.zero;
		Image image = rectTransform6.gameObject.AddComponent<Image>();
		image.color = new Color32(155, 160, 180, byte.MaxValue);
		scrollbar.handleRect = rectTransform6;
		scrollbar.targetGraphic = image;
		scrollRect.verticalScrollbar = scrollbar;
		scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
		Canvas.ForceUpdateCanvases();
		scrollRect.Rebuild(CanvasUpdate.PostLayout);
		scrollRect.verticalNormalizedPosition = 1f;
		rectTransform5.gameObject.SetActive(rectTransform4.rect.height > rectTransform3.rect.height + 0.1f);
		Button button = MinecraftMenuWidgets.Button(rectTransform, "Continue", new Rect((width - 200f) * 0.5f, height - 28f, 200f, 20f), "Continue", delegate
		{
			dismissed?.Invoke();
		});
		if (Application.isPlaying && EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(button.gameObject);
		}
		return rectTransform;
	}

	private static Image Solid(Transform parent, string name, Rect bounds, Color color)
	{
		Image image = MinecraftMenuWidgets.Rect(parent, name, bounds).gameObject.AddComponent<Image>();
		image.color = color;
		image.raycastTarget = false;
		return image;
	}
}
