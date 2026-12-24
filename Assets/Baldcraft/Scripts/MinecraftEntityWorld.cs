using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using SchoolMinecraft;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public sealed class MinecraftEntityWorld : MonoBehaviour
{
	public sealed class Actor
	{
		public bool CommandNoAI;

		public float CommandPitch;

		internal bool mobRetaliating;

		internal int mobTargetUnseen;

		public Vector3 specialVelocity;

		public bool GolemPlayerCreated;

		public int GolemAttackTicks;

		public int GolemFlowerTicks;

		internal int golemAnger;

		internal int golemDamageRevision;

		internal int golemCrack;

		internal MinecraftNpcHealth golemTarget;

		internal Actor flowerTarget;

		internal float specialHeadPitch;

		internal float specialHeadPitchOld;

		internal bool specialInitialized;

		internal bool specialPlayerTarget;

		internal MinecraftNpcHealth specialTarget;

		internal readonly List<WardenSuspect> wardenSuspects = new List<WardenSuspect>();

		internal WardenVibration wardenVibration;

		internal int wardenDigCooldown = 1200;

		internal int wardenSniffCooldown;

		internal int wardenDisturbanceTicks;

		internal int wardenVibrationCooldown;

		internal int wardenRecentProjectile;

		internal int wardenTouchCooldown;

		internal int wardenSonicCooldown;

		internal int wardenPoseDuration;

		internal int wardenWanderDelay;

		internal Vector3 wardenDisturbance;

		internal int endermanAngerTicks;

		internal int endermanPendingStare;

		internal int endermanTeleportTicks;

		internal int endermanStareSoundAt = -400;

		internal int endermanTargetChanged;

		internal int endermanRainTick = -1;

		internal int ageLockParticleTicks;

		internal int frogJumpStart;

		internal int amphibianVariant;

		internal int amphibianMoisture;

		internal int amphibianAir = 4800;

		internal int playDeadTicks;

		internal int huntPause;

		internal int tongueTicks;

		internal int tongueCooldown;

		internal int hopDelay;

		internal int eggLayTicks;

		internal int tadpoleAge;

		internal int dolphinPlayTime;

		internal bool pregnant;

		internal bool ageLocked;

		internal bool turtleWasBaby;

		internal Vector3 turtleHome;

		internal Vector3Int? turtleEggCell;

		internal Vector3? pregnancyWater;

		internal int waterSearchTick = -100;

		internal MinecraftNpcHealth waterEnemy;

		internal MinecraftNpcHealth tongueTarget;

		internal bool waterEnemyPlayer;

		internal MinecraftItemStack dolphinToy;

		internal LineRenderer frogTongue;

		internal int animalLoveTicks;

		internal int animalBreedTicks;

		internal int animalForcedAge;

		internal int animalGrowthParticles;

		internal Actor animalPartner;

		internal float aquaticScale = 1f;

		internal float swimSpeed;

		internal int fishVariant;

		internal int salmonType = 1;

		internal int puffState;

		internal int inflateTicks;

		internal int deflateTicks;

		internal int waterAir = 300;

		internal int waterGoalTicks;

		internal int waterSchoolTicks;

		internal int glowDarkTicks;

		internal Actor fishLeader;

		internal Vector3 waterDestination;

		internal Vector3 squidDirection;

		internal bool waterDestinationValid;

		internal bool fromBucket;

		internal float waterPosePhase;

		internal float waterPosePhaseOld;

		internal float squidTentacle;

		internal float squidTentacleOld;

		internal float squidPitch;

		internal float squidPitchOld;

		internal float squidRoll;

		internal float squidRollOld;

		internal float squidPhaseSpeed;

		internal float guardianTail;

		internal float guardianTailOld;

		internal float guardianSpikes = 1f;

		internal float guardianSpikesOld = 1f;

		internal int guardianBeamTicks = -10;

		internal int elderEffectOffset;

		internal LineRenderer guardianBeam;

		internal MaterialPropertyBlock guardianBeamProperties;

		internal MinecraftEntityPose[] fishModels;

		internal string aquaticModel;

		internal bool beeStored;

		internal MinecraftPlacedBlock beeHive;

		internal Vector3Int beeHiveCell;

		internal int beeHiveTicks;

		internal int beeHiveMinimum;

		internal int beeHiveCooldown;

		internal int beeHiveSearch;

		internal int witherInvul;

		internal int witherBreak;

		internal int witherAmbient;

		internal readonly int[] witherNext = new int[2];

		internal readonly int[] witherIdle = new int[2];

		internal readonly MinecraftNpcHealth[] witherTargets = new MinecraftNpcHealth[3];

		internal readonly bool[] witherPlayers = new bool[3];

		public readonly float[] WitherHeadYaw = new float[2];

		public readonly float[] WitherHeadPitch = new float[2];

		public string BreezePose = "idle";

		public int BreezePoseStart;

		public int BreezeSlideBackStart = -100;

		internal int breezeTimer;

		internal int breezeJumpCooldown;

		internal int breezeShootCooldown;

		internal int breezeShootMemory;

		internal int breezeWhirl;

		internal Vector3 breezeDestination;

		internal Vector3 breezeJumpVelocity;

		internal bool petTamed;

		internal bool petSitting;

		internal bool petOrderedSit;

		internal bool petFollowing;

		internal bool ocelotTrusting;

		internal bool catCrouching;

		internal bool catSprinting;

		internal bool catSelectedPlayer;

		internal bool wolfWet;

		internal string petVariant;

		internal string petSoundVariant;

		internal int petCollar = 14;

		internal int petAngryTicks;

		internal int petTeleportCooldown;

		internal int petAvoidTicks;

		internal int petLeapTicks;

		internal int companionAmbientTime;

		internal float wolfShake;

		internal float wolfShakeOld;

		internal float wolfBeg;

		internal float wolfBegOld;

		internal MinecraftItemStack wolfArmor;

		internal bool wolfArmorAbsorbed;

		internal Vector3 temptPlayerPosition;

		internal Vector2 temptPlayerAngles;

		internal int rabbitVariant;

		internal int rabbitJumpTicks;

		internal int rabbitJumpDuration;

		internal int rabbitJumpDelay;

		internal int rabbitHopStart = -1;

		internal int rabbitIdleStart = -1;

		internal int rabbitIdleDelay;

		internal int rabbitCarrotTicks;

		internal int rabbitGardenDelay;

		internal bool rabbitWasGrounded;

		internal bool rabbitCollision;

		public int copperWeather;

		public int copperState;

		public int copperAnimationStart;

		public int copperIdleStart = -1;

		public long copperNextWeather = -1L;

		public MinecraftItemStack copperHeld = new MinecraftItemStack();

		public MinecraftItemStack copperAntenna = new MinecraftItemStack();

		internal int copperCooldown;

		internal int copperInteraction;

		internal int copperNextIdle;

		internal int copperVisitExpiry;

		internal int copperStuck;

		internal int copperDamageRevision;

		internal MinecraftContainerBlock copperTarget;

		internal bool copperOpened;

		internal readonly HashSet<Vector3Int> copperVisited = new HashSet<Vector3Int>();

		public Vector3Int? CreakingHome;

		public bool CreakingActive;

		public bool CreakingCanMove = true;

		public bool CreakingTearingDown;

		public bool CreakingEyes;

		public int CreakingAttackStart = -100;

		public int CreakingSwayStart = -100;

		public int CreakingDeathStart = -100;

		internal int creakingIdle;

		internal int creakingFlicker;

		internal int creakingStuck;

		public MinecraftNpcHealth health;

		public Definition definition;

		public MinecraftEntityPose pose;

		public MinecraftEntityPose adultPose;

		public MinecraftEntityPose babyPose;

		public int growingAge;

		public int eggTime;

		public bool zombieBaby;

		public string chickenVariant = "temperate";

		public float flap;

		public float flapSpeed;

		public float flapping = 1f;

		public int age;

		public int attackCooldown;

		public int fuseTicks;

		public int bowTicks;

		public int deathAge;

		public bool sheared;

		public bool lootDropped;

		public bool exploded;

		public Vector3 wander;

		internal float vertical;

		internal float vx;

		internal float vz;

		internal float walk;

		internal float previousHealth;

		internal float fallDistance;

		internal bool grounded;

		internal int pathAge;

		internal Vector3 waypoint;

		internal Transform body;

		internal readonly NavMeshPath path = new NavMeshPath();

		internal Actor mobTarget;

		internal Actor threat;

		internal int sensorTicks;

		internal int eatTicks;

		internal int eatGoalTicks;

		internal int unseenTicks;

		internal int seeTime;

		internal int strafeTime = -1;

		internal int temptCooldown;

		internal int damageRevision;

		internal int pathCorner;

		internal bool strafingClockwise;

		internal bool strafingBackwards;

		internal bool usingBow;

		internal bool panicking;

		internal bool tempting;

		internal Actor parent;

		internal Vector3[] corners;

		internal Vector3 pathDestination;

		internal Vector3 renderPrevious;

		internal Vector3 renderCurrent;

		internal Quaternion rotationPrevious;

		internal Quaternion rotationCurrent;

		internal float walkSpeed;

		internal float walkSpeedOld;

		internal float headYaw;

		internal float headYawOld;

		internal float flapOld;

		internal float flapSpeedOld;

		internal float swellOld;

		internal float stepDistance;

		internal bool motionReady;

		internal DVec motionPosition;

		internal DBox motionBox;

		internal Vector3 lastMotionPosition;

		internal Vector3 dragonAnchor;

		internal Vector3 dragonDestination;

		internal float dragonTurn;

		internal float dragonFlap;

		internal float dragonFlapOld;

		internal float dragonSittingDamage;

		internal float dragonHealthBefore;

		internal int dragonPhaseAge;

		internal int dragonCharge;

		internal int dragonFlames;

		internal int dragonHistoryIndex;

		internal int dragonPendingPart = 2;

		internal int dragonPendingPartTick = -1;

		internal bool dragonBlocked;

		internal MinecraftDragonBreathCloud dragonCloud;

		internal readonly float[] dragonHistoryYaw = new float[64];

		internal readonly float[] dragonHistoryY = new float[64];

		internal readonly Bounds[] dragonParts = new Bounds[8];

		public bool DrownedSwimming;

		public bool DrownedThrowing;

		internal bool drownedShell;

		internal int drownedRanged = -1;

		internal int drownedSeen;

		internal float drownedSwimSpeed;

		internal bool eggWasGrounded;

		internal float cubeSquishTarget;

		internal float cubeYaw;

		internal int cubeJumpDelay;

		internal int cubeRandomDirection;

		internal bool cubeWasGrounded;

		internal bool cubeSplit;

		internal int blazeStep;

		internal int blazeAttackTime;

		internal int blazeLastSeen;

		internal int blazeHeightTimer;

		internal int snowAttackTime = -1;

		internal int snowSeeTicks;

		internal float blazeHeightOffset = 0.5f;

		internal MinecraftEndCrystals.Crystal nearestCrystal;

		internal MinecraftCrystalBeam crystalBeam;

		internal bool dragonCrystalDamage;

		public bool EndermitePersistent;

		internal int endermiteLife;

		internal Vector3 ghastDestination;

		internal bool ghastHasDestination;

		internal int ghastFloatDuration;

		internal int ghastChargeTime;

		internal int ghastAmbientTime;

		internal int goatJumpSearch;

		internal int goatJumpPrepare;

		internal float goatJumpY;

		internal Vector3 goatJumpStart;

		internal Vector3 goatJumpTarget;

		internal bool happyInitialized;

		internal bool happyWasBaby;

		internal bool happyHomeSet;

		internal bool happyWanted;

		internal int happyStillTicks;

		internal int happyFloatTicks;

		internal int happyForcedAge;

		internal int happyFeedParticles;

		internal int happyPathTicks;

		internal int happyPathIndex;

		internal int happyAmbientTicks;

		internal Vector3 happyHome;

		internal Vector3 happyTarget;

		internal Vector3 happyPathGoal;

		internal float happyHomeRadius;

		internal readonly List<Vector3> happyPath = new List<Vector3>();

		internal MinecraftItemStack happyHarness;

		internal MinecraftEntityPose happyHarnessPose;

		internal Transform happyGoggles;

		internal Transform happyBody;

		internal Vector3 happyGogglesPosition;

		internal readonly List<HappyPassenger> happyPassengers = new List<HappyPassenger>(4);

		internal bool headBodyReady;

		internal int headStableTicks;

		internal float lastStableHeadWorldYaw;

		internal int hoglinAttackTicks;

		internal int hoglinConversionTicks;

		internal int hoglinTargetTicks;

		internal int hoglinPacified;

		internal int hoglinRetreatTicks;

		internal int hoglinSensorTicks;

		internal bool hoglinImmune;

		internal bool hoglinCannotBeHunted;

		internal bool hoglinRetreatPlayer;

		internal Vector3? hoglinRepellent;

		internal MinecraftNpcHealth hoglinRetreatTarget;

		internal int nautilusDash;

		internal int nautilusCharge;

		internal int nautilusHuntCooldown;

		internal int nautilusAnger;

		internal int nautilusJump;

		internal bool nautilusJumpHeld;

		internal bool nautilusPlayerAngry;

		internal Vector3 nautilusChargeStart;

		internal Vector3 nautilusChargeVector;

		internal Vector3 nautilusHome;

		internal MinecraftNpcHealth nautilusTarget;

		internal string nautilusVariant = "temperate";

		internal string nautilusModel = "zombie_nautilus";

		internal bool llamaTamed;

		internal bool llamaChest;

		internal bool goatScreaming;

		internal bool goatLeftHorn = true;

		internal bool goatRightHorn = true;

		internal bool mooshroomBrown;

		internal int llamaStrength = 1;

		internal int llamaVariant;

		internal int llamaTemper;

		internal int llamaSpitCooldown;

		internal int goatRamCooldown;

		internal int goatJumpCooldown;

		internal int goatPrepare;

		internal int goatRamTicks;

		internal int traderDespawn;

		internal Actor caravanHead;

		internal MinecraftNpcHealth llamaEnemy;

		internal MinecraftNpcHealth goatEnemy;

		internal bool llamaEnemyPlayer;

		internal bool goatEnemyPlayer;

		internal float caravanSpeed = 2.1f;

		internal int caravanFarTicks;

		internal Vector3 goatRamTarget;

		internal Vector3 goatRamStart;

		internal float goatHeadLower;

		internal MinecraftItemStack[] llamaStorage;

		internal string llamaCarpet;

		internal string mooshroomStew;

		internal List<MinecraftPassiveMobMenu.Offer> traderOffers;

		internal bool passiveLootDropped;

		internal float goatJumpX;

		internal float goatJumpZ;

		internal int goatAirTicks;

		public int PhantomSize;

		public float PhantomPitch;

		internal Vector3 phantomAnchor;

		internal Vector3 phantomWanted;

		internal float phantomAngle;

		internal float phantomRadius;

		internal float phantomHeight;

		internal float phantomClockwise;

		internal float phantomMoveSpeed = 0.1f;

		internal bool phantomSwooping;

		internal bool phantomCollision;

		internal int phantomScan = 20;

		internal int phantomSweep = 10;

		internal int phantomCats;

		public bool PiglinImmuneToZombification;

		public int PiglinTimeInOverworld;

		public int PiglinAngerTicks;

		public int PiglinAdmireTicks;

		internal int piglinAdmireDisabled;

		internal int piglinFleeTicks;

		internal int piglinAlertTicks;

		internal int piglinHuntTicks;

		internal int piglinAngerSound = -1;

		internal Vector3 piglinThreat;

		internal Vector3 piglinSpearAway;

		internal int PiglinSpearState;

		internal int PiglinSpearTicks;

		internal int piglinSpearContact;

		internal bool piglinSpearReposition;

		internal MinecraftItemStack piglinOffhand;

		internal readonly List<MinecraftItemStack> piglinArmor = new List<MinecraftItemStack>();

		internal int powderAfflictionTicks;

		internal int powderConversionTicks = -1;

		public int EvokerSpell;

		public int EvokerSpellTicks;

		public int RavagerAttackTicks;

		public int RavagerStunTicks;

		public int RavagerRoarTicks;

		public bool VexCharging;

		internal string SheepColor = "white";

		internal int evokerWarmup;

		internal int evokerNextSummon;

		internal int evokerNextFangs;

		internal int evokerNextWololo;

		internal int vexLife = -1;

		internal Actor evokerSheep;

		internal Actor vexOwner;

		internal Vector3? vexBound;

		internal Vector3 vexWanted;

		internal bool vexHasWanted;

		internal float ravagerSpeed = 0.3f;

		public bool mountTamed;

		public bool mountSaddle;

		public bool mountChest;

		public bool mountRidden;

		public MinecraftItemStack mountArmor = new MinecraftItemStack();

		public MinecraftItemStack[] mountStorage;

		public int mountTemper;

		public int mountVariant;

		public int horseMarkings;

		public float mountSpeed;

		public float mountJumpStrength;

		internal int mountRearTicks;

		internal int mountMouthTicks;

		internal int mountGrassTicks;

		internal int mountJumpTicks;

		internal int mountAmbientTicks;

		internal int mountGallop;

		internal int camelIdleStart = -1;

		internal int camelIdleUntil;

		internal int camelPoseDelay;

		public float mountEat;

		public float mountEatOld;

		public float mountRear;

		public float mountRearOld;

		public float mountMouth;

		public float mountMouthOld;

		public long camelLastPoseTick = -53L;

		public bool camelSitting;

		public bool striderCold;

		public int camelDashTicks;

		public int striderBoostTicks;

		public int striderBoostDuration;

		internal bool mountLastJump;

		internal float mountJumpScale;

		internal readonly List<HappyPassenger> animalPassengers = new List<HappyPassenger>(2);

		public bool BatResting = true;

		public bool Johnny;

		public int BatAnimationStart;

		public int WildlifeSwingTicks;

		public int CrossbowState;

		public int CrossbowUseTicks;

		public int CrossbowChargeDuration = 25;

		public MinecraftItemStack WildlifeWeapon;

		internal Vector3Int? batDestination;

		internal int wildlifeAmbientTime;

		internal int silverfishWakeTicks;

		internal int crossbowAttackDelay;

		internal int crossbowPathDelay;

		internal bool wildlifeRetaliating;

		public int ShulkerColor = 16;

		public int ShulkerAttachFace;

		public int ShulkerPeek;

		public float ShulkerOpen;

		public float ShulkerOpenOld;

		internal int shulkerIdlePeek;

		internal int shulkerShot = 20;

		internal int witchDrinkTicks = -1;

		internal int witchAttackTicks = -1;

		internal int witchSeeTicks;

		internal int curingTicks = -1;

		internal int huskWetTicks;

		internal int huskConversionTicks = -1;

		internal int spiderBrightnessTick = -1;

		internal float spiderBrightness;

		internal bool spiderClimbing;

		internal bool spiderLeaping;

		internal string witchPotion;

		public string VillagerType = "plains";

		public string VillagerProfession = "none";

		public int VillagerLevel = 1;

		internal string snifferState = "idling";

		internal int snifferStateStart;

		internal int snifferStateEnd;

		internal int snifferCooldown;

		internal int snifferChoice;

		internal Vector3Int snifferDig;

		internal readonly List<Vector3Int> snifferExplored = new List<Vector3Int>();

		public MinecraftItemStack sulfurBlock = new MinecraftItemStack();

		public int sulfurFuse = -1;

		public int sulfurMaxFuse = -1;

		public int sulfurPickupTimer;

		public bool sulfurFromBucket;

		internal int sulfurPushCooldown;

		internal int sulfurAgeSize;

		internal int utilityAir = 300;

		internal MinecraftSulfurCubeData.Profile sulfurProfile;

		public int VillagerXp;

		public int VillagerFood;

		public int VillagerRestocks;

		public long VillagerLastRestock;

		internal Vector3Int? villagerJob;

		internal Vector3Int? villagerHome;

		internal int villagerOffersLevel;

		internal int villagerJobCheck;

		internal int villagerUnhappy;

		internal int villagerBreedTicks;

		internal int villagerWorkCheck;

		internal int villagerHarvestCheck;

		internal int villagerCompostReady;

		internal long villagerRestockDay;

		internal long villagerGossipDay;

		internal long villagerGossipTime;

		internal long villagerLastSlept = -24000L;

		internal long villagerLastWoken = -100L;

		internal Actor villagerPartner;

		internal readonly int[] villagerGossip = new int[5];

		internal readonly MinecraftItemStack[] villagerInventory = (from _ in Enumerable.Range(0, 8)
			select new MinecraftItemStack()).ToArray();

		internal readonly HashSet<Vector3Int> villagerDoors = new HashSet<Vector3Int>();

		internal int foxPounceTicks;

		internal int foxFaceplantTicks;

		internal int foxBerryWait;

		internal int foxBerrySearch;

		internal int parrotShoulder;

		internal int parrotRideCooldown;

		internal float foxCrouch;

		internal float foxCrouchOld;

		internal float foxPitch;

		internal float foxPitchOld;

		internal bool foxStalking;

		internal MinecraftPlacedBlock foxBerry;

		internal MinecraftEntityPose shoulderPose;

		internal string wildVariant = "normal";

		internal string pandaHiddenGene = "normal";

		internal string armadilloState = "idle";

		internal bool wildTamed;

		internal bool wildSit;

		internal bool wildSleeping;

		internal bool wildDancing;

		internal bool foxTrusted;

		internal bool beeNectar;

		internal bool beeStung;

		internal bool allayOwner;

		internal int wildAngryTicks;

		internal int wildIdle;

		internal int wildEatTicks;

		internal int wildPoseStart;

		internal int wildAttackTicks;

		internal int beeSinceSting;

		internal int beePollination;

		internal int armadilloFear;

		internal int armadilloScute;

		internal int allayDuplicateCooldown;

		internal int allayNoteTicks;

		internal int pandaBambooCheck = -100;

		internal int bearWarning;

		internal bool pandaHasBamboo;

		internal float wildStand;

		internal float wildStandOld;

		internal float wildSitAmount;

		internal float wildSitOld;

		internal Vector3 wildDestination;

		internal Vector3 allayNotePosition;

		internal MinecraftPlacedBlock beeFlower;

		internal MinecraftItemStack wildHeld = new MinecraftItemStack();

		internal MinecraftItemStack allayCollected = new MinecraftItemStack();

		internal MinecraftDroppedItem wildPickup;

		public string WardenPose { get; internal set; } = "standing";


		public int WardenPoseTicks { get; internal set; }

		public int WardenAttackTicks { get; internal set; }

		public int WardenTendrilTicks { get; internal set; }

		public int WardenHeartTicks { get; internal set; }

		public int WardenAnger { get; internal set; }

		public bool EndermanCreepy { get; internal set; }

		public bool EndermanStaredAt { get; internal set; }

		public string EndermanCarriedBlock { get; internal set; }

		public Dictionary<string, string> EndermanCarriedState { get; internal set; }

		public int WitherInvulnerableTicks => witherInvul;

		public bool WitherPowered => health.Health <= health.MaxHealth * 0.5f;

		public MinecraftNativeNpcClone NativeClone { get; internal set; }

		public bool IsBaby
		{
			get
			{
				if (growingAge >= 0)
				{
					return zombieBaby;
				}
				return true;
			}
		}

		public float Height
		{
			get
			{
				if (!IsCamel(definition.id))
				{
					return ((definition.id == "minecraft:warden" && (WardenPose == "emerging" || WardenPose == "digging")) ? 1f : (IsBaby ? BabyDimensions(definition.id).y : definition.height)) * ((definition.id == "minecraft:goat" && goatAirTicks > 0) ? 0.7f : 1f) * aquaticScale - ((definition.id == "minecraft:sniffer" && snifferState == "digging") ? 0.4f : 0f);
				}
				if (!camelSitting)
				{
					if (!IsBaby)
					{
						return 2.375f;
					}
					return 1.4f;
				}
				if (!IsBaby)
				{
					return 0.945f;
				}
				return 0.425f;
			}
		}

		public string Goal { get; internal set; } = "idle";


		public bool HasPlayerTarget { get; internal set; }

		public Transform VisualRoot { get; internal set; }

		public MinecraftNpcHealth TargetEntity
		{
			get
			{
				if (mobTarget == null)
				{
					return null;
				}
				return mobTarget.health;
			}
		}

		public string FluidKind { get; internal set; }

		public float FluidDepth { get; internal set; }

		public int EatingTicks => eatTicks;

		public int DragonPhase { get; internal set; }

		public bool DragonSitting
		{
			get
			{
				if (DragonPhase != 5 && DragonPhase != 6)
				{
					return DragonPhase == 7;
				}
				return true;
			}
		}

		public float DragonFlap => dragonFlap;

		public int CubeSize { get; internal set; } = 1;


		public float CubeSquish { get; internal set; }

		public float CubeSquishOld { get; internal set; }

		public bool BlazeCharged { get; internal set; }

		public bool SnowGolemPumpkin { get; internal set; } = true;


		public int ElementalSwingTicks { get; internal set; }

		public bool GhastCharging
		{
			get
			{
				if (ghastChargeTime > 10)
				{
					return HasPlayerTarget;
				}
				return false;
			}
		}

		public int GhastChargeTicks => ghastChargeTime;

		public string HarnessColor
		{
			get
			{
				if (happyHarness != null && !happyHarness.IsEmpty)
				{
					return happyHarness.id.Substring(10, happyHarness.id.Length - 18);
				}
				return null;
			}
		}

		public bool HappyHasPassengers => happyPassengers.Count != 0;

		public bool HappyStill => happyStillTicks > 0;

		public int HappyPassengerCount => happyPassengers.Count;

		public bool WitchDrinking => witchDrinkTicks >= 0;

		public string WitchPotion => witchPotion;

		public bool ZombieVillagerConverting => curingTicks >= 0;

		public bool SpiderClimbing => spiderClimbing;

		public bool VillagerSleeping { get; internal set; }

		public Vector3 VillagerBedDirection { get; internal set; }

		public float DragonHistoricalYaw(int offset)
		{
			return dragonHistoryYaw[(dragonHistoryIndex - offset) & 0x3F];
		}

		public float DragonHistoricalY(int offset)
		{
			return dragonHistoryY[(dragonHistoryIndex - offset) & 0x3F];
		}
	}

	private struct MobFluid
	{
		public string kind;

		public double depth;

		public DVec flow;
	}

	internal sealed class WardenSuspect
	{
		public MinecraftNpcHealth entity;

		public bool player;

		public int anger;
	}

	internal sealed class WardenVibration
	{
		public Vector3 position;

		public MinecraftNpcHealth entity;

		public bool player;

		public bool projectile;

		public float distance;

		public int emitted;

		public int remaining;
	}

	[Serializable]
	private sealed class HiveBeeEntity
	{
		public string id = "minecraft:bee";

		public string CustomName;

		public float Health = 10f;

		public int Age;

		public bool HasNectar;

		public bool HasStung;

		public bool PersistenceRequired;

		public bool CustomNameVisible;
	}

	[Serializable]
	private sealed class HiveOccupant
	{
		public HiveBeeEntity entity_data;

		public int ticks_in_hive;

		public int min_ticks_in_hive;
	}

	[Serializable]
	private sealed class HiveData
	{
		public HiveOccupant[] occupants;
	}

	private sealed class CreakingHeart
	{
		public Actor protector;

		public int ticker;

		public int emitter;

		public int analog;

		public Vector3 emitterTarget;
	}

	public sealed class Definition
	{
		public string id;

		public string name;

		public string model;

		public float width;

		public float height;

		public float health;

		public float speed;

		public float damage;

		public float armor;

		public int xp;

		public bool hostile;

		public bool undead;

		public Definition(string id, string name, float w, float h, float hp, float speed, float damage = 0f, float armor = 0f, int xp = 0, bool hostile = false, bool undead = false)
		{
			this.id = "minecraft:" + id;
			this.name = name;
			model = id;
			width = w;
			height = h;
			health = hp;
			this.speed = speed;
			this.damage = damage;
			this.armor = armor;
			this.xp = xp;
			this.hostile = hostile;
			this.undead = undead;
		}
	}

	private sealed class Arrow
	{
		public GameObject visual;

		public MinecraftNpcHealth owner;

		public MinecraftNpcHealth lastDeflectedBy;

		public Vector3 position;

		public Vector3 velocity;

		public float damage;

		public int age;

		public int stuckTicks;

		public bool stopped;

		public bool crossbow;

		public int piercing;

		public readonly HashSet<int> pierced = new HashSet<int>();
	}

	public sealed class HappyPassenger
	{
		public MinecraftNpcHealth npc;

		public bool player;

		internal float feetOffset;

		internal bool agentEnabled;

		internal bool stopped;

		internal bool hadPath;

		internal NavMeshAgent agent;

		internal Vector3 destination;

		internal Vector3 initialFeet;

		internal readonly Dictionary<Behaviour, bool> behaviours = new Dictionary<Behaviour, bool>();
	}

	private sealed class HappyDetachedNpc
	{
		public HappyPassenger passenger;

		public DVec feet;

		public DVec velocity;

		public DBox box;

		public float fallDistance;

		public int age;
	}

	private sealed class GhastlingNode
	{
		public Vector3Int cell;

		public float g;

		public float f;

		public GhastlingNode parent;
	}

	private sealed class NaturalSchoolSurface
	{
		public MeshCollider collider;

		public Bounds local;

		public string kind;
	}

	[Serializable]
	private sealed class PiglinBarterEntry
	{
		public string id;

		public string potion;

		public string enchantment;

		public int weight;

		public int minimum;

		public int maximum;
	}

	[Serializable]
	private sealed class PiglinBarterCatalog
	{
		public PiglinBarterEntry[] entries;
	}

	private sealed class EvokerFang
	{
		public MinecraftEntityPose pose;

		public MinecraftNpcHealth owner;

		public Vector3 feet;

		public int warmup;

		public int life = 22;

		public bool started;
	}

	private sealed class ShulkerShot
	{
		public MinecraftEntityPose pose;

		public MinecraftNpcHealth health;

		public MinecraftNpcHealth owner;

		public MinecraftNpcHealth target;

		public MinecraftNpcHealth lastDeflectedBy;

		public bool player;

		public bool removed;

		public Vector3 position;

		public Vector3 previous;

		public Vector3 velocity;

		public Vector3 desired;

		public Vector3Int direction;

		public int steps;

		public int age;
	}

	public sealed class EggProjectile
	{
		public GameObject visual;

		public DVec position;

		public DVec previousPosition;

		public DVec velocity;

		public MinecraftItemStack item;

		public bool playerOwned;

		public bool leftOwner;

		public int ticks;

		internal MinecraftNpcHealth lastDeflectedBy;
	}

	private bool buildingGolem;

	private readonly List<Bounds> endermanSchoolFloors = new List<Bounds>();

	private readonly List<Bounds> endermanSchoolCeilings = new List<Bounds>();

	private bool endermanSchoolBoundsCaptured;

	private static readonly Vector2[] EndermanSupportSamples = new Vector2[5]
	{
		new Vector2(0.05f, 0.05f),
		new Vector2(0.95f, 0.05f),
		new Vector2(0.05f, 0.95f),
		new Vector2(0.95f, 0.95f),
		new Vector2(0.5f, 0.5f)
	};

	private static readonly Vector2[] EndermanInteriorSamples = new Vector2[5]
	{
		Vector2.zero,
		Vector2.right,
		Vector2.up,
		Vector2.one,
		new Vector2(0.5f, 0.5f)
	};

	private static readonly int[] commonFishVariants = new int[22]
	{
		117506305, 117899265, 185008129, 117441793, 118161664, 65536, 50726144, 67764993, 234882305, 67110144,
		117441025, 16778497, 101253888, 50660352, 918529, 235340288, 918273, 67108865, 917504, 459008,
		67699456, 67371009
	};

	private static Material aquaticBeamMaterial;

	private readonly List<DBox> beeExitShapes = new List<DBox>();

	private readonly List<MinecraftBossProjectile> bossProjectiles = new List<MinecraftBossProjectile>();

	private readonly List<DBox> bossShapes = new List<DBox>();

	private bool constructingWither;

	private readonly List<DBox> bsodaPushShapes = new List<DBox>();

	private bool constructingCopper;

	private static readonly string[] CopperStages = new string[4] { "", "exposed_", "weathered_", "oxidized_" };

	private static readonly string[] CopperPoses = new string[4] { "standing", "sitting", "running", "star" };

	private readonly Dictionary<Vector3Int, CreakingHeart> creakingHearts = new Dictionary<Vector3Int, CreakingHeart>();

	private readonly List<Vector3Int> creakingHeartCells = new List<Vector3Int>();

	public static readonly Definition[] Definitions = new Definition[88]
	{
		new Definition("copper_golem", "Copper Golem", 0.49f, 0.98f, 12f, 0.2f),
		new Definition("sulfur_cube", "Sulfur Cube", 0.98f, 0.98f, 8f, 0.4f, 0f, 0f, 1),
		new Definition("creaking", "Creaking", 0.9f, 2.7f, 1f, 0.4f, 3f, 0f, 0, hostile: true),
		new Definition("breeze", "Breeze", 0.6f, 1.77f, 30f, 0.63f, 3f, 0f, 10, hostile: true),
		new Definition("shulker", "Shulker", 1f, 1f, 30f, 0f, 4f, 20f, 5, hostile: true),
		new Definition("piglin", "Piglin", 0.6f, 1.95f, 16f, 0.35f, 5f, 0f, 5, hostile: true),
		new Definition("piglin_brute", "Piglin Brute", 0.6f, 1.95f, 50f, 0.35f, 7f, 0f, 20, hostile: true),
		new Definition("zombified_piglin", "Zombified Piglin", 0.6f, 1.95f, 20f, 0.23f, 5f, 2f, 5, hostile: true, undead: true),
		new Definition("drowned", "Drowned", 0.6f, 1.95f, 20f, 0.23f, 3f, 2f, 5, hostile: true, undead: true),
		new Definition("phantom", "Phantom", 0.9f, 0.5f, 20f, 0.1f, 6f, 0f, 5, hostile: true, undead: true),
		new Definition("parched", "Parched", 0.6f, 1.99f, 16f, 0.25f, 2f, 0f, 5, hostile: true, undead: true),
		new Definition("evoker", "Evoker", 0.6f, 1.95f, 24f, 0.5f, 0f, 0f, 10, hostile: true),
		new Definition("vex", "Vex", 0.4f, 0.8f, 14f, 0.3f, 9f, 0f, 3, hostile: true),
		new Definition("ravager", "Ravager", 1.95f, 2.2f, 100f, 0.3f, 12f, 0f, 20, hostile: true),
		new Definition("horse", "Horse", 1.3964844f, 1.6f, 53f, 0.225f, 0f, 0f, 1),
		new Definition("donkey", "Donkey", 1.3964844f, 1.5f, 53f, 0.175f, 0f, 0f, 1),
		new Definition("mule", "Mule", 1.3964844f, 1.6f, 53f, 0.175f, 0f, 0f, 1),
		new Definition("skeleton_horse", "Skeleton Horse", 1.3964844f, 1.6f, 15f, 0.2f, 0f, 0f, 1, hostile: false, undead: true),
		new Definition("zombie_horse", "Zombie Horse", 1.3964844f, 1.6f, 25f, 0.225f, 0f, 0f, 1, hostile: true, undead: true),
		new Definition("camel", "Camel", 1.7f, 2.375f, 32f, 0.09f, 0f, 0f, 1),
		new Definition("camel_husk", "Camel Husk", 1.7f, 2.375f, 32f, 0.09f, 0f, 0f, 1, hostile: true, undead: true),
		new Definition("strider", "Strider", 0.9f, 1.7f, 20f, 0.175f, 0f, 0f, 1),
		new Definition("axolotl", "Axolotl", 0.75f, 0.42f, 14f, 1f, 2f, 0f, 1),
		new Definition("dolphin", "Dolphin", 0.9f, 0.6f, 10f, 1.2f, 3f, 0f, 1),
		new Definition("frog", "Frog", 0.5f, 0.5f, 10f, 1f, 10f, 0f, 1),
		new Definition("tadpole", "Tadpole", 0.4f, 0.3f, 6f, 1f),
		new Definition("turtle", "Turtle", 1.2f, 0.4f, 30f, 0.25f, 0f, 0f, 1),
		new Definition("nautilus", "Nautilus", 0.875f, 0.95f, 15f, 1f, 3f, 0f, 1),
		new Definition("zombie_nautilus", "Zombie Nautilus", 0.875f, 0.95f, 15f, 1.1f, 3f, 0f, 5, hostile: false, undead: true),
		new Definition("bat", "Bat", 0.5f, 0.9f, 6f, 0.1f),
		new Definition("silverfish", "Silverfish", 0.4f, 0.3f, 8f, 0.25f, 1f, 0f, 5, hostile: true),
		new Definition("bogged", "Bogged", 0.6f, 1.99f, 16f, 0.25f, 2f, 0f, 5, hostile: true, undead: true),
		new Definition("pillager", "Pillager", 0.6f, 1.95f, 24f, 0.35f, 5f, 0f, 5, hostile: true),
		new Definition("vindicator", "Vindicator", 0.6f, 1.95f, 24f, 0.35f, 13f, 0f, 5, hostile: true),
		new Definition("hoglin", "Hoglin", 1.3964844f, 1.4f, 40f, 0.3f, 6f, 0f, 5, hostile: true),
		new Definition("zoglin", "Zoglin", 1.3964844f, 1.4f, 40f, 0.3f, 6f, 0f, 5, hostile: true, undead: true),
		new Definition("cod", "Cod", 0.5f, 0.3f, 3f, 0.7f, 0f, 0f, 1),
		new Definition("salmon", "Salmon", 0.7f, 0.4f, 3f, 0.7f, 0f, 0f, 1),
		new Definition("tropical_fish", "Tropical Fish", 0.5f, 0.4f, 3f, 0.7f, 0f, 0f, 1)
		{
			model = "tropical_fish_small"
		},
		new Definition("pufferfish", "Pufferfish", 0.7f, 0.7f, 3f, 0.7f, 0f, 0f, 1)
		{
			model = "pufferfish_small"
		},
		new Definition("squid", "Squid", 0.8f, 0.8f, 10f, 0.7f, 0f, 0f, 1),
		new Definition("glow_squid", "Glow Squid", 0.8f, 0.8f, 10f, 0.7f, 0f, 0f, 1),
		new Definition("guardian", "Guardian", 0.85f, 0.85f, 30f, 0.5f, 6f, 0f, 10, hostile: true),
		new Definition("elder_guardian", "Elder Guardian", 1.9975f, 1.9975f, 80f, 0.3f, 8f, 0f, 10, hostile: true),
		new Definition("wolf", "Wolf", 0.6f, 0.85f, 8f, 0.3f, 4f, 0f, 1),
		new Definition("cat", "Cat", 0.6f, 0.7f, 10f, 0.3f, 3f, 0f, 1),
		new Definition("ocelot", "Ocelot", 0.6f, 0.7f, 10f, 0.3f, 3f, 0f, 1),
		new Definition("rabbit", "Rabbit", 0.49f, 0.6f, 3f, 0.3f, 3f, 0f, 1),
		new Definition("creeper", "Creeper", 0.6f, 1.7f, 20f, 0.25f, 0f, 0f, 5, hostile: true),
		new Definition("zombie", "Zombie", 0.6f, 1.95f, 20f, 0.23f, 3f, 2f, 5, hostile: true, undead: true),
		new Definition("skeleton", "Skeleton", 0.6f, 1.99f, 20f, 0.25f, 2f, 0f, 5, hostile: true, undead: true),
		new Definition("villager", "Villager", 0.6f, 1.95f, 20f, 0.5f),
		new Definition("cow", "Cow", 0.9f, 1.4f, 10f, 0.2f, 0f, 0f, 1),
		new Definition("pig", "Pig", 0.9f, 0.9f, 10f, 0.25f, 0f, 0f, 1),
		new Definition("sheep", "Sheep", 0.9f, 1.3f, 8f, 0.23f, 0f, 0f, 1),
		new Definition("chicken", "Chicken", 0.4f, 0.7f, 4f, 0.25f, 0f, 0f, 1),
		new Definition("warden", "Warden", 0.9f, 2.9f, 500f, 0.3f, 30f, 0f, 5, hostile: true),
		new Definition("iron_golem", "Iron Golem", 1.4f, 2.7f, 100f, 0.25f, 15f),
		new Definition("enderman", "Enderman", 0.6f, 2.9f, 40f, 0.3f, 7f, 0f, 5, hostile: true),
		new Definition("endermite", "Endermite", 0.4f, 0.3f, 8f, 0.25f, 2f, 0f, 3, hostile: true),
		new Definition("ghast", "Ghast", 4f, 4f, 10f, 0.1f, 6f, 0f, 5, hostile: true),
		new Definition("happy_ghast", "Happy Ghast", 4f, 4f, 20f, 0.05f, 0f, 0f, 1),
		new Definition("witch", "Witch", 0.6f, 1.95f, 26f, 0.25f, 0f, 0f, 5, hostile: true),
		new Definition("zombie_villager", "Zombie Villager", 0.6f, 1.95f, 20f, 0.23f, 3f, 2f, 5, hostile: true, undead: true),
		new Definition("husk", "Husk", 0.6f, 1.95f, 20f, 0.23f, 3f, 2f, 5, hostile: true, undead: true),
		new Definition("stray", "Stray", 0.6f, 1.99f, 20f, 0.25f, 2f, 0f, 5, hostile: true, undead: true),
		new Definition("spider", "Spider", 1.4f, 0.9f, 16f, 0.3f, 2f, 0f, 5, hostile: true),
		new Definition("cave_spider", "Cave Spider", 0.7f, 0.5f, 12f, 0.3f, 2f, 0f, 5, hostile: true),
		new Definition("wither", "Wither", 0.9f, 3.5f, 300f, 0.6f, 0f, 4f, 50, hostile: true, undead: true),
		new Definition("ender_dragon", "Ender Dragon", 16f, 8f, 200f, 0.7f, 10f, 0f, 0, hostile: true),
		new Definition("slime", "Slime", 0.52f, 0.52f, 1f, 0.3f, 1f, 0f, 1, hostile: true),
		new Definition("magma_cube", "Magma Cube", 0.52f, 0.52f, 1f, 0.3f, 3f, 3f, 1, hostile: true),
		new Definition("blaze", "Blaze", 0.6f, 1.8f, 20f, 0.23f, 6f, 0f, 10, hostile: true),
		new Definition("wither_skeleton", "Wither Skeleton", 0.7f, 2.4f, 20f, 0.25f, 7f, 0f, 5, hostile: true, undead: true),
		new Definition("snow_golem", "Snow Golem", 0.7f, 1.9f, 4f, 0.2f),
		new Definition("llama", "Llama", 0.9f, 1.87f, 53f, 0.175f, 1f, 0f, 1),
		new Definition("trader_llama", "Trader Llama", 0.9f, 1.87f, 53f, 0.175f, 1f, 0f, 1)
		{
			model = "llama"
		},
		new Definition("wandering_trader", "Wandering Trader", 0.6f, 1.95f, 20f, 0.5f),
		new Definition("mooshroom", "Mooshroom", 0.9f, 1.4f, 10f, 0.2f, 0f, 0f, 1),
		new Definition("goat", "Goat", 0.9f, 1.3f, 10f, 0.2f, 2f, 0f, 1),
		new Definition("sniffer", "Sniffer", 1.9f, 1.75f, 14f, 0.1f, 0f, 0f, 1),
		new Definition("allay", "Allay", 0.35f, 0.6f, 20f, 0.1f, 2f),
		new Definition("armadillo", "Armadillo", 0.7f, 0.65f, 12f, 0.14f, 0f, 0f, 1),
		new Definition("bee", "Bee", 0.55f, 0.5f, 10f, 0.3f, 2f, 0f, 1),
		new Definition("fox", "Fox", 0.6f, 0.7f, 10f, 0.3f, 2f, 0f, 1),
		new Definition("panda", "Panda", 1.3f, 1.25f, 20f, 0.15f, 6f, 0f, 1),
		new Definition("polar_bear", "Polar Bear", 1.4f, 1.4f, 30f, 0.25f, 6f, 0f, 1),
		new Definition("parrot", "Parrot", 0.5f, 0.9f, 6f, 0.2f, 3f, 0f, 1)
	};

	public static readonly string[] SchoolIds = new string[8] { "school:baldi", "school:baldi_tutor", "school:principal", "school:playtime", "school:bully", "school:first_prize", "school:sweep", "school:crafters" };

	private readonly List<Actor> actors = new List<Actor>();

	private readonly List<Arrow> arrows = new List<Arrow>();

	private readonly List<DBox> shapes = new List<DBox>();

	private RaycastHit[] sightHits = new RaycastHit[16];

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftPlayerStats stats;

	private MinecraftCombat combat;

	private MinecraftInventory inventory;

	private bool active;

	private GameObject root;

	private readonly Dictionary<MinecraftPlacedBlock, int> animalEggs = new Dictionary<MinecraftPlacedBlock, int>();

	private readonly List<MinecraftPlacedBlock> eggScratch = new List<MinecraftPlacedBlock>();

	private bool eggListener;

	private bool buildingSnowGolem;

	private readonly List<MinecraftLargeFireball> fireballs = new List<MinecraftLargeFireball>();

	private readonly List<DBox> ghastShapes = new List<DBox>();

	private Actor riddenHappyGhast;

	private Actor happyCollisionExcluded;

	private Actor happyLastDismounted;

	private readonly List<HappyDetachedNpc> happyDetachedNpcs = new List<HappyDetachedNpc>();

	private int happyPlayerBoardingUntil;

	private static readonly string[] HarnessColors = new string[16]
	{
		"white", "orange", "magenta", "light_blue", "yellow", "lime", "pink", "gray", "light_gray", "cyan",
		"purple", "blue", "brown", "green", "red", "black"
	};

	private readonly List<HappyPassenger> leashDetachedPassengers = new List<HappyPassenger>();

	private int naturalSpawnCountdown;

	private bool naturalSchoolBoundsCaptured;

	private readonly List<NaturalSchoolSurface> naturalSchoolSurfaces = new List<NaturalSchoolSurface>();

	private readonly List<Bounds> naturalSchoolFloors = new List<Bounds>();

	private readonly List<Bounds> naturalSchoolCeilings = new List<Bounds>();

	private MinecraftPlayerStats.Difficulty naturalSpawnDifficulty;

	private static readonly string[] NaturalSchoolMobs = new string[8] { "minecraft:zombie", "minecraft:skeleton", "minecraft:spider", "minecraft:creeper", "minecraft:witch", "minecraft:zombie_villager", "minecraft:husk", "minecraft:stray" };

	private static readonly int[] NaturalSchoolWeights = new int[8] { 35, 25, 20, 12, 3, 3, 1, 1 };

	private Actor riddenLlama;

	private static PiglinBarterCatalog piglinBarters;

	private readonly List<EvokerFang> evokerFangs = new List<EvokerFang>();

	private Actor riddenAnimal;

	private MinecraftInput animalRiderInput;

	private static readonly Dictionary<string, string> silverfishHosts = new Dictionary<string, string>
	{
		{ "minecraft:stone", "minecraft:infested_stone" },
		{ "minecraft:cobblestone", "minecraft:infested_cobblestone" },
		{ "minecraft:stone_bricks", "minecraft:infested_stone_bricks" },
		{ "minecraft:mossy_stone_bricks", "minecraft:infested_mossy_stone_bricks" },
		{ "minecraft:cracked_stone_bricks", "minecraft:infested_cracked_stone_bricks" },
		{ "minecraft:chiseled_stone_bricks", "minecraft:infested_chiseled_stone_bricks" },
		{ "minecraft:deepslate", "minecraft:infested_deepslate" }
	};

	private static readonly Vector3Int[] wildlifeDirections = new Vector3Int[6]
	{
		Vector3Int.down,
		Vector3Int.up,
		Vector3Int.back,
		Vector3Int.forward,
		Vector3Int.left,
		Vector3Int.right
	};

	private readonly List<ShulkerShot> shulkerShots = new List<ShulkerShot>();

	private readonly List<DBox> shulkerShapes = new List<DBox>();

	private Actor shulkerCollisionExcluded;

	private static readonly Vector3Int[] shulkerFaces = new Vector3Int[6]
	{
		Vector3Int.down,
		Vector3Int.up,
		new Vector3Int(0, 0, -1),
		Vector3Int.forward,
		Vector3Int.left,
		Vector3Int.right
	};

	private readonly List<MinecraftSmallFireball> smallFireballs = new List<MinecraftSmallFireball>();

	private readonly Dictionary<MinecraftPlacedBlock, int> snifferEggTicks = new Dictionary<MinecraftPlacedBlock, int>();

	private readonly List<MinecraftPlacedBlock> snifferEggScratch = new List<MinecraftPlacedBlock>();

	private bool snifferEggListener;

	private long villageTicks;

	private long villagePoiRefresh = -1L;

	private readonly List<MinecraftPlacedBlock> villagePoiCache = new List<MinecraftPlacedBlock>();

	private static readonly Dictionary<string, string> villagerJobs = new Dictionary<string, string>
	{
		{ "blast_furnace", "armorer" },
		{ "smoker", "butcher" },
		{ "cartography_table", "cartographer" },
		{ "brewing_stand", "cleric" },
		{ "composter", "farmer" },
		{ "barrel", "fisherman" },
		{ "fletching_table", "fletcher" },
		{ "cauldron", "leatherworker" },
		{ "water_cauldron", "leatherworker" },
		{ "lava_cauldron", "leatherworker" },
		{ "powder_snow_cauldron", "leatherworker" },
		{ "lectern", "librarian" },
		{ "stonecutter", "mason" },
		{ "loom", "shepherd" },
		{ "smithing_table", "toolsmith" },
		{ "grindstone", "weaponsmith" }
	};

	private readonly List<DBox> foxPathShapes = new List<DBox>();

	private int shoulderSitTick;

	private readonly List<Vector3> wildMusicPositions = new List<Vector3>();

	private int wildMusicScan = -100;

	private static readonly string[] PandaGenes = new string[7] { "normal", "lazy", "worried", "playful", "brown", "weak", "aggressive" };

	private readonly List<EggProjectile> eggs = new List<EggProjectile>();

	private readonly Dictionary<string, Mesh> eggMeshes = new Dictionary<string, Mesh>();

	private readonly Dictionary<string, Material> eggMaterials = new Dictionary<string, Material>();

	private bool SpecialPlayerValid
	{
		get
		{
			if (manager != null && !manager.isCreative && !manager.isSpectator && stats != null)
			{
				return !stats.IsDead;
			}
			return false;
		}
	}

	private static Material AquaticBeamMaterial
	{
		get
		{
			if (!(aquaticBeamMaterial != null))
			{
				Material result = new Material(Resources.Load<Shader>("MinecraftEntityEmissive"))
				{
					mainTexture = Resources.Load<Texture2D>("MinecraftEntities/Textures/guardian_beam")
				};
				aquaticBeamMaterial = result;
				return result;
			}
			return aquaticBeamMaterial;
		}
	}

	public IEnumerable<Actor> VisibleBosses => actors.Where((Actor a) => a.health != null && IsBoss(a.definition.id) && a.health.gameObject.activeInHierarchy && (a.health.transform.position - base.transform.position).sqrMagnitude <= 65536f * motor.unitsPerBlock * motor.unitsPerBlock);

	private bool BossPlayerAvailable
	{
		get
		{
			if (!manager.isCreative && !manager.isSpectator)
			{
				return !stats.IsDead;
			}
			return false;
		}
	}

	public static IEnumerable<string> SummonableIds => Definitions.Select((Definition d) => d.id).Concat(SchoolIds).Concat(new string[12]
	{
		"minecraft:painting", "minecraft:item_frame", "minecraft:glow_item_frame", "minecraft:end_crystal", "minecraft:cushion", "minecraft:tnt", "minecraft:minecart", "minecraft:egg", "minecraft:fireball", "minecraft:small_fireball",
		"minecraft:wither_skull", "minecraft:dragon_fireball"
	})
		.Concat(MinecraftBoats.SupportedIds);

	public IReadOnlyList<Actor> Actors => actors;

	public int ArrowCount => arrows.Count;

	public int FireballCount => fireballs.Count;

	public bool IsRidingHappyGhast
	{
		get
		{
			if (active && riddenHappyGhast != null && riddenHappyGhast.health != null)
			{
				return !riddenHappyGhast.health.IsDead;
			}
			return false;
		}
	}

	public Actor RiddenHappyGhast
	{
		get
		{
			if (!IsRidingHappyGhast)
			{
				return null;
			}
			return riddenHappyGhast;
		}
	}

	public int NaturalSpawnAttempts { get; private set; }

	public int NaturalSpawnCount { get; private set; }

	public bool IsRidingLlama
	{
		get
		{
			if (riddenLlama != null && riddenLlama.health != null)
			{
				return riddenLlama.health.IsAvailable;
			}
			return false;
		}
	}

	public bool IsRidingAnimal
	{
		get
		{
			if (riddenAnimal != null && riddenAnimal.health != null)
			{
				return riddenAnimal.health.IsAvailable;
			}
			return false;
		}
	}

	public Actor PlayerAnimalMount
	{
		get
		{
			if (!IsRidingAnimal)
			{
				return null;
			}
			return riddenAnimal;
		}
	}

	public MinecraftInput AnimalRiderInput => animalRiderInput;

	public MinecraftNpcHealth PlayerVehicleHealth
	{
		get
		{
			if (!IsRidingAnimal)
			{
				if (!IsRidingLlama)
				{
					if (!IsRidingHappyGhast)
					{
						return null;
					}
					return riddenHappyGhast.health;
				}
				return riddenLlama.health;
			}
			return riddenAnimal.health;
		}
	}

	public bool AnimalCanJump
	{
		get
		{
			if (IsRidingAnimal && AnimalPlayerControls(riddenAnimal) && riddenAnimal.mountTamed)
			{
				if (!IsEquine(riddenAnimal.definition.id) && (!IsCamel(riddenAnimal.definition.id) || CamelRefusesMovement(riddenAnimal)))
				{
					return IsNautilus(riddenAnimal.definition.id);
				}
				return true;
			}
			return false;
		}
	}

	public int AnimalJumpCooldown
	{
		get
		{
			if (IsRidingAnimal)
			{
				if (!IsNautilus(riddenAnimal.definition.id))
				{
					return riddenAnimal.camelDashTicks;
				}
				return riddenAnimal.nautilusDash;
			}
			return 0;
		}
	}

	public float AnimalJumpScale
	{
		get
		{
			if (IsRidingAnimal)
			{
				if (!IsNautilus(riddenAnimal.definition.id))
				{
					return riddenAnimal.mountJumpScale;
				}
				if (riddenAnimal.nautilusJump >= 10)
				{
					return 0.8f + 2f / (float)Mathf.Max(1, riddenAnimal.nautilusJump - 10) * 0.1f;
				}
				return (float)Mathf.Max(0, riddenAnimal.nautilusJump - 1) * 0.1f;
			}
			return 0f;
		}
	}

	public long VillageTime => villageTicks;

	public IReadOnlyList<EggProjectile> Eggs => eggs;

	public static bool CanBeBaby(string id)
	{
		id = MinecraftItemRegistry.NormalizeId(id);
		if (id != "minecraft:frog")
		{
			switch (id)
			{
			default:
				if (!IsEquine(id) && !(id == "minecraft:polar_bear") && !IsBreedingAnimal(id) && !IsSquid(id) && !(id == "minecraft:villager") && !IsZombieFamily(id) && !(id == "minecraft:happy_ghast"))
				{
					return id == "minecraft:zoglin";
				}
				break;
			case "minecraft:sulfur_cube":
			case "minecraft:piglin":
			case "minecraft:dolphin":
				break;
			}
			return true;
		}
		return false;
	}

	public static Vector2 BabyDimensions(string id)
	{
		switch (MinecraftItemRegistry.NormalizeId(id))
		{
		case "minecraft:sulfur_cube":
			return new Vector2(0.49f, 0.49f);
		case "minecraft:axolotl":
			return new Vector2(0.375f, 0.21f);
		case "minecraft:nautilus":
			return new Vector2(0.4375f, 0.475f);
		case "minecraft:dolphin":
			return new Vector2(0.585f, 0.39f);
		case "minecraft:turtle":
			return new Vector2(0.36f, 0.12f);
		case "minecraft:sniffer":
			return new Vector2(0.95f, 0.875f);
		case "minecraft:armadillo":
			return new Vector2(0.42f, 0.39f);
		case "minecraft:bee":
			return new Vector2(0.275f, 0.25f);
		case "minecraft:fox":
			return new Vector2(0.36f, 0.42f);
		case "minecraft:panda":
			return new Vector2(0.65f, 0.625f);
		case "minecraft:polar_bear":
			return new Vector2(0.7f, 0.7f);
		case "minecraft:horse":
		case "minecraft:skeleton_horse":
		case "minecraft:zombie_horse":
			return new Vector2(0.97753906f, 1.12f);
		case "minecraft:donkey":
			return new Vector2(0.6982422f, 0.75f);
		case "minecraft:mule":
			return new Vector2(0.6982422f, 0.8f);
		case "minecraft:camel":
			return new Vector2(0.95f, 1.4f);
		case "minecraft:strider":
			return new Vector2(0.45f, 0.85f);
		case "minecraft:happy_ghast":
			return new Vector2(0.95f, 0.95f);
		case "minecraft:hoglin":
		case "minecraft:zoglin":
			return new Vector2(0.75f, 0.85f);
		case "minecraft:squid":
		case "minecraft:glow_squid":
			return new Vector2(0.5f, 0.5f);
		case "minecraft:wolf":
			return new Vector2(0.3f, 0.425f);
		case "minecraft:cat":
		case "minecraft:ocelot":
			return new Vector2(0.3f, 0.35f);
		case "minecraft:rabbit":
			return new Vector2(0.24f, 0.4f);
		case "minecraft:cow":
		case "minecraft:mooshroom":
			return new Vector2(0.45f, 0.7f);
		case "minecraft:llama":
		case "minecraft:trader_llama":
			return new Vector2(0.45f, 0.935f);
		case "minecraft:goat":
			return new Vector2(0.45f, 0.65f);
		case "minecraft:pig":
			return new Vector2(0.45f, 0.45f);
		case "minecraft:sheep":
			return new Vector2(0.45f, 0.65f);
		case "minecraft:chicken":
			return new Vector2(0.3f, 0.4f);
		case "minecraft:piglin":
		case "minecraft:zombified_piglin":
		case "minecraft:drowned":
		case "minecraft:villager":
		case "minecraft:zombie":
		case "minecraft:zombie_villager":
		case "minecraft:husk":
			return new Vector2(0.49f, 0.98f);
		default:
			return Vector2.zero;
		}
	}

	public void SetBaby(Actor actor, bool baby)
	{
		if (actor != null && CanBeBaby(actor.definition.id))
		{
			if (IsZombieFamily(actor.definition.id) || actor.definition.id == "minecraft:piglin" || actor.definition.id == "minecraft:zoglin")
			{
				actor.zombieBaby = baby;
			}
			else
			{
				actor.growingAge = (baby ? ((actor.definition.id == "minecraft:sniffer") ? (-48000) : (-24000)) : 0);
			}
			RefreshAge(actor);
		}
	}

	public void SetAge(Actor actor, int age)
	{
		if (actor != null && CanBeBaby(actor.definition.id) && !IsZombieFamily(actor.definition.id) && !(actor.definition.id == "minecraft:zoglin"))
		{
			actor.growingAge = age;
			RefreshAge(actor);
		}
	}

	private void RefreshAge(Actor a)
	{
		bool isBaby = a.IsBaby;
		Vector2 newSize = (isBaby ? BabyDimensions(a.definition.id) : new Vector2(a.definition.width, a.definition.height));
		if (a.definition.id == "minecraft:goat" && a.goatAirTicks > 0)
		{
			newSize *= 0.7f;
		}
		if (a.definition.id == "minecraft:sniffer" && a.snifferState == "digging")
		{
			newSize.y -= 0.4f;
		}
		BoxCollider component = a.body.GetComponent<BoxCollider>();
		Vector2 oldSize = new Vector2(component.size.x / motor.unitsPerBlock, component.size.y / motor.unitsPerBlock);
		if (newSize.x > oldSize.x || newSize.y > oldSize.y)
		{
			DVec? dVec = FindResizedFeet(motor.ToBlocks(a.health.FeetPosition), oldSize, newSize);
			if (dVec.HasValue)
			{
				a.health.transform.position = motor.ToWorld(dVec.Value);
			}
		}
		component.size = new Vector3(newSize.x, newSize.y, newSize.x) * motor.unitsPerBlock;
		component.center = Vector3.up * newSize.y * motor.unitsPerBlock / 2f;
		a.adultPose.gameObject.SetActive(!isBaby);
		a.babyPose.gameObject.SetActive(isBaby);
		a.pose = (isBaby ? a.babyPose : a.adultPose);
		a.health.experienceReward = ((a.definition.id == "minecraft:piglin") ? a.definition.xp : ((!isBaby) ? ((a.definition.xp == 1) ? UnityEngine.Random.Range(1, 4) : a.definition.xp) : (a.zombieBaby ? 12 : 0)));
		a.health.RefreshBodyDimensions();
		HoglinAgeState(a);
		RefreshSulfurAge(a);
		if (IsCamel(a.definition.id))
		{
			RefreshCamelDimensions(a);
		}
		a.motionReady = false;
	}

	private void TickAge(Actor a)
	{
		TickAgeLockParticles(a);
		if (a.growingAge < 0 && !a.ageLocked && !UndeadHorse(a.definition.id))
		{
			if (++a.growingAge == 0)
			{
				RefreshAge(a);
			}
		}
		else if (a.growingAge > 0)
		{
			a.growingAge--;
		}
	}

	private void TickChicken(Actor a)
	{
		a.flapSpeed = Mathf.Clamp01(a.flapSpeed + (float)(a.grounded ? (-1) : 4) * 0.3f);
		if (!a.grounded && a.flapping < 1f)
		{
			a.flapping = 1f;
		}
		a.flapping *= 0.9f;
		a.flap += a.flapping * 2f;
		a.pose.Flap((Mathf.Sin(a.flap) + 1f) * a.flapSpeed);
		if (!a.IsBaby && --a.eggTime <= 0)
		{
			if (MinecraftCommandRules.GetBool("mob_drops"))
			{
				Drop(a, (a.chickenVariant == "cold") ? "blue_egg" : ((a.chickenVariant == "warm") ? "brown_egg" : "egg"), 1);
				MinecraftAudio.PlayAt("entity.chicken.egg", a.health.transform.position, 1f, 1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
			}
			a.eggTime = UnityEngine.Random.Range(6000, 12000);
		}
	}

	public bool UseSpawnEggOn(Actor parent, int slot)
	{
		if (parent == null || parent.health == null || parent.health.IsDead || !CanBeBaby(parent.definition.id) || slot < 0 || slot >= inventory.slots.Length)
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = inventory.slots[slot];
		if (minecraftItemStack == null || minecraftItemStack.IsEmpty || minecraftItemStack.id != parent.definition.id + "_spawn_egg")
		{
			return false;
		}
		GameObject go = Summon(parent.definition.id, parent.health.FeetPosition, initialize: false, parent.chickenVariant);
		SetBaby(actors.First((Actor a) => a.health.gameObject == go), baby: true);
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		return true;
	}

	public DVec? FindResizedFeet(DVec feet, Vector2 oldSize, Vector2 newSize)
	{
		DVec preferred = feet + new DVec(0.0, (double)oldSize.y / 2.0, 0.0);
		double allowedWidth = (double)Math.Max(0f, newSize.x - oldSize.x) + 1E-06;
		double allowedHeight = (double)Math.Max(0f, newSize.y - oldSize.y) + 1E-06;
		DVec? dVec = FindFreeCenter(preferred, allowedWidth, allowedHeight, newSize.x, newSize.y);
		if (dVec.HasValue)
		{
			return dVec.Value - new DVec(0.0, (double)newSize.y / 2.0, 0.0);
		}
		if (newSize.x > oldSize.x && newSize.y > oldSize.y)
		{
			dVec = FindFreeCenter(preferred, allowedWidth, 1E-06, newSize.x, oldSize.y);
			if (dVec.HasValue)
			{
				return dVec.Value + new DVec(0.0, (double)(0f - oldSize.y) / 2.0 + 1E-06, 0.0);
			}
		}
		return null;
	}

	private DVec? FindFreeCenter(DVec preferred, double allowedWidth, double allowedHeight, double bodyWidth, double bodyHeight)
	{
		DVec dVec = new DVec(allowedWidth / 2.0, allowedHeight / 2.0, allowedWidth / 2.0);
		DBox item = new DBox(preferred - dVec, preferred + dVec);
		DVec dVec2 = new DVec(bodyWidth, bodyHeight, bodyWidth);
		shapes.Clear();
		motor.World.GetShapes(new DBox(item.min - dVec2, item.max + dVec2), shapes);
		List<DBox> list = new List<DBox> { item };
		foreach (DBox shape in shapes)
		{
			DVec dVec3 = new DVec(bodyWidth / 2.0, bodyHeight / 2.0, bodyWidth / 2.0);
			DBox b = new DBox(shape.min - dVec3, shape.max + dVec3);
			List<DBox> list2 = new List<DBox>();
			foreach (DBox item2 in list)
			{
				if (!item2.Intersects(b))
				{
					list2.Add(item2);
					continue;
				}
				double x = Math.Max(item2.min.x, b.min.x);
				double x2 = Math.Min(item2.max.x, b.max.x);
				double y = Math.Max(item2.min.y, b.min.y);
				double y2 = Math.Min(item2.max.y, b.max.y);
				double z = Math.Max(item2.min.z, b.min.z);
				double z2 = Math.Min(item2.max.z, b.max.z);
				AddRegion(list2, item2.min, new DVec(x, item2.max.y, item2.max.z));
				AddRegion(list2, new DVec(x2, item2.min.y, item2.min.z), item2.max);
				AddRegion(list2, new DVec(x, item2.min.y, item2.min.z), new DVec(x2, y, item2.max.z));
				AddRegion(list2, new DVec(x, y2, item2.min.z), new DVec(x2, item2.max.y, item2.max.z));
				AddRegion(list2, new DVec(x, y, item2.min.z), new DVec(x2, y2, z));
				AddRegion(list2, new DVec(x, y, z2), new DVec(x2, y2, item2.max.z));
			}
			list = list2;
			if (list.Count == 0)
			{
				return null;
			}
		}
		DVec? result = null;
		double num = double.PositiveInfinity;
		foreach (DBox item3 in list)
		{
			DVec dVec4 = new DVec(Math.Max(item3.min.x, Math.Min(item3.max.x, preferred.x)), Math.Max(item3.min.y, Math.Min(item3.max.y, preferred.y)), Math.Max(item3.min.z, Math.Min(item3.max.z, preferred.z)));
			DVec dVec5 = dVec4 - preferred;
			double num2 = dVec5.x * dVec5.x + dVec5.y * dVec5.y + dVec5.z * dVec5.z;
			if (num2 < num)
			{
				num = num2;
				result = dVec4;
			}
		}
		return result;
	}

	private static void AddRegion(List<DBox> list, DVec min, DVec max)
	{
		if (max.x > min.x && max.y > min.y && max.z > min.z)
		{
			list.Add(new DBox(min, max));
		}
	}

	private void ResetInterpolation(Actor a)
	{
		a.headBodyReady = false;
		a.headStableTicks = 0;
		a.renderPrevious = (a.renderCurrent = a.health.transform.position);
		a.rotationPrevious = (a.rotationCurrent = a.health.transform.rotation);
		if (a.VisualRoot != null)
		{
			a.VisualRoot.localPosition = Vector3.zero;
			a.VisualRoot.localRotation = Quaternion.identity;
		}
	}

	private void BeginRenderTick(Actor a)
	{
		if ((a.health.transform.position - a.renderCurrent).sqrMagnitude > 16f * motor.unitsPerBlock * motor.unitsPerBlock)
		{
			ResetInterpolation(a);
		}
		a.renderPrevious = a.renderCurrent;
		a.rotationPrevious = a.rotationCurrent;
		a.walkSpeedOld = a.walkSpeed;
		a.headYawOld = a.headYaw;
		a.flapOld = a.flap;
		a.flapSpeedOld = a.flapSpeed;
		a.swellOld = (float)a.fuseTicks / 30f;
	}

	private void EndRenderTick(Actor a)
	{
		SettleIdleHeadBody(a);
		a.renderCurrent = a.health.transform.position;
		a.rotationCurrent = a.health.transform.rotation;
		if (a.health.IsMounted)
		{
			a.walkSpeed = (a.walkSpeedOld = (a.walk = 0f));
			return;
		}
		Vector3 vector = a.renderCurrent - a.renderPrevious;
		float num = new Vector2(vector.x, vector.z).magnitude / motor.unitsPerBlock;
		a.walkSpeed += (Mathf.Min(num * (float)((a.definition.id == "minecraft:creaking") ? 25 : 4), (!(a.definition.id == "minecraft:creaking")) ? 1 : 3) - a.walkSpeed) * 0.4f;
		a.walk += a.walkSpeed;
	}

	private void LateUpdate()
	{
		if (active && manager != null && manager.isMinecraftMode && !manager.WorldPaused)
		{
			RenderFrame(motor.RenderAlpha);
		}
		RenderEggs();
		RenderFireballs();
		RenderBossProjectiles();
		RenderSmallFireballs();
	}

	public void RenderFrame(float alpha)
	{
		alpha = Mathf.Clamp01(alpha);
		RenderShoulderParrots(alpha);
		RenderShulkerShots(alpha);
		RenderEvokerFangs(alpha);
		foreach (Actor actor in actors)
		{
			if (actor.health == null || actor.VisualRoot == null || actor.NativeClone != null || actor.parrotShoulder != 0)
			{
				continue;
			}
			if ((actor.health.transform.position - actor.renderCurrent).sqrMagnitude > 16f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				ResetInterpolation(actor);
			}
			actor.VisualRoot.SetPositionAndRotation(Vector3.Lerp(actor.renderPrevious, actor.renderCurrent, alpha), Quaternion.Slerp(actor.rotationPrevious, actor.rotationCurrent, alpha));
			if (actor.pose == null)
			{
				continue;
			}
			if (actor.health.IsDead)
			{
				if (actor.definition.id == "minecraft:ender_dragon")
				{
					RenderBoss(actor, alpha);
				}
				continue;
			}
			float walk = (actor.walk - actor.walkSpeed * (1f - alpha)) * (float)((!actor.IsBaby) ? 1 : 3);
			actor.pose.SetSeated(actor.health.IsMounted);
			actor.pose.Animate(walk, Mathf.Min(Mathf.Lerp(actor.walkSpeedOld, actor.walkSpeed, alpha), 1f), Mathf.LerpAngle(actor.headYawOld, actor.headYaw, alpha), actor.CommandNoAI ? actor.CommandPitch : 0f, actor.HasPlayerTarget || actor.mobTarget != null, Mathf.Lerp(actor.swellOld, (float)actor.fuseTicks / 30f, alpha));
			actor.pose.AnimateSpecial(actor, (float)(actor.age - 1) + alpha);
			RenderHappyGhast(actor, alpha);
			actor.pose.AnimateSimpleMob(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateVillager(actor, (float)(actor.age - 1) + alpha);
			RenderBoss(actor, alpha);
			actor.pose.AnimateElementalMob(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateUtilityMob(actor, (float)(actor.age - 1) + alpha);
			RenderPassiveMob(actor, alpha);
			RenderAquaticMob(actor, alpha);
			actor.pose.AnimateAmphibian(actor, alpha);
			actor.pose.AnimateRideable(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateCompanion(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateWildPassive(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateSniffer(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateSchoolWildlife(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateRaidMob(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimatePhantom(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateDrowned(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimatePiglin(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateShulker(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateBreeze(actor, (float)(actor.age - 1) + alpha);
			actor.pose.AnimateCreaking(actor, (float)(actor.age - 1) + alpha);
			if (actor.definition.id == "minecraft:endermite")
			{
				actor.pose.AnimateEndermite((float)(actor.age - 1) + alpha);
			}
			if (actor.definition.id == "minecraft:chicken")
			{
				actor.pose.Flap((MinecraftPhysics.Sin(Mathf.Lerp(actor.flapOld, actor.flap, alpha)) + 1f) * Mathf.Lerp(actor.flapSpeedOld, actor.flapSpeed, alpha));
			}
			if (actor.definition.id == "minecraft:sheep")
			{
				actor.pose.Eat(actor.eatTicks, alpha, actor.IsBaby ? 0.5f : 1f);
			}
		}
	}

	private void TickActor(Actor a)
	{
		if (a.parrotShoulder != 0)
		{
			return;
		}
		if (a.CommandNoAI)
		{
			a.age++;
			a.Goal = "no_ai";
			a.HasPlayerTarget = false;
			a.mobTarget = null;
			if (a.NativeClone != null)
			{
				a.NativeClone.SimulateTick();
			}
			else if (!a.health.IsMounted)
			{
				Move(a, Vector3.zero, 0f);
			}
			return;
		}
		if (a.NativeClone != null)
		{
			if (!a.health.IsMounted)
			{
				a.NativeClone.SimulateTick();
			}
			a.Goal = (a.health.IsMounted ? "riding" : "native_school_ai");
			return;
		}
		if (TickPowderSnowConversion(a))
		{
			return;
		}
		a.age++;
		if (a.attackCooldown > 0)
		{
			a.attackCooldown--;
		}
		if (a.eatTicks > 0)
		{
			a.eatTicks--;
		}
		TickAge(a);
		TickAnimalLove(a);
		a.previousHealth = a.health.Health;
		if (TickVillager(a) || TickCreaking(a) || TickUtilityMob(a) || TickAmphibian(a) || TickNautilus(a) || TickAquaticMob(a) || TickBreeze(a) || TickShulker(a) || TickPiglin(a) || TickDrowned(a) || TickPhantom(a) || TickRaidMob(a) || TickSchoolWildlife(a) || TickSniffer(a) || TickRideable(a) || TickWildPassive(a) || TickHoglin(a) || TickCompanion(a) || TickPassiveMob(a) || TickElementalMob(a) || TickSimpleMob(a) || TickEndermite(a) || TickHappyGhast(a))
		{
			return;
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return;
		}
		a.body.rotation = Quaternion.identity;
		if (TickWardenEnderman(a) || TickGolem(a) || TickBoss(a))
		{
			return;
		}
		if (a.definition.id == "minecraft:ghast")
		{
			TickGhast(a);
			return;
		}
		if (AvoidCompanionPredator(a))
		{
			return;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = base.transform.position - feetPosition;
		float num = vector.magnitude / unitsPerBlock;
		float num2 = (IsZombieFamily(a.definition.id) ? 35 : 16);
		int num3;
		int num4;
		if (a.definition.hostile && !manager.isCreative && !manager.isSpectator && !stats.IsDead)
		{
			num3 = ((num <= num2) ? 1 : 0);
			if (num3 != 0)
			{
				num4 = (Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock) ? 1 : 0);
				goto IL_0325;
			}
		}
		else
		{
			num3 = 0;
		}
		num4 = 0;
		goto IL_0325;
		IL_0325:
		bool flag = (byte)num4 != 0;
		bool flag2 = a.age == 1 || a.age % 2 == 0;
		if (num3 == 0)
		{
			a.HasPlayerTarget = false;
			a.unseenTicks = 0;
		}
		else if (flag2)
		{
			if (a.HasPlayerTarget)
			{
				if (flag)
				{
					a.unseenTicks = 0;
				}
				else if (++a.unseenTicks > 30)
				{
					a.HasPlayerTarget = false;
				}
			}
			else if (UnityEngine.Random.Range(0, 5) == 0 && flag)
			{
				a.HasPlayerTarget = true;
				a.unseenTicks = 0;
				a.pathAge = 0;
			}
		}
		UpdateVillagerTarget(a, flag2);
		Vector3 desired = Vector3.zero;
		float speed = 1f;
		bool strafing = false;
		bool lookAtPlayer = a.HasPlayerTarget;
		if (a.HasPlayerTarget)
		{
			SetGoal(a, "attack");
			if (IsSkeletonFamily(a.definition.id))
			{
				SkeletonGoal(a, flag, num, vector, out desired, out strafing);
			}
			else
			{
				if (a.definition.id != "minecraft:creeper" || a.fuseTicks == 0)
				{
					desired = Direction(a, base.transform.position);
				}
				if (a.definition.id != "minecraft:creeper" && flag && WithinMeleeRange(a) && a.attackCooldown == 0)
				{
					if (combat.ReceiveNpcAttack(a.health, Mathf.Max(0f, a.definition.damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)))))
					{
						AfterSimpleMobMelee(a);
					}
					a.attackCooldown = 20;
				}
				if (a.definition.id == "minecraft:creeper")
				{
					speed = 1f;
				}
			}
		}
		else if (a.mobTarget != null)
		{
			desired = AttackMobTarget(a, out strafing);
		}
		else
		{
			a.usingBow = false;
			a.bowTicks = (a.seeTime = 0);
			a.strafeTime = -1;
			desired = PassiveGoals(a, flag2, num, out speed, out lookAtPlayer);
		}
		if (a.Goal != "eat_grass")
		{
			a.eatGoalTicks = 0;
		}
		if (a.definition.id == "minecraft:creeper")
		{
			bool flag3 = a.HasPlayerTarget && flag && ((a.fuseTicks > 0) ? (num <= 7f) : (num < 3f));
			if (flag3 && a.fuseTicks == 0)
			{
				MinecraftAudio.PlayAt("entity.creeper.primed", feetPosition);
			}
			a.fuseTicks = Mathf.Clamp(a.fuseTicks + (flag3 ? 1 : (-1)), 0, 30);
			if (a.fuseTicks >= 30)
			{
				a.exploded = true;
				MinecraftExplosives.Explode(feetPosition, 3f, a.health.gameObject, MinecraftCommandRules.GetBool("mob_griefing"));
				a.health.Kill();
				return;
			}
		}
		desired.y = 0f;
		if (desired.sqrMagnitude > 1f)
		{
			desired.Normalize();
		}
		if (a.health.PhysicsOwnsMotion)
		{
			desired = Vector3.zero;
			a.vertical = (a.vx = (a.vz = 0f));
		}
		float num5 = a.definition.speed * (a.zombieBaby ? 1.5f : 1f) * (strafing ? 0.25f : speed);
		num5 *= Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1));
		Vector3 vector2 = Move(a, desired, num5, strafing);
		Vector3 forward = ((!strafing) ? desired : (a.HasPlayerTarget ? vector : ((a.mobTarget != null) ? (a.mobTarget.health.FeetPosition - feetPosition) : vector)));
		if (a.grounded && a.FluidKind == null)
		{
			a.stepDistance += new Vector2(vector2.x, vector2.z).magnitude / unitsPerBlock * 0.6f;
			if (a.stepDistance >= 1f)
			{
				a.stepDistance %= 1f;
				Vector3 feetPosition2 = a.health.FeetPosition;
				if (a.definition.id == "minecraft:endermite")
				{
					MinecraftAudio.PlayAt("entity.endermite.step", feetPosition2, 0.15f);
				}
				MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(feetPosition2 - Vector3.up * 0.001f));
				if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "dampens_vibrations"))
				{
					MinecraftSculk.Emit(1, feetPosition2, player: false, sneaking: false, a.health);
				}
			}
		}
		forward.y = 0f;
		if ((double)forward.sqrMagnitude > 1E-08)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(forward), 90f);
		}
		a.body.rotation = Quaternion.identity;
		float target = (lookAtPlayer ? Mathf.Clamp(Mathf.DeltaAngle(a.health.transform.eulerAngles.y, Mathf.Atan2(vector.x, vector.z) * 57.29578f), -75f, 75f) : 0f);
		a.headYaw = Mathf.MoveTowardsAngle(a.headYaw, target, 30f);
		if (a.definition.id == "minecraft:chicken")
		{
			TickChicken(a);
		}
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
	}

	private void SkeletonGoal(Actor a, bool sees, float distance, Vector3 toPlayer, out Vector3 desired, out bool strafe)
	{
		if (sees != a.seeTime > 0)
		{
			a.seeTime = 0;
		}
		a.seeTime += (sees ? 1 : (-1));
		if (distance <= 15f && a.seeTime >= 20)
		{
			a.strafeTime++;
		}
		else
		{
			a.strafeTime = -1;
		}
		if (a.strafeTime >= 20)
		{
			if (UnityEngine.Random.value < 0.3f)
			{
				a.strafingClockwise = !a.strafingClockwise;
			}
			if (UnityEngine.Random.value < 0.3f)
			{
				a.strafingBackwards = !a.strafingBackwards;
			}
			a.strafeTime = 0;
		}
		strafe = a.strafeTime >= 0;
		if (strafe)
		{
			if (distance * distance > 168.75f)
			{
				a.strafingBackwards = false;
			}
			else if (distance * distance < 56.25f)
			{
				a.strafingBackwards = true;
			}
			Vector3 normalized = new Vector3(toPlayer.x, 0f, toPlayer.z).normalized;
			Vector3 vector = new Vector3(normalized.z, 0f, 0f - normalized.x);
			desired = normalized * (a.strafingBackwards ? (-0.5f) : 0.5f) + vector * (a.strafingClockwise ? 0.5f : (-0.5f));
		}
		else
		{
			desired = Direction(a, base.transform.position);
		}
		if (a.usingBow)
		{
			a.bowTicks++;
			if (!sees && a.seeTime < -60)
			{
				a.usingBow = false;
				a.bowTicks = 0;
			}
			else if (sees && a.bowTicks >= 20)
			{
				Shoot(a);
				a.usingBow = false;
				a.bowTicks = 0;
				a.attackCooldown = SchoolWildlifeBowInterval(a, (stats.difficulty == MinecraftPlayerStats.Difficulty.Hard) ? 20 : 40);
			}
		}
		else if (a.attackCooldown <= 0 && a.seeTime >= -60)
		{
			a.usingBow = true;
			a.bowTicks = 0;
		}
	}

	private static void SetGoal(Actor a, string goal)
	{
		if (!(a.Goal == goal))
		{
			a.Goal = goal;
			a.pathAge = 0;
			a.corners = null;
			a.pathCorner = 0;
		}
	}

	public static bool IsTemptingFood(string entityId, string itemId)
	{
		if (itemId == null)
		{
			return false;
		}
		if (!itemId.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			itemId = "minecraft:" + itemId;
		}
		if (IsWildPassive(entityId) || entityId == "minecraft:sniffer")
		{
			return WildFood(entityId, itemId);
		}
		if (IsCompanion(entityId))
		{
			return MinecraftCompanionData.IsFood(entityId, itemId);
		}
		switch (entityId)
		{
		case "minecraft:hoglin":
			return itemId == "minecraft:crimson_fungus";
		case "minecraft:cow":
		case "minecraft:sheep":
		case "minecraft:mooshroom":
		case "minecraft:goat":
			return itemId == "minecraft:wheat";
		case "minecraft:pig":
			switch (itemId)
			{
			default:
				return itemId == "minecraft:carrot_on_a_stick";
			case "minecraft:carrot":
			case "minecraft:potato":
			case "minecraft:beetroot":
				return true;
			}
		case "minecraft:chicken":
			switch (itemId)
			{
			default:
				return itemId == "minecraft:pitcher_pod";
			case "minecraft:wheat_seeds":
			case "minecraft:melon_seeds":
			case "minecraft:pumpkin_seeds":
			case "minecraft:beetroot_seeds":
			case "minecraft:torchflower_seeds":
				return true;
			}
		default:
			return false;
		}
	}

	public static float PanicSpeed(string id)
	{
		if (!(id == "minecraft:cow"))
		{
			if (!(id == "minecraft:chicken"))
			{
				return 1.25f;
			}
			return 1.4f;
		}
		return 2f;
	}

	public static float TemptSpeed(string id)
	{
		return id switch
		{
			"minecraft:sheep" => 1.1f, 
			"minecraft:pig" => 1.2f, 
			"minecraft:cow" => 1.25f, 
			_ => 1f, 
		};
	}

	private bool HoldsFood(Actor a)
	{
		if (!IsTemptingFood(a.definition.id, inventory.Held?.id))
		{
			return IsTemptingFood(a.definition.id, inventory.Offhand?.id);
		}
		return true;
	}

	private Vector3 PassiveGoals(Actor a, bool selectorTick, float playerDistance, out float speed, out bool lookAtPlayer)
	{
		speed = 1f;
		lookAtPlayer = false;
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		bool flag = IsBreedingAnimal(a.definition.id);
		if (flag && !a.panicking && selectorTick && a.health.LastDamageAge <= 40)
		{
			MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(a.health.LastDamageType ?? "generic");
			if (definition != null && definition.Has("panic_causes"))
			{
				a.panicking = true;
				a.wander = PanicDestination(a);
				SetGoal(a, "panic");
				speed = PanicSpeed(a.definition.id);
				return Direction(a, a.wander);
			}
		}
		if (a.panicking)
		{
			if ((a.wander - feetPosition).sqrMagnitude > unitsPerBlock * unitsPerBlock * 0.25f)
			{
				SetGoal(a, "panic");
				speed = PanicSpeed(a.definition.id);
				return Direction(a, a.wander);
			}
			a.panicking = false;
		}
		if (flag && AnimalBreedGoal(a, out var desired))
		{
			speed = 1f;
			return desired;
		}
		if (selectorTick && a.temptCooldown > 0)
		{
			a.temptCooldown--;
		}
		bool flag2 = flag && !manager.isSpectator && !stats.IsDead && playerDistance <= 10f && HoldsFood(a);
		if (a.tempting && !flag2)
		{
			a.tempting = false;
			a.temptCooldown = 50;
		}
		if (flag2 && a.temptCooldown == 0)
		{
			a.tempting = true;
		}
		if (a.tempting)
		{
			SetGoal(a, "tempt");
			speed = TemptSpeed(a.definition.id);
			lookAtPlayer = true;
			if (!(playerDistance < 2.5f))
			{
				return Direction(a, base.transform.position);
			}
			return Vector3.zero;
		}
		if (flag && a.IsBaby)
		{
			if (a.parent != null && (a.parent.health == null || a.parent.health.IsDead || a.parent.IsBaby || Vector3.Distance(feetPosition, a.parent.health.FeetPosition) < 3f * unitsPerBlock || Vector3.Distance(feetPosition, a.parent.health.FeetPosition) > 16f * unitsPerBlock))
			{
				a.parent = null;
			}
			if (a.parent == null && selectorTick)
			{
				float num = float.MaxValue;
				foreach (Actor actor in actors)
				{
					if (actor != a && !(actor.definition.id != a.definition.id) && !actor.IsBaby && !(actor.health == null) && !actor.health.IsDead)
					{
						Vector3 vector = actor.health.FeetPosition - feetPosition;
						float sqrMagnitude = vector.sqrMagnitude;
						if (!(Mathf.Abs(vector.x) > 8f * unitsPerBlock) && !(Mathf.Abs(vector.z) > 8f * unitsPerBlock) && !(Mathf.Abs(vector.y) > 4f * unitsPerBlock) && !(sqrMagnitude >= num))
						{
							num = sqrMagnitude;
							a.parent = actor;
						}
					}
				}
				if (num < 9f * unitsPerBlock * unitsPerBlock)
				{
					a.parent = null;
				}
			}
			if (a.parent != null)
			{
				SetGoal(a, "follow_parent");
				speed = ((a.definition.id == "minecraft:cow") ? 1.25f : 1.1f);
				return Direction(a, a.parent.health.FeetPosition);
			}
		}
		else
		{
			a.parent = null;
		}
		if (VillagerPanic(a, out var desired2))
		{
			speed = 0.75f;
			return desired2;
		}
		if (SheepEat(a, selectorTick))
		{
			return Vector3.zero;
		}
		if (a.Goal != "wander" && a.Goal != "idle")
		{
			a.wander = feetPosition;
		}
		if (selectorTick && (a.wander - feetPosition).sqrMagnitude <= unitsPerBlock * unitsPerBlock * 0.25f && UnityEngine.Random.Range(0, 60) == 0)
		{
			a.wander = RandomDestination(a, 10);
		}
		if ((a.wander - feetPosition).sqrMagnitude > unitsPerBlock * unitsPerBlock * 0.25f)
		{
			SetGoal(a, "wander");
			speed = ((a.definition.id == "minecraft:creeper") ? 0.8f : ((a.definition.id == "minecraft:villager") ? 0.5f : 1f));
			return Direction(a, a.wander);
		}
		SetGoal(a, "idle");
		lookAtPlayer = !manager.isSpectator && playerDistance < 6f;
		return Vector3.zero;
	}

	private Vector3 RandomDestination(Actor a, int range)
	{
		Vector3 feetPosition = a.health.FeetPosition;
		float unitsPerBlock = motor.unitsPerBlock;
		for (int i = 0; i < 10; i++)
		{
			Vector3 vector = feetPosition + new Vector3(UnityEngine.Random.Range(-range, range + 1), 0f, UnityEngine.Random.Range(-range, range + 1)) * unitsPerBlock;
			if (NavMesh.SamplePosition(vector, out var hit, 2f * unitsPerBlock, -1))
			{
				vector = hit.position;
			}
			if (SafeDestination(a, vector))
			{
				return vector;
			}
		}
		return feetPosition;
	}

	private Vector3 Direction(Actor a, Vector3 destination)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		if (--a.pathAge <= 0 || (destination - a.pathDestination).sqrMagnitude > unitsPerBlock * unitsPerBlock)
		{
			a.pathAge = 10;
			a.pathDestination = destination;
			a.waypoint = destination;
			a.corners = null;
			a.pathCorner = 1;
			if (NavMesh.SamplePosition(a.health.FeetPosition, out var hit, unitsPerBlock * 2f, -1) && NavMesh.SamplePosition(destination, out var hit2, unitsPerBlock * 2f, -1) && NavMesh.CalculatePath(hit.position, hit2.position, -1, a.path))
			{
				a.corners = a.path.corners;
			}
		}
		if (a.corners != null && a.corners.Length > 1)
		{
			while (a.pathCorner < a.corners.Length - 1 && (a.corners[a.pathCorner] - a.health.FeetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock * 0.25f)
			{
				a.pathCorner++;
			}
			a.waypoint = a.corners[Mathf.Min(a.pathCorner, a.corners.Length - 1)];
		}
		Vector3 vector = a.waypoint - a.health.FeetPosition;
		vector.y = 0f;
		if (!(vector.sqrMagnitude > 0.01f))
		{
			return Vector3.zero;
		}
		return vector.normalized;
	}

	public void OnMobRetaliation(MinecraftNpcHealth victim, Vector3? source, bool player, MinecraftNpcHealth attacker = null)
	{
		Actor actor = FindActor(victim);
		if (actor == null || actor.health.IsDead || (!IsZombieFamily(actor.definition.id) && !IsSkeletonFamily(actor.definition.id) && !IsSpider(actor.definition.id) && actor.definition.id != "minecraft:witch" && actor.definition.id != "minecraft:endermite"))
		{
			return;
		}
		if (attacker == null && !player && source.HasValue)
		{
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (item != null && item != victim && item.IsAvailable && (item.FeetPosition - source.Value).sqrMagnitude < 0.01f)
				{
					attacker = item;
					break;
				}
			}
		}
		if (!player && (attacker == null || attacker == victim || !attacker.IsAvailable))
		{
			return;
		}
		Actor actor2 = null;
		if (!player)
		{
			actor2 = FindActor(attacker);
			if (actor2 == null)
			{
				Bounds bodyBounds = attacker.BodyBounds;
				float unitsPerBlock = motor.unitsPerBlock;
				actor2 = new Actor
				{
					health = attacker,
					definition = new Definition("native_target", attacker.DisplayName, bodyBounds.size.x / unitsPerBlock, bodyBounds.size.y / unitsPerBlock, attacker.MaxHealth, 0f)
					{
						id = attacker.EntityId,
						model = null
					}
				};
			}
		}
		SetRetaliationTarget(actor, actor2, player);
		if (IsSkeletonFamily(actor.definition.id) || IsSpider(actor.definition.id) || actor.definition.id == "minecraft:witch")
		{
			return;
		}
		float num = (float)(IsZombieFamily(actor.definition.id) ? 35 : 16) * motor.unitsPerBlock;
		foreach (Actor actor3 in actors)
		{
			if (actor3 != actor && !(actor3.definition.id != actor.definition.id) && !(actor3.health == null) && actor3.health.IsAvailable && !actor3.HasPlayerTarget && actor3.mobTarget == null)
			{
				Vector3 vector = actor3.health.FeetPosition - victim.FeetPosition;
				if (Mathf.Abs(vector.x) <= num && Mathf.Abs(vector.z) <= num && Mathf.Abs(vector.y) <= 10f * motor.unitsPerBlock)
				{
					SetRetaliationTarget(actor3, actor2, player);
				}
			}
		}
	}

	private static void SetRetaliationTarget(Actor a, Actor enemy, bool player)
	{
		a.mobTarget = enemy;
		a.HasPlayerTarget = player;
		a.mobRetaliating = !player;
		a.mobTargetUnseen = 0;
		a.pathAge = 0;
	}

	private bool SafeDestination(Actor a, Vector3 feet)
	{
		if (motor.World == null)
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		float x = a.health.BodyBounds.extents.x;
		DBox region = new DBox(motor.ToBlocks(feet + new Vector3(0f - x, 0.002f, 0f - x)), motor.ToBlocks(feet + new Vector3(x, a.Height * unitsPerBlock, x)));
		shapes.Clear();
		motor.World.GetShapes(region, shapes);
		foreach (DBox shape in shapes)
		{
			if (region.Intersects(shape))
			{
				return false;
			}
		}
		DBox region2 = new DBox(region.min - new DVec(0.0, 1.0, 0.0), new DVec(region.max.x, region.min.y, region.max.z));
		shapes.Clear();
		motor.World.GetShapes(region2, shapes);
		bool flag = false;
		foreach (DBox shape2 in shapes)
		{
			if (region2.Intersects(shape2))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(feet);
		Vector3Int[] array = new Vector3Int[2]
		{
			vector3Int,
			vector3Int + Vector3Int.down
		};
		foreach (Vector3Int cell in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(cell);
			if (minecraftPlacedBlock == null)
			{
				continue;
			}
			string blockId = minecraftPlacedBlock.blockId;
			switch (blockId)
			{
			default:
				if (!blockId.EndsWith("campfire", StringComparison.Ordinal) || !(MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "lit") == "true"))
				{
					continue;
				}
				break;
			case "minecraft:lava":
			case "minecraft:fire":
			case "minecraft:soul_fire":
			case "minecraft:cactus":
			case "minecraft:magma_block":
				break;
			}
			return false;
		}
		return SampleMobFluid(new Bounds(feet + Vector3.up * a.Height * unitsPerBlock / 2f, new Vector3(x * 2f, a.Height * unitsPerBlock, x * 2f))).kind == null;
	}

	private Vector3 PanicDestination(Actor a)
	{
		if (a.health.IsBurning)
		{
			MinecraftFluids component = GetComponent<MinecraftFluids>();
			Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
			if (component != null)
			{
				for (int i = 0; i <= 11; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						for (int k = -5; k <= 5; k++)
						{
							for (int l = -5; l <= 5; l++)
							{
								if (Math.Abs(k) + Math.Abs(j) + Math.Abs(l) == i && component.At(vector3Int + new Vector3Int(k, j, l)).kind == "minecraft:water")
								{
									return MinecraftBlockWorld.CellOrigin(vector3Int + new Vector3Int(k, j, l));
								}
							}
						}
					}
				}
			}
		}
		return RandomDestination(a, 5);
	}

	private void UpdateVillagerTarget(Actor a, bool selectorTick)
	{
		bool flag = IsZombieFamily(a.definition.id);
		bool flag2 = IsSkeletonFamily(a.definition.id);
		bool flag3 = IsSpider(a.definition.id);
		bool flag4 = a.definition.id == "minecraft:witch";
		if (!flag && !flag2 && !flag3 && !flag4)
		{
			a.mobTarget = null;
			return;
		}
		float num = (float)(flag ? 35 : 16) * motor.unitsPerBlock;
		if (a.mobTarget != null && (a.mobTarget.health == null || a.mobTarget.health.IsDead || !a.mobTarget.health.IsAvailable || (a.mobTarget.health.FeetPosition - a.health.FeetPosition).sqrMagnitude > num * num))
		{
			a.mobTarget = null;
			a.mobRetaliating = false;
		}
		if (a.mobRetaliating && a.mobTarget != null)
		{
			a.HasPlayerTarget = false;
			if (selectorTick)
			{
				if (Visible(a, a.mobTarget.health.BodyBounds.center))
				{
					a.mobTargetUnseen = 0;
				}
				else if (++a.mobTargetUnseen > 150)
				{
					a.mobTarget = null;
					a.mobRetaliating = false;
				}
			}
			return;
		}
		if (a.HasPlayerTarget)
		{
			a.mobTarget = null;
			return;
		}
		if (a.mobTarget != null && a.mobTarget.definition.id == "minecraft:iron_golem" && selectorTick)
		{
			if (Visible(a, a.mobTarget.health.BodyBounds.center))
			{
				a.mobTargetUnseen = 0;
			}
			else if (++a.mobTargetUnseen > 30)
			{
				a.mobTarget = null;
			}
		}
		if (a.mobTarget != null || flag4 || !selectorTick || (flag3 && SpiderBrightness(a) >= 0.5f) || UnityEngine.Random.Range(0, 5) != 0)
		{
			return;
		}
		for (int i = ((!flag) ? 1 : 0); i <= 1; i++)
		{
			if (a.mobTarget != null)
			{
				break;
			}
			float num2 = num * num;
			Bounds bodyBounds = a.health.BodyBounds;
			bodyBounds.Expand(new Vector3(num * 2f, 8f * motor.unitsPerBlock, num * 2f));
			foreach (Actor actor in actors)
			{
				if (!(actor.definition.id != ((i == 0) ? "minecraft:villager" : "minecraft:iron_golem")) && !(actor.health == null) && actor.health.IsAvailable && bodyBounds.Intersects(actor.health.BodyBounds) && (i != 1 || Visible(a, actor.health.BodyBounds.center)))
				{
					float sqrMagnitude = (actor.health.FeetPosition - a.health.FeetPosition).sqrMagnitude;
					if (sqrMagnitude < num2)
					{
						num2 = sqrMagnitude;
						a.mobTarget = actor;
						a.pathAge = 0;
						a.mobTargetUnseen = 0;
					}
				}
			}
		}
	}

	private Vector3 AttackMobTarget(Actor a, out bool strafing)
	{
		strafing = false;
		SetGoal(a, "attack_mob");
		MinecraftNpcHealth health = a.mobTarget.health;
		Vector3 feetPosition = health.FeetPosition;
		if (IsSkeletonFamily(a.definition.id))
		{
			return SkeletonMobTarget(a, health, out strafing);
		}
		Bounds bodyBounds = a.health.BodyBounds;
		float num = (Mathf.Sqrt(2.04f) - 0.6f) * motor.unitsPerBlock;
		bodyBounds.Expand(new Vector3(num * 2f, 0f, num * 2f));
		if (a.attackCooldown == 0 && bodyBounds.Intersects(health.BodyBounds) && Visible(a, feetPosition + Vector3.up * a.mobTarget.Height * 0.85f * motor.unitsPerBlock))
		{
			float amount = Mathf.Max(0f, a.definition.damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)));
			if (health.DamageByType(amount, a.health.FeetPosition, "mob_attack", playerSource: false, a.health))
			{
				AfterSimpleMobMelee(a, health);
			}
			a.attackCooldown = 20;
		}
		return Direction(a, feetPosition);
	}

	private Vector3 SkeletonMobTarget(Actor a, MinecraftNpcHealth victim, out bool strafe)
	{
		bool flag = Visible(a, victim.BodyBounds.center);
		float num = Vector3.Distance(a.health.FeetPosition, victim.FeetPosition) / motor.unitsPerBlock;
		if (flag != a.seeTime > 0)
		{
			a.seeTime = 0;
		}
		a.seeTime += (flag ? 1 : (-1));
		if (num <= 15f && a.seeTime >= 20)
		{
			a.strafeTime++;
		}
		else
		{
			a.strafeTime = -1;
		}
		if (a.strafeTime >= 20)
		{
			if (UnityEngine.Random.value < 0.3f)
			{
				a.strafingClockwise = !a.strafingClockwise;
			}
			if (UnityEngine.Random.value < 0.3f)
			{
				a.strafingBackwards = !a.strafingBackwards;
			}
			a.strafeTime = 0;
		}
		strafe = a.strafeTime >= 0;
		Vector3 result;
		if (strafe)
		{
			if (num * num > 168.75f)
			{
				a.strafingBackwards = false;
			}
			else if (num * num < 56.25f)
			{
				a.strafingBackwards = true;
			}
			Vector3 vector = victim.FeetPosition - a.health.FeetPosition;
			vector.y = 0f;
			vector.Normalize();
			Vector3 vector2 = new Vector3(vector.z, 0f, 0f - vector.x);
			result = vector * (a.strafingBackwards ? (-0.5f) : 0.5f) + vector2 * (a.strafingClockwise ? 0.5f : (-0.5f));
		}
		else
		{
			result = Direction(a, victim.FeetPosition);
		}
		if (a.usingBow)
		{
			a.bowTicks++;
			if (!flag && a.seeTime < -60)
			{
				a.usingBow = false;
				a.bowTicks = 0;
			}
			else if (flag && a.bowTicks >= 20)
			{
				ShootMobTarget(a, victim);
				a.usingBow = false;
				a.bowTicks = 0;
				a.attackCooldown = SchoolWildlifeBowInterval(a, (stats.difficulty == MinecraftPlayerStats.Difficulty.Hard) ? 20 : 40);
			}
		}
		else if (a.attackCooldown <= 0 && a.seeTime >= -60)
		{
			a.usingBow = true;
			a.bowTicks = 0;
		}
		return result;
	}

	private void ShootMobTarget(Actor a, MinecraftNpcHealth victim)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = a.health.FeetPosition + Vector3.up * (a.Height * 0.85f - 0.1f) * unitsPerBlock;
		Vector3 vector2 = victim.FeetPosition + Vector3.up * victim.BodyBounds.size.y / 3f - vector;
		float magnitude = new Vector2(vector2.x, vector2.z).magnitude;
		vector2.y += magnitude * 0.2f;
		float num = 14 - (int)stats.difficulty * 4;
		Vector3 vector3 = vector2.normalized + new Vector3(Triangle(), Triangle(), Triangle()) * 0.0172275f * num;
		GameObject gameObject = CreateArrow();
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		gameObject.transform.position = vector;
		arrows.Add(new Arrow
		{
			visual = gameObject,
			owner = a.health,
			position = vector,
			velocity = vector3 * 1.6f * unitsPerBlock,
			damage = 2f + (float)stats.difficulty * 0.11f + Triangle() * 0.57425f
		});
		MinecraftAudio.PlayAt("entity.skeleton.shoot", vector, 1f, 1f / (UnityEngine.Random.value * 0.4f + 0.8f));
		MinecraftSculk.Emit(3, vector, player: false, sneaking: false, a.health, projectile: true);
	}

	private bool VillagerPanic(Actor a, out Vector3 desired)
	{
		desired = Vector3.zero;
		if (a.definition.id != "minecraft:villager")
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (--a.sensorTicks <= 0)
		{
			a.sensorTicks = 20;
			a.threat = null;
			float num = 225f * unitsPerBlock * unitsPerBlock;
			foreach (Actor actor in actors)
			{
				if (actor.health == null || !actor.health.IsAvailable)
				{
					continue;
				}
				int num2;
				switch (actor.definition.id)
				{
				default:
					num2 = 0;
					break;
				case "minecraft:drowned":
				case "minecraft:husk":
				case "minecraft:vex":
				case "minecraft:zombie":
				case "minecraft:zombie_villager":
					num2 = 8;
					break;
				case "minecraft:vindicator":
				case "minecraft:zoglin":
					num2 = 10;
					break;
				case "minecraft:evoker":
				case "minecraft:ravager":
				case "minecraft:illusioner":
					num2 = 12;
					break;
				case "minecraft:pillager":
					num2 = 15;
					break;
				}
				float num3 = num2;
				if (num3 != 0f)
				{
					float sqrMagnitude = (actor.health.FeetPosition - feetPosition).sqrMagnitude;
					if (sqrMagnitude <= num && sqrMagnitude <= num3 * num3 * unitsPerBlock * unitsPerBlock && Visible(a, actor.health.FeetPosition + Vector3.up * actor.Height * 0.85f * unitsPerBlock))
					{
						num = sqrMagnitude;
						a.threat = actor;
					}
				}
			}
		}
		if (a.threat != null && (a.threat.health == null || !a.threat.health.IsAvailable))
		{
			a.threat = null;
		}
		bool flag = a.health.LastDamageAge <= 40;
		if (a.threat == null && !flag)
		{
			return false;
		}
		Vector3? vector = ((a.threat != null) ? new Vector3?(a.threat.health.FeetPosition) : a.health.LastDamageSourcePosition);
		if (a.Goal != "flee_hostile" || Vector3.Distance(a.wander, feetPosition) < unitsPerBlock * 0.5f)
		{
			if (vector.HasValue && Vector3.Distance(feetPosition, vector.Value) < 6f * unitsPerBlock)
			{
				Vector3 rhs = feetPosition - vector.Value;
				rhs.y = 0f;
				if (rhs.sqrMagnitude < 0.001f)
				{
					rhs = Vector3.forward;
				}
				a.wander = feetPosition;
				for (int i = 0; i < 10; i++)
				{
					Vector3 vector2 = RandomDestination(a, 16);
					if (Vector3.Dot(vector2 - feetPosition, rhs) > 0f)
					{
						a.wander = vector2;
						break;
					}
				}
			}
			else
			{
				a.wander = RandomDestination(a, 2);
			}
			SetGoal(a, "flee_hostile");
			a.pathAge = 0;
		}
		desired = Direction(a, a.wander);
		return true;
	}

	private bool SheepEat(Actor a, bool selectorTick)
	{
		if (a.definition.id != "minecraft:sheep")
		{
			return false;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		bool flag = SheepFood(component.BlockAt(vector3Int)?.blockId);
		bool flag2 = component.BlockAt(vector3Int + Vector3Int.down)?.blockId == "minecraft:grass_block";
		if (a.eatGoalTicks <= 0 && selectorTick && UnityEngine.Random.Range(0, a.IsBaby ? 25 : 500) == 0 && (flag || flag2))
		{
			a.eatGoalTicks = 20;
			a.eatTicks = 40;
			SetGoal(a, "eat_grass");
		}
		if (a.eatGoalTicks <= 0)
		{
			return false;
		}
		SetGoal(a, "eat_grass");
		if (selectorTick && --a.eatGoalTicks == 2 && (flag || flag2))
		{
			if (MinecraftCommandRules.GetBool("mob_griefing"))
			{
				MinecraftPlacedBlock block = component.BlockAt(flag ? vector3Int : (vector3Int + Vector3Int.down));
				component.RemoveForPriming(block);
				if (!flag)
				{
					component.PlaceFromFalling(vector3Int + Vector3Int.down, "minecraft:dirt");
				}
			}
			a.sheared = false;
			MeshRenderer[] componentsInChildren = a.health.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				if (meshRenderer.sharedMaterial.name.Contains("sheep_wool"))
				{
					meshRenderer.enabled = a.health.Amplifier("invisibility") < 0;
				}
			}
			if (a.growingAge < 0)
			{
				SetAge(a, Mathf.Min(0, a.growingAge + 1200));
			}
		}
		return true;
	}

	public static bool SheepFood(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:fern";
		case "minecraft:short_grass":
		case "minecraft:short_dry_grass":
		case "minecraft:tall_dry_grass":
			return true;
		}
	}

	public static bool HasFloatGoal(string id)
	{
		if (!(id == "minecraft:breeze") && !IsRaidMob(id) && !IsCamel(id) && (!IsEquine(id) || !(id != "minecraft:skeleton_horse")))
		{
			switch (id)
			{
			default:
				return IsSpider(id);
			case "minecraft:silverfish":
			case "minecraft:pillager":
			case "minecraft:vindicator":
			case "minecraft:cow":
			case "minecraft:pig":
			case "minecraft:sheep":
			case "minecraft:chicken":
			case "minecraft:creeper":
			case "minecraft:villager":
			case "minecraft:enderman":
			case "minecraft:warden":
			case "minecraft:witch":
				break;
			}
		}
		return true;
	}

	private MobFluid SampleMobFluid(Bounds bounds)
	{
		MinecraftFluids component = GetComponent<MinecraftFluids>();
		if (component == null)
		{
			return default(MobFluid);
		}
		DBox dBox = new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max)).Deflate(0.001);
		double num = 0.0;
		double num2 = 0.0;
		DVec current = default(DVec);
		DVec current2 = default(DVec);
		bool flag = false;
		bool flag2 = false;
		for (int i = (int)Math.Floor(dBox.min.x); (double)i < Math.Ceiling(dBox.max.x); i++)
		{
			for (int j = (int)Math.Floor(dBox.min.y); (double)j < Math.Ceiling(dBox.max.y); j++)
			{
				for (int k = (int)Math.Floor(dBox.min.z); (double)k < Math.Ceiling(dBox.max.z); k++)
				{
					Vector3Int cell = new Vector3Int(i, j, k);
					MinecraftFluids.Cell cell2 = component.At(cell);
					if (cell2.Empty)
					{
						continue;
					}
					double num3 = (float)j + component.Height(cell);
					if (!(num3 < dBox.min.y))
					{
						double val = Math.Max(0.0, num3 - (double)(bounds.min.y / motor.unitsPerBlock));
						if (cell2.kind == "minecraft:water")
						{
							flag = true;
							num = Math.Max(num, val);
							current += component.FlowVector(cell) * ((num < 0.4) ? num : 1.0);
						}
						else
						{
							flag2 = true;
							num2 = Math.Max(num2, val);
							current2 += component.FlowVector(cell) * ((num2 < 0.4) ? num2 : 1.0);
						}
					}
				}
			}
		}
		MobFluid result = default(MobFluid);
		result.kind = (flag ? "water" : (flag2 ? "lava" : null));
		result.depth = (flag ? num : num2);
		result.flow = MobCurrent(current, 0.014) + MobCurrent(current2, 0.0023333333333333335);
		return result;
	}

	private static DVec MobCurrent(DVec current, double scale)
	{
		double num = Math.Sqrt(current.LengthSquared);
		if (!(num < Math.Sqrt(9.999999747378752E-06)))
		{
			return current * (scale / num);
		}
		return default(DVec);
	}

	private void BeginMobFluid(Actor a, MobFluid fluid)
	{
		a.FluidKind = fluid.kind;
		a.FluidDepth = (float)fluid.depth;
		DVec flow = fluid.flow;
		double num = Math.Sqrt(flow.LengthSquared);
		if ((double)Math.Abs(a.vx) < 0.003 && (double)Math.Abs(a.vz) < 0.003 && num > 0.0 && num < 0.0045000000000000005)
		{
			flow *= 0.0045000000000000005 / num;
		}
		a.vx += (float)flow.x;
		a.vertical += (float)flow.y;
		a.vz += (float)flow.z;
		if (fluid.kind != null)
		{
			if (fluid.kind == "water")
			{
				a.fallDistance = 0f;
			}
			else
			{
				a.fallDistance *= 0.5f;
			}
			double num2 = (((double)(a.Height * 0.85f) < 0.4) ? 0.0 : 0.4);
			if (HasFloatGoal(a.definition.id) && (fluid.depth > num2 || fluid.kind == "lava") && UnityEngine.Random.value < 0.8f)
			{
				a.vertical += 0.04f;
			}
		}
	}

	private static float FluidGravity(float vertical, float gravity, bool falling)
	{
		if (!falling || !(Math.Abs((double)vertical - 0.005) >= 0.003) || !(Math.Abs((double)vertical - (double)gravity / 16.0) < 0.003))
		{
			return vertical - gravity / 16f;
		}
		return -0.003f;
	}

	private void FinishMobFluid(Actor a, MobFluid fluid, bool falling, float gravity)
	{
		if (fluid.kind == "water")
		{
			float num = ((a.health.Amplifier("dolphins_grace") >= 0) ? 0.96f : 0.8f);
			a.vx *= num;
			a.vz *= num;
			a.vertical = FluidGravity(a.vertical * 0.8f, gravity, falling);
			return;
		}
		if (fluid.depth <= (((double)(a.Height * 0.85f) < 0.4) ? 0.0 : 0.4))
		{
			a.vx *= 0.5f;
			a.vz *= 0.5f;
			a.vertical = FluidGravity(a.vertical * 0.8f, gravity, falling);
		}
		else
		{
			a.vx *= 0.5f;
			a.vz *= 0.5f;
			a.vertical *= 0.5f;
		}
		a.vertical -= gravity / 4f;
	}

	public Actor FindActor(MinecraftNpcHealth health)
	{
		return actors.FirstOrDefault((Actor a) => a.health == health);
	}

	public static bool IsFlyingMob(string id)
	{
		if (!(id == "minecraft:phantom") && !(id == "minecraft:vex") && !IsWildFlying(id) && !(id == "minecraft:ghast") && !(id == "minecraft:happy_ghast"))
		{
			return IsBoss(id);
		}
		return true;
	}

	public bool AddFlyingImpulse(MinecraftNpcHealth health, DVec impulse)
	{
		Actor actor = FindActor(health);
		if (actor == null)
		{
			return false;
		}
		if (actor.definition.id == "minecraft:sulfur_cube" || IsAmphibian(actor.definition.id) || IsAquatic(actor.definition.id) || IsNautilus(actor.definition.id))
		{
			actor.vx += (float)impulse.x;
			actor.vertical += (float)impulse.y;
			actor.vz += (float)impulse.z;
			return true;
		}
		if (!IsFlyingMob(actor.definition.id))
		{
			return false;
		}
		actor.specialVelocity += new Vector3((float)impulse.x, (float)impulse.y, (float)impulse.z);
		return true;
	}

	public static bool IsFallImmune(string id)
	{
		if (!(id == "minecraft:shulker") && !(id == "minecraft:bat") && !IsFlyingMob(id))
		{
			switch (id)
			{
			default:
				return id == "minecraft:snow_golem";
			case "minecraft:cat":
			case "minecraft:ocelot":
			case "minecraft:iron_golem":
			case "minecraft:chicken":
			case "minecraft:blaze":
			case "minecraft:magma_cube":
				break;
			}
		}
		return true;
	}

	public static bool IsFireImmune(string id)
	{
		switch (id)
		{
		default:
			return IsBoss(id);
		case "minecraft:zombified_piglin":
		case "minecraft:vex":
		case "minecraft:strider":
		case "minecraft:zoglin":
		case "minecraft:ghast":
		case "minecraft:warden":
		case "minecraft:blaze":
		case "minecraft:magma_cube":
		case "minecraft:wither_skeleton":
			return true;
		}
	}

	private static int GolemCrack(float fraction)
	{
		if (!(fraction < 0.25f))
		{
			if (!(fraction < 0.5f))
			{
				if (!(fraction < 0.75f))
				{
					return 0;
				}
				return 1;
			}
			return 2;
		}
		return 3;
	}

	private void InitializeGolem(Actor a)
	{
		if (a.definition.id == "minecraft:iron_golem")
		{
			a.health.knockbackResistance = 1f;
		}
	}

	public void OnGolemDamage(MinecraftNpcHealth health, Vector3? source, bool player, MinecraftNpcHealth attacker = null)
	{
		Actor actor = FindActor(health);
		if (actor == null || actor.definition.id != "minecraft:iron_golem")
		{
			return;
		}
		int num = GolemCrack(health.Health / health.MaxHealth);
		if (num != actor.golemCrack)
		{
			actor.golemCrack = num;
			MinecraftAudio.PlayAt("entity.iron_golem.damage", health.FeetPosition);
		}
		if (player && !actor.GolemPlayerCreated)
		{
			actor.golemAnger = UnityEngine.Random.Range(20, 40) * 20;
			actor.HasPlayerTarget = true;
			actor.golemTarget = null;
		}
		else
		{
			if (player || (!(attacker != null) && !source.HasValue))
			{
				return;
			}
			if (attacker == null)
			{
				attacker = (from n in MinecraftNpcHealth.All
					where n != null && n != health && n.IsAvailable && n.EntityId != "minecraft:creeper" && (n.FeetPosition - source.Value).sqrMagnitude < 0.01f
					orderby (n.FeetPosition - source.Value).sqrMagnitude
					select n).FirstOrDefault();
			}
			if (attacker != null && attacker != health && attacker.EntityId != "minecraft:creeper")
			{
				actor.golemTarget = attacker;
				actor.HasPlayerTarget = false;
				actor.golemAnger = 0;
			}
		}
	}

	private bool TryUseGolem(Actor a, int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (a.definition.id != "minecraft:iron_golem" || slot2.id != "minecraft:iron_ingot" || a.health.Health >= a.health.MaxHealth)
		{
			return false;
		}
		a.health.Heal(25f);
		a.golemCrack = GolemCrack(a.health.Health / a.health.MaxHealth);
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		Sound(a, "repair");
		motor.TriggerSwing();
		return true;
	}

	private bool TickGolem(Actor a)
	{
		if (a.definition.id != "minecraft:iron_golem")
		{
			return false;
		}
		if (a.GolemAttackTicks > 0)
		{
			a.GolemAttackTicks--;
		}
		if (a.GolemFlowerTicks > 0)
		{
			a.GolemFlowerTicks--;
		}
		if (a.golemAnger > 0 && (!a.HasPlayerTarget || manager.isCreative || manager.isSpectator || stats.IsDead))
		{
			a.golemAnger--;
		}
		bool flag = a.golemAnger > 0 && !a.GolemPlayerCreated && !manager.isCreative && !manager.isSpectator && !stats.IsDead && (base.transform.position - a.health.FeetPosition).sqrMagnitude <= 256f * motor.unitsPerBlock * motor.unitsPerBlock;
		a.HasPlayerTarget = flag;
		float scale = motor.unitsPerBlock;
		Vector3 feet = a.health.FeetPosition;
		if (a.golemTarget != null && (!a.golemTarget.IsAvailable || a.golemTarget.EntityId == "minecraft:creeper" || Vector3.Distance(feet, a.golemTarget.FeetPosition) > 16f * scale))
		{
			a.golemTarget = null;
		}
		if (!flag && a.golemTarget == null && a.age % 2 == 0 && UnityEngine.Random.Range(0, 3) == 0)
		{
			float num = 256f * scale * scale;
			foreach (Actor actor in actors)
			{
				if (actor != a && !(actor.health == null) && actor.health.IsAvailable && !(actor.NativeClone != null) && actor.definition.hostile && !(actor.definition.id == "minecraft:creeper"))
				{
					float sqrMagnitude = (actor.health.FeetPosition - feet).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						a.golemTarget = actor.health;
					}
				}
			}
		}
		Vector3 vector = Vector3.zero;
		float num2 = 0.6f;
		if (flag || a.golemTarget != null)
		{
			SetGoal(a, "golem_attack");
			a.GolemFlowerTicks = 0;
			num2 = 1f;
			Vector3 destination = (flag ? base.transform.position : a.golemTarget.FeetPosition);
			vector = Direction(a, destination);
			Bounds bodyBounds = a.health.BodyBounds;
			float num3 = (Mathf.Sqrt(2.04f) - 0.6f) * scale;
			bodyBounds.Expand(new Vector3(num3 * 2f, 0f, num3 * 2f));
			Bounds bounds = (flag ? PlayerBounds() : a.golemTarget.BodyBounds);
			if (a.attackCooldown == 0 && bodyBounds.Intersects(bounds) && Visible(a, bounds.center))
			{
				a.attackCooldown = 20;
				a.GolemAttackTicks = 10;
				float num4 = Mathf.Max(0f, a.definition.damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)));
				float num5 = (((int)num4 > 0) ? (num4 / 2f + (float)UnityEngine.Random.Range(0, (int)num4)) : num4);
				if (flag ? combat.ReceiveNpcAttack(a.health, num5) : a.golemTarget.DamageByType(num5, feet, "mob_attack", playerSource: false, a.health))
				{
					if (flag && motor.Simulation != null)
					{
						motor.Simulation.velocity.y += 0.4 * (double)Math.Max(0f, 1f - motor.Simulation.attributes.knockbackResistance);
					}
					else if (!flag)
					{
						a.golemTarget.Push(new DVec(0.0, 0.4 * (double)Math.Max(0f, 1f - a.golemTarget.knockbackResistance), 0.0));
					}
				}
				MinecraftAudio.PlayAt("entity.iron_golem.attack", feet);
			}
		}
		else if (a.GolemFlowerTicks > 0 && a.flowerTarget?.health != null)
		{
			SetGoal(a, "offer_flower");
			vector = Vector3.zero;
			a.headYaw = Mathf.Clamp(Mathf.DeltaAngle(a.health.transform.eulerAngles.y, Quaternion.LookRotation(a.flowerTarget.health.FeetPosition - feet).eulerAngles.y), -30f, 30f);
		}
		else
		{
			if (a.age % 2 == 0 && UnityEngine.Random.Range(0, 8000) == 0)
			{
				a.flowerTarget = (from n in actors
					where n.definition.id == "minecraft:villager" && n.health != null && n.health.IsAvailable && Mathf.Abs(n.health.FeetPosition.y - feet.y) < a.Height * scale + 2f * scale && Vector3.Distance(feet, n.health.FeetPosition) < 6f * scale && Visible(a, n.health.BodyBounds.center)
					orderby (n.health.FeetPosition - feet).sqrMagnitude
					select n).FirstOrDefault();
				if (a.flowerTarget != null)
				{
					a.GolemFlowerTicks = 400;
				}
			}
			if (a.Goal != "golem_stroll" && a.Goal != "golem_idle")
			{
				a.wander = feet;
			}
			if (a.age % 2 == 0 && (a.wander - feet).sqrMagnitude <= scale * scale * 0.25f && UnityEngine.Random.Range(0, 120) == 0)
			{
				a.wander = RandomDestination(a, 10);
			}
			if ((a.wander - feet).sqrMagnitude > scale * scale * 0.25f)
			{
				SetGoal(a, "golem_stroll");
				vector = Direction(a, a.wander);
			}
			else
			{
				SetGoal(a, "golem_idle");
				a.headYaw = Mathf.MoveTowardsAngle(a.headYaw, (!manager.isSpectator && Vector3.Distance(feet, base.transform.position) < 6f * scale) ? Mathf.Clamp(Mathf.DeltaAngle(a.health.transform.eulerAngles.y, Mathf.Atan2(base.transform.position.x - feet.x, base.transform.position.z - feet.z) * 57.29578f), -75f, 75f) : 0f, 30f);
			}
		}
		Vector3 vector2 = Move(a, vector, a.definition.speed * num2 * Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1)));
		if (vector.sqrMagnitude > 0.001f)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(vector), 90f);
		}
		a.body.rotation = Quaternion.identity;
		a.stepDistance += new Vector2(vector2.x, vector2.z).magnitude / scale * 0.6f;
		if (a.grounded && a.stepDistance > 1f)
		{
			a.stepDistance %= 1f;
			MinecraftAudio.PlayAt("entity.iron_golem.step", feet);
			MinecraftSculk.Emit(1, feet, player: false, sneaking: false, a.health);
		}
		return true;
	}

	public void OnGolemHeadPlaced(MinecraftPlacedBlock head)
	{
		if (buildingGolem || !active || head == null || (head.blockId != "minecraft:carved_pumpkin" && head.blockId != "minecraft:jack_o_lantern") || actors.Count((Actor a) => a.health != null && !a.health.IsDead) >= 256)
		{
			return;
		}
		MinecraftBlockWorld world = GetComponent<MinecraftBlockWorld>();
		Vector3Int cell = head.cell;
		Vector3Int[] array = new Vector3Int[6]
		{
			Vector3Int.up,
			Vector3Int.down,
			Vector3Int.left,
			Vector3Int.right,
			Vector3Int.forward,
			Vector3Int.back
		};
		Vector3Int[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Vector3Int vector3Int = array2[i];
			Vector3Int[] array3 = array;
			for (int j = 0; j < array3.Length; j++)
			{
				Vector3Int vector3Int2 = array3[j];
				if (vector3Int.x * vector3Int2.x + vector3Int.y * vector3Int2.y + vector3Int.z * vector3Int2.z != 0)
				{
					continue;
				}
				Vector3Int[] array4 = new Vector3Int[5]
				{
					cell,
					cell - vector3Int,
					cell - vector3Int * 2,
					cell - vector3Int - vector3Int2,
					cell - vector3Int + vector3Int2
				};
				if (array4.Skip(1).Any((Vector3Int p) => world.BlockAt(p)?.blockId != "minecraft:iron_block") || new Vector3Int[4]
				{
					cell - vector3Int2,
					cell + vector3Int2,
					cell - vector3Int * 2 - vector3Int2,
					cell - vector3Int * 2 + vector3Int2
				}.Any((Vector3Int p) => !GolemPatternAir(p, world)))
				{
					continue;
				}
				buildingGolem = true;
				MinecraftPlacedBlock[] array5 = array4.Select((Vector3Int p) => world.BlockAt(p)).ToArray();
				Dictionary<string, string>[] array6 = array5.Select((MinecraftPlacedBlock b) => new Dictionary<string, string>(b.state)).ToArray();
				string[] array7 = array5.Select((MinecraftPlacedBlock b) => b.blockId).ToArray();
				List<int> list = new List<int>();
				GameObject gameObject = null;
				try
				{
					gameObject = Summon("minecraft:iron_golem", MinecraftBlockWorld.CellOrigin(cell - vector3Int * 2) + new Vector3(0.5f, 0.05f, 0.5f) * motor.unitsPerBlock, initialize: false);
					FindActor(gameObject.GetComponent<MinecraftNpcHealth>()).GolemPlayerCreated = true;
					for (int k = 0; k < array5.Length; k++)
					{
						if (!world.RemoveForPriming(array5[k], dropContents: false))
						{
							throw new InvalidOperationException("The iron golem pattern changed during construction");
						}
						list.Add(k);
					}
					MinecraftPlacedBlock[] array8 = array5;
					foreach (MinecraftPlacedBlock minecraftPlacedBlock in array8)
					{
						GetComponent<MinecraftTerrainParticles>()?.Emit(new MinecraftBlockWorld.Target
						{
							itemId = minecraftPlacedBlock.blockId,
							placed = minecraftPlacedBlock,
							bounds = new Bounds(MinecraftBlockWorld.CellOrigin(minecraftPlacedBlock.cell) + Vector3.one * motor.unitsPerBlock / 2f, Vector3.one * motor.unitsPerBlock)
						}, broken: true);
						MinecraftAudio.PlayBlock(minecraftPlacedBlock.blockId, "break", minecraftPlacedBlock.transform.position);
					}
					return;
				}
				catch (Exception ex)
				{
					if (gameObject != null)
					{
						Remove(gameObject.GetComponent<MinecraftNpcHealth>());
					}
					foreach (int item in list)
					{
						world.PlaceFromFalling(array4[item], array7[item], array6[item]);
					}
					Debug.LogError("Iron golem construction was restored: " + ex);
					return;
				}
				finally
				{
					buildingGolem = false;
				}
			}
		}
	}

	private bool GolemPatternAir(Vector3Int cell, MinecraftBlockWorld world)
	{
		if (world.BlockAt(cell) != null)
		{
			return false;
		}
		DBox box = new DBox(new DVec((double)cell.x + 0.001, (double)cell.y + 0.001, (double)cell.z + 0.001), new DVec((double)cell.x + 0.999, (double)cell.y + 0.999, (double)cell.z + 0.999));
		shapes.Clear();
		motor.World.GetShapes(box, shapes);
		return !shapes.Any((DBox s) => s.Intersects(box));
	}

	private void PrepareMotion(Actor a)
	{
		if (a.motionReady && a.lastMotionPosition == a.health.transform.position)
		{
			return;
		}
		a.motionPosition = motor.ToBlocks(a.health.transform.position);
		if (a.NativeClone != null)
		{
			Bounds movementBounds = a.NativeClone.MovementBounds;
			a.motionBox = new DBox(motor.ToBlocks(movementBounds.min), motor.ToBlocks(movementBounds.max));
		}
		else
		{
			double num = (a.IsBaby ? BabyDimensions(a.definition.id).x : a.definition.width);
			num *= (double)a.aquaticScale;
			if (a.definition.id == "minecraft:goat" && a.goatAirTicks > 0)
			{
				num *= 0.7;
			}
			a.motionBox = new DBox(a.motionPosition - new DVec(num * 0.5, 0.0, num * 0.5), a.motionPosition + new DVec(num * 0.5, a.Height, num * 0.5));
		}
		shapes.Clear();
		motor.World.GetShapes(a.motionBox.Expand(new DVec(0.0, -0.002, 0.0)), shapes);
		double y = a.motionBox.min.y;
		foreach (DBox shape in shapes)
		{
			if (shape.max.y >= y && shape.max.y - a.motionBox.min.y <= 0.002 && shape.min.y < a.motionBox.min.y + 0.002 && a.motionBox.max.x > shape.min.x + 1E-07 && a.motionBox.min.x < shape.max.x - 1E-07 && a.motionBox.max.z > shape.min.z + 1E-07 && a.motionBox.min.z < shape.max.z - 1E-07)
			{
				y = shape.max.y;
			}
		}
		DVec dVec = new DVec(0.0, y - a.motionBox.min.y, 0.0);
		a.motionPosition += dVec;
		a.motionBox = a.motionBox.Move(dVec);
		a.health.transform.position = (a.lastMotionPosition = motor.ToWorld(a.motionPosition));
		a.motionReady = true;
	}

	private Vector3 SpawnEggFeet(Definition definition, RaycastHit hit, Ray ray)
	{
		_ = motor.unitsPerBlock;
		Vector3 vector = MinecraftBlockWorld.FacingNormal(hit.normal, ray);
		MinecraftPlacedBlock componentInParent = hit.collider.GetComponentInParent<MinecraftPlacedBlock>();
		bool flag = vector.y > 0.5f;
		Vector3Int vector3Int;
		if (componentInParent != null)
		{
			bool num = MinecraftBlockCatalog.GetCollisionBoxes(componentInParent.blockId, componentInParent.state).Count == 0;
			vector3Int = (num ? componentInParent.cell : MinecraftBlockWorld.PlacementCell(new MinecraftBlockWorld.Target
			{
				placed = componentInParent,
				point = hit.point,
				normal = vector
			}));
			flag = !num && vector.y > 0.5f;
		}
		else
		{
			vector3Int = MinecraftBlockWorld.WorldCell(hit.point + vector * 0.002f);
		}
		DVec dVec = new DVec((double)vector3Int.x + 0.5, vector3Int.y + 1, (double)vector3Int.z + 0.5);
		double num2 = (double)definition.width * 0.5;
		DBox box = new DBox(dVec - new DVec(num2, 0.0, num2), dVec + new DVec(num2, definition.height, num2));
		DVec dVec2 = new DVec(0.0, flag ? (-2) : (-1), 0.0);
		shapes.Clear();
		motor.World.GetShapes(box.Expand(dVec2), shapes);
		return motor.ToWorld(dVec + MinecraftPhysics.Resolve(box, dVec2, shapes));
	}

	private GameObject SummonNative(MinecraftNpcHealth template, Definition definition, Vector3 feet)
	{
		MinecraftNativeNpcClone minecraftNativeNpcClone = MinecraftNativeNpcClone.Create(this, template, root.transform, feet);
		Actor actor = new Actor
		{
			definition = definition,
			health = minecraftNativeNpcClone.Health,
			NativeClone = minecraftNativeNpcClone,
			body = minecraftNativeNpcClone.transform,
			previousHealth = minecraftNativeNpcClone.Health.Health,
			wander = feet,
			waypoint = feet
		};
		actors.Add(actor);
		minecraftNativeNpcClone.BindActor(actor);
		combat.RegisterSpawnedNpc(actor.health);
		definition.width = actor.health.BodyBounds.size.x / motor.unitsPerBlock;
		definition.height = actor.health.BodyBounds.size.y / motor.unitsPerBlock;
		ResetInterpolation(actor);
		MinecraftSculk.Emit(14, feet, player: false);
		return minecraftNativeNpcClone.gameObject;
	}

	internal void TickNativeGravity(Actor actor)
	{
		Move(actor, Vector3.zero, 0f);
		actor.NativeClone.TryBindNavigation();
	}

	internal bool TryGetMotionBox(MinecraftNpcHealth health, out DBox box)
	{
		foreach (Actor actor in actors)
		{
			if (actor.health == health && actor.motionReady && actor.lastMotionPosition == health.transform.position)
			{
				box = actor.motionBox;
				return true;
			}
		}
		box = default(DBox);
		return false;
	}

	private static bool IsWarden(Actor a)
	{
		return a.definition.id == "minecraft:warden";
	}

	private static bool IsEnderman(Actor a)
	{
		return a.definition.id == "minecraft:enderman";
	}

	private Actor SpecialActor(MinecraftNpcHealth entity)
	{
		if (entity == null)
		{
			return null;
		}
		foreach (Actor actor in actors)
		{
			if (actor.health == entity && (IsWarden(actor) || IsEnderman(actor)))
			{
				return actor;
			}
		}
		return null;
	}

	public void InitializeWardenEnderman(Actor a, bool triggered = false)
	{
		if (a == null || a.specialInitialized || (!IsWarden(a) && !IsEnderman(a)))
		{
			return;
		}
		a.specialInitialized = true;
		a.wander = a.health.FeetPosition;
		if (IsWarden(a))
		{
			a.health.knockbackResistance = 1f;
			a.wardenDigCooldown = 1200;
			if (triggered)
			{
				SetWardenPose(a, "emerging", 134);
				WardenSound(a, "agitated", 5f);
				WardenSound(a, "emerge", 5f);
			}
		}
	}

	public MinecraftNpcHealth WardenShriekerSpawn(Vector3 feet)
	{
		MinecraftNpcHealth component = Summon("minecraft:warden", feet).GetComponent<MinecraftNpcHealth>();
		Actor actor = SpecialActor(component);
		if (actor != null)
		{
			InitializeWardenEnderman(actor);
			SetWardenPose(actor, "emerging", 134);
			actor.wardenDigCooldown = 1200;
			WardenSound(actor, "agitated", 5f);
			WardenSound(actor, "emerge", 5f);
		}
		return component;
	}

	private bool TickWardenEnderman(Actor a)
	{
		if (!IsWarden(a) && !IsEnderman(a))
		{
			return false;
		}
		InitializeWardenEnderman(a);
		a.specialHeadPitchOld = a.specialHeadPitch;
		if (IsWarden(a))
		{
			TickWarden(a);
		}
		else
		{
			TickEnderman(a);
		}
		return true;
	}

	private bool SpecialTargetValid(Actor a, bool player, MinecraftNpcHealth entity)
	{
		if (player)
		{
			return SpecialPlayerValid;
		}
		if (entity != null && entity != a.health && entity.IsAvailable)
		{
			if (IsWarden(a))
			{
				return entity.EntityId != "minecraft:warden";
			}
			return true;
		}
		return false;
	}

	private Vector3 SpecialTargetFeet(bool player, MinecraftNpcHealth entity)
	{
		if (!player)
		{
			return entity.FeetPosition;
		}
		return base.transform.position;
	}

	private Vector3 SpecialTargetEye(bool player, MinecraftNpcHealth entity)
	{
		if (!player)
		{
			return entity.HitBounds.center + Vector3.up * entity.HitBounds.extents.y * 0.7f;
		}
		return base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock;
	}

	private bool HasSpecialTarget(Actor a)
	{
		if (a.specialPlayerTarget || a.specialTarget != null)
		{
			return SpecialTargetValid(a, a.specialPlayerTarget, a.specialTarget);
		}
		return false;
	}

	private bool WithinCylinder(Vector3 from, Vector3 to, float horizontal, float vertical)
	{
		Vector3 vector = (to - from) / motor.unitsPerBlock;
		if (vector.x * vector.x + vector.z * vector.z < horizontal * horizontal)
		{
			return Mathf.Abs(vector.y) < vertical;
		}
		return false;
	}

	private void ClearSpecialTarget(Actor a)
	{
		a.specialTarget = null;
		bool specialPlayerTarget = (a.HasPlayerTarget = false);
		a.specialPlayerTarget = specialPlayerTarget;
		a.mobTarget = null;
		a.pathAge = 0;
		a.corners = null;
		a.unseenTicks = 0;
	}

	private void SelectSpecialTarget(Actor a, bool player, MinecraftNpcHealth entity)
	{
		a.specialPlayerTarget = player;
		a.specialTarget = entity;
		a.HasPlayerTarget = player;
		a.mobTarget = null;
		foreach (Actor actor in actors)
		{
			if (actor.health == entity)
			{
				a.mobTarget = actor;
				break;
			}
		}
		a.pathAge = 0;
		a.corners = null;
		a.unseenTicks = 0;
	}

	private MinecraftNpcHealth SpecialDamageAttacker(Vector3? position, bool playerSource, MinecraftNpcHealth supplied)
	{
		if (playerSource || supplied != null || !position.HasValue)
		{
			return supplied;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && (item.transform.position - position.Value).sqrMagnitude < 0.0001f)
			{
				return item;
			}
		}
		return null;
	}

	public bool FilterWardenEndermanDamage(MinecraftNpcHealth entity, string damageType, Vector3? sourcePosition, bool playerSource, MinecraftNpcHealth attacker = null)
	{
		Actor actor = SpecialActor(entity);
		if (actor == null)
		{
			return true;
		}
		InitializeWardenEnderman(actor);
		MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(damageType ?? "generic");
		if (IsWarden(actor))
		{
			if (definition != null && definition.Has("is_fire"))
			{
				return false;
			}
			if ((actor.WardenPose == "digging" || actor.WardenPose == "emerging") && (definition == null || !definition.Has("bypasses_invulnerability")))
			{
				return false;
			}
			ReactToWardenDamage(actor, damageType, sourcePosition, playerSource, attacker);
		}
		else if (definition != null && definition.Has("is_projectile") && !entity.IsMounted)
		{
			for (int i = 0; i < 64; i++)
			{
				if (TeleportEnderman(actor))
				{
					break;
				}
			}
			return false;
		}
		return true;
	}

	public void OnWardenEndermanDamage(MinecraftNpcHealth entity, string damageType, Vector3? sourcePosition, bool playerSource, MinecraftNpcHealth attacker = null)
	{
		Actor actor = SpecialActor(entity);
		if (actor == null || entity.IsDead)
		{
			return;
		}
		attacker = SpecialDamageAttacker(sourcePosition, playerSource, attacker);
		bool flag = (playerSource ? SpecialPlayerValid : SpecialTargetValid(actor, player: false, attacker));
		if (!IsWarden(actor))
		{
			if (flag)
			{
				SelectSpecialTarget(actor, playerSource, attacker);
				actor.endermanAngerTicks = UnityEngine.Random.Range(20, 40) * 20;
				actor.EndermanCreepy = true;
				actor.endermanTargetChanged = actor.age;
				actor.endermanPendingStare = 0;
			}
			else if (UnityEngine.Random.Range(0, 10) != 0)
			{
				TeleportEnderman(actor);
			}
		}
	}

	private void ReactToWardenDamage(Actor a, string damageType, Vector3? sourcePosition, bool playerSource, MinecraftNpcHealth attacker)
	{
		if (a.WardenPose == "digging" || a.WardenPose == "emerging")
		{
			return;
		}
		attacker = SpecialDamageAttacker(sourcePosition, playerSource, attacker);
		if (SpecialTargetValid(a, playerSource, attacker))
		{
			AddWardenAnger(a, playerSource, attacker, 100, sound: false);
			bool flag = MinecraftDamageTypes.Get(damageType ?? "generic")?.Has("is_projectile") ?? false;
			if (!HasSpecialTarget(a) && (!flag || (SpecialTargetFeet(playerSource, attacker) - a.health.FeetPosition).sqrMagnitude < 25f * motor.unitsPerBlock * motor.unitsPerBlock))
			{
				StartWardenFight(a, playerSource, attacker);
			}
		}
	}

	public bool HandleEndermanPotionHit(MinecraftNpcHealth entity, bool cleanWater, float waterDamage = 1f, Vector3? sourcePosition = null, bool playerSource = true)
	{
		Actor actor = SpecialActor(entity);
		if (actor == null || !IsEnderman(actor))
		{
			return false;
		}
		if (cleanWater)
		{
			entity.DamageByType(waterDamage, sourcePosition, "indirect_magic", playerSource);
		}
		for (int i = 0; i < 64; i++)
		{
			if (TeleportEnderman(actor))
			{
				break;
			}
		}
		return true;
	}

	private void WardenSound(Actor a, string action, float volume = 4f)
	{
		MinecraftAudio.PlayAt("entity.warden." + action, a.health.FeetPosition, volume);
	}

	private WardenSuspect WardenSuspectFor(Actor a, bool player, MinecraftNpcHealth entity)
	{
		foreach (WardenSuspect wardenSuspect in a.wardenSuspects)
		{
			if (wardenSuspect.player == player && (player || wardenSuspect.entity == entity))
			{
				return wardenSuspect;
			}
		}
		return null;
	}

	private WardenSuspect TopWardenSuspect(Actor a)
	{
		WardenSuspect wardenSuspect = null;
		int num = 0;
		foreach (WardenSuspect wardenSuspect2 in a.wardenSuspects)
		{
			if (SpecialTargetValid(a, wardenSuspect2.player, wardenSuspect2.entity))
			{
				num = Mathf.Max(num, wardenSuspect2.anger);
				bool flag = wardenSuspect == null;
				if (wardenSuspect != null)
				{
					flag = ((wardenSuspect2.anger >= 80 != wardenSuspect.anger >= 80) ? (wardenSuspect2.anger >= 80) : ((wardenSuspect2.player != wardenSuspect.player) ? wardenSuspect2.player : (wardenSuspect2.anger > wardenSuspect.anger)));
				}
				if (flag)
				{
					wardenSuspect = wardenSuspect2;
				}
			}
		}
		a.WardenAnger = ((!HasSpecialTarget(a)) ? num : (WardenSuspectFor(a, a.specialPlayerTarget, a.specialTarget)?.anger ?? 0));
		return wardenSuspect;
	}

	private void AddWardenAnger(Actor a, bool player, MinecraftNpcHealth entity, int amount = 35, bool sound = true)
	{
		if (SpecialTargetValid(a, player, entity))
		{
			WardenSuspect wardenSuspect = WardenSuspectFor(a, player, entity);
			if (wardenSuspect == null)
			{
				wardenSuspect = new WardenSuspect
				{
					player = player,
					entity = entity
				};
				a.wardenSuspects.Add(wardenSuspect);
			}
			wardenSuspect.anger = Mathf.Min(150, wardenSuspect.anger + amount);
			a.wardenDigCooldown = 1200;
			if (player && wardenSuspect.anger >= 80 && HasSpecialTarget(a) && !a.specialPlayerTarget)
			{
				ClearSpecialTarget(a);
			}
			TopWardenSuspect(a);
			if (sound && a.WardenPose != "roaring")
			{
				WardenSound(a, (a.WardenAnger >= 40) ? "listening_angry" : "listening", 10f);
			}
		}
	}

	private void DisturbWarden(Actor a, Vector3 position)
	{
		if (!HasSpecialTarget(a))
		{
			WardenSuspect wardenSuspect = TopWardenSuspect(a);
			if (wardenSuspect == null || wardenSuspect.anger < 80)
			{
				a.wardenDigCooldown = 1200;
				a.wardenSniffCooldown = 100;
				a.wardenDisturbanceTicks = 100;
				a.wardenDisturbance = position;
				a.pathAge = 0;
			}
		}
	}

	private void SetWardenPose(Actor a, string pose, int duration = 0)
	{
		a.WardenPose = pose;
		a.WardenPoseTicks = 0;
		a.wardenPoseDuration = duration;
		if (a.body != null)
		{
			BoxCollider component = a.body.GetComponent<BoxCollider>();
			if (component != null)
			{
				float num = ((pose == "digging" || pose == "emerging") ? 1f : a.definition.height) * motor.unitsPerBlock;
				component.size = new Vector3(a.definition.width * motor.unitsPerBlock, num, a.definition.width * motor.unitsPerBlock);
				component.center = Vector3.up * num / 2f;
				a.health.RefreshBodyDimensions();
				a.motionReady = false;
			}
		}
	}

	private void StartWardenFight(Actor a, bool player, MinecraftNpcHealth entity)
	{
		SelectSpecialTarget(a, player, entity);
		SetWardenPose(a, "standing");
		a.wardenSonicCooldown = 200;
		a.wardenDisturbanceTicks = 0;
	}

	private bool NearestWardenTarget(Actor a, out bool player, out MinecraftNpcHealth entity)
	{
		player = false;
		entity = null;
		Vector3 feetPosition = a.health.FeetPosition;
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = base.transform.position - feetPosition;
		if (SpecialPlayerValid && Mathf.Abs(vector.x) <= 24f * unitsPerBlock && Mathf.Abs(vector.y) <= 24f * unitsPerBlock && Mathf.Abs(vector.z) <= 24f * unitsPerBlock)
		{
			player = true;
			return true;
		}
		float num = float.PositiveInfinity;
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (SpecialTargetValid(a, player: false, item))
			{
				vector = item.FeetPosition - feetPosition;
				if (!(Mathf.Abs(vector.x) > 24f * unitsPerBlock) && !(Mathf.Abs(vector.y) > 24f * unitsPerBlock) && !(Mathf.Abs(vector.z) > 24f * unitsPerBlock) && !(vector.sqrMagnitude >= num))
				{
					num = vector.sqrMagnitude;
					entity = item;
				}
			}
		}
		return entity != null;
	}

	private void TickWarden(Actor a)
	{
		a.health.Extinguish();
		int wardenPoseTicks = a.WardenPoseTicks + 1;
		a.WardenPoseTicks = wardenPoseTicks;
		if (a.WardenAttackTicks > 0)
		{
			wardenPoseTicks = a.WardenAttackTicks - 1;
			a.WardenAttackTicks = wardenPoseTicks;
		}
		if (a.WardenTendrilTicks > 0)
		{
			wardenPoseTicks = a.WardenTendrilTicks - 1;
			a.WardenTendrilTicks = wardenPoseTicks;
		}
		if (a.WardenHeartTicks > 0)
		{
			wardenPoseTicks = a.WardenHeartTicks - 1;
			a.WardenHeartTicks = wardenPoseTicks;
		}
		if (a.wardenDigCooldown > 0)
		{
			a.wardenDigCooldown--;
		}
		if (a.wardenSniffCooldown > 0)
		{
			a.wardenSniffCooldown--;
		}
		if (a.wardenDisturbanceTicks > 0)
		{
			a.wardenDisturbanceTicks--;
		}
		if (a.wardenVibrationCooldown > 0)
		{
			a.wardenVibrationCooldown--;
		}
		if (a.wardenRecentProjectile > 0)
		{
			a.wardenRecentProjectile--;
		}
		if (a.wardenTouchCooldown > 0)
		{
			a.wardenTouchCooldown--;
		}
		if (a.wardenSonicCooldown > 0)
		{
			a.wardenSonicCooldown--;
		}
		if (a.age % 20 == 0)
		{
			for (int num = a.wardenSuspects.Count - 1; num >= 0; num--)
			{
				if (--a.wardenSuspects[num].anger <= 0 || !SpecialTargetValid(a, a.wardenSuspects[num].player, a.wardenSuspects[num].entity))
				{
					a.wardenSuspects.RemoveAt(num);
				}
			}
		}
		WardenSuspect wardenSuspect = TopWardenSuspect(a);
		int num2 = 40 - Mathf.FloorToInt(Mathf.Clamp01((float)a.WardenAnger / 80f) * 30f);
		if (a.age % num2 == 0)
		{
			a.WardenHeartTicks = 10;
			WardenSound(a, "heartbeat", 5f);
		}
		if (a.age % 120 == 0 && SpecialPlayerValid && !manager.isAdventure && (base.transform.position - a.health.FeetPosition).sqrMagnitude < 400f * motor.unitsPerBlock * motor.unitsPerBlock)
		{
			MinecraftPlayerEffects component = GetComponent<MinecraftPlayerEffects>();
			int num3 = 0;
			if (component != null)
			{
				foreach (MinecraftPlayerEffects.Effect entry in component.Entries)
				{
					if (entry.id == "darkness" || entry.id == "minecraft:darkness")
					{
						num3 = entry.duration;
					}
				}
				if (num3 >= 0 && num3 < 200)
				{
					component.Give("darkness", 260, 0, hideParticles: true);
				}
			}
		}
		TickWardenVibration(a);
		if (a.WardenPose == "emerging" || a.WardenPose == "digging")
		{
			SetGoal(a, a.WardenPose);
			if (a.WardenPoseTicks < 90)
			{
				GetComponent<MinecraftTerrainParticles>()?.EmitWardenDigging(a.health.FeetPosition);
			}
			if (a.WardenPoseTicks >= a.wardenPoseDuration)
			{
				if (a.WardenPose == "digging")
				{
					Remove(a.health);
					return;
				}
				SetWardenPose(a, "standing");
			}
			MoveSpecialMob(a, Vector3.zero, 0f, null);
			return;
		}
		if (a.wardenTouchCooldown == 0)
		{
			Bounds bodyBounds = a.health.BodyBounds;
			if (SpecialPlayerValid && bodyBounds.Intersects(PlayerBounds()))
			{
				a.wardenTouchCooldown = 20;
				AddWardenAnger(a, player: true, null);
				DisturbWarden(a, base.transform.position);
			}
			else
			{
				foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
				{
					if (SpecialTargetValid(a, player: false, item) && bodyBounds.Intersects(item.BodyBounds))
					{
						a.wardenTouchCooldown = 20;
						AddWardenAnger(a, player: false, item);
						DisturbWarden(a, item.FeetPosition);
						break;
					}
				}
			}
		}
		if ((a.specialPlayerTarget || a.specialTarget != null) && (!HasSpecialTarget(a) || a.WardenAnger < 80))
		{
			ClearSpecialTarget(a);
			a.wardenDigCooldown = 1200;
			if (a.WardenPose == "sonic_boom")
			{
				a.wardenSonicCooldown = 40;
			}
			SetWardenPose(a, "standing");
		}
		if (a.WardenPose == "roaring")
		{
			SetGoal(a, "roar");
			if (a.WardenPoseTicks == 25)
			{
				WardenSound(a, "roar", 3f);
			}
			Vector3? look = (HasSpecialTarget(a) ? new Vector3?(SpecialTargetFeet(a.specialPlayerTarget, a.specialTarget)) : null);
			if (a.WardenPoseTicks >= 84 && HasSpecialTarget(a))
			{
				StartWardenFight(a, a.specialPlayerTarget, a.specialTarget);
			}
			MoveSpecialMob(a, Vector3.zero, 0f, look);
			return;
		}
		if (a.WardenPose == "sonic_boom")
		{
			a.wardenDigCooldown = 1200;
			SetGoal(a, "sonic_boom");
			if (a.WardenPoseTicks == 34)
			{
				FireWardenSonicBoom(a);
			}
			if (a.WardenPoseTicks >= 60)
			{
				SetWardenPose(a, "standing");
				a.wardenSonicCooldown = 40;
			}
			MoveSpecialMob(a, Vector3.zero, 0f, HasSpecialTarget(a) ? new Vector3?(SpecialTargetFeet(a.specialPlayerTarget, a.specialTarget)) : null);
			return;
		}
		if (HasSpecialTarget(a))
		{
			a.wardenDigCooldown = 1200;
			Vector3 vector = SpecialTargetFeet(a.specialPlayerTarget, a.specialTarget);
			SetGoal(a, "attack");
			if (a.wardenSonicCooldown == 0 && WithinCylinder(a.health.FeetPosition, vector, 15f, 20f))
			{
				SetWardenPose(a, "sonic_boom", 60);
				a.attackCooldown = 60;
				WardenSound(a, "sonic_charge", 3f);
				MoveSpecialMob(a, Vector3.zero, 0f, vector);
				return;
			}
			if (a.attackCooldown == 0 && SpecialMeleeRange(a) && Visible(a, SpecialTargetEye(a.specialPlayerTarget, a.specialTarget)))
			{
				AttackSpecialTarget(a, 30f, 1.5f);
				a.attackCooldown = 18;
				a.wardenSonicCooldown = 40;
				a.WardenAttackTicks = 10;
				WardenSound(a, "attack_impact", 10f);
			}
			MoveSpecialMob(a, Direction(a, vector), a.definition.speed * 1.2f, vector);
			return;
		}
		wardenSuspect = TopWardenSuspect(a);
		if (wardenSuspect != null && wardenSuspect.anger >= 80)
		{
			SelectSpecialTarget(a, wardenSuspect.player, wardenSuspect.entity);
			AddWardenAnger(a, wardenSuspect.player, wardenSuspect.entity, 20, sound: false);
			SetWardenPose(a, "roaring", 84);
			SetGoal(a, "roar");
			MoveSpecialMob(a, Vector3.zero, 0f, SpecialTargetFeet(wardenSuspect.player, wardenSuspect.entity));
			return;
		}
		if (a.wardenDigCooldown == 0 && (a.grounded || a.FluidKind != null))
		{
			if (!a.grounded)
			{
				WardenSound(a, "agitated", 5f);
				Remove(a.health);
			}
			else
			{
				SetWardenPose(a, "digging", 100);
				WardenSound(a, "dig", 5f);
				MoveSpecialMob(a, Vector3.zero, 0f, null);
			}
			return;
		}
		if (a.WardenPose == "sniffing")
		{
			SetGoal(a, "sniff");
			if (a.WardenPoseTicks >= 84)
			{
				SetWardenPose(a, "standing");
				if (NearestWardenTarget(a, out var player, out var entity))
				{
					Vector3 vector2 = SpecialTargetFeet(player, entity);
					if (WithinCylinder(a.health.FeetPosition, vector2, 6f, 20f))
					{
						AddWardenAnger(a, player, entity);
					}
					if (a.wardenDisturbanceTicks == 0)
					{
						DisturbWarden(a, vector2);
					}
				}
			}
			MoveSpecialMob(a, Vector3.zero, 0f, null);
			return;
		}
		Vector3 desired = Vector3.zero;
		float speed = a.definition.speed * 0.5f;
		bool player2;
		MinecraftNpcHealth entity2;
		if (a.wardenDisturbanceTicks > 0)
		{
			SetGoal(a, "investigate");
			speed = a.definition.speed * 0.7f;
			if ((a.wardenDisturbance - a.health.FeetPosition).sqrMagnitude > 4f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				desired = Direction(a, a.wardenDisturbance);
			}
		}
		else if (a.wardenSniffCooldown == 0 && NearestWardenTarget(a, out player2, out entity2))
		{
			SetWardenPose(a, "sniffing", 84);
			a.wardenSniffCooldown = UnityEngine.Random.Range(100, 201);
			SetGoal(a, "sniff");
			WardenSound(a, "sniff", 5f);
		}
		else
		{
			if (a.wardenWanderDelay > 0)
			{
				a.wardenWanderDelay--;
			}
			if ((a.wander - a.health.FeetPosition).sqrMagnitude < 0.25f * motor.unitsPerBlock * motor.unitsPerBlock && a.wardenWanderDelay == 0)
			{
				a.wardenWanderDelay = UnityEngine.Random.Range(30, 61);
				if (UnityEngine.Random.Range(0, 3) < 2)
				{
					a.wander = RandomDestination(a, 10);
				}
			}
			if ((a.wander - a.health.FeetPosition).sqrMagnitude > 0.25f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				SetGoal(a, "wander");
				desired = Direction(a, a.wander);
			}
			else
			{
				SetGoal(a, "idle");
			}
		}
		MoveSpecialMob(a, desired, speed, (a.wardenDisturbanceTicks > 0) ? new Vector3?(a.wardenDisturbance) : null);
		if (a.age % 80 == 0 && UnityEngine.Random.value < 0.5f)
		{
			WardenSound(a, (a.WardenAnger >= 80) ? "angry" : ((a.WardenAnger >= 40) ? "agitated" : "ambient"));
		}
	}

	private bool SpecialMeleeRange(Actor a)
	{
		if (a.specialPlayerTarget)
		{
			return WithinMeleeRange(a);
		}
		if (a.specialTarget == null)
		{
			return false;
		}
		Bounds bodyBounds = a.health.BodyBounds;
		float num = (Mathf.Sqrt(2.04f) - 0.6f) * motor.unitsPerBlock;
		bodyBounds.Expand(new Vector3(num * 2f, 0f, num * 2f));
		return bodyBounds.Intersects(a.specialTarget.BodyBounds);
	}

	private void AttackSpecialTarget(Actor a, float damage, float extraKnockback = 0f)
	{
		damage = Mathf.Max(0f, damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)));
		Vector3 away = SpecialTargetFeet(a.specialPlayerTarget, a.specialTarget) - a.health.FeetPosition;
		away.y = 0f;
		away.Normalize();
		if (a.specialPlayerTarget)
		{
			if (combat.ReceiveNpcAttack(a.health, damage) && extraKnockback > 0f && motor.Simulation != null)
			{
				motor.Simulation.Knockback((double)extraKnockback * 0.5, 0f - away.x, 0f - away.z);
			}
		}
		else if (a.specialTarget.DamageByType(damage, a.health.transform.position, "mob_attack", playerSource: false, a.health) && extraKnockback > 0f)
		{
			a.specialTarget.Knockback((double)extraKnockback * 0.5, away);
		}
	}

	private void FireWardenSonicBoom(Actor a)
	{
		if (!HasSpecialTarget(a) || !WithinCylinder(a.health.FeetPosition, SpecialTargetFeet(a.specialPlayerTarget, a.specialTarget), 15f, 20f))
		{
			return;
		}
		Vector3 vector = a.health.FeetPosition + Vector3.up * 1.6f * motor.unitsPerBlock;
		Vector3 vector2 = SpecialTargetEye(a.specialPlayerTarget, a.specialTarget) - vector;
		Vector3 normalized = vector2.normalized;
		int num = Mathf.FloorToInt(vector2.magnitude / motor.unitsPerBlock) + 7;
		MinecraftVisualEffects component = GetComponent<MinecraftVisualEffects>();
		for (int i = 1; i < num; i++)
		{
			component?.Emit(vector + normalized * i * motor.unitsPerBlock, "sonic_boom", 1);
		}
		WardenSound(a, "sonic_boom", 3f);
		if (a.specialPlayerTarget)
		{
			MinecraftDeathMessageContext.Record("sonic_boom", a.health.DisplayName);
			bool num2 = stats.DamageByType(10f, "sonic_boom", a.health.transform.position, livingNonPlayerSource: true);
			float num3 = ((motor.Simulation != null) ? motor.Simulation.attributes.knockbackResistance : inventory.KnockbackResistance);
			if (num2 && motor.Simulation != null)
			{
				motor.Simulation.velocity += new DVec((double)normalized.x * 2.5 * (double)(1f - num3), (double)normalized.y * 0.5 * (double)(1f - num3), (double)normalized.z * 2.5 * (double)(1f - num3));
			}
		}
		else
		{
			bool num4 = a.specialTarget.DamageByType(10f, a.health.transform.position, "sonic_boom", playerSource: false, a.health);
			float num3 = a.specialTarget.knockbackResistance;
			if (num4)
			{
				a.specialTarget.Push(new DVec((double)normalized.x * 2.5 * (double)(1f - num3), (double)normalized.y * 0.5 * (double)(1f - num3), (double)normalized.z * 2.5 * (double)(1f - num3)));
			}
		}
	}

	public void NotifyWardenVibration(int frequency, Vector3 position, bool player, bool sneaking = false, MinecraftNpcHealth source = null, bool projectile = false)
	{
		if (!active || manager == null || !manager.isMinecraftMode || manager.WorldPaused || frequency < 1 || frequency > 15 || (sneaking && (frequency == 1 || frequency == 2 || frequency == 3)))
		{
			return;
		}
		foreach (Actor actor in actors)
		{
			if (IsWarden(actor) && !(actor.health == null) && actor.health.IsAvailable && actor.wardenVibrationCooldown <= 0 && !(actor.WardenPose == "digging") && !(actor.WardenPose == "emerging") && ((!player && !(source != null)) || SpecialTargetValid(actor, player, source)))
			{
				Vector3 vector = actor.health.FeetPosition + Vector3.up * actor.Height * 0.85f * motor.unitsPerBlock;
				float num = Vector3.Distance(position, vector) / motor.unitsPerBlock;
				if (!(num > 16f) && !WardenVibrationOccluded(position, vector) && (actor.wardenVibration == null || (actor.wardenVibration.emitted == actor.age && !(actor.wardenVibration.distance <= num))))
				{
					actor.wardenVibration = new WardenVibration
					{
						position = position,
						entity = source,
						player = player,
						projectile = projectile,
						distance = num,
						emitted = actor.age,
						remaining = Mathf.FloorToInt(num)
					};
				}
			}
		}
	}

	private void TickWardenVibration(Actor a)
	{
		WardenVibration wardenVibration = a.wardenVibration;
		if (wardenVibration == null)
		{
			return;
		}
		if (wardenVibration.emitted == a.age - 1)
		{
			MinecraftVisualEffects.Vibration(wardenVibration.position, a.health.FeetPosition + Vector3.up * a.Height * 0.85f * motor.unitsPerBlock, Mathf.Max(1, wardenVibration.remaining));
		}
		if (wardenVibration.emitted >= a.age || wardenVibration.remaining-- > 0)
		{
			return;
		}
		a.wardenVibration = null;
		if (a.WardenPose == "digging" || a.WardenPose == "emerging")
		{
			return;
		}
		a.wardenVibrationCooldown = 40;
		a.WardenTendrilTicks = 10;
		WardenSound(a, "tendril_clicks", 5f);
		Vector3 position = wardenVibration.position;
		if (wardenVibration.projectile)
		{
			if (SpecialTargetValid(a, wardenVibration.player, wardenVibration.entity) && (SpecialTargetFeet(wardenVibration.player, wardenVibration.entity) - a.health.FeetPosition).sqrMagnitude < 900f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				if (a.wardenRecentProjectile > 0)
				{
					position = SpecialTargetFeet(wardenVibration.player, wardenVibration.entity);
				}
				AddWardenAnger(a, wardenVibration.player, wardenVibration.entity, (a.wardenRecentProjectile > 0) ? 35 : 10);
			}
			a.wardenRecentProjectile = 100;
		}
		else
		{
			AddWardenAnger(a, wardenVibration.player, wardenVibration.entity);
		}
		WardenSuspect wardenSuspect = TopWardenSuspect(a);
		if (a.WardenAnger < 80 && (wardenVibration.projectile || wardenSuspect == null || (wardenSuspect.player == wardenVibration.player && (wardenSuspect.player || wardenSuspect.entity == wardenVibration.entity))))
		{
			DisturbWarden(a, position);
		}
	}

	private bool WardenVibrationOccluded(Vector3 from, Vector3 to)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		from = MinecraftBlockWorld.CellOrigin(MinecraftBlockWorld.WorldCell(from)) + Vector3.one * unitsPerBlock * 0.5f;
		to = MinecraftBlockWorld.CellOrigin(MinecraftBlockWorld.WorldCell(to)) + Vector3.one * unitsPerBlock * 0.5f;
		if (WardenWoolRay(from + Vector3.right * unitsPerBlock * 1E-05f, to) && WardenWoolRay(from - Vector3.right * unitsPerBlock * 1E-05f, to) && WardenWoolRay(from + Vector3.up * unitsPerBlock * 1E-05f, to) && WardenWoolRay(from - Vector3.up * unitsPerBlock * 1E-05f, to) && WardenWoolRay(from + Vector3.forward * unitsPerBlock * 1E-05f, to))
		{
			return WardenWoolRay(from - Vector3.forward * unitsPerBlock * 1E-05f, to);
		}
		return false;
	}

	private bool WardenWoolRay(Vector3 from, Vector3 to)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 v = from / unitsPerBlock;
		Vector3 vector = (to - from) / unitsPerBlock;
		Vector3Int vector3Int = Vector3Int.FloorToInt(v);
		Vector3Int vector3Int2 = Vector3Int.FloorToInt(to / unitsPerBlock);
		int num = Math.Sign(vector.x);
		int num2 = Math.Sign(vector.y);
		int num3 = Math.Sign(vector.z);
		float num4 = ((num == 0) ? float.PositiveInfinity : (((float)((num > 0) ? (vector3Int.x + 1) : vector3Int.x) - v.x) / vector.x));
		float num5 = ((num2 == 0) ? float.PositiveInfinity : (((float)((num2 > 0) ? (vector3Int.y + 1) : vector3Int.y) - v.y) / vector.y));
		float num6 = ((num3 == 0) ? float.PositiveInfinity : (((float)((num3 > 0) ? (vector3Int.z + 1) : vector3Int.z) - v.z) / vector.z));
		for (int i = 0; i < 128; i++)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int);
			if (minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "occludes_vibration_signals"))
			{
				return true;
			}
			if (vector3Int == vector3Int2)
			{
				return false;
			}
			if (num4 <= num5 && num4 <= num6)
			{
				vector3Int.x += num;
				num4 += Mathf.Abs(1f / vector.x);
			}
			else if (num5 <= num6)
			{
				vector3Int.y += num2;
				num5 += Mathf.Abs(1f / vector.y);
			}
			else
			{
				vector3Int.z += num3;
				num6 += Mathf.Abs(1f / vector.z);
			}
		}
		return false;
	}

	private void TickEnderman(Actor a)
	{
		GetComponent<MinecraftVisualEffects>()?.Emit(a.health.FeetPosition + Vector3.up * UnityEngine.Random.Range(0f, a.Height) * motor.unitsPerBlock, "portal", 2);
		bool flag = HasSpecialTarget(a);
		if (a.endermanAngerTicks > 0 && (!flag || !a.specialPlayerTarget))
		{
			a.endermanAngerTicks--;
		}
		if (!flag || a.endermanAngerTicks == 0)
		{
			ClearSpecialTarget(a);
			a.EndermanCreepy = false;
			a.EndermanStaredAt = false;
			a.endermanTeleportTicks = 0;
		}
		bool flag2 = a.age == 1 || a.age % 2 == 0;
		bool flag3 = IsPlayerStaringAtEnderman(a);
		float num = Vector3.Distance(base.transform.position, a.health.FeetPosition) / motor.unitsPerBlock;
		if (!a.specialPlayerTarget)
		{
			if (flag3 && num <= 64f && SpecialPlayerValid)
			{
				if (a.endermanPendingStare == 0 && flag2 && UnityEngine.Random.Range(0, 5) == 0)
				{
					ClearSpecialTarget(a);
					a.endermanPendingStare = 3;
					a.EndermanStaredAt = true;
				}
				if (a.endermanPendingStare > 0 && flag2 && --a.endermanPendingStare == 0)
				{
					SelectSpecialTarget(a, player: true, null);
					a.endermanAngerTicks = UnityEngine.Random.Range(20, 40) * 20;
					a.EndermanCreepy = true;
					a.endermanTargetChanged = a.age;
					if (a.age - a.endermanStareSoundAt >= 400)
					{
						MinecraftAudio.PlayAt("entity.enderman.stare", a.health.FeetPosition, 2.5f);
						a.endermanStareSoundAt = a.age;
					}
				}
			}
			else
			{
				a.endermanPendingStare = 0;
				a.EndermanStaredAt = false;
			}
			if (a.endermanPendingStare > 0)
			{
				a.EndermanStaredAt = true;
			}
		}
		if (!HasSpecialTarget(a) && a.endermanPendingStare == 0 && flag2 && UnityEngine.Random.Range(0, 5) == 0)
		{
			MinecraftNpcHealth minecraftNpcHealth = null;
			float num2 = 4096f * motor.unitsPerBlock * motor.unitsPerBlock;
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (!(item == null) && !(item.EntityId != "minecraft:endermite") && item.IsAvailable)
				{
					float sqrMagnitude = (item.FeetPosition - a.health.FeetPosition).sqrMagnitude;
					if (sqrMagnitude < num2 && Visible(a, item.HitBounds.center))
					{
						num2 = sqrMagnitude;
						minecraftNpcHealth = item;
					}
				}
			}
			if (minecraftNpcHealth != null)
			{
				SelectSpecialTarget(a, player: false, minecraftNpcHealth);
				a.endermanAngerTicks = UnityEngine.Random.Range(20, 40) * 20;
				a.EndermanCreepy = true;
				a.endermanTargetChanged = a.age;
			}
		}
		Vector3 desired = Vector3.zero;
		float speed = 0.3f;
		Vector3? look = null;
		if (HasSpecialTarget(a))
		{
			Vector3 vector = SpecialTargetFeet(a.specialPlayerTarget, a.specialTarget);
			look = vector;
			speed = 0.45f;
			float num3 = Vector3.Distance(vector, a.health.FeetPosition) / motor.unitsPerBlock;
			bool num4 = a.specialPlayerTarget && flag3;
			if (num4)
			{
				a.endermanTeleportTicks = 0;
				if (flag2 && num3 < 4f)
				{
					TeleportEnderman(a);
				}
			}
			else if (a.specialPlayerTarget && flag2 && num3 > 16f && a.endermanTeleportTicks++ >= 15 && TeleportEnderman(a, vector))
			{
				a.endermanTeleportTicks = 0;
			}
			if (num4 && num3 <= 16f)
			{
				SetGoal(a, "stared_at");
			}
			else
			{
				SetGoal(a, "attack");
				desired = Direction(a, vector);
				if (a.attackCooldown == 0 && SpecialMeleeRange(a) && Visible(a, SpecialTargetEye(a.specialPlayerTarget, a.specialTarget)))
				{
					AttackSpecialTarget(a, 7f);
					a.attackCooldown = 20;
				}
			}
			if (!Visible(a, SpecialTargetEye(a.specialPlayerTarget, a.specialTarget)))
			{
				a.unseenTicks++;
			}
			else
			{
				a.unseenTicks = 0;
			}
			if (!a.specialPlayerTarget && (a.unseenTicks > 60 || num3 > 64f))
			{
				ClearSpecialTarget(a);
				a.EndermanCreepy = false;
			}
		}
		else if (a.endermanPendingStare > 0)
		{
			SetGoal(a, "staring");
			look = base.transform.position;
		}
		else
		{
			if (a.age % 2 == 0 && (a.wander - a.health.FeetPosition).sqrMagnitude <= 0.25f * motor.unitsPerBlock * motor.unitsPerBlock && UnityEngine.Random.Range(0, 60) == 0)
			{
				a.wander = RandomDestination(a, 10);
			}
			if ((a.wander - a.health.FeetPosition).sqrMagnitude > 0.25f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				SetGoal(a, "wander");
				desired = Direction(a, a.wander);
			}
			else
			{
				SetGoal(a, "idle");
			}
			if (!manager.isSpectator && num < 8f)
			{
				look = base.transform.position;
			}
		}
		MoveSpecialMob(a, desired, speed, look);
		if (a.FluidKind == "water")
		{
			DamageWetEnderman(a);
		}
		if (a.age % 2 == 0 && MinecraftCommandRules.GetBool("mob_griefing"))
		{
			if (a.EndermanCarriedBlock == null)
			{
				if (UnityEngine.Random.Range(0, 10) == 0)
				{
					TakeEndermanBlock(a);
				}
			}
			else if (UnityEngine.Random.Range(0, 1000) == 0)
			{
				PlaceEndermanBlock(a);
			}
		}
		if (a.age % 80 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, a.EndermanCreepy ? "scream" : "ambient");
		}
	}

	private bool IsPlayerStaringAtEnderman(Actor a)
	{
		if (!SpecialPlayerValid || inventory.GetSlot(39)?.id == "minecraft:carved_pumpkin")
		{
			return false;
		}
		Vector3 vector = base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock;
		Vector3 vector2 = a.health.FeetPosition + Vector3.up * 2.55f * motor.unitsPerBlock;
		Vector3 vector3 = vector2 - vector;
		float num = vector3.magnitude / motor.unitsPerBlock;
		if (num < 1E-05f)
		{
			return true;
		}
		MinecraftCamera minecraftCamera = ((manager.minecraftCamera != null) ? manager.minecraftCamera.GetComponent<MinecraftCamera>() : null);
		if (Vector3.Dot((Quaternion.Euler((minecraftCamera != null) ? minecraftCamera.xRotation : 0f, base.transform.eulerAngles.y, 0f) * Vector3.forward).normalized, vector3.normalized) > 1f - 0.025f / num)
		{
			return SpecialLineClear(vector, vector2, a.health);
		}
		return false;
	}

	private bool SpecialLineClear(Vector3 from, Vector3 to, MinecraftNpcHealth ignored = null)
	{
		Vector3 vector = to - from;
		int num;
		while ((num = Physics.RaycastNonAlloc(from, vector.normalized, sightHits, vector.magnitude, -1, QueryTriggerInteraction.Ignore)) == sightHits.Length)
		{
			Array.Resize(ref sightHits, sightHits.Length * 2);
		}
		for (int i = 0; i < num; i++)
		{
			Collider collider = sightHits[i].collider;
			if (!motor.IsSelf(collider) && !(collider.GetComponentInParent<MinecraftNpcHealth>() != null))
			{
				return false;
			}
		}
		return true;
	}

	private bool TeleportEnderman(Actor a, Vector3? towards = null)
	{
		if (a.health == null || !a.health.IsAvailable || a.health.IsMounted || motor.World == null)
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 candidate;
		if (towards.HasValue)
		{
			Vector3 normalized = (feetPosition + Vector3.up * a.Height * unitsPerBlock * 0.5f - towards.Value - Vector3.up * 0.85f * unitsPerBlock).normalized;
			candidate = feetPosition + (new Vector3((UnityEngine.Random.value - 0.5f) * 8f, UnityEngine.Random.Range(-8, 8), (UnityEngine.Random.value - 0.5f) * 8f) - normalized * 16f) * unitsPerBlock;
		}
		else
		{
			candidate = feetPosition + new Vector3((UnityEngine.Random.value - 0.5f) * 64f, UnityEngine.Random.Range(-32, 32), (UnityEngine.Random.value - 0.5f) * 64f) * unitsPerBlock;
		}
		return TryTeleportEnderman(a, candidate);
	}

	public bool TryTeleportEnderman(Actor a, Vector3 candidate)
	{
		if (a == null || !IsEnderman(a) || a.health == null || !a.health.IsAvailable || a.health.IsMounted || motor.World == null)
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		if (!EndermanSchoolColumn(candidate, out var floor, out var ceiling))
		{
			return false;
		}
		candidate.y = Mathf.Min(candidate.y, ceiling - a.definition.height * unitsPerBlock);
		if (candidate.y < floor - 0.003f)
		{
			return false;
		}
		DVec dVec = motor.ToBlocks(candidate);
		if (dVec.y <= -192.0)
		{
			return false;
		}
		DBox region = new DBox(new DVec(dVec.x - 0.001, -192.0, dVec.z - 0.001), new DVec(dVec.x + 0.001, dVec.y + 0.001, dVec.z + 0.001));
		shapes.Clear();
		motor.World.GetShapes(region, shapes);
		double num = double.NegativeInfinity;
		foreach (DBox shape in shapes)
		{
			if (shape.max.y <= dVec.y + 0.001 && shape.max.y > num && dVec.x > shape.min.x && dVec.x < shape.max.x && dVec.z > shape.min.z && dVec.z < shape.max.z)
			{
				num = shape.max.y;
			}
		}
		if (double.IsNegativeInfinity(num) || num * (double)unitsPerBlock < (double)(floor - 0.003f) || num * (double)unitsPerBlock + (double)(a.definition.height * unitsPerBlock) > (double)(ceiling + 0.001f))
		{
			return false;
		}
		candidate.y = (float)(num * (double)unitsPerBlock);
		DBox region2 = new DBox(motor.ToBlocks(candidate) + new DVec(-0.3, 1E-05, -0.3), motor.ToBlocks(candidate) + new DVec(0.3, 2.9, 0.3));
		shapes.Clear();
		motor.World.GetShapes(region2, shapes);
		foreach (DBox shape2 in shapes)
		{
			if (region2.Intersects(shape2))
			{
				return false;
			}
		}
		Bounds bounds = new Bounds(candidate + Vector3.up * a.Height * unitsPerBlock / 2f, new Vector3(0.6f, a.Height, 0.6f) * unitsPerBlock);
		if (SampleMobFluid(bounds).kind != null)
		{
			return false;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		MinecraftFluids component2 = GetComponent<MinecraftFluids>();
		Vector3Int cell = MinecraftBlockWorld.WorldCell(candidate - Vector3.up * 0.001f);
		MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(cell);
		if ((minecraftPlacedBlock != null && EndermanForbiddenTeleportBlock(minecraftPlacedBlock.blockId)) || (component2 != null && component2.At(cell).kind == "minecraft:water"))
		{
			return false;
		}
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(bounds.min);
		Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(bounds.max - Vector3.one * 0.001f);
		for (int i = vector3Int.x; i <= vector3Int2.x; i++)
		{
			for (int j = vector3Int.y; j <= vector3Int2.y; j++)
			{
				for (int k = vector3Int.z; k <= vector3Int2.z; k++)
				{
					MinecraftPlacedBlock minecraftPlacedBlock2 = component.BlockAt(new Vector3Int(i, j, k));
					if (minecraftPlacedBlock2 != null && EndermanForbiddenTeleportBlock(minecraftPlacedBlock2.blockId))
					{
						return false;
					}
				}
			}
		}
		if (bounds.Intersects(PlayerBounds()))
		{
			return false;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != a.health && item != null && item.IsAvailable && bounds.Intersects(item.BodyBounds))
			{
				return false;
			}
		}
		Vector3 feetPosition = a.health.FeetPosition;
		a.health.TeleportFeet(candidate);
		a.motionReady = false;
		a.vertical = (a.vx = (a.vz = (a.fallDistance = 0f)));
		a.grounded = true;
		a.FluidKind = null;
		a.FluidDepth = 0f;
		a.pathAge = 0;
		a.corners = null;
		a.wander = candidate;
		ResetInterpolation(a);
		MinecraftAudio.PlayAt("entity.enderman.teleport", feetPosition);
		MinecraftAudio.PlayAt("entity.enderman.teleport", candidate);
		MinecraftVisualEffects component3 = GetComponent<MinecraftVisualEffects>();
		for (int l = 0; l < 16; l++)
		{
			component3?.Emit(Vector3.Lerp(feetPosition, candidate, (float)l / 15f) + Vector3.up * UnityEngine.Random.Range(0f, a.Height) * unitsPerBlock, "portal", 2);
		}
		MinecraftSculk.Emit(10, feetPosition, player: false, sneaking: false, a.health);
		return true;
	}

	private bool EndermanSchoolColumn(Vector3 candidate, out float floor, out float ceiling)
	{
		if (!endermanSchoolBoundsCaptured)
		{
			endermanSchoolBoundsCaptured = true;
			MeshCollider[] array = UnityEngine.Object.FindObjectsOfType<MeshCollider>(includeInactive: true);
			foreach (MeshCollider meshCollider in array)
			{
				string text = meshCollider.name.ToLowerInvariant();
				if ((text != "floor" && text != "ceiling") || meshCollider.isTrigger || meshCollider.sharedMesh == null || meshCollider.sharedMesh.vertexCount != 4 || meshCollider.GetComponentInParent<MinecraftPlacedBlock>() != null)
				{
					continue;
				}
				Vector3[] vertices = meshCollider.sharedMesh.vertices;
				Bounds item = new Bounds(meshCollider.transform.TransformPoint(vertices[0]), Vector3.zero);
				for (int j = 1; j < vertices.Length; j++)
				{
					item.Encapsulate(meshCollider.transform.TransformPoint(vertices[j]));
				}
				if (!(item.size.y > 0.01f) && !(item.size.x < 0.01f) && !(item.size.z < 0.01f))
				{
					if (text == "floor")
					{
						endermanSchoolFloors.Add(item);
					}
					else
					{
						endermanSchoolCeilings.Add(item);
					}
				}
			}
		}
		floor = float.NegativeInfinity;
		ceiling = float.PositiveInfinity;
		float num = 0.3f * motor.unitsPerBlock;
		Vector2[] endermanInteriorSamples = EndermanInteriorSamples;
		for (int i = 0; i < endermanInteriorSamples.Length; i++)
		{
			Vector2 vector = endermanInteriorSamples[i];
			Vector3 vector2 = candidate + new Vector3((vector.x - 0.5f) * 2f * num, 0f, (vector.y - 0.5f) * 2f * num);
			float num2 = float.NegativeInfinity;
			float num3 = float.PositiveInfinity;
			foreach (Bounds endermanSchoolFloor in endermanSchoolFloors)
			{
				if (vector2.x >= endermanSchoolFloor.min.x - 0.001f && vector2.x <= endermanSchoolFloor.max.x + 0.001f && vector2.z >= endermanSchoolFloor.min.z - 0.001f && vector2.z <= endermanSchoolFloor.max.z + 0.001f)
				{
					num2 = Mathf.Max(num2, endermanSchoolFloor.center.y);
				}
			}
			if (float.IsNegativeInfinity(num2))
			{
				return false;
			}
			foreach (Bounds endermanSchoolCeiling in endermanSchoolCeilings)
			{
				if (endermanSchoolCeiling.center.y > num2 && vector2.x >= endermanSchoolCeiling.min.x - 0.001f && vector2.x <= endermanSchoolCeiling.max.x + 0.001f && vector2.z >= endermanSchoolCeiling.min.z - 0.001f && vector2.z <= endermanSchoolCeiling.max.z + 0.001f)
				{
					num3 = Mathf.Min(num3, endermanSchoolCeiling.center.y);
				}
			}
			if (float.IsPositiveInfinity(num3))
			{
				return false;
			}
			floor = Mathf.Max(floor, num2);
			ceiling = Mathf.Min(ceiling, num3);
		}
		return ceiling - floor >= 2.9f * motor.unitsPerBlock;
	}

	private static bool EndermanForbiddenTeleportBlock(string id)
	{
		if (MinecraftBlockCatalog.HasTag(id, "enderman_does_not_teleport_to"))
		{
			return true;
		}
		switch (id)
		{
		case "minecraft:bedrock":
		case "minecraft:fire":
		case "minecraft:soul_fire":
		case "minecraft:lava_cauldron":
		case "minecraft:campfire":
		case "minecraft:soul_campfire":
		case "minecraft:cactus":
		case "minecraft:magma_block":
		case "minecraft:sweet_berry_bush":
		case "minecraft:wither_rose":
		case "minecraft:pointed_dripstone":
		case "minecraft:powder_snow":
			return true;
		default:
			return false;
		}
	}

	public void TriggerEndermanRainDamage(MinecraftNpcHealth entity)
	{
		Actor actor = SpecialActor(entity);
		if (actor != null && IsEnderman(actor) && actor.endermanRainTick != actor.age)
		{
			actor.endermanRainTick = actor.age;
			DamageWetEnderman(actor);
		}
	}

	private void DamageWetEnderman(Actor a)
	{
		if (!a.health.DamageByType(1f, null, "drown", playerSource: false) && UnityEngine.Random.Range(0, 10) != 0)
		{
			TeleportEnderman(a);
		}
	}

	private void TakeEndermanBlock(Actor a)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = a.health.FeetPosition / unitsPerBlock;
		Vector3Int vector3Int = new Vector3Int(Mathf.FloorToInt(vector.x - 2f + UnityEngine.Random.value * 4f), Mathf.FloorToInt(vector.y + UnityEngine.Random.value * 3f), Mathf.FloorToInt(vector.z - 2f + UnityEngine.Random.value * 4f));
		MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int);
		if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "enderman_holdable"))
		{
			return;
		}
		Vector3 vector2 = new Vector3(Mathf.Floor(vector.x) + 0.5f, (float)vector3Int.y + 0.5f, Mathf.Floor(vector.z) + 0.5f) * unitsPerBlock;
		Vector3 vector3 = (Vector3)vector3Int * unitsPerBlock + Vector3.one * 0.5f * unitsPerBlock;
		Vector3 vector4 = vector3 - vector2;
		int num;
		while ((num = Physics.RaycastNonAlloc(vector2, vector4.normalized, sightHits, vector4.magnitude + 0.001f, -1, QueryTriggerInteraction.Collide)) == sightHits.Length)
		{
			Array.Resize(ref sightHits, sightHits.Length * 2);
		}
		float num2 = float.PositiveInfinity;
		Collider collider = null;
		for (int i = 0; i < num; i++)
		{
			Collider collider2 = sightHits[i].collider;
			if (!motor.IsSelf(collider2) && !(collider2.GetComponentInParent<MinecraftNpcHealth>() != null) && sightHits[i].distance < num2)
			{
				num2 = sightHits[i].distance;
				collider = collider2;
			}
		}
		if (!(collider != null) || !(collider.GetComponentInParent<MinecraftPlacedBlock>() != minecraftPlacedBlock))
		{
			string blockId = minecraftPlacedBlock.blockId;
			if (component.RemoveForPriming(minecraftPlacedBlock, dropContents: false))
			{
				a.EndermanCarriedBlock = blockId;
				a.EndermanCarriedState = MinecraftBlockCatalog.State(blockId);
				MinecraftSculk.Emit(12, vector3, player: false, sneaking: false, a.health);
			}
		}
	}

	private void PlaceEndermanBlock(Actor a)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = a.health.FeetPosition / unitsPerBlock;
		Vector3Int vector3Int = new Vector3Int(Mathf.FloorToInt(vector.x - 1f + UnityEngine.Random.value * 2f), Mathf.FloorToInt(vector.y + UnityEngine.Random.value * 2f), Mathf.FloorToInt(vector.z - 1f + UnityEngine.Random.value * 2f));
		if (component.BlockAt(vector3Int) != null)
		{
			return;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int + Vector3Int.down);
		if (minecraftPlacedBlock != null && (minecraftPlacedBlock.blockId == "minecraft:bedrock" || !EndermanFullCube(minecraftPlacedBlock)))
		{
			return;
		}
		if (minecraftPlacedBlock == null)
		{
			Vector3 vector2 = MinecraftBlockWorld.CellOrigin(vector3Int);
			Vector2[] endermanSupportSamples = EndermanSupportSamples;
			for (int i = 0; i < endermanSupportSamples.Length; i++)
			{
				Vector2 vector3 = endermanSupportSamples[i];
				Vector3 p = vector2 + new Vector3(vector3.x, 0.002f, vector3.y) * unitsPerBlock;
				DBox region = new DBox(motor.ToBlocks(p) + new DVec(-0.001, -0.005, -0.001), motor.ToBlocks(p) + new DVec(0.001, 0.0, 0.001));
				shapes.Clear();
				motor.World.GetShapes(region, shapes);
				bool flag = false;
				foreach (DBox shape in shapes)
				{
					if (region.Intersects(shape))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return;
				}
			}
		}
		Bounds bounds = new Bounds(MinecraftBlockWorld.CellOrigin(vector3Int) + Vector3.one * unitsPerBlock * 0.5f, Vector3.one * unitsPerBlock);
		if (bounds.Intersects(PlayerBounds()))
		{
			return;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item != a.health && item.IsAvailable && bounds.Intersects(item.BodyBounds))
			{
				return;
			}
		}
		List<Bounds> collisionBoxes = MinecraftBlockCatalog.GetCollisionBoxes(a.EndermanCarriedBlock, a.EndermanCarriedState);
		if (component.CanPlace(vector3Int, collisionBoxes, ignoreEntities: true) && component.PlaceFromFalling(vector3Int, a.EndermanCarriedBlock, a.EndermanCarriedState))
		{
			a.EndermanCarriedBlock = null;
			a.EndermanCarriedState = null;
			MinecraftSculk.Emit(13, bounds.center, player: false, sneaking: false, a.health);
		}
	}

	private static bool EndermanFullCube(MinecraftPlacedBlock block)
	{
		foreach (Bounds collisionBox in MinecraftBlockCatalog.GetCollisionBoxes(block.blockId, block.state))
		{
			if (collisionBox.min.x <= 0f && collisionBox.min.y <= 0f && collisionBox.min.z <= 0f && collisionBox.max.x >= 1f && collisionBox.max.y >= 1f && collisionBox.max.z >= 1f)
			{
				return true;
			}
		}
		return false;
	}

	private void MoveSpecialMob(Actor a, Vector3 desired, float speed, Vector3? look)
	{
		desired.y = 0f;
		if (desired.sqrMagnitude > 1f)
		{
			desired.Normalize();
		}
		if (a.health.PhysicsOwnsMotion)
		{
			desired = Vector3.zero;
			a.vertical = (a.vx = (a.vz = 0f));
		}
		speed *= Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1));
		Vector3 vector = Move(a, desired, speed);
		Vector3 forward = desired;
		if (look.HasValue && ((double)desired.sqrMagnitude < 1E-08 || HasSpecialTarget(a)))
		{
			forward = look.Value - a.health.FeetPosition;
		}
		forward.y = 0f;
		if ((double)forward.sqrMagnitude > 1E-08)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(forward), IsWarden(a) ? 45 : 90);
		}
		a.body.rotation = Quaternion.identity;
		Vector3 vector2 = (look.HasValue ? (look.Value - a.health.FeetPosition) : Vector3.zero);
		float target = (look.HasValue ? Mathf.Clamp(Mathf.DeltaAngle(a.health.transform.eulerAngles.y, Mathf.Atan2(vector2.x, vector2.z) * 57.29578f), -75f, 75f) : 0f);
		a.headYaw = Mathf.MoveTowardsAngle(a.headYaw, target, 30f);
		Vector3 vector3 = (HasSpecialTarget(a) ? SpecialTargetEye(a.specialPlayerTarget, a.specialTarget) : ((look.HasValue && look.Value == base.transform.position) ? (base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock) : (look ?? a.health.FeetPosition))) - (a.health.FeetPosition + Vector3.up * (IsEnderman(a) ? 2.55f : (a.Height * 0.85f)) * motor.unitsPerBlock);
		float value = (look.HasValue ? ((0f - Mathf.Atan2(vector3.y, new Vector2(vector3.x, vector3.z).magnitude)) * 57.29578f) : 0f);
		a.specialHeadPitch = Mathf.MoveTowardsAngle(a.specialHeadPitch, Mathf.Clamp(value, -90f, 90f), 30f);
		if (!a.grounded || a.FluidKind != null)
		{
			return;
		}
		a.stepDistance += new Vector2(vector.x, vector.z).magnitude / motor.unitsPerBlock * 0.6f;
		float num = (IsWarden(a) ? 0.55f : 1f);
		if (!(a.stepDistance >= num))
		{
			return;
		}
		a.stepDistance %= num;
		if (IsWarden(a))
		{
			WardenSound(a, "step", 10f);
			return;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(a.health.FeetPosition - Vector3.up * 0.001f));
		if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "dampens_vibrations"))
		{
			MinecraftSculk.Emit(1, a.health.FeetPosition, player: false, sneaking: false, a.health);
		}
	}

	private void DropWardenEndermanLoot(Actor a)
	{
		if (IsWarden(a))
		{
			Drop(a, "sculk_catalyst", 1);
		}
		else
		{
			if (!IsEnderman(a))
			{
				return;
			}
			int num = (a.health.RecentlyHitByPlayer ? inventory.Held.GetEnchantment("looting") : 0);
			Drop(a, "ender_pearl", UnityEngine.Random.Range(0, 2) + Mathf.FloorToInt(UnityEngine.Random.value * (float)num + 0.5f));
			if (a.EndermanCarriedBlock == null)
			{
				return;
			}
			MinecraftItemStack minecraftItemStack = new MinecraftItemStack("diamond_axe");
			minecraftItemStack.enchantments["minecraft:silk_touch"] = 1;
			foreach (MinecraftItemStack drop in MinecraftBlockLoot.GetDrops(a.EndermanCarriedBlock, minecraftItemStack, a.EndermanCarriedState))
			{
				if (!drop.IsEmpty)
				{
					MinecraftDroppedItem.SpawnAt(inventory, drop, a.health.FeetPosition + Vector3.up * motor.unitsPerBlock * 0.5f);
				}
			}
			a.EndermanCarriedBlock = null;
			a.EndermanCarriedState = null;
		}
	}

	public static bool IsAmphibian(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:dolphin";
		case "minecraft:axolotl":
		case "minecraft:frog":
		case "minecraft:tadpole":
		case "minecraft:turtle":
			return true;
		}
	}

	private static bool IsBucketAnimal(string id)
	{
		if (!IsFish(id) && !(id == "minecraft:axolotl"))
		{
			return id == "minecraft:tadpole";
		}
		return true;
	}

	private bool TryAgeLock(Actor a, int slot)
	{
		string id = a.definition.id;
		if ((!a.IsBaby && id != "minecraft:tadpole") || a.zombieBaby || id == "minecraft:piglin" || id == "minecraft:villager" || UndeadHorse(id) || a.ageLockParticleTicks > 0 || inventory.GetSlot(slot).id != "minecraft:golden_dandelion")
		{
			return false;
		}
		a.ageLocked = !a.ageLocked;
		if (id == "minecraft:tadpole")
		{
			a.tadpoleAge = 0;
		}
		else
		{
			a.growingAge = ((id == "minecraft:sniffer") ? (-48000) : (-24000));
		}
		a.ageLockParticleTicks = 40;
		if (a.ageLocked)
		{
			a.health.PersistenceRequired = true;
		}
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		MinecraftAudio.PlayAt("item.golden_dandelion." + (a.ageLocked ? "use" : "unuse"), a.health.FeetPosition);
		return true;
	}

	private void TickAgeLockParticles(Actor a)
	{
		if (a.ageLockParticleTicks > 0)
		{
			if (a.ageLockParticleTicks % 2 == 0)
			{
				Bounds bodyBounds = a.health.BodyBounds;
				float x = bodyBounds.size.x;
				float y = bodyBounds.size.y;
				Vector3 position = a.health.FeetPosition + new Vector3(UnityEngine.Random.Range(0f - x, x), y + UnityEngine.Random.Range(-0.2f, 0.2f) * y + (a.ageLocked ? (0.2f * motor.unitsPerBlock) : 0f), UnityEngine.Random.Range(0f - x, x));
				MinecraftVisualEffects.SourceParticle(a.ageLocked ? "pause_mob_growth" : "reset_mob_growth", position, Vector3.zero);
			}
			a.ageLockParticleTicks--;
		}
	}

	private static bool AmphibianFood(string id, string food)
	{
		switch (id)
		{
		case "minecraft:dolphin":
			switch (food)
			{
			default:
				return food == "minecraft:pufferfish";
			case "minecraft:cod":
			case "minecraft:salmon":
			case "minecraft:tropical_fish":
				return true;
			}
		default:
			return false;
		case "minecraft:turtle":
			return food == "minecraft:seagrass";
		case "minecraft:frog":
		case "minecraft:tadpole":
			return food == "minecraft:slime_ball";
		case "minecraft:axolotl":
			return food == "minecraft:tropical_fish_bucket";
		}
	}

	private void InitializeAmphibian(Actor a, bool initialize)
	{
		if (IsAmphibian(a.definition.id))
		{
			a.health.aquatic = a.definition.id != "minecraft:frog";
			a.amphibianMoisture = ((a.definition.id == "minecraft:axolotl") ? 6000 : 2400);
			a.turtleHome = a.health.FeetPosition;
			if (initialize && a.definition.id == "minecraft:axolotl")
			{
				a.amphibianVariant = UnityEngine.Random.Range(0, 4);
			}
			if (initialize && a.definition.id == "minecraft:dolphin" && UnityEngine.Random.value < 0.1f)
			{
				SetBaby(a, baby: true);
			}
		}
	}

	public void SetAmphibianData(Actor a, int? variant = null, int? tadpoleAge = null, bool? ageLocked = null, bool? pregnant = null)
	{
		if (a != null && IsAmphibian(a.definition.id))
		{
			if (variant.HasValue)
			{
				a.amphibianVariant = variant.Value;
			}
			if (tadpoleAge.HasValue)
			{
				a.tadpoleAge = tadpoleAge.Value;
			}
			if (ageLocked.HasValue)
			{
				a.ageLocked = ageLocked.Value;
			}
			if (pregnant.HasValue)
			{
				a.pregnant = pregnant.Value;
			}
		}
	}

	private bool TryUseAmphibian(Actor a, int slot)
	{
		if (!IsAmphibian(a.definition.id))
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (a.definition.id == "minecraft:tadpole" && slot2.id == "minecraft:golden_dandelion")
		{
			return TryAgeLock(a, slot);
		}
		if (!AmphibianFood(a.definition.id, slot2.id))
		{
			return false;
		}
		bool flag = false;
		if (a.definition.id == "minecraft:tadpole" && !a.ageLocked)
		{
			a.tadpoleAge += (int)((float)(Math.Max(0, 24000 - a.tadpoleAge) / 20) * 0.1f) * 20;
			flag = true;
		}
		else if (a.IsBaby)
		{
			FeedBabyAge(a, (int)((float)(-a.growingAge / 20) * 0.1f));
			flag = true;
		}
		else if (a.definition.id == "minecraft:dolphin")
		{
			a.dolphinPlayTime = 600;
			flag = true;
			Sound(a, "eat");
		}
		else if (!a.pregnant && a.growingAge == 0 && a.animalLoveTicks <= 0)
		{
			BeginAnimalLove(a);
			flag = true;
		}
		if (flag)
		{
			bool flag2 = slot2.id == "minecraft:tropical_fish_bucket";
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
				if (flag2)
				{
					if (inventory.GetSlot(slot).IsEmpty)
					{
						inventory.SetSlot(slot, new MinecraftItemStack("water_bucket"));
					}
					else
					{
						inventory.Add(new MinecraftItemStack("water_bucket"));
					}
				}
			}
			MinecraftVisualEffects.SourceParticle("happy_villager", a.health.HitBounds.center, Vector3.zero);
			motor.TriggerSwing();
		}
		return true;
	}

	private void AmphibianDamaged(Actor a, MinecraftNpcHealth attacker, bool player, float damage)
	{
		string id = a.definition.id;
		if (id == "minecraft:axolotl" && a.FluidKind == "water" && a.playDeadTicks == 0 && a.health.Health > 0f && UnityEngine.Random.Range(0, 3) == 0 && ((float)UnityEngine.Random.Range(0, 3) < damage || a.health.Health < a.health.MaxHealth * 0.5f) && (attacker != null || player))
		{
			a.playDeadTicks = 200;
			a.health.GiveEffect("regeneration", 200, 0);
			a.waterEnemy = null;
		}
		if (!(id == "minecraft:dolphin") || a.IsBaby || !(attacker != null || player))
		{
			return;
		}
		foreach (Actor actor in actors)
		{
			if (actor.definition.id == id && !actor.IsBaby && (actor.health.FeetPosition - a.health.FeetPosition).sqrMagnitude < 256f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				actor.waterEnemy = attacker;
				actor.waterEnemyPlayer = player;
				actor.huntPause = 400;
			}
		}
	}

	private bool TickAmphibian(Actor a)
	{
		if (!IsAmphibian(a.definition.id))
		{
			return false;
		}
		string id = a.definition.id;
		float unitsPerBlock = motor.unitsPerBlock;
		bool flag = SampleMobFluid(a.health.BodyBounds).kind == "water";
		a.FluidKind = (flag ? "water" : null);
		a.FluidDepth = (flag ? a.Height : 0f);
		if (a.huntPause > 0)
		{
			a.huntPause--;
		}
		if (id == "minecraft:tadpole")
		{
			if (!a.ageLocked && ++a.tadpoleAge >= 24000)
			{
				Actor actor = ConvertSimpleMob(a, "minecraft:frog", cured: false);
				if (actor != null)
				{
					actor.health.PersistenceRequired = true;
					MinecraftAudio.PlayAt("entity.tadpole.grow_up", actor.health.FeetPosition);
				}
				return true;
			}
			if (flag)
			{
				a.waterAir = 300;
			}
			else if (--a.waterAir <= -20)
			{
				a.waterAir = 0;
				a.health.DamageByType(2f, null, "minecraft:drown");
			}
		}
		if (id == "minecraft:axolotl")
		{
			if (flag)
			{
				a.amphibianMoisture = 6000;
			}
			else if (--a.amphibianMoisture <= -20)
			{
				a.amphibianMoisture = 0;
				a.health.DamageByType(2f, null, "minecraft:dry_out");
			}
			if (a.playDeadTicks > 0)
			{
				a.playDeadTicks--;
				a.Goal = "play_dead";
				a.vx *= 0.9f;
				a.vz *= 0.9f;
				a.vertical = a.vertical * 0.9f - 0.005f;
				SwimMove(a);
				return true;
			}
		}
		if (id == "minecraft:dolphin")
		{
			if (flag)
			{
				a.amphibianMoisture = 2400;
			}
			else if (--a.amphibianMoisture <= 0)
			{
				a.health.DamageByType(1f, null, "minecraft:dry_out");
			}
			if (WaterAt(a.health.FeetPosition + Vector3.up * SimpleMobEyeHeight(a) * unitsPerBlock))
			{
				if (--a.amphibianAir <= -20)
				{
					a.amphibianAir = 0;
					a.health.DamageByType(2f, null, "minecraft:drown");
				}
			}
			else
			{
				a.amphibianAir = 4800;
			}
		}
		if (id == "minecraft:turtle")
		{
			if (a.turtleWasBaby && !a.IsBaby && MinecraftCommandRules.GetBool("mob_drops"))
			{
				Drop(a, "turtle_scute", 1);
			}
			a.turtleWasBaby = a.IsBaby;
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return true;
		}
		if (id == "minecraft:frog")
		{
			TickFrog(a, flag);
			return true;
		}
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 destination = (flag ? SwimDestination(a) : a.wander);
		float speed = ((!(id == "minecraft:axolotl")) ? 1f : (flag ? 0.5f : 0.15f));
		a.Goal = (flag ? "swim" : "wander");
		Vector3 desired;
		if (!flag)
		{
			desired = a.wander - feetPosition;
			if (desired.sqrMagnitude < 0.25f * unitsPerBlock * unitsPerBlock && a.age % 40 == 0)
			{
				desired = (a.wander = FindNearbyWater(a, 8) ?? RandomDestination(a, 5));
				destination = desired;
			}
		}
		if (a.animalLoveTicks > 0 && AnimalBreedGoal(a, out desired) && a.animalPartner != null)
		{
			destination = a.animalPartner.health.FeetPosition;
			speed = ((id == "minecraft:axolotl") ? 0.2f : 1f);
		}
		else if (!manager.isSpectator && HoldsAmphibianFood(a) && (base.transform.position - feetPosition).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock)
		{
			destination = base.transform.position;
			speed = ((id == "minecraft:axolotl") ? 0.5f : 1.1f);
			a.Goal = "tempt";
			if ((destination - feetPosition).sqrMagnitude < 6.25f * unitsPerBlock * unitsPerBlock)
			{
				destination = feetPosition;
			}
		}
		else if (id == "minecraft:axolotl" && flag)
		{
			AxolotlHunt(a, ref destination, ref speed);
		}
		else if (id == "minecraft:dolphin")
		{
			DolphinGoals(a, flag, ref destination, ref speed);
		}
		if (id == "minecraft:turtle" && a.pregnant)
		{
			TurtleLay(a, ref destination);
		}
		Vector3 direction = destination - feetPosition;
		if (flag)
		{
			AquaticFace(a, direction, 90f);
			direction = ((direction.sqrMagnitude > 0.01f) ? direction.normalized : Vector3.zero);
			float num = a.definition.speed * speed;
			a.swimSpeed = ((id == "minecraft:turtle") ? Mathf.Lerp(a.swimSpeed, num, 0.125f) : num);
			float num2 = id switch
			{
				"minecraft:tadpole" => 0.01f * Mathf.Min(1f, num), 
				"minecraft:dolphin" => 0.02f * a.swimSpeed * Mathf.Min(1f, num), 
				"minecraft:axolotl" => 0.1f * a.swimSpeed * Mathf.Min(1f, num), 
				_ => 0.1f * a.swimSpeed, 
			};
			a.vx += direction.x * num2;
			a.vertical += direction.y * num2;
			a.vz += direction.z * num2;
			if (id == "minecraft:turtle")
			{
				a.vertical += 0.005f;
			}
			SwimMove(a);
			a.vx *= 0.9f;
			a.vertical *= 0.9f;
			a.vz *= 0.9f;
			if (direction.sqrMagnitude == 0f)
			{
				a.vertical -= 0.005f;
			}
		}
		else
		{
			if ((id == "minecraft:tadpole" || id == "minecraft:dolphin") && a.grounded)
			{
				a.vertical = ((id == "minecraft:dolphin") ? 0.5f : 0.4f);
				a.vx += UnityEngine.Random.Range(-0.2f, 0.2f);
				a.vz += UnityEngine.Random.Range(-0.2f, 0.2f);
				a.grounded = false;
				Sound(a, "flop");
			}
			direction = Direction(a, destination);
			AquaticFace(a, direction, 90f);
			float num3 = a.definition.speed * speed;
			float num4;
			switch (id)
			{
			default:
				num4 = 1f;
				break;
			case "minecraft:dolphin":
			case "minecraft:tadpole":
				num4 = 0.1f;
				break;
			case "minecraft:axolotl":
				num4 = 0.5f;
				break;
			}
			float num5 = num3 * num4;
			if (id == "minecraft:turtle")
			{
				a.swimSpeed = Mathf.Lerp(a.grounded ? Mathf.Max(a.swimSpeed / 2f, 0.06f) : a.swimSpeed, num5, 0.125f);
				num5 = a.swimSpeed;
			}
			Move(a, direction, num5);
		}
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, (!(id == "minecraft:axolotl")) ? "ambient" : (flag ? "idle_water" : "idle_air"));
		}
		return true;
	}

	private bool HoldsAmphibianFood(Actor a)
	{
		if (!AmphibianFood(a.definition.id, inventory.Held.id))
		{
			return AmphibianFood(a.definition.id, inventory.Offhand.id);
		}
		return true;
	}

	private bool DropAmphibianLoot(Actor a)
	{
		if (!IsAmphibian(a.definition.id) && !IsNautilus(a.definition.id))
		{
			return false;
		}
		if (a.definition.id == "minecraft:dolphin")
		{
			Drop(a, a.health.IsBurning ? "cooked_cod" : "cod", UnityEngine.Random.Range(0, 2));
		}
		else if (a.definition.id == "minecraft:turtle")
		{
			Drop(a, "seagrass", UnityEngine.Random.Range(0, 3));
		}
		return true;
	}

	private Vector3? FindNearbyWater(Actor a, int radius)
	{
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		MinecraftFluids component = GetComponent<MinecraftFluids>();
		for (int i = 1; i <= radius; i++)
		{
			for (int j = -2; j <= 2; j++)
			{
				for (int k = -i; k <= i; k++)
				{
					for (int l = -i; l <= i; l++)
					{
						if (Math.Abs(k) == i || Math.Abs(l) == i)
						{
							Vector3Int cell = vector3Int + new Vector3Int(k, j, l);
							if (component.At(cell).kind == "minecraft:water")
							{
								return MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock;
							}
						}
					}
				}
			}
		}
		return null;
	}

	private void AxolotlHunt(Actor a, ref Vector3 destination, ref float speed)
	{
		float scale = motor.unitsPerBlock;
		if (a.waterEnemy != null && (!a.waterEnemy.IsAvailable || !WaterAt(a.waterEnemy.HitBounds.center)))
		{
			a.waterEnemy = null;
		}
		if (a.waterEnemy == null && a.age % 10 == 0)
		{
			a.waterEnemy = (from n in MinecraftNpcHealth.All
				where n != null && n != a.health && n.IsAvailable && (IsGuardian(n.EntityId) || n.EntityId == "minecraft:drowned" || (a.huntPause == 0 && (IsFish(n.EntityId) || IsSquid(n.EntityId) || n.EntityId == "minecraft:tadpole"))) && WaterAt(n.HitBounds.center) && (n.FeetPosition - a.health.FeetPosition).sqrMagnitude < 64f * scale * scale && Visible(a, n.HitBounds.center)
				orderby (n.FeetPosition - a.health.FeetPosition).sqrMagnitude
				select n).FirstOrDefault();
		}
		if (a.waterEnemy == null)
		{
			return;
		}
		destination = a.waterEnemy.FeetPosition;
		speed = 0.6f;
		a.Goal = "axolotl_hunt";
		if (a.attackCooldown == 0 && (destination - a.health.FeetPosition).sqrMagnitude < 2.25f * scale * scale && Visible(a, a.waterEnemy.HitBounds.center))
		{
			a.attackCooldown = 20;
			a.waterEnemy.DamageByType(2f, a.health.FeetPosition, "minecraft:mob_attack", playerSource: false, a.health);
			Sound(a, "attack");
			if (a.waterEnemy.IsDead)
			{
				a.huntPause = 2400;
				a.waterEnemy = null;
			}
		}
	}

	private void DolphinGoals(Actor a, bool wet, ref Vector3 destination, ref float speed)
	{
		float scale = motor.unitsPerBlock;
		if (a.waterEnemy != null && !a.waterEnemy.IsAvailable)
		{
			a.waterEnemy = null;
		}
		if (a.huntPause == 0 || manager.isCreative || manager.isSpectator || stats.IsDead)
		{
			a.waterEnemyPlayer = false;
		}
		if (a.waterEnemyPlayer || a.waterEnemy != null)
		{
			destination = (a.waterEnemyPlayer ? base.transform.position : a.waterEnemy.FeetPosition);
			speed = 1.2f;
			a.Goal = "dolphin_retaliate";
			if (a.attackCooldown == 0 && (destination - a.health.FeetPosition).sqrMagnitude < 4f * scale * scale && Visible(a, destination + Vector3.up * 0.3f * scale))
			{
				a.attackCooldown = 20;
				if (a.waterEnemyPlayer)
				{
					combat.ReceiveNpcAttack(a.health, 3f);
				}
				else
				{
					a.waterEnemy.DamageByType(3f, a.health.FeetPosition, "minecraft:mob_attack", playerSource: false, a.health);
				}
				Sound(a, "attack");
			}
		}
		else
		{
			if (!wet)
			{
				return;
			}
			if (a.amphibianAir < 140)
			{
				a.Goal = "breathe";
				Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
				MinecraftFluids component = GetComponent<MinecraftFluids>();
				for (int i = 0; i < 8; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						for (int k = -1; k <= 1; k++)
						{
							Vector3Int cell = vector3Int + new Vector3Int(j, i, k);
							if (component.At(cell).kind == null)
							{
								destination = MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * scale;
								return;
							}
						}
					}
				}
			}
			if (!manager.isSpectator && !stats.IsDead && WaterAt(base.transform.position) && (base.transform.position - a.health.FeetPosition).sqrMagnitude < 100f * scale * scale)
			{
				destination = base.transform.position;
				speed = 4f;
				a.Goal = "swim_with_player";
				if (a.age % 20 == 0)
				{
					GetComponent<MinecraftPlayerEffects>().Give("dolphins_grace", 100, 0);
				}
				if ((destination - a.health.FeetPosition).sqrMagnitude < 6.25f * scale * scale)
				{
					destination = a.health.FeetPosition;
				}
				return;
			}
			Actor actor = actors.FirstOrDefault((Actor n) => IsGuardian(n.definition.id) && n.health.IsAvailable && (n.health.FeetPosition - a.health.FeetPosition).sqrMagnitude < 64f * scale * scale);
			if (actor != null)
			{
				destination = a.health.FeetPosition + (a.health.FeetPosition - actor.health.FeetPosition).normalized * 8f * scale;
				a.Goal = "avoid_guardian";
				return;
			}
			if (a.dolphinToy != null && !a.dolphinToy.IsEmpty)
			{
				if (--a.dolphinPlayTime <= 0)
				{
					MinecraftDroppedItem.SpawnAt(inventory, a.dolphinToy, a.health.HitBounds.center, 40).SetVelocity(motor.ToBlocks(a.health.transform.forward * 0.3f * scale + Vector3.up * 0.1f * scale));
					a.dolphinToy = null;
					a.dolphinPlayTime = UnityEngine.Random.Range(0, 100);
				}
				return;
			}
			if (a.dolphinPlayTime > 0)
			{
				a.dolphinPlayTime--;
				return;
			}
			MinecraftDroppedItem minecraftDroppedItem = (from d in MinecraftDroppedItem.All
				where d != null && d.PickupDelayTicks <= 0 && WaterAt(d.BodyBounds.center) && (d.transform.position - a.health.FeetPosition).sqrMagnitude < 64f * scale * scale
				orderby (d.transform.position - a.health.FeetPosition).sqrMagnitude
				select d).FirstOrDefault();
			if (minecraftDroppedItem != null)
			{
				destination = minecraftDroppedItem.transform.position;
				a.Goal = "play_with_item";
				if ((destination - a.health.FeetPosition).sqrMagnitude < scale * scale)
				{
					a.dolphinToy = minecraftDroppedItem.Take(minecraftDroppedItem.stack.count);
					a.dolphinPlayTime = 60;
				}
			}
		}
	}

	public static bool IsBreedingAnimal(string id)
	{
		switch (id)
		{
		default:
			if (!IsFertileMount(id) && !IsWildBreedingAnimal(id) && !IsCompanion(id))
			{
				switch (id)
				{
				default:
					return id == "minecraft:trader_llama";
				case "minecraft:hoglin":
				case "minecraft:cow":
				case "minecraft:pig":
				case "minecraft:sheep":
				case "minecraft:chicken":
				case "minecraft:mooshroom":
				case "minecraft:goat":
				case "minecraft:llama":
					break;
				}
			}
			break;
		case "minecraft:sniffer":
		case "minecraft:axolotl":
		case "minecraft:frog":
		case "minecraft:turtle":
		case "minecraft:nautilus":
			break;
		}
		return true;
	}

	private static bool IsLlamaKind(string id)
	{
		if (!(id == "minecraft:llama"))
		{
			return id == "minecraft:trader_llama";
		}
		return true;
	}

	public void BeginAnimalLove(Actor a)
	{
		if (a != null && !(a.health == null) && a.health.IsAvailable && a.growingAge == 0 && IsBreedingAnimal(a.definition.id))
		{
			a.animalLoveTicks = 600;
			AnimalHearts(a, 7);
		}
	}

	private void AnimalHearts(Actor a, int count)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		for (int i = 0; i < count; i++)
		{
			MinecraftVisualEffects.SourceParticle("heart", a.health.FeetPosition + new Vector3((UnityEngine.Random.value - 0.5f) * a.definition.width, UnityEngine.Random.value * a.Height + 0.5f, (UnityEngine.Random.value - 0.5f) * a.definition.width) * unitsPerBlock, Vector3.zero);
		}
	}

	public void FeedBabyAge(Actor a, int seconds)
	{
		if (a != null && a.growingAge < 0 && !a.ageLocked)
		{
			int growingAge = a.growingAge;
			SetAge(a, Math.Min(0, growingAge + Math.Max(0, seconds) * 20));
			a.animalForcedAge += a.growingAge - growingAge;
			if (a.animalGrowthParticles == 0)
			{
				a.animalGrowthParticles = 40;
			}
			if (a.growingAge == 0)
			{
				SetAge(a, a.animalForcedAge);
			}
		}
	}

	private bool TryFeedAnimal(Actor a, int slot)
	{
		if (a == null || !IsBreedingAnimal(a.definition.id) || IsLlamaKind(a.definition.id) || IsPet(a.definition.id))
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2.IsEmpty || slot2.id == "minecraft:carrot_on_a_stick" || !IsTemptingFood(a.definition.id, slot2.id))
		{
			return false;
		}
		bool flag = false;
		if (a.growingAge == 0 && a.animalLoveTicks <= 0)
		{
			BeginAnimalLove(a);
			flag = true;
		}
		else if (a.growingAge < 0)
		{
			FeedBabyAge(a, (int)((float)(-a.growingAge / 20) * 0.1f));
			flag = true;
		}
		if (flag)
		{
			if (a.definition.id == "minecraft:sniffer")
			{
				MinecraftAudio.PlayAt("entity.sniffer.eat", a.health.FeetPosition, 1f, UnityEngine.Random.Range(0.8f, 1.2f));
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			motor.TriggerSwing();
		}
		return true;
	}

	private void TickAnimalLove(Actor a)
	{
		if (!IsBreedingAnimal(a.definition.id))
		{
			return;
		}
		if (a.growingAge != 0)
		{
			a.animalLoveTicks = 0;
		}
		if (a.animalLoveTicks > 0 && --a.animalLoveTicks % 10 == 0)
		{
			AnimalHearts(a, 1);
		}
		if (a.animalGrowthParticles > 0)
		{
			if (a.animalGrowthParticles % 4 == 0)
			{
				MinecraftVisualEffects.SourceParticle("happy_villager", a.health.FeetPosition + Vector3.up * (a.Height + 0.5f) * motor.unitsPerBlock, Vector3.zero);
			}
			a.animalGrowthParticles--;
		}
	}

	private bool CanMate(Actor a, Actor other)
	{
		if (other == null || other == a || other.health == null || !other.health.IsAvailable || other.animalLoveTicks <= 0 || other.growingAge != 0 || other.panicking)
		{
			return false;
		}
		if (IsRideableAnimal(a.definition.id))
		{
			return MountCanMate(a, other);
		}
		if (IsLlamaKind(a.definition.id))
		{
			if (IsLlamaKind(other.definition.id) && a.llamaTamed && other.llamaTamed && !a.health.IsMounted && !other.health.IsMounted && riddenLlama != a && riddenLlama != other && a.health.Health >= a.health.MaxHealth)
			{
				return other.health.Health >= other.health.MaxHealth;
			}
			return false;
		}
		if (IsPet(a.definition.id))
		{
			if (other.definition.id == a.definition.id && a.petTamed && other.petTamed)
			{
				if (!(a.definition.id != "minecraft:wolf"))
				{
					return !other.petSitting;
				}
				return true;
			}
			return false;
		}
		return other.definition.id == a.definition.id;
	}

	public bool AnimalBreedGoal(Actor a, out Vector3 desired)
	{
		desired = Vector3.zero;
		if (a.animalLoveTicks <= 0 || a.growingAge != 0 || a.panicking)
		{
			a.animalPartner = null;
			a.animalBreedTicks = 0;
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		if (!CanMate(a, a.animalPartner))
		{
			a.animalPartner = null;
			a.animalBreedTicks = 0;
		}
		if (a.animalPartner == null)
		{
			float num = 64f * unitsPerBlock * unitsPerBlock;
			foreach (Actor actor2 in actors)
			{
				if (CanMate(a, actor2))
				{
					float sqrMagnitude = (a.health.FeetPosition - actor2.health.FeetPosition).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						a.animalPartner = actor2;
					}
				}
			}
		}
		Actor animalPartner = a.animalPartner;
		if (animalPartner == null)
		{
			return false;
		}
		SetGoal(a, "breed");
		desired = Direction(a, animalPartner.health.FeetPosition);
		if (++a.animalBreedTicks < 60)
		{
			return true;
		}
		a.animalBreedTicks = 0;
		if ((a.health.FeetPosition - animalPartner.health.FeetPosition).sqrMagnitude >= 9f * unitsPerBlock * unitsPerBlock)
		{
			return true;
		}
		if (actors.Count((Actor n) => n.health != null && !n.health.IsDead) >= 256)
		{
			return true;
		}
		if (TryAmphibianBreeding(a, animalPartner) || TrySnifferBreeding(a, animalPartner))
		{
			return true;
		}
		string id = ((IsEquine(a.definition.id) && IsEquine(animalPartner.definition.id) && a.definition.id != animalPartner.definition.id) ? "minecraft:mule" : a.definition.id);
		GameObject gameObject = Summon(id, a.health.FeetPosition, initialize: false, a.chickenVariant);
		Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
		SetBaby(actor, baby: true);
		if (a.definition.id == "minecraft:sheep")
		{
			actor.SheepColor = MinecraftCompanionData.Dyes[MinecraftCompanionData.MixedCollar(MinecraftCompanionData.Dye(a.SheepColor), MinecraftCompanionData.Dye(animalPartner.SheepColor))];
		}
		OnPassiveOffspring(a, animalPartner, actor);
		OnCompanionOffspring(a, animalPartner, actor);
		OnMountOffspring(a, animalPartner, actor);
		OnWildPassiveOffspring(a, animalPartner, actor);
		OnAmphibianOffspring(a, animalPartner, actor);
		SetAge(a, 6000);
		SetAge(animalPartner, 6000);
		a.animalLoveTicks = (animalPartner.animalLoveTicks = 0);
		a.animalPartner = (animalPartner.animalPartner = null);
		AnimalHearts(a, 7);
		if (MinecraftCommandRules.GetBool("mob_drops"))
		{
			combat.SpawnExperience(a.health.FeetPosition, UnityEngine.Random.Range(1, 8));
		}
		return true;
	}

	public static bool IsFish(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:pufferfish";
		case "minecraft:cod":
		case "minecraft:salmon":
		case "minecraft:tropical_fish":
			return true;
		}
	}

	public static bool IsSquid(string id)
	{
		if (!(id == "minecraft:squid"))
		{
			return id == "minecraft:glow_squid";
		}
		return true;
	}

	public static bool IsGuardian(string id)
	{
		if (!(id == "minecraft:guardian"))
		{
			return id == "minecraft:elder_guardian";
		}
		return true;
	}

	public static bool IsAquatic(string id)
	{
		if (!IsFish(id) && !IsSquid(id))
		{
			return IsGuardian(id);
		}
		return true;
	}

	private void InitializeAquaticMob(Actor a, bool initialize)
	{
		if (IsAquatic(a.definition.id))
		{
			a.health.aquatic = true;
			if (initialize && IsSquid(a.definition.id) && UnityEngine.Random.value < 0.05f)
			{
				SetBaby(a, baby: true);
			}
			a.squidPhaseSpeed = 0.2f / (UnityEngine.Random.value + 1f);
			a.elderEffectOffset = UnityEngine.Random.Range(0, 1200);
			if (a.definition.id == "minecraft:salmon" && initialize)
			{
				a.salmonType = UnityEngine.Random.Range(0, 3);
			}
			if (a.definition.id == "minecraft:tropical_fish" && initialize)
			{
				a.fishVariant = ((UnityEngine.Random.value < 0.9f) ? commonFishVariants[UnityEngine.Random.Range(0, commonFishVariants.Length)] : (UnityEngine.Random.Range(0, 2) | (UnityEngine.Random.Range(0, 6) << 8) | (UnityEngine.Random.Range(0, 16) << 16) | (UnityEngine.Random.Range(0, 16) << 24)));
			}
			RefreshAquaticModel(a);
		}
	}

	public void SetAquaticData(Actor a, int? variant = null, int? salmon = null, int? puff = null, bool? bucket = null)
	{
		if (a != null && (IsAquatic(a.definition.id) || IsBucketAnimal(a.definition.id)))
		{
			if (variant.HasValue)
			{
				a.fishVariant = variant.Value;
			}
			if (salmon.HasValue)
			{
				a.salmonType = Mathf.Clamp(salmon.Value, 0, 2);
			}
			if (puff.HasValue)
			{
				a.puffState = Mathf.Clamp(puff.Value, 0, 2);
			}
			if (bucket.HasValue)
			{
				a.fromBucket = bucket.Value;
			}
			if (IsAquatic(a.definition.id))
			{
				RefreshAquaticModel(a);
			}
		}
	}

	private void RefreshAquaticModel(Actor a)
	{
		string text = a.definition.id.Substring(10);
		string text2 = text;
		float num = 1f;
		switch (text)
		{
		case "salmon":
			text2 = ((a.salmonType == 0) ? "salmon_small" : ((a.salmonType == 2) ? "salmon_large" : "salmon"));
			num = ((a.salmonType == 0) ? 0.5f : ((a.salmonType == 2) ? 1.5f : 1f));
			break;
		case "pufferfish":
			text2 = ((a.puffState == 0) ? "pufferfish_small" : ((a.puffState == 1) ? "pufferfish_medium" : "pufferfish_big"));
			num = ((a.puffState == 0) ? 0.5f : ((a.puffState == 1) ? 0.7f : 1f));
			break;
		case "tropical_fish":
			text2 = (((a.fishVariant & 0xFF) == 0) ? "tropical_fish_small" : "tropical_fish_large");
			break;
		}
		a.aquaticScale = num;
		if (a.aquaticModel != text2)
		{
			if (a.adultPose != null)
			{
				a.adultPose.gameObject.SetActive(value: false);
				UnityEngine.Object.Destroy(a.adultPose.gameObject);
			}
			a.adultPose = MinecraftEntityModels.Create(a.VisualRoot, text2, motor.unitsPerBlock);
			a.aquaticModel = text2;
			a.pose = ((a.IsBaby && a.babyPose != null) ? a.babyPose : a.adultPose);
			a.adultPose.gameObject.SetActive(!a.IsBaby || a.babyPose == null);
			Renderer[] componentsInChildren = a.adultPose.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				a.health.RegisterVisualRenderer(renderer);
			}
		}
		BoxCollider component = a.body.GetComponent<BoxCollider>();
		float num2 = (a.IsBaby ? BabyDimensions(a.definition.id).x : a.definition.width) * num;
		component.size = new Vector3(num2, a.Height, num2) * motor.unitsPerBlock;
		component.center = Vector3.up * a.Height * motor.unitsPerBlock * 0.5f;
		a.motionReady = false;
		a.health.RefreshBodyDimensions();
	}

	private bool WaterAt(Vector3 point)
	{
		return GetComponent<MinecraftFluids>().At(MinecraftBlockWorld.WorldCell(point)).kind == "minecraft:water";
	}

	private bool WaterDestination(Actor a, Vector3 position)
	{
		if (!WaterAt(position + Vector3.up * a.Height * motor.unitsPerBlock * 0.5f))
		{
			return false;
		}
		float num = (a.IsBaby ? BabyDimensions(a.definition.id).x : a.definition.width) * a.aquaticScale * 0.5f;
		DVec dVec = motor.ToBlocks(position);
		DBox box = new DBox(dVec - new DVec(num, 0.0, num), dVec + new DVec(num, a.Height, num)).Deflate(1E-05);
		shapes.Clear();
		motor.World.GetShapes(box, shapes);
		return !shapes.Any((DBox shape) => box.Intersects(shape));
	}

	private Vector3 SwimDestination(Actor a)
	{
		Vector3 feetPosition = a.health.FeetPosition;
		float unitsPerBlock = motor.unitsPerBlock;
		if (--a.waterGoalTicks <= 0 || (a.waterDestinationValid && ((a.waterDestination - feetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock * 0.25f || !WaterDestination(a, a.waterDestination))))
		{
			a.waterGoalTicks = ((!IsGuardian(a.definition.id)) ? 40 : ((a.definition.id == "minecraft:elder_guardian") ? 400 : 80));
			a.waterDestinationValid = false;
			for (int i = 0; i < 8; i++)
			{
				Vector3 vector = feetPosition + new Vector3(UnityEngine.Random.Range(-5f, 5f), UnityEngine.Random.Range(-3f, 3f), UnityEngine.Random.Range(-5f, 5f)) * unitsPerBlock;
				if (WaterDestination(a, vector))
				{
					Vector3 vector2 = vector - feetPosition;
					if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(feetPosition + Vector3.up * a.Height * unitsPerBlock * 0.5f, vector2.normalized), vector2.magnitude, out var _))
					{
						a.waterDestination = vector;
						a.waterDestinationValid = true;
						break;
					}
				}
			}
			if (!a.waterDestinationValid)
			{
				a.waterGoalTicks = 10;
			}
		}
		if (!a.waterDestinationValid)
		{
			return feetPosition;
		}
		return a.waterDestination;
	}

	private bool TickAquaticMob(Actor a)
	{
		if (!IsAquatic(a.definition.id))
		{
			return false;
		}
		a.waterPosePhaseOld = a.waterPosePhase;
		a.squidTentacleOld = a.squidTentacle;
		a.squidPitchOld = a.squidPitch;
		a.squidRollOld = a.squidRoll;
		a.guardianTailOld = a.guardianTail;
		a.guardianSpikesOld = a.guardianSpikes;
		if (a.glowDarkTicks > 0)
		{
			a.glowDarkTicks--;
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return true;
		}
		bool flag = SampleMobFluid(a.health.BodyBounds).kind == "water";
		a.FluidKind = (flag ? "water" : null);
		a.FluidDepth = (flag ? a.Height : 0f);
		if (flag || IsGuardian(a.definition.id))
		{
			a.waterAir = 300;
		}
		else if (--a.waterAir <= -20)
		{
			a.waterAir = 0;
			a.health.DamageByType(2f, null, "minecraft:drown");
		}
		if (IsGuardian(a.definition.id))
		{
			TickGuardian(a, flag);
		}
		else if (IsSquid(a.definition.id))
		{
			TickSquid(a, flag);
		}
		else
		{
			TickFish(a, flag);
		}
		return true;
	}

	private void TickFish(Actor a, bool wet)
	{
		if (a.definition.id == "minecraft:pufferfish")
		{
			TickPuffer(a);
		}
		a.Goal = (wet ? "swim" : "flop");
		Vector3 feet = a.health.FeetPosition;
		Vector3 direction = Vector3.zero;
		float num = 1f;
		if (wet)
		{
			Vector3 vector = SwimDestination(a);
			float scale = motor.unitsPerBlock;
			if (a.definition.id != "minecraft:pufferfish")
			{
				if (a.fishLeader != null && (a.fishLeader.health == null || !a.fishLeader.health.IsAvailable || (a.fishLeader.health.FeetPosition - feet).sqrMagnitude > 121f * scale * scale))
				{
					a.fishLeader = null;
				}
				if (--a.waterSchoolTicks <= 0)
				{
					a.waterSchoolTicks = 200 + UnityEngine.Random.Range(0, 200);
					if (a.fishLeader == null)
					{
						a.fishLeader = actors.FirstOrDefault((Actor other) => other != a && other.definition.id == a.definition.id && other.health.IsAvailable && other.fishLeader == null && (other.health.FeetPosition - feet).sqrMagnitude < 64f * scale * scale && actors.Count((Actor f) => f.fishLeader == other) < ((a.definition.id == "minecraft:salmon") ? 4 : 7) && actors.IndexOf(other) < actors.IndexOf(a));
					}
				}
				if (a.fishLeader != null)
				{
					vector = a.fishLeader.health.FeetPosition;
					a.Goal = "follow_school";
				}
			}
			if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && (base.transform.position - feet).sqrMagnitude < 64f * scale * scale)
			{
				Vector3 vector2 = feet + (feet - base.transform.position).normalized * 5f * scale;
				if (WaterDestination(a, vector2))
				{
					vector = vector2;
					num = 1.6f;
					a.Goal = "avoid_player";
				}
			}
			if (a.health.LastDamageAge < 40 && a.health.LastDamageSourcePosition.HasValue)
			{
				Vector3 vector3 = feet + (feet - a.health.LastDamageSourcePosition.Value).normalized * 5f * scale;
				if (WaterDestination(a, vector3))
				{
					vector = vector3;
					num = 1.25f;
					a.Goal = "panic";
				}
			}
			Vector3 vector4 = vector - feet;
			if (vector4.sqrMagnitude > 0.01f)
			{
				direction = vector4.normalized;
			}
			a.swimSpeed = Mathf.Lerp(a.swimSpeed, (direction.sqrMagnitude > 0f) ? (a.definition.speed * num) : 0f, 0.125f);
			if (WaterAt(feet + Vector3.up * SimpleMobEyeHeight(a) * scale))
			{
				a.vertical += 0.005f;
			}
			a.vertical += a.swimSpeed * direction.y * 0.1f;
			a.vx += direction.x * a.swimSpeed * 0.01f;
			a.vz += direction.z * a.swimSpeed * 0.01f;
			SwimMove(a);
			a.vx *= 0.9f;
			a.vz *= 0.9f;
			a.vertical = a.vertical * 0.9f - 0.005f;
		}
		else
		{
			if (a.grounded)
			{
				a.vertical = 0.4f;
				a.vx += (UnityEngine.Random.value * 2f - 1f) * 0.05f;
				a.vz += (UnityEngine.Random.value * 2f - 1f) * 0.05f;
				a.grounded = false;
				Sound(a, "flop");
			}
			Move(a, Vector3.zero, 0f);
		}
		if (direction.sqrMagnitude > 0f)
		{
			AquaticFace(a, direction, 90f);
		}
		a.waterPosePhase += (wet ? 1f : 1.5f);
	}

	private void SwimMove(Actor a)
	{
		if (!a.health.PhysicsOwnsMotion && motor.World != null)
		{
			PrepareMotion(a);
			DVec movement = new DVec(a.vx, a.vertical, a.vz);
			PowderSnowMotion(a, ref movement);
			shapes.Clear();
			motor.World.GetEntityShapes(a.motionBox.Expand(movement), shapes, a.health, a.fallDistance);
			DVec dVec = MinecraftPhysics.Resolve(a.motionBox, movement, shapes);
			a.grounded = movement.y < 0.0 && dVec.y != movement.y;
			if (dVec.x != movement.x)
			{
				a.vx = 0f;
			}
			if (dVec.y != movement.y)
			{
				a.vertical = 0f;
			}
			if (dVec.z != movement.z)
			{
				a.vz = 0f;
			}
			if ((dVec - movement).LengthSquared > 1E-08)
			{
				a.waterDestinationValid = false;
			}
			a.motionPosition += dVec;
			a.motionBox = a.motionBox.Move(dVec);
			a.health.transform.position = (a.lastMotionPosition = motor.ToWorld(a.motionPosition));
			a.fallDistance = 0f;
		}
	}

	private void AquaticFace(Actor a, Vector3 direction, float degrees)
	{
		direction.y = 0f;
		if ((double)direction.sqrMagnitude > 1E-08)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(direction), degrees);
		}
		a.body.rotation = Quaternion.identity;
		a.headYaw = 0f;
	}

	private static bool PufferIgnores(string id)
	{
		if (!IsAquatic(id) && !IsNautilus(id))
		{
			switch (id)
			{
			default:
				return id == "minecraft:sulfur_cube";
			case "minecraft:turtle":
			case "minecraft:dolphin":
			case "minecraft:tadpole":
				break;
			}
		}
		return true;
	}

	private void TickPuffer(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Bounds scare = a.health.BodyBounds;
		scare.Expand(4f * unitsPerBlock);
		bool num = (!manager.isCreative && !manager.isSpectator && !stats.IsDead && scare.Intersects(PlayerBounds())) || MinecraftNpcHealth.All.Any((MinecraftNpcHealth n) => n != null && n != a.health && n.IsAvailable && !PufferIgnores(n.EntityId) && scare.Intersects(n.BodyBounds));
		int puffState = a.puffState;
		if (num)
		{
			if (a.inflateTicks == 0)
			{
				a.inflateTicks = 1;
				a.deflateTicks = 0;
			}
			if (a.puffState == 0)
			{
				a.puffState = 1;
			}
			else if (a.inflateTicks > 40)
			{
				a.puffState = 2;
			}
			a.inflateTicks++;
		}
		else
		{
			a.inflateTicks = 0;
			if (a.puffState == 2 && a.deflateTicks > 60)
			{
				a.puffState = 1;
			}
			else if (a.puffState == 1 && a.deflateTicks > 100)
			{
				a.puffState = 0;
			}
			a.deflateTicks++;
		}
		if (puffState != a.puffState)
		{
			Sound(a, (a.puffState > puffState) ? "blow_up" : "blow_out");
			RefreshAquaticModel(a);
		}
		if (a.puffState == 0)
		{
			return;
		}
		Bounds bodyBounds = a.health.BodyBounds;
		if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && bodyBounds.Intersects(PlayerBounds()) && combat.ReceiveNpcAttack(a.health, 1 + a.puffState))
		{
			GetComponent<MinecraftPlayerEffects>().Give("poison", 60 * a.puffState, 0);
			Sound(a, "sting");
		}
		bodyBounds.Expand(0.6f * unitsPerBlock);
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item != a.health && item.IsAvailable && !PufferIgnores(item.EntityId) && bodyBounds.Intersects(item.BodyBounds) && item.DamageByType(1 + a.puffState, a.health.FeetPosition, "minecraft:mob_attack", playerSource: false, a.health))
			{
				item.GiveEffect("poison", 60 * a.puffState, 0);
				Sound(a, "sting");
			}
		}
	}

	private void TickSquid(Actor a, bool wet)
	{
		a.Goal = (wet ? "squid_swim" : "stranded");
		a.waterPosePhase += a.squidPhaseSpeed;
		if (a.waterPosePhase > MathF.PI * 2f)
		{
			a.waterPosePhase -= MathF.PI * 2f;
			a.waterPosePhaseOld = a.waterPosePhase;
			if (UnityEngine.Random.Range(0, 10) == 0)
			{
				a.squidPhaseSpeed = 0.2f / (UnityEngine.Random.value + 1f);
			}
		}
		if (wet)
		{
			Vector3 vector = SwimDestination(a) - a.health.FeetPosition;
			if (UnityEngine.Random.Range(0, 50) == 0 || (double)a.squidDirection.sqrMagnitude < 1E-05)
			{
				a.squidDirection = vector.normalized * 0.2f;
			}
			if (a.health.LastDamageAge < 40 && a.health.LastDamageSourcePosition.HasValue)
			{
				Vector3 vector2 = (a.health.FeetPosition - a.health.LastDamageSourcePosition.Value) / motor.unitsPerBlock;
				if (vector2.sqrMagnitude < 100f)
				{
					a.squidDirection = vector2 * (3f - Mathf.Max(0f, vector2.magnitude - 5f) / 5f) / 20f;
					a.Goal = "flee";
				}
			}
			if (a.waterPosePhase < MathF.PI)
			{
				float num = a.waterPosePhase / MathF.PI;
				a.squidTentacle = Mathf.Sin(num * num * MathF.PI) * MathF.PI * 0.25f;
				if (num > 0.75f)
				{
					a.vx = a.squidDirection.x;
					a.vertical = a.squidDirection.y;
					a.vz = a.squidDirection.z;
				}
			}
			else
			{
				a.squidTentacle = 0f;
				a.vx *= 0.9f;
				a.vertical *= 0.9f;
				a.vz *= 0.9f;
			}
			Vector3 direction = new Vector3(a.vx, a.vertical, a.vz);
			AquaticFace(a, direction, 18f);
			a.squidPitch = Mathf.Lerp(a.squidPitch, (0f - Mathf.Atan2(new Vector2(direction.x, direction.z).magnitude, direction.y)) * 57.29578f, 0.1f);
			a.squidRoll += 4.712389f;
			SwimMove(a);
		}
		else
		{
			a.squidTentacle = Mathf.Abs(Mathf.Sin(a.waterPosePhase)) * MathF.PI * 0.25f;
			a.squidPitch = Mathf.Lerp(a.squidPitch, -90f, 0.02f);
			Move(a, Vector3.zero, 0f);
		}
		if (a.definition.id == "minecraft:glow_squid" && a.age % 3 == 0)
		{
			MinecraftVisualEffects.SourceParticle("glow", a.health.HitBounds.center, Vector3.zero);
		}
	}

	private bool GuardianTargetValid(Actor a)
	{
		if (!a.HasPlayerTarget)
		{
			if (a.mobTarget != null && a.mobTarget.health != null)
			{
				return a.mobTarget.health.IsAvailable;
			}
			return false;
		}
		if (!manager.isCreative && !manager.isSpectator)
		{
			return !stats.IsDead;
		}
		return false;
	}

	private Vector3 GuardianTarget(Actor a)
	{
		if (!a.HasPlayerTarget)
		{
			if (a.mobTarget == null)
			{
				return a.health.HitBounds.center;
			}
			return a.mobTarget.health.HitBounds.center;
		}
		return PlayerBounds().center;
	}

	private void TickGuardian(Actor a, bool wet)
	{
		bool flag = a.definition.id == "minecraft:elder_guardian";
		float scale = motor.unitsPerBlock;
		if (flag && (a.age + a.elderEffectOffset) % 1200 == 0 && !manager.isCreative && !manager.isSpectator && !stats.IsDead && (base.transform.position - a.health.FeetPosition).sqrMagnitude < 2500f * scale * scale)
		{
			MinecraftPlayerEffects component = GetComponent<MinecraftPlayerEffects>();
			MinecraftPlayerEffects.Effect effect = component.Entries.FirstOrDefault((MinecraftPlayerEffects.Effect e) => e.id == "mining_fatigue");
			if (effect == null || effect.amplifier < 2 || (effect.amplifier == 2 && effect.duration != -1 && effect.duration < 1200))
			{
				component.Give("mining_fatigue", 6000, 2);
				MinecraftAudio.PlayAt("entity.elder_guardian.curse", base.transform.position);
				MinecraftElderGuardianApparition.Spawn(manager);
			}
		}
		bool flag2 = GuardianTargetValid(a);
		Vector3 vector = GuardianTarget(a);
		if (flag2 && (!Visible(a, vector) || (!flag && (vector - a.health.HitBounds.center).sqrMagnitude <= 9f * scale * scale)))
		{
			a.HasPlayerTarget = false;
			a.mobTarget = null;
			flag2 = false;
		}
		if (!flag2 && a.age % 10 == 0)
		{
			float num = (base.transform.position - a.health.FeetPosition).sqrMagnitude / (scale * scale);
			if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && num > 9f && num < 256f && Visible(a, PlayerBounds().center))
			{
				a.HasPlayerTarget = true;
			}
			else
			{
				a.mobTarget = (from other in actors
					where (IsSquid(other.definition.id) || other.definition.id == "minecraft:axolotl") && other.health.IsAvailable && (other.health.FeetPosition - a.health.FeetPosition).sqrMagnitude > 9f * scale * scale && (other.health.FeetPosition - a.health.FeetPosition).sqrMagnitude < 256f * scale * scale && Visible(a, other.health.HitBounds.center)
					orderby (other.health.FeetPosition - a.health.FeetPosition).sqrMagnitude
					select other).FirstOrDefault();
			}
			flag2 = GuardianTargetValid(a);
			a.guardianBeamTicks = -10;
			vector = GuardianTarget(a);
		}
		Vector3 direction = Vector3.zero;
		if (flag2)
		{
			a.Goal = "guardian_beam";
			AquaticFace(a, vector - a.health.HitBounds.center, 90f);
			if (++a.guardianBeamTicks == 0)
			{
				MinecraftAudio.PlayAt(flag ? "entity.elder_guardian.attack" : "entity.guardian.attack", a.health.FeetPosition);
			}
			if (a.guardianBeamTicks >= (flag ? 60 : 80))
			{
				float num2 = 1 + ((stats.difficulty == MinecraftPlayerStats.Difficulty.Hard) ? 2 : 0) + (flag ? 2 : 0);
				if (a.HasPlayerTarget)
				{
					AquaticDamagePlayer(a.health, num2, "minecraft:indirect_magic");
					combat.ReceiveNpcAttack(a.health, a.definition.damage);
				}
				else
				{
					a.mobTarget.health.DamageByType(num2, a.health.FeetPosition, "minecraft:indirect_magic", playerSource: false, a.health);
					a.mobTarget.health.DamageByType(a.definition.damage, a.health.FeetPosition, "minecraft:mob_attack", playerSource: false, a.health);
				}
				a.HasPlayerTarget = false;
				a.mobTarget = null;
				a.guardianBeamTicks = -10;
				a.waterDestinationValid = false;
			}
		}
		else
		{
			a.guardianBeamTicks = -10;
			a.Goal = "guardian_swim";
			direction = (SwimDestination(a) - a.health.FeetPosition).normalized;
			AquaticFace(a, direction, 90f);
		}
		if (wet)
		{
			a.swimSpeed = Mathf.Lerp(a.swimSpeed, (direction.sqrMagnitude > 0f) ? a.definition.speed : 0f, 0.125f);
			a.vx += direction.x * a.swimSpeed * 0.1f;
			a.vz += direction.z * a.swimSpeed * 0.1f;
			a.vertical += direction.y * a.swimSpeed * 0.1f;
			if (direction.sqrMagnitude > 0f)
			{
				float num3 = Mathf.Sin((float)(a.age + a.elderEffectOffset) * 0.5f) * 0.05f;
				Vector3 vector2 = a.health.transform.right * num3;
				a.vx += vector2.x;
				a.vz += vector2.z;
				a.vertical += Mathf.Sin((float)(a.age + a.elderEffectOffset) * 0.75f) * 0.0125f;
			}
			SwimMove(a);
			a.vx *= 0.9f;
			a.vz *= 0.9f;
			a.vertical = a.vertical * 0.9f + ((flag2 || direction.sqrMagnitude > 0f) ? 0f : (-0.005f));
		}
		else
		{
			if (a.grounded)
			{
				a.vertical = 0.5f;
				a.vx += UnityEngine.Random.Range(-0.4f, 0.4f);
				a.vz += UnityEngine.Random.Range(-0.4f, 0.4f);
				a.grounded = false;
				Sound(a, "flop");
			}
			Move(a, Vector3.zero, 0f);
		}
		a.guardianTail += ((!wet) ? 2f : ((direction.sqrMagnitude > 0f) ? 0.5f : 0.1f));
		a.guardianSpikes = Mathf.Lerp(a.guardianSpikes, wet ? ((float)((!(direction.sqrMagnitude > 0f)) ? 1 : 0)) : UnityEngine.Random.value, 0.06f);
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
	}

	public void OnAquaticDamaged(MinecraftNpcHealth npc, MinecraftNpcHealth attacker, bool playerSource, string damageType, float amount)
	{
		if (npc != null && npc.IsDead && playerSource)
		{
			MinecraftPlayerEffects component = GetComponent<MinecraftPlayerEffects>();
			foreach (Actor actor2 in actors)
			{
				if (actor2.definition.id == "minecraft:axolotl" && actor2.health != null && actor2.health.IsAvailable && actor2.waterEnemy == npc && (actor2.health.FeetPosition - base.transform.position).sqrMagnitude < 400f * motor.unitsPerBlock * motor.unitsPerBlock)
				{
					MinecraftPlayerEffects.Effect effect = component.Entries.FirstOrDefault((MinecraftPlayerEffects.Effect e) => e.id == "regeneration");
					if (effect == null || (effect.duration >= 0 && effect.duration < 2399))
					{
						component.Give("regeneration", Math.Min(2400, 100 + (effect?.duration ?? 0)), 0);
					}
					component.Clear("mining_fatigue");
				}
			}
		}
		Actor actor = FindActor(npc);
		if (actor == null)
		{
			return;
		}
		if (IsAmphibian(actor.definition.id))
		{
			AmphibianDamaged(actor, attacker, playerSource, amount);
		}
		if (IsNautilus(actor.definition.id))
		{
			NautilusDamaged(actor, attacker, playerSource);
		}
		if (IsSquid(actor.definition.id) && (attacker != null || playerSource))
		{
			actor.glowDarkTicks = 100;
			Sound(actor, "squirt");
			for (int i = 0; i < 30; i++)
			{
				MinecraftVisualEffects.SourceParticle((actor.definition.id == "minecraft:glow_squid") ? "glow_squid_ink" : "squid_ink", actor.health.HitBounds.center, (UnityEngine.Random.insideUnitSphere * 0.15f + Vector3.down * 0.1f) * motor.unitsPerBlock);
			}
		}
		if (!IsGuardian(actor.definition.id) || !(actor.swimSpeed < 0.01f))
		{
			return;
		}
		switch (damageType)
		{
		case "minecraft:player_attack":
		case "minecraft:mob_attack":
		case "player_attack":
		case "mob_attack":
		{
			MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(damageType);
			if (definition == null || !definition.Has("avoids_guardian_thorns"))
			{
				if (playerSource)
				{
					AquaticDamagePlayer(npc, 2f, "minecraft:thorns");
				}
				else if (attacker != null)
				{
					attacker.DamageByType(2f, npc.FeetPosition, "minecraft:thorns", playerSource: false, npc);
				}
			}
			break;
		}
		}
	}

	private bool AquaticDamagePlayer(MinecraftNpcHealth attacker, float damage, string type)
	{
		if (manager.isCreative || manager.isSpectator || stats.IsDead)
		{
			return false;
		}
		MinecraftDeathMessageContext.Record(type, attacker.DisplayName);
		bool num = stats.DamageByType(damage, type, attacker.FeetPosition, livingNonPlayerSource: true);
		if (num)
		{
			OnCompanionOwnerHurt(attacker);
		}
		return num;
	}

	private bool DropAquaticLoot(Actor a)
	{
		string id = a.definition.id;
		if (!IsAquatic(id))
		{
			return false;
		}
		int num = (a.health.RecentlyHitByPlayer ? (inventory.Held?.GetEnchantment("looting") ?? 0) : 0);
		if (IsSquid(id))
		{
			Drop(a, (id == "minecraft:glow_squid") ? "glow_ink_sac" : "ink_sac", UnityEngine.Random.Range(1, 4) + Mathf.RoundToInt(UnityEngine.Random.value * (float)num));
		}
		else if (IsFish(id))
		{
			Drop(a, (a.health.IsBurning && (id == "minecraft:cod" || id == "minecraft:salmon")) ? ("cooked_" + id.Substring(10)) : id.Substring(10), 1);
			if (UnityEngine.Random.value < 0.05f)
			{
				Drop(a, "bone_meal", 1);
			}
		}
		else
		{
			Drop(a, "prismarine_shard", UnityEngine.Random.Range(0, 3));
			float value = UnityEngine.Random.value;
			if (value < 0.4f)
			{
				Drop(a, "cod", 1);
			}
			else if (value < 0.8f)
			{
				Drop(a, "prismarine_crystals", 1);
			}
			if (id == "minecraft:elder_guardian")
			{
				Drop(a, "wet_sponge", 1);
			}
		}
		return true;
	}

	private bool TryBucketFish(Actor a, int slot)
	{
		if (!IsBucketAnimal(a.definition.id) || inventory.GetSlot(slot).id != "minecraft:water_bucket")
		{
			return false;
		}
		MinecraftItemStack bucket = new MinecraftItemStack(a.definition.id + "_bucket");
		bucket.components["minecraft:bucket_entity_data"] = "{Health:" + a.health.Health.ToString(CultureInfo.InvariantCulture) + "f}";
		if (a.definition.id == "minecraft:salmon")
		{
			bucket.components["minecraft:salmon/size"] = "\"" + (new string[3] { "small", "medium", "large" })[a.salmonType] + "\"";
		}
		if (a.definition.id == "minecraft:tropical_fish")
		{
			bucket.components["minecraft:bucket_entity_data"] = "{Health:" + a.health.Health.ToString(CultureInfo.InvariantCulture) + "f,BucketVariantTag:" + a.fishVariant + "}";
		}
		if (a.definition.id == "minecraft:axolotl" || a.definition.id == "minecraft:tadpole")
		{
			bucket.components["minecraft:bucket_entity_data"] = "{Health:" + a.health.Health.ToString(CultureInfo.InvariantCulture) + "f,Age:" + ((a.definition.id == "minecraft:tadpole") ? a.tadpoleAge : a.growingAge) + ",AgeLocked:" + (a.ageLocked ? "true" : "false") + ",HuntingCooldown:" + a.huntPause + "L}";
			if (a.definition.id == "minecraft:axolotl")
			{
				bucket.components["minecraft:axolotl/variant"] = "\"" + (new string[5] { "lucy", "wild", "gold", "cyan", "blue" })[Mathf.Clamp(a.amphibianVariant, 0, 4)] + "\"";
			}
		}
		if (!string.IsNullOrEmpty(a.health.CustomName))
		{
			bucket.components["minecraft:custom_name"] = "\"" + a.health.CustomName.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
		}
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
			if (inventory.GetSlot(slot).IsEmpty)
			{
				inventory.SetSlot(slot, bucket);
			}
			else if (inventory.Add(bucket) > 0)
			{
				inventory.Drop(bucket);
			}
		}
		else if (!inventory.slots.Any((MinecraftItemStack s) => s.CanStackWith(bucket) && !s.IsEmpty))
		{
			inventory.Add(bucket);
		}
		MinecraftAudio.PlayAt("item.bucket.fill_" + ((a.definition.id == "minecraft:axolotl") ? "axolotl" : ((a.definition.id == "minecraft:tadpole") ? "tadpole" : "fish")), a.health.FeetPosition);
		Remove(a.health);
		motor.TriggerSwing();
		return true;
	}

	public bool TryUseAquaticItem(int slot)
	{
		if (inventory.GetSlot(slot).id == "minecraft:water_bucket")
		{
			MinecraftCombat component = GetComponent<MinecraftCombat>();
			List<MinecraftNpcHealth> list = component.FindTargets(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), component.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
			Actor actor = ((list.Count > 0) ? FindActor(list[0]) : null);
			if (actor != null && TryBucketFish(actor, slot))
			{
				return true;
			}
		}
		return TryPlaceFishBucket(slot);
	}

	public bool TryPlaceFishBucket(int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2 == null || slot2.IsEmpty || !slot2.id.EndsWith("_bucket", StringComparison.Ordinal))
		{
			return false;
		}
		string text = slot2.id.Substring(0, slot2.id.Length - 7);
		if (!IsBucketAnimal(text) || manager.isAdventure)
		{
			return false;
		}
		MinecraftFluids component = GetComponent<MinecraftFluids>();
		MinecraftBlockWorld component2 = GetComponent<MinecraftBlockWorld>();
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		foreach (RaycastHit item in from h in Physics.RaycastAll(ray, component2.EffectiveInteractionRange * motor.unitsPerBlock, -1, QueryTriggerInteraction.Ignore)
			orderby h.distance
			select h)
		{
			if (motor.IsSelf(item.collider) || item.collider.GetComponentInParent<MinecraftNpcHealth>() != null)
			{
				continue;
			}
			MinecraftPlacedBlock componentInParent = item.collider.GetComponentInParent<MinecraftPlacedBlock>();
			if (componentInParent != null && MinecraftFluids.IsFluid(componentInParent.blockId))
			{
				continue;
			}
			Vector3 vector = MinecraftBlockWorld.FacingNormal(item.normal, ray);
			Vector3Int cell = ((componentInParent != null) ? MinecraftBlockWorld.PlacementCell(new MinecraftBlockWorld.Target
			{
				placed = componentInParent,
				normal = vector,
				point = item.point
			}) : MinecraftBlockWorld.WorldCell(item.point + vector * 0.01f));
			if (component.At(cell).kind != "minecraft:water" && !component.PlaceSource(cell, "minecraft:water"))
			{
				return false;
			}
			GameObject gameObject = Summon(text, MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock, initialize: false);
			Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
			actor.fromBucket = true;
			if (slot2.components.TryGetValue("minecraft:bucket_entity_data", out var value))
			{
				Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(value);
				if (dictionary.TryGetValue("Health", out var value2) && float.TryParse(value2.TrimEnd('f', 'F', 'd', 'D'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					actor.health.SetConvertedHealth(result);
				}
				if (dictionary.TryGetValue("BucketVariantTag", out var value3) && MinecraftCommandDispatcher.TrySnbtInt(value3, out var value4))
				{
					actor.fishVariant = value4;
				}
				if (dictionary.TryGetValue("Age", out var value5) && MinecraftCommandDispatcher.TrySnbtInt(value5, out var value6))
				{
					if (text == "minecraft:tadpole")
					{
						actor.tadpoleAge = value6;
					}
					else
					{
						SetAge(actor, value6);
					}
				}
				if (dictionary.TryGetValue("AgeLocked", out var value7))
				{
					actor.ageLocked = value7 == "true" || (MinecraftCommandDispatcher.TrySnbtInt(value7, out var value8) && value8 != 0);
				}
				if (dictionary.TryGetValue("HuntingCooldown", out var value9) && MinecraftCommandDispatcher.TrySnbtInt(value9, out var value10))
				{
					actor.huntPause = Math.Max(0, value10);
				}
			}
			if (slot2.components.TryGetValue("minecraft:salmon/size", out var value11))
			{
				actor.salmonType = ((!(MinecraftCommandReader.Unquote(value11) == "small")) ? ((!(MinecraftCommandReader.Unquote(value11) == "large")) ? 1 : 2) : 0);
			}
			if (slot2.components.TryGetValue("minecraft:custom_name", out var value12))
			{
				actor.health.SetCustomName(MinecraftCommandDispatcher.TextComponent(value12));
			}
			if (text == "minecraft:axolotl" && slot2.components.TryGetValue("minecraft:axolotl/variant", out var value13))
			{
				actor.amphibianVariant = Mathf.Max(0, Array.IndexOf(new string[5] { "lucy", "wild", "gold", "cyan", "blue" }, MinecraftCommandReader.Unquote(value13).Replace("minecraft:", "")));
			}
			if (IsAquatic(text))
			{
				RefreshAquaticModel(actor);
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
				if (inventory.GetSlot(slot).IsEmpty)
				{
					inventory.SetSlot(slot, new MinecraftItemStack("bucket"));
				}
				else
				{
					inventory.Add(new MinecraftItemStack("bucket"));
				}
			}
			MinecraftAudio.PlayAt("item.bucket.empty_" + ((text == "minecraft:axolotl") ? "axolotl" : ((text == "minecraft:tadpole") ? "tadpole" : "fish")), item.point);
			MinecraftSculk.Emit(13, item.point, player: true);
			motor.TriggerSwing();
			return true;
		}
		return false;
	}

	private void RenderAquaticMob(Actor a, float alpha)
	{
		if (!IsAquatic(a.definition.id))
		{
			return;
		}
		a.pose.AnimateAquaticMob(a, alpha);
		if (!IsGuardian(a.definition.id) || !GuardianTargetValid(a) || a.guardianBeamTicks < 0)
		{
			if (a.guardianBeam != null)
			{
				a.guardianBeam.enabled = false;
			}
			return;
		}
		if (a.guardianBeam == null)
		{
			GameObject gameObject = new GameObject("26.3 guardian beam");
			gameObject.transform.SetParent(a.health.transform, worldPositionStays: false);
			a.guardianBeam = gameObject.AddComponent<LineRenderer>();
			a.guardianBeam.useWorldSpace = true;
			a.guardianBeam.positionCount = 2;
			a.guardianBeam.sharedMaterial = AquaticBeamMaterial;
			a.guardianBeam.textureMode = LineTextureMode.Tile;
			a.guardianBeam.shadowCastingMode = ShadowCastingMode.Off;
		}
		float num = Mathf.Clamp01(((float)a.guardianBeamTicks + alpha) / ((a.definition.id == "minecraft:elder_guardian") ? 60f : 80f));
		num *= num;
		Color color = new Color((64f + 191f * num) / 255f, (32f + 191f * num) / 255f, (128f - 64f * num) / 255f);
		a.guardianBeam.enabled = true;
		LineRenderer guardianBeam = a.guardianBeam;
		Color startColor = (a.guardianBeam.endColor = color);
		guardianBeam.startColor = startColor;
		LineRenderer guardianBeam2 = a.guardianBeam;
		float startWidth = (a.guardianBeam.endWidth = 0.4f * motor.unitsPerBlock);
		guardianBeam2.startWidth = startWidth;
		if (a.guardianBeamProperties == null)
		{
			a.guardianBeamProperties = new MaterialPropertyBlock();
		}
		a.guardianBeamProperties.SetColor("_Color", color);
		a.guardianBeam.SetPropertyBlock(a.guardianBeamProperties);
		a.guardianBeam.SetPosition(0, a.VisualRoot.position + Vector3.up * a.Height * motor.unitsPerBlock * 0.5f);
		a.guardianBeam.SetPosition(1, GuardianTarget(a));
	}

	private static bool IsBeeHive(MinecraftPlacedBlock block)
	{
		if (block != null)
		{
			if (!(block.blockId == "minecraft:beehive"))
			{
				return block.blockId == "minecraft:bee_nest";
			}
			return true;
		}
		return false;
	}

	private static Vector3 HiveFacing(MinecraftPlacedBlock hive)
	{
		string value;
		return ((hive != null && hive.state.TryGetValue("facing", out value)) ? value : "north") switch
		{
			"south" => Vector3.forward, 
			"west" => Vector3.left, 
			"east" => Vector3.right, 
			_ => Vector3.back, 
		};
	}

	private static int HiveHoney(MinecraftPlacedBlock hive)
	{
		if (!(hive != null) || !hive.state.TryGetValue("honey_level", out var value) || !int.TryParse(value, out var result))
		{
			return 0;
		}
		return Mathf.Clamp(result, 0, 5);
	}

	private bool HiveSmoked(Vector3Int cell)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		for (int i = 1; i <= 5; i++)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(cell + Vector3Int.down * i);
			if (minecraftPlacedBlock == null)
			{
				continue;
			}
			if (minecraftPlacedBlock.blockId == "minecraft:campfire" || minecraftPlacedBlock.blockId == "minecraft:soul_campfire")
			{
				if (minecraftPlacedBlock.state.TryGetValue("lit", out var value))
				{
					return value == "true";
				}
				return true;
			}
			foreach (Bounds collisionBox in MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
			{
				if (collisionBox.size.x >= 1f && collisionBox.size.y >= 1f && collisionBox.size.z >= 1f)
				{
					return false;
				}
			}
		}
		return false;
	}

	private bool HiveNight()
	{
		if (motor.WorldTickCount % 24000 >= 12542)
		{
			return motor.WorldTickCount % 24000 < 23460;
		}
		return false;
	}

	private bool BeeExitFits(Actor a, Vector3 feet)
	{
		_ = motor.unitsPerBlock;
		float num = a.definition.width * (a.IsBaby ? 0.5f : 1f);
		float height = a.Height;
		DVec dVec = motor.ToBlocks(feet) + new DVec((0f - num) / 2f, 0.0, (0f - num) / 2f);
		DBox region = new DBox(dVec, dVec + new DVec(num, height, num));
		beeExitShapes.Clear();
		motor.World.GetShapes(region, beeExitShapes);
		foreach (DBox beeExitShape in beeExitShapes)
		{
			if (region.Deflate(0.0001).Intersects(beeExitShape))
			{
				return false;
			}
		}
		return true;
	}

	private Vector3 BeeHiveExit(Actor a, MinecraftPlacedBlock hive)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		return MinecraftBlockWorld.CellOrigin(a.beeHiveCell) + new Vector3(0.5f, 0.5f - a.Height / 2f, 0.5f) * unitsPerBlock + HiveFacing(hive) * (0.55f + a.definition.width * (a.IsBaby ? 0.5f : 1f) / 2f) * unitsPerBlock;
	}

	private void EnterBeeHive(Actor a, MinecraftPlacedBlock hive)
	{
		a.beeStored = true;
		a.beeHive = hive;
		a.beeHiveCell = hive.cell;
		a.beeHiveTicks = 0;
		a.beeHiveMinimum = (a.beeNectar ? 2400 : 600);
		a.specialVelocity = Vector3.zero;
		a.Goal = "inside_hive";
		a.health.gameObject.SetActive(value: false);
		MinecraftAudio.PlayAt("block.beehive.enter", hive.transform.position);
		MinecraftSculk.Emit(11, hive.transform.position, player: false, sneaking: false, a.health);
	}

	private bool ReleaseHiveBee(Actor a, bool emergency, bool anger)
	{
		MinecraftPlacedBlock beeHive = a.beeHive;
		Vector3 vector = BeeHiveExit(a, beeHive);
		if (!emergency && (HiveNight() || !BeeExitFits(a, vector)))
		{
			return false;
		}
		if (emergency && !BeeExitFits(a, vector))
		{
			Vector3 vector2 = MinecraftBlockWorld.CellOrigin(a.beeHiveCell) + new Vector3(0.5f, 0.5f - a.Height / 2f, 0.5f) * motor.unitsPerBlock;
			Vector3[] array = new Vector3[5]
			{
				Vector3.right,
				Vector3.left,
				Vector3.forward,
				Vector3.back,
				Vector3.up
			};
			foreach (Vector3 vector3 in array)
			{
				if (BeeExitFits(a, vector2 + vector3 * motor.unitsPerBlock))
				{
					vector = vector2 + vector3 * motor.unitsPerBlock;
					break;
				}
			}
		}
		if (!emergency && a.beeNectar && IsBeeHive(beeHive))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(beeHive.state);
			dictionary["honey_level"] = Mathf.Min(5, HiveHoney(beeHive) + ((UnityEngine.Random.Range(0, 100) != 0) ? 1 : 2)).ToString();
			GetComponent<MinecraftBlockWorld>().UpdatePlacedState(beeHive, dictionary);
			a.beeNectar = false;
			a.beePollination = 0;
		}
		a.beeStored = false;
		a.beeHiveTicks = 0;
		a.beeHiveCooldown = 400;
		a.health.transform.position = vector;
		a.motionReady = false;
		a.specialVelocity = Vector3.zero;
		a.health.gameObject.SetActive(value: true);
		ResetInterpolation(a);
		if (anger && !manager.isCreative && !manager.isSpectator)
		{
			a.HasPlayerTarget = true;
			a.wildAngryTicks = UnityEngine.Random.Range(400, 781);
		}
		a.beeHive = null;
		MinecraftAudio.PlayAt("block.beehive.exit", vector);
		MinecraftSculk.Emit(11, vector, player: false, sneaking: false, a.health);
		return true;
	}

	private bool TickBeeHive(Actor a)
	{
		if (a.beeHiveCooldown > 0)
		{
			a.beeHiveCooldown--;
		}
		if (a.beeStored)
		{
			a.beeHiveTicks++;
			if (!IsBeeHive(a.beeHive) || !a.beeHive.gameObject.activeInHierarchy)
			{
				ReleaseHiveBee(a, emergency: true, anger: false);
				return true;
			}
			if (UnityEngine.Random.value < 0.005f)
			{
				MinecraftAudio.PlayAt("block.beehive.work", a.beeHive.transform.position);
			}
			if (a.beeHiveTicks > a.beeHiveMinimum)
			{
				ReleaseHiveBee(a, emergency: false, anger: false);
			}
			return true;
		}
		if (a.beeHiveCooldown > 0 || a.beeStung || a.wildAngryTicks > 0 || a.HasPlayerTarget || a.mobTarget != null || a.animalLoveTicks > 0 || MinecraftLeads.IsLeashed(a.health) || a.health.IsMounted)
		{
			return false;
		}
		if (!a.beeNectar && !HiveNight())
		{
			return false;
		}
		if (a.beeHive != null && (!IsBeeHive(a.beeHive) || actors.Count((Actor n) => n.beeStored && n.beeHive == a.beeHive) >= 3))
		{
			a.beeHive = null;
		}
		if (a.beeHive == null && --a.beeHiveSearch <= 0)
		{
			a.beeHiveSearch = 200;
			float num = 400f * motor.unitsPerBlock * motor.unitsPerBlock;
			foreach (MinecraftPlacedBlock b in GetComponent<MinecraftBlockWorld>().PlacedBlocks)
			{
				if (IsBeeHive(b) && actors.Count((Actor n) => n.beeStored && n.beeHive == b) < 3)
				{
					float sqrMagnitude = (b.transform.position - a.health.FeetPosition).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						a.beeHive = b;
						a.beeHiveCell = b.cell;
					}
				}
			}
		}
		if (a.beeHive == null)
		{
			return false;
		}
		Vector3 vector = BeeHiveExit(a, a.beeHive);
		if (!BeeExitFits(a, vector))
		{
			a.beeHive = null;
			a.beeHiveSearch = 200;
			return false;
		}
		a.Goal = "enter_hive";
		if ((vector - a.health.FeetPosition).sqrMagnitude < 0.49f * motor.unitsPerBlock * motor.unitsPerBlock)
		{
			EnterBeeHive(a, a.beeHive);
		}
		else
		{
			WildFly(a, vector, 0.6f);
		}
		return true;
	}

	public bool TryUseBeeHive(MinecraftPlacedBlock hive, int requestedSlot = -1)
	{
		if (!IsBeeHive(hive) || HiveHoney(hive) < 5)
		{
			return false;
		}
		int slot = ((requestedSlot >= 0) ? requestedSlot : inventory.selected);
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2.id != "minecraft:shears" && slot2.id != "minecraft:glass_bottle")
		{
			return false;
		}
		if (slot2.id == "minecraft:shears")
		{
			MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack("honeycomb", 3), hive.transform.position + Vector3.one * 0.5f * motor.unitsPerBlock);
			if (!manager.isCreative)
			{
				inventory.DamageSlot(slot, 1);
			}
			MinecraftAudio.PlayAt("block.beehive.shear", hive.transform.position);
		}
		else
		{
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			MinecraftItemStack minecraftItemStack = new MinecraftItemStack("honey_bottle");
			if (inventory.GetSlot(slot).IsEmpty)
			{
				inventory.SetSlotFromCommand(slot, minecraftItemStack);
			}
			else if (!manager.isCreative || !inventory.slots.Any((MinecraftItemStack n) => n != null && !n.IsEmpty && n.id == "minecraft:honey_bottle"))
			{
				int num = inventory.Add(minecraftItemStack);
				if (num > 0)
				{
					minecraftItemStack.count = num;
					MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, base.transform.position);
				}
			}
			MinecraftAudio.PlayAt("item.bottle.fill", hive.transform.position);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(hive.state);
		dictionary["honey_level"] = "0";
		GetComponent<MinecraftBlockWorld>().UpdatePlacedState(hive, dictionary);
		motor.TriggerSwing();
		if (!HiveSmoked(hive.cell))
		{
			bool flag = actors.Any((Actor a) => a.beeStored && a.beeHive == hive);
			Actor[] array = actors.ToArray();
			foreach (Actor actor in array)
			{
				if (actor.definition.id == "minecraft:bee" && actor.health != null)
				{
					if (actor.beeStored && actor.beeHive == hive)
					{
						ReleaseHiveBee(actor, emergency: true, anger: true);
					}
					else if (flag && actor.health.IsAvailable && !actor.beeStung && !manager.isCreative && !manager.isSpectator && (actor.health.FeetPosition - hive.transform.position).sqrMagnitude < 64f * motor.unitsPerBlock * motor.unitsPerBlock)
					{
						actor.HasPlayerTarget = true;
						actor.wildAngryTicks = UnityEngine.Random.Range(400, 781);
					}
				}
			}
		}
		return true;
	}

	public void CollectHiveDrops(MinecraftPlacedBlock hive, List<MinecraftItemStack> drops, bool silkTouch)
	{
		if (!IsBeeHive(hive))
		{
			return;
		}
		Actor[] array = actors.Where((Actor a) => a.beeStored && a.beeHive == hive).ToArray();
		if (silkTouch)
		{
			string text = JsonUtility.ToJson(new HiveData
			{
				occupants = array.Select((Actor a) => new HiveOccupant
				{
					ticks_in_hive = a.beeHiveTicks,
					min_ticks_in_hive = a.beeHiveMinimum,
					entity_data = new HiveBeeEntity
					{
						Health = a.health.Health,
						Age = a.growingAge,
						HasNectar = a.beeNectar,
						HasStung = a.beeStung,
						CustomName = a.health.CustomName,
						CustomNameVisible = a.health.CustomNameVisible,
						PersistenceRequired = a.health.PersistenceRequired
					}
				}).ToArray()
			});
			int num = text.IndexOf('[');
			int num2 = text.LastIndexOf(']');
			string value = ((num >= 0) ? text.Substring(num, num2 - num + 1) : "[]");
			foreach (MinecraftItemStack drop in drops)
			{
				if (drop.id == hive.blockId)
				{
					drop.components["minecraft:bees"] = value;
					drop.components["minecraft:block_state"] = "{\"honey_level\":\"" + HiveHoney(hive) + "\"}";
				}
			}
			Actor[] array2 = array;
			foreach (Actor actor in array2)
			{
				Remove(actor.health);
			}
		}
		else
		{
			Actor[] array2 = array;
			foreach (Actor a2 in array2)
			{
				ReleaseHiveBee(a2, emergency: true, !HiveSmoked(hive.cell));
			}
		}
	}

	public void OnBeeHivePlaced(MinecraftPlacedBlock hive, MinecraftItemStack item)
	{
		if (!IsBeeHive(hive) || item == null)
		{
			return;
		}
		if (item.components.TryGetValue("minecraft:block_state", out var value))
		{
			Match match = Regex.Match(value, "honey_level[\\\"']?\\s*:\\s*[\\\"']?([0-5])");
			if (match.Success)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(hive.state);
				dictionary["honey_level"] = match.Groups[1].Value;
				GetComponent<MinecraftBlockWorld>().UpdatePlacedState(hive, dictionary);
			}
		}
		if (!item.components.TryGetValue("minecraft:bees", out var value2))
		{
			return;
		}
		HiveData hiveData;
		try
		{
			hiveData = JsonUtility.FromJson<HiveData>("{\"occupants\":" + value2 + "}");
		}
		catch (ArgumentException)
		{
			return;
		}
		if (hiveData?.occupants == null)
		{
			return;
		}
		foreach (HiveOccupant item2 in hiveData.occupants.Take(3))
		{
			if (item2?.entity_data != null && actors.Count < 256)
			{
				HiveBeeEntity entity_data = item2.entity_data;
				Actor actor;
				try
				{
					actor = FindActor(Summon("bee", hive.transform.position, initialize: false).GetComponent<MinecraftNpcHealth>());
				}
				catch (MinecraftCommandException)
				{
					continue;
				}
				actor.growingAge = entity_data.Age;
				RefreshAge(actor);
				actor.health.SetConvertedHealth(entity_data.Health);
				actor.health.SetCustomName(entity_data.CustomName, entity_data.CustomNameVisible);
				actor.health.PersistenceRequired = entity_data.PersistenceRequired;
				actor.beeNectar = entity_data.HasNectar;
				actor.beeStung = entity_data.HasStung;
				EnterBeeHive(actor, hive);
				actor.beeHiveTicks = item2.ticks_in_hive;
				actor.beeHiveMinimum = ((item2.min_ticks_in_hive > 0) ? item2.min_ticks_in_hive : (actor.beeNectar ? 2400 : 600));
			}
		}
	}

	public static bool IsBoss(string id)
	{
		if (!(id == "minecraft:wither"))
		{
			return id == "minecraft:ender_dragon";
		}
		return true;
	}

	public void InitializeBoss(Actor a)
	{
		if (IsBoss(a.definition.id))
		{
			a.health.knockbackResistance = 1f;
			if (a.definition.id == "minecraft:ender_dragon")
			{
				InitializeDragon(a);
			}
			if (GetComponent<MinecraftBossBars>() == null)
			{
				base.gameObject.AddComponent<MinecraftBossBars>();
			}
		}
	}

	public bool TickBoss(Actor a)
	{
		if (a.definition.id == "minecraft:wither")
		{
			TickWither(a);
			return true;
		}
		if (a.definition.id == "minecraft:ender_dragon")
		{
			TickDragon(a);
			return true;
		}
		return false;
	}

	public void RenderBoss(Actor a, float alpha)
	{
		RenderDragonCrystal(a, alpha);
		if (IsBoss(a.definition.id) && a.pose != null)
		{
			a.pose.AnimateBoss(a, (float)(a.age - 1) + alpha);
		}
	}

	public bool FilterBossDamage(MinecraftNpcHealth health, ref float amount, string type, Vector3? source, bool player, MinecraftNpcHealth attacker = null)
	{
		Actor actor = FindActor(health);
		if (actor == null || !IsBoss(actor.definition.id))
		{
			return true;
		}
		MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(type);
		if (actor.definition.id == "minecraft:ender_dragon")
		{
			return FilterDragonDamage(actor, ref amount, type, source, player, attacker);
		}
		if ((definition != null && definition.Has("wither_immune_to")) || (attacker != null && (attacker.EntityId == "minecraft:wither" || attacker.undead)))
		{
			return false;
		}
		if (actor.witherInvul > 0 && (definition == null || !definition.Has("bypasses_invulnerability")))
		{
			return false;
		}
		if (actor.WitherPowered)
		{
			switch (type)
			{
			case "minecraft:arrow":
			case "minecraft:trident":
			case "minecraft:wind_charge":
				return false;
			}
		}
		if (actor.witherBreak <= 0)
		{
			actor.witherBreak = 20;
		}
		actor.witherIdle[0] += 3;
		actor.witherIdle[1] += 3;
		return true;
	}

	public void OnBossDamaged(MinecraftNpcHealth health, string type, Vector3? source, bool player, MinecraftNpcHealth attacker = null)
	{
		Actor actor = FindActor(health);
		if (actor == null)
		{
			return;
		}
		if (actor.definition.id == "minecraft:wither")
		{
			if (player && !manager.isCreative && !manager.isSpectator)
			{
				actor.witherPlayers[0] = true;
				actor.witherTargets[0] = null;
			}
			else if (attacker != null && ValidWitherNpc(attacker, actor))
			{
				actor.witherPlayers[0] = false;
				actor.witherTargets[0] = attacker;
			}
		}
		else if (actor.definition.id == "minecraft:ender_dragon" && actor.DragonSitting)
		{
			actor.dragonSittingDamage += Mathf.Max(0f, actor.dragonHealthBefore - health.Health);
			if (actor.dragonSittingDamage > health.MaxHealth * 0.25f)
			{
				SetDragonPhase(actor, 4);
			}
		}
	}

	private static bool ValidWitherNpc(MinecraftNpcHealth n, Actor a)
	{
		if (n != null && n != a.health && n.IsAvailable && !n.undead)
		{
			return n.EntityId != "minecraft:wither";
		}
		return false;
	}

	private bool WitherTargetValid(Actor a, int head, float range)
	{
		Vector3 vector;
		if (a.witherPlayers[head])
		{
			if (!BossPlayerAvailable)
			{
				return false;
			}
			vector = base.transform.position;
		}
		else
		{
			if (!ValidWitherNpc(a.witherTargets[head], a))
			{
				return false;
			}
			vector = a.witherTargets[head].FeetPosition;
		}
		return (vector - a.health.FeetPosition).sqrMagnitude <= range * range * motor.unitsPerBlock * motor.unitsPerBlock;
	}

	private Vector3 WitherTargetPoint(Actor a, int head, bool eye = false)
	{
		if (a.witherPlayers[head])
		{
			return base.transform.position + Vector3.up * (eye ? (motor.EyeHeight * 0.5f) : 0f) * motor.unitsPerBlock;
		}
		MinecraftNpcHealth minecraftNpcHealth = a.witherTargets[head];
		return minecraftNpcHealth.FeetPosition + Vector3.up * (eye ? (minecraftNpcHealth.BodyBounds.size.y * 0.425f) : 0f);
	}

	private void SelectWitherTarget(Actor a, int head, float range, bool random)
	{
		a.witherPlayers[head] = false;
		a.witherTargets[head] = null;
		float num = range * range * motor.unitsPerBlock * motor.unitsPerBlock;
		int num2 = 0;
		if (BossPlayerAvailable && (base.transform.position - a.health.FeetPosition).sqrMagnitude <= num && BossCanSee(WitherHead(a, head), PlayerBounds().center))
		{
			a.witherPlayers[head] = true;
			num = (random ? num : (base.transform.position - a.health.FeetPosition).sqrMagnitude);
			num2++;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (ValidWitherNpc(item, a) && !((item.FeetPosition - a.health.FeetPosition).sqrMagnitude > num) && (head <= 0 || !(Mathf.Abs(item.FeetPosition.y - a.health.FeetPosition.y) > 8f * motor.unitsPerBlock)) && BossCanSee(WitherHead(a, head), item.BodyBounds.center) && (!random || UnityEngine.Random.Range(0, ++num2) == 0))
			{
				a.witherPlayers[head] = false;
				a.witherTargets[head] = item;
				if (!random)
				{
					num = (item.FeetPosition - a.health.FeetPosition).sqrMagnitude;
				}
			}
		}
	}

	public Vector3 WitherHead(Actor a, int index)
	{
		Vector3 result = a.health.FeetPosition + Vector3.up * ((index == 0) ? 3f : 2.2f) * motor.unitsPerBlock;
		if (index > 0)
		{
			result += a.health.transform.right * ((index == 1) ? 1.3f : (-1.3f)) * motor.unitsPerBlock;
		}
		return result;
	}

	private bool BossCanSee(Vector3 from, Vector3 to)
	{
		Vector3 vector = to - from;
		RaycastHit nearest;
		return !MinecraftLargeFireball.RaycastSolid(motor, new Ray(from, vector.normalized), vector.magnitude, out nearest);
	}

	private void TickWither(Actor a)
	{
		if (a.witherInvul > 0)
		{
			a.Goal = "wither_spawn";
			a.witherInvul--;
			a.specialVelocity *= 0.6f;
			if (a.age % 10 == 0)
			{
				a.health.Heal(10f);
			}
			if (a.witherInvul == 0)
			{
				MinecraftExplosives.Explode(WitherHead(a, 0), 7f, a.health.gameObject, MinecraftCommandRules.GetBool("mob_griefing"));
				MinecraftAudio.PlayAt("entity.wither.spawn", a.health.FeetPosition, 10f);
			}
		}
		else
		{
			if (!WitherTargetValid(a, 0, 40f))
			{
				SelectWitherTarget(a, 0, 40f, random: false);
			}
			bool flag = WitherTargetValid(a, 0, 40f);
			a.HasPlayerTarget = flag && a.witherPlayers[0];
			a.Goal = (flag ? "wither_attack" : "wither_fly");
			a.specialVelocity.y *= 0.6f;
			if (flag)
			{
				Vector3 vector = (WitherTargetPoint(a, 0) - a.health.FeetPosition) / motor.unitsPerBlock;
				if (vector.y > 0f || (!a.WitherPowered && vector.y > -5f))
				{
					a.specialVelocity.y = Mathf.Max(0f, a.specialVelocity.y);
					a.specialVelocity.y += 0.3f - a.specialVelocity.y * 0.6f;
				}
				Vector3 vector2 = new Vector3(vector.x, 0f, vector.z);
				if (vector2.sqrMagnitude > 9f)
				{
					vector2.Normalize();
					a.specialVelocity.x += vector2.x * 0.3f - a.specialVelocity.x * 0.6f;
					a.specialVelocity.z += vector2.z * 0.3f - a.specialVelocity.z * 0.6f;
				}
				if (a.attackCooldown <= 0 && vector.sqrMagnitude <= 400f && BossCanSee(WitherHead(a, 0), WitherTargetPoint(a, 0, eye: true)))
				{
					ShootWither(a, 0, WitherTargetPoint(a, 0, eye: true), UnityEngine.Random.value < 0.001f);
					a.attackCooldown = 40;
				}
			}
			else if (a.age % 40 == 0)
			{
				a.specialVelocity += new Vector3(UnityEngine.Random.Range(-0.12f, 0.12f), UnityEngine.Random.Range(-0.06f, 0.06f), UnityEngine.Random.Range(-0.12f, 0.12f));
			}
			for (int i = 1; i <= 2; i++)
			{
				int num = i - 1;
				if (a.age >= a.witherNext[num])
				{
					a.witherNext[num] = a.age + 10 + UnityEngine.Random.Range(0, 10);
					if ((stats.difficulty == MinecraftPlayerStats.Difficulty.Normal || stats.difficulty == MinecraftPlayerStats.Difficulty.Hard) && a.witherIdle[num]++ > 15)
					{
						ShootWither(a, i, a.health.FeetPosition + new Vector3(UnityEngine.Random.Range(-10f, 10f), UnityEngine.Random.Range(-5f, 5f), UnityEngine.Random.Range(-10f, 10f)) * motor.unitsPerBlock, dangerous: true);
						a.witherIdle[num] = 0;
					}
					if (WitherTargetValid(a, i, 30f) && BossCanSee(WitherHead(a, i), WitherTargetPoint(a, i, eye: true)))
					{
						ShootWither(a, i, WitherTargetPoint(a, i, eye: true), dangerous: false);
						a.witherNext[num] = a.age + 40 + UnityEngine.Random.Range(0, 20);
						a.witherIdle[num] = 0;
					}
					else
					{
						SelectWitherTarget(a, i, 20f, random: true);
					}
				}
			}
			if (a.witherBreak > 0 && --a.witherBreak == 0 && MinecraftCommandRules.GetBool("mob_griefing"))
			{
				DestroyBossBlocks(new Bounds(a.health.FeetPosition + Vector3.up * 1.75f * motor.unitsPerBlock, new Vector3(3f, 4f, 3f) * motor.unitsPerBlock), "wither_immune", drops: true);
			}
			if (a.age % 20 == 0)
			{
				a.health.Heal(1f);
			}
			MoveBossColliding(a);
		}
		Vector3 forward = new Vector3(a.specialVelocity.x, 0f, a.specialVelocity.z);
		if (forward.sqrMagnitude > 0.05f)
		{
			a.health.transform.rotation = Quaternion.LookRotation(forward);
		}
		a.body.rotation = Quaternion.identity;
		for (int j = 1; j <= 2; j++)
		{
			int num2 = j - 1;
			float target = a.health.transform.eulerAngles.y;
			float target2 = a.WitherHeadPitch[num2];
			if (WitherTargetValid(a, j, 30f))
			{
				Vector3 vector3 = WitherTargetPoint(a, j, eye: true) - WitherHead(a, j);
				target = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
				target2 = (0f - Mathf.Atan2(vector3.y, new Vector2(vector3.x, vector3.z).magnitude)) * 57.29578f;
			}
			a.WitherHeadYaw[num2] = Mathf.MoveTowardsAngle(a.WitherHeadYaw[num2], target, 10f);
			a.WitherHeadPitch[num2] = Mathf.MoveTowardsAngle(a.WitherHeadPitch[num2], target2, 40f);
		}
		for (int k = 0; k < 3; k++)
		{
			Vector3 position = WitherHead(a, k) + UnityEngine.Random.insideUnitSphere * 0.3f * motor.unitsPerBlock;
			MinecraftVisualEffects.SourceParticle("smoke", position, Vector3.zero);
			if (a.WitherPowered && UnityEngine.Random.Range(0, 4) == 0)
			{
				MinecraftVisualEffects.SourceParticle("entity_effect", position, Vector3.zero, 0, new Color(0.7f, 0.7f, 0.5f));
			}
			if (a.witherInvul > 0)
			{
				MinecraftVisualEffects.SourceParticle("entity_effect", a.health.FeetPosition + new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.value * 3.3f, UnityEngine.Random.Range(-1f, 1f)) * motor.unitsPerBlock, Vector3.zero, 0, new Color(0.7f, 0.7f, 0.9f));
			}
		}
		if (UnityEngine.Random.Range(0, 1000) < a.witherAmbient++)
		{
			a.witherAmbient = -120;
			MinecraftAudio.PlayAt("entity.wither.ambient", a.health.FeetPosition, 4f);
		}
	}

	private void ShootWither(Actor a, int head, Vector3 target, bool dangerous)
	{
		Vector3 vector = WitherHead(a, head);
		SpawnBossProjectile("minecraft:wither_skull", vector, (target - vector).normalized, a.health, dangerous);
		MinecraftAudio.PlayAt("entity.wither.shoot", vector, 2f);
	}

	private void MoveBossColliding(Actor a)
	{
		if (motor.World != null)
		{
			PrepareMotion(a);
			DVec dVec = new DVec(a.specialVelocity.x, a.specialVelocity.y, a.specialVelocity.z);
			bossShapes.Clear();
			motor.World.GetShapes(a.motionBox.Expand(dVec), bossShapes);
			DVec dVec2 = MinecraftPhysics.Resolve(a.motionBox, dVec, bossShapes);
			if (dVec2.x != dVec.x)
			{
				a.specialVelocity.x = 0f;
			}
			if (dVec2.y != dVec.y)
			{
				a.specialVelocity.y = 0f;
			}
			if (dVec2.z != dVec.z)
			{
				a.specialVelocity.z = 0f;
			}
			a.motionPosition += dVec2;
			a.motionBox = a.motionBox.Move(dVec2);
			a.health.transform.position = (a.lastMotionPosition = motor.ToWorld(a.motionPosition));
			a.specialVelocity *= 0.91f;
			a.fallDistance = 0f;
		}
	}

	public MinecraftBossProjectile SpawnBossProjectile(string id, Vector3 feet, Vector3 direction, MinecraftNpcHealth source = null, bool dangerous = false)
	{
		GameObject obj = new GameObject("Minecraft " + id);
		obj.transform.SetParent(root.transform, worldPositionStays: false);
		MinecraftBossProjectile minecraftBossProjectile = obj.AddComponent<MinecraftBossProjectile>();
		minecraftBossProjectile.Initialize(this, manager, id, feet, direction, source, dangerous);
		bossProjectiles.Add(minecraftBossProjectile);
		return minecraftBossProjectile;
	}

	public void TickBossProjectiles()
	{
		for (int num = bossProjectiles.Count - 1; num >= 0; num--)
		{
			MinecraftBossProjectile minecraftBossProjectile = bossProjectiles[num];
			if (minecraftBossProjectile == null || minecraftBossProjectile.Discarded)
			{
				bossProjectiles.RemoveAt(num);
			}
			else
			{
				minecraftBossProjectile.Tick();
			}
		}
	}

	public void RenderBossProjectiles()
	{
		foreach (MinecraftBossProjectile bossProjectile in bossProjectiles)
		{
			if (bossProjectile != null && !bossProjectile.Discarded)
			{
				bossProjectile.Render(motor.RenderAlpha);
			}
		}
	}

	public void ClearBossProjectiles()
	{
		foreach (MinecraftBossProjectile bossProjectile in bossProjectiles)
		{
			if (bossProjectile != null)
			{
				bossProjectile.Discard();
			}
		}
		bossProjectiles.Clear();
	}

	public void OnWitherHeadPlaced(MinecraftPlacedBlock head)
	{
		if (constructingWither || !active || stats.difficulty == MinecraftPlayerStats.Difficulty.Peaceful || head == null || !IsWitherSkull(head.blockId))
		{
			return;
		}
		MinecraftBlockWorld world = GetComponent<MinecraftBlockWorld>();
		Vector3Int[] array = new Vector3Int[2]
		{
			Vector3Int.right,
			Vector3Int.forward
		};
		foreach (Vector3Int vector3Int in array)
		{
			for (int j = -1; j <= 1; j++)
			{
				Vector3Int vector3Int2 = head.cell + vector3Int * j;
				Vector3Int[] array2 = new Vector3Int[7]
				{
					vector3Int2 - vector3Int,
					vector3Int2,
					vector3Int2 + vector3Int,
					vector3Int2 + Vector3Int.down - vector3Int,
					vector3Int2 + Vector3Int.down,
					vector3Int2 + Vector3Int.down + vector3Int,
					vector3Int2 + Vector3Int.down * 2
				};
				if (array2.Take(3).Any((Vector3Int c) => !IsWitherSkull(world.BlockAt(c)?.blockId)) || array2.Skip(3).Any((Vector3Int c) => !MinecraftBlockCatalog.HasTag(world.BlockAt(c)?.blockId ?? "minecraft:air", "wither_summon_base_blocks")) || !GolemPatternAir(vector3Int2 + Vector3Int.down * 2 - vector3Int, world) || !GolemPatternAir(vector3Int2 + Vector3Int.down * 2 + vector3Int, world))
				{
					continue;
				}
				constructingWither = true;
				MinecraftPlacedBlock[] array3 = array2.Select(world.BlockAt).ToArray();
				Dictionary<string, string>[] array4 = array3.Select((MinecraftPlacedBlock b) => new Dictionary<string, string>(b.state)).ToArray();
				string[] array5 = array3.Select((MinecraftPlacedBlock b) => b.blockId).ToArray();
				int num = 0;
				GameObject gameObject = null;
				try
				{
					for (int k = 0; k < array3.Length; k++)
					{
						if (!world.RemoveForPriming(array3[k], dropContents: false))
						{
							throw new InvalidOperationException("Wither pattern changed");
						}
						num++;
					}
					gameObject = Summon("minecraft:wither", MinecraftBlockWorld.CellOrigin(vector3Int2 + Vector3Int.down * 2) + new Vector3(0.5f, 0.55f, 0.5f) * motor.unitsPerBlock, initialize: false);
					Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
					actor.witherInvul = 220;
					actor.health.SetBossHealth(100f);
					gameObject.transform.rotation = Quaternion.LookRotation((vector3Int == Vector3Int.right) ? Vector3.forward : Vector3.right);
					ResetInterpolation(actor);
					return;
				}
				catch (Exception ex)
				{
					if (gameObject != null)
					{
						Remove(gameObject.GetComponent<MinecraftNpcHealth>());
					}
					for (int l = 0; l < num; l++)
					{
						world.PlaceFromFalling(array2[l], array5[l], array4[l]);
					}
					Debug.LogError("Wither construction restored: " + ex);
					return;
				}
				finally
				{
					constructingWither = false;
				}
			}
		}
	}

	private static bool IsWitherSkull(string id)
	{
		if (!(id == "minecraft:wither_skeleton_skull"))
		{
			return id == "minecraft:wither_skeleton_wall_skull";
		}
		return true;
	}

	public void SetWitherInvulnerable(MinecraftNpcHealth npc, int ticks)
	{
		Actor actor = FindActor(npc);
		if (actor != null && actor.definition.id == "minecraft:wither")
		{
			actor.witherInvul = Math.Max(0, ticks);
		}
	}

	public bool DestroyBossBlocks(Bounds area, string immune, bool drops)
	{
		if (!MinecraftCommandRules.GetBool("mob_griefing"))
		{
			return false;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Dictionary<string, MinecraftBlockWorld.Target> dictionary = new Dictionary<string, MinecraftBlockWorld.Target>();
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(area.min);
		Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(area.max);
		int num = 0;
		for (int i = vector3Int.x; i <= vector3Int2.x; i++)
		{
			if (num >= 4096)
			{
				break;
			}
			for (int j = vector3Int.y; j <= vector3Int2.y; j++)
			{
				if (num >= 4096)
				{
					break;
				}
				for (int k = vector3Int.z; k <= vector3Int2.z; k++)
				{
					if (num++ >= 4096)
					{
						break;
					}
					Vector3Int vector3Int3 = new Vector3Int(i, j, k);
					MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int3);
					if (minecraftPlacedBlock != null && !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, immune) && (immune != "dragon_immune" || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "dragon_transparent")))
					{
						Vector3Int vector3Int4 = vector3Int3;
						dictionary["placed:" + vector3Int4.ToString()] = new MinecraftBlockWorld.Target
						{
							placed = minecraftPlacedBlock,
							itemId = minecraftPlacedBlock.blockId,
							bounds = new Bounds(MinecraftBlockWorld.CellOrigin(vector3Int3) + Vector3.one * motor.unitsPerBlock * 0.5f, Vector3.one * motor.unitsPerBlock)
						};
					}
				}
			}
		}
		Collider[] array = Physics.OverlapBox(area.center, area.extents, Quaternion.identity, -1, QueryTriggerInteraction.Ignore);
		foreach (Collider collider in array)
		{
			if (motor.IsSelf(collider) || collider.GetComponentInParent<MinecraftNpcHealth>() != null || collider.GetComponentInParent<MinecraftPlacedBlock>() != null)
			{
				continue;
			}
			Vector3 point = Vector3.Max(area.min, collider.bounds.min);
			Vector3 point2 = Vector3.Min(area.max, collider.bounds.max);
			Vector3Int vector3Int5 = MinecraftBlockWorld.WorldCell(point);
			Vector3Int vector3Int6 = MinecraftBlockWorld.WorldCell(point2);
			for (int m = vector3Int5.x; m <= vector3Int6.x; m++)
			{
				for (int n = vector3Int5.y; n <= vector3Int6.y; n++)
				{
					for (int num2 = vector3Int5.z; num2 <= vector3Int6.z; num2++)
					{
						Vector3 vector = MinecraftBlockWorld.CellOrigin(new Vector3Int(m, n, num2)) + Vector3.one * motor.unitsPerBlock * 0.5f;
						Vector3[] array2 = new Vector3[6]
						{
							Vector3.up,
							Vector3.down,
							Vector3.left,
							Vector3.right,
							Vector3.forward,
							Vector3.back
						};
						foreach (Vector3 vector2 in array2)
						{
							if (collider.Raycast(new Ray(vector - vector2 * 0.51f * motor.unitsPerBlock, vector2), out var hitInfo, 1.02f * motor.unitsPerBlock) && component.TryGetBlastTarget(hitInfo, out var selected) && !MinecraftBlockCatalog.HasTag(selected.itemId, immune))
							{
								dictionary[selected.Key] = selected;
							}
						}
					}
				}
			}
		}
		bool flag = false;
		foreach (MinecraftBlockWorld.Target value in dictionary.Values)
		{
			flag |= component.BreakByExplosion(value, drops ? 1f : float.PositiveInfinity);
		}
		if (flag)
		{
			Physics.SyncTransforms();
			motor.RefreshWorld();
		}
		return flag;
	}

	private void BreezePose(Actor a, string pose)
	{
		if (!(a.BreezePose == pose))
		{
			if (a.BreezePose == "slide")
			{
				a.BreezeSlideBackStart = a.age;
			}
			a.BreezePose = pose;
			a.BreezePoseStart = a.age;
		}
	}

	private bool TickBreeze(Actor a)
	{
		if (a.definition.id != "minecraft:breeze")
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (a.breezeJumpCooldown > 0)
		{
			a.breezeJumpCooldown--;
		}
		if (a.breezeShootCooldown > 0)
		{
			a.breezeShootCooldown--;
		}
		if (a.breezeShootMemory > 0)
		{
			a.breezeShootMemory--;
		}
		if (--a.breezeWhirl <= 0)
		{
			a.breezeWhirl = UnityEngine.Random.Range(1, 81);
			MinecraftAudio.PlayAt("entity.breeze.whirl", feetPosition, 0.8f + 0.2f * UnityEngine.Random.value, 0.7f + 0.4f * UnityEngine.Random.value);
		}
		if (a.HasPlayerTarget && (manager.isCreative || manager.isSpectator || stats.IsDead || Vector3.Distance(feetPosition, base.transform.position) > 24f * unitsPerBlock))
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable || Vector3.Distance(feetPosition, a.mobTarget.health.FeetPosition) > 24f * unitsPerBlock))
		{
			a.mobTarget = null;
		}
		if (!RaidHasTarget(a) && a.age % 20 == 0)
		{
			if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && Vector3.Distance(feetPosition, base.transform.position) < 24f * unitsPerBlock && Visible(a, PlayerBounds().center))
			{
				a.HasPlayerTarget = true;
			}
			else
			{
				float num = 576f * unitsPerBlock * unitsPerBlock;
				foreach (Actor actor in actors)
				{
					if (actor.definition.id == "minecraft:iron_golem" && actor.health != null && actor.health.IsAvailable && Visible(a, actor.health.BodyBounds.center))
					{
						float sqrMagnitude = (actor.health.FeetPosition - feetPosition).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							a.mobTarget = actor;
						}
					}
				}
			}
		}
		bool flag = RaidHasTarget(a);
		if (flag)
		{
			if (Visible(a, RaidTargetEye(a)))
			{
				a.unseenTicks = 0;
			}
			else if (++a.unseenTicks > 100)
			{
				a.HasPlayerTarget = false;
				a.mobTarget = null;
				flag = false;
			}
		}
		MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
		a.FluidKind = mobFluid.kind;
		a.FluidDepth = (float)mobFluid.depth;
		if (flag && (a.health.IsMounted || mobFluid.kind == "water" || a.health.Amplifier("levitation") >= 0))
		{
			a.breezeShootMemory = 60;
		}
		if (a.BreezePose == "shoot")
		{
			if (--a.breezeTimer == 4 && flag)
			{
				Vector3 vector = feetPosition + Vector3.up * (a.Height / 2f + 0.3f) * unitsPerBlock;
				Vector3 vector2 = RaidTargetFeet(a);
				float num2 = (a.HasPlayerTarget ? ((float)motor.Simulation.Height) : a.mobTarget.Height);
				vector2.y += num2 * 0.3f * unitsPerBlock;
				combat.LaunchMobPotion(a.health, new MinecraftItemStack("wind_charge"), new Ray(vector, (vector2 - vector).normalized), 0.7f, 5 - (int)stats.difficulty * 4);
				MinecraftAudio.PlayAt("entity.breeze.shoot", feetPosition, 1.5f);
			}
			if (a.breezeTimer <= 0 || !flag)
			{
				a.breezeShootCooldown = 10;
				a.breezeShootMemory = 0;
				BreezePose(a, "idle");
			}
			if (!a.health.IsMounted)
			{
				Move(a, Vector3.zero, 0f);
			}
		}
		else if (a.BreezePose == "inhale")
		{
			if (--a.breezeTimer <= 0)
			{
				a.vx = a.breezeJumpVelocity.x;
				a.vz = a.breezeJumpVelocity.z;
				a.vertical = a.breezeJumpVelocity.y;
				a.grounded = false;
				BreezePose(a, "jump");
				a.breezeTimer = 200;
				MinecraftAudio.PlayAt("entity.breeze.jump", feetPosition);
			}
			else
			{
				Move(a, Vector3.zero, 0f);
			}
		}
		else if (a.BreezePose == "jump")
		{
			if (!a.health.PhysicsOwnsMotion)
			{
				PrepareMotion(a);
				DVec dVec = new DVec(a.vx, a.vertical, a.vz);
				shulkerShapes.Clear();
				motor.World.GetShapes(a.motionBox.Expand(dVec), shulkerShapes);
				DVec dVec2 = MinecraftPhysics.Resolve(a.motionBox, dVec, shulkerShapes);
				a.grounded = dVec.y < 0.0 && dVec2.y != dVec.y;
				if (dVec2.x != dVec.x)
				{
					a.vx = 0f;
				}
				if (dVec2.z != dVec.z)
				{
					a.vz = 0f;
				}
				if (dVec2.y != dVec.y)
				{
					a.vertical = 0f;
				}
				a.motionPosition += dVec2;
				a.motionBox = a.motionBox.Move(dVec2);
				a.health.transform.position = (a.lastMotionPosition = motor.ToWorld(a.motionPosition));
				a.vertical -= 0.08f;
				if (a.grounded)
				{
					float num3 = Mathf.Ceil(a.fallDistance - 3f - (float)Mathf.Max(0, a.health.Amplifier("jump_boost") + 1));
					if (num3 > 0f)
					{
						a.health.DamageByType(num3, null, "minecraft:fall", playerSource: false);
					}
					a.fallDistance = 0f;
				}
				else if (dVec2.y < 0.0)
				{
					a.fallDistance -= (float)dVec2.y;
				}
			}
			if (a.grounded || (mobFluid.kind == "water" && a.age - a.BreezePoseStart > 1) || --a.breezeTimer <= 0)
			{
				BreezePose(a, "idle");
				a.breezeJumpCooldown = ((a.health.HurtTicks > 0) ? 2 : 10);
				a.breezeShootMemory = 100;
				MinecraftAudio.PlayAt("entity.breeze.land", a.health.FeetPosition);
			}
		}
		else if (a.BreezePose == "slide")
		{
			Vector3 direction = Move(a, Direction(a, a.breezeDestination), 0.37800002f * EffectSpeed(a));
			FaceSimpleMob(a, direction);
			if (--a.breezeTimer <= 0 || (a.breezeDestination - feetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock || (direction.sqrMagnitude < 1E-07f && a.age - a.BreezePoseStart > 10))
			{
				BreezePose(a, "idle");
				if (flag)
				{
					a.breezeShootMemory = 60;
				}
			}
		}
		else
		{
			if (flag && a.breezeShootMemory > 0 && a.breezeShootCooldown == 0 && (RaidTargetFeet(a) - feetPosition).sqrMagnitude < 256f * unitsPerBlock * unitsPerBlock)
			{
				BreezePose(a, "shoot");
				a.breezeTimer = 19;
				MinecraftAudio.PlayAt("entity.breeze.inhale", feetPosition);
			}
			else if (flag && a.breezeJumpCooldown == 0 && a.grounded && TryBreezeJump(a))
			{
				BreezePose(a, "inhale");
				a.breezeTimer = 10;
				MinecraftAudio.PlayAt("entity.breeze.charge", feetPosition);
			}
			else if (!a.health.IsMounted && a.grounded && a.breezeJumpCooldown == 0 && (flag || a.age % 60 == 0))
			{
				if (flag)
				{
					Vector3 vector3 = RaidTargetFeet(a);
					float num4 = Vector3.Distance(feetPosition, vector3) / unitsPerBlock;
					if (num4 < 4f)
					{
						a.breezeDestination = BreezeDestination(a, feetPosition + (feetPosition - vector3).normalized * 5f * unitsPerBlock, 5f * unitsPerBlock);
					}
					else if (UnityEngine.Random.value < 0.5f)
					{
						a.breezeDestination = BreezeBehindTarget(a);
					}
					else
					{
						a.breezeDestination = BreezeDestination(a, feetPosition + (vector3 - feetPosition).normalized * (num4 - UnityEngine.Random.Range(4f, 8f)) * unitsPerBlock, 4f * unitsPerBlock);
					}
				}
				else
				{
					a.breezeDestination = RandomDestination(a, 10);
				}
				BreezePose(a, "slide");
				a.breezeTimer = UnityEngine.Random.Range(20, 41);
				MinecraftAudio.PlayAt("entity.breeze.slide", feetPosition);
			}
			if (!a.health.IsMounted)
			{
				Move(a, Vector3.zero, 0f);
			}
		}
		if (flag)
		{
			FaceSimpleMob(a, RaidTargetFeet(a) - a.health.FeetPosition);
		}
		a.Goal = "breeze_" + a.BreezePose;
		if (a.age % 4 == 0)
		{
			MinecraftVisualEffects.SourceParticle("gust", a.health.FeetPosition + Vector3.up * 0.1f * unitsPerBlock, Vector3.zero);
		}
		WildlifeAmbient(a);
		return true;
	}

	private Vector3 BreezeBehindTarget(Actor a)
	{
		float num = (a.HasPlayerTarget ? base.transform.eulerAngles.y : a.mobTarget.health.transform.eulerAngles.y) + 180f + SimpleGaussian() * 45f;
		Vector3 vector = new Vector3(MinecraftPhysics.Sin(num * (MathF.PI / 180f)), 0f, MinecraftPhysics.Cos(num * (MathF.PI / 180f))) * UnityEngine.Random.Range(4f, 8f) * motor.unitsPerBlock;
		return BreezeDestination(a, RaidTargetFeet(a) + vector, 4f * motor.unitsPerBlock);
	}

	private Vector3 BreezeDestination(Actor a, Vector3 destination, float radius)
	{
		if (NavMesh.SamplePosition(destination, out var hit, radius, -1) && SafeDestination(a, hit.position))
		{
			return hit.position;
		}
		if (!SafeDestination(a, destination))
		{
			return a.health.FeetPosition;
		}
		return destination;
	}

	private bool TryBreezeJump(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (Vector3.Distance(feetPosition, RaidTargetFeet(a)) <= 4f * unitsPerBlock || SampleMobFluid(a.health.BodyBounds).depth > (double)SimpleMobEyeHeight(a))
		{
			return false;
		}
		if (MinecraftLargeFireball.RaycastSolid(motor, new Ray(feetPosition + Vector3.up * 0.01f * unitsPerBlock, Vector3.up), 4.99f * unitsPerBlock, out var _))
		{
			return false;
		}
		Vector3 origin = BreezeBehindTarget(a) + Vector3.up * 10f * unitsPerBlock;
		if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(origin, Vector3.down), 20f * unitsPerBlock, out var nearest2) || nearest2.normal.y < 0.5f)
		{
			return false;
		}
		Vector3 point = nearest2.point;
		if (!Visible(a, point + Vector3.up * 0.1f * unitsPerBlock) && !Visible(a, point + Vector3.up * 4f * unitsPerBlock))
		{
			return false;
		}
		Vector3 vector = (point - feetPosition) / unitsPerBlock;
		Vector3 vector2 = new Vector3(vector.x, 0f, vector.z).normalized * 0.5f;
		vector -= vector2;
		double num = vector.x * vector.x + vector.z * vector.z;
		double num2 = Math.Sqrt(num);
		double num3 = Math.Atan2(vector.z, vector.x);
		int[] array = new int[5] { 40, 55, 60, 75, 80 };
		for (int num4 = array.Length - 1; num4 > 0; num4--)
		{
			int num5 = UnityEngine.Random.Range(0, num4 + 1);
			int num6 = array[num4];
			array[num4] = array[num5];
			array[num5] = num6;
		}
		int[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			double num7 = (double)array2[i] * Math.PI / 180.0;
			double num8 = Math.Cos(num7);
			double num9 = num * 0.08 / (num2 * Math.Sin(2.0 * num7) - (double)(2f * vector.y) * num8 * num8);
			if (!(num9 < 0.0) && !double.IsNaN(num9) && !double.IsInfinity(num9))
			{
				double num10 = Math.Sqrt(num9);
				if (!(num10 > 1.4))
				{
					Vector3 breezeJumpVelocity = new Vector3((float)(num10 * num8 * Math.Cos(num3)), (float)(num10 * Math.Sin(num7)), (float)(num10 * num8 * Math.Sin(num3))) * 0.95f;
					breezeJumpVelocity.y += breezeJumpVelocity.normalized.y * 0.1f * (float)(a.health.Amplifier("jump_boost") + 1);
					a.breezeJumpVelocity = breezeJumpVelocity;
					a.breezeDestination = point;
					return true;
				}
			}
		}
		return false;
	}

	public bool FilterBreezeDamage(MinecraftNpcHealth health, string type, MinecraftNpcHealth attacker)
	{
		if (health.EntityId != "minecraft:breeze")
		{
			return true;
		}
		if (attacker != null && attacker.EntityId == "minecraft:breeze")
		{
			return false;
		}
		if (type != "minecraft:arrow" && type != "minecraft:trident")
		{
			return type != "minecraft:thrown";
		}
		return false;
	}

	public void OnBreezeDamaged(MinecraftNpcHealth health, bool player, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(health);
		if (actor != null && !(actor.definition.id != "minecraft:breeze") && !health.IsDead && (player || (!(attacker == null) && !(attacker.EntityId != "minecraft:iron_golem"))))
		{
			actor.HasPlayerTarget = player;
			actor.mobTarget = (player ? null : WildlifeTarget(attacker));
			actor.breezeJumpCooldown = 2;
			actor.unseenTicks = 0;
		}
	}

	private bool DropBreezeLoot(Actor a)
	{
		if (a.definition.id != "minecraft:breeze")
		{
			return false;
		}
		if (a.health.RecentlyHitByPlayer)
		{
			Drop(a, "breeze_rod", UnityEngine.Random.Range(1, 3) + Mathf.FloorToInt(UnityEngine.Random.value * (float)inventory.Held.GetEnchantment("looting") + 0.5f));
		}
		return true;
	}

	private void ApplyBsodaPush(Actor actor)
	{
		MinecraftNpcHealth health = actor.health;
		if (!(health == null) && health.IsAvailable && !health.IsMounted && actor.parrotShoulder == 0 && !(actor.NativeClone != null) && !health.IsSchoolNpc && motor.World != null && !(actor.definition.id == "minecraft:ender_dragon") && !CreakingStopsMotion(health) && BsodaSparyScript.TryGetMinecraftPush(health.BodyBounds, out var velocity))
		{
			float unitsPerBlock = motor.unitsPerBlock;
			Vector3 renderPrevious = actor.renderPrevious;
			Vector3 position = health.transform.position;
			if (!((position - renderPrevious).sqrMagnitude > 16f * unitsPerBlock * unitsPerBlock))
			{
				PrepareMotion(actor);
				position = health.transform.position;
				Vector3 vector = renderPrevious + velocity * 0.05f;
				DVec dVec = new DVec((vector.x - position.x) / unitsPerBlock, 0.0, (vector.z - position.z) / unitsPerBlock);
				bsodaPushShapes.Clear();
				motor.World.GetEntityShapes(actor.motionBox.Expand(dVec), bsodaPushShapes, health, actor.fallDistance);
				DVec dVec2 = MinecraftPhysics.Resolve(actor.motionBox, dVec, bsodaPushShapes);
				actor.motionPosition += dVec2;
				actor.motionBox = actor.motionBox.Move(dVec2);
				health.transform.position = (actor.lastMotionPosition = motor.ToWorld(actor.motionPosition));
				float num = ((Math.Abs(dVec2.x - dVec.x) > 1E-07) ? 0f : (velocity.x * 0.05f / unitsPerBlock));
				float num2 = ((Math.Abs(dVec2.z - dVec.z) > 1E-07) ? 0f : (velocity.z * 0.05f / unitsPerBlock));
				actor.vx = num;
				actor.vz = num2;
				actor.specialVelocity.x = num;
				actor.specialVelocity.z = num2;
				health.SetBsodaHorizontalMotion(new DVec(num, 0.0, num2));
			}
		}
	}

	public static bool IsCompanion(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:ocelot";
		case "minecraft:wolf":
		case "minecraft:cat":
		case "minecraft:rabbit":
			return true;
		}
	}

	private static bool IsPet(string id)
	{
		if (!(id == "minecraft:wolf"))
		{
			return id == "minecraft:cat";
		}
		return true;
	}

	private void InitializeCompanion(Actor a)
	{
		if (!IsCompanion(a.definition.id))
		{
			return;
		}
		string text = a.definition.id.Substring(10);
		a.petVariant = ((text == "wolf") ? "pale" : ((text == "cat") ? "black" : null));
		if (text == "cat")
		{
			string[] array = MinecraftCompanionData.Variants(text);
			if (array.Length != 0)
			{
				a.petVariant = array[UnityEngine.Random.Range(0, array.Length)];
			}
		}
		if (IsPet(a.definition.id))
		{
			string[] array2 = MinecraftCompanionData.Voices(text);
			a.petSoundVariant = ((array2.Length != 0) ? array2[UnityEngine.Random.Range(0, array2.Length)] : "classic");
		}
		if (text == "rabbit")
		{
			a.rabbitVariant = RandomSchoolRabbit();
			a.rabbitIdleDelay = UnityEngine.Random.Range(180, 220);
		}
	}

	private static int RandomSchoolRabbit()
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (num >= 50)
		{
			if (num >= 90)
			{
				return 2;
			}
			return 5;
		}
		return 0;
	}

	public void SetCompanionData(Actor a, string variant = null, string soundVariant = null, bool? tamed = null, bool? sitting = null, int? collar = null, int? rabbitType = null, bool? trusting = null)
	{
		if (a == null || !IsCompanion(a.definition.id))
		{
			return;
		}
		string text = a.definition.id.Substring(10);
		if (IsPet(a.definition.id))
		{
			if (variant != null)
			{
				a.petVariant = MinecraftCompanionData.Validate(text, variant);
			}
			if (soundVariant != null)
			{
				a.petSoundVariant = MinecraftCompanionData.Validate(text, soundVariant, sound: true);
			}
			if (tamed.HasValue)
			{
				TameCompanion(a, tamed.Value);
			}
			if (sitting.HasValue)
			{
				a.petOrderedSit = sitting.Value;
				a.petSitting = sitting.Value && a.grounded;
				ClearCompanionTarget(a);
			}
			if (collar.HasValue)
			{
				if (collar < 0 || collar > 15)
				{
					throw new MinecraftCommandException("CollarColor must be 0 through 15");
				}
				a.petCollar = collar.Value;
			}
		}
		if (text == "rabbit" && rabbitType.HasValue)
		{
			if (rabbitType != 99 && (rabbitType < 0 || rabbitType > 5))
			{
				throw new MinecraftCommandException("RabbitType must be 0 through 5 or 99");
			}
			a.rabbitVariant = rabbitType.Value;
			a.health.armor = ((a.rabbitVariant == 99) ? 8 : 0);
			a.health.attackDamage = ((a.rabbitVariant == 99) ? 8 : 3);
			ClearCompanionTarget(a);
		}
		if (text == "ocelot" && trusting.HasValue)
		{
			a.ocelotTrusting = trusting.Value;
		}
	}

	private void TameCompanion(Actor a, bool tame)
	{
		bool flag = a.petTamed != tame;
		a.petTamed = tame;
		if (a.definition.id == "minecraft:wolf")
		{
			a.health.SetMaxHealth(tame ? 40 : 8);
			if (tame && flag)
			{
				a.health.Heal(40f);
			}
		}
		a.petAngryTicks = 0;
		ClearCompanionTarget(a);
	}

	private static void ClearCompanionTarget(Actor a)
	{
		a.mobTarget = null;
		a.HasPlayerTarget = false;
		a.pathAge = 0;
		a.petFollowing = false;
	}

	private void TamingParticles(Actor a, bool success)
	{
		if (success)
		{
			AnimalHearts(a, 7);
			return;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		for (int i = 0; i < 7; i++)
		{
			MinecraftVisualEffects.SourceParticle("smoke", a.health.FeetPosition + new Vector3((UnityEngine.Random.value - 0.5f) * a.definition.width, UnityEngine.Random.value * a.Height + 0.5f, (UnityEngine.Random.value - 0.5f) * a.definition.width) * unitsPerBlock, new Vector3(Triangle(), Triangle(), Triangle()) * 0.02f * unitsPerBlock);
		}
	}

	private void ConsumeCompanionFood(int slot)
	{
		string id = inventory.GetSlot(slot).id;
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
			if (id == "minecraft:rabbit_stew")
			{
				MinecraftItemStack minecraftItemStack = new MinecraftItemStack("bowl");
				if (inventory.GetSlot(slot).IsEmpty)
				{
					inventory.SetSlot(slot, minecraftItemStack);
				}
				else if (inventory.Add(minecraftItemStack) > 0)
				{
					MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, base.transform.position);
				}
			}
		}
		motor.TriggerSwing();
	}

	private bool TryUseCompanion(Actor a, int slot)
	{
		if (!IsCompanion(a.definition.id))
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		string id = a.definition.id;
		bool flag = !slot2.IsEmpty && MinecraftCompanionData.IsFood(id, slot2.id);
		if (id == "minecraft:ocelot")
		{
			if (!a.ocelotTrusting && flag && a.tempting && (a.health.FeetPosition - base.transform.position).sqrMagnitude < 9f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				ConsumeCompanionFood(slot);
				bool flag2 = UnityEngine.Random.Range(0, 3) == 0;
				if (flag2)
				{
					a.ocelotTrusting = true;
				}
				TamingParticles(a, flag2);
				return true;
			}
			return false;
		}
		if (!IsPet(id))
		{
			return false;
		}
		if (!a.petTamed)
		{
			if ((id == "minecraft:wolf" && (slot2.IsEmpty || slot2.id != "minecraft:bone" || a.petAngryTicks > 0)) || (id == "minecraft:cat" && !flag))
			{
				return false;
			}
			ConsumeCompanionFood(slot);
			bool flag3 = UnityEngine.Random.Range(0, 3) == 0;
			if (flag3)
			{
				TameCompanion(a, tame: true);
				a.petOrderedSit = true;
			}
			TamingParticles(a, flag3);
			if (id == "minecraft:cat")
			{
				PlayCompanionVoice(a, "eat");
			}
			return true;
		}
		if (flag && a.health.Health < a.health.MaxHealth)
		{
			float b = ((slot2.Definition == null) ? 1 : slot2.Definition.nutrition);
			a.health.Heal((float)((!(id == "minecraft:wolf")) ? 1 : 2) * Mathf.Max(1f, b));
			ConsumeCompanionFood(slot);
			if (!PlayCompanionVoice(a, "eat"))
			{
				MinecraftAudio.PlayAt("entity.generic.eat", a.health.FeetPosition);
			}
			return true;
		}
		if (!slot2.IsEmpty && slot2.id.EndsWith("_dye", StringComparison.Ordinal))
		{
			int num = MinecraftCompanionData.Dye(slot2.id);
			if (num >= 0 && num != a.petCollar)
			{
				a.petCollar = num;
				ConsumeCompanionFood(slot);
			}
			return true;
		}
		if (id == "minecraft:wolf" && !slot2.IsEmpty)
		{
			if (slot2.id == "minecraft:wolf_armor" && !a.IsBaby && (a.wolfArmor == null || a.wolfArmor.IsEmpty))
			{
				a.wolfArmor = slot2.Clone();
				a.wolfArmor.count = 1;
				ConsumeCompanionFood(slot);
				MinecraftAudio.PlayAt("item.wolf_armor.equip", a.health.FeetPosition);
				return true;
			}
			if (a.wolfArmor != null && !a.wolfArmor.IsEmpty && slot2.id == "minecraft:shears")
			{
				if (a.wolfArmor.GetEnchantment("binding_curse") > 0 && !manager.isCreative)
				{
					return true;
				}
				MinecraftDroppedItem.SpawnAt(inventory, a.wolfArmor, a.health.FeetPosition + Vector3.up * 0.5f * motor.unitsPerBlock);
				a.wolfArmor = null;
				if (!manager.isCreative)
				{
					inventory.DamageSlot(slot, 1);
				}
				MinecraftAudio.PlayAt("item.wolf_armor.unequip", a.health.FeetPosition);
				motor.TriggerSwing();
				return true;
			}
			if (a.petSitting && a.wolfArmor != null && !a.wolfArmor.IsEmpty && a.wolfArmor.damage > 0 && slot2.id == "minecraft:armadillo_scute")
			{
				a.wolfArmor.damage = Math.Max(0, a.wolfArmor.damage - (int)((float)a.wolfArmor.MaxDamage * 0.125f));
				inventory.Remove(slot, 1);
				MinecraftAudio.PlayAt("item.wolf_armor.repair", a.health.FeetPosition);
				motor.TriggerSwing();
				return true;
			}
		}
		if (flag)
		{
			bool flag4 = false;
			if (a.growingAge == 0 && a.animalLoveTicks <= 0)
			{
				BeginAnimalLove(a);
				flag4 = true;
			}
			else if (a.growingAge < 0)
			{
				FeedBabyAge(a, (int)((float)(-a.growingAge / 20) * 0.1f));
				flag4 = true;
			}
			if (flag4)
			{
				ConsumeCompanionFood(slot);
				return true;
			}
		}
		if (!slot2.IsEmpty && (slot2.id.EndsWith("_spawn_egg", StringComparison.Ordinal) || slot2.id == "minecraft:lead" || slot2.id == "minecraft:name_tag"))
		{
			return false;
		}
		a.petOrderedSit = !a.petOrderedSit;
		a.petSitting = a.petOrderedSit && a.grounded;
		ClearCompanionTarget(a);
		a.vx = (a.vz = 0f);
		motor.TriggerSwing();
		return true;
	}

	public float AbsorbCompanionDamage(MinecraftNpcHealth npc, float damage, string damageType)
	{
		Actor actor = FindActor(npc);
		if (actor != null)
		{
			actor.wolfArmorAbsorbed = false;
		}
		if (actor != null && !(actor.definition.id != "minecraft:wolf") && actor.wolfArmor != null && !actor.wolfArmor.IsEmpty && !(damage <= 0f))
		{
			MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(damageType);
			if (definition == null || !definition.Has("bypasses_wolf_armor"))
			{
				actor.wolfArmorAbsorbed = true;
				int damage2 = actor.wolfArmor.damage;
				if (!actor.wolfArmor.Unbreakable)
				{
					actor.wolfArmor.damage += Mathf.CeilToInt(damage);
				}
				if (actor.wolfArmor.damage >= actor.wolfArmor.MaxDamage && actor.wolfArmor.MaxDamage > 0)
				{
					actor.wolfArmor = null;
					MinecraftAudio.PlayAt("item.wolf_armor.break", npc.FeetPosition);
				}
				else if (WolfArmorCrack(damage2, actor.wolfArmor.MaxDamage) != WolfArmorCrack(actor.wolfArmor.damage, actor.wolfArmor.MaxDamage))
				{
					MinecraftAudio.PlayAt("item.wolf_armor.crack", npc.FeetPosition);
				}
				return 0f;
			}
		}
		return damage;
	}

	private static int WolfArmorCrack(int damage, int max)
	{
		float num = 1f - (float)damage / (float)Math.Max(1, max);
		if (!(num < 0.32f))
		{
			if (!(num < 0.69f))
			{
				if (!(num < 0.95f))
				{
					return 0;
				}
				return 1;
			}
			return 2;
		}
		return 3;
	}

	private bool PlayCompanionVoice(Actor a, string action)
	{
		string text = a.definition.id.Substring(10);
		if (!IsCompanion(a.definition.id))
		{
			return false;
		}
		if (text == "wolf" && action == "hurt" && a.wolfArmorAbsorbed)
		{
			return MinecraftAudio.PlayAt("item.wolf_armor.damage", a.health.FeetPosition, 0.4f, 1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
		}
		if (text == "wolf" && action == "ambient")
		{
			action = ((a.petAngryTicks > 0) ? "growl" : ((UnityEngine.Random.Range(0, 3) != 0) ? "ambient" : ((a.petTamed && a.health.Health < 20f) ? "whine" : "pant")));
		}
		if (text == "cat" && action == "ambient")
		{
			action = ((!a.petTamed) ? "stray_ambient" : ((a.animalLoveTicks > 0) ? "purr" : ((UnityEngine.Random.Range(0, 4) == 0) ? "purreow" : "ambient")));
		}
		if (action == "hurt")
		{
			a.companionAmbientTime = -((text == "cat") ? 120 : ((text == "ocelot") ? 900 : 80));
		}
		string text2 = (IsPet(a.definition.id) ? MinecraftCompanionData.Sound(text, a.petSoundVariant ?? "classic", a.IsBaby, action) : ("entity." + text + "." + action));
		if (text2 == null)
		{
			return false;
		}
		float num = (a.IsBaby ? 1.5f : 1f) + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f;
		return MinecraftAudio.PlayAt(text2, a.health.FeetPosition, (action == "step") ? 0.15f : ((action == "eat") ? 1f : ((text == "wolf") ? 0.4f : 1f)), (action == "step" || action == "eat") ? 1f : num);
	}

	private void OnCompanionOffspring(Actor a, Actor b, Actor baby)
	{
		if (IsCompanion(a.definition.id))
		{
			if (IsPet(a.definition.id))
			{
				baby.petVariant = ((UnityEngine.Random.value < 0.5f) ? a.petVariant : b.petVariant);
				TameCompanion(baby, a.petTamed);
				baby.petCollar = MinecraftCompanionData.MixedCollar(a.petCollar, b.petCollar);
			}
			else if (a.definition.id == "minecraft:rabbit")
			{
				baby.rabbitVariant = ((UnityEngine.Random.Range(0, 20) == 0) ? RandomSchoolRabbit() : ((UnityEngine.Random.value < 0.5f) ? a.rabbitVariant : b.rabbitVariant));
			}
		}
	}

	private bool DropCompanionLoot(Actor a)
	{
		if (!IsCompanion(a.definition.id))
		{
			return false;
		}
		if (a.wolfArmor != null && !a.wolfArmor.IsEmpty && a.wolfArmor.GetEnchantment("vanishing_curse") == 0)
		{
			MinecraftDroppedItem.SpawnAt(inventory, a.wolfArmor, a.health.FeetPosition);
		}
		if (a.definition.id == "minecraft:cat")
		{
			Drop(a, "string", UnityEngine.Random.Range(0, 3));
		}
		if (a.definition.id == "minecraft:rabbit")
		{
			int num = (a.health.RecentlyHitByPlayer ? (inventory.Held?.GetEnchantment("looting") ?? 0) : 0);
			Drop(a, "rabbit_hide", UnityEngine.Random.Range(0, 2) + Mathf.RoundToInt(UnityEngine.Random.value * (float)num));
			bool flag = a.health.IsBurning || (a.health.RecentlyHitByPlayer && (inventory.Held?.GetEnchantment("fire_aspect") ?? 0) > 0);
			Drop(a, flag ? "cooked_rabbit" : "rabbit", 1 + Mathf.RoundToInt(UnityEngine.Random.value * (float)num));
			if (a.health.RecentlyHitByPlayer && UnityEngine.Random.value < 0.1f + 0.03f * (float)num)
			{
				Drop(a, "rabbit_foot", 1);
			}
		}
		return true;
	}

	private Actor CompanionTarget(MinecraftNpcHealth npc)
	{
		if (npc == null || !npc.IsAvailable)
		{
			return null;
		}
		Actor actor = FindActor(npc);
		if (actor != null)
		{
			return actor;
		}
		Bounds bodyBounds = npc.BodyBounds;
		return new Actor
		{
			health = npc,
			definition = new Definition("native_target", npc.DisplayName, bodyBounds.size.x / motor.unitsPerBlock, bodyBounds.size.y / motor.unitsPerBlock, npc.MaxHealth, 0f)
			{
				id = npc.EntityId,
				model = null
			}
		};
	}

	private bool WolfMayAttack(Actor wolf, MinecraftNpcHealth npc)
	{
		if (npc == null || npc == wolf.health || !npc.IsAvailable || npc.EntityId == "minecraft:creeper" || npc.EntityId == "minecraft:ghast")
		{
			return false;
		}
		Actor actor = FindActor(npc);
		if (actor != null)
		{
			if (!actor.petTamed)
			{
				if (IsLlamaKind(actor.definition.id))
				{
					return !actor.llamaTamed;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public void OnCompanionOwnerHurt(MinecraftNpcHealth attacker)
	{
		if (attacker == null || !attacker.IsAvailable)
		{
			return;
		}
		foreach (Actor actor in actors)
		{
			if (actor.definition.id == "minecraft:wolf" && actor.petTamed && !actor.petOrderedSit && actor.health != null && actor.health.IsAvailable && WolfMayAttack(actor, attacker))
			{
				SetRetaliationTarget(actor, CompanionTarget(attacker), player: false);
			}
		}
	}

	public void OnCompanionDamaged(MinecraftNpcHealth victim, string type, Vector3? source, bool player, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(victim);
		if (player && source.HasValue && type != "minecraft:fall" && type != "minecraft:generic_kill")
		{
			foreach (Actor actor2 in actors)
			{
				if (actor2.definition.id == "minecraft:wolf" && actor2.petTamed && !actor2.petOrderedSit && actor2.health != null && actor2.health.IsAvailable && WolfMayAttack(actor2, victim))
				{
					SetRetaliationTarget(actor2, CompanionTarget(victim), player: false);
				}
			}
		}
		if (actor == null || !IsCompanion(actor.definition.id))
		{
			return;
		}
		if (actor.definition.id == "minecraft:wolf")
		{
			actor.petOrderedSit = (actor.petSitting = false);
			if (!source.HasValue || attacker == victim || (actor.petTamed && player) || (!player && (attacker == null || !attacker.IsAvailable)) || (actor.petTamed && !player && !WolfMayAttack(actor, attacker)))
			{
				return;
			}
			SetRetaliationTarget(actor, player ? null : CompanionTarget(attacker), player);
			if (player)
			{
				actor.petAngryTicks = UnityEngine.Random.Range(400, 781);
			}
			float num = 16f * motor.unitsPerBlock;
			{
				foreach (Actor actor3 in actors)
				{
					if (actor3 != actor && !(actor3.definition.id != "minecraft:wolf") && !actor3.petTamed && !(actor3.health == null) && actor3.health.IsAvailable && !actor3.HasPlayerTarget && actor3.mobTarget == null && !((actor3.health.FeetPosition - victim.FeetPosition).sqrMagnitude > num * num))
					{
						SetRetaliationTarget(actor3, player ? null : CompanionTarget(attacker), player);
						if (player)
						{
							actor3.petAngryTicks = UnityEngine.Random.Range(400, 781);
						}
					}
				}
				return;
			}
		}
		if (actor.definition.id == "minecraft:rabbit" && actor.rabbitVariant == 99 && source.HasValue)
		{
			SetRetaliationTarget(actor, player ? null : CompanionTarget(attacker), player);
		}
	}

	private bool TryCompanionTeleport(Actor a)
	{
		if (a.petOrderedSit || a.health.IsMounted || MinecraftLeads.IsLeashed(a.health) || manager.isSpectator || stats.IsDead)
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(base.transform.position);
		for (int i = 0; i < 10; i++)
		{
			int num = UnityEngine.Random.Range(-3, 4);
			int num2 = UnityEngine.Random.Range(-3, 4);
			if (Math.Abs(num) < 2 && Math.Abs(num2) < 2)
			{
				continue;
			}
			Vector3 vector = MinecraftBlockWorld.CellOrigin(vector3Int + new Vector3Int(num, UnityEngine.Random.Range(-1, 2), num2)) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock;
			if (NavMesh.SamplePosition(vector, out var hit, 0.51f * unitsPerBlock, -1))
			{
				vector = hit.position;
			}
			if (!SafeDestination(a, vector))
			{
				continue;
			}
			MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(vector - Vector3.up * 0.01f));
			if (!(minecraftPlacedBlock != null) || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "leaves"))
			{
				Bounds box = new Bounds(vector + Vector3.up * a.Height * unitsPerBlock / 2f, new Vector3(a.definition.width, a.Height, a.definition.width) * unitsPerBlock);
				if (!box.Intersects(PlayerBounds()) && !MinecraftNpcHealth.All.Any((MinecraftNpcHealth n) => n != null && n != a.health && n.IsAvailable && box.Intersects(n.BodyBounds)))
				{
					a.health.TeleportFeet(vector);
					a.motionReady = false;
					a.vx = (a.vz = (a.vertical = 0f));
					a.fallDistance = 0f;
					a.pathAge = 0;
					ResetInterpolation(a);
					return true;
				}
			}
		}
		return false;
	}

	private Vector3 CompanionAvoid(Actor a, Vector3 danger)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (a.petAvoidTicks-- <= 0 || (a.wander - feetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock * 0.25f)
		{
			a.petAvoidTicks = 20;
			Vector3 vector = feetPosition - danger;
			vector.y = 0f;
			if (vector.sqrMagnitude < 0.001f)
			{
				vector = UnityEngine.Random.insideUnitSphere;
			}
			vector.y = 0f;
			vector.Normalize();
			a.wander = feetPosition;
			for (int i = 0; i < 10; i++)
			{
				Vector3 vector2 = feetPosition + (vector * UnityEngine.Random.Range(6, 17) + new Vector3(UnityEngine.Random.Range(-4, 5), 0f, UnityEngine.Random.Range(-4, 5))) * unitsPerBlock;
				if (NavMesh.SamplePosition(vector2, out var hit, unitsPerBlock, -1))
				{
					vector2 = hit.position;
				}
				if (SafeDestination(a, vector2) && (vector2 - danger).sqrMagnitude > (feetPosition - danger).sqrMagnitude)
				{
					a.wander = vector2;
					break;
				}
			}
		}
		SetGoal(a, "avoid");
		return Direction(a, a.wander);
	}

	private bool CompanionTempt(Actor a, float distance, out Vector3 desired)
	{
		desired = Vector3.zero;
		if ((!(a.definition.id == "minecraft:cat") && !(a.definition.id == "minecraft:ocelot")) || a.petTamed)
		{
			return false;
		}
		bool flag = !manager.isSpectator && !stats.IsDead && distance <= 10f && HoldsFood(a);
		Vector2 temptPlayerAngles = new Vector2(manager.minecraftCamera.transform.eulerAngles.x, base.transform.eulerAngles.y);
		bool flag2 = !a.ocelotTrusting && !a.catSelectedPlayer;
		if (a.tempting && flag2 && distance < 6f && ((base.transform.position - a.temptPlayerPosition).sqrMagnitude > 0.01f * motor.unitsPerBlock * motor.unitsPerBlock || Mathf.Abs(Mathf.DeltaAngle(temptPlayerAngles.x, a.temptPlayerAngles.x)) > 5f || Mathf.Abs(Mathf.DeltaAngle(temptPlayerAngles.y, a.temptPlayerAngles.y)) > 5f))
		{
			flag = false;
		}
		if (a.temptCooldown > 0)
		{
			a.temptCooldown--;
		}
		if (a.tempting && !flag)
		{
			a.tempting = false;
			a.temptCooldown = 100;
		}
		if (flag && !a.tempting && a.temptCooldown == 0)
		{
			a.tempting = true;
			a.temptPlayerPosition = base.transform.position;
			a.temptPlayerAngles = temptPlayerAngles;
		}
		if (!a.tempting)
		{
			return false;
		}
		if (distance >= 6f)
		{
			a.temptPlayerPosition = base.transform.position;
		}
		a.temptPlayerAngles = temptPlayerAngles;
		if (a.definition.id == "minecraft:cat")
		{
			if (!a.catSelectedPlayer && UnityEngine.Random.Range(0, 600) == 0)
			{
				a.catSelectedPlayer = true;
			}
			else if (UnityEngine.Random.Range(0, 500) == 0)
			{
				a.catSelectedPlayer = false;
			}
			if (a.age % 100 == 0)
			{
				PlayCompanionVoice(a, "beg_for_food");
			}
		}
		SetGoal(a, "tempt");
		desired = ((distance < 2.5f) ? Vector3.zero : Direction(a, base.transform.position));
		return true;
	}

	private bool TickCompanion(Actor a)
	{
		if (!IsCompanion(a.definition.id))
		{
			return false;
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			a.petSitting = false;
			return true;
		}
		if (a.definition.id == "minecraft:rabbit")
		{
			return TickRabbit(a);
		}
		float scale = motor.unitsPerBlock;
		Vector3 feet = a.health.FeetPosition;
		float num = Vector3.Distance(feet, base.transform.position) / scale;
		bool flag = a.definition.id == "minecraft:wolf";
		bool flag2 = a.definition.id == "minecraft:cat";
		bool flag3 = a.age % 2 == 0;
		if (a.petAngryTicks > 0 && --a.petAngryTicks == 0)
		{
			a.HasPlayerTarget = false;
		}
		if (a.HasPlayerTarget && (manager.isCreative || manager.isSpectator || stats.IsDead || num > 32f))
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable || (a.mobTarget.health.FeetPosition - feet).sqrMagnitude > 1024f * scale * scale))
		{
			a.mobTarget = null;
		}
		Vector3 desired = Vector3.zero;
		float num2 = 1f;
		bool look = false;
		bool flag4 = flag && (MinecraftDamageTypes.Get(a.health.LastDamageType ?? "generic")?.Has("panic_environmental_causes") ?? false);
		bool num3 = (flag || flag2) && a.health.LastDamageAge <= 40 && (flag ? flag4 : (MinecraftDamageTypes.Get(a.health.LastDamageType ?? "generic")?.Has("panic_causes") ?? false));
		a.petSitting = a.petOrderedSit && a.grounded && a.FluidKind == null;
		if (num3 || a.panicking)
		{
			if (!a.panicking)
			{
				a.panicking = true;
				a.wander = PanicDestination(a);
			}
			if ((a.wander - feet).sqrMagnitude < scale * scale * 0.25f)
			{
				a.panicking = false;
			}
			SetGoal(a, "panic");
			desired = Direction(a, a.wander);
			num2 = 1.5f;
			a.petSitting = false;
			if (a.petTamed && num >= 12f && a.age % 10 == 0)
			{
				TryCompanionTeleport(a);
			}
		}
		else if (a.petSitting)
		{
			SetGoal(a, "sit");
			a.vx = (a.vz = 0f);
		}
		else if (CompanionTempt(a, num, out desired))
		{
			num2 = 0.6f;
			look = true;
		}
		else if (!flag && !a.petTamed && !a.ocelotTrusting && !manager.isCreative && !manager.isSpectator && !stats.IsDead && num < 16f && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * scale))
		{
			desired = CompanionAvoid(a, base.transform.position);
			num2 = ((num < 7f) ? 1.33f : 0.8f);
		}
		else
		{
			if (flag && !a.petTamed && a.mobTarget == null && !a.HasPlayerTarget && flag3 && UnityEngine.Random.Range(0, 5) == 0)
			{
				Actor actor = actors.FirstOrDefault((Actor n) => IsLlamaKind(n.definition.id) && n.health != null && n.health.IsAvailable && n.llamaStrength >= UnityEngine.Random.Range(0, 5) && (n.health.FeetPosition - feet).sqrMagnitude < 576f * scale * scale && Visible(a, n.health.BodyBounds.center));
				if (actor != null)
				{
					a.threat = actor;
					a.petAvoidTicks = 40;
				}
			}
			if (flag && !a.petTamed && a.threat != null && a.threat.health != null && a.threat.health.IsAvailable && (a.threat.health.FeetPosition - feet).sqrMagnitude < 576f * scale * scale)
			{
				desired = CompanionAvoid(a, a.threat.health.FeetPosition);
				num2 = 1.5f;
			}
			else
			{
				a.threat = null;
				if (a.mobTarget == null && !a.HasPlayerTarget && flag3 && UnityEngine.Random.Range(0, 5) == 0)
				{
					float num4 = 256f * scale * scale;
					foreach (Actor actor2 in actors)
					{
						if (actor2 == a || actor2.health == null || !actor2.health.IsAvailable)
						{
							continue;
						}
						string id = actor2.definition.id;
						int num5;
						if (!flag)
						{
							if (a.petTamed)
							{
								continue;
							}
							num5 = ((flag2 ? (id == "minecraft:rabbit") : (id == "minecraft:chicken")) ? 1 : 0);
							goto IL_0770;
						}
						if (!IsSkeletonFamily(id) && !(id == "minecraft:wither_skeleton"))
						{
							if (a.petTamed)
							{
								continue;
							}
							if (!(id == "minecraft:sheep"))
							{
								num5 = ((id == "minecraft:rabbit") ? 1 : 0);
								goto IL_0770;
							}
						}
						goto IL_0772;
						IL_0770:
						if (num5 == 0)
						{
							continue;
						}
						goto IL_0772;
						IL_0772:
						float sqrMagnitude = (actor2.health.FeetPosition - feet).sqrMagnitude;
						if (sqrMagnitude < num4 && Visible(a, actor2.health.BodyBounds.center))
						{
							num4 = sqrMagnitude;
							a.mobTarget = actor2;
						}
					}
				}
				if (a.HasPlayerTarget || a.mobTarget != null)
				{
					SetGoal(a, "attack");
					Vector3 vector = (a.HasPlayerTarget ? base.transform.position : a.mobTarget.health.FeetPosition);
					float num6 = (vector - feet).sqrMagnitude / (scale * scale);
					desired = Direction(a, vector);
					bool num7 = Visible(a, a.HasPlayerTarget ? (base.transform.position + Vector3.up * motor.EyeHeight * scale) : a.mobTarget.health.BodyBounds.center);
					float num8 = a.definition.width * 2f;
					bool flag5 = ((!flag) ? (num6 <= num8 * num8) : (a.HasPlayerTarget ? WithinMeleeRange(a) : WithinCompanionMelee(a, a.mobTarget.health)));
					if (!flag)
					{
						num2 = ((num6 > num8 * num8 && num6 < 16f) ? 1.33f : ((num6 < 225f) ? 0.6f : 0.8f));
					}
					if (a.grounded && num6 >= 4f && num6 <= 16f && flag3 && UnityEngine.Random.Range(0, 3) == 0)
					{
						Vector3 vector2 = vector - feet;
						vector2.y = 0f;
						vector2.Normalize();
						a.vx = a.vx * 0.2f + vector2.x * 0.4f;
						a.vz = a.vz * 0.2f + vector2.z * 0.4f;
						a.vertical = (flag ? 0.4f : 0.3f);
					}
					if (num7 && flag5 && a.attackCooldown == 0)
					{
						float num9 = Mathf.Max(0f, a.definition.damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)));
						if (a.HasPlayerTarget)
						{
							combat.ReceiveNpcAttack(a.health, num9);
						}
						else
						{
							a.mobTarget.health.DamageByType(num9, feet, "mob_attack", playerSource: false, a.health);
						}
						a.attackCooldown = 20;
					}
				}
				else if (a.petTamed && !a.petOrderedSit && !MinecraftLeads.IsLeashed(a.health) && !manager.isSpectator && !stats.IsDead && (a.petFollowing ? (num > (float)(flag2 ? 5 : 2)) : (num >= 10f)))
				{
					a.petFollowing = true;
					SetGoal(a, "follow_owner");
					look = true;
					if (--a.petTeleportCooldown <= 0)
					{
						a.petTeleportCooldown = 10;
						if (num >= 12f)
						{
							TryCompanionTeleport(a);
						}
					}
					desired = Direction(a, base.transform.position);
				}
				else
				{
					a.petFollowing = false;
					if (AnimalBreedGoal(a, out desired))
					{
						num2 = (flag2 ? 0.8f : 1f);
					}
					else
					{
						desired = CompanionWander(a, flag3, out look);
						num2 = (flag ? 1f : 0.8f);
					}
				}
			}
		}
		if (a.petLeapTicks > 0)
		{
			a.petLeapTicks--;
		}
		if (a.FluidKind != null && UnityEngine.Random.value < 0.8f)
		{
			a.vertical += 0.04f;
		}
		a.catCrouching = !flag && desired.sqrMagnitude > 0.001f && num2 == 0.6f;
		a.catSprinting = !flag && desired.sqrMagnitude > 0.001f && num2 == 1.33f;
		CompanionMove(a, desired, num2, look);
		if (flag)
		{
			TickWolfPresentation(a, num);
		}
		TickCompanionAmbient(a);
		return true;
	}

	private bool WithinCompanionMelee(Actor a, MinecraftNpcHealth victim)
	{
		Bounds bodyBounds = a.health.BodyBounds;
		float num = (Mathf.Sqrt(2.04f) - 0.6f) * motor.unitsPerBlock;
		bodyBounds.Expand(new Vector3(num * 2f, 0f, num * 2f));
		return bodyBounds.Intersects(victim.BodyBounds);
	}

	private Vector3 CompanionWander(Actor a, bool selector, out bool look)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		look = !manager.isSpectator && (base.transform.position - feetPosition).sqrMagnitude < 64f * unitsPerBlock * unitsPerBlock;
		if (a.Goal != "wander" && a.Goal != "idle")
		{
			a.wander = feetPosition;
		}
		if (selector && (a.wander - feetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock * 0.25f && UnityEngine.Random.Range(0, 60) == 0)
		{
			a.wander = RandomDestination(a, 10);
		}
		if ((a.wander - feetPosition).sqrMagnitude > unitsPerBlock * unitsPerBlock * 0.25f)
		{
			SetGoal(a, "wander");
			return Direction(a, a.wander);
		}
		SetGoal(a, "idle");
		return Vector3.zero;
	}

	private void CompanionMove(Actor a, Vector3 desired, float modifier, bool look)
	{
		if (a.health.PhysicsOwnsMotion)
		{
			a.vx = (a.vz = (a.vertical = 0f));
			return;
		}
		float speed = a.definition.speed * modifier * Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1));
		Vector3 vector = Move(a, desired, speed);
		desired.y = 0f;
		if (desired.sqrMagnitude > 0.001f)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(desired), 90f);
		}
		a.body.rotation = Quaternion.identity;
		Vector3 vector2 = (look ? base.transform.position : ((a.mobTarget != null) ? a.mobTarget.health.FeetPosition : (a.health.FeetPosition + desired))) - a.health.FeetPosition;
		float target = ((vector2.sqrMagnitude > 0.001f) ? Mathf.Clamp(Mathf.DeltaAngle(a.health.transform.eulerAngles.y, Mathf.Atan2(vector2.x, vector2.z) * 57.29578f), -75f, 75f) : 0f);
		a.headYaw = Mathf.MoveTowardsAngle(a.headYaw, target, 30f);
		if (!a.grounded || a.FluidKind != null)
		{
			return;
		}
		a.stepDistance += new Vector2(vector.x, vector.z).magnitude / motor.unitsPerBlock * 0.6f;
		if (a.stepDistance >= 1f)
		{
			a.stepDistance %= 1f;
			if (a.definition.id == "minecraft:wolf")
			{
				PlayCompanionVoice(a, "step");
			}
			MinecraftSculk.Emit(1, a.health.FeetPosition, player: false, sneaking: false, a.health);
		}
	}

	private void TickWolfPresentation(Actor a, float distance)
	{
		a.wolfBegOld = a.wolfBeg;
		bool flag = distance < 8f && !manager.isSpectator && (HoldsFood(a) || inventory.Held?.id == "minecraft:bone" || inventory.Offhand?.id == "minecraft:bone");
		a.wolfBeg += ((float)(flag ? 1 : 0) - a.wolfBeg) * 0.4f;
		a.wolfShakeOld = a.wolfShake;
		if (a.FluidKind == "water")
		{
			a.wolfWet = true;
			a.wolfShake = 0f;
		}
		else if ((a.wolfWet && a.grounded && (a.Goal == "idle" || a.Goal == "sit")) || a.wolfShake > 0f)
		{
			if (a.wolfShake == 0f)
			{
				MinecraftAudio.PlayAt("entity.wolf.shake", a.health.FeetPosition, 0.4f, 1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
			}
			a.wolfShake += 0.05f;
			if (a.wolfShake >= 2f)
			{
				a.wolfWet = false;
				a.wolfShake = (a.wolfShakeOld = 0f);
			}
		}
	}

	private void TickCompanionAmbient(Actor a, string action = "ambient")
	{
		if (UnityEngine.Random.Range(0, 1000) < a.companionAmbientTime++)
		{
			a.companionAmbientTime = -((a.definition.id == "minecraft:cat") ? 120 : ((a.definition.id == "minecraft:ocelot") ? 900 : 80));
			Sound(a, action);
		}
	}

	private bool AvoidCompanionPredator(Actor a)
	{
		string id = a.definition.id;
		if (id != "minecraft:creeper" && !IsSkeletonFamily(id) && id != "minecraft:wither_skeleton")
		{
			return false;
		}
		if (a.definition.id == "minecraft:creeper" && a.fuseTicks > 0)
		{
			return false;
		}
		float radius = (float)((id == "minecraft:creeper") ? 6 : 6) * motor.unitsPerBlock;
		Actor actor = actors.FirstOrDefault(delegate(Actor n)
		{
			if (n.health != null && n.health.IsAvailable)
			{
				bool num;
				if (!(id == "minecraft:creeper"))
				{
					num = n.definition.id == "minecraft:wolf";
				}
				else
				{
					if (n.definition.id == "minecraft:cat")
					{
						goto IL_007b;
					}
					num = n.definition.id == "minecraft:ocelot";
				}
				if (num)
				{
					goto IL_007b;
				}
			}
			goto IL_00d7;
			IL_007b:
			if ((n.health.FeetPosition - a.health.FeetPosition).sqrMagnitude < radius * radius)
			{
				return Visible(a, n.health.BodyBounds.center);
			}
			goto IL_00d7;
			IL_00d7:
			return false;
		});
		if (actor == null)
		{
			return false;
		}
		a.usingBow = false;
		a.bowTicks = 0;
		Vector3 desired = CompanionAvoid(a, actor.health.FeetPosition);
		CompanionMove(a, desired, (id == "minecraft:creeper") ? 1.2f : 1.2f, look: false);
		return true;
	}

	public static bool IsUtilityMob(string id)
	{
		if (!(id == "minecraft:copper_golem"))
		{
			return id == "minecraft:sulfur_cube";
		}
		return true;
	}

	private void InitializeUtilityMob(Actor a, bool initialize)
	{
		if (a.definition.id == "minecraft:copper_golem")
		{
			a.copperCooldown = UnityEngine.Random.Range(60, 100);
			a.copperNextIdle = a.age + UnityEngine.Random.Range(200, 240);
			if (initialize)
			{
				MinecraftAudio.PlayAt("entity.copper_golem.spawn", a.health.FeetPosition);
			}
		}
		if (a.definition.id == "minecraft:sulfur_cube")
		{
			RefreshSulfurAge(a);
			a.cubeYaw = a.health.transform.eulerAngles.y;
		}
	}

	public void SetCopperGolemData(Actor a, int? oxidation = null, long? nextWeathering = null, MinecraftItemStack carried = null, MinecraftItemStack antenna = null)
	{
		if (a != null && !(a.definition.id != "minecraft:copper_golem"))
		{
			if (oxidation.HasValue)
			{
				a.copperWeather = Mathf.Clamp(oxidation.Value, 0, 3);
			}
			if (nextWeathering.HasValue)
			{
				a.copperNextWeather = nextWeathering.Value;
			}
			if (carried != null)
			{
				a.copperHeld = carried.Clone();
			}
			if (antenna != null)
			{
				a.copperAntenna = antenna.Clone();
			}
		}
	}

	private void CloseCopperTarget(Actor a)
	{
		if (a.copperOpened)
		{
			GetComponent<MinecraftContainers>()?.GolemOpen(a.copperTarget, opening: false);
		}
		a.copperOpened = false;
		a.copperTarget = null;
		a.copperInteraction = 0;
		a.copperState = 0;
		a.copperStuck = 0;
	}

	private bool TickUtilityMob(Actor a)
	{
		if (!IsUtilityMob(a.definition.id))
		{
			return false;
		}
		TickUtilityEnvironment(a);
		if (a.health.IsDead)
		{
			return true;
		}
		if (a.definition.id == "minecraft:sulfur_cube")
		{
			TickSulfurCube(a);
			return true;
		}
		if (a.copperNextWeather != -2)
		{
			if (a.copperNextWeather == -1)
			{
				a.copperNextWeather = a.age + UnityEngine.Random.Range(504000, 552001);
			}
			else
			{
				bool flag = a.copperWeather == 3;
				if (a.age >= a.copperNextWeather && !flag)
				{
					a.copperWeather++;
					a.copperNextWeather = ((a.copperWeather == 3) ? 0 : (a.copperNextWeather + UnityEngine.Random.Range(504000, 552001)));
				}
				if (flag && !a.health.IsMounted && UnityEngine.Random.value <= 0.0058f && TryMakeCopperStatue(a))
				{
					return true;
				}
			}
		}
		if (a.health.IsMounted)
		{
			CloseCopperTarget(a);
			return true;
		}
		if (a.copperIdleStart >= 0 && a.age == a.copperIdleStart + 10)
		{
			PlayUtilityMobVoice(a, "spin");
			a.copperNextIdle = a.age + UnityEngine.Random.Range(200, 240);
		}
		if (a.copperState == 0 && a.age >= a.copperNextIdle)
		{
			a.copperIdleStart = a.age;
			a.copperNextIdle = int.MaxValue;
		}
		float scale = motor.unitsPerBlock;
		Vector3 feet = a.health.FeetPosition;
		Vector3 vector = Vector3.zero;
		float num = 0.2f;
		MinecraftContainers containers = GetComponent<MinecraftContainers>();
		bool flag2 = a.health.IsBurning || a.health.LastDamageAge < 40;
		if (a.copperDamageRevision != a.health.DamageRevision)
		{
			a.copperDamageRevision = a.health.DamageRevision;
			CloseCopperTarget(a);
		}
		if (flag2 || MinecraftLeads.IsLeashed(a.health))
		{
			CloseCopperTarget(a);
			if (flag2)
			{
				vector = MountWander(a, 5, panic: true);
				num *= 1.5f;
			}
		}
		else if (containers != null)
		{
			if (a.copperVisitExpiry < a.age)
			{
				a.copperVisited.Clear();
			}
			if (a.copperCooldown > 0)
			{
				a.copperCooldown--;
				vector = MountWander(a, 2);
			}
			else
			{
				if (a.copperTarget != null && !containers.GolemCanReach(a.copperTarget))
				{
					CloseCopperTarget(a);
				}
				if (a.copperTarget == null)
				{
					bool pickup = a.copperHeld.IsEmpty;
					a.copperTarget = (from d in containers.GolemContainers.Where(delegate(MinecraftContainerBlock d)
						{
							if (d != null && d.Block != null && !d.removed && !a.copperVisited.Contains(d.Block.cell))
							{
								bool num3;
								if (!pickup)
								{
									if (d.Block.blockId == "minecraft:chest")
									{
										goto IL_00a0;
									}
									num3 = d.Block.blockId == "minecraft:trapped_chest";
								}
								else
								{
									num3 = MinecraftBlockCatalog.HasTag(d.Block.blockId, "copper_chests");
								}
								if (num3)
								{
									goto IL_00a0;
								}
							}
							goto IL_0163;
							IL_00a0:
							if (Mathf.Abs((float)d.Block.cell.x - feet.x / scale) <= 32f && Mathf.Abs((float)d.Block.cell.z - feet.z / scale) <= 32f && Mathf.Abs((float)d.Block.cell.y - feet.y / scale) <= 8f)
							{
								return containers.GolemCanReach(d);
							}
							goto IL_0163;
							IL_0163:
							return false;
						})
						orderby (d.transform.position - feet).sqrMagnitude
						select d).FirstOrDefault();
					if (a.copperTarget == null || a.copperVisited.Count > 10)
					{
						a.copperCooldown = 140;
						a.copperVisited.Clear();
						CloseCopperTarget(a);
					}
					else
					{
						foreach (MinecraftContainerBlock item in containers.GolemHalves(a.copperTarget))
						{
							a.copperVisited.Add(item.Block.cell);
						}
						a.copperVisitExpiry = a.age + 6000;
						a.pathAge = 0;
					}
				}
				MinecraftContainerBlock copperTarget = a.copperTarget;
				if (copperTarget != null)
				{
					Bounds bounds = new Bounds(copperTarget.transform.position + Vector3.one * scale * 0.5f, Vector3.one * scale);
					Bounds bounds2 = bounds;
					bounds2.Expand(scale);
					Vector3 vector2 = bounds.center - feet;
					a.headYaw = Mathf.Clamp(Mathf.DeltaAngle(a.health.transform.eulerAngles.y, Mathf.Atan2(vector2.x, vector2.z) * 57.29578f), -45f, 45f);
					bool flag3 = bounds2.Intersects(a.health.BodyBounds);
					if (a.copperInteraction > 0)
					{
						if (bounds.SqrDistance(a.health.BodyBounds.center) > 4f * scale * scale)
						{
							CloseCopperTarget(a);
						}
						else
						{
							a.copperInteraction++;
							if (a.copperInteraction == 9)
							{
								MinecraftAudio.PlayAt("entity.copper_golem." + ((a.copperState == 1) ? "item_get" : ((a.copperState == 2) ? "item_no_get" : ((a.copperState == 3) ? "item_drop" : "item_no_drop"))), feet);
							}
							if (a.copperInteraction >= 60)
							{
								bool num2 = containers.GolemMatches(copperTarget, a.copperHeld);
								a.copperHeld = containers.GolemTransfer(copperTarget, a.copperHeld);
								if (num2 && (a.copperState <= 2 || a.copperHeld.IsEmpty))
								{
									a.copperVisited.Clear();
								}
								CloseCopperTarget(a);
							}
						}
					}
					else if (flag3 && !containers.GolemBusy(copperTarget))
					{
						a.copperInteraction = 1;
						a.copperState = (a.copperHeld.IsEmpty ? 1 : 3) + ((!containers.GolemMatches(copperTarget, a.copperHeld)) ? 1 : 0);
						a.copperAnimationStart = a.age;
						a.copperIdleStart = -1;
						a.copperNextIdle = a.age + UnityEngine.Random.Range(200, 240);
						containers.GolemOpen(copperTarget, opening: true);
						a.copperOpened = true;
					}
					else if (bounds.SqrDistance(feet) > 9f * scale * scale || !containers.GolemBusy(copperTarget))
					{
						SetGoal(a, "copper_transport");
						vector = Direction(a, bounds.center);
						if (++a.copperStuck > 400)
						{
							CloseCopperTarget(a);
						}
					}
				}
			}
		}
		Vector3 vector3 = Move(a, vector, num * EffectSpeed(a));
		if (vector3.sqrMagnitude > 0.001f)
		{
			a.copperStuck = 0;
		}
		if (vector.sqrMagnitude > 0.001f)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(vector), 90f);
		}
		a.body.rotation = Quaternion.identity;
		a.stepDistance += new Vector2(vector3.x, vector3.z).magnitude / scale * 0.6f;
		if (a.grounded && a.stepDistance >= 1f)
		{
			a.stepDistance %= 1f;
			PlayUtilityMobVoice(a, "step");
			MinecraftSculk.Emit(1, feet, player: false, sneaking: false, a.health);
		}
		return true;
	}

	private bool TryUseUtilityMob(Actor a, int slot)
	{
		if (a.definition.id == "minecraft:sulfur_cube")
		{
			return TryUseSulfurCube(a, slot);
		}
		if (a.definition.id != "minecraft:copper_golem")
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		string text = null;
		if (slot2.IsEmpty && !a.copperHeld.IsEmpty)
		{
			MinecraftDroppedItem minecraftDroppedItem = MinecraftDroppedItem.SpawnAt(inventory, a.copperHeld, a.health.FeetPosition + Vector3.up * 0.8f * motor.unitsPerBlock);
			Vector3 vector = (base.transform.position - a.health.FeetPosition).normalized * 0.3f;
			minecraftDroppedItem?.SetVelocity(new DVec(vector.x, 0.3, vector.z));
			a.copperHeld = new MinecraftItemStack();
			CloseCopperTarget(a);
			return true;
		}
		if (slot2.id == "minecraft:shears" && a.copperAntenna.id == "minecraft:poppy")
		{
			MinecraftDroppedItem.SpawnAt(inventory, a.copperAntenna, a.health.FeetPosition + Vector3.up * 1.5f * motor.unitsPerBlock);
			a.copperAntenna = new MinecraftItemStack();
			if (!manager.isCreative)
			{
				inventory.DamageSlot(slot, 1);
			}
			text = "entity.copper_golem.shear";
		}
		else if (slot2.id == "minecraft:honeycomb" && a.copperNextWeather != -2)
		{
			a.copperNextWeather = -2L;
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			text = "item.honeycomb.wax_on";
		}
		else if (slot2.id.EndsWith("_axe", StringComparison.Ordinal) && (a.copperNextWeather == -2 || a.copperWeather > 0))
		{
			if (a.copperNextWeather != -2)
			{
				a.copperWeather--;
			}
			a.copperNextWeather = -1L;
			if (!manager.isCreative)
			{
				inventory.DamageSlot(slot, 1);
			}
			text = "item.axe.scrape";
		}
		if (text == null)
		{
			return false;
		}
		MinecraftAudio.PlayAt(text, a.health.FeetPosition);
		motor.TriggerSwing();
		return true;
	}

	private bool PlayUtilityMobVoice(Actor a, string kind)
	{
		if (!IsUtilityMob(a.definition.id))
		{
			return false;
		}
		if (kind == "ambient")
		{
			return true;
		}
		string text = ((!(a.definition.id == "minecraft:sulfur_cube")) ? ("copper_golem" + ((a.copperWeather == 2) ? "_weathered" : ((a.copperWeather == 3) ? "_oxidized" : ""))) : (a.IsBaby ? "small_sulfur_cube" : "sulfur_cube"));
		MinecraftAudio.PlayAt("entity." + text + "." + kind, a.health.FeetPosition, (a.definition.id == "minecraft:sulfur_cube") ? (0.4f * (float)(a.IsBaby ? 1 : 2)) : 1f);
		return true;
	}

	private bool DropUtilityMobLoot(Actor a)
	{
		if (a.definition.id == "minecraft:sulfur_cube")
		{
			if (!a.sulfurBlock.IsEmpty && !a.exploded)
			{
				MinecraftDroppedItem.SpawnAt(inventory, a.sulfurBlock, a.health.FeetPosition);
			}
			return true;
		}
		if (a.definition.id != "minecraft:copper_golem")
		{
			return false;
		}
		CloseCopperTarget(a);
		Drop(a, "copper_ingot", UnityEngine.Random.Range(1, 4) + Mathf.RoundToInt(UnityEngine.Random.value * (float)inventory.Held.GetEnchantment("looting")));
		MinecraftItemStack[] array = new MinecraftItemStack[2] { a.copperHeld, a.copperAntenna };
		foreach (MinecraftItemStack minecraftItemStack in array)
		{
			if (!minecraftItemStack.IsEmpty)
			{
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition);
			}
		}
		return true;
	}

	public void OnCopperGolemHeadPlaced(MinecraftPlacedBlock head)
	{
		if (constructingCopper || head == null || !active || (head.blockId != "minecraft:carved_pumpkin" && head.blockId != "minecraft:jack_o_lantern") || actors.Count((Actor a) => a.health != null && !a.health.IsDead) >= 256)
		{
			return;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		if (component.BlockAt(head.cell) != head)
		{
			return;
		}
		Vector3Int[] array = new Vector3Int[6]
		{
			Vector3Int.up,
			Vector3Int.down,
			Vector3Int.left,
			Vector3Int.right,
			Vector3Int.forward,
			Vector3Int.back
		};
		foreach (Vector3Int vector3Int in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(head.cell - vector3Int);
			if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "copper"))
			{
				continue;
			}
			MinecraftPlacedBlock[] array2 = new MinecraftPlacedBlock[2] { head, minecraftPlacedBlock };
			Dictionary<string, string>[] array3 = array2.Select((MinecraftPlacedBlock b) => new Dictionary<string, string>(b.state)).ToArray();
			string[] array4 = array2.Select((MinecraftPlacedBlock b) => b.blockId).ToArray();
			Vector3Int[] array5 = array2.Select((MinecraftPlacedBlock b) => b.cell).ToArray();
			List<int> list = new List<int>();
			GameObject gameObject = null;
			constructingCopper = true;
			try
			{
				for (int j = 0; j < 2; j++)
				{
					if (!component.RemoveForPriming(array2[j], dropContents: false))
					{
						throw new InvalidOperationException("Copper golem pattern changed");
					}
					list.Add(j);
				}
				string value;
				string value2 = (array3[0].TryGetValue("facing", out value) ? value : "north");
				string text = array4[1].Replace("copper_block", "copper_chest");
				if (!text.EndsWith("_chest", StringComparison.Ordinal))
				{
					text += "_chest";
				}
				if (!component.PlaceFromFalling(array5[1], text, new Dictionary<string, string>
				{
					{ "facing", value2 },
					{ "type", "single" },
					{ "waterlogged", "false" }
				}))
				{
					throw new InvalidOperationException("Copper chest could not be placed");
				}
				gameObject = Summon("minecraft:copper_golem", MinecraftBlockWorld.CellOrigin(array5[0]) + new Vector3(0.5f, 0.05f, 0.5f) * motor.unitsPerBlock, initialize: false);
				Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
				actor.copperWeather = CopperWeather(array4[1]);
				MinecraftAudio.PlayAt("entity.copper_golem.spawn", actor.health.FeetPosition);
				break;
			}
			catch (Exception ex)
			{
				if (gameObject != null)
				{
					Remove(gameObject.GetComponent<MinecraftNpcHealth>());
				}
				MinecraftPlacedBlock minecraftPlacedBlock2 = component.BlockAt(array5[1]);
				if (minecraftPlacedBlock2 != null)
				{
					component.RemoveForPriming(minecraftPlacedBlock2, dropContents: false);
				}
				foreach (int item in list)
				{
					component.PlaceFromFalling(array5[item], array4[item], array3[item]);
				}
				Debug.LogError("Copper golem construction restored: " + ex);
				break;
			}
			finally
			{
				constructingCopper = false;
			}
		}
	}

	private static int CopperWeather(string id)
	{
		if (!id.Contains("oxidized"))
		{
			if (!id.Contains("weathered"))
			{
				if (!id.Contains("exposed"))
				{
					return 0;
				}
				return 1;
			}
			return 2;
		}
		return 3;
	}

	private bool TryMakeCopperStatue(Actor a)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int cell = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		if (!GolemPatternAir(cell, component))
		{
			return false;
		}
		string value = MinecraftPairedBlocks.Facing(a.health.transform.forward);
		if (!component.SetBlockFromCommand(cell, "minecraft:oxidized_copper_golem_statue", new Dictionary<string, string>
		{
			{ "facing", value },
			{
				"copper_golem_pose",
				CopperPoses[UnityEngine.Random.Range(0, 4)]
			},
			{ "waterlogged", "false" }
		}))
		{
			return false;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(cell);
		if (!string.IsNullOrEmpty(a.health.CustomName))
		{
			minecraftPlacedBlock.state["school_custom_name"] = a.health.CustomName;
		}
		MinecraftItemStack[] array = new MinecraftItemStack[2] { a.copperHeld, a.copperAntenna };
		foreach (MinecraftItemStack minecraftItemStack in array)
		{
			if (!minecraftItemStack.IsEmpty)
			{
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition);
			}
		}
		MinecraftAudio.PlayAt("entity.copper_golem.become_statue", a.health.FeetPosition);
		Remove(a.health);
		return true;
	}

	public bool TryUseCopperStatue(MinecraftPlacedBlock block, int slot)
	{
		if (block == null || !block.blockId.EndsWith("copper_golem_statue", StringComparison.Ordinal))
		{
			return false;
		}
		if (slot < 0)
		{
			slot = inventory.selected;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		bool flag = block.blockId.Contains("waxed_");
		int num = CopperWeather(block.blockId);
		if (slot2.id.EndsWith("_axe", StringComparison.Ordinal))
		{
			if (!flag && num == 0)
			{
				if (actors.Count((Actor a) => a.health != null && !a.health.IsDead) >= 256)
				{
					return true;
				}
				GameObject gameObject = Summon("copper_golem", MinecraftBlockWorld.CellOrigin(block.cell) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock, initialize: false);
				if (dictionary.TryGetValue("school_custom_name", out var value))
				{
					gameObject.GetComponent<MinecraftNpcHealth>().SetCustomName(value);
				}
				Vector3Int vector3Int = MinecraftContainers.Direction(MinecraftContainers.State(block, "facing", "north"));
				gameObject.transform.rotation = Quaternion.LookRotation(vector3Int);
				component.RemoveForPriming(block, dropContents: false);
				MinecraftAudio.PlayAt("entity.copper_golem.spawn", gameObject.transform.position);
			}
			else
			{
				component.SetBlockFromCommand(block.cell, "minecraft:" + (flag ? CopperStages[num] : CopperStages[num - 1]) + "copper_golem_statue", dictionary);
				MinecraftAudio.PlayAt(flag ? "item.axe.wax_off" : "item.axe.scrape", block.transform.position);
			}
			if (!manager.isCreative)
			{
				inventory.DamageSlot(slot, 1);
			}
		}
		else if (slot2.id == "minecraft:honeycomb" && !flag)
		{
			component.SetBlockFromCommand(block.cell, "minecraft:waxed_" + CopperStages[num] + "copper_golem_statue", dictionary);
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			MinecraftAudio.PlayAt("item.honeycomb.wax_on", block.transform.position);
		}
		else
		{
			int num2 = Array.IndexOf(CopperPoses, MinecraftContainers.State(block, "copper_golem_pose", "standing"));
			dictionary["copper_golem_pose"] = CopperPoses[(num2 + 1) % 4];
			component.UpdatePlacedState(block, dictionary);
			MinecraftAudio.PlayAt("entity.copper_golem.become_statue", block.transform.position);
		}
		motor.TriggerSwing();
		return true;
	}

	public static void CopperStatueDrops(MinecraftPlacedBlock block, List<MinecraftItemStack> drops)
	{
		if (block == null || !MinecraftCopperStatueModels.Supports(block.blockId))
		{
			return;
		}
		foreach (MinecraftItemStack drop in drops)
		{
			if (MinecraftCopperStatueModels.Supports(drop.id))
			{
				drop.components["minecraft:block_state"] = "{copper_golem_pose:" + MinecraftContainerContents.Quote(MinecraftContainers.State(block, "copper_golem_pose", "standing")) + "}";
				if (block.state.TryGetValue("school_custom_name", out var value))
				{
					drop.components["minecraft:custom_name"] = MinecraftContainerContents.Quote(value);
				}
			}
		}
	}

	public void RegisterCreakingHeart(MinecraftPlacedBlock block)
	{
		if (block != null && block.blockId == "minecraft:creaking_heart" && !creakingHearts.ContainsKey(block.cell))
		{
			creakingHearts[block.cell] = new CreakingHeart();
		}
	}

	private void TrackCreakingHearts()
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		if (!(component != null))
		{
			return;
		}
		foreach (MinecraftPlacedBlock placedBlock in component.PlacedBlocks)
		{
			RegisterCreakingHeart(placedBlock);
		}
	}

	public bool CreakingStopsMotion(MinecraftNpcHealth health)
	{
		if (health != null && health.EntityId == "minecraft:creaking")
		{
			Actor actor = FindActor(health);
			if (actor != null)
			{
				if (actor.CreakingCanMove)
				{
					return actor.CreakingTearingDown;
				}
				return true;
			}
		}
		return false;
	}

	public bool CreakingFireImmune(MinecraftNpcHealth health)
	{
		if (health != null && health.EntityId == "minecraft:creaking")
		{
			return FindActor(health)?.CreakingHome.HasValue ?? false;
		}
		return false;
	}

	public bool? HandleCreakingDamage(MinecraftNpcHealth health, float amount, Vector3? position, string type, bool player, MinecraftNpcHealth attacker)
	{
		if (health.EntityId != "minecraft:creaking")
		{
			return null;
		}
		Actor actor = FindActor(health);
		if (actor != null && actor.CreakingHome.HasValue)
		{
			MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(type);
			if (definition == null || !definition.Has("bypasses_invulnerability"))
			{
				if (actor.CreakingTearingDown || actor.age - actor.CreakingSwayStart < 8)
				{
					return false;
				}
				MinecraftDamageTypes.Definition definition2 = MinecraftDamageTypes.Get(type);
				if ((definition2 != null && definition2.Has("is_fire")) || (!player && attacker == null && (definition2 == null || !definition2.Has("is_projectile"))))
				{
					return false;
				}
				actor.CreakingSwayStart = actor.age;
				MinecraftAudio.PlayAt("entity.creaking.sway", health.FeetPosition);
				MinecraftSculk.Emit(13, health.FeetPosition, player: false, sneaking: false, health);
				if (player && creakingHearts.TryGetValue(actor.CreakingHome.Value, out var value) && value.protector == actor && value.emitter <= 0)
				{
					value.emitter = 100;
					value.emitterTarget = health.BodyBounds.center;
					CreakingTrails(actor.CreakingHome.Value, value, 20);
					MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(actor.CreakingHome.Value);
					if (minecraftPlacedBlock != null && CreakingState(minecraftPlacedBlock, "creaking_heart_state", "uprooted") == "awake")
					{
						for (int num = UnityEngine.Random.Range(2, 4); num > 0; num--)
						{
							SpreadCreakingResin(actor.CreakingHome.Value);
						}
					}
				}
				return true;
			}
		}
		return null;
	}

	private void SetCreakingActive(Actor a, bool active)
	{
		if (a.CreakingActive != active)
		{
			a.CreakingActive = active;
			a.HasPlayerTarget = active;
			MinecraftAudio.PlayAt(active ? "entity.creaking.activate" : "entity.creaking.deactivate", a.health.FeetPosition);
			MinecraftSculk.Emit(13, a.health.FeetPosition, player: false, sneaking: false, a.health);
		}
	}

	private bool TickCreaking(Actor a)
	{
		if (a.definition.id != "minecraft:creaking")
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (a.CreakingHome.HasValue && !a.CreakingTearingDown)
		{
			Vector3Int value = a.CreakingHome.Value;
			MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(value);
			if (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId != "minecraft:creaking_heart")
			{
				BeginCreakingTeardown(a);
			}
			else
			{
				if (!creakingHearts.TryGetValue(value, out var value2))
				{
					value2 = (creakingHearts[value] = new CreakingHeart());
				}
				if (value2.protector == null || value2.protector.health == null)
				{
					value2.protector = a;
				}
				else if (value2.protector != a)
				{
					a.health.Kill();
					return true;
				}
				a.health.Extinguish();
			}
		}
		if (a.CreakingTearingDown)
		{
			int num = a.age - a.CreakingDeathStart;
			if (num > a.creakingFlicker)
			{
				a.creakingFlicker = num + UnityEngine.Random.Range(a.CreakingEyes ? 2 : (num / 4), (a.CreakingEyes ? 8 : (num / 2)) + 1);
				a.CreakingEyes = !a.CreakingEyes;
			}
			if (num > 45)
			{
				FinishCreakingTeardown(a);
			}
			a.Goal = "creaking_tear_down";
			return true;
		}
		bool flag = !manager.isCreative && !manager.isSpectator && !stats.IsDead && (base.transform.position - feetPosition).sqrMagnitude < 1024f * unitsPerBlock * unitsPerBlock;
		bool flag2 = true;
		if (!flag)
		{
			SetCreakingActive(a, active: false);
		}
		else
		{
			MinecraftItemStack slot = inventory.GetSlot(39);
			bool flag3 = slot != null && slot.id == "minecraft:carved_pumpkin";
			if ((!a.CreakingActive || !flag3) && PlayerLooksAtCreaking(a))
			{
				if (a.CreakingActive)
				{
					flag2 = false;
				}
				else if ((base.transform.position - feetPosition).sqrMagnitude < 144f * unitsPerBlock * unitsPerBlock)
				{
					SetCreakingActive(a, active: true);
					flag2 = false;
				}
			}
		}
		if (flag2 != a.CreakingCanMove)
		{
			a.CreakingCanMove = flag2;
			MinecraftAudio.PlayAt(flag2 ? "entity.creaking.unfreeze" : "entity.creaking.freeze", feetPosition);
			MinecraftSculk.Emit(13, feetPosition, player: false, sneaking: false, a.health);
			if (!flag2)
			{
				a.vx = (a.vz = 0f);
				a.health.Teleport(a.health.transform.position);
				a.motionReady = false;
			}
		}
		a.HasPlayerTarget = a.CreakingActive && flag && Visible(a, PlayerBounds().center);
		a.mobTarget = null;
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return true;
		}
		Vector3 direction = Vector3.zero;
		float num2 = 0f;
		if (flag2)
		{
			if (a.HasPlayerTarget)
			{
				bool num3 = WithinMeleeRange(a);
				if (!num3)
				{
					direction = Direction(a, base.transform.position);
					num2 = 0.4f;
				}
				if (num3 && a.attackCooldown <= 0)
				{
					a.attackCooldown = 40;
					a.CreakingAttackStart = a.age;
					MinecraftAudio.PlayAt("entity.creaking.attack", feetPosition);
					combat.ReceiveNpcAttack(a.health, Mathf.Max(0, 3 + 3 * (a.health.Amplifier("strength") + 1) - 4 * (a.health.Amplifier("weakness") + 1)));
				}
				FaceSimpleMob(a, base.transform.position - feetPosition);
			}
			else
			{
				if (--a.creakingIdle <= 0)
				{
					a.creakingIdle = UnityEngine.Random.Range(30, 61);
					a.wander = ((UnityEngine.Random.Range(0, 5) == 0) ? feetPosition : RandomDestination(a, 10));
				}
				if ((a.wander - feetPosition).sqrMagnitude > unitsPerBlock * unitsPerBlock)
				{
					direction = Direction(a, a.wander);
					num2 = 0.120000005f;
				}
				FaceSimpleMob(a, direction);
			}
			if (a.CreakingHome.HasValue && direction.sqrMagnitude > 0f)
			{
				Vector3 vector = MinecraftBlockWorld.CellOrigin(a.CreakingHome.Value) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock;
				Vector3 vector2 = feetPosition + direction.normalized * unitsPerBlock;
				if ((vector2 - vector).sqrMagnitude > 1024f * unitsPerBlock * unitsPerBlock && (vector2 - vector).sqrMagnitude > (feetPosition - vector).sqrMagnitude)
				{
					direction = Vector3.zero;
					num2 = 0f;
				}
			}
		}
		Move(a, direction, num2 * EffectSpeed(a));
		a.body.rotation = Quaternion.identity;
		a.Goal = ((!flag2) ? "creaking_frozen" : (a.HasPlayerTarget ? "creaking_attack" : "creaking_idle"));
		if (!a.CreakingActive)
		{
			WildlifeAmbient(a);
		}
		return true;
	}

	private bool PlayerLooksAtCreaking(Actor a)
	{
		Vector3 vector = base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock;
		Vector3 lhs = Quaternion.Euler(manager.minecraftCamera.GetComponent<MinecraftCamera>().xRotation, base.transform.eulerAngles.y, 0f) * Vector3.forward;
		float[] array = new float[3] { 2.3f, 0.5f, 1.15f };
		foreach (float num in array)
		{
			Vector3 delta = a.health.FeetPosition + Vector3.up * num * motor.unitsPerBlock - vector;
			if (Vector3.Dot(lhs, delta.normalized) > 0.5f && CreakingVisualClear(vector, delta))
			{
				return true;
			}
		}
		return false;
	}

	private bool CreakingVisualClear(Vector3 eye, Vector3 delta)
	{
		bool queriesHitBackfaces = Physics.queriesHitBackfaces;
		Physics.queriesHitBackfaces = true;
		try
		{
			int num;
			while ((num = Physics.RaycastNonAlloc(eye, delta.normalized, sightHits, delta.magnitude, -1, QueryTriggerInteraction.Ignore)) == sightHits.Length)
			{
				Array.Resize(ref sightHits, sightHits.Length * 2);
			}
			for (int i = 0; i < num; i++)
			{
				Collider collider = sightHits[i].collider;
				if (motor.IsSelf(collider) || collider.GetComponentInParent<MinecraftNpcHealth>() != null)
				{
					continue;
				}
				MinecraftPlacedBlock componentInParent = collider.GetComponentInParent<MinecraftPlacedBlock>();
				if (componentInParent != null)
				{
					switch (MinecraftBlockCatalog.Get(componentInParent.blockId)?.blockClass)
					{
					case "TransparentBlock":
					case "StainedGlassBlock":
					case "IceBlock":
					case "FrostedIceBlock":
						continue;
					}
					if (componentInParent.blockId == "minecraft:glass" || componentInParent.blockId.EndsWith("_stained_glass", StringComparison.Ordinal))
					{
						continue;
					}
				}
				return false;
			}
			return true;
		}
		finally
		{
			Physics.queriesHitBackfaces = queriesHitBackfaces;
		}
	}

	private void BeginCreakingTeardown(Actor a)
	{
		if (!a.CreakingTearingDown)
		{
			a.CreakingTearingDown = true;
			a.CreakingCanMove = false;
			a.HasPlayerTarget = false;
			a.CreakingDeathStart = a.age;
			a.health.Teleport(a.health.transform.position);
			a.vx = (a.vz = (a.vertical = 0f));
			a.health.ExperienceConsumed = true;
			MinecraftAudio.PlayAt("entity.creaking.twitch", a.health.FeetPosition);
		}
	}

	private void FinishCreakingTeardown(Actor a)
	{
		MinecraftTerrainParticles component = GetComponent<MinecraftTerrainParticles>();
		component?.EmitCrumble("minecraft:pale_oak_wood", a.health.BodyBounds, 100);
		component?.EmitCrumble("minecraft:creaking_heart", a.health.BodyBounds, 10);
		MinecraftAudio.PlayAt("entity.creaking.death", a.health.FeetPosition);
		Remove(a.health);
	}

	private static string CreakingState(MinecraftPlacedBlock block, string key, string fallback)
	{
		if (!block.state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static void SetCreakingState(MinecraftBlockWorld world, MinecraftPlacedBlock block, string key, string value)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
		dictionary[key] = value;
		world.UpdatePlacedState(block, dictionary);
	}

	public int CreakingHeartOutput(MinecraftPlacedBlock block)
	{
		if (!creakingHearts.TryGetValue(block.cell, out var value))
		{
			return 0;
		}
		return value.analog;
	}

	private void TickCreakingHearts()
	{
		if (creakingHearts.Count == 0)
		{
			return;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		if (component == null)
		{
			return;
		}
		creakingHeartCells.Clear();
		creakingHeartCells.AddRange(creakingHearts.Keys);
		foreach (Vector3Int creakingHeartCell in creakingHeartCells)
		{
			CreakingHeart creakingHeart = creakingHearts[creakingHeartCell];
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(creakingHeartCell);
			Actor actor = creakingHeart.protector;
			if (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId != "minecraft:creaking_heart")
			{
				if (actor != null && actor.health != null && !actor.health.IsDead)
				{
					BeginCreakingTeardown(actor);
				}
				creakingHearts.Remove(creakingHeartCell);
				continue;
			}
			if (actor != null && (actor.health == null || actor.health.IsDead))
			{
				actor = (creakingHeart.protector = null);
			}
			Vector3 vector = MinecraftBlockWorld.CellOrigin(creakingHeartCell) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock;
			int num = ((actor != null) ? (15 - Mathf.FloorToInt(Mathf.Clamp(Vector3.Distance(vector, actor.health.FeetPosition) / motor.unitsPerBlock, 0f, 32f) / 32f * 15f)) : 0);
			if (num != creakingHeart.analog)
			{
				creakingHeart.analog = num;
				GetComponent<MinecraftRedstoneWorld>()?.NotifyAnalogChanged();
			}
			if (creakingHeart.emitter > 0)
			{
				if (actor != null)
				{
					creakingHeart.emitterTarget = actor.health.BodyBounds.center;
				}
				if (creakingHeart.emitter > 50)
				{
					CreakingTrails(creakingHeartCell, creakingHeart, 1);
					CreakingTrails(creakingHeartCell, creakingHeart, 1, towardCreaking: true);
				}
				if (creakingHeart.emitter % 10 == 0)
				{
					MinecraftAudio.PlayAt("block.creaking_heart.hurt", Vector3.Lerp(creakingHeart.emitterTarget, vector + Vector3.up * 0.5f * motor.unitsPerBlock, 0.2f + 0.8f * (float)(100 - creakingHeart.emitter) / 100f), (float)creakingHeart.emitter / 200f + 0.5f);
				}
				creakingHeart.emitter--;
			}
			if (creakingHeart.ticker-- > 0)
			{
				continue;
			}
			creakingHeart.ticker = UnityEngine.Random.Range(20, 25);
			string text = CreakingState(minecraftPlacedBlock, "creaking_heart_state", "uprooted");
			if (actor == null && !CreakingHeartLogs(component, minecraftPlacedBlock))
			{
				if (text != "uprooted")
				{
					SetCreakingState(component, minecraftPlacedBlock, "creaking_heart_state", "uprooted");
				}
				continue;
			}
			if (text == "uprooted")
			{
				SetCreakingState(component, minecraftPlacedBlock, "creaking_heart_state", "dormant");
				text = "dormant";
			}
			if (actor != null)
			{
				Vector3 point = base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock;
				actor.creakingStuck = (actor.health.BodyBounds.Contains(point) ? (actor.creakingStuck + 1) : 0);
				if ((text != "awake" && !actor.health.PersistenceRequired) || Vector3.Distance(vector, actor.health.FeetPosition) > 34f * motor.unitsPerBlock || actor.creakingStuck > 4)
				{
					FinishCreakingTeardown(actor);
					creakingHeart.protector = null;
				}
			}
			else if (text == "awake" && stats.difficulty != 0 && MinecraftCommandRules.GetBool("spawn_mobs") && !manager.isSpectator && (base.transform.position - vector).sqrMagnitude < 1024f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				SpawnCreakingProtector(creakingHeartCell, creakingHeart);
			}
		}
	}

	private bool CreakingHeartLogs(MinecraftBlockWorld world, MinecraftPlacedBlock heart)
	{
		string text = CreakingState(heart, "axis", "y");
		Vector3Int vector3Int = ((text == "x") ? Vector3Int.right : ((text == "z") ? new Vector3Int(0, 0, 1) : Vector3Int.up));
		int[] array = new int[2] { -1, 1 };
		foreach (int num in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(heart.cell + vector3Int * num);
			if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "minecraft:pale_oak_logs") || CreakingState(minecraftPlacedBlock, "axis", "y") != text)
			{
				return false;
			}
		}
		return true;
	}

	private void SpawnCreakingProtector(Vector3Int cell, CreakingHeart heart)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		for (int i = 0; i < 5; i++)
		{
			Vector3 origin = new Vector3((float)(cell.x + UnityEngine.Random.Range(-16, 17)) + 0.5f, cell.y + 8, (float)(cell.z + UnityEngine.Random.Range(-16, 17)) + 0.5f) * unitsPerBlock;
			if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(origin, Vector3.down), 16f * unitsPerBlock, out var nearest))
			{
				continue;
			}
			MinecraftPlacedBlock componentInParent = nearest.collider.GetComponentInParent<MinecraftPlacedBlock>();
			if ((componentInParent != null && MinecraftBlockCatalog.HasTag(componentInParent.blockId, "minecraft:leaves")) || nearest.normal.y < 0.5f)
			{
				continue;
			}
			Vector3 point = nearest.point;
			DVec dVec = motor.ToBlocks(point) + new DVec(-0.45, 0.001, -0.45);
			DVec max = dVec + new DVec(0.9, 2.699, 0.9);
			shapes.Clear();
			motor.World.GetShapes(new DBox(dVec, max), shapes);
			bool flag = false;
			foreach (DBox shape in shapes)
			{
				if (shape.Intersects(new DBox(dVec, max)))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				try
				{
					GameObject gameObject = Summon("minecraft:creaking", point);
					Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
					actor.CreakingHome = cell;
					heart.protector = actor;
					MinecraftAudio.PlayAt("entity.creaking.spawn", point);
					MinecraftAudio.PlayAt("block.creaking_heart.spawn", MinecraftBlockWorld.CellOrigin(cell));
					break;
				}
				catch (MinecraftCommandException)
				{
					break;
				}
			}
		}
	}

	private void CreakingTrails(Vector3Int cell, CreakingHeart heart, int count, bool towardCreaking = false)
	{
		Bounds bounds = ((heart.protector != null && heart.protector.health != null) ? heart.protector.health.BodyBounds : new Bounds(heart.emitterTarget, Vector3.zero));
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = bounds.min + Vector3.Scale(bounds.size, new Vector3(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value));
			Vector3 vector2 = MinecraftBlockWorld.CellOrigin(cell) + new Vector3(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value) * motor.unitsPerBlock;
			MinecraftVisualEffects.Trail(towardCreaking ? vector2 : vector, towardCreaking ? vector : vector2, towardCreaking ? 16545810 : 6250335, UnityEngine.Random.Range(10, 50));
		}
	}

	private bool SpreadCreakingResin(Vector3Int cell)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Queue<KeyValuePair<Vector3Int, int>> queue = new Queue<KeyValuePair<Vector3Int, int>>();
		HashSet<Vector3Int> hashSet = new HashSet<Vector3Int>();
		queue.Enqueue(new KeyValuePair<Vector3Int, int>(cell, 0));
		Vector3Int[] array = new Vector3Int[6]
		{
			Vector3Int.down,
			Vector3Int.up,
			new Vector3Int(0, 0, -1),
			new Vector3Int(0, 0, 1),
			Vector3Int.left,
			Vector3Int.right
		};
		string[] array2 = new string[6] { "up", "down", "south", "north", "east", "west" };
		while (queue.Count > 0 && hashSet.Count < 64)
		{
			KeyValuePair<Vector3Int, int> keyValuePair = queue.Dequeue();
			if (!hashSet.Add(keyValuePair.Key))
			{
				continue;
			}
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(keyValuePair.Key);
			bool flag = minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "minecraft:pale_oak_logs");
			int num = UnityEngine.Random.Range(0, 6);
			for (int i = 0; i < 6; i++)
			{
				int num2 = (num + i) % 6;
				Vector3Int vector3Int = keyValuePair.Key + array[num2];
				MinecraftPlacedBlock minecraftPlacedBlock2 = component.BlockAt(vector3Int);
				if (keyValuePair.Value < 2 && minecraftPlacedBlock2 != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock2.blockId, "minecraft:pale_oak_logs"))
				{
					queue.Enqueue(new KeyValuePair<Vector3Int, int>(vector3Int, keyValuePair.Value + 1));
				}
				if (!flag)
				{
					continue;
				}
				if (minecraftPlacedBlock2 == null)
				{
					Dictionary<string, string> state = new Dictionary<string, string> { 
					{
						array2[num2],
						"true"
					} };
					if (component.PlaceFromFalling(vector3Int, "minecraft:resin_clump", state))
					{
						MinecraftAudio.PlayAt("block.resin.place", MinecraftBlockWorld.CellOrigin(vector3Int));
						return true;
					}
				}
				else if (minecraftPlacedBlock2.blockId == "minecraft:resin_clump" && CreakingState(minecraftPlacedBlock2, array2[num2], "false") != "true")
				{
					SetCreakingState(component, minecraftPlacedBlock2, array2[num2], "true");
					MinecraftAudio.PlayAt("block.resin.place", MinecraftBlockWorld.CellOrigin(vector3Int));
					return true;
				}
			}
		}
		return false;
	}

	public static string ResolveEntityId(string id)
	{
		string text = MinecraftItemRegistry.NormalizeId(id);
		if (id != null && !id.Contains(":") && !MinecraftCommandRegistry.EntityTypes.Contains(text) && SchoolIds.Contains("school:" + id))
		{
			return "school:" + id;
		}
		return text;
	}

	public static bool IsSupported(string id)
	{
		return SummonableIds.Contains(ResolveEntityId(id));
	}

	public static Definition GetDefinition(string id)
	{
		return Definitions.FirstOrDefault((Definition d) => d.id == MinecraftItemRegistry.NormalizeId(id));
	}

	public void EnterMode()
	{
		Resolve();
		TrackAnimalEggs();
		TrackSnifferEggs();
		TrackCreakingHearts();
		active = true;
		if (root == null)
		{
			root = new GameObject("Minecraft summoned entities");
		}
		root.SetActive(value: true);
		foreach (Actor actor in actors)
		{
			if (actor.health != null)
			{
				combat.RegisterSpawnedNpc(actor.health);
				ResetInterpolation(actor);
			}
		}
	}

	public void ExitMode()
	{
		active = false;
		if (root != null)
		{
			root.SetActive(value: false);
		}
	}

	public void ClearProjectiles()
	{
		ClearShulkerShots();
		ClearEvokerFangs();
		foreach (Arrow arrow in arrows)
		{
			if (arrow.visual != null)
			{
				UnityEngine.Object.Destroy(arrow.visual.GetComponent<MeshFilter>().sharedMesh);
				UnityEngine.Object.Destroy(arrow.visual);
			}
		}
		arrows.Clear();
		ClearEggs();
		ClearFireballs();
		ClearBossProjectiles();
		ClearSmallFireballs();
	}

	private void Resolve()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		motor = GetComponent<MinecraftPlayerController>();
		stats = GetComponent<MinecraftPlayerStats>();
		combat = GetComponent<MinecraftCombat>();
		inventory = GetComponent<MinecraftInventory>();
	}

	private void OnDestroy()
	{
		Actor[] array = actors.ToArray();
		foreach (Actor actor in array)
		{
			actor.crystalBeam?.Dispose();
			RemoveAnimalPassengers(actor);
		}
		ClearHappyGhastPassengers();
		ClearProjectiles();
		foreach (Mesh value in eggMeshes.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		foreach (Material value2 in eggMaterials.Values)
		{
			if (value2 != null)
			{
				UnityEngine.Object.Destroy(value2);
			}
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}

	public GameObject Summon(string id, Vector3 feet, bool initialize = true, string chickenVariant = "temperate")
	{
		Resolve();
		id = ResolveEntityId(id);
		if (!active || !manager.isMinecraftMode)
		{
			throw new MinecraftCommandException("Entities can only be summoned in Minecraft mode");
		}
		if (!IsSupported(id))
		{
			throw new MinecraftCommandException("Entity type '" + id + "' is not implemented in this school");
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = feet / unitsPerBlock;
		if (float.IsNaN(vector.x) || float.IsNaN(vector.y) || float.IsNaN(vector.z) || float.IsInfinity(vector.x) || float.IsInfinity(vector.y) || float.IsInfinity(vector.z) || vector.x < -30000000f || vector.x >= 30000000f || vector.z < -30000000f || vector.z >= 30000000f || vector.y < -20000000f || vector.y >= 20000000f)
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text("commands.summon.invalidPosition"));
		}
		if (id == "minecraft:painting")
		{
			return GetComponent<MinecraftPaintings>().Summon(feet);
		}
		if (id == "minecraft:tnt")
		{
			return MinecraftExplosives.Prime(feet);
		}
		if (id == "minecraft:fireball")
		{
			return SpawnFireball(feet, Vector3.zero).gameObject;
		}
		if (id == "minecraft:small_fireball")
		{
			return SpawnSmallFireball(feet, Vector3.zero).gameObject;
		}
		if (id == "minecraft:wither_skull" || id == "minecraft:dragon_fireball")
		{
			return SpawnBossProjectile(id, feet, Vector3.zero).gameObject;
		}
		if (id == "minecraft:egg")
		{
			return SpawnEggProjectile(feet, default(DVec), new MinecraftItemStack("minecraft:egg")).visual;
		}
		if (MinecraftBoats.IsBoat(id))
		{
			return GetComponent<MinecraftBoats>().Spawn(id, feet).gameObject;
		}
		if (id == "minecraft:minecart")
		{
			MinecraftRails component = GetComponent<MinecraftRails>();
			if (component == null)
			{
				throw new MinecraftCommandException("The school's minecart service is unavailable");
			}
			return component.SpawnCart(feet).gameObject;
		}
		if (actors.Count((Actor a) => a.health != null && !a.health.IsDead) >= 256)
		{
			throw new MinecraftCommandException("The school's limit of 256 active summoned mobs has been reached");
		}
		Definition definition = GetDefinition(id);
		if (definition != null && definition.hostile && stats.difficulty == MinecraftPlayerStats.Difficulty.Peaceful)
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text("commands.summon.failed.peaceful"));
		}
		MinecraftNpcHealth minecraftNpcHealth = null;
		if (definition == null)
		{
			minecraftNpcHealth = MinecraftNpcHealth.All.FirstOrDefault((MinecraftNpcHealth n) => n != null && !n.IsRuntimeSpawned && n.EntityId == id);
			if (minecraftNpcHealth == null)
			{
				throw new MinecraftCommandException("No original school actor is available for '" + id + "'");
			}
			Bounds bodyBounds = minecraftNpcHealth.BodyBounds;
			definition = new Definition(id.Substring(7), minecraftNpcHealth.DisplayName, bodyBounds.size.x / unitsPerBlock, bodyBounds.size.y / unitsPerBlock, minecraftNpcHealth.MaxHealth, (id == "school:baldi") ? 0.28f : 0.22f, minecraftNpcHealth.attackDamage, minecraftNpcHealth.armor, minecraftNpcHealth.experienceReward, minecraftNpcHealth.naturallyHostile, minecraftNpcHealth.undead)
			{
				id = id,
				model = null
			};
			return SummonNative(minecraftNpcHealth, definition, feet);
		}
		GameObject gameObject = new GameObject("Minecraft " + definition.name);
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		gameObject.transform.position = feet;
		Transform transform = new GameObject("Entity collision box").transform;
		transform.SetParent(gameObject.transform, worldPositionStays: false);
		BoxCollider boxCollider = transform.gameObject.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.size = new Vector3(definition.width, definition.height, definition.width) * unitsPerBlock;
		boxCollider.center = Vector3.up * definition.height * unitsPerBlock / 2f;
		Transform transform2 = new GameObject("Interpolated entity appearance").transform;
		transform2.SetParent(gameObject.transform, worldPositionStays: false);
		MinecraftEntityPose minecraftEntityPose = null;
		MinecraftEntityPose minecraftEntityPose2 = null;
		string text = definition.model;
		if (id == "minecraft:chicken" && (chickenVariant == "warm" || chickenVariant == "cold"))
		{
			text = text + "_" + chickenVariant;
		}
		minecraftEntityPose = MinecraftEntityModels.Create(transform2, text, unitsPerBlock);
		if (CanBeBaby(id))
		{
			minecraftEntityPose2 = MinecraftEntityModels.Create(transform2, text + "_baby", unitsPerBlock);
			minecraftEntityPose2.gameObject.SetActive(value: false);
		}
		MinecraftNpcHealth minecraftNpcHealth2 = gameObject.AddComponent<MinecraftNpcHealth>();
		minecraftNpcHealth2.ConfigureEntity(id, definition.name, definition.health, definition.damage, definition.armor, (definition.xp == 1) ? UnityEngine.Random.Range(1, 4) : definition.xp, definition.undead, definition.hostile);
		combat.RegisterSpawnedNpc(minecraftNpcHealth2);
		Actor actor = new Actor
		{
			definition = definition,
			health = minecraftNpcHealth2,
			pose = minecraftEntityPose,
			adultPose = minecraftEntityPose,
			babyPose = minecraftEntityPose2,
			body = transform,
			VisualRoot = transform2,
			previousHealth = minecraftNpcHealth2.Health,
			wander = feet,
			waypoint = feet,
			eggTime = UnityEngine.Random.Range(6000, 12000),
			chickenVariant = chickenVariant,
			sensorTicks = UnityEngine.Random.Range(0, 20)
		};
		actors.Add(actor);
		InitializeGolem(actor);
		InitializeWardenEnderman(actor);
		InitializeHappyGhast(actor);
		InitializeSimpleMob(actor);
		InitializeBoss(actor);
		InitializeElementalMob(actor, initialize);
		InitializePassiveMob(actor);
		InitializeCompanion(actor);
		InitializeWildPassive(actor);
		InitializeSchoolWildlife(actor);
		InitializeRaidMob(actor);
		InitializePhantom(actor);
		InitializeDrowned(actor);
		InitializePiglin(actor, initialize);
		InitializeShulker(actor);
		ResetInterpolation(actor);
		if (initialize && IsZombieFamily(id) && UnityEngine.Random.value < 0.05f)
		{
			SetBaby(actor, baby: true);
		}
		InitializeAquaticMob(actor, initialize);
		InitializeAmphibian(actor, initialize);
		InitializeNautilus(actor, initialize);
		InitializeHoglin(actor, initialize);
		InitializeRideable(actor, initialize);
		InitializeUtilityMob(actor, initialize);
		MinecraftSculk.Emit(14, feet, player: false);
		return gameObject;
	}

	public void Remove(MinecraftNpcHealth health)
	{
		Actor actor = actors.FirstOrDefault((Actor a) => a.health == health);
		if (actor != null)
		{
			actor.crystalBeam?.Dispose();
			if (actor.shoulderPose != null)
			{
				UnityEngine.Object.Destroy(actor.shoulderPose.gameObject);
			}
			RemoveVillager(actor);
			CloseCopperTarget(actor);
			if (actor == riddenLlama)
			{
				DismountLlama();
			}
			RemoveAnimalPassengers(actor);
			RemoveHappyGhastPassengers(actor);
			combat.UnregisterSpawnedNpc(health);
			actors.Remove(actor);
			if (health != null)
			{
				health.gameObject.SetActive(value: false);
				UnityEngine.Object.Destroy(health.gameObject);
			}
		}
	}

	public void SimulateTick()
	{
		if (!active || manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		villageTicks++;
		TickAnimalEggs();
		TickParrotShoulders();
		TickCreakingHearts();
		for (int num = actors.Count - 1; num >= 0; num--)
		{
			Actor actor = actors[num];
			if (actor.health == null)
			{
				actors.RemoveAt(num);
			}
			else if (actor.health.IsDead)
			{
				if (!TickBossDeath(actor))
				{
					if (!actor.lootDropped)
					{
						RemoveHappyGhastPassengers(actor);
						actor.lootDropped = true;
						if (!actor.exploded)
						{
							DropLoot(actor);
						}
					}
					if (actor.pose != null)
					{
						actor.pose.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sqrt(Mathf.Clamp01((float)(actor.deathAge - 1) / 20f * 1.6f)) * 90f);
					}
					if (++actor.deathAge > 20)
					{
						SplitCubeOnRemoval(actor);
						OnUtilityMobDeath(actor);
						Remove(actor.health);
					}
				}
			}
			else if (actor.NativeClone == null && actor.definition.hostile && stats.difficulty == MinecraftPlayerStats.Difficulty.Peaceful)
			{
				Remove(actor.health);
			}
			else
			{
				BeginRenderTick(actor);
				TickActor(actor);
				ApplyBsodaPush(actor);
				EndRenderTick(actor);
			}
		}
		TickSnifferEggs();
		TickAnimalPassengers();
		TickShulkerShots();
		TickEvokerFangs();
		TickHappyGhastPassengers();
		TickArrows();
		TickEggs();
		TickFireballs();
		TickBossProjectiles();
		TickSmallFireballs();
		TickSchoolNaturalSpawns();
	}

	private bool WithinMeleeRange(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Bounds bodyBounds = a.health.BodyBounds;
		float num = (Mathf.Sqrt(2.04f) - 0.6f) * unitsPerBlock;
		bodyBounds.Expand(new Vector3(num * 2f, 0f, num * 2f));
		return bodyBounds.Intersects(PlayerBounds());
	}

	private Bounds PlayerBounds()
	{
		float unitsPerBlock = motor.unitsPerBlock;
		float num = ((motor.Simulation != null) ? ((float)motor.Simulation.Height) : 1.8f);
		return new Bounds(base.transform.position + Vector3.up * num * unitsPerBlock / 2f, new Vector3(0.6f, num, 0.6f) * unitsPerBlock);
	}

	private Vector3 Move(Actor a, Vector3 direction, float speed, bool strafing = false)
	{
		if (motor.World == null || a.health.PhysicsOwnsMotion)
		{
			return Vector3.zero;
		}
		TryLeashFollow(a, ref direction, ref speed);
		if (a.definition.speed > 0f)
		{
			speed *= Mathf.Max(0f, 1f - a.health.FrostSpeedPenalty / a.definition.speed);
		}
		_ = motor.unitsPerBlock;
		PrepareMotion(a);
		DBox motionBox = a.motionBox;
		Bounds bounds = new Bounds(motor.ToWorld((motionBox.min + motionBox.max) * 0.5), motor.ToWorld(motionBox.max - motionBox.min));
		MobFluid fluid = SampleMobFluid(bounds);
		BeginMobFluid(a, fluid);
		bool falling = a.vertical <= 0f;
		if (a.definition.id == "minecraft:chicken" && !a.grounded && a.vertical < 0f)
		{
			a.vertical *= 0.6f;
		}
		double y = ((a.definition.id == "minecraft:creaking") ? 1.0625 : ((a.definition.id == "minecraft:enderman" || a.definition.id == "minecraft:iron_golem" || a.definition.id == "minecraft:warden" || a.definition.id == "minecraft:ravager" || a.definition.id == "minecraft:copper_golem" || IsLlamaKind(a.definition.id) || IsEquine(a.definition.id)) ? 1.0 : (IsCamel(a.definition.id) ? 1.5 : 0.6)));
		bool grounded = a.grounded;
		float num = ((fluid.kind != null) ? 0.02f : (grounded ? speed : 0.02f)) * (strafing ? 1f : Mathf.Min(1f, speed));
		a.vx += direction.x * num;
		a.vz += direction.z * num;
		BeforeSimpleMobMove(a);
		DVec movement = new DVec(a.vx, a.vertical, a.vz);
		PowderSnowMotion(a, ref movement);
		shapes.Clear();
		motor.World.GetEntityShapes(motionBox.Expand(movement).Expand(new DVec(0.0, y, 0.0)), shapes, a.health, a.fallDistance);
		AddStriderLiquidShapes(a, motionBox, movement);
		DVec dVec = MinecraftPhysics.Resolve(motionBox, movement, shapes);
		bool flag = movement.y < 0.0 && dVec.y != movement.y;
		if (flag && (Math.Abs(dVec.x - movement.x) > 1E-05 || Math.Abs(dVec.z - movement.z) > 1E-05))
		{
			DVec dVec2 = MinecraftPhysics.Resolve(motionBox, new DVec(0.0, y, 0.0), shapes);
			DVec dVec3 = MinecraftPhysics.Resolve(motionBox.Move(dVec2), new DVec(movement.x, 0.0, movement.z), shapes);
			DVec dVec4 = MinecraftPhysics.Resolve(motionBox.Move(dVec2 + dVec3), new DVec(0.0, 0.0 - dVec2.y, 0.0), shapes);
			if (dVec3.x * dVec3.x + dVec3.z * dVec3.z > dVec.x * dVec.x + dVec.z * dVec.z)
			{
				dVec = dVec2 + dVec3 + dVec4;
			}
		}
		if (dVec.x != movement.x)
		{
			a.vx = 0f;
		}
		if (dVec.z != movement.z)
		{
			a.vz = 0f;
		}
		if (dVec.y != movement.y)
		{
			a.vertical = 0f;
		}
		AfterSimpleMobMove(a, Math.Abs(dVec.x - movement.x) > 1E-05 || Math.Abs(dVec.z - movement.z) > 1E-05);
		if (a.definition.id == "minecraft:rabbit")
		{
			a.rabbitCollision = Math.Abs(dVec.x - movement.x) > 1E-05 || Math.Abs(dVec.z - movement.z) > 1E-05;
		}
		if (CrossesPowderSnow(a, motionBox, dVec))
		{
			a.fallDistance = 0f;
		}
		if (flag)
		{
			bool flag2 = IsLlamaKind(a.definition.id) || IsEquine(a.definition.id) || IsCamel(a.definition.id);
			float num2 = Mathf.Ceil((a.fallDistance - (float)(flag2 ? 6 : 3) - (float)Mathf.Max(0, a.health.Amplifier("jump_boost") + 1)) * (flag2 ? 0.5f : 1f)) - (float)((a.definition.id == "minecraft:goat") ? 10 : 0);
			if (flag2 && num2 > 0f && a.fallDistance >= 6f && (riddenLlama == a || riddenAnimal == a))
			{
				stats.Damage(Mathf.Max(0f, Mathf.Ceil(a.fallDistance - 3f - (float)Mathf.Max(0, GetComponent<MinecraftPlayerEffects>().Amplifier("jump_boost") + 1))), MinecraftPlayerStats.DamageKind.Fall);
			}
			if (num2 > 0f && !IsFallImmune(a.definition.id))
			{
				a.health.DamageByType(num2, null, "minecraft:fall", playerSource: false);
			}
			a.fallDistance = 0f;
		}
		else if (dVec.y < 0.0)
		{
			a.fallDistance -= (float)dVec.y;
		}
		bool flag3 = a.vertical <= 0f && a.health.Amplifier("slow_falling") >= 0;
		if (flag3)
		{
			a.fallDistance = 0f;
		}
		a.grounded = flag;
		if (fluid.kind != null)
		{
			FinishMobFluid(a, fluid, falling, flag3 ? 0.01f : 0.08f);
		}
		else if (a.definition.id == "minecraft:goat" && a.goatAirTicks > 0)
		{
			int num3 = a.health.Amplifier("levitation");
			if (num3 >= 0)
			{
				a.vertical += (0.05f * (float)(num3 + 1) - a.vertical) * 0.2f;
			}
			else
			{
				a.vertical -= (flag3 ? 0.01f : 0.08f);
			}
		}
		else
		{
			a.vertical = (a.vertical - (flag3 ? 0.01f : 0.08f)) * 0.98f;
			a.vx *= (grounded ? 0.54600006f : 0.91f);
			a.vz *= (grounded ? 0.54600006f : 0.91f);
		}
		if (Mathf.Abs(a.vx) < 0.003f)
		{
			a.vx = 0f;
		}
		if (Mathf.Abs(a.vz) < 0.003f)
		{
			a.vz = 0f;
		}
		a.motionPosition += dVec;
		a.motionBox = a.motionBox.Move(dVec);
		Vector3 result = motor.ToWorld(dVec);
		a.health.transform.position = (a.lastMotionPosition = motor.ToWorld(a.motionPosition));
		return result;
	}

	private bool Visible(Actor actor, Vector3 destination)
	{
		float num = ((actor.definition.id == "minecraft:endermite") ? 0.13f : SimpleMobEyeHeight(actor));
		Vector3 vector = actor.health.FeetPosition + Vector3.up * num * motor.unitsPerBlock;
		Vector3 vector2 = destination - vector;
		int num2;
		while ((num2 = Physics.RaycastNonAlloc(vector, vector2.normalized, sightHits, vector2.magnitude, -1, QueryTriggerInteraction.Ignore)) == sightHits.Length)
		{
			Array.Resize(ref sightHits, sightHits.Length * 2);
		}
		for (int i = 0; i < num2; i++)
		{
			if (!motor.IsSelf(sightHits[i].collider) && sightHits[i].collider.GetComponentInParent<MinecraftNpcHealth>() == null)
			{
				return false;
			}
		}
		return true;
	}

	private void Sound(Actor a, string action)
	{
		if (a.definition.model != null)
		{
			PlayVoice(a, action);
		}
	}

	public bool PlayMobVoice(MinecraftNpcHealth health, string action)
	{
		if (health != null && health.EntityId == "minecraft:ender_dragon" && action == "death")
		{
			return true;
		}
		Actor actor = FindActor(health);
		if (actor != null && !health.IsSchoolNpc)
		{
			return PlayVoice(actor, action);
		}
		return false;
	}

	private bool PlayVoice(Actor actor, string action)
	{
		if (PlayUtilityMobVoice(actor, action) || PlayWildVoice(actor, action) || PlayDrownedVoice(actor, action) || PlayRideableVoice(actor, action) || PlayNautilusVoice(actor, action) || PlaySchoolWildlifeVoice(actor, action) || PlayCompanionVoice(actor, action) || PlayElementalVoice(actor, action))
		{
			return true;
		}
		string text = PassiveVoiceId(actor);
		if (text == "cave_spider")
		{
			text = "spider";
		}
		if (text == "pufferfish")
		{
			text = "puffer_fish";
		}
		if (actor.IsBaby)
		{
			switch (text)
			{
			case "chicken":
			case "pig":
				text = "baby_" + text;
				break;
			case "happy_ghast":
				text = "ghastling";
				break;
			}
		}
		float num = ((!actor.IsBaby) ? 1f : ((actor.definition.id == "minecraft:zombie_villager") ? 2f : 1.5f));
		int num2;
		switch (text)
		{
		default:
			num2 = 1;
			break;
		case "warden":
		case "happy_ghast":
			num2 = 4;
			break;
		case "ghast":
			num2 = 5;
			break;
		}
		float volume = num2;
		float pitch = ((actor.definition.id == "minecraft:happy_ghast") ? 1f : (num + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f));
		return MinecraftAudio.PlayAt("entity." + text + "." + action, actor.health.transform.position, volume, pitch);
	}

	private void DropLoot(Actor a)
	{
		if (!MinecraftCommandRules.GetBool("mob_drops") || a.definition.model == null)
		{
			return;
		}
		DropWildPassiveEquipment(a);
		if (a.IsBaby && !IsZombieFamily(a.definition.id) && a.definition.id != "minecraft:zoglin")
		{
			return;
		}
		DropAnimalEquipment(a);
		DropPassiveEquipment(a);
		if (DropUtilityMobLoot(a) || DropWildPassiveLoot(a) || DropAmphibianLoot(a) || DropRideableLoot(a) || DropBreezeLoot(a) || DropShulkerLoot(a) || DropPiglinLoot(a) || DropDrownedLoot(a) || DropPhantomLoot(a) || DropRaidMobLoot(a) || DropSchoolWildlifeLoot(a) || DropHoglinLoot(a) || DropAquaticLoot(a) || DropCompanionLoot(a) || DropElementalLoot(a) || DropSimpleMobLoot(a))
		{
			return;
		}
		DropWardenEndermanLoot(a);
		switch (a.definition.model)
		{
		case "wither":
			Drop(a, "nether_star", 1);
			break;
		case "iron_golem":
			Drop(a, "iron_ingot", UnityEngine.Random.Range(3, 6));
			Drop(a, "poppy", UnityEngine.Random.Range(0, 3));
			break;
		case "ghast":
			Drop(a, "gunpowder", UnityEngine.Random.Range(0, 3));
			Drop(a, "ghast_tear", UnityEngine.Random.Range(0, 2));
			break;
		case "zombie":
			Drop(a, "rotten_flesh", UnityEngine.Random.Range(0, 3));
			break;
		case "skeleton":
			Drop(a, "bone", UnityEngine.Random.Range(0, 3));
			Drop(a, "arrow", UnityEngine.Random.Range(0, 3));
			break;
		case "creeper":
			Drop(a, "gunpowder", UnityEngine.Random.Range(0, 3));
			break;
		case "cow":
		case "mooshroom":
			Drop(a, "leather", UnityEngine.Random.Range(0, 3));
			Drop(a, "beef", UnityEngine.Random.Range(1, 4));
			break;
		case "llama":
		case "trader_llama":
			Drop(a, "leather", UnityEngine.Random.Range(0, 3));
			break;
		case "pig":
			Drop(a, "porkchop", UnityEngine.Random.Range(1, 4));
			break;
		case "sheep":
			Drop(a, "mutton", UnityEngine.Random.Range(1, 3));
			if (!a.sheared)
			{
				Drop(a, a.SheepColor + "_wool", 1);
			}
			break;
		case "chicken":
			Drop(a, "chicken", 1);
			Drop(a, "feather", UnityEngine.Random.Range(0, 3));
			break;
		}
	}

	private void Drop(Actor a, string id, int count)
	{
		if (count > 0)
		{
			MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack(id, count), a.health.FeetPosition + Vector3.up * motor.unitsPerBlock * 0.5f);
		}
	}

	public bool TryUse(int slot)
	{
		if (!active || manager.InputBlocked || manager.isSpectator || slot < 0 || slot >= inventory.slots.Length)
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = inventory.slots[slot];
		List<MinecraftNpcHealth> list = combat.FindTargets(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		Actor actor = ((list.Count > 0) ? FindActor(list[0]) : null);
		if (actor != null && TryAgeLock(actor, slot))
		{
			return true;
		}
		if (actor != null && TryUseVillager(actor, slot))
		{
			return true;
		}
		if (actor != null && TryUseAmphibian(actor, slot))
		{
			return true;
		}
		if (actor != null && TryUseNautilus(actor, slot))
		{
			return true;
		}
		if (actor != null && TryBucketFish(actor, slot))
		{
			return true;
		}
		if (actor != null && (TryUseUtilityMob(actor, slot) || TryUseEquine(actor, slot) || TryUseRideable(actor, slot) || TryUsePiglin(actor, slot) || TryUseRaidMob(actor, slot) || TryUseSchoolWildlife(actor, slot) || TryUseCompanion(actor, slot) || TryUseWildPassive(actor, slot) || TryUsePassiveMob(actor, slot) || TryFeedAnimal(actor, slot) || TryUseElementalMob(actor, slot) || TryUseHappyGhast(actor, slot) || TryUseGolem(actor, slot) || TryUseSimpleMob(actor, slot)))
		{
			return true;
		}
		if (minecraftItemStack == null || minecraftItemStack.IsEmpty)
		{
			return false;
		}
		if (minecraftItemStack.id == "minecraft:egg" || minecraftItemStack.id == "minecraft:brown_egg" || minecraftItemStack.id == "minecraft:blue_egg")
		{
			return ThrowEgg(slot);
		}
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		float maxDistance = manager.GetComponent<MinecraftBlockWorld>().EffectiveInteractionRange * motor.unitsPerBlock;
		if (minecraftItemStack.id.EndsWith("_spawn_egg", StringComparison.Ordinal))
		{
			string text = minecraftItemStack.id.Substring(0, minecraftItemStack.id.Length - 10);
			if (GetDefinition(text) == null)
			{
				return false;
			}
			List<MinecraftNpcHealth> parents = combat.FindTargets(ray, combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
			Actor actor2 = ((parents.Count > 0) ? actors.FirstOrDefault((Actor a) => a.health == parents[0]) : null);
			if (actor2 != null && actor2.definition.id == text && CanBeBaby(text))
			{
				return UseSpawnEggOn(actor2, slot);
			}
			if (!Physics.Raycast(ray, out var hitInfo, maxDistance, -1, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
			Vector3 feet = SpawnEggFeet(GetDefinition(text), hitInfo, ray);
			try
			{
				Summon(text, feet);
			}
			catch (MinecraftCommandException ex)
			{
				MinecraftChatSystem.Instance?.AddMessage(ex.Message);
				return true;
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			motor.TriggerSwing();
			return true;
		}
		List<MinecraftNpcHealth> targets = combat.FindTargets(ray, combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		if (targets.Count == 0)
		{
			return false;
		}
		Actor actor3 = actors.FirstOrDefault((Actor a) => a.health == targets[0]);
		if (actor3 == null)
		{
			return false;
		}
		if (actor3.definition.id == "minecraft:cow" && !actor3.IsBaby && minecraftItemStack.id == "minecraft:bucket")
		{
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
				MinecraftItemStack minecraftItemStack2 = new MinecraftItemStack("milk_bucket");
				if (inventory.slots[slot].IsEmpty)
				{
					inventory.SetSlot(slot, minecraftItemStack2);
				}
				else if (inventory.Add(minecraftItemStack2) > 0)
				{
					MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack2, base.transform.position);
				}
			}
			else if (!inventory.slots.Any((MinecraftItemStack s) => s.id == "minecraft:milk_bucket"))
			{
				inventory.Add(new MinecraftItemStack("milk_bucket"));
			}
			MinecraftAudio.PlayAt("entity.cow.milk", actor3.health.transform.position);
			return true;
		}
		if (actor3.definition.id == "minecraft:sheep" && !actor3.IsBaby && minecraftItemStack.id == "minecraft:shears" && !actor3.sheared)
		{
			actor3.sheared = true;
			MeshRenderer[] componentsInChildren = actor3.health.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				if (meshRenderer.sharedMaterial.name.Contains("sheep_wool"))
				{
					meshRenderer.enabled = false;
				}
			}
			Drop(actor3, actor3.SheepColor + "_wool", UnityEngine.Random.Range(1, 4));
			if (!manager.isCreative)
			{
				inventory.DamageSlot(slot, 1);
			}
			MinecraftAudio.PlayAt("entity.sheep.shear", actor3.health.transform.position);
			return true;
		}
		return false;
	}

	private void Shoot(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = a.health.FeetPosition + Vector3.up * a.definition.height * 0.85f * unitsPerBlock;
		Vector3 vector2 = base.transform.position + Vector3.up * 0.6f * unitsPerBlock - vector;
		float magnitude = new Vector2(vector2.x, vector2.z).magnitude;
		vector2.y += magnitude * 0.2f;
		float num = 14 - (int)stats.difficulty * 4;
		Vector3 vector3 = vector2.normalized + new Vector3(Triangle(), Triangle(), Triangle()) * 0.0172275f * num;
		GameObject gameObject = CreateArrow();
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		gameObject.transform.position = vector;
		arrows.Add(new Arrow
		{
			visual = gameObject,
			owner = a.health,
			position = vector,
			velocity = vector3 * 1.6f * unitsPerBlock,
			damage = 2f + (float)stats.difficulty * 0.11f + Triangle() * 0.57425f
		});
		MinecraftAudio.PlayAt("entity.skeleton.shoot", vector, 1f, 1f / (UnityEngine.Random.value * 0.4f + 0.8f));
		MinecraftSculk.Emit(3, vector, player: false, sneaking: false, a.health, projectile: true);
	}

	private static float Triangle()
	{
		return UnityEngine.Random.value - UnityEngine.Random.value;
	}

	private GameObject CreateArrow()
	{
		return MinecraftProjectile.CreateSourceArrowVisual(motor.unitsPerBlock);
	}

	private void TickArrows()
	{
		float unitsPerBlock = motor.unitsPerBlock;
		for (int num = arrows.Count - 1; num >= 0; num--)
		{
			Arrow arrow = arrows[num];
			arrow.age++;
			bool flag = arrow.position.y < -128f * unitsPerBlock;
			if (arrow.stopped)
			{
				if (++arrow.stuckTicks >= 1200 || flag)
				{
					if (arrow.visual != null)
					{
						UnityEngine.Object.Destroy(arrow.visual.GetComponent<MeshFilter>().sharedMesh);
						UnityEngine.Object.Destroy(arrow.visual);
					}
					arrows.RemoveAt(num);
				}
				continue;
			}
			if (arrow.piercing > 0)
			{
				if (TickWildlifePiercingArrow(arrow))
				{
					if (arrow.visual != null)
					{
						UnityEngine.Object.Destroy(arrow.visual.GetComponent<MeshFilter>().sharedMesh);
						UnityEngine.Object.Destroy(arrow.visual);
					}
					arrows.RemoveAt(num);
				}
				continue;
			}
			Vector3 velocity = arrow.velocity;
			float num2 = velocity.magnitude;
			MinecraftNpcHealth minecraftNpcHealth = null;
			bool flag2 = false;
			bool flag3 = false;
			RaycastHit nearest = default(RaycastHit);
			Ray ray = new Ray(arrow.position, ((double)velocity.sqrMagnitude > 1E-10) ? velocity.normalized : Vector3.down);
			if (MinecraftLargeFireball.RaycastSolid(motor, ray, num2, out nearest))
			{
				num2 = nearest.distance;
				flag3 = true;
			}
			if (!manager.isCreative && !manager.isSpectator && !stats.IsDead)
			{
				Bounds bounds = PlayerBounds();
				bounds.Expand(0.6f * unitsPerBlock);
				if (bounds.IntersectRay(ray, out var distance) && distance <= num2)
				{
					num2 = distance;
					flag2 = true;
					flag3 = false;
				}
			}
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (!(item == null) && item.IsAvailable && (!(item == arrow.owner) || arrow.age > 5))
				{
					Bounds hitBounds = item.HitBounds;
					hitBounds.Expand(0.6f * unitsPerBlock);
					if (hitBounds.IntersectRay(ray, out var distance2) && distance2 <= num2)
					{
						num2 = distance2;
						minecraftNpcHealth = item;
						flag2 = false;
						flag3 = false;
					}
				}
			}
			MinecraftPaintings component = GetComponent<MinecraftPaintings>();
			float distance3 = num2;
			MinecraftPaintings.Painting painting = component?.FindProjectileTarget(ray, num2, out distance3);
			if (painting != null)
			{
				num2 = distance3;
				minecraftNpcHealth = null;
				flag2 = false;
				flag3 = false;
			}
			MinecraftItemFrames component2 = GetComponent<MinecraftItemFrames>();
			float distance4 = num2;
			MinecraftItemFrames.Frame frame = component2?.FindProjectileTarget(ray, num2, out distance4);
			if (frame != null)
			{
				num2 = distance4;
				painting = null;
				minecraftNpcHealth = null;
				flag2 = false;
				flag3 = false;
			}
			MinecraftEndCrystals component3 = GetComponent<MinecraftEndCrystals>();
			float distance5 = num2;
			MinecraftEndCrystals.Crystal crystal = component3?.FindProjectileTarget(ray, num2, out distance5);
			if (crystal != null)
			{
				num2 = distance5;
				frame = null;
				painting = null;
				minecraftNpcHealth = null;
				flag2 = false;
				flag3 = false;
			}
			Vector3 point = ray.GetPoint(num2);
			bool flag4 = false;
			Vector3 deflectorAim = ((arrow.owner != null) ? arrow.owner.transform.forward : ray.direction);
			if (TryDeflectFireballByProjectile(ray, num2, deflectorAim, playerCredit: false, arrow.owner, out var distance6))
			{
				point = ray.GetPoint(distance6);
				flag4 = true;
				MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
			}
			else if (crystal != null)
			{
				bool num3 = (flag = component3.DamageCrystal(crystal, explosion: false, arrow.owner, player: false));
				flag4 = !num3;
				if (num3)
				{
					MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
				}
			}
			else if (frame != null)
			{
				bool num4 = (flag = component2.DamageFrame(frame, creative: false, arrow.owner != null));
				flag4 = !num4;
				if (num4)
				{
					MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
				}
			}
			else if (painting != null)
			{
				bool num5 = (flag = component.DamagePainting(painting, creative: false, arrow.owner != null));
				flag4 = !num5;
				if (num5)
				{
					MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
				}
				MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
			}
			else if (flag2)
			{
				MinecraftDeathMessageContext.Record("minecraft:arrow", (arrow.owner != null) ? arrow.owner.DisplayName : null, "Arrow");
				bool num6 = stats.DamageByType(Mathf.Ceil(velocity.magnitude / unitsPerBlock * arrow.damage), "minecraft:arrow", arrow.position, livingNonPlayerSource: true);
				if (num6)
				{
					OnCompanionOwnerHurt(arrow.owner);
					ApplySchoolWildlifeArrowEffect(arrow.owner);
				}
				if (num6 && arrow.owner != null && arrow.owner.EntityId == "minecraft:stray")
				{
					GetComponent<MinecraftPlayerEffects>().Give("minecraft:slowness", 600, 0);
				}
				flag = num6;
				flag4 = !num6;
				MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
			}
			else
			{
				if (minecraftNpcHealth != null && minecraftNpcHealth.EntityId == "minecraft:breeze")
				{
					if (arrow.lastDeflectedBy != minecraftNpcHealth)
					{
						arrow.lastDeflectedBy = minecraftNpcHealth;
						arrow.velocity *= -0.5f;
						MinecraftAudio.PlayAt("entity.breeze.deflect", point);
					}
					arrow.position = point + arrow.velocity.normalized * 0.01f * unitsPerBlock;
					arrow.visual.transform.position = arrow.position;
					continue;
				}
				if (minecraftNpcHealth != null)
				{
					bool num7 = minecraftNpcHealth.DamageByType(Mathf.Ceil(velocity.magnitude / unitsPerBlock * arrow.damage), arrow.position, "minecraft:arrow", playerSource: false, arrow.owner);
					if (num7)
					{
						ApplySchoolWildlifeArrowEffect(arrow.owner, minecraftNpcHealth);
					}
					if (num7 && arrow.owner != null && arrow.owner.EntityId == "minecraft:stray")
					{
						minecraftNpcHealth.GiveEffect("minecraft:slowness", 600, 0);
					}
					flag = num7;
					flag4 = !num7 && minecraftNpcHealth.EntityId != "minecraft:enderman";
					MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
				}
				else if (flag3)
				{
					MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
					GetComponent<MinecraftDecorations>()?.ProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), nearest.point, nearest.normal);
					GetComponent<MinecraftContainers>()?.PotProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), arrow.owner != null, "minecraft:arrow", null, playerOwned: false);
					MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
					arrow.position = point - ray.direction * 0.05f * unitsPerBlock;
					arrow.stopped = true;
					arrow.visual.transform.position = arrow.position;
					continue;
				}
			}
			if (flag)
			{
				if (arrow.visual != null)
				{
					UnityEngine.Object.Destroy(arrow.visual.GetComponent<MeshFilter>().sharedMesh);
					UnityEngine.Object.Destroy(arrow.visual);
				}
				arrows.RemoveAt(num);
				continue;
			}
			if (flag4)
			{
				arrow.position = point - ray.direction * 0.05f * unitsPerBlock;
				arrow.velocity *= -0.1f;
			}
			else
			{
				arrow.position += velocity;
			}
			bool flag5 = GetComponent<MinecraftFluids>()?.TouchingWater(new DBox(motor.ToBlocks(arrow.position) - new DVec(0.25, 0.0, 0.25), motor.ToBlocks(arrow.position) + new DVec(0.25, 0.5, 0.25))) ?? false;
			arrow.velocity = arrow.velocity * (flag5 ? 0.6f : 0.99f) - Vector3.up * 0.05f * unitsPerBlock;
			arrow.visual.transform.position = arrow.position;
			if ((double)arrow.velocity.sqrMagnitude > 1E-10)
			{
				arrow.visual.transform.rotation = Quaternion.LookRotation(arrow.velocity);
			}
		}
	}

	private void InitializeDragon(Actor a)
	{
		a.dragonAnchor = a.health.transform.position;
		for (int i = 0; i < 64; i++)
		{
			a.dragonHistoryYaw[i] = a.health.transform.eulerAngles.y;
			a.dragonHistoryY[i] = a.health.transform.position.y / motor.unitsPerBlock;
		}
		SetDragonPhase(a, 0);
		UpdateDragonParts(a);
	}

	public void SetDragonPhase(MinecraftNpcHealth npc, int phase)
	{
		Actor actor = FindActor(npc);
		if (actor != null && actor.definition.id == "minecraft:ender_dragon")
		{
			SetDragonPhase(actor, phase);
		}
	}

	private void SetDragonPhase(Actor a, int phase)
	{
		if (a.dragonCloud != null)
		{
			UnityEngine.Object.Destroy(a.dragonCloud.gameObject);
			a.dragonCloud = null;
		}
		a.DragonPhase = Mathf.Clamp(phase, 0, 10);
		a.dragonPhaseAge = (a.dragonCharge = 0);
		if (phase == 0)
		{
			PickDragonHoldingPoint(a);
		}
		if (phase == 3)
		{
			a.dragonDestination = a.dragonAnchor;
			a.dragonSittingDamage = 0f;
			a.dragonFlames = 0;
		}
		if (phase == 4)
		{
			a.dragonDestination = a.dragonAnchor + Vector3.up * 12f * motor.unitsPerBlock - a.health.transform.forward * 12f * motor.unitsPerBlock;
		}
		if (phase == 8)
		{
			a.dragonDestination = base.transform.position;
		}
		if (phase == 5)
		{
			a.dragonFlames++;
		}
	}

	private void PickDragonHoldingPoint(Actor a)
	{
		float f = UnityEngine.Random.value * MathF.PI * 2f;
		a.dragonDestination = a.dragonAnchor + new Vector3(Mathf.Sin(f) * 20f, 10f + UnityEngine.Random.value * 10f, Mathf.Cos(f) * 20f) * motor.unitsPerBlock;
	}

	private void TickDragon(Actor a)
	{
		TickDragonCrystals(a);
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 position = a.health.transform.position;
		Vector3 vector = base.transform.position - position;
		bool flag2 = (a.HasPlayerTarget = BossPlayerAvailable && vector.sqrMagnitude < 22500f * unitsPerBlock * unitsPerBlock);
		a.dragonPhaseAge++;
		a.dragonFlapOld = a.dragonFlap;
		float num = 0.2f / (new Vector2(a.specialVelocity.x, a.specialVelocity.z).magnitude * 10f + 1f) * Mathf.Pow(2f, a.specialVelocity.y);
		a.dragonFlap += (a.DragonSitting ? 0.1f : (a.dragonBlocked ? (num * 0.5f) : num));
		if (Mathf.Cos(a.dragonFlapOld * 2f * MathF.PI) <= -0.3f && Mathf.Cos(a.dragonFlap * 2f * MathF.PI) >= -0.3f)
		{
			MinecraftAudio.PlayAt("entity.ender_dragon.flap", position, 5f, 0.8f + UnityEngine.Random.value * 0.3f);
		}
		a.dragonHistoryIndex = (a.dragonHistoryIndex + 1) & 0x3F;
		a.dragonHistoryYaw[a.dragonHistoryIndex] = a.health.transform.eulerAngles.y;
		a.dragonHistoryY[a.dragonHistoryIndex] = position.y / unitsPerBlock;
		switch (a.DragonPhase)
		{
		case 0:
			a.Goal = "dragon_holding";
			if ((a.dragonDestination - position).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock || a.dragonPhaseAge > 160)
			{
				if (flag2 && UnityEngine.Random.Range(0, 4) == 0)
				{
					SetDragonPhase(a, 2);
				}
				else if (flag2)
				{
					SetDragonPhase(a, 1);
					a.dragonDestination = base.transform.position + Vector3.up * 8f * unitsPerBlock;
				}
				else
				{
					PickDragonHoldingPoint(a);
					a.dragonPhaseAge = 0;
				}
			}
			break;
		case 1:
			a.Goal = "dragon_strafe";
			if (!flag2)
			{
				SetDragonPhase(a, 0);
				break;
			}
			a.dragonDestination = base.transform.position + Vector3.up * Mathf.Min(0.4f + vector.magnitude / unitsPerBlock / 80f - 1f, 10f) * unitsPerBlock;
			if (vector.sqrMagnitude < 4096f * unitsPerBlock * unitsPerBlock && BossCanSee(a.dragonParts[0].center, PlayerBounds().center))
			{
				a.dragonCharge++;
				Vector3 to = vector;
				to.y = 0f;
				float num2 = Vector3.Angle(a.health.transform.forward, to);
				if (a.dragonCharge >= 5 && num2 + 0.5f < 10f)
				{
					Vector3 vector2 = a.dragonParts[0].center - a.health.transform.forward * unitsPerBlock + Vector3.up * 0.5f * unitsPerBlock;
					SpawnBossProjectile("minecraft:dragon_fireball", vector2, (PlayerBounds().center - vector2).normalized, a.health);
					MinecraftAudio.PlayAt("entity.ender_dragon.shoot", position, 10f);
					SetDragonPhase(a, 0);
				}
			}
			else
			{
				a.dragonCharge = Mathf.Max(0, a.dragonCharge - 1);
			}
			if (a.dragonPhaseAge > 160)
			{
				SetDragonPhase(a, 8);
			}
			break;
		case 2:
			a.Goal = "dragon_landing_approach";
			a.dragonDestination = a.dragonAnchor + Vector3.up * 10f * unitsPerBlock;
			if ((a.dragonDestination - position).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock || a.dragonPhaseAge > 100)
			{
				SetDragonPhase(a, 3);
			}
			break;
		case 3:
			a.Goal = "dragon_landing";
			a.dragonDestination = a.dragonAnchor;
			if ((position - a.dragonAnchor).sqrMagnitude < unitsPerBlock * unitsPerBlock || a.dragonPhaseAge > 160)
			{
				a.health.transform.position = a.dragonAnchor;
				a.specialVelocity = Vector3.zero;
				SetDragonPhase(a, 6);
			}
			break;
		case 4:
			a.Goal = "dragon_takeoff";
			if ((position - a.dragonAnchor).sqrMagnitude > 100f * unitsPerBlock * unitsPerBlock || a.dragonPhaseAge > 80)
			{
				SetDragonPhase(a, 0);
			}
			break;
		case 6:
			a.Goal = "dragon_sitting_scan";
			a.specialVelocity = Vector3.zero;
			if (flag2 && vector.sqrMagnitude < 400f * unitsPerBlock * unitsPerBlock && Mathf.Abs(vector.y) < 10f * unitsPerBlock)
			{
				Vector3 forward = vector;
				forward.y = 0f;
				if ((double)forward.sqrMagnitude > 1E-07)
				{
					a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(forward), 10f);
				}
				if (a.dragonPhaseAge > 25)
				{
					SetDragonPhase(a, 7);
					MinecraftAudio.PlayAt("entity.ender_dragon.growl", position, 2.5f, 0.8f + UnityEngine.Random.value * 0.3f);
				}
			}
			else if (a.dragonPhaseAge >= 100)
			{
				SetDragonPhase(a, flag2 ? 8 : 4);
			}
			break;
		case 7:
			a.Goal = "dragon_roar";
			a.specialVelocity = Vector3.zero;
			if (a.dragonPhaseAge >= 40)
			{
				SetDragonPhase(a, 5);
			}
			break;
		case 5:
			a.Goal = "dragon_breath";
			a.specialVelocity = Vector3.zero;
			if (a.dragonPhaseAge < 10 && a.dragonPhaseAge % 2 == 0)
			{
				for (int i = 0; i < 48; i++)
				{
					MinecraftVisualEffects.SourceParticle("dragon_breath", a.dragonParts[0].center + UnityEngine.Random.insideUnitSphere * 0.5f * unitsPerBlock, (a.health.transform.forward * 0.4f + Vector3.down * 0.2f) * unitsPerBlock);
				}
			}
			if (a.dragonPhaseAge == 10)
			{
				Vector3 vector3 = a.dragonParts[0].center + a.health.transform.forward * 2.5f * unitsPerBlock;
				if (MinecraftLargeFireball.RaycastSolid(motor, new Ray(vector3, Vector3.down), 64f * unitsPerBlock, out var nearest))
				{
					vector3 = nearest.point + Vector3.up * 0.001f * unitsPerBlock;
				}
				a.dragonCloud = MinecraftDragonBreathCloud.Create(manager, a.health, vector3, 5f, 200, 0);
			}
			if (a.dragonPhaseAge >= 200)
			{
				SetDragonPhase(a, (a.dragonFlames >= 4) ? 4 : 6);
			}
			break;
		case 8:
			a.Goal = "dragon_charge";
			if (((a.dragonDestination - position).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock || a.dragonBlocked || a.dragonPhaseAge > 120) && ++a.dragonCharge >= 10)
			{
				SetDragonPhase(a, 0);
			}
			break;
		case 9:
			a.Goal = "dragon_dying";
			a.dragonDestination = a.dragonAnchor;
			if (a.dragonPhaseAge > 100 || (position - a.dragonAnchor).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock)
			{
				a.health.SetBossHealth(0f);
			}
			break;
		case 10:
			a.Goal = "dragon_hover";
			a.specialVelocity = Vector3.zero;
			break;
		}
		if (!a.DragonSitting && a.DragonPhase != 10)
		{
			FlyDragon(a);
		}
		UpdateDragonParts(a);
		a.body.rotation = Quaternion.identity;
		bool flag3 = false;
		for (int j = 0; j < 3; j++)
		{
			if (MinecraftCommandRules.GetBool("mob_griefing"))
			{
				DestroyBossBlocks(a.dragonParts[j], "dragon_immune", drops: false);
			}
			bossShapes.Clear();
			Bounds bounds = a.dragonParts[j];
			motor.World.GetShapes(new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max)), bossShapes);
			flag3 |= bossShapes.Count > 0;
		}
		a.dragonBlocked = flag3;
		if (a.health.HurtTicks <= 0)
		{
			DragonContacts(a);
		}
		if (a.age % 120 == 0 && UnityEngine.Random.value < 0.5f)
		{
			MinecraftAudio.PlayAt("entity.ender_dragon.ambient", position, 5f);
		}
	}

	private void FlyDragon(Actor a)
	{
		Vector3 vector = (a.dragonDestination - a.health.transform.position) / motor.unitsPerBlock;
		float magnitude = new Vector2(vector.x, vector.z).magnitude;
		float num = ((a.DragonPhase == 8) ? 3f : 0.6f);
		float num2 = ((magnitude > 0f) ? Mathf.Clamp(vector.y / magnitude, 0f - num, num) : vector.y);
		a.specialVelocity.y += num2 * 0.01f;
		Vector3 normalized = new Vector3(a.health.transform.forward.x, a.specialVelocity.y, a.health.transform.forward.z).normalized;
		float num3 = Mathf.Max((Vector3.Dot(normalized, vector.normalized) + 0.5f) / 1.5f, 0f);
		if ((double)magnitude > 1E-05)
		{
			float target = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			float num4 = Mathf.Clamp(Mathf.DeltaAngle(a.health.transform.eulerAngles.y, target), -50f, 50f);
			float num5 = new Vector2(a.specialVelocity.x, a.specialVelocity.z).magnitude + 1f;
			a.dragonTurn = a.dragonTurn * 0.8f + num4 * (0.7f / Mathf.Min(num5, 40f) / num5);
			a.health.transform.rotation = Quaternion.Euler(0f, a.health.transform.eulerAngles.y + a.dragonTurn * 0.1f, 0f);
		}
		float num6 = 2f / (vector.sqrMagnitude + 1f);
		a.specialVelocity += a.health.transform.forward * (0.06f * (num3 * num6 + 1f - num6));
		a.health.transform.position += a.specialVelocity * (a.dragonBlocked ? 0.8f : 1f) * motor.unitsPerBlock;
		float num7 = 0.8f + 0.15f * (Vector3.Dot(a.specialVelocity.normalized, normalized) + 1f) * 0.5f;
		a.specialVelocity = Vector3.Scale(a.specialVelocity, new Vector3(num7, 0.91f, num7));
		a.fallDistance = 0f;
	}

	private void UpdateDragonParts(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 position = a.health.transform.position;
		Vector3 forward = a.health.transform.forward;
		Vector3 right = a.health.transform.right;
		float num = (a.DragonSitting ? (-1f) : (a.DragonHistoricalY(5) - a.DragonHistoricalY(0)));
		Vector3 feet = position + forward * 6.5f * unitsPerBlock + Vector3.up * num * unitsPerBlock;
		Vector3 feet2 = position + forward * 5.5f * unitsPerBlock + Vector3.up * num * unitsPerBlock;
		SetDragonPart(a, 0, feet, 1f, 1f);
		SetDragonPart(a, 1, feet2, 3f, 3f);
		SetDragonPart(a, 2, position + forward * 0.5f * unitsPerBlock, 5f, 3f);
		for (int i = 0; i < 3; i++)
		{
			float f = a.DragonHistoricalYaw(12 + i * 2) * (MathF.PI / 180f);
			Vector3 vector = new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
			SetDragonPart(a, 3 + i, position - (forward * 1.5f + vector * ((i + 1) * 2)) * unitsPerBlock + Vector3.up * 1.5f * unitsPerBlock, 2f, 2f);
		}
		SetDragonPart(a, 6, position + right * 4.5f * unitsPerBlock + Vector3.up * 2f * unitsPerBlock, 4f, 2f);
		SetDragonPart(a, 7, position - right * 4.5f * unitsPerBlock + Vector3.up * 2f * unitsPerBlock, 4f, 2f);
	}

	private void SetDragonPart(Actor a, int index, Vector3 feet, float width, float height)
	{
		a.dragonParts[index] = new Bounds(feet + Vector3.up * height * 0.5f * motor.unitsPerBlock, new Vector3(width, height, width) * motor.unitsPerBlock);
	}

	public Bounds DragonBounds(MinecraftNpcHealth npc)
	{
		Actor actor = FindActor(npc);
		if (actor == null)
		{
			return new Bounds(npc.transform.position, Vector3.zero);
		}
		Bounds result = actor.dragonParts[0];
		for (int i = 1; i < 8; i++)
		{
			result.Encapsulate(actor.dragonParts[i]);
		}
		return result;
	}

	public bool RaycastDragon(MinecraftNpcHealth npc, Ray ray, float margin, out float distance)
	{
		Actor actor = FindActor(npc);
		distance = float.PositiveInfinity;
		if (actor == null)
		{
			return false;
		}
		int num = -1;
		for (int i = 0; i < 8; i++)
		{
			Bounds bounds = actor.dragonParts[i];
			bounds.Expand(margin * 2f);
			float distance2;
			float num2 = (bounds.Contains(ray.origin) ? 0f : (bounds.IntersectRay(ray, out distance2) ? distance2 : float.PositiveInfinity));
			if (num2 < distance)
			{
				distance = num2;
				num = i;
			}
		}
		if (num >= 0)
		{
			actor.dragonPendingPart = num;
			actor.dragonPendingPartTick = motor.Simulation.ticks;
			return true;
		}
		return false;
	}

	private bool FilterDragonDamage(Actor a, ref float amount, string type, Vector3? source, bool player, MinecraftNpcHealth attacker)
	{
		if (a.DragonPhase == 9)
		{
			return false;
		}
		MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(type);
		if (a.DragonSitting && type == "minecraft:arrow")
		{
			return false;
		}
		if (!player && (definition == null || !definition.Has("always_hurts_ender_dragons")))
		{
			return false;
		}
		int num;
		switch (type)
		{
		case "minecraft:player_attack":
		case "minecraft:arrow":
		case "minecraft:trident":
		case "minecraft:fireball":
		case "minecraft:thrown":
			num = ((a.dragonPendingPartTick == motor.Simulation.ticks) ? 1 : 0);
			break;
		default:
			num = 0;
			break;
		}
		bool flag = (byte)num != 0;
		if (!a.dragonCrystalDamage && (!flag || a.dragonPendingPart > 1))
		{
			amount = amount / 4f + Mathf.Min(amount, 1f);
		}
		a.dragonPendingPart = 2;
		a.dragonPendingPartTick = -1;
		a.dragonHealthBefore = a.health.Health;
		if (!a.DragonSitting && amount >= a.health.Health && (definition == null || !definition.Has("bypasses_invulnerability")))
		{
			amount = Mathf.Max(0f, a.health.Health - 1f);
			SetDragonPhase(a, 9);
		}
		return amount >= 0.01f;
	}

	private void DragonContacts(Actor a)
	{
		MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
		foreach (MinecraftNpcHealth minecraftNpcHealth in array)
		{
			if (!(minecraftNpcHealth == null) && !(minecraftNpcHealth == a.health) && minecraftNpcHealth.IsAvailable)
			{
				bool flag = Expanded(a.dragonParts[0], Vector3.one * 2f * motor.unitsPerBlock).Intersects(minecraftNpcHealth.BodyBounds) || Expanded(a.dragonParts[1], Vector3.one * 2f * motor.unitsPerBlock).Intersects(minecraftNpcHealth.BodyBounds);
				bool flag2 = DragonWingContact(a, minecraftNpcHealth.BodyBounds);
				if (flag2)
				{
					Vector3 vector = (minecraftNpcHealth.FeetPosition - a.dragonParts[2].center) / motor.unitsPerBlock;
					float num = Mathf.Max(0.1f, vector.x * vector.x + vector.z * vector.z);
					minecraftNpcHealth.Push(new DVec(vector.x / num * 4f, 0.2, vector.z / num * 4f));
				}
				if (flag || (flag2 && !a.DragonSitting))
				{
					minecraftNpcHealth.DamageByType(flag ? 10 : 5, a.health.transform.position, "minecraft:mob_attack", playerSource: false, a.health);
				}
			}
		}
		if (BossPlayerAvailable)
		{
			Bounds bounds = PlayerBounds();
			bool flag3 = Expanded(a.dragonParts[0], Vector3.one * 2f * motor.unitsPerBlock).Intersects(bounds) || Expanded(a.dragonParts[1], Vector3.one * 2f * motor.unitsPerBlock).Intersects(bounds);
			bool flag4 = DragonWingContact(a, bounds);
			if (flag4)
			{
				Vector3 vector2 = (base.transform.position - a.dragonParts[2].center) / motor.unitsPerBlock;
				float num2 = Mathf.Max(0.1f, vector2.x * vector2.x + vector2.z * vector2.z);
				motor.Simulation.velocity += new DVec(vector2.x / num2 * 4f, 0.2, vector2.z / num2 * 4f);
			}
			if (flag3 || (flag4 && !a.DragonSitting))
			{
				MinecraftDeathMessageContext.Record("minecraft:mob_attack", a.health.DisplayName);
				stats.DamageByType(flag3 ? 10 : 5, "minecraft:mob_attack", a.health.transform.position, livingNonPlayerSource: true);
			}
		}
	}

	private static Bounds Expanded(Bounds b, Vector3 amount)
	{
		b.Expand(amount);
		return b;
	}

	private bool DragonWingContact(Actor a, Bounds target)
	{
		for (int i = 6; i < 8; i++)
		{
			Bounds bounds = Expanded(a.dragonParts[i], new Vector3(8f, 4f, 8f) * motor.unitsPerBlock);
			bounds.center -= Vector3.up * 2f * motor.unitsPerBlock;
			if (bounds.Intersects(target))
			{
				return true;
			}
		}
		return false;
	}

	public bool TickBossDeath(Actor a)
	{
		if (a.definition.id != "minecraft:ender_dragon")
		{
			return false;
		}
		BeginRenderTick(a);
		a.age++;
		a.deathAge++;
		a.Goal = "dragon_death";
		a.HasPlayerTarget = false;
		if (a.deathAge == 1)
		{
			a.health.ExperienceConsumed = true;
			a.specialVelocity = Vector3.zero;
			if (a.dragonCloud != null)
			{
				UnityEngine.Object.Destroy(a.dragonCloud.gameObject);
				a.dragonCloud = null;
			}
			a.nearestCrystal = null;
			a.crystalBeam?.SetActive(value: false);
			a.dragonFlapOld = a.dragonFlap;
			MinecraftAudio.PlayAt("entity.ender_dragon.death", a.health.transform.position, 10f);
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 position = a.health.transform.position + new Vector3((UnityEngine.Random.value - 0.5f) * 8f, 2f + (UnityEngine.Random.value - 0.5f) * 4f, (UnityEngine.Random.value - 0.5f) * 8f) * unitsPerBlock;
		MinecraftVisualEffects.SourceParticle("explosion", position, Vector3.zero);
		if (a.deathAge >= 180 && a.deathAge <= 200)
		{
			Vector3 position2 = a.health.transform.position + new Vector3((UnityEngine.Random.value - 0.5f) * 8f, 2f + (UnityEngine.Random.value - 0.5f) * 4f, (UnityEngine.Random.value - 0.5f) * 8f) * unitsPerBlock;
			MinecraftDragonDeathEmitter.Spawn(manager, position2);
		}
		a.health.transform.position += Vector3.up * 0.1f * motor.unitsPerBlock;
		UpdateDragonParts(a);
		EndRenderTick(a);
		if (a.deathAge > 150 && a.deathAge % 5 == 0 && MinecraftCommandRules.GetBool("mob_drops"))
		{
			combat.SpawnExperience(a.health.transform.position, 40);
		}
		if (a.deathAge >= 200)
		{
			if (MinecraftCommandRules.GetBool("mob_drops"))
			{
				combat.SpawnExperience(a.health.transform.position, 100);
			}
			Remove(a.health);
		}
		return true;
	}

	private void InitializeDrowned(Actor a)
	{
		if (!(a.definition.id != "minecraft:drowned"))
		{
			if (UnityEngine.Random.value > 0.9f)
			{
				a.WildlifeWeapon = new MinecraftItemStack((UnityEngine.Random.Range(0, 16) < 10) ? "trident" : "fishing_rod");
			}
			a.drownedShell = UnityEngine.Random.value < 0.03f;
			if (a.WildlifeWeapon != null)
			{
				a.health.experienceReward += UnityEngine.Random.Range(1, 4);
			}
		}
	}

	private bool TickDrowned(Actor a)
	{
		if (a.definition.id != "minecraft:drowned")
		{
			return false;
		}
		if (a.health.IsMounted)
		{
			return true;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		bool flag = !manager.isCreative && !manager.isSpectator && !stats.IsDead && (base.transform.position - feetPosition).sqrMagnitude <= 1225f * unitsPerBlock * unitsPerBlock;
		if (!flag)
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable || (a.mobTarget.health.FeetPosition - feetPosition).sqrMagnitude > 1225f * unitsPerBlock * unitsPerBlock))
		{
			a.mobTarget = null;
		}
		if (!RaidHasTarget(a) && (a.age == 1 || a.age % 2 == 0) && UnityEngine.Random.Range(0, 5) == 0)
		{
			if (flag && Visible(a, PlayerBounds().center))
			{
				a.HasPlayerTarget = true;
			}
			else
			{
				float num = 1225f * unitsPerBlock * unitsPerBlock;
				foreach (Actor actor in actors)
				{
					if (actor == a || actor.health == null || !actor.health.IsAvailable)
					{
						continue;
					}
					string id = actor.definition.id;
					bool flag2 = id == "minecraft:villager" || id == "minecraft:wandering_trader";
					if ((flag2 || !(id != "minecraft:iron_golem") || !(id != "minecraft:axolotl") || (id == "minecraft:turtle" && actor.IsBaby && actor.grounded)) && (flag2 || Visible(a, actor.health.BodyBounds.center)))
					{
						float sqrMagnitude = (actor.health.FeetPosition - feetPosition).sqrMagnitude;
						if (sqrMagnitude < num && Mathf.Abs(actor.health.FeetPosition.y - feetPosition.y) < 4f * unitsPerBlock)
						{
							num = sqrMagnitude;
							a.mobTarget = actor;
						}
					}
				}
			}
		}
		bool flag3 = RaidHasTarget(a);
		bool flag4 = flag3 && Visible(a, RaidTargetEye(a));
		if (flag3)
		{
			if (flag4)
			{
				a.unseenTicks = 0;
			}
			else if (++a.unseenTicks > 300)
			{
				a.HasPlayerTarget = false;
				a.mobTarget = null;
				flag3 = false;
			}
		}
		MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
		a.FluidKind = mobFluid.kind;
		a.FluidDepth = (float)mobFluid.depth;
		bool flag5 = mobFluid.kind == "water";
		bool flag6 = flag3 && (a.HasPlayerTarget ? (motor.Simulation.environment.fluid == FluidKind.Water) : (SampleMobFluid(a.mobTarget.health.BodyBounds).kind == "water"));
		a.DrownedSwimming = flag5 && EyeInWater(a) && flag6;
		Vector3 direction = Vector3.zero;
		bool flag7 = a.WildlifeWeapon != null && !a.WildlifeWeapon.IsEmpty && a.WildlifeWeapon.id == "minecraft:trident";
		a.DrownedThrowing = flag3 && flag7;
		if (flag3)
		{
			Vector3 vector = RaidTargetFeet(a);
			float num2 = Vector3.Distance(feetPosition, vector) / unitsPerBlock;
			if (flag7)
			{
				a.drownedSeen = (flag4 ? (a.drownedSeen + 1) : 0);
				if (num2 > 10f || a.drownedSeen < 5)
				{
					direction = Direction(a, vector);
				}
				if (--a.drownedRanged == 0)
				{
					if (flag4)
					{
						Vector3 vector2 = feetPosition + Vector3.up * (SimpleMobEyeHeight(a) - 0.1f) * unitsPerBlock;
						float num3 = (a.HasPlayerTarget ? ((float)motor.Simulation.Height) : a.mobTarget.Height);
						Vector3 vector3 = vector + Vector3.up * num3 * unitsPerBlock / 3f - vector2;
						vector3.y += new Vector2(vector3.x, vector3.z).magnitude * 0.2f;
						combat.LaunchMobPotion(a.health, a.WildlifeWeapon, new Ray(vector2, vector3.normalized), 1.6f, 14 - (int)stats.difficulty * 4);
						MinecraftAudio.PlayAt("entity.drowned.shoot", feetPosition, 1f, 1f / (UnityEngine.Random.value * 0.4f + 0.8f));
						a.WildlifeSwingTicks = 6;
						a.drownedRanged = 40;
					}
				}
				else if (a.drownedRanged < 0)
				{
					a.drownedRanged = 40;
				}
			}
			else
			{
				direction = Direction(a, vector);
				Bounds bodyBounds = a.health.BodyBounds;
				bodyBounds.Expand(new Vector3(1.2f, 0f, 1.2f) * unitsPerBlock);
				if (a.attackCooldown <= 0 && flag4 && bodyBounds.Intersects(a.HasPlayerTarget ? PlayerBounds() : a.mobTarget.health.BodyBounds))
				{
					a.attackCooldown = 20;
					a.WildlifeSwingTicks = 6;
					if (a.HasPlayerTarget)
					{
						if (combat.ReceiveNpcAttack(a.health, 3f))
						{
							AfterSimpleMobMelee(a);
						}
					}
					else
					{
						MinecraftNpcHealth health = a.mobTarget.health;
						if (health.DamageByType(3f, feetPosition, "minecraft:mob_attack", playerSource: false, a.health))
						{
							AfterSimpleMobMelee(a, health);
						}
					}
				}
			}
			a.Goal = (flag7 ? "drowned_trident" : "drowned_attack");
		}
		else
		{
			a.drownedRanged = -1;
			a.drownedSeen = 0;
			if (a.age % 120 == 0)
			{
				a.wander = RandomDestination(a, 10);
			}
			if ((a.wander - feetPosition).sqrMagnitude > unitsPerBlock * unitsPerBlock)
			{
				direction = Direction(a, a.wander);
			}
			a.Goal = "drowned_wander";
		}
		if (a.WildlifeSwingTicks > 0)
		{
			a.WildlifeSwingTicks--;
		}
		if (a.DrownedSwimming && !a.health.PhysicsOwnsMotion)
		{
			Vector3 direction2 = (RaidTargetFeet(a) - feetPosition) / unitsPerBlock;
			float magnitude = direction2.magnitude;
			if (direction2.y > 0f)
			{
				a.specialVelocity.y += 0.002f;
			}
			if (direction.sqrMagnitude > 0f && magnitude > 1E-06f)
			{
				a.drownedSwimSpeed = Mathf.Lerp(a.drownedSwimSpeed, 0.23f * (a.IsBaby ? 1.5f : 1f) * EffectSpeed(a), 0.125f);
				a.specialVelocity += new Vector3(direction2.x * 0.005f, direction2.y / magnitude * 0.1f, direction2.z * 0.005f) * a.drownedSwimSpeed;
				FaceSimpleMob(a, direction2);
				a.specialVelocity += a.health.transform.forward * 0.01f * a.drownedSwimSpeed;
			}
			else
			{
				a.drownedSwimSpeed = 0f;
			}
			MoveGhast(a);
			a.specialVelocity *= 1.125f;
			a.vx = a.specialVelocity.x;
			a.vz = a.specialVelocity.z;
			a.vertical = a.specialVelocity.y;
		}
		else
		{
			if (!a.grounded)
			{
				a.vertical -= 0.008f;
			}
			Move(a, direction, 0.23f * (a.IsBaby ? 1.5f : 1f) * EffectSpeed(a));
			FaceSimpleMob(a, direction);
			a.specialVelocity = new Vector3(a.vx, a.vertical, a.vz);
		}
		WildlifeAmbient(a);
		return true;
	}

	private bool PlayDrownedVoice(Actor a, string action)
	{
		if (a.definition.id != "minecraft:drowned")
		{
			return false;
		}
		return MinecraftAudio.PlayAt("entity.drowned." + action + ((SampleMobFluid(a.health.BodyBounds).kind == "water") ? "_water" : ""), a.health.FeetPosition, 1f, (a.IsBaby ? 1.5f : 1f) + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
	}

	private bool DropDrownedLoot(Actor a)
	{
		if (a.definition.id != "minecraft:drowned")
		{
			return false;
		}
		int num = (a.health.RecentlyHitByPlayer ? inventory.Held.GetEnchantment("looting") : 0);
		Drop(a, "rotten_flesh", UnityEngine.Random.Range(0, 3) + Mathf.FloorToInt(UnityEngine.Random.value * (float)num + 0.5f));
		if (a.health.RecentlyHitByPlayer && UnityEngine.Random.value < 0.11f + 0.02f * (float)num)
		{
			Drop(a, "copper_ingot", 1);
		}
		if (a.drownedShell)
		{
			Drop(a, "nautilus_shell", 1);
		}
		if (a.WildlifeWeapon != null && a.health.RecentlyHitByPlayer && UnityEngine.Random.value < 0.085f + 0.01f * (float)num)
		{
			MinecraftItemStack minecraftItemStack = a.WildlifeWeapon.Clone();
			minecraftItemStack.damage = UnityEngine.Random.Range(0, Mathf.Max(1, minecraftItemStack.MaxDamage));
			MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition);
		}
		return true;
	}

	private void TrackAnimalEggs()
	{
		if (eggListener)
		{
			return;
		}
		eggListener = true;
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		component.Changed += AnimalEggChanged;
		foreach (MinecraftPlacedBlock placedBlock in component.PlacedBlocks)
		{
			AnimalEggChanged(placedBlock.cell);
		}
	}

	private void AnimalEggChanged(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(cell);
		if (minecraftPlacedBlock != null && (minecraftPlacedBlock.blockId == "minecraft:frogspawn" || minecraftPlacedBlock.blockId == "minecraft:turtle_egg") && !animalEggs.ContainsKey(minecraftPlacedBlock))
		{
			animalEggs[minecraftPlacedBlock] = ((minecraftPlacedBlock.blockId == "minecraft:frogspawn") ? UnityEngine.Random.Range(3600, 12000) : 0);
		}
	}

	private void TickAnimalEggs()
	{
		if (animalEggs.Count == 0)
		{
			return;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		MinecraftFluids component2 = GetComponent<MinecraftFluids>();
		eggScratch.Clear();
		eggScratch.AddRange(animalEggs.Keys);
		foreach (MinecraftPlacedBlock item in eggScratch)
		{
			if (item == null)
			{
				animalEggs.Remove(item);
				continue;
			}
			Vector3Int cell = item.cell;
			if (component.BlockAt(cell) != item)
			{
				animalEggs.Remove(item);
			}
			else if (item.blockId == "minecraft:frogspawn")
			{
				if (component2.At(cell + Vector3Int.down).kind != "minecraft:water" || component2.At(cell).kind != null)
				{
					animalEggs.Remove(item);
					component.RemoveForPriming(item);
				}
				else if (--animalEggs[item] <= 0 && actors.Count((Actor a) => a.health != null && !a.health.IsDead) <= 250)
				{
					component.RemoveForPriming(item);
					animalEggs.Remove(item);
					MinecraftAudio.PlayAt("block.frogspawn.hatch", MinecraftBlockWorld.CellOrigin(cell));
					int num = UnityEngine.Random.Range(2, 6);
					for (int i = 0; i < num; i++)
					{
						Summon("tadpole", MinecraftBlockWorld.CellOrigin(cell) + new Vector3(Mathf.Clamp(UnityEngine.Random.value, 0.2f, 0.8f), -0.5f, Mathf.Clamp(UnityEngine.Random.value, 0.2f, 0.8f)) * motor.unitsPerBlock, initialize: false).GetComponent<MinecraftNpcHealth>().PersistenceRequired = true;
					}
				}
			}
			else
			{
				if (TrampleTurtleEgg(item))
				{
					continue;
				}
				string text = component.BlockAt(cell + Vector3Int.down)?.blockId;
				bool num2 = text == "minecraft:sand" || text == "minecraft:red_sand";
				double num3 = (double)MinecraftCommandRules.GetInt("random_tick_speed") / 4096.0;
				long num4 = TimeOfDayForEggs();
				float num5 = ((num4 > 21600 && num4 < 22560) ? 1f : 0.002f);
				if (!num2 || (double)UnityEngine.Random.value >= num3 || UnityEngine.Random.value >= num5)
				{
					continue;
				}
				int.TryParse(MinecraftBlockConnections.Value(item.state, "hatch"), out var result);
				int.TryParse(MinecraftBlockConnections.Value(item.state, "eggs"), out var result2);
				result2 = Mathf.Clamp(result2, 1, 4);
				if (result < 2)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>(item.state);
					dictionary["hatch"] = (result + 1).ToString();
					component.UpdatePlacedState(item, dictionary);
					MinecraftAudio.PlayAt("block.turtle_egg.crack", item.transform.position, 0.7f, 0.9f + UnityEngine.Random.value * 0.2f);
				}
				else if (actors.Count((Actor a) => a.health != null && !a.health.IsDead) <= 252)
				{
					component.RemoveForPriming(item);
					animalEggs.Remove(item);
					MinecraftAudio.PlayAt("block.turtle_egg.hatch", MinecraftBlockWorld.CellOrigin(cell), 0.7f, 0.9f + UnityEngine.Random.value * 0.2f);
					for (int j = 0; j < result2; j++)
					{
						GameObject gameObject = Summon("turtle", MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.3f + (float)j * 0.2f, 0f, 0.3f) * motor.unitsPerBlock, initialize: false);
						Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
						SetBaby(actor, baby: true);
						actor.turtleHome = MinecraftBlockWorld.CellOrigin(cell);
					}
				}
			}
		}
		foreach (Actor actor2 in actors)
		{
			actor2.eggWasGrounded = actor2.grounded;
		}
	}

	public bool StackTurtleEgg(MinecraftPlacedBlock egg)
	{
		if (egg == null || egg.blockId != "minecraft:turtle_egg")
		{
			return false;
		}
		int.TryParse(MinecraftBlockConnections.Value(egg.state, "eggs"), out var result);
		result = Mathf.Clamp(result, 1, 4);
		if (result >= 4)
		{
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(egg.state);
		dictionary["eggs"] = (result + 1).ToString();
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		if (!component.CanPlace(egg.cell, MinecraftBlockCatalog.GetCollisionBoxes(egg.blockId, dictionary), ignoreEntities: false, egg))
		{
			return false;
		}
		return component.UpdatePlacedState(egg, dictionary);
	}

	public bool BreakOneTurtleEgg(MinecraftPlacedBlock egg)
	{
		if (egg == null || egg.blockId != "minecraft:turtle_egg")
		{
			return false;
		}
		int.TryParse(MinecraftBlockConnections.Value(egg.state, "eggs"), out var result);
		if (result <= 1)
		{
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(egg.state);
		dictionary["eggs"] = (result - 1).ToString();
		return GetComponent<MinecraftBlockWorld>().UpdatePlacedState(egg, dictionary);
	}

	private bool TrampleTurtleEgg(MinecraftPlacedBlock egg)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Bounds bounds = MinecraftBlockWorld.SelectionBounds(egg);
		bool flag = false;
		if (!manager.isSpectator && !motor.isSneaking && motor.Simulation != null && motor.Simulation.onGround && FeetOnEgg(base.transform.position, bounds, unitsPerBlock))
		{
			flag = UnityEngine.Random.Range(0, (motor.Simulation.landingFallDistanceThisTick > 0f) ? 3 : 100) == 0;
		}
		if (!flag && MinecraftCommandRules.GetBool("mob_griefing"))
		{
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (item == null || !item.IsAvailable || item.EntityId == "minecraft:turtle" || item.EntityId == "minecraft:bat" || item.IsMounted)
				{
					continue;
				}
				Actor actor = FindActor(item);
				if ((actor == null || actor.grounded) && FeetOnEgg(item.FeetPosition, bounds, unitsPerBlock))
				{
					bool flag2 = actor != null && !actor.eggWasGrounded && !IsZombieFamily(actor.definition.id);
					if (UnityEngine.Random.Range(0, flag2 ? 3 : 100) == 0)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		MinecraftAudio.PlayAt("block.turtle_egg.break", egg.transform.position, 0.7f, 0.9f + UnityEngine.Random.value * 0.2f);
		MinecraftSculk.Emit(12, egg.transform.position, player: false);
		GetComponent<MinecraftTerrainParticles>()?.Emit(new MinecraftBlockWorld.Target
		{
			placed = egg,
			bounds = bounds,
			itemId = egg.blockId,
			point = bounds.center,
			normal = Vector3.up
		}, broken: true);
		if (!BreakOneTurtleEgg(egg))
		{
			GetComponent<MinecraftBlockWorld>().RemoveForPriming(egg, dropContents: false);
			animalEggs.Remove(egg);
		}
		return true;
	}

	private static bool FeetOnEgg(Vector3 feet, Bounds bounds, float scale)
	{
		if (Mathf.Abs(feet.y - bounds.max.y) < 0.16f * scale && feet.x >= bounds.min.x && feet.x <= bounds.max.x && feet.z >= bounds.min.z)
		{
			return feet.z <= bounds.max.z;
		}
		return false;
	}

	private long TimeOfDayForEggs()
	{
		return motor.WorldTickCount % 24000;
	}

	private bool TryAmphibianBreeding(Actor a, Actor partner)
	{
		if (a.definition.id != "minecraft:frog" && a.definition.id != "minecraft:turtle")
		{
			return false;
		}
		a.pregnant = true;
		a.growingAge = (partner.growingAge = 6000);
		a.animalLoveTicks = (partner.animalLoveTicks = 0);
		a.animalPartner = (partner.animalPartner = null);
		AnimalHearts(a, 7);
		if (MinecraftCommandRules.GetBool("mob_drops"))
		{
			combat.SpawnExperience(a.health.FeetPosition, UnityEngine.Random.Range(1, 8));
		}
		return true;
	}

	private void OnAmphibianOffspring(Actor a, Actor other, Actor baby)
	{
		if (a.definition.id == "minecraft:axolotl")
		{
			baby.amphibianVariant = ((UnityEngine.Random.Range(0, 1200) == 0) ? 4 : ((UnityEngine.Random.value < 0.5f) ? a.amphibianVariant : other.amphibianVariant));
			baby.health.PersistenceRequired = true;
		}
		if (a.definition.id == "minecraft:nautilus")
		{
			baby.mountTamed = a.mountTamed;
		}
	}

	private void TurtleLay(Actor a, ref Vector3 destination)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		if ((a.health.FeetPosition - a.turtleHome).sqrMagnitude > 81f * unitsPerBlock * unitsPerBlock)
		{
			destination = a.turtleHome;
			a.Goal = "return_home";
			return;
		}
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		Vector3Int? turtleEggCell = null;
		float num = float.PositiveInfinity;
		if (a.age % 20 == 0 || (!a.turtleEggCell.HasValue && a.age % 5 == 0))
		{
			for (int i = -8; i <= 8; i++)
			{
				for (int j = -2; j <= 1; j++)
				{
					for (int k = -8; k <= 8; k++)
					{
						Vector3Int vector3Int2 = vector3Int + new Vector3Int(i, j, k);
						string text = component.BlockAt(vector3Int2)?.blockId;
						if ((!(text != "minecraft:sand") || !(text != "minecraft:red_sand")) && !(component.BlockAt(vector3Int2 + Vector3Int.up) != null))
						{
							float sqrMagnitude = (MinecraftBlockWorld.CellOrigin(vector3Int2 + Vector3Int.up) - a.health.FeetPosition).sqrMagnitude;
							if (sqrMagnitude < num)
							{
								num = sqrMagnitude;
								turtleEggCell = vector3Int2 + Vector3Int.up;
							}
						}
					}
				}
			}
		}
		if (turtleEggCell.HasValue)
		{
			a.turtleEggCell = turtleEggCell;
		}
		else
		{
			turtleEggCell = a.turtleEggCell;
		}
		if (!turtleEggCell.HasValue || component.BlockAt(turtleEggCell.Value) != null)
		{
			return;
		}
		destination = MinecraftBlockWorld.CellOrigin(turtleEggCell.Value) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock;
		a.Goal = "lay_eggs";
		if (a.FluidKind == "water" || (destination - a.health.FeetPosition).sqrMagnitude > 4f * unitsPerBlock * unitsPerBlock)
		{
			a.eggLayTicks = 0;
			return;
		}
		destination = a.health.FeetPosition;
		if (++a.eggLayTicks > 200 && component.PlaceFromFalling(turtleEggCell.Value, "minecraft:turtle_egg", new Dictionary<string, string>
		{
			{
				"eggs",
				UnityEngine.Random.Range(1, 5).ToString()
			},
			{ "hatch", "0" }
		}))
		{
			a.pregnant = false;
			a.eggLayTicks = 0;
			a.animalLoveTicks = 600;
			Sound(a, "lay_egg");
		}
	}

	private void TickFrog(Actor a, bool wet)
	{
		float scale = motor.unitsPerBlock;
		Vector3 feet = a.health.FeetPosition;
		if (a.tongueCooldown > 0)
		{
			a.tongueCooldown--;
		}
		if (a.hopDelay > 0)
		{
			a.hopDelay--;
		}
		if (a.tongueTarget != null && !a.tongueTarget.IsAvailable)
		{
			a.tongueTarget = null;
		}
		if (a.tongueTicks > 0)
		{
			a.tongueTicks++;
			a.Goal = "tongue";
			if (a.tongueTicks == 7 && a.tongueTarget != null)
			{
				MinecraftNpcHealth tongueTarget = a.tongueTarget;
				bool flag = tongueTarget.EntityId == "minecraft:magma_cube";
				Actor actor = FindActor(tongueTarget);
				tongueTarget.DamageByType(10f, feet, "minecraft:mob_attack", playerSource: false, a.health);
				Sound(a, "eat");
				if (tongueTarget.IsDead && actor != null)
				{
					actor.lootDropped = true;
					tongueTarget.ExperienceConsumed = true;
					if (MinecraftCommandRules.GetBool("mob_drops"))
					{
						Drop(a, (!flag) ? "slime_ball" : ((a.amphibianVariant == 1) ? "pearlescent_froglight" : ((a.amphibianVariant == 2) ? "verdant_froglight" : "ochre_froglight")), 1);
					}
					Remove(tongueTarget);
				}
				a.tongueTarget = null;
			}
			if (a.tongueTicks > 10)
			{
				a.tongueTicks = 0;
				a.tongueCooldown = 20;
			}
			Move(a, Vector3.zero, 0f);
			return;
		}
		if (a.tongueTarget == null && a.age % 10 == 0 && a.tongueCooldown == 0)
		{
			Actor actor2 = (from n in actors
				where IsCubeMob(n.definition.id) && n.CubeSize == 1 && n.health.IsAvailable && (n.health.FeetPosition - feet).sqrMagnitude < 100f * scale * scale && Visible(a, n.health.HitBounds.center)
				orderby (n.health.FeetPosition - feet).sqrMagnitude
				select n).FirstOrDefault();
			a.tongueTarget = actor2?.health;
		}
		Vector3 vector = (wet ? SwimDestination(a) : a.wander);
		float num = 0.5f;
		a.Goal = (wet ? "frog_swim" : "frog_walk");
		Vector3 desired;
		if (a.tongueTarget != null)
		{
			vector = a.tongueTarget.FeetPosition;
			num = 2f;
			if ((vector - feet).sqrMagnitude < 3.0625f * scale * scale && Visible(a, a.tongueTarget.HitBounds.center))
			{
				a.tongueTicks = 1;
				a.tongueTarget.Push(motor.ToBlocks((feet - vector).normalized * 0.75f * scale));
				Sound(a, "tongue");
				return;
			}
		}
		else if (a.pregnant)
		{
			if (a.age - a.waterSearchTick >= 40)
			{
				a.pregnancyWater = FindNearbyWater(a, 8);
				a.waterSearchTick = a.age;
			}
			Vector3? pregnancyWater = a.pregnancyWater;
			if (pregnancyWater.HasValue)
			{
				vector = pregnancyWater.Value;
				if ((vector - feet).sqrMagnitude < 4f * scale * scale)
				{
					Vector3Int cell = MinecraftBlockWorld.WorldCell(pregnancyWater.Value) + Vector3Int.up;
					if (GetComponent<MinecraftBlockWorld>().PlaceFromFalling(cell, "minecraft:frogspawn"))
					{
						a.pregnant = false;
						Sound(a, "lay_spawn");
					}
				}
			}
		}
		else if (a.animalLoveTicks > 0 && AnimalBreedGoal(a, out desired) && a.animalPartner != null)
		{
			vector = a.animalPartner.health.FeetPosition;
			num = 1f;
		}
		else if (!manager.isSpectator && HoldsAmphibianFood(a) && (base.transform.position - feet).sqrMagnitude < 100f * scale * scale)
		{
			vector = base.transform.position;
			num = 1.25f;
			if ((vector - feet).sqrMagnitude < 4f * scale * scale)
			{
				vector = feet;
			}
		}
		else if (!wet && a.age % 40 == 0 && (a.wander - feet).sqrMagnitude < scale * scale)
		{
			a.wander = RandomDestination(a, 6);
			vector = a.wander;
		}
		Vector3 direction = vector - feet;
		AquaticFace(a, direction, 90f);
		if (wet)
		{
			direction = ((direction.sqrMagnitude > 0.01f) ? direction.normalized : Vector3.zero);
			a.vx += direction.x * 0.02f * num;
			a.vertical += direction.y * 0.02f * num;
			a.vz += direction.z * 0.02f * num;
			SwimMove(a);
			a.vx *= 0.9f;
			a.vertical *= 0.9f;
			a.vz *= 0.9f;
		}
		else
		{
			direction = Direction(a, vector);
			if (a.grounded && a.hopDelay == 0 && direction.sqrMagnitude > 0f && a.age % 20 == 0)
			{
				a.vertical = 0.55f;
				a.vx = direction.x * 0.6f;
				a.vz = direction.z * 0.6f;
				a.grounded = false;
				a.hopDelay = UnityEngine.Random.Range(100, 141);
				a.frogJumpStart = a.age;
				Sound(a, "long_jump");
			}
			Move(a, direction, 0.15f * num);
		}
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
	}

	public static bool IsCubeMob(string id)
	{
		if (!(id == "minecraft:slime"))
		{
			return id == "minecraft:magma_cube";
		}
		return true;
	}

	public static bool IsElementalMob(string id)
	{
		if (!IsCubeMob(id) && !(id == "minecraft:blaze") && !(id == "minecraft:wither_skeleton"))
		{
			return id == "minecraft:snow_golem";
		}
		return true;
	}

	private void InitializeElementalMob(Actor a, bool initialize)
	{
		if (!IsCubeMob(a.definition.id))
		{
			return;
		}
		int size = 1;
		if (initialize)
		{
			int num = UnityEngine.Random.Range(0, 3);
			float num2 = Mathf.Clamp01((SchoolRegionalDifficulty() - 2f) / 2f);
			if (num < 2 && UnityEngine.Random.value < 0.5f * num2)
			{
				num++;
			}
			size = 1 << num;
		}
		SetCubeSize(a, size);
		a.cubeYaw = a.health.transform.eulerAngles.y;
	}

	public void SetCubeSize(Actor a, int size, bool fullHealth = true)
	{
		if (a != null && IsCubeMob(a.definition.id))
		{
			size = Mathf.Clamp(size, 1, 127);
			Definition definition = a.definition;
			a.CubeSize = size;
			a.definition = new Definition(definition.id.Substring(10), definition.name, 0.52f * (float)size, 0.52f * (float)size, size * size, 0.2f + 0.1f * (float)size, size + ((definition.id == "minecraft:magma_cube") ? 2 : 0), (definition.id == "minecraft:magma_cube") ? (size * 3) : 0, size, hostile: true)
			{
				model = definition.model
			};
			BoxCollider component = a.body.GetComponent<BoxCollider>();
			float num = a.definition.width * motor.unitsPerBlock;
			component.size = Vector3.one * num;
			component.center = Vector3.up * num / 2f;
			a.health.SetMaxHealth(size * size);
			if (fullHealth)
			{
				a.health.Heal(size * size);
			}
			a.health.attackDamage = a.definition.damage;
			a.health.armor = a.definition.armor;
			a.health.experienceReward = size;
			a.health.RefreshBodyDimensions();
			a.motionReady = false;
		}
	}

	public void SetSnowGolemPumpkin(Actor a, bool value)
	{
		if (a != null && a.definition.id == "minecraft:snow_golem")
		{
			a.SnowGolemPumpkin = value;
		}
	}

	private bool TickElementalMob(Actor a)
	{
		if (!IsElementalMob(a.definition.id))
		{
			return false;
		}
		if (a.ElementalSwingTicks > 0)
		{
			int elementalSwingTicks = a.ElementalSwingTicks - 1;
			a.ElementalSwingTicks = elementalSwingTicks;
		}
		if ((a.definition.id == "minecraft:blaze" || a.definition.id == "minecraft:snow_golem") && SampleMobFluid(a.health.BodyBounds).kind == "water")
		{
			a.health.DamageByType(1f, null, "minecraft:drown", playerSource: false);
		}
		if (a.health.IsDead || a.health.IsMounted)
		{
			return true;
		}
		if (IsCubeMob(a.definition.id))
		{
			TickCubeMob(a);
		}
		else if (a.definition.id == "minecraft:blaze")
		{
			TickBlaze(a);
		}
		else if (a.definition.id == "minecraft:snow_golem")
		{
			TickSnowGolem(a);
		}
		else
		{
			TickWitherSkeleton(a);
		}
		return true;
	}

	private void SelectElementalTarget(Actor a, float range, bool players, bool hostileMobs = false)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		bool flag = a.age == 1 || a.age % 2 == 0;
		bool flag2 = players && !manager.isCreative && !manager.isSpectator && !stats.IsDead && Vector3.Distance(a.health.FeetPosition, base.transform.position) <= range * unitsPerBlock;
		if (IsCubeMob(a.definition.id) && Mathf.Abs(base.transform.position.y - a.health.FeetPosition.y) > 4f * unitsPerBlock)
		{
			flag2 = false;
		}
		if (!flag2)
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable || Vector3.Distance(a.health.FeetPosition, a.mobTarget.health.FeetPosition) > range * unitsPerBlock))
		{
			a.mobTarget = null;
			a.mobRetaliating = false;
		}
		if (a.mobRetaliating && a.mobTarget != null)
		{
			a.HasPlayerTarget = false;
			return;
		}
		if (a.HasPlayerTarget)
		{
			if (flag)
			{
				if (Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock))
				{
					a.unseenTicks = 0;
				}
				else if (++a.unseenTicks > 30)
				{
					a.HasPlayerTarget = false;
				}
			}
			if (a.HasPlayerTarget)
			{
				a.mobTarget = null;
				return;
			}
		}
		if (!flag || UnityEngine.Random.Range(0, 5) != 0)
		{
			return;
		}
		if (flag2 && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock))
		{
			a.HasPlayerTarget = true;
			a.mobTarget = null;
			a.pathAge = 0;
			a.unseenTicks = 0;
		}
		else
		{
			if (a.mobTarget != null || a.definition.id == "minecraft:blaze")
			{
				return;
			}
			float num = range * range * unitsPerBlock * unitsPerBlock;
			Bounds bodyBounds = a.health.BodyBounds;
			bodyBounds.Expand(new Vector3(range * 2f, 8f, range * 2f) * unitsPerBlock);
			foreach (Actor actor in actors)
			{
				if (actor == a || actor.health == null || !actor.health.IsAvailable || !bodyBounds.Intersects(actor.health.BodyBounds))
				{
					continue;
				}
				bool num2;
				if (!hostileMobs)
				{
					num2 = actor.definition.id == "minecraft:iron_golem";
				}
				else
				{
					if (!actor.definition.hostile)
					{
						continue;
					}
					num2 = !actor.health.IsSchoolNpc;
				}
				if (num2 && Visible(a, actor.health.BodyBounds.center))
				{
					float sqrMagnitude = (a.health.FeetPosition - actor.health.FeetPosition).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						a.mobTarget = actor;
						a.pathAge = 0;
					}
				}
			}
		}
	}

	public void OnElementalDamaged(MinecraftNpcHealth victim, Vector3? source, bool player, MinecraftNpcHealth attacker = null)
	{
		Actor actor = FindActor(victim);
		if (actor == null || actor.health.IsDead || (actor.definition.id != "minecraft:blaze" && actor.definition.id != "minecraft:wither_skeleton"))
		{
			return;
		}
		if (attacker == null && !player && source.HasValue)
		{
			attacker = MinecraftNpcHealth.All.FirstOrDefault((MinecraftNpcHealth other) => other != null && other != victim && other.IsAvailable && (other.FeetPosition - source.Value).sqrMagnitude < 0.01f);
		}
		if (!player && (attacker == null || attacker == victim || !attacker.IsAvailable))
		{
			return;
		}
		Actor actor2 = ((attacker != null) ? FindActor(attacker) : null);
		if (actor2 == null && attacker != null)
		{
			Bounds bodyBounds = attacker.BodyBounds;
			actor2 = new Actor
			{
				health = attacker,
				definition = new Definition("native_target", attacker.DisplayName, bodyBounds.size.x / motor.unitsPerBlock, bodyBounds.size.y / motor.unitsPerBlock, attacker.MaxHealth, 0f)
				{
					id = attacker.EntityId,
					model = null
				}
			};
		}
		SetRetaliationTarget(actor, actor2, player);
		if (actor.definition.id != "minecraft:blaze")
		{
			return;
		}
		foreach (Actor actor3 in actors)
		{
			if (actor3 != actor && !(actor3.definition.id != "minecraft:blaze") && !(actor3.health == null) && actor3.health.IsAvailable && !actor3.HasPlayerTarget && actor3.mobTarget == null)
			{
				Vector3 vector = actor3.health.FeetPosition - actor.health.FeetPosition;
				if (Mathf.Abs(vector.x) <= 48f * motor.unitsPerBlock && Mathf.Abs(vector.z) <= 48f * motor.unitsPerBlock && Mathf.Abs(vector.y) <= 10f * motor.unitsPerBlock)
				{
					SetRetaliationTarget(actor3, actor2, player);
				}
			}
		}
	}

	private void TickCubeMob(Actor a)
	{
		bool flag = a.definition.id == "minecraft:magma_cube";
		a.CubeSquishOld = a.CubeSquish;
		a.CubeSquish += (a.cubeSquishTarget - a.CubeSquish) * 0.5f;
		SelectElementalTarget(a, 16f, players: true);
		bool flag2 = a.HasPlayerTarget || a.mobTarget != null;
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = (a.HasPlayerTarget ? base.transform.position : ((a.mobTarget != null) ? a.mobTarget.health.FeetPosition : feetPosition));
		MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
		bool flag3 = mobFluid.kind != null;
		bool flag4 = flag2 && (flag || a.CubeSize > 1);
		if (flag2)
		{
			Vector3 vector2 = vector - feetPosition;
			a.cubeYaw = Mathf.MoveTowardsAngle(a.cubeYaw, Mathf.Atan2(vector2.x, vector2.z) * 57.29578f, 10f);
		}
		else if ((a.grounded || flag3 || a.health.Amplifier("levitation") >= 0) && --a.cubeRandomDirection <= 0)
		{
			a.cubeRandomDirection = UnityEngine.Random.Range(40, 100);
			a.cubeYaw = UnityEngine.Random.Range(0, 360);
		}
		a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.Euler(0f, a.cubeYaw, 0f), 90f);
		a.body.rotation = Quaternion.identity;
		float num = a.definition.speed * (flag3 ? 1.2f : 1f);
		Vector3 direction = a.health.transform.forward;
		if (a.grounded)
		{
			if (a.cubeJumpDelay-- <= 0)
			{
				a.cubeJumpDelay = UnityEngine.Random.Range(10, 30) * ((!flag) ? 1 : 4);
				if (flag4)
				{
					a.cubeJumpDelay /= 3;
				}
				a.vertical = 0.42f + (flag ? ((float)a.CubeSize * 0.1f) : 0f) + (float)Mathf.Max(0, a.health.Amplifier("jump_boost") + 1) * 0.1f;
				PlayCubeSound(a, "jump", 0.4f * (float)a.CubeSize, ((UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f + 1f) * ((a.CubeSize <= 1) ? 1.4f : 0.8f));
			}
			else
			{
				direction = Vector3.zero;
				num = 0f;
			}
		}
		if (flag3 && UnityEngine.Random.value < 0.8f)
		{
			if (flag && mobFluid.kind == "lava")
			{
				a.vertical = 0.22f + (float)a.CubeSize * 0.05f;
			}
			else
			{
				a.vertical += 0.04f;
			}
		}
		SetGoal(a, flag2 ? "cube_attack" : "cube_jump");
		Move(a, direction, num * EffectSpeed(a));
		if (a.grounded && !a.cubeWasGrounded)
		{
			float width = a.definition.width;
			int num2 = Mathf.CeilToInt(width * 32f);
			for (int i = 0; i < num2; i++)
			{
				float f = UnityEngine.Random.value * MathF.PI * 2f;
				float num3 = (UnityEngine.Random.value * 0.5f + 0.5f) * width;
				Vector3 position = a.health.FeetPosition + new Vector3(Mathf.Sin(f) * num3, 0f, Mathf.Cos(f) * num3) * unitsPerBlock;
				if (flag)
				{
					MinecraftVisualEffects.SourceParticle("flame", position, Vector3.zero);
				}
				else
				{
					MinecraftVisualEffects.SourceParticle("item_slime", position, Vector3.zero);
				}
			}
			PlayCubeSound(a, "squish", 0.4f * (float)a.CubeSize, ((UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f + 1f) / 0.8f);
			a.cubeSquishTarget = -0.5f;
		}
		else if (!a.grounded && a.cubeWasGrounded)
		{
			a.cubeSquishTarget = 1f;
		}
		a.cubeWasGrounded = a.grounded;
		a.cubeSquishTarget *= (flag ? 0.9f : 0.6f);
		if (!flag && a.CubeSize <= 1)
		{
			return;
		}
		float num4 = Mathf.Max(0f, a.definition.damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)));
		if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && a.health.BodyBounds.Intersects(PlayerBounds()) && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock) && combat.ReceiveNpcAttack(a.health, num4))
		{
			MinecraftAudio.PlayAt("entity.slime.attack", feetPosition, 1f, 1f + Triangle() * 0.2f);
		}
		foreach (Actor actor in actors)
		{
			if (!(actor.health == null) && actor.health.IsAvailable && !(actor.definition.id != "minecraft:iron_golem") && a.health.BodyBounds.Intersects(actor.health.BodyBounds) && Visible(a, actor.health.BodyBounds.center) && actor.health.DamageByType(num4, feetPosition, "minecraft:mob_attack", playerSource: false, a.health))
			{
				MinecraftAudio.PlayAt("entity.slime.attack", feetPosition, 1f, 1f + Triangle() * 0.2f);
			}
		}
	}

	private static float EffectSpeed(Actor a)
	{
		return Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1));
	}

	private static string CubeEvent(Actor a, string action)
	{
		bool flag = a.definition.id == "minecraft:magma_cube";
		bool flag2 = a.CubeSize <= 1;
		return "entity." + (flag ? "magma_cube" : "slime") + "." + action + ((flag2 && (!flag || action != "jump")) ? "_small" : "");
	}

	private bool PlayCubeSound(Actor a, string action, float volume, float pitch)
	{
		return MinecraftAudio.PlayAt(CubeEvent(a, action), a.health.FeetPosition, volume, pitch);
	}

	public bool PlayElementalVoice(Actor a, string action)
	{
		if (!IsCubeMob(a.definition.id))
		{
			return false;
		}
		if (action == "ambient")
		{
			return true;
		}
		return PlayCubeSound(a, action, 0.4f * (float)a.CubeSize, 1f + Triangle() * 0.2f);
	}

	public void SplitCubeOnRemoval(Actor a)
	{
		if (a == null || a.cubeSplit || !IsCubeMob(a.definition.id) || !a.health.IsDead || a.CubeSize <= 1 || stats.difficulty == MinecraftPlayerStats.Difficulty.Peaceful)
		{
			return;
		}
		a.cubeSplit = true;
		float num = a.definition.width * 0.5f;
		int num2 = UnityEngine.Random.Range(2, 5);
		int size = a.CubeSize / 2;
		for (int i = 0; i < num2; i++)
		{
			if (actors.Count((Actor n) => n.health != null && !n.health.IsDead) >= 256)
			{
				break;
			}
			Vector3 feet = a.health.FeetPosition + new Vector3(((float)(i % 2) - 0.5f) * num, 0.5f, ((float)(i / 2) - 0.5f) * num) * motor.unitsPerBlock;
			GameObject gameObject = Summon(a.definition.id, feet, initialize: false);
			if (!(gameObject == null))
			{
				Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
				if (actor != null)
				{
					SetCubeSize(actor, size);
					gameObject.transform.rotation = Quaternion.Euler(0f, UnityEngine.Random.value * 360f, 0f);
					ResetInterpolation(actor);
				}
			}
		}
	}

	private void TickBlaze(Actor a)
	{
		SelectElementalTarget(a, 48f, players: true);
		bool flag = a.HasPlayerTarget || a.mobTarget != null;
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = (a.HasPlayerTarget ? base.transform.position : ((a.mobTarget != null) ? a.mobTarget.health.FeetPosition : feetPosition));
		float num = (a.HasPlayerTarget ? motor.EyeHeight : ((a.mobTarget != null) ? SimpleMobEyeHeight(a.mobTarget) : 0f));
		if (!a.grounded && a.vertical < 0f)
		{
			a.vertical *= 0.6f;
		}
		if (--a.blazeHeightTimer <= 0)
		{
			a.blazeHeightTimer = 100;
			a.blazeHeightOffset = 0.5f + Triangle() * 6.891f;
		}
		if (flag && vector.y + num * unitsPerBlock > feetPosition.y + 1.53f * unitsPerBlock + a.blazeHeightOffset * unitsPerBlock)
		{
			a.vertical += (0.3f - a.vertical) * 0.3f;
		}
		Vector3 vector2 = Vector3.zero;
		if (flag)
		{
			SetGoal(a, "blaze_attack");
			a.blazeAttackTime--;
			bool flag2 = Visible(a, vector + Vector3.up * num * unitsPerBlock);
			a.blazeLastSeen = ((!flag2) ? (a.blazeLastSeen + 1) : 0);
			float num2 = (vector - feetPosition).sqrMagnitude / (unitsPerBlock * unitsPerBlock);
			if (num2 < 4f)
			{
				if (flag2)
				{
					if (a.blazeAttackTime <= 0)
					{
						a.blazeAttackTime = 20;
						ElementalMelee(a);
					}
					vector2 = Direction(a, vector);
				}
			}
			else if (num2 < 2304f && flag2)
			{
				if (a.blazeAttackTime <= 0)
				{
					a.blazeStep++;
					if (a.blazeStep == 1)
					{
						a.blazeAttackTime = 60;
						a.BlazeCharged = true;
					}
					else if (a.blazeStep <= 4)
					{
						a.blazeAttackTime = 6;
					}
					else
					{
						a.blazeAttackTime = 100;
						a.blazeStep = 0;
						a.BlazeCharged = false;
					}
					if (a.blazeStep > 1)
					{
						float num3 = Mathf.Sqrt(Mathf.Sqrt(num2)) * 0.5f;
						float num4 = (a.HasPlayerTarget ? ((float)motor.Simulation.Height) : a.mobTarget.Height);
						Vector3 vector3 = (vector - feetPosition) / unitsPerBlock;
						vector3.y += num4 * 0.5f - a.Height * 0.5f;
						vector3.x += Triangle() * 2.297f * num3;
						vector3.z += Triangle() * 2.297f * num3;
						SpawnSmallFireball(feetPosition + Vector3.up * (a.Height * 0.5f + 0.5f) * unitsPerBlock, vector3.normalized, a.health);
						MinecraftAudio.PlayAt("entity.blaze.shoot", feetPosition, 1f, 1f + Triangle() * 0.2f);
					}
				}
			}
			else if (a.blazeLastSeen < 5)
			{
				vector2 = Direction(a, vector);
			}
		}
		else
		{
			a.BlazeCharged = false;
			a.blazeStep = (a.blazeLastSeen = 0);
			vector2 = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(feetPosition, base.transform.position) / unitsPerBlock, out var _, out var _);
			SetGoal(a, (vector2.sqrMagnitude > 0f) ? "blaze_stroll" : "blaze_idle");
		}
		Move(a, vector2, a.definition.speed * EffectSpeed(a));
		FaceSimpleMob(a, flag ? (vector - feetPosition) : vector2);
		for (int i = 0; i < 2; i++)
		{
			MinecraftVisualEffects.SourceParticle("large_smoke", a.health.FeetPosition + new Vector3((UnityEngine.Random.value - 0.5f) * a.definition.width, UnityEngine.Random.value * a.Height, (UnityEngine.Random.value - 0.5f) * a.definition.width) * unitsPerBlock, Vector3.zero);
		}
		if (UnityEngine.Random.Range(0, 24) == 0)
		{
			MinecraftAudio.PlayAt("entity.blaze.burn", a.health.FeetPosition + Vector3.one * 0.5f * unitsPerBlock, 1f + UnityEngine.Random.value, 0.3f + UnityEngine.Random.value * 0.7f);
		}
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
	}

	private void TickWitherSkeleton(Actor a)
	{
		SelectElementalTarget(a, 16f, players: true);
		bool flag = a.HasPlayerTarget || a.mobTarget != null;
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = (a.HasPlayerTarget ? base.transform.position : ((a.mobTarget != null) ? a.mobTarget.health.FeetPosition : feetPosition));
		Vector3 vector2;
		if (flag)
		{
			SetGoal(a, "wither_melee");
			vector2 = Direction(a, vector);
			Bounds bodyBounds = a.health.BodyBounds;
			bodyBounds.Expand(new Vector3((Mathf.Sqrt(2.04f) - 0.6f) * 2f, 0f, (Mathf.Sqrt(2.04f) - 0.6f) * 2f) * unitsPerBlock);
			if (a.attackCooldown == 0 && bodyBounds.Intersects(a.HasPlayerTarget ? PlayerBounds() : a.mobTarget.health.BodyBounds) && Visible(a, vector + Vector3.up * (a.HasPlayerTarget ? motor.EyeHeight : SimpleMobEyeHeight(a.mobTarget)) * unitsPerBlock))
			{
				ElementalMelee(a);
				a.attackCooldown = 20;
			}
		}
		else
		{
			vector2 = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(feetPosition, base.transform.position) / unitsPerBlock, out var _, out var _);
		}
		Vector3 vector3 = Move(a, vector2, a.definition.speed * EffectSpeed(a));
		FaceSimpleMob(a, flag ? (vector - feetPosition) : vector2);
		a.stepDistance += new Vector2(vector3.x, vector3.z).magnitude / unitsPerBlock * 0.6f;
		if (a.grounded && a.stepDistance >= 1f)
		{
			a.stepDistance %= 1f;
			MinecraftAudio.PlayAt("entity.wither_skeleton.step", a.health.FeetPosition, 0.15f);
		}
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
	}

	private void ElementalMelee(Actor a)
	{
		a.ElementalSwingTicks = 6;
		float num = Mathf.Max(0f, a.definition.damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)));
		MinecraftNpcHealth minecraftNpcHealth = a.mobTarget?.health;
		bool num2;
		if (!a.HasPlayerTarget)
		{
			if (!(minecraftNpcHealth != null))
			{
				return;
			}
			num2 = minecraftNpcHealth.DamageByType(num, a.health.FeetPosition, "minecraft:mob_attack", playerSource: false, a.health);
		}
		else
		{
			num2 = combat.ReceiveNpcAttack(a.health, num);
		}
		if (num2)
		{
			AfterElementalMelee(a, a.HasPlayerTarget ? null : minecraftNpcHealth);
		}
	}

	public void AfterElementalMelee(Actor a, MinecraftNpcHealth victim = null)
	{
		if (a != null && !(a.definition.id != "minecraft:wither_skeleton"))
		{
			if (victim == null)
			{
				GetComponent<MinecraftPlayerEffects>().Give("wither", 200, 0);
			}
			else if (!victim.IsDead)
			{
				victim.GiveEffect("wither", 200, 0);
			}
		}
	}

	private void TickSnowGolem(Actor a)
	{
		SelectElementalTarget(a, 16f, players: false, hostileMobs: true);
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 zero = Vector3.zero;
		float speed = 1f;
		if (a.mobTarget != null)
		{
			SetGoal(a, "snowball_attack");
			Actor mobTarget = a.mobTarget;
			Vector3 feetPosition2 = mobTarget.health.FeetPosition;
			float num = Vector3.Distance(feetPosition, feetPosition2) / unitsPerBlock;
			bool flag = Visible(a, mobTarget.health.BodyBounds.center);
			a.snowSeeTicks = (flag ? (a.snowSeeTicks + 1) : 0);
			zero = ((num <= 10f && a.snowSeeTicks >= 5) ? Vector3.zero : Direction(a, feetPosition2));
			speed = 1.25f;
			if (--a.snowAttackTime == 0)
			{
				if (flag)
				{
					Vector3 origin = feetPosition + Vector3.up * 1.6f * unitsPerBlock;
					Vector3 vector = feetPosition2 - feetPosition;
					float magnitude = new Vector2(vector.x, vector.z).magnitude;
					vector.y = feetPosition2.y + SimpleMobEyeHeight(mobTarget) * unitsPerBlock - 1.1f * unitsPerBlock + magnitude * 0.2f - origin.y;
					combat.LaunchMobPotion(a.health, new MinecraftItemStack("minecraft:snowball"), new Ray(origin, vector.normalized), 1.6f, 12f);
					MinecraftAudio.PlayAt("entity.snow_golem.shoot", feetPosition, 1f, 0.4f / (UnityEngine.Random.value * 0.4f + 0.8f));
					a.snowAttackTime = 20;
				}
			}
			else if (a.snowAttackTime < 0)
			{
				a.snowAttackTime = 20;
			}
			FaceSimpleMob(a, feetPosition2 - feetPosition);
		}
		else
		{
			a.snowAttackTime = -1;
			a.snowSeeTicks = 0;
			zero = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(feetPosition, base.transform.position) / unitsPerBlock, out speed, out var _);
			FaceSimpleMob(a, zero);
		}
		Move(a, zero, a.definition.speed * speed * EffectSpeed(a));
		if (MinecraftCommandRules.GetBool("mob_griefing"))
		{
			LaySnowTrail(a);
		}
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
	}

	private void LaySnowTrail(Actor a)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		DVec dVec = motor.ToBlocks(a.health.FeetPosition);
		HashSet<Vector3Int> hashSet = new HashSet<Vector3Int>();
		for (int i = 0; i < 4; i++)
		{
			Vector3Int vector3Int = new Vector3Int((int)Math.Floor(dVec.x + (double)(i % 2 * 2 - 1) * 0.25), (int)Math.Floor(dVec.y), (int)Math.Floor(dVec.z + (double)(i / 2 % 2 * 2 - 1) * 0.25));
			if (!hashSet.Add(vector3Int) || component.BlockAt(vector3Int) != null || !GolemPatternAir(vector3Int, component))
			{
				continue;
			}
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int + Vector3Int.down);
			if (minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "cannot_support_snow_layer"))
			{
				continue;
			}
			bool flag = minecraftPlacedBlock != null && (MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "support_override_snow_layer") || (minecraftPlacedBlock.blockId == "minecraft:snow" && MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "layers") == "8"));
			if (!flag)
			{
				flag = true;
				Vector3[] array = new Vector3[4]
				{
					new Vector3(0.001f, 0.002f, 0.001f),
					new Vector3(0.999f, 0.002f, 0.001f),
					new Vector3(0.001f, 0.002f, 0.999f),
					new Vector3(0.999f, 0.002f, 0.999f)
				};
				foreach (Vector3 vector in array)
				{
					Vector3 origin = MinecraftBlockWorld.CellOrigin(vector3Int) + vector * motor.unitsPerBlock;
					if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(origin, Vector3.down), 0.004f * motor.unitsPerBlock, out var _))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag && component.PlaceFromFalling(vector3Int, "minecraft:snow", new Dictionary<string, string> { { "layers", "1" } }))
			{
				MinecraftSculk.Emit(13, MinecraftBlockWorld.CellOrigin(vector3Int), player: false, sneaking: false, a.health);
			}
		}
	}

	private bool TryUseElementalMob(Actor a, int slot)
	{
		if (a.definition.id != "minecraft:snow_golem" || !a.SnowGolemPumpkin)
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2 == null || slot2.id != "minecraft:shears")
		{
			return false;
		}
		a.SnowGolemPumpkin = false;
		MinecraftAudio.PlayAt("entity.snow_golem.shear", a.health.FeetPosition);
		MinecraftSculk.Emit(6, a.health.FeetPosition, player: true, sneaking: false, a.health);
		if (MinecraftCommandRules.GetBool("mob_drops"))
		{
			MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack("minecraft:carved_pumpkin"), a.health.FeetPosition + Vector3.up * 1.7f * motor.unitsPerBlock);
		}
		if (!manager.isCreative)
		{
			inventory.DamageSlot(slot, 1);
		}
		motor.TriggerSwing();
		return true;
	}

	private bool DropElementalLoot(Actor a)
	{
		string id = a.definition.id;
		if (!IsElementalMob(id))
		{
			return false;
		}
		int looting = (a.health.RecentlyHitByPlayer ? (inventory.Held?.GetEnchantment("looting") ?? 0) : 0);
		Func<int> func = () => Mathf.FloorToInt(UnityEngine.Random.value * (float)looting + 0.5f);
		if (id == "minecraft:slime" && a.CubeSize == 1)
		{
			Drop(a, "slime_ball", UnityEngine.Random.Range(0, 3) + func());
		}
		else if (id == "minecraft:magma_cube" && a.CubeSize >= 2)
		{
			Drop(a, "magma_cream", UnityEngine.Random.Range(-2, 2) + func());
		}
		else if (id == "minecraft:blaze" && a.health.RecentlyHitByPlayer)
		{
			Drop(a, "blaze_rod", UnityEngine.Random.Range(0, 2) + func());
		}
		else if (id == "minecraft:snow_golem")
		{
			Drop(a, "snowball", UnityEngine.Random.Range(0, 16));
		}
		else if (id == "minecraft:wither_skeleton")
		{
			Drop(a, "coal", UnityEngine.Random.Range(-1, 2) + func());
			Drop(a, "bone", UnityEngine.Random.Range(0, 3) + func());
			if (a.health.RecentlyHitByPlayer && UnityEngine.Random.value < 0.025f + 0.01f * (float)looting)
			{
				Drop(a, "wither_skeleton_skull", 1);
			}
			if (a.health.RecentlyHitByPlayer && UnityEngine.Random.value < 0.085f + 0.01f * (float)looting)
			{
				MinecraftItemStack minecraftItemStack = new MinecraftItemStack("minecraft:stone_sword");
				int num = ((minecraftItemStack.Definition != null) ? minecraftItemStack.Definition.maxDamage : 131);
				minecraftItemStack.damage = num - UnityEngine.Random.Range(0, 1 + UnityEngine.Random.Range(0, Math.Max(num - 3, 1)));
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition + Vector3.up * 0.5f * motor.unitsPerBlock);
			}
		}
		return true;
	}

	public bool OnSnowGolemHeadPlaced(MinecraftPlacedBlock head)
	{
		if (buildingSnowGolem || buildingGolem || !active || head == null || (head.blockId != "minecraft:carved_pumpkin" && head.blockId != "minecraft:jack_o_lantern"))
		{
			return false;
		}
		if (actors.Count((Actor a) => a.health != null && !a.health.IsDead) >= 256)
		{
			return false;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int[] array = new Vector3Int[6]
		{
			Vector3Int.up,
			Vector3Int.down,
			Vector3Int.right,
			Vector3Int.left,
			Vector3Int.forward,
			Vector3Int.back
		};
		foreach (Vector3Int vector3Int in array)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(head.cell - vector3Int);
			MinecraftPlacedBlock minecraftPlacedBlock2 = component.BlockAt(head.cell - vector3Int * 2);
			if (minecraftPlacedBlock == null || minecraftPlacedBlock2 == null || minecraftPlacedBlock.blockId != "minecraft:snow_block" || minecraftPlacedBlock2.blockId != "minecraft:snow_block")
			{
				continue;
			}
			buildingSnowGolem = true;
			MinecraftPlacedBlock[] array2 = new MinecraftPlacedBlock[3] { head, minecraftPlacedBlock, minecraftPlacedBlock2 };
			Vector3Int[] array3 = array2.Select((MinecraftPlacedBlock b) => b.cell).ToArray();
			string[] array4 = array2.Select((MinecraftPlacedBlock b) => b.blockId).ToArray();
			Dictionary<string, string>[] array5 = array2.Select((MinecraftPlacedBlock b) => new Dictionary<string, string>(b.state)).ToArray();
			List<int> list = new List<int>();
			GameObject gameObject = null;
			try
			{
				gameObject = Summon("minecraft:snow_golem", MinecraftBlockWorld.CellOrigin(minecraftPlacedBlock2.cell) + new Vector3(0.5f, 0.05f, 0.5f) * motor.unitsPerBlock, initialize: false);
				if (gameObject == null)
				{
					throw new InvalidOperationException("Snow golem could not be created");
				}
				for (int j = 0; j < array2.Length; j++)
				{
					if (!component.RemoveForPriming(array2[j], dropContents: false))
					{
						throw new InvalidOperationException("Snow golem pattern changed during construction");
					}
					list.Add(j);
				}
				MinecraftPlacedBlock[] array6 = array2;
				foreach (MinecraftPlacedBlock minecraftPlacedBlock3 in array6)
				{
					GetComponent<MinecraftTerrainParticles>()?.Emit(new MinecraftBlockWorld.Target
					{
						itemId = minecraftPlacedBlock3.blockId,
						placed = minecraftPlacedBlock3,
						bounds = new Bounds(MinecraftBlockWorld.CellOrigin(minecraftPlacedBlock3.cell) + Vector3.one * motor.unitsPerBlock / 2f, Vector3.one * motor.unitsPerBlock)
					}, broken: true);
					MinecraftAudio.PlayBlock(minecraftPlacedBlock3.blockId, "break", minecraftPlacedBlock3.transform.position);
				}
			}
			catch (Exception ex)
			{
				if (gameObject != null)
				{
					Remove(gameObject.GetComponent<MinecraftNpcHealth>());
				}
				foreach (int item in list)
				{
					component.PlaceFromFalling(array3[item], array4[item], array5[item]);
				}
				Debug.LogError("Snow golem construction restored: " + ex);
			}
			finally
			{
				buildingSnowGolem = false;
			}
			return true;
		}
		return false;
	}

	private void TickDragonCrystals(Actor a)
	{
		if (a.nearestCrystal != null)
		{
			if (a.nearestCrystal.removed)
			{
				a.nearestCrystal = null;
			}
			else if (a.age % 10 == 0)
			{
				a.health.Heal(1f);
			}
		}
		if (UnityEngine.Random.Range(0, 10) == 0)
		{
			float unitsPerBlock = motor.unitsPerBlock;
			Bounds search = new Bounds(a.health.FeetPosition + Vector3.up * 4f * unitsPerBlock, new Vector3(16f, 8f, 16f) * unitsPerBlock);
			search.Expand(64f * unitsPerBlock);
			a.nearestCrystal = GetComponent<MinecraftEndCrystals>()?.Nearest(a.health.FeetPosition, search);
		}
	}

	private void RenderDragonCrystal(Actor a, float partial)
	{
		if (a.definition.id != "minecraft:ender_dragon")
		{
			return;
		}
		if (a.health.IsDead || a.nearestCrystal == null || a.nearestCrystal.removed)
		{
			a.crystalBeam?.SetActive(value: false);
			return;
		}
		if (a.crystalBeam == null)
		{
			a.crystalBeam = new MinecraftCrystalBeam(a.health.transform);
		}
		float unitsPerBlock = motor.unitsPerBlock;
		MinecraftEndCrystals.Crystal nearestCrystal = a.nearestCrystal;
		Vector3 from = a.health.transform.position + Vector3.up * 2f * unitsPerBlock;
		Vector3 to = nearestCrystal.Position + Vector3.up * (2f + MinecraftEndCrystals.Bob((float)nearestCrystal.time + partial)) * unitsPerBlock;
		a.crystalBeam.Present(from, to, (float)(a.age - 1) + partial, unitsPerBlock);
	}

	public void EndCrystalDestroyed(MinecraftEndCrystals.Crystal crystal, MinecraftNpcHealth attacker, bool player)
	{
		foreach (Actor actor in actors)
		{
			if (actor.definition.id != "minecraft:ender_dragon" || actor.health == null || !actor.health.IsAvailable)
			{
				continue;
			}
			if (actor.nearestCrystal == crystal)
			{
				actor.dragonCrystalDamage = true;
				try
				{
					actor.health.DamageByType(10f, crystal.Position, "minecraft:explosion", player, attacker);
				}
				finally
				{
					actor.dragonCrystalDamage = false;
					actor.nearestCrystal = null;
				}
				actor.crystalBeam?.SetActive(value: false);
			}
			if (actor.DragonPhase == 0 && BossPlayerAvailable && (base.transform.position - crystal.Position).sqrMagnitude < 4096f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				SetDragonPhase(actor, 1);
				actor.dragonDestination = base.transform.position + Vector3.up * 8f * motor.unitsPerBlock;
			}
		}
	}

	public GameObject SpawnPearlEndermite(Vector3 originalPlayerFeet, Quaternion originalPlayerRotation)
	{
		if (!active || stats.difficulty == MinecraftPlayerStats.Difficulty.Peaceful || !MinecraftCommandRules.GetBool("spawn_mobs"))
		{
			return null;
		}
		try
		{
			GameObject gameObject = Summon("minecraft:endermite", originalPlayerFeet, initialize: false);
			gameObject.transform.rotation = originalPlayerRotation;
			Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
			actor.health.arthropod = true;
			ResetInterpolation(actor);
			return gameObject;
		}
		catch (MinecraftCommandException)
		{
			return null;
		}
	}

	private bool TickEndermite(Actor a)
	{
		if (a.definition.id != "minecraft:endermite")
		{
			return false;
		}
		a.health.arthropod = true;
		if (!a.EndermitePersistent && !a.health.PersistenceRequired && ++a.endermiteLife >= 2400)
		{
			Remove(a.health);
			return true;
		}
		Bounds bodyBounds = a.health.BodyBounds;
		float unitsPerBlock = motor.unitsPerBlock;
		for (int i = 0; i < 2; i++)
		{
			Vector3 position = new Vector3(bodyBounds.center.x + (UnityEngine.Random.value - 0.5f) * bodyBounds.size.x, bodyBounds.min.y + UnityEngine.Random.value * bodyBounds.size.y, bodyBounds.center.z + (UnityEngine.Random.value - 0.5f) * bodyBounds.size.z);
			MinecraftVisualEffects.SourceParticle("portal", position, new Vector3((UnityEngine.Random.value - 0.5f) * 2f, 0f - UnityEngine.Random.value, (UnityEngine.Random.value - 0.5f) * 2f) * unitsPerBlock);
		}
		return false;
	}

	public static bool IsFertileMount(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:strider";
		case "minecraft:horse":
		case "minecraft:donkey":
		case "minecraft:camel":
			return true;
		}
	}

	private static bool UndeadHorse(string id)
	{
		if (!(id == "minecraft:skeleton_horse"))
		{
			return id == "minecraft:zombie_horse";
		}
		return true;
	}

	private void InitializeRideable(Actor a, bool initialize)
	{
		if (!IsRideableAnimal(a.definition.id))
		{
			return;
		}
		a.mountStorage = (from _ in Enumerable.Range(0, 15)
			select new MinecraftItemStack()).ToArray();
		a.mountSpeed = a.definition.speed;
		a.mountJumpStrength = 0.7f;
		string id = a.definition.id;
		if (IsEquine(id))
		{
			float num = 15 + UnityEngine.Random.Range(0, 8) + UnityEngine.Random.Range(0, 9);
			a.mountJumpStrength = 0.4f + (UnityEngine.Random.value + UnityEngine.Random.value + UnityEngine.Random.value) * 0.2f;
			if (id == "minecraft:horse")
			{
				a.mountSpeed = (0.45f + (UnityEngine.Random.value + UnityEngine.Random.value + UnityEngine.Random.value) * 0.3f) * 0.25f;
				if (initialize)
				{
					a.mountVariant = UnityEngine.Random.Range(0, 7);
					a.horseMarkings = UnityEngine.Random.Range(0, 5);
				}
			}
			if (IsChestedAnimal(id))
			{
				a.mountSpeed = 0.175f;
				a.mountJumpStrength = 0.5f;
			}
			if (id == "minecraft:skeleton_horse")
			{
				num = 15f;
				a.mountSpeed = 0.2f;
			}
			if (id == "minecraft:zombie_horse")
			{
				num = 25f;
				a.mountSpeed = (9f + UnityEngine.Random.value + UnityEngine.Random.value + UnityEngine.Random.value) / 42.16f;
				a.mountJumpStrength = 0.5f + (UnityEngine.Random.value + UnityEngine.Random.value + UnityEngine.Random.value) / 15f;
			}
			a.health.SetMaxHealth(num);
			a.health.Heal(num);
		}
		if (IsCamel(id))
		{
			a.mountTamed = true;
			a.mountJumpStrength = 0.42f;
			a.camelLastPoseTick = -53L;
			a.camelPoseDelay = 400;
			a.camelIdleUntil = UnityEngine.Random.Range(80, 120);
		}
		if (id == "minecraft:strider")
		{
			a.mountTamed = true;
		}
	}

	public static bool MountFood(string mob, string item)
	{
		if (item == null)
		{
			return false;
		}
		switch (mob)
		{
		case "minecraft:camel":
			return item == "minecraft:cactus";
		case "minecraft:camel_husk":
			return item == "minecraft:rabbit_foot";
		case "minecraft:strider":
			return item == "minecraft:warped_fungus";
		case "minecraft:zombie_horse":
			return item == "minecraft:red_mushroom";
		case "minecraft:skeleton_horse":
			return false;
		default:
			if (IsEquine(mob))
			{
				switch (item)
				{
				default:
					return item == "minecraft:enchanted_golden_apple";
				case "minecraft:wheat":
				case "minecraft:sugar":
				case "minecraft:hay_block":
				case "minecraft:apple":
				case "minecraft:carrot":
				case "minecraft:golden_carrot":
				case "minecraft:golden_apple":
					return true;
				}
			}
			return false;
		}
	}

	private static bool MountTemptFood(string mob, string item)
	{
		if (IsCamel(mob) || mob == "minecraft:strider" || mob == "minecraft:zombie_horse")
		{
			if (!MountFood(mob, item))
			{
				if (mob == "minecraft:strider")
				{
					return item == "minecraft:warped_fungus_on_a_stick";
				}
				return false;
			}
			return true;
		}
		if (IsEquine(mob) && !UndeadHorse(mob))
		{
			if (!(item == "minecraft:golden_carrot") && !(item == "minecraft:golden_apple"))
			{
				return item == "minecraft:enchanted_golden_apple";
			}
			return true;
		}
		return false;
	}

	private bool TryUseEquine(Actor a, int slot)
	{
		if (!IsEquine(a.definition.id) && !IsCamel(a.definition.id) && a.definition.id != "minecraft:strider")
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2.IsEmpty || !MountFood(a.definition.id, slot2.id))
		{
			return false;
		}
		if (a.definition.id == "minecraft:strider")
		{
			bool flag = false;
			if (a.growingAge < 0)
			{
				FeedBabyAge(a, (int)((float)(-a.growingAge / 20) * 0.1f));
				flag = true;
			}
			else if (a.growingAge == 0 && a.animalLoveTicks <= 0)
			{
				BeginAnimalLove(a);
				flag = true;
			}
			if (flag)
			{
				ConsumeCompanionFood(slot);
				Sound(a, "eat");
			}
			return true;
		}
		float amount = 0f;
		int num = 0;
		int num2 = 0;
		bool flag2 = false;
		if (IsCamel(a.definition.id))
		{
			amount = 2f;
			num = 10;
			flag2 = a.definition.id == "minecraft:camel";
		}
		else
		{
			switch (slot2.id)
			{
			case "minecraft:wheat":
				amount = 2f;
				num = 20;
				num2 = 3;
				break;
			case "minecraft:sugar":
				amount = 1f;
				num = 30;
				num2 = 3;
				break;
			case "minecraft:hay_block":
				amount = 20f;
				num = 180;
				break;
			case "minecraft:apple":
			case "minecraft:carrot":
				amount = 3f;
				num = 60;
				num2 = 3;
				break;
			case "minecraft:red_mushroom":
				amount = 3f;
				num2 = 3;
				break;
			case "minecraft:golden_carrot":
				amount = 4f;
				num = 60;
				num2 = 5;
				flag2 = true;
				break;
			case "minecraft:golden_apple":
			case "minecraft:enchanted_golden_apple":
				amount = 10f;
				num = 240;
				num2 = 10;
				flag2 = true;
				break;
			}
		}
		bool flag3 = false;
		if (a.health.Health < a.health.MaxHealth)
		{
			a.health.Heal(amount);
			flag3 = true;
		}
		if (a.IsBaby && !UndeadHorse(a.definition.id) && num > 0)
		{
			FeedBabyAge(a, num);
			flag3 = true;
		}
		if (flag2 && a.mountTamed && a.growingAge == 0 && a.animalLoveTicks <= 0 && IsFertileMount(a.definition.id))
		{
			BeginAnimalLove(a);
			flag3 = true;
		}
		if (num2 > 0 && (flag3 || !a.mountTamed) && a.mountTemper < 100)
		{
			a.mountTemper = Math.Min(100, a.mountTemper + num2);
			flag3 = true;
		}
		if (flag3)
		{
			a.mountMouthTicks = 30;
			ConsumeCompanionFood(slot);
			Sound(a, "eat");
		}
		else if (!a.mountTamed)
		{
			MountAngry(a);
		}
		return true;
	}

	private void MountAngry(Actor a)
	{
		if (!IsCamel(a.definition.id))
		{
			a.mountRearTicks = 20;
		}
		Sound(a, "angry");
	}

	private void MountAnimationTick(Actor a)
	{
		a.mountEatOld = a.mountEat;
		a.mountRearOld = a.mountRear;
		a.mountMouthOld = a.mountMouth;
		a.mountEat = Mathf.Clamp01(a.mountEat + ((a.mountGrassTicks > 0) ? ((1f - a.mountEat) * 0.4f + 0.05f) : ((0f - a.mountEat) * 0.4f - 0.05f)));
		a.mountRear = Mathf.Clamp01(a.mountRear + ((a.mountRearTicks > 0) ? ((1f - a.mountRear) * 0.4f + 0.05f) : ((0.8f * a.mountRear * a.mountRear * a.mountRear - a.mountRear) * 0.6f - 0.05f)));
		a.mountMouth = Mathf.Clamp01(a.mountMouth + ((a.mountMouthTicks > 0) ? ((1f - a.mountMouth) * 0.7f + 0.05f) : ((0f - a.mountMouth) * 0.7f - 0.05f)));
		if (a.mountRearTicks > 0)
		{
			a.mountRearTicks--;
			a.mountEat = (a.mountEatOld = 0f);
		}
		if (a.mountMouthTicks > 0)
		{
			a.mountMouthTicks--;
		}
		if (a.mountGrassTicks > 0)
		{
			a.mountGrassTicks--;
		}
		if (a.camelDashTicks > 0 && --a.camelDashTicks == 0)
		{
			Sound(a, "dash_ready");
		}
	}

	private void TickAnimalJump(Actor a, Vector3 localInput)
	{
		bool jump = animalRiderInput.jump;
		if (a.camelDashTicks > 0)
		{
			a.mountJumpScale = 0f;
			a.mountLastJump = jump;
			return;
		}
		if (a.mountJumpTicks < 0 && ++a.mountJumpTicks == 0)
		{
			a.mountJumpScale = 0f;
		}
		if (a.mountLastJump && !jump)
		{
			int num = Mathf.FloorToInt(a.mountJumpScale * 100f);
			float num2 = ((num >= 90) ? 1f : (0.4f + 0.4f * (float)num / 90f));
			a.mountJumpTicks = -10;
			if (a.grounded && (!IsCamel(a.definition.id) || !CamelRefusesMovement(a)))
			{
				Vector3 forward = a.health.transform.forward;
				int num3 = a.health.Amplifier("jump_boost");
				float num4 = a.mountJumpStrength + ((num3 >= 0) ? (0.1f * (float)(num3 + 1)) : 0f);
				if (IsCamel(a.definition.id))
				{
					a.vx += forward.x * 22.2222f * num2 * a.mountSpeed;
					a.vz += forward.z * 22.2222f * num2 * a.mountSpeed;
					a.vertical += 1.4285f * num2 * num4;
					a.camelDashTicks = 55;
					Sound(a, "dash");
				}
				else
				{
					a.vertical = a.mountJumpStrength * num2 + ((num3 >= 0) ? (0.1f * (float)(num3 + 1)) : 0f);
					if (localInput.z > 0f)
					{
						a.vx += forward.x * 0.4f * num2;
						a.vz += forward.z * 0.4f * num2;
					}
					MinecraftAudio.PlayAt("entity.horse.jump", a.health.FeetPosition, 0.4f);
				}
				a.grounded = false;
				a.mountRearTicks = 0;
			}
		}
		else if (!a.mountLastJump && jump)
		{
			a.mountJumpTicks = 0;
			a.mountJumpScale = 0f;
		}
		else if (a.mountLastJump)
		{
			a.mountJumpTicks++;
			a.mountJumpScale = ((a.mountJumpTicks < 10) ? ((float)a.mountJumpTicks * 0.1f) : (0.8f + 2f / (float)(a.mountJumpTicks - 9) * 0.1f));
		}
		a.mountLastJump = jump;
	}

	private bool TickRideable(Actor a)
	{
		string id = a.definition.id;
		if (!IsEquine(id) && !IsCamel(id) && id != "minecraft:strider")
		{
			return false;
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return true;
		}
		if (id == "minecraft:strider")
		{
			TickStrider(a);
			return true;
		}
		Vector3 feetPosition = a.health.FeetPosition;
		MountAnimationTick(a);
		if (UnityEngine.Random.Range(0, 900) == 0)
		{
			a.health.Heal(1f);
		}
		if (IsCamel(id))
		{
			TickCamelPose(a);
		}
		Vector3 desired = Vector3.zero;
		float num = 0.7f;
		if (AnimalPlayerControls(a) && a.mountTamed)
		{
			SetGoal(a, "ridden");
			a.health.transform.rotation = Quaternion.Euler(0f, animalRiderInput.yaw, 0f);
			Vector3 vector = new Vector3((animalRiderInput.right ? 1 : 0) - (animalRiderInput.left ? 1 : 0), 0f, (animalRiderInput.forward ? 1 : 0) - (animalRiderInput.backward ? 1 : 0));
			vector.x *= 0.5f;
			if (vector.z <= 0f)
			{
				vector.z *= 0.25f;
			}
			if (IsCamel(id) && a.camelSitting && animalRiderInput.forward && a.age - a.camelLastPoseTick >= 40)
			{
				SetCamelPose(a, sitting: false);
			}
			if (IsCamel(id) && CamelRefusesMovement(a))
			{
				vector = Vector3.zero;
			}
			TickAnimalJump(a, vector);
			desired = a.health.transform.rotation * Vector3.ClampMagnitude(vector, 1f);
			Move(a, desired, a.mountSpeed + ((IsCamel(id) && animalRiderInput.sprint && a.camelDashTicks == 0) ? 0.1f : 0f), strafing: true);
		}
		else
		{
			if (a.mountRidden && !a.mountTamed)
			{
				SetGoal(a, "tame_buck");
				num = 1.2f;
				if ((a.wander - a.health.FeetPosition).sqrMagnitude < motor.unitsPerBlock * motor.unitsPerBlock || a.age % 100 == 0)
				{
					a.wander = RandomDestination(a, 5);
				}
				desired = Direction(a, a.wander);
				if (a.age % 2 == 0 && UnityEngine.Random.Range(0, 25) == 0)
				{
					bool flag = a.animalPassengers.Count > 0 && a.animalPassengers[0].player;
					if (flag && UnityEngine.Random.Range(0, 100) < a.mountTemper)
					{
						a.mountTamed = true;
						TamingParticles(a, success: true);
					}
					else
					{
						if (flag)
						{
							a.mountTemper = Math.Min(100, a.mountTemper + 5);
						}
						RemoveAnimalPassengers(a);
						MountAngry(a);
						TamingParticles(a, success: false);
					}
				}
			}
			else if (!UndeadHorse(id) && (a.health.IsBurning || a.health.LastDamageAge < 40))
			{
				SetGoal(a, "panic");
				a.panicking = true;
				desired = MountWander(a, 5, panic: true);
				num = (IsCamel(id) ? 4f : 1.2f);
				if (IsCamel(id) && a.camelSitting)
				{
					SetCamelPose(a, sitting: false, instant: true);
				}
			}
			else if (AnimalBreedGoal(a, out desired))
			{
				a.panicking = false;
				num = 1f;
			}
			else
			{
				a.panicking = false;
				float num2 = (base.transform.position - a.health.FeetPosition).magnitude / motor.unitsPerBlock;
				if (a.tempting = num2 < 10f && (MountTemptFood(id, inventory.Held.id) || MountTemptFood(id, inventory.Offhand.id)))
				{
					SetGoal(a, "tempt");
					desired = ((num2 < 2.5f) ? Vector3.zero : Direction(a, base.transform.position));
					num = (IsCamel(id) ? 2.5f : 1.25f);
				}
				else if (a.IsBaby && FollowParent(a, out desired))
				{
					num = (IsCamel(id) ? 2.5f : 1f);
				}
				else
				{
					desired = MountWander(a, 6);
					num = (IsCamel(id) ? 2f : 0.7f);
				}
				if (!a.mountRidden && !UndeadHorse(id) && !IsCamel(id) && a.mountGrassTicks == 0 && UnityEngine.Random.Range(0, 300) == 0)
				{
					Vector3Int cell = MinecraftBlockWorld.WorldCell(a.health.FeetPosition - Vector3.up * 0.1f * motor.unitsPerBlock);
					if (GetComponent<MinecraftBlockWorld>().BlockAt(cell)?.blockId == "minecraft:grass_block")
					{
						a.mountGrassTicks = 50;
					}
				}
			}
			if (a.mountGrassTicks > 0 || (IsCamel(id) && CamelRefusesMovement(a)))
			{
				desired = Vector3.zero;
			}
			Move(a, desired, a.mountSpeed * num);
			if (desired.sqrMagnitude > 0.001f)
			{
				a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(desired), 30f);
			}
		}
		RideableStep(a, a.health.FeetPosition - feetPosition);
		a.body.rotation = Quaternion.identity;
		if (UnityEngine.Random.Range(0, 1000) < a.mountAmbientTicks++)
		{
			a.mountAmbientTicks = -400;
			Sound(a, "ambient");
		}
		return true;
	}

	private Vector3 MountWander(Actor a, int radius, bool panic = false)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		if ((a.wander - a.health.FeetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock * 0.25f && (panic || (a.age % 2 == 0 && UnityEngine.Random.Range(0, 60) == 0)))
		{
			a.wander = RandomDestination(a, radius);
		}
		if ((a.wander - a.health.FeetPosition).sqrMagnitude > unitsPerBlock * unitsPerBlock * 0.25f)
		{
			SetGoal(a, panic ? "panic" : "wander");
			return Direction(a, a.wander);
		}
		SetGoal(a, panic ? "panic" : "idle");
		return Vector3.zero;
	}

	private bool FollowParent(Actor a, out Vector3 desired)
	{
		desired = Vector3.zero;
		if (!a.IsBaby)
		{
			return false;
		}
		if (a.parent == null || a.parent.health == null || !a.parent.health.IsAvailable || a.parent.IsBaby || a.age % 100 == 0)
		{
			a.parent = (from p in actors
				where p != a && p.definition.id == a.definition.id && !p.IsBaby && p.health != null && p.health.IsAvailable
				orderby (p.health.FeetPosition - a.health.FeetPosition).sqrMagnitude
				select p).FirstOrDefault();
		}
		if (a.parent == null)
		{
			return false;
		}
		float num = Vector3.Distance(a.health.FeetPosition, a.parent.health.FeetPosition) / motor.unitsPerBlock;
		if (num < 3f || num > 16f)
		{
			return false;
		}
		SetGoal(a, "follow_parent");
		desired = Direction(a, a.parent.health.FeetPosition);
		return true;
	}

	private bool CamelRefusesMovement(Actor a)
	{
		if (!a.camelSitting)
		{
			return a.age - a.camelLastPoseTick < 52;
		}
		return true;
	}

	private void SetCamelPose(Actor a, bool sitting, bool instant = false)
	{
		if (a.camelSitting == sitting && !instant)
		{
			return;
		}
		if (!sitting && !instant)
		{
			Vector3 center = a.health.FeetPosition + Vector3.up * (a.IsBaby ? 1.4f : 2.375f) * motor.unitsPerBlock / 2f;
			if (!SafeCamelVolume(a, center, a.IsBaby ? 1.4f : 2.375f))
			{
				return;
			}
		}
		a.camelSitting = sitting;
		a.camelLastPoseTick = a.age - (instant ? 53 : 0);
		a.camelPoseDelay = 400;
		RefreshCamelDimensions(a);
		Sound(a, sitting ? "sit" : "stand");
	}

	private bool SafeCamelVolume(Actor a, Vector3 center, float height)
	{
		DBox dBox = new DBox(motor.ToBlocks(center - new Vector3(a.definition.width, height, a.definition.width) * motor.unitsPerBlock / 2f), motor.ToBlocks(center + new Vector3(a.definition.width, height, a.definition.width) * motor.unitsPerBlock / 2f)).Deflate(0.001);
		shapes.Clear();
		motor.World.GetShapes(dBox, shapes);
		foreach (DBox shape in shapes)
		{
			if (shape.Intersects(dBox))
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshCamelDimensions(Actor a)
	{
		BoxCollider component = a.body.GetComponent<BoxCollider>();
		float num = ((!a.camelSitting) ? (a.IsBaby ? 1.4f : 2.375f) : (a.IsBaby ? 0.425f : 0.945f));
		float num2 = (a.IsBaby ? 0.95f : 1.7f);
		component.size = new Vector3(num2, num, num2) * motor.unitsPerBlock;
		component.center = Vector3.up * num * motor.unitsPerBlock / 2f;
		a.health.RefreshBodyDimensions();
		a.motionReady = false;
	}

	private void TickCamelPose(Actor a)
	{
		MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
		if (a.camelSitting && (mobFluid.kind != null || a.health.LastDamageAge < 2 || (MinecraftLeads.IsLeashed(a.health) && MinecraftLeads.HolderPosition(a.health).HasValue && Vector3.Distance(a.health.FeetPosition, MinecraftLeads.HolderPosition(a.health).Value) > 6f * motor.unitsPerBlock)))
		{
			SetCamelPose(a, sitting: false, instant: true);
		}
		if (--a.camelIdleUntil <= 0)
		{
			a.camelIdleStart = a.age;
			a.camelIdleUntil = UnityEngine.Random.Range(80, 120);
		}
		if (--a.camelPoseDelay <= 0 && !MinecraftLeads.IsLeashed(a.health) && !a.mountRidden && !a.tempting && !a.panicking && a.animalLoveTicks <= 0 && a.grounded && a.age % 60 == 0 && UnityEngine.Random.Range(0, 4) == 0)
		{
			SetCamelPose(a, !a.camelSitting);
		}
	}

	private float CamelSeatHeight(Actor a, bool front, float alpha)
	{
		float num = (a.camelSitting ? 0.945f : 2.375f) - 0.375f;
		float num2 = 1.43f;
		float num3 = num2 - 0.2f;
		float num4 = 0.2f;
		float num5 = (float)(a.age - a.camelLastPoseTick) + alpha;
		int num6 = (a.camelSitting ? 40 : 52);
		if (num5 < (float)num6)
		{
			int num7 = (a.camelSitting ? 28 : (front ? 24 : 32));
			float num8 = ((!a.camelSitting) ? (front ? 0.6f : 0.35f) : (front ? 0.5f : 0.1f));
			float num9 = num2 - num8 * num3;
			bool flag = num5 < (float)num7;
			float t = Mathf.Clamp01(flag ? (num5 / (float)num7) : ((num5 - (float)num7) / (float)(num6 - num7)));
			num += (a.camelSitting ? Mathf.Lerp(flag ? num2 : num9, flag ? num9 : num4, t) : Mathf.Lerp(flag ? (num4 - num2) : (num4 - num9), flag ? (num4 - num9) : 0f, t));
		}
		else if (a.camelSitting)
		{
			num += num4;
		}
		return num;
	}

	private bool MountCanMate(Actor a, Actor b)
	{
		if (a.definition.id == "minecraft:nautilus")
		{
			if (b.definition.id == a.definition.id && a.mountTamed)
			{
				return b.mountTamed;
			}
			return false;
		}
		if (!IsFertileMount(a.definition.id) || !IsFertileMount(b.definition.id))
		{
			return false;
		}
		if ((a.definition.id == b.definition.id || (IsEquine(a.definition.id) && IsEquine(b.definition.id))) && a.mountTamed && b.mountTamed && !a.mountRidden && !b.mountRidden && !a.health.IsMounted && !b.health.IsMounted && a.health.Health >= a.health.MaxHealth)
		{
			return b.health.Health >= b.health.MaxHealth;
		}
		return false;
	}

	private static float HorseInherited(float a, float b, float min, float max)
	{
		a = Mathf.Clamp(a, min, max);
		b = Mathf.Clamp(b, min, max);
		float num = 0.15f * (max - min);
		float num2 = Mathf.Abs(a - b) + 2f * num;
		float num3 = (a + b) / 2f + num2 * ((UnityEngine.Random.value + UnityEngine.Random.value + UnityEngine.Random.value) / 3f - 0.5f);
		if (!(num3 < min))
		{
			if (!(num3 > max))
			{
				return num3;
			}
			return max - (num3 - max);
		}
		return min + (min - num3);
	}

	private void OnMountOffspring(Actor a, Actor b, Actor child)
	{
		if (IsEquine(child.definition.id))
		{
			child.health.SetMaxHealth(HorseInherited(a.health.MaxHealth, b.health.MaxHealth, 15f, 30f));
			child.health.Heal(100f);
			child.mountJumpStrength = HorseInherited(a.mountJumpStrength, b.mountJumpStrength, 0.4f, 1f);
			child.mountSpeed = HorseInherited(a.mountSpeed, b.mountSpeed, 0.1125f, 0.3375f);
			int num = UnityEngine.Random.Range(0, 9);
			int num2 = UnityEngine.Random.Range(0, 5);
			child.mountVariant = ((num < 4) ? a.mountVariant : ((num < 8) ? b.mountVariant : UnityEngine.Random.Range(0, 7)));
			child.horseMarkings = ((num2 < 2) ? a.horseMarkings : ((num2 < 4) ? b.horseMarkings : UnityEngine.Random.Range(0, 5)));
		}
	}

	private bool DropRideableLoot(Actor a)
	{
		string id = a.definition.id;
		if (!IsEquine(id) && !IsCamel(id) && id != "minecraft:strider")
		{
			return false;
		}
		if (a.IsBaby)
		{
			return true;
		}
		int num = ((combat != null) ? Math.Max(0, inventory.Held.GetEnchantment("looting")) : 0);
		switch (id)
		{
		case "minecraft:skeleton_horse":
			Drop(a, "bone", UnityEngine.Random.Range(0, 3) + UnityEngine.Random.Range(0, num + 1));
			break;
		case "minecraft:zombie_horse":
		case "minecraft:camel_husk":
			Drop(a, "rotten_flesh", UnityEngine.Random.Range(2, 4) + UnityEngine.Random.Range(0, num + 1));
			break;
		case "minecraft:strider":
			Drop(a, "string", UnityEngine.Random.Range(2, 6) + UnityEngine.Random.Range(0, num + 1));
			break;
		default:
			if (IsEquine(id))
			{
				Drop(a, "leather", UnityEngine.Random.Range(0, 3) + UnityEngine.Random.Range(0, num + 1));
			}
			break;
		}
		return true;
	}

	private bool PlayRideableVoice(Actor a, string action)
	{
		string id = a.definition.id;
		if (!IsEquine(id) && !IsCamel(id) && id != "minecraft:strider")
		{
			return false;
		}
		string text = id.Substring(10);
		if (text == "horse" && a.IsBaby)
		{
			text = "baby_horse";
		}
		if (id == "minecraft:skeleton_horse" && action == "ambient" && SampleMobFluid(a.health.BodyBounds).depth > (double)SimpleMobEyeHeight(a))
		{
			action = "ambient_water";
		}
		float pitch = (a.IsBaby ? 1.5f : 1f) + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f;
		MinecraftAudio.PlayAt("entity." + text + "." + action, a.health.FeetPosition, IsEquine(id) ? 0.8f : 1f, pitch);
		return true;
	}

	private void RideableStep(Actor a, Vector3 movement)
	{
		if (!a.grounded && a.FluidKind == null)
		{
			return;
		}
		float num = ((a.definition.id == "minecraft:strider") ? 0.6f : 1f);
		a.stepDistance += new Vector2(movement.x, movement.z).magnitude / motor.unitsPerBlock * 0.6f;
		if (a.stepDistance < num)
		{
			return;
		}
		a.stepDistance %= num;
		string id = a.definition.id;
		float volume = 0.15f;
		MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(a.health.FeetPosition - Vector3.up * 0.2f * motor.unitsPerBlock));
		string eventId;
		if (IsCamel(id))
		{
			eventId = "entity." + id.Substring(10) + ((minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "camel_sand_step_sound_blocks")) ? ".step_sand" : ".step");
			volume = ((id == "minecraft:camel_husk") ? 0.4f : 1f);
		}
		else if (id == "minecraft:strider")
		{
			eventId = "entity.strider." + ((a.FluidKind == "lava") ? "step_lava" : "step");
			volume = 1f;
		}
		else if (a.FluidKind == "water" && id == "minecraft:skeleton_horse")
		{
			eventId = "entity.skeleton_horse." + ((a.mountRidden && ++a.mountGallop > 5 && a.mountGallop % 3 == 0) ? "gallop_water" : "step_water");
		}
		else
		{
			if (a.FluidKind != null)
			{
				return;
			}
			if (a.mountRidden && !IsChestedAnimal(id))
			{
				a.mountGallop++;
				if (a.mountGallop > 5 && a.mountGallop % 3 != 0)
				{
					return;
				}
				eventId = ((a.mountGallop > 5) ? "entity.horse.gallop" : "entity.horse.step_wood");
				if (id == "minecraft:horse" && a.mountGallop > 5 && UnityEngine.Random.Range(0, 10) == 0)
				{
					MinecraftAudio.PlayAt("entity.horse.breathe", a.health.FeetPosition, 0.6f);
				}
			}
			else
			{
				eventId = (((minecraftPlacedBlock == null) ? "block.stone.step" : MinecraftAudio.BlockEvent(minecraftPlacedBlock.blockId, "step")).Contains("wood") ? "entity.horse.step_wood" : (a.IsBaby ? "entity.baby_horse.step" : "entity.horse.step"));
			}
		}
		MinecraftAudio.PlayAt(eventId, a.health.FeetPosition, volume);
		MinecraftSculk.Emit(1, a.health.FeetPosition, player: false, sneaking: false, a.health);
	}

	private void TickGhast(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = base.transform.position - feetPosition;
		float num = vector.sqrMagnitude / (unitsPerBlock * unitsPerBlock);
		int num2;
		int num3;
		if (!manager.isCreative && !manager.isSpectator && !stats.IsDead)
		{
			num2 = ((num <= 10000f) ? 1 : 0);
			if (num2 != 0)
			{
				num3 = (GhastSees(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock) ? 1 : 0);
				goto IL_00a3;
			}
		}
		else
		{
			num2 = 0;
		}
		num3 = 0;
		goto IL_00a3;
		IL_00a3:
		bool flag = (byte)num3 != 0;
		bool flag2 = a.age == 1 || a.age % 2 == 0;
		bool hasPlayerTarget = a.HasPlayerTarget;
		if (num2 == 0)
		{
			a.HasPlayerTarget = false;
			a.unseenTicks = 0;
		}
		else if (flag2)
		{
			if (a.HasPlayerTarget)
			{
				if (flag)
				{
					a.unseenTicks = 0;
				}
				else if (++a.unseenTicks > 30)
				{
					a.HasPlayerTarget = false;
				}
			}
			else if (Mathf.Abs(vector.y) <= 4f * unitsPerBlock && UnityEngine.Random.Range(0, 5) == 0 && flag)
			{
				a.HasPlayerTarget = true;
				a.unseenTicks = 0;
			}
		}
		if (!a.HasPlayerTarget || !hasPlayerTarget)
		{
			a.ghastChargeTime = 0;
		}
		Vector3 forward = ((a.HasPlayerTarget && num < 4096f) ? vector : a.specialVelocity);
		forward.y = 0f;
		if ((double)forward.sqrMagnitude > 1E-10)
		{
			a.health.transform.rotation = Quaternion.LookRotation(forward);
		}
		a.headYaw = 0f;
		a.body.rotation = Quaternion.identity;
		if (a.HasPlayerTarget)
		{
			a.Goal = "ghast_fireball";
			if (num < 4096f && flag)
			{
				a.ghastChargeTime++;
				if (a.ghastChargeTime == 10)
				{
					GhastSound(a, "warn", 10f);
				}
				if (a.ghastChargeTime == 20)
				{
					Vector3 forward2 = a.health.transform.forward;
					Vector3 vector2 = feetPosition + (forward2 * 4f + Vector3.up * (a.Height * 0.5f + 0.5f)) * unitsPerBlock;
					Vector3 center = PlayerBounds().center;
					MinecraftLargeFireball minecraftLargeFireball = SpawnFireball(vector2, (center - vector2).normalized, a.health);
					Vector3 bodyMouth = feetPosition + Vector3.up * (a.Height * 0.5f + 0.5f) * unitsPerBlock;
					minecraftLargeFireball.CheckLaunchPath(bodyMouth, vector2);
					GhastSound(a, "shoot", 10f);
					a.ghastChargeTime = -40;
				}
			}
			else if (a.ghastChargeTime > 0)
			{
				a.ghastChargeTime--;
			}
		}
		else
		{
			a.Goal = "ghast_float";
		}
		Vector3 vector3 = a.ghastDestination - feetPosition;
		if (!a.ghastHasDestination || vector3.sqrMagnitude < unitsPerBlock * unitsPerBlock || vector3.sqrMagnitude > 3600f * unitsPerBlock * unitsPerBlock)
		{
			a.ghastDestination = feetPosition + new Vector3(UnityEngine.Random.value * 2f - 1f, UnityEngine.Random.value * 2f - 1f, UnityEngine.Random.value * 2f - 1f) * 16f * unitsPerBlock;
			a.ghastHasDestination = true;
		}
		if (a.ghastHasDestination && a.ghastFloatDuration-- <= 0)
		{
			a.ghastFloatDuration += UnityEngine.Random.Range(0, 5) + 2;
			vector3 = a.ghastDestination - feetPosition;
			if (GhastCanReach(a, vector3 / unitsPerBlock))
			{
				a.specialVelocity += vector3.normalized * 0.1f;
			}
			else
			{
				a.ghastHasDestination = false;
			}
		}
		MoveGhast(a);
		if (UnityEngine.Random.Range(0, 1000) < a.ghastAmbientTime++)
		{
			a.ghastAmbientTime = -80;
			GhastSound(a, "ambient", 5f);
		}
	}

	private bool GhastSees(Actor a, Vector3 target)
	{
		Vector3 vector = a.health.FeetPosition + Vector3.up * 2.6f * motor.unitsPerBlock;
		Vector3 vector2 = target - vector;
		RaycastHit nearest;
		return !MinecraftLargeFireball.RaycastSolid(motor, new Ray(vector, vector2.normalized), vector2.magnitude, out nearest);
	}

	private void GhastSound(Actor a, string sound, float volume)
	{
		MinecraftAudio.PlayAt("entity.ghast." + sound, a.health.FeetPosition, volume, 1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
	}

	private bool GhastCanReach(Actor a, Vector3 movement)
	{
		if (motor.World == null)
		{
			return false;
		}
		PrepareMotion(a);
		DVec d = new DVec(movement.x, movement.y, movement.z);
		DBox motionBox = a.motionBox;
		ghastShapes.Clear();
		motor.World.GetShapes(motionBox.Expand(d), ghastShapes);
		Vector3 origin = motor.ToWorld((motionBox.min + motionBox.max) * 0.5);
		Vector3 vector = motor.ToWorld((motionBox.max - motionBox.min) * 0.5);
		Vector3 vector2 = movement * motor.unitsPerBlock;
		float magnitude = vector2.magnitude;
		if ((double)magnitude < 1E-08)
		{
			return true;
		}
		Ray ray = new Ray(origin, vector2 / magnitude);
		foreach (DBox ghastShape in ghastShapes)
		{
			if (!motionBox.Deflate(1E-07).Intersects(ghastShape) && new Bounds(motor.ToWorld((ghastShape.min + ghastShape.max) * 0.5), motor.ToWorld(ghastShape.max - ghastShape.min) + vector * 2f).IntersectRay(ray, out var distance) && (double)distance < (double)magnitude - 1E-05)
			{
				return false;
			}
		}
		return true;
	}

	private void MoveGhast(Actor a)
	{
		if (motor.World != null && !a.health.PhysicsOwnsMotion)
		{
			PrepareMotion(a);
			MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
			a.FluidKind = mobFluid.kind;
			a.FluidDepth = (float)mobFluid.depth;
			a.specialVelocity += new Vector3((float)mobFluid.flow.x, (float)mobFluid.flow.y, (float)mobFluid.flow.z);
			DVec movement = new DVec(a.specialVelocity.x, a.specialVelocity.y, a.specialVelocity.z);
			PowderSnowMotion(a, ref movement);
			ghastShapes.Clear();
			motor.World.GetEntityShapes(a.motionBox.Expand(movement), ghastShapes, a.health, a.fallDistance);
			DVec dVec = MinecraftPhysics.Resolve(a.motionBox, movement, ghastShapes);
			if (dVec.x != movement.x)
			{
				a.specialVelocity.x = 0f;
			}
			if (dVec.y != movement.y)
			{
				a.specialVelocity.y = 0f;
			}
			if (dVec.z != movement.z)
			{
				a.specialVelocity.z = 0f;
			}
			a.grounded = movement.y < 0.0 && dVec.y != movement.y;
			a.fallDistance = 0f;
			a.motionPosition += dVec;
			a.motionBox = a.motionBox.Move(dVec);
			a.health.transform.position = (a.lastMotionPosition = motor.ToWorld(a.motionPosition));
			a.specialVelocity *= ((mobFluid.kind == "water") ? 0.8f : ((mobFluid.kind == "lava") ? 0.5f : 0.91f));
			if (Mathf.Abs(a.specialVelocity.x) < 0.003f)
			{
				a.specialVelocity.x = 0f;
			}
			if (Mathf.Abs(a.specialVelocity.y) < 0.003f)
			{
				a.specialVelocity.y = 0f;
			}
			if (Mathf.Abs(a.specialVelocity.z) < 0.003f)
			{
				a.specialVelocity.z = 0f;
			}
		}
	}

	public MinecraftLargeFireball SpawnFireball(Vector3 feet, Vector3 direction, MinecraftNpcHealth owner = null, int power = 1)
	{
		Resolve();
		if (!active || manager == null || !manager.isMinecraftMode)
		{
			throw new MinecraftCommandException("Fireballs are available only in Minecraft mode");
		}
		GameObject obj = new GameObject("Minecraft fireball");
		obj.transform.SetParent(root.transform, worldPositionStays: false);
		MinecraftLargeFireball minecraftLargeFireball = obj.AddComponent<MinecraftLargeFireball>();
		minecraftLargeFireball.Initialize(this, manager, feet, direction, owner, power);
		fireballs.Add(minecraftLargeFireball);
		MinecraftSculk.Emit(3, feet, player: false, sneaking: false, owner, projectile: true);
		return minecraftLargeFireball;
	}

	private void TickFireballs()
	{
		for (int num = fireballs.Count - 1; num >= 0; num--)
		{
			MinecraftLargeFireball minecraftLargeFireball = fireballs[num];
			if (minecraftLargeFireball == null || minecraftLargeFireball.Discarded)
			{
				fireballs.RemoveAt(num);
			}
			else
			{
				minecraftLargeFireball.SimulateTick();
			}
		}
	}

	private void RenderFireballs()
	{
		foreach (MinecraftLargeFireball fireball in fireballs)
		{
			if (fireball != null && !fireball.Discarded)
			{
				fireball.Render(motor.RenderAlpha);
			}
		}
	}

	private void ClearFireballs()
	{
		foreach (MinecraftLargeFireball fireball in fireballs)
		{
			if (fireball != null)
			{
				fireball.Discard();
			}
		}
		fireballs.Clear();
	}

	public bool HasFireballTarget(Ray ray, float rangeBlocks, float minimumBlocks = 0f, float marginBlocks = 0f)
	{
		if (!(FindMeleeFireball(ray, rangeBlocks, minimumBlocks, marginBlocks) != null))
		{
			return MinecraftProjectile.HasWindChargeTarget(ray, rangeBlocks, minimumBlocks, marginBlocks);
		}
		return true;
	}

	public bool TryDeflectFireball(Ray ray, float rangeBlocks, float minimumBlocks = 0f, float marginBlocks = 0f)
	{
		MinecraftLargeFireball minecraftLargeFireball = FindMeleeFireball(ray, rangeBlocks, minimumBlocks, marginBlocks);
		if (minecraftLargeFireball == null)
		{
			return MinecraftProjectile.TryDeflectWindCharge(ray, rangeBlocks, minimumBlocks, marginBlocks);
		}
		minecraftLargeFireball.Deflect(ray.direction, playerCredit: true, null);
		return true;
	}

	private MinecraftLargeFireball FindMeleeFireball(Ray ray, float rangeBlocks, float minimumBlocks, float marginBlocks)
	{
		if (!active || manager == null || manager.isSpectator || stats.IsDead)
		{
			return null;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		float num = rangeBlocks * unitsPerBlock;
		if (MinecraftLargeFireball.RaycastSolid(motor, ray, num, out var nearest))
		{
			num = nearest.distance;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable)
			{
				Bounds hitBounds = item.HitBounds;
				hitBounds.Expand(marginBlocks * 2f * unitsPerBlock);
				if (hitBounds.IntersectRay(ray, out var distance) && distance >= minimumBlocks * unitsPerBlock && distance < num)
				{
					num = distance;
				}
			}
		}
		if (MinecraftProjectile.NearestWindCharge(ray, num, minimumBlocks * unitsPerBlock, marginBlocks * unitsPerBlock, out var distance2) != null)
		{
			num = distance2;
		}
		float distance3;
		return FindFireball(ray, num, minimumBlocks * unitsPerBlock, marginBlocks * unitsPerBlock, out distance3);
	}

	public MinecraftLargeFireball FindFireball(Ray ray, float maximumWorldDistance, float minimumWorldDistance, float marginWorld, out float distance)
	{
		distance = maximumWorldDistance;
		MinecraftLargeFireball result = null;
		foreach (MinecraftLargeFireball fireball in fireballs)
		{
			if (!(fireball == null) && !fireball.Discarded)
			{
				Bounds hitBounds = fireball.HitBounds;
				hitBounds.Expand(marginWorld * 2f);
				float distance2;
				float num = (hitBounds.Contains(ray.origin) ? 0f : (hitBounds.IntersectRay(ray, out distance2) ? distance2 : float.PositiveInfinity));
				if (num >= minimumWorldDistance && num <= distance)
				{
					distance = num;
					result = fireball;
				}
			}
		}
		return result;
	}

	public bool TryDeflectFireballByProjectile(Ray ray, float maximumWorldDistance, Vector3 deflectorAim, bool playerCredit, MinecraftNpcHealth owner, out float distance, bool ignoreWind = false)
	{
		MinecraftLargeFireball minecraftLargeFireball = FindFireball(ray, maximumWorldDistance, 0f, 0.3f * motor.unitsPerBlock, out distance);
		if (!ignoreWind)
		{
			float distance2;
			MinecraftProjectile minecraftProjectile = MinecraftProjectile.NearestWindCharge(ray, distance, 0f, 0.3f * motor.unitsPerBlock, out distance2);
			if (minecraftProjectile != null)
			{
				distance = distance2;
				return minecraftProjectile.DeflectWindCharge(deflectorAim, playerCredit);
			}
		}
		if (minecraftLargeFireball == null)
		{
			return false;
		}
		minecraftLargeFireball.Deflect(deflectorAim, playerCredit, owner);
		return true;
	}

	private void FinishGoatRam(Actor a)
	{
		a.goatPrepare = (a.goatRamTicks = 0);
		a.goatEnemy = null;
		a.goatEnemyPlayer = false;
		a.goatRamCooldown = (a.goatScreaming ? UnityEngine.Random.Range(100, 301) : UnityEngine.Random.Range(600, 6001));
	}

	private bool TickGoatSpecial(Actor a)
	{
		if (a.goatRamCooldown > 0)
		{
			a.goatRamCooldown--;
		}
		if (a.goatJumpCooldown > 0)
		{
			a.goatJumpCooldown--;
		}
		a.goatHeadLower = Mathf.MoveTowards(a.goatHeadLower, (a.goatPrepare > 0 || a.goatRamTicks > 0) ? 1 : 0, 0.05f);
		if (a.health.PhysicsOwnsMotion)
		{
			a.goatJumpSearch = (a.goatJumpPrepare = 0);
			return true;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (a.goatAirTicks > 0)
		{
			a.vx = a.goatJumpX;
			a.vz = a.goatJumpZ;
			Move(a, Vector3.zero, 0f);
			if (a.grounded || ++a.goatAirTicks > 100)
			{
				a.goatAirTicks = 0;
				a.goatJumpCooldown = UnityEngine.Random.Range(600, 1201);
				a.fallDistance = 0f;
				a.vx *= 0.1f;
				a.vz *= 0.1f;
				MinecraftAudio.PlayAt("entity.goat.step", feetPosition, 2f);
				RestoreGoatJumpDimensions(a);
			}
			return true;
		}
		if (a.goatJumpSearch > 0 || a.goatJumpPrepare > 0)
		{
			if (!a.grounded || a.health.LastDamageAge < 20 || (feetPosition - a.goatJumpStart).sqrMagnitude > 0.0001f * unitsPerBlock * unitsPerBlock || a.animalLoveTicks > 0)
			{
				a.goatJumpSearch = (a.goatJumpPrepare = 0);
				a.goatJumpCooldown = UnityEngine.Random.Range(300, 601);
				return false;
			}
			PassiveMove(a, Vector3.zero, 0f);
			if (a.goatJumpPrepare > 0)
			{
				Vector3 forward = a.goatJumpTarget - feetPosition;
				forward.y = 0f;
				if (forward.sqrMagnitude > 0.001f)
				{
					a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(forward), 30f);
				}
				if (--a.goatJumpPrepare == 0)
				{
					LaunchGoatJump(a);
				}
				return true;
			}
			a.goatJumpSearch--;
			if (TryGoatJump(a))
			{
				a.goatJumpSearch = 0;
				return true;
			}
			if (a.goatJumpSearch == 0)
			{
				a.goatJumpCooldown = UnityEngine.Random.Range(300, 601);
			}
			return true;
		}
		if (a.goatRamTicks > 0)
		{
			Vector3 away = a.goatRamTarget - feetPosition;
			away.y = 0f;
			bool flag = false;
			Bounds bodyBounds = a.health.BodyBounds;
			bodyBounds.Expand(0.15f * unitsPerBlock);
			MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
			foreach (MinecraftNpcHealth minecraftNpcHealth in array)
			{
				if (!(minecraftNpcHealth == null) && !(minecraftNpcHealth == a.health) && minecraftNpcHealth.IsAvailable && !(minecraftNpcHealth.EntityId == "minecraft:goat") && bodyBounds.Intersects(minecraftNpcHealth.BodyBounds))
				{
					minecraftNpcHealth.DamageByType(a.IsBaby ? 1 : 2, feetPosition, "no_aggro_mob_attack", playerSource: false, a.health);
					minecraftNpcHealth.Knockback((a.IsBaby ? 1.0 : 2.5) * (double)Mathf.Clamp(a.definition.speed * 3f * 1.65f, 0.2f, 3f), away);
					flag = true;
					break;
				}
			}
			if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && bodyBounds.Intersects(PlayerBounds()))
			{
				MinecraftDeathMessageContext.Record("minecraft:no_aggro_mob_attack", a.health.DisplayName);
				stats.DamageByType(a.IsBaby ? 1 : 2, "no_aggro_mob_attack", feetPosition, livingNonPlayerSource: true, 0f, suppressKnockback: true);
				motor.Simulation.Knockback((a.IsBaby ? 1.0 : 2.5) * (double)Mathf.Clamp(a.definition.speed * 3f * 1.65f, 0.2f, 3f), 0f - away.x, 0f - away.z);
				flag = true;
			}
			if (flag)
			{
				MinecraftAudio.PlayAt("entity." + PassiveVoiceId(a) + ".ram_impact", feetPosition);
				FinishGoatRam(a);
				return true;
			}
			Vector3 vector = feetPosition;
			PassiveMove(a, away.normalized, 3f);
			MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
			Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(feetPosition + away.normalized * unitsPerBlock);
			if ((MinecraftBlockCatalog.HasTag(component.BlockAt(vector3Int)?.blockId ?? "air", "snaps_goat_horn") || MinecraftBlockCatalog.HasTag(component.BlockAt(vector3Int + Vector3Int.up)?.blockId ?? "air", "snaps_goat_horn")) && (a.health.FeetPosition - vector).sqrMagnitude < 0.01f * unitsPerBlock * unitsPerBlock)
			{
				if (!a.IsBaby && (a.goatLeftHorn || a.goatRightHorn))
				{
					if (a.goatLeftHorn && (!a.goatRightHorn || UnityEngine.Random.value < 0.5f))
					{
						a.goatLeftHorn = false;
					}
					else
					{
						a.goatRightHorn = false;
					}
					string[] array2 = ((!a.goatScreaming) ? new string[4] { "ponder", "sing", "seek", "feel" } : new string[4] { "admire", "call", "yearn", "dream" });
					MinecraftItemStack minecraftItemStack = new MinecraftItemStack("goat_horn");
					minecraftItemStack.components["minecraft:instrument"] = "\"minecraft:" + array2[GoatHornIndex(a)] + "_goat_horn\"";
					MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, feetPosition + Vector3.up * unitsPerBlock);
					MinecraftAudio.PlayAt("entity.goat.horn_break", feetPosition);
				}
				FinishGoatRam(a);
			}
			else if (--a.goatRamTicks <= 0 || away.sqrMagnitude < unitsPerBlock * unitsPerBlock * 0.0625f)
			{
				FinishGoatRam(a);
			}
			return true;
		}
		bool num;
		if (!a.goatEnemyPlayer)
		{
			if (a.goatEnemy != null)
			{
				num = a.goatEnemy.IsAvailable;
				goto IL_0771;
			}
		}
		else if (!manager.isCreative && !manager.isSpectator)
		{
			num = !stats.IsDead;
			goto IL_0771;
		}
		goto IL_08db;
		IL_08db:
		if (a.goatRamCooldown == 0 && a.grounded && a.animalLoveTicks <= 0 && a.age % 10 == 0)
		{
			MinecraftNpcHealth minecraftNpcHealth2 = null;
			bool flag2 = false;
			Vector3 vector2 = Vector3.zero;
			float num2 = 256f * unitsPerBlock * unitsPerBlock;
			if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && (base.transform.position - feetPosition).sqrMagnitude < num2 && Visible(a, PlayerBounds().center))
			{
				flag2 = true;
				num2 = (base.transform.position - feetPosition).sqrMagnitude;
				vector2 = base.transform.position;
			}
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (item != null && item != a.health && item.IsAvailable && item.EntityId != "minecraft:goat" && (item.FeetPosition - feetPosition).sqrMagnitude < num2 && Visible(a, item.BodyBounds.center))
				{
					minecraftNpcHealth2 = item;
					flag2 = false;
					vector2 = item.FeetPosition;
					num2 = (vector2 - feetPosition).sqrMagnitude;
				}
			}
			if (flag2 || minecraftNpcHealth2 != null)
			{
				float num3 = float.PositiveInfinity;
				Vector3 goatRamStart = feetPosition;
				Vector3[] array3 = new Vector3[4]
				{
					Vector3.forward,
					Vector3.back,
					Vector3.left,
					Vector3.right
				};
				foreach (Vector3 vector3 in array3)
				{
					for (int j = 4; j <= 7; j++)
					{
						Vector3 vector4 = vector2 + vector3 * j * unitsPerBlock;
						if (!SafeDestination(a, vector4))
						{
							continue;
						}
						Vector3 vector5 = vector2 - vector4;
						if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(vector4 + Vector3.up * 0.5f * unitsPerBlock, vector5.normalized), vector5.magnitude, out var _))
						{
							float sqrMagnitude = (vector4 - feetPosition).sqrMagnitude;
							if (sqrMagnitude < num3)
							{
								num3 = sqrMagnitude;
								goatRamStart = vector4;
							}
						}
					}
				}
				if (!float.IsPositiveInfinity(num3))
				{
					a.goatEnemy = minecraftNpcHealth2;
					a.goatEnemyPlayer = flag2;
					a.goatRamTarget = vector2;
					a.goatRamStart = goatRamStart;
					a.goatPrepare = 0;
					return true;
				}
			}
			a.goatRamCooldown = 20;
		}
		bool flag3 = (base.transform.position - feetPosition).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock && (IsTemptingFood(a.definition.id, inventory.Held.id) || IsTemptingFood(a.definition.id, inventory.Offhand.id));
		if (a.goatJumpCooldown == 0 && a.grounded && a.animalLoveTicks <= 0 && a.age % 10 == 0 && !flag3 && a.health.LastDamageAge >= 20)
		{
			a.vx = (a.vz = 0f);
			a.goatJumpSearch = 20;
			a.goatJumpStart = feetPosition;
			SetGoal(a, "prepare_long_jump");
			return true;
		}
		return false;
		IL_0771:
		if (num)
		{
			Vector3 vector6 = (a.goatEnemyPlayer ? base.transform.position : a.goatEnemy.FeetPosition);
			if ((vector6 - a.goatRamTarget).sqrMagnitude > unitsPerBlock * unitsPerBlock * 0.25f)
			{
				FinishGoatRam(a);
				a.goatRamCooldown = 20;
				return false;
			}
			if ((a.goatRamStart - feetPosition).sqrMagnitude > unitsPerBlock * unitsPerBlock * 0.25f)
			{
				PassiveMove(a, Direction(a, a.goatRamStart), 1.25f);
				return true;
			}
			PassiveMove(a, Vector3.zero, 0f);
			a.health.transform.rotation = Quaternion.LookRotation(new Vector3(vector6.x - feetPosition.x, 0f, vector6.z - feetPosition.z));
			if (a.goatPrepare++ == 0)
			{
				MinecraftAudio.PlayAt("entity." + PassiveVoiceId(a) + ".prepare_ram", feetPosition);
			}
			if (a.goatPrepare >= 20)
			{
				a.goatRamTicks = 200;
				a.goatRamTarget = vector6 + (vector6 - feetPosition).normalized * unitsPerBlock;
				SetGoal(a, "ram");
			}
			return true;
		}
		goto IL_08db;
	}

	private bool TryGoatJump(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = feetPosition + new Vector3(UnityEngine.Random.Range(-5, 6), UnityEngine.Random.Range(-2, 6), UnityEngine.Random.Range(-5, 6)) * unitsPerBlock;
		if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(vector + Vector3.up * unitsPerBlock, Vector3.down), 3f * unitsPerBlock, out var nearest))
		{
			return false;
		}
		vector = nearest.point + Vector3.up * 0.002f;
		Vector3 vector2 = (vector - feetPosition) / unitsPerBlock;
		float magnitude = new Vector2(vector2.x, vector2.z).magnitude;
		if (magnitude < 2f || magnitude > 5f || Mathf.Abs(vector2.y) > 5f || !SafeDestination(a, vector))
		{
			return false;
		}
		vector2 -= new Vector3(vector2.x, 0f, vector2.z).normalized * 0.5f;
		magnitude -= 0.5f;
		float f = (float)(65 + 5 * UnityEngine.Random.Range(0, 4)) * (MathF.PI / 180f);
		float num = 2f * Mathf.Cos(f) * Mathf.Cos(f) * (magnitude * Mathf.Tan(f) - vector2.y);
		if (num <= 0f)
		{
			return false;
		}
		float num2 = Mathf.Sqrt(0.08f * magnitude * magnitude / num);
		if (num2 > 1.5f)
		{
			return false;
		}
		num2 *= 0.95f;
		Vector3 normalized = new Vector3(vector2.x, 0f, vector2.z).normalized;
		float num3 = normalized.x * num2 * Mathf.Cos(f);
		float num4 = normalized.z * num2 * Mathf.Cos(f);
		float num5 = num2 * Mathf.Sin(f);
		DVec dVec = motor.ToBlocks(feetPosition);
		float num6 = (a.IsBaby ? 0.45f : a.definition.width);
		DBox box = new DBox(dVec - new DVec((double)num6 * 0.35, 0.0, (double)num6 * 0.35), dVec + new DVec((double)num6 * 0.35, (double)a.Height * 0.7, (double)num6 * 0.35));
		bool flag = false;
		float num7 = num5;
		for (int i = 0; i < 60; i++)
		{
			DVec dVec2 = new DVec(num3, num7, num4);
			shapes.Clear();
			motor.World.GetShapes(box.Expand(dVec2), shapes);
			DVec dVec3 = MinecraftPhysics.Resolve(box, dVec2, shapes);
			if (dVec3.x != dVec2.x || dVec3.z != dVec2.z || (num7 > 0f && dVec3.y != dVec2.y))
			{
				flag = true;
				break;
			}
			box = box.Move(dVec3);
			dVec += dVec3;
			num7 -= 0.08f;
			if (num7 < 0f && dVec.y <= (double)(vector.y / unitsPerBlock + 0.05f))
			{
				break;
			}
		}
		if (flag)
		{
			return false;
		}
		a.goatJumpX = num3;
		a.goatJumpZ = num4;
		a.goatJumpY = num5;
		a.goatJumpTarget = vector;
		a.goatJumpPrepare = 40;
		return true;
	}

	private void LaunchGoatJump(Actor a)
	{
		float magnitude = new Vector3(a.goatJumpX, a.goatJumpY, a.goatJumpZ).magnitude;
		float num = (float)Mathf.Max(0, a.health.Amplifier("jump_boost") + 1) * 0.1f;
		if (magnitude > 0f)
		{
			float num2 = (magnitude + num) / magnitude;
			a.goatJumpX *= num2;
			a.goatJumpZ *= num2;
			a.goatJumpY *= num2;
		}
		a.vertical = a.goatJumpY;
		a.grounded = false;
		a.goatAirTicks = 1;
		a.goatJumpCooldown = UnityEngine.Random.Range(600, 1201);
		BoxCollider component = a.body.GetComponent<BoxCollider>();
		component.size *= 0.7f;
		component.center *= 0.7f;
		a.motionReady = false;
		a.health.RefreshBodyDimensions();
		MinecraftAudio.PlayAt("entity." + PassiveVoiceId(a) + ".long_jump", a.health.FeetPosition);
		SetGoal(a, "long_jump");
	}

	private void RestoreGoatJumpDimensions(Actor a)
	{
		BoxCollider component = a.body.GetComponent<BoxCollider>();
		float num = (a.IsBaby ? 0.45f : 0.9f);
		float num2 = (a.IsBaby ? 0.65f : 1.3f);
		component.size = new Vector3(num, num2, num) * motor.unitsPerBlock;
		component.center = Vector3.up * num2 * motor.unitsPerBlock * 0.5f;
		a.motionReady = false;
		a.health.RefreshBodyDimensions();
	}

	private static int GoatHornIndex(Actor a)
	{
		MinecraftEntityCommandTags minecraftEntityCommandTags = a.health.GetComponent<MinecraftEntityCommandTags>();
		if (minecraftEntityCommandTags == null)
		{
			minecraftEntityCommandTags = a.health.gameObject.AddComponent<MinecraftEntityCommandTags>();
		}
		string text = minecraftEntityCommandTags.Uuid.Replace("-", "");
		uint num = 0u;
		for (int i = 0; i < 4; i++)
		{
			num ^= Convert.ToUInt32(text.Substring(i * 8, 8), 16);
		}
		long num2 = ((int)num ^ 0x5DEECE66DL) & 0xFFFFFFFFFFFFL;
		num2 = (num2 * 25214903917L + 11) & 0xFFFFFFFFFFFFL;
		return (int)(4 * (num2 >> 17) >> 31);
	}

	public static bool IsHappyGhast(Actor actor)
	{
		if (actor != null)
		{
			return actor.definition.id == "minecraft:happy_ghast";
		}
		return false;
	}

	public static bool IsHarness(string id)
	{
		if (id != null)
		{
			return HarnessColors.Any((string color) => id == "minecraft:" + color + "_harness");
		}
		return false;
	}

	public void InitializeHappyGhast(Actor a)
	{
		if (IsHappyGhast(a) && !a.happyInitialized)
		{
			a.happyInitialized = true;
			a.happyWasBaby = a.IsBaby;
			a.happyHome = a.health.FeetPosition;
			a.happyHomeSet = true;
		}
	}

	public GameObject HatchHappyGhast(Vector3 feet, float yaw)
	{
		GameObject go = Summon("minecraft:happy_ghast", feet, initialize: false);
		Actor actor = actors.First((Actor v) => v.health.gameObject == go);
		SetBaby(actor, baby: true);
		actor.health.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
		actor.happyWasBaby = true;
		ResetInterpolation(actor);
		MinecraftAudio.PlayAt("entity.ghastling.spawn", feet);
		return go;
	}

	public bool TryUseHappyGhast(Actor a, int slot)
	{
		if (!IsHappyGhast(a) || a.health == null || !a.health.IsAvailable || manager.isSpectator || manager.InputBlocked)
		{
			return false;
		}
		InitializeHappyGhast(a);
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		string text = ((slot2 == null || slot2.IsEmpty) ? "" : slot2.id);
		if (a.IsBaby && text == "minecraft:snowball")
		{
			int num = (int)((float)(-a.growingAge / 20) * 0.1f) * 20;
			a.happyForcedAge += num;
			int num2 = Mathf.Min(0, a.growingAge + num);
			SetAge(a, num2);
			if (num2 == 0)
			{
				a.growingAge = a.happyForcedAge;
			}
			if (a.happyFeedParticles == 0)
			{
				a.happyFeedParticles = 40;
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			motor.TriggerSwing();
			return true;
		}
		if (a.IsBaby)
		{
			return false;
		}
		if (IsHarness(text) && a.happyHarness == null)
		{
			if (!EquipHappyGhastHarness(a, slot2))
			{
				return false;
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			motor.TriggerSwing();
			return true;
		}
		if (text == "minecraft:shears" && a.happyHarness != null && !a.HappyHasPassengers)
		{
			MinecraftItemStack happyHarness = a.happyHarness;
			a.happyHarness = null;
			RefreshHappyHarness(a);
			MinecraftDroppedItem.SpawnAt(inventory, happyHarness, a.health.FeetPosition + Vector3.up * 4f * motor.unitsPerBlock);
			if (!manager.isCreative)
			{
				inventory.DamageSlot(slot, 1);
			}
			MinecraftAudio.PlayAt("entity.happy_ghast.unequip", a.health.FeetPosition);
			MinecraftSculk.Emit(6, a.health.FeetPosition, player: false);
			motor.TriggerSwing();
			return true;
		}
		if (a.happyHarness != null && !MinecraftOptions.GetKey("sneak"))
		{
			return MountHappyGhast(a);
		}
		return false;
	}

	public bool EquipHappyGhastHarness(Actor a, MinecraftItemStack stack)
	{
		if (!IsHappyGhast(a) || a.IsBaby || stack == null || stack.IsEmpty || !IsHarness(stack.id) || a.happyHarness != null)
		{
			return false;
		}
		a.happyHarness = stack.Clone();
		a.happyHarness.count = 1;
		RefreshHappyHarness(a);
		MinecraftAudio.PlayAt("entity.happy_ghast.equip", a.health.FeetPosition);
		return true;
	}

	private void RefreshHappyHarness(Actor a)
	{
		if (a.happyHarnessPose != null)
		{
			UnityEngine.Object.Destroy(a.happyHarnessPose.gameObject);
			a.happyHarnessPose = null;
			a.happyGoggles = null;
		}
		if (a.happyHarness == null || a.IsBaby || a.VisualRoot == null)
		{
			return;
		}
		a.happyHarnessPose = MinecraftEntityModels.Create(a.VisualRoot, "happy_ghast_harness", motor.unitsPerBlock);
		MeshRenderer[] componentsInChildren = a.happyHarnessPose.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sharedMaterial = MinecraftEntityModels.Material("happy_ghast_harness_" + a.HarnessColor);
		}
		Transform[] componentsInChildren2 = a.happyHarnessPose.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren2)
		{
			if (transform.name == "goggles")
			{
				a.happyGoggles = transform;
				a.happyGogglesPosition = transform.localPosition;
				break;
			}
		}
	}

	private bool TickHappyGhast(Actor a)
	{
		if (!IsHappyGhast(a))
		{
			return false;
		}
		InitializeHappyGhast(a);
		if (a.happyWasBaby != a.IsBaby)
		{
			if (a.happyWasBaby)
			{
				a.growingAge = a.happyForcedAge;
			}
			else
			{
				RemoveHappyGhastPassengers(a);
			}
			a.happyWasBaby = a.IsBaby;
			a.happyBody = null;
			a.happyWanted = false;
			a.happyPath.Clear();
			RefreshHappyHarness(a);
		}
		if (a.happyFeedParticles > 0 && --a.happyFeedParticles % 4 == 0)
		{
			GetComponent<MinecraftVisualEffects>()?.Emit(a.health.BodyBounds.center, "happy_villager", 1);
		}
		if (a.age % 600 == 0)
		{
			a.health.Heal(1f);
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			a.specialVelocity = Vector3.zero;
			return true;
		}
		if (a.happyStillTicks > 0 && a.age > 60)
		{
			a.happyStillTicks--;
		}
		if (!a.IsBaby && PlayerAboveHappyGhast(a))
		{
			a.happyStillTicks = 10;
		}
		if (riddenHappyGhast == a && ((!manager.InputBlocked && MinecraftOptions.GetKey("sneak")) || manager.isSpectator || stats.IsDead))
		{
			DismountHappyGhast();
		}
		float num = ((a.IsBaby || a.happyHarness != null) ? 32 : 64);
		if (!a.HappyHasPassengers && (!a.happyHomeSet || a.happyHomeRadius != num || Vector3.Distance(a.happyHome, a.health.FeetPosition) > (num + 16f) * motor.unitsPerBlock))
		{
			a.happyHomeSet = true;
			a.happyHome = a.health.FeetPosition;
			a.happyHomeRadius = num;
		}
		Vector3 acceleration = Vector3.zero;
		if (a.HappyStill)
		{
			a.Goal = "standing_platform";
			a.happyWanted = false;
			a.specialVelocity = Vector3.zero;
			a.health.transform.rotation = Quaternion.Euler(0f, Mathf.Round(a.health.transform.eulerAngles.y / 90f) * 90f, 0f);
		}
		else if (riddenHappyGhast == a && a.happyHarness != null && a.happyPassengers.Count > 0 && a.happyPassengers[0].player)
		{
			a.Goal = "player_controlled_flight";
			a.happyWanted = false;
			float y = base.transform.eulerAngles.y;
			float y2 = a.health.transform.eulerAngles.y;
			y2 += Mathf.DeltaAngle(y2, y) * 0.08f;
			float xRotation = manager.minecraftCamera.GetComponent<MinecraftCamera>().xRotation;
			a.health.transform.rotation = Quaternion.Euler(0f, y2, 0f);
			if (!manager.InputBlocked)
			{
				float x = (MinecraftOptions.GetKey("right") ? 1 : 0) - (MinecraftOptions.GetKey("left") ? 1 : 0);
				float num2 = (MinecraftOptions.GetKey("forward") ? 1 : 0) - (MinecraftOptions.GetKey("back") ? 1 : 0);
				float num3 = 0f;
				if (num2 != 0f)
				{
					float num4 = ((num2 < 0f) ? (-0.5f) : 1f);
					num2 = Mathf.Cos(xRotation * (MathF.PI / 180f)) * num4;
					num3 = (0f - Mathf.Sin(xRotation * (MathF.PI / 180f))) * num4;
				}
				if (MinecraftOptions.GetKey("jump"))
				{
					num3 += 0.5f;
				}
				acceleration = Quaternion.Euler(0f, y2, 0f) * new Vector3(x, num3, num2) * 0.19500001f * (1f / 12f);
			}
		}
		else if (a.IsBaby)
		{
			acceleration = GhastlingGoals(a);
		}
		else
		{
			AdultHappyGhastGoals(a);
		}
		if (!a.HappyStill)
		{
			MoveHappyGhast(a, acceleration);
		}
		a.body.rotation = Quaternion.identity;
		a.fallDistance = 0f;
		PositionHappyPassengers(a);
		if (UnityEngine.Random.Range(0, 1000) < a.happyAmbientTicks++)
		{
			a.happyAmbientTicks = (a.HappyHasPassengers ? (-480) : (-80));
			MinecraftAudio.PlayAt("entity." + (a.IsBaby ? "ghastling" : "happy_ghast") + ".ambient", a.health.FeetPosition, a.IsBaby ? 1 : 4);
		}
		return true;
	}

	private bool PlayerAboveHappyGhast(Actor a)
	{
		if (manager.isSpectator || IsRidingHappyGhast)
		{
			return false;
		}
		Bounds bodyBounds = a.health.BodyBounds;
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 position = base.transform.position;
		if (position.x >= bodyBounds.min.x - unitsPerBlock && position.x <= bodyBounds.max.x + unitsPerBlock && position.z >= bodyBounds.min.z - unitsPerBlock && position.z <= bodyBounds.max.z + unitsPerBlock && position.y >= bodyBounds.max.y - 1E-05f * unitsPerBlock)
		{
			return position.y <= bodyBounds.max.y + bodyBounds.size.y * 0.5f;
		}
		return false;
	}

	private bool HappyTempted(Actor a)
	{
		bool flag = inventory.Held?.id == "minecraft:snowball" || inventory.Offhand?.id == "minecraft:snowball";
		if (!manager.isSpectator && !stats.IsDead && (flag || (!a.IsBaby && a.happyHarness == null && (IsHarness(inventory.Held?.id) || IsHarness(inventory.Offhand?.id)))))
		{
			return Vector3.Distance(base.transform.position, a.health.FeetPosition) <= 16f * motor.unitsPerBlock;
		}
		return false;
	}

	private void AdultHappyGhastGoals(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (a.temptCooldown > 0)
		{
			a.temptCooldown--;
		}
		bool flag = a.temptCooldown == 0 && HappyTempted(a);
		if (a.tempting && !flag)
		{
			a.temptCooldown = 100;
		}
		a.tempting = flag;
		if (flag)
		{
			a.Goal = "tempt_snowball_or_harness";
			if (Vector3.Distance(feetPosition, base.transform.position) < 7f * unitsPerBlock)
			{
				a.happyWanted = false;
			}
			else
			{
				a.happyTarget = Vector3.Lerp(feetPosition, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock, UnityEngine.Random.value);
				a.happyWanted = true;
			}
		}
		else if (!a.happyWanted || (a.happyTarget - feetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock || (a.happyTarget - feetPosition).sqrMagnitude > 3600f * unitsPerBlock * unitsPerBlock)
		{
			a.Goal = "float_near_home";
			a.happyTarget = HappyRandomTarget(a, 16f, careful: true);
			a.happyWanted = true;
		}
		if (a.happyWanted && a.happyFloatTicks-- <= 0)
		{
			a.happyFloatTicks += UnityEngine.Random.Range(2, 7);
			if (HappyClearPath(a, feetPosition, a.happyTarget, careful: true))
			{
				a.specialVelocity += (a.happyTarget - feetPosition).normalized * (1f / 12f);
			}
			else
			{
				a.happyWanted = false;
			}
		}
		if (a.specialVelocity.sqrMagnitude > 1E-05f)
		{
			a.health.transform.rotation = Quaternion.Euler(0f, Mathf.Atan2(a.specialVelocity.x, a.specialVelocity.z) * 57.29578f, 0f);
		}
		MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
		if (mobFluid.kind != null && mobFluid.depth > 0.4000000059604645 && UnityEngine.Random.value < 0.8f)
		{
			a.specialVelocity.y += 0.04f;
		}
	}

	private Vector3 GhastlingGoals(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = feetPosition;
		float num = 1f;
		bool flag = false;
		if (a.temptCooldown > 0)
		{
			a.temptCooldown--;
		}
		if (a.health.IsBurning || a.health.LastDamageAge <= 40)
		{
			if (a.Goal != "ghastling_panic" || !a.happyWanted || Vector3.Distance(feetPosition, a.happyTarget) < unitsPerBlock)
			{
				a.happyTarget = HappyRandomTarget(a, 5f, careful: false);
				a.happyWanted = true;
			}
			vector = a.happyTarget;
			num = 2f;
			flag = true;
			a.Goal = "ghastling_panic";
		}
		else if (a.temptCooldown == 0 && HappyTempted(a))
		{
			a.tempting = true;
			a.Goal = "ghastling_tempt_snowball";
			num = 1.25f;
			vector = base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock;
			flag = Vector3.Distance(feetPosition, base.transform.position) > 3f * unitsPerBlock;
		}
		else
		{
			if (a.tempting)
			{
				a.tempting = false;
				a.temptCooldown = 100;
			}
			bool flag2 = !manager.isSpectator && !stats.IsDead && Vector3.Distance(feetPosition, base.transform.position) <= 16f * unitsPerBlock && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock);
			Actor actor = null;
			float num2 = 16f * unitsPerBlock;
			if (!flag2)
			{
				foreach (Actor actor2 in actors)
				{
					if (IsHappyGhast(actor2) && !actor2.IsBaby && !(actor2.health == null) && actor2.health.IsAvailable)
					{
						float num3 = Vector3.Distance(feetPosition, actor2.health.FeetPosition);
						if (num3 < num2 && Visible(a, actor2.health.BodyBounds.center))
						{
							num2 = num3;
							actor = actor2;
						}
					}
				}
			}
			if (flag2 || actor != null)
			{
				a.Goal = (flag2 ? "ghastling_follow_player" : "ghastling_follow_adult");
				Vector3 vector2 = (flag2 ? base.transform.position : actor.health.FeetPosition);
				vector = vector2 + Vector3.up * (flag2 ? motor.EyeHeight : 2.6f) * unitsPerBlock;
				num = 1.1f;
				flag = Vector3.Distance(feetPosition, vector2) >= 3f * unitsPerBlock;
			}
			else
			{
				a.Goal = "ghastling_fly_stroll";
				if (!a.happyWanted || Vector3.Distance(feetPosition, a.happyTarget) < unitsPerBlock)
				{
					a.happyTarget = HappyRandomTarget(a, 10f, careful: false);
					a.happyWanted = true;
				}
				vector = a.happyTarget;
				flag = true;
			}
		}
		if (!flag)
		{
			return Vector3.zero;
		}
		vector = GhastlingPathTarget(a, vector);
		Vector3 vector3 = (vector - feetPosition) / unitsPerBlock;
		if (vector3.sqrMagnitude < 2.5000003E-07f)
		{
			return Vector3.zero;
		}
		float y = Mathf.MoveTowardsAngle(a.health.transform.eulerAngles.y, Mathf.Atan2(vector3.x, vector3.z) * 57.29578f, 90f);
		a.health.transform.rotation = Quaternion.Euler(0f, y, 0f);
		Vector3 vector4 = Quaternion.Euler(0f, y, 0f) * new Vector3(0f, (vector3.y > 0f) ? (0.05f * num) : (-0.05f * num), 0.05f * num);
		if (SampleMobFluid(a.health.BodyBounds).kind != null && UnityEngine.Random.value < 0.8f)
		{
			a.specialVelocity.y += 0.04f;
		}
		return vector4 * (1f / 12f);
	}

	private Vector3 HappyRandomTarget(Actor a, float range, bool careful)
	{
		Vector3 feetPosition = a.health.FeetPosition;
		float unitsPerBlock = motor.unitsPerBlock;
		float num = ((a.IsBaby || a.happyHarness != null) ? 32 : 64);
		Vector3 vector = feetPosition;
		for (int i = 0; i < 64; i++)
		{
			Vector3 vector2 = feetPosition + new Vector3(UnityEngine.Random.Range(0f - range, range), UnityEngine.Random.Range(0f - range, range), UnityEngine.Random.Range(0f - range, range)) * unitsPerBlock;
			if (!a.happyHomeSet || !(Vector3.Distance(vector2, a.happyHome) > num * unitsPerBlock))
			{
				vector = vector2;
				if (HappyClearPath(a, feetPosition, vector2, careful) && (!careful || HappyNearTerrain(vector2, 16f * unitsPerBlock)))
				{
					return vector2;
				}
			}
		}
		if (!HappyClearPath(a, feetPosition, vector, careful))
		{
			return feetPosition;
		}
		return vector;
	}

	private bool HappyNearTerrain(Vector3 point, float range)
	{
		Vector3[] array = new Vector3[6]
		{
			Vector3.up,
			Vector3.down,
			Vector3.left,
			Vector3.right,
			Vector3.forward,
			Vector3.back
		};
		foreach (Vector3 direction in array)
		{
			if (Physics.Raycast(point, direction, range, -1, QueryTriggerInteraction.Ignore))
			{
				return true;
			}
		}
		return false;
	}

	private DBox HappyBounds(Actor a, Vector3 feet)
	{
		double num = (a.IsBaby ? 0.95 : 4.0);
		double y = (a.IsBaby ? 0.95 : 4.0);
		DVec dVec = motor.ToBlocks(feet);
		return new DBox(dVec + new DVec((0.0 - num) / 2.0, 0.0, (0.0 - num) / 2.0), dVec + new DVec(num / 2.0, y, num / 2.0));
	}

	private void HappyShapes(Actor a, DBox region)
	{
		shapes.Clear();
		Actor actor = happyCollisionExcluded;
		happyCollisionExcluded = a;
		try
		{
			motor.World.GetShapes(region, shapes);
		}
		finally
		{
			happyCollisionExcluded = actor;
		}
	}

	private bool HappyClearPath(Actor a, Vector3 from, Vector3 to, bool careful)
	{
		if (motor.World == null)
		{
			return false;
		}
		DBox dBox = HappyBounds(a, from);
		DVec d = motor.ToBlocks(to - from);
		HappyShapes(a, dBox.Expand(d));
		Vector3 origin = motor.ToWorld((dBox.min + dBox.max) * 0.5);
		Vector3 vector = motor.ToWorld((dBox.max - dBox.min) * 0.5);
		Vector3 vector2 = to - from;
		float magnitude = vector2.magnitude;
		Ray ray = new Ray(origin, ((double)magnitude > 1E-08) ? (vector2 / magnitude) : Vector3.forward);
		foreach (DBox shape in shapes)
		{
			if (!dBox.Deflate(1E-07).Intersects(shape))
			{
				Bounds bounds = new Bounds(motor.ToWorld((shape.min + shape.max) * 0.5), motor.ToWorld(shape.max - shape.min) + vector * 2f);
				if ((double)magnitude > 1E-08 && bounds.IntersectRay(ray, out var distance) && (double)distance < (double)magnitude - 1E-05)
				{
					return false;
				}
			}
		}
		if (!careful)
		{
			return true;
		}
		DBox dBox2 = dBox.Move(d);
		DVec dVec = new DVec(1.0, 1.0, 1.0);
		DBox region = new DBox(dBox2.min - dVec, dBox2.max + dVec);
		HappyShapes(a, region);
		foreach (DBox shape2 in shapes)
		{
			if (shape2.Intersects(region.Deflate(1E-06)))
			{
				return false;
			}
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		MinecraftFluids component2 = GetComponent<MinecraftFluids>();
		Vector3Int vector3Int = new Vector3Int((int)Math.Floor(region.min.x), (int)Math.Floor(region.min.y), (int)Math.Floor(region.min.z));
		Vector3Int vector3Int2 = new Vector3Int((int)Math.Floor(region.max.x), (int)Math.Floor(region.max.y), (int)Math.Floor(region.max.z));
		for (int i = vector3Int.x; i <= vector3Int2.x; i++)
		{
			for (int j = vector3Int.y; j <= vector3Int2.y; j++)
			{
				for (int k = vector3Int.z; k <= vector3Int2.z; k++)
				{
					Vector3Int cell = new Vector3Int(i, j, k);
					MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(cell);
					if (minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "happy_ghast_avoids"))
					{
						return false;
					}
					if (component2 != null && !component2.At(cell).Empty)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private void MoveHappyGhast(Actor a, Vector3 acceleration)
	{
		if (motor.World != null)
		{
			PrepareMotion(a);
			DBox motionBox = a.motionBox;
			MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
			a.FluidKind = mobFluid.kind;
			a.FluidDepth = (float)mobFluid.depth;
			a.specialVelocity += acceleration;
			a.specialVelocity += new Vector3((float)mobFluid.flow.x, (float)mobFluid.flow.y, (float)mobFluid.flow.z);
			DVec dVec = new DVec(a.specialVelocity.x, a.specialVelocity.y, a.specialVelocity.z);
			HappyShapes(a, motionBox.Expand(dVec));
			DVec dVec2 = MinecraftPhysics.Resolve(motionBox, dVec, shapes);
			if (Math.Abs(dVec2.x - dVec.x) > 1E-07)
			{
				a.specialVelocity.x = 0f;
			}
			if (Math.Abs(dVec2.y - dVec.y) > 1E-07)
			{
				a.specialVelocity.y = 0f;
			}
			if (Math.Abs(dVec2.z - dVec.z) > 1E-07)
			{
				a.specialVelocity.z = 0f;
			}
			a.grounded = dVec.y < 0.0 && dVec2.y != dVec.y;
			a.motionPosition += dVec2;
			a.motionBox = motionBox.Move(dVec2);
			a.health.transform.position = (a.lastMotionPosition = motor.ToWorld(a.motionPosition));
			a.specialVelocity *= ((mobFluid.kind == "water") ? 0.8f : ((mobFluid.kind == "lava") ? 0.5f : 0.91f));
			if (Mathf.Abs(a.specialVelocity.x) < 0.003f)
			{
				a.specialVelocity.x = 0f;
			}
			if (Mathf.Abs(a.specialVelocity.y) < 0.003f)
			{
				a.specialVelocity.y = 0f;
			}
			if (Mathf.Abs(a.specialVelocity.z) < 0.003f)
			{
				a.specialVelocity.z = 0f;
			}
		}
	}

	public bool MountHappyGhast(Actor a)
	{
		if (!active || !IsHappyGhast(a) || a.IsBaby || a.health == null || !a.health.IsAvailable || a.happyHarness == null || a.HappyPassengerCount >= 4 || manager.isSpectator || stats.IsDead || (a == happyLastDismounted && a.age < happyPlayerBoardingUntil))
		{
			return false;
		}
		if (riddenHappyGhast != null)
		{
			DismountHappyGhast();
		}
		DismountAnimal();
		DismountLlama();
		GetComponent<MinecraftCushions>()?.Dismount();
		GetComponent<MinecraftBoats>()?.Dismount();
		GetComponent<MinecraftRails>()?.Dismount();
		bool num = !a.HappyHasPassengers;
		a.happyPassengers.Insert(0, new HappyPassenger
		{
			player = true
		});
		riddenHappyGhast = a;
		a.happyStillTicks = (PlayerAboveHappyGhast(a) ? Mathf.Min(a.happyStillTicks, 10) : 0);
		if (num)
		{
			MinecraftAudio.PlayAt("entity.happy_ghast.harness_goggles_down", a.health.FeetPosition);
		}
		PositionHappyPassengers(a);
		return true;
	}

	public bool MountHappyGhastNpc(Actor a, MinecraftNpcHealth npc)
	{
		if (!active || !IsHappyGhast(a) || a.IsBaby || a.health == null || !a.health.IsAvailable || a.HappyPassengerCount >= 4 || npc == null || !npc.IsAvailable || npc.IsMounted || npc == a.health || npc.EntityId == "minecraft:warden" || IsBoss(npc.EntityId))
		{
			return false;
		}
		MinecraftNpcHealth ancestor = a.health;
		for (int i = 0; i < actors.Count; i++)
		{
			Actor actor = actors.FirstOrDefault((Actor v) => v.happyPassengers.Any((HappyPassenger p) => !p.player && p.npc == ancestor));
			if (actor == null)
			{
				break;
			}
			if (actor.health == npc)
			{
				return false;
			}
			ancestor = actor.health;
		}
		HappyPassenger happyPassenger = new HappyPassenger
		{
			npc = npc,
			feetOffset = npc.transform.position.y - npc.FeetPosition.y,
			initialFeet = npc.FeetPosition
		};
		npc.IsMounted = true;
		MinecraftEntityPose[] componentsInChildren = npc.GetComponentsInChildren<MinecraftEntityPose>(includeInactive: true);
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			componentsInChildren[j].SetSeated(value: true);
		}
		MonoBehaviour[] componentsInChildren2 = npc.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren2)
		{
			if (!(monoBehaviour == npc) && !(monoBehaviour is Billboard) && !(monoBehaviour is MinecraftEntityPose) && !(monoBehaviour is MinecraftCommandEntity) && !(monoBehaviour.GetType().Assembly != typeof(MinecraftNpcHealth).Assembly))
			{
				happyPassenger.behaviours[monoBehaviour] = monoBehaviour.enabled;
				monoBehaviour.enabled = false;
			}
		}
		happyPassenger.agent = npc.GetComponent<NavMeshAgent>();
		if (happyPassenger.agent != null)
		{
			happyPassenger.agentEnabled = happyPassenger.agent.enabled;
			happyPassenger.hadPath = happyPassenger.agent.enabled && happyPassenger.agent.isOnNavMesh && happyPassenger.agent.hasPath;
			if (happyPassenger.agent.enabled && happyPassenger.agent.isOnNavMesh)
			{
				happyPassenger.destination = happyPassenger.agent.destination;
				happyPassenger.stopped = happyPassenger.agent.isStopped;
			}
			happyPassenger.agent.enabled = false;
		}
		bool num = !a.HappyHasPassengers;
		a.happyPassengers.Add(happyPassenger);
		if (num)
		{
			MinecraftAudio.PlayAt("entity.happy_ghast.harness_goggles_down", a.health.FeetPosition);
		}
		PositionHappyPassengers(a);
		return true;
	}

	public void DismountHappyGhast()
	{
		if (riddenHappyGhast != null)
		{
			Actor actor = riddenHappyGhast;
			HappyPassenger happyPassenger = actor.happyPassengers.FirstOrDefault((HappyPassenger v) => v.player);
			if (happyPassenger != null)
			{
				DismountHappyPassenger(actor, happyPassenger);
			}
			else
			{
				riddenHappyGhast = null;
			}
		}
	}

	public bool DismountHappyGhastNpc(MinecraftNpcHealth npc)
	{
		foreach (Actor actor in actors)
		{
			HappyPassenger happyPassenger = actor.happyPassengers.FirstOrDefault((HappyPassenger v) => !v.player && v.npc == npc);
			if (happyPassenger != null)
			{
				DismountHappyPassenger(actor, happyPassenger);
				return true;
			}
		}
		return false;
	}

	private void DismountHappyPassenger(Actor a, HappyPassenger p)
	{
		a.happyPassengers.Remove(p);
		Vector3 vector = ((a.health != null) ? (a.health.FeetPosition + Vector3.up * a.Height * motor.unitsPerBlock) : base.transform.position);
		if (p.player)
		{
			riddenHappyGhast = null;
			happyLastDismounted = a;
			happyPlayerBoardingUntil = a.age + 60;
			motor.SetRidingPosition(vector);
		}
		else if (p.npc != null)
		{
			p.npc.IsMounted = false;
			p.npc.TeleportFeet(vector);
			MinecraftEntityPose[] componentsInChildren = p.npc.GetComponentsInChildren<MinecraftEntityPose>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetSeated(value: false);
			}
			if (!p.npc.IsDead && !p.npc.IsRuntimeSpawned)
			{
				p.npc.IsMounted = true;
				Bounds bodyBounds = p.npc.BodyBounds;
				happyDetachedNpcs.Add(new HappyDetachedNpc
				{
					passenger = p,
					feet = motor.ToBlocks(vector),
					box = new DBox(motor.ToBlocks(bodyBounds.min), motor.ToBlocks(bodyBounds.max))
				});
			}
			else
			{
				RestoreHappyNpc(p);
			}
		}
		a.happyStillTicks = 10;
		if (!a.HappyHasPassengers)
		{
			a.happyHomeSet = false;
			if (a.health != null)
			{
				MinecraftAudio.PlayAt("entity.happy_ghast.harness_goggles_up", a.health.FeetPosition);
			}
		}
	}

	public void RemoveHappyGhastPassengers(Actor a)
	{
		if (a != null)
		{
			HappyPassenger[] array = a.happyPassengers.ToArray();
			foreach (HappyPassenger p in array)
			{
				DismountHappyPassenger(a, p);
			}
			if (a.health != null && a.health.IsDead && a.happyHarness != null && MinecraftCommandRules.GetBool("mob_drops"))
			{
				MinecraftDroppedItem.SpawnAt(inventory, a.happyHarness, a.health.FeetPosition);
				a.happyHarness = null;
			}
		}
	}

	public void ClearHappyGhastPassengers()
	{
		foreach (Actor actor in actors)
		{
			RemoveHappyGhastPassengers(actor);
		}
		foreach (HappyDetachedNpc happyDetachedNpc in happyDetachedNpcs)
		{
			HappyPassenger passenger = happyDetachedNpc.passenger;
			if (passenger.npc != null && !passenger.npc.IsDead)
			{
				passenger.npc.TeleportFeet(passenger.initialFeet);
			}
			RestoreHappyNpc(passenger);
		}
		happyDetachedNpcs.Clear();
	}

	private void RestoreHappyNpc(HappyPassenger p)
	{
		if (p.npc == null)
		{
			return;
		}
		p.npc.IsMounted = false;
		if (p.npc.IsDead)
		{
			return;
		}
		foreach (KeyValuePair<Behaviour, bool> behaviour in p.behaviours)
		{
			if (behaviour.Key != null)
			{
				behaviour.Key.enabled = behaviour.Value;
			}
		}
		if (p.agent == null || !p.agentEnabled)
		{
			return;
		}
		if (p.npc.GetComponent<MinecraftNativeNpcClone>() != null)
		{
			p.agent.enabled = false;
			return;
		}
		NavMeshQueryFilter navMeshQueryFilter = default(NavMeshQueryFilter);
		navMeshQueryFilter.agentTypeID = p.agent.agentTypeID;
		navMeshQueryFilter.areaMask = p.agent.areaMask;
		NavMeshQueryFilter filter = navMeshQueryFilter;
		if (!NavMesh.SamplePosition(p.npc.FeetPosition, out var hit, motor.unitsPerBlock * 0.5f, filter) || Mathf.Abs(hit.position.y - p.npc.FeetPosition.y) > motor.unitsPerBlock * 0.12f)
		{
			return;
		}
		p.agent.enabled = true;
		if (p.agent.isOnNavMesh)
		{
			p.agent.Warp(p.npc.transform.position);
			if (p.hadPath)
			{
				p.agent.SetDestination(p.destination);
			}
			else
			{
				p.agent.ResetPath();
			}
			p.agent.isStopped = p.stopped;
		}
	}

	public void TickHappyGhastPassengers()
	{
		if (!active || manager.WorldPaused || motor.World == null)
		{
			return;
		}
		for (int num = happyDetachedNpcs.Count - 1; num >= 0; num--)
		{
			HappyDetachedNpc happyDetachedNpc = happyDetachedNpcs[num];
			HappyPassenger passenger = happyDetachedNpc.passenger;
			if (passenger.npc == null || passenger.npc.IsDead || !passenger.npc.gameObject.activeInHierarchy)
			{
				RestoreHappyNpc(passenger);
				happyDetachedNpcs.RemoveAt(num);
			}
			else
			{
				happyDetachedNpc.age++;
				DVec velocity = happyDetachedNpc.velocity;
				shapes.Clear();
				motor.World.GetShapes(happyDetachedNpc.box.Expand(velocity), shapes);
				DVec dVec = MinecraftPhysics.Resolve(happyDetachedNpc.box, velocity, shapes);
				bool num2 = velocity.y < 0.0 && dVec.y != velocity.y;
				if (dVec.y < 0.0)
				{
					happyDetachedNpc.fallDistance -= (float)dVec.y;
				}
				happyDetachedNpc.feet += dVec;
				happyDetachedNpc.box = happyDetachedNpc.box.Move(dVec);
				Vector3 vector = motor.ToWorld(happyDetachedNpc.feet);
				passenger.npc.transform.position = vector + Vector3.up * passenger.feetOffset;
				if (dVec.x != velocity.x)
				{
					happyDetachedNpc.velocity.x = 0.0;
				}
				if (dVec.z != velocity.z)
				{
					happyDetachedNpc.velocity.z = 0.0;
				}
				if (dVec.y != velocity.y)
				{
					happyDetachedNpc.velocity.y = 0.0;
				}
				MobFluid mobFluid = SampleMobFluid(passenger.npc.BodyBounds);
				if (mobFluid.kind == "water")
				{
					happyDetachedNpc.fallDistance = 0f;
					happyDetachedNpc.velocity = (happyDetachedNpc.velocity + mobFluid.flow).Multiply(0.8, 0.8, 0.8);
					happyDetachedNpc.velocity.y -= 0.005;
				}
				else
				{
					happyDetachedNpc.velocity.y -= 0.08;
					happyDetachedNpc.velocity = happyDetachedNpc.velocity.Multiply(0.91, 0.98, 0.91);
				}
				if (happyDetachedNpc.feet.y < -64.0 && happyDetachedNpc.age % 10 == 0)
				{
					passenger.npc.DamageByType(4f, null, "minecraft:out_of_world", playerSource: false);
				}
				if (num2)
				{
					if (happyDetachedNpc.fallDistance > 3f)
					{
						passenger.npc.DamageByType(Mathf.Ceil(happyDetachedNpc.fallDistance - 3f), null, "minecraft:fall", playerSource: false);
					}
					happyDetachedNpc.fallDistance = 0f;
					bool flag;
					if (passenger.agent != null && passenger.agentEnabled)
					{
						NavMeshQueryFilter navMeshQueryFilter = default(NavMeshQueryFilter);
						navMeshQueryFilter.agentTypeID = passenger.agent.agentTypeID;
						navMeshQueryFilter.areaMask = passenger.agent.areaMask;
						NavMeshQueryFilter filter = navMeshQueryFilter;
						flag = NavMesh.SamplePosition(vector, out var hit, motor.unitsPerBlock * 0.5f, filter) && Mathf.Abs(hit.position.y - vector.y) <= motor.unitsPerBlock * 0.12f;
					}
					else
					{
						flag = false;
						RaycastHit[] array = Physics.RaycastAll(vector + Vector3.up * 0.05f * motor.unitsPerBlock, Vector3.down, 0.15f * motor.unitsPerBlock, -1, QueryTriggerInteraction.Ignore);
						for (int i = 0; i < array.Length; i++)
						{
							RaycastHit raycastHit = array[i];
							if (!motor.IsSelf(raycastHit.collider) && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null)
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						passenger.npc.TeleportFeet(vector);
						RestoreHappyNpc(passenger);
						happyDetachedNpcs.RemoveAt(num);
					}
				}
			}
		}
	}

	private static Vector3 HappySeatOffset(int index)
	{
		return index switch
		{
			0 => new Vector3(0f, 4f, 1.7f), 
			1 => new Vector3(-1.7f, 4f, 0f), 
			2 => new Vector3(0f, 4f, -1.7f), 
			_ => new Vector3(1.7f, 4f, 0f), 
		};
	}

	private void PositionHappyPassengers(Actor a)
	{
		for (int num = a.happyPassengers.Count - 1; num >= 0; num--)
		{
			HappyPassenger happyPassenger = a.happyPassengers[num];
			if (!happyPassenger.player && (happyPassenger.npc == null || happyPassenger.npc.IsDead || !happyPassenger.npc.gameObject.activeInHierarchy))
			{
				DismountHappyPassenger(a, happyPassenger);
			}
			else
			{
				Vector3 vector = HappySeatOffset(num);
				float y = a.health.transform.eulerAngles.y;
				if (happyPassenger.player)
				{
					vector.y -= 0.6f;
				}
				else if (happyPassenger.npc.EntityId == "minecraft:zombie" || happyPassenger.npc.EntityId == "minecraft:skeleton" || happyPassenger.npc.EntityId == "minecraft:villager")
				{
					vector.y -= 0.7f;
				}
				else if (happyPassenger.npc.EntityId == "minecraft:ghast" || happyPassenger.npc.EntityId == "minecraft:happy_ghast")
				{
					vector.y += 0.5f;
				}
				Vector3 vector2 = a.health.FeetPosition + Quaternion.Euler(0f, y, 0f) * vector * motor.unitsPerBlock;
				if (happyPassenger.player)
				{
					motor.SetRidingPosition(vector2);
				}
				else
				{
					happyPassenger.npc.transform.position = vector2 + Vector3.up * happyPassenger.feetOffset;
					happyPassenger.npc.transform.rotation = Quaternion.Euler(0f, y + (float)(num * 90), 0f);
				}
			}
		}
	}

	public void UpdateHappyGhastRiderPosition()
	{
		if (IsRidingHappyGhast)
		{
			PositionHappyPassengers(riddenHappyGhast);
		}
	}

	public void AppendHappyGhastCollision(DBox region, List<DBox> output)
	{
		if (!active || motor == null)
		{
			return;
		}
		foreach (Actor actor in actors)
		{
			if (IsHappyGhast(actor) && !actor.IsBaby && actor != happyCollisionExcluded && !(actor.health == null) && actor.health.IsAvailable)
			{
				DBox dBox = HappyBounds(actor, actor.health.FeetPosition);
				bool flag = region.min.y >= dBox.max.y - 0.0001;
				if ((actor.HappyStill || flag || (happyCollisionExcluded != null && actor.HappyHasPassengers)) && region.Intersects(dBox))
				{
					output.Add(dBox);
				}
			}
		}
	}

	private void RenderHappyGhast(Actor a, float alpha)
	{
		if (!IsHappyGhast(a) || a.pose == null)
		{
			return;
		}
		if (a.happyBody == null)
		{
			Transform[] componentsInChildren = a.pose.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.name == "body")
				{
					a.happyBody = transform;
					break;
				}
			}
		}
		if (a.happyBody != null)
		{
			a.happyBody.localScale = Vector3.one * ((a.happyHarness != null) ? 0.9375f : 1f);
			for (int j = 0; j < 9; j++)
			{
				Transform transform2 = a.happyBody.Find("tentacle" + j);
				if (transform2 != null)
				{
					transform2.localRotation = Quaternion.Euler((0.2f * Mathf.Sin(((float)(a.age - 1) + alpha) * 0.3f + (float)j) + 0.4f) * 57.29578f, 0f, 0f);
				}
			}
		}
		if (a.happyGoggles != null)
		{
			a.happyGoggles.localPosition = a.happyGogglesPosition + (a.HappyHasPassengers ? Vector3.zero : (Vector3.up * 5f / 16f));
			a.happyGoggles.localRotation = Quaternion.Euler(a.HappyHasPassengers ? 0f : (-45.000103f), 0f, 0f);
		}
	}

	private Vector3 GhastlingPathTarget(Actor a, Vector3 destination)
	{
		Vector3 feetPosition = a.health.FeetPosition;
		float unitsPerBlock = motor.unitsPerBlock;
		if (HappyClearPath(a, feetPosition, destination, careful: false))
		{
			a.happyPath.Clear();
			return destination;
		}
		if (--a.happyPathTicks <= 0 || (a.happyPathGoal - destination).sqrMagnitude > 4f * unitsPerBlock * unitsPerBlock)
		{
			a.happyPathTicks = 20;
			a.happyPathGoal = destination;
			a.happyPathIndex = 0;
			a.happyPath.Clear();
			Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(feetPosition);
			Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(destination);
			List<GhastlingNode> list = new List<GhastlingNode>();
			Dictionary<Vector3Int, GhastlingNode> dictionary = new Dictionary<Vector3Int, GhastlingNode>();
			HashSet<Vector3Int> hashSet = new HashSet<Vector3Int>();
			GhastlingNode ghastlingNode = new GhastlingNode
			{
				cell = vector3Int,
				g = 0f,
				f = Vector3Int.Distance(vector3Int, vector3Int2)
			};
			list.Add(ghastlingNode);
			dictionary[vector3Int] = ghastlingNode;
			GhastlingNode ghastlingNode2 = ghastlingNode;
			int num = 768;
			while (list.Count > 0 && num-- > 0)
			{
				int index = 0;
				for (int i = 1; i < list.Count; i++)
				{
					if (list[i].f < list[index].f)
					{
						index = i;
					}
				}
				GhastlingNode ghastlingNode3 = list[index];
				list.RemoveAt(index);
				hashSet.Add(ghastlingNode3.cell);
				if (Vector3Int.Distance(ghastlingNode3.cell, vector3Int2) < Vector3Int.Distance(ghastlingNode2.cell, vector3Int2))
				{
					ghastlingNode2 = ghastlingNode3;
				}
				if (ghastlingNode3.cell == vector3Int2)
				{
					ghastlingNode2 = ghastlingNode3;
					break;
				}
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						for (int l = -1; l <= 1; l++)
						{
							if (j == 0 && k == 0 && l == 0)
							{
								continue;
							}
							Vector3Int vector3Int3 = ghastlingNode3.cell + new Vector3Int(j, k, l);
							if (hashSet.Contains(vector3Int3) || Vector3Int.Distance(vector3Int, vector3Int3) > 48f)
							{
								continue;
							}
							Vector3 vector = HappyPathPoint(ghastlingNode3.cell);
							Vector3 to = HappyPathPoint(vector3Int3);
							if (!HappyClearPath(a, (ghastlingNode3 == ghastlingNode) ? feetPosition : vector, to, careful: false))
							{
								continue;
							}
							float num2 = ghastlingNode3.g + Mathf.Sqrt(j * j + k * k + l * l);
							if (dictionary.TryGetValue(vector3Int3, out var value))
							{
								if (!(num2 >= value.g))
								{
									value.g = num2;
									value.f = num2 + Vector3Int.Distance(vector3Int3, vector3Int2) * 1.5f;
									value.parent = ghastlingNode3;
								}
							}
							else
							{
								value = (dictionary[vector3Int3] = new GhastlingNode
								{
									cell = vector3Int3,
									g = num2,
									f = num2 + Vector3Int.Distance(vector3Int3, vector3Int2) * 1.5f,
									parent = ghastlingNode3
								});
								list.Add(value);
							}
						}
					}
				}
			}
			GhastlingNode ghastlingNode5 = ghastlingNode2;
			while (ghastlingNode5 != null && ghastlingNode5 != ghastlingNode)
			{
				a.happyPath.Add(HappyPathPoint(ghastlingNode5.cell));
				ghastlingNode5 = ghastlingNode5.parent;
			}
			a.happyPath.Reverse();
		}
		while (a.happyPathIndex < a.happyPath.Count && (a.happyPath[a.happyPathIndex] - feetPosition).sqrMagnitude < 0.25f * unitsPerBlock * unitsPerBlock)
		{
			a.happyPathIndex++;
		}
		if (a.happyPathIndex >= a.happyPath.Count)
		{
			return feetPosition;
		}
		return a.happyPath[a.happyPathIndex];
	}

	private static Vector3 HappyPathPoint(Vector3Int cell)
	{
		return MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * 2.5f;
	}

	private void UpdateMobHeadLook(Actor actor, Vector3? target, float turnSpeed = 10f)
	{
		float target2 = 0f;
		if (target.HasValue)
		{
			Vector3 vector = target.Value - actor.health.FeetPosition;
			if (vector.x * vector.x + vector.z * vector.z > 1E-08f)
			{
				target2 = Mathf.Clamp(Mathf.DeltaAngle(actor.health.transform.eulerAngles.y, Mathf.Atan2(vector.x, vector.z) * 57.29578f), -75f, 75f);
			}
		}
		actor.headYaw = Mathf.DeltaAngle(0f, Mathf.MoveTowardsAngle(actor.headYaw, target2, turnSpeed));
	}

	private void SettleIdleHeadBody(Actor actor)
	{
		if (actor.NativeClone != null || actor.CommandNoAI || actor.health.IsMounted)
		{
			return;
		}
		string id = actor.definition.id;
		switch (id)
		{
		case "minecraft:shulker":
			break;
		case "minecraft:ender_dragon":
			break;
		case "minecraft:wither":
			break;
		case "minecraft:ghast":
			break;
		case "minecraft:happy_ghast":
			break;
		case "minecraft:phantom":
			break;
		case "minecraft:creaking":
			if (!actor.CreakingCanMove)
			{
				break;
			}
			goto default;
		default:
		{
			if ((id == "minecraft:armadillo" && actor.armadilloState != "idle") || (IsCamel(id) && actor.camelSitting))
			{
				break;
			}
			foreach (HappyPassenger animalPassenger in actor.animalPassengers)
			{
				if (animalPassenger.npc != null)
				{
					return;
				}
			}
			float y = actor.health.transform.eulerAngles.y;
			float num = y + Mathf.DeltaAngle(0f, actor.headYaw);
			Vector3 vector = (actor.health.transform.position - actor.renderPrevious) / motor.unitsPerBlock;
			if (vector.x * vector.x + vector.z * vector.z > 2.5000003E-07f)
			{
				actor.headBodyReady = true;
				actor.headStableTicks = 0;
				actor.lastStableHeadWorldYaw = num;
				actor.headYaw = Mathf.Clamp(Mathf.DeltaAngle(y, num), -75f, 75f);
				break;
			}
			if (!actor.headBodyReady)
			{
				actor.headBodyReady = true;
				actor.headStableTicks = 0;
				actor.lastStableHeadWorldYaw = num;
			}
			float num2 = 75f;
			if (Mathf.Abs(Mathf.DeltaAngle(actor.lastStableHeadWorldYaw, num)) > 15f)
			{
				actor.headStableTicks = 0;
				actor.lastStableHeadWorldYaw = num;
			}
			else if (++actor.headStableTicks > 10)
			{
				num2 *= 1f - Mathf.Clamp01((float)(actor.headStableTicks - 10) / 10f);
			}
			float value = Mathf.DeltaAngle(y, num);
			float num3 = num - Mathf.Clamp(value, 0f - num2, num2);
			actor.health.transform.rotation = Quaternion.Euler(0f, num3, 0f);
			actor.headYaw = Mathf.DeltaAngle(num3, num);
			break;
		}
		}
	}

	public static bool IsHoglin(string id)
	{
		if (!(id == "minecraft:hoglin"))
		{
			return id == "minecraft:zoglin";
		}
		return true;
	}

	private void InitializeHoglin(Actor a, bool initialize)
	{
		if (IsHoglin(a.definition.id))
		{
			a.health.knockbackResistance = 0.6f;
			if (initialize && UnityEngine.Random.value < 0.2f)
			{
				SetBaby(a, baby: true);
			}
		}
	}

	public void SetHoglinData(Actor a, bool? immuneToZombification = null, bool? cannotBeHunted = null, int? timeInOverworld = null)
	{
		if (a != null && !(a.definition.id != "minecraft:hoglin"))
		{
			if (immuneToZombification.HasValue)
			{
				a.hoglinImmune = immuneToZombification.Value;
			}
			if (cannotBeHunted.HasValue)
			{
				a.hoglinCannotBeHunted = cannotBeHunted.Value;
			}
			if (timeInOverworld.HasValue)
			{
				a.hoglinConversionTicks = Math.Max(0, timeInOverworld.Value);
			}
		}
	}

	private void HoglinAgeState(Actor a)
	{
		if (IsHoglin(a.definition.id))
		{
			a.health.attackDamage = (a.IsBaby ? 0.5f : 6f);
			a.health.experienceReward = ((a.definition.id == "minecraft:hoglin" && a.IsBaby) ? 3 : 5);
		}
	}

	private void HoglinAcquire(Actor a, bool player, MinecraftNpcHealth target)
	{
		SetRetaliationTarget(a, player ? null : CompanionTarget(target), player);
		a.hoglinTargetTicks = 200;
		a.animalLoveTicks = 0;
		a.animalPartner = null;
		Sound(a, "angry");
	}

	public void OnHoglinDamaged(MinecraftNpcHealth victim, Vector3? source, bool player, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(victim);
		if (actor == null || !IsHoglin(actor.definition.id) || !source.HasValue || (!player && (attacker == null || attacker == victim || !attacker.IsAvailable)))
		{
			return;
		}
		actor.hoglinPacified = 0;
		actor.animalLoveTicks = 0;
		actor.animalPartner = null;
		if (actor.definition.id == "minecraft:hoglin" && actor.IsBaby)
		{
			actor.hoglinRetreatTicks = UnityEngine.Random.Range(100, 401);
			actor.hoglinRetreatPlayer = player;
			actor.hoglinRetreatTarget = attacker;
			ClearCompanionTarget(actor);
			Sound(actor, "retreat");
		}
		else
		{
			if (actor.definition.id == "minecraft:hoglin" && attacker != null && attacker.EntityId == "minecraft:hoglin")
			{
				return;
			}
			Vector3 vector = (player ? base.transform.position : attacker.FeetPosition);
			Vector3 a = (actor.HasPlayerTarget ? base.transform.position : ((actor.mobTarget != null && actor.mobTarget.health != null) ? actor.mobTarget.health.FeetPosition : vector));
			if (Vector3.Distance(vector, victim.FeetPosition) > Vector3.Distance(a, victim.FeetPosition) + 4f * motor.unitsPerBlock)
			{
				return;
			}
			HoglinAcquire(actor, player, attacker);
			if (!(actor.definition.id == "minecraft:hoglin"))
			{
				return;
			}
			foreach (Actor actor2 in actors)
			{
				if (actor2 != actor && !(actor2.definition.id != "minecraft:hoglin") && !actor2.IsBaby && actor2.hoglinPacified <= 0 && !(actor2.health == null) && actor2.health.IsAvailable && !((actor2.health.FeetPosition - victim.FeetPosition).sqrMagnitude > 256f * motor.unitsPerBlock * motor.unitsPerBlock) && Visible(actor, actor2.health.BodyBounds.center))
				{
					float num = Vector3.Distance(actor2.health.FeetPosition, vector);
					float num2 = (actor2.HasPlayerTarget ? Vector3.Distance(actor2.health.FeetPosition, base.transform.position) : ((actor2.mobTarget != null && actor2.mobTarget.health != null) ? Vector3.Distance(actor2.health.FeetPosition, actor2.mobTarget.health.FeetPosition) : float.MaxValue));
					if (num <= num2)
					{
						HoglinAcquire(actor2, player, attacker);
					}
				}
			}
		}
	}

	private bool TickHoglin(Actor a)
	{
		if (!IsHoglin(a.definition.id))
		{
			return false;
		}
		bool flag = a.definition.id == "minecraft:zoglin";
		if (a.hoglinAttackTicks > 0)
		{
			a.hoglinAttackTicks--;
		}
		HoglinAgeState(a);
		if (!flag)
		{
			if (a.hoglinImmune)
			{
				a.hoglinConversionTicks = 0;
			}
			else if (++a.hoglinConversionTicks > 300)
			{
				if (actors.Count((Actor n) => n.health != null && !n.health.IsDead) >= 256)
				{
					return HoglinMoveOnly(a);
				}
				Actor actor = ConvertSimpleMob(a, "minecraft:zoglin", cured: false);
				if (actor != null)
				{
					actor.health.GiveEffect("nausea", 200, 0);
					MinecraftAudio.PlayAt("entity.hoglin.converted_to_zombified", actor.health.FeetPosition);
				}
				return true;
			}
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return true;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feet = a.health.FeetPosition;
		float num = Vector3.Distance(feet, base.transform.position) / unitsPerBlock;
		if (a.hoglinPacified > 0)
		{
			a.hoglinPacified--;
		}
		if (--a.hoglinSensorTicks <= 0)
		{
			a.hoglinSensorTicks = 20;
			a.hoglinRepellent = null;
			if (!flag)
			{
				float num2 = float.MaxValue;
				foreach (MinecraftPlacedBlock placedBlock in GetComponent<MinecraftBlockWorld>().PlacedBlocks)
				{
					if (!(placedBlock == null) && MinecraftBlockCatalog.HasTag(placedBlock.blockId, "hoglin_repellents"))
					{
						Vector3 vector = MinecraftBlockWorld.CellOrigin(placedBlock.cell) + Vector3.one * 0.5f * unitsPerBlock;
						Vector3 vector2 = vector - feet;
						if (!(Mathf.Abs(vector2.x) > 8f * unitsPerBlock) && !(Mathf.Abs(vector2.z) > 8f * unitsPerBlock) && !(Mathf.Abs(vector2.y) > 4f * unitsPerBlock) && !(vector2.sqrMagnitude >= num2))
						{
							num2 = vector2.sqrMagnitude;
							a.hoglinRepellent = vector;
						}
					}
				}
				if (a.hoglinRepellent.HasValue)
				{
					a.hoglinPacified = 200;
					ClearCompanionTarget(a);
				}
			}
		}
		if (a.hoglinTargetTicks > 0 && --a.hoglinTargetTicks == 0)
		{
			ClearCompanionTarget(a);
		}
		if (a.HasPlayerTarget && (manager.isCreative || manager.isSpectator || stats.IsDead || num > 32f))
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable || (a.mobTarget.health.FeetPosition - feet).sqrMagnitude > 1024f * unitsPerBlock * unitsPerBlock))
		{
			a.mobTarget = null;
		}
		Vector3 desired = Vector3.zero;
		float modifier = 0.4f;
		bool look = false;
		if (!flag && AnimalBreedGoal(a, out desired))
		{
			modifier = 0.6f;
			ClearCompanionTarget(a);
		}
		else if (a.hoglinRepellent.HasValue && (a.hoglinRepellent.Value - feet).sqrMagnitude < 64f * unitsPerBlock * unitsPerBlock)
		{
			desired = CompanionAvoid(a, a.hoglinRepellent.Value);
			modifier = 1f;
		}
		else if (a.hoglinRetreatTicks > 0)
		{
			a.hoglinRetreatTicks--;
			Vector3? vector3 = (a.hoglinRetreatPlayer ? new Vector3?(base.transform.position) : ((a.hoglinRetreatTarget != null && a.hoglinRetreatTarget.IsAvailable) ? new Vector3?(a.hoglinRetreatTarget.FeetPosition) : null));
			if (vector3.HasValue && (vector3.Value - feet).sqrMagnitude < 225f * unitsPerBlock * unitsPerBlock)
			{
				desired = CompanionAvoid(a, vector3.Value);
				modifier = 1.3f;
			}
		}
		else
		{
			if (a.mobTarget == null && !a.HasPlayerTarget && a.hoglinPacified <= 0 && a.animalLoveTicks <= 0 && a.age % 20 == 0)
			{
				float num3 = 256f * unitsPerBlock * unitsPerBlock;
				if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && num < 16f && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock))
				{
					a.HasPlayerTarget = true;
					num3 = num * num * unitsPerBlock * unitsPerBlock;
				}
				if (flag)
				{
					foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
					{
						if (!(item == null) && !(item == a.health) && item.IsAvailable && !(item.EntityId == "minecraft:zoglin") && !(item.EntityId == "minecraft:creeper"))
						{
							float sqrMagnitude = (item.FeetPosition - feet).sqrMagnitude;
							if (sqrMagnitude < num3 && Visible(a, item.BodyBounds.center))
							{
								num3 = sqrMagnitude;
								a.mobTarget = CompanionTarget(item);
								a.HasPlayerTarget = false;
							}
						}
					}
				}
				if (a.HasPlayerTarget || a.mobTarget != null)
				{
					a.hoglinTargetTicks = 200;
					Sound(a, "angry");
				}
			}
			if (a.HasPlayerTarget || a.mobTarget != null)
			{
				SetGoal(a, "attack");
				modifier = 1f;
				Vector3 destination = (a.HasPlayerTarget ? base.transform.position : a.mobTarget.health.FeetPosition);
				desired = Direction(a, destination);
				bool num4 = (a.HasPlayerTarget ? WithinMeleeRange(a) : WithinCompanionMelee(a, a.mobTarget.health));
				if (num4)
				{
					desired = Vector3.zero;
				}
				if (num4 && a.attackCooldown == 0 && Visible(a, a.HasPlayerTarget ? (base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock) : a.mobTarget.health.BodyBounds.center))
				{
					a.hoglinAttackTicks = 10;
					a.attackCooldown = (a.IsBaby ? 15 : 40);
					Sound(a, "attack");
					float num5 = Mathf.Max(0f, (a.IsBaby ? 0.5f : 6f) + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)));
					float num6 = ((a.IsBaby || num5 < 1f) ? num5 : (num5 * 0.5f + (float)UnityEngine.Random.Range(0, (int)num5)));
					bool flag2 = a.HasPlayerTarget && combat.IsBlocking;
					bool flag3 = (a.HasPlayerTarget ? combat.ReceiveNpcAttack(a.health, num6) : a.mobTarget.health.DamageByType(num6, feet, "mob_attack", playerSource: false, a.health));
					if (!a.IsBaby && (flag3 || flag2))
					{
						HoglinThrow(a, a.HasPlayerTarget ? null : a.mobTarget.health);
					}
				}
			}
			else if (!flag && a.IsBaby)
			{
				Actor actor2 = (from n in actors
					where n.definition.id == "minecraft:hoglin" && !n.IsBaby && n.health != null && n.health.IsAvailable
					orderby (n.health.FeetPosition - feet).sqrMagnitude
					select n).FirstOrDefault();
				float num7 = ((actor2 != null) ? (Vector3.Distance(actor2.health.FeetPosition, feet) / unitsPerBlock) : 0f);
				if (actor2 != null && num7 >= 5f && num7 <= 16f)
				{
					SetGoal(a, "follow_parent");
					desired = Direction(a, actor2.health.FeetPosition);
					modifier = 0.6f;
				}
				else
				{
					desired = CompanionWander(a, a.age % 2 == 0, out look);
				}
			}
			else
			{
				desired = CompanionWander(a, a.age % 2 == 0, out look);
			}
		}
		CompanionMove(a, desired, modifier, look);
		TickCompanionAmbient(a, (a.HasPlayerTarget || a.mobTarget != null) ? "angry" : ((a.hoglinRepellent.HasValue || (!flag && a.hoglinConversionTicks > 0)) ? "retreat" : "ambient"));
		return true;
	}

	private bool HoglinMoveOnly(Actor a)
	{
		CompanionMove(a, Vector3.zero, 0f, look: false);
		return true;
	}

	private void HoglinThrow(Actor a, MinecraftNpcHealth victim)
	{
		float num = ((victim != null) ? victim.knockbackResistance : motor.attributes.knockbackResistance);
		float num2 = 1f - num;
		if (!(num2 <= 0f))
		{
			Vector3 vector = ((victim != null) ? victim.FeetPosition : base.transform.position) - a.health.FeetPosition;
			vector.y = 0f;
			vector.Normalize();
			float num3 = num2 * (UnityEngine.Random.value * 0.5f + 0.2f);
			vector = Quaternion.AngleAxis((float)UnityEngine.Random.Range(-10, 11) * 57.29578f, Vector3.up) * vector * num3;
			DVec dVec = new DVec(vector.x, num2 * UnityEngine.Random.value * 0.5f, vector.z);
			if (victim != null)
			{
				victim.Push(dVec);
			}
			else if (motor.Simulation != null)
			{
				motor.Simulation.velocity += dVec;
			}
		}
	}

	private bool DropHoglinLoot(Actor a)
	{
		if (!IsHoglin(a.definition.id))
		{
			return false;
		}
		int num = (a.health.RecentlyHitByPlayer ? (inventory.Held?.GetEnchantment("looting") ?? 0) : 0);
		if (a.definition.id == "minecraft:zoglin")
		{
			Drop(a, "rotten_flesh", UnityEngine.Random.Range(1, 4) + Mathf.RoundToInt(UnityEngine.Random.value * (float)num));
		}
		else if (!a.IsBaby)
		{
			bool flag = a.health.IsBurning || (a.health.RecentlyHitByPlayer && (inventory.Held?.GetEnchantment("fire_aspect") ?? 0) > 0);
			Drop(a, flag ? "cooked_porkchop" : "porkchop", UnityEngine.Random.Range(2, 5) + Mathf.RoundToInt(UnityEngine.Random.value * (float)num));
			Drop(a, "leather", UnityEngine.Random.Range(0, 2) + Mathf.RoundToInt(UnityEngine.Random.value * (float)num));
		}
		return true;
	}

	public void DismountForLeash(MinecraftNpcHealth health)
	{
		if (health == null)
		{
			return;
		}
		GetComponent<MinecraftBoats>()?.DismountNpc(health);
		DismountHappyGhastNpc(health);
		for (int num = happyDetachedNpcs.Count - 1; num >= 0; num--)
		{
			HappyDetachedNpc happyDetachedNpc = happyDetachedNpcs[num];
			if (!(happyDetachedNpc.passenger.npc != health))
			{
				happyDetachedNpcs.RemoveAt(num);
				health.IsMounted = false;
				health.ApplyLeashPull(happyDetachedNpc.velocity);
				leashDetachedPassengers.Add(happyDetachedNpc.passenger);
			}
		}
	}

	public void TickLeashPassengers()
	{
		for (int num = leashDetachedPassengers.Count - 1; num >= 0; num--)
		{
			HappyPassenger happyPassenger = leashDetachedPassengers[num];
			MinecraftNpcHealth npc = happyPassenger.npc;
			if (npc == null || npc.IsDead || !npc.gameObject.activeInHierarchy)
			{
				RestoreHappyNpc(happyPassenger);
				leashDetachedPassengers.RemoveAt(num);
			}
			else
			{
				if (npc.PhysicsOwnsMotion)
				{
					continue;
				}
				if (happyPassenger.agent != null && happyPassenger.agentEnabled)
				{
					NavMeshQueryFilter navMeshQueryFilter = default(NavMeshQueryFilter);
					navMeshQueryFilter.agentTypeID = happyPassenger.agent.agentTypeID;
					navMeshQueryFilter.areaMask = happyPassenger.agent.areaMask;
					NavMeshQueryFilter filter = navMeshQueryFilter;
					if (!NavMesh.SamplePosition(npc.FeetPosition, out var hit, motor.unitsPerBlock * 0.5f, filter) || Mathf.Abs(hit.position.y - npc.FeetPosition.y) > motor.unitsPerBlock * 0.12f)
					{
						continue;
					}
				}
				RestoreHappyNpc(happyPassenger);
				npc.ReleaseLeashMotion();
				leashDetachedPassengers.RemoveAt(num);
			}
		}
	}

	public void ClearLeashPassengers()
	{
		foreach (HappyPassenger leashDetachedPassenger in leashDetachedPassengers)
		{
			RestoreHappyNpc(leashDetachedPassenger);
			if (leashDetachedPassenger.npc != null)
			{
				leashDetachedPassenger.npc.ReleaseLeashMotion();
			}
		}
		leashDetachedPassengers.Clear();
	}

	public DVec LeashVelocity(MinecraftNpcHealth health)
	{
		Actor actor = FindActor(health);
		if (actor == null || actor.NativeClone != null || health.PhysicsOwnsMotion)
		{
			return health.LeashMotionVelocity;
		}
		if (!IsFlyingMob(actor.definition.id))
		{
			return new DVec(actor.vx, actor.vertical, actor.vz);
		}
		return new DVec(actor.specialVelocity.x, actor.specialVelocity.y, actor.specialVelocity.z);
	}

	public void ApplyLeashImpulse(MinecraftNpcHealth health, DVec impulse)
	{
		Actor actor = FindActor(health);
		if (actor == null || actor.NativeClone != null || health.PhysicsOwnsMotion)
		{
			health.ApplyLeashPull(impulse);
			return;
		}
		actor.fallDistance = 0f;
		if (IsFlyingMob(actor.definition.id))
		{
			actor.specialVelocity += new Vector3((float)impulse.x, (float)impulse.y, (float)impulse.z);
			if (actor.definition.id == "minecraft:happy_ghast")
			{
				actor.happyWanted = false;
			}
		}
		else
		{
			actor.vx += (float)impulse.x;
			actor.vertical += (float)impulse.y;
			actor.vz += (float)impulse.z;
		}
	}

	private void TryLeashFollow(Actor a, ref Vector3 direction, ref float speed)
	{
		if (a == null || a.NativeClone != null || a.panicking || a.petSitting || IsCubeMob(a.definition.id) || IsFlyingMob(a.definition.id) || a.definition.id == "minecraft:blaze")
		{
			return;
		}
		MinecraftLeads component = GetComponent<MinecraftLeads>();
		if (!(component == null) && component.FollowTarget(a.health, out var destination, out var elastic))
		{
			if (elastic)
			{
				direction = Vector3.zero;
				speed = 0f;
			}
			else
			{
				direction = (((destination - a.health.FeetPosition).sqrMagnitude > 0.01f * motor.unitsPerBlock * motor.unitsPerBlock) ? Direction(a, destination) : Vector3.zero);
				speed = a.definition.speed * EffectSpeed(a);
				a.Goal = "leash_follow";
			}
		}
	}

	public float LeashEyeHeight(MinecraftNpcHealth health)
	{
		Actor actor = FindActor(health);
		if (actor == null || !(actor.NativeClone == null))
		{
			return health.BodyBounds.size.y / motor.unitsPerBlock * 0.85f;
		}
		return SimpleMobEyeHeight(actor);
	}

	public Vector3 LeashRenderFeet(MinecraftNpcHealth health, float alpha)
	{
		Actor actor = FindActor(health);
		if (actor == null || !(actor.NativeClone == null) || !(actor.VisualRoot != null))
		{
			return health.FeetPosition;
		}
		return actor.VisualRoot.position;
	}

	public float LeashRenderYaw(MinecraftNpcHealth health)
	{
		Actor actor = FindActor(health);
		if (actor == null || !(actor.NativeClone == null) || !(actor.VisualRoot != null))
		{
			return health.transform.eulerAngles.y;
		}
		return actor.VisualRoot.eulerAngles.y;
	}

	public bool LeashGrounded(MinecraftNpcHealth health)
	{
		Actor actor = FindActor(health);
		if (actor != null && !(actor.NativeClone != null))
		{
			return actor.grounded;
		}
		return true;
	}

	private void TickSchoolNaturalSpawns()
	{
		GameControllerScript gameController = manager.GameController;
		bool flag = stats.difficulty == MinecraftPlayerStats.Difficulty.Hard;
		if ((!flag && stats.difficulty != MinecraftPlayerStats.Difficulty.Normal) || !(gameController != null) || !gameController.spoopMode || gameController.IsLearningActive || gameController.IsGamePaused || manager.isSpectator || stats.IsDead || !MinecraftCommandRules.GetBool("spawn_mobs"))
		{
			naturalSpawnCountdown = 0;
			return;
		}
		int num = (flag ? 240 : 400);
		if (naturalSpawnCountdown == 0 || naturalSpawnDifficulty != stats.difficulty)
		{
			naturalSpawnDifficulty = stats.difficulty;
			naturalSpawnCountdown = num;
		}
		else
		{
			if (--naturalSpawnCountdown > 0)
			{
				return;
			}
			naturalSpawnCountdown = num;
			int num2 = 0;
			int num3 = 0;
			foreach (Actor actor in actors)
			{
				if (actor.health != null && !actor.health.IsDead)
				{
					num3++;
					if (actor.NativeClone == null && actor.definition.hostile && actor.health.IsAvailable)
					{
						num2++;
					}
				}
			}
			if (num3 < 256 && num2 < (flag ? 16 : 8) && !(UnityEngine.Random.value >= (flag ? 0.6f : 0.25f)) && motor.World != null && NaturalPlayerInsideSchool())
			{
				int naturalSpawnAttempts = NaturalSpawnAttempts + 1;
				NaturalSpawnAttempts = naturalSpawnAttempts;
				int num4 = UnityEngine.Random.Range(0, 100);
				int i;
				for (i = 0; i < NaturalSchoolWeights.Length - 1 && num4 >= NaturalSchoolWeights[i]; i++)
				{
					num4 -= NaturalSchoolWeights[i];
				}
				Definition definition = GetDefinition(NaturalSchoolMobs[i]);
				if (definition != null && TryNaturalSchoolFeet(definition, out var feet))
				{
					Summon(definition.id, feet);
					naturalSpawnAttempts = NaturalSpawnCount + 1;
					NaturalSpawnCount = naturalSpawnAttempts;
				}
			}
		}
	}

	private bool NaturalPlayerInsideSchool()
	{
		CaptureNaturalSchoolVolume();
		float unitsPerBlock = motor.unitsPerBlock;
		if (!NaturalSchoolColumn(base.transform.position, 0.3f * unitsPerBlock, 1.8f * unitsPerBlock, out var floor, out var ceiling))
		{
			return false;
		}
		if (base.transform.position.y >= floor - 0.01f)
		{
			return base.transform.position.y + 1.8f * unitsPerBlock <= ceiling + 0.01f;
		}
		return false;
	}

	private bool TryNaturalSchoolFeet(Definition definition, out Vector3 feet)
	{
		feet = default(Vector3);
		if (naturalSchoolFloors.Count == 0)
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		float num = definition.width * unitsPerBlock * 0.5f;
		float num2 = definition.height * unitsPerBlock;
		for (int i = 0; i < 12; i++)
		{
			Bounds bounds = naturalSchoolFloors[UnityEngine.Random.Range(0, naturalSchoolFloors.Count)];
			if (bounds.size.x < num * 2f + 0.02f || bounds.size.z < num * 2f + 0.02f)
			{
				continue;
			}
			Vector3 vector = new Vector3(UnityEngine.Random.Range(bounds.min.x + num + 0.01f, bounds.max.x - num - 0.01f), bounds.center.y, UnityEngine.Random.Range(bounds.min.z + num + 0.01f, bounds.max.z - num - 0.01f));
			Vector3 vector2 = vector - base.transform.position;
			vector2.y = 0f;
			float num3 = vector2.sqrMagnitude / (unitsPerBlock * unitsPerBlock);
			if (!(num3 < 576f) && !(num3 > 4096f) && NaturalSchoolColumn(vector, num, num2, out var floor, out var ceiling))
			{
				vector.y = floor + 0.001f;
				if (!(vector.y + num2 > ceiling + 0.001f) && NaturalSchoolBodyClear(vector, num, num2) && !SpecialLineClear(base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock, vector + Vector3.up * num2 * 0.8f))
				{
					feet = vector;
					return true;
				}
			}
		}
		return false;
	}

	private bool NaturalSchoolColumn(Vector3 candidate, float half, float height, out float floor, out float ceiling)
	{
		floor = float.NegativeInfinity;
		ceiling = float.PositiveInfinity;
		Vector2[] endermanInteriorSamples = EndermanInteriorSamples;
		for (int i = 0; i < endermanInteriorSamples.Length; i++)
		{
			Vector2 vector = endermanInteriorSamples[i];
			Vector3 vector2 = candidate + new Vector3((vector.x - 0.5f) * 2f * half, 0f, (vector.y - 0.5f) * 2f * half);
			float num = float.NegativeInfinity;
			float num2 = float.PositiveInfinity;
			foreach (Bounds naturalSchoolFloor in naturalSchoolFloors)
			{
				if (naturalSchoolFloor.center.y <= candidate.y + 0.01f && vector2.x >= naturalSchoolFloor.min.x - 0.001f && vector2.x <= naturalSchoolFloor.max.x + 0.001f && vector2.z >= naturalSchoolFloor.min.z - 0.001f && vector2.z <= naturalSchoolFloor.max.z + 0.001f)
				{
					num = Mathf.Max(num, naturalSchoolFloor.center.y);
				}
			}
			if (float.IsNegativeInfinity(num))
			{
				return false;
			}
			foreach (Bounds naturalSchoolCeiling in naturalSchoolCeilings)
			{
				if (naturalSchoolCeiling.center.y > num && vector2.x >= naturalSchoolCeiling.min.x - 0.001f && vector2.x <= naturalSchoolCeiling.max.x + 0.001f && vector2.z >= naturalSchoolCeiling.min.z - 0.001f && vector2.z <= naturalSchoolCeiling.max.z + 0.001f)
				{
					num2 = Mathf.Min(num2, naturalSchoolCeiling.center.y);
				}
			}
			if (float.IsPositiveInfinity(num2))
			{
				return false;
			}
			floor = Mathf.Max(floor, num);
			ceiling = Mathf.Min(ceiling, num2);
		}
		return ceiling - floor >= height;
	}

	private void CaptureNaturalSchoolVolume()
	{
		if (!naturalSchoolBoundsCaptured)
		{
			naturalSchoolBoundsCaptured = true;
			MeshCollider[] array = UnityEngine.Object.FindObjectsOfType<MeshCollider>(includeInactive: true);
			foreach (MeshCollider meshCollider in array)
			{
				string text = MinecraftSchoolTiles.SurfaceKind(meshCollider.gameObject);
				if (!(meshCollider.gameObject.scene != base.gameObject.scene) && (!(text != "floor") || !(text != "ceiling")) && !meshCollider.isTrigger && !(meshCollider.sharedMesh == null) && meshCollider.sharedMesh.vertexCount == 4 && !(meshCollider.GetComponentInParent<MinecraftPlacedBlock>(includeInactive: true) != null) && !(meshCollider.GetComponentInParent<EntranceScript>(includeInactive: true) != null) && !(meshCollider.GetComponentInParent<MinecraftSchoolBackface>(includeInactive: true) != null))
				{
					naturalSchoolSurfaces.Add(new NaturalSchoolSurface
					{
						collider = meshCollider,
						local = meshCollider.sharedMesh.bounds,
						kind = text
					});
				}
			}
		}
		naturalSchoolFloors.Clear();
		naturalSchoolCeilings.Clear();
		foreach (NaturalSchoolSurface naturalSchoolSurface in naturalSchoolSurfaces)
		{
			if (naturalSchoolSurface.collider == null || !naturalSchoolSurface.collider.gameObject.activeInHierarchy)
			{
				continue;
			}
			Transform transform = naturalSchoolSurface.collider.transform;
			Vector3 extents = naturalSchoolSurface.local.extents;
			Vector3 vector = transform.TransformVector(new Vector3(extents.x, 0f, 0f));
			Vector3 vector2 = transform.TransformVector(new Vector3(0f, extents.y, 0f));
			Vector3 vector3 = transform.TransformVector(new Vector3(0f, 0f, extents.z));
			Vector3 size = new Vector3(Mathf.Abs(vector.x) + Mathf.Abs(vector2.x) + Mathf.Abs(vector3.x), Mathf.Abs(vector.y) + Mathf.Abs(vector2.y) + Mathf.Abs(vector3.y), Mathf.Abs(vector.z) + Mathf.Abs(vector2.z) + Mathf.Abs(vector3.z)) * 2f;
			Bounds item = new Bounds(transform.TransformPoint(naturalSchoolSurface.local.center), size);
			if (!(item.size.y > 0.01f) && !(item.size.x < 0.01f) && !(item.size.z < 0.01f))
			{
				if (naturalSchoolSurface.kind == "floor")
				{
					naturalSchoolFloors.Add(item);
				}
				else
				{
					naturalSchoolCeilings.Add(item);
				}
			}
		}
	}

	private bool NaturalSchoolBodyClear(Vector3 feet, float half, float height)
	{
		_ = motor.unitsPerBlock;
		DBox region = new DBox(motor.ToBlocks(feet + new Vector3(0f - half, 0.001f, 0f - half)), motor.ToBlocks(feet + new Vector3(half, height, half)));
		shapes.Clear();
		motor.World.GetShapes(region, shapes);
		foreach (DBox shape in shapes)
		{
			if (region.Intersects(shape))
			{
				return false;
			}
		}
		DBox region2 = new DBox(region.min - new DVec(0.0, 0.025, 0.0), new DVec(region.max.x, region.min.y + 0.002, region.max.z));
		shapes.Clear();
		motor.World.GetShapes(region2, shapes);
		Vector2[] endermanSupportSamples = EndermanSupportSamples;
		for (int i = 0; i < endermanSupportSamples.Length; i++)
		{
			Vector2 vector = endermanSupportSamples[i];
			double num = region.min.x + (region.max.x - region.min.x) * (double)vector.x;
			double num2 = region.min.z + (region.max.z - region.min.z) * (double)vector.y;
			bool flag = false;
			foreach (DBox shape2 in shapes)
			{
				if (Math.Abs(shape2.max.y - region.min.y) < 0.003 && num > shape2.min.x && num < shape2.max.x && num2 > shape2.min.z && num2 < shape2.max.z)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		Bounds bounds = new Bounds(feet + Vector3.up * height * 0.5f, new Vector3(half * 2f, height, half * 2f));
		if (bounds.Intersects(PlayerBounds()) || SampleMobFluid(bounds).kind != null)
		{
			return false;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && bounds.Intersects(item.BodyBounds))
			{
				return false;
			}
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(bounds.min - Vector3.up * 0.01f);
		Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(bounds.max - Vector3.one * 0.001f);
		for (int j = vector3Int.x; j <= vector3Int2.x; j++)
		{
			for (int k = vector3Int.y; k <= vector3Int2.y; k++)
			{
				for (int l = vector3Int.z; l <= vector3Int2.z; l++)
				{
					MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(new Vector3Int(j, k, l));
					if (minecraftPlacedBlock != null && EndermanForbiddenTeleportBlock(minecraftPlacedBlock.blockId))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public static bool IsNautilus(string id)
	{
		if (!(id == "minecraft:nautilus"))
		{
			return id == "minecraft:zombie_nautilus";
		}
		return true;
	}

	private void InitializeNautilus(Actor a, bool initialize)
	{
		if (IsNautilus(a.definition.id))
		{
			a.health.aquatic = true;
			a.health.knockbackResistance = 0.3f;
			a.nautilusHome = a.health.FeetPosition;
			a.nautilusHuntCooldown = UnityEngine.Random.Range(2400, 3601);
			a.waterAir = 300;
			if (initialize && a.definition.id == "minecraft:nautilus" && UnityEngine.Random.value < 0.05f)
			{
				SetBaby(a, baby: true);
			}
		}
	}

	public void SetNautilusVariant(Actor a, string value)
	{
		if (a == null || a.definition.id != "minecraft:zombie_nautilus")
		{
			return;
		}
		value = value.Replace("minecraft:", "");
		if (value != "temperate" && value != "warm")
		{
			throw new MinecraftCommandException("Unknown zombie nautilus variant '" + value + "'");
		}
		a.nautilusVariant = value;
		string text = ((value == "warm") ? "zombie_nautilus_coral" : "zombie_nautilus");
		if (!(a.nautilusModel == text))
		{
			MinecraftEntityPose minecraftEntityPose = MinecraftEntityModels.Create(a.VisualRoot, text, motor.unitsPerBlock);
			if (a.adultPose != null)
			{
				a.adultPose.gameObject.SetActive(value: false);
				UnityEngine.Object.Destroy(a.adultPose.gameObject);
			}
			a.nautilusModel = text;
			a.pose = (a.adultPose = minecraftEntityPose);
			Renderer[] componentsInChildren = minecraftEntityPose.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				a.health.RegisterVisualRenderer(renderer);
			}
		}
	}

	private static bool NautilusFood(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:pufferfish_bucket";
		case "minecraft:cod":
		case "minecraft:salmon":
		case "minecraft:tropical_fish":
		case "minecraft:pufferfish":
		case "minecraft:cod_bucket":
		case "minecraft:salmon_bucket":
		case "minecraft:tropical_fish_bucket":
			return true;
		}
	}

	private bool TryUseNautilus(Actor a, int slot)
	{
		if (!IsNautilus(a.definition.id))
		{
			return false;
		}
		a.health.PersistenceRequired = true;
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		bool num = NautilusFood(slot2.id);
		bool flag = slot2.id == "minecraft:pufferfish" || slot2.id == "minecraft:pufferfish_bucket";
		if (num && (a.mountTamed || a.IsBaby || flag))
		{
			bool flag2 = false;
			if (!a.mountTamed)
			{
				a.mountTamed = UnityEngine.Random.Range(0, 3) == 0;
				TamingParticles(a, a.mountTamed);
				flag2 = true;
				if (a.mountTamed)
				{
					a.nautilusAnger = 0;
					a.nautilusTarget = null;
					a.nautilusPlayerAngry = false;
				}
			}
			else if (a.health.Health < a.health.MaxHealth)
			{
				a.health.Heal(2f);
				flag2 = true;
			}
			else if (a.IsBaby)
			{
				FeedBabyAge(a, (int)((float)(-a.growingAge / 20) * 0.1f));
				flag2 = true;
			}
			else if (a.definition.id == "minecraft:nautilus" && a.growingAge == 0 && a.animalLoveTicks == 0)
			{
				BeginAnimalLove(a);
				flag2 = true;
			}
			if (flag2)
			{
				bool flag3 = slot2.id.EndsWith("_bucket", StringComparison.Ordinal);
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
					if (flag3)
					{
						if (inventory.GetSlot(slot).IsEmpty)
						{
							inventory.SetSlot(slot, new MinecraftItemStack("water_bucket"));
						}
						else
						{
							inventory.Add(new MinecraftItemStack("water_bucket"));
						}
					}
				}
				PlayNautilusVoice(a, "eat");
				motor.TriggerSwing();
			}
			return true;
		}
		return TryUseRideable(a, slot);
	}

	private bool TickNautilus(Actor a)
	{
		if (!IsNautilus(a.definition.id))
		{
			return false;
		}
		bool flag = SampleMobFluid(a.health.BodyBounds).kind == "water";
		bool flag2 = a.definition.id == "minecraft:zombie_nautilus";
		a.FluidKind = (flag ? "water" : null);
		a.FluidDepth = (flag ? a.Height : 0f);
		if (flag || flag2)
		{
			a.waterAir = 300;
		}
		else if (--a.waterAir <= -20)
		{
			a.waterAir = 0;
			a.health.DamageByType(2f, null, "minecraft:dry_out");
		}
		if (a.nautilusDash > 0 && --a.nautilusDash == 0)
		{
			PlayNautilusVoice(a, "dash_ready");
		}
		if (a.nautilusCharge > 0)
		{
			a.nautilusCharge--;
		}
		if (a.nautilusHuntCooldown > 0)
		{
			a.nautilusHuntCooldown--;
		}
		if (a.nautilusAnger > 0)
		{
			a.nautilusAnger--;
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return true;
		}
		float scale = motor.unitsPerBlock;
		if (PlayerAnimalMount == a)
		{
			MinecraftPlayerEffects component = GetComponent<MinecraftPlayerEffects>();
			if (a.age % 40 == 0 || !component.Has("breath_of_the_nautilus"))
			{
				component.Give("breath_of_the_nautilus", 60, 0, hideParticles: false, ambient: true, true);
			}
			if (a.mountSaddle)
			{
				MinecraftInput minecraftInput = AnimalRiderInput;
				Vector3 direction = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay().direction;
				float y = motor.transform.eulerAngles.y;
				a.health.transform.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(a.health.transform.eulerAngles.y, y, 0.5f), 0f);
				float num = (minecraftInput.forward ? 1f : (minecraftInput.backward ? (-0.5f) : 0f));
				float num2 = (minecraftInput.right ? 1 : (minecraftInput.left ? (-1) : 0));
				Vector3 vector = new Vector3(Mathf.Sin(y * (MathF.PI / 180f)), 0f, Mathf.Cos(y * (MathF.PI / 180f))) * (new Vector2(direction.x, direction.z).magnitude * num) + Vector3.up * (direction.y * num) + a.health.transform.right * num2;
				if (vector.sqrMagnitude > 1f)
				{
					vector.Normalize();
				}
				float num3 = (flag ? 0.0325f : 0.02f) * a.definition.speed;
				a.vx += vector.x * num3;
				a.vertical += vector.y * num3;
				a.vz += vector.z * num3;
				a.Goal = "ridden_swim";
				if (minecraftInput.jump && a.nautilusDash == 0)
				{
					a.nautilusJumpHeld = true;
					a.nautilusJump++;
				}
				else if (a.nautilusJumpHeld)
				{
					if (a.nautilusDash == 0)
					{
						int num4 = Mathf.FloorToInt(AnimalJumpScale * 100f);
						float num5 = ((num4 >= 90) ? 1f : (0.4f + 0.4f * (float)num4 / 90f));
						Vector3 vector2 = direction * ((flag ? 1.2f : 0.5f) * num5 * a.definition.speed);
						a.vx += vector2.x;
						a.vertical += vector2.y;
						a.vz += vector2.z;
						a.nautilusDash = 40;
						PlayNautilusVoice(a, "dash");
						MinecraftSculk.Emit(3, a.health.FeetPosition, player: true);
					}
					a.nautilusJumpHeld = false;
					a.nautilusJump = 0;
				}
				if (flag)
				{
					SwimMove(a);
					a.vx *= 0.9f;
					a.vz *= 0.9f;
					a.vertical *= 0.9f;
				}
				else
				{
					Move(a, Vector3.zero, 0f);
				}
				return true;
			}
		}
		Vector3 vector3 = (flag ? SwimDestination(a) : a.health.FeetPosition);
		float num6 = 1f;
		bool flag3 = NautilusFood(inventory.Held.id) || NautilusFood(inventory.Offhand.id);
		Vector3 desired;
		if (!manager.isSpectator && flag3)
		{
			desired = base.transform.position - a.health.FeetPosition;
			if (desired.sqrMagnitude < 100f * scale * scale)
			{
				vector3 = (((base.transform.position - a.health.FeetPosition).sqrMagnitude < 12.25f * scale * scale) ? a.health.FeetPosition : base.transform.position);
				num6 = (flag2 ? 0.9f : 1.3f);
				a.Goal = "tempt";
				goto IL_0ce9;
			}
		}
		if (a.animalLoveTicks > 0 && AnimalBreedGoal(a, out desired) && a.animalPartner != null)
		{
			vector3 = a.animalPartner.health.FeetPosition;
			num6 = 0.4f;
		}
		else
		{
			a.Goal = "nautilus_swim";
			bool flag4 = a.nautilusPlayerAngry && a.nautilusAnger > 0 && !manager.isCreative && !manager.isSpectator && !stats.IsDead && WaterAt(base.transform.position);
			if (a.nautilusTarget != null && (!a.nautilusTarget.IsAvailable || !WaterAt(a.nautilusTarget.HitBounds.center)))
			{
				a.nautilusTarget = null;
			}
			if (!a.mountTamed && !a.IsBaby && flag && !flag4 && a.nautilusTarget == null && a.nautilusHuntCooldown == 0)
			{
				a.nautilusHuntCooldown = UnityEngine.Random.Range(2400, 3601);
				if (UnityEngine.Random.value >= 0.5f)
				{
					a.nautilusTarget = (from n in MinecraftNpcHealth.All
						where n != null && n.IsAvailable && n.EntityId == "minecraft:pufferfish" && (n.FeetPosition - a.health.FeetPosition).sqrMagnitude < 121f * scale * scale && Visible(a, n.HitBounds.center)
						orderby (n.FeetPosition - a.health.FeetPosition).sqrMagnitude
						select n).FirstOrDefault();
				}
			}
			if (!a.mountTamed && !a.IsBaby && flag && (flag4 || a.nautilusTarget != null) && a.nautilusCharge == 0)
			{
				Vector3 vector4 = (flag4 ? PlayerBounds().center : a.nautilusTarget.HitBounds.center);
				Vector3 direction2 = vector4 - a.health.HitBounds.center;
				if (direction2.sqrMagnitude < 121f * scale * scale && Visible(a, vector4))
				{
					if (a.nautilusChargeVector == Vector3.zero)
					{
						a.nautilusChargeStart = a.health.FeetPosition;
						a.nautilusChargeVector = direction2.normalized * (flag2 ? 0.5f : 0.6f);
						PlayNautilusVoice(a, "dash");
					}
					a.Goal = "nautilus_charge";
					a.vx = a.nautilusChargeVector.x;
					a.vertical = a.nautilusChargeVector.y;
					a.vz = a.nautilusChargeVector.z;
					AquaticFace(a, direction2, 360f);
					SwimMove(a);
					bool num7 = a.health.HitBounds.Intersects(flag4 ? PlayerBounds() : a.nautilusTarget.HitBounds);
					if (num7)
					{
						if (flag4)
						{
							combat.ReceiveNpcAttack(a.health, 3f);
							motor.Simulation.velocity += motor.ToBlocks(a.nautilusChargeVector.normalized * 1.2f * scale);
						}
						else
						{
							a.nautilusTarget.DamageByType(3f, a.health.FeetPosition, "minecraft:mob_attack", playerSource: false, a.health);
							a.nautilusTarget.Knockback(1.2, a.nautilusChargeVector);
						}
					}
					if (num7 || (a.health.FeetPosition - a.nautilusChargeStart).sqrMagnitude >= 144f * scale * scale)
					{
						a.nautilusCharge = 80;
						a.nautilusChargeVector = Vector3.zero;
						a.nautilusTarget = null;
					}
					return true;
				}
			}
			a.nautilusChargeVector = Vector3.zero;
			if (a.mountTamed)
			{
				int num8 = ((a.mountSaddle || a.IsBaby) ? 16 : 32);
				if ((a.health.FeetPosition - a.nautilusHome).sqrMagnitude > (float)((num8 + 8) * (num8 + 8)) * scale * scale)
				{
					a.nautilusHome = a.health.FeetPosition;
				}
				if ((vector3 - a.nautilusHome).sqrMagnitude > (float)(num8 * num8) * scale * scale)
				{
					vector3 = a.nautilusHome;
				}
			}
		}
		goto IL_0ce9;
		IL_0ce9:
		if (flag)
		{
			Vector3 direction3 = vector3 - a.health.FeetPosition;
			AquaticFace(a, direction3, 10f);
			direction3 = ((direction3.sqrMagnitude > 0.01f) ? direction3.normalized : Vector3.zero);
			float num9 = a.definition.speed * num6;
			float num10 = 0.011f * num9 * Mathf.Min(1f, num9);
			a.vx += direction3.x * num10;
			a.vertical += direction3.y * num10;
			a.vz += direction3.z * num10;
			SwimMove(a);
			a.vx *= 0.9f;
			a.vertical *= 0.9f;
			a.vz *= 0.9f;
		}
		else
		{
			Move(a, Vector3.zero, 0f);
		}
		if (flag && UnityEngine.Random.value < Mathf.Clamp(new Vector3(a.vx, a.vertical, a.vz).magnitude * 2f, 0.15f, 1f))
		{
			MinecraftVisualEffects.SourceParticle("bubble", a.health.FeetPosition - a.health.transform.forward * 1.1f * scale + Vector3.up * 0.25f * scale, UnityEngine.Random.insideUnitSphere * 0.02f * scale);
		}
		if (a.age % 120 == 0 && UnityEngine.Random.value < 0.5f)
		{
			PlayNautilusVoice(a, "ambient");
		}
		return true;
	}

	private bool PlayNautilusVoice(Actor a, string action)
	{
		if (!IsNautilus(a.definition.id))
		{
			return false;
		}
		string text = a.definition.id.Substring(10);
		if (a.IsBaby)
		{
			text = "baby_" + text;
		}
		int num;
		if (a.FluidKind != "water")
		{
			switch (action)
			{
			default:
				num = ((action == "dash_ready") ? 1 : 0);
				break;
			case "ambient":
			case "hurt":
			case "death":
			case "dash":
				num = 1;
				break;
			}
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		return MinecraftAudio.PlayAt("entity." + text + "." + action + (flag ? "_land" : ""), a.health.FeetPosition, 1f, (a.IsBaby ? 1.5f : 1f) + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
	}

	private void NautilusDamaged(Actor a, MinecraftNpcHealth attacker, bool player)
	{
		if (!a.mountTamed && !a.IsBaby && !a.health.IsDead)
		{
			a.nautilusAnger = 400;
			a.nautilusPlayerAngry = player;
			a.nautilusTarget = attacker;
		}
	}

	private void PassiveParticles(Vector3 center, string kind, int count)
	{
		GetComponent<MinecraftVisualEffects>()?.Emit(center, kind, count);
	}

	public void UpdateLlamaRiderPosition()
	{
		if (!IsRidingLlama)
		{
			riddenLlama = null;
		}
		else
		{
			motor.SetRidingPosition(Vector3.Lerp(riddenLlama.renderPrevious, riddenLlama.renderCurrent, motor.RenderAlpha) + Vector3.up * 0.77f * motor.unitsPerBlock - riddenLlama.health.transform.forward * 0.3f * motor.unitsPerBlock);
		}
	}

	public bool MountLlama(MinecraftNpcHealth npc)
	{
		Actor actor = FindActor(npc);
		if (actor == null || !IsLlamaKind(actor.definition.id) || actor.IsBaby || !npc.IsAvailable || npc.IsMounted || manager.isSpectator || stats.IsDead)
		{
			return false;
		}
		MinecraftNpcHealth minecraftNpcHealth = MinecraftLeads.HolderNpc(npc);
		if (minecraftNpcHealth != null && minecraftNpcHealth.EntityId == "minecraft:wandering_trader")
		{
			return false;
		}
		GetComponent<MinecraftCushions>()?.Dismount();
		DismountAnimal();
		DismountLlama();
		DismountHappyGhast();
		GetComponent<MinecraftBoats>()?.Dismount();
		GetComponent<MinecraftRails>()?.Dismount();
		riddenLlama = actor;
		UpdateLlamaRiderPosition();
		return true;
	}

	public void RenderPassiveMob(Actor a, float age)
	{
		if (a.pose != null)
		{
			a.pose.AnimatePassive(a, age);
		}
	}

	private void SpawnLlamaSpit(Actor a, Vector3 target)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		float num = (a.IsBaby ? 0.45f : a.definition.width);
		Vector3 vector = a.health.FeetPosition + Vector3.up * (a.IsBaby ? 0.88825f : 1.7765f) * unitsPerBlock;
		Vector3 vector2 = vector + a.health.transform.forward * (num + 1f) * 0.5f * unitsPerBlock - Vector3.up * 0.1f * unitsPerBlock;
		Vector3 vector3 = vector2 - vector;
		if (MinecraftLargeFireball.RaycastSolid(motor, new Ray(vector, vector3.normalized), vector3.magnitude, out var nearest))
		{
			vector2 = nearest.point - vector3.normalized * 0.001f * unitsPerBlock;
		}
		Vector3 vector4 = target - vector2;
		vector4.y += new Vector2(vector4.x, vector4.z).magnitude * 0.2f;
		vector4.Normalize();
		vector4 += new Vector3(UnityEngine.Random.value - UnityEngine.Random.value, UnityEngine.Random.value - UnityEngine.Random.value, UnityEngine.Random.value - UnityEngine.Random.value) * 0.172275f;
		new GameObject("Minecraft llama spit").AddComponent<MinecraftLlamaSpit>().Initialize(manager, a.health, vector2, vector4 * 1.5f);
		Sound(a, "spit");
	}

	public void InitializePassiveMob(Actor a)
	{
		if (IsLlamaKind(a.definition.id))
		{
			a.llamaStrength = UnityEngine.Random.Range(1, (UnityEngine.Random.value < 0.04f) ? 6 : 4);
			a.llamaVariant = UnityEngine.Random.Range(0, 4);
			a.health.SetMaxHealth(15 + UnityEngine.Random.Range(0, 8) + UnityEngine.Random.Range(0, 9));
			a.health.Heal(30f);
			a.llamaStorage = (from _ in Enumerable.Range(0, 15)
				select new MinecraftItemStack()).ToArray();
		}
		if (a.definition.id == "minecraft:goat")
		{
			a.goatScreaming = UnityEngine.Random.value < 0.02f;
			a.goatRamCooldown = UnityEngine.Random.Range(600, 6001);
			a.goatJumpCooldown = UnityEngine.Random.Range(600, 1201);
			if (UnityEngine.Random.value < 0.1f)
			{
				if (UnityEngine.Random.value < 0.5f)
				{
					a.goatLeftHorn = false;
				}
				else
				{
					a.goatRightHorn = false;
				}
			}
		}
		if (a.definition.id == "minecraft:wandering_trader")
		{
			a.traderOffers = MinecraftPassiveMobMenu.CreateTraderOffers();
		}
	}

	public string PassiveVoiceId(Actor a)
	{
		if (!(a.definition.id == "minecraft:mooshroom"))
		{
			if (!(a.definition.id == "minecraft:trader_llama"))
			{
				if (!(a.definition.id == "minecraft:goat") || !a.goatScreaming)
				{
					return a.definition.id.Substring(10);
				}
				return "goat.screaming";
			}
			return "llama";
		}
		return "cow";
	}

	public void OnPassiveMobDamaged(MinecraftNpcHealth npc, Vector3? source, bool player, MinecraftNpcHealth attacker = null)
	{
		Actor actor = FindActor(npc);
		if (actor == null)
		{
			return;
		}
		if (IsLlamaKind(actor.definition.id))
		{
			actor.llamaEnemyPlayer = player;
			actor.llamaEnemy = attacker;
			actor.llamaSpitCooldown = 0;
		}
		if (!(actor.definition.id == "minecraft:wandering_trader"))
		{
			return;
		}
		foreach (Actor actor2 in actors)
		{
			if (actor2.definition.id == "minecraft:trader_llama" && MinecraftLeads.HolderNpc(actor2.health) == npc)
			{
				actor2.llamaEnemyPlayer = player;
				actor2.llamaEnemy = attacker;
				actor2.llamaSpitCooldown = 0;
			}
		}
	}

	public void OnPassiveOffspring(Actor parent, Actor partner, Actor baby)
	{
		if (IsLlamaKind(baby.definition.id))
		{
			baby.llamaStrength = Mathf.Clamp(UnityEngine.Random.Range(1, Math.Max(parent.llamaStrength, partner.llamaStrength) + 1) + ((UnityEngine.Random.value < 0.03f) ? 1 : 0), 1, 5);
			baby.llamaVariant = ((UnityEngine.Random.value < 0.5f) ? parent.llamaVariant : partner.llamaVariant);
		}
		if (baby.definition.id == "minecraft:goat")
		{
			baby.goatScreaming = ((UnityEngine.Random.value < 0.5f) ? parent.goatScreaming : partner.goatScreaming) || UnityEngine.Random.value < 0.02f;
		}
		if (baby.definition.id == "minecraft:mooshroom")
		{
			baby.mooshroomBrown = ((parent.mooshroomBrown != partner.mooshroomBrown) ? (UnityEngine.Random.value < 0.5f) : ((UnityEngine.Random.Range(0, 1024) == 0) ? (!parent.mooshroomBrown) : parent.mooshroomBrown));
		}
	}

	public bool TickPassiveMob(Actor a)
	{
		if (a.health.IsMounted)
		{
			if (!IsLlamaKind(a.definition.id) && !(a.definition.id == "minecraft:wandering_trader"))
			{
				return a.definition.id == "minecraft:goat";
			}
			return true;
		}
		if (IsLlamaKind(a.definition.id))
		{
			TickLlama(a);
			return true;
		}
		if (a.definition.id == "minecraft:wandering_trader")
		{
			TickTrader(a);
			return true;
		}
		if (a.definition.id == "minecraft:goat")
		{
			return TickGoatSpecial(a);
		}
		return false;
	}

	private void PassiveMove(Actor a, Vector3 direction, float modifier)
	{
		if (!a.health.PhysicsOwnsMotion)
		{
			direction.y = 0f;
			if (direction.sqrMagnitude > 1f)
			{
				direction.Normalize();
			}
			Move(a, direction, a.definition.speed * modifier);
			if (direction.sqrMagnitude > 0.001f)
			{
				a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(direction), 30f);
			}
			a.body.rotation = Quaternion.identity;
			if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
			{
				Sound(a, "ambient");
			}
		}
	}

	private bool CaravanLeashed(Actor a)
	{
		MinecraftLeads component = GetComponent<MinecraftLeads>();
		int num = 0;
		while (a != null && num <= 8)
		{
			if (component != null && MinecraftLeads.IsLeashed(a.health))
			{
				return true;
			}
			num++;
			a = a.caravanHead;
		}
		return false;
	}

	private void TickLlama(Actor a)
	{
		if (a.llamaSpitCooldown > 0)
		{
			a.llamaSpitCooldown--;
		}
		Vector3 feet = a.health.FeetPosition;
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 desired = Vector3.zero;
		float speed = 1f;
		if (riddenLlama == a)
		{
			if ((!manager.InputBlocked && MinecraftOptions.GetKey("sneak")) || stats.IsDead || manager.isSpectator)
			{
				DismountLlama();
				return;
			}
			if (!a.llamaTamed)
			{
				if ((a.wander - feet).sqrMagnitude < unitsPerBlock * unitsPerBlock * 0.25f)
				{
					a.wander = RandomDestination(a, 5);
				}
				desired = Direction(a, a.wander);
				speed = 1.2f;
				if (UnityEngine.Random.Range(0, 50) == 0)
				{
					if (UnityEngine.Random.Range(0, 30) < a.llamaTemper)
					{
						a.llamaTamed = true;
						PassiveParticles(a.health.BodyBounds.center, "heart", 7);
					}
					else
					{
						a.llamaTemper = Math.Min(30, a.llamaTemper + 5);
						DismountLlama();
						Sound(a, "angry");
						PassiveParticles(a.health.BodyBounds.center, "smoke", 7);
					}
				}
			}
		}
		if (a.definition.id == "minecraft:trader_llama" && !a.llamaEnemyPlayer && a.llamaEnemy == null && a.age % 10 == 0)
		{
			float num = 256f * unitsPerBlock * unitsPerBlock;
			foreach (Actor actor in actors)
			{
				if (actor != a && actor.health != null && actor.health.IsAvailable && IsZombieFamily(actor.definition.id))
				{
					float sqrMagnitude = (actor.health.FeetPosition - feet).sqrMagnitude;
					if (sqrMagnitude < num && Visible(a, actor.health.BodyBounds.center))
					{
						num = sqrMagnitude;
						a.llamaEnemy = actor.health;
					}
				}
			}
		}
		bool num2;
		if (!a.llamaEnemyPlayer)
		{
			if (a.llamaEnemy != null)
			{
				num2 = a.llamaEnemy.IsAvailable;
				goto IL_0369;
			}
		}
		else if (!manager.isCreative && !manager.isSpectator)
		{
			num2 = !stats.IsDead;
			goto IL_0369;
		}
		goto IL_04db;
		IL_055a:
		a.caravanHead = null;
		goto IL_0566;
		IL_04db:
		int num3;
		if (riddenLlama != a)
		{
			if (GetComponent<MinecraftLeads>() != null)
			{
				num3 = (MinecraftLeads.IsLeashed(a.health) ? 1 : 0);
				if (num3 != 0)
				{
					goto IL_055a;
				}
			}
			else
			{
				num3 = 0;
			}
			if (a.caravanHead != null && (a.caravanHead.health == null || !a.caravanHead.health.IsAvailable || !CaravanLeashed(a)))
			{
				goto IL_055a;
			}
			goto IL_0566;
		}
		goto IL_09ae;
		IL_0566:
		if (num3 == 0 && a.caravanHead == null && a.age % 2 == 0)
		{
			foreach (Actor item in from n in actors
				where n != a && IsLlamaKind(n.definition.id) && n.health != null && n.health.IsAvailable && !actors.Any((Actor t) => t.caravanHead == n)
				orderby (n.health.FeetPosition - feet).sqrMagnitude
				select n)
			{
				Vector3 vector = (item.health.FeetPosition - feet) / unitsPerBlock;
				if (!(Mathf.Abs(vector.x) > 9f) && !(Mathf.Abs(vector.z) > 9f) && !(Mathf.Abs(vector.y) > 4f) && !(vector.sqrMagnitude < 4f) && CaravanLeashed(item))
				{
					a.caravanHead = item;
					a.caravanSpeed = 2.1f;
					break;
				}
			}
		}
		if (a.caravanHead != null)
		{
			Vector3 vector2 = a.caravanHead.health.FeetPosition - feet;
			float num4 = vector2.magnitude / unitsPerBlock;
			if (num4 > 26f)
			{
				if (a.caravanSpeed <= 3f)
				{
					a.caravanSpeed *= 1.2f;
					a.caravanFarTicks = 40;
				}
				else if (--a.caravanFarTicks <= 0)
				{
					a.caravanHead = null;
				}
			}
			if (a.caravanHead != null)
			{
				desired = ((num4 > 2f) ? Direction(a, feet + vector2.normalized * (num4 - 2f) * unitsPerBlock) : Vector3.zero);
				speed = a.caravanSpeed;
				SetGoal(a, "caravan");
			}
		}
		if (a.caravanHead == null)
		{
			if (a.health.LastDamageAge <= 40 || a.health.IsBurning)
			{
				if (a.Goal != "panic" || (a.wander - feet).sqrMagnitude < unitsPerBlock * unitsPerBlock)
				{
					a.wander = PanicDestination(a);
				}
				SetGoal(a, "panic");
				desired = Direction(a, a.wander);
				speed = ((a.definition.id == "minecraft:trader_llama") ? 2f : 1.2f);
			}
			else if (AnimalBreedGoal(a, out desired))
			{
				speed = 1f;
			}
			else if (!manager.isSpectator && (inventory.Held.id == "minecraft:hay_block" || inventory.Offhand.id == "minecraft:hay_block") && (base.transform.position - feet).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock)
			{
				SetGoal(a, "tempt");
				desired = ((Vector3.Distance(base.transform.position, feet) > 2.5f * unitsPerBlock) ? Direction(a, base.transform.position) : Vector3.zero);
				speed = 1.25f;
			}
			else
			{
				desired = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(base.transform.position, feet) / unitsPerBlock, out speed, out var _);
			}
		}
		goto IL_09ae;
		IL_09ae:
		PassiveMove(a, desired, speed);
		if (riddenLlama == a)
		{
			motor.SetRidingPosition(a.health.FeetPosition + Vector3.up * 0.77f * unitsPerBlock - a.health.transform.forward * 0.3f * unitsPerBlock);
		}
		return;
		IL_0369:
		if (!num2)
		{
			goto IL_04db;
		}
		Vector3 vector3 = (a.llamaEnemyPlayer ? PlayerBounds().center : a.llamaEnemy.BodyBounds.center);
		float num5 = (vector3 - feet).magnitude / unitsPerBlock;
		if (num5 > 40f)
		{
			a.llamaEnemy = null;
			a.llamaEnemyPlayer = false;
		}
		else
		{
			SetGoal(a, "spit");
			desired = ((num5 > 20f) ? Direction(a, vector3) : Vector3.zero);
			speed = 1.25f;
			Vector3 forward = vector3 - feet;
			forward.y = 0f;
			if (forward.sqrMagnitude > 0.001f)
			{
				a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(forward), 30f);
			}
			if (a.llamaSpitCooldown == 0 && Visible(a, vector3))
			{
				SpawnLlamaSpit(a, vector3);
				a.llamaSpitCooldown = 40;
				a.llamaEnemy = null;
				a.llamaEnemyPlayer = false;
			}
		}
		goto IL_09ae;
	}

	public void DismountLlama()
	{
		Actor actor = riddenLlama;
		if (actor?.health == null)
		{
			riddenLlama = null;
			return;
		}
		Vector3 feet = SafeLlamaDismount(actor);
		riddenLlama = null;
		motor.Teleport(feet);
	}

	public bool OpenRidingLlamaInventory()
	{
		if (!IsRidingLlama || !riddenLlama.llamaTamed)
		{
			return false;
		}
		PassiveMenu().Open(riddenLlama);
		return true;
	}

	private MinecraftPassiveMobMenu PassiveMenu()
	{
		MinecraftPassiveMobMenu component = GetComponent<MinecraftPassiveMobMenu>();
		if (!(component != null))
		{
			return base.gameObject.AddComponent<MinecraftPassiveMobMenu>();
		}
		return component;
	}

	private void TickTrader(Actor a)
	{
		MinecraftPassiveMobMenu component = GetComponent<MinecraftPassiveMobMenu>();
		bool flag = component != null && component.IsOpen && component.Actor == a;
		if (!flag && a.traderDespawn > 0 && --a.traderDespawn == 0)
		{
			Remove(a.health);
			return;
		}
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 direction = Vector3.zero;
		float modifier = 0.35f;
		Actor actor = null;
		float num = 64f * motor.unitsPerBlock * motor.unitsPerBlock;
		bool lookAtPlayer = flag;
		if (!flag)
		{
			foreach (Actor actor2 in actors)
			{
				if (actor2 != a && actor2.health != null && actor2.health.IsAvailable && IsZombieFamily(actor2.definition.id))
				{
					float sqrMagnitude = (actor2.health.FeetPosition - feetPosition).sqrMagnitude;
					if (sqrMagnitude < num && Visible(a, actor2.health.BodyBounds.center))
					{
						num = sqrMagnitude;
						actor = actor2;
					}
				}
			}
		}
		if (flag)
		{
			SetGoal(a, "trade");
		}
		else if (actor != null || a.health.LastDamageAge < 40)
		{
			SetGoal(a, "flee_hostile");
			Vector3 vector = actor?.health.FeetPosition ?? a.health.LastDamageSourcePosition ?? base.transform.position;
			if ((a.wander - feetPosition).sqrMagnitude < motor.unitsPerBlock * motor.unitsPerBlock || Vector3.Dot(a.wander - feetPosition, feetPosition - vector) < 0f)
			{
				a.wander = RandomDestination(a, 10);
			}
			direction = Direction(a, a.wander);
			modifier = 0.5f;
		}
		else
		{
			direction = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(base.transform.position, feetPosition) / motor.unitsPerBlock, out var _, out lookAtPlayer);
		}
		PassiveMove(a, direction, modifier);
		UpdateMobHeadLook(a, lookAtPlayer ? new Vector3?(base.transform.position) : null);
	}

	public bool TryUsePassiveMob(Actor a, int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		string id = a.definition.id;
		switch (id)
		{
		case "minecraft:wandering_trader":
			PassiveMenu().Open(a);
			return true;
		case "minecraft:goat":
		case "minecraft:mooshroom":
			if (!a.IsBaby && slot2.id == "minecraft:bucket")
			{
				PassiveFilledResult(slot, new MinecraftItemStack("milk_bucket"));
				MinecraftAudio.PlayAt((id == "minecraft:goat") ? ("entity." + PassiveVoiceId(a) + ".milk") : "entity.cow.milk", a.health.FeetPosition);
				return true;
			}
			break;
		}
		if (id == "minecraft:mooshroom" && !a.IsBaby)
		{
			if (slot2.id == "minecraft:bowl")
			{
				MinecraftItemStack minecraftItemStack = new MinecraftItemStack((a.mooshroomStew == null) ? "mushroom_stew" : "suspicious_stew");
				if (a.mooshroomStew != null)
				{
					minecraftItemStack.components["minecraft:suspicious_stew_effects"] = a.mooshroomStew;
				}
				PassiveFilledResult(slot, minecraftItemStack);
				MinecraftAudio.PlayAt((a.mooshroomStew == null) ? "entity.mooshroom.milk" : "entity.mooshroom.suspicious_milk", a.health.FeetPosition);
				a.mooshroomStew = null;
				return true;
			}
			if (slot2.id == "minecraft:shears")
			{
				GameObject gameObject;
				try
				{
					gameObject = Summon("minecraft:cow", a.health.FeetPosition, initialize: false);
				}
				catch (MinecraftCommandException)
				{
					return true;
				}
				Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
				gameObject.transform.rotation = a.health.transform.rotation;
				actor.health.SetMaxHealth(a.health.MaxHealth);
				actor.health.SetConvertedHealth(a.health.Health);
				Drop(a, a.mooshroomBrown ? "brown_mushroom" : "red_mushroom", 5);
				if (!manager.isCreative)
				{
					inventory.DamageSlot(slot, 1);
				}
				MinecraftAudio.PlayAt("entity.mooshroom.shear", a.health.FeetPosition);
				Remove(a.health);
				return true;
			}
			if (a.mooshroomBrown && MinecraftPassiveMobMenu.FlowerStew(slot2.id, out var effects))
			{
				if (a.mooshroomStew == null)
				{
					a.mooshroomStew = effects;
					if (!manager.isCreative)
					{
						inventory.Remove(slot, 1);
					}
					MinecraftVisualEffects.SourceParticle("effect", a.health.BodyBounds.center, Vector3.zero);
				}
				else
				{
					PassiveParticles(a.health.BodyBounds.center, "smoke", 2);
				}
				return true;
			}
		}
		if (!IsLlamaKind(id))
		{
			return false;
		}
		if (slot2.id == "minecraft:wheat" || slot2.id == "minecraft:hay_block")
		{
			bool flag = slot2.id == "minecraft:hay_block";
			bool flag2 = false;
			if (a.health.Health < a.health.MaxHealth)
			{
				a.health.Heal(flag ? 10 : 2);
				flag2 = true;
			}
			if (a.IsBaby)
			{
				FeedBabyAge(a, flag ? 90 : 10);
				flag2 = true;
			}
			if (flag && a.llamaTamed && a.growingAge == 0 && a.animalLoveTicks <= 0)
			{
				BeginAnimalLove(a);
				flag2 = true;
			}
			if ((flag2 || !a.llamaTamed) && a.llamaTemper < 30)
			{
				a.llamaTemper = Math.Min(30, a.llamaTemper + (flag ? 6 : 3));
				flag2 = true;
			}
			if (flag2)
			{
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
				Sound(a, "eat");
			}
			return true;
		}
		if (a.IsBaby)
		{
			return false;
		}
		if (a.llamaTamed && slot2.id == "minecraft:chest" && !a.llamaChest)
		{
			a.llamaChest = true;
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			Sound(a, "chest");
			return true;
		}
		if (a.llamaTamed && MinecraftBlockCatalog.HasTag(slot2.id, "wool_carpets"))
		{
			if (a.llamaCarpet != null)
			{
				inventory.Drop(new MinecraftItemStack(a.llamaCarpet));
			}
			a.llamaCarpet = slot2.id;
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			Sound(a, "swag");
			return true;
		}
		if (a.llamaTamed && MinecraftOptions.GetKey("sneak"))
		{
			PassiveMenu().Open(a);
			return true;
		}
		if (!slot2.IsEmpty && !a.llamaTamed)
		{
			Sound(a, "angry");
			return true;
		}
		MountLlama(a.health);
		return true;
	}

	private void PassiveFilledResult(int slot, MinecraftItemStack result)
	{
		if (manager.isCreative)
		{
			if (!inventory.slots.Any((MinecraftItemStack s) => !s.IsEmpty && s.CanStackWith(result)))
			{
				inventory.Add(result);
			}
			return;
		}
		inventory.Remove(slot, 1);
		if (inventory.GetSlot(slot).IsEmpty)
		{
			inventory.SetSlot(slot, result);
			return;
		}
		int num = inventory.Add(result);
		if (num > 0)
		{
			result.count = num;
			inventory.Drop(result);
		}
	}

	public void SetLlamaData(Actor a, int? strength = null, int? variant = null, bool? tamed = null, bool? chest = null, int? temper = null)
	{
		if (a != null && IsLlamaKind(a.definition.id))
		{
			if (strength.HasValue)
			{
				a.llamaStrength = Mathf.Clamp(strength.Value, 1, 5);
			}
			if (variant.HasValue)
			{
				a.llamaVariant = Mathf.Clamp(variant.Value, 0, 3);
			}
			if (tamed.HasValue)
			{
				a.llamaTamed = tamed.Value;
			}
			if (chest.HasValue)
			{
				a.llamaChest = chest.Value;
			}
			if (temper.HasValue)
			{
				a.llamaTemper = Mathf.Clamp(temper.Value, 0, 30);
			}
		}
	}

	public void SetGoatData(Actor a, bool? screaming = null, bool? leftHorn = null, bool? rightHorn = null)
	{
		if (a != null && !(a.definition.id != "minecraft:goat"))
		{
			if (screaming.HasValue)
			{
				a.goatScreaming = screaming.Value;
			}
			if (leftHorn.HasValue)
			{
				a.goatLeftHorn = leftHorn.Value;
			}
			if (rightHorn.HasValue)
			{
				a.goatRightHorn = rightHorn.Value;
			}
		}
	}

	public void SetMooshroomVariant(Actor a, string type)
	{
		if (a != null && a.definition.id == "minecraft:mooshroom")
		{
			a.mooshroomBrown = type == "brown";
		}
	}

	public void SetTraderDespawn(Actor a, int ticks)
	{
		if (a != null && a.definition.id == "minecraft:wandering_trader")
		{
			a.traderDespawn = Math.Max(0, ticks);
		}
	}

	public void DropPassiveEquipment(Actor a)
	{
		if (a.passiveLootDropped)
		{
			return;
		}
		a.passiveLootDropped = true;
		if (riddenLlama == a)
		{
			DismountLlama();
		}
		if (a.llamaChest)
		{
			Drop(a, "chest", 1);
		}
		if (a.llamaCarpet != null)
		{
			Drop(a, a.llamaCarpet, 1);
		}
		if (a.llamaStorage == null)
		{
			return;
		}
		MinecraftItemStack[] llamaStorage = a.llamaStorage;
		foreach (MinecraftItemStack minecraftItemStack in llamaStorage)
		{
			if (!minecraftItemStack.IsEmpty)
			{
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition);
			}
		}
	}

	private void InitializePhantom(Actor a)
	{
		if (!(a.definition.id != "minecraft:phantom"))
		{
			a.phantomAnchor = a.health.FeetPosition + Vector3.up * 5f * motor.unitsPerBlock;
			a.phantomRadius = 5f + UnityEngine.Random.value * 10f;
			a.phantomHeight = -4f + UnityEngine.Random.value * 9f;
			a.phantomClockwise = ((UnityEngine.Random.value < 0.5f) ? 1 : (-1));
			NextPhantomCircle(a);
		}
	}

	public void SetPhantomSize(Actor a, int size)
	{
		if (a != null && !(a.definition.id != "minecraft:phantom"))
		{
			a.PhantomSize = Mathf.Clamp(size, 0, 64);
			a.aquaticScale = 1f + 0.15f * (float)a.PhantomSize;
			a.health.attackDamage = 6 + a.PhantomSize;
			if (a.body != null && a.body.TryGetComponent<BoxCollider>(out var component))
			{
				component.size = new Vector3(a.definition.width * a.aquaticScale, a.Height, a.definition.width * a.aquaticScale) * motor.unitsPerBlock;
				component.center = Vector3.up * a.Height * motor.unitsPerBlock / 2f;
			}
			a.motionReady = false;
		}
	}

	private void PhantomAnchorOverPlayer(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 origin = base.transform.position + Vector3.up * 0.01f * unitsPerBlock;
		a.phantomAnchor = base.transform.position + Vector3.up * UnityEngine.Random.Range(20, 40) * unitsPerBlock;
		if (MinecraftLargeFireball.RaycastSolid(motor, new Ray(origin, Vector3.up), 40f * unitsPerBlock, out var nearest))
		{
			a.phantomAnchor.y = Mathf.Max(origin.y, nearest.point.y - a.Height * unitsPerBlock - 0.1f * unitsPerBlock);
		}
	}

	private void NextPhantomCircle(Actor a)
	{
		a.phantomAngle += a.phantomClockwise * 15f * (MathF.PI / 180f);
		a.phantomWanted = a.phantomAnchor + new Vector3(a.phantomRadius * Mathf.Cos(a.phantomAngle), -4f + a.phantomHeight, a.phantomRadius * Mathf.Sin(a.phantomAngle)) * motor.unitsPerBlock;
		Vector3 origin = a.phantomWanted + Vector3.up * 8f * motor.unitsPerBlock;
		if (MinecraftLargeFireball.RaycastSolid(motor, new Ray(origin, Vector3.down), 16f * motor.unitsPerBlock, out var nearest) && nearest.normal.y > 0.5f && nearest.point.y < a.phantomAnchor.y)
		{
			a.phantomWanted.y = Mathf.Max(a.phantomWanted.y, nearest.point.y + 0.5f * motor.unitsPerBlock);
		}
	}

	private bool TickPhantom(Actor a)
	{
		if (a.definition.id != "minecraft:phantom")
		{
			return false;
		}
		if (a.health.IsMounted)
		{
			return true;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		bool flag = !manager.isCreative && !manager.isSpectator && !stats.IsDead;
		if (!flag)
		{
			a.HasPlayerTarget = false;
			a.phantomSwooping = false;
		}
		if (!a.HasPlayerTarget && --a.phantomScan <= 0)
		{
			a.phantomScan = 60;
			Vector3 vector = base.transform.position - feetPosition;
			if (flag && Mathf.Abs(vector.x) <= 16f * unitsPerBlock && Mathf.Abs(vector.z) <= 16f * unitsPerBlock && vector.sqrMagnitude <= 4096f * unitsPerBlock * unitsPerBlock && Visible(a, PlayerBounds().center))
			{
				a.HasPlayerTarget = true;
				a.phantomSweep = 10;
				a.phantomSwooping = false;
				PhantomAnchorOverPlayer(a);
				NextPhantomCircle(a);
			}
		}
		if (a.HasPlayerTarget && !a.phantomSwooping && --a.phantomSweep <= 0)
		{
			a.phantomSwooping = true;
			PhantomAnchorOverPlayer(a);
			a.phantomSweep = UnityEngine.Random.Range(8, 12) * 20;
			MinecraftAudio.PlayAt("entity.phantom.swoop", feetPosition, 10f, 0.95f + UnityEngine.Random.value * 0.1f);
		}
		if (a.phantomSwooping)
		{
			if (a.age >= a.phantomCats)
			{
				a.phantomCats = a.age + 20;
				bool flag2 = false;
				Bounds bodyBounds = a.health.BodyBounds;
				bodyBounds.Expand(32f * unitsPerBlock);
				foreach (Actor actor in actors)
				{
					if (actor.definition.id == "minecraft:cat" && actor.health != null && actor.health.IsAvailable && bodyBounds.Intersects(actor.health.BodyBounds))
					{
						flag2 = true;
						MinecraftAudio.PlayAt("entity.cat.hiss", actor.health.FeetPosition);
					}
				}
				if (flag2)
				{
					a.HasPlayerTarget = false;
					a.phantomSwooping = false;
					a.phantomScan = 60;
					NextPhantomCircle(a);
				}
			}
			if (a.phantomSwooping)
			{
				a.phantomWanted = PlayerBounds().center;
				Bounds bodyBounds2 = a.health.BodyBounds;
				bodyBounds2.Expand(0.4f * unitsPerBlock);
				if (bodyBounds2.Intersects(PlayerBounds()))
				{
					combat.ReceiveNpcAttack(a.health, 6 + a.PhantomSize);
					MinecraftAudio.PlayAt("entity.phantom.bite", feetPosition);
					a.phantomSwooping = false;
				}
				else if (a.phantomCollision || a.health.HurtTicks > 0)
				{
					a.phantomSwooping = false;
				}
				if (!a.phantomSwooping)
				{
					a.HasPlayerTarget = false;
					a.phantomScan = 60;
					NextPhantomCircle(a);
				}
			}
		}
		if (!a.phantomSwooping && a.age % 2 == 0)
		{
			bool flag3 = false;
			if (UnityEngine.Random.Range(0, 175) == 0)
			{
				a.phantomHeight = -4f + UnityEngine.Random.value * 9f;
				flag3 = true;
			}
			if (UnityEngine.Random.Range(0, 125) == 0)
			{
				if ((a.phantomRadius += 1f) > 15f)
				{
					a.phantomRadius = 5f;
					a.phantomClockwise = 0f - a.phantomClockwise;
				}
				flag3 = true;
			}
			if (UnityEngine.Random.Range(0, 225) == 0)
			{
				a.phantomAngle = UnityEngine.Random.value * 2f * MathF.PI;
				flag3 = true;
			}
			if ((a.phantomWanted - feetPosition).sqrMagnitude < 4f * unitsPerBlock * unitsPerBlock)
			{
				flag3 = true;
			}
			if (a.phantomWanted.y < feetPosition.y && MinecraftLargeFireball.RaycastSolid(motor, new Ray(feetPosition, Vector3.down), unitsPerBlock, out var nearest))
			{
				a.phantomHeight = Mathf.Max(1f, a.phantomHeight);
				flag3 = true;
			}
			if (a.phantomWanted.y > feetPosition.y && MinecraftLargeFireball.RaycastSolid(motor, new Ray(feetPosition + Vector3.up * a.Height * unitsPerBlock, Vector3.up), unitsPerBlock, out nearest))
			{
				a.phantomHeight = Mathf.Min(-1f, a.phantomHeight);
				flag3 = true;
			}
			if (flag3)
			{
				NextPhantomCircle(a);
			}
		}
		if (a.phantomCollision)
		{
			a.health.transform.Rotate(0f, 180f, 0f);
			a.phantomMoveSpeed = 0.1f;
		}
		Vector3 vector2 = (a.phantomWanted - feetPosition) / unitsPerBlock;
		float magnitude = new Vector2(vector2.x, vector2.z).magnitude;
		if (magnitude > 1E-05f)
		{
			float num = 1f - Mathf.Abs(vector2.y * 0.7f) / magnitude;
			vector2.x *= num;
			vector2.z *= num;
			magnitude = new Vector2(vector2.x, vector2.z).magnitude;
			float magnitude2 = vector2.magnitude;
			float y = a.health.transform.eulerAngles.y;
			float target = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
			float num2 = Mathf.MoveTowardsAngle(y, target, 4f);
			a.health.transform.rotation = Quaternion.Euler(0f, num2, 0f);
			a.phantomMoveSpeed = ((Mathf.Abs(Mathf.DeltaAngle(y, num2)) < 3f) ? Mathf.MoveTowards(a.phantomMoveSpeed, 1.8f, 0.005f * (1.8f / a.phantomMoveSpeed)) : Mathf.MoveTowards(a.phantomMoveSpeed, 0.2f, 0.025f));
			a.PhantomPitch = Mathf.Atan2(vector2.y, magnitude) * 57.29578f;
			Vector3 vector3 = new Vector3(a.phantomMoveSpeed * Mathf.Sin(num2 * (MathF.PI / 180f)) * Mathf.Abs(vector2.x / magnitude2), a.phantomMoveSpeed * Mathf.Sin(a.PhantomPitch * (MathF.PI / 180f)) * Mathf.Abs(vector2.y / magnitude2), a.phantomMoveSpeed * Mathf.Cos(num2 * (MathF.PI / 180f)) * Mathf.Abs(vector2.z / magnitude2));
			a.specialVelocity += (vector3 - a.specialVelocity) * 0.2f;
		}
		Vector3 feetPosition2 = a.health.FeetPosition;
		Vector3 specialVelocity = a.specialVelocity;
		MoveGhast(a);
		Vector3 vector4 = (a.health.FeetPosition - feetPosition2) / unitsPerBlock;
		a.phantomCollision = Mathf.Abs(vector4.x - specialVelocity.x) > 0.0001f || Mathf.Abs(vector4.z - specialVelocity.z) > 0.0001f;
		a.body.rotation = Quaternion.identity;
		a.Goal = (a.phantomSwooping ? "phantom_swoop" : "phantom_circle");
		double num3 = (double)a.health.GetInstanceID() * 3.0 + (double)a.age;
		float num4 = (float)Math.Cos(num3 * 7.448451 * Math.PI / 180.0 + Math.PI);
		float num5 = (float)Math.Cos((num3 + 1.0) * 7.448451 * Math.PI / 180.0 + Math.PI);
		if (num4 > 0f && num5 <= 0f)
		{
			MinecraftAudio.PlayAt("entity.phantom.flap", feetPosition, 0.95f + UnityEngine.Random.value * 0.05f, 0.95f + UnityEngine.Random.value * 0.05f);
		}
		float f = a.health.transform.eulerAngles.y * (MathF.PI / 180f);
		float num6 = a.definition.width * a.aquaticScale * 1.48f * unitsPerBlock;
		float num7 = (0.3f + num4 * 0.45f) * a.Height * 2.5f * unitsPerBlock;
		Vector3 vector5 = new Vector3(Mathf.Cos(f) * num6, 0f, Mathf.Sin(f) * num6);
		MinecraftVisualEffects.SourceParticle("mycelium", feetPosition + Vector3.up * num7 + vector5, Vector3.zero);
		MinecraftVisualEffects.SourceParticle("mycelium", feetPosition + Vector3.up * num7 - vector5, Vector3.zero);
		WildlifeAmbient(a);
		return true;
	}

	private bool DropPhantomLoot(Actor a)
	{
		if (a.definition.id != "minecraft:phantom")
		{
			return false;
		}
		if (a.health.RecentlyHitByPlayer)
		{
			Drop(a, "phantom_membrane", UnityEngine.Random.Range(0, 2) + Mathf.FloorToInt(UnityEngine.Random.value * (float)inventory.Held.GetEnchantment("looting") + 0.5f));
		}
		return true;
	}

	public static bool IsPiglinFamily(string id)
	{
		if (!(id == "minecraft:piglin") && !(id == "minecraft:piglin_brute"))
		{
			return id == "minecraft:zombified_piglin";
		}
		return true;
	}

	private void InitializePiglin(Actor a, bool initialize)
	{
		if (!IsPiglinFamily(a.definition.id))
		{
			return;
		}
		string id = a.definition.id;
		if (id == "minecraft:piglin" && initialize && UnityEngine.Random.value < 0.2f)
		{
			SetBaby(a, baby: true);
		}
		if (id == "minecraft:piglin_brute")
		{
			a.WildlifeWeapon = new MinecraftItemStack("golden_axe");
		}
		else if (id == "minecraft:zombified_piglin")
		{
			a.WildlifeWeapon = new MinecraftItemStack((UnityEngine.Random.Range(0, 20) == 0) ? "golden_spear" : "golden_sword");
		}
		else if (!a.IsBaby)
		{
			a.WildlifeWeapon = new MinecraftItemStack((UnityEngine.Random.value < 0.5f) ? "crossbow" : ((UnityEngine.Random.Range(0, 10) == 0) ? "golden_spear" : "golden_sword"));
			string[] array = new string[4] { "golden_helmet", "golden_chestplate", "golden_leggings", "golden_boots" };
			foreach (string itemId in array)
			{
				if (UnityEngine.Random.value < 0.1f)
				{
					MinecraftItemStack minecraftItemStack = new MinecraftItemStack(itemId);
					a.piglinArmor.Add(minecraftItemStack);
					a.health.armor += minecraftItemStack.Definition?.armor ?? 0f;
				}
			}
		}
		a.piglinHuntTicks = UnityEngine.Random.Range(600, 2401);
		if (a.WildlifeWeapon != null)
		{
			a.health.experienceReward += UnityEngine.Random.Range(1, 4);
		}
	}

	private bool PlayerWearsGold()
	{
		for (int i = 36; i <= 39; i++)
		{
			MinecraftItemStack slot = inventory.GetSlot(i);
			if (slot != null && !slot.IsEmpty && slot.id.StartsWith("minecraft:golden_", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public void OnPiglinDamaged(MinecraftNpcHealth victim, bool playerSource, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(victim);
		if (actor == null || !IsPiglinFamily(actor.definition.id) || victim.IsDead || (!playerSource && (attacker == null || attacker == victim || !attacker.IsAvailable || (IsPiglinFamily(attacker.EntityId) && attacker.EntityId != "minecraft:zombified_piglin"))))
		{
			return;
		}
		actor.PiglinAdmireTicks = 0;
		actor.piglinOffhand = null;
		if (playerSource)
		{
			actor.piglinAdmireDisabled = 400;
		}
		SetPiglinAnger(actor, playerSource, attacker);
		float unitsPerBlock = motor.unitsPerBlock;
		float num = ((actor.definition.id == "minecraft:zombified_piglin") ? 35 : 16);
		foreach (Actor actor2 in actors)
		{
			if (actor2 != actor && !(actor2.health == null) && actor2.health.IsAvailable && IsPiglinFamily(actor2.definition.id) && actor.definition.id == "minecraft:zombified_piglin" == (actor2.definition.id == "minecraft:zombified_piglin"))
			{
				Vector3 vector = actor2.health.FeetPosition - victim.FeetPosition;
				if (!(Mathf.Abs(vector.x) > num * unitsPerBlock) && !(Mathf.Abs(vector.z) > num * unitsPerBlock) && !(Mathf.Abs(vector.y) > 10f * unitsPerBlock))
				{
					SetPiglinAnger(actor2, playerSource, attacker);
				}
			}
		}
	}

	private void SetPiglinAnger(Actor a, bool player, MinecraftNpcHealth attacker)
	{
		bool flag = a.definition.id == "minecraft:zombified_piglin";
		a.PiglinAngerTicks = (flag ? UnityEngine.Random.Range(400, 781) : 600);
		a.HasPlayerTarget = player;
		a.mobTarget = (player ? null : WildlifeTarget(attacker));
		a.pathAge = 0;
		if (a.IsBaby && !flag)
		{
			a.piglinFleeTicks = 100;
			a.piglinThreat = (player ? base.transform.position : attacker.FeetPosition);
		}
		if (flag)
		{
			a.piglinAngerSound = UnityEngine.Random.Range(0, 21);
			a.piglinAlertTicks = UnityEngine.Random.Range(80, 121);
		}
	}

	public void AngerPiglinsAtPlayer(Vector3 position, bool requireSight)
	{
		if (manager.isCreative || manager.isSpectator)
		{
			return;
		}
		float num = 16f * motor.unitsPerBlock;
		foreach (Actor actor in actors)
		{
			if (actor.definition.id == "minecraft:piglin" && actor.health != null && actor.health.IsAvailable && !RaidHasTarget(actor) && Mathf.Abs(actor.health.FeetPosition.x - position.x) <= num && Mathf.Abs(actor.health.FeetPosition.y - position.y) <= num && Mathf.Abs(actor.health.FeetPosition.z - position.z) <= num && (!requireSight || Visible(actor, PlayerBounds().center)))
			{
				SetPiglinAnger(actor, player: true, null);
			}
		}
	}

	private bool TickPiglin(Actor a)
	{
		if (!IsPiglinFamily(a.definition.id))
		{
			return false;
		}
		bool flag = a.definition.id == "minecraft:zombified_piglin";
		bool flag2 = a.definition.id == "minecraft:piglin_brute";
		if (!flag)
		{
			if (!a.PiglinImmuneToZombification)
			{
				if (++a.PiglinTimeInOverworld > 300)
				{
					ConvertPiglin(a);
					return true;
				}
			}
			else
			{
				a.PiglinTimeInOverworld = 0;
			}
		}
		if (a.piglinAdmireDisabled > 0)
		{
			a.piglinAdmireDisabled--;
		}
		if (a.PiglinAngerTicks > 0 && (!flag || !a.HasPlayerTarget))
		{
			a.PiglinAngerTicks--;
		}
		if (a.WildlifeSwingTicks > 0)
		{
			a.WildlifeSwingTicks--;
		}
		if (a.health.IsMounted)
		{
			return true;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 desired = Vector3.zero;
		float num = 0.6f;
		if (flag)
		{
			if (a.piglinAngerSound >= 0 && a.piglinAngerSound-- == 0)
			{
				MinecraftAudio.PlayAt("entity.zombified_piglin.angry", feetPosition, 2f, 1.8f * (1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f));
			}
			if (a.PiglinAngerTicks == 0)
			{
				a.HasPlayerTarget = false;
				a.mobTarget = null;
			}
			if (RaidHasTarget(a) && --a.piglinAlertTicks <= 0)
			{
				a.piglinAlertTicks = UnityEngine.Random.Range(80, 121);
				if (Visible(a, RaidTargetEye(a)))
				{
					foreach (Actor actor in actors)
					{
						if (actor != a && !(actor.definition.id != "minecraft:zombified_piglin") && !(actor.health == null) && actor.health.IsAvailable && !RaidHasTarget(actor))
						{
							Vector3 vector = actor.health.FeetPosition - feetPosition;
							if (Mathf.Abs(vector.x) <= 35f * unitsPerBlock && Mathf.Abs(vector.z) <= 35f * unitsPerBlock && Mathf.Abs(vector.y) <= 10f * unitsPerBlock)
							{
								SetPiglinAnger(actor, a.HasPlayerTarget, a.mobTarget?.health);
							}
						}
					}
				}
			}
		}
		if (a.HasPlayerTarget && (manager.isCreative || manager.isSpectator || stats.IsDead || Vector3.Distance(feetPosition, base.transform.position) > (float)(flag ? 35 : (flag2 ? 12 : 16)) * unitsPerBlock))
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable))
		{
			a.mobTarget = null;
		}
		if (!flag && !flag2 && a.age % 20 == 0)
		{
			foreach (Actor actor2 in actors)
			{
				if (actor2 != a && actor2.health != null && actor2.health.IsAvailable && (actor2.definition.id == "minecraft:zombified_piglin" || actor2.definition.id == "minecraft:zoglin") && (actor2.health.FeetPosition - feetPosition).sqrMagnitude < 36f * unitsPerBlock * unitsPerBlock && Visible(a, actor2.health.BodyBounds.center))
				{
					a.piglinThreat = actor2.health.FeetPosition;
					a.piglinFleeTicks = UnityEngine.Random.Range(100, 141);
					break;
				}
			}
		}
		if (a.piglinFleeTicks > 0)
		{
			a.piglinFleeTicks--;
			desired = Direction(a, feetPosition + (feetPosition - a.piglinThreat).normalized * 12f * unitsPerBlock);
			num = 1f;
			a.Goal = "piglin_avoid";
			a.HasPlayerTarget = false;
			a.mobTarget = null;
		}
		else if (a.PiglinAdmireTicks > 0)
		{
			if (--a.PiglinAdmireTicks == 0)
			{
				if (!a.IsBaby && a.piglinOffhand?.id == "minecraft:gold_ingot")
				{
					PiglinBarter(a);
				}
				a.piglinOffhand = null;
			}
			a.Goal = "piglin_admire";
		}
		else
		{
			if (!flag && !a.IsBaby && a.age % 20 == 0 && !RaidHasTarget(a))
			{
				SelectPiglinTarget(a, flag2);
			}
			if (RaidHasTarget(a))
			{
				Vector3 vector2 = RaidTargetFeet(a);
				bool flag3 = Visible(a, RaidTargetEye(a));
				float num2 = Vector3.Distance(feetPosition, vector2) / unitsPerBlock;
				num = 1f;
				if (a.WildlifeWeapon?.id == "minecraft:crossbow")
				{
					if (num2 < 5f && flag3)
					{
						desired = (feetPosition - vector2).normalized;
						num = 0.75f;
					}
					else if (num2 > 8f || !flag3)
					{
						desired = Direction(a, vector2);
					}
					if (flag3 && num2 <= 8f)
					{
						TickPiglinCrossbow(a, vector2);
					}
					a.Goal = "piglin_crossbow";
				}
				else
				{
					MinecraftItemStack wildlifeWeapon = a.WildlifeWeapon;
					if (wildlifeWeapon != null && wildlifeWeapon.Definition?.spear == true)
					{
						desired = TickPiglinSpear(a, vector2, flag3);
						a.Goal = ((a.PiglinSpearState == 2) ? "piglin_spear_retreat" : ((a.PiglinSpearState == 1) ? "piglin_spear_charge" : "piglin_spear_approach"));
					}
					else
					{
						desired = Direction(a, vector2);
						Bounds bodyBounds = a.health.BodyBounds;
						bodyBounds.Expand(new Vector3(1.2f, 0f, 1.2f) * unitsPerBlock);
						if (a.attackCooldown <= 0 && flag3 && bodyBounds.Intersects(a.HasPlayerTarget ? PlayerBounds() : a.mobTarget.health.BodyBounds))
						{
							float num3 = a.definition.damage + Mathf.Max(0f, (a.WildlifeWeapon?.Definition?.attackDamage ?? 1f) - 1f);
							a.attackCooldown = 20;
							a.WildlifeSwingTicks = 6;
							if (a.HasPlayerTarget)
							{
								combat.ReceiveNpcAttack(a.health, num3);
							}
							else
							{
								a.mobTarget.health.DamageByType(num3, feetPosition, "minecraft:mob_attack", playerSource: false, a.health);
							}
						}
						a.Goal = "piglin_melee";
					}
				}
			}
			else
			{
				a.PiglinSpearState = (a.PiglinSpearTicks = 0);
				a.piglinSpearReposition = false;
				if (a.CrossbowState == 1)
				{
					a.CrossbowState = 0;
					a.CrossbowUseTicks = 0;
				}
				if (!flag && !flag2 && a.piglinAdmireDisabled == 0 && a.age % 10 == 0)
				{
					FindPiglinGold(a, ref desired);
				}
				if (desired.sqrMagnitude == 0f)
				{
					if (a.age % 120 == 0)
					{
						a.wander = RandomDestination(a, 10);
					}
					if ((a.wander - feetPosition).sqrMagnitude > unitsPerBlock * unitsPerBlock)
					{
						desired = Direction(a, a.wander);
					}
				}
				a.Goal = "piglin_idle";
			}
		}
		float speed = ((!flag) ? 0.35f : ((!a.IsBaby && a.PiglinAngerTicks > 0) ? 0.28f : 0.23f)) * (a.IsBaby ? 1.5f : 1f) * num * EffectSpeed(a);
		Move(a, desired, speed);
		FaceSimpleMob(a, desired);
		WildlifeAmbient(a);
		return true;
	}

	private void SelectPiglinTarget(Actor a, bool brute)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		float num = (brute ? 12 : 16);
		if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && (base.transform.position - a.health.FeetPosition).sqrMagnitude <= num * num * unitsPerBlock * unitsPerBlock && Visible(a, PlayerBounds().center) && (brute || a.PiglinAngerTicks > 0 || !PlayerWearsGold()))
		{
			a.HasPlayerTarget = true;
			return;
		}
		float num2 = num * num * unitsPerBlock * unitsPerBlock;
		foreach (Actor actor in actors)
		{
			if (actor == a || actor.health == null || !actor.health.IsAvailable || !Visible(a, actor.health.BodyBounds.center))
			{
				continue;
			}
			string id = actor.definition.id;
			if (!(id != "minecraft:wither_skeleton") || !(id != "minecraft:wither") || (id == "minecraft:hoglin" && !brute && !actor.IsBaby && a.piglinHuntTicks <= 0))
			{
				float sqrMagnitude = (actor.health.FeetPosition - a.health.FeetPosition).sqrMagnitude;
				if (sqrMagnitude < num2)
				{
					num2 = sqrMagnitude;
					a.mobTarget = actor;
				}
			}
		}
		a.piglinHuntTicks -= 20;
		if (a.mobTarget?.definition.id == "minecraft:hoglin")
		{
			a.piglinHuntTicks = UnityEngine.Random.Range(600, 2401);
		}
	}

	private Vector3 TickPiglinSpear(Actor a, Vector3 target, bool visible)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		float num = Vector3.Distance(a.health.FeetPosition, target) / unitsPerBlock;
		float[] spearParameters = a.WildlifeWeapon.Definition.spearParameters;
		if (spearParameters == null || spearParameters.Length < 9)
		{
			return Direction(a, target);
		}
		if (a.PiglinSpearState == 0)
		{
			if (num > 10f)
			{
				return Direction(a, target);
			}
			a.PiglinSpearState = 1;
			a.PiglinSpearTicks = 0;
			a.piglinSpearContact = 0;
			a.piglinSpearReposition = false;
			MinecraftAudio.PlayAt("item.spear.use", a.health.FeetPosition);
		}
		if (a.PiglinSpearState == 2)
		{
			if (++a.PiglinSpearTicks >= 100 || (a.piglinSpearAway - a.health.FeetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock)
			{
				a.PiglinSpearState = 0;
				a.PiglinSpearTicks = 0;
				return Vector3.zero;
			}
			return Direction(a, a.piglinSpearAway);
		}
		a.PiglinSpearTicks++;
		if (a.PiglinSpearTicks >= (int)((spearParameters[2] + spearParameters[7]) * 20f))
		{
			a.PiglinSpearState = 2;
			a.PiglinSpearTicks = 0;
			a.piglinSpearAway = PiglinSpearRetreat(a, target, Mathf.Max(0f, 9f - num), Mathf.Max(1f, 11f - num));
			return Direction(a, a.piglinSpearAway);
		}
		if (a.piglinSpearContact > 0)
		{
			a.piglinSpearContact--;
		}
		if (visible && a.PiglinSpearTicks >= (int)(spearParameters[2] * 20f) && a.piglinSpearContact == 0)
		{
			Vector3 vector = a.health.FeetPosition + Vector3.up * SimpleMobEyeHeight(a) * unitsPerBlock;
			Vector3 normalized = (RaidTargetEye(a) - vector).normalized;
			Ray ray = new Ray(vector, normalized);
			Bounds bounds = (a.HasPlayerTarget ? PlayerBounds() : a.mobTarget.health.HitBounds);
			bounds.Expand(0.25f * unitsPerBlock);
			if (bounds.IntersectRay(ray, out var distance) && distance >= 2f * unitsPerBlock && distance <= 4.5f * unitsPerBlock && !MinecraftLargeFireball.RaycastSolid(motor, ray, distance, out var _))
			{
				a.piglinSpearContact = 10;
				int num2 = a.PiglinSpearTicks - (int)(spearParameters[2] * 20f);
				float num3 = Vector3.Dot(normalized, new Vector3(a.vx, a.vertical, a.vz) * 20f);
				float num4 = Mathf.Max(0f, num3 - Vector3.Dot(rhs: (a.HasPlayerTarget ? (motor.ToWorld(motor.Simulation.lastMovement) / unitsPerBlock) : ((a.mobTarget.renderCurrent - a.mobTarget.renderPrevious) / unitsPerBlock)) * 20f, lhs: normalized));
				bool flag = (float)num2 <= spearParameters[7] * 20f && num4 >= spearParameters[8] * 0.2f;
				bool flag2 = (float)num2 <= spearParameters[5] * 20f && num3 >= spearParameters[6] * 0.2f;
				bool flag3 = (float)num2 <= spearParameters[3] * 20f && num3 >= spearParameters[4] * 0.2f;
				float amount = a.definition.damage + Mathf.Floor(num4 * spearParameters[1]);
				if (a.HasPlayerTarget)
				{
					if (flag)
					{
						MinecraftDeathMessageContext.Record("minecraft:mob_attack", a.health.DisplayName, null, a.WildlifeWeapon);
						stats.DamageByType(amount, "minecraft:mob_attack", a.health.FeetPosition, livingNonPlayerSource: true);
					}
					if (flag2)
					{
						motor.Simulation.Knockback(0.4, 0f - normalized.x, 0f - normalized.z);
					}
					if (flag3)
					{
						GetComponent<MinecraftBoats>()?.Dismount();
						DismountAnimal();
						DismountLlama();
						DismountHappyGhast();
						GetComponent<MinecraftRails>()?.Dismount();
					}
				}
				else
				{
					if (flag)
					{
						a.mobTarget.health.DamageByType(amount, a.health.FeetPosition, "minecraft:mob_attack", playerSource: false, a.health);
					}
					if (flag2)
					{
						a.mobTarget.health.Knockback(0.4, normalized);
					}
					if (flag3)
					{
						DismountAnimalNpc(a.mobTarget.health);
						DismountHappyGhastNpc(a.mobTarget.health);
						GetComponent<MinecraftBoats>()?.DismountNpc(a.mobTarget.health);
					}
				}
				if (flag || flag2 || flag3)
				{
					MinecraftAudio.PlayAt("item.spear.hit", a.health.FeetPosition);
				}
			}
		}
		if (a.piglinSpearReposition)
		{
			if (!((a.piglinSpearAway - a.health.FeetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock))
			{
				return Direction(a, a.piglinSpearAway);
			}
			a.piglinSpearReposition = false;
		}
		if (num < 2f)
		{
			a.piglinSpearAway = PiglinSpearRetreat(a, target, Mathf.Max(0f, 6f - num), Mathf.Max(1f, 7f - num));
			a.piglinSpearReposition = true;
			return Direction(a, a.piglinSpearAway);
		}
		return Direction(a, target);
	}

	private Vector3 PiglinSpearRetreat(Actor a, Vector3 target, float min, float max)
	{
		Vector3 normalized = (a.health.FeetPosition - target).normalized;
		for (int i = 0; i < 10; i++)
		{
			if (NavMesh.SamplePosition(a.health.FeetPosition + Quaternion.Euler(0f, UnityEngine.Random.Range(-90f, 90f), 0f) * normalized * UnityEngine.Random.Range(min, max) * motor.unitsPerBlock, out var hit, 2f * motor.unitsPerBlock, -1) && SafeDestination(a, hit.position))
			{
				return hit.position;
			}
		}
		return a.health.FeetPosition;
	}

	private void TickPiglinCrossbow(Actor a, Vector3 target)
	{
		if (a.CrossbowState == 0)
		{
			a.CrossbowState = 1;
			a.CrossbowUseTicks = 0;
			a.CrossbowChargeDuration = Mathf.Max(1, 25 - 5 * a.WildlifeWeapon.GetEnchantment("quick_charge"));
		}
		else if (a.CrossbowState == 1)
		{
			a.CrossbowUseTicks++;
			if (a.CrossbowUseTicks == 5)
			{
				MinecraftAudio.PlayAt("item.crossbow.loading_start", a.health.FeetPosition, 0.5f);
			}
			if (a.CrossbowUseTicks == 13)
			{
				MinecraftAudio.PlayAt("item.crossbow.loading_middle", a.health.FeetPosition, 0.5f);
			}
			if (a.CrossbowUseTicks >= a.CrossbowChargeDuration)
			{
				a.CrossbowState = 2;
				a.crossbowAttackDelay = UnityEngine.Random.Range(20, 40);
				MinecraftAudio.PlayAt("item.crossbow.loading_end", a.health.FeetPosition);
			}
		}
		else if (a.CrossbowState == 2)
		{
			if (--a.crossbowAttackDelay <= 0)
			{
				a.CrossbowState = 3;
			}
		}
		else
		{
			ShootPillager(a, target);
			a.CrossbowState = 0;
			a.CrossbowUseTicks = 0;
		}
	}

	private void FindPiglinGold(Actor a, ref Vector3 desired)
	{
		if (!MinecraftCommandRules.GetBool("mob_griefing"))
		{
			return;
		}
		MinecraftDroppedItem minecraftDroppedItem = null;
		float num = 81f * motor.unitsPerBlock * motor.unitsPerBlock;
		foreach (MinecraftDroppedItem item in MinecraftDroppedItem.All)
		{
			if (!(item == null) && item.PickupDelayTicks <= 0 && item.stack != null && !item.stack.IsEmpty && !(item.stack.id != "minecraft:gold_ingot"))
			{
				float sqrMagnitude = (item.transform.position - a.health.FeetPosition).sqrMagnitude;
				if (sqrMagnitude < num && Visible(a, item.transform.position))
				{
					num = sqrMagnitude;
					minecraftDroppedItem = item;
				}
			}
		}
		if (minecraftDroppedItem == null)
		{
			return;
		}
		if (num <= 2f * motor.unitsPerBlock * motor.unitsPerBlock)
		{
			a.piglinOffhand = minecraftDroppedItem.Take(1);
			if (!a.piglinOffhand.IsEmpty)
			{
				a.PiglinAdmireTicks = 119;
			}
		}
		else
		{
			desired = Direction(a, minecraftDroppedItem.transform.position);
		}
	}

	private bool TryUsePiglin(Actor a, int slot)
	{
		if (a.definition.id != "minecraft:piglin" || a.IsBaby || a.PiglinAdmireTicks > 0 || a.piglinAdmireDisabled > 0 || inventory.GetSlot(slot)?.id != "minecraft:gold_ingot")
		{
			return false;
		}
		a.piglinOffhand = new MinecraftItemStack("gold_ingot");
		a.PiglinAdmireTicks = 119;
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		return true;
	}

	private void PiglinBarter(Actor a)
	{
		if (piglinBarters == null)
		{
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftEntities/piglin-bartering");
			if (textAsset == null)
			{
				return;
			}
			piglinBarters = JsonUtility.FromJson<PiglinBarterCatalog>(textAsset.text);
		}
		int num = 0;
		PiglinBarterEntry[] entries = piglinBarters.entries;
		foreach (PiglinBarterEntry piglinBarterEntry in entries)
		{
			num += piglinBarterEntry.weight;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		entries = piglinBarters.entries;
		foreach (PiglinBarterEntry piglinBarterEntry2 in entries)
		{
			num2 -= piglinBarterEntry2.weight;
			if (num2 >= 0)
			{
				continue;
			}
			MinecraftItemStack minecraftItemStack = new MinecraftItemStack(piglinBarterEntry2.id, UnityEngine.Random.Range(piglinBarterEntry2.minimum, piglinBarterEntry2.maximum + 1));
			if (!string.IsNullOrEmpty(piglinBarterEntry2.potion))
			{
				minecraftItemStack.components["minecraft:potion_contents"] = "{potion:\"" + piglinBarterEntry2.potion + "\"}";
			}
			if (!string.IsNullOrEmpty(piglinBarterEntry2.enchantment))
			{
				if (minecraftItemStack.id == "minecraft:book")
				{
					minecraftItemStack.id = "minecraft:enchanted_book";
				}
				minecraftItemStack.enchantments[piglinBarterEntry2.enchantment] = UnityEngine.Random.Range(1, 4);
			}
			Vector3 vector = a.health.FeetPosition + Vector3.up * SimpleMobEyeHeight(a) * motor.unitsPerBlock;
			Vector3 vector2 = ((!manager.isSpectator && Visible(a, PlayerBounds().center)) ? (base.transform.position + Vector3.up * motor.unitsPerBlock) : (a.wander + Vector3.up * motor.unitsPerBlock));
			MinecraftDroppedItem minecraftDroppedItem = MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, vector);
			Vector3 vector3 = (vector2 - vector).normalized * 0.3f;
			minecraftDroppedItem?.SetVelocity(new DVec(vector3.x, vector3.y + 0.1f, vector3.z));
			break;
		}
	}

	private void ConvertPiglin(Actor a)
	{
		if (a.piglinOffhand != null && !a.piglinOffhand.IsEmpty)
		{
			MinecraftDroppedItem.SpawnAt(inventory, a.piglinOffhand, a.health.FeetPosition);
			a.piglinOffhand = null;
		}
		Actor actor = ConvertSimpleMob(a, "minecraft:zombified_piglin", cured: false);
		if (actor == null)
		{
			return;
		}
		actor.WildlifeWeapon = a.WildlifeWeapon?.Clone();
		actor.piglinArmor.Clear();
		actor.health.armor = 2f;
		foreach (MinecraftItemStack item in a.piglinArmor)
		{
			actor.piglinArmor.Add(item.Clone());
			actor.health.armor += item.Definition?.armor ?? 0f;
		}
		actor.health.GiveEffect("nausea", 200, 0);
		MinecraftAudio.PlayAt((a.definition.id == "minecraft:piglin_brute") ? "entity.piglin_brute.converted_to_zombified" : "entity.piglin.converted_to_zombified", actor.health.FeetPosition);
	}

	private bool DropPiglinLoot(Actor a)
	{
		if (!IsPiglinFamily(a.definition.id))
		{
			return false;
		}
		int num = (a.health.RecentlyHitByPlayer ? inventory.Held.GetEnchantment("looting") : 0);
		if (a.definition.id == "minecraft:zombified_piglin")
		{
			Drop(a, "rotten_flesh", UnityEngine.Random.Range(0, 2) + Mathf.FloorToInt(UnityEngine.Random.value * (float)num + 0.5f));
			Drop(a, "gold_nugget", UnityEngine.Random.Range(0, 2) + Mathf.FloorToInt(UnityEngine.Random.value * (float)num + 0.5f));
			if (a.health.RecentlyHitByPlayer && UnityEngine.Random.value < 0.025f + 0.01f * (float)num)
			{
				Drop(a, "gold_ingot", 1);
			}
		}
		List<MinecraftItemStack> list = new List<MinecraftItemStack>(a.piglinArmor);
		if (a.WildlifeWeapon != null)
		{
			list.Add(a.WildlifeWeapon);
		}
		foreach (MinecraftItemStack item in list)
		{
			if (a.health.RecentlyHitByPlayer && UnityEngine.Random.value < 0.085f + 0.01f * (float)num)
			{
				MinecraftItemStack minecraftItemStack = item.Clone();
				minecraftItemStack.damage = UnityEngine.Random.Range(0, Mathf.Max(1, minecraftItemStack.MaxDamage));
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition);
			}
		}
		if (a.piglinOffhand != null)
		{
			MinecraftDroppedItem.SpawnAt(inventory, a.piglinOffhand, a.health.FeetPosition);
		}
		return true;
	}

	private void PowderSnowMotion(Actor actor, ref DVec movement)
	{
		if (!actor.health.SnowFeetInside)
		{
			return;
		}
		if (actor.health.CanWalkOnPowderSnow && !actor.CommandNoAI)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(actor.health.FeetPosition) + Vector3Int.up);
			if (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId == "minecraft:powder_snow" || MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state).Count == 0)
			{
				movement.y = Math.Max(movement.y, actor.grounded ? 0.42 : 0.2);
			}
		}
		movement = movement.Multiply(0.9, 1.5, 0.9);
		actor.vx = (actor.vz = (actor.vertical = 0f));
		actor.specialVelocity = Vector3.zero;
	}

	private bool TickPowderSnowConversion(Actor actor)
	{
		if (actor.definition.id != "minecraft:skeleton")
		{
			return false;
		}
		if (!actor.health.InPowderSnow)
		{
			actor.powderAfflictionTicks = -1;
			actor.powderConversionTicks = -1;
			return false;
		}
		if (actor.powderConversionTicks >= 0)
		{
			if (--actor.powderConversionTicks < 0)
			{
				Actor actor2 = ConvertSimpleMob(actor, "minecraft:stray", cured: false);
				if (actor2 != null)
				{
					MinecraftAudio.PlayAt("entity.skeleton.converted_to_stray", actor2.health.FeetPosition);
				}
				return actor2 != null;
			}
		}
		else if (++actor.powderAfflictionTicks >= 140)
		{
			actor.powderConversionTicks = 300;
		}
		return false;
	}

	private bool CrossesPowderSnow(Actor actor, DBox box, DVec movement)
	{
		if (actor.health.InPowderSnow)
		{
			return true;
		}
		DVec start = new DVec((box.min.x + box.max.x) * 0.5, box.min.y, (box.min.z + box.max.z) * 0.5);
		return GetComponent<MinecraftBlockWorld>().PowderSnowOnSegment(start, movement);
	}

	private bool TickRabbit(Actor a)
	{
		float scale = motor.unitsPerBlock;
		Vector3 feet = a.health.FeetPosition;
		float num = Vector3.Distance(feet, base.transform.position) / scale;
		bool flag = a.rabbitVariant == 99;
		Vector3 desired = Vector3.zero;
		float num2 = 0.6f;
		bool look = false;
		if (a.rabbitJumpTicks < a.rabbitJumpDuration)
		{
			a.rabbitJumpTicks++;
		}
		else if (a.rabbitJumpDuration > 0)
		{
			a.rabbitJumpDuration = (a.rabbitJumpTicks = 0);
			a.rabbitHopStart = -1;
		}
		if (a.rabbitJumpDelay > 0)
		{
			a.rabbitJumpDelay--;
		}
		if (a.rabbitCarrotTicks > 0)
		{
			a.rabbitCarrotTicks = Math.Max(0, a.rabbitCarrotTicks - UnityEngine.Random.Range(0, 3));
		}
		if (a.health.LastDamageAge <= 40)
		{
			MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(a.health.LastDamageType ?? "generic");
			if (definition != null && definition.Has("panic_causes") && !flag)
			{
				if (!a.panicking)
				{
					a.panicking = true;
					a.wander = PanicDestination(a);
				}
				SetGoal(a, "panic");
				desired = Direction(a, a.wander);
				num2 = 2.2f;
				if ((feet - a.wander).sqrMagnitude < 0.25f * scale * scale)
				{
					a.panicking = false;
				}
				goto IL_07a2;
			}
		}
		if (AnimalBreedGoal(a, out desired))
		{
			num2 = 0.8f;
		}
		else if (!manager.isSpectator && !stats.IsDead && num < 10f && HoldsFood(a))
		{
			SetGoal(a, "tempt");
			look = true;
			num2 = 1f;
			desired = ((num < 2.5f) ? Vector3.zero : Direction(a, base.transform.position));
		}
		else if (flag)
		{
			if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable))
			{
				a.mobTarget = null;
			}
			a.HasPlayerTarget = !manager.isCreative && !manager.isSpectator && !stats.IsDead && num < 16f && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * scale);
			if (!a.HasPlayerTarget && a.mobTarget == null)
			{
				a.mobTarget = actors.FirstOrDefault((Actor n) => n.definition.id == "minecraft:wolf" && n.health != null && n.health.IsAvailable && (n.health.FeetPosition - feet).sqrMagnitude < 256f * scale * scale && Visible(a, n.health.BodyBounds.center));
			}
			if (a.HasPlayerTarget || a.mobTarget != null)
			{
				SetGoal(a, "attack");
				num2 = 1.4f;
				Vector3 destination = (a.HasPlayerTarget ? base.transform.position : a.mobTarget.health.FeetPosition);
				desired = Direction(a, destination);
				if ((a.HasPlayerTarget ? WithinMeleeRange(a) : WithinCompanionMelee(a, a.mobTarget.health)) && a.attackCooldown == 0 && Visible(a, a.HasPlayerTarget ? (base.transform.position + Vector3.up * motor.EyeHeight * scale) : a.mobTarget.health.BodyBounds.center))
				{
					if (a.HasPlayerTarget)
					{
						combat.ReceiveNpcAttack(a.health, 8f);
					}
					else
					{
						a.mobTarget.health.DamageByType(8f, feet, "mob_attack", playerSource: false, a.health);
					}
					a.attackCooldown = 20;
					MinecraftAudio.PlayAt("entity.rabbit.attack", feet);
				}
			}
			else
			{
				desired = CompanionWander(a, a.age % 2 == 0, out look);
			}
		}
		else
		{
			Vector3? vector = null;
			float num3 = float.MaxValue;
			if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && num < 8f && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * scale))
			{
				vector = base.transform.position;
				num3 = num;
			}
			foreach (Actor actor in actors)
			{
				if (actor.health == null || !actor.health.IsAvailable || actor == a)
				{
					continue;
				}
				float num4 = ((actor.definition.id == "minecraft:wolf") ? 10 : (actor.definition.hostile ? 4 : 0));
				if (num4 != 0f)
				{
					float num5 = Vector3.Distance(actor.health.FeetPosition, feet) / scale;
					if (num5 < num4 && num5 < num3 && Visible(a, actor.health.BodyBounds.center))
					{
						num3 = num5;
						vector = actor.health.FeetPosition;
					}
				}
			}
			if (vector.HasValue)
			{
				desired = CompanionAvoid(a, vector.Value);
				num2 = 2.2f;
			}
			else if (RabbitGarden(a, out desired))
			{
				num2 = 0.7f;
			}
			else
			{
				desired = CompanionWander(a, a.age % 2 == 0, out look);
			}
		}
		goto IL_07a2;
		IL_07a2:
		if (a.grounded && !a.rabbitWasGrounded)
		{
			a.rabbitJumpDelay = ((num2 < 2.2f) ? 10 : 3);
		}
		bool flag2 = desired.sqrMagnitude > 0.0001f;
		if (a.grounded && flag2 && a.rabbitJumpDelay == 0)
		{
			float num6 = ((num2 <= 0.6f) ? 0.2f : 0.3f);
			if (a.rabbitCollision || a.waypoint.y > feet.y + 0.5f * scale)
			{
				num6 = 0.5f;
			}
			a.vertical = num6 + 0.1f * (float)Mathf.Max(0, a.health.Amplifier("jump_boost") + 1);
			if (a.vx * a.vx + a.vz * a.vz < 0.01f)
			{
				a.vx += desired.x * 0.1f;
				a.vz += desired.z * 0.1f;
			}
			a.rabbitJumpDuration = 15;
			a.rabbitJumpTicks = 0;
			a.rabbitHopStart = a.age;
			a.rabbitIdleStart = -1;
			MinecraftAudio.PlayAt("entity.rabbit.jump", feet, 0.4f, ((UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f + 1f) * 0.8f);
		}
		else if (a.grounded)
		{
			desired = Vector3.zero;
			a.vx = (a.vz = 0f);
		}
		a.rabbitWasGrounded = a.grounded;
		if (a.FluidKind != null)
		{
			a.vertical += 0.04f;
			num2 = 1.5f;
		}
		CompanionMove(a, desired, num2, look);
		if (a.rabbitHopStart < 0 && !MinecraftLeads.IsLeashed(a.health) && --a.rabbitIdleDelay <= 0)
		{
			a.rabbitIdleDelay = UnityEngine.Random.Range(180, 220);
			a.rabbitIdleStart = a.age;
		}
		if (a.rabbitIdleStart >= 0 && a.age - a.rabbitIdleStart > 100)
		{
			a.rabbitIdleStart = -1;
		}
		TickCompanionAmbient(a);
		return true;
	}

	private bool RabbitGarden(Actor a, out Vector3 desired)
	{
		desired = Vector3.zero;
		if (!MinecraftCommandRules.GetBool("mob_griefing") || a.rabbitCarrotTicks > 0)
		{
			return false;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		float unitsPerBlock = motor.unitsPerBlock;
		if (a.rabbitGardenDelay > 0)
		{
			a.rabbitGardenDelay--;
		}
		MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(MinecraftBlockWorld.WorldCell(a.wander));
		if (!(a.Goal == "raid_garden") || !(minecraftPlacedBlock != null) || !(minecraftPlacedBlock.blockId == "minecraft:carrots"))
		{
			if (a.rabbitGardenDelay > 0)
			{
				return false;
			}
			a.rabbitGardenDelay = UnityEngine.Random.Range(200, 400);
			float num = 256f * unitsPerBlock * unitsPerBlock;
			minecraftPlacedBlock = null;
			foreach (MinecraftPlacedBlock placedBlock in component.PlacedBlocks)
			{
				if (placedBlock == null || placedBlock.blockId != "minecraft:carrots" || MinecraftBlockConnections.Value(placedBlock.state, "age") != "7")
				{
					continue;
				}
				MinecraftPlacedBlock minecraftPlacedBlock2 = component.BlockAt(placedBlock.cell + Vector3Int.down);
				if (!(minecraftPlacedBlock2 == null) && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock2.blockId, "supports_crops"))
				{
					float sqrMagnitude = (placedBlock.transform.position - a.health.FeetPosition).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						minecraftPlacedBlock = placedBlock;
					}
				}
			}
			if (minecraftPlacedBlock == null)
			{
				return false;
			}
			a.wander = MinecraftBlockWorld.CellOrigin(minecraftPlacedBlock.cell) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock;
		}
		SetGoal(a, "raid_garden");
		desired = Direction(a, a.wander);
		if ((a.wander - a.health.FeetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock)
		{
			int.TryParse(MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "age"), out var result);
			if (result <= 0)
			{
				component.RemoveForPriming(minecraftPlacedBlock, dropContents: false);
			}
			else
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
				dictionary["age"] = (result - 1).ToString();
				component.UpdatePlacedState(minecraftPlacedBlock, dictionary);
				MinecraftSculk.Emit(11, a.wander, player: false, sneaking: false, a.health);
			}
			a.rabbitCarrotTicks = 40;
			a.rabbitGardenDelay = 10;
			SetGoal(a, "idle");
		}
		return true;
	}

	public static bool IsRaidMob(string id)
	{
		if (!(id == "minecraft:evoker") && !(id == "minecraft:vex"))
		{
			return id == "minecraft:ravager";
		}
		return true;
	}

	private void InitializeRaidMob(Actor a)
	{
		if (a.definition.id == "minecraft:vex")
		{
			a.WildlifeWeapon = new MinecraftItemStack("minecraft:iron_sword");
		}
		if (a.definition.id == "minecraft:ravager")
		{
			a.health.knockbackResistance = 0.75f;
		}
		if (a.definition.id == "minecraft:sheep")
		{
			int num = UnityEngine.Random.Range(0, 100);
			a.SheepColor = ((num < 5) ? "black" : ((num < 10) ? "gray" : ((num < 15) ? "light_gray" : ((num < 18) ? "brown" : ((UnityEngine.Random.Range(0, 500) == 0) ? "pink" : "white")))));
		}
	}

	private bool TickRaidMob(Actor a)
	{
		if (!IsRaidMob(a.definition.id))
		{
			return false;
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return true;
		}
		a.body.rotation = Quaternion.identity;
		if (a.definition.id == "minecraft:vex")
		{
			TickVex(a);
		}
		else
		{
			SelectRaidTarget(a);
			if (a.definition.id == "minecraft:evoker")
			{
				TickEvoker(a);
			}
			else
			{
				TickRavager(a);
			}
		}
		WildlifeAmbient(a);
		return true;
	}

	private void SelectRaidTarget(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		float num = ((a.definition.id == "minecraft:evoker") ? 12 : 32);
		bool flag = a.age == 1 || a.age % 2 == 0;
		bool flag2 = !manager.isCreative && !manager.isSpectator && !stats.IsDead && Vector3.Distance(base.transform.position, a.health.FeetPosition) <= num * unitsPerBlock;
		if (!flag2)
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable || Vector3.Distance(a.mobTarget.health.FeetPosition, a.health.FeetPosition) > num * unitsPerBlock))
		{
			a.mobTarget = null;
		}
		if (a.HasPlayerTarget || a.mobTarget != null)
		{
			if (flag)
			{
				if (Visible(a, a.HasPlayerTarget ? PlayerBounds().center : a.mobTarget.health.BodyBounds.center))
				{
					a.unseenTicks = 0;
				}
				else if (++a.unseenTicks > ((a.definition.id == "minecraft:evoker" || a.wildlifeRetaliating) ? 150 : 30))
				{
					a.HasPlayerTarget = false;
					a.mobTarget = null;
					a.wildlifeRetaliating = false;
				}
			}
			if (a.HasPlayerTarget || a.mobTarget != null)
			{
				return;
			}
		}
		if (!flag || UnityEngine.Random.Range(0, 5) != 0)
		{
			return;
		}
		if (flag2 && Visible(a, PlayerBounds().center))
		{
			a.HasPlayerTarget = true;
			a.unseenTicks = 0;
			a.pathAge = 0;
			return;
		}
		float num2 = num * num * unitsPerBlock * unitsPerBlock;
		foreach (Actor actor in actors)
		{
			if (actor == a || actor.health == null || !actor.health.IsAvailable)
			{
				continue;
			}
			bool flag3 = actor.definition.id == "minecraft:villager" || actor.definition.id == "minecraft:wandering_trader";
			if ((flag3 || !(actor.definition.id != "minecraft:iron_golem")) && (!(a.definition.id == "minecraft:ravager" && flag3) || !actor.IsBaby) && (!(a.definition.id != "minecraft:evoker") || Visible(a, actor.health.BodyBounds.center)))
			{
				float sqrMagnitude = (actor.health.FeetPosition - a.health.FeetPosition).sqrMagnitude;
				if (!(Mathf.Abs(actor.health.FeetPosition.y - a.health.FeetPosition.y) > 4f * unitsPerBlock) && !(sqrMagnitude >= num2))
				{
					num2 = sqrMagnitude;
					a.mobTarget = actor;
					a.unseenTicks = 0;
					a.pathAge = 0;
				}
			}
		}
	}

	private bool RaidHasTarget(Actor a)
	{
		if (!a.HasPlayerTarget)
		{
			if (a.mobTarget != null && a.mobTarget.health != null)
			{
				return a.mobTarget.health.IsAvailable;
			}
			return false;
		}
		return true;
	}

	private Vector3 RaidTargetFeet(Actor a)
	{
		if (!a.HasPlayerTarget)
		{
			if (a.mobTarget == null)
			{
				return a.health.FeetPosition;
			}
			return a.mobTarget.health.FeetPosition;
		}
		return base.transform.position;
	}

	private Vector3 RaidTargetEye(Actor a)
	{
		if (!a.HasPlayerTarget)
		{
			if (a.mobTarget == null)
			{
				return a.health.FeetPosition;
			}
			return a.mobTarget.health.BodyBounds.center + Vector3.up * a.mobTarget.health.BodyBounds.extents.y * 0.7f;
		}
		return base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock;
	}

	public void OnRaidMobDamaged(MinecraftNpcHealth victim, bool playerSource, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(victim);
		if (actor == null || !IsRaidMob(actor.definition.id) || victim.IsDead || (!playerSource && (attacker == null || attacker == victim || !attacker.IsAvailable || IsIllagerAlly(attacker.EntityId) || attacker.EntityId == "minecraft:witch" || attacker.EntityId == "minecraft:ravager")))
		{
			return;
		}
		Actor mobTarget = (playerSource ? null : WildlifeTarget(attacker));
		actor.HasPlayerTarget = playerSource;
		actor.mobTarget = mobTarget;
		actor.wildlifeRetaliating = true;
		actor.pathAge = 0;
		actor.unseenTicks = 0;
		foreach (Actor actor2 in actors)
		{
			if (actor2 != actor && !(actor2.definition.id != actor.definition.id) && !(actor2.health == null) && actor2.health.IsAvailable && !RaidHasTarget(actor2))
			{
				Vector3 vector = actor2.health.FeetPosition - actor.health.FeetPosition;
				float num = (float)((actor.definition.id == "minecraft:evoker") ? 12 : 32) * motor.unitsPerBlock;
				if (!(Mathf.Abs(vector.x) > num) && !(Mathf.Abs(vector.z) > num) && !(Mathf.Abs(vector.y) > 10f * motor.unitsPerBlock))
				{
					actor2.HasPlayerTarget = playerSource;
					actor2.mobTarget = mobTarget;
					actor2.wildlifeRetaliating = true;
					actor2.pathAge = 0;
					actor2.unseenTicks = 0;
				}
			}
		}
	}

	private void StartEvokerSpell(Actor a, int spell)
	{
		a.EvokerSpell = spell;
		a.evokerWarmup = ((spell == 3) ? 40 : 20);
		a.EvokerSpellTicks = spell switch
		{
			2 => 40, 
			1 => 100, 
			_ => 60, 
		};
		switch (spell)
		{
		case 1:
			a.evokerNextSummon = a.age + 340;
			break;
		case 2:
			a.evokerNextFangs = a.age + 100;
			break;
		default:
			a.evokerNextWololo = a.age + 140;
			break;
		}
		MinecraftAudio.PlayAt(spell switch
		{
			2 => "entity.evoker.prepare_attack", 
			1 => "entity.evoker.prepare_summon", 
			_ => "entity.evoker.prepare_wololo", 
		}, a.health.FeetPosition);
		SetGoal(a, "evoker_cast_spell");
	}

	private void TickEvoker(Actor a)
	{
		bool flag = RaidHasTarget(a);
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (a.EvokerSpellTicks > 0)
		{
			a.EvokerSpellTicks--;
			if (a.evokerWarmup > 0 && --a.evokerWarmup == 0 && (a.EvokerSpell == 3 || flag))
			{
				if (a.EvokerSpell == 1)
				{
					SummonEvokerVexes(a);
				}
				else if (a.EvokerSpell == 2)
				{
					CastEvokerFangs(a);
				}
				else if (a.evokerSheep != null && a.evokerSheep.health != null && a.evokerSheep.health.IsAvailable)
				{
					a.evokerSheep.SheepColor = "red";
				}
				MinecraftAudio.PlayAt("entity.evoker.cast_spell", feetPosition);
			}
			if (a.EvokerSpellTicks == 0)
			{
				a.EvokerSpell = 0;
				a.evokerSheep = null;
			}
			else
			{
				EvokerParticles(a);
			}
			Move(a, Vector3.zero, 0f);
			if (flag)
			{
				FaceSimpleMob(a, RaidTargetFeet(a) - feetPosition);
			}
			else if (a.evokerSheep != null)
			{
				FaceSimpleMob(a, a.evokerSheep.health.FeetPosition - feetPosition);
			}
			return;
		}
		if (flag)
		{
			if (a.age >= a.evokerNextSummon)
			{
				int num = 0;
				foreach (Actor actor2 in actors)
				{
					if (actor2.definition.id == "minecraft:vex" && actor2.health != null && actor2.health.IsAvailable && (actor2.health.FeetPosition - feetPosition).sqrMagnitude < 256f * unitsPerBlock * unitsPerBlock)
					{
						num++;
					}
				}
				if (UnityEngine.Random.Range(1, 9) > num)
				{
					StartEvokerSpell(a, 1);
					return;
				}
			}
			if (a.age >= a.evokerNextFangs)
			{
				StartEvokerSpell(a, 2);
				return;
			}
		}
		else if (a.age >= a.evokerNextWololo && MinecraftCommandRules.GetBool("mob_griefing"))
		{
			Actor actor = null;
			int num2 = 0;
			foreach (Actor actor3 in actors)
			{
				if (!(actor3.definition.id != "minecraft:sheep") && !(actor3.SheepColor != "blue") && !(actor3.health == null) && actor3.health.IsAvailable)
				{
					Vector3 vector = actor3.health.FeetPosition - feetPosition;
					if (!(Mathf.Abs(vector.x) > 16f * unitsPerBlock) && !(Mathf.Abs(vector.z) > 16f * unitsPerBlock) && !(Mathf.Abs(vector.y) > 4f * unitsPerBlock) && Visible(a, actor3.health.BodyBounds.center) && UnityEngine.Random.Range(0, ++num2) == 0)
					{
						actor = actor3;
					}
				}
			}
			if (actor != null)
			{
				a.evokerSheep = actor;
				StartEvokerSpell(a, 3);
				return;
			}
		}
		float speed = 0.6f;
		Vector3 vector3;
		if (!manager.isSpectator && !stats.IsDead && Vector3.Distance(feetPosition, base.transform.position) < 8f * unitsPerBlock && Visible(a, PlayerBounds().center))
		{
			Vector3 rhs = feetPosition - base.transform.position;
			rhs.y = 0f;
			if (rhs.sqrMagnitude < 0.001f)
			{
				rhs = Vector3.forward;
			}
			if (a.Goal != "evoker_avoid_player" || Vector3.Distance(feetPosition, a.wander) < unitsPerBlock)
			{
				a.wander = feetPosition;
				for (int i = 0; i < 10; i++)
				{
					Vector3 vector2 = RandomDestination(a, 16);
					if (Vector3.Dot(vector2 - feetPosition, rhs) > 0f)
					{
						a.wander = vector2;
						break;
					}
				}
			}
			SetGoal(a, "evoker_avoid_player");
			vector3 = Direction(a, a.wander);
			speed = ((Vector3.Distance(feetPosition, base.transform.position) < 7f * unitsPerBlock) ? 1f : 0.6f);
		}
		else
		{
			vector3 = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(feetPosition, base.transform.position) / unitsPerBlock, out speed, out var _);
			speed = 0.6f;
		}
		Move(a, vector3, a.definition.speed * speed * EffectSpeed(a));
		FaceSimpleMob(a, flag ? (RaidTargetFeet(a) - feetPosition) : vector3);
	}

	private void EvokerParticles(Actor a)
	{
		Color value = ((a.EvokerSpell == 1) ? new Color(0.7f, 0.7f, 0.8f) : ((a.EvokerSpell == 2) ? new Color(0.4f, 0.3f, 0.35f) : new Color(0.7f, 0.5f, 0.2f)));
		float f = a.health.transform.eulerAngles.y * (MathF.PI / 180f) + MinecraftPhysics.Cos((float)a.age * 0.6662f) * 0.25f;
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = new Vector3(Mathf.Cos(f) * 0.6f, 0f, Mathf.Sin(f) * 0.6f) * unitsPerBlock;
		Vector3 vector2 = a.health.FeetPosition + Vector3.up * 1.8f * unitsPerBlock;
		MinecraftVisualEffects.SourceParticle("entity_effect", vector2 + vector, Vector3.zero, 0, value);
		MinecraftVisualEffects.SourceParticle("entity_effect", vector2 - vector, Vector3.zero, 0, value);
	}

	private void SummonEvokerVexes(Actor a)
	{
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		float unitsPerBlock = motor.unitsPerBlock;
		for (int i = 0; i < 3; i++)
		{
			Vector3 vector = MinecraftBlockWorld.CellOrigin(vector3Int + new Vector3Int(UnityEngine.Random.Range(-2, 3), 1, UnityEngine.Random.Range(-2, 3))) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock;
			try
			{
				GameObject gameObject = Summon("minecraft:vex", vector);
				Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
				actor.vexOwner = a;
				actor.vexBound = vector;
				actor.vexLife = 20 * UnityEngine.Random.Range(30, 120);
			}
			catch (MinecraftCommandException)
			{
				break;
			}
		}
	}

	private void CastEvokerFangs(Actor a)
	{
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = RaidTargetFeet(a);
		Vector3 vector2 = vector - feetPosition;
		float num = Mathf.Atan2(vector2.z, vector2.x);
		float unitsPerBlock = motor.unitsPerBlock;
		float minY = Mathf.Min(feetPosition.y, vector.y);
		float maxY = Mathf.Max(feetPosition.y, vector.y) + unitsPerBlock;
		if (vector2.sqrMagnitude < 9f * unitsPerBlock * unitsPerBlock)
		{
			for (int i = 0; i < 5; i++)
			{
				CreateEvokerFang(a, feetPosition, num + (float)i * MathF.PI * 0.4f, 1.5f, minY, maxY, 0);
			}
			for (int j = 0; j < 8; j++)
			{
				CreateEvokerFang(a, feetPosition, num + (float)j * MathF.PI * 0.25f + MathF.PI * 2f / 5f, 2.5f, minY, maxY, 3);
			}
		}
		else
		{
			for (int k = 0; k < 16; k++)
			{
				CreateEvokerFang(a, feetPosition, num, 1.25f * (float)(k + 1), minY, maxY, k);
			}
		}
	}

	private void CreateEvokerFang(Actor a, Vector3 center, float angle, float distance, float minY, float maxY, int delay)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 origin = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance * unitsPerBlock;
		origin.y = maxY;
		if (MinecraftLargeFireball.RaycastSolid(motor, new Ray(origin, Vector3.down), maxY - minY + 2f * unitsPerBlock, out var nearest) && !(nearest.normal.y < 0.5f) && evokerFangs.Count < 256)
		{
			Transform obj = new GameObject("Evoker fang").transform;
			obj.SetParent(root.transform, worldPositionStays: false);
			obj.position = nearest.point;
			obj.rotation = Quaternion.Euler(0f, angle * 57.29578f - 90f, 0f);
			MinecraftEntityPose pose = MinecraftEntityModels.Create(obj, "evoker_fangs", unitsPerBlock);
			obj.gameObject.SetActive(value: false);
			evokerFangs.Add(new EvokerFang
			{
				pose = pose,
				feet = nearest.point,
				owner = a.health,
				warmup = delay
			});
			MinecraftSculk.Emit(14, nearest.point, player: false, sneaking: false, a.health);
		}
	}

	private void TickEvokerFangs()
	{
		float unitsPerBlock = motor.unitsPerBlock;
		for (int num = evokerFangs.Count - 1; num >= 0; num--)
		{
			EvokerFang evokerFang = evokerFangs[num];
			if (evokerFang.pose == null)
			{
				evokerFangs.RemoveAt(num);
			}
			else if (--evokerFang.warmup < 0)
			{
				if (!evokerFang.started)
				{
					evokerFang.started = true;
					evokerFang.pose.transform.parent.gameObject.SetActive(value: true);
					MinecraftAudio.PlayAt("entity.evoker_fangs.attack", evokerFang.feet, 1f, UnityEngine.Random.value * 0.2f + 0.85f);
				}
				if (evokerFang.warmup == -8)
				{
					Bounds bounds = new Bounds(evokerFang.feet + Vector3.up * 0.4f * unitsPerBlock, new Vector3(0.9f, 0.8f, 0.9f) * unitsPerBlock);
					if (!manager.isCreative && !manager.isSpectator && !stats.IsDead && bounds.Intersects(PlayerBounds()))
					{
						MinecraftDeathMessageContext.Record("minecraft:indirect_magic", evokerFang.owner?.DisplayName, "Evoker Fangs");
						stats.DamageByType(6f, "minecraft:indirect_magic", evokerFang.feet, evokerFang.owner != null);
					}
					foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
					{
						if (item != null && item.IsAvailable && item != evokerFang.owner && !IsIllagerAlly(item.EntityId) && !OwnedVex(item, evokerFang.owner) && bounds.Intersects(item.BodyBounds))
						{
							item.DamageByType(6f, evokerFang.feet, (evokerFang.owner != null) ? "minecraft:indirect_magic" : "minecraft:magic", playerSource: false, evokerFang.owner);
						}
					}
					for (int i = 0; i < 12; i++)
					{
						MinecraftVisualEffects.SourceParticle("crit", evokerFang.feet + new Vector3((UnityEngine.Random.value - 0.5f) * 0.5f, 1.05f + UnityEngine.Random.value, (UnityEngine.Random.value - 0.5f) * 0.5f) * unitsPerBlock, new Vector3((UnityEngine.Random.value * 2f - 1f) * 0.3f, 0.3f + UnityEngine.Random.value * 0.3f, (UnityEngine.Random.value * 2f - 1f) * 0.3f) * unitsPerBlock);
					}
				}
				if (--evokerFang.life < 0)
				{
					UnityEngine.Object.Destroy(evokerFang.pose.transform.parent.gameObject);
					evokerFangs.RemoveAt(num);
				}
			}
		}
	}

	private bool OwnedVex(MinecraftNpcHealth health, MinecraftNpcHealth owner)
	{
		Actor actor = FindActor(health);
		if (actor != null && actor.definition.id == "minecraft:vex" && actor.vexOwner != null && actor.vexOwner.health != null)
		{
			if (!(actor.vexOwner.health == owner))
			{
				if (owner != null)
				{
					return IsIllagerAlly(actor.vexOwner.health.EntityId);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void RenderEvokerFangs(float alpha)
	{
		foreach (EvokerFang evokerFang in evokerFangs)
		{
			if (evokerFang.started && evokerFang.pose != null)
			{
				evokerFang.pose.AnimateEvokerFangs(Mathf.Clamp01(1f - ((float)(evokerFang.life - 2) - alpha) / 20f));
			}
		}
	}

	private void ClearEvokerFangs()
	{
		foreach (EvokerFang evokerFang in evokerFangs)
		{
			if (evokerFang.pose != null)
			{
				UnityEngine.Object.Destroy(evokerFang.pose.transform.parent.gameObject);
			}
		}
		evokerFangs.Clear();
	}

	private void TickVex(Actor a)
	{
		if (a.vexLife >= 0 && --a.vexLife <= 0)
		{
			a.vexLife = 20;
			a.health.DamageByType(1f, null, "minecraft:starve", playerSource: false);
			if (a.health.IsDead)
			{
				return;
			}
		}
		bool flag = !manager.isCreative && !manager.isSpectator && !stats.IsDead;
		if (!flag)
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable))
		{
			a.mobTarget = null;
		}
		if (!a.wildlifeRetaliating && a.vexOwner != null && a.vexOwner.health != null && RaidHasTarget(a.vexOwner))
		{
			a.HasPlayerTarget = a.vexOwner.HasPlayerTarget && flag;
			a.mobTarget = a.vexOwner.mobTarget;
		}
		else if (!RaidHasTarget(a) && flag && a.age % 2 == 0 && UnityEngine.Random.Range(0, 5) == 0 && Vector3.Distance(a.health.FeetPosition, base.transform.position) <= 16f * motor.unitsPerBlock && Visible(a, PlayerBounds().center))
		{
			a.HasPlayerTarget = true;
		}
		bool flag2 = RaidHasTarget(a);
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = RaidTargetEye(a);
		if (a.VexCharging)
		{
			if (!flag2 || !a.vexHasWanted)
			{
				a.VexCharging = false;
			}
			else if (a.health.BodyBounds.Intersects(a.HasPlayerTarget ? PlayerBounds() : a.mobTarget.health.BodyBounds))
			{
				if (a.HasPlayerTarget)
				{
					combat.ReceiveNpcAttack(a.health, a.definition.damage);
				}
				else
				{
					a.mobTarget.health.DamageByType(a.definition.damage, feetPosition, "minecraft:mob_attack", playerSource: false, a.health);
				}
				a.VexCharging = false;
			}
			else if ((vector - feetPosition).sqrMagnitude < 9f * unitsPerBlock * unitsPerBlock)
			{
				a.vexWanted = vector;
			}
		}
		if (!a.vexHasWanted && a.age % 2 == 0 && UnityEngine.Random.Range(0, 4) == 0)
		{
			if (flag2 && (RaidTargetFeet(a) - feetPosition).sqrMagnitude > 4f * unitsPerBlock * unitsPerBlock)
			{
				a.VexCharging = true;
				a.vexWanted = vector;
				a.vexHasWanted = true;
				MinecraftAudio.PlayAt("entity.vex.charge", feetPosition);
			}
			else
			{
				Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.vexBound ?? feetPosition);
				MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
				for (int i = 0; i < 3; i++)
				{
					Vector3Int cell = vector3Int + new Vector3Int(UnityEngine.Random.Range(-7, 8), UnityEngine.Random.Range(-5, 6), UnityEngine.Random.Range(-7, 8));
					if (!(component.BlockAt(cell) != null))
					{
						a.vexWanted = MinecraftBlockWorld.CellOrigin(cell) + Vector3.one * 0.5f * unitsPerBlock;
						a.vexHasWanted = true;
						break;
					}
				}
			}
		}
		if (a.vexHasWanted)
		{
			Vector3 vector2 = (a.vexWanted - feetPosition) / unitsPerBlock;
			if (vector2.magnitude < (a.definition.width * 2f + a.Height) / 3f)
			{
				a.vexHasWanted = false;
				a.specialVelocity *= 0.5f;
			}
			else
			{
				a.specialVelocity += vector2.normalized * (a.VexCharging ? 1f : 0.25f) * 0.05f;
			}
		}
		a.health.transform.position += a.specialVelocity * unitsPerBlock;
		a.motionReady = false;
		a.fallDistance = 0f;
		a.specialVelocity = new Vector3(a.specialVelocity.x * 0.91f, a.specialVelocity.y * 0.98f, a.specialVelocity.z * 0.91f);
		FaceSimpleMob(a, flag2 ? (RaidTargetFeet(a) - feetPosition) : a.specialVelocity);
		a.Goal = (a.VexCharging ? "vex_charge" : "vex_flying");
	}

	private void TickRavager(Actor a)
	{
		if (a.RavagerAttackTicks > 0)
		{
			a.RavagerAttackTicks--;
		}
		if (a.RavagerRoarTicks > 0 && --a.RavagerRoarTicks == 10)
		{
			RavagerRoar(a);
		}
		if (a.RavagerStunTicks > 0)
		{
			if (UnityEngine.Random.Range(0, 6) == 0)
			{
				MinecraftVisualEffects.SourceParticle("entity_effect", a.health.FeetPosition + Vector3.up * (a.Height - 0.3f) * motor.unitsPerBlock + a.health.transform.forward * a.definition.width * motor.unitsPerBlock, Vector3.zero, 0, new Color(0.49803922f, 0.5137255f, 0.57254905f));
			}
			if (--a.RavagerStunTicks == 0)
			{
				a.RavagerRoarTicks = 20;
				MinecraftAudio.PlayAt("entity.ravager.roar", a.health.FeetPosition);
			}
		}
		bool flag = RaidHasTarget(a);
		bool flag2 = a.RavagerAttackTicks > 0 || a.RavagerStunTicks > 0 || a.RavagerRoarTicks > 0;
		a.ravagerSpeed = (flag2 ? 0f : Mathf.Lerp(a.ravagerSpeed, flag ? 0.35f : 0.3f, 0.1f));
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = Vector3.zero;
		float speed = 1f;
		if (!flag2 && flag)
		{
			SetGoal(a, "ravager_attack");
			vector = Direction(a, RaidTargetFeet(a));
			Bounds bodyBounds = a.health.BodyBounds;
			float num = (Mathf.Sqrt(2.04f) - 0.6f) * motor.unitsPerBlock;
			bodyBounds.Expand(new Vector3(num * 2f, 0f, num * 2f));
			if (a.attackCooldown == 0 && Visible(a, RaidTargetEye(a)) && bodyBounds.Intersects(a.HasPlayerTarget ? PlayerBounds() : a.mobTarget.health.BodyBounds))
			{
				a.attackCooldown = 20;
				a.RavagerAttackTicks = 10;
				MinecraftAudio.PlayAt("entity.ravager.attack", feetPosition);
				if (a.HasPlayerTarget)
				{
					bool flag3 = combat.ReceiveNpcAttack(a.health, 12f);
					if (stats.LastDamageWasBlocked && a.RavagerRoarTicks == 0)
					{
						if (UnityEngine.Random.value < 0.5f)
						{
							a.RavagerStunTicks = 40;
							MinecraftAudio.PlayAt("entity.ravager.stunned", feetPosition);
						}
						else
						{
							RavagerPush(a, null);
						}
					}
					else if (flag3 && motor.Simulation != null)
					{
						RavagerAttackPush(a, null);
					}
				}
				else if (a.mobTarget.health.DamageByType(12f, feetPosition, "minecraft:mob_attack", playerSource: false, a.health))
				{
					RavagerAttackPush(a, a.mobTarget.health);
				}
			}
		}
		else if (!flag2)
		{
			vector = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(feetPosition, base.transform.position) / motor.unitsPerBlock, out speed, out var _);
			speed = 0.4f;
		}
		flag2 = flag2 || a.RavagerAttackTicks > 0 || a.RavagerStunTicks > 0;
		if (flag2)
		{
			a.ravagerSpeed = 0f;
		}
		Vector3 vector2 = Move(a, flag2 ? Vector3.zero : vector, a.ravagerSpeed * speed * EffectSpeed(a));
		FaceSimpleMob(a, flag ? (RaidTargetFeet(a) - feetPosition) : vector);
		if (vector.sqrMagnitude > 0.1f && vector2.sqrMagnitude < 0.0001f && MinecraftCommandRules.GetBool("mob_griefing"))
		{
			MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
			Bounds bodyBounds2 = a.health.BodyBounds;
			bodyBounds2.Expand(0.4f * motor.unitsPerBlock);
			bool flag4 = false;
			Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(bodyBounds2.min);
			Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(bodyBounds2.max);
			for (int i = vector3Int.x; i <= vector3Int2.x; i++)
			{
				for (int j = vector3Int.y; j <= vector3Int2.y; j++)
				{
					for (int k = vector3Int.z; k <= vector3Int2.z; k++)
					{
						MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(new Vector3Int(i, j, k));
						if (!(minecraftPlacedBlock == null) && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "leaves"))
						{
							component.RemoveForPriming(minecraftPlacedBlock);
							flag4 = true;
						}
					}
				}
			}
			if (!flag4 && a.grounded)
			{
				a.vertical = 0.42f;
			}
		}
		a.stepDistance += new Vector2(vector2.x, vector2.z).magnitude / motor.unitsPerBlock * 0.6f;
		if (a.grounded && a.stepDistance >= 1f)
		{
			a.stepDistance %= 1f;
			MinecraftAudio.PlayAt("entity.ravager.step", a.health.FeetPosition, 0.15f);
			MinecraftSculk.Emit(1, a.health.FeetPosition, player: false, sneaking: false, a.health);
		}
	}

	private void RavagerAttackPush(Actor a, MinecraftNpcHealth victim)
	{
		Vector3 away = ((victim != null) ? victim.FeetPosition : base.transform.position) - a.health.FeetPosition;
		away.y = 0f;
		away.Normalize();
		if (victim != null)
		{
			victim.Knockback(0.75, away);
		}
		else if (motor.Simulation != null)
		{
			motor.Simulation.velocity += new DVec((double)away.x * 0.75, 0.1, (double)away.z * 0.75);
		}
	}

	private void RavagerPush(Actor a, MinecraftNpcHealth victim)
	{
		Vector3 vector = (((victim != null) ? victim.FeetPosition : base.transform.position) - a.health.FeetPosition) / motor.unitsPerBlock;
		double num = Math.Max(vector.x * vector.x + vector.z * vector.z, 0.001);
		DVec dVec = new DVec((double)vector.x / num * 4.0, 0.2, (double)vector.z / num * 4.0);
		if (victim != null)
		{
			victim.Push(dVec);
		}
		else if (motor.Simulation != null)
		{
			motor.Simulation.velocity += dVec;
		}
	}

	private void RavagerRoar(Actor a)
	{
		Bounds bodyBounds = a.health.BodyBounds;
		bodyBounds.Expand(8f * motor.unitsPerBlock);
		if (!manager.isSpectator && !stats.IsDead && bodyBounds.Intersects(PlayerBounds()))
		{
			if (!manager.isCreative)
			{
				MinecraftDeathMessageContext.Record("minecraft:mob_attack", a.health.DisplayName);
				stats.DamageByType(6f, "minecraft:mob_attack", a.health.FeetPosition, livingNonPlayerSource: true);
			}
			RavagerPush(a, null);
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.IsAvailable && !(item.EntityId == "minecraft:ravager") && bodyBounds.Intersects(item.BodyBounds))
			{
				if (!IsIllagerAlly(item.EntityId))
				{
					item.DamageByType(6f, a.health.FeetPosition, "minecraft:mob_attack", playerSource: false, a.health);
				}
				RavagerPush(a, item);
			}
		}
		for (int i = 0; i < 40; i++)
		{
			MinecraftVisualEffects.SourceParticle("poof", a.health.BodyBounds.center, new Vector3(SimpleGaussian(), SimpleGaussian(), SimpleGaussian()) * 0.2f * motor.unitsPerBlock);
		}
		MinecraftSculk.Emit(6, a.health.FeetPosition, player: false, sneaking: false, a.health);
	}

	private bool TryUseRaidMob(Actor a, int slot)
	{
		if (a.definition.id != "minecraft:sheep")
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2 == null || slot2.IsEmpty)
		{
			return false;
		}
		int num = MinecraftCompanionData.Dye(slot2.id);
		if (num < 0 || a.SheepColor == MinecraftCompanionData.Dyes[num] || a.sheared)
		{
			return false;
		}
		a.SheepColor = MinecraftCompanionData.Dyes[num];
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		MinecraftAudio.PlayAt("item.dye.use", a.health.FeetPosition);
		motor.TriggerSwing();
		return true;
	}

	private bool DropRaidMobLoot(Actor a)
	{
		if (!IsRaidMob(a.definition.id))
		{
			return false;
		}
		if (a.definition.id == "minecraft:ravager")
		{
			Drop(a, "saddle", 1);
		}
		else if (a.definition.id == "minecraft:evoker")
		{
			Drop(a, "totem_of_undying", 1);
			if (a.health.RecentlyHitByPlayer)
			{
				Drop(a, "emerald", UnityEngine.Random.Range(0, 2) + Mathf.FloorToInt(UnityEngine.Random.value * (float)inventory.Held.GetEnchantment("looting") + 0.5f));
			}
		}
		return true;
	}

	public void SetAnimalRiderInput(MinecraftInput input)
	{
		animalRiderInput = input;
	}

	public static bool IsEquine(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:zombie_horse";
		case "minecraft:horse":
		case "minecraft:donkey":
		case "minecraft:mule":
		case "minecraft:skeleton_horse":
			return true;
		}
	}

	public static bool IsCamel(string id)
	{
		if (!(id == "minecraft:camel"))
		{
			return id == "minecraft:camel_husk";
		}
		return true;
	}

	public static bool IsRideableAnimal(string id)
	{
		if (!IsEquine(id) && !IsCamel(id) && !(id == "minecraft:strider") && !(id == "minecraft:nautilus"))
		{
			return id == "minecraft:zombie_nautilus";
		}
		return true;
	}

	public static bool IsChestedAnimal(string id)
	{
		if (!(id == "minecraft:donkey"))
		{
			return id == "minecraft:mule";
		}
		return true;
	}

	public static bool AnimalHasArmorSlot(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:zombie_nautilus";
		case "minecraft:horse":
		case "minecraft:zombie_horse":
		case "minecraft:nautilus":
			return true;
		}
	}

	public static bool AnimalArmorFits(Actor a, MinecraftItemStack item)
	{
		if (item == null || item.IsEmpty)
		{
			return true;
		}
		if (!AnimalHasArmorSlot(a.definition.id))
		{
			return false;
		}
		if (!a.definition.id.Contains("nautilus"))
		{
			return item.id.EndsWith("_horse_armor", StringComparison.Ordinal);
		}
		return item.id.EndsWith("_nautilus_armor", StringComparison.Ordinal);
	}

	public void SetAnimalEquipment(Actor a, bool saddle, MinecraftItemStack armor)
	{
		if (a != null)
		{
			a.mountSaddle = saddle;
			a.mountArmor = ((armor == null) ? new MinecraftItemStack() : armor);
			string text = (a.mountArmor.IsEmpty ? null : a.mountArmor.id.Substring(10).Split('_')[0]);
			a.health.armor = text switch
			{
				"netherite" => 19, 
				"diamond" => 11, 
				"golden" => 7, 
				"iron" => 5, 
				"copper" => 4, 
				"leather" => 3, 
				_ => 0, 
			};
			a.health.toughness = ((text == "diamond") ? 2 : ((text == "netherite") ? 3 : 0));
			a.health.knockbackResistance = (IsNautilus(a.definition.id) ? 0.3f : 0f) + ((text == "netherite") ? 0.1f : 0f);
			if (a.definition.id.Contains("nautilus"))
			{
				a.health.armor = text switch
				{
					"netherite" => 19, 
					"diamond" => 11, 
					"golden" => 7, 
					"iron" => 5, 
					"copper" => 4, 
					_ => 0, 
				};
			}
		}
	}

	public void SetMountData(Actor a, bool? tamed = null, bool? saddle = null, bool? chest = null, int? temper = null, int? variant = null, long? lastPoseTick = null)
	{
		if (a == null || !IsRideableAnimal(a.definition.id))
		{
			return;
		}
		if (tamed.HasValue)
		{
			a.mountTamed = tamed.Value || IsCamel(a.definition.id);
		}
		if (saddle.HasValue)
		{
			SetAnimalEquipment(a, saddle.Value, a.mountArmor);
		}
		if (chest.HasValue && IsChestedAnimal(a.definition.id))
		{
			a.mountChest = chest.Value;
		}
		if (temper.HasValue)
		{
			if (temper < 0 || temper > 100)
			{
				throw new MinecraftCommandException("Temper must be 0 through 100");
			}
			a.mountTemper = temper.Value;
		}
		if (variant.HasValue && a.definition.id == "minecraft:horse")
		{
			a.mountVariant = Mathf.Clamp(variant.Value & 0xFF, 0, 6);
			a.horseMarkings = Mathf.Clamp((variant.Value >> 8) & 0xFF, 0, 4);
		}
		if (lastPoseTick.HasValue && IsCamel(a.definition.id))
		{
			a.camelSitting = lastPoseTick.Value < 0;
			a.camelLastPoseTick = a.age - Math.Max(0L, Math.Abs(lastPoseTick.Value));
			RefreshCamelDimensions(a);
		}
	}

	public bool TryUseRideable(Actor a, int slot)
	{
		if (a == null || !IsRideableAnimal(a.definition.id) || a.IsBaby)
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		bool isSneaking = motor.isSneaking;
		if (a.mountTamed && isSneaking && a.definition.id != "minecraft:strider" && slot2.id != "minecraft:shears")
		{
			OpenAnimalInventory(a);
			return true;
		}
		if (!slot2.IsEmpty)
		{
			if (slot2.id == "minecraft:saddle" && !a.mountSaddle && (a.mountTamed || a.definition.id == "minecraft:strider"))
			{
				SetAnimalEquipment(a, saddle: true, a.mountArmor);
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
				MinecraftAudio.PlayAt("entity." + (IsEquine(a.definition.id) ? "horse" : a.definition.id.Substring(10)) + ".saddle", a.health.FeetPosition);
				motor.TriggerSwing();
				return true;
			}
			if (slot2.id == "minecraft:shears" && !a.mountRidden && !a.mountArmor.IsEmpty && (manager.isCreative || a.mountArmor.GetEnchantment("binding_curse") == 0))
			{
				MinecraftItemStack mountArmor = a.mountArmor;
				SetAnimalEquipment(a, a.mountSaddle, new MinecraftItemStack());
				MinecraftDroppedItem.SpawnAt(inventory, mountArmor, a.health.FeetPosition);
				if (!manager.isCreative)
				{
					inventory.DamageSlot(slot, 1);
				}
				MinecraftAudio.PlayAt(a.definition.id.Contains("nautilus") ? "item.armor.unequip_nautilus" : "item.horse_armor.unequip", a.health.FeetPosition);
				motor.TriggerSwing();
				return true;
			}
			if (slot2.id == "minecraft:shears" && !a.mountRidden && a.mountSaddle)
			{
				SetAnimalEquipment(a, saddle: false, a.mountArmor);
				MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack("saddle"), a.health.FeetPosition);
				if (!manager.isCreative)
				{
					inventory.DamageSlot(slot, 1);
				}
				MinecraftAudio.PlayAt("item.saddle.unequip", a.health.FeetPosition);
				motor.TriggerSwing();
				return true;
			}
			if (a.mountTamed && a.mountArmor.IsEmpty && AnimalArmorFits(a, slot2))
			{
				MinecraftItemStack minecraftItemStack = slot2.Clone();
				minecraftItemStack.count = 1;
				SetAnimalEquipment(a, a.mountSaddle, minecraftItemStack);
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
				MinecraftAudio.PlayAt(a.definition.id.Contains("nautilus") ? "item.armor.equip_nautilus" : "entity.horse.armor", a.health.FeetPosition);
				motor.TriggerSwing();
				return true;
			}
			if (a.mountTamed && IsChestedAnimal(a.definition.id) && !a.mountChest && slot2.id == "minecraft:chest")
			{
				a.mountChest = true;
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
				MinecraftAudio.PlayAt("entity." + a.definition.id.Substring(10) + ".chest", a.health.FeetPosition);
				motor.TriggerSwing();
				return true;
			}
			if (!a.mountTamed && IsEquine(a.definition.id))
			{
				MountAngry(a);
				return true;
			}
		}
		if (isSneaking)
		{
			return false;
		}
		if ((a.definition.id == "minecraft:skeleton_horse" && !a.mountTamed) || (a.definition.id.Contains("nautilus") && !a.mountTamed) || (a.definition.id == "minecraft:strider" && !a.mountSaddle))
		{
			return false;
		}
		return MountAnimal(a.health);
	}

	public void OpenAnimalInventory(Actor a)
	{
		if (a != null && !a.IsBaby && a.mountTamed && !(a.definition.id == "minecraft:strider"))
		{
			MinecraftPassiveMobMenu minecraftPassiveMobMenu = GetComponent<MinecraftPassiveMobMenu>();
			if (minecraftPassiveMobMenu == null)
			{
				minecraftPassiveMobMenu = base.gameObject.AddComponent<MinecraftPassiveMobMenu>();
			}
			minecraftPassiveMobMenu.Open(a);
		}
	}

	public bool OpenRidingAnimalInventory()
	{
		if (!IsRidingAnimal || !riddenAnimal.mountTamed || riddenAnimal.definition.id == "minecraft:strider")
		{
			return false;
		}
		OpenAnimalInventory(riddenAnimal);
		return true;
	}

	private int AnimalCapacity(Actor a)
	{
		if (!IsCamel(a.definition.id))
		{
			return 1;
		}
		return 2;
	}

	public bool MountAnimal(MinecraftNpcHealth npc)
	{
		Actor actor = FindActor(npc);
		if (actor == null || !IsRideableAnimal(actor.definition.id) || actor.IsBaby || !npc.IsAvailable || npc.IsMounted || manager.isSpectator || stats.IsDead || actor.animalPassengers.Count >= AnimalCapacity(actor))
		{
			return false;
		}
		GetComponent<MinecraftCushions>()?.Dismount();
		DismountAnimal();
		DismountLlama();
		DismountHappyGhast();
		GetComponent<MinecraftBoats>()?.Dismount();
		GetComponent<MinecraftRails>()?.Dismount();
		actor.animalPassengers.Add(new HappyPassenger
		{
			player = true
		});
		riddenAnimal = actor;
		actor.mountRidden = true;
		actor.mountLastJump = false;
		actor.mountJumpTicks = 0;
		actor.mountJumpScale = 0f;
		UpdateAnimalRiderPosition();
		return true;
	}

	public bool MountAnimalNpc(Actor a, MinecraftNpcHealth npc)
	{
		if (a == null || !IsRideableAnimal(a.definition.id) || a.IsBaby || a.health == null || !a.health.IsAvailable || npc == null || !npc.IsAvailable || npc.IsMounted || npc == a.health || npc.EntityId == "minecraft:warden" || IsBoss(npc.EntityId) || a.animalPassengers.Count >= AnimalCapacity(a))
		{
			return false;
		}
		Actor ancestor;
		for (ancestor = a; ancestor != null; ancestor = actors.FirstOrDefault((Actor v) => v.animalPassengers.Any((HappyPassenger p) => p.npc == ancestor.health)))
		{
			if (ancestor.health == npc)
			{
				return false;
			}
		}
		HappyPassenger happyPassenger = new HappyPassenger
		{
			npc = npc,
			feetOffset = npc.transform.position.y - npc.FeetPosition.y,
			initialFeet = npc.FeetPosition
		};
		npc.IsMounted = true;
		MinecraftEntityPose[] componentsInChildren = npc.GetComponentsInChildren<MinecraftEntityPose>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetSeated(value: true);
		}
		MonoBehaviour[] componentsInChildren2 = npc.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren2)
		{
			if (!(monoBehaviour == npc) && !(monoBehaviour is Billboard) && !(monoBehaviour is MinecraftEntityPose) && !(monoBehaviour is MinecraftCommandEntity) && !(monoBehaviour.GetType().Assembly != typeof(MinecraftNpcHealth).Assembly))
			{
				happyPassenger.behaviours[monoBehaviour] = monoBehaviour.enabled;
				monoBehaviour.enabled = false;
			}
		}
		happyPassenger.agent = npc.GetComponent<NavMeshAgent>();
		if (happyPassenger.agent != null)
		{
			happyPassenger.agentEnabled = happyPassenger.agent.enabled;
			happyPassenger.hadPath = happyPassenger.agent.enabled && happyPassenger.agent.isOnNavMesh && happyPassenger.agent.hasPath;
			if (happyPassenger.agent.enabled && happyPassenger.agent.isOnNavMesh)
			{
				happyPassenger.destination = happyPassenger.agent.destination;
				happyPassenger.stopped = happyPassenger.agent.isStopped;
			}
			happyPassenger.agent.enabled = false;
		}
		a.animalPassengers.Add(happyPassenger);
		a.mountRidden = true;
		PositionAnimalPassengers(a, render: false);
		return true;
	}

	private Vector3 AnimalSeat(Actor a, int index, bool render)
	{
		float num = (render ? motor.RenderAlpha : 1f);
		Vector3 obj = (render ? Vector3.Lerp(a.renderPrevious, a.renderCurrent, num) : a.health.FeetPosition);
		Quaternion quaternion = (render ? Quaternion.Slerp(a.rotationPrevious, a.rotationCurrent, num) : a.health.transform.rotation);
		float num2 = ((a.definition.id == "minecraft:donkey") ? 1.1125f : ((a.definition.id == "minecraft:mule") ? 1.2125f : ((a.definition.undead && IsEquine(a.definition.id)) ? 1.31875f : ((a.definition.id == "minecraft:strider") ? (a.Height + 0.24f * Mathf.Cos((a.walk - a.walkSpeed * (1f - num)) * 1.5f) * Mathf.Min(0.25f, Mathf.Lerp(a.walkSpeedOld, a.walkSpeed, num))) : (a.definition.id.Contains("nautilus") ? 1.1375f : 1.44375f)))));
		float num3 = 0f;
		if (IsCamel(a.definition.id))
		{
			num2 = CamelSeatHeight(a, index == 0, num);
			num3 = ((index == 0) ? 0.5f : (-0.7f));
		}
		else if (IsEquine(a.definition.id))
		{
			float num4 = Mathf.Lerp(a.mountRearOld, a.mountRear, num);
			num2 += 0.15f * num4;
			num3 -= 0.7f * num4;
		}
		num2 -= 0.6f;
		return obj + (Vector3.up * num2 + quaternion * Vector3.forward * num3) * motor.unitsPerBlock;
	}

	public void UpdateAnimalRiderPosition()
	{
		if (!IsRidingAnimal)
		{
			riddenAnimal = null;
			return;
		}
		int num = riddenAnimal.animalPassengers.FindIndex((HappyPassenger p) => p.player);
		if (num >= 0)
		{
			motor.SetRidingPosition(AnimalSeat(riddenAnimal, num, render: true));
		}
	}

	private void PositionAnimalPassengers(Actor a, bool render)
	{
		for (int i = 0; i < a.animalPassengers.Count; i++)
		{
			HappyPassenger happyPassenger = a.animalPassengers[i];
			if (happyPassenger.player)
			{
				if (render && riddenAnimal == a)
				{
					motor.SetRidingPosition(AnimalSeat(a, i, render: true));
				}
			}
			else if (!(happyPassenger.npc == null))
			{
				Vector3 vector = AnimalSeat(a, i, render) + Vector3.up * 0.6f * motor.unitsPerBlock;
				happyPassenger.npc.transform.position = vector + Vector3.up * happyPassenger.feetOffset;
				Actor actor = FindActor(happyPassenger.npc);
				if (actor != null)
				{
					actor.motionReady = false;
					ResetInterpolation(actor);
				}
			}
		}
	}

	public void TickAnimalPassengers()
	{
		Actor[] array = actors.ToArray();
		foreach (Actor actor in array)
		{
			HappyPassenger[] array2 = actor.animalPassengers.ToArray();
			foreach (HappyPassenger happyPassenger in array2)
			{
				if (actor.health == null || !actor.health.IsAvailable || (!happyPassenger.player && (happyPassenger.npc == null || !happyPassenger.npc.IsAvailable)))
				{
					DismountAnimalPassenger(actor, happyPassenger);
				}
			}
			actor.mountRidden = actor.animalPassengers.Count > 0;
			if (actor.mountRidden)
			{
				PositionAnimalPassengers(actor, render: false);
			}
		}
		if (IsRidingAnimal && (animalRiderInput.sneak || stats.IsDead || manager.isSpectator))
		{
			DismountAnimal();
		}
	}

	public void DismountAnimal()
	{
		if (riddenAnimal != null)
		{
			Actor actor = riddenAnimal;
			HappyPassenger happyPassenger = actor.animalPassengers.FirstOrDefault((HappyPassenger x) => x.player);
			if (happyPassenger != null)
			{
				DismountAnimalPassenger(actor, happyPassenger);
			}
			else
			{
				riddenAnimal = null;
			}
		}
	}

	public bool DismountAnimalNpc(MinecraftNpcHealth npc)
	{
		foreach (Actor actor in actors)
		{
			HappyPassenger happyPassenger = actor.animalPassengers.FirstOrDefault((HappyPassenger x) => x.npc == npc);
			if (happyPassenger != null)
			{
				DismountAnimalPassenger(actor, happyPassenger);
				return true;
			}
		}
		return false;
	}

	private void DismountAnimalPassenger(Actor a, HappyPassenger p)
	{
		a.animalPassengers.Remove(p);
		a.mountRidden = a.animalPassengers.Count > 0;
		if (p.player)
		{
			Vector3 feet = SafeLlamaDismount(a);
			riddenAnimal = null;
			motor.Teleport(feet);
		}
		else if (!(p.npc == null))
		{
			p.npc.IsMounted = false;
			MinecraftEntityPose[] componentsInChildren = p.npc.GetComponentsInChildren<MinecraftEntityPose>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetSeated(value: false);
			}
			if (!p.npc.IsDead && !p.npc.IsRuntimeSpawned)
			{
				p.npc.IsMounted = true;
				Bounds bodyBounds = p.npc.BodyBounds;
				happyDetachedNpcs.Add(new HappyDetachedNpc
				{
					passenger = p,
					feet = motor.ToBlocks(p.npc.FeetPosition),
					box = new DBox(motor.ToBlocks(bodyBounds.min), motor.ToBlocks(bodyBounds.max))
				});
			}
			else
			{
				RestoreHappyNpc(p);
			}
		}
	}

	public void RemoveAnimalPassengers(Actor a)
	{
		if (a != null)
		{
			HappyPassenger[] array = a.animalPassengers.ToArray();
			foreach (HappyPassenger p in array)
			{
				DismountAnimalPassenger(a, p);
			}
		}
	}

	private void DropAnimalEquipment(Actor a)
	{
		if (!IsRideableAnimal(a.definition.id))
		{
			return;
		}
		RemoveAnimalPassengers(a);
		if (MinecraftCommandRules.GetBool("mob_drops"))
		{
			if (a.mountSaddle)
			{
				Drop(a, "saddle", 1);
			}
			if (a.mountChest)
			{
				Drop(a, "chest", 1);
			}
			if (!a.mountArmor.IsEmpty)
			{
				MinecraftDroppedItem.SpawnAt(inventory, a.mountArmor, a.health.FeetPosition);
			}
			if (a.mountStorage != null)
			{
				MinecraftItemStack[] mountStorage = a.mountStorage;
				foreach (MinecraftItemStack minecraftItemStack in mountStorage)
				{
					if (minecraftItemStack != null && !minecraftItemStack.IsEmpty)
					{
						MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition);
					}
				}
			}
		}
		a.mountSaddle = (a.mountChest = false);
		a.mountArmor = new MinecraftItemStack();
		if (a.mountStorage != null)
		{
			for (int j = 0; j < a.mountStorage.Length; j++)
			{
				a.mountStorage[j] = new MinecraftItemStack();
			}
		}
	}

	private bool AnimalPlayerControls(Actor a)
	{
		if (riddenAnimal == a && a.mountSaddle && a.animalPassengers.Count > 0)
		{
			return a.animalPassengers[0].player;
		}
		return false;
	}

	public bool TryBoostAnimal(int slot)
	{
		if (!IsRidingAnimal || riddenAnimal.definition.id != "minecraft:strider" || inventory.GetSlot(slot).id != "minecraft:warped_fungus_on_a_stick")
		{
			return false;
		}
		Actor actor = riddenAnimal;
		if (actor.striderBoostDuration > 0)
		{
			return true;
		}
		actor.striderBoostTicks = 0;
		actor.striderBoostDuration = UnityEngine.Random.Range(140, 981);
		if (!manager.isCreative)
		{
			inventory.DamageSlot(slot, 1);
			if (inventory.GetSlot(slot).IsEmpty)
			{
				inventory.SetSlot(slot, new MinecraftItemStack("fishing_rod"));
			}
		}
		return true;
	}

	private Vector3 SafeLlamaDismount(Actor llama)
	{
		Vector3 position = base.transform.position;
		if (motor.Simulation == null || motor.World == null || llama?.health == null)
		{
			return position;
		}
		DVec dVec = motor.ToBlocks(position);
		DBox box = new DBox(dVec - new DVec(0.3, 0.0, 0.3), dVec + new DVec(0.3, 1.8, 0.3));
		DVec dVec2 = motor.ToBlocks(llama.health.FeetPosition);
		double num = (double)llama.definition.width * 0.5 + 0.3 + 0.05;
		float[] array = new float[8] { 90f, -90f, 180f, 0f, 135f, -135f, 45f, -45f };
		foreach (float num2 in array)
		{
			Vector3 vector = Quaternion.Euler(0f, llama.health.transform.eulerAngles.y + num2, 0f) * Vector3.forward;
			DVec dVec3 = new DVec(dVec2.x + (double)vector.x * num - dVec.x, 0.0, dVec2.z + (double)vector.z * num - dVec.z);
			shapes.Clear();
			motor.World.GetShapes(box.Expand(dVec3), shapes);
			DVec dVec4 = MinecraftPhysics.Resolve(box, dVec3, shapes);
			if ((dVec4 - dVec3).LengthSquared > 1E-08)
			{
				continue;
			}
			DBox box2 = box.Move(dVec4);
			DVec dVec5 = new DVec(0.0, 0f - Math.Max(4f, llama.Height + 1f), 0.0);
			shapes.Clear();
			motor.World.GetShapes(box2.Expand(dVec5), shapes);
			DVec dVec6 = MinecraftPhysics.Resolve(box2, dVec5, shapes);
			if (dVec6.y <= dVec5.y)
			{
				continue;
			}
			DBox dBox = box2.Move(dVec6).Deflate(1E-06);
			bool flag = false;
			foreach (DBox shape in shapes)
			{
				if (dBox.Intersects(shape))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return motor.ToWorld(dVec + dVec4 + dVec6 + new DVec(0.0, 1E-05, 0.0));
			}
		}
		return position;
	}

	public static bool IsSchoolWildlife(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:vindicator";
		case "minecraft:parched":
		case "minecraft:bat":
		case "minecraft:silverfish":
		case "minecraft:bogged":
		case "minecraft:pillager":
			return true;
		}
	}

	public static bool IsIllagerAlly(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:illusioner";
		case "minecraft:pillager":
		case "minecraft:vindicator":
		case "minecraft:evoker":
			return true;
		}
	}

	private void InitializeSchoolWildlife(Actor a)
	{
		if (a.definition.id == "minecraft:silverfish")
		{
			a.health.arthropod = true;
		}
		if (a.definition.id == "minecraft:pillager")
		{
			a.WildlifeWeapon = new MinecraftItemStack("minecraft:crossbow");
			if (UnityEngine.Random.Range(0, 300) == 0)
			{
				a.WildlifeWeapon.enchantments["minecraft:piercing"] = 1;
			}
		}
		else if (a.definition.id == "minecraft:vindicator")
		{
			a.WildlifeWeapon = new MinecraftItemStack("minecraft:iron_axe");
		}
		else if (a.definition.id == "minecraft:bogged" || a.definition.id == "minecraft:parched")
		{
			a.WildlifeWeapon = new MinecraftItemStack("minecraft:bow");
		}
		if (a.WildlifeWeapon != null)
		{
			a.health.experienceReward += UnityEngine.Random.Range(1, 4);
		}
	}

	private bool TickSchoolWildlife(Actor a)
	{
		string id = a.definition.id;
		if (!IsSchoolWildlife(id))
		{
			return false;
		}
		if (a.WildlifeSwingTicks > 0)
		{
			a.WildlifeSwingTicks--;
		}
		if (a.health.IsMounted)
		{
			a.Goal = "riding";
			return true;
		}
		if (id == "minecraft:bogged" || id == "minecraft:parched")
		{
			return false;
		}
		a.body.rotation = Quaternion.identity;
		if (id == "minecraft:bat")
		{
			TickBat(a);
			return true;
		}
		if (id == "minecraft:silverfish" && a.silverfishWakeTicks > 0 && --a.silverfishWakeTicks == 0)
		{
			WakeSilverfishFriends(a);
		}
		if (id == "minecraft:vindicator" && a.health.CustomName == "Johnny")
		{
			a.Johnny = true;
		}
		SelectSchoolWildlifeTarget(a);
		bool flag = (a.HasPlayerTarget || a.mobTarget != null) && (id != "minecraft:pillager" || (a.WildlifeWeapon != null && !a.WildlifeWeapon.IsEmpty));
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = (a.HasPlayerTarget ? base.transform.position : ((a.mobTarget != null) ? a.mobTarget.health.FeetPosition : feetPosition));
		Vector3 desired = Vector3.zero;
		float speed = 1f;
		if (flag)
		{
			bool flag2 = Visible(a, a.HasPlayerTarget ? (base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock) : a.mobTarget.health.BodyBounds.center);
			if (id == "minecraft:pillager")
			{
				CrossbowGoal(a, vector, flag2, out desired, out speed);
			}
			else
			{
				SetGoal(a, "melee_attack");
				desired = Direction(a, vector);
				Bounds bodyBounds = a.health.BodyBounds;
				float num = (Mathf.Sqrt(2.04f) - 0.6f) * motor.unitsPerBlock;
				bodyBounds.Expand(new Vector3(num * 2f, 0f, num * 2f));
				if (a.attackCooldown == 0 && flag2 && bodyBounds.Intersects(a.HasPlayerTarget ? PlayerBounds() : a.mobTarget.health.BodyBounds))
				{
					float num2 = Mathf.Max(0f, a.definition.damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)));
					a.attackCooldown = 20;
					a.WildlifeSwingTicks = 6;
					if (a.HasPlayerTarget)
					{
						combat.ReceiveNpcAttack(a.health, num2);
					}
					else
					{
						a.mobTarget.health.DamageByType(num2, feetPosition, "minecraft:mob_attack", playerSource: false, a.health);
					}
				}
			}
		}
		else
		{
			if (a.CrossbowState == 1)
			{
				a.CrossbowState = 0;
				a.CrossbowUseTicks = 0;
			}
			if (a.CrossbowState <= 1)
			{
				a.crossbowAttackDelay = 0;
			}
			a.seeTime = 0;
			bool flag3 = (a.wander - feetPosition).sqrMagnitude <= motor.unitsPerBlock * motor.unitsPerBlock * 0.25f;
			if (id == "minecraft:silverfish" && flag3 && a.age % 2 == 0 && UnityEngine.Random.Range(0, 5) == 0 && TryMergeSilverfish(a))
			{
				return true;
			}
			desired = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(feetPosition, base.transform.position) / motor.unitsPerBlock, out speed, out var _);
			speed = ((id == "minecraft:silverfish") ? 1f : 0.6f);
		}
		float speed2 = a.definition.speed * speed * Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1));
		Vector3 vector2 = Move(a, desired, speed2);
		FaceSimpleMob(a, flag ? (vector - feetPosition) : desired);
		if (id == "minecraft:silverfish" && a.grounded && a.FluidKind == null)
		{
			a.stepDistance += vector2.magnitude / motor.unitsPerBlock * 0.6f;
			if (a.stepDistance >= 1f)
			{
				a.stepDistance %= 1f;
				MinecraftAudio.PlayAt("entity.silverfish.step", a.health.FeetPosition, 0.15f);
				MinecraftSculk.Emit(1, a.health.FeetPosition, player: false, sneaking: false, a.health);
			}
		}
		WildlifeAmbient(a);
		return true;
	}

	private void WildlifeAmbient(Actor a)
	{
		if (UnityEngine.Random.Range(0, 1000) < a.wildlifeAmbientTime++)
		{
			a.wildlifeAmbientTime = -80;
			if (!(a.definition.id == "minecraft:bat") || !a.BatResting || UnityEngine.Random.Range(0, 4) == 0)
			{
				Sound(a, "ambient");
			}
		}
	}

	private bool PlaySchoolWildlifeVoice(Actor a, string action)
	{
		if (a.definition.id != "minecraft:bat")
		{
			return false;
		}
		return MinecraftAudio.PlayAt("entity.bat." + action, a.health.FeetPosition, 0.1f, (1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f) * 0.95f);
	}

	private void BatRest(Actor a, bool resting)
	{
		if (a.BatResting != resting)
		{
			a.BatResting = resting;
			a.BatAnimationStart = a.age;
			if (!resting)
			{
				MinecraftAudio.PlayAt("entity.bat.takeoff", a.health.FeetPosition, 0.05f, (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f + 1f);
			}
		}
	}

	private bool BatCeiling(Actor a, out float bottom)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = a.health.FeetPosition + Vector3.up * a.Height * unitsPerBlock;
		bottom = 0f;
		if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(vector - Vector3.up * 0.002f * unitsPerBlock, Vector3.up), unitsPerBlock * 0.65f, out var nearest) || nearest.normal.y > -0.5f)
		{
			return false;
		}
		MinecraftPlacedBlock componentInParent = nearest.collider.GetComponentInParent<MinecraftPlacedBlock>();
		if (componentInParent != null && (MinecraftBlockCatalog.HasTag(componentInParent.blockId, "leaves") || MinecraftFluids.IsFluid(componentInParent.blockId)))
		{
			return false;
		}
		bottom = nearest.point.y;
		return true;
	}

	private void TickBat(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (a.BatResting)
		{
			if (BatCeiling(a, out var bottom) && (manager.isSpectator || stats.IsDead || !(Vector3.Distance(feetPosition, base.transform.position) < 4f * unitsPerBlock)))
			{
				a.vx = (a.vz = (a.vertical = 0f));
				a.fallDistance = 0f;
				a.health.transform.position = new Vector3(feetPosition.x, bottom - a.Height * unitsPerBlock - 0.001f * unitsPerBlock, feetPosition.z);
				a.motionReady = false;
				if (UnityEngine.Random.Range(0, 200) == 0)
				{
					a.headYaw = UnityEngine.Random.Range(0, 360);
				}
				a.Goal = "bat_resting";
				WildlifeAmbient(a);
				return;
			}
			BatRest(a, resting: false);
		}
		if (a.health.PhysicsOwnsMotion)
		{
			a.vx = (a.vz = (a.vertical = 0f));
			return;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		if (a.batDestination.HasValue && component.BlockAt(a.batDestination.Value) != null)
		{
			a.batDestination = null;
		}
		if (!a.batDestination.HasValue || UnityEngine.Random.Range(0, 30) == 0 || Vector3.Distance(feetPosition, MinecraftBlockWorld.CellOrigin(a.batDestination.Value) + Vector3.one * unitsPerBlock * 0.5f) < 2f * unitsPerBlock)
		{
			DVec dVec = motor.ToBlocks(feetPosition);
			a.batDestination = new Vector3Int((int)Math.Floor(dVec.x + (double)UnityEngine.Random.Range(0, 7) - (double)UnityEngine.Random.Range(0, 7)), (int)Math.Floor(dVec.y + (double)UnityEngine.Random.Range(0, 6) - 2.0), (int)Math.Floor(dVec.z + (double)UnityEngine.Random.Range(0, 7) - (double)UnityEngine.Random.Range(0, 7)));
		}
		Vector3 vector = MinecraftBlockWorld.CellOrigin(a.batDestination.Value) + new Vector3(0.5f, 0.1f, 0.5f) * unitsPerBlock - feetPosition;
		a.vx += ((float)Math.Sign(vector.x) * 0.5f - a.vx) * 0.1f;
		a.vertical += ((float)Math.Sign(vector.y) * 0.7f - a.vertical) * 0.1f;
		a.vz += ((float)Math.Sign(vector.z) * 0.5f - a.vz) * 0.1f;
		Vector3 normalized = new Vector3(a.vx, 0f, a.vz).normalized;
		Move(a, normalized, a.grounded ? 0f : 0.5f);
		a.vertical *= 0.6f;
		a.fallDistance = 0f;
		FaceSimpleMob(a, normalized);
		a.Goal = "bat_flying";
		if (a.age % 10 == 0)
		{
			MinecraftSculk.Emit(1, a.health.FeetPosition, player: false, sneaking: false, a.health);
		}
		if (UnityEngine.Random.Range(0, 100) == 0 && BatCeiling(a, out var _))
		{
			BatRest(a, resting: true);
		}
		WildlifeAmbient(a);
	}

	private Actor WildlifeTarget(MinecraftNpcHealth health)
	{
		Actor actor = FindActor(health);
		if (actor != null)
		{
			return actor;
		}
		Bounds bodyBounds = health.BodyBounds;
		float unitsPerBlock = motor.unitsPerBlock;
		return new Actor
		{
			health = health,
			definition = new Definition("native_target", health.DisplayName, bodyBounds.size.x / unitsPerBlock, bodyBounds.size.y / unitsPerBlock, health.MaxHealth, 0f)
			{
				id = health.EntityId,
				model = null
			}
		};
	}

	private void SelectSchoolWildlifeTarget(Actor a)
	{
		string id = a.definition.id;
		float num = ((id == "minecraft:pillager") ? 32 : ((id == "minecraft:vindicator") ? 12 : 16));
		float unitsPerBlock = motor.unitsPerBlock;
		bool flag = a.age == 1 || a.age % 2 == 0;
		bool flag2 = !manager.isCreative && !manager.isSpectator && !stats.IsDead && Vector3.Distance(a.health.FeetPosition, base.transform.position) <= num * unitsPerBlock;
		if (!flag2)
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable || Vector3.Distance(a.mobTarget.health.FeetPosition, a.health.FeetPosition) > num * unitsPerBlock))
		{
			a.mobTarget = null;
		}
		if (a.wildlifeRetaliating && (a.HasPlayerTarget || a.mobTarget != null))
		{
			if (flag)
			{
				if (Visible(a, a.HasPlayerTarget ? (base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock) : a.mobTarget.health.BodyBounds.center))
				{
					a.unseenTicks = 0;
				}
				else if (++a.unseenTicks > 150)
				{
					a.HasPlayerTarget = false;
					a.mobTarget = null;
					a.wildlifeRetaliating = false;
				}
			}
			if (a.wildlifeRetaliating)
			{
				return;
			}
		}
		a.wildlifeRetaliating = false;
		if (a.HasPlayerTarget || a.mobTarget != null)
		{
			if (flag)
			{
				if ((id == "minecraft:pillager" && a.mobTarget != null && (a.mobTarget.definition.id == "minecraft:villager" || a.mobTarget.definition.id == "minecraft:wandering_trader")) || Visible(a, a.HasPlayerTarget ? (base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock) : a.mobTarget.health.BodyBounds.center))
				{
					a.unseenTicks = 0;
				}
				else if (++a.unseenTicks > 30)
				{
					a.HasPlayerTarget = false;
					a.mobTarget = null;
				}
			}
			if (a.HasPlayerTarget || a.mobTarget != null)
			{
				return;
			}
		}
		if (!flag)
		{
			return;
		}
		if (UnityEngine.Random.Range(0, 5) == 0)
		{
			if (flag2 && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock))
			{
				a.HasPlayerTarget = true;
				a.pathAge = 0;
				a.unseenTicks = 0;
				return;
			}
			if (id != "minecraft:silverfish")
			{
				float num2 = num * num * unitsPerBlock * unitsPerBlock;
				foreach (Actor actor in actors)
				{
					if (actor == a || actor.health == null || !actor.health.IsAvailable)
					{
						continue;
					}
					string id2 = actor.definition.id;
					bool flag3 = id2 == "minecraft:villager" || id2 == "minecraft:wandering_trader";
					if ((flag3 || !(id2 != "minecraft:iron_golem")) && ((!(id != "minecraft:pillager") && flag3) || Visible(a, actor.health.BodyBounds.center)))
					{
						float sqrMagnitude = (actor.health.FeetPosition - a.health.FeetPosition).sqrMagnitude;
						if (Mathf.Abs(actor.health.FeetPosition.y - a.health.FeetPosition.y) <= 4f * unitsPerBlock && sqrMagnitude < num2)
						{
							num2 = sqrMagnitude;
							a.mobTarget = actor;
							a.pathAge = 0;
							a.unseenTicks = 0;
						}
					}
				}
				if (a.mobTarget != null)
				{
					return;
				}
			}
		}
		if (id != "minecraft:vindicator" || !a.Johnny)
		{
			return;
		}
		float num3 = num * num * unitsPerBlock * unitsPerBlock;
		if (flag2 && Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock))
		{
			a.HasPlayerTarget = true;
			num3 = (base.transform.position - a.health.FeetPosition).sqrMagnitude;
			a.pathAge = 0;
			a.unseenTicks = 0;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && !(item == a.health) && item.IsAvailable && !IsIllagerAlly(item.EntityId) && Visible(a, item.BodyBounds.center))
			{
				float sqrMagnitude2 = (item.FeetPosition - a.health.FeetPosition).sqrMagnitude;
				if (!(Mathf.Abs(item.FeetPosition.y - a.health.FeetPosition.y) > 4f * unitsPerBlock) && !(sqrMagnitude2 >= num3))
				{
					num3 = sqrMagnitude2;
					a.HasPlayerTarget = false;
					a.mobTarget = WildlifeTarget(item);
					a.pathAge = 0;
					a.unseenTicks = 0;
				}
			}
		}
	}

	public void OnSchoolWildlifeDamaged(MinecraftNpcHealth victim, string type, bool playerSource, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(victim);
		if (actor == null || victim.IsDead || !IsSchoolWildlife(actor.definition.id))
		{
			return;
		}
		if (actor.definition.id == "minecraft:bat")
		{
			BatRest(actor, resting: false);
		}
		else
		{
			if (actor.definition.id == "minecraft:bogged" || actor.definition.id == "minecraft:parched")
			{
				return;
			}
			if (actor.definition.id == "minecraft:silverfish" && (playerSource || attacker != null || type == "minecraft:magic") && actor.silverfishWakeTicks == 0)
			{
				actor.silverfishWakeTicks = 20;
			}
			if (!playerSource && (attacker == null || attacker == victim || !attacker.IsAvailable || (IsIllagerAlly(victim.EntityId) && IsIllagerAlly(attacker.EntityId))))
			{
				return;
			}
			Actor mobTarget = (actor.mobTarget = (playerSource ? null : WildlifeTarget(attacker)));
			actor.HasPlayerTarget = playerSource;
			actor.wildlifeRetaliating = true;
			actor.pathAge = 0;
			float num = (float)((actor.definition.id == "minecraft:pillager") ? 32 : ((actor.definition.id == "minecraft:vindicator") ? 12 : 16)) * motor.unitsPerBlock;
			foreach (Actor actor2 in actors)
			{
				if (actor2 != actor && !(actor2.definition.id != actor.definition.id) && !(actor2.health == null) && actor2.health.IsAvailable && !actor2.HasPlayerTarget && actor2.mobTarget == null)
				{
					Vector3 vector = actor2.health.FeetPosition - victim.FeetPosition;
					if (!(Mathf.Abs(vector.x) > num) && !(Mathf.Abs(vector.z) > num) && !(Mathf.Abs(vector.y) > 10f * motor.unitsPerBlock))
					{
						actor2.mobTarget = mobTarget;
						actor2.HasPlayerTarget = playerSource;
						actor2.wildlifeRetaliating = true;
						actor2.pathAge = 0;
					}
				}
			}
		}
	}

	private bool TryMergeSilverfish(Actor a)
	{
		if (!MinecraftCommandRules.GetBool("mob_griefing"))
		{
			return false;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int cell = MinecraftBlockWorld.WorldCell(a.health.FeetPosition + Vector3.up * 0.5f * motor.unitsPerBlock) + wildlifeDirections[UnityEngine.Random.Range(0, 6)];
		MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(cell);
		if (minecraftPlacedBlock == null || !silverfishHosts.TryGetValue(minecraftPlacedBlock.blockId, out var value))
		{
			return false;
		}
		Dictionary<string, string> state = new Dictionary<string, string>(minecraftPlacedBlock.state);
		if (!component.RemoveForPriming(minecraftPlacedBlock, dropContents: false))
		{
			return false;
		}
		if (!component.PlaceFromFalling(cell, value, state))
		{
			component.PlaceFromFalling(cell, minecraftPlacedBlock.blockId, state);
			return false;
		}
		SpawnWildlifePoof(a.health.FeetPosition);
		a.lootDropped = true;
		a.health.ExperienceConsumed = true;
		Remove(a.health);
		return true;
	}

	private void WakeSilverfishFriends(Actor a)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		int num = 0;
		while (num <= 5 && num >= -5)
		{
			int num2 = 0;
			while (num2 <= 10 && num2 >= -10)
			{
				int num3 = 0;
				while (num3 <= 10 && num3 >= -10)
				{
					Vector3Int cell = vector3Int + new Vector3Int(num2, num, num3);
					MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(cell);
					if (!(minecraftPlacedBlock == null) && IsInfestedBlock(minecraftPlacedBlock.blockId))
					{
						Dictionary<string, string> state = new Dictionary<string, string>(minecraftPlacedBlock.state);
						string blockId = minecraftPlacedBlock.blockId.Replace("minecraft:infested_", "minecraft:");
						if (MinecraftCommandRules.GetBool("mob_griefing"))
						{
							component.RemoveForPriming(minecraftPlacedBlock, dropContents: false);
							MinecraftAudio.PlayBlock(minecraftPlacedBlock.blockId, "break", MinecraftBlockWorld.CellOrigin(cell));
							OnSchoolWildlifeBlockBroken(minecraftPlacedBlock, silkTouch: false);
						}
						else
						{
							component.RemoveForPriming(minecraftPlacedBlock, dropContents: false);
							component.PlaceFromFalling(cell, blockId, state);
						}
						if (UnityEngine.Random.Range(0, 2) == 0)
						{
							return;
						}
					}
					num3 = ((num3 <= 0) ? 1 : 0) - num3;
				}
				num2 = ((num2 <= 0) ? 1 : 0) - num2;
			}
			num = ((num <= 0) ? 1 : 0) - num;
		}
	}

	public static bool IsInfestedBlock(string id)
	{
		return id?.StartsWith("minecraft:infested_", StringComparison.Ordinal) ?? false;
	}

	public void OnSchoolWildlifeBlockBroken(MinecraftPlacedBlock block, bool silkTouch)
	{
		if (block == null || !IsInfestedBlock(block.blockId) || silkTouch || !MinecraftCommandRules.GetBool("block_drops") || stats.difficulty == MinecraftPlayerStats.Difficulty.Peaceful)
		{
			return;
		}
		Vector3 feet = MinecraftBlockWorld.CellOrigin(block.cell) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock;
		try
		{
			Summon("minecraft:silverfish", feet, initialize: false);
			SpawnWildlifePoof(feet);
		}
		catch (MinecraftCommandException)
		{
		}
	}

	private void SpawnWildlifePoof(Vector3 feet)
	{
		for (int i = 0; i < 20; i++)
		{
			MinecraftVisualEffects.SourceParticle("poof", feet + new Vector3((UnityEngine.Random.value - 0.5f) * 0.4f, UnityEngine.Random.value * 0.3f, (UnityEngine.Random.value - 0.5f) * 0.4f) * motor.unitsPerBlock, new Vector3(SimpleGaussian(), SimpleGaussian(), SimpleGaussian()) * 0.02f * motor.unitsPerBlock);
		}
	}

	private void CrossbowGoal(Actor a, Vector3 destination, bool sees, out Vector3 desired, out float modifier)
	{
		if (sees != a.seeTime > 0)
		{
			a.seeTime = 0;
		}
		a.seeTime += (sees ? 1 : (-1));
		bool flag = ((destination - a.health.FeetPosition).sqrMagnitude > 64f * motor.unitsPerBlock * motor.unitsPerBlock || a.seeTime < 5) && a.crossbowAttackDelay == 0;
		desired = Vector3.zero;
		modifier = ((a.CrossbowState == 0) ? 1f : 0.5f);
		if (flag)
		{
			if (--a.crossbowPathDelay <= 0)
			{
				a.pathAge = 0;
				a.crossbowPathDelay = UnityEngine.Random.Range(20, 41);
			}
			desired = Direction(a, destination);
		}
		else
		{
			a.crossbowPathDelay = 0;
		}
		SetGoal(a, (a.CrossbowState == 1) ? "crossbow_charging" : ((a.CrossbowState >= 2) ? "crossbow_aiming" : "crossbow_approach"));
		if (a.CrossbowState == 0)
		{
			if (!flag)
			{
				a.CrossbowState = 1;
				a.CrossbowUseTicks = 0;
				a.CrossbowChargeDuration = Mathf.Max(1, 25 - 5 * (a.WildlifeWeapon?.GetEnchantment("quick_charge") ?? 0));
			}
		}
		else if (a.CrossbowState == 1)
		{
			a.CrossbowUseTicks++;
			float num = (float)a.CrossbowUseTicks / (float)a.CrossbowChargeDuration;
			float num2 = (float)(a.CrossbowUseTicks - 1) / (float)a.CrossbowChargeDuration;
			if (num >= 0.2f && num2 < 0.2f)
			{
				MinecraftAudio.PlayAt("item.crossbow.loading_start", a.health.FeetPosition, 0.5f);
			}
			if (num >= 0.5f && num2 < 0.5f)
			{
				MinecraftAudio.PlayAt("item.crossbow.loading_middle", a.health.FeetPosition, 0.5f);
			}
			if (a.CrossbowUseTicks >= a.CrossbowChargeDuration)
			{
				a.CrossbowState = 2;
				a.crossbowAttackDelay = UnityEngine.Random.Range(20, 40);
				MinecraftAudio.PlayAt("item.crossbow.loading_end", a.health.FeetPosition, 1f, 1f / (UnityEngine.Random.value * 0.5f + 1f) + 0.2f);
			}
		}
		else if (a.CrossbowState == 2)
		{
			if (--a.crossbowAttackDelay <= 0)
			{
				a.crossbowAttackDelay = 0;
				a.CrossbowState = 3;
			}
		}
		else if (sees)
		{
			ShootPillager(a, destination);
			a.CrossbowState = 0;
			a.CrossbowUseTicks = 0;
		}
	}

	private void ShootPillager(Actor a, Vector3 destination)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = a.health.FeetPosition + Vector3.up * (a.Height * 0.85f - 0.1f) * unitsPerBlock;
		float num = (a.HasPlayerTarget ? PlayerBounds().size.y : a.mobTarget.health.BodyBounds.size.y);
		Vector3 vector2 = destination + Vector3.up * num / 3f - vector;
		vector2.y += new Vector2(vector2.x, vector2.z).magnitude * 0.2f;
		float num2 = 14 - (int)stats.difficulty * 4;
		Vector3 vector3 = vector2.normalized + new Vector3(Triangle(), Triangle(), Triangle()) * 0.0172275f * num2;
		GameObject gameObject = CreateArrow();
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		gameObject.transform.position = vector;
		arrows.Add(new Arrow
		{
			visual = gameObject,
			owner = a.health,
			position = vector,
			velocity = vector3 * 1.6f * unitsPerBlock,
			damage = 2f,
			piercing = a.WildlifeWeapon.GetEnchantment("piercing"),
			crossbow = true
		});
		MinecraftAudio.PlayAt("item.crossbow.shoot", vector, 1f, 1f / (UnityEngine.Random.value * 0.5f + 1f) + 0.2f);
		MinecraftSculk.Emit(3, vector, player: false, sneaking: false, a.health, projectile: true);
		if (++a.WildlifeWeapon.damage >= a.WildlifeWeapon.MaxDamage)
		{
			a.WildlifeWeapon.count = 0;
			MinecraftAudio.PlayAt("entity.item.break", a.health.FeetPosition);
		}
	}

	private bool TickWildlifePiercingArrow(Arrow arrow)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 position = arrow.position;
		Vector3 velocity = arrow.velocity;
		float num = velocity.magnitude;
		if ((double)num < 1E-08)
		{
			return false;
		}
		Vector3 vector = velocity / num;
		bool flag = false;
		for (int i = 0; i < 16; i++)
		{
			if (!(num > 1E-06f))
			{
				break;
			}
			Ray ray = new Ray(position, vector);
			float num2 = num;
			bool flag2 = false;
			bool flag3 = false;
			MinecraftNpcHealth minecraftNpcHealth = null;
			RaycastHit nearest = default(RaycastHit);
			if (MinecraftLargeFireball.RaycastSolid(motor, ray, num, out nearest))
			{
				num2 = nearest.distance;
				flag3 = true;
			}
			if (!arrow.pierced.Contains(0) && !manager.isCreative && !manager.isSpectator && !stats.IsDead)
			{
				Bounds bounds = PlayerBounds();
				bounds.Expand(0.6f * unitsPerBlock);
				if (bounds.IntersectRay(ray, out var distance) && distance <= num2)
				{
					num2 = distance;
					flag2 = true;
					flag3 = false;
				}
			}
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (!(item == null) && item.IsAvailable && !arrow.pierced.Contains(item.GetInstanceID()) && (!(item == arrow.owner) || arrow.age > 5))
				{
					Bounds hitBounds = item.HitBounds;
					hitBounds.Expand(0.6f * unitsPerBlock);
					if (hitBounds.IntersectRay(ray, out var distance2) && distance2 <= num2)
					{
						num2 = distance2;
						minecraftNpcHealth = item;
						flag2 = false;
						flag3 = false;
					}
				}
			}
			MinecraftPaintings component = GetComponent<MinecraftPaintings>();
			float distance3 = num2;
			MinecraftPaintings.Painting painting = component?.FindProjectileTarget(ray, num2, out distance3, arrow.pierced);
			if (painting != null)
			{
				num2 = distance3;
				minecraftNpcHealth = null;
				flag2 = false;
				flag3 = false;
			}
			MinecraftItemFrames component2 = GetComponent<MinecraftItemFrames>();
			float distance4 = num2;
			MinecraftItemFrames.Frame frame = component2?.FindProjectileTarget(ray, num2, out distance4, arrow.pierced);
			if (frame != null)
			{
				num2 = distance4;
				painting = null;
				minecraftNpcHealth = null;
				flag2 = false;
				flag3 = false;
			}
			MinecraftEndCrystals component3 = GetComponent<MinecraftEndCrystals>();
			float distance5 = num2;
			MinecraftEndCrystals.Crystal crystal = component3?.FindProjectileTarget(ray, num2, out distance5, arrow.pierced);
			if (crystal != null)
			{
				num2 = distance5;
				frame = null;
				painting = null;
				minecraftNpcHealth = null;
				flag2 = false;
				flag3 = false;
			}
			Vector3 point = ray.GetPoint(num2);
			if (TryDeflectFireballByProjectile(ray, num2, (arrow.owner != null) ? arrow.owner.transform.forward : vector, playerCredit: false, arrow.owner, out var distance6))
			{
				arrow.position = ray.GetPoint(distance6) - vector * 0.05f * unitsPerBlock;
				arrow.velocity *= -0.1f;
				flag = true;
				break;
			}
			if (crystal != null)
			{
				if (arrow.pierced.Count >= arrow.piercing + 1)
				{
					return true;
				}
				arrow.pierced.Add(crystal.root.GetInstanceID());
				bool num3 = component3.DamageCrystal(crystal, explosion: false, arrow.owner, player: false);
				MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
				if (!num3)
				{
					arrow.position = point - vector * 0.05f * unitsPerBlock;
					arrow.velocity *= -0.1f;
					flag = true;
					break;
				}
				MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
				float num4 = num2 + 0.0001f * unitsPerBlock;
				position += vector * num4;
				num -= num4;
			}
			else if (frame != null)
			{
				if (arrow.pierced.Count >= arrow.piercing + 1)
				{
					return true;
				}
				arrow.pierced.Add(frame.root.GetInstanceID());
				bool num5 = component2.DamageFrame(frame, creative: false, arrow.owner != null);
				MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
				if (!num5)
				{
					arrow.position = point - vector * 0.05f * unitsPerBlock;
					arrow.velocity *= -0.1f;
					flag = true;
					break;
				}
				MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
				float num6 = num2 + 0.0001f * unitsPerBlock;
				position += vector * num6;
				num -= num6;
			}
			else if (painting != null)
			{
				if (arrow.pierced.Count >= arrow.piercing + 1)
				{
					return true;
				}
				arrow.pierced.Add(painting.root.GetInstanceID());
				bool num7 = component.DamagePainting(painting, creative: false, arrow.owner != null);
				MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
				if (!num7)
				{
					arrow.position = point - vector * 0.05f * unitsPerBlock;
					arrow.velocity *= -0.1f;
					flag = true;
					break;
				}
				MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
				float num8 = num2 + 0.0001f * unitsPerBlock;
				position += vector * num8;
				num -= num8;
			}
			else if (flag2 || minecraftNpcHealth != null)
			{
				if (minecraftNpcHealth != null && minecraftNpcHealth.EntityId == "minecraft:breeze")
				{
					if (arrow.lastDeflectedBy != minecraftNpcHealth)
					{
						arrow.lastDeflectedBy = minecraftNpcHealth;
						arrow.velocity *= -0.5f;
						MinecraftAudio.PlayAt("entity.breeze.deflect", point);
					}
					arrow.position = point + arrow.velocity.normalized * 0.01f * unitsPerBlock;
					flag = true;
					break;
				}
				if (arrow.pierced.Count >= arrow.piercing + 1)
				{
					return true;
				}
				arrow.pierced.Add((!flag2) ? minecraftNpcHealth.GetInstanceID() : 0);
				bool flag4;
				if (flag2)
				{
					MinecraftDeathMessageContext.Record("minecraft:arrow", (arrow.owner != null) ? arrow.owner.DisplayName : null, "Arrow");
					flag4 = stats.DamageByType(Mathf.Ceil(velocity.magnitude / unitsPerBlock * arrow.damage), "minecraft:arrow", position, livingNonPlayerSource: true, 0f, suppressKnockback: false, bypassShield: true);
					if (flag4)
					{
						OnCompanionOwnerHurt(arrow.owner);
					}
				}
				else
				{
					flag4 = minecraftNpcHealth.DamageByType(Mathf.Ceil(velocity.magnitude / unitsPerBlock * arrow.damage), position, "minecraft:arrow", playerSource: false, arrow.owner);
				}
				MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
				if (!flag4 && (minecraftNpcHealth == null || minecraftNpcHealth.EntityId != "minecraft:enderman"))
				{
					arrow.position = point - vector * 0.05f * unitsPerBlock;
					arrow.velocity *= -0.1f;
					flag = true;
					break;
				}
				if (flag4)
				{
					MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
				}
				float num9 = num2 + 0.0001f * unitsPerBlock;
				position += vector * num9;
				num -= num9;
			}
			else
			{
				if (flag3)
				{
					MinecraftAudio.PlayAt(arrow.crossbow ? "item.crossbow.hit" : "entity.arrow.hit", point, 1f, 1.2f / (UnityEngine.Random.value * 0.2f + 0.9f));
					GetComponent<MinecraftDecorations>()?.ProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), nearest.point, nearest.normal);
					GetComponent<MinecraftContainers>()?.PotProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), arrow.owner != null, "minecraft:arrow", null, playerOwned: false);
					MinecraftSculk.Emit(2, point, player: false, sneaking: false, arrow.owner, projectile: true);
					arrow.position = point - vector * 0.05f * unitsPerBlock;
					arrow.stopped = true;
					arrow.piercing = 0;
					arrow.visual.transform.position = arrow.position;
					return false;
				}
				position += vector * num;
				num = 0f;
			}
		}
		if (!flag)
		{
			arrow.position = position;
		}
		bool flag5 = GetComponent<MinecraftFluids>()?.TouchingWater(new DBox(motor.ToBlocks(arrow.position) - new DVec(0.25, 0.0, 0.25), motor.ToBlocks(arrow.position) + new DVec(0.25, 0.5, 0.25))) ?? false;
		arrow.velocity = arrow.velocity * (flag5 ? 0.6f : 0.99f) - Vector3.up * 0.05f * unitsPerBlock;
		arrow.visual.transform.position = arrow.position;
		if ((double)arrow.velocity.sqrMagnitude > 1E-10)
		{
			arrow.visual.transform.rotation = Quaternion.LookRotation(arrow.velocity);
		}
		return arrow.position.y < -128f * unitsPerBlock;
	}

	private int SchoolWildlifeBowInterval(Actor a, int normal)
	{
		if (!(a.definition.id == "minecraft:bogged") && !(a.definition.id == "minecraft:parched"))
		{
			return normal;
		}
		if (stats.difficulty != MinecraftPlayerStats.Difficulty.Hard)
		{
			return 70;
		}
		return 50;
	}

	private void ApplySchoolWildlifeArrowEffect(MinecraftNpcHealth shooter, MinecraftNpcHealth victim = null)
	{
		if (!(shooter == null) && (!(shooter.EntityId != "minecraft:bogged") || !(shooter.EntityId != "minecraft:parched")))
		{
			string id = ((shooter.EntityId == "minecraft:bogged") ? "minecraft:poison" : "minecraft:weakness");
			int durationTicks = ((shooter.EntityId == "minecraft:bogged") ? 100 : 600);
			if (victim == null)
			{
				GetComponent<MinecraftPlayerEffects>().Give(id, durationTicks, 0);
			}
			else
			{
				victim.GiveEffect(id, durationTicks, 0);
			}
		}
	}

	private bool TryUseSchoolWildlife(Actor a, int slot)
	{
		if (a.definition.id != "minecraft:bogged" || a.sheared || inventory.GetSlot(slot)?.id != "minecraft:shears")
		{
			return false;
		}
		a.sheared = true;
		for (int i = 0; i < 2; i++)
		{
			Drop(a, (UnityEngine.Random.Range(0, 2) == 0) ? "red_mushroom" : "brown_mushroom", 1);
		}
		if (!manager.isCreative)
		{
			inventory.DamageSlot(slot, 1);
		}
		MinecraftAudio.PlayAt("entity.bogged.shear", a.health.FeetPosition);
		MinecraftSculk.Emit(6, a.health.FeetPosition, player: true);
		motor.TriggerSwing();
		return true;
	}

	private bool DropSchoolWildlifeLoot(Actor a)
	{
		if (!IsSchoolWildlife(a.definition.id))
		{
			return false;
		}
		bool recentlyHitByPlayer = a.health.RecentlyHitByPlayer;
		int looting = (recentlyHitByPlayer ? inventory.Held.GetEnchantment("looting") : 0);
		Func<int> func = () => Mathf.FloorToInt(UnityEngine.Random.value * (float)looting + 0.5f);
		if (a.definition.id == "minecraft:bogged" || a.definition.id == "minecraft:parched")
		{
			Drop(a, "bone", UnityEngine.Random.Range(0, 3) + func());
			Drop(a, "arrow", UnityEngine.Random.Range(0, 3) + func());
			if (recentlyHitByPlayer && Mathf.Min(1, UnityEngine.Random.Range(0, 2) + func()) > 0)
			{
				MinecraftItemStack minecraftItemStack = new MinecraftItemStack("minecraft:tipped_arrow");
				minecraftItemStack.components["minecraft:potion_contents"] = "{potion:\"minecraft:" + ((a.definition.id == "minecraft:bogged") ? "poison" : "weakness") + "\"}";
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition);
			}
		}
		if (a.definition.id == "minecraft:vindicator" && recentlyHitByPlayer)
		{
			Drop(a, "emerald", UnityEngine.Random.Range(0, 2) + func());
		}
		if (recentlyHitByPlayer && a.WildlifeWeapon != null && !a.WildlifeWeapon.IsEmpty && UnityEngine.Random.value < 0.085f + (float)looting * 0.01f)
		{
			MinecraftItemStack minecraftItemStack2 = a.WildlifeWeapon.Clone();
			if (a.CrossbowState >= 2)
			{
				minecraftItemStack2.components["minecraft:charged_projectiles"] = "[{id:\"minecraft:arrow\",count:1}]";
			}
			int num = MinecraftItemRegistry.Get(minecraftItemStack2.id)?.maxDamage ?? 0;
			if (num > 0)
			{
				minecraftItemStack2.damage = Mathf.Max(0, num - UnityEngine.Random.Range(1, UnityEngine.Random.Range(1, Mathf.Max(2, num - 2)) + 1));
			}
			MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack2, a.health.FeetPosition + Vector3.up * 0.5f * motor.unitsPerBlock);
		}
		return true;
	}

	private void InitializeShulker(Actor a)
	{
		if (!(a.definition.id != "minecraft:shulker"))
		{
			a.health.knockbackResistance = 1f;
			a.health.armor = 20f;
			Vector3Int cell = MinecraftBlockWorld.WorldCell(a.health.transform.position);
			a.health.transform.position = MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock;
		}
	}

	private DBox ShulkerBox(Actor a, float open, Vector3? at = null)
	{
		DVec dVec = motor.ToBlocks(at ?? a.health.transform.position);
		Vector3Int vector3Int = shulkerFaces[Mathf.Clamp(a.ShulkerAttachFace, 0, 5)];
		return new DBox(dVec - new DVec(0.5, 0.0, 0.5), dVec + new DVec(0.5, 1.0, 0.5)).Expand(new DVec((float)(-vector3Int.x) * open, (float)(-vector3Int.y) * open, (float)(-vector3Int.z) * open));
	}

	public void AppendShulkerCollision(DBox region, List<DBox> output)
	{
		if (!active)
		{
			return;
		}
		foreach (Actor actor in actors)
		{
			if (actor.definition.id == "minecraft:shulker" && actor != shulkerCollisionExcluded && actor.health != null && actor.health.IsAvailable && !actor.health.IsMounted)
			{
				DBox dBox = ShulkerBox(actor, 0.5f - MinecraftPhysics.Sin((0.5f + actor.ShulkerOpen) * MathF.PI) * 0.5f);
				if (region.Intersects(dBox))
				{
					output.Add(dBox);
				}
			}
		}
	}

	private bool ShulkerCanAttach(Actor a, Vector3Int cell, int face)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock;
		Vector3 origin = vector + Vector3.up * 0.5f * unitsPerBlock;
		Vector3 direction = shulkerFaces[face];
		if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(origin, direction), 0.5001f * unitsPerBlock, out var nearest) || nearest.distance < 0.499f * unitsPerBlock)
		{
			return false;
		}
		MinecraftPlacedBlock componentInParent = nearest.collider.GetComponentInParent<MinecraftPlacedBlock>();
		if (componentInParent != null && MinecraftBlockCatalog.HasTag(componentInParent.blockId, "shulker_does_not_teleport_to"))
		{
			return false;
		}
		int shulkerAttachFace = a.ShulkerAttachFace;
		a.ShulkerAttachFace = face;
		DBox dBox = ShulkerBox(a, 1f, vector);
		a.ShulkerAttachFace = shulkerAttachFace;
		dBox = new DBox(dBox.min + new DVec(1E-05, 1E-05, 1E-05), dBox.max - new DVec(1E-05, 1E-05, 1E-05));
		shulkerShapes.Clear();
		shulkerCollisionExcluded = a;
		try
		{
			motor.World.GetShapes(dBox, shulkerShapes);
		}
		finally
		{
			shulkerCollisionExcluded = null;
		}
		foreach (DBox shulkerShape in shulkerShapes)
		{
			if (dBox.Intersects(shulkerShape))
			{
				return false;
			}
		}
		return true;
	}

	private bool TeleportShulker(Actor a)
	{
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.transform.position);
		for (int i = 0; i < 5; i++)
		{
			Vector3Int cell = vector3Int + new Vector3Int(UnityEngine.Random.Range(-8, 9), UnityEngine.Random.Range(-8, 9), UnityEngine.Random.Range(-8, 9));
			for (int j = 0; j < 6; j++)
			{
				if (ShulkerCanAttach(a, cell, j))
				{
					Vector3 position = a.health.transform.position;
					a.health.transform.position = MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock;
					a.ShulkerAttachFace = j;
					a.health.IsMounted = false;
					a.ShulkerPeek = 0;
					a.health.armor = 20f;
					a.HasPlayerTarget = false;
					a.mobTarget = null;
					a.motionReady = false;
					ResetInterpolation(a);
					MinecraftAudio.PlayAt("entity.shulker.teleport", a.health.transform.position);
					MinecraftThrowableParticles.Portal(position);
					MinecraftThrowableParticles.Portal(a.health.transform.position);
					MinecraftSculk.Emit(14, position, player: false, sneaking: false, a.health);
					return true;
				}
			}
		}
		return false;
	}

	private void ShulkerPeek(Actor a, int amount)
	{
		if (a.ShulkerPeek != amount)
		{
			a.ShulkerPeek = amount;
			a.health.armor = ((amount == 0) ? 20 : 0);
			MinecraftAudio.PlayAt((amount == 0) ? "entity.shulker.close" : "entity.shulker.open", a.health.transform.position);
			MinecraftSculk.Emit((amount == 0) ? 10 : 9, a.health.transform.position, player: false, sneaking: false, a.health);
		}
	}

	private bool TickShulker(Actor a)
	{
		if (a.definition.id != "minecraft:shulker")
		{
			return false;
		}
		a.body.rotation = Quaternion.identity;
		a.health.transform.rotation = Quaternion.identity;
		a.vx = (a.vertical = (a.vz = 0f));
		a.fallDistance = 0f;
		Vector3Int cell = MinecraftBlockWorld.WorldCell(a.health.transform.position);
		if (!a.health.IsMounted && !ShulkerCanAttach(a, cell, Mathf.Clamp(a.ShulkerAttachFace, 0, 5)))
		{
			bool flag = false;
			for (int i = 0; i < 6; i++)
			{
				if (ShulkerCanAttach(a, cell, i))
				{
					a.ShulkerAttachFace = i;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				TeleportShulker(a);
			}
		}
		bool flag2 = !manager.isCreative && !manager.isSpectator && !stats.IsDead;
		if (!flag2)
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable))
		{
			a.mobTarget = null;
		}
		if (!RaidHasTarget(a) && flag2 && (a.age == 1 || a.age % 2 == 0) && UnityEngine.Random.Range(0, 5) == 0)
		{
			Vector3 vector = (base.transform.position - a.health.transform.position) / motor.unitsPerBlock;
			Vector3 vector2 = shulkerFaces[Mathf.Clamp(a.ShulkerAttachFace, 0, 5)];
			if (Mathf.Abs(vector.x) < (float)((vector2.x != 0f) ? 4 : 16) && Mathf.Abs(vector.y) < (float)((vector2.y != 0f) ? 4 : 16) && Mathf.Abs(vector.z) < (float)((vector2.z != 0f) ? 4 : 16) && Visible(a, PlayerBounds().center))
			{
				a.HasPlayerTarget = true;
				a.shulkerShot = 20;
			}
		}
		if (RaidHasTarget(a))
		{
			if ((RaidTargetFeet(a) - a.health.transform.position).sqrMagnitude >= 400f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				a.HasPlayerTarget = false;
				a.mobTarget = null;
				ShulkerPeek(a, 0);
			}
			else
			{
				ShulkerPeek(a, 100);
				Vector3 vector3 = RaidTargetEye(a) - a.health.transform.position;
				a.headYaw = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
				if (--a.shulkerShot <= 0)
				{
					a.shulkerShot = 20 + UnityEngine.Random.Range(0, 10) * 10;
					SpawnShulkerShot(a);
				}
			}
		}
		else if (a.shulkerIdlePeek > 0)
		{
			if (--a.shulkerIdlePeek == 0)
			{
				ShulkerPeek(a, 0);
			}
		}
		else if (a.age % 2 == 0 && UnityEngine.Random.Range(0, 20) == 0)
		{
			a.shulkerIdlePeek = 20 * UnityEngine.Random.Range(1, 4);
			ShulkerPeek(a, 30);
		}
		a.ShulkerOpenOld = a.ShulkerOpen;
		a.ShulkerOpen = Mathf.MoveTowards(a.ShulkerOpen, (float)a.ShulkerPeek * 0.01f, 0.05f);
		float num = 0.5f - MinecraftPhysics.Sin((0.5f + a.ShulkerOpen) * MathF.PI) * 0.5f;
		float num2 = 0.5f - MinecraftPhysics.Sin((0.5f + a.ShulkerOpenOld) * MathF.PI) * 0.5f;
		DBox box = ShulkerBox(a, num);
		BoxCollider component = a.body.GetComponent<BoxCollider>();
		component.size = motor.ToWorld(box.max - box.min);
		component.center = motor.ToWorld((box.max + box.min) * 0.5 - motor.ToBlocks(a.health.transform.position));
		a.health.RefreshBodyDimensions();
		if (num > num2)
		{
			PushShulkerLid(a, num - num2, box);
		}
		a.Goal = (RaidHasTarget(a) ? "shulker_attack" : ((a.ShulkerPeek == 0) ? "shulker_closed" : "shulker_peek"));
		WildlifeAmbient(a);
		return true;
	}

	private void PushShulkerLid(Actor a, float distance, DBox box)
	{
		Vector3Int vector3Int = shulkerFaces[Mathf.Clamp(a.ShulkerAttachFace, 0, 5)];
		DVec dVec = new DVec((float)(-vector3Int.x) * distance, (float)(-vector3Int.y) * distance, (float)(-vector3Int.z) * distance);
		if (!manager.isSpectator)
		{
			Bounds bounds = PlayerBounds();
			DBox box2 = new DBox(motor.ToBlocks(bounds.min), motor.ToBlocks(bounds.max));
			if (box2.Intersects(box))
			{
				shulkerShapes.Clear();
				shulkerCollisionExcluded = a;
				try
				{
					motor.World.GetShapes(box2.Expand(dVec), shulkerShapes);
				}
				finally
				{
					shulkerCollisionExcluded = null;
				}
				DVec dVec2 = MinecraftPhysics.Resolve(box2, dVec, shulkerShapes);
				motor.Teleport(motor.ToWorld(motor.Simulation.position + dVec2));
			}
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item != a.health && item.IsAvailable && item.EntityId != "minecraft:shulker" && new DBox(motor.ToBlocks(item.BodyBounds.min), motor.ToBlocks(item.BodyBounds.max)).Intersects(box))
			{
				item.Push(dVec);
			}
		}
	}

	public bool FilterShulkerDamage(MinecraftNpcHealth health, string type)
	{
		Actor actor = FindActor(health);
		if (actor != null && !(actor.definition.id != "minecraft:shulker") && actor.ShulkerPeek == 0)
		{
			if (type != "minecraft:arrow")
			{
				return type != "minecraft:trident";
			}
			return false;
		}
		return true;
	}

	public void OnShulkerDamaged(MinecraftNpcHealth health, bool playerSource, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(health);
		if (actor != null && !(actor.definition.id != "minecraft:shulker") && !health.IsDead)
		{
			if (playerSource || (attacker != null && attacker != health))
			{
				actor.HasPlayerTarget = playerSource;
				actor.mobTarget = (playerSource ? null : WildlifeTarget(attacker));
				actor.shulkerShot = 20;
			}
			if (health.Health < health.MaxHealth * 0.5f && UnityEngine.Random.Range(0, 4) == 0)
			{
				TeleportShulker(actor);
			}
		}
	}

	private void ShulkerReproduce(MinecraftNpcHealth health)
	{
		Actor actor = FindActor(health);
		if (actor == null || actor.definition.id != "minecraft:shulker" || health.IsDead || actor.ShulkerPeek == 0)
		{
			return;
		}
		Vector3 position = health.transform.position;
		if (!TeleportShulker(actor))
		{
			return;
		}
		int num = 0;
		foreach (Actor actor2 in actors)
		{
			if (actor2.definition.id == "minecraft:shulker" && actor2.health != null && actor2.health.IsAvailable)
			{
				Vector3 vector = actor2.health.transform.position - position;
				if (Mathf.Abs(vector.x) < 8.5f * motor.unitsPerBlock && Mathf.Abs(vector.y) < 9f * motor.unitsPerBlock && Mathf.Abs(vector.z) < 8.5f * motor.unitsPerBlock)
				{
					num++;
				}
			}
		}
		if (UnityEngine.Random.value < (float)(num - 1) / 5f)
		{
			return;
		}
		try
		{
			GameObject gameObject = Summon("minecraft:shulker", position, initialize: false);
			FindActor(gameObject.GetComponent<MinecraftNpcHealth>()).ShulkerColor = actor.ShulkerColor;
		}
		catch (MinecraftCommandException)
		{
		}
	}

	private bool DropShulkerLoot(Actor a)
	{
		if (a.definition.id != "minecraft:shulker")
		{
			return false;
		}
		int num = (a.health.RecentlyHitByPlayer ? inventory.Held.GetEnchantment("looting") : 0);
		if (UnityEngine.Random.value < 0.5f + (float)num * 0.0625f)
		{
			Drop(a, "shulker_shell", 1);
		}
		return true;
	}

	private void SpawnShulkerShot(Actor a)
	{
		if (shulkerShots.Count < 256)
		{
			float unitsPerBlock = motor.unitsPerBlock;
			GameObject gameObject = new GameObject("Minecraft shulker bullet");
			gameObject.transform.SetParent(root.transform, worldPositionStays: false);
			gameObject.transform.position = a.health.transform.position + Vector3.up * 0.5f * unitsPerBlock;
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.size = Vector3.one * 0.3125f * unitsPerBlock;
			MinecraftEntityPose minecraftEntityPose = MinecraftEntityModels.Create(gameObject.transform, "shulker_bullet", unitsPerBlock);
			minecraftEntityPose.transform.localPosition = Vector3.down * 1.5f * unitsPerBlock;
			MinecraftNpcHealth minecraftNpcHealth = gameObject.AddComponent<MinecraftNpcHealth>();
			minecraftNpcHealth.ConfigureEntity("minecraft:shulker_bullet", "Shulker Bullet", 1f, 0f);
			minecraftNpcHealth.knockbackResistance = 1f;
			minecraftNpcHealth.ExperienceConsumed = true;
			combat.RegisterSpawnedNpc(minecraftNpcHealth);
			ShulkerShot shulkerShot = new ShulkerShot
			{
				pose = minecraftEntityPose,
				health = minecraftNpcHealth,
				owner = a.health,
				target = a.mobTarget?.health,
				player = a.HasPlayerTarget,
				position = gameObject.transform.position,
				previous = gameObject.transform.position
			};
			shulkerShots.Add(shulkerShot);
			SelectShulkerShotDirection(shulkerShot, shulkerFaces[Mathf.Clamp(a.ShulkerAttachFace, 0, 5)]);
			MinecraftAudio.PlayAt("entity.shulker.shoot", gameObject.transform.position, 2f, 1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
			MinecraftSculk.Emit(3, gameObject.transform.position, player: false, sneaking: false, a.health, projectile: true);
		}
	}

	private Vector3 ShulkerShotTarget(ShulkerShot shot)
	{
		if (!shot.player)
		{
			if (!(shot.target != null) || !shot.target.IsAvailable)
			{
				return shot.position - Vector3.up * motor.unitsPerBlock;
			}
			return shot.target.BodyBounds.center;
		}
		return PlayerBounds().center;
	}

	private void SelectShulkerShotDirection(ShulkerShot shot, Vector3Int avoid)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(shot.position);
		Vector3 vector = ShulkerShotTarget(shot);
		Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(vector);
		shot.direction = Vector3Int.zero;
		if ((MinecraftBlockWorld.CellOrigin(vector3Int2) + Vector3.one * 0.5f * unitsPerBlock - shot.position).sqrMagnitude >= 4f * unitsPerBlock * unitsPerBlock)
		{
			List<Vector3Int> list = new List<Vector3Int>();
			Vector3Int[] array = shulkerFaces;
			RaycastHit nearest;
			for (int i = 0; i < array.Length; i++)
			{
				Vector3Int vector3Int3 = array[i];
				if ((avoid.x == 0 || vector3Int3.x == 0) && (avoid.y == 0 || vector3Int3.y == 0) && (avoid.z == 0 || vector3Int3.z == 0))
				{
					Vector3Int vector3Int4 = vector3Int2 - vector3Int;
					if (vector3Int3.x * vector3Int4.x + vector3Int3.y * vector3Int4.y + vector3Int3.z * vector3Int4.z > 0 && !MinecraftLargeFireball.RaycastSolid(motor, new Ray(shot.position, vector3Int3), unitsPerBlock, out nearest))
					{
						list.Add(vector3Int3);
					}
				}
			}
			if (list.Count > 0)
			{
				shot.direction = list[UnityEngine.Random.Range(0, list.Count)];
			}
			else
			{
				for (int j = 0; j < 6; j++)
				{
					shot.direction = shulkerFaces[UnityEngine.Random.Range(0, 6)];
					if (!MinecraftLargeFireball.RaycastSolid(motor, new Ray(shot.position, shot.direction), unitsPerBlock, out nearest))
					{
						break;
					}
				}
			}
			vector = shot.position + (Vector3)shot.direction * unitsPerBlock;
		}
		shot.desired = (vector - shot.position).normalized * 0.15f;
		shot.steps = 10 + UnityEngine.Random.Range(0, 5) * 10;
	}

	public bool HandleShulkerShotDamage(MinecraftNpcHealth health)
	{
		if (health.EntityId != "minecraft:shulker_bullet")
		{
			return false;
		}
		for (int i = 0; i < shulkerShots.Count; i++)
		{
			if (shulkerShots[i].health == health)
			{
				ShulkerShot shulkerShot = shulkerShots[i];
				if (shulkerShot.removed)
				{
					return true;
				}
				shulkerShot.removed = true;
				MinecraftAudio.PlayAt("entity.shulker_bullet.hurt", shulkerShot.position);
				GetComponent<MinecraftVisualEffects>()?.Emit(shulkerShot.position, "critical_hit", 15);
				MinecraftSculk.Emit(7, shulkerShot.position, player: false);
				health.gameObject.SetActive(value: false);
				return true;
			}
		}
		return false;
	}

	private void TickShulkerShots()
	{
		for (int num = shulkerShots.Count - 1; num >= 0; num--)
		{
			ShulkerShot shulkerShot = shulkerShots[num];
			float unitsPerBlock = motor.unitsPerBlock;
			if (shulkerShot.removed || shulkerShot.health == null || shulkerShot.health.IsDead || ++shulkerShot.age > 1200 || shulkerShot.position.y < -128f * unitsPerBlock || stats.difficulty == MinecraftPlayerStats.Difficulty.Peaceful)
			{
				if (shulkerShot.health != null)
				{
					combat.UnregisterSpawnedNpc(shulkerShot.health);
					UnityEngine.Object.Destroy(shulkerShot.health.gameObject);
				}
				shulkerShots.RemoveAt(num);
			}
			else
			{
				shulkerShot.previous = shulkerShot.position;
				bool flag = ((!shulkerShot.player) ? (shulkerShot.target != null && shulkerShot.target.IsAvailable) : (!stats.IsDead && !manager.isSpectator));
				if (flag)
				{
					shulkerShot.desired = new Vector3(Mathf.Clamp(shulkerShot.desired.x * 1.025f, -1f, 1f), Mathf.Clamp(shulkerShot.desired.y * 1.025f, -1f, 1f), Mathf.Clamp(shulkerShot.desired.z * 1.025f, -1f, 1f));
					shulkerShot.velocity += (shulkerShot.desired - shulkerShot.velocity) * 0.2f;
				}
				else
				{
					shulkerShot.velocity.y -= 0.04f;
				}
				Vector3 vector = shulkerShot.velocity * unitsPerBlock;
				float magnitude = vector.magnitude;
				bool flag2 = false;
				bool flag3 = false;
				MinecraftNpcHealth minecraftNpcHealth = null;
				MinecraftPaintings component = GetComponent<MinecraftPaintings>();
				MinecraftPaintings.Painting painting = null;
				MinecraftItemFrames component2 = GetComponent<MinecraftItemFrames>();
				MinecraftItemFrames.Frame frame = null;
				MinecraftEndCrystals component3 = GetComponent<MinecraftEndCrystals>();
				MinecraftEndCrystals.Crystal crystal = null;
				if (magnitude > 1E-07f)
				{
					Ray ray = new Ray(shulkerShot.position, vector / magnitude);
					float num2 = magnitude;
					if (MinecraftLargeFireball.RaycastSolid(motor, ray, magnitude, out var nearest))
					{
						flag2 = true;
						num2 = nearest.distance;
					}
					if (!manager.isSpectator && !manager.isCreative)
					{
						Bounds bounds = PlayerBounds();
						bounds.Expand(0.6f * unitsPerBlock);
						if (bounds.IntersectRay(ray, out var distance) && distance < num2)
						{
							num2 = distance;
							flag2 = true;
							flag3 = true;
						}
					}
					foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
					{
						if (!(item == null) && !(item == shulkerShot.health) && !(item == shulkerShot.owner) && item.IsAvailable && !(item.EntityId == "minecraft:vex"))
						{
							Bounds hitBounds = item.HitBounds;
							hitBounds.Expand(0.6f * unitsPerBlock);
							if (hitBounds.IntersectRay(ray, out var distance2) && distance2 < num2)
							{
								num2 = distance2;
								flag2 = true;
								flag3 = false;
								minecraftNpcHealth = item;
							}
						}
					}
					float distance3 = num2;
					painting = component?.FindProjectileTarget(ray, num2, out distance3);
					if (painting != null)
					{
						num2 = distance3;
						flag2 = true;
						flag3 = false;
						minecraftNpcHealth = null;
					}
					float distance4 = num2;
					frame = component2?.FindProjectileTarget(ray, num2, out distance4);
					if (frame != null)
					{
						num2 = distance4;
						painting = null;
						flag2 = true;
						flag3 = false;
						minecraftNpcHealth = null;
					}
					float distance5 = num2;
					crystal = component3?.FindProjectileTarget(ray, num2, out distance5);
					if (crystal != null)
					{
						num2 = distance5;
						frame = null;
						painting = null;
						flag2 = true;
						flag3 = false;
						minecraftNpcHealth = null;
					}
					shulkerShot.position = ray.GetPoint(num2);
				}
				if (flag2 && minecraftNpcHealth != null && minecraftNpcHealth.EntityId == "minecraft:breeze")
				{
					if (shulkerShot.lastDeflectedBy != minecraftNpcHealth)
					{
						shulkerShot.lastDeflectedBy = minecraftNpcHealth;
						shulkerShot.velocity *= -0.5f;
						MinecraftAudio.PlayAt("entity.breeze.deflect", shulkerShot.position);
					}
					flag2 = false;
				}
				if (flag2)
				{
					if (crystal != null)
					{
						component3.DamageCrystal(crystal, explosion: false, shulkerShot.owner, player: false);
					}
					else if (frame != null)
					{
						component2.DamageFrame(frame, creative: false, shulkerShot.owner != null);
					}
					else if (painting != null)
					{
						component.DamagePainting(painting, creative: false, shulkerShot.owner != null);
					}
					else if (flag3)
					{
						MinecraftDeathMessageContext.Record("minecraft:mob_projectile", (shulkerShot.owner != null) ? shulkerShot.owner.DisplayName : null, "Shulker Bullet");
						if (stats.DamageByType(4f, "minecraft:mob_projectile", shulkerShot.previous, livingNonPlayerSource: true))
						{
							GetComponent<MinecraftPlayerEffects>().Give("levitation", 200, 0);
						}
					}
					else if (minecraftNpcHealth != null)
					{
						if (minecraftNpcHealth.DamageByType(4f, shulkerShot.previous, "minecraft:mob_projectile", playerSource: false, shulkerShot.owner))
						{
							minecraftNpcHealth.GiveEffect("levitation", 200, 0);
							ShulkerReproduce(minecraftNpcHealth);
						}
					}
					else
					{
						MinecraftAudio.PlayAt("entity.shulker_bullet.hit", shulkerShot.position);
						for (int i = 0; i < 2; i++)
						{
							MinecraftVisualEffects.SourceParticle("explosion", shulkerShot.position + UnityEngine.Random.insideUnitSphere * 0.2f * unitsPerBlock, Vector3.zero);
						}
					}
					MinecraftSculk.Emit(7, shulkerShot.position, player: false, sneaking: false, shulkerShot.owner, projectile: true);
					combat.UnregisterSpawnedNpc(shulkerShot.health);
					UnityEngine.Object.Destroy(shulkerShot.health.gameObject);
					shulkerShots.RemoveAt(num);
				}
				else
				{
					shulkerShot.health.transform.position = shulkerShot.position;
					MinecraftVisualEffects.SourceParticle("end_rod", shulkerShot.previous + Vector3.up * 0.15f * unitsPerBlock, Vector3.zero);
					if (flag)
					{
						Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(ShulkerShotTarget(shulkerShot));
						Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(shulkerShot.position);
						if (--shulkerShot.steps <= 0 || (shulkerShot.direction != Vector3Int.zero && (MinecraftLargeFireball.RaycastSolid(motor, new Ray(shulkerShot.position, shulkerShot.direction), unitsPerBlock, out var _) || (shulkerShot.direction.x != 0 && vector3Int2.x == vector3Int.x) || (shulkerShot.direction.y != 0 && vector3Int2.y == vector3Int.y) || (shulkerShot.direction.z != 0 && vector3Int2.z == vector3Int.z))))
						{
							SelectShulkerShotDirection(shulkerShot, shulkerShot.direction);
						}
					}
				}
			}
		}
	}

	private void RenderShulkerShots(float alpha)
	{
		foreach (ShulkerShot shulkerShot in shulkerShots)
		{
			if (shulkerShot.health != null && shulkerShot.pose != null)
			{
				shulkerShot.pose.transform.position = Vector3.Lerp(shulkerShot.previous, shulkerShot.position, alpha) - Vector3.up * 1.5f * motor.unitsPerBlock;
				float num = (float)(shulkerShot.age - 1) + alpha;
				shulkerShot.pose.transform.rotation = Quaternion.Euler(Mathf.Cos(num * 0.2f) * 180f, Mathf.Sin(num * 0.1f) * 180f, Mathf.Sin(num * 0.15f) * 360f);
			}
		}
	}

	private void ClearShulkerShots()
	{
		foreach (ShulkerShot shulkerShot in shulkerShots)
		{
			if (shulkerShot.health != null)
			{
				combat?.UnregisterSpawnedNpc(shulkerShot.health);
				UnityEngine.Object.Destroy(shulkerShot.health.gameObject);
			}
		}
		shulkerShots.Clear();
	}

	public static bool IsZombieFamily(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:husk";
		case "minecraft:zombified_piglin":
		case "minecraft:drowned":
		case "minecraft:zombie":
		case "minecraft:zombie_villager":
			return true;
		}
	}

	public static bool IsSkeletonFamily(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:stray";
		case "minecraft:parched":
		case "minecraft:bogged":
		case "minecraft:skeleton":
			return true;
		}
	}

	public static bool IsSpider(string id)
	{
		if (!(id == "minecraft:spider"))
		{
			return id == "minecraft:cave_spider";
		}
		return true;
	}

	public static float SimpleMobEyeHeight(Actor a)
	{
		if (a.VillagerSleeping)
		{
			return 0.2f;
		}
		if (IsCamel(a.definition.id))
		{
			if (!a.camelSitting)
			{
				if (!a.IsBaby)
				{
					return 2.275f;
				}
				return 1.38f;
			}
			if (!a.IsBaby)
			{
				return 0.845f;
			}
			return 0.41f;
		}
		if (IsEquine(a.definition.id))
		{
			if (!a.IsBaby)
			{
				if (!(a.definition.id == "minecraft:donkey"))
				{
					return 1.52f;
				}
				return 1.425f;
			}
			return 1.52f * (IsChestedAnimal(a.definition.id) ? 0.5f : 0.7f);
		}
		if (a.definition.id == "minecraft:strider")
		{
			if (!a.IsBaby)
			{
				return 1.445f;
			}
			return 0.4375f;
		}
		if (IsNautilus(a.definition.id))
		{
			return a.Height * 0.5f;
		}
		if (a.definition.id == "minecraft:axolotl")
		{
			if (!a.IsBaby)
			{
				return 0.2751f;
			}
			return 0.13755f;
		}
		if (a.definition.id == "minecraft:dolphin")
		{
			if (!a.IsBaby)
			{
				return 0.3f;
			}
			return 0.195f;
		}
		if (a.definition.id == "minecraft:tadpole")
		{
			return 0.195f;
		}
		if (a.definition.id == "minecraft:frog")
		{
			return 0.425f;
		}
		if (a.definition.id == "minecraft:turtle")
		{
			if (!a.IsBaby)
			{
				return 0.34f;
			}
			return 0.102f;
		}
		if (IsFish(a.definition.id))
		{
			return ((a.definition.id == "minecraft:cod") ? 0.195f : ((a.definition.id == "minecraft:pufferfish") ? 0.455f : 0.26f)) * a.aquaticScale;
		}
		if (IsSquid(a.definition.id))
		{
			if (!a.IsBaby)
			{
				return 0.4f;
			}
			return 0.37f;
		}
		if (IsGuardian(a.definition.id))
		{
			return a.Height * 0.5f;
		}
		if (a.definition.id == "minecraft:wolf")
		{
			if (!a.IsBaby)
			{
				return 0.68f;
			}
			return 11f / 32f;
		}
		if (a.definition.id == "minecraft:cat")
		{
			if (!a.IsBaby)
			{
				return 0.35f;
			}
			return 11f / 32f;
		}
		if (a.definition.id == "minecraft:ocelot")
		{
			if (!a.IsBaby)
			{
				return 0.595f;
			}
			return 11f / 32f;
		}
		if (a.definition.id == "minecraft:rabbit")
		{
			if (!a.IsBaby)
			{
				return 0.59f;
			}
			return 0.39f;
		}
		if (IsHoglin(a.definition.id))
		{
			if (!a.IsBaby)
			{
				return 1.19f;
			}
			return 0.625f;
		}
		switch (a.definition.id)
		{
		case "minecraft:creaking":
			return 2.3f;
		case "minecraft:copper_golem":
			return 0.8125f;
		case "minecraft:sulfur_cube":
			if (!a.IsBaby)
			{
				return 0.35f;
			}
			return 0.175f;
		case "minecraft:slime":
		case "minecraft:magma_cube":
			return 0.325f * (float)a.CubeSize;
		case "minecraft:snow_golem":
			return 1.7f;
		case "minecraft:wither_skeleton":
			return 2.1f;
		case "minecraft:cow":
		case "minecraft:mooshroom":
			if (!a.IsBaby)
			{
				return 1.3f;
			}
			return 0.665f;
		case "minecraft:sheep":
			if (!a.IsBaby)
			{
				return 1.235f;
			}
			return 21f / 32f;
		case "minecraft:chicken":
			if (!a.IsBaby)
			{
				return 0.644f;
			}
			return 9f / 32f;
		case "minecraft:pig":
			if (!a.IsBaby)
			{
				return 0.765f;
			}
			return 13f / 32f;
		case "minecraft:goat":
			if (!a.IsBaby)
			{
				return 1.105f;
			}
			return 19f / 32f;
		case "minecraft:llama":
		case "minecraft:trader_llama":
			if (!a.IsBaby)
			{
				return 1.7765f;
			}
			return 0.88825f;
		case "minecraft:villager":
			if (!a.IsBaby)
			{
				return 1.62f;
			}
			return 0.63f;
		case "minecraft:wandering_trader":
			return 1.62f;
		case "minecraft:ghast":
			return 2.6f;
		case "minecraft:happy_ghast":
			if (!a.IsBaby)
			{
				return 2.6f;
			}
			return 15f / 32f;
		case "minecraft:enderman":
			return 2.55f;
		case "minecraft:piglin":
		case "minecraft:piglin_brute":
		case "minecraft:zombified_piglin":
		case "minecraft:drowned":
		case "minecraft:zombie":
			if (!a.IsBaby)
			{
				return 1.74f;
			}
			return 0.775f;
		case "minecraft:skeleton":
		case "minecraft:parched":
		case "minecraft:bogged":
			return 1.74f;
		case "minecraft:bat":
			return 0.45f;
		case "minecraft:vex":
			return 83f / 160f;
		case "minecraft:phantom":
			return 0.175f * a.aquaticScale;
		case "minecraft:silverfish":
			return 0.13f;
		case "minecraft:witch":
			return 1.62f;
		case "minecraft:husk":
			if (!a.IsBaby)
			{
				return 1.74f;
			}
			return 0.825f;
		case "minecraft:zombie_villager":
			if (!a.IsBaby)
			{
				return 1.74f;
			}
			return 0.67f;
		case "minecraft:spider":
			return 0.65f;
		case "minecraft:cave_spider":
			return 0.45f;
		case "minecraft:stray":
			return 1.74f;
		default:
			if (!(a.definition.id == "minecraft:endermite"))
			{
				return a.Height * 0.85f;
			}
			return 0.13f;
		}
	}

	private void InitializeSimpleMob(Actor a)
	{
		if (IsSpider(a.definition.id))
		{
			a.health.arthropod = true;
		}
		if (a.definition.id == "minecraft:zombie_villager")
		{
			string[] array = new string[15]
			{
				"none", "armorer", "butcher", "cartographer", "cleric", "farmer", "fisherman", "fletcher", "leatherworker", "librarian",
				"mason", "nitwit", "shepherd", "toolsmith", "weaponsmith"
			};
			a.VillagerProfession = array[UnityEngine.Random.Range(0, array.Length)];
		}
		a.witchDrinkTicks = (a.witchAttackTicks = (a.curingTicks = (a.huskConversionTicks = -1)));
	}

	private bool TickSimpleMob(Actor a)
	{
		string id = a.definition.id;
		if (id == "minecraft:zombie_villager" && a.curingTicks >= 0 && (a.curingTicks -= CuringProgress(a)) <= 0)
		{
			ConvertSimpleMob(a, "minecraft:villager", cured: true);
			return true;
		}
		if (id == "minecraft:husk")
		{
			if (EyeInWater(a))
			{
				if (a.huskConversionTicks >= 0)
				{
					if (--a.huskConversionTicks < 0)
					{
						ConvertSimpleMob(a, "minecraft:zombie", cured: false);
						return true;
					}
				}
				else if (++a.huskWetTicks >= 600)
				{
					a.huskConversionTicks = 300;
				}
			}
			else
			{
				a.huskWetTicks = -1;
				a.huskConversionTicks = -1;
			}
		}
		if (a.health.IsMounted)
		{
			return false;
		}
		if (id == "minecraft:witch")
		{
			TickWitch(a);
			return true;
		}
		if (IsSpider(id))
		{
			TickSpider(a);
			return true;
		}
		return false;
	}

	private bool EyeInWater(Actor a)
	{
		float num = SimpleMobEyeHeight(a);
		Vector3 center = a.health.FeetPosition + Vector3.up * num * motor.unitsPerBlock;
		return SampleMobFluid(new Bounds(center, Vector3.one * 0.002f)).kind == "water";
	}

	private bool TryUseSimpleMob(Actor a, int slot)
	{
		if (a.definition.id != "minecraft:zombie_villager")
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2 == null || slot2.IsEmpty || slot2.id != "minecraft:golden_apple")
		{
			return false;
		}
		if (a.health.Amplifier("weakness") >= 0)
		{
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			a.curingTicks = UnityEngine.Random.Range(3600, 6001);
			a.health.ClearEffects("weakness");
			a.health.GiveEffect("strength", a.curingTicks, 0);
			MinecraftAudio.PlayAt("entity.zombie_villager.cure", a.health.FeetPosition, 1f + UnityEngine.Random.value, 0.3f + UnityEngine.Random.value * 0.7f);
			motor.TriggerSwing();
		}
		return true;
	}

	private int CuringProgress(Actor a)
	{
		int num = 1;
		if (UnityEngine.Random.value >= 0.01f)
		{
			return num;
		}
		DVec dVec = motor.ToBlocks(a.health.FeetPosition);
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		int num2 = 0;
		for (int i = (int)dVec.x - 4; i < (int)dVec.x + 4; i++)
		{
			if (num2 >= 14)
			{
				break;
			}
			for (int j = (int)dVec.y - 4; j < (int)dVec.y + 4; j++)
			{
				if (num2 >= 14)
				{
					break;
				}
				for (int k = (int)dVec.z - 4; k < (int)dVec.z + 4; k++)
				{
					if (num2 >= 14)
					{
						break;
					}
					MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(new Vector3Int(i, j, k));
					if (!(minecraftPlacedBlock == null) && (!(minecraftPlacedBlock.blockId != "minecraft:iron_bars") || MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "beds")))
					{
						num2++;
						if (UnityEngine.Random.value < 0.3f)
						{
							num++;
						}
					}
				}
			}
		}
		return num;
	}

	private Actor ConvertSimpleMob(Actor original, string id, bool cured)
	{
		GameObject gameObject = Summon(id, original.health.FeetPosition, initialize: false);
		if (gameObject == null)
		{
			return null;
		}
		Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
		if (actor == null)
		{
			return null;
		}
		SetBaby(actor, original.IsBaby);
		actor.VillagerType = original.VillagerType;
		actor.VillagerProfession = original.VillagerProfession;
		actor.VillagerLevel = original.VillagerLevel;
		CopyVillagerData(original, actor, cured);
		actor.health.transform.rotation = original.health.transform.rotation;
		actor.health.SetCustomName(original.health.CustomName, original.health.CustomNameVisible);
		actor.health.PersistenceRequired = original.health.PersistenceRequired;
		if (cured)
		{
			actor.health.GiveEffect("nausea", 200, 0);
			MinecraftAudio.PlayAt("entity.zombie_villager.converted", actor.health.FeetPosition);
		}
		else if (original.definition.id == "minecraft:husk")
		{
			MinecraftAudio.PlayAt("entity.husk.converted_to_zombie", actor.health.FeetPosition);
		}
		original.lootDropped = true;
		original.health.ExperienceConsumed = true;
		Remove(original.health);
		return actor;
	}

	public void AfterSimpleMobMelee(Actor a, MinecraftNpcHealth victim = null)
	{
		if (a == null)
		{
			return;
		}
		string text = null;
		int num = 0;
		if (a.definition.id == "minecraft:cave_spider")
		{
			text = "poison";
			num = ((stats.difficulty == MinecraftPlayerStats.Difficulty.Hard) ? 300 : ((stats.difficulty == MinecraftPlayerStats.Difficulty.Normal) ? 140 : 0));
		}
		else if (a.definition.id == "minecraft:husk")
		{
			text = "hunger";
			num = 140 * (int)SchoolRegionalDifficulty();
		}
		if (text != null && num > 0)
		{
			if (victim == null)
			{
				GetComponent<MinecraftPlayerEffects>().Give(text, num, 0);
			}
			else if (!victim.IsDead)
			{
				victim.GiveEffect(text, num, 0);
			}
		}
		if (!(victim != null) || !victim.IsDead || !(victim.EntityId == "minecraft:villager") || !IsZombieFamily(a.definition.id) || (stats.difficulty != MinecraftPlayerStats.Difficulty.Hard && (stats.difficulty != MinecraftPlayerStats.Difficulty.Normal || UnityEngine.Random.Range(0, 2) == 0)))
		{
			return;
		}
		Actor actor = FindActor(victim);
		if (actor != null)
		{
			Actor actor2 = ConvertSimpleMob(actor, "minecraft:zombie_villager", cured: false);
			if (actor2 != null)
			{
				MinecraftAudio.PlayAt("entity.zombie.infect", actor2.health.FeetPosition);
			}
		}
	}

	private float SchoolRegionalDifficulty()
	{
		int difficulty = (int)stats.difficulty;
		if (difficulty == 0)
		{
			return 0f;
		}
		float num = ((motor.Simulation != null) ? motor.Simulation.ticks : 0);
		float num2 = Mathf.Clamp01((num - 72000f) / 1440000f) * 0.25f;
		float num3 = Mathf.Clamp01(num / 3600000f) * ((difficulty == 3) ? 1f : 0.75f);
		if (difficulty == 1)
		{
			num3 *= 0.5f;
		}
		return (float)difficulty * (0.75f + num2 + num3);
	}

	public float FilterSimpleMobDamage(MinecraftNpcHealth victim, float amount, string type, MinecraftNpcHealth attacker)
	{
		if (victim == null || victim.EntityId != "minecraft:witch")
		{
			return amount;
		}
		if (attacker == victim)
		{
			return 0f;
		}
		type = MinecraftItemRegistry.NormalizeId(type ?? "generic");
		switch (type)
		{
		default:
			return amount;
		case "minecraft:magic":
		case "minecraft:indirect_magic":
		case "minecraft:sonic_boom":
		case "minecraft:thorns":
			return amount * 0.15f;
		}
	}

	private bool DropSimpleMobLoot(Actor a)
	{
		string id = a.definition.id;
		bool recentlyHitByPlayer = a.health.RecentlyHitByPlayer;
		int looting = ((recentlyHitByPlayer && inventory.Held != null) ? inventory.Held.GetEnchantment("looting") : 0);
		Func<int> func = () => Mathf.FloorToInt(UnityEngine.Random.value * (float)looting + 0.5f);
		switch (id)
		{
		case "minecraft:witch":
		{
			string[] array = new string[7] { "glowstone_dust", "sugar", "spider_eye", "glass_bottle", "gunpowder", "stick", "stick" };
			for (int num = UnityEngine.Random.Range(1, 4); num > 0; num--)
			{
				Drop(a, array[UnityEngine.Random.Range(0, array.Length)], UnityEngine.Random.Range(0, 3) + func());
			}
			Drop(a, "redstone", UnityEngine.Random.Range(4, 9) + func());
			if (recentlyHitByPlayer && a.WitchDrinking && UnityEngine.Random.value < 0.085f + (float)looting * 0.01f)
			{
				MinecraftItemStack minecraftItemStack2 = new MinecraftItemStack("minecraft:potion");
				minecraftItemStack2.components["minecraft:potion_contents"] = "{potion:\"minecraft:" + a.WitchPotion + "\"}";
				MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack2, a.health.FeetPosition + Vector3.up * motor.unitsPerBlock * 0.5f);
			}
			return true;
		}
		case "minecraft:husk":
		case "minecraft:zombie_villager":
			Drop(a, "rotten_flesh", UnityEngine.Random.Range(0, 3) + func());
			if (recentlyHitByPlayer && UnityEngine.Random.value < 0.025f + 0.01f * (float)looting)
			{
				object id2;
				switch (UnityEngine.Random.Range(0, 3))
				{
				default:
					if (!a.health.IsBurning)
					{
						MinecraftItemStack held = inventory.Held;
						if (held == null || held.GetEnchantment("fire_aspect") <= 0)
						{
							id2 = "potato";
							break;
						}
					}
					id2 = "baked_potato";
					break;
				case 1:
					id2 = "carrot";
					break;
				case 0:
					id2 = "iron_ingot";
					break;
				}
				Drop(a, (string)id2, 1);
			}
			return true;
		default:
			if (IsSpider(id))
			{
				Drop(a, "string", UnityEngine.Random.Range(0, 3) + func());
				if (recentlyHitByPlayer)
				{
					Drop(a, "spider_eye", UnityEngine.Random.Range(-1, 2) + func());
				}
				return true;
			}
			if (id == "minecraft:stray")
			{
				Drop(a, "bone", UnityEngine.Random.Range(0, 3) + func());
				Drop(a, "arrow", UnityEngine.Random.Range(0, 3) + func());
				if (recentlyHitByPlayer && Mathf.Min(1, UnityEngine.Random.Range(0, 2) + func()) > 0)
				{
					MinecraftItemStack minecraftItemStack = new MinecraftItemStack("minecraft:tipped_arrow");
					minecraftItemStack.components["minecraft:potion_contents"] = "{potion:\"minecraft:slowness\"}";
					MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, a.health.FeetPosition + Vector3.up * motor.unitsPerBlock * 0.5f);
				}
				return true;
			}
			return false;
		}
	}

	private void TickWitch(Actor a)
	{
		Vector3 feetPosition = a.health.FeetPosition;
		float unitsPerBlock = motor.unitsPerBlock;
		SelectSimpleTarget(a, 16f, spider: false);
		bool flag = a.HasPlayerTarget || a.mobTarget != null;
		Vector3 vector = (a.HasPlayerTarget ? base.transform.position : ((a.mobTarget != null) ? a.mobTarget.health.FeetPosition : feetPosition));
		float num = Vector3.Distance(feetPosition, vector) / unitsPerBlock;
		if (a.WitchDrinking)
		{
			if (a.witchDrinkTicks-- <= 0)
			{
				MinecraftItemUse.Potion potion = MinecraftItemUse.FindPotion("minecraft:" + a.witchPotion);
				if (potion != null)
				{
					MinecraftItemUse.PotionEffect[] effects = potion.effects;
					foreach (MinecraftItemUse.PotionEffect potionEffect in effects)
					{
						a.health.GiveEffect(potionEffect.id, potionEffect.duration, potionEffect.amplifier);
					}
				}
				a.witchPotion = null;
				MinecraftSculk.Emit(8, feetPosition, player: false, sneaking: false, a.health);
			}
			goto IL_025e;
		}
		string text = null;
		if (UnityEngine.Random.value < 0.15f && EyeInWater(a) && a.health.Amplifier("water_breathing") < 0)
		{
			text = "water_breathing";
			goto IL_021e;
		}
		if (UnityEngine.Random.value < 0.15f)
		{
			if (a.health.IsBurning)
			{
				goto IL_01a2;
			}
			if (a.health.LastDamageAge <= 40)
			{
				MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(a.health.LastDamageType ?? "generic");
				if (definition != null && definition.Has("is_fire"))
				{
					goto IL_01a2;
				}
			}
		}
		goto IL_01be;
		IL_01be:
		if (UnityEngine.Random.value < 0.05f && a.health.Health < a.health.MaxHealth)
		{
			text = "healing";
		}
		else if (UnityEngine.Random.value < 0.5f && flag && num > 11f && a.health.Amplifier("speed") < 0)
		{
			text = "swiftness";
		}
		goto IL_021e;
		IL_01a2:
		if (a.health.Amplifier("fire_resistance") >= 0)
		{
			goto IL_01be;
		}
		text = "fire_resistance";
		goto IL_021e;
		IL_025e:
		float speed = 1f;
		bool lookAtPlayer = false;
		Vector3 vector2;
		if (flag)
		{
			SetGoal(a, a.WitchDrinking ? "drink_potion" : "throw_potion");
			bool flag2 = Visible(a, vector + Vector3.up * (a.HasPlayerTarget ? motor.EyeHeight : SimpleMobEyeHeight(a.mobTarget)) * unitsPerBlock);
			a.witchSeeTicks = (flag2 ? (a.witchSeeTicks + 1) : 0);
			vector2 = ((num <= 10f && a.witchSeeTicks >= 5) ? Vector3.zero : Direction(a, vector));
			if (--a.witchAttackTicks == 0)
			{
				if (flag2)
				{
					if (!a.WitchDrinking)
					{
						ThrowWitchPotion(a, vector, num);
					}
					a.witchAttackTicks = 60;
				}
			}
			else if (a.witchAttackTicks < 0)
			{
				a.witchAttackTicks = 60;
			}
		}
		else
		{
			a.witchAttackTicks = -1;
			a.witchSeeTicks = 0;
			vector2 = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(feetPosition, base.transform.position) / unitsPerBlock, out speed, out lookAtPlayer);
		}
		float num2 = Mathf.Max(0f, a.definition.speed - (a.WitchDrinking ? 0.25f : 0f));
		num2 *= Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1));
		Move(a, vector2, num2 * speed);
		FaceSimpleMob(a, flag ? (vector - feetPosition) : vector2);
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
		if (UnityEngine.Random.value < 0.00075f)
		{
			for (int num3 = UnityEngine.Random.Range(10, 45); num3 > 0; num3--)
			{
				Vector3 vector3 = new Vector3(SimpleGaussian(), SimpleGaussian(), SimpleGaussian()) * 0.13f * unitsPerBlock;
				float num4 = UnityEngine.Random.value * 0.5f + 0.35f;
				MinecraftVisualEffects.SourceParticle("witch", a.health.FeetPosition + Vector3.up * (a.Height + 0.5f) * unitsPerBlock + vector3, Vector3.zero, 0, new Color(num4, 0f, num4));
			}
		}
		return;
		IL_021e:
		if (text != null)
		{
			a.witchPotion = text;
			a.witchDrinkTicks = 32;
			MinecraftAudio.PlayAt("entity.witch.drink", feetPosition, 1f, 0.8f + UnityEngine.Random.value * 0.4f);
		}
		goto IL_025e;
	}

	private void ThrowWitchPotion(Actor a, Vector3 target, float distance)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = (a.HasPlayerTarget ? motor.ToWorld(motor.Simulation.lastMovement) : ((a.mobTarget != null) ? (new Vector3(a.mobTarget.vx, a.mobTarget.vertical, a.mobTarget.vz) * unitsPerBlock) : Vector3.zero));
		float num = (a.HasPlayerTarget ? motor.EyeHeight : SimpleMobEyeHeight(a.mobTarget));
		Vector3 origin = a.health.FeetPosition + Vector3.up * (SimpleMobEyeHeight(a) - 0.1f) * unitsPerBlock;
		Vector3 vector2 = target + new Vector3(vector.x, 0f, vector.z) + Vector3.up * (num - 1.1f) * unitsPerBlock - a.health.FeetPosition;
		float magnitude = new Vector2(vector2.x, vector2.z).magnitude;
		distance = magnitude / unitsPerBlock;
		vector2.y += magnitude * 0.2f;
		MinecraftPlayerEffects effects = GetComponent<MinecraftPlayerEffects>();
		MinecraftNpcHealth victim = a.mobTarget?.health;
		Func<string, bool> func = (string id) => (!a.HasPlayerTarget) ? (victim != null && victim.Amplifier(id) >= 0) : effects.Has(id);
		float num2 = (a.HasPlayerTarget ? stats.health : ((victim != null) ? victim.Health : 0f));
		string text = "harming";
		if (distance >= 8f && !func("slowness"))
		{
			text = "slowness";
		}
		else if (num2 >= 8f && !func("poison"))
		{
			text = "poison";
		}
		else if (distance <= 3f && !func("weakness") && UnityEngine.Random.value < 0.25f)
		{
			text = "weakness";
		}
		MinecraftItemStack minecraftItemStack = new MinecraftItemStack("minecraft:splash_potion");
		minecraftItemStack.components["minecraft:potion_contents"] = "{potion:\"minecraft:" + text + "\"}";
		combat.LaunchMobPotion(a.health, minecraftItemStack, new Ray(origin, vector2.normalized), (magnitude / unitsPerBlock <= 2f) ? 0.45f : 0.75f, 8f);
		MinecraftAudio.PlayAt("entity.witch.throw", a.health.FeetPosition, 1f, 0.8f + UnityEngine.Random.value * 0.4f);
	}

	private void SelectSimpleTarget(Actor a, float range, bool spider)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		bool flag = a.age == 1 || a.age % 2 == 0;
		float num = Vector3.Distance(base.transform.position, a.health.FeetPosition) / unitsPerBlock;
		int num2;
		int num3;
		if (!manager.isCreative && !manager.isSpectator && !stats.IsDead)
		{
			num2 = ((num <= range) ? 1 : 0);
			if (num2 != 0)
			{
				num3 = (Visible(a, base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock) ? 1 : 0);
				goto IL_00ab;
			}
		}
		else
		{
			num2 = 0;
		}
		num3 = 0;
		goto IL_00ab;
		IL_00ab:
		bool flag2 = (byte)num3 != 0;
		if (num2 == 0)
		{
			a.HasPlayerTarget = false;
			a.unseenTicks = 0;
		}
		else if (flag)
		{
			if (a.HasPlayerTarget)
			{
				if (flag2)
				{
					a.unseenTicks = 0;
				}
				else if (++a.unseenTicks > 30)
				{
					a.HasPlayerTarget = false;
				}
			}
			else if ((!spider || SpiderBrightness(a) < 0.5f) && UnityEngine.Random.Range(0, 5) == 0 && flag2)
			{
				a.HasPlayerTarget = true;
				a.unseenTicks = 0;
				a.pathAge = 0;
			}
		}
		UpdateVillagerTarget(a, flag);
	}

	private void TickSpider(Actor a)
	{
		SelectSimpleTarget(a, 16f, spider: true);
		Vector3 feetPosition = a.health.FeetPosition;
		bool flag = a.HasPlayerTarget || a.mobTarget != null;
		Vector3 vector = (a.HasPlayerTarget ? base.transform.position : ((a.mobTarget != null) ? a.mobTarget.health.FeetPosition : feetPosition));
		if (flag && SpiderBrightness(a) >= 0.5f && UnityEngine.Random.Range(0, 100) == 0)
		{
			a.HasPlayerTarget = false;
			a.mobTarget = null;
			a.mobRetaliating = false;
			flag = false;
		}
		Vector3 vector2 = Vector3.zero;
		float speed = 0.8f;
		if (a.spiderLeaping && !a.grounded)
		{
			SetGoal(a, "leap");
		}
		else
		{
			a.spiderLeaping = false;
			if (flag)
			{
				float num = (vector - feetPosition).sqrMagnitude / (motor.unitsPerBlock * motor.unitsPerBlock);
				if (a.grounded && num >= 4f && num <= 16f && UnityEngine.Random.Range(0, 3) == 0)
				{
					Vector3 vector3 = vector - feetPosition;
					vector3.y = 0f;
					if (vector3.sqrMagnitude > 1E-07f)
					{
						vector3 = vector3.normalized * 0.4f + new Vector3(a.vx, 0f, a.vz) * 0.2f;
						a.vx = vector3.x;
						a.vz = vector3.z;
					}
					a.vertical = 0.4f;
					a.spiderLeaping = true;
					SetGoal(a, "leap");
				}
				else
				{
					speed = 1f;
					if (a.HasPlayerTarget)
					{
						SetGoal(a, "attack");
						vector2 = Direction(a, vector);
						if (a.attackCooldown == 0 && WithinMeleeRange(a) && Visible(a, vector + Vector3.up * motor.EyeHeight * motor.unitsPerBlock))
						{
							if (combat.ReceiveNpcAttack(a.health, Mathf.Max(0f, a.definition.damage + (float)(3 * (a.health.Amplifier("strength") + 1)) - (float)(4 * (a.health.Amplifier("weakness") + 1)))))
							{
								AfterSimpleMobMelee(a);
							}
							a.attackCooldown = 20;
						}
					}
					else
					{
						vector2 = AttackMobTarget(a, out var _);
					}
				}
			}
			else
			{
				vector2 = PassiveGoals(a, a.age % 2 == 0, Vector3.Distance(feetPosition, base.transform.position) / motor.unitsPerBlock, out speed, out var _);
				speed = 0.8f;
			}
		}
		float speed2 = a.definition.speed * speed * Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1));
		Vector3 vector4 = Move(a, vector2, speed2);
		FaceSimpleMob(a, flag ? (vector - feetPosition) : vector2);
		if (a.grounded || a.spiderClimbing)
		{
			a.stepDistance += vector4.magnitude / motor.unitsPerBlock * 0.6f;
			if (a.stepDistance >= 1f)
			{
				a.stepDistance %= 1f;
				MinecraftAudio.PlayAt("entity.spider.step", a.health.FeetPosition, 0.15f);
				MinecraftSculk.Emit(1, a.health.FeetPosition, player: false, sneaking: false, a.health);
			}
		}
		if (a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
	}

	private float SpiderBrightness(Actor a)
	{
		if (a.age - a.spiderBrightnessTick < 20 && a.spiderBrightnessTick >= 0)
		{
			return a.spiderBrightness;
		}
		a.spiderBrightnessTick = a.age;
		Color ambientLight = RenderSettings.ambientLight;
		a.spiderBrightness = Mathf.Clamp01(Mathf.Max(ambientLight.r, Mathf.Max(ambientLight.g, ambientLight.b)) * RenderSettings.ambientIntensity);
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		foreach (MinecraftPlacedBlock placedBlock in component.PlacedBlocks)
		{
			if (!(placedBlock == null) && placedBlock.blockId.EndsWith("torch", StringComparison.Ordinal))
			{
				int num = Mathf.Abs(placedBlock.cell.x - vector3Int.x) + Mathf.Abs(placedBlock.cell.y - vector3Int.y) + Mathf.Abs(placedBlock.cell.z - vector3Int.z);
				int num2 = MinecraftTorchVisual.LightLevel(placedBlock.blockId, placedBlock.state) - num;
				if (num2 > 0)
				{
					a.spiderBrightness = Mathf.Max(a.spiderBrightness, (float)num2 / 15f);
				}
			}
		}
		return a.spiderBrightness;
	}

	private void FaceSimpleMob(Actor a, Vector3 direction)
	{
		direction.y = 0f;
		if ((double)direction.sqrMagnitude > 1E-08)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(direction), 90f);
		}
		a.body.rotation = Quaternion.identity;
		a.headYaw = 0f;
	}

	private static float SimpleGaussian()
	{
		return Mathf.Sqrt(-2f * Mathf.Log(Mathf.Max(1E-07f, UnityEngine.Random.value))) * Mathf.Cos(MathF.PI * 2f * UnityEngine.Random.value);
	}

	private void BeforeSimpleMobMove(Actor a)
	{
		if (IsSpider(a.definition.id) && a.spiderClimbing)
		{
			a.vx = Mathf.Clamp(a.vx, -0.15f, 0.15f);
			a.vz = Mathf.Clamp(a.vz, -0.15f, 0.15f);
			a.vertical = Mathf.Max(a.vertical, -0.15f);
			a.fallDistance = 0f;
		}
	}

	private void AfterSimpleMobMove(Actor a, bool horizontalCollision)
	{
		if (IsSpider(a.definition.id))
		{
			if (horizontalCollision && a.spiderClimbing)
			{
				a.vertical = 0.2f;
				a.fallDistance = 0f;
			}
			a.spiderClimbing = horizontalCollision;
		}
	}

	public MinecraftSmallFireball SpawnSmallFireball(Vector3 feet, Vector3 direction, MinecraftNpcHealth owner = null)
	{
		Resolve();
		if (!active || !manager.isMinecraftMode)
		{
			throw new MinecraftCommandException("Small fireballs are available only in Minecraft mode");
		}
		GameObject obj = new GameObject("Minecraft small fireball");
		obj.transform.SetParent(root.transform, worldPositionStays: false);
		MinecraftSmallFireball minecraftSmallFireball = obj.AddComponent<MinecraftSmallFireball>();
		minecraftSmallFireball.Initialize(manager, feet, direction, owner);
		smallFireballs.Add(minecraftSmallFireball);
		MinecraftSculk.Emit(3, feet, player: false, sneaking: false, owner, projectile: true);
		return minecraftSmallFireball;
	}

	private void TickSmallFireballs()
	{
		for (int num = smallFireballs.Count - 1; num >= 0; num--)
		{
			MinecraftSmallFireball minecraftSmallFireball = smallFireballs[num];
			if (minecraftSmallFireball == null || minecraftSmallFireball.Discarded)
			{
				smallFireballs.RemoveAt(num);
			}
			else
			{
				minecraftSmallFireball.SimulateTick();
			}
		}
	}

	private void RenderSmallFireballs()
	{
		foreach (MinecraftSmallFireball smallFireball in smallFireballs)
		{
			if (smallFireball != null && !smallFireball.Discarded)
			{
				smallFireball.Render(motor.RenderAlpha);
			}
		}
	}

	private void ClearSmallFireballs()
	{
		foreach (MinecraftSmallFireball smallFireball in smallFireballs)
		{
			if (smallFireball != null)
			{
				smallFireball.Discard();
			}
		}
		smallFireballs.Clear();
	}

	private static bool SnifferDirt(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:muddy_mangrove_roots";
		case "minecraft:dirt":
		case "minecraft:grass_block":
		case "minecraft:podzol":
		case "minecraft:coarse_dirt":
		case "minecraft:rooted_dirt":
		case "minecraft:moss_block":
		case "minecraft:pale_moss_block":
		case "minecraft:mud":
			return true;
		}
	}

	private Vector3 SnifferHead(Actor a)
	{
		return a.health.FeetPosition + a.health.transform.forward * (2.25f * motor.unitsPerBlock);
	}

	private void SnifferState(Actor a, string state, int duration = 0)
	{
		if (!(a.snifferState == state))
		{
			a.snifferState = state;
			a.snifferStateStart = a.age;
			a.snifferStateEnd = a.age + duration;
			a.Goal = state;
			string text = state switch
			{
				"feeling_happy" => "happy", 
				"rising" => "digging_stop", 
				"digging" => "digging", 
				"sniffing" => "sniffing", 
				"scenting" => "scenting", 
				_ => null, 
			};
			if (text != null)
			{
				MinecraftAudio.PlayAt("entity.sniffer." + text, a.health.FeetPosition, 1f, a.IsBaby ? 1.3f : 1f);
			}
			BoxCollider component = a.body.GetComponent<BoxCollider>();
			float num = (a.IsBaby ? 0.875f : 1.75f) - ((state == "digging") ? 0.4f : 0f);
			component.size = new Vector3(component.size.x, num * motor.unitsPerBlock, component.size.z);
			component.center = Vector3.up * num * motor.unitsPerBlock / 2f;
			a.health.RefreshBodyDimensions();
			a.motionReady = false;
		}
	}

	private bool SnifferDiggable(Actor a, Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(cell);
		if (minecraftPlacedBlock != null && SnifferDirt(minecraftPlacedBlock.blockId))
		{
			return !a.snifferExplored.Contains(cell);
		}
		return false;
	}

	private bool FindSnifferDig(Actor a)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		int num = 0;
		bool result = false;
		foreach (MinecraftPlacedBlock placedBlock in component.PlacedBlocks)
		{
			if (SnifferDirt(placedBlock.blockId) && !a.snifferExplored.Contains(placedBlock.cell) && !(component.BlockAt(placedBlock.cell + Vector3Int.up) != null))
			{
				Vector3 vector = MinecraftBlockWorld.CellOrigin(placedBlock.cell) + new Vector3(0.5f, 1f, 0.5f) * unitsPerBlock;
				Vector3 vector2 = (vector - feetPosition) / unitsPerBlock;
				if (!(Mathf.Abs(vector2.y) > 3f) && !(vector2.x * vector2.x + vector2.z * vector2.z > 324f) && Visible(a, vector + Vector3.up * 0.2f * unitsPerBlock) && UnityEngine.Random.Range(0, ++num) == 0)
				{
					a.snifferDig = placedBlock.cell;
					result = true;
				}
			}
		}
		return result;
	}

	private bool TickSniffer(Actor a)
	{
		if (a.definition.id != "minecraft:sniffer")
		{
			return false;
		}
		if (a.snifferCooldown > 0)
		{
			a.snifferCooldown--;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		bool flag = HoldsFood(a) && (base.transform.position - feetPosition).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock;
		bool flag2 = a.health.IsBurning || a.health.LastDamageAge <= 40 || a.FluidKind != null || a.health.IsMounted || MinecraftLeads.IsLeashed(a.health) || flag || a.animalLoveTicks > 0;
		if (flag2 && a.snifferState != "idling")
		{
			SnifferState(a, "idling");
		}
		if (a.snifferState == "digging")
		{
			int num = a.age - a.snifferStateStart;
			Vector3 vector = SnifferHead(a) + Vector3.up * 0.2f * unitsPerBlock;
			Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(vector) + Vector3Int.down;
			if (!SnifferDiggable(a, vector3Int))
			{
				SnifferState(a, "idling");
				return true;
			}
			if (num == 120)
			{
				if (MinecraftCommandRules.GetBool("mob_drops"))
				{
					MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack((UnityEngine.Random.Range(0, 2) == 0) ? "torchflower_seeds" : "pitcher_pod"), vector);
				}
				MinecraftAudio.PlayAt("entity.sniffer.drop_seed", vector);
			}
			if (num > 34 && num < 120)
			{
				GetComponent<MinecraftTerrainParticles>()?.EmitWardenDigging(vector);
				if (num % 10 == 0)
				{
					MinecraftAudio.PlayBlock(GetComponent<MinecraftBlockWorld>().BlockAt(vector3Int).blockId, "hit", vector);
				}
			}
			if (num % 10 == 0)
			{
				MinecraftSculk.Emit(6, vector, player: false, sneaking: false, a.health);
			}
			CompanionMove(a, Vector3.zero, 0f, look: false);
			if (a.age >= a.snifferStateEnd)
			{
				a.snifferCooldown = 9600;
				a.snifferDig = vector3Int;
				SnifferState(a, "rising", 40);
			}
			return true;
		}
		if (a.snifferState == "rising")
		{
			CompanionMove(a, Vector3.zero, 0f, look: false);
			if (a.age >= a.snifferStateEnd)
			{
				a.snifferExplored.Insert(0, a.snifferDig);
				if (a.snifferExplored.Count > 21)
				{
					a.snifferExplored.RemoveAt(21);
				}
				SnifferState(a, "feeling_happy", UnityEngine.Random.Range(40, 101));
			}
			return true;
		}
		if (a.snifferState == "sniffing" || a.snifferState == "scenting" || a.snifferState == "feeling_happy")
		{
			CompanionMove(a, Vector3.zero, 0f, look: false);
			if (a.age >= a.snifferStateEnd)
			{
				bool flag3 = a.snifferState == "sniffing" && FindSnifferDig(a);
				SnifferState(a, flag3 ? "searching" : "idling", 600);
			}
			return true;
		}
		if (a.snifferState == "searching")
		{
			if (a.age > a.snifferStateEnd || !SnifferDiggable(a, a.snifferDig))
			{
				SnifferState(a, "idling");
				return true;
			}
			Vector3 destination = MinecraftBlockWorld.CellOrigin(a.snifferDig) + new Vector3(0.5f, 1f, 0.5f) * unitsPerBlock;
			if (a.age % 20 == 0)
			{
				MinecraftAudio.PlayAt("entity.sniffer.searching", feetPosition);
			}
			Vector3Int cell = MinecraftBlockWorld.WorldCell(SnifferHead(a) + Vector3.up * 0.2f * unitsPerBlock) + Vector3Int.down;
			if (a.grounded && SnifferDiggable(a, cell))
			{
				SnifferState(a, "digging", UnityEngine.Random.Range(160, 181));
				CompanionMove(a, Vector3.zero, 0f, look: false);
			}
			else
			{
				CompanionMove(a, Direction(a, destination), 1.25f, look: false);
			}
			return true;
		}
		if (!flag2 && a.grounded && --a.snifferChoice <= 0)
		{
			a.snifferChoice = UnityEngine.Random.Range(40, 101);
			switch (UnityEngine.Random.Range(0, 9))
			{
			case 0:
				SnifferState(a, "scenting", UnityEngine.Random.Range(40, 81));
				break;
			case 1:
				if (!a.IsBaby && a.snifferCooldown <= 0)
				{
					SnifferState(a, "sniffing", UnityEngine.Random.Range(40, 81));
				}
				break;
			}
		}
		float speed;
		bool lookAtPlayer;
		Vector3 desired = PassiveGoals(a, (a.age & 1) == 0, (base.transform.position - feetPosition).magnitude / unitsPerBlock, out speed, out lookAtPlayer);
		CompanionMove(a, desired, flag ? 1.25f : speed, lookAtPlayer);
		if (a.age % 120 == 0 && UnityEngine.Random.Range(0, 3) == 0)
		{
			MinecraftAudio.PlayAt("entity.sniffer.idle", feetPosition);
		}
		return true;
	}

	private bool TrySnifferBreeding(Actor a, Actor partner)
	{
		if (a.definition.id != "minecraft:sniffer")
		{
			return false;
		}
		MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack("sniffer_egg"), a.health.FeetPosition);
		SetAge(a, 6000);
		SetAge(partner, 6000);
		a.animalLoveTicks = (partner.animalLoveTicks = 0);
		a.animalPartner = (partner.animalPartner = null);
		AnimalHearts(a, 7);
		MinecraftAudio.PlayAt("entity.sniffer.egg_plop", a.health.FeetPosition, 1f, (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f + 0.5f);
		if (MinecraftCommandRules.GetBool("mob_drops"))
		{
			combat.SpawnExperience(a.health.FeetPosition, UnityEngine.Random.Range(1, 8));
		}
		return true;
	}

	private void TrackSnifferEggs()
	{
		if (snifferEggListener)
		{
			return;
		}
		snifferEggListener = true;
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		component.Changed += SnifferEggChanged;
		foreach (MinecraftPlacedBlock placedBlock in component.PlacedBlocks)
		{
			SnifferEggChanged(placedBlock.cell);
		}
	}

	private int SnifferHatchDelay(MinecraftPlacedBlock egg)
	{
		return ((GetComponent<MinecraftBlockWorld>().BlockAt(egg.cell + Vector3Int.down)?.blockId == "minecraft:moss_block") ? 4000 : 8000) + UnityEngine.Random.Range(0, 300);
	}

	private void SnifferEggChanged(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(cell);
		if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:sniffer_egg" && !snifferEggTicks.ContainsKey(minecraftPlacedBlock))
		{
			snifferEggTicks[minecraftPlacedBlock] = SnifferHatchDelay(minecraftPlacedBlock);
		}
	}

	private void TickSnifferEggs()
	{
		if (snifferEggTicks.Count == 0)
		{
			return;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		snifferEggScratch.Clear();
		snifferEggScratch.AddRange(snifferEggTicks.Keys);
		foreach (MinecraftPlacedBlock item in snifferEggScratch)
		{
			if (item == null || component.BlockAt(item.cell) != item)
			{
				snifferEggTicks.Remove(item);
			}
			else if (--snifferEggTicks[item] <= 0)
			{
				int.TryParse(MinecraftBlockConnections.Value(item.state, "hatch"), out var result);
				if (result < 2)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>(item.state);
					dictionary["hatch"] = (result + 1).ToString();
					component.UpdatePlacedState(item, dictionary);
					snifferEggTicks[item] = SnifferHatchDelay(item);
					MinecraftAudio.PlayAt("block.sniffer_egg.crack", item.transform.position, 0.7f, 0.9f + UnityEngine.Random.value * 0.2f);
				}
				else if (actors.Count < 256)
				{
					Vector3 vector = MinecraftBlockWorld.CellOrigin(item.cell) + Vector3.one * 0.5f * motor.unitsPerBlock;
					component.RemoveForPriming(item, dropContents: false);
					snifferEggTicks.Remove(item);
					Actor actor = FindActor(Summon("sniffer", vector, initialize: false).GetComponent<MinecraftNpcHealth>());
					SetBaby(actor, baby: true);
					actor.health.transform.rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(-180f, 180f), 0f);
					MinecraftAudio.PlayAt("block.sniffer_egg.hatch", vector, 0.7f, 0.9f + UnityEngine.Random.value * 0.2f);
				}
			}
		}
	}

	private void TickStrider(Actor a)
	{
		Vector3 feetPosition = a.health.FeetPosition;
		MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
		MinecraftFluids component = GetComponent<MinecraftFluids>();
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		a.striderCold = mobFluid.kind != "lava" && (component == null || (component.At(vector3Int).kind != "minecraft:lava" && component.At(vector3Int + Vector3Int.down).kind != "minecraft:lava"));
		if (mobFluid.kind == "water")
		{
			a.health.DamageByType(1f, null, "minecraft:drown", playerSource: false);
		}
		float num = a.mountSpeed * (a.striderCold ? 0.66f : 1f);
		Vector3 desired = Vector3.zero;
		if (AnimalPlayerControls(a) && (inventory.Held.id == "minecraft:warped_fungus_on_a_stick" || inventory.Offhand.id == "minecraft:warped_fungus_on_a_stick"))
		{
			SetGoal(a, "ridden");
			a.health.transform.rotation = Quaternion.Euler(0f, animalRiderInput.yaw, 0f);
			if (a.striderBoostDuration > 0 && a.striderBoostTicks++ > a.striderBoostDuration)
			{
				a.striderBoostTicks = (a.striderBoostDuration = 0);
			}
			float num2 = ((a.striderBoostDuration > 0) ? (1f + 1.15f * Mathf.Sin((float)a.striderBoostTicks / (float)a.striderBoostDuration * MathF.PI)) : 1f);
			desired = a.health.transform.forward;
			Move(a, desired, num * (a.striderCold ? 0.35f : 0.55f) * num2, strafing: true);
		}
		else
		{
			float num3 = 1f;
			if (a.health.LastDamageAge < 40)
			{
				SetGoal(a, "panic");
				desired = MountWander(a, 5, panic: true);
				num3 = 1.65f;
				a.panicking = true;
			}
			else if (AnimalBreedGoal(a, out desired))
			{
				a.panicking = false;
			}
			else
			{
				a.panicking = false;
				float num4 = Vector3.Distance(a.health.FeetPosition, base.transform.position) / motor.unitsPerBlock;
				a.tempting = num4 < 10f && (MountTemptFood(a.definition.id, inventory.Held.id) || MountTemptFood(a.definition.id, inventory.Offhand.id));
				if (a.tempting)
				{
					SetGoal(a, "tempt");
					desired = ((num4 < 2.5f) ? Vector3.zero : Direction(a, base.transform.position));
					num3 = 1.4f;
				}
				else if (!a.IsBaby || !FollowParent(a, out desired))
				{
					if (a.age % 20 == 0 && mobFluid.kind != "lava")
					{
						Vector3? vector = null;
						float num5 = 64f * motor.unitsPerBlock * motor.unitsPerBlock;
						foreach (MinecraftPlacedBlock placedBlock in GetComponent<MinecraftBlockWorld>().PlacedBlocks)
						{
							if (!(placedBlock == null) && !(placedBlock.blockId != "minecraft:lava"))
							{
								Vector3 vector2 = MinecraftBlockWorld.CellOrigin(placedBlock.cell) + Vector3.one * 0.5f * motor.unitsPerBlock;
								Vector3 vector3 = vector2 - a.health.FeetPosition;
								if (!(Mathf.Abs(vector3.y) > 2f * motor.unitsPerBlock) && !(vector3.sqrMagnitude >= num5) && !(component.At(placedBlock.cell + Vector3Int.up).kind == "minecraft:lava"))
								{
									vector = vector2;
									num5 = vector3.sqrMagnitude;
								}
							}
						}
						if (vector.HasValue)
						{
							a.wander = vector.Value;
							a.pathAge = 0;
						}
					}
					desired = MountWander(a, 6);
				}
			}
			Move(a, desired, num * num3);
			if (desired.sqrMagnitude > 0.001f)
			{
				a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(desired), 30f);
			}
		}
		if (mobFluid.kind == "lava")
		{
			a.fallDistance = 0f;
			vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
			if (a.health.FeetPosition.y / motor.unitsPerBlock >= (float)vector3Int.y + 0.5f - 0.001f && component.At(vector3Int + Vector3Int.up).kind != "minecraft:lava")
			{
				a.grounded = true;
			}
			else
			{
				a.vx *= 0.5f;
				a.vz *= 0.5f;
				a.vertical = a.vertical * 0.5f + 0.05f;
			}
		}
		RideableStep(a, a.health.FeetPosition - feetPosition);
		a.body.rotation = Quaternion.identity;
		if (a.tempting && UnityEngine.Random.Range(0, 140) == 0)
		{
			Sound(a, "happy");
		}
		else if (a.panicking && UnityEngine.Random.Range(0, 60) == 0)
		{
			Sound(a, "retreat");
		}
		else if (!a.panicking && !a.tempting && UnityEngine.Random.Range(0, 1000) < a.mountAmbientTicks++)
		{
			a.mountAmbientTicks = -120;
			Sound(a, "ambient");
		}
	}

	private void AddStriderLiquidShapes(Actor a, DBox box, DVec delta)
	{
		if (a.definition.id != "minecraft:strider")
		{
			return;
		}
		MinecraftFluids component = GetComponent<MinecraftFluids>();
		if (component == null)
		{
			return;
		}
		DBox dBox = box.Expand(delta);
		int num = (int)Math.Floor(box.min.y - 0.001);
		for (int i = (int)Math.Floor(dBox.min.x); (double)i < Math.Ceiling(dBox.max.x); i++)
		{
			for (int j = (int)Math.Floor(dBox.min.z); (double)j < Math.Ceiling(dBox.max.z); j++)
			{
				Vector3Int vector3Int = new Vector3Int(i, num, j);
				if (!(component.At(vector3Int).kind != "minecraft:lava") && !(component.At(vector3Int + Vector3Int.up).kind == "minecraft:lava") && box.min.y >= (double)num + 0.5 - 1E-05)
				{
					shapes.Add(new DBox(new DVec(i, num, j), new DVec(i + 1, (double)num + 0.5, j + 1)));
				}
			}
		}
	}

	private void RefreshSulfurAge(Actor a)
	{
		if (a.definition.id != "minecraft:sulfur_cube")
		{
			return;
		}
		int num = (a.IsBaby ? 1 : 2);
		if (num != a.sulfurAgeSize)
		{
			a.sulfurAgeSize = num;
			a.CubeSize = num;
			a.health.SetMaxHealth(4 * num);
			a.health.Heal(4 * num);
			a.health.experienceReward = ((!a.IsBaby) ? UnityEngine.Random.Range(1, 3) : 0);
			if (a.IsBaby && !a.sulfurBlock.IsEmpty)
			{
				MinecraftDroppedItem.SpawnAt(inventory, a.sulfurBlock, a.health.FeetPosition);
				SetSulfurContent(a, new MinecraftItemStack());
			}
		}
	}

	public void SetSulfurCubeData(Actor a, MinecraftItemStack content = null, int? pickupTimer = null, bool? fromBucket = null, int? fuse = null)
	{
		if (a != null && !(a.definition.id != "minecraft:sulfur_cube"))
		{
			if (content != null)
			{
				SetSulfurContent(a, content);
			}
			if (pickupTimer.HasValue)
			{
				a.sulfurPickupTimer = Mathf.Max(0, pickupTimer.Value);
			}
			if (fromBucket.HasValue)
			{
				a.sulfurFromBucket = fromBucket.Value;
			}
			if (fuse.HasValue)
			{
				a.sulfurFuse = fuse.Value;
				a.sulfurMaxFuse = fuse.Value;
			}
		}
	}

	private void SetSulfurContent(Actor a, MinecraftItemStack item)
	{
		a.sulfurBlock = item.Clone();
		if (!a.sulfurBlock.IsEmpty)
		{
			a.sulfurBlock.count = 1;
		}
		a.sulfurProfile = MinecraftSulfurCubeData.For(item.id);
		a.health.knockbackResistance = a.sulfurProfile.resistance;
	}

	public bool PrimeSulfurCube(Actor a, bool imminent = false)
	{
		if (a == null || a.health.IsDead || a.sulfurBlock.IsEmpty || a.sulfurFuse >= 0 || !MinecraftCommandRules.GetBool("tnt_explodes"))
		{
			return false;
		}
		MinecraftSulfurCubeData.Profile profile = a.sulfurProfile ?? MinecraftSulfurCubeData.For(a.sulfurBlock.id);
		if (profile.explosion == null)
		{
			return false;
		}
		int fuse = profile.explosion.fuse;
		a.sulfurFuse = (a.sulfurMaxFuse = (imminent ? (UnityEngine.Random.Range(0, Math.Max(1, fuse / 4)) + fuse / 8) : fuse));
		MinecraftAudio.PlayAt("entity.tnt.primed", a.health.FeetPosition);
		MinecraftSculk.Emit(10, a.health.FeetPosition, player: false, sneaking: false, a.health);
		return true;
	}

	public bool HandleSulfurDamage(MinecraftNpcHealth npc, float damage, Vector3? source, string type, bool playerSource, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(npc);
		if (actor == null || actor.definition.id != "minecraft:sulfur_cube" || actor.sulfurBlock.IsEmpty)
		{
			return false;
		}
		if (actor.sulfurFuse >= 0)
		{
			return true;
		}
		MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(type);
		if ((definition != null && definition.Has("is_fire")) || (definition != null && definition.Has("is_explosion")))
		{
			PrimeSulfurCube(actor, definition.Has("is_explosion"));
		}
		if (!MinecraftSulfurCubeData.Immune(type))
		{
			return false;
		}
		if (source.HasValue && (definition == null || !definition.Has("no_knockback")))
		{
			MinecraftSulfurCubeData.Profile profile = actor.sulfurProfile ?? MinecraftSulfurCubeData.For(actor.sulfurBlock.id);
			Vector3 vector = ((attacker != null) ? attacker.FeetPosition : source.Value);
			Vector3 vector2 = ((attacker != null) ? attacker.BodyBounds.center : (playerSource ? (base.transform.position + Vector3.up * motor.EyeHeight * motor.unitsPerBlock) : vector));
			Vector3 vector3 = ((attacker != null) ? attacker.transform.forward : (playerSource ? manager.minecraftCamera.transform.forward : (npc.BodyBounds.center - vector2).normalized));
			Vector3 normalized = (npc.BodyBounds.center - vector2).normalized;
			Vector3 vector4 = npc.FeetPosition - vector;
			Vector2 normalized2 = new Vector2(vector4.x, vector4.z).normalized;
			float f = Mathf.Atan2(vector3.x * normalized.z - vector3.z * normalized.x, vector3.x * normalized.x + vector3.z * normalized.z) * 1.6f;
			normalized2 = new Vector2(normalized2.x * Mathf.Cos(f) - normalized2.y * Mathf.Sin(f), normalized2.x * Mathf.Sin(f) + normalized2.y * Mathf.Cos(f));
			Vector3 normalized3 = (npc.BodyBounds.center + Vector3.up * npc.BodyBounds.extents.y - vector2).normalized;
			Vector3 normalized4 = (npc.BodyBounds.center - Vector3.up * npc.BodyBounds.extents.y - vector2).normalized;
			float num = ((Mathf.Abs(normalized3.y - normalized4.y) < 1E-06f) ? 0f : (Mathf.Clamp((vector3.y - normalized3.y) / (normalized4.y - normalized3.y), 0f, 1f) * 2f - 1f));
			float horizontal_power = profile.knockback.horizontal_power;
			float vertical_power = profile.knockback.vertical_power;
			float num2 = horizontal_power * (1f - num * 0.5f);
			float num3 = vertical_power * (1f + num * 0.5f);
			float f2 = Mathf.Atan2(0f - vector4.y, new Vector2(vector4.x, vector4.z).magnitude) * -0.8f;
			float num4 = num2 * Mathf.Cos(f2) - num3 * Mathf.Sin(f2);
			float num5 = num2 * Mathf.Sin(f2) + num3 * Mathf.Cos(f2);
			float num6 = Mathf.Max((horizontal_power > 0f) ? (Mathf.Abs(num4) / horizontal_power) : 0f, (vertical_power > 0f) ? (Mathf.Abs(num5) / vertical_power) : 0f);
			if (num6 > 1f)
			{
				num4 /= num6;
				num5 /= num6;
			}
			float num7 = Mathf.Sqrt(Mathf.Max(0f, damage)) * (1f - profile.resistance);
			actor.vx += normalized2.x * Mathf.Clamp(num4 * num7 * 0.4f, -128f, 128f);
			actor.vz += normalized2.y * Mathf.Clamp(num4 * num7 * 0.4f, -128f, 128f);
			actor.vertical += Mathf.Clamp(num5 * num7, -128f, 128f) * 1.2f;
			MinecraftAudio.PlayAt(profile.sounds.hit_sound, npc.FeetPosition);
		}
		return true;
	}

	private bool TryUseSulfurCube(Actor a, int slot)
	{
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (a.IsBaby)
		{
			if (slot2.id != "minecraft:slime_ball" || a.ageLocked)
			{
				return false;
			}
			int num = Mathf.FloorToInt((float)(-a.growingAge) / 20f * 0.1f) * 20;
			SetAge(a, Mathf.Min(0, a.growingAge + num));
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			MinecraftAudio.PlayAt("entity.small_sulfur_cube.eat", a.health.FeetPosition);
			motor.TriggerSwing();
			return true;
		}
		if (a.sulfurFuse >= 0)
		{
			return false;
		}
		if ((slot2.id == "minecraft:flint_and_steel" || slot2.id == "minecraft:fire_charge") && PrimeSulfurCube(a))
		{
			if (!manager.isCreative)
			{
				if (slot2.id == "minecraft:fire_charge")
				{
					inventory.Remove(slot, 1);
				}
				else
				{
					inventory.DamageSlot(slot, 1);
				}
			}
			motor.TriggerSwing();
			return true;
		}
		if (slot2.id == "minecraft:shears" && !a.sulfurBlock.IsEmpty)
		{
			MinecraftDroppedItem.SpawnAt(inventory, a.sulfurBlock, a.health.FeetPosition);
			SetSulfurContent(a, new MinecraftItemStack());
			a.sulfurPickupTimer = 100;
			if (!manager.isCreative)
			{
				inventory.DamageSlot(slot, 1);
			}
			MinecraftAudio.PlayAt("entity.sulfur_cube.eject", a.health.FeetPosition);
			motor.TriggerSwing();
			return true;
		}
		if (MinecraftSulfurCubeData.Swallowable(slot2.id) && slot2.id != a.sulfurBlock.id)
		{
			if (!a.sulfurBlock.IsEmpty)
			{
				MinecraftDroppedItem.SpawnAt(inventory, a.sulfurBlock, a.health.FeetPosition);
			}
			SetSulfurContent(a, slot2);
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
			}
			MinecraftAudio.PlayAt("entity.sulfur_cube.absorb", a.health.FeetPosition);
			motor.TriggerSwing();
			return true;
		}
		if (slot2.id == "minecraft:bucket")
		{
			MinecraftItemStack minecraftItemStack = new MinecraftItemStack("sulfur_cube_bucket");
			if (!a.sulfurBlock.IsEmpty)
			{
				minecraftItemStack.components["minecraft:sulfur_cube_content"] = MinecraftContainerContents.EncodeItem(a.sulfurBlock);
			}
			minecraftItemStack.components["minecraft:bucket_entity_data"] = "{age:" + a.growingAge + ",age_locked:" + (a.ageLocked ? "true" : "false") + ",Health:" + a.health.Health.ToString(CultureInfo.InvariantCulture) + "f}";
			if (!string.IsNullOrEmpty(a.health.CustomName))
			{
				minecraftItemStack.components["minecraft:custom_name"] = "\"" + a.health.CustomName.Replace("\"", "\\\"") + "\"";
			}
			if (!manager.isCreative && slot2.count == 1)
			{
				inventory.SetSlot(slot, minecraftItemStack);
			}
			else
			{
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
				if (inventory.Add(minecraftItemStack) > 0)
				{
					MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack, base.transform.position);
				}
			}
			MinecraftAudio.PlayAt("item.bucket.fill_sulfur_cube", a.health.FeetPosition);
			Remove(a.health);
			motor.TriggerSwing();
			return true;
		}
		return false;
	}

	public bool TryPlaceSulfurBucket(int slot)
	{
		Resolve();
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		if (slot2.id != "minecraft:sulfur_cube_bucket" || manager.isAdventure || manager.isSpectator)
		{
			return false;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		foreach (RaycastHit item in from h in Physics.RaycastAll(ray, component.EffectiveInteractionRange * motor.unitsPerBlock, -1, QueryTriggerInteraction.Ignore)
			orderby h.distance
			select h)
		{
			if (motor.IsSelf(item.collider) || item.collider.GetComponentInParent<MinecraftNpcHealth>() != null)
			{
				continue;
			}
			MinecraftPlacedBlock componentInParent = item.collider.GetComponentInParent<MinecraftPlacedBlock>();
			Vector3 vector = MinecraftBlockWorld.FacingNormal(item.normal, ray);
			Vector3Int cell = ((componentInParent != null) ? MinecraftBlockWorld.PlacementCell(new MinecraftBlockWorld.Target
			{
				placed = componentInParent,
				normal = vector,
				point = item.point
			}) : MinecraftBlockWorld.WorldCell(item.point + vector * 0.01f));
			GameObject gameObject = Summon("sulfur_cube", MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock, initialize: false);
			Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
			actor.sulfurFromBucket = true;
			if (slot2.components.TryGetValue("minecraft:bucket_entity_data", out var value))
			{
				Dictionary<string, string> dictionary = MinecraftCommandDispatcher.ComponentMap(value);
				if (dictionary.TryGetValue("age", out var value2) && MinecraftCommandDispatcher.TrySnbtInt(value2, out var value3))
				{
					SetAge(actor, value3);
				}
				if (dictionary.TryGetValue("age_locked", out var value4))
				{
					actor.ageLocked = value4 == "true" || (MinecraftCommandDispatcher.TrySnbtInt(value4, out var value5) && value5 != 0);
				}
				if (dictionary.TryGetValue("Health", out var value6) && float.TryParse(value6.TrimEnd('f', 'F'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					actor.health.SetConvertedHealth(result);
				}
			}
			if (slot2.components.TryGetValue("minecraft:sulfur_cube_content", out var value7) && !actor.IsBaby)
			{
				SetSulfurContent(actor, MinecraftContainerContents.DecodeItem(value7));
			}
			if (slot2.components.TryGetValue("minecraft:custom_name", out var value8))
			{
				actor.health.SetCustomName(MinecraftCommandDispatcher.SnbtString(value8));
			}
			if (!manager.isCreative)
			{
				inventory.Remove(slot, 1);
				if (inventory.GetSlot(slot).IsEmpty)
				{
					inventory.SetSlot(slot, new MinecraftItemStack("bucket"));
				}
				else
				{
					inventory.Add(new MinecraftItemStack("bucket"));
				}
			}
			MinecraftAudio.PlayAt("item.bucket.empty_sulfur_cube", item.point);
			motor.TriggerSwing();
			return true;
		}
		return false;
	}

	private void TickSulfurCube(Actor a)
	{
		RefreshSulfurAge(a);
		if (a.sulfurPickupTimer > 0)
		{
			a.sulfurPickupTimer--;
		}
		if (a.sulfurPushCooldown > 0)
		{
			a.sulfurPushCooldown--;
		}
		if (a.sulfurFuse > 0)
		{
			a.sulfurFuse--;
		}
		if (a.sulfurFuse == 0)
		{
			MinecraftSulfurCubeData.Profile profile = a.sulfurProfile ?? MinecraftSulfurCubeData.For(a.sulfurBlock.id);
			if (profile.explosion != null)
			{
				a.exploded = true;
				if (MinecraftCommandRules.GetBool("tnt_explodes"))
				{
					MinecraftExplosives.Explode(a.health.FeetPosition + Vector3.up * 0.0625f * motor.unitsPerBlock, profile.explosion.power, a.health.gameObject, MinecraftCommandRules.GetBool("mob_griefing"), profile.explosion.causes_fire);
				}
				Remove(a.health);
				return;
			}
		}
		if (a.health.IsMounted)
		{
			return;
		}
		if (!a.sulfurBlock.IsEmpty)
		{
			MinecraftRedstoneWorld component = GetComponent<MinecraftRedstoneWorld>();
			if ((object)component != null && component.GetSignal(MinecraftBlockWorld.WorldCell(a.health.FeetPosition)) > 0)
			{
				PrimeSulfurCube(a);
			}
			TickFilledSulfur(a);
			return;
		}
		float scale = motor.unitsPerBlock;
		Vector3? vector = null;
		bool num;
		if (!a.IsBaby)
		{
			if (!MinecraftSulfurCubeData.Swallowable(inventory.Held.id))
			{
				num = MinecraftSulfurCubeData.Swallowable(inventory.Offhand.id);
				goto IL_024f;
			}
		}
		else if (!(inventory.Held.id == "minecraft:slime_ball"))
		{
			num = inventory.Offhand.id == "minecraft:slime_ball";
			goto IL_024f;
		}
		goto IL_0251;
		IL_02ab:
		if (!a.IsBaby && a.sulfurPickupTimer <= 0)
		{
			MinecraftDroppedItem minecraftDroppedItem = (from i in MinecraftDroppedItem.All
				where i != null && i.PickupDelayTicks <= 0 && !i.stack.IsEmpty && MinecraftSulfurCubeData.Swallowable(i.stack.id) && Vector3.Distance(i.transform.position, a.health.FeetPosition) < 8f * scale
				orderby (i.transform.position - a.health.FeetPosition).sqrMagnitude
				select i).FirstOrDefault();
			if (minecraftDroppedItem != null)
			{
				Bounds bodyBounds = a.health.BodyBounds;
				bodyBounds.Expand(new Vector3(2f, 0f, 2f) * scale);
				if (bodyBounds.Intersects(minecraftDroppedItem.BodyBounds))
				{
					SetSulfurContent(a, minecraftDroppedItem.Take(1));
					MinecraftAudio.PlayAt("entity.sulfur_cube.absorb", a.health.FeetPosition);
					return;
				}
				if (!vector.HasValue)
				{
					vector = minecraftDroppedItem.transform.position;
				}
			}
		}
		MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
		if (vector.HasValue)
		{
			Vector3 vector2 = vector.Value - a.health.FeetPosition;
			a.cubeYaw = Mathf.MoveTowardsAngle(a.cubeYaw, Mathf.Atan2(vector2.x, vector2.z) * 57.29578f, 10f);
		}
		else if ((a.grounded || mobFluid.kind != null || a.health.Amplifier("levitation") >= 0) && --a.cubeRandomDirection <= 0)
		{
			a.cubeRandomDirection = UnityEngine.Random.Range(40, 100);
			a.cubeYaw = UnityEngine.Random.Range(0, 360);
		}
		a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.Euler(0f, a.cubeYaw, 0f), 90f);
		a.body.rotation = Quaternion.identity;
		float num2 = (a.IsBaby ? 0.3f : 0.4f);
		Vector3 direction = a.health.transform.forward;
		if (a.grounded)
		{
			if (a.cubeJumpDelay-- <= 0)
			{
				a.cubeJumpDelay = UnityEngine.Random.Range(10, 30);
				a.vertical = 0.42f + (float)Mathf.Max(0, a.health.Amplifier("jump_boost") + 1) * 0.1f;
				PlayUtilityMobVoice(a, "jump");
			}
			else
			{
				num2 = 0f;
				direction = Vector3.zero;
			}
		}
		if (vector.HasValue && (vector.Value - a.health.FeetPosition).sqrMagnitude < scale * scale)
		{
			num2 = 0f;
			direction = Vector3.zero;
		}
		if (mobFluid.kind != null && UnityEngine.Random.value < 0.8f)
		{
			a.vertical += 0.04f;
		}
		Move(a, direction, num2 * EffectSpeed(a));
		SulfurSquish(a);
		return;
		IL_0251:
		if (!manager.isSpectator && !stats.IsDead && Vector3.Distance(base.transform.position, a.health.FeetPosition) <= 8f * scale)
		{
			vector = base.transform.position;
		}
		goto IL_02ab;
		IL_024f:
		if (num)
		{
			goto IL_0251;
		}
		goto IL_02ab;
	}

	private void TickUtilityEnvironment(Actor a)
	{
		MobFluid mobFluid = SampleMobFluid(a.health.BodyBounds);
		if (mobFluid.kind == "water")
		{
			a.health.Extinguish();
			bool num = mobFluid.depth > (double)SimpleMobEyeHeight(a);
			bool flag = (a.definition.id == "minecraft:sulfur_cube" && !a.sulfurBlock.IsEmpty) || a.health.Amplifier("water_breathing") >= 0;
			if (num && !flag)
			{
				if (--a.utilityAir <= -20)
				{
					a.utilityAir = 0;
					a.health.DamageByType(2f, null, "drown", playerSource: false);
				}
			}
			else
			{
				a.utilityAir = Mathf.Min(300, a.utilityAir + 4);
			}
		}
		else
		{
			a.utilityAir = Mathf.Min(300, a.utilityAir + 4);
		}
		if (mobFluid.kind == "lava")
		{
			a.health.Ignite(300);
			a.health.DamageByType(4f, null, "lava", playerSource: false);
		}
		MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(a.health.FeetPosition));
		if (minecraftPlacedBlock != null && (minecraftPlacedBlock.blockId == "minecraft:fire" || minecraftPlacedBlock.blockId == "minecraft:soul_fire"))
		{
			a.health.Ignite(160);
			a.health.DamageByType((!(minecraftPlacedBlock.blockId == "minecraft:soul_fire")) ? 1 : 2, null, "in_fire", playerSource: false);
		}
	}

	private void SulfurSquish(Actor a)
	{
		a.CubeSquishOld = a.CubeSquish;
		a.CubeSquish += (a.cubeSquishTarget - a.CubeSquish) * 0.5f;
		if (a.grounded && !a.cubeWasGrounded)
		{
			PlayUtilityMobVoice(a, a.sulfurBlock.IsEmpty ? "squish" : "bounce");
			a.cubeSquishTarget = -0.5f;
		}
		else if (!a.grounded && a.cubeWasGrounded)
		{
			a.cubeSquishTarget = 1f;
		}
		a.cubeWasGrounded = a.grounded;
		a.cubeSquishTarget *= 0.6f;
	}

	private void TickFilledSulfur(Actor a)
	{
		if (motor.World == null || a.health.PhysicsOwnsMotion)
		{
			return;
		}
		PrepareMotion(a);
		MinecraftSulfurCubeData.Profile profile = a.sulfurProfile ?? (a.sulfurProfile = MinecraftSulfurCubeData.For(a.sulfurBlock.id));
		float unitsPerBlock = motor.unitsPerBlock;
		Bounds bodyBounds = a.health.BodyBounds;
		Vector3 feetPosition = a.health.FeetPosition;
		MobFluid fluid = SampleMobFluid(bodyBounds);
		BeginMobFluid(a, fluid);
		bool grounded = a.grounded;
		if (!manager.isSpectator && !stats.IsDead)
		{
			Vector3 vector = (feetPosition - base.transform.position) / unitsPerBlock;
			Bounds bounds = PlayerBounds();
			if (new Vector2(vector.x, vector.z).magnitude < 1.3f && bounds.min.y <= bodyBounds.max.y && bounds.max.y > bodyBounds.min.y)
			{
				DVec velocity = motor.Simulation.velocity;
				float num = Mathf.Clamp((float)Math.Sqrt(velocity.LengthSquared) * 2f * (IsRidingAnimal ? 0.16f : 0.3f), 0f, 0.5f);
				float num2 = Mathf.Max(0f, 1f - profile.resistance);
				Vector3 vector2 = new Vector3(vector.x, 0f, vector.z).normalized * num2;
				Vector3 vector3 = new Vector3(vector2.x, a.grounded ? (num2 * 0.3f) : 0f, vector2.z) * num;
				a.vx += vector3.x;
				a.vertical += vector3.y;
				a.vz += vector3.z;
				if (vector3.sqrMagnitude > profile.sounds.push_sound_impulse_threshold * profile.sounds.push_sound_impulse_threshold && a.sulfurPushCooldown <= 0)
				{
					MinecraftAudio.PlayAt(profile.sounds.push_sound, feetPosition);
					a.sulfurPushCooldown = (int)(20f * profile.sounds.push_sound_cooldown);
				}
				foreach (MinecraftSulfurCubeData.Contact contact in profile.contacts)
				{
					stats.DamageByType(contact.amount, contact.damage_type, feetPosition, livingNonPlayerSource: true);
				}
			}
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item == null || item == a.health || !item.IsAvailable || item.IsMounted || !bodyBounds.Intersects(item.BodyBounds))
			{
				continue;
			}
			foreach (MinecraftSulfurCubeData.Contact contact2 in profile.contacts)
			{
				item.DamageByType(contact2.amount, feetPosition, contact2.damage_type, playerSource: false, contact2.attribute_to_source ? a.health : null);
			}
			Vector3 vector4 = bodyBounds.center - item.BodyBounds.center;
			vector4.y = 0f;
			if (vector4.sqrMagnitude > 0.0001f)
			{
				vector4 = vector4.normalized * 0.05f;
				a.vx += vector4.x;
				a.vz += vector4.z;
			}
		}
		DVec dVec = new DVec(a.vx, a.vertical, a.vz);
		shapes.Clear();
		motor.World.GetShapes(a.motionBox.Expand(dVec), shapes);
		DVec dVec2 = MinecraftPhysics.Resolve(a.motionBox, dVec, shapes);
		a.grounded = dVec.y < 0.0 && Math.Abs(dVec2.y - dVec.y) > 1E-08;
		float num3 = MinecraftPhysics.ModifiedFriction(0.91f, profile.drag);
		bool flag = false;
		if (dVec2.x != dVec.x)
		{
			a.vx = (0f - a.vx) * profile.bounce;
			flag |= profile.bounce > 0f;
		}
		if (dVec2.z != dVec.z)
		{
			a.vz = (0f - a.vz) * profile.bounce;
			flag |= profile.bounce > 0f;
		}
		if (dVec2.y != dVec.y)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(feetPosition - Vector3.up * 0.001f));
			bool flag2 = minecraftPlacedBlock != null && MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "suppresses_bounce");
			float num4 = ((a.grounded && (dVec.y >= -0.08 || flag2)) ? 0f : profile.bounce);
			if (a.grounded && !flag2 && minecraftPlacedBlock?.blockId == "minecraft:slime_block")
			{
				num4 = Mathf.Max(1f, num4);
			}
			float num5 = ((dVec.y == 0.0) ? 0f : ((float)(dVec2.y / dVec.y)));
			a.vertical = (float)(((double)num5 * 0.08 - dVec.y) * (double)Mathf.Lerp(1f, num3, num5) * (double)num4);
			flag = flag || num4 > 0f;
		}
		a.motionPosition += dVec2;
		a.motionBox = a.motionBox.Move(dVec2);
		a.health.transform.position = (a.lastMotionPosition = motor.ToWorld(a.motionPosition));
		a.fallDistance = 0f;
		if (fluid.kind != null)
		{
			FinishMobFluid(a, fluid, dVec.y <= 0.0, 0.08f);
			if (profile.buoyant)
			{
				float num6 = (float)fluid.depth - a.Height * 0.2f + 0.2f * Mathf.Sin((float)a.age * 0.4f);
				if (num6 > 0f)
				{
					a.vertical += Mathf.Min(1f, num6) * 0.04f;
				}
			}
		}
		else
		{
			MinecraftPlacedBlock minecraftPlacedBlock2 = GetComponent<MinecraftBlockWorld>().BlockAt(MinecraftBlockWorld.WorldCell(feetPosition - Vector3.up * 0.001f));
			float num7 = (grounded ? MinecraftPhysics.ModifiedFriction((minecraftPlacedBlock2 != null) ? MinecraftBlockCatalog.Get(minecraftPlacedBlock2.blockId).friction : 0.6f, profile.friction) : 1f);
			a.vx *= num7 * num3;
			a.vz *= num7 * num3;
			int num8 = a.health.Amplifier("levitation");
			a.vertical = ((num8 >= 0) ? ((a.vertical + (0.05f * (float)(num8 + 1) - a.vertical) * 0.2f) * num3) : ((a.vertical - ((a.health.Amplifier("slow_falling") >= 0) ? 0.01f : 0.08f)) * num3));
		}
		if (flag)
		{
			PlayUtilityMobVoice(a, "bounce");
			MinecraftSculk.Emit(2, a.health.FeetPosition, player: false, sneaking: false, a.health);
		}
		SulfurSquish(a);
		a.health.transform.rotation = Quaternion.Euler(0f, Mathf.Round(a.health.transform.eulerAngles.y / 90f) * 90f, 0f);
		a.body.rotation = Quaternion.identity;
	}

	private void OnUtilityMobDeath(Actor a)
	{
		if (a.definition.id != "minecraft:sulfur_cube" || a.IsBaby || a.cubeSplit || a.exploded)
		{
			return;
		}
		a.cubeSplit = true;
		float num = a.definition.width * 0.5f;
		for (int i = 0; i < 2; i++)
		{
			if (actors.Count((Actor n) => n.health != null && !n.health.IsDead) >= 256)
			{
				break;
			}
			GameObject gameObject = Summon("sulfur_cube", a.health.FeetPosition + new Vector3(((float)(i % 2) - 0.5f) * num, 0.5f, ((float)(i / 2) - 0.5f) * num) * motor.unitsPerBlock, initialize: false);
			Actor actor = FindActor(gameObject.GetComponent<MinecraftNpcHealth>());
			SetBaby(actor, baby: true);
			actor.health.SetCustomName(a.health.CustomName, a.health.CustomNameVisible);
			actor.health.PersistenceRequired = a.health.PersistenceRequired;
		}
	}

	private static string VillagerJobFor(MinecraftPlacedBlock b)
	{
		if (!(b != null) || !villagerJobs.TryGetValue(b.blockId.Replace("minecraft:", ""), out var value))
		{
			return null;
		}
		return value;
	}

	public void SetVillagerData(Actor a, string profession = null, string variant = null, int? level = null, int? xp = null, int? foodLevel = null, int? restocksToday = null, long? lastRestock = null)
	{
		if (a == null || (a.definition.id != "minecraft:villager" && a.definition.id != "minecraft:zombie_villager"))
		{
			return;
		}
		if (profession != null)
		{
			profession = profession.Replace("minecraft:", "");
			if (a.VillagerProfession != profession)
			{
				a.VillagerProfession = profession;
				a.traderOffers = null;
				a.villagerOffersLevel = 0;
				a.villagerJob = null;
			}
		}
		if (variant != null)
		{
			a.VillagerType = variant.Replace("minecraft:", "");
		}
		if (level.HasValue)
		{
			a.VillagerLevel = Math.Max(1, level.Value);
		}
		if (xp.HasValue)
		{
			a.VillagerXp = Math.Max(0, xp.Value);
		}
		if (foodLevel.HasValue)
		{
			a.VillagerFood = foodLevel.Value;
		}
		if (restocksToday.HasValue)
		{
			a.VillagerRestocks = restocksToday.Value;
		}
		if (lastRestock.HasValue)
		{
			a.VillagerLastRestock = lastRestock.Value;
		}
	}

	public void PrepareVillagerTrades(Actor a)
	{
		if (a == null || a.definition.id != "minecraft:villager")
		{
			return;
		}
		if (a.traderOffers == null)
		{
			a.traderOffers = new List<MinecraftPassiveMobMenu.Offer>();
		}
		if (!(a.VillagerProfession == "none") && !(a.VillagerProfession == "nitwit"))
		{
			if (a.villagerOffersLevel == 0)
			{
				a.traderOffers.AddRange(MinecraftVillagerTrades.Create(a.VillagerProfession, a.VillagerType, a.VillagerLevel));
				a.villagerOffersLevel = a.VillagerLevel;
			}
			UpdateVillagerPrices(a, player: true);
		}
	}

	public void CloseVillagerTrades(Actor a)
	{
		if (a != null && a.definition.id == "minecraft:villager")
		{
			UpdateVillagerPrices(a, player: false);
		}
	}

	private void UpdateVillagerPrices(Actor a, bool player)
	{
		if (a.traderOffers == null)
		{
			return;
		}
		int num = -5 * a.villagerGossip[0] - a.villagerGossip[1] + a.villagerGossip[2] + 5 * a.villagerGossip[3] + a.villagerGossip[4];
		int num2 = (player ? GetComponent<MinecraftPlayerEffects>().Amplifier("hero_of_the_village") : (-1));
		foreach (MinecraftPassiveMobMenu.Offer traderOffer in a.traderOffers)
		{
			if (traderOffer.baseCost <= 0)
			{
				traderOffer.baseCost = traderOffer.cost.count;
			}
			if (!player)
			{
				traderOffer.loadedSpecialPrice = 0;
			}
			traderOffer.specialPriceDiff = (player ? (traderOffer.loadedSpecialPrice - Mathf.FloorToInt((float)num * traderOffer.priceMultiplier)) : 0);
			if (num2 >= 0)
			{
				traderOffer.specialPriceDiff -= Math.Max(1, Mathf.FloorToInt((0.3f + 0.0625f * (float)num2) * (float)traderOffer.baseCost));
			}
			traderOffer.cost.count = Mathf.Clamp(traderOffer.baseCost + Math.Max(0, Mathf.FloorToInt((float)(traderOffer.baseCost * traderOffer.demand) * traderOffer.priceMultiplier)) + traderOffer.specialPriceDiff, 1, traderOffer.cost.MaxStack);
		}
	}

	public int VillagerTraded(Actor a, MinecraftPassiveMobMenu.Offer offer)
	{
		if (a == null || a.definition.id != "minecraft:villager")
		{
			return UnityEngine.Random.Range(3, 7);
		}
		a.VillagerXp += offer.xp;
		int num = UnityEngine.Random.Range(3, 7);
		AddVillagerGossip(a, 4, 2);
		if (a.VillagerLevel < 5 && a.VillagerXp >= MinecraftVillagerTrades.MaximumXp(a.VillagerLevel))
		{
			a.VillagerLevel++;
			a.villagerOffersLevel = a.VillagerLevel;
			a.traderOffers.AddRange(MinecraftVillagerTrades.Create(a.VillagerProfession, a.VillagerType, a.VillagerLevel));
			a.health.GiveEffect("regeneration", 200, 0);
			num += 5;
		}
		UpdateVillagerPrices(a, player: true);
		if (!offer.rewardExp)
		{
			return 0;
		}
		return num;
	}

	private bool TryUseVillager(Actor a, int slot)
	{
		if (a.definition.id != "minecraft:villager")
		{
			return false;
		}
		if (!inventory.GetSlot(slot).IsEmpty && inventory.GetSlot(slot).id.EndsWith("_spawn_egg"))
		{
			return false;
		}
		if (a.VillagerSleeping)
		{
			return true;
		}
		PrepareVillagerTrades(a);
		if (a.IsBaby || a.traderOffers.Count == 0)
		{
			VillagerUnhappy(a);
			return true;
		}
		MinecraftPassiveMobMenu minecraftPassiveMobMenu = GetComponent<MinecraftPassiveMobMenu>();
		if (minecraftPassiveMobMenu == null)
		{
			minecraftPassiveMobMenu = base.gameObject.AddComponent<MinecraftPassiveMobMenu>();
		}
		minecraftPassiveMobMenu.Open(a);
		return true;
	}

	private void VillagerUnhappy(Actor a)
	{
		a.villagerUnhappy = 40;
		MinecraftAudio.PlayAt("entity.villager.no", a.health.FeetPosition);
		VillagerParticles(a, "angry_villager");
	}

	private void VillagerParticles(Actor a, string kind, int count = 5)
	{
		for (int i = 0; i < count; i++)
		{
			MinecraftVisualEffects.SourceParticle(kind, a.health.FeetPosition + new Vector3((UnityEngine.Random.value - 0.5f) * a.definition.width, UnityEngine.Random.value * a.Height + 0.5f, (UnityEngine.Random.value - 0.5f) * a.definition.width) * motor.unitsPerBlock, Vector3.zero);
		}
	}

	private void AddVillagerGossip(Actor a, int type, int value)
	{
		int[] array = new int[5] { 100, 200, 25, 20, 25 };
		a.villagerGossip[type] = Mathf.Clamp(a.villagerGossip[type] + value, 0, array[type]);
	}

	public void OnVillagerDamaged(MinecraftNpcHealth npc, bool playerSource)
	{
		Actor a = FindActor(npc);
		if (a == null || a.definition.id != "minecraft:villager")
		{
			return;
		}
		SetVillagerSleeping(a, asleep: false);
		if (!playerSource)
		{
			return;
		}
		AddVillagerGossip(a, 1, 25);
		VillagerParticles(a, "angry_villager");
		if (npc.IsDead)
		{
			foreach (Actor item in actors.Where((Actor v) => v != a && v.definition.id == "minecraft:villager" && v.health != null && v.health.IsAvailable && (v.health.FeetPosition - npc.FeetPosition).sqrMagnitude <= 256f * motor.unitsPerBlock * motor.unitsPerBlock))
			{
				if (Visible(item, npc.FeetPosition + Vector3.up * motor.unitsPerBlock))
				{
					AddVillagerGossip(item, 0, 25);
				}
			}
		}
		UpdateVillagerPrices(a, GetComponent<MinecraftPassiveMobMenu>()?.Actor == a);
	}

	private void CopyVillagerData(Actor from, Actor to, bool cured)
	{
		if (!(from.definition.id != "minecraft:villager") || !(from.definition.id != "minecraft:zombie_villager"))
		{
			to.VillagerXp = from.VillagerXp;
			to.VillagerFood = from.VillagerFood;
			to.traderOffers = from.traderOffers;
			to.villagerOffersLevel = from.villagerOffersLevel;
			for (int i = 0; i < 5; i++)
			{
				to.villagerGossip[i] = from.villagerGossip[i];
			}
			for (int j = 0; j < 8; j++)
			{
				to.villagerInventory[j] = from.villagerInventory[j].Clone();
			}
			if (cured)
			{
				AddVillagerGossip(to, 3, 20);
				AddVillagerGossip(to, 2, 25);
			}
		}
	}

	private bool VillagerPoiFree(Vector3Int cell, Actor self, bool bed)
	{
		return !actors.Any(delegate(Actor a)
		{
			if (a != self && a.health != null && a.health.IsAvailable && a.definition.id == "minecraft:villager")
			{
				Vector3Int? vector3Int = (bed ? a.villagerHome : a.villagerJob);
				Vector3Int vector3Int2 = cell;
				if (!vector3Int.HasValue)
				{
					return false;
				}
				if (!vector3Int.HasValue)
				{
					return true;
				}
				return vector3Int.GetValueOrDefault() == vector3Int2;
			}
			return false;
		});
	}

	private bool VillagerCanReach(Actor a, Vector3Int cell)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 vector = MinecraftBlockWorld.CellOrigin(cell) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock;
		if ((a.health.FeetPosition - vector).sqrMagnitude <= 4f * unitsPerBlock * unitsPerBlock)
		{
			return true;
		}
		if (!NavMesh.SamplePosition(a.health.FeetPosition, out var hit, unitsPerBlock, -1) || !NavMesh.SamplePosition(vector, out var hit2, unitsPerBlock * 1.5f, -1))
		{
			return false;
		}
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(hit.position, hit2.position, -1, navMeshPath))
		{
			return navMeshPath.status == NavMeshPathStatus.PathComplete;
		}
		return false;
	}

	private IEnumerable<MinecraftPlacedBlock> NearbyVillagePois(Actor a)
	{
		if (villagePoiRefresh < 0 || villageTicks - villagePoiRefresh >= 20)
		{
			villagePoiRefresh = villageTicks;
			villagePoiCache.Clear();
			foreach (MinecraftPlacedBlock placedBlock in GetComponent<MinecraftBlockWorld>().PlacedBlocks)
			{
				if (placedBlock != null && (VillagerJobFor(placedBlock) != null || placedBlock.blockId == "minecraft:bell" || MinecraftBlockCatalog.HasTag(placedBlock.blockId, "beds")))
				{
					villagePoiCache.Add(placedBlock);
				}
			}
		}
		float radius = 48f * motor.unitsPerBlock;
		return from b in villagePoiCache
			where b != null && (b.transform.position - a.health.FeetPosition).sqrMagnitude <= radius * radius
			orderby (b.transform.position - a.health.FeetPosition).sqrMagnitude
			select b;
	}

	private void VillagerPois(Actor a)
	{
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		if (a.villagerJob.HasValue)
		{
			string text = VillagerJobFor(component.BlockAt(a.villagerJob.Value));
			if (text == null || (a.VillagerProfession != "none" && text != a.VillagerProfession))
			{
				a.villagerJob = null;
			}
		}
		if (a.villagerHome.HasValue)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(a.villagerHome.Value);
			if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "beds"))
			{
				a.villagerHome = null;
			}
		}
		if (--a.villagerJobCheck > 0)
		{
			return;
		}
		a.villagerJobCheck = 20;
		if ((a.villagerJob.HasValue || a.IsBaby || a.VillagerProfession == "nitwit") && a.villagerHome.HasValue)
		{
			return;
		}
		MinecraftPlacedBlock[] array = NearbyVillagePois(a).ToArray();
		MinecraftPlacedBlock[] array2;
		if (!a.villagerJob.HasValue && !a.IsBaby && a.VillagerProfession != "nitwit")
		{
			array2 = array;
			foreach (MinecraftPlacedBlock minecraftPlacedBlock2 in array2)
			{
				string text2 = VillagerJobFor(minecraftPlacedBlock2);
				if (text2 != null && (!(a.VillagerProfession != "none") || !(a.VillagerProfession != text2)) && VillagerPoiFree(minecraftPlacedBlock2.cell, a, bed: false) && VillagerCanReach(a, minecraftPlacedBlock2.cell))
				{
					a.villagerJob = minecraftPlacedBlock2.cell;
					break;
				}
			}
		}
		if (a.villagerHome.HasValue)
		{
			return;
		}
		array2 = array;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock3 in array2)
		{
			if (MinecraftBlockCatalog.HasTag(minecraftPlacedBlock3.blockId, "beds") && minecraftPlacedBlock3.state.TryGetValue("part", out var value) && !(value != "head") && VillagerPoiFree(minecraftPlacedBlock3.cell, a, bed: true) && VillagerCanReach(a, minecraftPlacedBlock3.cell))
			{
				a.villagerHome = minecraftPlacedBlock3.cell;
				break;
			}
		}
	}

	private void VillagerRestock(Actor a)
	{
		PrepareVillagerTrades(a);
		long num = villageTicks / 24000;
		if (villageTicks > a.VillagerLastRestock + 12000 || (a.villagerRestockDay > 0 && num > a.villagerRestockDay))
		{
			int num2 = Math.Max(0, 2 - a.VillagerRestocks);
			if (num2 > 0)
			{
				foreach (MinecraftPassiveMobMenu.Offer traderOffer in a.traderOffers)
				{
					traderOffer.uses = 0;
					traderOffer.demand -= traderOffer.maxUses * num2;
				}
			}
			a.VillagerRestocks = 0;
			a.VillagerLastRestock = villageTicks;
		}
		a.villagerRestockDay = num;
		if ((a.VillagerRestocks == 0 || (a.VillagerRestocks < 2 && villageTicks > a.VillagerLastRestock + 2400)) && a.traderOffers.Any((MinecraftPassiveMobMenu.Offer o) => o.uses > 0))
		{
			foreach (MinecraftPassiveMobMenu.Offer traderOffer2 in a.traderOffers)
			{
				traderOffer2.demand += 2 * traderOffer2.uses - traderOffer2.maxUses;
				traderOffer2.uses = 0;
			}
			a.VillagerLastRestock = villageTicks;
			a.VillagerRestocks++;
		}
		UpdateVillagerPrices(a, GetComponent<MinecraftPassiveMobMenu>()?.Actor == a);
	}

	private static int VillagerNutrition(MinecraftItemStack item)
	{
		if (!(item.id == "minecraft:bread"))
		{
			if (!(item.id == "minecraft:carrot") && !(item.id == "minecraft:potato") && !(item.id == "minecraft:beetroot"))
			{
				return 0;
			}
			return 1;
		}
		return 3;
	}

	private bool VillagerCanBreed(Actor a)
	{
		if (a != null && a.health != null && a.health.IsAvailable && a.growingAge == 0 && !a.VillagerSleeping)
		{
			return a.VillagerFood + a.villagerInventory.Sum((MinecraftItemStack s) => s.count * VillagerNutrition(s)) >= 12;
		}
		return false;
	}

	private void VillagerDigest(Actor a)
	{
		MinecraftItemStack[] villagerInventory = a.villagerInventory;
		foreach (MinecraftItemStack minecraftItemStack in villagerInventory)
		{
			int num = VillagerNutrition(minecraftItemStack);
			if (num != 0)
			{
				while (!minecraftItemStack.IsEmpty && a.VillagerFood < 12)
				{
					minecraftItemStack.count--;
					a.VillagerFood += num;
				}
				if (a.VillagerFood >= 12)
				{
					break;
				}
			}
		}
		a.VillagerFood -= 12;
	}

	private void VillagerPickup(Actor a)
	{
		if (!MinecraftCommandRules.GetBool("mob_griefing"))
		{
			return;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Bounds bodyBounds = a.health.BodyBounds;
		bodyBounds.Expand(new Vector3(2f, 0f, 2f) * unitsPerBlock);
		MinecraftDroppedItem[] array = MinecraftDroppedItem.All.ToArray();
		foreach (MinecraftDroppedItem minecraftDroppedItem in array)
		{
			if (minecraftDroppedItem == null || minecraftDroppedItem.stack == null || minecraftDroppedItem.stack.IsEmpty || minecraftDroppedItem.PickupDelayTicks > 0 || !bodyBounds.Intersects(minecraftDroppedItem.BodyBounds))
			{
				continue;
			}
			string id = minecraftDroppedItem.stack.id;
			bool flag = a.VillagerProfession == "farmer";
			if (VillagerNutrition(minecraftDroppedItem.stack) == 0 && id != "minecraft:wheat" && (!flag || (id != "minecraft:wheat_seeds" && id != "minecraft:beetroot_seeds")))
			{
				continue;
			}
			MinecraftItemStack[] villagerInventory = a.villagerInventory;
			foreach (MinecraftItemStack minecraftItemStack in villagerInventory)
			{
				if (!minecraftItemStack.IsEmpty && !minecraftItemStack.CanStackWith(minecraftDroppedItem.stack))
				{
					continue;
				}
				int num = Math.Min(minecraftDroppedItem.stack.count, minecraftDroppedItem.stack.MaxStack - ((!minecraftItemStack.IsEmpty) ? minecraftItemStack.count : 0));
				if (num > 0)
				{
					MinecraftItemStack minecraftItemStack2 = minecraftDroppedItem.Take(num);
					if (minecraftItemStack2.IsEmpty)
					{
						break;
					}
					if (minecraftItemStack.IsEmpty)
					{
						int num2 = Array.IndexOf(a.villagerInventory, minecraftItemStack);
						a.villagerInventory[num2] = minecraftItemStack2;
					}
					else
					{
						minecraftItemStack.count += minecraftItemStack2.count;
					}
					if (minecraftDroppedItem == null || minecraftDroppedItem.stack.IsEmpty)
					{
						break;
					}
				}
			}
		}
	}

	private static int FoodPoints(Actor a)
	{
		return a.villagerInventory.Sum((MinecraftItemStack s) => s.count * VillagerNutrition(s));
	}

	private void VillagerSocial(Actor a)
	{
		if (a.age % 20 != 0 || a.VillagerSleeping || GetComponent<MinecraftPassiveMobMenu>()?.Actor == a)
		{
			return;
		}
		float reach = 5f * motor.unitsPerBlock * motor.unitsPerBlock;
		Actor actor = actors.FirstOrDefault((Actor v) => v != a && v.definition.id == "minecraft:villager" && v.health != null && v.health.IsAvailable && !v.VillagerSleeping && (v.health.FeetPosition - a.health.FeetPosition).sqrMagnitude <= reach && Visible(a, v.health.FeetPosition + Vector3.up * motor.unitsPerBlock));
		if (actor == null)
		{
			return;
		}
		if (villageTicks >= a.villagerGossipTime + 1200 && villageTicks >= actor.villagerGossipTime + 1200)
		{
			int[] array = new int[5] { 5, 1, 1, 5, 1 };
			int[] array2 = new int[5] { 10, 20, 5, 20, 20 };
			int num = 0;
			for (int i = 0; i < 5; i++)
			{
				num += array[i] * actor.villagerGossip[i];
			}
			HashSet<int> hashSet = new HashSet<int>();
			for (int j = 0; j < 10; j++)
			{
				if (num <= 0)
				{
					break;
				}
				int num2 = UnityEngine.Random.Range(0, num);
				for (int k = 0; k < 5; k++)
				{
					num2 -= array[k] * actor.villagerGossip[k];
					if (num2 < 0)
					{
						hashSet.Add(k);
						break;
					}
				}
			}
			foreach (int item in hashSet)
			{
				int num3 = actor.villagerGossip[item] - array2[item];
				if (num3 >= 2)
				{
					a.villagerGossip[item] = Math.Max(a.villagerGossip[item], num3);
				}
			}
			a.villagerGossipTime = (actor.villagerGossipTime = villageTicks);
		}
		bool flag = a.VillagerProfession == "farmer";
		bool flag2 = FoodPoints(a) >= 24 && (flag || FoodPoints(actor) < 12);
		MinecraftItemStack[] villagerInventory = a.villagerInventory;
		foreach (MinecraftItemStack minecraftItemStack in villagerInventory)
		{
			if ((!flag2 || VillagerNutrition(minecraftItemStack) <= 0) && (!flag || !(minecraftItemStack.id == "minecraft:wheat") || a.villagerInventory.Where((MinecraftItemStack s) => s.id == "minecraft:wheat").Sum((MinecraftItemStack s) => s.count) <= 32))
			{
				continue;
			}
			int num4 = ((minecraftItemStack.count > minecraftItemStack.MaxStack / 2) ? (minecraftItemStack.count / 2) : Math.Max(0, minecraftItemStack.count - 24));
			if (num4 != 0)
			{
				MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
				minecraftItemStack2.count = num4;
				minecraftItemStack.count -= num4;
				Vector3 vector = a.health.FeetPosition + Vector3.up * (SimpleMobEyeHeight(a) - 0.3f) * motor.unitsPerBlock;
				MinecraftDroppedItem minecraftDroppedItem = MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack2, vector);
				Vector3 vector2 = (actor.health.FeetPosition - vector).normalized * 0.3f;
				if (minecraftDroppedItem != null)
				{
					minecraftDroppedItem.SetVelocity(new DVec(vector2.x, vector2.y + 0.1f, vector2.z));
				}
				break;
			}
		}
	}

	private bool VillagerHarvest(Actor a, out Vector3 desired)
	{
		desired = Vector3.zero;
		if (a.VillagerProfession != "farmer" || !MinecraftCommandRules.GetBool("mob_griefing") || a.age < a.villagerHarvestCheck)
		{
			return false;
		}
		a.villagerHarvestCheck = a.age + 20;
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		List<Vector3Int> list = new List<Vector3Int>();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					Vector3Int vector3Int2 = vector3Int + new Vector3Int(i, j, k);
					MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int2);
					if ((minecraftPlacedBlock != null && CropAge(minecraftPlacedBlock) > 0 && minecraftPlacedBlock.state.TryGetValue("age", out var value) && int.TryParse(value, out var result) && result == CropAge(minecraftPlacedBlock)) || (minecraftPlacedBlock == null && component.BlockAt(vector3Int2 + Vector3Int.down)?.blockId == "minecraft:farmland" && a.villagerInventory.Any((MinecraftItemStack s) => !s.IsEmpty && SeedCrop(s.id) != null)))
					{
						list.Add(vector3Int2);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		Vector3Int cell = list[UnityEngine.Random.Range(0, list.Count)];
		Vector3 vector = MinecraftBlockWorld.CellOrigin(cell) + Vector3.one * motor.unitsPerBlock * 0.5f;
		if ((vector - a.health.FeetPosition).sqrMagnitude > motor.unitsPerBlock * motor.unitsPerBlock)
		{
			desired = Direction(a, vector);
			a.villagerHarvestCheck = a.age;
			return true;
		}
		MinecraftPlacedBlock minecraftPlacedBlock2 = component.BlockAt(cell);
		component.BeginCommandBatch(includeNative: false);
		try
		{
			if (minecraftPlacedBlock2 != null)
			{
				component.SetBlockFromCommand(cell, "minecraft:air", null, destroy: true);
			}
			else
			{
				MinecraftItemStack[] villagerInventory = a.villagerInventory;
				foreach (MinecraftItemStack minecraftItemStack in villagerInventory)
				{
					string text = SeedCrop(minecraftItemStack.id);
					if (!minecraftItemStack.IsEmpty && text != null)
					{
						if (component.SetBlockFromCommand(cell, text))
						{
							minecraftItemStack.count--;
							MinecraftAudio.PlayAt("item.crop.plant", vector);
							MinecraftSculk.Emit(15, vector, player: false, sneaking: false, a.health);
						}
						break;
					}
				}
			}
		}
		finally
		{
			component.EndCommandBatch();
		}
		return true;
	}

	private static int CropAge(MinecraftPlacedBlock b)
	{
		if (!(b.blockId == "minecraft:beetroots"))
		{
			if (!(b.blockId == "minecraft:wheat") && !(b.blockId == "minecraft:carrots") && !(b.blockId == "minecraft:potatoes"))
			{
				return 0;
			}
			return 7;
		}
		return 3;
	}

	private static string SeedCrop(string id)
	{
		return id switch
		{
			"minecraft:potato" => "minecraft:potatoes", 
			"minecraft:carrot" => "minecraft:carrots", 
			"minecraft:beetroot_seeds" => "minecraft:beetroots", 
			"minecraft:wheat_seeds" => "minecraft:wheat", 
			_ => null, 
		};
	}

	private bool VillagerBreeding(Actor a, out Vector3 desired)
	{
		desired = Vector3.zero;
		if (!VillagerCanBreed(a))
		{
			a.villagerPartner = null;
			a.villagerBreedTicks = 0;
			return false;
		}
		if (a.villagerPartner != null && !VillagerCanBreed(a.villagerPartner))
		{
			a.villagerPartner = null;
			a.villagerBreedTicks = 0;
		}
		float scale = motor.unitsPerBlock;
		if (a.villagerPartner == null && a.age % 20 == 0)
		{
			a.villagerPartner = actors.FirstOrDefault((Actor v) => v != a && v.definition.id == "minecraft:villager" && v.villagerPartner == null && VillagerCanBreed(v) && (v.health.FeetPosition - a.health.FeetPosition).sqrMagnitude <= 64f * scale * scale && Visible(a, v.health.FeetPosition + Vector3.up * scale));
			if (a.villagerPartner != null)
			{
				a.villagerPartner.villagerPartner = a;
				a.villagerBreedTicks = (a.villagerPartner.villagerBreedTicks = 275 + UnityEngine.Random.Range(0, 50));
				AnimalHearts(a, 7);
				AnimalHearts(a.villagerPartner, 7);
			}
		}
		Actor villagerPartner = a.villagerPartner;
		if (villagerPartner == null)
		{
			return false;
		}
		SetGoal(a, "villager_breed");
		desired = Direction(a, villagerPartner.health.FeetPosition);
		if ((villagerPartner.health.FeetPosition - a.health.FeetPosition).sqrMagnitude > 5f * scale * scale)
		{
			if (--a.villagerBreedTicks <= 0)
			{
				a.villagerPartner = null;
				villagerPartner.villagerPartner = null;
			}
			return true;
		}
		desired = Vector3.zero;
		if (UnityEngine.Random.Range(0, 35) == 0)
		{
			AnimalHearts(a, 1);
		}
		if (--a.villagerBreedTicks > 0)
		{
			return true;
		}
		VillagerDigest(a);
		VillagerDigest(villagerPartner);
		a.villagerPartner = (villagerPartner.villagerPartner = null);
		villagerPartner.villagerBreedTicks = 0;
		string value;
		MinecraftPlacedBlock minecraftPlacedBlock = (from b in NearbyVillagePois(a)
			where MinecraftBlockCatalog.HasTag(b.blockId, "beds") && b.state.TryGetValue("part", out value) && value == "head" && VillagerPoiFree(b.cell, null, bed: true)
			select b).FirstOrDefault((MinecraftPlacedBlock b) => VillagerCanReach(a, b.cell));
		if (minecraftPlacedBlock == null)
		{
			VillagerParticles(a, "angry_villager");
			VillagerParticles(villagerPartner, "angry_villager");
			return true;
		}
		GameObject gameObject = Summon("minecraft:villager", a.health.FeetPosition, initialize: false);
		Actor actor = ((gameObject != null) ? FindActor(gameObject.GetComponent<MinecraftNpcHealth>()) : null);
		if (actor == null)
		{
			return true;
		}
		SetAge(a, 6000);
		SetAge(villagerPartner, 6000);
		SetAge(actor, -24000);
		int num = UnityEngine.Random.Range(0, 4);
		actor.VillagerType = ((num < 2) ? "plains" : ((num == 2) ? a.VillagerType : villagerPartner.VillagerType));
		actor.villagerHome = minecraftPlacedBlock.cell;
		AnimalHearts(actor, 7);
		return true;
	}

	private void SetVillagerSleeping(Actor a, bool asleep)
	{
		if (a.VillagerSleeping == asleep)
		{
			return;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		MinecraftPlacedBlock minecraftPlacedBlock = (a.villagerHome.HasValue ? component.BlockAt(a.villagerHome.Value) : null);
		if (asleep && (minecraftPlacedBlock == null || villageTicks - a.villagerLastWoken < 100 || (minecraftPlacedBlock.state.TryGetValue("occupied", out var value) && value == "true")))
		{
			return;
		}
		a.VillagerSleeping = asleep;
		float unitsPerBlock = motor.unitsPerBlock;
		BoxCollider component2 = a.body.GetComponent<BoxCollider>();
		if (minecraftPlacedBlock != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
			dictionary["occupied"] = (asleep ? "true" : "false");
			component.UpdatePlacedState(minecraftPlacedBlock, dictionary, notifyNeighbors: false);
			MinecraftPlacedBlock minecraftPlacedBlock2 = GetComponent<MinecraftPairedBlocks>()?.OtherHalf(minecraftPlacedBlock);
			if (minecraftPlacedBlock2 != null)
			{
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>(minecraftPlacedBlock2.state);
				dictionary2["occupied"] = dictionary["occupied"];
				component.UpdatePlacedState(minecraftPlacedBlock2, dictionary2, notifyNeighbors: false);
			}
		}
		if (asleep)
		{
			a.VillagerBedDirection = (minecraftPlacedBlock.state.TryGetValue("facing", out var value2) ? value2 : "north") switch
			{
				"east" => Vector3.right, 
				"west" => Vector3.left, 
				"south" => Vector3.forward, 
				_ => Vector3.back, 
			};
			component2.size = Vector3.one * 0.2f * unitsPerBlock;
			component2.center = Vector3.up * 0.1f * unitsPerBlock;
			a.health.transform.position = MinecraftBlockWorld.CellOrigin(minecraftPlacedBlock.cell) + new Vector3(0.5f, 0.6875f, 0.5f) * unitsPerBlock;
			a.vx = (a.vz = (a.vertical = 0f));
			a.villagerLastSlept = villageTicks;
		}
		else
		{
			Vector2 vector = (a.IsBaby ? BabyDimensions(a.definition.id) : new Vector2(a.definition.width, a.definition.height));
			component2.size = new Vector3(vector.x, vector.y, vector.x) * unitsPerBlock;
			component2.center = Vector3.up * vector.y * unitsPerBlock * 0.5f;
			a.villagerLastWoken = villageTicks;
			if (minecraftPlacedBlock != null)
			{
				Vector3 vector2 = MinecraftBlockWorld.CellOrigin(minecraftPlacedBlock.cell) + new Vector3(0.5f, 0f, 0.5f) * unitsPerBlock;
				Vector3 position = vector2 + Vector3.up * 1.1f * unitsPerBlock;
				Vector3[] array = new Vector3[8]
				{
					Vector3.right,
					Vector3.left,
					Vector3.forward,
					Vector3.back,
					new Vector3(1f, 0f, 1f),
					new Vector3(-1f, 0f, 1f),
					new Vector3(1f, 0f, -1f),
					new Vector3(-1f, 0f, -1f)
				};
				foreach (Vector3 vector3 in array)
				{
					if (NavMesh.SamplePosition(vector2 + vector3 * unitsPerBlock, out var hit, 0.51f * unitsPerBlock, -1) && SafeDestination(a, hit.position))
					{
						position = hit.position;
						break;
					}
				}
				a.health.transform.position = position;
			}
		}
		a.health.RefreshBodyDimensions();
		a.motionReady = false;
		ResetInterpolation(a);
	}

	private void RemoveVillager(Actor a)
	{
		if (a.definition.id == "minecraft:villager")
		{
			SetVillagerSleeping(a, asleep: false);
			if (GetComponent<MinecraftPassiveMobMenu>()?.Actor == a)
			{
				inventory.Close();
			}
		}
	}

	private bool TickVillager(Actor a)
	{
		if (a.definition.id != "minecraft:villager")
		{
			return false;
		}
		if (a.villagerUnhappy > 0)
		{
			a.villagerUnhappy--;
		}
		if (a.health.IsMounted)
		{
			SetVillagerSleeping(a, asleep: false);
			a.Goal = "riding";
			return true;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		bool hasValue = a.villagerJob.HasValue;
		VillagerPois(a);
		if (!a.villagerHome.HasValue && a.VillagerSleeping)
		{
			SetVillagerSleeping(a, asleep: false);
		}
		if (hasValue && !a.villagerJob.HasValue && a.VillagerXp == 0 && a.VillagerLevel <= 1 && a.VillagerProfession != "nitwit")
		{
			SetVillagerData(a, "none");
		}
		if (a.age % 10 == 0)
		{
			VillagerPickup(a);
		}
		if (a.villagerCompostReady > 0 && a.age >= a.villagerCompostReady)
		{
			a.villagerCompostReady = 0;
			MinecraftPlacedBlock minecraftPlacedBlock = (a.villagerJob.HasValue ? component.BlockAt(a.villagerJob.Value) : null);
			if (minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:composter" && minecraftPlacedBlock.state.TryGetValue("level", out var value) && value == "7")
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
				dictionary["level"] = "8";
				component.UpdatePlacedState(minecraftPlacedBlock, dictionary);
				MinecraftAudio.PlayAt("block.composter.ready", minecraftPlacedBlock.transform.position);
			}
		}
		long num = villageTicks / 24000;
		if (num > a.villagerGossipDay)
		{
			int[] array = new int[5] { 10, 20, 1, 0, 2 };
			for (int i = 0; i < 5; i++)
			{
				a.villagerGossip[i] = Math.Max(0, a.villagerGossip[i] - array[i] * (int)(num - a.villagerGossipDay));
				if (a.villagerGossip[i] < 2)
				{
					a.villagerGossip[i] = 0;
				}
			}
			a.villagerGossipDay = num;
		}
		Vector3 desired = Vector3.zero;
		float num2 = 0.5f;
		long num3 = villageTicks % 24000;
		bool flag = GetComponent<MinecraftPassiveMobMenu>()?.Actor == a;
		int num4;
		if (!VillagerPanic(a, out var desired2))
		{
			num4 = (a.health.IsBurning ? 1 : 0);
			if (num4 == 0)
			{
				if (flag)
				{
					SetGoal(a, "trading");
				}
				else if ((num3 >= 12000 || num3 < 10) && a.villagerHome.HasValue)
				{
					SetGoal(a, "rest");
					Vector3 vector = MinecraftBlockWorld.CellOrigin(a.villagerHome.Value) + new Vector3(0.5f, 0f, 0.5f) * motor.unitsPerBlock;
					if ((a.health.FeetPosition - vector).sqrMagnitude < 4f * motor.unitsPerBlock * motor.unitsPerBlock)
					{
						SetVillagerSleeping(a, asleep: true);
						a.vx = (a.vz = 0f);
					}
					else
					{
						SetVillagerSleeping(a, asleep: false);
						desired = Direction(a, vector);
					}
				}
				else
				{
					SetVillagerSleeping(a, asleep: false);
					if (a.villagerJob.HasValue && a.VillagerProfession == "none")
					{
						SetGoal(a, "acquire_job_site");
						Vector3 vector2 = MinecraftBlockWorld.CellOrigin(a.villagerJob.Value) + Vector3.one * motor.unitsPerBlock * 0.5f;
						if ((vector2 - a.health.FeetPosition).sqrMagnitude < 4f * motor.unitsPerBlock * motor.unitsPerBlock)
						{
							a.VillagerProfession = VillagerJobFor(component.BlockAt(a.villagerJob.Value));
							a.traderOffers = null;
							a.villagerOffersLevel = 0;
							VillagerParticles(a, "happy_villager");
						}
						else
						{
							desired = Direction(a, vector2);
						}
					}
					else if (VillagerBreeding(a, out desired))
					{
						num2 = 0.5f;
					}
					else if (num3 >= 2000 && num3 < 9000 && VillagerHarvest(a, out desired))
					{
						SetGoal(a, "harvest_farmland");
						num2 = 0.5f;
					}
					else if (a.villagerJob.HasValue && !a.IsBaby && num3 >= 2000 && num3 < 9000)
					{
						MinecraftPlacedBlock b2 = component.BlockAt(a.villagerJob.Value);
						Vector3 vector3 = MinecraftBlockWorld.CellOrigin(a.villagerJob.Value) + Vector3.one * motor.unitsPerBlock * 0.5f;
						SetGoal(a, "work");
						if ((vector3 - a.health.FeetPosition).sqrMagnitude <= 4f * motor.unitsPerBlock * motor.unitsPerBlock && a.VillagerProfession == "none")
						{
							a.VillagerProfession = VillagerJobFor(b2);
							a.traderOffers = null;
							a.villagerOffersLevel = 0;
							VillagerParticles(a, "happy_villager");
						}
						if ((vector3 - a.health.FeetPosition).sqrMagnitude > 2.9929001f * motor.unitsPerBlock * motor.unitsPerBlock)
						{
							desired = Direction(a, vector3);
						}
						else if (a.age - a.villagerWorkCheck >= 300 && UnityEngine.Random.Range(0, 2) == 0)
						{
							a.villagerWorkCheck = a.age;
							MinecraftAudio.PlayAt("entity.villager.work_" + a.VillagerProfession, a.health.FeetPosition);
							VillagerRestock(a);
							VillagerFarmWork(a);
						}
					}
					else if (!a.IsBaby && num3 >= 9000 && num3 < 11000)
					{
						MinecraftPlacedBlock minecraftPlacedBlock2 = NearbyVillagePois(a).FirstOrDefault((MinecraftPlacedBlock b) => b.blockId == "minecraft:bell");
						if (minecraftPlacedBlock2 != null)
						{
							SetGoal(a, "meet");
							desired = (((minecraftPlacedBlock2.transform.position - a.health.FeetPosition).sqrMagnitude > 4f * motor.unitsPerBlock * motor.unitsPerBlock) ? Direction(a, minecraftPlacedBlock2.transform.position) : Vector3.zero);
						}
						else
						{
							SetGoal(a, "idle");
							desired = MountWander(a, 6);
						}
					}
					else
					{
						SetGoal(a, (a.IsBaby && ((num3 >= 3000 && num3 < 6000) || (num3 >= 10000 && num3 < 12000))) ? "play" : "idle");
						desired = MountWander(a, 6);
					}
				}
				goto IL_080e;
			}
		}
		else
		{
			num4 = 1;
		}
		SetVillagerSleeping(a, asleep: false);
		if (flag)
		{
			inventory.Close();
		}
		desired = ((desired2.sqrMagnitude > 0f) ? desired2 : MountWander(a, 8, panic: true));
		num2 = 0.75f;
		goto IL_080e;
		IL_080e:
		if (a.health.PhysicsOwnsMotion)
		{
			desired = Vector3.zero;
			a.vx = (a.vz = (a.vertical = 0f));
			SetVillagerSleeping(a, asleep: false);
		}
		if (num4 == 0)
		{
			VillagerSocial(a);
		}
		VillagerDoors(a, desired);
		if (!a.VillagerSleeping)
		{
			Move(a, desired, num2 * a.definition.speed * Mathf.Max(0f, 1f + 0.2f * (float)(a.health.Amplifier("speed") + 1) - 0.15f * (float)(a.health.Amplifier("slowness") + 1)));
		}
		if (desired.sqrMagnitude > 0.0001f)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(desired), 30f);
		}
		a.body.rotation = Quaternion.identity;
		if (!a.VillagerSleeping)
		{
			UpdateMobHeadLook(a, flag ? new Vector3?(base.transform.position) : null, flag ? 45 : 10);
		}
		if (a.age % 160 == 0 && !a.VillagerSleeping && UnityEngine.Random.value < 0.5f)
		{
			Sound(a, "ambient");
		}
		return true;
	}

	private void VillagerFarmWork(Actor a)
	{
		if (a.VillagerProfession != "farmer")
		{
			return;
		}
		VillagerBread(a);
		if (!a.villagerJob.HasValue)
		{
			return;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(a.villagerJob.Value);
		if (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId != "minecraft:composter")
		{
			return;
		}
		string value;
		int result;
		int num = ((minecraftPlacedBlock.state.TryGetValue("level", out value) && int.TryParse(value, out result)) ? result : 0);
		int num2 = num;
		if (num == 8)
		{
			num = 0;
			MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack("bone_meal"), minecraftPlacedBlock.transform.position + Vector3.up * motor.unitsPerBlock);
			MinecraftAudio.PlayAt("block.composter.empty", minecraftPlacedBlock.transform.position);
		}
		int num3 = 20;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		int num4 = 7;
		while (num4 >= 0 && num3 > 0 && num < 7)
		{
			MinecraftItemStack minecraftItemStack = a.villagerInventory[num4];
			if (!minecraftItemStack.IsEmpty && (!(minecraftItemStack.id != "minecraft:wheat_seeds") || !(minecraftItemStack.id != "minecraft:beetroot_seeds")))
			{
				int value2;
				int num5 = minecraftItemStack.count + (dictionary.TryGetValue(minecraftItemStack.id, out value2) ? value2 : 0);
				dictionary[minecraftItemStack.id] = num5;
				int num6 = Math.Min(Math.Min(num5 - 10, num3), minecraftItemStack.count);
				if (num6 > 0)
				{
					for (int i = 0; i < num6; i++)
					{
						if (num >= 7)
						{
							break;
						}
						minecraftItemStack.count--;
						num3--;
						if (num == 0 || UnityEngine.Random.value < 0.3f)
						{
							num++;
						}
					}
				}
			}
			num4--;
		}
		if (num != num2)
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>(minecraftPlacedBlock.state);
			dictionary2["level"] = num.ToString();
			component.UpdatePlacedState(minecraftPlacedBlock, dictionary2);
			MinecraftAudio.PlayAt("block.composter.fill_success", minecraftPlacedBlock.transform.position);
			if (num == 7)
			{
				a.villagerCompostReady = a.age + 20;
			}
		}
	}

	private void VillagerBread(Actor a)
	{
		if (a.villagerInventory.Where((MinecraftItemStack s) => s.id == "minecraft:bread").Sum((MinecraftItemStack s) => s.count) > 36)
		{
			return;
		}
		int num = a.villagerInventory.Where((MinecraftItemStack s) => s.id == "minecraft:wheat").Sum((MinecraftItemStack s) => s.count);
		int num2 = Math.Min(3, num / 3);
		if (num2 <= 0)
		{
			return;
		}
		int num3 = num2 * 3;
		MinecraftItemStack[] villagerInventory = a.villagerInventory;
		foreach (MinecraftItemStack minecraftItemStack in villagerInventory)
		{
			if (!(minecraftItemStack.id != "minecraft:wheat"))
			{
				int num4 = Math.Min(num3, minecraftItemStack.count);
				minecraftItemStack.count -= num4;
				num3 -= num4;
			}
		}
		MinecraftItemStack minecraftItemStack2 = new MinecraftItemStack("bread", num2);
		villagerInventory = a.villagerInventory;
		foreach (MinecraftItemStack minecraftItemStack3 in villagerInventory)
		{
			if (minecraftItemStack3.IsEmpty || minecraftItemStack3.CanStackWith(minecraftItemStack2))
			{
				int num5 = Math.Min(minecraftItemStack2.count, minecraftItemStack2.MaxStack - ((!minecraftItemStack3.IsEmpty) ? minecraftItemStack3.count : 0));
				if (minecraftItemStack3.IsEmpty)
				{
					int num6 = Array.IndexOf(a.villagerInventory, minecraftItemStack3);
					a.villagerInventory[num6] = new MinecraftItemStack("bread", num5);
				}
				else
				{
					minecraftItemStack3.count += num5;
				}
				minecraftItemStack2.count -= num5;
				if (minecraftItemStack2.IsEmpty)
				{
					break;
				}
			}
		}
		if (!minecraftItemStack2.IsEmpty)
		{
			MinecraftDroppedItem.SpawnAt(inventory, minecraftItemStack2, a.health.FeetPosition + Vector3.up * motor.unitsPerBlock);
		}
	}

	private void VillagerDoors(Actor a, Vector3 desired)
	{
		if (a.age % 5 != 0)
		{
			return;
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		float scale = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3Int[] array = a.villagerDoors.ToArray();
		foreach (Vector3Int vector3Int in array)
		{
			MinecraftPlacedBlock door = component.BlockAt(vector3Int);
			if (door == null)
			{
				a.villagerDoors.Remove(vector3Int);
				continue;
			}
			Vector3 lhs = door.transform.position + new Vector3(0.5f, 0f, 0.5f) * scale - feetPosition;
			if (lhs.sqrMagnitude > 9f * scale * scale)
			{
				a.villagerDoors.Remove(vector3Int);
			}
			else if (!(lhs.sqrMagnitude <= scale * scale) && (!(desired.sqrMagnitude > 0f) || !(Vector3.Dot(lhs, desired) > 0f)))
			{
				if (!actors.Any((Actor v) => v != a && v.definition.id == "minecraft:villager" && v.health != null && v.health.IsAvailable && (v.health.FeetPosition - door.transform.position).sqrMagnitude < 4f * scale * scale))
				{
					VillagerSetDoor(door, open: false, a);
				}
				a.villagerDoors.Remove(vector3Int);
			}
		}
		if (desired.sqrMagnitude < 0.001f || a.VillagerSleeping)
		{
			return;
		}
		Vector3Int vector3Int2 = MinecraftBlockWorld.WorldCell(feetPosition);
		for (int j = -1; j <= 1; j++)
		{
			for (int k = -1; k <= 1; k++)
			{
				MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int2 + new Vector3Int(j, 0, k));
				if (minecraftPlacedBlock == null || !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "mob_interactable_doors"))
				{
					continue;
				}
				Vector3 lhs2 = minecraftPlacedBlock.transform.position + new Vector3(0.5f, 0f, 0.5f) * scale - feetPosition;
				if (!(lhs2.sqrMagnitude > 2.25f * scale * scale) && !(Vector3.Dot(lhs2, desired) < 0f))
				{
					if (!minecraftPlacedBlock.state.TryGetValue("open", out var value) || value != "true")
					{
						VillagerSetDoor(minecraftPlacedBlock, open: true, a);
					}
					a.villagerDoors.Add(minecraftPlacedBlock.cell);
				}
			}
		}
	}

	private void VillagerSetDoor(MinecraftPlacedBlock door, bool open, Actor actor)
	{
		if (!(door == null))
		{
			MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>(door.state);
			dictionary["open"] = (open ? "true" : "false");
			MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftPairedBlocks>()?.OtherHalf(door);
			if (minecraftPlacedBlock != null)
			{
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>(minecraftPlacedBlock.state);
				dictionary2["open"] = dictionary["open"];
				component.UpdatePlacedState(minecraftPlacedBlock, dictionary2);
			}
			component.UpdatePlacedState(door, dictionary);
			MinecraftAudio.PlayAt(MinecraftPairedBlocks.ToggleSound(door.blockId, open), door.transform.position, 1f, 0.9f + UnityEngine.Random.value * 0.1f);
			MinecraftSculk.Emit(open ? 10 : 9, door.transform.position, player: false, sneaking: false, actor.health);
		}
	}

	private bool FoxPouncePath(Actor a, Vector3 target)
	{
		DVec dVec = motor.ToBlocks(a.health.FeetPosition);
		DVec dVec2 = motor.ToBlocks(target);
		for (int i = 0; i < 6; i++)
		{
			DVec dVec3 = dVec + (dVec2 - dVec) * ((double)i / 6.0);
			DBox region = new DBox(new DVec(dVec3.x - 0.15, dVec3.y + 1.0, dVec3.z - 0.15), new DVec(dVec3.x + 0.15, dVec3.y + 4.0, dVec3.z + 0.15));
			foxPathShapes.Clear();
			motor.World.GetShapes(region, foxPathShapes);
			foreach (DBox foxPathShape in foxPathShapes)
			{
				if (region.Intersects(foxPathShape))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool FoxAvoidsPlayer(Actor a)
	{
		if (!a.foxTrusted && !manager.isSpectator && !manager.isCreative && !motor.isSneaking)
		{
			return (base.transform.position - a.health.FeetPosition).sqrMagnitude < 256f * motor.unitsPerBlock * motor.unitsPerBlock;
		}
		return false;
	}

	private bool TickFoxHunting(Actor a)
	{
		a.foxCrouchOld = a.foxCrouch;
		a.foxPitchOld = a.foxPitch;
		float unitsPerBlock = motor.unitsPerBlock;
		if (a.health.LastDamageAge <= 40 || a.FluidKind != null)
		{
			a.foxCrouch = 0f;
			a.foxStalking = false;
			a.foxFaceplantTicks = 0;
		}
		if (a.foxFaceplantTicks > 0)
		{
			a.foxFaceplantTicks--;
			a.Goal = "faceplanted";
			a.foxPitch = 60f;
			CompanionMove(a, Vector3.zero, 0f, look: false);
			if (a.foxFaceplantTicks == 0)
			{
				a.foxPitch = 0f;
			}
			return true;
		}
		if (a.foxPounceTicks > 0)
		{
			a.foxPounceTicks++;
			a.Goal = "pounce";
			float y = a.vertical * ((a.vertical > 0f) ? 6.5f : 1f);
			a.foxPitch = ((a.vertical * a.vertical < 0.03f) ? Mathf.LerpAngle(a.foxPitch, 0f, 0.2f) : ((0f - Mathf.Atan2(y, new Vector2(a.vx, a.vz).magnitude)) * 57.29578f));
			if (a.mobTarget != null && (a.mobTarget.health.FeetPosition - a.health.FeetPosition).sqrMagnitude <= 4f * unitsPerBlock * unitsPerBlock)
			{
				WildMelee(a, a.mobTarget.health.HitBounds.center);
			}
			Move(a, Vector3.zero, 0f);
			if (a.grounded || a.foxPounceTicks > 80)
			{
				Vector3Int cell = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
				MinecraftPlacedBlock minecraftPlacedBlock = GetComponent<MinecraftBlockWorld>().BlockAt(cell);
				if (a.foxPitch > 0f && minecraftPlacedBlock != null && minecraftPlacedBlock.blockId == "minecraft:snow")
				{
					a.foxFaceplantTicks = 40;
					a.foxPitch = 60f;
					a.mobTarget = null;
				}
				else
				{
					a.foxPitch = 0f;
				}
				a.foxPounceTicks = 0;
				a.foxCrouch = 0f;
				a.foxStalking = false;
			}
			return true;
		}
		Actor mobTarget = a.mobTarget;
		if (mobTarget == null || (!(mobTarget.definition.id == "minecraft:chicken") && !(mobTarget.definition.id == "minecraft:rabbit")) || a.health.LastDamageAge <= 40 || a.FluidKind != null || FoxAvoidsPlayer(a))
		{
			a.foxCrouch = 0f;
			a.foxStalking = false;
			return false;
		}
		Vector3 direction = mobTarget.health.FeetPosition - a.health.FeetPosition;
		float num = direction.sqrMagnitude / (unitsPerBlock * unitsPerBlock);
		if (num > 36f)
		{
			a.foxStalking = true;
		}
		if (!a.foxStalking)
		{
			return false;
		}
		a.wildSleeping = false;
		a.wildSit = false;
		AquaticFace(a, direction, 30f);
		if (num > 36f)
		{
			a.Goal = "stalk_prey";
			CompanionMove(a, Direction(a, mobTarget.health.FeetPosition), 1.5f, look: false);
			return true;
		}
		a.Goal = "crouch_before_pounce";
		a.foxCrouch = Mathf.Min(5f, a.foxCrouch + 0.2f);
		CompanionMove(a, Vector3.zero, 0f, look: false);
		if (a.foxCrouch >= 5f && a.grounded)
		{
			Vector3 vector = new Vector3(mobTarget.vx, 0f, mobTarget.vz);
			if (vector.sqrMagnitude > 0.0001f && Vector3.Dot(vector.normalized, mobTarget.health.transform.forward) < 0.707f)
			{
				return true;
			}
			if (!FoxPouncePath(a, mobTarget.health.FeetPosition))
			{
				a.foxStalking = false;
				a.foxCrouch = 0f;
				return false;
			}
			Vector3 normalized = direction.normalized;
			a.vx += normalized.x * 0.8f;
			a.vz += normalized.z * 0.8f;
			a.vertical += 0.9f;
			a.grounded = false;
			a.foxPounceTicks = 1;
		}
		return true;
	}

	private static bool FoxBerries(MinecraftPlacedBlock b)
	{
		if (b != null)
		{
			if (!(b.blockId == "minecraft:sweet_berry_bush") || !int.TryParse(MinecraftBlockConnections.Value(b.state, "age"), out var result) || result < 2)
			{
				if (b.blockId == "minecraft:cave_vines" || b.blockId == "minecraft:cave_vines_plant")
				{
					return MinecraftBlockConnections.Value(b.state, "berries") == "true";
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool TickFoxBerries(Actor a)
	{
		if (a.wildSleeping || a.wildSit || a.mobTarget != null || a.HasPlayerTarget || a.health.LastDamageAge <= 40 || !MinecraftCommandRules.GetBool("mob_griefing"))
		{
			return false;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		if (!FoxBerries(a.foxBerry))
		{
			a.foxBerry = null;
			a.foxBerryWait = 0;
		}
		if (a.foxBerry == null && a.age >= a.foxBerrySearch)
		{
			a.foxBerrySearch = a.age + 100;
			float num = 144f * unitsPerBlock * unitsPerBlock;
			foreach (MinecraftPlacedBlock placedBlock in component.PlacedBlocks)
			{
				if (FoxBerries(placedBlock) && Mathf.Abs(placedBlock.transform.position.y - a.health.FeetPosition.y) < 2f * unitsPerBlock)
				{
					float sqrMagnitude = (placedBlock.transform.position - a.health.FeetPosition).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						a.foxBerry = placedBlock;
					}
				}
			}
		}
		if (a.foxBerry == null)
		{
			return false;
		}
		Vector3 position = a.foxBerry.transform.position;
		a.Goal = "harvest_berries";
		if ((position - a.health.FeetPosition).sqrMagnitude > 4f * unitsPerBlock * unitsPerBlock)
		{
			CompanionMove(a, Direction(a, position), 1.2f, look: false);
			if (UnityEngine.Random.value < 0.05f)
			{
				WildUseSound(a, "sniff");
			}
			return true;
		}
		CompanionMove(a, Vector3.zero, 0f, look: false);
		if (++a.foxBerryWait < 40)
		{
			return true;
		}
		MinecraftPlacedBlock foxBerry = a.foxBerry;
		Dictionary<string, string> dictionary = new Dictionary<string, string>(foxBerry.state);
		int num2 = 1;
		string itemId = "glow_berries";
		string eventId = "block.cave_vines.pick_berries";
		if (foxBerry.blockId == "minecraft:sweet_berry_bush")
		{
			num2 = 1 + UnityEngine.Random.Range(0, 2) + ((MinecraftBlockConnections.Value(foxBerry.state, "age") == "3") ? 1 : 0);
			dictionary["age"] = "1";
			itemId = "sweet_berries";
			eventId = "block.sweet_berry_bush.pick_berries";
			if (a.wildHeld.IsEmpty)
			{
				a.wildHeld = new MinecraftItemStack(itemId);
				a.wildEatTicks = 600;
				num2--;
			}
		}
		else
		{
			dictionary["berries"] = "false";
		}
		if (num2 > 0)
		{
			MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack(itemId, num2), position);
		}
		component.UpdatePlacedState(foxBerry, dictionary);
		MinecraftAudio.PlayAt(eventId, position);
		MinecraftSculk.Emit(11, position, player: false, sneaking: false, a.health);
		a.foxBerry = null;
		a.foxBerryWait = 0;
		return true;
	}

	private bool TryParrotShoulder(Actor a)
	{
		a.parrotRideCooldown++;
		if (a.wildTamed && !a.wildSit && a.parrotRideCooldown > 100 && !a.health.IsMounted && !MinecraftLeads.IsLeashed(a.health) && !manager.isSpectator && !stats.IsDead && !motor.isFlying && motor.isGrounded && !WaterAt(base.transform.position) && !IsRidingAnimal && !IsRidingLlama && !IsRidingHappyGhast)
		{
			MinecraftBoats component = GetComponent<MinecraftBoats>();
			if ((object)component == null || !component.IsRiding)
			{
				MinecraftRails component2 = GetComponent<MinecraftRails>();
				if ((object)component2 == null || !component2.IsRiding)
				{
					if (!a.health.BodyBounds.Intersects(PlayerBounds()))
					{
						return false;
					}
					bool flag = false;
					bool flag2 = false;
					foreach (Actor actor in actors)
					{
						flag |= actor.parrotShoulder == 1;
						flag2 |= actor.parrotShoulder == 2;
					}
					if (flag && flag2)
					{
						return false;
					}
					a.parrotShoulder = ((!flag) ? 1 : 2);
					shoulderSitTick = motor.WorldTickCount;
					a.Goal = "on_owner_shoulder";
					a.health.gameObject.SetActive(value: false);
					a.shoulderPose = MinecraftEntityModels.Create(root.transform, "parrot", motor.unitsPerBlock);
					a.shoulderPose.name = "26.3 shoulder parrot";
					a.wildDancing = false;
					a.specialVelocity = Vector3.zero;
					return true;
				}
			}
		}
		return false;
	}

	private void TickParrotShoulders()
	{
		if (manager.isSpectator || stats.IsDead || motor.isFlying || WaterAt(base.transform.position) || (motor.Simulation != null && motor.Simulation.fallDistance > 0.5))
		{
			ReleaseShoulderParrots();
		}
		foreach (Actor actor in actors)
		{
			if (actor.parrotShoulder != 0 && actor.health != null)
			{
				actor.health.transform.position = base.transform.position + Vector3.up * 0.7f * motor.unitsPerBlock;
				actor.walkSpeedOld = actor.walkSpeed;
				float num = ((motor.Simulation != null) ? ((float)Math.Sqrt(motor.Simulation.lastMovement.HorizontalSquared)) : 0f);
				actor.walkSpeed += (Mathf.Min(num * 4f, 1f) - actor.walkSpeed) * 0.4f;
				actor.walk += actor.walkSpeed;
				if (UnityEngine.Random.Range(0, 200) == 0)
				{
					WildUseSound(actor, "ambient");
				}
			}
		}
	}

	public void ReleaseShoulderParrots(bool force = false)
	{
		if (motor == null || (!force && shoulderSitTick + 20 >= motor.WorldTickCount))
		{
			return;
		}
		foreach (Actor actor in actors)
		{
			if (actor.parrotShoulder != 0)
			{
				actor.parrotShoulder = 0;
				if (actor.shoulderPose != null)
				{
					UnityEngine.Object.Destroy(actor.shoulderPose.gameObject);
				}
				actor.shoulderPose = null;
				if (!(actor.health == null))
				{
					actor.health.transform.position = base.transform.position + Vector3.up * 0.7f * motor.unitsPerBlock;
					actor.health.gameObject.SetActive(value: true);
					actor.grounded = false;
					actor.parrotRideCooldown = 0;
					actor.specialVelocity = Vector3.zero;
					actor.vx = (actor.vz = (actor.vertical = 0f));
					ResetInterpolation(actor);
				}
			}
		}
	}

	private void RenderShoulderParrots(float alpha)
	{
		MinecraftCamera component = manager.minecraftCamera.GetComponent<MinecraftCamera>();
		bool flag = component.currentPerspective != 0 && !stats.IsDead;
		foreach (Actor actor in actors)
		{
			if (actor.parrotShoulder != 0 && actor.shoulderPose != null)
			{
				actor.shoulderPose.gameObject.SetActive(flag);
				if (flag)
				{
					Quaternion quaternion = Quaternion.Euler(0f, component.RenderBodyYaw, 0f);
					float y = (motor.isSneaking ? 1.3f : 1.5f);
					actor.shoulderPose.transform.SetPositionAndRotation(motor.RenderPosition + quaternion * new Vector3((actor.parrotShoulder == 1) ? (-0.4f) : 0.4f, y, 0f) * motor.unitsPerBlock, quaternion);
					actor.shoulderPose.AnimateShoulderParrot(actor, (float)motor.WorldTickCount + alpha, Mathf.DeltaAngle(component.RenderBodyYaw, component.RenderLookYaw), component.xRotation);
				}
			}
		}
	}

	public static bool IsWildPassive(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:parrot";
		case "minecraft:allay":
		case "minecraft:armadillo":
		case "minecraft:bee":
		case "minecraft:fox":
		case "minecraft:panda":
		case "minecraft:polar_bear":
			return true;
		}
	}

	public static bool IsWildBreedingAnimal(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:armadillo";
		case "minecraft:bee":
		case "minecraft:fox":
		case "minecraft:panda":
			return true;
		}
	}

	public static bool IsWildFlying(string id)
	{
		if (!(id == "minecraft:allay") && !(id == "minecraft:bee"))
		{
			return id == "minecraft:parrot";
		}
		return true;
	}

	public static bool WildFood(string id, string item)
	{
		if (item == null)
		{
			return false;
		}
		switch (id)
		{
		case "minecraft:sniffer":
			return item == "minecraft:torchflower_seeds";
		case "minecraft:armadillo":
			return item == "minecraft:spider_eye";
		case "minecraft:fox":
			if (!(item == "minecraft:sweet_berries"))
			{
				return item == "minecraft:glow_berries";
			}
			return true;
		case "minecraft:panda":
			return item == "minecraft:bamboo";
		case "minecraft:bee":
			if (!MinecraftBlockCatalog.HasTag(item, "small_flowers") && !(item == "minecraft:flowering_azalea"))
			{
				return item == "minecraft:flowering_azalea_leaves";
			}
			return true;
		case "minecraft:parrot":
			switch (item)
			{
			default:
				return item == "minecraft:pitcher_pod";
			case "minecraft:wheat_seeds":
			case "minecraft:melon_seeds":
			case "minecraft:pumpkin_seeds":
			case "minecraft:beetroot_seeds":
			case "minecraft:torchflower_seeds":
				return true;
			}
		default:
			return false;
		}
	}

	private static string RandomPandaGene()
	{
		int num = UnityEngine.Random.Range(0, 16);
		if (num != 0)
		{
			if (num != 1)
			{
				if (num != 2)
				{
					if (num != 4)
					{
						if (num >= 9)
						{
							if (num >= 11)
							{
								return "normal";
							}
							return "brown";
						}
						return "weak";
					}
					return "aggressive";
				}
				return "playful";
			}
			return "worried";
		}
		return "lazy";
	}

	private void InitializeWildPassive(Actor a)
	{
		if (IsWildPassive(a.definition.id))
		{
			a.wildDestination = a.health.FeetPosition;
			a.wildIdle = UnityEngine.Random.Range(100, 500);
			if (a.definition.id == "minecraft:armadillo")
			{
				a.armadilloScute = UnityEngine.Random.Range(6000, 12000);
			}
			if (a.definition.id == "minecraft:parrot")
			{
				a.wildVariant = (new string[5] { "red_blue", "blue", "green", "yellow_blue", "grey" })[UnityEngine.Random.Range(0, 5)];
			}
			if (a.definition.id == "minecraft:fox")
			{
				a.wildVariant = "red";
			}
			if (a.definition.id == "minecraft:panda")
			{
				a.wildVariant = RandomPandaGene();
				a.pandaHiddenGene = RandomPandaGene();
				ApplyPandaAttributes(a);
			}
		}
	}

	internal static string VisiblePandaGene(Actor a)
	{
		if (!(a.wildVariant == "brown") && !(a.wildVariant == "weak"))
		{
			return a.wildVariant;
		}
		if (!(a.wildVariant == a.pandaHiddenGene))
		{
			return "normal";
		}
		return a.wildVariant;
	}

	private void ApplyPandaAttributes(Actor a)
	{
		a.health.SetMaxHealth((VisiblePandaGene(a) == "weak") ? 10 : 20);
	}

	public void SetWildPassiveData(Actor a, string variant = null, string hiddenGene = null, bool? tame = null, bool? sitting = null, bool? nectar = null, bool? stung = null)
	{
		if (a == null || !IsWildPassive(a.definition.id))
		{
			return;
		}
		if (variant != null)
		{
			variant = variant.Replace("minecraft:", "");
			if (!((a.definition.id == "minecraft:panda") ? PandaGenes : ((!(a.definition.id == "minecraft:fox")) ? ((!(a.definition.id == "minecraft:parrot")) ? new string[1] { "normal" } : new string[5] { "red_blue", "blue", "green", "yellow_blue", "grey" }) : new string[2] { "red", "snow" })).Contains(variant))
			{
				throw new MinecraftCommandException("Invalid variant '" + variant + "' for " + a.definition.id);
			}
			a.wildVariant = variant;
		}
		if (hiddenGene != null)
		{
			hiddenGene = hiddenGene.Replace("minecraft:", "");
			if (!PandaGenes.Contains(hiddenGene))
			{
				throw new MinecraftCommandException("Unknown panda hidden gene");
			}
			a.pandaHiddenGene = hiddenGene;
		}
		if (a.definition.id == "minecraft:panda")
		{
			ApplyPandaAttributes(a);
		}
		if (tame.HasValue)
		{
			a.wildTamed = tame.Value;
		}
		if (sitting.HasValue)
		{
			a.wildSit = sitting.Value;
		}
		if (nectar.HasValue)
		{
			a.beeNectar = nectar.Value;
		}
		if (stung.HasValue)
		{
			a.beeStung = stung.Value;
		}
	}

	private void WildUseSound(Actor a, string action, float volume = 1f)
	{
		MinecraftAudio.PlayAt("entity." + a.definition.id.Substring(10) + "." + action, a.health.FeetPosition, volume, (a.IsBaby ? 1.5f : 1f) + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
	}

	private bool PlayWildVoice(Actor a, string action)
	{
		if (!IsWildPassive(a.definition.id) && a.definition.id != "minecraft:sniffer")
		{
			return false;
		}
		string text = a.definition.id.Substring(10);
		if (action == "ambient")
		{
			if (text == "bee" || (text == "armadillo" && a.armadilloState != "idle") || (text == "fox" && a.wildSleeping))
			{
				return true;
			}
			switch (text)
			{
			case "allay":
				action = (a.wildHeld.IsEmpty ? "ambient_without_item" : "ambient_with_item");
				break;
			case "panda":
			{
				string text2 = VisiblePandaGene(a);
				if (text2 == "aggressive" || text2 == "worried")
				{
					action = text2 + "_ambient";
				}
				break;
			}
			case "sniffer":
				action = "idle";
				break;
			}
		}
		else if (action == "hurt" && text == "armadillo" && a.armadilloState != "idle")
		{
			action = "hurt_reduced";
		}
		WildUseSound(a, action, (text == "bee" || text == "allay") ? 0.4f : 1f);
		return true;
	}

	private void ConsumeWildItem(int slot)
	{
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
	}

	private bool TryUseWildPassive(Actor a, int slot)
	{
		if (a == null || !IsWildPassive(a.definition.id))
		{
			return false;
		}
		MinecraftItemStack slot2 = inventory.GetSlot(slot);
		string id = a.definition.id;
		if (id == "minecraft:armadillo")
		{
			if (slot2.id == "minecraft:brush" && !a.IsBaby)
			{
				Drop(a, "armadillo_scute", 1);
				if (!manager.isCreative)
				{
					inventory.DamageSlot(slot, 16);
				}
				WildUseSound(a, "brush");
				motor.TriggerSwing();
				return true;
			}
			if (a.armadilloState != "idle")
			{
				return true;
			}
		}
		switch (id)
		{
		case "minecraft:allay":
			if (a.wildDancing && slot2.id == "minecraft:amethyst_shard" && a.allayDuplicateCooldown <= 0)
			{
				if (actors.Count((Actor n) => n.health != null && !n.health.IsDead) >= 256)
				{
					return true;
				}
				Actor actor = FindActor(Summon("allay", a.health.FeetPosition, initialize: false).GetComponent<MinecraftNpcHealth>());
				if (actor != null)
				{
					actor.allayDuplicateCooldown = 6000;
				}
				a.allayDuplicateCooldown = 6000;
				TamingParticles(a, success: true);
				MinecraftAudio.PlayAt("block.amethyst_block.chime", a.health.FeetPosition, 2f);
				ConsumeWildItem(slot);
				return true;
			}
			if (a.wildHeld.IsEmpty && !slot2.IsEmpty)
			{
				a.wildHeld = slot2.Clone();
				a.wildHeld.count = 1;
				a.allayOwner = true;
				ConsumeWildItem(slot);
				WildUseSound(a, "item_given", 2f);
				return true;
			}
			if (!a.wildHeld.IsEmpty && slot2.IsEmpty && slot != 40)
			{
				MinecraftItemStack wildHeld = a.wildHeld;
				a.wildHeld = new MinecraftItemStack();
				if (inventory.Add(wildHeld) > 0)
				{
					MinecraftDroppedItem.SpawnAt(inventory, wildHeld, a.health.FeetPosition);
				}
				DropAllayCollected(a);
				a.allayOwner = false;
				WildUseSound(a, "item_taken", 2f);
				motor.TriggerSwing();
				return true;
			}
			return false;
		case "minecraft:parrot":
			if (slot2.id == "minecraft:cookie")
			{
				ConsumeWildItem(slot);
				a.health.GiveEffect("poison", 900, 0);
				a.health.DamageByType(float.MaxValue, base.transform.position, "player_attack");
				return true;
			}
			if (!a.wildTamed && WildFood(id, slot2.id))
			{
				ConsumeWildItem(slot);
				WildUseSound(a, "eat");
				bool flag = UnityEngine.Random.Range(0, 10) == 0;
				if (flag)
				{
					a.wildTamed = true;
					a.health.PersistenceRequired = true;
				}
				TamingParticles(a, flag);
				return true;
			}
			if (a.wildTamed && a.grounded)
			{
				a.wildSit = !a.wildSit;
				motor.TriggerSwing();
				return true;
			}
			return false;
		case "minecraft:panda":
			if (WildFood(id, slot2.id))
			{
				a.HasPlayerTarget = false;
				a.mobTarget = null;
				if (a.growingAge < 0)
				{
					FeedBabyAge(a, (int)((float)(-a.growingAge / 20) * 0.1f));
					ConsumeWildItem(slot);
					return true;
				}
				if (a.growingAge == 0 && a.animalLoveTicks == 0)
				{
					BeginAnimalLove(a);
					ConsumeWildItem(slot);
					return true;
				}
				if (!a.wildSit && a.FluidKind == null)
				{
					a.wildSit = true;
					a.wildEatTicks = 80;
					a.wildHeld = new MinecraftItemStack("bamboo");
					ConsumeWildItem(slot);
					return true;
				}
			}
			break;
		}
		return false;
	}

	public float FilterWildPassiveDamage(MinecraftNpcHealth health, float damage, string type, bool player, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(health);
		if (actor == null)
		{
			return damage;
		}
		if (actor.definition.id == "minecraft:allay" && actor.allayOwner && player)
		{
			return 0f;
		}
		if (actor.definition.id == "minecraft:armadillo" && actor.armadilloState != "idle")
		{
			damage = Mathf.Max(0f, (damage - 1f) / 2f);
		}
		return damage;
	}

	public bool WildPassiveCanBeHurt(MinecraftNpcHealth health, bool player)
	{
		Actor actor = FindActor(health);
		if (actor != null && !(actor.definition.id != "minecraft:allay") && actor.allayOwner)
		{
			return !player;
		}
		return true;
	}

	public void AfterWildPassiveDamage(MinecraftNpcHealth health, string type, Vector3? source, bool player, MinecraftNpcHealth attacker)
	{
		Actor actor = FindActor(health);
		if (actor == null || !IsWildPassive(actor.definition.id))
		{
			return;
		}
		actor.wildSleeping = (actor.wildSit = false);
		if (actor.definition.id == "minecraft:armadillo")
		{
			if (source.HasValue)
			{
				actor.armadilloFear = 80;
				SetArmadilloState(actor, "rolling");
			}
		}
		else
		{
			if (((!(actor.definition.id == "minecraft:bee") || actor.beeStung) && (!(actor.definition.id == "minecraft:polar_bear") || actor.IsBaby) && !(actor.definition.id == "minecraft:panda")) || !source.HasValue || (!player && attacker == null))
			{
				return;
			}
			SetRetaliationTarget(actor, player ? null : CompanionTarget(attacker), player);
			actor.wildAngryTicks = UnityEngine.Random.Range(400, 781);
			if (!(actor.definition.id == "minecraft:bee") && !(actor.definition.id == "minecraft:polar_bear"))
			{
				return;
			}
			foreach (Actor actor2 in actors)
			{
				if (actor2 != actor && !(actor2.definition.id != actor.definition.id) && !actor2.IsBaby && !(actor2.health == null) && actor2.health.IsAvailable && !((actor2.health.FeetPosition - health.FeetPosition).sqrMagnitude > 400f * motor.unitsPerBlock * motor.unitsPerBlock))
				{
					SetRetaliationTarget(actor2, player ? null : CompanionTarget(attacker), player);
					actor2.wildAngryTicks = actor.wildAngryTicks;
				}
			}
		}
	}

	public void NotifyAllayNoteBlock(Vector3 point)
	{
		foreach (Actor actor in actors)
		{
			if (actor.definition.id == "minecraft:allay" && actor.health != null && actor.health.IsAvailable && (actor.health.FeetPosition - point).sqrMagnitude <= 256f * motor.unitsPerBlock * motor.unitsPerBlock)
			{
				actor.allayNotePosition = point;
				actor.allayNoteTicks = 600;
			}
		}
	}

	private void UpdateWildMusic()
	{
		if (motor.WorldTickCount - wildMusicScan < 20)
		{
			return;
		}
		wildMusicScan = motor.WorldTickCount;
		wildMusicPositions.Clear();
		foreach (MinecraftPlacedBlock placedBlock in GetComponent<MinecraftBlockWorld>().PlacedBlocks)
		{
			if (placedBlock != null && placedBlock.blockId == "minecraft:jukebox")
			{
				MinecraftContainerBlock component = placedBlock.GetComponent<MinecraftContainerBlock>();
				if ((object)component != null && component.playing)
				{
					wildMusicPositions.Add(placedBlock.transform.position);
				}
			}
		}
	}

	private void SetArmadilloState(Actor a, string state)
	{
		if (!(a.armadilloState == state))
		{
			a.armadilloState = state;
			a.wildPoseStart = a.age;
			if (state != "scared")
			{
				WildUseSound(a, (state == "rolling") ? "roll" : ((state == "idle") ? "unroll_finish" : "unroll_start"));
			}
		}
	}

	private bool HasPandaBamboo(Actor a)
	{
		if (a.age - a.pandaBambooCheck < 20)
		{
			return a.pandaHasBamboo;
		}
		a.pandaBambooCheck = a.age;
		a.pandaHasBamboo = false;
		Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(a.health.FeetPosition);
		foreach (MinecraftPlacedBlock placedBlock in GetComponent<MinecraftBlockWorld>().PlacedBlocks)
		{
			if (placedBlock.blockId == "minecraft:bamboo" && Mathf.Abs(placedBlock.cell.x - vector3Int.x) < 8 && Mathf.Abs(placedBlock.cell.z - vector3Int.z) < 8 && placedBlock.cell.y >= vector3Int.y && placedBlock.cell.y < vector3Int.y + 3)
			{
				a.pandaHasBamboo = true;
				break;
			}
		}
		return a.pandaHasBamboo;
	}

	private void WildFly(Actor a, Vector3 target, float speed)
	{
		Vector3 vector = (target - a.health.FeetPosition) / motor.unitsPerBlock;
		if (vector.sqrMagnitude > 0.04f)
		{
			a.specialVelocity += vector.normalized * speed * 0.1f;
		}
		else
		{
			a.specialVelocity *= 0.8f;
		}
		MoveGhast(a);
		Vector3 specialVelocity = a.specialVelocity;
		specialVelocity.y = 0f;
		if (specialVelocity.sqrMagnitude > 0.0001f)
		{
			a.health.transform.rotation = Quaternion.RotateTowards(a.health.transform.rotation, Quaternion.LookRotation(specialVelocity), 30f);
		}
		a.body.rotation = Quaternion.identity;
		a.headYaw = 0f;
	}

	private Vector3 WildAirWander(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (--a.wildIdle <= 0 || (a.wildDestination - feetPosition).sqrMagnitude < 0.16f * unitsPerBlock * unitsPerBlock)
		{
			a.wildIdle = UnityEngine.Random.Range(40, 100);
			a.wildDestination = feetPosition + new Vector3(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(-6f, 6f)) * unitsPerBlock;
		}
		return a.wildDestination;
	}

	private MinecraftDroppedItem FindWildItem(Actor a, bool allay)
	{
		float num = (allay ? 1024 : 64);
		MinecraftDroppedItem result = null;
		float unitsPerBlock = motor.unitsPerBlock;
		foreach (MinecraftDroppedItem item in MinecraftDroppedItem.All)
		{
			if (!(item == null) && item.stack != null && !item.stack.IsEmpty && item.PickupDelayTicks <= 0 && (!allay || !(item.stack.id != a.wildHeld.id)))
			{
				float num2 = (item.transform.position - a.health.FeetPosition).sqrMagnitude / (unitsPerBlock * unitsPerBlock);
				if (num2 < num && Visible(a, item.transform.position))
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private void DropAllayCollected(Actor a)
	{
		if (!a.allayCollected.IsEmpty)
		{
			MinecraftDroppedItem.SpawnAt(inventory, a.allayCollected, a.health.FeetPosition, 60);
			a.allayCollected = new MinecraftItemStack();
		}
	}

	private void TickAllay(Actor a)
	{
		a.wildSitAmount = Mathf.MoveTowards(a.wildSitAmount, (!a.wildHeld.IsEmpty) ? 1 : 0, 0.2f);
		if (a.allayDuplicateCooldown > 0)
		{
			a.allayDuplicateCooldown--;
		}
		if (a.allayNoteTicks > 0)
		{
			a.allayNoteTicks--;
		}
		if (a.age % 10 == 0)
		{
			a.health.Heal(1f);
		}
		Vector3 vector = WildAirWander(a);
		float unitsPerBlock = motor.unitsPerBlock;
		if (a.allayOwner)
		{
			vector = ((a.allayNoteTicks > 0) ? (a.allayNotePosition + Vector3.up * unitsPerBlock) : (base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock));
			if (!a.wildHeld.IsEmpty && a.allayCollected.count < Math.Min(a.wildHeld.MaxStack, 64))
			{
				if (a.age % 10 == 0)
				{
					a.wildPickup = FindWildItem(a, allay: true);
				}
				if (a.wildPickup != null && !a.wildPickup.stack.IsEmpty)
				{
					vector = a.wildPickup.transform.position;
					if ((vector - a.health.FeetPosition).sqrMagnitude < unitsPerBlock * unitsPerBlock)
					{
						MinecraftItemStack minecraftItemStack = a.wildPickup.Take(Math.Min(a.wildHeld.MaxStack, 64) - a.allayCollected.count);
						if (!minecraftItemStack.IsEmpty)
						{
							if (a.allayCollected.IsEmpty)
							{
								a.allayCollected = minecraftItemStack;
							}
							else
							{
								a.allayCollected.count += minecraftItemStack.count;
							}
						}
						a.wildPickup = null;
						vector = ((a.allayNoteTicks > 0) ? a.allayNotePosition : base.transform.position);
					}
				}
			}
			if (!a.allayCollected.IsEmpty && (vector - a.health.FeetPosition).sqrMagnitude < 9f * unitsPerBlock * unitsPerBlock && a.wildPickup == null && a.age % 60 == 0)
			{
				DropAllayCollected(a);
				WildUseSound(a, "item_thrown");
			}
		}
		a.Goal = (a.wildDancing ? "dance" : (a.allayOwner ? "collect_and_return" : "float"));
		WildFly(a, vector, a.allayOwner ? 0.6f : 0.1f);
	}

	private void TickBee(Actor a)
	{
		if (TickBeeHive(a))
		{
			return;
		}
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		Vector3 vector = WildAirWander(a);
		if (a.beeStung && ++a.beeSinceSting % 5 == 0 && UnityEngine.Random.Range(0, Mathf.Clamp(1200 - a.beeSinceSting, 1, 1200)) == 0)
		{
			a.health.DamageByType(a.health.Health, null, "generic", playerSource: false);
		}
		Vector3 desired;
		if (a.HasPlayerTarget || a.mobTarget != null)
		{
			vector = (a.HasPlayerTarget ? (base.transform.position + Vector3.up * motor.EyeHeight * unitsPerBlock) : a.mobTarget.health.BodyBounds.center);
			a.Goal = "sting";
			if (!a.beeStung && (vector - feetPosition).sqrMagnitude < Mathf.Pow((a.definition.width * 2f + 0.6f) * unitsPerBlock, 2f) && Visible(a, vector) && (a.HasPlayerTarget ? combat.ReceiveNpcAttack(a.health, 2f) : a.mobTarget.health.DamageByType(2f, feetPosition, "sting", playerSource: false, a.health)))
			{
				int num = ((stats.difficulty == MinecraftPlayerStats.Difficulty.Hard) ? 360 : ((stats.difficulty == MinecraftPlayerStats.Difficulty.Normal) ? 200 : 0));
				if (num > 0)
				{
					if (a.HasPlayerTarget)
					{
						GetComponent<MinecraftPlayerEffects>().Give("poison", num, 0);
					}
					else
					{
						a.mobTarget.health.GiveEffect("poison", num, 0);
					}
				}
				a.beeStung = true;
				a.HasPlayerTarget = false;
				a.mobTarget = null;
				a.wildAngryTicks = 0;
				WildUseSound(a, "sting");
			}
		}
		else if (AnimalBreedGoal(a, out desired))
		{
			vector = feetPosition + desired * unitsPerBlock;
			a.Goal = "breed";
		}
		else if (HoldsFood(a) && (base.transform.position - feetPosition).sqrMagnitude < 100f * unitsPerBlock * unitsPerBlock)
		{
			vector = base.transform.position + Vector3.up * unitsPerBlock;
			a.Goal = "tempt";
		}
		else if (!a.beeNectar && !a.beeStung)
		{
			if (a.beeFlower == null && a.age % 100 == 0)
			{
				float num2 = 25f * unitsPerBlock * unitsPerBlock;
				foreach (MinecraftPlacedBlock placedBlock in GetComponent<MinecraftBlockWorld>().PlacedBlocks)
				{
					if (WildFood("minecraft:bee", placedBlock.blockId))
					{
						float sqrMagnitude = (placedBlock.transform.position - feetPosition).sqrMagnitude;
						if (sqrMagnitude < num2)
						{
							num2 = sqrMagnitude;
							a.beeFlower = placedBlock;
						}
					}
				}
			}
			if (a.beeFlower != null)
			{
				vector = a.beeFlower.transform.position + Vector3.up * 0.6f * unitsPerBlock;
				a.Goal = "pollinate";
				if ((vector - feetPosition).sqrMagnitude < 0.25f * unitsPerBlock * unitsPerBlock)
				{
					if (++a.beePollination > 400 && UnityEngine.Random.value < 0.2f)
					{
						a.beeNectar = true;
						a.beeFlower = null;
						a.beePollination = 0;
					}
					else if (a.beePollination % 60 == 0)
					{
						WildUseSound(a, "pollinate");
					}
				}
			}
		}
		a.wildStand = Mathf.MoveTowards(a.wildStand, ((a.HasPlayerTarget || a.mobTarget != null) && (vector - feetPosition).sqrMagnitude < 4f * unitsPerBlock * unitsPerBlock) ? 1 : 0, 0.2f);
		if (a.FluidDepth > 0.1f && a.age % 20 == 0)
		{
			a.health.DamageByType(1f, null, "drown", playerSource: false);
		}
		WildFly(a, vector, (a.HasPlayerTarget || a.mobTarget != null) ? 0.84f : 0.6f);
	}

	private void WildMelee(Actor a, Vector3 target)
	{
		if (a.attackCooldown > 0 || !Visible(a, target))
		{
			return;
		}
		bool num;
		if (!a.HasPlayerTarget)
		{
			if (a.mobTarget == null)
			{
				return;
			}
			num = WithinCompanionMelee(a, a.mobTarget.health);
		}
		else
		{
			num = WithinMeleeRange(a);
		}
		if (num)
		{
			bool num2 = (a.HasPlayerTarget ? combat.ReceiveNpcAttack(a.health, a.health.attackDamage) : a.mobTarget.health.DamageByType(a.health.attackDamage, a.health.FeetPosition, "mob_attack", playerSource: false, a.health));
			a.attackCooldown = 20;
			a.wildAttackTicks = 10;
			if (num2 && a.definition.id == "minecraft:panda" && VisiblePandaGene(a) != "aggressive")
			{
				a.HasPlayerTarget = false;
				a.mobTarget = null;
			}
		}
	}

	private bool TickWildPassive(Actor a)
	{
		if (!IsWildPassive(a.definition.id))
		{
			return false;
		}
		UpdateWildMusic();
		float scale = motor.unitsPerBlock;
		Vector3 feet = a.health.FeetPosition;
		string id = a.definition.id;
		if (!a.beeStored && a.age % 160 == 0 && UnityEngine.Random.value < 0.5f)
		{
			PlayWildVoice(a, "ambient");
		}
		a.wildStandOld = a.wildStand;
		a.wildSitOld = a.wildSitAmount;
		if (a.wildAttackTicks > 0)
		{
			a.wildAttackTicks--;
		}
		if (a.wildAngryTicks > 0)
		{
			a.wildAngryTicks--;
		}
		if (a.wildAngryTicks == 0 || manager.isCreative || manager.isSpectator || stats.IsDead)
		{
			a.HasPlayerTarget = false;
		}
		if (a.mobTarget != null && (a.mobTarget.health == null || !a.mobTarget.health.IsAvailable))
		{
			a.mobTarget = null;
		}
		a.wildDancing = (id == "minecraft:allay" || id == "minecraft:parrot") && wildMusicPositions.Any((Vector3 p) => (p - feet).sqrMagnitude < Mathf.Pow(((id == "minecraft:allay") ? 10f : 3.46f) * scale, 2f));
		if (id == "minecraft:allay")
		{
			TickAllay(a);
			return true;
		}
		if (id == "minecraft:bee")
		{
			TickBee(a);
			return true;
		}
		if (id == "minecraft:parrot")
		{
			if (TryParrotShoulder(a))
			{
				return true;
			}
			a.flapSpeed = Mathf.Clamp01(a.flapSpeed + (float)((!a.grounded && !a.health.IsMounted) ? 4 : (-1)) * 0.3f);
			if (!a.grounded && a.flapping < 1f)
			{
				a.flapping = 1f;
			}
			a.flapping *= 0.9f;
			a.flap += a.flapping * 2f;
			if (a.age % 400 == 0 && UnityEngine.Random.Range(0, 2) == 0)
			{
				List<Actor> list = actors.Where((Actor n) => n != a && n.definition.hostile && n.health != null && n.health.IsAvailable && (n.health.FeetPosition - feet).sqrMagnitude < 400f * scale * scale).ToList();
				if (list.Count > 0)
				{
					MinecraftAudio.PlayAt("entity.parrot.imitate." + list[UnityEngine.Random.Range(0, list.Count)].definition.id.Substring(10), feet, 0.7f, 1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f);
				}
			}
			if (a.wildSit)
			{
				a.Goal = "sit";
				CompanionMove(a, Vector3.zero, 0f, look: false);
			}
			else if (a.wildTamed && (base.transform.position - feet).sqrMagnitude < 9f * scale * scale)
			{
				a.Goal = "land_near_owner";
				CompanionMove(a, Direction(a, base.transform.position), 1f, look: false);
			}
			else
			{
				Vector3 target = ((a.wildTamed && !manager.isSpectator) ? (base.transform.position + Vector3.up * motor.EyeHeight * scale) : WildAirWander(a));
				a.Goal = (a.wildDancing ? "dance" : (a.wildTamed ? "follow_owner" : "fly"));
				WildFly(a, target, 0.4f);
			}
			return true;
		}
		if (id == "minecraft:armadillo")
		{
			if (!a.IsBaby && --a.armadilloScute <= 0)
			{
				if (MinecraftCommandRules.GetBool("mob_drops"))
				{
					Drop(a, "armadillo_scute", 1);
				}
				a.armadilloScute = UnityEngine.Random.Range(6000, 12000);
				WildUseSound(a, "scute_drop");
			}
			bool flag = !manager.isSpectator && motor.isSprinting && Mathf.Abs(base.transform.position.y - feet.y) < 2f * scale && (base.transform.position - feet).sqrMagnitude < 49f * scale * scale;
			if (a.age % 10 == 0 && !flag)
			{
				flag = actors.Any((Actor n) => n.health != null && n.health.IsAvailable && n.health.undead && Mathf.Abs(n.health.FeetPosition.y - feet.y) < 2f * scale && (n.health.FeetPosition - feet).sqrMagnitude < 49f * scale * scale);
			}
			if (flag)
			{
				a.armadilloFear = 80;
			}
			else if (a.armadilloFear > 0)
			{
				a.armadilloFear--;
			}
			if (a.FluidKind != null || a.health.IsMounted || MinecraftLeads.IsLeashed(a.health))
			{
				SetArmadilloState(a, "idle");
			}
			else if (a.armadilloFear > 0 && a.armadilloState == "idle")
			{
				SetArmadilloState(a, "rolling");
			}
			else if (a.armadilloState == "rolling" && a.age - a.wildPoseStart >= 10)
			{
				SetArmadilloState(a, "scared");
			}
			else if (a.armadilloFear == 0 && a.armadilloState == "scared")
			{
				SetArmadilloState(a, "unrolling");
			}
			else if (a.armadilloState == "unrolling" && a.age - a.wildPoseStart >= 30)
			{
				SetArmadilloState(a, "idle");
			}
			if (a.armadilloState != "idle")
			{
				a.Goal = "rolled_up";
				CompanionMove(a, Vector3.zero, 0f, look: false);
				return true;
			}
		}
		if (id == "minecraft:polar_bear" && !a.IsBaby && !manager.isCreative && !manager.isSpectator && !stats.IsDead && (base.transform.position - feet).sqrMagnitude < 36f * scale * scale && actors.Any((Actor n) => n != a && n.definition.id == id && n.IsBaby && n.health != null && n.health.IsAvailable && (n.health.FeetPosition - feet).sqrMagnitude < 64f * scale * scale))
		{
			a.HasPlayerTarget = true;
			a.wildAngryTicks = 400;
		}
		Vector3 desired = Vector3.zero;
		float speed = 1f;
		bool lookAtPlayer = false;
		bool selectorTick = (a.age & 1) == 0;
		if (id == "minecraft:fox")
		{
			TickFox(a);
			if (TickFoxHunting(a))
			{
				return true;
			}
		}
		if (id == "minecraft:panda")
		{
			TickPanda(a);
		}
		if ((a.HasPlayerTarget || a.mobTarget != null) && (!(id == "minecraft:fox") || !FoxAvoidsPlayer(a)))
		{
			Vector3 vector = (a.HasPlayerTarget ? base.transform.position : a.mobTarget.health.FeetPosition);
			desired = Direction(a, vector);
			speed = ((id == "minecraft:polar_bear") ? 1.25f : 1.2f);
			a.Goal = "attack";
			WildMelee(a, vector + Vector3.up * 0.5f * scale);
			if (id == "minecraft:polar_bear")
			{
				a.wildStand = Mathf.MoveTowards(a.wildStand, ((vector - feet).sqrMagnitude < 13f * scale * scale && a.attackCooldown <= 10) ? 1 : 0, 0.1666667f);
				if (a.bearWarning > 0)
				{
					a.bearWarning--;
				}
				if (a.wildStand > 0f && a.bearWarning <= 0)
				{
					WildUseSound(a, "warning");
					a.bearWarning = 40;
				}
			}
		}
		else if (a.wildSleeping || a.wildSit)
		{
			a.Goal = (a.wildSleeping ? "sleep" : "sit");
			a.wildStand = Mathf.MoveTowards(a.wildStand, 0f, 0.1666667f);
		}
		else if (id == "minecraft:fox" && !a.foxTrusted && !manager.isSpectator && !manager.isCreative && !motor.isSneaking && (base.transform.position - feet).sqrMagnitude < 256f * scale * scale)
		{
			desired = CompanionAvoid(a, base.transform.position);
			speed = (((base.transform.position - feet).sqrMagnitude < 49f * scale * scale) ? 1.6f : 1.4f);
		}
		else
		{
			if (id == "minecraft:fox" && TickFoxBerries(a))
			{
				return true;
			}
			if (a.wildPickup != null && !a.wildPickup.stack.IsEmpty)
			{
				desired = Direction(a, a.wildPickup.transform.position);
				if ((a.wildPickup.transform.position - feet).sqrMagnitude < 2f * scale * scale)
				{
					a.wildHeld = a.wildPickup.Take(1);
					a.wildPickup = null;
					a.wildEatTicks = ((id == "minecraft:panda") ? 80 : 600);
				}
			}
			else
			{
				int animalLoveTicks = a.animalLoveTicks;
				if (id == "minecraft:panda" && animalLoveTicks > 0 && !HasPandaBamboo(a))
				{
					a.animalLoveTicks = 0;
					if (a.age % 600 == 0)
					{
						WildUseSound(a, "cant_breed");
					}
				}
				desired = PassiveGoals(a, selectorTick, (base.transform.position - feet).magnitude / scale, out speed, out lookAtPlayer);
				a.animalLoveTicks = animalLoveTicks;
			}
		}
		if (id == "minecraft:panda" && VisiblePandaGene(a) == "lazy")
		{
			speed *= 0.46666664f;
		}
		a.wildSitAmount = Mathf.MoveTowards(a.wildSitAmount, a.wildSit ? 1 : 0, 0.15f);
		CompanionMove(a, desired, speed, lookAtPlayer);
		return true;
	}

	private void TickFox(Actor a)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		Vector3 feetPosition = a.health.FeetPosition;
		if (a.wildHeld.IsEmpty && a.age % 20 == 0)
		{
			a.wildPickup = FindWildItem(a, allay: false);
		}
		if (!a.wildHeld.IsEmpty)
		{
			if (a.wildEatTicks > 0)
			{
				a.wildEatTicks--;
			}
			MinecraftItemDefinition definition = a.wildHeld.Definition;
			if (definition != null && definition.edible && a.mobTarget == null && a.grounded && !a.wildSleeping)
			{
				if (a.wildEatTicks <= 0)
				{
					a.wildHeld = new MinecraftItemStack();
					WildUseSound(a, "eat");
				}
				else if (a.wildEatTicks < 40 && UnityEngine.Random.value < 0.1f)
				{
					WildUseSound(a, "eat");
				}
			}
		}
		if (a.age % 40 == 0 && a.mobTarget == null && !a.wildSleeping)
		{
			float num = 256f * unitsPerBlock * unitsPerBlock;
			foreach (Actor actor in actors)
			{
				if (actor == a || actor.health == null || !actor.health.IsAvailable)
				{
					continue;
				}
				string id = actor.definition.id;
				if (!(id != "minecraft:chicken") || !(id != "minecraft:rabbit") || !(id != "minecraft:cod") || !(id != "minecraft:salmon"))
				{
					float sqrMagnitude = (actor.health.FeetPosition - feetPosition).sqrMagnitude;
					if (sqrMagnitude < num && Visible(a, actor.health.BodyBounds.center))
					{
						num = sqrMagnitude;
						a.mobTarget = actor;
					}
				}
			}
		}
		if (a.mobTarget != null || a.health.LastDamageAge <= 40 || !((base.transform.position - feetPosition).sqrMagnitude > 144f * unitsPerBlock * unitsPerBlock))
		{
			a.wildSleeping = false;
		}
		else if (a.grounded && a.age % 100 == 0 && UnityEngine.Random.Range(0, 20) == 0)
		{
			a.wildSleeping = true;
		}
	}

	private void TickPanda(Actor a)
	{
		if (a.wildEatTicks > 0)
		{
			a.wildSit = true;
			if (a.wildEatTicks % 5 == 0)
			{
				WildUseSound(a, "eat");
			}
			if (--a.wildEatTicks == 0)
			{
				a.wildHeld = new MinecraftItemStack();
				a.wildSit = false;
			}
		}
		if (a.IsBaby && a.age % 20 == 0 && UnityEngine.Random.Range(0, (VisiblePandaGene(a) == "weak") ? 50 : 500) == 0)
		{
			a.wildAttackTicks = 20;
			WildUseSound(a, "pre_sneeze");
		}
		if (a.IsBaby && a.wildAttackTicks == 1)
		{
			WildUseSound(a, "sneeze");
			if (UnityEngine.Random.Range(0, 700) == 0)
			{
				Drop(a, "slime_ball", 1);
			}
		}
		if (!a.IsBaby && a.age % 80 == 0 && a.wildHeld.IsEmpty && a.animalLoveTicks == 0 && a.mobTarget == null && !a.HasPlayerTarget)
		{
			MinecraftDroppedItem minecraftDroppedItem = FindWildItem(a, allay: false);
			if (minecraftDroppedItem != null && (minecraftDroppedItem.stack.id == "minecraft:bamboo" || minecraftDroppedItem.stack.id == "minecraft:cake"))
			{
				a.wildPickup = minecraftDroppedItem;
			}
		}
	}

	private void OnWildPassiveOffspring(Actor a, Actor partner, Actor baby)
	{
		if (baby.definition.id == "minecraft:fox")
		{
			baby.wildVariant = ((UnityEngine.Random.value < 0.5f) ? a.wildVariant : partner.wildVariant);
			baby.foxTrusted = true;
		}
		else if (baby.definition.id == "minecraft:panda")
		{
			baby.wildVariant = ((UnityEngine.Random.value < 0.5f) ? a.wildVariant : a.pandaHiddenGene);
			baby.pandaHiddenGene = ((UnityEngine.Random.value < 0.5f) ? partner.wildVariant : partner.pandaHiddenGene);
			if (UnityEngine.Random.Range(0, 32) == 0)
			{
				baby.wildVariant = RandomPandaGene();
			}
			if (UnityEngine.Random.Range(0, 32) == 0)
			{
				baby.pandaHiddenGene = RandomPandaGene();
			}
			ApplyPandaAttributes(baby);
		}
	}

	private void DropWildPassiveEquipment(Actor a)
	{
		if (a.dolphinToy != null && !a.dolphinToy.IsEmpty)
		{
			MinecraftDroppedItem.SpawnAt(inventory, a.dolphinToy, a.health.FeetPosition);
			a.dolphinToy = null;
		}
		if (!a.wildHeld.IsEmpty)
		{
			MinecraftDroppedItem.SpawnAt(inventory, a.wildHeld, a.health.FeetPosition);
			a.wildHeld = new MinecraftItemStack();
		}
		DropAllayCollected(a);
	}

	private bool DropWildPassiveLoot(Actor a)
	{
		if (!IsWildPassive(a.definition.id) && a.definition.id != "minecraft:sniffer")
		{
			return false;
		}
		int num = (a.health.RecentlyHitByPlayer ? inventory.Held.GetEnchantment("looting") : 0);
		int num2 = Mathf.RoundToInt(UnityEngine.Random.value * (float)num);
		if (a.definition.id == "minecraft:panda")
		{
			Drop(a, "bamboo", 1);
		}
		else if (a.definition.id == "minecraft:parrot")
		{
			Drop(a, "feather", UnityEngine.Random.Range(1, 3) + num2);
		}
		else if (a.definition.id == "minecraft:polar_bear")
		{
			Drop(a, (a.health.IsBurning ? "cooked_" : "") + ((UnityEngine.Random.Range(0, 4) == 0) ? "salmon" : "cod"), UnityEngine.Random.Range(0, 3) + num2);
		}
		return true;
	}

	public static int EggHatchCount(int firstRoll, int secondRoll)
	{
		if (firstRoll != 0)
		{
			return 0;
		}
		if (secondRoll != 0)
		{
			return 1;
		}
		return 4;
	}

	public static DVec EggTickVelocity(DVec velocity, bool inWater)
	{
		return (velocity - new DVec(0.0, 0.03, 0.0)) * (inWater ? 0.800000011920929 : 0.9900000095367432);
	}

	public bool ThrowEgg(int slot)
	{
		if (!active || manager.InputBlocked || manager.isSpectator || slot < 0 || slot >= inventory.slots.Length)
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = inventory.slots[slot];
		if (minecraftItemStack == null || minecraftItemStack.IsEmpty || (!(minecraftItemStack.id == "minecraft:egg") && !(minecraftItemStack.id == "minecraft:brown_egg") && !(minecraftItemStack.id == "minecraft:blue_egg")))
		{
			return false;
		}
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		Vector3 normalized = ray.direction.normalized;
		DVec dVec = new DVec(normalized.x, normalized.y, normalized.z) + new DVec(Triangle(), Triangle(), Triangle()) * 0.0172275;
		DVec dVec2 = ((motor.Simulation != null) ? motor.Simulation.velocity : default(DVec));
		if (motor.isGrounded)
		{
			dVec2.y = 0.0;
		}
		SpawnEggProjectile(ray.origin - Vector3.up * 0.1f * motor.unitsPerBlock, dVec * 1.5 + dVec2, minecraftItemStack, playerOwned: true);
		MinecraftAudio.PlayAt("entity.egg.throw", base.transform.position, 0.5f, 0.4f / (UnityEngine.Random.value * 0.4f + 0.8f));
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		return true;
	}

	public EggProjectile SpawnEggProjectile(Vector3 worldPosition, DVec velocity, MinecraftItemStack item, bool playerOwned = false)
	{
		if (!active)
		{
			throw new MinecraftCommandException("Egg projectiles are available only in Minecraft mode");
		}
		GameObject go = new GameObject("Minecraft thrown egg");
		go.transform.SetParent(root.transform, worldPositionStays: false);
		go.transform.position = worldPosition;
		Transform transform = new GameObject("Source egg item").transform;
		transform.SetParent(go.transform, worldPositionStays: false);
		transform.localPosition = Vector3.up * 0.125f * motor.unitsPerBlock;
		transform.localScale = Vector3.one * 0.5f * motor.unitsPerBlock;
		Texture2D texture2D = MinecraftItemTintTextures.Texture(item) ?? (MinecraftItemRegistry.WorldSprite(item) as Texture2D);
		if (texture2D != null)
		{
			if (!eggMeshes.TryGetValue(item.id, out var value) || value == null)
			{
				value = MinecraftHeldItemView.BuildMesh(texture2D);
				if (value != null)
				{
					eggMeshes[item.id] = value;
				}
			}
			if (value != null)
			{
				if (!eggMaterials.TryGetValue(item.id, out var value2) || value2 == null)
				{
					value2 = new Material(Resources.Load<Shader>("MinecraftEntity"))
					{
						name = "Thrown " + item.id
					};
					eggMaterials[item.id] = value2;
				}
				value2.mainTexture = texture2D;
				transform.gameObject.AddComponent<MeshFilter>().sharedMesh = value;
				transform.gameObject.AddComponent<MeshRenderer>().sharedMaterial = value2;
			}
		}
		EggProjectile egg = new EggProjectile
		{
			visual = go,
			position = motor.ToBlocks(worldPosition),
			previousPosition = motor.ToBlocks(worldPosition),
			velocity = velocity,
			item = item.Clone(),
			playerOwned = playerOwned,
			leftOwner = !playerOwned
		};
		egg.item.count = 1;
		eggs.Add(egg);
		MinecraftCommandEntity.Register(go, "minecraft:egg", "Egg", 0.25f, () => motor.ToWorld(egg.position), delegate(Vector3 p)
		{
			egg.position = (egg.previousPosition = motor.ToBlocks(p));
			go.transform.position = p;
		}, delegate
		{
			RemoveEgg(egg);
		});
		MinecraftSculk.Emit(3, worldPosition, playerOwned, sneaking: false, null, projectile: true);
		return egg;
	}

	public void RemoveEgg(EggProjectile egg)
	{
		if (egg != null)
		{
			eggs.Remove(egg);
			if (egg.visual != null)
			{
				egg.visual.SetActive(value: false);
				UnityEngine.Object.Destroy(egg.visual);
			}
		}
	}

	private void ClearEggs()
	{
		EggProjectile[] array = eggs.ToArray();
		foreach (EggProjectile egg in array)
		{
			RemoveEgg(egg);
		}
	}

	public int HatchEgg(EggProjectile egg, int firstRoll, int secondRoll)
	{
		int num = EggHatchCount(firstRoll, secondRoll);
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (actors.Count((Actor a) => a.health != null && !a.health.IsDead) >= 256)
			{
				break;
			}
			DVec? dVec = FindResizedFeet(egg.position, Vector2.zero, new Vector2(0.3f, 0.4f));
			if (!dVec.HasValue)
			{
				break;
			}
			string chickenVariant = ((egg.item.id == "minecraft:blue_egg") ? "cold" : ((egg.item.id == "minecraft:brown_egg") ? "warm" : "temperate"));
			GameObject go = Summon("minecraft:chicken", motor.ToWorld(dVec.Value), initialize: false, chickenVariant);
			SetBaby(actors.First((Actor a) => a.health.gameObject == go), baby: true);
			num2++;
		}
		return num2;
	}

	private void TickEggs()
	{
		for (int num = eggs.Count - 1; num >= 0; num--)
		{
			EggProjectile eggProjectile = eggs[num];
			if (eggProjectile.visual == null)
			{
				eggs.RemoveAt(num);
			}
			else
			{
				eggProjectile.ticks++;
				eggProjectile.previousPosition = eggProjectile.position;
				Vector3 point = motor.ToWorld(eggProjectile.position);
				MinecraftFluids component = GetComponent<MinecraftFluids>();
				bool inWater = ((object)component != null && component.TouchingWater(new DBox(eggProjectile.position - new DVec(0.125, 0.0, 0.125), eggProjectile.position + new DVec(0.125, 0.25, 0.125)))) || MinecraftEnvironmentVolume.Active.Any((MinecraftEnvironmentVolume v) => v != null && v.kind == MinecraftEnvironmentVolume.Kind.Water && v.Volume.bounds.Contains(point));
				eggProjectile.velocity = EggTickVelocity(eggProjectile.velocity, inWater);
				Vector3 vector = motor.ToWorld(eggProjectile.velocity);
				float num2 = vector.magnitude;
				Ray ray = new Ray(point, vector.normalized);
				bool flag = false;
				MinecraftNpcHealth minecraftNpcHealth = null;
				bool flag2 = false;
				RaycastHit nearest = default(RaycastHit);
				if (MinecraftLargeFireball.RaycastSolid(motor, ray, num2, out nearest))
				{
					num2 = nearest.distance;
					flag = true;
				}
				float amount = Mathf.Clamp((float)(eggProjectile.ticks - 3) / 20f, 0f, 0.3f) * 2f * motor.unitsPerBlock;
				foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
				{
					if (!(item == null) && item.IsAvailable && !item.IsDead)
					{
						Bounds bodyBounds = item.BodyBounds;
						bodyBounds.Expand(amount);
						if (bodyBounds.IntersectRay(ray, out var distance) && distance <= num2)
						{
							num2 = distance;
							minecraftNpcHealth = item;
							flag = true;
						}
					}
				}
				Bounds bounds = PlayerBounds();
				Bounds bounds2 = bounds;
				bounds2.Expand(0.6f * motor.unitsPerBlock);
				if (!bounds2.Contains(point))
				{
					eggProjectile.leftOwner = true;
				}
				if (eggProjectile.leftOwner && !manager.isSpectator && !manager.isCreative && !stats.IsDead)
				{
					bounds.Expand(amount);
					if (bounds.IntersectRay(ray, out var distance2) && distance2 <= num2)
					{
						num2 = distance2;
						flag2 = true;
						minecraftNpcHealth = null;
						flag = true;
					}
				}
				MinecraftPaintings component2 = GetComponent<MinecraftPaintings>();
				float distance3 = num2;
				MinecraftPaintings.Painting painting = component2?.FindProjectileTarget(ray, num2, out distance3);
				if (painting != null)
				{
					num2 = distance3;
					minecraftNpcHealth = null;
					flag2 = false;
					flag = true;
				}
				MinecraftItemFrames component3 = GetComponent<MinecraftItemFrames>();
				float distance4 = num2;
				MinecraftItemFrames.Frame frame = component3?.FindProjectileTarget(ray, num2, out distance4);
				if (frame != null)
				{
					num2 = distance4;
					painting = null;
					minecraftNpcHealth = null;
					flag2 = false;
					flag = true;
				}
				MinecraftEndCrystals component4 = GetComponent<MinecraftEndCrystals>();
				float distance5 = num2;
				MinecraftEndCrystals.Crystal crystal = component4?.FindProjectileTarget(ray, num2, out distance5);
				if (crystal != null)
				{
					num2 = distance5;
					frame = null;
					painting = null;
					minecraftNpcHealth = null;
					flag2 = false;
					flag = true;
				}
				Vector3 deflectorAim = ((eggProjectile.playerOwned && manager.minecraftCamera != null) ? manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay().direction : ray.direction);
				if (TryDeflectFireballByProjectile(ray, num2, deflectorAim, eggProjectile.playerOwned, null, out var distance6))
				{
					num2 = distance6;
					minecraftNpcHealth = null;
					flag2 = false;
					painting = null;
					frame = null;
					crystal = null;
					flag = true;
					nearest = default(RaycastHit);
				}
				eggProjectile.position += eggProjectile.velocity * ((vector.magnitude > 0f) ? (num2 / vector.magnitude) : 1f);
				eggProjectile.visual.transform.position = motor.ToWorld(eggProjectile.position);
				if (flag && minecraftNpcHealth != null && minecraftNpcHealth.EntityId == "minecraft:breeze")
				{
					if (eggProjectile.lastDeflectedBy != minecraftNpcHealth)
					{
						eggProjectile.lastDeflectedBy = minecraftNpcHealth;
						eggProjectile.velocity *= -0.5;
						MinecraftAudio.PlayAt("entity.breeze.deflect", eggProjectile.visual.transform.position);
					}
				}
				else if (flag)
				{
					MinecraftSculk.Emit(2, motor.ToWorld(eggProjectile.position), eggProjectile.playerOwned, sneaking: false, null, projectile: true);
					if (crystal != null)
					{
						component4.DamageCrystal(crystal, explosion: false, null, eggProjectile.playerOwned, eggProjectile.playerOwned && manager.isCreative);
					}
					else if (frame != null)
					{
						component3.DamageFrame(frame, eggProjectile.playerOwned && manager.isCreative);
					}
					else if (painting != null)
					{
						component2.DamagePainting(painting, eggProjectile.playerOwned && manager.isCreative);
					}
					else if (minecraftNpcHealth != null)
					{
						if (minecraftNpcHealth.DamageByType(0f, point, "minecraft:thrown", eggProjectile.playerOwned) && eggProjectile.playerOwned)
						{
							GetComponent<MinecraftCombat>()?.NotifyPlayerAttack(minecraftNpcHealth);
						}
					}
					else if (flag2)
					{
						MinecraftDeathMessageContext.Record("minecraft:thrown", (!eggProjectile.playerOwned) ? null : MinecraftChatSystem.Instance?.playerName, "Egg");
						stats.DamageByType(0f, "minecraft:thrown", point);
					}
					else if (nearest.collider != null)
					{
						GetComponent<MinecraftDecorations>()?.ProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), nearest.point, nearest.normal);
						GetComponent<MinecraftContainers>()?.PotProjectileHit(nearest.collider.GetComponentInParent<MinecraftPlacedBlock>(), mob: false, "minecraft:egg", eggProjectile.item, eggProjectile.playerOwned);
					}
					int num3 = UnityEngine.Random.Range(0, 8);
					HatchEgg(eggProjectile, num3, (num3 != 0) ? 1 : UnityEngine.Random.Range(0, 32));
					SpawnEggParticles(eggProjectile);
					RemoveEgg(eggProjectile);
				}
				else if (eggProjectile.position.y < -128.0)
				{
					RemoveEgg(eggProjectile);
				}
			}
		}
	}

	private void SpawnEggParticles(EggProjectile egg)
	{
		MinecraftThrowableParticles.ItemBreak(motor.ToWorld(egg.position), egg.item);
	}

	private void RenderEggs()
	{
		if (!active || manager == null || manager.minecraftCamera == null)
		{
			return;
		}
		Transform transform = manager.minecraftCamera.transform;
		foreach (EggProjectile egg in eggs)
		{
			if (egg.visual != null)
			{
				egg.visual.transform.position = Vector3.Lerp(motor.ToWorld(egg.previousPosition), motor.ToWorld(egg.position), motor.RenderAlpha);
				egg.visual.transform.rotation = transform.rotation;
			}
		}
	}
}
