using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftPrimedTnt : MonoBehaviour
{
	public string OwnerName;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private DVec position;

	private DVec velocity;

	private readonly List<DBox> shapes = new List<DBox>();

	private Transform model;

	private Renderer[] renderers;

	private MaterialPropertyBlock flash;

	public int FuseTicks { get; private set; }

	public void Initialize(MinecraftIntegrationManager owner, Vector3 feet, int fuse)
	{
		manager = owner;
		motor = owner.minecraftController;
		position = motor.ToBlocks(feet);
		FuseTicks = Mathf.Max(1, fuse);
		MinecraftCommandEntity.Register(base.gameObject, "minecraft:tnt", "Primed TNT", 0.98f, () => base.transform.position, delegate(Vector3 destination)
		{
			position = motor.ToBlocks(destination);
			base.transform.position = destination;
		}, delegate
		{
			FuseTicks = 0;
			base.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(base.gameObject);
		});
		double num = (double)UnityEngine.Random.value * Math.PI * 2.0;
		velocity = new DVec((0.0 - Math.Sin(num)) * 0.02, 0.2, (0.0 - Math.Cos(num)) * 0.02);
		base.transform.position = feet;
		model = new GameObject("TNT model").transform;
		model.SetParent(base.transform, worldPositionStays: false);
		model.localPosition = new Vector3(-0.49f, 0f, -0.49f) * motor.unitsPerBlock;
		MinecraftBlockModels.Create(model, "minecraft:tnt", null, 0.98f * motor.unitsPerBlock);
		renderers = GetComponentsInChildren<Renderer>();
		flash = new MaterialPropertyBlock();
	}

	public void SimulateTick()
	{
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused || FuseTicks <= 0)
		{
			return;
		}
		velocity.y -= 0.04;
		DBox box = new DBox(position - new DVec(0.49, 0.0, 0.49), position + new DVec(0.49, 0.98, 0.49));
		shapes.Clear();
		motor.World.GetShapes(box.Expand(velocity), shapes);
		DVec dVec = MinecraftPhysics.Resolve(box, velocity, shapes);
		bool num = dVec.y != velocity.y && velocity.y < 0.0;
		position += dVec;
		if (dVec.x != velocity.x)
		{
			velocity.x = 0.0;
		}
		if (dVec.z != velocity.z)
		{
			velocity.z = 0.0;
		}
		velocity *= 0.98;
		if (num)
		{
			velocity = velocity.Multiply(0.7, -0.5, 0.7);
		}
		base.transform.position = motor.ToWorld(position);
		float num2 = 1f + Mathf.Pow(Mathf.Clamp01(1f - (float)FuseTicks / 10f), 4f) * 0.3f;
		model.localScale = Vector3.one * num2;
		flash.SetColor("_Color", (FuseTicks / 5 % 2 == 0) ? new Color(2f, 2f, 2f, 1f) : Color.white);
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if (renderer != null)
			{
				renderer.SetPropertyBlock(flash);
			}
		}
		if (--FuseTicks <= 0)
		{
			base.gameObject.SetActive(value: false);
			if (MinecraftCommandRules.GetBool("tnt_explodes"))
			{
				MinecraftExplosives.Explode(base.transform.position + Vector3.up * 0.06125f * motor.unitsPerBlock, 4f, base.gameObject);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
