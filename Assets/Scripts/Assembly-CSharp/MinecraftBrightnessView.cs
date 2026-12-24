using UnityEngine;

[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public sealed class MinecraftBrightnessView : MonoBehaviour
{
	private Material material;

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		float brightness = MinecraftVideoOptions.Brightness;
		if (Mathf.Approximately(brightness, 0.5f))
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (material == null)
		{
			Shader shader = Resources.Load<Shader>("MinecraftVideo/Brightness");
			if (shader == null || !shader.isSupported)
			{
				Graphics.Blit(source, destination);
				return;
			}
			material = new Material(shader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		material.SetFloat("_Gamma", (brightness < 0.5f) ? Mathf.Lerp(1.6f, 1f, brightness * 2f) : Mathf.Lerp(1f, 0.5f, (brightness - 0.5f) * 2f));
		Graphics.Blit(source, destination, material);
	}

	private void OnDestroy()
	{
		if (material != null)
		{
			Object.Destroy(material);
		}
	}
}
