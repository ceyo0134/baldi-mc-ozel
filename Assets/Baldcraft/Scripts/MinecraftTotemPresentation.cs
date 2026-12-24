using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(350)]
public sealed class MinecraftTotemPresentation : MonoBehaviour
{
	private sealed class Particle
	{
		public SpriteRenderer visual;

		public DVec position;

		public DVec previous;

		public DVec velocity;

		public int age;

		public int life;

		public float size;

		public Color color;
	}

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private Transform item;

	private GameObject particleRoot;

	private Mesh mesh;

	private Material material;

	private float offX;

	private float offY;

	private int emitterTicks;

	private readonly Sprite[] frames = new Sprite[8];

	private readonly List<Particle> particles = new List<Particle>();

	private readonly List<DBox> shapes = new List<DBox>();

	public int RemainingTicks { get; private set; }

	public int ActivationCount { get; private set; }

	public bool IsActive => RemainingTicks > 0;

	public int ParticleCount => particles.Count;

	public Matrix4x4 CurrentPose { get; private set; }

	private void Resolve()
	{
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (motor == null)
		{
			motor = GetComponent<MinecraftPlayerController>();
		}
	}

	public void Activate(MinecraftItemStack consumed)
	{
		Resolve();
		Reset();
		RemainingTicks = 40;
		emitterTicks = 30;
		int activationCount = ActivationCount + 1;
		ActivationCount = activationCount;
		offX = UnityEngine.Random.value * 2f - 1f;
		offY = UnityEngine.Random.value * 2f - 1f;
		Texture2D texture2D = MinecraftItemRegistry.WorldSprite(consumed) as Texture2D;
		if (texture2D != null && item == null)
		{
			GameObject gameObject = new GameObject("Totem activation", typeof(MeshFilter), typeof(MeshRenderer));
			item = gameObject.transform;
			item.SetParent(manager.minecraftCamera.transform, worldPositionStays: false);
			material = new Material(Resources.Load<Shader>("MinecraftTotemOverlay"));
			gameObject.GetComponent<MeshRenderer>().sharedMaterial = material;
		}
		if (texture2D != null)
		{
			if (mesh != null)
			{
				UnityEngine.Object.Destroy(mesh);
			}
			mesh = MinecraftHeldItemView.BuildMesh(texture2D);
			if (mesh != null)
			{
				item.GetComponent<MeshFilter>().sharedMesh = mesh;
				material.mainTexture = texture2D;
				item.gameObject.SetActive(value: true);
			}
		}
		MinecraftAudio.PlayAt("item.totem.use", base.transform.position);
		Emit();
		emitterTicks--;
	}

	public static Matrix4x4 Evaluate(float progress, float offsetX, float offsetY, float aspect)
	{
		float num = Mathf.Clamp01(progress);
		float num2 = num * num;
		float num3 = num * num2;
		float num4 = (10.25f * num3 * num2 - 24.95f * num2 * num2 + 25.5f * num3 - 13.8f * num2 + 4f * num) * Mathf.PI;
		float num5 = Mathf.Abs(Mathf.Sin(num4 * 2f));
		Vector3 pos = new Vector3(offsetX * 0.3f * aspect * num5, offsetY * 0.3f * num5, 10f - 9f * Mathf.Sin(num4));
		Quaternion q = Quaternion.AngleAxis(-900f * Mathf.Abs(Mathf.Sin(num4)), Vector3.up) * Quaternion.AngleAxis(-6f * Mathf.Cos(num * 8f), Vector3.right) * Quaternion.AngleAxis(6f * Mathf.Cos(num * 8f), Vector3.forward);
		return Matrix4x4.TRS(pos, q, Vector3.one * 0.8f);
	}

	public void Tick()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		if (RemainingTicks > 0)
		{
			int remainingTicks = RemainingTicks - 1;
			RemainingTicks = remainingTicks;
		}
		if (emitterTicks > 0)
		{
			Emit();
			emitterTicks--;
		}
		for (int num = particles.Count - 1; num >= 0; num--)
		{
			Particle particle = particles[num];
			if (++particle.age >= particle.life)
			{
				UnityEngine.Object.Destroy(particle.visual.gameObject);
				particles.RemoveAt(num);
			}
			else
			{
				particle.previous = particle.position;
				particle.velocity.y -= 0.05;
				DBox box = new DBox(particle.position - new DVec(0.1, 0.0, 0.1), particle.position + new DVec(0.1, 0.2, 0.1));
				shapes.Clear();
				motor.World?.GetShapes(box.Expand(particle.velocity), shapes);
				DVec dVec = MinecraftPhysics.Resolve(box, particle.velocity, shapes);
				particle.position += dVec;
				if (dVec.x != particle.velocity.x)
				{
					particle.velocity.x = 0.0;
				}
				if (dVec.z != particle.velocity.z)
				{
					particle.velocity.z = 0.0;
				}
				bool num2 = dVec.y != particle.velocity.y && particle.velocity.y < 0.0;
				particle.velocity *= 0.6;
				if (num2)
				{
					particle.velocity = particle.velocity.Multiply(0.7, 1.0, 0.7);
				}
				particle.visual.sprite = frames[Mathf.Min(7, particle.age * 8 / particle.life)];
				Color color = particle.color;
				if (particle.age > particle.life / 2)
				{
					color.a = 1f - ((float)particle.age - (float)particle.life / 2f) / (float)particle.life;
				}
				particle.visual.color = color;
			}
		}
	}

	private void Emit()
	{
		if (particleRoot == null)
		{
			particleRoot = new GameObject("Minecraft totem particles");
		}
		for (int i = 0; i < 8; i++)
		{
			if (frames[i] == null)
			{
				Texture2D texture2D = Resources.Load<Texture2D>("MinecraftParticles/glitter_" + (7 - i));
				if (texture2D != null)
				{
					texture2D.filterMode = FilterMode.Point;
					frames[i] = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), texture2D.width);
				}
			}
		}
		for (int j = 0; j < 16; j++)
		{
			Vector3 vector = new Vector3(UnityEngine.Random.value * 2f - 1f, UnityEngine.Random.value * 2f - 1f, UnityEngine.Random.value * 2f - 1f);
			if (!(vector.sqrMagnitude > 1f))
			{
				float num = ((motor.Simulation != null) ? ((float)motor.Simulation.Height) : 1.8f);
				Vector3 vector2 = base.transform.position + new Vector3(vector.x * 0.6f / 4f, (0.5f + vector.y / 4f) * num, vector.z * 0.6f / 4f) * motor.unitsPerBlock;
				GameObject obj = new GameObject("Totem particle", typeof(SpriteRenderer));
				obj.transform.SetParent(particleRoot.transform, worldPositionStays: false);
				SpriteRenderer component = obj.GetComponent<SpriteRenderer>();
				component.sprite = frames[0];
				Color color = ((UnityEngine.Random.Range(0, 4) == 0) ? new Color(0.6f + UnityEngine.Random.value * 0.2f, 0.6f + UnityEngine.Random.value * 0.3f, UnityEngine.Random.value * 0.2f) : new Color(0.1f + UnityEngine.Random.value * 0.2f, 0.4f + UnityEngine.Random.value * 0.3f, UnityEngine.Random.value * 0.2f));
				float num2 = 0.1f * (UnityEngine.Random.value * 0.5f + 0.5f) * 2f * 0.75f;
				component.color = color;
				obj.transform.localScale = Vector3.one * num2 * 2f * motor.unitsPerBlock;
				Particle particle = new Particle
				{
					visual = component,
					position = motor.ToBlocks(vector2),
					previous = motor.ToBlocks(vector2),
					velocity = new DVec(vector.x, (double)vector.y + 0.2, vector.z),
					color = color,
					size = num2,
					life = 60 + UnityEngine.Random.Range(0, 12)
				};
				particles.Add(particle);
				obj.transform.position = vector2;
			}
		}
	}

	private void LateUpdate()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode)
		{
			if (IsActive || particles.Count > 0)
			{
				Reset();
			}
			return;
		}
		if (item != null)
		{
			item.gameObject.SetActive(IsActive);
			if (IsActive)
			{
				CurrentPose = Evaluate(((float)(40 - RemainingTicks) + motor.RenderAlpha) / 40f, offX, offY, manager.minecraftCamera.aspect);
				float num = Mathf.Tan(manager.minecraftCamera.fieldOfView * (Mathf.PI / 180f) / 2f) / Mathf.Tan(0.61086524f);
				item.localPosition = Vector3.Scale(CurrentPose.GetColumn(3), new Vector3(num, num, 1f));
				item.localRotation = CurrentPose.rotation;
				item.localScale = Vector3.Scale(CurrentPose.lossyScale, new Vector3(num, num, 1f));
			}
		}
		foreach (Particle particle in particles)
		{
			if (particle.visual != null)
			{
				particle.visual.transform.position = Vector3.Lerp(motor.ToWorld(particle.previous), motor.ToWorld(particle.position), motor.RenderAlpha);
				particle.visual.transform.rotation = manager.minecraftCamera.transform.rotation;
			}
		}
	}

	public void Reset()
	{
		RemainingTicks = (emitterTicks = 0);
		if (item != null)
		{
			item.gameObject.SetActive(value: false);
		}
		foreach (Particle particle in particles)
		{
			if (particle.visual != null)
			{
				UnityEngine.Object.Destroy(particle.visual.gameObject);
			}
		}
		particles.Clear();
	}

	private void OnDestroy()
	{
		Reset();
		if (item != null)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		if (particleRoot != null)
		{
			UnityEngine.Object.Destroy(particleRoot);
		}
		if (mesh != null)
		{
			UnityEngine.Object.Destroy(mesh);
		}
		if (material != null)
		{
			UnityEngine.Object.Destroy(material);
		}
		Sprite[] array = frames;
		foreach (Sprite sprite in array)
		{
			if (sprite != null)
			{
				UnityEngine.Object.Destroy(sprite);
			}
		}
	}
}
