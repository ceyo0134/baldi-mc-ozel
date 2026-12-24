using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftBossPoseResources : MonoBehaviour
{
	public Material material;

	public List<Mesh> meshes;

	private void OnDestroy()
	{
		if (material != null)
		{
			Object.Destroy(material);
		}
		if (meshes == null)
		{
			return;
		}
		foreach (Mesh mesh in meshes)
		{
			if (mesh != null)
			{
				Object.Destroy(mesh);
			}
		}
	}
}
