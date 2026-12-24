using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class MinecraftMenuGlyphLayer : MaskableGraphic
{
	private Texture2D atlas;

	private List<UIVertex> quads;

	public override Texture mainTexture
	{
		get
		{
			if (!(atlas != null))
			{
				return Texture2D.whiteTexture;
			}
			return atlas;
		}
	}

	public void SetGlyphs(Texture2D texture, List<UIVertex> vertices)
	{
		atlas = texture;
		quads = vertices;
		SetMaterialDirty();
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		if (quads == null)
		{
			return;
		}
		for (int i = 0; i + 3 < quads.Count; i += 4)
		{
			int currentVertCount = vh.currentVertCount;
			for (int j = 0; j < 4; j++)
			{
				vh.AddVert(quads[i + j]);
			}
			vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
			vh.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
		}
	}
}
