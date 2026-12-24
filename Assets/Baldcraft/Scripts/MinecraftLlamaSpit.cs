using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftLlamaSpit : MonoBehaviour
{
	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftNpcHealth owner;

	private MinecraftNpcHealth lastDeflectedBy;

	private DVec position;

	private DVec old;

	private DVec velocity;

	private int lastTick;

	private int age;

	private Transform appearance;

	private bool leftOwner;

	private static Mesh sourceMesh;

	public void Initialize(MinecraftIntegrationManager integration, MinecraftNpcHealth shooter, Vector3 at, Vector3 motion)
	{
		manager = integration;
		motor = manager.minecraftController;
		owner = shooter;
		position = (old = motor.ToBlocks(at));
		velocity = new DVec(motion.x, motion.y, motion.z);
		base.transform.position = at;
		lastTick = motor.WorldTickCount;
		MinecraftEntityModels.Model model = MinecraftEntityModels.Get("llama_spit");
		if (sourceMesh == null && model != null)
		{
			MinecraftEntityModels.Part[] parts = model.parts;
			foreach (MinecraftEntityModels.Part part in parts)
			{
				if (part.cubes.Length != 0)
				{
					sourceMesh = MinecraftEntityModels.Build(model, part);
					break;
				}
			}
		}
		appearance = new GameObject("26.3 LlamaSpitModel").transform;
		appearance.SetParent(base.transform, worldPositionStays: false);
		appearance.localScale = Vector3.one * motor.unitsPerBlock;
		appearance.localPosition = Vector3.up * 0.15f * motor.unitsPerBlock;
		appearance.gameObject.AddComponent<MeshFilter>().sharedMesh = sourceMesh;
		appearance.gameObject.AddComponent<MeshRenderer>().sharedMaterial = MinecraftEntityModels.Material("llama_spit");
		MinecraftSculk.Emit(3, at, player: false, sneaking: false, owner, projectile: true);
	}

	private void Update()
	{
		if (manager == null || motor == null || motor.Simulation == null)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			if (manager.WorldPaused)
			{
				return;
			}
			int worldTickCount = motor.WorldTickCount;
			while (lastTick < worldTickCount)
			{
				lastTick++;
				if (!Tick())
				{
					return;
				}
			}
			base.transform.position = Vector3.Lerp(motor.ToWorld(old), motor.ToWorld(position), motor.RenderAlpha);
			Vector3 vector = motor.ToWorld(velocity);
			float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			float num2 = Mathf.Atan2(vector.y, new Vector2(vector.x, vector.z).magnitude) * 57.29578f;
			appearance.rotation = Quaternion.Euler(0f, num - 90f, 0f) * Quaternion.Euler(0f, 0f, 0f - num2);
		}
	}

	private bool Tick()
	{
		old = position;
		Vector3 vector = motor.ToWorld(position);
		Vector3 vector2 = motor.ToWorld(velocity);
		float magnitude = vector2.magnitude;
		float num = magnitude;
		Ray ray = new Ray(vector, (magnitude > 0f) ? (vector2 / magnitude) : Vector3.forward);
		RaycastHit nearest;
		bool flag = MinecraftLargeFireball.RaycastSolid(motor, ray, magnitude, out nearest);
		if (flag)
		{
			num = nearest.distance;
		}
		MinecraftNpcHealth minecraftNpcHealth = null;
		bool flag2 = false;
		if (owner == null || !owner.BodyBounds.Contains(vector))
		{
			leftOwner = true;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && (item != owner || leftOwner) && item.IntersectAttackRay(ray, 0.15f * motor.unitsPerBlock, out var distance) && distance < num)
			{
				minecraftNpcHealth = item;
				num = distance;
				flag = false;
			}
		}
		MinecraftPlayerStats component = manager.GetComponent<MinecraftPlayerStats>();
		if (!manager.isCreative && !manager.isSpectator && !component.IsDead)
		{
			float num2 = (float)motor.Simulation.Height;
			Bounds bounds = new Bounds(manager.transform.position + Vector3.up * num2 * 0.5f * motor.unitsPerBlock, new Vector3(0.6f, num2, 0.6f) * motor.unitsPerBlock);
			bounds.Expand(0.3f * motor.unitsPerBlock);
			float distance2;
			float num3 = (bounds.Contains(vector) ? 0f : (bounds.IntersectRay(ray, out distance2) ? distance2 : float.PositiveInfinity));
			if (num3 < num)
			{
				minecraftNpcHealth = null;
				flag2 = true;
				num = num3;
				flag = false;
			}
		}
		MinecraftPaintings component2 = manager.GetComponent<MinecraftPaintings>();
		float distance3 = num;
		MinecraftPaintings.Painting painting = component2?.FindProjectileTarget(ray, num, out distance3);
		if (painting != null)
		{
			num = distance3;
			minecraftNpcHealth = null;
			flag2 = false;
			flag = false;
		}
		MinecraftItemFrames component3 = manager.GetComponent<MinecraftItemFrames>();
		float distance4 = num;
		MinecraftItemFrames.Frame frame = component3?.FindProjectileTarget(ray, num, out distance4);
		if (frame != null)
		{
			num = distance4;
			painting = null;
			minecraftNpcHealth = null;
			flag2 = false;
			flag = false;
		}
		MinecraftEndCrystals component4 = manager.GetComponent<MinecraftEndCrystals>();
		float distance5 = num;
		MinecraftEndCrystals.Crystal crystal = component4?.FindProjectileTarget(ray, num, out distance5);
		if (crystal != null)
		{
			num = distance5;
			frame = null;
			painting = null;
			minecraftNpcHealth = null;
			flag2 = false;
			flag = false;
		}
		if (minecraftNpcHealth != null && minecraftNpcHealth.EntityId == "minecraft:breeze")
		{
			if (lastDeflectedBy != minecraftNpcHealth)
			{
				lastDeflectedBy = minecraftNpcHealth;
				MinecraftAudio.PlayAt("entity.breeze.deflect", ray.GetPoint(num));
			}
		}
		else if (crystal != null && owner != null)
		{
			component4.DamageCrystal(crystal, explosion: false, owner, player: false);
		}
		else if (frame != null && owner != null)
		{
			component3.DamageFrame(frame, creative: false, mob: true);
		}
		else if (painting != null && owner != null)
		{
			component2.DamagePainting(painting, creative: false, mob: true);
		}
		else if (minecraftNpcHealth != null && owner != null)
		{
			minecraftNpcHealth.DamageByType(1f, vector, "spit", playerSource: false, owner);
		}
		else if (flag2 && owner != null)
		{
			MinecraftDeathMessageContext.Record("minecraft:spit", owner.DisplayName, "Llama Spit");
			component.DamageByType(1f, "spit", vector, livingNonPlayerSource: true);
		}
		if (flag)
		{
			MinecraftSculk.Emit(2, nearest.point, player: false, sneaking: false, owner, projectile: true);
			Object.Destroy(base.gameObject);
			return false;
		}
		position += velocity;
		velocity *= 0.99;
		velocity.y -= 0.06;
		age++;
		MinecraftFluids component5 = manager.GetComponent<MinecraftFluids>();
		Vector3Int cell = MinecraftBlockWorld.WorldCell(motor.ToWorld(position));
		if (position.y < -128.0 || age > 1200 || (component5 != null && component5.At(cell).kind == "minecraft:water" && position.y < (double)((float)cell.y + component5.Height(cell))))
		{
			Object.Destroy(base.gameObject);
			return false;
		}
		return true;
	}
}
