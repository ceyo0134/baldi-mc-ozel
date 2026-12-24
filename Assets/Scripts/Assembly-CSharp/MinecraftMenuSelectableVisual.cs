using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MinecraftMenuSelectableVisual : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	private Selectable selectable;

	private MinecraftMenuText label;

	private Image handle;

	private Sprite handleNormal;

	private Sprite handleFocused;

	private bool hover;

	private bool selected;

	private bool? lastEnabled;

	private bool? lastFocused;

	public void Initialize(Selectable widget, MinecraftMenuText text, Image knob, Sprite normal, Sprite focused)
	{
		selectable = widget;
		label = text;
		handle = knob;
		handleNormal = normal;
		handleFocused = focused;
		if (widget != null && widget.transition == Selectable.Transition.SpriteSwap && widget.targetGraphic != null)
		{
			widget.targetGraphic.CrossFadeColor(Color.white, 0f, ignoreTimeScale: true, useAlpha: true);
		}
		Apply();
	}

	public void OnPointerEnter(PointerEventData e)
	{
		hover = true;
		Apply();
	}

	public void OnPointerExit(PointerEventData e)
	{
		hover = false;
		Apply();
	}

	public void OnSelect(BaseEventData e)
	{
		selected = true;
		Apply();
	}

	public void OnDeselect(BaseEventData e)
	{
		selected = false;
		Apply();
	}

	private void OnDisable()
	{
		hover = (selected = false);
		lastEnabled = (lastFocused = null);
	}

	private void LateUpdate()
	{
		Apply();
	}

	private void Apply()
	{
		if (selectable == null)
		{
			return;
		}
		bool flag = selectable.IsInteractable();
		bool flag2 = flag && (hover || selected);
		if (lastEnabled == flag && lastFocused == flag2)
		{
			return;
		}
		lastEnabled = flag;
		lastFocused = flag2;
		if (label != null)
		{
			label.SetColor(flag ? Color.white : ((Color)new Color32(160, 160, 160, byte.MaxValue)));
		}
		if (handle != null)
		{
			Sprite sprite = (flag2 ? handleFocused : handleNormal);
			if (sprite != null)
			{
				handle.sprite = sprite;
			}
		}
	}
}
