using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftMobHeads
{
	private static readonly Dictionary<string, Mesh> parts = new Dictionary<string, Mesh>();

	private static readonly Dictionary<string, MinecraftBlockModels.Geometry> geometries = new Dictionary<string, MinecraftBlockModels.Geometry>();

	private static readonly Dictionary<string, ResourceRequest> pendingTextures = new Dictionary<string, ResourceRequest>();

	private static readonly Dictionary<string, Texture2D> loadedTextures = new Dictionary<string, Texture2D>();

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	public static string Kind(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		id = id.Replace("minecraft:", "").Replace("_wall_", "_");
		return id switch
		{
			"skeleton_skull" => "skeleton", 
			"wither_skeleton_skull" => "wither_skeleton", 
			"zombie_head" => "zombie", 
			"player_head" => "player", 
			"creeper_head" => "creeper", 
			"dragon_head" => "dragon", 
			"piglin_head" => "piglin", 
			_ => null, 
		};
	}

	public static bool Supports(string id)
	{
		return Kind(id) != null;
	}

	public static bool Animated(string id)
	{
		if (!(Kind(id) == "dragon"))
		{
			return Kind(id) == "piglin";
		}
		return true;
	}

	public static Matrix4x4 GuiTransform(string id)
	{
		bool flag = Kind(id) == "dragon";
		return Matrix4x4.TRS(flag ? (new Vector3(-2f, 2f, 0f) / 16f) : (new Vector3(0f, 3f, 0f) / 16f), Quaternion.AngleAxis(30f, Vector3.right) * Quaternion.AngleAxis(45f, Vector3.up), Vector3.one * (flag ? 0.6f : 1f));
	}

	public static Matrix4x4 HandTransform(string id, bool left, bool firstPerson = true)
	{
		if (firstPerson)
		{
			return Matrix4x4.identity;
		}
		bool flag = Kind(id) == "dragon";
		float num = ((!left) ? 1 : (-1));
		return Matrix4x4.TRS(flag ? (new Vector3(0f, -1f, 2f) / 16f) : (new Vector3(0f, 3f, 0f) / 16f), Quaternion.AngleAxis((!flag) ? 45 : 0, Vector3.right) * Quaternion.AngleAxis(num * (float)(flag ? 180 : 45), Vector3.up), Vector3.one * 0.5f);
	}

	private static string Model(string kind)
	{
		switch (kind)
		{
		default:
			return "skull_mob";
		case "player":
		case "zombie":
			return "skull_humanoid";
		case "piglin":
			return "skull_piglin";
		case "dragon":
			return "skull_dragon";
		}
	}

	private static string Texture(string kind)
	{
		if (!(kind == "dragon"))
		{
			if (!(kind == "player"))
			{
				return kind;
			}
			return "head_player";
		}
		return "ender_dragon";
	}

	public static bool PrepareIcon(string id)
	{
		string text = Kind(id);
		if (text == null)
		{
			return true;
		}
		string text2 = Texture(text);
		if (loadedTextures.ContainsKey(text2) || materials.ContainsKey(text2))
		{
			return true;
		}
		if (pendingTextures.TryGetValue(text2, out var value))
		{
			if (!value.isDone)
			{
				return false;
			}
			loadedTextures[text2] = value.asset as Texture2D;
			pendingTextures.Remove(text2);
			return true;
		}
		pendingTextures[text2] = Resources.LoadAsync<Texture2D>("MinecraftEntities/Textures/" + text2);
		return false;
	}

	private static Material Material(string kind)
	{
		string text = Texture(kind);
		if (materials.TryGetValue(text, out var value))
		{
			return value;
		}
		if (!loadedTextures.TryGetValue(text, out var value2))
		{
			value2 = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + text);
		}
		value = new Material(Resources.Load<Shader>("MinecraftEntity"))
		{
			name = "26.3 " + kind + " skull",
			mainTexture = value2
		};
		materials[text] = value;
		return value;
	}

	private static Mesh PartMesh(MinecraftEntityModels.Model model, MinecraftEntityModels.Part part)
	{
		string key = model.id + "/" + part.name;
		if (parts.TryGetValue(key, out var value))
		{
			return value;
		}
		value = MinecraftEntityModels.Build(model, part);
		Color[] array = new Color[value.vertexCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Color.white;
		}
		value.colors = array;
		parts[key] = value;
		return value;
	}

	private static string Value(Dictionary<string, string> state, string key, string fallback)
	{
		if (state == null || !state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static Vector3 Offset(float[] value)
	{
		return new Vector3(value[0], 0f - value[1], 0f - value[2]) / 16f;
	}

	private static Quaternion Rotation(float[] value)
	{
		return Quaternion.AngleAxis((0f - value[2]) * 57.29578f, Vector3.forward) * Quaternion.AngleAxis((0f - value[1]) * 57.29578f, Vector3.up) * Quaternion.AngleAxis(value[0] * 57.29578f, Vector3.right);
	}

	private static Matrix4x4 Pose(string id, Dictionary<string, string> state, bool item)
	{
		if (item)
		{
			return Matrix4x4.Translate(new Vector3(0.5f, 0f, 0.5f));
		}
		if (id.Contains("_wall_"))
		{
			Vector3 vector = MinecraftPlacementStates.Direction(Value(state, "facing", "north"));
			return Matrix4x4.TRS(new Vector3(0.5f, 0.25f, 0.5f) - vector * 0.25f, Quaternion.LookRotation(vector), Vector3.one);
		}
		int.TryParse(Value(state, "rotation", "0"), out var result);
		return Matrix4x4.TRS(new Vector3(0.5f, 0f, 0.5f), Quaternion.Euler(0f, 180f - (float)(result & 0xF) * 22.5f, 0f), Vector3.one);
	}

	private static Quaternion AnimatedRotation(string kind, string part, Quaternion original, float phase)
	{
		if (kind == "dragon" && part == "jaw")
		{
			return Quaternion.Euler((Mathf.Sin(phase * MathF.PI * 0.2f) + 1f) * 0.2f * 57.29578f, 0f, 0f);
		}
		if (kind == "piglin" && part == "left_ear")
		{
			return Quaternion.Euler(0f, 0f, (Mathf.Cos(phase * MathF.PI * 0.24f) + 2.5f) * 0.2f * 57.29578f);
		}
		if (kind == "piglin" && part == "right_ear")
		{
			return Quaternion.Euler(0f, 0f, (0f - (Mathf.Cos(phase * MathF.PI * 0.2f) + 2.5f)) * 0.2f * 57.29578f);
		}
		return original;
	}

	public static MinecraftBlockModels.Geometry Build(string id, Dictionary<string, string> state = null, bool item = false)
	{
		string text = Kind(id);
		if (text == null)
		{
			return null;
		}
		string text2 = id + (item ? "/item" : ("/world/" + Value(state, "facing", Value(state, "rotation", "0"))));
		if (geometries.TryGetValue(text2, out var value))
		{
			return value;
		}
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get(Model(text));
		if (model == null)
		{
			return new MinecraftBlockModels.Geometry
			{
				materials = Array.Empty<Material>()
			};
		}
		Dictionary<string, Matrix4x4> dictionary = new Dictionary<string, Matrix4x4>();
		List<CombineInstance> list = new List<CombineInstance>();
		Matrix4x4 matrix4x = Pose(id, state, item);
		MinecraftEntityModels.Part[] array = model.parts;
		foreach (MinecraftEntityModels.Part part in array)
		{
			Matrix4x4 value2;
			Matrix4x4 matrix4x2 = ((part.parent != null && dictionary.TryGetValue(part.parent, out value2)) ? value2 : matrix4x) * Matrix4x4.TRS(Offset(part.offset), AnimatedRotation(text, part.name, Rotation(part.rotation), 0f), Vector3.one * part.scale);
			dictionary[part.name] = matrix4x2;
			if (part.cubes.Length != 0)
			{
				list.Add(new CombineInstance
				{
					mesh = PartMesh(model, part),
					transform = matrix4x2
				});
			}
		}
		Mesh mesh = new Mesh
		{
			name = "26.3 skull " + text2
		};
		mesh.CombineMeshes(list.ToArray(), mergeSubMeshes: true, useMatrices: true);
		mesh.RecalculateBounds();
		MinecraftBlockModels.Geometry geometry = new MinecraftBlockModels.Geometry();
		geometry.mesh = mesh;
		geometry.materials = new Material[1] { Material(text) };
		value = geometry;
		geometries[text2] = value;
		return value;
	}

	public static GameObject Create(Transform parent, string id, Dictionary<string, string> state = null, float units = 1f)
	{
		GameObject gameObject = new GameObject("26.3 mob head " + id);
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one * units;
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get(Model(Kind(id)));
		if (model == null)
		{
			return gameObject;
		}
		Matrix4x4 matrix4x = Pose(id, state, item: false);
		gameObject.transform.localPosition = matrix4x.GetColumn(3);
		gameObject.transform.localPosition *= units;
		gameObject.transform.localRotation = matrix4x.rotation;
		Populate(gameObject.transform, id, model);
		if (Animated(id))
		{
			gameObject.AddComponent<MinecraftMobHeadAnimation>().Initialize(id, parent.GetComponent<MinecraftPlacedBlock>());
		}
		return gameObject;
	}

	private static void Populate(Transform root, string id, MinecraftEntityModels.Model model)
	{
		Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
		string kind = Kind(id);
		MinecraftEntityModels.Part[] array = model.parts;
		foreach (MinecraftEntityModels.Part part in array)
		{
			Transform transform = new GameObject(part.name).transform;
			transform.SetParent((part.parent != null && dictionary.TryGetValue(part.parent, out var value)) ? value : root, worldPositionStays: false);
			transform.localPosition = Offset(part.offset);
			transform.localRotation = AnimatedRotation(kind, part.name, Rotation(part.rotation), 0f);
			transform.localScale = Vector3.one * part.scale;
			dictionary[part.name] = transform;
			if (part.cubes.Length != 0)
			{
				transform.gameObject.AddComponent<MeshFilter>().sharedMesh = PartMesh(model, part);
				transform.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Material(kind);
			}
		}
	}

	public static void RefreshVisual(MinecraftPlacedBlock block)
	{
		Transform transform = block.transform.Find("26.3 mob head " + block.blockId);
		if (transform == null)
		{
			return;
		}
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get(Model(Kind(block.blockId)));
		if (model == null)
		{
			return;
		}
		MinecraftEntityModels.Part[] array = model.parts;
		foreach (MinecraftEntityModels.Part part in array)
		{
			if (part.cubes.Length == 0)
			{
				continue;
			}
			Transform transform2 = transform.Find(string.IsNullOrEmpty(part.parent) ? part.name : (part.parent + "/" + part.name));
			if (transform2 == null)
			{
				continue;
			}
			MeshFilter component = transform2.GetComponent<MeshFilter>();
			if (component == null)
			{
				continue;
			}
			Mesh mesh = PartMesh(model, part);
			if (!(component.sharedMesh == mesh))
			{
				component.sharedMesh = mesh;
				MeshRenderer component2 = transform2.GetComponent<MeshRenderer>();
				if (component2 != null)
				{
					component2.sharedMaterial = Material(Kind(block.blockId));
				}
			}
		}
	}

	public static GameObject CreateWorn(Transform head, string id)
	{
		GameObject gameObject = new GameObject("26.3 worn " + id);
		gameObject.transform.SetParent(head, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one * 1.1875f;
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get(Model(Kind(id)));
		if (model != null)
		{
			Populate(gameObject.transform, id, model);
		}
		if (Animated(id))
		{
			gameObject.AddComponent<MinecraftMobHeadAnimation>().Initialize(id, null);
		}
		return gameObject;
	}

	public static List<Bounds> Collision(string id, Dictionary<string, string> state)
	{
		return new List<Bounds> { Shape(id, state, outline: false) };
	}

	public static Bounds SelectionBounds(string id, Dictionary<string, string> state)
	{
		return Shape(id, state, outline: true);
	}

	private static Bounds Shape(string id, Dictionary<string, string> state, bool outline)
	{
		float num = ((Kind(id) == "piglin") ? 0.625f : 0.5f);
		Vector3 center;
		Vector3 size;
		if (id.Contains("_wall_"))
		{
			Vector3 vector = MinecraftPlacementStates.Direction(Value(state, "facing", "north"));
			center = new Vector3(0.5f, 0.5f, 0.5f) - vector * 0.25f;
			size = ((Mathf.Abs(vector.x) > 0.5f) ? new Vector3(0.5f, 0.5f, num) : new Vector3(num, 0.5f, 0.5f));
		}
		else
		{
			float num2 = ((outline && Kind(id) == "dragon") ? (17f / 32f) : 0.5f);
			center = new Vector3(0.5f, num2 * 0.5f, 0.5f);
			size = new Vector3(num, num2, num);
		}
		return new Bounds(center, size);
	}

	public static void Animate(Transform root, string id, float phase)
	{
		string text = Kind(id);
		Transform transform = root.Find("head");
		if (transform == null)
		{
			return;
		}
		if (text == "dragon")
		{
			Transform transform2 = transform.Find("jaw");
			if (transform2 != null)
			{
				transform2.localRotation = AnimatedRotation(text, "jaw", Quaternion.identity, phase);
			}
		}
		if (!(text == "piglin"))
		{
			return;
		}
		string[] array = new string[2] { "left_ear", "right_ear" };
		foreach (string text2 in array)
		{
			Transform transform3 = transform.Find(text2);
			if (transform3 != null)
			{
				transform3.localRotation = AnimatedRotation(text, text2, Quaternion.identity, phase);
			}
		}
	}

	public static bool TryUseNote(MinecraftPlacedBlock block, int slot = -1, Vector3? clickedNormal = null)
	{
		if (block == null || block.blockId != "minecraft:note_block")
		{
			return false;
		}
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		MinecraftInventory component = instance.GetComponent<MinecraftInventory>();
		MinecraftItemStack slot2 = component.GetSlot((slot < 0) ? component.selected : slot);
		if (clickedNormal.HasValue && clickedNormal.Value.y > 0.5f && Supports(slot2.id))
		{
			return false;
		}
		int.TryParse(Value(block.state, "note", "0"), out var result);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
		dictionary["note"] = ((result + 1) % 25).ToString();
		instance.GetComponent<MinecraftBlockWorld>().UpdatePlacedState(block, dictionary);
		PlayNote(block, player: true);
		return true;
	}

	public static void PlayNote(MinecraftPlacedBlock block, bool player = false)
	{
		if (block == null || block.blockId != "minecraft:note_block")
		{
			return;
		}
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		MinecraftPlacedBlock minecraftPlacedBlock = instance.GetComponent<MinecraftBlockWorld>().BlockAt(block.cell + Vector3Int.up);
		string text = Kind(minecraftPlacedBlock?.blockId);
		if (minecraftPlacedBlock != null && text == null)
		{
			return;
		}
		float pitch = 1f;
		if (!(text == "player"))
		{
			string eventId;
			if (text != null)
			{
				eventId = "block.note_block.imitate." + ((text == "dragon") ? "ender_dragon" : text);
			}
			else
			{
				int.TryParse(Value(block.state, "note", "0"), out var result);
				pitch = Mathf.Pow(2f, (float)(result - 12) / 12f);
				eventId = "block.note_block." + Value(block.state, "instrument", "harp");
			}
			Vector3 vector = MinecraftBlockWorld.CellOrigin(block.cell) + Vector3.one * 2.5f * 0.5f;
			MinecraftAudio.PlayAt(eventId, vector, 3f, pitch);
			MinecraftSculk.Emit(10, vector, player);
			instance.GetComponent<MinecraftEntityWorld>()?.NotifyAllayNoteBlock(vector);
		}
	}
}
