using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftEntityPose : MonoBehaviour
{
	private struct Bone
	{
		public string name;

		public Transform transform;

		public Quaternion rotation;

		public Vector3 position;
	}

	private sealed class CompanionLayer
	{
		public Transform root;

		public readonly Dictionary<string, Transform> parts = new Dictionary<string, Transform>();

		public readonly List<MeshRenderer> renderers = new List<MeshRenderer>();
	}

	private sealed class SimpleBone
	{
		public Bone bone;

		public Vector3 sourceRotation;
	}

	[Serializable]
	private sealed class VillagerHat
	{
		public string texture;

		public string hat;
	}

	[Serializable]
	private sealed class VillagerHats
	{
		public VillagerHat[] hats;
	}

	private sealed class SourceBone
	{
		public Transform transform;

		public Vector3 origin;

		public Vector3 angles;

		public Vector3 position;

		public Vector3 rotation;

		public Vector3 scale;

		public float baseScale;
	}

	[Serializable]
	private sealed class GenericSourceFrame
	{
		public float time;

		public float[] value;

		public bool catmull;
	}

	[Serializable]
	private sealed class GenericSourceChannel
	{
		public string bone;

		public string target;

		public GenericSourceFrame[] frames;
	}

	[Serializable]
	private sealed class GenericSourceAnimation
	{
		public string id;

		public float length;

		public bool loop;

		public GenericSourceChannel[] channels;
	}

	[Serializable]
	private sealed class GenericSourceAnimationCatalog
	{
		public GenericSourceAnimation[] animations;
	}

	[Serializable]
	private sealed class SourceFrame
	{
		public float time;

		public float[] value;

		public string interpolation;
	}

	[Serializable]
	private sealed class SourceChannel
	{
		public string bone;

		public string target;

		public SourceFrame[] frames;
	}

	[Serializable]
	private sealed class SourceAnimation
	{
		public string id;

		public float length;

		public bool looping;

		public SourceChannel[] channels;
	}

	[Serializable]
	private sealed class SourceAnimations
	{
		public SourceAnimation[] animations;
	}

	private sealed class SpecialBone
	{
		public string name;

		public Transform transform;

		public Vector3 basePosition;

		public Vector3 baseRotation;

		public Vector3 position;

		public Vector3 rotation;

		public Vector3 scale;

		public MeshRenderer renderer;
	}

	private sealed class EmissivePart
	{
		public MeshRenderer renderer;

		public string layer;
	}

	public string Kind;

	private bool seated;

	private readonly List<Bone> bones = new List<Bone>();

	private string amphibianAppearance;

	private static readonly Dictionary<string, Material> aquaticMaterials = new Dictionary<string, Material>();

	private static readonly Dictionary<string, Mesh> aquaticPatternMeshes = new Dictionary<string, Mesh>();

	private static readonly float[] GuardianSpikeX = new float[12]
	{
		0f, 0f, 8f, -8f, -8f, 8f, 8f, -8f, 0f, 0f,
		8f, -8f
	};

	private static readonly float[] GuardianSpikeY = new float[12]
	{
		-8f, -8f, -8f, -8f, 0f, 0f, 0f, 0f, 8f, 8f,
		8f, 8f
	};

	private static readonly float[] GuardianSpikeZ = new float[12]
	{
		8f, -8f, 0f, 0f, -8f, -8f, 8f, 8f, 8f, -8f,
		0f, 0f
	};

	private bool aquaticReady;

	private readonly List<MeshRenderer> aquaticBase = new List<MeshRenderer>();

	private readonly List<MeshRenderer> fishPattern = new List<MeshRenderer>();

	private string aquaticAppearance;

	private static readonly int[] FishColors = new int[16]
	{
		16383998, 16351261, 13061821, 3847130, 16701501, 8439583, 15961002, 4673362, 10329495, 1481884,
		8991416, 3949738, 8606770, 6192150, 11546150, 1908001
	};

	private readonly Dictionary<string, Transform> bossBones = new Dictionary<string, Transform>();

	private readonly List<MeshRenderer> bossBase = new List<MeshRenderer>();

	private readonly List<MeshRenderer> bossArmor = new List<MeshRenderer>();

	private readonly List<Mesh> bossOwnedMeshes = new List<Mesh>();

	private Material bossOverlay;

	private bool bossReady;

	private string bossTexture;

	private Transform bossMeshRoot;

	private MinecraftDragonDeathPresentation dragonDeathPresentation;

	private bool companionReady;

	private string companionTexture;

	private readonly List<MeshRenderer> companionBase = new List<MeshRenderer>();

	private CompanionLayer companionCollar;

	private CompanionLayer wolfArmorLayer;

	private CompanionLayer wolfDyeLayer;

	private CompanionLayer wolfCracksLayer;

	private string wolfCracksTexture;

	private static readonly string[] CompanionHind = new string[2] { "right_hind_leg", "left_hind_leg" };

	private static readonly string[] CompanionFront = new string[2] { "right_front_leg", "left_front_leg" };

	private static readonly string[] RabbitTextures = new string[6] { "brown", "white", "black", "white_splotched", "gold", "salt" };

	private static readonly Dictionary<string, Mesh> companionMeshes = new Dictionary<string, Mesh>();

	private MaterialPropertyBlock companionTint;

	private Transform elementalAttachment;

	private static Mesh snowPumpkinMesh;

	private static Mesh witherSwordMesh;

	private static Material[] snowPumpkinMaterials;

	private static Material witherSwordMaterial;

	private bool passiveReady;

	private string passiveTexture;

	private string decorTexture;

	private readonly List<MeshRenderer> passiveBase = new List<MeshRenderer>();

	private readonly List<MeshRenderer> llamaDecor = new List<MeshRenderer>();

	private readonly List<GameObject> mushrooms = new List<GameObject>();

	private bool mushroomBrown;

	private static readonly Dictionary<string, Mesh> decorMeshes = new Dictionary<string, Mesh>();

	private Transform piglinGold;

	private static Mesh piglinGoldMesh;

	private static Material piglinGoldMaterial;

	private MinecraftEntityPose piglinInnerArmor;

	private MinecraftEntityPose piglinOuterArmor;

	private MeshRenderer[] piglinInnerParts;

	private MeshRenderer[] piglinOuterParts;

	private static Material piglinInnerMaterial;

	private static Material piglinOuterMaterial;

	private float fangModelUnits;

	private string vexSkin;

	private MaterialPropertyBlock sheepTint;

	private Renderer[] sheepWool;

	private bool rideableReady;

	private readonly List<MeshRenderer> rideableRenderers = new List<MeshRenderer>();

	private CompanionLayer rideableSaddle;

	private CompanionLayer rideableArmor;

	private CompanionLayer rideableArmorOverlay;

	private CompanionLayer horseMarkLayer;

	private string rideableTexture;

	private string rideableArmorTexture;

	private string horseMarkTexture;

	private static readonly string[] HorseColors = new string[7] { "white", "creamy", "chestnut", "brown", "black", "gray", "darkbrown" };

	private static readonly string[] HorseMarkings = new string[5] { null, "white", "whitefield", "whitedots", "blackdots" };

	private MinecraftEntityPose boggedClothing;

	private Transform wildlifeWeapon;

	private string wildlifeWeaponModel;

	private static readonly Dictionary<string, Mesh> wildlifeWeaponMeshes = new Dictionary<string, Mesh>();

	private static readonly Dictionary<string, Material> wildlifeWeaponMaterials = new Dictionary<string, Material>();

	private readonly List<SimpleBone> simpleBones = new List<SimpleBone>();

	private static readonly Dictionary<string, Mesh> witchPotionMeshes = new Dictionary<string, Mesh>();

	private static readonly Dictionary<string, Material> witchPotionMaterials = new Dictionary<string, Material>();

	private Transform witchHeldPotion;

	private string witchVisualPotion;

	private bool simplePoseReady;

	private static readonly Dictionary<string, string> villagerHats = new Dictionary<string, string>();

	private static readonly Dictionary<string, Material> villagerMaterials = new Dictionary<string, Material>();

	private static Texture2D clearVillagerTexture;

	private static bool hatsLoaded;

	private string villagerAppearance;

	[NonSerialized]
	private Dictionary<string, SourceBone> sourceBones = new Dictionary<string, SourceBone>();

	[NonSerialized]
	private string sourcePoseModel;

	private static readonly Dictionary<string, GenericSourceAnimation> sourceAnimations = new Dictionary<string, GenericSourceAnimation>();

	private static bool sourceAnimationsLoaded;

	private static readonly Dictionary<string, SourceAnimation> wardenAnimations = new Dictionary<string, SourceAnimation>();

	private static readonly Dictionary<string, Material> specialMaterials = new Dictionary<string, Material>();

	private static bool wardenAnimationsLoaded;

	private readonly List<SpecialBone> specialBones = new List<SpecialBone>();

	private readonly Dictionary<string, SpecialBone> specialBoneNames = new Dictionary<string, SpecialBone>();

	private readonly List<EmissivePart> emissiveParts = new List<EmissivePart>();

	private MaterialPropertyBlock specialProperties;

	private System.Random renderNoise;

	private bool specialReady;

	private string carriedVisualId;

	private string baseTexture;

	private int golemCrackStage = -1;

	private Transform carriedVisual;

	private Transform flowerVisual;

	private Mesh carriedMesh;

	private Mesh flowerMesh;

	private CompanionLayer utilityInner;

	private CompanionLayer utilityEyes;

	private string utilityTexture;

	private string utilityHeldKey;

	private string utilityAntennaKey;

	private Transform utilityHeld;

	private Transform utilityAntenna;

	private bool utilityReady;

	private static readonly Dictionary<string, Material> UtilityTranslucent = new Dictionary<string, Material>();

	private bool wildPoseReady;

	private string wildPoseTexture;

	private string wildHeldKey;

	private readonly List<MeshRenderer> wildBaseRenderers = new List<MeshRenderer>();

	private Transform wildHeldRoot;

	private MeshRenderer wildHeldRenderer;

	private Material wildItemMaterial;

	private static readonly Dictionary<Texture2D, Mesh> wildItemMeshes = new Dictionary<Texture2D, Mesh>();

	private static readonly string[] WildLegs = new string[4] { "right_hind_leg", "left_hind_leg", "right_front_leg", "left_front_leg" };

	private MinecraftEntityPose breezeWind;

	private MinecraftEntityPose breezeEyes;

	private static Material breezeWindMaterial;

	private static Material breezeEyeMaterial;

	private MaterialPropertyBlock breezeProperties;

	private MeshRenderer[] breezeWindRenderers;

	private Transform creakingEyes;

	private static Material creakingEyesMaterial;

	private MinecraftEntityPose drownedOverlay;

	private bool phantomEyesReady;

	private static Material phantomEyesMaterial;

	private int renderedShulkerColor = -1;

	public void SetSeated(bool value)
	{
		seated = value;
	}

	public void Add(string name, Transform transform)
	{
		bones.Add(new Bone
		{
			name = name,
			transform = transform,
			rotation = transform.localRotation,
			position = transform.localPosition
		});
	}

	public void Eat(int remaining, float partial, float ageScale = 1f)
	{
		if (Kind != "sheep")
		{
			return;
		}
		float num = ((remaining <= 0) ? 0f : ((remaining >= 4 && remaining <= 36) ? 1f : ((remaining < 4) ? (((float)remaining - partial) / 4f) : ((0f - ((float)(remaining - 40) - partial)) / 4f))));
		float num2 = ((remaining > 4 && remaining <= 36) ? (Mathf.PI / 5f + 0.21991149f * MinecraftPhysics.Sin(((float)(remaining - 4) - partial) / 32f * 28.7f)) : ((remaining > 0) ? (Mathf.PI / 5f) : 0f));
		foreach (Bone bone in bones)
		{
			if (bone.name == "head")
			{
				bone.transform.localPosition = bone.position - Vector3.up * num * 9f / 16f * ageScale;
				if (remaining > 0)
				{
					bone.transform.localRotation = bone.rotation * Quaternion.Euler(num2 * 57.29578f, 0f, 0f);
				}
			}
		}
	}

	public void Flap(float angle)
	{
		foreach (Bone bone in bones)
		{
			if (bone.name == "right_wing" || bone.name == "left_wing")
			{
				bone.transform.localRotation = bone.rotation * Quaternion.Euler(0f, 0f, (float)((!(bone.name == "right_wing")) ? 1 : (-1)) * angle * 57.29578f);
			}
		}
	}

	public void Animate(float walk, float amount, float headYaw, float headPitch, bool attacking, float swell = 0f)
	{
		foreach (Bone bone in bones)
		{
			bool num;
			if (!bone.name.EndsWith("_hind_leg", StringComparison.Ordinal) && !bone.name.EndsWith("_front_leg", StringComparison.Ordinal))
			{
				num = bone.name.Contains("left");
			}
			else
			{
				if (bone.name == "left_hind_leg")
				{
					goto IL_0082;
				}
				num = bone.name == "right_front_leg";
			}
			if (num)
			{
				goto IL_0082;
			}
			float num2 = 0f;
			goto IL_0087;
			IL_0087:
			float num3 = num2;
			float num4 = MinecraftPhysics.Cos(walk * 0.6662f + num3) * 1.4f * amount * 57.29578f;
			if (Kind == "villager")
			{
				num4 *= 0.5f;
			}
			Quaternion quaternion = Quaternion.identity;
			if (bone.name.Contains("leg"))
			{
				quaternion = Quaternion.Euler(num4, 0f, 0f);
			}
			else if (bone.name == "left_arm" || bone.name == "right_arm")
			{
				quaternion = Quaternion.Euler((Kind == "zombie") ? (-90f) : ((Kind == "skeleton" && attacking) ? (-90f) : (0f - num4)), 0f, 0f);
			}
			else if (bone.name == "head")
			{
				quaternion = Quaternion.Euler(headPitch, headYaw, 0f);
			}
			if (seated && (Kind == "zombie" || Kind == "skeleton"))
			{
				if (bone.name == "right_leg")
				{
					quaternion = Quaternion.Euler(-81f, -18f, -4.5f);
				}
				else if (bone.name == "left_leg")
				{
					quaternion = Quaternion.Euler(-81f, 18f, 4.5f);
				}
				else if (bone.name == "right_arm" || bone.name == "left_arm")
				{
					quaternion *= Quaternion.Euler(-36f, 0f, 0f);
				}
			}
			bone.transform.localRotation = bone.rotation * quaternion;
			continue;
			IL_0082:
			num2 = Mathf.PI;
			goto IL_0087;
		}
		float num5 = 1f + MinecraftPhysics.Sin(swell * 100f) * swell * 0.01f;
		swell = Mathf.Clamp01(swell);
		swell *= swell;
		swell *= swell;
		base.transform.localScale = new Vector3((1f + swell * 0.4f) * num5, (1f + swell * 0.1f) / num5, (1f + swell * 0.4f) * num5);
	}

	public void AnimateAmphibian(MinecraftEntityWorld.Actor a, float alpha)
	{
		string text = a.definition.id.Substring(10);
		if (!MinecraftEntityWorld.IsAmphibian(a.definition.id) && !MinecraftEntityWorld.IsNautilus(a.definition.id))
		{
			return;
		}
		float num = (float)(a.age - 1) + alpha;
		float num2 = a.walk - a.walkSpeed * (1f - alpha);
		float num3 = Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, alpha);
		bool flag = a.FluidKind == "water";
		string text2 = text + (a.IsBaby ? "_baby" : "");
		string text3 = text2;
		if (text == "axolotl")
		{
			text3 = "axolotl_" + (new string[5] { "lucy", "wild", "gold", "cyan", "blue" })[Mathf.Clamp(a.amphibianVariant, 0, 4)] + (a.IsBaby ? "_baby" : "");
		}
		if (text == "frog")
		{
			text3 = "frog_" + (new string[3] { "temperate", "warm", "cold" })[Mathf.Clamp(a.amphibianVariant, 0, 2)];
		}
		if (text == "zombie_nautilus" && a.nautilusVariant == "warm")
		{
			text2 = (text3 = "zombie_nautilus_coral");
		}
		if (amphibianAppearance != text3)
		{
			amphibianAppearance = text3;
			Material sharedMaterial = MinecraftEntityModels.Material(text3);
			foreach (Bone bone in bones)
			{
				MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
				if (component != null)
				{
					component.sharedMaterial = sharedMaterial;
				}
			}
		}
		BeginSourcePose(text2);
		base.transform.localPosition = Vector3.zero;
		base.transform.localRotation = Quaternion.identity;
		switch (text)
		{
		case "frog":
			if (a.tongueTicks > 0)
			{
				ApplySourceAnimation("frog/frog_tongue", ((float)(a.tongueTicks - 1) + alpha) / 20f);
			}
			else if (!flag && !a.grounded)
			{
				ApplySourceAnimation("frog/frog_jump", Mathf.Clamp((num - (float)a.frogJumpStart) / 20f, 0f, 0.5f));
			}
			else if (flag)
			{
				ApplySourceAnimation("frog/frog_idle_water", num / 20f);
				if (num3 > 0.01f)
				{
					ApplySourceAnimation("frog/frog_swim", num2 / 10f, num3);
				}
			}
			else
			{
				ApplySourceAnimation("frog/frog_walk", num2 / 20f, Mathf.Min(1f, num3 * 2.5f));
			}
			break;
		case "tadpole":
			SourcePoseAngle("tail", 1, (0f - (flag ? 1f : 1.5f)) * 0.25f * Mathf.Sin(0.3f * num));
			break;
		case "dolphin":
			if (num3 > 0.01f)
			{
				float num5 = Mathf.Cos(num * 0.3f);
				SourcePoseAngle("body", 0, 0f - Mathf.Atan2(a.vertical, new Vector2(a.vx, a.vz).magnitude) - 0.05f - 0.05f * num5);
				SourcePoseAngle("tail", 0, -0.1f * num5);
				SourcePoseAngle("tail_fin", 0, -0.2f * num5);
			}
			break;
		case "turtle":
			if (!flag && a.grounded)
			{
				float num6 = Mathf.Cos(num2 * 5f * (float)((a.eggLayTicks <= 0) ? 1 : 4)) * 8f * num3 * (float)((a.eggLayTicks <= 0) ? 1 : 2);
				float num7 = Mathf.Cos(num2 * 5f) * 3f * num3;
				SourcePoseAngle("right_front_leg", 1, 0f - num6);
				SourcePoseAngle("left_front_leg", 1, num6);
				SourcePoseAngle("right_hind_leg", 1, 0f - num7);
				SourcePoseAngle("left_hind_leg", 1, num7);
			}
			else
			{
				float num8 = Mathf.Cos(num2 * 0.6662f * 0.6f) * 0.5f * num3;
				SourcePoseAngle("right_hind_leg", 0, num8);
				SourcePoseAngle("left_hind_leg", 0, 0f - num8);
				SourcePoseAngle("right_front_leg", 2, 0f - num8);
				SourcePoseAngle("left_front_leg", 2, num8);
			}
			foreach (Bone bone2 in bones)
			{
				if (bone2.name == "egg_belly")
				{
					bone2.transform.gameObject.SetActive(a.pregnant && !a.IsBaby);
				}
			}
			if (a.pregnant)
			{
				base.transform.localPosition = Vector3.up * 2.5f / 16f;
			}
			break;
		case "axolotl":
			if (a.IsBaby)
			{
				string text4 = ((a.playDeadTicks > 0) ? "baby_axolotl_play_dead" : ((!flag) ? ((num3 > 0.01f) ? "axolotl_walk_floor" : "baby_axolotl_idle_floor") : ((num3 > 0.01f) ? "baby_axolotl_swim" : (a.grounded ? "idle_floor_underwater" : "idle_underwater"))));
				ApplySourceAnimation("axolotl_baby/" + text4, num / 20f);
			}
			else
			{
				AdultAxolotlPose(num, flag, a.grounded, num3 > 0.01f, a.playDeadTicks > 0);
			}
			break;
		default:
		{
			ApplySourceAnimation("nautilus/swimming", (num2 + num / 5f) * 0.1f, Mathf.Min(1f, (num3 + 0.2f) * 3f));
			float num4 = Mathf.Atan2(a.vertical, new Vector2(a.vx, a.vz).magnitude) * 57.29578f;
			SourcePoseAngle("body", 0, Mathf.Clamp(0f - num4, -10f, 10f) * (Mathf.PI / 180f));
			break;
		}
		}
		CommitSourcePose();
	}

	private void AdultAxolotlPose(float age, bool water, bool ground, bool moving, bool dead)
	{
		Vector3 radians = Vector3.zero;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		Vector3 zero4 = Vector3.zero;
		Vector3 radians2 = Vector3.zero;
		Vector3 radians3 = Vector3.zero;
		float num = 0f;
		float num2 = 0f;
		float radians4 = 0f;
		if (dead)
		{
			zero3 = new Vector3(Mathf.PI * 9f / 20f, 1.0995574f, Mathf.PI / 4f);
			zero4 = new Vector3(Mathf.PI / 4f, 2.042035f, 0f);
			radians = new Vector3(-0.15f, 0f, 0.35f);
		}
		else if (water && moving)
		{
			float num3 = Mathf.Sin(age * 0.33f);
			float num4 = Mathf.Cos(age * 0.33f);
			radians.x = 0.13f * num3;
			zero.x = (0f - radians.x) * 1.8f;
			SourcePoseOffset("body", new Vector3(0f, -0.45f * num4, 0f));
			num = -0.5f * num3 - 0.8f;
			num2 = 0.3f * num3 + 0.9f;
			radians4 = 0f - num2;
			zero2.y = 0.3f * Mathf.Cos(age * 0.33f * 0.9f);
			zero3 = new Vector3(1.8849558f, -0.4f * num3, Mathf.PI / 2f);
			zero4 = new Vector3(1.8849558f, -0.2f * num4 - 0.1f, Mathf.PI / 2f);
		}
		else if (water)
		{
			float num5 = Mathf.Cos(age * 0.075f);
			radians.x = -0.15f + 0.075f * num5;
			zero.x = 0f - radians.x;
			SourcePoseOffset("body", new Vector3(0f, (0f - Mathf.Sin(age * 0.075f)) * 0.15f, 0f));
			num = 0.2f * num5;
			num2 = -0.3f * num5 - 0.19f;
			radians4 = 0f - num2;
			zero3 = new Vector3(Mathf.PI * 3f / 4f - num5 * 0.11f, 0.47123894f, Mathf.PI * 11f / 20f);
			zero4 = new Vector3(Mathf.PI / 4f - num5 * 0.2f, 2.042035f, 0f);
			zero2.y = 0.5f * num5;
		}
		else if (moving)
		{
			float num6 = Mathf.Cos(age * 0.11f);
			float num7 = (num6 * num6 - 2f * num6) / 5f;
			float num8 = 0.7f * num6;
			zero.y = (zero2.y = 0.09f * num6);
			num = 0.6f - 0.08f * (num6 * num6 + 2f * Mathf.Sin(age * 0.11f));
			num2 = 0f - num;
			radians4 = num;
			zero3 = new Vector3(0.9424779f, 1.5f - num7, -0.1f);
			radians2 = new Vector3(0.9424779f, -1f - num7, 0f);
			zero4 = new Vector3(1.0995574f, Mathf.PI / 2f - num8, 0f);
			radians3 = new Vector3(1.0995574f, -Mathf.PI / 2f - num8, 0f);
		}
		else
		{
			float num9 = Mathf.Sin(age * 0.09f);
			float num10 = Mathf.Cos(age * 0.09f);
			float num11 = num9 * num9 - 2f * num9;
			zero.x = -0.09f * num11;
			zero.z = -0.2f;
			zero2.y = -0.1f + 0.1f * num11;
			num = 0.6f + 0.05f * (num10 * num10 - 3f * num9);
			num2 = 0f - num;
			radians4 = num;
			zero3 = new Vector3(1.1f, 1f, 0f);
			zero4 = new Vector3(0.8f, 2.3f, -0.5f);
		}
		if (!moving || water || dead)
		{
			radians2 = new Vector3(zero3.x, 0f - zero3.y, 0f - zero3.z);
			radians3 = new Vector3(zero4.x, 0f - zero4.y, 0f - zero4.z);
		}
		SourcePoseRotation("body", radians);
		SourcePoseRotation("head", zero);
		SourcePoseRotation("tail", zero2);
		SourcePoseAngle("top_gills", 0, num);
		SourcePoseAngle("left_gills", 1, num2);
		SourcePoseAngle("right_gills", 1, radians4);
		SourcePoseRotation("left_hind_leg", zero3);
		SourcePoseRotation("right_hind_leg", radians2);
		SourcePoseRotation("left_front_leg", zero4);
		SourcePoseRotation("right_front_leg", radians3);
	}

	private static Material AquaticMaterial(string texture, int color = 16777215, bool glow = false)
	{
		string text = texture + color + glow;
		if (aquaticMaterials.TryGetValue(text, out var value))
		{
			return value;
		}
		value = new Material(Resources.Load<Shader>(glow ? "MinecraftEntityEmissive" : "MinecraftEntity"))
		{
			mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + texture),
			name = "26.3 " + text
		};
		value.SetColor("_Color", new Color((float)((color >> 16) & 0xFF) / 255f, (float)((color >> 8) & 0xFF) / 255f, (float)(color & 0xFF) / 255f));
		aquaticMaterials[text] = value;
		return value;
	}

	private void SetupAquatic(MinecraftEntityWorld.Actor a)
	{
		if (aquaticReady)
		{
			return;
		}
		aquaticReady = true;
		foreach (Bone bone in bones)
		{
			MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
			if (component != null)
			{
				aquaticBase.Add(component);
			}
		}
		if (a.definition.id != "minecraft:tropical_fish")
		{
			return;
		}
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get(Kind + "_pattern");
		if (model == null)
		{
			return;
		}
		MinecraftEntityModels.Part[] parts = model.parts;
		foreach (MinecraftEntityModels.Part part in parts)
		{
			foreach (Bone bone2 in bones)
			{
				if (!(part.name != bone2.name) && part.cubes.Length != 0)
				{
					string key = model.id + "/" + part.name;
					if (!aquaticPatternMeshes.TryGetValue(key, out var value))
					{
						value = MinecraftEntityModels.Build(model, part);
						aquaticPatternMeshes[key] = value;
					}
					GameObject obj = new GameObject("Tropical fish pattern");
					obj.transform.SetParent(bone2.transform, worldPositionStays: false);
					obj.AddComponent<MeshFilter>().sharedMesh = value;
					MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
					fishPattern.Add(meshRenderer);
					a.health.RegisterVisualRenderer(meshRenderer);
					break;
				}
			}
		}
	}

	public void AnimateAquaticMob(MinecraftEntityWorld.Actor a, float alpha)
	{
		SetupAquatic(a);
		string text = a.definition.id.Substring(10);
		string text2 = text;
		int color = 16777215;
		bool glow = text == "glow_squid" && a.glowDarkTicks == 0;
		switch (text)
		{
		case "salmon":
			text2 = "salmon";
			break;
		case "pufferfish":
			text2 = "pufferfish";
			break;
		case "tropical_fish":
			text2 = (((a.fishVariant & 0xFF) == 0) ? "tropical_a" : "tropical_b");
			color = FishColors[(a.fishVariant >> 16) & 0xF];
			break;
		}
		string text3 = text2 + ":" + a.fishVariant + ":" + glow + ":" + a.IsBaby;
		if (aquaticAppearance != text3)
		{
			aquaticAppearance = text3;
			if (MinecraftEntityWorld.IsSquid(a.definition.id) && a.IsBaby)
			{
				text2 += "_baby";
			}
			Material sharedMaterial = AquaticMaterial(text2, color, glow);
			foreach (MeshRenderer item in aquaticBase)
			{
				item.sharedMaterial = sharedMaterial;
			}
			if (text == "tropical_fish")
			{
				Material sharedMaterial2 = AquaticMaterial((((a.fishVariant & 0xFF) == 0) ? "tropical_a_pattern_" : "tropical_b_pattern_") + (((a.fishVariant >> 8) & 0xFF) % 6 + 1), FishColors[(a.fishVariant >> 24) & 0xF]);
				foreach (MeshRenderer item2 in fishPattern)
				{
					item2.sharedMaterial = sharedMaterial2;
				}
			}
		}
		float num = (float)(a.age - 1) + alpha;
		bool flag = a.FluidKind == "water";
		float num2 = Mathf.PI / 180f;
		base.transform.localPosition = Vector3.zero;
		base.transform.localRotation = Quaternion.identity;
		foreach (Bone bone in bones)
		{
			bone.transform.localPosition = bone.position;
			bone.transform.localRotation = bone.rotation;
			if (text == "cod" && bone.name == "tail_fin")
			{
				bone.transform.localRotation = bone.rotation * Quaternion.Euler(0f, (flag ? 1f : 1.5f) * 0.45f * Mathf.Sin(0.6f * num) / num2, 0f);
			}
			else if (text == "salmon" && bone.name == "body_back")
			{
				bone.transform.localRotation = bone.rotation * Quaternion.Euler(0f, (flag ? 1f : 1.3f) * 0.25f * Mathf.Sin((flag ? 1f : 1.7f) * 0.6f * num) / num2, 0f);
			}
			else if (text == "tropical_fish" && bone.name == "tail")
			{
				bone.transform.localRotation = bone.rotation * Quaternion.Euler(0f, (flag ? 1f : 1.5f) * 0.45f * Mathf.Sin(0.6f * num) / num2, 0f);
			}
			else if (text == "pufferfish" && (bone.name == "left_fin" || bone.name == "left_blue_fin"))
			{
				bone.transform.localRotation = Quaternion.Euler(0f, 0f, (0f - (0.2f + 0.4f * Mathf.Sin(0.2f * num))) / num2);
			}
			else if (text == "pufferfish" && (bone.name == "right_fin" || bone.name == "right_blue_fin"))
			{
				bone.transform.localRotation = Quaternion.Euler(0f, 0f, (0.2f + 0.4f * Mathf.Sin(0.2f * num)) / num2);
			}
			else if (MinecraftEntityWorld.IsSquid(a.definition.id) && bone.name.StartsWith("tentacle", StringComparison.Ordinal))
			{
				bone.transform.localRotation = bone.rotation * Quaternion.Euler(Mathf.Lerp(a.squidTentacleOld, a.squidTentacle, alpha) / num2, 0f, 0f);
			}
			else if (MinecraftEntityWorld.IsGuardian(a.definition.id))
			{
				float f = Mathf.Lerp(a.guardianTailOld, a.guardianTail, alpha);
				int result2;
				if (bone.name.StartsWith("spike", StringComparison.Ordinal) && int.TryParse(bone.name.Substring(5), out var result))
				{
					float num3 = 1f + Mathf.Cos(num * 1.5f + (float)result) * 0.01f - (1f - Mathf.Lerp(a.guardianSpikesOld, a.guardianSpikes, alpha)) * 0.55f;
					bone.transform.localPosition = new Vector3(GuardianSpikeX[result] * num3, -16f - GuardianSpikeY[result] * num3, (0f - GuardianSpikeZ[result]) * num3) / 16f;
				}
				else if (bone.name.StartsWith("tail", StringComparison.Ordinal) && int.TryParse(bone.name.Substring(4), out result2))
				{
					bone.transform.localRotation = bone.rotation * Quaternion.Euler(0f, (0f - Mathf.Sin(f)) * result2 switch
					{
						1 => 0.1f, 
						0 => 0.05f, 
						_ => 0.15f, 
					} * Mathf.PI / num2, 0f);
				}
			}
		}
		if (MinecraftEntityWorld.IsSquid(a.definition.id))
		{
			Quaternion quaternion = Quaternion.AngleAxis(0f - Mathf.Lerp(a.squidPitchOld, a.squidPitch, alpha), Vector3.right) * Quaternion.AngleAxis(Mathf.Lerp(a.squidRollOld, a.squidRoll, alpha), Vector3.up);
			base.transform.localRotation = quaternion;
			base.transform.localPosition = (Vector3.up * (a.IsBaby ? 0.25f : 0.5f) + quaternion * Vector3.down * (a.IsBaby ? 0.6f : 1.2f)) * 2.5f;
		}
		else if (MinecraftEntityWorld.IsFish(a.definition.id) && !flag)
		{
			base.transform.localPosition = new Vector3(0.2f, 0.1f, 0f) * 2.5f;
			base.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
		}
	}

	private void EnsureBossPose()
	{
		if (bossReady)
		{
			return;
		}
		bossReady = true;
		bossMeshRoot = ((base.transform.childCount > 0) ? base.transform.GetChild(0) : null);
		foreach (Bone bone in bones)
		{
			bossBones[bone.name] = bone.transform;
			MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
			if (component != null)
			{
				bossBase.Add(component);
			}
		}
		string text = ((Kind == "wither") ? "wither_armor" : "ender_dragon_eyes");
		bossOverlay = new Material(Resources.Load<Shader>((Kind == "wither") ? "MinecraftBlockTranslucent" : "MinecraftEntityEmissive"))
		{
			mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + text),
			name = "26.3 " + text
		};
		if (Kind == "wither")
		{
			bossOverlay.color = new Color(0.5f, 0.5f, 0.5f, 1f);
			bossOverlay.mainTexture.wrapMode = TextureWrapMode.Repeat;
		}
		else
		{
			bossOverlay.SetFloat("_SrcBlend", 1f);
			bossOverlay.SetFloat("_DstBlend", 1f);
		}
		MinecraftEntityModels.Model model = ((Kind == "wither") ? MinecraftEntityModels.Get("wither_armor") : null);
		foreach (Bone bone2 in bones)
		{
			MeshFilter component2 = bone2.transform.GetComponent<MeshFilter>();
			if (component2 == null)
			{
				continue;
			}
			Mesh mesh = component2.sharedMesh;
			if (model != null)
			{
				MinecraftEntityModels.Part[] parts = model.parts;
				foreach (MinecraftEntityModels.Part part in parts)
				{
					if (part.name == bone2.name)
					{
						mesh = MinecraftEntityModels.Build(model, part);
						bossOwnedMeshes.Add(mesh);
						break;
					}
				}
			}
			GameObject obj = new GameObject(text);
			obj.transform.SetParent(bone2.transform, worldPositionStays: false);
			obj.AddComponent<MeshFilter>().sharedMesh = mesh;
			MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = bossOverlay;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			bossArmor.Add(meshRenderer);
		}
		MinecraftBossPoseResources minecraftBossPoseResources = base.gameObject.AddComponent<MinecraftBossPoseResources>();
		minecraftBossPoseResources.material = bossOverlay;
		minecraftBossPoseResources.meshes = bossOwnedMeshes;
	}

	private Transform BossBone(string name)
	{
		if (!bossBones.TryGetValue(name, out var value))
		{
			return null;
		}
		return value;
	}

	private void BossRotation(string name, float x, float y, float z)
	{
		Transform transform = BossBone(name);
		if (transform != null)
		{
			transform.localRotation = Quaternion.AngleAxis((0f - z) * 57.29578f, Vector3.forward) * Quaternion.AngleAxis((0f - y) * 57.29578f, Vector3.up) * Quaternion.AngleAxis(x * 57.29578f, Vector3.right);
		}
	}

	private void BossPosition(string name, float x, float y, float z)
	{
		Transform transform = BossBone(name);
		if (transform != null)
		{
			transform.localPosition = new Vector3(x, 0f - y, 0f - z) / 16f;
		}
	}

	private static float DragonHeadOffset(MinecraftEntityWorld.Actor actor, int part, float bodyY, float partY)
	{
		if (actor.DragonPhase == 3 || actor.DragonPhase == 4)
		{
			return (float)part / Mathf.Max(Vector3.Distance(actor.health.transform.position, actor.dragonAnchor) / 2.5f / 4f, 1f);
		}
		if (!actor.DragonSitting)
		{
			if (part != 6)
			{
				return partY - bodyY;
			}
			return 0f;
		}
		return part;
	}

	public void AnimateBoss(MinecraftEntityWorld.Actor actor, float age)
	{
		if (Kind != "wither" && Kind != "ender_dragon")
		{
			return;
		}
		EnsureBossPose();
		if (Kind == "ender_dragon" && actor.health.IsDead)
		{
			if (dragonDeathPresentation == null)
			{
				dragonDeathPresentation = base.gameObject.AddComponent<MinecraftDragonDeathPresentation>();
				dragonDeathPresentation.Initialize(bossBase);
			}
			dragonDeathPresentation.Present(actor, Mathf.Clamp01(age - (float)(actor.age - 1)));
		}
		if (Kind == "wither")
		{
			float num = Mathf.Max(0f, (float)actor.WitherInvulnerableTicks - (age - (float)(actor.age - 1)));
			base.transform.localScale = Vector3.one * (2f - num / 220f * 0.5f) / 2f;
			string text = ((actor.WitherInvulnerableTicks > 0 && (actor.WitherInvulnerableTicks > 80 || actor.WitherInvulnerableTicks / 5 % 2 != 1)) ? "wither_invulnerable" : "wither");
			if (bossTexture != text)
			{
				bossTexture = text;
				foreach (MeshRenderer item in bossBase)
				{
					item.sharedMaterial = MinecraftEntityModels.Material(text);
				}
			}
			foreach (MeshRenderer item2 in bossArmor)
			{
				item2.enabled = actor.WitherPowered;
			}
			bossOverlay.mainTextureOffset = new Vector2(Mathf.Cos(age * 0.02f) * 3f, age * 0.01f);
			float num2 = MinecraftPhysics.Cos(age * 0.1f);
			float num3 = (0.065f + 0.05f * num2) * Mathf.PI;
			BossRotation("ribcage", num3, 0f, 0f);
			BossPosition("tail", -2f, 6.9f + Mathf.Cos(num3) * 10f, -0.5f + Mathf.Sin(num3) * 10f);
			BossRotation("tail", (0.265f + 0.1f * num2) * Mathf.PI, 0f, 0f);
			for (int i = 0; i < 2; i++)
			{
				BossRotation((i == 0) ? "right_head" : "left_head", actor.WitherHeadPitch[i] * (Mathf.PI / 180f), (0f - Mathf.DeltaAngle(actor.health.transform.eulerAngles.y, actor.WitherHeadYaw[i])) * (Mathf.PI / 180f), 0f);
			}
			BossRotation("center_head", 0f, (0f - actor.headYaw) * (Mathf.PI / 180f), 0f);
			return;
		}
		float t = Mathf.Clamp01(age - (float)(actor.age - 1));
		float num4 = Mathf.Lerp(actor.dragonFlapOld, actor.dragonFlap, t) * 2f * Mathf.PI;
		float num5 = MinecraftPhysics.Sin(num4 - 1f) + 1f;
		num5 = (num5 * num5 + num5 * 2f) * 0.05f;
		BossRotation("jaw", (MinecraftPhysics.Sin(num4) + 1f) * 0.2f, 0f, 0f);
		if (bossMeshRoot != null)
		{
			float num6 = 2.5f;
			bossMeshRoot.localPosition = new Vector3(0f, 3.501f - num5, 2f) * num6;
			float y = Mathf.DeltaAngle(actor.health.transform.eulerAngles.y, actor.DragonHistoricalYaw(7));
			bossMeshRoot.localRotation = Quaternion.Euler((actor.DragonHistoricalY(5) - actor.DragonHistoricalY(10)) * 10f + num5 * 2f, y, 0f);
		}
		float current = actor.DragonHistoricalYaw(6);
		float bodyY = actor.DragonHistoricalY(6);
		float num7 = 0f - Mathf.DeltaAngle(actor.DragonHistoricalYaw(10), actor.DragonHistoricalYaw(5));
		float current2 = actor.DragonHistoricalYaw(5) - num7 * 0.5f;
		float num8 = 0f;
		float num9 = 20f;
		float num10 = -12f;
		for (int j = 0; j < 5; j++)
		{
			float target = actor.DragonHistoricalYaw(5 - j);
			float partY = actor.DragonHistoricalY(5 - j);
			float num11 = (0f - Mathf.DeltaAngle(current, target)) * (Mathf.PI / 180f) * 1.5f;
			float num12 = MinecraftPhysics.Cos((float)j * 0.45f + num4) * 0.15f + DragonHeadOffset(actor, j, bodyY, partY) * (Mathf.PI / 180f) * 1.5f * 5f;
			float z = Mathf.DeltaAngle(current2, target) * (Mathf.PI / 180f) * 1.5f;
			BossPosition("neck" + j, num8, num9, num10);
			BossRotation("neck" + j, num12, num11, z);
			num8 -= Mathf.Sin(num11) * Mathf.Cos(num12) * 10f;
			num9 += Mathf.Sin(num12) * 10f;
			num10 -= Mathf.Cos(num11) * Mathf.Cos(num12) * 10f;
		}
		BossPosition("head", num8, num9, num10);
		BossRotation("head", DragonHeadOffset(actor, 6, bodyY, actor.DragonHistoricalY(0)) * (Mathf.PI / 180f) * 7.5f, (0f - Mathf.DeltaAngle(current, actor.DragonHistoricalYaw(0))) * (Mathf.PI / 180f), Mathf.DeltaAngle(current2, actor.DragonHistoricalYaw(0)) * (Mathf.PI / 180f));
		BossRotation("body", 0f, 0f, (0f - num7) * 1.5f * (Mathf.PI / 180f));
		float x = 0.125f - MinecraftPhysics.Cos(num4) * 0.2f;
		float num13 = (0f - (MinecraftPhysics.Sin(num4) + 0.125f)) * 0.8f;
		float num14 = (MinecraftPhysics.Sin(num4 + 2f) + 0.5f) * 0.75f;
		BossRotation("left_wing", x, -0.25f, num13);
		BossRotation("right_wing", x, 0.25f, 0f - num13);
		BossRotation("left_wing_tip", 0f, 0f, num14);
		BossRotation("right_wing_tip", 0f, 0f, 0f - num14);
		string[] array = new string[2] { "left", "right" };
		foreach (string text2 in array)
		{
			BossRotation(text2 + "_hind_leg", 1f + num5 * 0.1f, 0f, 0f);
			BossRotation(text2 + "_hind_leg_tip", 0.5f + num5 * 0.1f, 0f, 0f);
			BossRotation(text2 + "_hind_foot", 0.75f + num5 * 0.1f, 0f, 0f);
			BossRotation(text2 + "_front_leg", 1.3f + num5 * 0.1f, 0f, 0f);
			BossRotation(text2 + "_front_leg_tip", -0.5f - num5 * 0.1f, 0f, 0f);
			BossRotation(text2 + "_front_foot", 0.75f + num5 * 0.1f, 0f, 0f);
		}
		num8 = 0f;
		num9 = 10f;
		num10 = 60f;
		float num15 = 0f;
		current = actor.DragonHistoricalYaw(11);
		bodyY = actor.DragonHistoricalY(11);
		for (int l = 0; l < 12; l++)
		{
			float target2 = actor.DragonHistoricalYaw(12 + l);
			float num16 = actor.DragonHistoricalY(12 + l);
			num15 += MinecraftPhysics.Sin((float)l * 0.45f + num4) * 0.05f;
			float num17 = ((0f - Mathf.DeltaAngle(current, target2)) * 1.5f + 180f) * (Mathf.PI / 180f);
			float num18 = num15 + (num16 - bodyY) * (Mathf.PI / 180f) * 7.5f;
			float z2 = (0f - Mathf.DeltaAngle(current2, target2)) * (Mathf.PI / 180f) * 1.5f;
			BossPosition("tail" + l, num8, num9, num10);
			BossRotation("tail" + l, num18, num17, z2);
			num9 += Mathf.Sin(num18) * 10f;
			num10 -= Mathf.Cos(num17) * Mathf.Cos(num18) * 10f;
			num8 -= Mathf.Sin(num17) * Mathf.Cos(num18) * 10f;
		}
	}

	private CompanionLayer CompanionOverlay(MinecraftEntityWorld.Actor actor, string id, string texture)
	{
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get(id);
		if (model == null)
		{
			return null;
		}
		MinecraftEntityModels.Model model2 = MinecraftEntityModels.Get(actor.definition.model + (actor.IsBaby ? "_baby" : ""));
		if (model2 == null)
		{
			return null;
		}
		CompanionLayer companionLayer = new CompanionLayer();
		companionLayer.root = new GameObject("26.3 " + texture + " overlay").transform;
		companionLayer.root.SetParent(base.transform, worldPositionStays: false);
		float num = base.transform.GetChild(0).localScale.x / (model2.rootScale * model2.scale);
		companionLayer.root.localScale = Vector3.one * num * model.scale * model.rootScale;
		companionLayer.root.localPosition = (Vector3.up * 1.5f + SourceToUnity(SourceVector(model.rootOffset))) * num * model.scale;
		MinecraftEntityModels.Part[] parts = model.parts;
		foreach (MinecraftEntityModels.Part part in parts)
		{
			Transform transform = new GameObject(part.name).transform;
			transform.SetParent((part.parent != null && companionLayer.parts.TryGetValue(part.parent, out var value)) ? value : companionLayer.root, worldPositionStays: false);
			transform.localPosition = SourceToUnity(SourceVector(part.offset));
			transform.localRotation = SourceRotation(SourceVector(part.rotation));
			transform.localScale = Vector3.one * part.scale;
			companionLayer.parts[part.name] = transform;
			if (part.cubes.Length != 0)
			{
				string key = id + "/" + part.name;
				if (!companionMeshes.TryGetValue(key, out var value2))
				{
					value2 = MinecraftEntityModels.Build(model, part);
					companionMeshes[key] = value2;
				}
				transform.gameObject.AddComponent<MeshFilter>().sharedMesh = value2;
				MeshRenderer meshRenderer = transform.gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = MinecraftEntityModels.Material(texture);
				companionLayer.renderers.Add(meshRenderer);
				actor.health.RegisterVisualRenderer(meshRenderer);
			}
		}
		return companionLayer;
	}

	private void SetupCompanion(MinecraftEntityWorld.Actor a)
	{
		if (companionReady)
		{
			return;
		}
		companionReady = true;
		foreach (Bone bone in bones)
		{
			MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
			if (component != null)
			{
				companionBase.Add(component);
			}
		}
		string text = a.definition.id.Substring(10);
		string text2 = (a.IsBaby ? "_baby" : "");
		if (text == "wolf")
		{
			companionCollar = CompanionOverlay(a, "wolf" + text2, "wolf_collar" + text2);
			if (!a.IsBaby)
			{
				wolfArmorLayer = CompanionOverlay(a, "wolf_armor", "wolf_armor");
				wolfDyeLayer = CompanionOverlay(a, "wolf_armor", "wolf_armor_overlay");
				wolfCracksLayer = CompanionOverlay(a, "wolf_armor", "wolf_armor_crackiness_low");
			}
		}
		else if (text == "cat")
		{
			companionCollar = CompanionOverlay(a, "cat_collar" + text2, "cat_collar" + text2);
		}
	}

	private void CompanionColor(List<MeshRenderer> renderers, Color color, MinecraftNpcHealth health)
	{
		if (companionTint == null)
		{
			companionTint = new MaterialPropertyBlock();
		}
		if (health.HurtTicks > 0)
		{
			color = new Color(1f, 0.35f, 0.35f, 1f);
		}
		foreach (MeshRenderer renderer in renderers)
		{
			renderer.GetPropertyBlock(companionTint);
			companionTint.SetColor("_Color", color);
			renderer.SetPropertyBlock(companionTint);
		}
	}

	private void SyncCompanionOverlay(CompanionLayer layer, bool visible, Color color, MinecraftNpcHealth health)
	{
		if (layer == null)
		{
			return;
		}
		layer.root.gameObject.SetActive(visible);
		if (!visible)
		{
			return;
		}
		foreach (KeyValuePair<string, Transform> part in layer.parts)
		{
			if (sourceBones.TryGetValue(part.Key, out var value))
			{
				part.Value.localPosition = SourceToUnity(value.position);
				part.Value.localRotation = SourceRotation(value.rotation);
				part.Value.localScale = value.scale;
			}
		}
		foreach (MeshRenderer renderer in layer.renderers)
		{
			renderer.enabled = health.Amplifier("invisibility") < 0;
		}
		CompanionColor(layer.renderers, color, health);
	}

	private static float WolfRoll(float shake, float offset)
	{
		float num = Mathf.Clamp01((shake + offset) / 1.8f);
		return Mathf.Sin(num * Mathf.PI) * Mathf.Sin(num * Mathf.PI * 11f) * 0.15f * Mathf.PI;
	}

	private void WolfPose(MinecraftEntityWorld.Actor a, float alpha, float walk, float amount)
	{
		float num = (a.IsBaby ? 0.5f : 1f);
		float num2 = walk * 0.6662f;
		bool flag = a.petAngryTicks > 0;
		SourcePoseAngle("tail", 1, flag ? 0f : (Mathf.Cos(num2) * 1.4f * amount));
		if (a.petSitting)
		{
			SourcePoseOffset("body", new Vector3(0f, 4f, -2f) * num);
			SourcePoseAngle("body", 0, a.IsBaby ? (-Mathf.PI / 4f) : (Mathf.PI / 4f));
			SourcePoseOffset("tail", new Vector3(0f, 9f, -2f) * num);
			string[] companionHind = CompanionHind;
			foreach (string bone in companionHind)
			{
				SourcePoseOffset(bone, new Vector3(0f, 6.7f, -5f) * num);
				SourcePoseAngle(bone, 0, 4.712389f);
			}
			companionHind = CompanionFront;
			foreach (string text in companionHind)
			{
				SourcePoseOffset(text, new Vector3((text == "right_front_leg") ? 0.01f : (-0.01f), 1f, 0f) * num);
				SourcePoseAngle(text, 0, 5.811947f);
			}
			if (!a.IsBaby)
			{
				SourcePoseOffset("upper_body", new Vector3(0f, 2f, 0f));
				SourcePoseAngle("upper_body", 0, Mathf.PI * 2f / 5f);
				SourcePoseAngle("upper_body", 1, 0f);
			}
		}
		else
		{
			float radians = Mathf.Cos(num2) * 1.4f * amount;
			float radians2 = Mathf.Cos(num2 + Mathf.PI) * 1.4f * amount;
			SourcePoseAngle("right_hind_leg", 0, radians);
			SourcePoseAngle("left_front_leg", 0, radians);
			SourcePoseAngle("left_hind_leg", 0, radians2);
			SourcePoseAngle("right_front_leg", 0, radians2);
		}
		float num3 = Mathf.Lerp(a.wolfShakeOld, a.wolfShake, alpha);
		float num4 = Mathf.Lerp(a.wolfBegOld, a.wolfBeg, alpha) * 0.15f * Mathf.PI;
		SourcePoseAngle("body", 2, WolfRoll(num3, -0.16f));
		SourcePoseAngle(a.IsBaby ? "head" : "real_head", 2, num4 + WolfRoll(num3, 0f));
		SourcePoseAngle(a.IsBaby ? "tail" : "real_tail", 2, WolfRoll(num3, -0.2f));
		SourcePoseAngle("upper_body", 2, WolfRoll(num3, -0.08f));
		SourcePoseAngle("tail", 0, flag ? 1.5393804f : (a.petTamed ? ((0.55f - (a.health.MaxHealth - a.health.Health) / a.health.MaxHealth * 0.4f) * Mathf.PI) : (Mathf.PI / 5f)));
		float num5 = (a.wolfWet ? Mathf.Min(0.75f + num3 / 2f * 0.25f, 1f) : 1f);
		CompanionColor(companionBase, new Color(num5, num5, num5), a.health);
	}

	private void FelinePose(MinecraftEntityWorld.Actor a, float walk, float amount)
	{
		float num = (a.IsBaby ? 0.5f : 1f);
		if (a.catCrouching)
		{
			SourcePoseOffset("body", Vector3.up * num);
			SourcePoseOffset("head", Vector3.up * (2f * num));
			SourcePoseOffset("tail1", Vector3.up * num);
			SourcePoseOffset("tail2", new Vector3(0f, -4f, 2f) * num);
			SourcePoseAngle("tail1", 0, Mathf.PI / 2f);
			SourcePoseAngle("tail2", 0, Mathf.PI / 2f);
		}
		else if (a.catSprinting)
		{
			sourceBones["tail2"].position.y = sourceBones["tail1"].position.y;
			SourcePoseOffset("tail2", Vector3.forward * (2f * num));
			SourcePoseAngle("tail1", 0, Mathf.PI / 2f);
			SourcePoseAngle("tail2", 0, Mathf.PI / 2f);
		}
		if (!a.petSitting)
		{
			if (!a.IsBaby)
			{
				SourcePoseAngle("body", 0, Mathf.PI / 2f);
			}
			float num2 = walk * 0.6662f;
			SourcePoseAngle("left_hind_leg", 0, Mathf.Cos(num2) * amount);
			SourcePoseAngle("right_hind_leg", 0, Mathf.Cos(num2 + (a.catSprinting ? 0.3f : Mathf.PI)) * amount);
			SourcePoseAngle("left_front_leg", 0, Mathf.Cos(num2 + Mathf.PI + (a.catSprinting ? 0.3f : 0f)) * amount);
			SourcePoseAngle("right_front_leg", 0, Mathf.Cos(num2 + (a.catSprinting ? Mathf.PI : 0f)) * amount);
			SourcePoseAngle("tail2", 0, Mathf.PI * 11f / 20f + (a.catSprinting ? (Mathf.PI / 10f) : (a.catCrouching ? 0.47123894f : (Mathf.PI / 4f))) * Mathf.Cos(walk) * amount);
			return;
		}
		if (a.IsBaby)
		{
			sourceBones["body"].rotation.x -= 0.43633232f;
			SourcePoseOffset("body", new Vector3(0f, 1.25f, 0f));
			SourcePoseOffset("head", new Vector3(0f, 0f, 0.75f));
			sourceBones["tail1"].rotation.x += Mathf.PI * 25f / 144f;
			SourcePoseOffset("tail1", new Vector3(0f, 4f, -0.9f));
			SourcePoseOffset("left_hind_leg", new Vector3(0f, 0f, -0.9f));
			SourcePoseOffset("right_hind_leg", new Vector3(0f, 0f, -0.9f));
			return;
		}
		SourcePoseAngle("body", 0, Mathf.PI / 4f);
		SourcePoseOffset("body", new Vector3(0f, -4f, 5f));
		SourcePoseOffset("head", new Vector3(0f, -3.3f, 1f));
		SourcePoseOffset("tail1", new Vector3(0f, 8f, -2f));
		SourcePoseOffset("tail2", new Vector3(0f, 2f, -0.8f));
		SourcePoseAngle("tail1", 0, Mathf.PI * 11f / 20f);
		SourcePoseAngle("tail2", 0, Mathf.PI * 17f / 20f);
		string[] companionFront = CompanionFront;
		foreach (string bone in companionFront)
		{
			SourcePoseAngle(bone, 0, -Mathf.PI / 20f);
			SourcePoseOffset(bone, new Vector3(0f, 2f, -2f));
		}
		companionFront = CompanionHind;
		foreach (string bone2 in companionFront)
		{
			SourcePoseAngle(bone2, 0, -Mathf.PI / 2f);
			SourcePoseOffset(bone2, new Vector3(0f, 3f, -4f));
		}
	}

	public void AnimateCompanion(MinecraftEntityWorld.Actor a, float age)
	{
		string text = a.definition.id.Substring(10);
		bool flag = text == "hoglin" || text == "zoglin";
		if (text != "wolf" && text != "cat" && text != "ocelot" && text != "rabbit" && !flag)
		{
			return;
		}
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		float num2 = (a.walk - a.walkSpeed * (1f - num)) * (float)((!a.IsBaby) ? 1 : 3);
		float num3 = Mathf.Min(Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num), 1f);
		string text2 = (a.IsBaby ? "_baby" : "");
		string text3 = text + text2;
		BeginSourcePose(text3);
		SetupCompanion(a);
		string text4 = text3;
		switch (text)
		{
		case "wolf":
			text4 = "wolf_" + (a.petVariant ?? "pale") + "_" + (a.petTamed ? "tame" : ((a.petAngryTicks > 0) ? "angry" : "wild")) + text2;
			break;
		case "cat":
			text4 = "cat_" + (a.petVariant ?? "black") + text2;
			break;
		case "rabbit":
			text4 = "rabbit_" + ((a.health.CustomName == "Toast") ? "toast" : ((a.rabbitVariant == 99) ? "caerbannog" : RabbitTextures[Mathf.Clamp(a.rabbitVariant, 0, 5)])) + text2;
			break;
		}
		if (text4 != companionTexture)
		{
			companionTexture = text4;
			foreach (MeshRenderer item in companionBase)
			{
				item.sharedMaterial = MinecraftEntityModels.Material(text4);
			}
		}
		if (text != "rabbit" || a.rabbitIdleStart < 0)
		{
			SourcePoseAngle("head", 1, (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f));
			if (!flag)
			{
				SourcePoseAngle("head", 0, 0f);
			}
		}
		switch (text)
		{
		case "wolf":
			WolfPose(a, num, num2, num3);
			break;
		case "cat":
		case "ocelot":
			FelinePose(a, num2, num3);
			break;
		case "rabbit":
			if (a.rabbitHopStart >= 0)
			{
				ApplySourceAnimation(text3 + "/hop", (age - (float)a.rabbitHopStart) / 20f);
			}
			if (a.rabbitIdleStart >= 0)
			{
				ApplySourceAnimation(text3 + "/idle_head_tilt", (age - (float)a.rabbitIdleStart) / 20f);
			}
			break;
		default:
		{
			SourcePoseAngle("right_ear", 2, Mathf.PI * -2f / 9f - num3 * Mathf.Sin(num2));
			SourcePoseAngle("left_ear", 2, Mathf.PI * 2f / 9f + num3 * Mathf.Sin(num2));
			float num4 = 1f - (float)Mathf.Abs(10 - 2 * a.hoglinAttackTicks) / 10f;
			SourcePoseAngle("head", 0, Mathf.Lerp(0.87266463f, -Mathf.PI / 9f, num4));
			if (a.IsBaby)
			{
				SourcePoseOffset("head", Vector3.up * (num4 * 2.5f));
			}
			float radians = Mathf.Cos(num2) * 1.2f * num3;
			float radians2 = Mathf.Cos(num2 + Mathf.PI) * 1.2f * num3;
			SourcePoseAngle("right_front_leg", 0, radians);
			SourcePoseAngle("left_hind_leg", 0, radians);
			SourcePoseAngle("left_front_leg", 0, radians2);
			SourcePoseAngle("right_hind_leg", 0, radians2);
			break;
		}
		}
		CommitSourcePose();
		Color color = MinecraftBanner.DyeColor(MinecraftCompanionData.Dyes[Mathf.Clamp(a.petCollar, 0, 15)]);
		SyncCompanionOverlay(companionCollar, a.petTamed, color, a.health);
		bool flag2 = a.wolfArmor != null && !a.wolfArmor.IsEmpty && !a.IsBaby;
		SyncCompanionOverlay(wolfArmorLayer, flag2, Color.white, a.health);
		int num5 = MinecraftItemTintTextures.DyedColor(a.wolfArmor, 16777215);
		bool visible = flag2 && a.wolfArmor.components != null && a.wolfArmor.components.ContainsKey("minecraft:dyed_color");
		SyncCompanionOverlay(wolfDyeLayer, visible, new Color((float)((num5 >> 16) & 0xFF) / 255f, (float)((num5 >> 8) & 0xFF) / 255f, (float)(num5 & 0xFF) / 255f), a.health);
		float num6 = ((flag2 && a.wolfArmor.MaxDamage > 0) ? (1f - (float)a.wolfArmor.damage / (float)a.wolfArmor.MaxDamage) : 1f);
		string text5 = ((num6 < 0.32f) ? "high" : ((num6 < 0.69f) ? "medium" : ((num6 < 0.95f) ? "low" : null)));
		if (text5 != wolfCracksTexture && text5 != null && wolfCracksLayer != null)
		{
			foreach (MeshRenderer renderer in wolfCracksLayer.renderers)
			{
				renderer.sharedMaterial = MinecraftEntityModels.Material("wolf_armor_crackiness_" + text5);
			}
		}
		wolfCracksTexture = text5;
		SyncCompanionOverlay(wolfCracksLayer, flag2 && text5 != null, Color.white, a.health);
	}

	public void AnimateElementalMob(MinecraftEntityWorld.Actor a, float age)
	{
		if (!MinecraftEntityWorld.IsElementalMob(a.definition.id))
		{
			return;
		}
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		float num2 = (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f);
		if (MinecraftEntityWorld.IsCubeMob(a.definition.id))
		{
			float num3 = Mathf.Lerp(a.CubeSquishOld, a.CubeSquish, num);
			float num4 = 1f / (num3 / ((float)a.CubeSize * 0.5f + 1f) + 1f);
			float num5 = a.CubeSize;
			base.transform.localScale = new Vector3(num4 * num5, num5 / num4, num4 * num5) * ((Kind == "slime") ? 0.999f : 1f);
			base.transform.localPosition = ((Kind == "slime") ? (Vector3.up * 0.000999f * 2.5f) : Vector3.zero);
			{
				foreach (Bone bone in bones)
				{
					bone.transform.localRotation = bone.rotation;
					bone.transform.localPosition = bone.position;
					if (Kind == "magma_cube" && bone.name.StartsWith("cube", StringComparison.Ordinal) && int.TryParse(bone.name.Substring(4), out var result))
					{
						bone.transform.localPosition += Vector3.up * (4 - result) * Mathf.Max(0f, num3) * 1.7f / 16f;
					}
				}
				return;
			}
		}
		foreach (Bone bone2 in bones)
		{
			bone2.transform.localPosition = bone2.position;
			if (Kind == "blaze")
			{
				bone2.transform.localRotation = bone2.rotation;
				if (bone2.name.StartsWith("part", StringComparison.Ordinal) && int.TryParse(bone2.name.Substring(4), out var result2))
				{
					int num6 = result2 / 4;
					float num7 = num6 switch
					{
						1 => Mathf.PI / 4f + age * Mathf.PI * 0.03f, 
						0 => age * Mathf.PI * -0.1f, 
						_ => 0.47123894f + age * Mathf.PI * -0.05f, 
					} + (float)(result2 % 4) * Mathf.PI / 2f;
					float num8 = num6 switch
					{
						1 => 7, 
						0 => 9, 
						_ => 5, 
					};
					float num9 = num6 switch
					{
						1 => 2f + MinecraftPhysics.Cos(((float)(result2 * 2) + age) * 0.25f), 
						0 => -2f + MinecraftPhysics.Cos(((float)(result2 * 2) + age) * 0.25f), 
						_ => 11f + MinecraftPhysics.Cos(((float)result2 * 1.5f + age) * 0.5f), 
					};
					bone2.transform.localPosition = new Vector3(MinecraftPhysics.Cos(num7) * num8, 0f - num9, (0f - MinecraftPhysics.Sin(num7)) * num8) / 16f;
				}
				else if (bone2.name == "head")
				{
					bone2.transform.localRotation = JavaSpecialRotation(new Vector3(0f, num2, 0f));
				}
			}
			else if (Kind == "snow_golem")
			{
				Vector3 zero = Vector3.zero;
				if (bone2.name == "head")
				{
					zero.y = num2;
				}
				else if (bone2.name == "upper_body")
				{
					zero.y = num2 * 0.25f;
				}
				else if (bone2.name == "left_arm" || bone2.name == "right_arm")
				{
					bool flag = bone2.name == "left_arm";
					float num10 = num2 * 0.25f;
					zero.y = num10 + (flag ? 0f : Mathf.PI);
					zero.z = (flag ? 1 : (-1));
					bone2.transform.localPosition = new Vector3((float)(flag ? 1 : (-1)) * MinecraftPhysics.Cos(num10) * 5f / 16f, bone2.position.y, (float)(flag ? 1 : (-1)) * MinecraftPhysics.Sin(num10) * 5f / 16f);
				}
				bone2.transform.localRotation = JavaSpecialRotation(zero);
			}
			else
			{
				if (!(Kind == "wither_skeleton"))
				{
					continue;
				}
				float num11 = a.walk - a.walkSpeed * (1f - num);
				float num12 = Mathf.Min(1f, Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num));
				bool flag2 = bone2.name.StartsWith("left", StringComparison.Ordinal);
				float num13 = (flag2 ? Mathf.PI : 0f);
				Vector3 zero2 = Vector3.zero;
				if (bone2.name.Contains("leg"))
				{
					zero2.x = MinecraftPhysics.Cos(num11 * 0.6662f + num13) * 1.4f * num12;
				}
				else if (bone2.name == "head")
				{
					zero2.y = num2;
				}
				else if (bone2.name == "right_arm" || bone2.name == "left_arm")
				{
					if (a.HasPlayerTarget || a.TargetEntity != null)
					{
						float num14 = ((a.ElementalSwingTicks > 0) ? Mathf.Clamp01(((float)(6 - a.ElementalSwingTicks) + num) / 6f) : 0f);
						float num15 = MinecraftPhysics.Sin(num14 * Mathf.PI);
						float num16 = MinecraftPhysics.Sin((1f - (1f - num14) * (1f - num14)) * Mathf.PI);
						zero2.x = -Mathf.PI / 2f - num15 * 1.2f + num16 * 0.4f;
						zero2.y = (float)(flag2 ? 1 : (-1)) * (0.1f - num15 * 0.6f);
						zero2.x += (float)((!flag2) ? 1 : (-1)) * MinecraftPhysics.Sin(age * 0.067f) * 0.05f;
						zero2.z = (float)((!flag2) ? 1 : (-1)) * (MinecraftPhysics.Cos(age * 0.09f) * 0.05f + 0.05f);
					}
					else
					{
						zero2.x = (0f - MinecraftPhysics.Cos(num11 * 0.6662f + num13)) * 1.4f * num12;
					}
				}
				bone2.transform.localRotation = JavaSpecialRotation(zero2);
			}
		}
		if (Kind == "snow_golem")
		{
			UpdateSnowPumpkin(a);
		}
		else if (Kind == "wither_skeleton")
		{
			UpdateWitherSword(a);
		}
	}

	private void UpdateSnowPumpkin(MinecraftEntityWorld.Actor a)
	{
		if (elementalAttachment == null)
		{
			Transform transform = null;
			foreach (Bone bone in bones)
			{
				if (bone.name == "head")
				{
					transform = bone.transform;
					break;
				}
			}
			if (transform == null)
			{
				return;
			}
			if (snowPumpkinMesh == null)
			{
				MinecraftBlockModels.Geometry geometry = MinecraftBlockModels.Build("minecraft:carved_pumpkin");
				if (geometry == null || geometry.IsEmpty)
				{
					return;
				}
				snowPumpkinMesh = UnityEngine.Object.Instantiate(geometry.mesh);
				snowPumpkinMaterials = geometry.materials;
				Vector3[] vertices = snowPumpkinMesh.vertices;
				Matrix4x4 matrix4x = Matrix4x4.Scale(new Vector3(1f, -1f, -1f)) * Matrix4x4.Translate(new Vector3(0f, -11f / 32f, 0f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(180f, Vector3.up)) * Matrix4x4.Scale(new Vector3(0.625f, -0.625f, -0.625f)) * Matrix4x4.Translate(-Vector3.one * 0.5f);
				for (int i = 0; i < vertices.Length; i++)
				{
					vertices[i] = matrix4x.MultiplyPoint3x4(vertices[i]);
				}
				snowPumpkinMesh.vertices = vertices;
				snowPumpkinMesh.RecalculateBounds();
				snowPumpkinMesh.RecalculateNormals();
			}
			elementalAttachment = new GameObject("Snow golem carved pumpkin").transform;
			elementalAttachment.SetParent(transform, worldPositionStays: false);
			elementalAttachment.gameObject.AddComponent<MeshFilter>().sharedMesh = snowPumpkinMesh;
			MeshRenderer meshRenderer = elementalAttachment.gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterials = snowPumpkinMaterials;
			a.health.RegisterVisualRenderer(meshRenderer);
		}
		elementalAttachment.gameObject.SetActive(a.SnowGolemPumpkin);
	}

	private void UpdateWitherSword(MinecraftEntityWorld.Actor a)
	{
		if (elementalAttachment != null)
		{
			return;
		}
		Transform transform = null;
		foreach (Bone bone in bones)
		{
			if (bone.name == "right_arm")
			{
				transform = bone.transform;
				break;
			}
		}
		if (transform == null)
		{
			return;
		}
		if (witherSwordMesh == null)
		{
			MinecraftItemStack stack = new MinecraftItemStack("minecraft:stone_sword");
			Texture2D texture2D = MinecraftItemTintTextures.Texture(stack) ?? MinecraftItemModels.Texture("item/stone_sword") ?? (MinecraftItemRegistry.WorldSprite(stack) as Texture2D);
			if (texture2D == null)
			{
				return;
			}
			Mesh mesh = MinecraftHeldItemView.BuildMesh(texture2D);
			if (mesh == null || mesh.vertexCount == 0)
			{
				return;
			}
			Vector3[] vertices = mesh.vertices;
			Matrix4x4 matrix4x = Matrix4x4.Rotate(Quaternion.Euler(-90f, 180f, 0f)) * MinecraftItemModels.DisplayTransform("item/stone_sword", left: false, firstPerson: false);
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] = matrix4x.MultiplyPoint3x4(vertices[i]);
			}
			mesh.vertices = vertices;
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();
			witherSwordMaterial = new Material(Resources.Load<Shader>("MinecraftEntity"))
			{
				name = "Wither skeleton stone sword",
				mainTexture = texture2D
			};
			witherSwordMesh = mesh;
		}
		elementalAttachment = new GameObject("Wither skeleton stone sword").transform;
		elementalAttachment.SetParent(transform, worldPositionStays: false);
		elementalAttachment.localPosition = new Vector3(1f, -10f, 0f) / 16f;
		elementalAttachment.gameObject.AddComponent<MeshFilter>().sharedMesh = witherSwordMesh;
		MeshRenderer meshRenderer = elementalAttachment.gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = witherSwordMaterial;
		a.health.RegisterVisualRenderer(meshRenderer);
	}

	private void SetupPassive(MinecraftEntityWorld.Actor a)
	{
		if (passiveReady)
		{
			return;
		}
		passiveReady = true;
		foreach (Bone bone in bones)
		{
			MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
			if (component != null)
			{
				passiveBase.Add(component);
			}
		}
		if (!(a.definition.id == "minecraft:llama") && !(a.definition.id == "minecraft:trader_llama"))
		{
			return;
		}
		string text = (a.IsBaby ? "llama_decor_baby" : "llama_decor");
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get(text);
		if (model == null)
		{
			return;
		}
		foreach (Bone bone2 in bones)
		{
			MinecraftEntityModels.Part[] parts = model.parts;
			foreach (MinecraftEntityModels.Part part in parts)
			{
				if (!(part.name != bone2.name) && part.cubes.Length != 0)
				{
					string key = text + "/" + part.name;
					if (!decorMeshes.TryGetValue(key, out var value))
					{
						value = MinecraftEntityModels.Build(model, part);
						decorMeshes[key] = value;
					}
					GameObject gameObject = new GameObject("Llama decor");
					gameObject.transform.SetParent(bone2.transform, worldPositionStays: false);
					gameObject.AddComponent<MeshFilter>().sharedMesh = value;
					llamaDecor.Add(gameObject.AddComponent<MeshRenderer>());
					break;
				}
			}
		}
	}

	private void Mushroom(Transform parent, Vector3 position, Quaternion rotation, string id)
	{
		Transform transform = new GameObject("26.3 mooshroom mushroom").transform;
		transform.SetParent(parent, worldPositionStays: false);
		transform.localPosition = position;
		transform.localRotation = rotation;
		MinecraftBlockModels.Create(transform, id, null, 1f, 0, worldSpace: false).transform.localPosition = Vector3.one * -0.5f;
		mushrooms.Add(transform.gameObject);
	}

	private void UpdateMushrooms(MinecraftEntityWorld.Actor a)
	{
		if (a.IsBaby || (mushrooms.Count > 0 && mushroomBrown == a.mooshroomBrown))
		{
			return;
		}
		foreach (GameObject mushroom in mushrooms)
		{
			if (mushroom != null)
			{
				UnityEngine.Object.Destroy(mushroom);
			}
		}
		mushrooms.Clear();
		mushroomBrown = a.mooshroomBrown;
		Transform child = base.transform.GetChild(0);
		string id = (a.mooshroomBrown ? "minecraft:brown_mushroom" : "minecraft:red_mushroom");
		Quaternion quaternion = Quaternion.Euler(0f, 48f, 0f);
		Quaternion quaternion2 = Quaternion.Euler(0f, -42f, 0f);
		Mushroom(child, new Vector3(0.2f, 0.35f, -0.5f), quaternion * Quaternion.Euler(0f, 180f, 0f), id);
		Mushroom(child, new Vector3(0.2f, 0.35f, -0.5f) + quaternion2 * new Vector3(0.1f, 0f, 0.6f), quaternion2 * quaternion * Quaternion.Euler(0f, 180f, 0f), id);
		foreach (Bone bone in bones)
		{
			if (bone.name == "head")
			{
				Mushroom(bone.transform, new Vector3(0f, 0.7f, 0.2f), Quaternion.Euler(0f, 258f, 0f), id);
				break;
			}
		}
	}

	public void AnimatePassive(MinecraftEntityWorld.Actor a, float alpha)
	{
		string id = a.definition.id;
		if (id != "minecraft:llama" && id != "minecraft:trader_llama" && id != "minecraft:mooshroom" && id != "minecraft:goat")
		{
			return;
		}
		SetupPassive(a);
		string text = ((id == "minecraft:mooshroom") ? (a.mooshroomBrown ? "mooshroom_brown" : "mooshroom") : ((!(id == "minecraft:goat")) ? (new string[4] { "llama", "llama_white", "llama_brown", "llama_gray" })[Mathf.Clamp(a.llamaVariant, 0, 3)] : "goat"));
		if (a.IsBaby)
		{
			text += "_baby";
		}
		if (text != passiveTexture)
		{
			passiveTexture = text;
			foreach (MeshRenderer item in passiveBase)
			{
				item.sharedMaterial = MinecraftEntityModels.Material(text);
			}
		}
		object obj;
		switch (id)
		{
		case "minecraft:mooshroom":
			UpdateMushrooms(a);
			return;
		case "minecraft:goat":
		{
			foreach (Bone bone in bones)
			{
				if (bone.name == "left_horn")
				{
					bone.transform.gameObject.SetActive(a.goatLeftHorn);
				}
				else if (bone.name == "right_horn")
				{
					bone.transform.gameObject.SetActive(a.goatRightHorn);
				}
				else if (bone.name == "head" && (a.goatHeadLower > 0f || a.IsBaby))
				{
					bone.transform.localRotation = Quaternion.Euler((a.goatHeadLower > 0f) ? ((a.IsBaby ? 52.5f : 30f) * a.goatHeadLower) : 22.5f, Mathf.LerpAngle(a.headYawOld, a.headYaw, alpha), 0f);
				}
			}
			return;
		}
		default:
			obj = a.llamaCarpet?.Replace("minecraft:", "").Replace("_carpet", "");
			break;
		case "minecraft:trader_llama":
			obj = "trader_llama";
			break;
		}
		string text2 = (string)obj;
		if (text2 != null)
		{
			text2 = "llama_decor_" + text2;
			if (a.IsBaby && id == "minecraft:trader_llama")
			{
				text2 += "_baby";
			}
		}
		if (text2 != decorTexture)
		{
			decorTexture = text2;
			foreach (MeshRenderer item2 in llamaDecor)
			{
				if (text2 != null)
				{
					item2.sharedMaterial = MinecraftEntityModels.Material(text2);
				}
			}
		}
		foreach (MeshRenderer item3 in llamaDecor)
		{
			item3.enabled = text2 != null;
		}
		foreach (Bone bone2 in bones)
		{
			if (bone2.name == "left_chest" || bone2.name == "right_chest")
			{
				bone2.transform.gameObject.SetActive(a.llamaChest && !a.IsBaby);
			}
		}
	}

	public void AnimatePiglin(MinecraftEntityWorld.Actor a, float age, bool armorLayer = false)
	{
		if (!MinecraftEntityWorld.IsPiglinFamily(a.definition.id))
		{
			return;
		}
		BeginSourcePose(Kind);
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		float num2 = a.walk - a.walkSpeed * (1f - num);
		float num3 = Mathf.Min(1f, Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num));
		float num4 = (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f);
		SourcePoseAngle("head", 1, num4);
		SourcePoseAngle("right_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f) * 1.4f * num3);
		SourcePoseAngle("left_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f + Mathf.PI) * 1.4f * num3);
		SourcePoseAngle("right_arm", 0, MinecraftPhysics.Cos(num2 * 0.6662f + Mathf.PI) * num3);
		SourcePoseAngle("left_arm", 0, MinecraftPhysics.Cos(num2 * 0.6662f) * num3);
		float num5 = age * 0.1f + num2 * 0.5f;
		float num6 = 0.08f + num3 * 0.4f;
		float num7 = (float)(a.IsBaby ? 5 : 30) * (Mathf.PI / 180f);
		SourcePoseAngle("left_ear", 2, 0f - num7 - MinecraftPhysics.Cos(num5 * 1.2f) * num6);
		SourcePoseAngle("right_ear", 2, num7 + MinecraftPhysics.Cos(num5) * num6);
		bool flag = a.HasPlayerTarget || a.TargetEntity != null;
		float num8 = ((a.WildlifeSwingTicks > 0) ? (1f - ((float)a.WildlifeSwingTicks - num) / 6f) : 0f);
		if (a.definition.id == "minecraft:zombified_piglin")
		{
			float num9 = MinecraftPhysics.Sin(num8 * Mathf.PI);
			float num10 = MinecraftPhysics.Sin((1f - (1f - num8) * (1f - num8)) * Mathf.PI);
			float num11 = ((a.IsBaby && a.WildlifeWeapon != null) ? 0f : (-Mathf.PI / (flag ? 1.5f : 2.25f)));
			SourcePoseRotation("right_arm", new Vector3(num11 + num9 * 1.2f - num10 * 0.4f, -0.1f + num9 * 0.6f, 0f));
			SourcePoseRotation("left_arm", new Vector3(num11 + num9 * 1.2f - num10 * 0.4f, 0.1f - num9 * 0.6f, 0f));
		}
		else if (a.PiglinAdmireTicks > 0)
		{
			SourcePoseRotation("head", new Vector3(0.5f, 0f, 0f));
			SourcePoseRotation("left_arm", new Vector3(-0.9f, 0.5f, 0f));
		}
		else if (a.WildlifeWeapon?.id == "minecraft:crossbow")
		{
			if (a.CrossbowState == 1)
			{
				float t = Mathf.Clamp01(((float)a.CrossbowUseTicks + num) / (float)a.CrossbowChargeDuration);
				SourcePoseRotation("right_arm", new Vector3(-0.97079635f, -0.8f, 0f));
				SourcePoseRotation("left_arm", new Vector3(Mathf.Lerp(-0.97079635f, -Mathf.PI / 2f, t), Mathf.Lerp(0.4f, 0.85f, t), 0f));
			}
			else if (a.CrossbowState >= 2)
			{
				SourcePoseRotation("right_arm", new Vector3(-1.4707963f, num4 - 0.3f, 0f));
				SourcePoseRotation("left_arm", new Vector3(-1.5f, num4 + 0.6f, 0f));
			}
		}
		else
		{
			MinecraftItemStack minecraftItemStack = a.WildlifeWeapon;
			if (minecraftItemStack != null && minecraftItemStack.Definition?.spear == true && a.PiglinSpearState == 1)
			{
				SourcePoseRotation("right_arm", new Vector3(-0.77079636f, -0.1f, 0f));
			}
			else if (flag)
			{
				float num12 = MinecraftPhysics.Sin(num8 * Mathf.PI);
				float num13 = MinecraftPhysics.Sin((1f - (1f - num8) * (1f - num8)) * Mathf.PI);
				SourcePoseRotation("right_arm", new Vector3((num8 == 0f) ? (-1.8f) : (-1.8849558f + MinecraftPhysics.Cos(age * 0.09f) * 0.15f + num12 * 2.2f - num13 * 0.4f), Mathf.PI / 20f, 0f));
				if (num8 > 0f)
				{
					SourcePoseRotation("left_arm", new Vector3(MinecraftPhysics.Cos(age * 0.19f) * 0.5f + num12 * 1.2f - num13 * 0.4f, -Mathf.PI / 20f, 0f));
				}
			}
		}
		CommitSourcePose();
		if (armorLayer)
		{
			return;
		}
		UpdatePiglinArmor(a, age);
		if (a.WildlifeWeapon != null && !a.WildlifeWeapon.IsEmpty)
		{
			UpdateWildlifeWeapon(a);
		}
		else if (wildlifeWeapon != null)
		{
			wildlifeWeapon.gameObject.SetActive(value: false);
		}
		if (a.PiglinAdmireTicks > 0 && a.piglinOffhand != null)
		{
			if (piglinGold == null)
			{
				Transform transform = null;
				foreach (Bone bone in bones)
				{
					if (bone.name == "left_arm")
					{
						transform = bone.transform;
						break;
					}
				}
				if (transform != null)
				{
					Texture2D texture2D = MinecraftItemModels.Texture("item/gold_ingot") ?? (MinecraftItemRegistry.WorldSprite(new MinecraftItemStack("minecraft:gold_ingot")) as Texture2D);
					if (texture2D == null)
					{
						return;
					}
					if (piglinGoldMesh == null)
					{
						Mesh mesh = MinecraftHeldItemView.BuildMesh(texture2D);
						if (mesh == null || mesh.vertexCount == 0)
						{
							return;
						}
						Vector3[] vertices = mesh.vertices;
						Matrix4x4 matrix4x = Matrix4x4.Scale(new Vector3(1f, -1f, -1f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-90f, Vector3.right)) * Matrix4x4.Rotate(Quaternion.AngleAxis(180f, Vector3.up)) * Matrix4x4.Translate(new Vector3(-1f, 2f, -10f) / 16f) * MinecraftItemModels.DisplayTransform("item/gold_ingot", left: true, firstPerson: false);
						for (int i = 0; i < vertices.Length; i++)
						{
							vertices[i] = matrix4x.MultiplyPoint3x4(vertices[i]);
						}
						mesh.vertices = vertices;
						mesh.RecalculateNormals();
						mesh.RecalculateBounds();
						piglinGoldMesh = mesh;
					}
					if (piglinGoldMaterial == null)
					{
						piglinGoldMaterial = new Material(Resources.Load<Shader>("MinecraftEntity"))
						{
							mainTexture = texture2D
						};
					}
					piglinGold = new GameObject("Piglin admired gold").transform;
					piglinGold.SetParent(transform, worldPositionStays: false);
					piglinGold.gameObject.AddComponent<MeshFilter>().sharedMesh = piglinGoldMesh;
					MeshRenderer meshRenderer = piglinGold.gameObject.AddComponent<MeshRenderer>();
					meshRenderer.sharedMaterial = piglinGoldMaterial;
					a.health.RegisterVisualRenderer(meshRenderer);
				}
			}
			if (piglinGold != null)
			{
				piglinGold.gameObject.SetActive(value: true);
			}
		}
		else if (piglinGold != null)
		{
			piglinGold.gameObject.SetActive(value: false);
		}
	}

	private static bool PiglinWears(MinecraftEntityWorld.Actor a, int slot)
	{
		foreach (MinecraftItemStack item in a.piglinArmor)
		{
			if (item != null && !item.IsEmpty)
			{
				MinecraftItemDefinition definition = item.Definition;
				if (definition != null && definition.equipmentSlot == slot)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void UpdatePiglinArmor(MinecraftEntityWorld.Actor a, float age)
	{
		if (a.piglinArmor.Count == 0 && piglinInnerArmor == null)
		{
			return;
		}
		MeshRenderer[] array;
		if (piglinInnerArmor == null)
		{
			float units = 2.5f;
			piglinInnerArmor = MinecraftEntityModels.Create(base.transform, "piglin_inner_armor", units);
			piglinOuterArmor = MinecraftEntityModels.Create(base.transform, "piglin_outer_armor", units);
			if (piglinInnerMaterial == null)
			{
				piglinInnerMaterial = new Material(Resources.Load<Shader>("MinecraftEntity"))
				{
					mainTexture = Resources.Load<Texture2D>("MinecraftItems/equipment_humanoid_leggings_gold"),
					name = "Piglin gold leggings"
				};
			}
			if (piglinOuterMaterial == null)
			{
				piglinOuterMaterial = new Material(Resources.Load<Shader>("MinecraftEntity"))
				{
					mainTexture = Resources.Load<Texture2D>("MinecraftItems/equipment_humanoid_gold"),
					name = "Piglin gold armor"
				};
			}
			piglinInnerParts = piglinInnerArmor.GetComponentsInChildren<MeshRenderer>();
			piglinOuterParts = piglinOuterArmor.GetComponentsInChildren<MeshRenderer>();
			array = piglinInnerParts;
			foreach (MeshRenderer meshRenderer in array)
			{
				meshRenderer.sharedMaterial = piglinInnerMaterial;
				a.health.RegisterVisualRenderer(meshRenderer);
			}
			array = piglinOuterParts;
			foreach (MeshRenderer meshRenderer2 in array)
			{
				meshRenderer2.sharedMaterial = piglinOuterMaterial;
				a.health.RegisterVisualRenderer(meshRenderer2);
			}
		}
		bool flag = PiglinWears(a, 39);
		bool flag2 = PiglinWears(a, 38);
		bool flag3 = PiglinWears(a, 37);
		bool flag4 = PiglinWears(a, 36);
		array = piglinInnerParts;
		foreach (MeshRenderer meshRenderer3 in array)
		{
			meshRenderer3.enabled = flag3 && (meshRenderer3.name == "body" || meshRenderer3.name == "right_leg" || meshRenderer3.name == "left_leg");
		}
		array = piglinOuterParts;
		foreach (MeshRenderer obj in array)
		{
			string text = obj.name;
			int num2;
			int num;
			switch (text)
			{
			default:
				num2 = ((text == "left_leg") ? 1 : 0);
				goto IL_0281;
			case "right_leg":
				num2 = 1;
				goto IL_0281;
			case "body":
			case "right_arm":
			case "left_arm":
				num = (flag2 ? 1 : 0);
				break;
			case "head":
			case "hat":
				{
					num = (flag ? 1 : 0);
					break;
				}
				IL_0281:
				num = num2 & (flag4 ? 1 : 0);
				break;
			}
			obj.enabled = (byte)num != 0;
		}
		piglinInnerArmor.AnimatePiglin(a, age, armorLayer: true);
		piglinOuterArmor.AnimatePiglin(a, age, armorLayer: true);
	}

	public static Color SheepFleeceTint(string dye)
	{
		if (dye == "white")
		{
			return new Color32(230, 230, 230, byte.MaxValue);
		}
		Color color = MinecraftBanner.DyeColor(dye ?? "white");
		return new Color32((byte)Mathf.FloorToInt(color.r * 255f * 0.75f), (byte)Mathf.FloorToInt(color.g * 255f * 0.75f), (byte)Mathf.FloorToInt(color.b * 255f * 0.75f), byte.MaxValue);
	}

	public void AnimateRaidMob(MinecraftEntityWorld.Actor a, float age)
	{
		if (Kind == "sheep")
		{
			Renderer[] componentsInChildren;
			if (sheepWool == null)
			{
				List<Renderer> list = new List<Renderer>();
				componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
				foreach (Renderer renderer in componentsInChildren)
				{
					if (renderer.sharedMaterial != null && renderer.sharedMaterial.name.Contains("sheep_wool"))
					{
						list.Add(renderer);
					}
				}
				sheepWool = list.ToArray();
				sheepTint = new MaterialPropertyBlock();
			}
			Color value = SheepFleeceTint(a.SheepColor);
			if (a.health.HurtTicks > 0)
			{
				value *= new Color(1f, 0.35f, 0.35f);
			}
			componentsInChildren = sheepWool;
			foreach (Renderer renderer2 in componentsInChildren)
			{
				if (renderer2 != null)
				{
					renderer2.GetPropertyBlock(sheepTint);
					sheepTint.SetColor("_Color", value);
					renderer2.SetPropertyBlock(sheepTint);
				}
			}
		}
		else
		{
			if (!MinecraftEntityWorld.IsRaidMob(a.definition.id))
			{
				return;
			}
			float num = Mathf.Clamp01(age - (float)(a.age - 1));
			float num2 = a.walk - a.walkSpeed * (1f - num);
			float num3 = Mathf.Min(1f, Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num));
			float y = (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f);
			BeginSourcePose(Kind);
			if (Kind == "evoker")
			{
				SourcePoseRotation("head", new Vector3(0f, y, 0f));
				SourcePoseAngle("right_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f) * 0.7f * num3);
				SourcePoseAngle("left_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f + Mathf.PI) * 0.7f * num3);
				if (a.EvokerSpellTicks > 0)
				{
					float x = MinecraftPhysics.Cos(age * 0.6662f) * 0.25f;
					SourcePoseRotation("right_arm", new Vector3(x, 0f, Mathf.PI * 3f / 4f));
					SourcePoseRotation("left_arm", new Vector3(x, 0f, Mathf.PI * -3f / 4f));
				}
				foreach (Bone bone in bones)
				{
					if (bone.name == "arms")
					{
						bone.transform.gameObject.SetActive(a.EvokerSpellTicks <= 0);
					}
					else if (bone.name == "right_arm" || bone.name == "left_arm")
					{
						bone.transform.gameObject.SetActive(a.EvokerSpellTicks > 0);
					}
					else if (bone.name == "hat")
					{
						bone.transform.gameObject.SetActive(value: false);
					}
				}
			}
			else if (Kind == "vex")
			{
				SourcePoseRotation("head", new Vector3(0f, y, 0f));
				float num4 = MinecraftPhysics.Cos(age * 5.5f * (Mathf.PI / 180f)) * 0.1f;
				SourcePoseAngle("right_arm", 2, Mathf.PI / 5f + num4);
				SourcePoseAngle("left_arm", 2, -Mathf.PI / 5f - num4);
				SourcePoseAngle("body", 0, a.VexCharging ? 0f : (Mathf.PI / 20f));
				if (a.VexCharging)
				{
					SourcePoseRotation("right_arm", new Vector3(3.6651917f, Mathf.PI / 12f, -0.47123888f - num4));
				}
				float num5 = 1.0995574f + MinecraftPhysics.Cos(age * (144f / Mathf.PI) * (Mathf.PI / 180f)) * (Mathf.PI / 180f) * 16.2f;
				SourcePoseRotation("left_wing", new Vector3(0.47123888f, num5, -0.47123888f));
				SourcePoseRotation("right_wing", new Vector3(0.47123888f, 0f - num5, 0.47123888f));
				string text = (a.VexCharging ? "vex_charging" : "vex");
				if (vexSkin != text)
				{
					vexSkin = text;
					foreach (Bone bone2 in bones)
					{
						MeshRenderer component = bone2.transform.GetComponent<MeshRenderer>();
						if (component != null)
						{
							component.sharedMaterial = MinecraftEntityModels.Material(text);
						}
					}
				}
			}
			else
			{
				float num6 = Mathf.Max(0f, (float)a.RavagerAttackTicks - num);
				float num7 = Mathf.Max(0f, (float)a.RavagerStunTicks - num);
				if (num6 > 0f)
				{
					float num8 = SpecialTriangleWave(num6, 10f);
					float num9 = (1f + num8) * 0.5f;
					float num10 = num9 * num9 * num9 * 12f;
					SourcePoseOffset("neck", new Vector3(0f, 0f, -12f + num10));
					SourcePoseAngle("mouth", 0, (num6 > 5f) ? (MinecraftPhysics.Sin((-4f + num6) / 4f) * Mathf.PI * 0.4f) : (Mathf.PI / 20f * MinecraftPhysics.Sin(Mathf.PI * num6 / 10f)));
				}
				else
				{
					SourcePoseAngle("neck", 0, (num7 > 0f) ? 0.21991149f : 0f);
					SourcePoseAngle("mouth", 0, Mathf.PI * ((num7 > 0f) ? 0.05f : 0.01f));
					if (num7 > 0f)
					{
						SourcePoseOffset("neck", new Vector3(Mathf.Sin(num7 / 40f * 10f) * 3f, 0f, 0f));
					}
					else if (a.RavagerRoarTicks > 0)
					{
						SourcePoseAngle("mouth", 0, Mathf.PI / 2f * Mathf.Sin(((float)a.RavagerRoarTicks - num) * Mathf.PI * 0.25f));
					}
				}
				SourcePoseRotation("head", new Vector3(0f, y, 0f));
				SourcePoseAngle("right_hind_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f) * 0.4f * num3);
				SourcePoseAngle("left_front_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f) * 0.4f * num3);
				SourcePoseAngle("left_hind_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f + Mathf.PI) * 0.4f * num3);
				SourcePoseAngle("right_front_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f + Mathf.PI) * 0.4f * num3);
			}
			CommitSourcePose();
			if (a.WildlifeWeapon != null)
			{
				UpdateWildlifeWeapon(a);
			}
		}
	}

	public void AnimateEvokerFangs(float progress)
	{
		BeginSourcePose("evoker_fangs");
		float num = Mathf.Min(progress * 2f, 1f);
		num = 1f - num * num * num;
		SourcePoseAngle("upper_jaw", 2, Mathf.PI - num * 0.35f * Mathf.PI);
		SourcePoseAngle("lower_jaw", 2, Mathf.PI + num * 0.35f * Mathf.PI);
		SourcePoseOffset("base", new Vector3(0f, (0f - (progress + MinecraftPhysics.Sin(progress * 2.7f))) * 7.2f, 0f));
		CommitSourcePose();
		if (base.transform.childCount != 0)
		{
			Transform child = base.transform.GetChild(0);
			if (fangModelUnits == 0f)
			{
				fangModelUnits = child.localScale.x;
			}
			float num2 = ((progress > 0.9f) ? ((1f - progress) / 0.1f) : 1f);
			child.localScale = Vector3.one * fangModelUnits * num2;
			child.localPosition = Vector3.up * (1.501f - (24f - 20f * num2) / 16f) * fangModelUnits;
		}
	}

	private void SetupRideable(MinecraftEntityWorld.Actor a)
	{
		if (rideableReady)
		{
			return;
		}
		rideableReady = true;
		foreach (Bone bone in bones)
		{
			MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
			if (component != null)
			{
				rideableRenderers.Add(component);
			}
		}
		if (a.IsBaby)
		{
			return;
		}
		string text = a.definition.id.Substring(10);
		string text2 = text + "_saddle";
		if (text == "zombie_nautilus")
		{
			text2 = "nautilus_saddle";
		}
		rideableSaddle = CompanionOverlay(a, text2, text2);
		if (MinecraftEntityWorld.AnimalHasArmorSlot(a.definition.id))
		{
			string id = (text.Contains("nautilus") ? "nautilus_armor" : ((text == "horse") ? "horse_armor" : "undead_horse_armor"));
			rideableArmor = CompanionOverlay(a, id, "horse_armor_iron");
			if (text == "horse")
			{
				rideableArmorOverlay = CompanionOverlay(a, id, "horse_armor_leather_overlay");
			}
		}
	}

	private void RideableHorsePose(MinecraftEntityWorld.Actor a, float age, float alpha, float walk, float amount)
	{
		float num = (0f - Mathf.Clamp(Mathf.LerpAngle(a.headYawOld, a.headYaw, alpha), -20f, 20f)) * (Mathf.PI / 180f);
		float num2 = ((amount > 0.2f) ? (Mathf.Cos(walk * 0.8f) * 0.15f * amount) : 0f);
		float num3 = Mathf.Lerp(a.mountEatOld, a.mountEat, alpha);
		float num4 = Mathf.Lerp(a.mountRearOld, a.mountRear, alpha);
		float num5 = Mathf.Lerp(a.mountMouthOld, a.mountMouth, alpha);
		float num6 = 1f - num4;
		float num7 = Mathf.Cos(((a.FluidKind == "water") ? 0.2f : 1f) * walk * 0.6662f + Mathf.PI);
		float num8 = (1f - Mathf.Max(num4, num3)) * (Mathf.PI / 6f + num2 + num5 * Mathf.Sin(age) * 0.05f);
		SourcePoseAngle("head_parts", 0, num4 * (Mathf.PI / 12f + num2) + num3 * (Mathf.PI * 25f / 36f + Mathf.Sin(age) * 0.05f) + num8);
		SourcePoseAngle("head_parts", 1, num4 * num + (1f - Mathf.Max(num4, num3)) * num);
		SourcePoseOffset("head_parts", Vector3.up * Mathf.Lerp(Mathf.Lerp(0f, a.IsBaby ? (-2) : (-8), num4), a.IsBaby ? 2 : 7, num3));
		if (sourceBones.TryGetValue("head_parts", out var value))
		{
			value.position.z = Mathf.Lerp(value.position.z, -4f, num4);
		}
		if (sourceBones.TryGetValue("body", out var value2))
		{
			value2.rotation.x = num4 * (-Mathf.PI / 4f) + num6 * value2.rotation.x;
		}
		string[] array = new string[2] { "left_front_leg", "right_front_leg" };
		foreach (string bone in array)
		{
			SourcePoseOffset(bone, new Vector3(0f, (float)(-(a.IsBaby ? 4 : 12)) * num4, (float)((!a.IsBaby) ? 4 : 0) * num4));
		}
		float num9 = Mathf.Cos(age * 0.6f + Mathf.PI);
		float num10 = num7 * 0.8f * amount;
		SourcePoseAngle("left_hind_leg", 0, Mathf.PI / 12f * num4 - num7 * 0.5f * amount * num6);
		SourcePoseAngle("right_hind_leg", 0, Mathf.PI / 12f * num4 + num7 * 0.5f * amount * num6);
		SourcePoseAngle("left_front_leg", 0, (-Mathf.PI / 3f + num9) * num4 + num10 * num6);
		SourcePoseAngle("right_front_leg", 0, (-Mathf.PI / 3f - num9) * num4 - num10 * num6);
		SourcePoseAngle("tail", 0, (a.IsBaby ? (-Mathf.PI / 2f) : 0f) + Mathf.PI / 6f + amount * 0.75f);
		SourcePoseOffset("tail", new Vector3(0f, amount, amount * 2f) * (a.IsBaby ? 0.7f : 1f));
		SourcePoseAngle("tail", 1, (a.age % 200 < 8) ? Mathf.Cos(age * 0.7f) : 0f);
		array = new string[2] { "left_chest", "right_chest" };
		foreach (string key in array)
		{
			if (sourceBones.TryGetValue(key, out var value3))
			{
				value3.transform.gameObject.SetActive(a.mountChest);
			}
		}
	}

	private void RideableStriderPose(MinecraftEntityWorld.Actor a, float age, float walk, float amount)
	{
		amount = Mathf.Min(amount, 0.25f);
		float num = walk * 1.5f;
		SourcePoseAngle("body", 1, a.mountRidden ? 0f : ((0f - a.headYaw) * (Mathf.PI / 180f)));
		SourcePoseAngle("body", 0, 0f);
		SourcePoseAngle("body", 2, 0.1f * Mathf.Sin(num) * 4f * amount);
		SourcePoseAngle("left_leg", 0, Mathf.Sin(num * 0.5f) * 2f * amount);
		SourcePoseAngle("right_leg", 0, Mathf.Sin(num * 0.5f + Mathf.PI) * 2f * amount);
		SourcePoseAngle("left_leg", 2, Mathf.PI / 18f * Mathf.Cos(num * 0.5f) * amount);
		SourcePoseAngle("right_leg", 2, Mathf.PI / 18f * Mathf.Cos(num * 0.5f + Mathf.PI) * amount);
		if (sourceBones.TryGetValue("body", out var value))
		{
			value.position.y = (a.IsBaby ? 17.25f : 2f) - (float)(a.IsBaby ? 2 : 4) * Mathf.Cos(num) * amount;
		}
		if (sourceBones.TryGetValue("left_leg", out var value2))
		{
			value2.position.y = (float)(a.IsBaby ? 20 : 8) + 4f * Mathf.Sin(num * 0.5f + Mathf.PI) * amount;
		}
		if (sourceBones.TryGetValue("right_leg", out var value3))
		{
			value3.position.y = (float)(a.IsBaby ? 20 : 8) + 4f * Mathf.Sin(num * 0.5f) * amount;
		}
		float num2 = Mathf.Cos(num + Mathf.PI) * amount;
		float[] array = new float[3]
		{
			num2 * 0.6f + 0.1f * Mathf.Sin(age * 0.4f),
			num2 * 1.2f + 0.1f * Mathf.Sin(age * 0.2f),
			num2 * 1.3f + 0.05f * Mathf.Sin(age * -0.4f)
		};
		if (a.IsBaby)
		{
			for (int i = 0; i < 3; i++)
			{
				if (sourceBones.TryGetValue("bristle" + (2 - i), out var value4))
				{
					value4.rotation.x += array[i];
				}
			}
			return;
		}
		string[] array2 = new string[3] { "top", "middle", "bottom" };
		float[] array3 = new float[3]
		{
			0.87266463f,
			Mathf.PI * 13f / 36f,
			1.2217305f
		};
		for (int j = 0; j < 3; j++)
		{
			SourcePoseAngle("right_" + array2[j] + "_bristle", 2, 0f - array3[j] + array[j]);
			SourcePoseAngle("left_" + array2[j] + "_bristle", 2, array3[j] + array[j]);
		}
	}

	public void AnimateRideable(MinecraftEntityWorld.Actor a, float age)
	{
		if (!MinecraftEntityWorld.IsRideableAnimal(a.definition.id))
		{
			return;
		}
		SetupRideable(a);
		string text = a.definition.id.Substring(10);
		string text2 = (a.IsBaby ? "_baby" : "");
		string text3 = text + text2;
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		float num2 = (a.walk - a.walkSpeed * (1f - num)) * (float)((!a.IsBaby) ? 1 : 3);
		float num3 = Mathf.Min(Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num), 1f);
		if (text == "horse")
		{
			text3 = "horse_" + HorseColors[Mathf.Clamp(a.mountVariant, 0, 6)] + text2;
		}
		if (text == "strider")
		{
			text3 = "strider" + (a.striderCold ? "_cold" : "") + text2;
		}
		if (!text.Contains("nautilus") && text3 != rideableTexture)
		{
			rideableTexture = text3;
			foreach (MeshRenderer rideableRenderer in rideableRenderers)
			{
				rideableRenderer.sharedMaterial = MinecraftEntityModels.Material(text3);
			}
		}
		if (!text.Contains("nautilus"))
		{
			BeginSourcePose(a.definition.model + text2);
			if (MinecraftEntityWorld.IsEquine(a.definition.id))
			{
				RideableHorsePose(a, age, num, num2, num3);
			}
			else if (text == "strider")
			{
				RideableStriderPose(a, age, num2, num3);
			}
			else
			{
				string text4 = (a.IsBaby ? "camel_baby/camel_baby_" : "camel/camel_");
				SourcePoseAngle("head", 1, (0f - Mathf.Clamp(Mathf.LerpAngle(a.headYawOld, a.headYaw, num), -30f, 30f)) * (Mathf.PI / 180f));
				SourcePoseAngle("head", 0, Mathf.Clamp((float)(45 * a.camelDashTicks) / 55f, -25f, 70f) * (Mathf.PI / 180f));
				ApplySourceAnimation(text4 + "walk", num2 * 0.1f, Mathf.Min(num3 * 2.5f, 1f));
				float num4 = age - (float)a.camelLastPoseTick;
				if (a.camelSitting)
				{
					ApplySourceAnimation(text4 + ((num4 < 40f) ? "sit" : "sit_pose"), num4 * 0.05f);
				}
				else if (num4 < 52f)
				{
					ApplySourceAnimation(text4 + "standup", num4 * 0.05f);
				}
				if (a.camelIdleStart >= 0)
				{
					ApplySourceAnimation(text4 + "idle", (age - (float)a.camelIdleStart) * 0.05f);
				}
				if (a.camelDashTicks > 0)
				{
					ApplySourceAnimation(text4 + "dash", ((float)(55 - a.camelDashTicks) + num) * 0.05f);
				}
			}
			CommitSourcePose();
		}
		if (text == "horse")
		{
			string text5 = HorseMarkings[Mathf.Clamp(a.horseMarkings, 0, 4)];
			if (text5 != null)
			{
				string text6 = "horse_markings_" + text5 + text2;
				if (horseMarkLayer == null)
				{
					horseMarkLayer = CompanionOverlay(a, "horse" + text2, text6);
				}
				if (horseMarkTexture != text6 && horseMarkLayer != null)
				{
					horseMarkTexture = text6;
					foreach (MeshRenderer renderer in horseMarkLayer.renderers)
					{
						renderer.sharedMaterial = MinecraftEntityModels.Material(text6);
					}
				}
			}
			SyncCompanionOverlay(horseMarkLayer, text5 != null, Color.white, a.health);
		}
		SyncCompanionOverlay(rideableSaddle, a.mountSaddle && !a.IsBaby, Color.white, a.health);
		if (rideableSaddle != null)
		{
			string[] array = new string[3] { "left_saddle_line", "right_saddle_line", "reins" };
			foreach (string key in array)
			{
				if (rideableSaddle.parts.TryGetValue(key, out var value))
				{
					value.gameObject.SetActive(a.mountRidden);
				}
			}
		}
		bool flag = !a.IsBaby && a.mountArmor != null && !a.mountArmor.IsEmpty;
		string text7 = (flag ? a.mountArmor.id.Substring(10).Split('_')[0] : null);
		if (text7 == "golden")
		{
			text7 = "gold";
		}
		string text8 = (text.Contains("nautilus") ? "nautilus_armor_" : "horse_armor_") + text7;
		if (flag && rideableArmor != null && rideableArmorTexture != text8)
		{
			rideableArmorTexture = text8;
			foreach (MeshRenderer renderer2 in rideableArmor.renderers)
			{
				renderer2.sharedMaterial = MinecraftEntityModels.Material(text8);
			}
		}
		Color color = Color.white;
		if (flag && text7 == "leather")
		{
			int num5 = MinecraftItemTintTextures.DyedColor(a.mountArmor);
			color = new Color((float)((num5 >> 16) & 0xFF) / 255f, (float)((num5 >> 8) & 0xFF) / 255f, (float)(num5 & 0xFF) / 255f);
		}
		SyncCompanionOverlay(rideableArmor, flag, color, a.health);
		SyncCompanionOverlay(rideableArmorOverlay, flag && text7 == "leather", Color.white, a.health);
	}

	public void AnimateSchoolWildlife(MinecraftEntityWorld.Actor a, float age)
	{
		if (!MinecraftEntityWorld.IsSchoolWildlife(a.definition.id))
		{
			return;
		}
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		float walk = a.walk - a.walkSpeed * (1f - num);
		float speed = Mathf.Min(1f, Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num));
		float num2 = (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f);
		BeginSourcePose(Kind);
		if (Kind == "bat")
		{
			if (a.BatResting)
			{
				SourcePoseAngle("head", 1, num2);
			}
			ApplySourceAnimation(a.BatResting ? "bat/bat_resting" : "bat/bat_flying", (age - (float)a.BatAnimationStart) / 20f);
		}
		else if (Kind == "silverfish")
		{
			for (int i = 0; i < 7; i++)
			{
				float num3 = age * 0.9f + (float)i * 0.15f * Mathf.PI;
				float radians = MinecraftPhysics.Cos(num3) * Mathf.PI * 0.05f * (float)(1 + Mathf.Abs(i - 2));
				float num4 = MinecraftPhysics.Sin(num3) * Mathf.PI * 0.2f * (float)Mathf.Abs(i - 2);
				SourcePoseAngle("segment" + i, 1, radians);
				SourcePoseOffset("segment" + i, Vector3.right * num4);
				int num5 = i switch
				{
					1 => 2, 
					4 => 1, 
					2 => 0, 
					_ => -1, 
				};
				if (num5 >= 0)
				{
					SourcePoseAngle("layer" + num5, 1, radians);
					if (num5 > 0)
					{
						SourcePoseOffset("layer" + num5, Vector3.right * num4);
					}
				}
			}
		}
		else if (Kind == "bogged" || Kind == "parched")
		{
			AnimateWildlifeSkeleton(a, age, walk, speed, num2);
			foreach (Bone bone in bones)
			{
				if (bone.name == "mushrooms")
				{
					bone.transform.gameObject.SetActive(!a.sheared);
				}
			}
		}
		else
		{
			AnimateIllager(a, age, walk, speed, num2);
		}
		CommitSourcePose();
		if (Kind == "bogged")
		{
			if (boggedClothing == null)
			{
				float units = a.health.BodyBounds.size.y / a.Height;
				boggedClothing = MinecraftEntityModels.Create(base.transform, "bogged_outer_layer", units);
				MeshRenderer[] componentsInChildren = boggedClothing.GetComponentsInChildren<MeshRenderer>();
				foreach (MeshRenderer meshRenderer in componentsInChildren)
				{
					meshRenderer.sharedMaterial = MinecraftEntityModels.Material("bogged_overlay");
					a.health.RegisterVisualRenderer(meshRenderer);
				}
			}
			boggedClothing.BeginSourcePose("bogged_outer_layer");
			boggedClothing.SetSeated(seated);
			boggedClothing.AnimateWildlifeSkeleton(a, age, walk, speed, num2);
			boggedClothing.CommitSourcePose();
		}
		if (a.WildlifeWeapon != null && !a.WildlifeWeapon.IsEmpty)
		{
			UpdateWildlifeWeapon(a);
		}
		else if (wildlifeWeapon != null)
		{
			wildlifeWeapon.gameObject.SetActive(value: false);
		}
	}

	private void AnimateWildlifeSkeleton(MinecraftEntityWorld.Actor a, float age, float walk, float speed, float yaw)
	{
		SourcePoseRotation("head", new Vector3(0f, yaw, 0f));
		SourcePoseRotation("right_leg", new Vector3(MinecraftPhysics.Cos(walk * 0.6662f) * 1.4f * speed, 0f, 0f));
		SourcePoseRotation("left_leg", new Vector3(MinecraftPhysics.Cos(walk * 0.6662f + Mathf.PI) * 1.4f * speed, 0f, 0f));
		float num = MinecraftPhysics.Cos(walk * 0.6662f + Mathf.PI) * speed;
		float num2 = MinecraftPhysics.Cos(walk * 0.6662f) * speed;
		if (seated)
		{
			num -= Mathf.PI / 5f;
			num2 -= Mathf.PI / 5f;
			SourcePoseRotation("right_leg", new Vector3(Mathf.PI * -9f / 20f, Mathf.PI / 10f, Mathf.PI / 40f));
			SourcePoseRotation("left_leg", new Vector3(Mathf.PI * -9f / 20f, -Mathf.PI / 10f, -Mathf.PI / 40f));
		}
		if (a.usingBow || a.HasPlayerTarget || a.TargetEntity != null)
		{
			SourcePoseRotation("right_arm", new Vector3(-Mathf.PI / 2f, yaw - 0.1f, 0f));
			SourcePoseRotation("left_arm", new Vector3(-Mathf.PI / 2f, yaw + 0.5f, 0f));
			return;
		}
		float num3 = MinecraftPhysics.Cos(age * 0.09f) * 0.05f + 0.05f;
		float num4 = MinecraftPhysics.Sin(age * 0.067f) * 0.05f;
		SourcePoseRotation("right_arm", new Vector3(num + num4, 0f, num3));
		SourcePoseRotation("left_arm", new Vector3(num2 - num4, 0f, 0f - num3));
	}

	private void AnimateIllager(MinecraftEntityWorld.Actor a, float age, float walk, float speed, float yaw)
	{
		SourcePoseRotation("head", new Vector3(0f, yaw, 0f));
		float x = MinecraftPhysics.Cos(walk * 0.6662f + Mathf.PI) * speed;
		float x2 = MinecraftPhysics.Cos(walk * 0.6662f) * speed;
		SourcePoseRotation("right_leg", new Vector3(MinecraftPhysics.Cos(walk * 0.6662f) * 0.7f * speed, 0f, 0f));
		SourcePoseRotation("left_leg", new Vector3(MinecraftPhysics.Cos(walk * 0.6662f + Mathf.PI) * 0.7f * speed, 0f, 0f));
		if (seated)
		{
			x = (x2 = -Mathf.PI / 5f);
			SourcePoseRotation("right_leg", new Vector3(Mathf.PI * -9f / 20f, Mathf.PI / 10f, Mathf.PI / 40f));
			SourcePoseRotation("left_leg", new Vector3(Mathf.PI * -9f / 20f, -Mathf.PI / 10f, -Mathf.PI / 40f));
		}
		SourcePoseRotation("right_arm", new Vector3(x, 0f, 0f));
		SourcePoseRotation("left_arm", new Vector3(x2, 0f, 0f));
		bool flag = a.HasPlayerTarget || a.TargetEntity != null;
		bool flag2 = Kind == "vindicator" && !flag;
		if (Kind == "pillager" || Kind == "piglin" || Kind == "piglin_baby")
		{
			if (a.CrossbowState == 1)
			{
				float t = Mathf.Clamp01(((float)a.CrossbowUseTicks + Mathf.Clamp01(age - (float)(a.age - 1))) / (float)a.CrossbowChargeDuration);
				SourcePoseRotation("right_arm", new Vector3(-0.97079635f, -0.8f, 0f));
				SourcePoseRotation("left_arm", new Vector3(Mathf.Lerp(-0.97079635f, -Mathf.PI / 2f, t), Mathf.Lerp(0.4f, 0.85f, t), 0f));
			}
			else
			{
				SourcePoseRotation("right_arm", new Vector3(-1.4707963f, yaw - 0.3f, 0f));
				SourcePoseRotation("left_arm", new Vector3(-1.5f, yaw + 0.6f, 0f));
			}
		}
		else if (flag)
		{
			float num = Mathf.Clamp01(age - (float)(a.age - 1));
			float num2 = ((a.WildlifeSwingTicks > 0) ? Mathf.Clamp01(((float)(6 - a.WildlifeSwingTicks) + num) / 6f) : 0f);
			float num3 = MinecraftPhysics.Sin(num2 * Mathf.PI);
			float num4 = MinecraftPhysics.Sin((1f - (1f - num2) * (1f - num2)) * Mathf.PI);
			float num5 = MinecraftPhysics.Cos(age * 0.09f) * 0.05f + 0.05f;
			float num6 = MinecraftPhysics.Sin(age * 0.067f) * 0.05f;
			x = -1.8849558f + MinecraftPhysics.Cos(age * 0.09f) * 0.15f + num3 * 2.2f - num4 * 0.4f + num6;
			x2 = MinecraftPhysics.Cos(age * 0.19f) * 0.5f + num3 * 1.2f - num4 * 0.4f - num6;
			SourcePoseRotation("right_arm", new Vector3(x, Mathf.PI / 20f, num5));
			SourcePoseRotation("left_arm", new Vector3(x2, -Mathf.PI / 20f, 0f - num5));
		}
		foreach (Bone bone in bones)
		{
			if (bone.name == "arms")
			{
				bone.transform.gameObject.SetActive(flag2);
			}
			else if (bone.name == "right_arm" || bone.name == "left_arm")
			{
				bone.transform.gameObject.SetActive(!flag2);
			}
			else if (bone.name == "hat")
			{
				bone.transform.gameObject.SetActive(value: false);
			}
		}
	}

	private void UpdateWildlifeWeapon(MinecraftEntityWorld.Actor a)
	{
		string text = MinecraftHeldItemView.ModelFor(a.WildlifeWeapon, a.DrownedThrowing ? "trident" : null, 0f);
		if (Kind == "pillager" || Kind == "piglin" || Kind == "piglin_brute")
		{
			if (a.CrossbowState == 1)
			{
				float num = (float)a.CrossbowUseTicks / (float)a.CrossbowChargeDuration;
				text = "item/crossbow_pulling_" + ((num >= 1f) ? 2 : ((num >= 0.58f) ? 1 : 0));
			}
			else if (a.CrossbowState >= 2)
			{
				text = "item/crossbow_arrow";
			}
		}
		if ((Kind == "bogged" || Kind == "parched") && a.usingBow)
		{
			text = "item/bow_pulling_" + ((a.bowTicks >= 18) ? 2 : ((a.bowTicks > 13) ? 1 : 0));
		}
		if (wildlifeWeapon == null)
		{
			Transform transform = null;
			foreach (Bone bone in bones)
			{
				if (bone.name == "right_arm")
				{
					transform = bone.transform;
					break;
				}
			}
			if (transform == null)
			{
				return;
			}
			wildlifeWeapon = new GameObject("Source mob main-hand item").transform;
			wildlifeWeapon.SetParent(transform, worldPositionStays: false);
			wildlifeWeapon.gameObject.AddComponent<MeshFilter>();
			MeshRenderer renderer = wildlifeWeapon.gameObject.AddComponent<MeshRenderer>();
			a.health.RegisterVisualRenderer(renderer);
		}
		wildlifeWeapon.gameObject.SetActive(value: true);
		if (wildlifeWeaponModel == text)
		{
			return;
		}
		string key = text + ((Kind == "vex") ? "|vex" : "");
		if (!wildlifeWeaponMeshes.TryGetValue(key, out var value) || value == null || value.vertexCount == 0)
		{
			bool flag = a.WildlifeWeapon.id == "minecraft:trident";
			Texture2D texture2D = (flag ? MinecraftSpecialItemModels.TridentTexture : (MinecraftItemTintTextures.Texture(a.WildlifeWeapon, text) ?? MinecraftItemModels.Texture(text) ?? (MinecraftItemRegistry.WorldSprite(a.WildlifeWeapon) as Texture2D)));
			if (texture2D == null)
			{
				wildlifeWeapon.gameObject.SetActive(value: false);
				return;
			}
			value = (flag ? UnityEngine.Object.Instantiate(MinecraftSpecialItemModels.TridentMesh) : MinecraftHeldItemView.BuildMesh(texture2D));
			if (value == null || value.vertexCount == 0)
			{
				wildlifeWeapon.gameObject.SetActive(value: false);
				return;
			}
			Vector3[] vertices = value.vertices;
			Matrix4x4 matrix4x = Matrix4x4.Scale(new Vector3(1f, -1f, -1f));
			if (Kind == "vex")
			{
				matrix4x = matrix4x * Matrix4x4.Scale(Vector3.one * 0.55f) * Matrix4x4.Translate(new Vector3(3f / 64f, -5f / 32f, 5f / 64f));
			}
			Matrix4x4 matrix4x2 = matrix4x * Matrix4x4.Rotate(Quaternion.AngleAxis(-90f, Vector3.right)) * Matrix4x4.Rotate(Quaternion.AngleAxis(180f, Vector3.up)) * Matrix4x4.Translate(new Vector3(1f, 2f, -10f) / 16f) * MinecraftItemModels.DisplayTransform(text, left: false, firstPerson: false);
			if (flag)
			{
				matrix4x2 = matrix4x2 * Matrix4x4.Translate(-Vector3.one * 0.5f) * Matrix4x4.Scale(new Vector3(1f, 1f, -1f));
			}
			if (Kind == "bogged" || Kind == "parched")
			{
				matrix4x2 = Matrix4x4.Translate(Vector3.right / 16f) * matrix4x2;
			}
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] = matrix4x2.MultiplyPoint3x4(vertices[i]);
			}
			value.vertices = vertices;
			if (flag && matrix4x2.determinant < 0f)
			{
				int[] triangles = value.triangles;
				for (int j = 0; j < triangles.Length; j += 3)
				{
					int num2 = triangles[j + 1];
					triangles[j + 1] = triangles[j + 2];
					triangles[j + 2] = num2;
				}
				value.triangles = triangles;
			}
			value.RecalculateNormals();
			value.RecalculateBounds();
			Material value2 = new Material(Resources.Load<Shader>("MinecraftEntity"))
			{
				mainTexture = texture2D,
				name = "Source mob " + text
			};
			wildlifeWeaponMeshes[key] = value;
			wildlifeWeaponMaterials[key] = value2;
		}
		wildlifeWeapon.GetComponent<MeshFilter>().sharedMesh = value;
		wildlifeWeapon.GetComponent<MeshRenderer>().sharedMaterial = wildlifeWeaponMaterials[key];
		wildlifeWeaponModel = text;
	}

	public void AnimateSimpleMob(MinecraftEntityWorld.Actor actor, float age)
	{
		if (Kind == "villager" || Kind == "zombie_villager")
		{
			UpdateVillagerAppearance(actor);
		}
		bool flag = Kind == "spider" || Kind == "cave_spider";
		bool flag2 = Kind == "witch";
		bool flag3 = Kind == "husk" || Kind == "zombie_villager";
		bool flag4 = Kind == "stray";
		if (!flag && !flag2 && !flag3 && !flag4)
		{
			return;
		}
		if (!simplePoseReady)
		{
			simplePoseReady = true;
			MinecraftEntityModels.Model model = MinecraftEntityModels.Get(Kind + (actor.IsBaby ? "_baby" : ""));
			foreach (Bone bone2 in bones)
			{
				Vector3 sourceRotation = Vector3.zero;
				if (model != null)
				{
					MinecraftEntityModels.Part[] parts = model.parts;
					foreach (MinecraftEntityModels.Part part in parts)
					{
						if (part.name == bone2.name)
						{
							sourceRotation = new Vector3(part.rotation[0], part.rotation[1], part.rotation[2]);
							break;
						}
					}
				}
				simpleBones.Add(new SimpleBone
				{
					bone = bone2,
					sourceRotation = sourceRotation
				});
			}
		}
		float num = Mathf.Clamp01(age - (float)(actor.age - 1));
		float num2 = actor.walk - actor.walkSpeed * (1f - num);
		float num3 = Mathf.Min(1f, Mathf.Lerp(actor.walkSpeedOld, actor.walkSpeed, num));
		float num4 = (0f - Mathf.LerpAngle(actor.headYawOld, actor.headYaw, num)) * (Mathf.PI / 180f);
		foreach (SimpleBone simpleBone in simpleBones)
		{
			Bone bone = simpleBone.bone;
			Vector3 sourceRotation2 = simpleBone.sourceRotation;
			bone.transform.localPosition = bone.position;
			if (bone.name == "head")
			{
				sourceRotation2.x = 0f;
				sourceRotation2.y = num4;
			}
			if (flag && bone.name.Contains("leg"))
			{
				float num5 = (bone.name.Contains("middle_hind") ? Mathf.PI : (bone.name.Contains("middle_front") ? (Mathf.PI / 2f) : (bone.name.EndsWith("front_leg", StringComparison.Ordinal) ? 4.712389f : 0f)));
				float num6 = (bone.name.StartsWith("right", StringComparison.Ordinal) ? 1 : (-1));
				sourceRotation2.y += (0f - MinecraftPhysics.Cos(num2 * 0.6662f * 2f + num5)) * 0.4f * num3 * num6;
				sourceRotation2.z += Mathf.Abs(MinecraftPhysics.Sin(num2 * 0.6662f + num5) * 0.4f) * num3 * num6;
			}
			else if (bone.name == "right_leg" || bone.name == "left_leg")
			{
				sourceRotation2.x = MinecraftPhysics.Cos(num2 * 0.6662f + ((bone.name == "left_leg") ? Mathf.PI : 0f)) * 1.4f * num3 * (flag2 ? 0.5f : 1f);
				if (seated)
				{
					sourceRotation2.x = Mathf.PI * -9f / 20f;
					sourceRotation2.y = ((bone.name == "right_leg") ? (Mathf.PI / 10f) : (-Mathf.PI / 10f));
					sourceRotation2.z = ((bone.name == "right_leg") ? (Mathf.PI / 40f) : (-Mathf.PI / 40f));
				}
			}
			else if (flag3 && (bone.name == "right_arm" || bone.name == "left_arm"))
			{
				sourceRotation2.x = -Mathf.PI / ((actor.HasPlayerTarget || actor.TargetEntity != null) ? 1.5f : 2.25f);
				sourceRotation2.y = ((bone.name == "right_arm") ? (-0.1f) : 0.1f);
				sourceRotation2.z = 0f;
			}
			else if (flag4 && (bone.name == "right_arm" || bone.name == "left_arm"))
			{
				if (actor.HasPlayerTarget || actor.TargetEntity != null)
				{
					sourceRotation2.x = -Mathf.PI / 2f;
					sourceRotation2.y = num4 + ((bone.name == "right_arm") ? (-0.1f) : 0.5f);
					sourceRotation2.z = 0f;
				}
				else
				{
					sourceRotation2.x = (0f - MinecraftPhysics.Cos(num2 * 0.6662f + ((bone.name == "left_arm") ? Mathf.PI : 0f))) * 1.4f * num3;
				}
			}
			else if (flag2 && bone.name == "nose")
			{
				float num7 = 0.01f * (float)Math.Abs(actor.health.GetInstanceID() % 10);
				sourceRotation2.x = MinecraftPhysics.Sin(age * num7) * 4.5f * (Mathf.PI / 180f);
				sourceRotation2.z = MinecraftPhysics.Cos(age * num7) * 2.5f * (Mathf.PI / 180f);
				if (actor.WitchDrinking)
				{
					bone.transform.localPosition = new Vector3(0f, -1f, 1.5f) / 16f;
					sourceRotation2.x = -0.9f;
				}
			}
			bone.transform.localRotation = JavaSpecialRotation(sourceRotation2);
		}
		base.transform.localRotation = (actor.ZombieVillagerConverting ? Quaternion.Euler(0f, 0f - (float)(Math.Cos(Math.Floor(age) * 3.25) * Math.PI * 0.4), 0f) : Quaternion.identity);
		if (flag2)
		{
			UpdateWitchPotion(actor);
		}
	}

	private void UpdateWitchPotion(MinecraftEntityWorld.Actor actor)
	{
		if (!actor.WitchDrinking || string.IsNullOrEmpty(actor.WitchPotion))
		{
			if (witchHeldPotion != null)
			{
				witchHeldPotion.gameObject.SetActive(value: false);
			}
			return;
		}
		if (witchHeldPotion == null)
		{
			Transform transform = null;
			foreach (Bone bone in bones)
			{
				if (bone.name == "nose")
				{
					transform = bone.transform;
					break;
				}
			}
			if (transform == null)
			{
				return;
			}
			witchHeldPotion = new GameObject("Witch drinking potion").transform;
			witchHeldPotion.SetParent(transform, worldPositionStays: false);
			witchHeldPotion.gameObject.AddComponent<MeshFilter>();
			MeshRenderer renderer = witchHeldPotion.gameObject.AddComponent<MeshRenderer>();
			actor.health.RegisterVisualRenderer(renderer);
			Quaternion quaternion = Quaternion.AngleAxis(-180f, Vector3.forward) * Quaternion.AngleAxis(140f, Vector3.right) * Quaternion.AngleAxis(-10f, Vector3.forward) * Quaternion.AngleAxis(180f, Vector3.right);
			witchHeldPotion.localPosition = new Vector3(0.0625f, -0.25f, 0f) + quaternion * new Vector3(0f, -0.1875f, 0f);
			witchHeldPotion.localRotation = quaternion;
			witchHeldPotion.localScale = Vector3.one * 0.5f;
		}
		witchHeldPotion.gameObject.SetActive(value: true);
		if (witchVisualPotion == actor.WitchPotion)
		{
			return;
		}
		string witchPotion = actor.WitchPotion;
		if (!witchPotionMeshes.TryGetValue(witchPotion, out var value) || value == null || value.vertexCount == 0)
		{
			Texture2D texture2D = MinecraftItemTintTextures.Texture(new MinecraftItemStack("minecraft:potion")
			{
				components = { ["minecraft:potion_contents"] = "{potion:\"minecraft:" + witchPotion + "\"}" }
			});
			if (texture2D == null)
			{
				witchHeldPotion.gameObject.SetActive(value: false);
				return;
			}
			value = MinecraftHeldItemView.BuildMesh(texture2D);
			if (value == null || value.vertexCount == 0)
			{
				witchHeldPotion.gameObject.SetActive(value: false);
				return;
			}
			Material value2 = new Material(Resources.Load<Shader>("MinecraftEntity"))
			{
				name = "Witch " + witchPotion,
				mainTexture = texture2D
			};
			witchPotionMeshes[witchPotion] = value;
			witchPotionMaterials[witchPotion] = value2;
		}
		witchHeldPotion.GetComponent<MeshFilter>().sharedMesh = value;
		witchHeldPotion.GetComponent<MeshRenderer>().sharedMaterial = witchPotionMaterials[witchPotion];
		witchVisualPotion = witchPotion;
	}

	private void UpdateVillagerAppearance(MinecraftEntityWorld.Actor actor)
	{
		string text = actor.VillagerType ?? "plains";
		string text2 = actor.VillagerProfession ?? "none";
		string text3 = Kind + (actor.IsBaby ? "_baby" : "");
		string text4 = Kind + (actor.IsBaby ? "_baby_type_" : "_type_") + text;
		string text5 = ((!actor.IsBaby && text2 != "none") ? (Kind + "_profession_" + text2) : null);
		string[] array = new string[5] { "stone", "iron", "gold", "emerald", "diamond" };
		string text6 = ((text5 != null && text2 != "nitwit") ? (Kind + "_profession_level_" + array[Mathf.Clamp(actor.VillagerLevel, 1, 5) - 1]) : null);
		string text7 = text3 + "/" + text4 + "/" + text5 + "/" + text6;
		if (text7 == villagerAppearance)
		{
			return;
		}
		villagerAppearance = text7;
		if (!hatsLoaded)
		{
			hatsLoaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEntities/villager-appearance");
			if (textAsset != null)
			{
				VillagerHat[] hats = JsonUtility.FromJson<VillagerHats>(textAsset.text).hats;
				foreach (VillagerHat villagerHat in hats)
				{
					villagerHats[villagerHat.texture] = villagerHat.hat;
				}
			}
			clearVillagerTexture = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false)
			{
				name = "Empty villager layer"
			};
			clearVillagerTexture.SetPixel(0, 0, Color.clear);
			clearVillagerTexture.Apply();
		}
		string value;
		string text8 = (villagerHats.TryGetValue(Kind + "_type_" + text, out value) ? value : "none");
		string value2;
		string text9 = (villagerHats.TryGetValue(Kind + "_profession_" + text2, out value2) ? value2 : "none");
		bool flag = text9 == "none" || (text9 == "partial" && text8 != "full");
		foreach (Bone bone in bones)
		{
			MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
			if (component == null)
			{
				continue;
			}
			bool flag2 = false;
			Transform parent = bone.transform;
			while (parent != null && parent != base.transform)
			{
				if (parent.name == "head")
				{
					flag2 = true;
					break;
				}
				parent = parent.parent;
			}
			string text10 = text7 + ((flag2 && !flag) ? "/no_type_head" : "/full");
			if (!villagerMaterials.TryGetValue(text10, out var value3))
			{
				value3 = new Material(Resources.Load<Shader>("MinecraftVillager"))
				{
					name = "26.3 " + text10,
					mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + text3)
				};
				value3.SetTexture("_TypeTex", VillagerTexture(text4));
				value3.SetTexture("_ProfessionTex", VillagerTexture(text5));
				value3.SetTexture("_LevelTex", VillagerTexture(text6));
				value3.SetFloat("_UseType", (!flag2 || flag) ? 1 : 0);
				villagerMaterials[text10] = value3;
			}
			component.sharedMaterial = value3;
		}
	}

	private static Texture2D VillagerTexture(string name)
	{
		if (name == null)
		{
			return clearVillagerTexture;
		}
		return Resources.Load<Texture2D>("MinecraftEntities/Textures/" + name) ?? clearVillagerTexture;
	}

	private static Vector3 SourceVector(float[] p)
	{
		if (p != null)
		{
			return new Vector3(p[0], p[1], p[2]);
		}
		return Vector3.zero;
	}

	private static Vector3 SourceToUnity(Vector3 p)
	{
		return new Vector3(p.x, 0f - p.y, 0f - p.z) / 16f;
	}

	private static Quaternion SourceRotation(Vector3 r)
	{
		return Quaternion.AngleAxis((0f - r.z) * 57.29578f, Vector3.forward) * Quaternion.AngleAxis((0f - r.y) * 57.29578f, Vector3.up) * Quaternion.AngleAxis(r.x * 57.29578f, Vector3.right);
	}

	public void BeginSourcePose(string modelId)
	{
		if (sourceBones == null)
		{
			sourceBones = new Dictionary<string, SourceBone>();
			sourcePoseModel = null;
		}
		if (sourcePoseModel != modelId)
		{
			sourcePoseModel = null;
			sourceBones.Clear();
			MinecraftEntityModels.Model model = MinecraftEntityModels.Get(modelId);
			if (model == null)
			{
				return;
			}
			MinecraftEntityModels.Part[] parts = model.parts;
			foreach (MinecraftEntityModels.Part part in parts)
			{
				foreach (Bone bone in bones)
				{
					if (bone.name == part.name)
					{
						sourceBones[part.name] = new SourceBone
						{
							transform = bone.transform,
							origin = SourceVector(part.offset),
							angles = SourceVector(part.rotation),
							baseScale = part.scale
						};
						break;
					}
				}
			}
			sourcePoseModel = modelId;
		}
		foreach (SourceBone value in sourceBones.Values)
		{
			value.position = value.origin;
			value.rotation = value.angles;
			value.scale = Vector3.one * value.baseScale;
		}
	}

	public void SourcePoseRotation(string bone, Vector3 radians)
	{
		if (sourceBones.TryGetValue(bone, out var value))
		{
			value.rotation = radians;
		}
	}

	public void SourcePoseOffset(string bone, Vector3 pixels)
	{
		if (sourceBones.TryGetValue(bone, out var value))
		{
			value.position += pixels;
		}
	}

	public void SourcePoseAngle(string bone, int axis, float radians)
	{
		if (sourceBones.TryGetValue(bone, out var value))
		{
			value.rotation[axis] = radians;
		}
	}

	public void ApplySourceAnimation(string id, float seconds, float weight = 1f)
	{
		if (!sourceAnimationsLoaded)
		{
			sourceAnimationsLoaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEntities/source-animations");
			if (textAsset != null)
			{
				GenericSourceAnimation[] animations = JsonUtility.FromJson<GenericSourceAnimationCatalog>(textAsset.text).animations;
				foreach (GenericSourceAnimation genericSourceAnimation in animations)
				{
					sourceAnimations[genericSourceAnimation.id] = genericSourceAnimation;
				}
			}
		}
		if (!sourceAnimations.TryGetValue(id, out var value))
		{
			return;
		}
		seconds = Mathf.Max(0f, seconds);
		if (value.loop && value.length > 0f)
		{
			seconds %= value.length;
		}
		GenericSourceChannel[] channels = value.channels;
		foreach (GenericSourceChannel genericSourceChannel in channels)
		{
			if (sourceBones.TryGetValue(genericSourceChannel.bone, out var value2) && genericSourceChannel.frames.Length != 0)
			{
				GenericSourceFrame[] frames = genericSourceChannel.frames;
				int j;
				for (j = 0; j < frames.Length && seconds > frames[j].time; j++)
				{
				}
				int num = Mathf.Max(0, j - 1);
				j = Mathf.Min(frames.Length - 1, num + 1);
				float num2 = ((j == num) ? 0f : Mathf.Clamp01((seconds - frames[num].time) / (frames[j].time - frames[num].time)));
				Vector3 vector = SourceVector(frames[num].value);
				Vector3 vector2 = SourceVector(frames[j].value);
				Vector3 vector5;
				if (frames[j].catmull)
				{
					Vector3 vector3 = SourceVector(frames[Mathf.Max(0, num - 1)].value);
					Vector3 vector4 = SourceVector(frames[Mathf.Min(frames.Length - 1, j + 1)].value);
					float num3 = num2 * num2;
					float num4 = num3 * num2;
					vector5 = 0.5f * (2f * vector + (-vector3 + vector2) * num2 + (2f * vector3 - 5f * vector + 4f * vector2 - vector4) * num3 + (-vector3 + 3f * vector - 3f * vector2 + vector4) * num4);
				}
				else
				{
					vector5 = Vector3.LerpUnclamped(vector, vector2, num2);
				}
				vector5 *= weight;
				if (genericSourceChannel.target == "rotation")
				{
					value2.rotation += vector5 * (Mathf.PI / 180f);
				}
				else if (genericSourceChannel.target == "position")
				{
					value2.position += new Vector3(vector5.x, 0f - vector5.y, vector5.z);
				}
				else if (genericSourceChannel.target == "scale")
				{
					value2.scale += vector5 - Vector3.one * weight;
				}
			}
		}
	}

	public void CommitSourcePose()
	{
		foreach (SourceBone value in sourceBones.Values)
		{
			value.transform.localPosition = SourceToUnity(value.position);
			value.transform.localRotation = SourceRotation(value.rotation);
			value.transform.localScale = value.scale;
		}
	}

	public void AnimateSpecial(MinecraftEntityWorld.Actor a, float age)
	{
		if (Kind != "warden" && Kind != "enderman" && Kind != "iron_golem" && Kind != "ghast")
		{
			return;
		}
		EnsureSpecialPose();
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		float walk = a.walk - a.walkSpeed * (1f - num);
		float amount = Mathf.Min(Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num), 1f);
		float yaw = (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f);
		foreach (SpecialBone specialBone in specialBones)
		{
			specialBone.position = specialBone.basePosition;
			specialBone.rotation = specialBone.baseRotation;
			specialBone.scale = Vector3.one;
		}
		base.transform.localPosition = Vector3.zero;
		base.transform.localRotation = Quaternion.identity;
		base.transform.localScale = Vector3.one;
		if (Kind == "warden")
		{
			AnimateSourceWarden(a, age, walk, amount, yaw, num);
		}
		else if (Kind == "enderman")
		{
			AnimateSourceEnderman(a, age, walk, amount, yaw);
		}
		else if (Kind == "iron_golem")
		{
			AnimateSourceGolem(a, walk, amount, yaw, num);
		}
		else
		{
			for (int i = 0; i < 9; i++)
			{
				SetSpecialRotation("tentacle" + i, new Vector3(0.2f * MinecraftPhysics.Sin(age * 0.3f + (float)i) + 0.4f, 0f, 0f));
			}
			string text = (a.GhastCharging ? "ghast_shooting" : "ghast");
			if (baseTexture != text)
			{
				baseTexture = text;
				foreach (SpecialBone specialBone2 in specialBones)
				{
					if (specialBone2.renderer != null)
					{
						specialBone2.renderer.sharedMaterial = MinecraftEntityModels.Material(text);
					}
				}
			}
		}
		foreach (SpecialBone specialBone3 in specialBones)
		{
			specialBone3.transform.localPosition = specialBone3.position;
			specialBone3.transform.localRotation = JavaSpecialRotation(specialBone3.rotation);
			specialBone3.transform.localScale = specialBone3.scale;
		}
		UpdateSpecialLayers(a, age, num);
	}

	private void EnsureSpecialPose()
	{
		if (specialReady)
		{
			return;
		}
		specialReady = true;
		specialProperties = new MaterialPropertyBlock();
		renderNoise = new System.Random(GetInstanceID());
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get(Kind);
		foreach (Bone bone in bones)
		{
			Vector3 baseRotation = Vector3.zero;
			if (model != null)
			{
				MinecraftEntityModels.Part[] parts = model.parts;
				foreach (MinecraftEntityModels.Part part in parts)
				{
					if (part.name == bone.name)
					{
						baseRotation = new Vector3(part.rotation[0], part.rotation[1], part.rotation[2]);
						break;
					}
				}
			}
			SpecialBone specialBone = new SpecialBone
			{
				name = bone.name,
				transform = bone.transform,
				basePosition = bone.position,
				baseRotation = baseRotation,
				renderer = bone.transform.GetComponent<MeshRenderer>()
			};
			specialBones.Add(specialBone);
			specialBoneNames[bone.name] = specialBone;
		}
		if (Kind == "warden")
		{
			AddSpecialEmissive("warden_bioluminescent_layer", "bio", "head", "left_arm", "right_arm", "left_leg", "right_leg");
			AddSpecialEmissive("warden_pulsating_spots_1", "spots1", "body", "head", "left_arm", "right_arm", "left_leg", "right_leg");
			AddSpecialEmissive("warden_pulsating_spots_2", "spots2", "body", "head", "left_arm", "right_arm", "left_leg", "right_leg");
			AddSpecialEmissive("warden", "tendrils", "left_tendril", "right_tendril");
			AddSpecialEmissive("warden_heart", "heart", "body");
		}
		else if (Kind == "enderman")
		{
			AddSpecialEmissive("enderman_eyes", "eyes", "head");
		}
	}

	private static Quaternion JavaSpecialRotation(Vector3 rotation)
	{
		return Quaternion.AngleAxis((0f - rotation.z) * 57.29578f, Vector3.forward) * Quaternion.AngleAxis((0f - rotation.y) * 57.29578f, Vector3.up) * Quaternion.AngleAxis(rotation.x * 57.29578f, Vector3.right);
	}

	private void SetSpecialRotation(string name, Vector3 rotation)
	{
		if (specialBoneNames.TryGetValue(name, out var value))
		{
			value.rotation = rotation;
		}
	}

	private void AddSpecialRotation(string name, Vector3 rotation)
	{
		if (specialBoneNames.TryGetValue(name, out var value))
		{
			value.rotation += rotation;
		}
	}

	private static float InterpolatedPulse(int remaining, float alpha)
	{
		return Mathf.Clamp01(((remaining == 10) ? (10f * alpha) : ((remaining > 0) ? ((float)(remaining + 1) - alpha) : 0f)) / 10f);
	}

	private void AnimateSourceWarden(MinecraftEntityWorld.Actor a, float age, float walk, float amount, float yaw, float alpha)
	{
		float num = Mathf.Min(0.5f, 3f * amount);
		float num2 = Mathf.Min(0.35f, num);
		float num3 = walk * 0.8662f;
		float num4 = MinecraftPhysics.Sin(num3);
		float num5 = MinecraftPhysics.Cos(num3);
		float num6 = age * 0.1f;
		SetSpecialRotation("head", new Vector3(Mathf.LerpAngle(a.specialHeadPitchOld, a.specialHeadPitch, alpha) * (Mathf.PI / 180f) + 1.2f * MinecraftPhysics.Cos(num3 + Mathf.PI / 2f) * num2 + 0.06f * MinecraftPhysics.Sin(num6), yaw, 0.3f * num4 * num + 0.06f * MinecraftPhysics.Cos(num6)));
		SetSpecialRotation("body", new Vector3(num5 * num2 + 0.025f * MinecraftPhysics.Cos(num6), 0f, 0.1f * num4 * num + 0.025f * MinecraftPhysics.Sin(num6)));
		SetSpecialRotation("left_leg", new Vector3(num5 * num, 0f, 0f));
		SetSpecialRotation("right_leg", new Vector3(MinecraftPhysics.Cos(num3 + Mathf.PI) * num, 0f, 0f));
		SetSpecialRotation("left_arm", new Vector3(-0.8f * num5 * num, 0f, 0f));
		SetSpecialRotation("right_arm", new Vector3(-0.8f * num4 * num, 0f, 0f));
		float num7 = InterpolatedPulse(a.WardenTendrilTicks, alpha) * (float)(Math.Cos((double)age * 2.25) * Math.PI * 0.10000000149011612);
		SetSpecialRotation("left_tendril", new Vector3(num7, 0f, 0f));
		SetSpecialRotation("right_tendril", new Vector3(0f - num7, 0f, 0f));
		if (a.WardenAttackTicks > 0)
		{
			ApplyWardenAnimation("WARDEN_ATTACK", Mathf.Max(0f, (float)(10 - a.WardenAttackTicks - 1) + alpha) / 20f);
		}
		string text = ((a.WardenPose == "emerging") ? "WARDEN_EMERGE" : ((a.WardenPose == "digging") ? "WARDEN_DIG" : ((a.WardenPose == "roaring") ? "WARDEN_ROAR" : ((a.WardenPose == "sniffing") ? "WARDEN_SNIFF" : ((a.WardenPose == "sonic_boom") ? "WARDEN_SONIC_BOOM" : null)))));
		if (text != null)
		{
			ApplyWardenAnimation(text, Mathf.Max(0f, (float)(a.WardenPoseTicks - 1) + alpha) / 20f);
		}
	}

	private void ApplyWardenAnimation(string id, float seconds)
	{
		if (!wardenAnimationsLoaded)
		{
			wardenAnimationsLoaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEntities/warden-animations26_3");
			if (textAsset != null)
			{
				SourceAnimation[] animations = JsonUtility.FromJson<SourceAnimations>(textAsset.text).animations;
				foreach (SourceAnimation sourceAnimation in animations)
				{
					wardenAnimations[sourceAnimation.id] = sourceAnimation;
				}
			}
		}
		if (!wardenAnimations.TryGetValue(id, out var value))
		{
			return;
		}
		if (value.looping)
		{
			seconds %= value.length;
		}
		SourceChannel[] channels = value.channels;
		foreach (SourceChannel sourceChannel in channels)
		{
			if (specialBoneNames.TryGetValue(sourceChannel.bone, out var value2) && sourceChannel.frames.Length != 0)
			{
				SourceFrame[] frames = sourceChannel.frames;
				int j;
				for (j = 0; j + 1 < frames.Length && seconds > frames[j + 1].time; j++)
				{
				}
				int num = Mathf.Min(j + 1, frames.Length - 1);
				float num2 = ((num == j) ? 0f : Mathf.Clamp01((seconds - frames[j].time) / (frames[num].time - frames[j].time)));
				Vector3 vector5;
				if (frames[num].interpolation == "CATMULLROM")
				{
					Vector3 vector = FrameValue(frames[Mathf.Max(0, j - 1)]);
					Vector3 vector2 = FrameValue(frames[j]);
					Vector3 vector3 = FrameValue(frames[num]);
					Vector3 vector4 = FrameValue(frames[Mathf.Min(frames.Length - 1, num + 1)]);
					vector5 = 0.5f * (2f * vector2 + (-vector + vector3) * num2 + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * (num2 * num2) + (-vector + 3f * vector2 - 3f * vector3 + vector4) * (num2 * num2 * num2));
				}
				else
				{
					vector5 = Vector3.LerpUnclamped(FrameValue(frames[j]), FrameValue(frames[num]), num2);
				}
				if (sourceChannel.target == "ROTATION")
				{
					value2.rotation += vector5 * (Mathf.PI / 180f);
				}
				else if (sourceChannel.target == "POSITION")
				{
					value2.position += new Vector3(vector5.x, vector5.y, 0f - vector5.z) / 16f;
				}
				else if (sourceChannel.target == "SCALE")
				{
					value2.scale += vector5 - Vector3.one;
				}
			}
		}
	}

	private static Vector3 FrameValue(SourceFrame frame)
	{
		return new Vector3(frame.value[0], frame.value[1], frame.value[2]);
	}

	private void AnimateSourceEnderman(MinecraftEntityWorld.Actor a, float age, float walk, float amount, float yaw)
	{
		float num = walk * 0.6662f;
		float num2 = MinecraftPhysics.Sin(age * 0.067f) * 0.05f;
		float num3 = MinecraftPhysics.Cos(age * 0.09f) * 0.05f + 0.05f;
		float num4 = MinecraftPhysics.Cos(num + Mathf.PI) * amount + num2;
		float num5 = MinecraftPhysics.Cos(num) * amount - num2;
		float num6 = MinecraftPhysics.Cos(num) * 1.4f * amount;
		float num7 = MinecraftPhysics.Cos(num + Mathf.PI) * 1.4f * amount;
		if (seated)
		{
			num4 -= Mathf.PI / 5f;
			num5 -= Mathf.PI / 5f;
			num6 = (num7 = Mathf.PI * -9f / 20f);
		}
		float t = Mathf.Clamp01(age - (float)(a.age - 1));
		SetSpecialRotation("head", new Vector3(Mathf.LerpAngle(a.specialHeadPitchOld, a.specialHeadPitch, t) * (Mathf.PI / 180f), yaw, 0f));
		SetSpecialRotation("right_arm", new Vector3(Mathf.Clamp(num4 * 0.5f, -0.4f, 0.4f), 0f, num3));
		SetSpecialRotation("left_arm", new Vector3(Mathf.Clamp(num5 * 0.5f, -0.4f, 0.4f), 0f, 0f - num3));
		SetSpecialRotation("right_leg", new Vector3(Mathf.Clamp(num6 * 0.5f, -0.4f, 0.4f), seated ? (Mathf.PI / 10f) : 0.005f, seated ? (Mathf.PI / 40f) : 0.005f));
		SetSpecialRotation("left_leg", new Vector3(Mathf.Clamp(num7 * 0.5f, -0.4f, 0.4f), seated ? (-Mathf.PI / 10f) : (-0.005f), seated ? (-Mathf.PI / 40f) : (-0.005f)));
		if (a.EndermanCarriedBlock != null)
		{
			SetSpecialRotation("right_arm", new Vector3(-0.5f, 0f, 0.05f));
			SetSpecialRotation("left_arm", new Vector3(-0.5f, 0f, -0.05f));
		}
		if (a.EndermanCreepy)
		{
			if (specialBoneNames.TryGetValue("head", out var value))
			{
				value.position += Vector3.up * 5f / 16f;
			}
			if (specialBoneNames.TryGetValue("hat", out var value2))
			{
				value2.position -= Vector3.up * 5f / 16f;
			}
			float num8 = a.health.BodyBounds.size.x / a.definition.width;
			base.transform.localPosition = new Vector3(NextRenderGaussian() * 0.02f * num8, 0f, NextRenderGaussian() * 0.02f * num8);
		}
		if (carriedVisualId != a.EndermanCarriedBlock)
		{
			carriedVisualId = a.EndermanCarriedBlock;
			if (carriedVisual != null)
			{
				UnityEngine.Object.Destroy(carriedVisual.gameObject);
			}
			if (carriedMesh != null)
			{
				UnityEngine.Object.Destroy(carriedMesh);
			}
			carriedVisual = null;
			carriedMesh = null;
			if (carriedVisualId != null)
			{
				Matrix4x4 matrix = Matrix4x4.Scale(new Vector3(1f, -1f, -1f)) * Matrix4x4.Translate(new Vector3(0f, 0.6875f, -0.75f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(20f, Vector3.right)) * Matrix4x4.Rotate(Quaternion.AngleAxis(45f, Vector3.up)) * Matrix4x4.Translate(new Vector3(0.25f, 0.1875f, 0.25f)) * Matrix4x4.Scale(new Vector3(-0.5f, -0.5f, 0.5f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(90f, Vector3.up));
				carriedVisual = CreateSpecialBlock(carriedVisualId, a.EndermanCarriedState, base.transform.GetChild(0), matrix, out carriedMesh);
			}
		}
	}

	private float NextRenderGaussian()
	{
		double d = Math.Max(1E-12, renderNoise.NextDouble());
		double num = renderNoise.NextDouble();
		return (float)(Math.Sqrt(-2.0 * Math.Log(d)) * Math.Cos(Math.PI * 2.0 * num));
	}

	private static float SpecialTriangleWave(float value, float period)
	{
		return (Mathf.Abs(value % period - period * 0.5f) - period * 0.25f) / (period * 0.25f);
	}

	private void AnimateSourceGolem(MinecraftEntityWorld.Actor a, float walk, float amount, float yaw, float alpha)
	{
		float x2;
		float x;
		if (a.GolemAttackTicks > 0)
		{
			x2 = (x = -2f + 1.5f * SpecialTriangleWave((float)a.GolemAttackTicks - alpha, 10f));
		}
		else if (a.GolemFlowerTicks > 0)
		{
			x2 = -0.8f + 0.025f * SpecialTriangleWave(a.GolemFlowerTicks, 70f);
			x = 0f;
		}
		else
		{
			x2 = (-0.2f + 1.5f * SpecialTriangleWave(walk, 13f)) * amount;
			x = (-0.2f - 1.5f * SpecialTriangleWave(walk, 13f)) * amount;
		}
		SetSpecialRotation("right_arm", new Vector3(x2, 0f, 0f));
		SetSpecialRotation("left_arm", new Vector3(x, 0f, 0f));
		SetSpecialRotation("head", new Vector3(0f, yaw, 0f));
		SetSpecialRotation("right_leg", new Vector3(-1.5f * SpecialTriangleWave(walk, 13f) * amount, 0f, 0f));
		SetSpecialRotation("left_leg", new Vector3(1.5f * SpecialTriangleWave(walk, 13f) * amount, 0f, 0f));
		if (amount >= 0.01f)
		{
			base.transform.localRotation = Quaternion.AngleAxis(-6.5f * SpecialTriangleWave(walk + 6f, 13f), Vector3.forward);
		}
		int num = ((a.health.Health / a.health.MaxHealth < 0.25f) ? 3 : ((a.health.Health / a.health.MaxHealth < 0.5f) ? 2 : ((a.health.Health / a.health.MaxHealth < 0.75f) ? 1 : 0)));
		if (num != golemCrackStage)
		{
			golemCrackStage = num;
			string overlay = num switch
			{
				1 => "iron_golem_crackiness_low", 
				2 => "iron_golem_crackiness_medium", 
				3 => "iron_golem_crackiness_high", 
				_ => null, 
			};
			foreach (SpecialBone specialBone in specialBones)
			{
				if (specialBone.renderer != null)
				{
					specialBone.renderer.sharedMaterial = MinecraftEntityModels.Material("iron_golem", overlay);
				}
			}
		}
		if (a.GolemFlowerTicks > 0 && flowerVisual == null && specialBoneNames.TryGetValue("right_arm", out var value))
		{
			Matrix4x4 matrix = Matrix4x4.Scale(new Vector3(1f, -1f, -1f)) * Matrix4x4.Translate(new Vector3(-1.1875f, 1.0625f, -0.9375f)) * Matrix4x4.Translate(Vector3.one * 0.5f) * Matrix4x4.Scale(Vector3.one * 0.5f) * Matrix4x4.Rotate(Quaternion.AngleAxis(-90f, Vector3.right)) * Matrix4x4.Translate(-Vector3.one * 0.5f);
			flowerVisual = CreateSpecialBlock("minecraft:poppy", null, value.transform, matrix, out flowerMesh);
		}
		if (flowerVisual != null)
		{
			flowerVisual.gameObject.SetActive(a.GolemFlowerTicks > 0);
		}
	}

	private static Transform CreateSpecialBlock(string id, Dictionary<string, string> state, Transform parent, Matrix4x4 matrix, out Mesh ownedMesh)
	{
		ownedMesh = null;
		MinecraftBlockModels.Geometry geometry = MinecraftBlockModels.Build(id, state);
		if (geometry == null || geometry.IsEmpty)
		{
			return null;
		}
		ownedMesh = UnityEngine.Object.Instantiate(geometry.mesh);
		ownedMesh.name = "Source held block " + id;
		Vector3[] vertices = ownedMesh.vertices;
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] = matrix.MultiplyPoint3x4(vertices[i]);
		}
		ownedMesh.vertices = vertices;
		ownedMesh.RecalculateNormals();
		ownedMesh.RecalculateBounds();
		GameObject obj = new GameObject("Held " + id);
		obj.transform.SetParent(parent, worldPositionStays: false);
		obj.AddComponent<MeshFilter>().sharedMesh = ownedMesh;
		obj.AddComponent<MeshRenderer>().sharedMaterials = geometry.materials;
		return obj.transform;
	}

	private void AddSpecialEmissive(string texture, string layer, params string[] names)
	{
		string key = texture + "/" + layer;
		if (!specialMaterials.TryGetValue(key, out var value))
		{
			Shader shader = Resources.Load<Shader>("MinecraftEntityEmissive");
			if (shader == null)
			{
				return;
			}
			value = new Material(shader)
			{
				name = "Minecraft emissive " + texture,
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + texture)
			};
			if (layer == "eyes")
			{
				value.SetFloat("_SrcBlend", 1f);
				value.SetFloat("_DstBlend", 1f);
			}
			specialMaterials[key] = value;
		}
		foreach (string key2 in names)
		{
			if (specialBoneNames.TryGetValue(key2, out var value2))
			{
				MeshFilter component = value2.transform.GetComponent<MeshFilter>();
				if (!(component == null) && !(component.sharedMesh == null))
				{
					GameObject obj = new GameObject(layer);
					obj.transform.SetParent(value2.transform, worldPositionStays: false);
					obj.AddComponent<MeshFilter>().sharedMesh = component.sharedMesh;
					MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
					meshRenderer.sharedMaterial = value;
					meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
					meshRenderer.receiveShadows = false;
					emissiveParts.Add(new EmissivePart
					{
						renderer = meshRenderer,
						layer = layer
					});
				}
			}
		}
	}

	private void UpdateSpecialLayers(MinecraftEntityWorld.Actor a, float age, float alpha)
	{
		foreach (EmissivePart emissivePart in emissiveParts)
		{
			float num = ((emissivePart.layer == "spots1") ? Mathf.Max(0f, MinecraftPhysics.Cos(age * 0.045f) * 0.25f) : ((emissivePart.layer == "spots2") ? Mathf.Max(0f, MinecraftPhysics.Cos(age * 0.045f + Mathf.PI) * 0.25f) : ((emissivePart.layer == "heart") ? InterpolatedPulse(a.WardenHeartTicks, alpha) : ((emissivePart.layer == "tendrils") ? InterpolatedPulse(a.WardenTendrilTicks, alpha) : 1f))));
			if (Kind == "warden" && a.health.Amplifier("invisibility") >= 0)
			{
				num = 0f;
			}
			emissivePart.renderer.enabled = num > 0f;
			specialProperties.Clear();
			specialProperties.SetColor("_Color", new Color(1f, 1f, 1f, num));
			emissivePart.renderer.SetPropertyBlock(specialProperties);
		}
	}

	private void OnDestroy()
	{
		if (carriedMesh != null)
		{
			UnityEngine.Object.Destroy(carriedMesh);
		}
		if (flowerMesh != null)
		{
			UnityEngine.Object.Destroy(flowerMesh);
		}
	}

	private static Material UtilityMaterial(string key)
	{
		if (!UtilityTranslucent.TryGetValue(key, out var value))
		{
			value = new Material(Resources.Load<Shader>("MinecraftEntityTranslucent"))
			{
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/" + key)
			};
			UtilityTranslucent[key] = value;
		}
		return value;
	}

	public void AnimateUtilityMob(MinecraftEntityWorld.Actor a, float age)
	{
		if (!MinecraftEntityWorld.IsUtilityMob(a.definition.id))
		{
			return;
		}
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		string text = a.definition.id.Substring(10);
		string text2 = (a.IsBaby ? "_baby" : "");
		if (!utilityReady)
		{
			utilityReady = true;
			if (text == "sulfur_cube")
			{
				foreach (Bone bone in bones)
				{
					MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
					if (component != null)
					{
						component.sharedMaterial = UtilityMaterial(text + text2);
					}
				}
				utilityInner = CompanionOverlay(a, text + text2 + "_inner", text + text2 + "_inner");
				if (utilityInner != null)
				{
					foreach (MeshRenderer renderer in utilityInner.renderers)
					{
						renderer.sharedMaterial = UtilityMaterial(text + text2 + "_inner");
					}
				}
			}
			else
			{
				utilityEyes = CompanionOverlay(a, "copper_golem_eyes", "copper_golem_eyes");
			}
		}
		if (text == "sulfur_cube")
		{
			float num2 = (a.sulfurBlock.IsEmpty ? (Mathf.Lerp(a.CubeSquishOld, a.CubeSquish, num) / ((float)a.CubeSize * 0.5f + 1f)) : 0f);
			float num3 = 1f / (num2 + 1f);
			float num4 = (a.IsBaby ? 1 : 1);
			float num5 = (float)a.sulfurFuse - num + 1f;
			float num6 = ((num5 > 0f && num5 < 10f) ? (1f + Mathf.Pow(1f - num5 / 10f, 4f) * 0.3f) : 1f);
			base.transform.localScale = new Vector3(num3, 1f / num3, num3) * (0.999f * num4 * num6);
			base.transform.localPosition = Vector3.up * 0.000999f * 2.5f;
			foreach (Bone bone2 in bones)
			{
				bone2.transform.localPosition = bone2.position;
				bone2.transform.localRotation = bone2.rotation;
			}
			if (base.transform.childCount > 0)
			{
				base.transform.GetChild(0).localPosition = Vector3.up * (1.5f - (a.IsBaby ? 1.24f : 0.98f) + 0.0625f) * 2.5f;
			}
			SyncCompanionOverlay(utilityInner, a.sulfurBlock.IsEmpty, Color.white, a.health);
			if (utilityInner != null)
			{
				utilityInner.root.localPosition = base.transform.GetChild(0).localPosition;
			}
			UpdateUtilityItem(a, ref utilityHeld, ref utilityHeldKey, a.sulfurBlock, base.transform.GetChild(0), new Vector3(0f, -0.018f, 0f), Quaternion.identity, 1f, hand: false);
			return;
		}
		string text3 = ((a.copperWeather == 1) ? "_exposed" : ((a.copperWeather == 2) ? "_weathered" : ((a.copperWeather == 3) ? "_oxidized" : "")));
		if (utilityTexture != text3)
		{
			utilityTexture = text3;
			foreach (Bone bone3 in bones)
			{
				MeshRenderer component2 = bone3.transform.GetComponent<MeshRenderer>();
				if (component2 != null)
				{
					component2.sharedMaterial = MinecraftEntityModels.Material("copper_golem" + text3);
				}
			}
			if (utilityEyes != null)
			{
				foreach (MeshRenderer renderer2 in utilityEyes.renderers)
				{
					renderer2.sharedMaterial = MinecraftEntityModels.Material("copper_golem_eyes" + text3);
				}
			}
		}
		BeginSourcePose("copper_golem");
		SourcePoseAngle("head", 1, (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f));
		float num7 = a.walk - a.walkSpeed * (1f - num);
		float num8 = Mathf.Min(Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num), 1f);
		ApplySourceAnimation("copper_golem/copper_golem_walk" + (a.copperHeld.IsEmpty ? "" : "_item"), num7 * 0.1f, Mathf.Min(num8 * 2.5f, 1f));
		if (!a.copperHeld.IsEmpty)
		{
			if (sourceBones.TryGetValue("right_arm", out var value))
			{
				value.rotation.x = Mathf.Min(value.rotation.x, -0.87266463f);
				value.rotation.y = Mathf.Min(value.rotation.y, -0.1134464f);
				value.rotation.z = Mathf.Min(value.rotation.z, -0.064577185f);
			}
			if (sourceBones.TryGetValue("left_arm", out var value2))
			{
				value2.rotation.x = Mathf.Min(value2.rotation.x, -0.87266463f);
				value2.rotation.y = Mathf.Max(value2.rotation.y, 0.1134464f);
				value2.rotation.z = Mathf.Max(value2.rotation.z, 0.064577185f);
			}
		}
		if (a.copperState == 0 && a.copperIdleStart >= 0)
		{
			ApplySourceAnimation("copper_golem/copper_golem_idle", (age - (float)a.copperIdleStart) * 0.05f);
		}
		else if (a.copperState > 0)
		{
			ApplySourceAnimation("copper_golem/copper_golem_chest_interaction_" + ((a.copperState == 1) ? "noitem_get" : ((a.copperState == 2) ? "noitem_noget" : ((a.copperState == 3) ? "item_drop" : "item_nodrop"))), (age - (float)a.copperAnimationStart) * 0.05f);
		}
		CommitSourcePose();
		SyncCompanionOverlay(utilityEyes, visible: true, Color.white, a.health);
		if (sourceBones.TryGetValue("right_arm", out var value3))
		{
			UpdateUtilityItem(a, ref utilityHeld, ref utilityHeldKey, a.copperHeld, value3.transform, (a.copperState == 0) ? new Vector3(0f, -0.6f, 0.125f) : new Vector3(-0.125f, -0.3125f, 0.1875f), Quaternion.Euler(0f, (a.copperState == 0) ? 90 : 0, 0f), (a.copperState == 0) ? 0.5f : 0.55f, hand: true);
		}
		if (sourceBones.TryGetValue("head", out var value4))
		{
			UpdateUtilityItem(a, ref utilityAntenna, ref utilityAntennaKey, a.copperAntenna, value4.transform, new Vector3(0f, 1.75f, 0f), Quaternion.identity, 0.5f, hand: false);
		}
	}

	private void UpdateUtilityItem(MinecraftEntityWorld.Actor a, ref Transform visual, ref string key, MinecraftItemStack item, Transform parent, Vector3 offset, Quaternion rotation, float scale, bool hand)
	{
		string text = ((item == null || item.IsEmpty) ? "" : MinecraftBlockItemVisuals.Key(item));
		if (key != text || (text != "" && visual == null))
		{
			if (text == "")
			{
				if (visual != null)
				{
					UnityEngine.Object.Destroy(visual.gameObject);
				}
				visual = null;
				key = text;
			}
			else
			{
				MinecraftBlockModels.Geometry geometry = MinecraftBlockItemVisuals.Geometry(item);
				Mesh mesh = geometry?.mesh;
				Material[] sharedMaterials = geometry?.materials;
				if (mesh == null || mesh.vertexCount == 0)
				{
					string modelId = MinecraftHeldItemView.ModelFor(item, null, 0f);
					Texture2D texture2D = MinecraftItemTintTextures.Texture(item, modelId) ?? MinecraftItemModels.Texture(modelId) ?? (MinecraftItemRegistry.WorldSprite(item) as Texture2D);
					if (texture2D == null)
					{
						if (visual != null)
						{
							visual.gameObject.SetActive(value: false);
						}
						return;
					}
					mesh = MinecraftHeldItemView.BuildMesh(texture2D);
					if (mesh == null || mesh.vertexCount == 0)
					{
						if (visual != null)
						{
							visual.gameObject.SetActive(value: false);
						}
						return;
					}
					sharedMaterials = new Material[1]
					{
						new Material(Resources.Load<Shader>("MinecraftEntity"))
						{
							mainTexture = texture2D
						}
					};
					geometry = null;
				}
				if (visual != null)
				{
					UnityEngine.Object.Destroy(visual.gameObject);
				}
				visual = new GameObject("Utility mob held " + item.id).transform;
				visual.SetParent(parent, worldPositionStays: false);
				Transform obj = new GameObject("Geometry").transform;
				obj.SetParent(visual, worldPositionStays: false);
				obj.localPosition = ((geometry != null) ? (-Vector3.one * 0.5f) : Vector3.zero);
				obj.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
				MeshRenderer meshRenderer = obj.gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterials = sharedMaterials;
				a.health.RegisterVisualRenderer(meshRenderer);
				key = text;
			}
		}
		if (visual != null)
		{
			visual.gameObject.SetActive(value: true);
			visual.localPosition = offset;
			visual.localRotation = rotation;
			visual.localScale = Vector3.one * scale;
		}
	}

	public void AnimateVillager(MinecraftEntityWorld.Actor a, float age)
	{
		if (Kind != "villager")
		{
			return;
		}
		base.transform.localPosition = Vector3.zero;
		base.transform.localRotation = Quaternion.identity;
		if (a.villagerUnhappy > 0)
		{
			foreach (Bone bone in bones)
			{
				if (bone.name == "head")
				{
					bone.transform.localRotation = JavaSpecialRotation(new Vector3(0.4f, (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, Mathf.Clamp01(age - (float)(a.age - 1)))) * (Mathf.PI / 180f), 0.3f * MinecraftPhysics.Sin(0.45f * age)));
				}
			}
		}
		if (!a.VillagerSleeping)
		{
			return;
		}
		Vector3 villagerBedDirection = a.VillagerBedDirection;
		float angle = ((villagerBedDirection.z > 0f) ? 90 : ((!(villagerBedDirection.x < 0f)) ? ((villagerBedDirection.z < 0f) ? 270 : 180) : 0));
		Quaternion rotation = base.transform.parent.rotation;
		base.transform.localPosition = Quaternion.Inverse(rotation) * (-villagerBedDirection * ((a.IsBaby ? 0.81f : 1.62f) - 0.1f) * 2.5f);
		base.transform.localRotation = Quaternion.Inverse(rotation) * Quaternion.AngleAxis(angle, Vector3.up) * Quaternion.AngleAxis(90f, Vector3.forward) * Quaternion.AngleAxis(90f, Vector3.up);
		foreach (Bone bone2 in bones)
		{
			if (bone2.name.Contains("leg") || bone2.name == "head")
			{
				bone2.transform.localRotation = bone2.rotation;
			}
		}
	}

	private void WildBoneVisible(string name, bool visible, bool descendants = true)
	{
		if (sourceBones.TryGetValue(name, out var value))
		{
			MeshRenderer component;
			if (descendants)
			{
				value.transform.gameObject.SetActive(visible);
			}
			else if (value.transform.TryGetComponent<MeshRenderer>(out component))
			{
				component.enabled = visible;
			}
		}
	}

	private void WildQuadruped(float walk, float amount)
	{
		float radians = Mathf.Cos(walk * 0.6662f) * 1.4f * amount;
		float radians2 = Mathf.Cos(walk * 0.6662f + Mathf.PI) * 1.4f * amount;
		SourcePoseAngle("right_hind_leg", 0, radians);
		SourcePoseAngle("left_front_leg", 0, radians);
		SourcePoseAngle("left_hind_leg", 0, radians2);
		SourcePoseAngle("right_front_leg", 0, radians2);
	}

	private void WildBeePose(MinecraftEntityWorld.Actor a, float age, float alpha)
	{
		WildBoneVisible("stinger", !a.beeStung);
		if (!a.grounded)
		{
			float num = Mathf.Cos(age * 120.32113f * (Mathf.PI / 180f)) * Mathf.PI * 0.15f;
			SourcePoseAngle("right_wing", 1, 0f);
			SourcePoseAngle("right_wing", 2, num);
			SourcePoseAngle("left_wing", 1, 0f);
			SourcePoseAngle("left_wing", 2, 0f - num);
			string[] array = new string[3] { "front_legs", "middle_legs", "back_legs" };
			foreach (string bone in array)
			{
				SourcePoseAngle(bone, 0, Mathf.PI / 4f);
			}
			if (a.wildAngryTicks <= 0)
			{
				float num2 = Mathf.Cos(age * 0.18f);
				SourcePoseAngle("bone", 0, 0.1f + num2 * Mathf.PI * 0.025f);
				SourcePoseOffset("bone", Vector3.down * (num2 * 0.9f));
				SourcePoseAngle("front_legs", 0, (0f - num2) * Mathf.PI * 0.1f + Mathf.PI / 8f);
				SourcePoseAngle("back_legs", 0, (0f - num2) * Mathf.PI * 0.05f + Mathf.PI / 4f);
			}
		}
		if (sourceBones.TryGetValue("bone", out var value))
		{
			value.rotation.x = Mathf.LerpAngle(value.rotation.x * 57.29578f, 177.13522f, Mathf.Lerp(a.wildStandOld, a.wildStand, alpha)) * (Mathf.PI / 180f);
		}
	}

	private void WildArmadilloPose(MinecraftEntityWorld.Actor a, float age, float walk, float amount)
	{
		bool flag = a.armadilloState == "scared";
		WildBoneVisible("body", !flag, descendants: false);
		WildBoneVisible("cube", flag);
		WildBoneVisible("tail", !flag);
		string[] wildLegs = WildLegs;
		foreach (string text in wildLegs)
		{
			WildBoneVisible(text, !flag);
		}
		string text2 = (a.IsBaby ? "armadillo_baby" : "armadillo");
		if (a.armadilloState == "idle")
		{
			ApplySourceAnimation(text2 + "/" + text2 + "_walk", walk * 0.05f * 16.5f, Mathf.Min(amount * 2.5f, 1f));
		}
		else if (a.armadilloState == "rolling")
		{
			ApplySourceAnimation(text2 + "/" + text2 + "_roll_up", (age - (float)a.wildPoseStart) / 20f);
		}
		else if (a.armadilloState == "unrolling")
		{
			ApplySourceAnimation(text2 + "/" + text2 + "_roll_out", (age - (float)a.wildPoseStart) / 20f);
		}
		else
		{
			ApplySourceAnimation(text2 + "/" + text2 + "_roll_up", 0.5f);
		}
	}

	private void WildFoxPose(MinecraftEntityWorld.Actor a, float age, float walk, float amount)
	{
		string[] wildLegs = WildLegs;
		foreach (string text in wildLegs)
		{
			WildBoneVisible(text, !a.wildSleeping);
		}
		if (a.IsBaby && !a.wildSleeping)
		{
			ApplySourceAnimation("fox_baby/fox_baby_walk", walk * 0.05f, Mathf.Min(amount * 2.5f, 1f));
		}
		else if (!a.wildSleeping)
		{
			WildQuadruped(walk, amount);
		}
		float t = Mathf.Clamp01(age - (float)(a.age - 1));
		float num = Mathf.Lerp(a.foxCrouchOld, a.foxCrouch, t);
		base.transform.localRotation = Quaternion.AngleAxis((a.foxPounceTicks > 0 || a.foxFaceplantTicks > 0) ? Mathf.LerpAngle(a.foxPitchOld, a.foxPitch, t) : 0f, Vector3.right);
		if (num > 0f)
		{
			SourcePoseOffset("head", Vector3.up * num * (a.IsBaby ? 0.5f : 1f));
			if (!a.IsBaby)
			{
				SourcePoseOffset("body", Vector3.up * num);
			}
			if (a.foxPounceTicks > 0)
			{
				SourcePoseOffset("body", Vector3.down * num / 2f);
				SourcePoseOffset("head", Vector3.down * num / 2f);
			}
			else
			{
				if (sourceBones.TryGetValue("body", out var value))
				{
					value.rotation.x += Mathf.PI / 30f;
				}
				float num2 = Mathf.Cos(age) * 0.05f;
				SourcePoseAngle("body", 1, num2);
				wildLegs = WildLegs;
				foreach (string text2 in wildLegs)
				{
					SourcePoseAngle(text2, 2, num2 * (text2.Contains("front") ? 0.5f : 1f));
				}
			}
		}
		if (a.foxFaceplantTicks > 0)
		{
			WildQuadruped(age * 0.67f * 0.4662f / 0.6662f, 1f / 14f);
		}
		if (a.wildSleeping)
		{
			SourcePoseAngle("body", 2, -Mathf.PI / 2f);
			if (a.IsBaby)
			{
				SourcePoseAngle("body", 0, -Mathf.PI / 18f);
				SourcePoseOffset("body", new Vector3(-1.5f, 1.5f, -1.5f));
				SourcePoseAngle("tail", 0, Mathf.PI * -25f / 36f);
				SourcePoseOffset("tail", new Vector3(-0.7f, 0.9f, 0.6f));
				SourcePoseOffset("head", new Vector3(-2f, 2.8f, -4f));
			}
			else
			{
				SourcePoseOffset("body", Vector3.up * 5f);
				SourcePoseAngle("tail", 0, Mathf.PI * -5f / 6f);
				SourcePoseOffset("head", new Vector3(2f, 2.99f, 0f));
			}
			SourcePoseRotation("head", new Vector3(0f, Mathf.PI * -2f / 3f, Mathf.Cos(age * 0.027f) / 22f));
		}
	}

	private void WildPandaPose(MinecraftEntityWorld.Actor a, float age, float alpha, float walk, float amount)
	{
		WildQuadruped(walk, amount);
		float num = Mathf.Lerp(a.wildSitOld, a.wildSitAmount, alpha);
		if (num > 0f)
		{
			SourceBone value4;
			if (a.IsBaby)
			{
				if (sourceBones.TryGetValue("body", out var value))
				{
					value.rotation.x = Mathf.Lerp(value.rotation.x, Mathf.PI / 18f, num);
					value.position.z = Mathf.Lerp(value.position.z, -1.5f, num);
				}
				if (sourceBones.TryGetValue("head", out var value2))
				{
					value2.position.z = Mathf.Lerp(value2.position.z, -11.5f, num);
					value2.position.y = Mathf.Lerp(value2.position.y, 17.5f, num);
				}
				string[] wildLegs = WildLegs;
				foreach (string text in wildLegs)
				{
					if (sourceBones.TryGetValue(text, out var value3))
					{
						value3.position.z = Mathf.Lerp(value3.position.z, text.Contains("front") ? (-5) : 3, num);
					}
				}
			}
			else if (sourceBones.TryGetValue("body", out value4))
			{
				value4.rotation.x = Mathf.Lerp(value4.rotation.x, 1.7407963f, num);
			}
			if (sourceBones.TryGetValue("head", out var value5))
			{
				value5.rotation.x = Mathf.Lerp(value5.rotation.x, Mathf.PI / 2f, num);
			}
			SourcePoseAngle("right_front_leg", 2, -0.27079642f * num);
			SourcePoseAngle("left_front_leg", 2, 0.27079642f * num);
			SourcePoseAngle("right_hind_leg", 2, 0.5707964f * num);
			SourcePoseAngle("left_hind_leg", 2, -0.5707964f * num);
		}
		if (a.wildEatTicks > 0)
		{
			float num2 = Mathf.Sin(age * 0.6f);
			SourcePoseAngle("head", 0, Mathf.PI / 2f + 0.2f * num2);
			SourcePoseAngle("right_front_leg", 0, -0.4f - 0.2f * num2);
			SourcePoseAngle("left_front_leg", 0, -0.4f - 0.2f * num2);
		}
		if (a.IsBaby && a.wildAttackTicks > 0)
		{
			float num3 = 20 - a.wildAttackTicks;
			SourcePoseAngle("head", 0, (num3 < 15f) ? (-Mathf.PI / 4f * num3 / 14f) : (-Mathf.PI / 4f * (1f - (num3 - 15f) / 5f)));
		}
	}

	private void WildBearPose(MinecraftEntityWorld.Actor a, float alpha, float walk, float amount)
	{
		WildQuadruped(walk, amount);
		float num = Mathf.Pow(Mathf.Lerp(a.wildStandOld, a.wildStand, alpha), 2f);
		float num2 = (a.IsBaby ? 0.5f : 1f);
		if (sourceBones.TryGetValue("body", out var value))
		{
			value.rotation.x -= num * Mathf.PI * 0.35f;
		}
		SourcePoseOffset("body", Vector3.up * (num * num2 * 2f));
		string[] companionFront = CompanionFront;
		foreach (string text in companionFront)
		{
			SourcePoseOffset(text, new Vector3(0f, -20f, 4f) * (num * num2));
			if (sourceBones.TryGetValue(text, out var value2))
			{
				value2.rotation.x -= num * Mathf.PI * 0.45f;
			}
		}
		SourcePoseOffset("head", new Vector3(0f, -24f, 13f) * num);
		if (sourceBones.TryGetValue("head", out var value3))
		{
			value3.rotation.x += num * Mathf.PI * 0.15f;
		}
	}

	private void WildParrotPose(MinecraftEntityWorld.Actor a, float age, float alpha, float walk, float amount)
	{
		float num = (Mathf.Sin(Mathf.Lerp(a.flapOld, a.flap, alpha)) + 1f) * Mathf.Lerp(a.flapSpeedOld, a.flapSpeed, alpha);
		if (a.wildSit)
		{
			string[] array = new string[7] { "head", "tail", "body", "left_wing", "right_wing", "left_leg", "right_leg" };
			foreach (string bone in array)
			{
				SourcePoseOffset(bone, Vector3.up * 1.9f);
			}
			if (sourceBones.TryGetValue("tail", out var value))
			{
				value.rotation.x += Mathf.PI / 6f;
			}
			array = new string[2] { "left_leg", "right_leg" };
			foreach (string key in array)
			{
				if (sourceBones.TryGetValue(key, out var value2))
				{
					value2.rotation.x += Mathf.PI / 2f;
				}
			}
			return;
		}
		float num2 = Mathf.Cos(walk * 0.6662f) * 1.4f * amount;
		float num3 = Mathf.Cos(walk * 0.6662f + Mathf.PI) * 1.4f * amount;
		if (!a.grounded)
		{
			num2 = (num3 = Mathf.PI * 2f / 9f);
		}
		if (sourceBones.TryGetValue("left_leg", out var value3))
		{
			value3.rotation.x += num2;
		}
		if (sourceBones.TryGetValue("right_leg", out var value4))
		{
			value4.rotation.x += num3;
		}
		SourcePoseAngle("left_wing", 2, -0.0873f - num);
		SourcePoseAngle("right_wing", 2, 0.0873f + num);
		if (a.wildDancing)
		{
			float x = Mathf.Cos(age);
			float num4 = Mathf.Sin(age);
			string[] array = new string[5] { "head", "body", "tail", "left_wing", "right_wing" };
			foreach (string bone2 in array)
			{
				SourcePoseOffset(bone2, new Vector3(x, num4, 0f));
			}
			SourcePoseRotation("head", new Vector3(0f, 0f, num4 * 0.4f));
			SourcePoseAngle("left_leg", 2, -Mathf.PI / 9f);
			SourcePoseAngle("right_leg", 2, Mathf.PI / 9f);
		}
		else
		{
			string[] array = new string[7] { "head", "body", "tail", "left_wing", "right_wing", "left_leg", "right_leg" };
			foreach (string bone3 in array)
			{
				SourcePoseOffset(bone3, Vector3.up * (num * 0.3f));
			}
			if (sourceBones.TryGetValue("tail", out var value5))
			{
				value5.rotation.x += Mathf.Cos(walk * 0.6662f) * 0.3f * amount;
			}
		}
	}

	private void WildAllayPose(MinecraftEntityWorld.Actor a, float age, float alpha, float walk, float amount)
	{
		float num = Mathf.Cos(age * 20f * (Mathf.PI / 180f) + walk) * Mathf.PI * 0.15f + amount;
		float num2 = age * 9f * (Mathf.PI / 180f);
		float num3 = Mathf.Min(amount / 0.3f, 1f);
		float num4 = Mathf.Lerp(a.wildSitOld, a.wildSitAmount, alpha);
		if (a.wildDancing)
		{
			float f = age * 8f * (Mathf.PI / 180f) + amount;
			SourcePoseAngle("root", 2, Mathf.Cos(f) * 16f * (Mathf.PI / 180f));
			SourcePoseAngle("head", 1, Mathf.Cos(f) * 30f * (Mathf.PI / 180f));
			SourcePoseAngle("head", 2, Mathf.Cos(f) * 14f * (Mathf.PI / 180f));
		}
		SourcePoseAngle("right_wing", 0, 0.43633232f * (1f - num3));
		SourcePoseAngle("right_wing", 1, -Mathf.PI / 4f + num);
		SourcePoseAngle("left_wing", 0, 0.43633232f * (1f - num3));
		SourcePoseAngle("left_wing", 1, Mathf.PI / 4f - num);
		SourcePoseAngle("body", 0, num3 * Mathf.PI / 4f);
		SourcePoseOffset("root", Vector3.up * (Mathf.Cos(num2) * 0.25f * (1f - num3)));
		float x = num4 * Mathf.Lerp(-Mathf.PI / 3f, Mathf.PI * -13f / 36f, num3);
		float num5 = 0.43633232f - Mathf.Cos(num2 + 4.712389f) * Mathf.PI * 0.075f * (1f - num3) * (1f - num4);
		SourcePoseRotation("right_arm", new Vector3(x, Mathf.PI * 4f / 45f * num4, num5));
		SourcePoseRotation("left_arm", new Vector3(x, Mathf.PI * -4f / 45f * num4, 0f - num5));
	}

	private void WildHeldItem(MinecraftEntityWorld.Actor a, float age)
	{
		string text = a.definition.id.Substring(10);
		int num;
		if (!a.wildHeld.IsEmpty)
		{
			switch (text)
			{
			case "panda":
				num = (a.wildSit ? 1 : 0);
				break;
			default:
				num = 0;
				break;
			case "allay":
			case "fox":
				num = 1;
				break;
			}
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		if (wildHeldRoot == null && !flag)
		{
			return;
		}
		if (wildHeldRoot == null)
		{
			wildHeldRoot = new GameObject("26.3 held item").transform;
			wildHeldRoot.SetParent(base.transform.GetChild(0), worldPositionStays: false);
			wildHeldRoot.gameObject.AddComponent<MeshFilter>();
			wildHeldRenderer = wildHeldRoot.gameObject.AddComponent<MeshRenderer>();
			a.health.RegisterVisualRenderer(wildHeldRenderer);
		}
		wildHeldRoot.gameObject.SetActive(flag);
		if (!flag)
		{
			return;
		}
		string text2 = MinecraftBlockItemVisuals.Key(a.wildHeld);
		if (text2 != wildHeldKey)
		{
			MinecraftBlockModels.Geometry geometry = MinecraftBlockItemVisuals.Geometry(a.wildHeld);
			Mesh value;
			if (geometry != null)
			{
				value = geometry.mesh;
				wildHeldRenderer.sharedMaterials = geometry.materials;
			}
			else
			{
				string modelId = MinecraftHeldItemView.ModelFor(a.wildHeld, null, 0f);
				Texture2D texture2D = MinecraftItemTintTextures.Texture(a.wildHeld, modelId) ?? MinecraftItemModels.Texture(modelId) ?? (MinecraftItemRegistry.WorldSprite(a.wildHeld) as Texture2D);
				if (texture2D == null)
				{
					wildHeldRoot.gameObject.SetActive(value: false);
					return;
				}
				if (!wildItemMeshes.TryGetValue(texture2D, out value) || value == null || value.vertexCount == 0)
				{
					value = MinecraftHeldItemView.BuildMesh(texture2D);
					if (value == null || value.vertexCount == 0)
					{
						wildHeldRoot.gameObject.SetActive(value: false);
						return;
					}
					wildItemMeshes[texture2D] = value;
				}
				if (wildItemMaterial == null)
				{
					wildItemMaterial = new Material(Resources.Load<Shader>("MinecraftEntity"));
				}
				wildItemMaterial.mainTexture = texture2D;
				wildHeldRenderer.sharedMaterial = wildItemMaterial;
			}
			if (value == null || value.vertexCount == 0)
			{
				wildHeldRoot.gameObject.SetActive(value: false);
				return;
			}
			wildHeldRoot.GetComponent<MeshFilter>().sharedMesh = value;
			wildHeldKey = text2;
		}
		wildHeldRenderer.enabled = a.health.Amplifier("invisibility") < 0;
		wildHeldRoot.localScale = Vector3.one;
		SourceBone value3;
		if (text == "fox" && sourceBones.TryGetValue("head", out var value2))
		{
			wildHeldRoot.SetParent(value2.transform, worldPositionStays: false);
			float num2 = (a.IsBaby ? 0.75f : 1f);
			Vector3 vector = ((!a.wildSleeping) ? new Vector3(0.06f, a.IsBaby ? 0.26f : 0.27f, -0.5f) : (a.IsBaby ? new Vector3(0.4f, 0.26f, 0.15f) : new Vector3(0.46f, 0.26f, 0.22f)));
			wildHeldRoot.localPosition = new Vector3(vector.x, 0f - vector.y, 0f - vector.z) * num2;
			wildHeldRoot.localRotation = Quaternion.AngleAxis(90f, Vector3.right) * (a.wildSleeping ? Quaternion.AngleAxis(-90f, Vector3.forward) : Quaternion.identity);
			wildHeldRoot.localScale = Vector3.one * num2;
		}
		else if (text == "allay" && sourceBones.TryGetValue("body", out value3))
		{
			wildHeldRoot.SetParent(value3.transform, worldPositionStays: false);
			Quaternion quaternion = Quaternion.AngleAxis(sourceBones["right_arm"].rotation.x * 57.29578f, Vector3.right);
			wildHeldRoot.localPosition = new Vector3(0f, -0.0625f, -0.1875f) + quaternion * new Vector3(7f / 160f, 0f, 0f);
			wildHeldRoot.localRotation = quaternion;
			wildHeldRoot.localScale = Vector3.one * 0.7f;
		}
		else
		{
			wildHeldRoot.SetParent(base.transform.GetChild(0), worldPositionStays: false);
			float num3 = Mathf.Sin(age * 0.6f);
			wildHeldRoot.localPosition = new Vector3(0.1f, -1.4f + ((a.wildEatTicks > 0) ? (0.09f * num3) : 0f), 0.6f + ((a.wildEatTicks > 0) ? (0.2f * num3 + 0.2f) : 0f));
			wildHeldRoot.localRotation = Quaternion.identity;
		}
	}

	public void AnimateShoulderParrot(MinecraftEntityWorld.Actor a, float age, float yaw, float pitch)
	{
		BeginSourcePose("parrot");
		string text = "parrot_" + a.wildVariant;
		if (text != wildPoseTexture)
		{
			wildPoseTexture = text;
			foreach (Bone bone in bones)
			{
				MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
				if (component != null)
				{
					component.sharedMaterial = MinecraftEntityModels.Material(text);
				}
			}
		}
		SourcePoseRotation("head", new Vector3(pitch, 0f - yaw, 0f) * (Mathf.PI / 180f));
		SourcePoseAngle("left_wing", 2, -0.0873f);
		SourcePoseAngle("right_wing", 2, 0.0873f);
		if (sourceBones.TryGetValue("tail", out var value))
		{
			value.rotation.x += Mathf.Cos(a.walk * 0.6662f) * 0.3f * a.walkSpeed;
		}
		CommitSourcePose();
	}

	public void AnimateWildPassive(MinecraftEntityWorld.Actor a, float age)
	{
		if (!MinecraftEntityWorld.IsWildPassive(a.definition.id))
		{
			return;
		}
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		float walk = (a.walk - a.walkSpeed * (1f - num)) * (float)((!a.IsBaby) ? 1 : 3);
		float amount = Mathf.Min(Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num), 1f);
		string text = a.definition.id.Substring(10);
		string text2 = (a.IsBaby ? "_baby" : "");
		string text3 = text + text2;
		BeginSourcePose(text3);
		if (!wildPoseReady)
		{
			wildPoseReady = true;
			foreach (Bone bone in bones)
			{
				MeshRenderer component = bone.transform.GetComponent<MeshRenderer>();
				if (component != null)
				{
					wildBaseRenderers.Add(component);
				}
			}
		}
		string text4 = text3;
		switch (text)
		{
		case "bee":
			text4 = "bee" + ((a.wildAngryTicks > 0) ? "_angry" : "") + (a.beeNectar ? "_nectar" : "") + text2;
			break;
		case "fox":
			text4 = "fox" + ((a.wildVariant == "snow") ? "_snow" : "") + (a.wildSleeping ? "_sleep" : "") + text2;
			break;
		case "panda":
		{
			string text5 = MinecraftEntityWorld.VisiblePandaGene(a);
			text4 = "panda" + ((text5 == "normal") ? "" : ("_" + text5)) + text2;
			break;
		}
		case "parrot":
			text4 = "parrot_" + a.wildVariant;
			break;
		}
		if (text4 != wildPoseTexture)
		{
			wildPoseTexture = text4;
			foreach (MeshRenderer wildBaseRenderer in wildBaseRenderers)
			{
				wildBaseRenderer.sharedMaterial = MinecraftEntityModels.Material(text4);
			}
		}
		SourcePoseAngle("head", 1, (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f));
		switch (text)
		{
		case "bee":
			WildBeePose(a, age, num);
			break;
		case "armadillo":
			WildArmadilloPose(a, age, walk, amount);
			break;
		case "fox":
			WildFoxPose(a, age, walk, amount);
			break;
		case "panda":
			WildPandaPose(a, age, num, walk, amount);
			break;
		case "polar_bear":
			WildBearPose(a, num, walk, amount);
			break;
		case "parrot":
			WildParrotPose(a, age, num, walk, amount);
			break;
		case "allay":
			WildAllayPose(a, age, num, walk, amount);
			break;
		}
		CommitSourcePose();
		WildHeldItem(a, age);
	}

	public void AnimateBreeze(MinecraftEntityWorld.Actor a, float age, bool layer = false)
	{
		if (a.definition.id != "minecraft:breeze")
		{
			return;
		}
		BeginSourcePose(Kind);
		ApplySourceAnimation("breeze/idle", age / 20f);
		if (a.BreezePose != "idle")
		{
			ApplySourceAnimation("breeze/" + a.BreezePose, (age - (float)a.BreezePoseStart) / 20f);
		}
		if (age - (float)a.BreezeSlideBackStart < 20f)
		{
			ApplySourceAnimation("breeze/slide_back", (age - (float)a.BreezeSlideBackStart) / 20f);
		}
		CommitSourcePose();
		if (layer)
		{
			return;
		}
		MeshRenderer[] array;
		if (breezeWind == null)
		{
			float units = 2.5f;
			breezeWind = MinecraftEntityModels.Create(base.transform, "breeze_wind", units);
			breezeEyes = MinecraftEntityModels.Create(base.transform, "breeze_eyes", units);
			if (breezeWindMaterial == null)
			{
				breezeWindMaterial = new Material(Resources.Load<Shader>("MinecraftBreezeWind"))
				{
					mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/breeze_wind")
				};
			}
			if (breezeEyeMaterial == null)
			{
				breezeEyeMaterial = new Material(Resources.Load<Shader>("MinecraftEntityEmissive"))
				{
					mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/breeze_eyes")
				};
			}
			breezeWindRenderers = breezeWind.GetComponentsInChildren<MeshRenderer>();
			array = breezeWindRenderers;
			foreach (MeshRenderer meshRenderer in array)
			{
				meshRenderer.sharedMaterial = breezeWindMaterial;
				a.health.RegisterVisualRenderer(meshRenderer);
			}
			array = breezeEyes.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer2 in array)
			{
				meshRenderer2.sharedMaterial = breezeEyeMaterial;
				a.health.RegisterVisualRenderer(meshRenderer2);
			}
		}
		breezeWind.AnimateBreeze(a, age, layer: true);
		breezeEyes.AnimateBreeze(a, age, layer: true);
		if (breezeProperties == null)
		{
			breezeProperties = new MaterialPropertyBlock();
		}
		breezeProperties.SetVector("_MainTex_ST", new Vector4(1f, 1f, age * 0.02f % 1f, 0f));
		array = breezeWindRenderers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetPropertyBlock(breezeProperties);
		}
	}

	public void AnimateCreaking(MinecraftEntityWorld.Actor a, float age)
	{
		if (Kind != "creaking")
		{
			return;
		}
		BeginSourcePose("creaking");
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		SourcePoseAngle("head", 1, (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f));
		if (a.CreakingCanMove)
		{
			ApplySourceAnimation("creaking/creaking_walk", (a.walk - a.walkSpeed * (1f - num)) * 0.05f, Mathf.Min(Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num), 1f));
		}
		if (a.age - a.CreakingAttackStart < 15)
		{
			ApplySourceAnimation("creaking/creaking_attack", (age - (float)a.CreakingAttackStart) * 0.05f);
		}
		if (a.age - a.CreakingSwayStart < 8)
		{
			ApplySourceAnimation("creaking/creaking_invulnerable", (age - (float)a.CreakingSwayStart) * 0.05f);
		}
		if (a.CreakingTearingDown)
		{
			ApplySourceAnimation("creaking/creaking_death", (age - (float)a.CreakingDeathStart) * 0.05f);
		}
		CommitSourcePose();
		if (creakingEyes == null)
		{
			if (creakingEyesMaterial == null)
			{
				creakingEyesMaterial = new Material(Resources.Load<Shader>("MinecraftEntityEmissive"))
				{
					mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/creaking_eyes"),
					name = "Creaking eyes"
				};
			}
			foreach (Bone bone in bones)
			{
				if (bone.name == "head")
				{
					MeshFilter component = bone.transform.GetComponent<MeshFilter>();
					if (!(component == null))
					{
						creakingEyes = new GameObject("Creaking eyes").transform;
						creakingEyes.SetParent(bone.transform, worldPositionStays: false);
						creakingEyes.gameObject.AddComponent<MeshFilter>().sharedMesh = component.sharedMesh;
						MeshRenderer meshRenderer = creakingEyes.gameObject.AddComponent<MeshRenderer>();
						meshRenderer.sharedMaterial = creakingEyesMaterial;
						a.health.RegisterVisualRenderer(meshRenderer);
					}
					break;
				}
			}
		}
		if (creakingEyes != null)
		{
			creakingEyes.gameObject.SetActive(a.CreakingTearingDown ? a.CreakingEyes : a.CreakingActive);
		}
	}

	public void AnimateDrowned(MinecraftEntityWorld.Actor a, float age, bool overlay = false)
	{
		if (a.definition.id != "minecraft:drowned")
		{
			return;
		}
		BeginSourcePose(Kind);
		float num = Mathf.Clamp01(age - (float)(a.age - 1));
		float num2 = a.walk - a.walkSpeed * (1f - num);
		float num3 = Mathf.Min(1f, Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num));
		float num4 = ((a.WildlifeSwingTicks > 0) ? (1f - ((float)a.WildlifeSwingTicks - num) / 6f) : 0f);
		bool flag = !a.IsBaby || a.WildlifeWeapon == null;
		float num5 = MinecraftPhysics.Sin(num4 * Mathf.PI);
		float x = (flag ? (-Mathf.PI / ((a.HasPlayerTarget || a.TargetEntity != null) ? 1.5f : 2.25f)) : 0f) + num5 * 1.2f - MinecraftPhysics.Sin((1f - (1f - num4) * (1f - num4)) * Mathf.PI) * 0.4f;
		float num6 = 0.1f - (flag ? num5 : (0f - num5)) * 0.6f;
		SourcePoseAngle("head", 1, (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f));
		SourcePoseRotation("right_arm", new Vector3(x, 0f - num6, 0f));
		SourcePoseRotation("left_arm", new Vector3(x, num6, 0f));
		SourcePoseAngle("right_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f) * 1.4f * num3);
		SourcePoseAngle("left_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f + Mathf.PI) * 1.4f * num3);
		if (a.DrownedThrowing)
		{
			SourcePoseRotation("right_arm", new Vector3(-Mathf.PI, 0f, 0f));
		}
		if (a.DrownedSwimming)
		{
			float num7 = MinecraftPhysics.Sin(age * 0.1f);
			SourcePoseRotation("right_arm", new Vector3(Mathf.PI * -4f / 5f + 0.35f * num7, 0f, -0.15f));
			SourcePoseRotation("left_arm", new Vector3(Mathf.PI * -4f / 5f - 0.35f * num7, 0f, 0.15f));
			SourcePoseAngle("right_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f) * 1.4f * num3 + 0.55f * num7);
			SourcePoseAngle("left_leg", 0, MinecraftPhysics.Cos(num2 * 0.6662f + Mathf.PI) * 1.4f * num3 - 0.55f * num7);
		}
		CommitSourcePose();
		if (overlay)
		{
			return;
		}
		if (drownedOverlay == null)
		{
			drownedOverlay = MinecraftEntityModels.Create(base.transform, a.IsBaby ? "drowned_baby_outer_layer" : "drowned_outer_layer", a.health.BodyBounds.size.y / a.Height);
			MeshRenderer[] componentsInChildren = drownedOverlay.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				meshRenderer.sharedMaterial = MinecraftEntityModels.Material("drowned_outer_layer");
				a.health.RegisterVisualRenderer(meshRenderer);
			}
		}
		drownedOverlay.AnimateDrowned(a, age, overlay: true);
		if (a.WildlifeWeapon != null && !a.WildlifeWeapon.IsEmpty)
		{
			UpdateWildlifeWeapon(a);
		}
	}

	public void AnimateEndermite(float age)
	{
		foreach (Bone bone in bones)
		{
			if (bone.name.StartsWith("segment") && int.TryParse(bone.name.Substring(7), out var result))
			{
				float num = age * 0.9f + (float)result * 0.15f * Mathf.PI;
				float num2 = MinecraftPhysics.Cos(num) * Mathf.PI * 0.01f * (float)(1 + Mathf.Abs(result - 2));
				float num3 = MinecraftPhysics.Sin(num) * Mathf.PI * 0.1f * (float)Mathf.Abs(result - 2);
				bone.transform.localPosition = bone.position + Vector3.right * num3 / 16f;
				bone.transform.localRotation = Quaternion.Euler(0f, (0f - num2) * 57.29578f, 0f);
			}
		}
	}

	public void AnimatePhantom(MinecraftEntityWorld.Actor a, float age)
	{
		if (Kind != "phantom")
		{
			return;
		}
		BeginSourcePose("phantom");
		float num = (float)(((double)a.health.GetInstanceID() * 3.0 + (double)age) * 7.448451 * Math.PI / 180.0 % (Math.PI * 2.0));
		float num2 = MinecraftPhysics.Cos(num) * 16f * (Mathf.PI / 180f);
		SourcePoseAngle("left_wing_base", 2, num2);
		SourcePoseAngle("left_wing_tip", 2, num2);
		SourcePoseAngle("right_wing_base", 2, 0f - num2);
		SourcePoseAngle("right_wing_tip", 2, 0f - num2);
		float radians = (0f - (5f + MinecraftPhysics.Cos(num * 2f) * 5f)) * (Mathf.PI / 180f);
		SourcePoseAngle("tail_base", 0, radians);
		SourcePoseAngle("tail_tip", 0, radians);
		CommitSourcePose();
		base.transform.localScale = Vector3.one * (1f + 0.15f * (float)a.PhantomSize);
		base.transform.localRotation = Quaternion.Euler(0f - a.PhantomPitch, 0f, 0f);
		if (phantomEyesReady)
		{
			return;
		}
		phantomEyesReady = true;
		if (phantomEyesMaterial == null)
		{
			phantomEyesMaterial = new Material(Resources.Load<Shader>("MinecraftEntityEmissive"))
			{
				mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/phantom_eyes"),
				name = "Phantom eyes"
			};
		}
		phantomEyesMaterial.SetFloat("_SrcBlend", 1f);
		phantomEyesMaterial.SetFloat("_DstBlend", 1f);
		foreach (Bone bone in bones)
		{
			MeshFilter component = bone.transform.GetComponent<MeshFilter>();
			if (!(component == null))
			{
				GameObject obj = new GameObject("Phantom eyes");
				obj.transform.SetParent(bone.transform, worldPositionStays: false);
				obj.AddComponent<MeshFilter>().sharedMesh = component.sharedMesh;
				MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = phantomEyesMaterial;
				a.health.RegisterVisualRenderer(meshRenderer);
			}
		}
	}

	public void AnimateShulker(MinecraftEntityWorld.Actor a, float age)
	{
		if (a.definition.id != "minecraft:shulker")
		{
			return;
		}
		float x = a.health.BodyBounds.size.x;
		x = 2.5f;
		Vector3[] array = new Vector3[6]
		{
			Vector3.down,
			Vector3.up,
			Vector3.back,
			Vector3.forward,
			Vector3.left,
			Vector3.right
		};
		Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, -array[Mathf.Clamp(a.ShulkerAttachFace, 0, 5)]);
		base.transform.localRotation = quaternion;
		base.transform.localPosition = Vector3.up * 0.5f * x - quaternion * (Vector3.up * 0.5f * x);
		BeginSourcePose("shulker");
		float num = Mathf.Lerp(a.ShulkerOpenOld, a.ShulkerOpen, Mathf.Clamp01(age - (float)(a.age - 1)));
		float num2 = (0.5f + num) * Mathf.PI;
		float num3 = MinecraftPhysics.Sin(num2);
		float num4 = ((num2 > Mathf.PI) ? (MinecraftPhysics.Sin(age * 0.1f) * 0.7f) : 0f);
		SourcePoseOffset("lid", Vector3.up * (16f + num3 * 8f + num4 - 24f));
		SourcePoseAngle("lid", 1, (num > 0.3f) ? (Mathf.Pow(-1f + num3, 4f) * Mathf.PI * 0.125f) : 0f);
		SourcePoseAngle("head", 1, (0f - a.headYaw) * (Mathf.PI / 180f));
		CommitSourcePose();
		if (renderedShulkerColor != a.ShulkerColor)
		{
			renderedShulkerColor = a.ShulkerColor;
			string text = ((a.ShulkerColor >= 0 && a.ShulkerColor < 16) ? MinecraftCompanionData.Dyes[a.ShulkerColor] : null);
			MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].sharedMaterial = MinecraftEntityModels.Material((text == null) ? "shulker" : ("shulker_" + text));
			}
		}
	}

	public void AnimateSniffer(MinecraftEntityWorld.Actor a, float age)
	{
		if (!(a.definition.id != "minecraft:sniffer"))
		{
			float num = Mathf.Clamp01(age - (float)(a.age - 1));
			float num2 = (a.walk - a.walkSpeed * (1f - num)) * (float)((!a.IsBaby) ? 1 : 3);
			float num3 = Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num);
			BeginSourcePose(a.IsBaby ? "sniffer_baby" : "sniffer");
			SourcePoseAngle("head", 1, (0f - Mathf.LerpAngle(a.headYawOld, a.headYaw, num)) * (Mathf.PI / 180f));
			ApplySourceAnimation("sniffer/" + ((a.snifferState == "searching") ? "sniffer_sniff_search" : "sniffer_walk"), num2 * 0.05f * 9f, Mathf.Min(num3 * 100f, 1f));
			string text = ((a.snifferState == "digging") ? "sniffer_dig" : ((a.snifferState == "sniffing") ? "sniffer_longsniff" : ((a.snifferState == "rising") ? "sniffer_stand_up" : ((a.snifferState == "feeling_happy") ? "sniffer_happy" : ((a.snifferState == "scenting") ? "sniffer_sniffsniff" : null)))));
			if (text != null)
			{
				ApplySourceAnimation("sniffer/" + text, (age - (float)a.snifferStateStart) / 20f);
			}
			if (a.IsBaby)
			{
				ApplySourceAnimation("sniffer/baby_transform", 0f);
			}
			CommitSourcePose();
		}
	}
}
