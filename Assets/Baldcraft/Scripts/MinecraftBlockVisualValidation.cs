using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class MinecraftBlockVisualValidation
{
	private static void Check(bool value, string name, List<string> report)
	{
		if (!value)
		{
			throw new Exception("FAILED: " + name);
		}
		report.Add("PASS: " + name);
	}

	private static bool Near(float a, float b)
	{
		return Mathf.Abs(a - b) < 1E-05f;
	}

	public static string Run()
	{
		List<string> list = new List<string>();
		MinecraftBlockModels.Geometry geometry = MinecraftBlockModels.Build("minecraft:stone");
		Check(!geometry.IsEmpty && geometry.mesh.vertexCount == 24 && geometry.mesh.triangles.Length == 36, "source cube six faces and twelve triangles", list);
		Check((double)(geometry.mesh.bounds.min - Vector3.zero).sqrMagnitude < 1E-10 && (double)(geometry.mesh.bounds.max - Vector3.one).sqrMagnitude < 1E-10, "source cube0..1 bounds", list);
		Check(geometry.materials.Length == 1 && geometry.materials[0].mainTexture != null, "source face texture resolves", list);
		MinecraftBlockModels.Geometry geometry2 = MinecraftBlockModels.Build("minecraft:oak_slab", new Dictionary<string, string> { { "type", "bottom" } });
		Check(!geometry2.IsEmpty && Near(geometry2.mesh.bounds.min.y, 0f) && Near(geometry2.mesh.bounds.max.y, 0.5f), "bottom slab source half-height", list);
		MinecraftBlockModels.Geometry geometry3 = MinecraftBlockModels.Build("minecraft:oak_slab", new Dictionary<string, string> { { "type", "top" } });
		Check(!geometry3.IsEmpty && Near(geometry3.mesh.bounds.min.y, 0.5f) && Near(geometry3.mesh.bounds.max.y, 1f), "top slab source half-height", list);
		MinecraftBlockModels.Geometry geometry4 = MinecraftBlockModels.Build("minecraft:oak_stairs", new Dictionary<string, string>
		{
			{ "facing", "east" },
			{ "half", "bottom" },
			{ "shape", "straight" }
		});
		Check(!geometry4.IsEmpty && geometry4.mesh.vertexCount == 44 && geometry4.mesh.triangles.Length == 66 && Array.Exists(geometry4.mesh.vertices, (Vector3 v) => Near(v.y, 0.5f)) && Array.Exists(geometry4.mesh.vertices, (Vector3 v) => Near(v.y, 1f)), "stairs retain both source cuboids and eleven source faces", list);
		MinecraftBlockModels.Geometry geometry5 = MinecraftBlockModels.Build("minecraft:grass_block");
		Check(!geometry5.IsEmpty && geometry5.mesh.vertexCount == 40 && geometry5.mesh.subMeshCount >= 3, "grass keeps source side overlay and texture layers", list);
		MinecraftBlockModels.Geometry geometry6 = MinecraftBlockModels.Build("minecraft:glass");
		Check(!geometry6.IsEmpty && geometry6.materials[0].shader.name == "Minecraft/SourceBlockTranslucent", "source forced-translucent glass shader", list);
		MinecraftBlockModels.Geometry geometry7 = MinecraftBlockModels.BuildItem("minecraft:oak_fence");
		MinecraftBlockModels.Geometry geometry8 = MinecraftBlockModels.Build("minecraft:oak_fence");
		Check(!geometry7.IsEmpty && !geometry8.IsEmpty && geometry7.mesh.vertexCount > geometry8.mesh.vertexCount, "inventory fence uses source inventory model", list);
		Check(MinecraftBlockItemVisuals.Geometry(new MinecraftItemStack("oak_door")) == null, "generated door item keeps source flat sprite", list);
		Check(Near(((Vector3)MinecraftBlockModels.GetHandTransform("minecraft:stone", left: false).GetColumn(0)).magnitude, 0.4f), "source first-person cube scale0.4", list);
		Texture texture = MinecraftBlockItemVisuals.Icon(new MinecraftItemStack("stone"));
		Check(texture != null && texture.width == 32 && texture.height == 32, "source cube GUI icon renders", list);
		string text = string.Join("\n", list);
		Directory.CreateDirectory("Temp/MinecraftValidation");
		File.WriteAllText("Temp/MinecraftValidation/block-visuals.txt", text);
		return text;
	}
}
