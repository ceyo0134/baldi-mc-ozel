using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(300)]
public class MinecraftHeldItemView : MonoBehaviour
{
	private MinecraftIntegrationManager manager;

	private MinecraftInventory inventory;

	private MinecraftPlayerController motor;

	private MinecraftCombat combat;

	private MinecraftItemUse use;

	private Transform projection;

	private readonly Transform[] objects = new Transform[2];

	private readonly Material[] materials = new Material[2];

	private readonly string[] shown = new string[2];

	private readonly MinecraftItemStack[] visibleItems = new MinecraftItemStack[2]
	{
		new MinecraftItemStack(),
		new MinecraftItemStack()
	};

	private readonly float[] height = new float[2];

	private readonly float[] oldHeight = new float[2];

	private readonly Dictionary<Texture, Mesh> meshes = new Dictionary<Texture, Mesh>();

	private readonly Mesh[] posedMeshes = new Mesh[2];

	private readonly Vector3[][] sourceVertices = new Vector3[2][];

	private readonly Vector3[][] sourceNormals = new Vector3[2][];

	private readonly Vector3[][] posedVertices = new Vector3[2][];

	private readonly Vector3[][] posedNormals = new Vector3[2][];

	private int lastTick = -1;

	private int itemSwapTicks;

	private string lastMainId;

	private bool wasActive;

	private static bool missingTextureReported;

	public Matrix4x4 MainHandMatrix { get; private set; }

	public Matrix4x4 OffHandMatrix { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetMeshDiagnostics()
	{
		missingTextureReported = false;
	}

	private void Start()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		inventory = GetComponent<MinecraftInventory>();
		motor = GetComponent<MinecraftPlayerController>();
		combat = GetComponent<MinecraftCombat>();
		use = GetComponent<MinecraftItemUse>();
	}

	private void Initialize()
	{
		if (!(projection != null) && !(manager.minecraftCamera == null))
		{
			projection = new GameObject("HeldItemProjection").transform;
			projection.SetParent(manager.minecraftCamera.transform, worldPositionStays: false);
			for (int i = 0; i < 2; i++)
			{
				GameObject gameObject = new GameObject((i == 0) ? "MainHandItem" : "OffhandItem", typeof(MeshFilter), typeof(MeshRenderer));
				objects[i] = gameObject.transform;
				objects[i].SetParent(projection, worldPositionStays: false);
				materials[i] = new Material(Resources.Load<Shader>("MinecraftHeldItem"));
				gameObject.GetComponent<MeshRenderer>().sharedMaterial = materials[i];
			}
			MinecraftFirstPersonRenderer.Ensure(manager.minecraftCamera.GetComponent<MinecraftCamera>())?.Register(projection);
		}
	}

	private void TickEquipment()
	{
		itemSwapTicks++;
		if (lastMainId != inventory.Held.id)
		{
			lastMainId = inventory.Held.id;
			itemSwapTicks = 0;
		}
		for (int i = 0; i < 2; i++)
		{
			oldHeight[i] = height[i];
			MinecraftItemStack minecraftItemStack = ((i == 0) ? inventory.Held : inventory.Offhand);
			if (MatchesIgnoringDamage(visibleItems[i], minecraftItemStack))
			{
				visibleItems[i] = minecraftItemStack;
			}
			float num = Mathf.Clamp01((float)(itemSwapTicks + 1) * ((combat != null) ? combat.AttackSpeed : 4f) / 20f);
			float num2 = ((visibleItems[i] != minecraftItemStack) ? 0f : ((i == 0) ? (num * num * num) : 1f));
			height[i] += Mathf.Clamp(num2 - height[i], -0.4f, 0.4f);
			if (height[i] < 0.1f)
			{
				visibleItems[i] = minecraftItemStack;
			}
		}
	}

	private static bool MatchesIgnoringDamage(MinecraftItemStack a, MinecraftItemStack b)
	{
		if (a == b || (a.IsEmpty && b.IsEmpty))
		{
			return true;
		}
		if (a.id != b.id || a.count != b.count)
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = a.Clone();
		MinecraftItemStack minecraftItemStack2 = b.Clone();
		minecraftItemStack.damage = (minecraftItemStack2.damage = 0);
		minecraftItemStack.components.Remove("minecraft:damage");
		minecraftItemStack2.components.Remove("minecraft:damage");
		return minecraftItemStack.CanStackWith(minecraftItemStack2);
	}

	private bool RenderHand(int side)
	{
		int num;
		int num2;
		if (combat != null)
		{
			num = (combat.IsUsing ? 1 : 0);
			if (num != 0)
			{
				num2 = combat.UsingSlot;
				goto IL_0055;
			}
		}
		else
		{
			num = 0;
		}
		num2 = ((use != null && use.IsConsuming) ? use.UsingSlot : (-1));
		goto IL_0055;
		IL_0055:
		int num3 = num2;
		if (num != 0 && (combat.UsingKind == "bow" || combat.UsingKind == "crossbow"))
		{
			return side == ((num3 == 40) ? 1 : 0);
		}
		bool flag = inventory.Held.Definition != null && inventory.Held.Definition.crossbow && inventory.Held.components.ContainsKey("minecraft:charged_projectiles");
		bool flag2 = inventory.Offhand.Definition != null && inventory.Offhand.Definition.crossbow && inventory.Offhand.components.ContainsKey("minecraft:charged_projectiles");
		if (side != 0)
		{
			if (!((num3 < 0) & flag))
			{
				return !((num3 >= 0 && num3 != 40) & flag2);
			}
			return false;
		}
		return true;
	}

	public static string ModelFor(MinecraftItemStack stack, string usingKind, float timeHeld)
	{
		MinecraftItemDefinition definition = stack.Definition;
		if (definition == null)
		{
			return null;
		}
		if (stack.id == "minecraft:goat_horn")
		{
			if (!(usingKind == "toot_horn"))
			{
				return "item/goat_horn";
			}
			return "item/tooting_goat_horn";
		}
		if (definition.shield)
		{
			if (!(usingKind == "shield"))
			{
				return "item/shield";
			}
			return "item/shield_blocking";
		}
		if (definition.trident)
		{
			if (!(usingKind == "trident"))
			{
				return "item/trident_in_hand";
			}
			return "item/trident_throwing";
		}
		if (definition.bow && usingKind == "bow")
		{
			return "item/bow_pulling_" + ((timeHeld * 0.05f >= 0.9f) ? 2 : ((timeHeld * 0.05f >= 0.65f) ? 1 : 0));
		}
		if (definition.crossbow)
		{
			if (stack.components.TryGetValue("minecraft:charged_projectiles", out var value))
			{
				if (!value.Contains("firework"))
				{
					return "item/crossbow_arrow";
				}
				return "item/crossbow_firework";
			}
			if (usingKind == "crossbow")
			{
				float num = timeHeld / (float)Mathf.Max(1, 25 - 5 * stack.GetEnchantment("quick_charge"));
				return "item/crossbow_pulling_" + ((num >= 1f) ? 2 : ((num >= 0.58f) ? 1 : 0));
			}
			return "item/crossbow";
		}
		return definition.modelId ?? "item/generated";
	}

	private void LateUpdate()
	{
		if (manager == null || inventory == null)
		{
			return;
		}
		if (!manager.isMinecraftMode)
		{
			wasActive = false;
			if (projection != null)
			{
				projection.gameObject.SetActive(value: false);
			}
			return;
		}
		Initialize();
		if (projection == null)
		{
			return;
		}
		int num = ((motor.Simulation != null) ? motor.Simulation.ticks : 0);
		if (!wasActive)
		{
			wasActive = true;
			lastTick = num - 1;
			itemSwapTicks = 0;
			lastMainId = null;
			for (int i = 0; i < 2; i++)
			{
				height[i] = (oldHeight[i] = 0f);
				visibleItems[i] = new MinecraftItemStack();
			}
		}
		int num2 = Mathf.Clamp(num - lastTick, 0, 100);
		lastTick = num;
		for (int j = 0; j < num2; j++)
		{
			TickEquipment();
		}
		MinecraftCamera component = manager.minecraftCamera.GetComponent<MinecraftCamera>();
		bool flag = component.currentPerspective == MinecraftCamera.CameraPerspective.FirstPerson && !manager.isSpectator;
		projection.gameObject.SetActive(flag);
		if (!flag)
		{
			return;
		}
		float num3 = Mathf.Tan(manager.minecraftCamera.fieldOfView * (MathF.PI / 180f) / 2f) / Mathf.Tan(0.61086524f);
		projection.localScale = new Vector3(num3, num3, 1f);
		float renderAlpha = motor.RenderAlpha;
		for (int k = 0; k < 2; k++)
		{
			MinecraftItemStack minecraftItemStack = visibleItems[k];
			MinecraftItemDefinition definition = minecraftItemStack.Definition;
			bool flag2 = RenderHand(k);
			bool flag3 = false;
			string text = null;
			float timeHeld = 0f;
			int duration = 32;
			int num4 = ((k == 0) ? inventory.selected : 40);
			if (combat != null && combat.IsUsing && combat.UsingSlot == num4 && minecraftItemStack == inventory.GetSlot(num4))
			{
				text = combat.UsingKind;
				timeHeld = (float)combat.UseTicks + renderAlpha - 1f;
				flag3 = true;
			}
			else if (use != null && use.IsConsuming && use.UsingSlot == num4 && minecraftItemStack == inventory.GetSlot(num4))
			{
				text = use.UsingKind ?? "eat";
				timeHeld = (float)use.UseTicks + renderAlpha - 1f;
				duration = use.UseDurationTicks;
				flag3 = true;
			}
			string text2 = (minecraftItemStack.IsEmpty ? null : ModelFor(minecraftItemStack, text, timeHeld));
			MinecraftBlockModels.Geometry geometry = MinecraftBlockItemVisuals.Geometry(minecraftItemStack);
			bool flag4 = geometry != null;
			Texture2D texture2D = (minecraftItemStack.IsEmpty ? null : (flag4 ? null : ((definition != null && definition.shield) ? MinecraftItemTintTextures.ShieldTexture(minecraftItemStack) : ((definition != null && definition.trident) ? MinecraftSpecialItemModels.TridentTexture : (MinecraftItemTintTextures.Texture(minecraftItemStack, text2) ?? MinecraftItemModels.Texture(text2) ?? (MinecraftItemRegistry.WorldSprite(minecraftItemStack) as Texture2D))))));
			bool flag5 = flag2 && !minecraftItemStack.IsEmpty && (flag4 || texture2D != null);
			objects[k].gameObject.SetActive(flag5);
			if (k == 0)
			{
				Transform transform = manager.minecraftCamera.transform.Find("HandProjection/FirstPersonHand");
				if (transform != null)
				{
					transform.gameObject.SetActive(flag2 && !flag5 && !GetComponent<MinecraftPlayerEffects>().Has("invisibility"));
				}
			}
			if (!flag5)
			{
				continue;
			}
			string text3 = text2 + ":" + MinecraftBlockItemVisuals.Key(minecraftItemStack);
			if (shown[k] != text3)
			{
				Mesh value;
				if (flag4)
				{
					value = geometry.mesh;
				}
				else if (definition != null && definition.shield)
				{
					value = MinecraftSpecialItemModels.ShieldMesh;
				}
				else if (definition != null && definition.trident)
				{
					value = MinecraftSpecialItemModels.TridentMesh;
				}
				else if (!meshes.TryGetValue(texture2D, out value))
				{
					value = BuildMesh(texture2D);
					meshes[texture2D] = value;
				}
				if (posedMeshes[k] != null)
				{
					UnityEngine.Object.Destroy(posedMeshes[k]);
				}
				posedMeshes[k] = UnityEngine.Object.Instantiate(value);
				posedMeshes[k].name = "Minecraft posed item";
				posedMeshes[k].MarkDynamic();
				if (flag4)
				{
					for (int l = 0; l < posedMeshes[k].subMeshCount; l++)
					{
						int[] triangles = posedMeshes[k].GetTriangles(l);
						for (int m = 0; m < triangles.Length; m += 3)
						{
							int num5 = triangles[m + 1];
							triangles[m + 1] = triangles[m + 2];
							triangles[m + 2] = num5;
						}
						posedMeshes[k].SetTriangles(triangles, l);
					}
				}
				sourceVertices[k] = value.vertices;
				sourceNormals[k] = value.normals;
				posedVertices[k] = new Vector3[value.vertexCount];
				posedNormals[k] = new Vector3[value.vertexCount];
				objects[k].GetComponent<MeshFilter>().sharedMesh = posedMeshes[k];
				objects[k].GetComponent<MeshRenderer>().sharedMaterials = (flag4 ? geometry.materials : new Material[1] { materials[k] });
				if (!flag4)
				{
					materials[k].mainTexture = texture2D;
				}
				shown[k] = text3;
			}
			float equip = (definition?.swapAnimationScale ?? 1f) * (1f - Mathf.Lerp(oldHeight[k], height[k], renderAlpha));
			float attack = ((k == 0) ? motor.swingProgress : 0f);
			Matrix4x4 matrix4x = SourcePose(minecraftItemStack, k == 1, equip, attack, flag3 ? text : null, timeHeld, duration);
			matrix4x *= (flag4 ? MinecraftBlockModels.GetHandTransform(minecraftItemStack.id, k == 1) : MinecraftItemModels.DisplayTransform(text2, k == 1));
			if (flag4 || (definition != null && (definition.shield || definition.trident)))
			{
				matrix4x *= T(-0.5f, -0.5f, -0.5f);
			}
			Matrix4x4 matrix4x2 = Matrix4x4.Scale(new Vector3(1f, 1f, -1f));
			Matrix4x4 matrix4x3 = component.FirstPersonMotion * matrix4x2 * matrix4x * (flag4 ? Matrix4x4.identity : matrix4x2);
			if (k == 0)
			{
				MainHandMatrix = matrix4x3;
			}
			else
			{
				OffHandMatrix = matrix4x3;
			}
			Matrix4x4 transpose = matrix4x3.inverse.transpose;
			for (int n = 0; n < sourceVertices[k].Length; n++)
			{
				posedVertices[k][n] = matrix4x3.MultiplyPoint3x4(sourceVertices[k][n]);
				posedNormals[k][n] = transpose.MultiplyVector(sourceNormals[k][n]).normalized;
			}
			posedMeshes[k].vertices = posedVertices[k];
			posedMeshes[k].normals = posedNormals[k];
			posedMeshes[k].RecalculateBounds();
		}
	}

	public static Matrix4x4 SourcePose(MinecraftItemStack stack, bool left, float equip, float attack, string usingKind, float timeHeld, int duration = 32)
	{
		int num = ((!left) ? 1 : (-1));
		MinecraftItemDefinition definition = stack.Definition;
		Matrix4x4 matrix4x = T((float)num * 0.56f, -0.52f - equip * 0.6f, -0.72f);
		switch (usingKind)
		{
		case "eat":
		{
			float num3 = (float)duration - timeHeld;
			float num4 = num3 / (float)Mathf.Max(1, duration);
			float num5 = 1f - (float)Math.Pow(num4, 27.0);
			return ((num4 < 0.8f) ? T(0f, Mathf.Abs(MinecraftPhysics.Cos(num3 / 4f * MathF.PI) * 0.1f), 0f) : Matrix4x4.identity) * T((float)num * num5 * 0.6f, (0f - num5) * 0.5f, 0f) * R((float)num * num5 * 90f, Vector3.up) * R(num5 * 10f, Vector3.right) * R((float)num * num5 * 30f, Vector3.forward) * matrix4x;
		}
		case "spear":
			return T((float)num * 0.56f, -0.52f, -0.72f) * SpearUse(stack, timeHeld, num);
		case "bow":
		case "crossbow":
		case "trident":
		{
			bool flag = usingKind == "crossbow";
			bool flag2 = usingKind == "trident";
			Matrix4x4 matrix4x3 = matrix4x * T((float)num * (flag2 ? (-0.5f) : (flag ? (-0.4785682f) : (-0.2785682f))), flag2 ? 0.7f : (flag ? (-0.094387f) : 0.18344387f), flag2 ? 0.1f : (flag ? 0.05731531f : 0.15731531f)) * R(flag2 ? (-55f) : (flag ? (-11.935f) : (-13.935f)), Vector3.right) * R((float)num * (flag ? 65.3f : 35.3f), Vector3.up) * R((float)num * -9.785f, Vector3.forward);
			float num2 = timeHeld / (float)(flag2 ? 10 : (flag ? Mathf.Max(1, 25 - 5 * stack.GetEnchantment("quick_charge")) : 20));
			if (!flag2 && !flag)
			{
				num2 = (num2 * num2 + num2 * 2f) / 3f;
			}
			num2 = Mathf.Min(1f, num2);
			if (num2 > 0.1f)
			{
				matrix4x3 *= T(0f, MinecraftPhysics.Sin((timeHeld - 0.1f) * 1.3f) * (num2 - 0.1f) * 0.004f, 0f);
			}
			return matrix4x3 * T(0f, 0f, num2 * (flag2 ? 0.2f : 0.04f)) * Matrix4x4.Scale(new Vector3(1f, 1f, 1f + num2 * 0.2f)) * R(-num * 45, Vector3.up);
		}
		default:
			return matrix4x;
		case null:
		{
			Matrix4x4 matrix4x2 = ((definition != null && definition.spear) ? SpearAttack(attack, num) : Swing(attack, num));
			matrix4x *= matrix4x2;
			if (definition != null && definition.crossbow && stack.components.ContainsKey("minecraft:charged_projectiles") && attack < 0.001f && !left)
			{
				matrix4x *= T((float)(-num) * 0.641864f, 0f, 0f) * R(num * 10, Vector3.up);
			}
			return matrix4x;
		}
		}
	}

	private static Matrix4x4 Swing(float attack, int sign)
	{
		float num = MinecraftPhysics.Sin(Mathf.Sqrt(attack) * MathF.PI);
		float num2 = MinecraftPhysics.Sin(attack * attack * MathF.PI);
		return T((float)(-sign) * 0.4f * num, 0.2f * MinecraftPhysics.Sin(Mathf.Sqrt(attack) * MathF.PI * 2f), -0.2f * MinecraftPhysics.Sin(attack * MathF.PI)) * R((float)sign * (45f - 20f * num2), Vector3.up) * R((float)(sign * -20) * num, Vector3.forward) * R(-80f * num, Vector3.right) * R(sign * -45, Vector3.up);
	}

	private static float Progress(float value, float min, float max)
	{
		return Mathf.Clamp01((value - min) / (max - min));
	}

	private static float InOutSine(float x)
	{
		return (0f - (MinecraftPhysics.Cos(MathF.PI * x) - 1f)) / 2f;
	}

	private static float OutBack(float x)
	{
		float num = x - 1f;
		return 1f + 2.70158f * num * num * num + 1.70158f * num * num;
	}

	private static float InOutExpo(float x)
	{
		if (x != 0f)
		{
			if (x != 1f)
			{
				if (!(x < 0.5f))
				{
					return (2f - (float)Math.Pow(2.0, -20f * x + 10f)) / 2f;
				}
				return (float)Math.Pow(2.0, 20f * x - 10f) / 2f;
			}
			return 1f;
		}
		return 0f;
	}

	private static float InOutBack(float x)
	{
		if (x < 0.5f)
		{
			return 2f * x * x * (7.189819f * x - 2.5949094f);
		}
		float num = 2f * x - 2f;
		return (num * num * (3.5949094f * num + 2.5949094f) + 2f) / 2f;
	}

	private static float InOutElastic(float x)
	{
		if (x == 0f || x == 1f)
		{
			return x;
		}
		double num = Math.Sin((20.0 * (double)x - 11.125) * 3.1415927410125732 * 4.0 / 9.0);
		if (!(x < 0.5f))
		{
			return (float)(Math.Pow(2.0, -20f * x + 10f) * num / 2.0 + 1.0);
		}
		return (float)((0.0 - Math.Pow(2.0, 20f * x - 10f)) * num / 2.0);
	}

	private static Matrix4x4 SpearAttack(float attack, int sign)
	{
		float num = InOutSine(Progress(attack, 0f, 0.05f));
		float num2 = OutBack(Progress(attack, 0.05f, 0.2f));
		float num3 = InOutExpo(Progress(attack, 0.4f, 1f));
		return T((float)sign * 0.1f * (num - num2), -0.075f * (num - num3), 0.65f * (num - num2)) * R(-70f * (num - num3), Vector3.right) * T(0f, 0f, -0.25f * (num3 - num2));
	}

	private static Matrix4x4 SpearUse(MinecraftItemStack stack, float time, int sign)
	{
		float[] spearParameters = stack.Definition.spearParameters;
		if (spearParameters == null || spearParameters.Length < 9)
		{
			return Matrix4x4.identity;
		}
		int num = (int)(spearParameters[2] * 20f);
		int num2 = num + (int)(spearParameters[3] * 20f);
		int num3 = num + (int)(spearParameters[5] * 20f);
		int num4 = num + (int)(spearParameters[7] * 20f);
		float num5 = Progress(time, 0f, num);
		float num6 = Progress(num5, 0f, 0.5f);
		float num7 = Progress(num5, 0.5f, 0.8f);
		float num8 = Progress(num5, 0.8f, 1f);
		float num9 = Progress(time, num2 - 20, num2);
		float num10 = Progress(time, num4 - 5, num4);
		float num11 = InOutElastic(Progress(time - 20f, num3 - 40, num3));
		num11 = 1f - (1f - num11) * (1f - num11) * (1f - num11);
		float num12 = 2f * Mathf.Sqrt(1f - (num9 - 1f) * (num9 - 1f)) - 2f * (1f - Mathf.Sqrt(1f - num10 * num10));
		float num13 = MinecraftPhysics.Sin(time * 19f * (MathF.PI / 180f)) * num12;
		float num14 = MinecraftPhysics.Sin(time * 30f * (MathF.PI / 180f)) * num12;
		return T((float)sign * (num5 * 0.15f - num8 * 0.05f - num9 * 0.1f + num13 * 0.005f), (0f - num5) * 0.075f + num7 * 0.075f + num14 * 0.01f, num6 * 0.05f - num8 * 0.05f + num13 * 0.005f) * T(0f, 0.1f, 0f) * R(-65f * InOutBack(num5) - 35f * num11 + 100f * num10 - 0.5f * num14, Vector3.right) * T(0f, -0.1f, 0f) * T((float)sign * 0.15f, 0f, 0f) * R((float)(-sign) * (-90f * Progress(num5, 0.5f, 0.55f) + 90f * num9 + 2f * num13), Vector3.up) * T((float)(-sign) * 0.15f, 0f, 0f);
	}

	private static Matrix4x4 T(float x, float y, float z)
	{
		return Matrix4x4.Translate(new Vector3(x, y, z));
	}

	private static Matrix4x4 R(float angle, Vector3 axis)
	{
		return Matrix4x4.Rotate(Quaternion.AngleAxis(angle, axis));
	}

	public static Mesh BuildMesh(Texture2D texture)
	{
		if (texture == null)
		{
			if (!missingTextureReported)
			{
				missingTextureReported = true;
				Debug.LogError("Cannot create a Minecraft item mesh without a source texture. World renderers must use stable source textures rather than asynchronous GUI icons.");
			}
			return new Mesh
			{
				name = "Minecraft item source unavailable"
			};
		}
		List<Vector3> vertices = new List<Vector3>();
		List<Vector2> uv = new List<Vector2>();
		List<int> triangles = new List<int>();
		Action<Vector3, Vector3, Vector3, Vector3, Vector2, Vector2, Vector2, Vector2> action = (Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ta, Vector2 tb, Vector2 tc, Vector2 td) =>
		{
			int count = vertices.Count;
			vertices.AddRange(new Vector3[4] { a, b, c, d });
			uv.AddRange(new Vector2[4] { ta, tb, tc, td });
			triangles.AddRange(new int[6]
			{
				count,
				count + 1,
				count + 2,
				count,
				count + 2,
				count + 3
			});
		};
		float num = 1f / 32f;
		action(new Vector3(-0.5f, -0.5f, num), new Vector3(0.5f, -0.5f, num), new Vector3(0.5f, 0.5f, num), new Vector3(-0.5f, 0.5f, num), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f));
		action(new Vector3(0.5f, -0.5f, 0f - num), new Vector3(-0.5f, -0.5f, 0f - num), new Vector3(-0.5f, 0.5f, 0f - num), new Vector3(0.5f, 0.5f, 0f - num), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f));
		if (texture != null && texture.isReadable)
		{
			int w = texture.width;
			int h = texture.height;
			Color32[] pixels = texture.GetPixels32();
			Func<int, int, bool> func = (int num4, int num5) => num4 >= 0 && num5 >= 0 && num4 < w && num5 < h && pixels[num5 * w + num4].a > 25;
			for (int num2 = 0; num2 < h; num2++)
			{
				for (int num3 = 0; num3 < w; num3++)
				{
					if (func(num3, num2))
					{
						float x = (float)num3 / (float)w - 0.5f;
						float x2 = (float)(num3 + 1) / (float)w - 0.5f;
						float y = (float)num2 / (float)h - 0.5f;
						float y2 = (float)(num2 + 1) / (float)h - 0.5f;
						Vector2 vector = new Vector2(((float)num3 + 0.5f) / (float)w, ((float)num2 + 0.5f) / (float)h);
						if (!func(num3 - 1, num2))
						{
							action(new Vector3(x, y, 0f - num), new Vector3(x, y, num), new Vector3(x, y2, num), new Vector3(x, y2, 0f - num), vector, vector, vector, vector);
						}
						if (!func(num3 + 1, num2))
						{
							action(new Vector3(x2, y, num), new Vector3(x2, y, 0f - num), new Vector3(x2, y2, 0f - num), new Vector3(x2, y2, num), vector, vector, vector, vector);
						}
						if (!func(num3, num2 - 1))
						{
							action(new Vector3(x, y, 0f - num), new Vector3(x2, y, 0f - num), new Vector3(x2, y, num), new Vector3(x, y, num), vector, vector, vector, vector);
						}
						if (!func(num3, num2 + 1))
						{
							action(new Vector3(x, y2, num), new Vector3(x2, y2, num), new Vector3(x2, y2, 0f - num), new Vector3(x, y2, 0f - num), vector, vector, vector, vector);
						}
					}
				}
			}
		}
		Mesh mesh = new Mesh();
		mesh.name = "Minecraft generated item";
		mesh.SetVertices(vertices);
		mesh.SetUVs(0, uv);
		mesh.SetTriangles(triangles, 0);
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	private void OnDestroy()
	{
		Material[] array = materials;
		foreach (Material material in array)
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
			}
		}
		foreach (Mesh value in meshes.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		Mesh[] array2 = posedMeshes;
		foreach (Mesh mesh in array2)
		{
			if (mesh != null)
			{
				UnityEngine.Object.Destroy(mesh);
			}
		}
		if (projection != null)
		{
			UnityEngine.Object.Destroy(projection.gameObject);
		}
	}
}
