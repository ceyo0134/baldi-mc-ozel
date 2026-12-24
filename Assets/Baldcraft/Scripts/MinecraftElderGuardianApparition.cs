using System;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftElderGuardianApparition : MonoBehaviour
{
	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private Transform appearance;

	private Material material;

	private int born;

	public static void Spawn(MinecraftIntegrationManager owner)
	{
		if (!(owner == null) && !(owner.minecraftCamera == null))
		{
			MinecraftElderGuardianApparition minecraftElderGuardianApparition = new GameObject("26.3 elder guardian apparition").AddComponent<MinecraftElderGuardianApparition>();
			minecraftElderGuardianApparition.manager = owner;
			minecraftElderGuardianApparition.motor = owner.GetComponent<MinecraftPlayerController>();
			minecraftElderGuardianApparition.born = minecraftElderGuardianApparition.motor.WorldTickCount;
			MinecraftEntityPose minecraftEntityPose = MinecraftEntityModels.Create(minecraftElderGuardianApparition.transform, "elder_guardian", minecraftElderGuardianApparition.motor.unitsPerBlock);
			minecraftElderGuardianApparition.appearance = minecraftEntityPose.transform;
			MinecraftEntityModels.Model model = MinecraftEntityModels.Get("elder_guardian");
			if (minecraftEntityPose.transform.childCount > 0)
			{
				minecraftEntityPose.transform.GetChild(0).localPosition -= Vector3.up * 1.5f * minecraftElderGuardianApparition.motor.unitsPerBlock * model.scale;
			}
			minecraftElderGuardianApparition.material = new Material(Resources.Load<Shader>("MinecraftEntityEmissive"))
			{
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/elder_guardian"),
				name = "26.3 elder guardian apparition"
			};
			MeshRenderer[] componentsInChildren = minecraftEntityPose.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer obj in componentsInChildren)
			{
				obj.sharedMaterial = minecraftElderGuardianApparition.material;
				obj.shadowCastingMode = ShadowCastingMode.Off;
				obj.receiveShadows = false;
			}
		}
	}

	private void LateUpdate()
	{
		if (manager == null || !manager.isMinecraftMode || manager.minecraftCamera == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float num = (float)(motor.WorldTickCount - born) + motor.RenderAlpha;
		if (num >= 30f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		appearance.gameObject.SetActive(!manager.WorldPaused);
		if (!manager.WorldPaused)
		{
			float num2 = Mathf.Clamp01(num / 30f);
			float num3 = 0.42553192f;
			Transform transform = manager.minecraftCamera.transform;
			base.transform.SetPositionAndRotation(transform.position, transform.rotation);
			Quaternion quaternion = Quaternion.AngleAxis(180f, Vector3.up) * Quaternion.AngleAxis(60f - 150f * num2, Vector3.right);
			appearance.localRotation = quaternion;
			appearance.localScale = Vector3.one * num3;
			appearance.localPosition = quaternion * new Vector3(0f, 0.56f, -3.5f) * (num3 * motor.unitsPerBlock);
			material.color = new Color(1f, 1f, 1f, 0.05f + 0.5f * Mathf.Sin(num2 * Mathf.PI));
		}
	}

	private void OnDestroy()
	{
		if (material != null)
		{
			UnityEngine.Object.Destroy(material);
		}
	}
}
