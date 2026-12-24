using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public class MinecraftExperienceOrb : MonoBehaviour
{
	private MinecraftCombat owner;

	private MinecraftPlayerController motor;

	private DVec position;

	private DVec velocity;

	private Vector3 oldPosition;

	private int value;

	private int age;

	private bool collected;

	private Material material;

	private readonly List<DBox> shapes = new List<DBox>();

	public static MinecraftExperienceOrb Spawn(MinecraftCombat owner, Vector3 worldPosition, int value)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		gameObject.name = "Minecraft experience orb";
		Collider component = gameObject.GetComponent<Collider>();
		component.enabled = false;
		UnityEngine.Object.Destroy(component);
		MinecraftExperienceOrb minecraftExperienceOrb = gameObject.AddComponent<MinecraftExperienceOrb>();
		minecraftExperienceOrb.owner = owner;
		minecraftExperienceOrb.motor = owner.GetComponent<MinecraftPlayerController>();
		minecraftExperienceOrb.value = value;
		minecraftExperienceOrb.position = minecraftExperienceOrb.motor.ToBlocks(worldPosition);
		minecraftExperienceOrb.velocity = new DVec(((double)UnityEngine.Random.value * 0.2 - 0.1) * 2.0, (double)UnityEngine.Random.value * 0.4, ((double)UnityEngine.Random.value * 0.2 - 0.1) * 2.0);
		Vector3 vector2 = (gameObject.transform.position = worldPosition);
		minecraftExperienceOrb.oldPosition = vector2;
		gameObject.transform.localScale = Vector3.one * 0.25f * minecraftExperienceOrb.motor.unitsPerBlock;
		minecraftExperienceOrb.material = new Material(Shader.Find("Unlit/Color"));
		minecraftExperienceOrb.material.color = new Color(0.55f, 1f, 0.1f);
		gameObject.GetComponent<Renderer>().sharedMaterial = minecraftExperienceOrb.material;
		return minecraftExperienceOrb;
	}

	public void Tick()
	{
		if (collected)
		{
			return;
		}
		if (owner == null || motor == null || !motor.isActive || ++age >= 6000)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		oldPosition = motor.ToWorld(position);
		velocity.y -= 0.03;
		bool num = !owner.GetComponent<MinecraftIntegrationManager>().isSpectator && !owner.GetComponent<MinecraftPlayerStats>().IsDead;
		DVec dVec = motor.ToBlocks(owner.transform.position);
		DVec dVec2 = dVec + new DVec(0.0, (double)motor.EyeHeight / 2.0, 0.0) - position;
		double num2 = Math.Sqrt(dVec2.LengthSquared);
		if (num && (dVec - position).LengthSquared <= 64.0 && num2 > 1E-07)
		{
			double num3 = 1.0 - num2 / 8.0;
			velocity += dVec2 * (num3 * num3 * 0.1 / num2);
		}
		DBox box = new DBox(position + new DVec(-0.25, 0.0, -0.25), position + new DVec(0.25, 0.5, 0.25));
		shapes.Clear();
		motor.World.GetShapes(box.Expand(velocity), shapes);
		DVec dVec3 = MinecraftPhysics.Resolve(box, velocity, shapes);
		position += dVec3;
		bool flag = dVec3.y != velocity.y && velocity.y < 0.0;
		double y = velocity.y;
		if (dVec3.x != velocity.x)
		{
			velocity.x = 0.0;
		}
		if (dVec3.z != velocity.z)
		{
			velocity.z = 0.0;
		}
		if (dVec3.y != velocity.y)
		{
			velocity.y = 0.0;
		}
		velocity *= (flag ? 0.5880000591278076 : 0.9800000190734863);
		if (flag && y < -0.03)
		{
			velocity.y = (0.0 - y) * 0.4;
		}
		if (num && Math.Abs(position.x - dVec.x) <= 1.55 && Math.Abs(position.z - dVec.z) <= 1.55 && position.y <= dVec.y + motor.Simulation.Height + 0.5 && position.y + 0.5 >= dVec.y - 0.5 && owner.TryCollectExperience(value))
		{
			collected = true;
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public static int OrbValue(int maximum)
	{
		int[] array = new int[11]
		{
			2477, 1237, 617, 307, 149, 73, 37, 17, 7, 3,
			1
		};
		foreach (int num in array)
		{
			if (maximum >= num)
			{
				return num;
			}
		}
		return 0;
	}

	public static int RepairWithExperience(MinecraftInventory inventory, int amount)
	{
		List<MinecraftItemStack> list = new List<MinecraftItemStack>();
		while (amount > 0)
		{
			list.Clear();
			for (int i = 0; i < inventory.slots.Length; i++)
			{
				if (i == inventory.selected || i >= 36)
				{
					MinecraftItemStack minecraftItemStack = inventory.slots[i];
					if (!minecraftItemStack.IsEmpty && minecraftItemStack.damage > 0 && minecraftItemStack.GetEnchantment("mending") > 0)
					{
						list.Add(minecraftItemStack);
					}
				}
			}
			if (list.Count == 0)
			{
				break;
			}
			MinecraftItemStack minecraftItemStack2 = list[UnityEngine.Random.Range(0, list.Count)];
			int num = amount * 2;
			int num2 = Math.Min(num, minecraftItemStack2.damage);
			minecraftItemStack2.damage -= num2;
			amount -= num2 * amount / num;
			inventory.NotifyChanged();
		}
		return amount;
	}

	private void LateUpdate()
	{
		if (!(motor == null))
		{
			base.transform.position = Vector3.Lerp(oldPosition, motor.ToWorld(position), motor.RenderAlpha);
			if (material != null)
			{
				material.color = Color.Lerp(new Color(0.3f, 1f, 0.1f), new Color(1f, 1f, 0.1f), (Mathf.Sin(Time.time * 10f) + 1f) / 2f);
			}
		}
	}

	private void OnDestroy()
	{
		if (material != null)
		{
			UnityEngine.Object.Destroy(material);
		}
	}
}
