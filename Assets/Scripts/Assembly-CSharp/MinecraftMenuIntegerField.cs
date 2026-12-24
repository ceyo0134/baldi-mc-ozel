using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MinecraftMenuIntegerField : Selectable, IUpdateSelectedHandler, IEventSystemHandler
{
	private MinecraftMenuText label;

	private Image border;

	private Image selection;

	private Image caret;

	private string buffer;

	private int cursor;

	private int anchor;

	private int minimum;

	private int acceptedValue;

	private Action<int> changed;

	private bool editing;

	private float blinkStart;

	private static bool Shift
	{
		get
		{
			if (!Input.GetKey(KeyCode.LeftShift))
			{
				return Input.GetKey(KeyCode.RightShift);
			}
			return true;
		}
	}

	private static bool Control
	{
		get
		{
			if (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl) && !Input.GetKey(KeyCode.LeftMeta))
			{
				return Input.GetKey(KeyCode.RightMeta);
			}
			return true;
		}
	}

	public static MinecraftMenuIntegerField Create(Transform parent, string name, Rect bounds, int value, int minimum, Action<int> changed)
	{
		RectTransform rectTransform = MinecraftMenuWidgets.Rect(parent, name + " value", bounds);
		Image image = rectTransform.gameObject.AddComponent<Image>();
		image.color = new Color(0.45f, 0.45f, 0.45f);
		MinecraftMenuIntegerField minecraftMenuIntegerField = rectTransform.gameObject.AddComponent<MinecraftMenuIntegerField>();
		minecraftMenuIntegerField.transition = Transition.None;
		minecraftMenuIntegerField.targetGraphic = image;
		minecraftMenuIntegerField.border = image;
		Image obj = MinecraftMenuWidgets.Rect(rectTransform, "Background", new Rect(1f, 1f, bounds.width - 2f, bounds.height - 2f)).gameObject.AddComponent<Image>();
		obj.color = Color.black;
		obj.raycastTarget = false;
		minecraftMenuIntegerField.selection = MinecraftMenuWidgets.Rect(rectTransform, "Selection", new Rect(4f, 4f, 0f, 12f)).gameObject.AddComponent<Image>();
		minecraftMenuIntegerField.selection.color = new Color(0.2f, 0.3f, 0.8f, 0.7f);
		minecraftMenuIntegerField.selection.raycastTarget = false;
		minecraftMenuIntegerField.label = MinecraftMenuWidgets.Label(rectTransform, "Number", new Rect(4f, 0f, bounds.width - 8f, bounds.height), "", TextAnchor.MiddleLeft);
		minecraftMenuIntegerField.caret = MinecraftMenuWidgets.Rect(rectTransform, "Caret", new Rect(4f, 5f, 1f, 10f)).gameObject.AddComponent<Image>();
		minecraftMenuIntegerField.caret.color = Color.white;
		minecraftMenuIntegerField.caret.raycastTarget = false;
		minecraftMenuIntegerField.minimum = minimum;
		minecraftMenuIntegerField.acceptedValue = value;
		minecraftMenuIntegerField.changed = changed;
		minecraftMenuIntegerField.buffer = value.ToString(CultureInfo.InvariantCulture);
		minecraftMenuIntegerField.cursor = (minecraftMenuIntegerField.anchor = minecraftMenuIntegerField.buffer.Length);
		minecraftMenuIntegerField.Refresh();
		return minecraftMenuIntegerField;
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		editing = true;
		blinkStart = Time.unscaledTime;
		Refresh();
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		Finish();
		base.OnDeselect(eventData);
	}

	protected override void OnDisable()
	{
		Finish();
		base.OnDisable();
	}

	private void Finish()
	{
		editing = false;
		if (buffer != null)
		{
			buffer = acceptedValue.ToString(CultureInfo.InvariantCulture);
			cursor = (anchor = buffer.Length);
			Refresh();
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left || !IsInteractable())
		{
			return;
		}
		base.OnPointerDown(eventData);
		if (buffer == null)
		{
			return;
		}
		RectTransform rectTransform = (RectTransform)base.transform;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var localPoint))
		{
			return;
		}
		float num = localPoint.x - rectTransform.rect.xMin - 4f;
		int num2 = buffer.Length;
		for (int i = 0; i < buffer.Length; i++)
		{
			if (num < (Width(i) + Width(i + 1)) * 0.5f)
			{
				num2 = i;
				break;
			}
		}
		cursor = num2;
		if (!Shift)
		{
			anchor = cursor;
		}
		blinkStart = Time.unscaledTime;
		Refresh();
	}

	public void OnUpdateSelected(BaseEventData eventData)
	{
		if (!editing || buffer == null || !Application.isPlaying)
		{
			return;
		}
		bool flag = false;
		if (Control && Input.GetKeyDown(KeyCode.A))
		{
			anchor = 0;
			cursor = buffer.Length;
			flag = true;
		}
		if (Control && (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.X)))
		{
			if (cursor != anchor)
			{
				GUIUtility.systemCopyBuffer = buffer.Substring(Mathf.Min(cursor, anchor), Mathf.Abs(cursor - anchor));
			}
			if (Input.GetKeyDown(KeyCode.X))
			{
				DeleteSelection();
			}
			flag = true;
		}
		if (Control && Input.GetKeyDown(KeyCode.V))
		{
			Insert(GUIUtility.systemCopyBuffer);
			flag = true;
		}
		if (Input.GetKeyDown(KeyCode.LeftArrow))
		{
			Move((cursor != anchor && !Shift) ? Mathf.Min(cursor, anchor) : (cursor - 1));
			flag = true;
		}
		if (Input.GetKeyDown(KeyCode.RightArrow))
		{
			Move((cursor != anchor && !Shift) ? Mathf.Max(cursor, anchor) : (cursor + 1));
			flag = true;
		}
		if (Input.GetKeyDown(KeyCode.Home))
		{
			Move(0);
			flag = true;
		}
		if (Input.GetKeyDown(KeyCode.End))
		{
			Move(buffer.Length);
			flag = true;
		}
		bool keyDown = Input.GetKeyDown(KeyCode.Backspace);
		if (keyDown)
		{
			Backspace();
			flag = true;
		}
		if (Input.GetKeyDown(KeyCode.Delete))
		{
			if (!DeleteSelection() && cursor < buffer.Length)
			{
				buffer = buffer.Remove(cursor, 1);
			}
			flag = true;
		}
		if (!Control)
		{
			string inputString = Input.inputString;
			for (int i = 0; i < inputString.Length; i++)
			{
				char c = inputString[i];
				if (c >= '0' && c <= '9')
				{
					Insert(c.ToString());
					flag = true;
				}
				else if (c == '\b' && !keyDown)
				{
					Backspace();
					flag = true;
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			Finish();
			if (EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
			eventData.Use();
		}
		else if (flag)
		{
			blinkStart = Time.unscaledTime;
			Refresh();
			eventData.Use();
		}
	}

	private void Move(int next)
	{
		cursor = Mathf.Clamp(next, 0, buffer.Length);
		if (!Shift)
		{
			anchor = cursor;
		}
	}

	private bool DeleteSelection()
	{
		if (cursor == anchor)
		{
			return false;
		}
		int startIndex = Mathf.Min(cursor, anchor);
		buffer = buffer.Remove(startIndex, Mathf.Abs(cursor - anchor));
		cursor = (anchor = startIndex);
		return true;
	}

	private void Backspace()
	{
		if (!DeleteSelection() && cursor > 0)
		{
			buffer = buffer.Remove(cursor - 1, 1);
			cursor--;
			anchor = cursor;
		}
	}

	private void Insert(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (char c in text)
		{
			if (c < '0' || c > '9')
			{
				return;
			}
		}
		if (buffer.Length - Mathf.Abs(cursor - anchor) + text.Length <= 10)
		{
			DeleteSelection();
			buffer = buffer.Insert(cursor, text);
			cursor += text.Length;
			anchor = cursor;
		}
	}

	private float Width(int count)
	{
		return MinecraftGuiFont.Width(buffer.Substring(0, count));
	}

	private void Refresh()
	{
		if (!(label == null) && !(border == null) && !(selection == null) && !(caret == null) && buffer != null)
		{
			bool flag = int.TryParse(buffer, NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result >= minimum;
			if (flag && result != acceptedValue)
			{
				acceptedValue = result;
				changed?.Invoke(result);
			}
			label.SetText(buffer);
			label.SetColor(flag ? Color.white : new Color(1f, 0.3f, 0.3f));
			border.color = (editing ? Color.white : new Color(0.45f, 0.45f, 0.45f));
			bool flag2 = editing && cursor != anchor;
			selection.enabled = flag2;
			RectTransform rectTransform = selection.rectTransform;
			rectTransform.anchoredPosition = new Vector2(4f + Width(Mathf.Min(cursor, anchor)), -4f);
			rectTransform.sizeDelta = new Vector2(Mathf.Abs(Width(cursor) - Width(anchor)), 12f);
			caret.rectTransform.anchoredPosition = new Vector2(4f + Width(cursor), -5f);
			UpdateBlink();
		}
	}

	private void LateUpdate()
	{
		if (editing)
		{
			UpdateBlink();
		}
	}

	private void UpdateBlink()
	{
		if (caret != null)
		{
			caret.enabled = editing && cursor == anchor && (Time.unscaledTime - blinkStart) % 1f < 0.5f;
		}
	}
}
