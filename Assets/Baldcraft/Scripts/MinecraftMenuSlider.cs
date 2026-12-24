using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MinecraftMenuSlider : Slider
{
	public float Step = 0.005f;

	public override void OnMove(AxisEventData eventData)
	{
		if (IsActive() && IsInteractable() && (eventData.moveDir == MoveDirection.Left || eventData.moveDir == MoveDirection.Right))
		{
			value += ((eventData.moveDir == MoveDirection.Left) ? (0f - Step) : Step);
			eventData.Use();
		}
		else
		{
			base.OnMove(eventData);
		}
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		base.OnPointerUp(eventData);
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			MinecraftMenuWidgets.PlayClick?.Invoke();
		}
	}
}
