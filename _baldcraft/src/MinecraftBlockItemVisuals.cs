using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public static class MinecraftBlockItemVisuals
{
	private static Material straightAlpha;

	private static readonly HashSet<string> missing = new HashSet<string>();

	private static readonly Dictionary<Material, Material> iconMaterials = new Dictionary<Material, Material>();

	public static int GeneratedIconCount { get; private set; }

	public static int RendererBuildCount => MinecraftGuiIconRenderer.ResourceBuildCount;

	public static double LastGeometryMilliseconds { get; private set; }

	public static double LastRenderMilliseconds { get; private set; }

	public static double LastCopyMilliseconds { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetSession()
	{
		foreach (Material value in iconMaterials.Values)
		{
			if (value != null)
			{
				Object.Destroy(value);
			}
		}
		iconMaterials.Clear();
		missing.Clear();
		if (straightAlpha != null)
		{
			Object.Destroy(straightAlpha);
		}
		straightAlpha = null;
		GeneratedIconCount = 0;
	}

	public static Dictionary<string, string> State(MinecraftItemStack stack)
	{
		if (stack != null && MinecraftDecoratedPotModels.Supports(stack.id) && stack.components.TryGetValue("minecraft:pot_decorations", out var value))
		{
			return new Dictionary<string, string> { { "minecraft:pot_decorations", value } };
		}
		if (stack != null && MinecraftCopperStatueModels.Supports(stack.id) && stack.components.TryGetValue("minecraft:block_state", out var value2))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			{
				foreach (KeyValuePair<string, string> item in MinecraftCommandDispatcher.ComponentMap(value2))
				{
					dictionary[item.Key] = MinecraftCommandDispatcher.SnbtString(item.Value);
				}
				return dictionary;
			}
		}
		if (stack != null && MinecraftBanner.IsBanner(stack.id))
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			MinecraftBanner.CopyToState(stack, dictionary2);
			return dictionary2;
		}
		if (stack != null && stack.components != null && stack.components.TryGetValue("school:tile_uv", out var value3))
		{
			return new Dictionary<string, string> { { "school_uv", value3 } };
		}
		return null;
	}

	public static string Key(MinecraftItemStack stack)
	{
		if (stack == null)
		{
			return "minecraft:air";
		}
		string value;
		if (MinecraftDecoratedPotModels.Supports(stack.id))
		{
			return stack.id + ":" + (stack.components.TryGetValue("minecraft:pot_decorations", out value) ? value : "{}");
		}
		string value2;
		if (MinecraftCopperStatueModels.Supports(stack.id))
		{
			return stack.id + ":" + (stack.components.TryGetValue("minecraft:block_state", out value2) ? value2 : "");
		}
		string value3;
		if (MinecraftBanner.IsBanner(stack.id))
		{
			return stack.id + ":" + ((stack.components != null && stack.components.TryGetValue("minecraft:banner_patterns", out value3)) ? value3 : "[]");
		}
		string value4;
		return stack.id + ((stack.components != null && stack.components.TryGetValue("school:tile_uv", out value4)) ? (":" + value4) : "") + MinecraftItemTintTextures.AppearanceKey(stack);
	}

	public static MinecraftBlockModels.Geometry Geometry(MinecraftItemStack stack)
	{
		if (stack == null || stack.IsEmpty)
		{
			return null;
		}
		MinecraftBlockModels.Geometry geometry = MinecraftSchoolFurniture.ItemGeometry(stack.id);
		if (geometry != null)
		{
			return geometry;
		}
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(stack.id);
		if (minecraftBlockDefinition == null || minecraftBlockDefinition.blockClass == "SchoolDoor")
		{
			return null;
		}
		MinecraftBlockModels.Geometry geometry2 = MinecraftBlockModels.BuildItem(stack.id, State(stack));
		if (!geometry2.IsEmpty)
		{
			return geometry2;
		}
		return null;
	}

	public static Texture Icon(MinecraftItemStack stack, int pixels = 0)
	{
		if (stack == null || stack.IsEmpty || MinecraftBlockCatalog.Get(stack.id) == null)
		{
			return null;
		}
		string text = Key(stack);
		if (missing.Contains(text))
		{
			return null;
		}
		if (MinecraftGuiIconRenderer.TryGet("block|" + text, out var icon, pixels))
		{
			return icon;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		MinecraftBlockModels.Geometry geometry = Geometry(stack);
		if (geometry == null)
		{
			missing.Add(text);
			return null;
		}
		LastGeometryMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
		Material[] array = new Material[geometry.materials.Length];
		Shader shader = Resources.Load<Shader>("MinecraftBlock");
		for (int i = 0; i < array.Length; i++)
		{
			Material material = geometry.materials[i];
			if (!(material == null))
			{
				Shader shader2 = ((material.shader != null && material.shader.name.StartsWith("Minecraft/SourceBlock")) ? material.shader : ((shader != null) ? shader : material.shader));
				if (!iconMaterials.TryGetValue(material, out array[i]) || array[i] == null)
				{
					array[i] = new Material(shader2)
					{
						hideFlags = HideFlags.HideAndDontSave
					};
					iconMaterials[material] = array[i];
				}
				array[i].mainTexture = material.mainTexture;
				array[i].mainTextureScale = material.mainTextureScale;
				array[i].mainTextureOffset = material.mainTextureOffset;
				if (material.HasProperty("_Color"))
				{
					array[i].color = material.color;
				}
			}
		}
		Matrix4x4 pose = MinecraftBlockModels.GetGuiTransform(stack.id) * Matrix4x4.Translate(-Vector3.one * 0.5f);
		stopwatch.Restart();
		icon = MinecraftGuiIconRenderer.Render("block|" + text, geometry.mesh, array, pose, javaView: true, pixels);
		LastRenderMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
		LastCopyMilliseconds = 0.0;
		GeneratedIconCount++;
		return icon;
	}

	public static RenderTexture CopyGuiTexture(RenderTexture source, string name)
	{
		if (straightAlpha == null)
		{
			straightAlpha = new Material(Resources.Load<Shader>("MinecraftIconStraightAlpha"))
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		RenderTexture renderTexture = new RenderTexture(source.width, source.height, 0, RenderTextureFormat.ARGB32)
		{
			name = name,
			filterMode = FilterMode.Point,
			hideFlags = HideFlags.HideAndDontSave
		};
		Graphics.Blit(source, renderTexture, straightAlpha);
		return renderTexture;
	}

	public static void Invalidate(string id)
	{
		missing.RemoveWhere((string key) => key == id || key.StartsWith(id + ":"));
		MinecraftGuiIconRenderer.Invalidate(id);
		MinecraftBlockModels.Invalidate(id);
	}
}
