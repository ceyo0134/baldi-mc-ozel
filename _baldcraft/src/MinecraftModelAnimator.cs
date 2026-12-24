using System;
using UnityEngine;

[DefaultExecutionOrder(230)]
public class MinecraftModelAnimator : MonoBehaviour
{
	public Transform leftArm;

	public Transform rightArm;

	public Transform leftLeg;

	public Transform rightLeg;

	public Transform body;

	public Transform head;

	private MinecraftPlayerController playerController;

	private MinecraftInventory inventory;

	private MinecraftCombat combat;

	private MinecraftItemUse itemUse;

	private MinecraftCamera view;

	private Transform modelRoot;

	private Vector3 originalLocalPos;

	private Vector3 lastPos;

	private float limbSwing;

	private float limbSwingAmount;

	private float proneAngle;

	private bool initialized;

	private void Start()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (initialized)
		{
			return;
		}
		MinecraftRigFollower componentInParent = GetComponentInParent<MinecraftRigFollower>();
		GameObject gameObject = ((componentInParent != null && componentInParent.target != null) ? componentInParent.target.gameObject : GameObject.Find("Player"));
		if (!(gameObject == null))
		{
			playerController = gameObject.GetComponent<MinecraftPlayerController>();
			inventory = gameObject.GetComponent<MinecraftInventory>();
			combat = gameObject.GetComponent<MinecraftCombat>();
			itemUse = gameObject.GetComponent<MinecraftItemUse>();
			MinecraftIntegrationManager component = gameObject.GetComponent<MinecraftIntegrationManager>();
			if (component != null && component.minecraftCamera != null)
			{
				view = component.minecraftCamera.GetComponent<MinecraftCamera>();
			}
			modelRoot = base.transform;
			originalLocalPos = modelRoot.localPosition;
			lastPos = modelRoot.position;
			if (body == null)
			{
				body = base.transform.Find("Body");
			}
			if (head == null)
			{
				head = base.transform.Find("Head");
			}
			if (leftArm == null)
			{
				leftArm = base.transform.Find("LeftArm");
			}
			if (rightArm == null)
			{
				rightArm = base.transform.Find("RightArm");
			}
			if (leftLeg == null)
			{
				leftLeg = base.transform.Find("LeftLeg");
			}
			if (rightLeg == null)
			{
				rightLeg = base.transform.Find("RightLeg");
			}
			initialized = true;
		}
	}

	private void LateUpdate()
	{
		RefreshPose();
	}

	public void RefreshPose()
	{
		Initialize();
		if (!initialized || playerController == null || !playerController.isActive || Time.timeScale == 0f)
		{
			return;
		}
		MinecraftCushions component = playerController.GetComponent<MinecraftCushions>();
		int num;
		int num2;
		if ((object)component == null || !component.IsRiding)
		{
			MinecraftBoats component2 = playerController.GetComponent<MinecraftBoats>();
			if ((object)component2 == null || !component2.IsRiding)
			{
				MinecraftRails component3 = playerController.GetComponent<MinecraftRails>();
				if ((object)component3 == null || !component3.IsRiding)
				{
					MinecraftEntityWorld component4 = playerController.GetComponent<MinecraftEntityWorld>();
					if ((object)component4 == null || !component4.IsRidingLlama)
					{
						MinecraftEntityWorld component5 = playerController.GetComponent<MinecraftEntityWorld>();
						if ((object)component5 == null)
						{
							num = 0;
						}
						else
						{
							num = (component5.IsRidingAnimal ? 1 : 0);
							if (num != 0)
							{
								goto IL_00e1;
							}
						}
						num2 = ((playerController.isSwimming || playerController.isCrawling || playerController.isGliding) ? 1 : 0);
						goto IL_00e2;
					}
				}
			}
		}
		num = 1;
		goto IL_00e1;
		IL_00e2:
		bool flag = (byte)num2 != 0;
		bool flag2 = num == 0 && playerController.isSneaking;
		float t = 1f - Mathf.Exp(-15f * Time.deltaTime);
		float num3 = ((view != null) ? view.RenderBodyYaw : playerController.transform.eulerAngles.y);
		float target = ((view != null) ? view.RenderLookYaw : playerController.transform.eulerAngles.y);
		float y = Mathf.DeltaAngle(playerController.transform.eulerAngles.y, num3);
		proneAngle = Mathf.Lerp(proneAngle, flag ? 90 : 0, t);
		modelRoot.localRotation = Quaternion.Euler(0f, y, 0f) * Quaternion.Euler(proneAngle, 0f, 0f);
		modelRoot.localPosition = Vector3.Lerp(modelRoot.localPosition, originalLocalPos + (flag ? new Vector3(0f, 0.35f, -0.8f) : Vector3.zero), t);
		float magnitude = new Vector2(modelRoot.position.x - lastPos.x, modelRoot.position.z - lastPos.z).magnitude;
		lastPos = modelRoot.position;
		limbSwingAmount = Mathf.Lerp(b: Mathf.Clamp01(((Time.unscaledDeltaTime > 0.001f) ? (magnitude / Time.unscaledDeltaTime / playerController.unitsPerBlock) : 0f) * 0.15f), a: limbSwingAmount, t: Time.unscaledDeltaTime * 10f);
		limbSwing += limbSwingAmount * Time.unscaledDeltaTime * 15f;
		Vector3 right = new Vector3(Mathf.Cos(limbSwing + MathF.PI) * limbSwingAmount, 0f, 0f);
		Vector3 left = new Vector3(Mathf.Cos(limbSwing) * limbSwingAmount, 0f, 0f);
		if (num != 0)
		{
			right.x = (left.x = -MathF.PI / 5f);
		}
		float num4 = ((view != null) ? (view.xRotation * (MathF.PI / 180f)) : 0f);
		float num5 = Mathf.DeltaAngle(num3, target) * (MathF.PI / 180f);
		MinecraftItemStack minecraftItemStack = ((inventory != null) ? inventory.Held : new MinecraftItemStack());
		MinecraftItemStack minecraftItemStack2 = ((inventory != null) ? inventory.Offhand : new MinecraftItemStack());
		if (!minecraftItemStack.IsEmpty)
		{
			right.x = right.x * 0.5f - MathF.PI / 10f;
		}
		if (!minecraftItemStack2.IsEmpty)
		{
			left.x = left.x * 0.5f - MathF.PI / 10f;
		}
		ApplyUsePose(ref right, ref left, num4, num5, minecraftItemStack, minecraftItemStack2, flag);
		float swingProgress = playerController.swingProgress;
		float num6 = 0f;
		if (swingProgress > 0f)
		{
			num6 = Mathf.Sin(Mathf.Sqrt(swingProgress) * MathF.PI * 2f) * 0.2f;
			if (minecraftItemStack.Definition != null && minecraftItemStack.Definition.spear)
			{
				float num7 = (0f - (Mathf.Cos(MathF.PI * Mathf.Clamp01(swingProgress / 0.05f)) - 1f)) / 2f;
				float num8 = Mathf.Pow(Mathf.Clamp01((swingProgress - 0.05f) / 0.15f), 2f);
				float num9 = Mathf.Clamp01((swingProgress - 0.4f) / 0.6f);
				float num10 = ((num9 == 0f || num9 == 1f) ? num9 : ((num9 < 0.5f) ? (Mathf.Pow(2f, 20f * num9 - 10f) / 2f) : ((2f - Mathf.Pow(2f, -20f * num9 + 10f)) / 2f)));
				right.x += (90f * num7 - 120f * num8 + 30f * num10) * (MathF.PI / 180f);
			}
			else
			{
				right.y += num6 * 3f;
				left.y += num6;
				left.x += num6;
				float num11 = 1f - Mathf.Pow(1f - swingProgress, 4f);
				right.x -= Mathf.Sin(num11 * MathF.PI) * 1.2f + Mathf.Sin(swingProgress * MathF.PI) * (0f - (num4 - 0.7f)) * 0.75f;
				right.z += Mathf.Sin(swingProgress * MathF.PI) * -0.4f;
			}
		}
		if (flag2)
		{
			right.x += 0.4f;
			left.x += 0.4f;
		}
		float num12 = ((playerController.Simulation != null) ? ((float)playerController.Simulation.ticks + playerController.RenderAlpha) : (Time.time * 20f));
		float num13 = Mathf.Cos(num12 * 0.09f) * 0.05f + 0.05f;
		float num14 = Mathf.Sin(num12 * 0.067f) * 0.05f;
		right.z += num13;
		right.x += num14;
		left.z -= num13;
		left.x -= num14;
		Quaternion rotation = SourceRotation(right);
		Quaternion rotation2 = SourceRotation(left);
		SetArm(rightArm, left: false, rotation, num6, flag2);
		SetArm(leftArm, left: true, rotation2, num6, flag2);
		if (body != null)
		{
			body.localPosition = new Vector3(0f, flag2 ? 1.3f : 1.5f, 0f);
			body.localRotation = SourceRotation(new Vector3(flag2 ? 0.5f : 0f, num6, 0f));
		}
		if (head != null)
		{
			head.localPosition = new Vector3(0f, flag2 ? 1.2375f : 1.5f, 0f);
			head.localRotation = SourceRotation(new Vector3(num4, num5, 0f));
		}
		if (rightLeg != null)
		{
			rightLeg.localPosition = new Vector3(19f / 160f, 0.75f, flag2 ? (-0.25f) : 0f);
			rightLeg.localRotation = Quaternion.Euler(Mathf.Cos(limbSwing) * 1.4f * limbSwingAmount * 57.29578f, 0f, 0f);
		}
		if (leftLeg != null)
		{
			leftLeg.localPosition = new Vector3(-19f / 160f, 0.75f, flag2 ? (-0.25f) : 0f);
			leftLeg.localRotation = Quaternion.Euler(Mathf.Cos(limbSwing + MathF.PI) * 1.4f * limbSwingAmount * 57.29578f, 0f, 0f);
		}
		if (num != 0)
		{
			if (rightLeg != null)
			{
				rightLeg.localRotation = SourceRotation(new Vector3(MathF.PI * -9f / 20f, MathF.PI / 10f, MathF.PI / 40f));
			}
			if (leftLeg != null)
			{
				leftLeg.localRotation = SourceRotation(new Vector3(MathF.PI * -9f / 20f, -MathF.PI / 10f, -MathF.PI / 40f));
			}
		}
		return;
		IL_00e1:
		num2 = 0;
		goto IL_00e2;
	}

	private static Quaternion SourceRotation(Vector3 radians)
	{
		return Quaternion.AngleAxis(radians.z * 57.29578f, Vector3.forward) * Quaternion.AngleAxis(radians.y * 57.29578f, Vector3.up) * Quaternion.AngleAxis(radians.x * 57.29578f, Vector3.right);
	}

	private static void SetArm(Transform arm, bool left, Quaternion rotation, float bodyYaw, bool crouch)
	{
		if (!(arm == null))
		{
			int num = ((!left) ? 1 : (-1));
			Vector3 vector = new Vector3((float)num * Mathf.Cos(bodyYaw) * 5f / 16f, 1.375f - (crouch ? 0.2f : 0f), (float)(-num) * Mathf.Sin(bodyYaw) * 5f / 16f);
			arm.localPosition = vector + rotation * new Vector3((float)num / 16f, 0.125f, 0f);
			arm.localRotation = rotation;
		}
	}

	private void ApplyUsePose(ref Vector3 right, ref Vector3 left, float headX, float headY, MinecraftItemStack main, MinecraftItemStack off, bool prone)
	{
		bool flag = combat != null && combat.IsUsing;
		bool flag2 = flag && combat.UsingSlot != 40;
		string text = (flag ? combat.UsingKind : null);
		if (!flag && itemUse != null && itemUse.IsTootingInstrument)
		{
			flag = true;
			flag2 = itemUse.UsingSlot != 40;
			text = "toot_horn";
		}
		bool flag3 = main.Definition != null && main.Definition.crossbow && main.components.ContainsKey("minecraft:charged_projectiles");
		bool flag4 = off.Definition != null && off.Definition.crossbow && off.components.ContainsKey("minecraft:charged_projectiles");
		if (text == "bow")
		{
			right = new Vector3(-MathF.PI / 2f + headX, headY + (flag2 ? (-0.1f) : (-0.5f)), 0f);
			left = new Vector3(-MathF.PI / 2f + headX, headY + (flag2 ? 0.5f : 0.1f), 0f);
		}
		else if (text == "crossbow" || (!flag && (flag3 || flag4)))
		{
			bool flag5 = (flag ? flag2 : flag3);
			int num = (flag5 ? 1 : (-1));
			Vector3 vector;
			Vector3 vector2;
			if (flag)
			{
				MinecraftItemStack minecraftItemStack = (flag5 ? main : off);
				float t = Mathf.Clamp01((float)combat.UseTicks / Mathf.Max(1f, 25 - 5 * minecraftItemStack.GetEnchantment("quick_charge")));
				vector = new Vector3(-0.97079635f, -0.8f * (float)num, 0f);
				vector2 = new Vector3(Mathf.Lerp(-0.97079635f, -MathF.PI / 2f, t), Mathf.Lerp(0.4f, 0.85f, t) * (float)num, 0f);
			}
			else
			{
				vector = new Vector3(-MathF.PI / 2f + headX + 0.1f, headY - 0.3f * (float)num, 0f);
				vector2 = new Vector3(-1.5f + headX, headY + 0.6f * (float)num, 0f);
			}
			if (flag5)
			{
				right = vector;
				left = vector2;
			}
			else
			{
				left = vector;
				right = vector2;
			}
		}
		else if (flag)
		{
			Vector3 vector3 = (flag2 ? right : left);
			switch (text)
			{
			case "shield":
				vector3.x = vector3.x * 0.5f - 0.9424779f + Mathf.Clamp(headX, -1.3962634f, 0.43633232f);
				vector3.y = (float)(flag2 ? (-30) : 30) * (MathF.PI / 180f) + Mathf.Clamp(headY, -MathF.PI / 6f, MathF.PI / 6f);
				break;
			case "trident":
				vector3.x = vector3.x * 0.5f - MathF.PI;
				vector3.y = 0f;
				break;
			case "spear":
				vector3.x = Mathf.Clamp(-MathF.PI / 2f + headX + 0.8f - (prone ? 0.9599311f : 0f), MathF.PI * -2f / 3f, MathF.PI / 6f);
				vector3.y = (flag2 ? (-0.1f) : 0.1f);
				break;
			case "toot_horn":
				vector3.x = Mathf.Clamp(headX, -1.2f, 1.2f) - 1.4835298f;
				vector3.y = headY + (flag2 ? (-MathF.PI / 6f) : (MathF.PI / 6f));
				break;
			}
			if (flag2)
			{
				right = vector3;
			}
			else
			{
				left = vector3;
			}
		}
	}
}
