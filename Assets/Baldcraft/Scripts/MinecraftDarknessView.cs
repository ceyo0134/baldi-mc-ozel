using System;
using SchoolMinecraft;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class MinecraftDarknessView : MonoBehaviour
{
	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftPlayerEffects effects;

	private Camera view;

	private Material material;

	private float factor;

	private float previous;

	private bool addedDepthNormals;

	public float Blend
	{
		get
		{
			if (!(motor != null))
			{
				return 0f;
			}
			return Mathf.Lerp(previous, factor, motor.RenderAlpha);
		}
	}

	public float Pulse
	{
		get
		{
			if (!base.isActiveAndEnabled || manager == null || !manager.isMinecraftMode || motor == null || !motor.isActive)
			{
				return 0f;
			}
			float renderAlpha = motor.RenderAlpha;
			float num = ((motor.Simulation != null) ? motor.Simulation.ticks : 0);
			return Mathf.Max(0f, MinecraftPhysics.Cos((num - renderAlpha) * Mathf.PI * 0.025f) * 0.45f * Blend);
		}
	}

	public void Initialize(Transform player)
	{
		if (!(player == null))
		{
			manager = player.GetComponent<MinecraftIntegrationManager>();
			motor = player.GetComponent<MinecraftPlayerController>();
			effects = player.GetComponent<MinecraftPlayerEffects>();
			view = GetComponent<Camera>();
			base.enabled = false;
		}
	}

	public void Tick()
	{
		previous = factor;
		if (effects == null && manager != null)
		{
			effects = manager.GetComponent<MinecraftPlayerEffects>();
		}
		if (manager == null || !manager.isMinecraftMode || effects == null)
		{
			factor = (previous = 0f);
			base.enabled = false;
			return;
		}
		MinecraftPlayerEffects.Effect effect = null;
		foreach (MinecraftPlayerEffects.Effect entry in effects.Entries)
		{
			if (entry.id == "darkness" || entry.id == "minecraft:darkness")
			{
				effect = entry;
				break;
			}
		}
		if (effect == null)
		{
			factor = (previous = 0f);
			base.enabled = false;
			return;
		}
		bool flag = effect.duration == -1 || effect.duration > 22;
		factor = Mathf.MoveTowards(factor, flag ? 1 : 0, 1f / 22f);
		bool flag2 = factor > 0f || previous > 0f;
		if (flag2 && !base.enabled)
		{
			if (material == null)
			{
				Shader shader = Resources.Load<Shader>("MinecraftDarkness");
				if (shader != null)
				{
					material = new Material(shader)
					{
						hideFlags = HideFlags.HideAndDontSave
					};
				}
			}
			if (!(material == null))
			{
				base.enabled = true;
			}
		}
		else if (!flag2)
		{
			base.enabled = false;
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (material == null || manager == null || !manager.isMinecraftMode || motor == null || !motor.isActive)
		{
			Graphics.Blit(source, destination);
			return;
		}
		float blend = Blend;
		float pulse = Pulse;
		float num = Mathf.Lerp(view.farClipPlane, 15f * motor.unitsPerBlock, blend);
		float y = num * 0.75f;
		Color value = (RenderSettings.fog ? RenderSettings.fogColor : view.backgroundColor);
		value *= Mathf.Pow(1f - blend, 2f);
		value.a = 1f;
		float num2 = Mathf.Tan(view.fieldOfView * (Mathf.PI / 180f) * 0.5f);
		material.SetVector("_Darkness", new Vector4(pulse, y, num, view.farClipPlane));
		material.SetVector("_ViewFrustum", new Vector4(num2 * view.aspect, num2, 0f, 0f));
		material.SetColor("_FogColor", value);
		Graphics.Blit(source, destination, material);
	}

	private void OnEnable()
	{
		if (!(view == null) && !(Mathf.Max(factor, previous) <= 0f))
		{
			addedDepthNormals = (view.depthTextureMode & DepthTextureMode.DepthNormals) == 0;
			view.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
	}

	private void OnDisable()
	{
		if (view != null && addedDepthNormals)
		{
			view.depthTextureMode &= ~DepthTextureMode.DepthNormals;
		}
		addedDepthNormals = false;
	}

	private void OnDestroy()
	{
		if (material != null)
		{
			UnityEngine.Object.Destroy(material);
		}
	}
}
