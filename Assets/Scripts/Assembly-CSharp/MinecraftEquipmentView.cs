using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(240)]
public sealed class MinecraftEquipmentView : MonoBehaviour
{
	private sealed class Part
	{
		public int slot;

		public string layer;

		public MeshRenderer renderer;

		public bool overlay;
	}

	private readonly List<Part> parts = new List<Part>();

	private readonly List<Mesh> meshes = new List<Mesh>();

	private readonly List<Material> materials = new List<Material>();

	private readonly Dictionary<Texture, Mesh> heldMeshes = new Dictionary<Texture, Mesh>();

	private readonly List<GameObject> objects = new List<GameObject>();

	private MinecraftInventory inventory;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private Transform model;

	private Transform body;

	private Transform leftWing;

	private Transform rightWing;

	private MinecraftModelAnimator modelAnimator;

	private MeshRenderer leftWingRenderer;

	private MeshRenderer rightWingRenderer;

	private readonly MeshRenderer[] held = new MeshRenderer[2];

	private readonly Material[] heldMaterials = new Material[2];

	private readonly Dictionary<string, Mesh> heldBlockMeshes = new Dictionary<string, Mesh>();

	private readonly string[] heldAppearance = new string[2];

	private MinecraftCombat combat;

	private string fingerprint;

	private readonly Dictionary<string, GameObject> wornHeads = new Dictionary<string, GameObject>();

	private int lastTick;

	private Vector3 wingRotation;

	private Vector3 oldWingRotation;

	public int VisualVersion { get; private set; }

	public Transform Model => model;

	private void Awake()
	{
		inventory = GetComponent<MinecraftInventory>();
		manager = GetComponent<MinecraftIntegrationManager>();
		motor = GetComponent<MinecraftPlayerController>();
		combat = GetComponent<MinecraftCombat>();
	}

	private void Initialize()
	{
		if (model != null)
		{
			return;
		}
		MinecraftRigFollower minecraftRigFollower = UnityEngine.Object.FindObjectOfType<MinecraftRigFollower>();
		if (minecraftRigFollower == null)
		{
			return;
		}
		model = minecraftRigFollower.transform.Find("MinecraftPlayerModel");
		if (model == null)
		{
			return;
		}
		modelAnimator = model.GetComponent<MinecraftModelAnimator>();
		body = model.Find("Body");
		Add(39, "Head", 8, 8, 8, 0, 0, 1f, bottomPivot: true, mirror: false);
		Add(39, "Head", 8, 8, 8, 32, 0, 1.5f, bottomPivot: true, mirror: false);
		Add(38, "Body", 8, 12, 4, 16, 16, 1f, bottomPivot: false, mirror: false);
		Add(38, "RightArm", 4, 12, 4, 40, 16, 1f, bottomPivot: false, mirror: false);
		Add(38, "LeftArm", 4, 12, 4, 40, 16, 1f, bottomPivot: false, mirror: true);
		Add(37, "Body", 8, 12, 4, 16, 16, 0.5f, bottomPivot: false, mirror: false);
		Add(37, "RightLeg", 4, 12, 4, 0, 16, 0.4f, bottomPivot: false, mirror: false);
		Add(37, "LeftLeg", 4, 12, 4, 0, 16, 0.4f, bottomPivot: false, mirror: true);
		Add(36, "RightLeg", 4, 12, 4, 0, 16, 0.9f, bottomPivot: false, mirror: false);
		Add(36, "LeftLeg", 4, 12, 4, 0, 16, 0.9f, bottomPivot: false, mirror: true);
		CreateWings();
		Transform transform = model.Find("Head");
		if (transform != null)
		{
			string[] array = new string[7] { "skeleton_skull", "wither_skeleton_skull", "zombie_head", "player_head", "creeper_head", "dragon_head", "piglin_head" };
			foreach (string text in array)
			{
				string text2 = "minecraft:" + text;
				GameObject gameObject = MinecraftMobHeads.CreateWorn(transform, text2);
				gameObject.SetActive(value: false);
				wornHeads[text2] = gameObject;
				objects.Add(gameObject);
			}
		}
		for (int j = 0; j < 2; j++)
		{
			Transform transform2 = model.Find((j == 0) ? "RightArm" : "LeftArm");
			if (!(transform2 == null))
			{
				GameObject gameObject2 = new GameObject((j == 0) ? "MinecraftMainHand" : "MinecraftOffhand");
				objects.Add(gameObject2);
				gameObject2.transform.SetParent(transform2, worldPositionStays: false);
				gameObject2.AddComponent<MeshFilter>();
				held[j] = gameObject2.AddComponent<MeshRenderer>();
				heldMaterials[j] = MaterialFor(null, Color.white);
				held[j].sharedMaterial = heldMaterials[j];
				held[j].enabled = false;
			}
		}
	}

	private Material MaterialFor(Texture texture, Color color)
	{
		Shader shader = Resources.Load<Shader>("MinecraftHeldItem");
		Material material = new Material((shader != null) ? shader : Shader.Find("Sprites/Default"));
		material.mainTexture = texture;
		material.color = color;
		materials.Add(material);
		return material;
	}

	private void Add(int slot, string bone, int width, int height, int depth, int tx, int ty, float deformation, bool bottomPivot, bool mirror)
	{
		Transform transform = model.Find(bone);
		if (!(transform == null))
		{
			Mesh mesh = PartMesh(width, height, depth, tx, ty, deformation, bottomPivot, mirror);
			meshes.Add(mesh);
			for (int i = 0; i < 2; i++)
			{
				GameObject gameObject = new GameObject("MinecraftArmor" + slot + ((i == 0) ? "" : "Overlay"));
				objects.Add(gameObject);
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = MaterialFor(null, Color.white);
				meshRenderer.enabled = false;
				parts.Add(new Part
				{
					slot = slot,
					layer = ((slot == 37) ? "humanoid_leggings" : "humanoid"),
					renderer = meshRenderer,
					overlay = (i == 1)
				});
			}
		}
	}

	private void CreateWings()
	{
		if (body == null)
		{
			return;
		}
		Texture texture = Resources.Load<Texture2D>("MinecraftItems/equipment_wings_elytra");
		for (int i = 0; i < 2; i++)
		{
			GameObject gameObject = new GameObject((i == 0) ? "MinecraftLeftWing" : "MinecraftRightWing");
			objects.Add(gameObject);
			gameObject.transform.SetParent(body, worldPositionStays: false);
			Mesh mesh = PartMesh(10, 20, 2, 22, 0, 1f, bottomPivot: false, i == 1);
			Vector3[] vertices = mesh.vertices;
			for (int j = 0; j < vertices.Length; j++)
			{
				vertices[j].x += (float)((i == 0) ? (-5) : 5) / 16f;
				vertices[j].z -= 0.0625f;
			}
			mesh.vertices = vertices;
			mesh.RecalculateBounds();
			meshes.Add(mesh);
			gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = MaterialFor(texture, Color.white);
			meshRenderer.enabled = false;
			if (i == 0)
			{
				leftWing = gameObject.transform;
				leftWingRenderer = meshRenderer;
			}
			else
			{
				rightWing = gameObject.transform;
				rightWingRenderer = meshRenderer;
			}
		}
	}

	public void Refresh()
	{
		Initialize();
		if (model == null || inventory == null || manager == null)
		{
			return;
		}
		string text = manager.isMinecraftMode + ":" + manager.isSpectator;
		int[] obj = new int[6] { 36, 37, 38, 39, 0, 40 };
		obj[4] = inventory.selected;
		int[] array = obj;
		foreach (int slot in array)
		{
			MinecraftItemStack slot2 = inventory.GetSlot(slot);
			text = text + ":" + MinecraftBlockItemVisuals.Key(slot2) + ":" + slot2.count;
		}
		if (text == fingerprint)
		{
			return;
		}
		fingerprint = text;
		int i = VisualVersion + 1;
		VisualVersion = i;
		bool flag = manager.isMinecraftMode && !manager.isSpectator;
		foreach (Part part in parts)
		{
			MinecraftItemStack slot3 = inventory.GetSlot(part.slot);
			MinecraftItemDefinition definition = slot3.Definition;
			bool flag2 = flag && !slot3.IsEmpty && definition != null && definition.armor > 0f && definition.equipmentSlot == part.slot;
			string text2 = ((definition != null) ? definition.id.Replace("minecraft:", "").Split('_')[0] : "");
			if (text2 == "golden")
			{
				text2 = "gold";
			}
			if (text2 == "turtle")
			{
				text2 = "turtle_scute";
			}
			if (part.overlay && text2 != "leather")
			{
				flag2 = false;
			}
			Texture texture = (flag2 ? Resources.Load<Texture2D>("MinecraftItems/equipment_" + part.layer + "_" + text2 + (part.overlay ? "_overlay" : "")) : null);
			part.renderer.enabled = flag2 && texture != null;
			if (part.renderer.enabled)
			{
				part.renderer.sharedMaterial.mainTexture = texture;
				part.renderer.sharedMaterial.color = ((text2 == "leather" && !part.overlay) ? LeatherColor(slot3) : Color.white);
			}
		}
		bool flag3 = flag && !inventory.GetSlot(38).IsEmpty && inventory.GetSlot(38).Definition != null && inventory.GetSlot(38).Definition.elytra;
		if (leftWingRenderer != null)
		{
			leftWingRenderer.enabled = flag3;
		}
		if (rightWingRenderer != null)
		{
			rightWingRenderer.enabled = flag3;
		}
		MinecraftItemStack slot4 = inventory.GetSlot(39);
		string text3 = (MinecraftMobHeads.Supports(slot4.id) ? slot4.id : null);
		foreach (KeyValuePair<string, GameObject> wornHead in wornHeads)
		{
			wornHead.Value.SetActive(flag && wornHead.Key == text3);
		}
		UpdateHeld(0, inventory.Held, flag);
		UpdateHeld(1, inventory.Offhand, flag);
	}

	private static Color LeatherColor(MinecraftItemStack stack)
	{
		return MinecraftItemTintTextures.ColorOf(MinecraftItemTintTextures.DyedColor(stack));
	}

	private void UpdateHeld(int side, MinecraftItemStack stack, bool visible)
	{
		MeshRenderer meshRenderer = held[side];
		if (meshRenderer == null)
		{
			return;
		}
		string text = ((combat != null && combat.IsUsing && combat.UsingSlot == ((side == 0) ? inventory.selected : 40)) ? combat.UsingKind : null);
		MinecraftItemUse component = inventory.GetComponent<MinecraftItemUse>();
		if (text == null && component != null && component.IsTootingInstrument && component.UsingSlot == ((side == 0) ? inventory.selected : 40))
		{
			text = "toot_horn";
		}
		string text2 = (stack.IsEmpty ? null : MinecraftHeldItemView.ModelFor(stack, text, (combat != null) ? combat.UseTicks : 0));
		string text3 = visible + ":" + text2 + ":" + MinecraftBlockItemVisuals.Key(stack);
		if (heldAppearance[side] == text3)
		{
			return;
		}
		if (!visible || stack.IsEmpty)
		{
			meshRenderer.enabled = false;
			heldAppearance[side] = text3;
			return;
		}
		MinecraftBlockModels.Geometry geometry = MinecraftBlockItemVisuals.Geometry(stack);
		MinecraftItemDefinition definition = stack.Definition;
		bool flag = definition?.shield ?? false;
		bool flag2 = definition?.trident ?? false;
		Texture2D texture2D = ((stack.IsEmpty || geometry != null) ? null : (flag ? MinecraftItemTintTextures.ShieldTexture(stack) : (flag2 ? MinecraftSpecialItemModels.TridentTexture : (MinecraftItemTintTextures.Texture(stack, text2) ?? MinecraftItemModels.Texture(text2) ?? (MinecraftItemRegistry.WorldSprite(stack) as Texture2D)))));
		meshRenderer.enabled = visible && (texture2D != null || geometry != null);
		if (!meshRenderer.enabled)
		{
			return;
		}
		string key = side + ":" + text2 + ":" + MinecraftBlockItemVisuals.Key(stack);
		if (!heldBlockMeshes.TryGetValue(key, out var value))
		{
			Mesh value2;
			if (geometry != null)
			{
				value2 = geometry.mesh;
			}
			else if (flag)
			{
				value2 = MinecraftSpecialItemModels.ShieldMesh;
			}
			else if (flag2)
			{
				value2 = MinecraftSpecialItemModels.TridentMesh;
			}
			else if (!heldMeshes.TryGetValue(texture2D, out value2))
			{
				value2 = MinecraftHeldItemView.BuildMesh(texture2D);
				heldMeshes[texture2D] = value2;
			}
			Matrix4x4 matrix4x = ThirdPersonPose(stack, side == 1, text2, geometry != null);
			value = UnityEngine.Object.Instantiate(value2);
			value.name = "26.3 third person " + stack.id;
			Vector3[] vertices = value.vertices;
			Vector3[] normals = value.normals;
			Matrix4x4 transpose = matrix4x.inverse.transpose;
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] = matrix4x.MultiplyPoint3x4(vertices[i]);
				normals[i] = transpose.MultiplyVector(normals[i]).normalized;
			}
			value.vertices = vertices;
			value.normals = normals;
			if (matrix4x.determinant < 0f)
			{
				for (int j = 0; j < value.subMeshCount; j++)
				{
					int[] triangles = value.GetTriangles(j);
					for (int k = 0; k < triangles.Length; k += 3)
					{
						int num = triangles[k + 1];
						triangles[k + 1] = triangles[k + 2];
						triangles[k + 2] = num;
					}
					value.SetTriangles(triangles, j);
				}
			}
			value.RecalculateBounds();
			heldBlockMeshes[key] = value;
			meshes.Add(value);
		}
		meshRenderer.GetComponent<MeshFilter>().sharedMesh = value;
		meshRenderer.sharedMaterials = ((geometry != null) ? geometry.materials : new Material[1] { heldMaterials[side] });
		if (geometry == null)
		{
			heldMaterials[side].mainTexture = texture2D;
		}
		meshRenderer.transform.localPosition = Vector3.zero;
		meshRenderer.transform.localRotation = Quaternion.identity;
		meshRenderer.transform.localScale = Vector3.one;
		heldAppearance[side] = text3;
		int visualVersion = VisualVersion + 1;
		VisualVersion = visualVersion;
	}

	public static Matrix4x4 ThirdPersonPose(MinecraftItemStack stack, bool left, string modelId, bool block)
	{
		int num = ((!left) ? 1 : (-1));
		Matrix4x4 result = Matrix4x4.Translate(new Vector3((float)(-num) / 16f, -0.125f, 0f)) * Matrix4x4.Scale(-Vector3.one) * Matrix4x4.Rotate(Quaternion.AngleAxis(-90f, Vector3.right) * Quaternion.AngleAxis(180f, Vector3.up)) * Matrix4x4.Translate(new Vector3((float)num / 16f, 0.125f, -0.625f)) * (block ? MinecraftBlockModels.GetHandTransform(stack.id, left, firstPerson: false) : MinecraftItemModels.DisplayTransform(modelId, left, firstPerson: false));
		MinecraftItemDefinition definition = stack.Definition;
		bool flag = definition != null && (definition.shield || definition.trident);
		if (block | flag)
		{
			result *= Matrix4x4.Translate(-Vector3.one * 0.5f);
		}
		if (flag)
		{
			result *= Matrix4x4.Scale(new Vector3(1f, 1f, -1f));
		}
		return result;
	}

	private void LateUpdate()
	{
		Refresh();
		if (modelAnimator != null && !model.gameObject.activeInHierarchy)
		{
			modelAnimator.RefreshPose();
		}
		if (inventory != null && manager != null && model != null)
		{
			bool visible = manager.isMinecraftMode && !manager.isSpectator;
			UpdateHeld(0, inventory.Held, visible);
			UpdateHeld(1, inventory.Offhand, visible);
		}
		if (leftWing == null || motor == null || motor.Simulation == null)
		{
			return;
		}
		MinecraftPhysics simulation = motor.Simulation;
		int num = Mathf.Clamp(simulation.ticks - lastTick, 0, 100);
		if (simulation.ticks < lastTick)
		{
			wingRotation = (oldWingRotation = Vector3.zero);
			num = 1;
		}
		lastTick = simulation.ticks;
		for (int i = 0; i < num; i++)
		{
			oldWingRotation = wingRotation;
			Vector3 vector;
			if (simulation.gliding)
			{
				float t = ((simulation.velocity.y < 0.0 && simulation.velocity.LengthSquared > 0.0) ? (1f - (float)Math.Pow((0.0 - simulation.velocity.y) / Math.Sqrt(simulation.velocity.LengthSquared), 1.5)) : 1f);
				vector = new Vector3(Mathf.Lerp(15f, 20f, t), 0f, Mathf.Lerp(-15f, -90f, t));
			}
			else
			{
				vector = (motor.isSneaking ? new Vector3(40f, 5f, -45f) : new Vector3(15f, 0f, -15f));
			}
			wingRotation += (vector - wingRotation) * 0.3f;
		}
		Vector3 vector2 = Vector3.Lerp(oldWingRotation, wingRotation, motor.RenderAlpha);
		leftWing.localRotation = Quaternion.Euler(vector2.x, 0f - vector2.y, 0f - vector2.z);
		rightWing.localRotation = Quaternion.Euler(vector2.x, vector2.y, vector2.z);
		float y = (motor.isSneaking ? (-0.1875f) : 0f);
		leftWing.localPosition = new Vector3(0.3125f, y, -0.125f);
		rightWing.localPosition = new Vector3(-0.3125f, y, -0.125f);
	}

	public static Mesh PartMesh(int w, int h, int d, int tx, int ty, float expand, bool bottomPivot, bool mirror)
	{
		float num = ((float)w / 2f + expand) / 16f;
		float num2 = ((float)d / 2f + expand) / 16f;
		float y = (bottomPivot ? ((float)h + expand) : expand) / 16f;
		float y2 = (bottomPivot ? (0f - expand) : ((float)(-h) - expand)) / 16f;
		Vector3[] vertices = new Vector3[24]
		{
			new Vector3(0f - num, y, num2),
			new Vector3(num, y, num2),
			new Vector3(0f - num, y2, num2),
			new Vector3(num, y2, num2),
			new Vector3(num, y, 0f - num2),
			new Vector3(0f - num, y, 0f - num2),
			new Vector3(num, y2, 0f - num2),
			new Vector3(0f - num, y2, 0f - num2),
			new Vector3(0f - num, y, 0f - num2),
			new Vector3(num, y, 0f - num2),
			new Vector3(0f - num, y, num2),
			new Vector3(num, y, num2),
			new Vector3(0f - num, y2, num2),
			new Vector3(num, y2, num2),
			new Vector3(0f - num, y2, 0f - num2),
			new Vector3(num, y2, 0f - num2),
			new Vector3(0f - num, y, 0f - num2),
			new Vector3(0f - num, y, num2),
			new Vector3(0f - num, y2, 0f - num2),
			new Vector3(0f - num, y2, num2),
			new Vector3(num, y, num2),
			new Vector3(num, y, 0f - num2),
			new Vector3(num, y2, num2),
			new Vector3(num, y2, 0f - num2)
		};
		int[] array = new int[36];
		Vector2[] uv = new Vector2[24];
		for (int i = 0; i < 6; i++)
		{
			int num3 = i * 4;
			int num4 = i * 6;
			array[num4] = num3;
			array[num4 + 1] = num3 + 2;
			array[num4 + 2] = num3 + 1;
			array[num4 + 3] = num3 + 1;
			array[num4 + 4] = num3 + 2;
			array[num4 + 5] = num3 + 3;
		}
		Action<int, int, int, int, int> action = (int start, int u, int t, int width, int height) =>
		{
			float num5 = (float)u / 64f;
			float num6 = (float)(u + width) / 64f;
			float y3 = 1f - (float)(t + height) / 32f;
			float y4 = 1f - (float)t / 32f;
			uv[start] = new Vector2(mirror ? num5 : num6, y4);
			uv[start + 1] = new Vector2(mirror ? num6 : num5, y4);
			uv[start + 2] = new Vector2(mirror ? num5 : num6, y3);
			uv[start + 3] = new Vector2(mirror ? num6 : num5, y3);
		};
		action(0, tx + d, ty + d, w, h);
		action(4, tx + d + w + d, ty + d, w, h);
		action(8, tx + d, ty, w, d);
		action(12, tx + d + w, ty, w, d);
		action(16, tx + d + w, ty + d, d, h);
		action(20, tx, ty + d, d, h);
		Mesh mesh = new Mesh();
		mesh.name = "26.3 equipment cuboid";
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = array;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	private void OnDestroy()
	{
		foreach (GameObject @object in objects)
		{
			if (@object != null)
			{
				UnityEngine.Object.Destroy(@object);
			}
		}
		foreach (Mesh mesh in meshes)
		{
			if (mesh != null)
			{
				UnityEngine.Object.Destroy(mesh);
			}
		}
		foreach (Mesh value in heldMeshes.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		foreach (Material material in materials)
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
			}
		}
	}
}
