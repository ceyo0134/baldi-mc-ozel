using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftSignVisual : MonoBehaviour
{
	private GameObject textRoot;

	private string signature;

	private readonly List<Mesh> ownedMeshes = new List<Mesh>();

	public void Refresh(MinecraftPlacedBlock block)
	{
		string text = block.blockId + "/" + MinecraftSigns.Angle(block.blockId, block.state) + "/" + JsonUtility.ToJson(MinecraftSigns.ReadFace(block, front: true)) + "/" + JsonUtility.ToJson(MinecraftSigns.ReadFace(block, front: false));
		if (text == signature && textRoot != null && textRoot.activeSelf)
		{
			return;
		}
		signature = text;
		Clear();
		textRoot = new GameObject("Sign text");
		textRoot.transform.SetParent(base.transform, worldPositionStays: false);
		bool[] array = new bool[2] { true, false };
		foreach (bool flag in array)
		{
			foreach (MinecraftSignFont.Result item in MinecraftSignFont.Build(MinecraftSigns.ReadFace(block, flag), matrix: Matrix4x4.Scale(Vector3.one * 2.5f) * MinecraftSigns.TextTransform(block.blockId, block.state, flag), lineHeight: MinecraftSigns.LineHeight(block.blockId), maxWidth: MinecraftSigns.LineWidth(block.blockId)))
			{
				GameObject obj = new GameObject(flag ? "Front text" : "Back text");
				obj.transform.SetParent(textRoot.transform, worldPositionStays: false);
				obj.AddComponent<MeshFilter>().sharedMesh = item.mesh;
				MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = item.material;
				meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				meshRenderer.receiveShadows = false;
				ownedMeshes.Add(item.mesh);
			}
		}
		if (MinecraftSigns.IsWallHanging(block.blockId))
		{
			BoxCollider boxCollider = textRoot.AddComponent<BoxCollider>();
			bool flag2 = Mathf.Abs((Quaternion.AngleAxis(0f - MinecraftSigns.Angle(block.blockId, block.state), Vector3.up) * Vector3.forward).x) > 0.5f;
			boxCollider.isTrigger = true;
			boxCollider.center = new Vector3(0.5f, 0.3125f, 0.5f) * 2.5f;
			boxCollider.size = new Vector3(flag2 ? 0.125f : 0.875f, 0.625f, flag2 ? 0.875f : 0.125f) * 2.5f;
		}
	}

	private void Clear()
	{
		if (textRoot != null)
		{
			textRoot.SetActive(value: false);
			Object.Destroy(textRoot);
		}
		foreach (Mesh ownedMesh in ownedMeshes)
		{
			if (ownedMesh != null)
			{
				Object.Destroy(ownedMesh);
			}
		}
		ownedMeshes.Clear();
	}

	private void OnDestroy()
	{
		Clear();
	}
}
