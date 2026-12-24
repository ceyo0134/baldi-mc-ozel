using System.Globalization;
using UnityEngine;

public static class MinecraftSchoolTileVariants
{
	private static readonly bool[] lamp = new bool[16]
	{
		false, true, true, false, false, true, true, false, false, true,
		true, false, false, false, false, false
	};

	public static void NormalizeCeiling(MinecraftItemStack stack, Material material)
	{
		if (stack.components == null || !stack.components.TryGetValue("school:tile_uv", out var value) || material == null)
		{
			return;
		}
		Texture mainTexture = material.mainTexture;
		if (mainTexture == null || mainTexture.name != "Ceiling" || mainTexture.width != 128 || mainTexture.height != 128 || (material.mainTextureScale - Vector2.one).sqrMagnitude > 1E-08f || material.mainTextureOffset.sqrMagnitude > 1E-08f)
		{
			return;
		}
		string[] array = value.Split(',');
		if (array.Length != 4)
		{
			return;
		}
		float[] array2 = new float[4];
		for (int i = 0; i < 4; i++)
		{
			if (!float.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out array2[i]))
			{
				return;
			}
		}
		if (Mathf.Abs(array2[2] - array2[0] - 0.25f) > 1E-05f || Mathf.Abs(array2[3] - array2[1] - 0.25f) > 1E-05f)
		{
			return;
		}
		float num = array2[0] * 4f;
		float num2 = array2[1] * 4f;
		if (!(Mathf.Abs(num - Mathf.Round(num)) > 0.0001f) && !(Mathf.Abs(num2 - Mathf.Round(num2)) > 0.0001f))
		{
			int num3 = (Mathf.RoundToInt(num) % 4 + 4) % 4;
			int num4 = (Mathf.RoundToInt(num2) % 4 + 4) % 4;
			if (!lamp[(3 - num4) * 4 + num3])
			{
				stack.components.Remove("school:tile_uv");
				return;
			}
			stack.components["school:tile_uv"] = string.Join(",", ((float)num3 / 4f).ToString("R", CultureInfo.InvariantCulture), ((float)num4 / 4f).ToString("R", CultureInfo.InvariantCulture), ((float)(num3 + 1) / 4f).ToString("R", CultureInfo.InvariantCulture), ((float)(num4 + 1) / 4f).ToString("R", CultureInfo.InvariantCulture));
		}
	}
}
