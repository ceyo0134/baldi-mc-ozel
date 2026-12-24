using UnityEngine;

public sealed class MinecraftContainerVisual : MonoBehaviour
{
	private MinecraftContainerBlock data;

	private Transform lid;

	private Transform latch;

	private Vector3 lidPosition;

	private bool shulker;

	public void Initialize(MinecraftContainerBlock owner, Transform lidTransform, Transform lockTransform, bool box)
	{
		data = owner;
		lid = lidTransform;
		latch = lockTransform;
		lidPosition = lid.localPosition;
		shulker = box;
	}

	private void LateUpdate()
	{
		if (data == null)
		{
			data = GetComponentInParent<MinecraftContainerBlock>();
		}
		if (data == null || lid == null)
		{
			return;
		}
		float open = data.open;
		if (shulker)
		{
			lid.localPosition = lidPosition + Vector3.up * (open * 0.5f);
			lid.localRotation = Quaternion.Euler(0f, -270f * open, 0f);
			return;
		}
		float num = 1f - Mathf.Pow(1f - open, 3f);
		lid.localRotation = Quaternion.Euler(-90f * num, 0f, 0f);
		if (latch != null)
		{
			latch.localRotation = lid.localRotation;
		}
	}
}
