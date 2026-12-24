using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(400)]
public sealed class MinecraftVisualEffects : MonoBehaviour
{
	private sealed class Particle
	{
		public SpriteRenderer visual;

		public Vector3 previous;

		public Vector3 position;

		public Vector3 velocity;

		public Vector3 start;

		public Vector3 end;

		public int age;

		public int life;

		public int frames = 1;

		public string kind;

		public bool travel;

		public bool source;

		public bool physics;

		public bool grow;

		public bool stopped;

		public bool trail;

		public bool twinkle;

		public bool ownsSprite;

		public Color? fade;

		public float quadSize;

		public float friction = 1f;

		public float gravity;

		public float bodyWidth = 0.2f;
	}

	private sealed class SpriteBody
	{
		public SpriteRenderer renderer;

		public Bounds localBounds;
	}

	private sealed class Flame
	{
		public GameObject root;

		public Mesh mesh;

		public float aspect = -1f;

		public SpriteBody[] spriteBodies;
	}

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftPlayerStats stats;

	private GameObject root;

	private GameObject screen;

	private Mesh screenMesh;

	private Material particleMaterial;

	private Material bodyFire0;

	private Material bodyFire1;

	private Material screenMaterial;

	private int ticks;

	private readonly List<Particle> particles = new List<Particle>();

	private readonly Stack<SpriteRenderer> pool = new Stack<SpriteRenderer>();

	private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

	private readonly Dictionary<MinecraftNpcHealth, Flame> flames = new Dictionary<MinecraftNpcHealth, Flame>();

	private readonly List<MinecraftNpcHealth> stale = new List<MinecraftNpcHealth>();

	private Flame playerFlame;

	private readonly List<DBox> particleShapes = new List<DBox>();

	private static MinecraftVisualEffects Current => MinecraftIntegrationManager.Instance?.GetComponent<MinecraftVisualEffects>();

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		motor = GetComponent<MinecraftPlayerController>();
		stats = GetComponent<MinecraftPlayerStats>();
	}

	public static void NpcDamaged(MinecraftNpcHealth npc, float damage)
	{
		MinecraftVisualEffects current = Current;
		if (!(current == null) && current.manager.isMinecraftMode && !(npc == null))
		{
			current.Emit(npc.HitBounds.center, "damage", Mathf.Clamp(Mathf.FloorToInt(damage * 0.5f), 1, 24));
			MinecraftSculk.Emit(npc.IsDead ? 15 : 7, npc.HitBounds.center, player: false);
			if (npc.IsDead)
			{
				current.GetComponent<MinecraftSculk>()?.TryConsumeExperience(npc);
			}
		}
	}

	public static void Attack(MinecraftNpcHealth npc, bool critical, bool sweep)
	{
		MinecraftVisualEffects current = Current;
		if (!(current == null) && !(npc == null))
		{
			if (critical)
			{
				current.Emit(npc.HitBounds.center, "critical_hit", 16);
			}
			if (sweep)
			{
				current.Emit(current.transform.position + current.transform.forward * 2.5f + Vector3.up * 2.5f * 0.9f, "sweep", 1);
			}
		}
	}

	public static void Vibration(Vector3 start, Vector3 end, int life)
	{
		MinecraftVisualEffects current = Current;
		if (!(current == null))
		{
			Particle particle = current.NewParticle("vibration", start, Mathf.Max(1, life));
			if (particle != null)
			{
				particle.travel = true;
				particle.start = start;
				particle.end = end;
				particle.visual.color = Color.white;
				particle.visual.transform.localScale = Vector3.one * 0.6f * 2.5f;
			}
		}
	}

	public static void Trail(Vector3 start, Vector3 end, int color, int duration)
	{
		MinecraftVisualEffects current = Current;
		if (!(current == null) && !(current.manager == null) && current.manager.isMinecraftMode)
		{
			Particle particle = current.NewParticle("trail", start, Mathf.Max(1, duration));
			if (particle != null)
			{
				particle.source = true;
				particle.start = start;
				particle.end = end;
				particle.quadSize = 0.26f;
				particle.visual.color = new Color(Mathf.Clamp01((float)((color >> 16) & 0xFF) / 255f * UnityEngine.Random.Range(0.875f, 1.125f)), Mathf.Clamp01((float)((color >> 8) & 0xFF) / 255f * UnityEngine.Random.Range(0.875f, 1.125f)), Mathf.Clamp01((float)(color & 0xFF) / 255f * UnityEngine.Random.Range(0.875f, 1.125f)));
			}
		}
	}

	public void Emit(Vector3 center, string kind, int count)
	{
		if (manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			Vector3 vector;
			switch (kind)
			{
			default:
				vector = UnityEngine.Random.insideUnitSphere * 0.25f * 2.5f;
				break;
			case "sweep":
			case "sonic_boom":
			case "flash":
				vector = Vector3.zero;
				break;
			}
			Vector3 vector2 = vector;
			if (IsSourceParticle(kind))
			{
				CreateSourceParticle(kind, center + vector2, Vector3.zero, 0, null, 1f);
				continue;
			}
			Particle particle = NewParticle(kind, center + vector2, (kind == "sweep") ? 4 : ((kind == "damage") ? 20 : Mathf.Max(1, (int)(6f / (UnityEngine.Random.value * 0.8f + 0.6f)))));
			if (particle != null)
			{
				particle.velocity = ((kind == "sweep") ? Vector3.zero : ((UnityEngine.Random.insideUnitSphere * 0.04f + Vector3.up * 0.08f) * 2.5f));
				float num = UnityEngine.Random.Range(0.6f, 0.9f);
				particle.visual.color = ((kind == "sweep") ? Color.white : new Color(num, num, num));
				particle.visual.transform.localScale = Vector3.one * ((kind == "sweep") ? 3f : ((kind == "damage") ? 0.3f : 0.15f)) * 2.5f;
				continue;
			}
			break;
		}
	}

	private static bool IsSourceParticle(string kind)
	{
		switch (kind)
		{
		default:
			return kind == "item_slime";
		case "explosion":
		case "end_rod":
		case "mycelium":
		case "portal":
		case "sonic_boom":
		case "gust":
		case "smoke":
		case "large_smoke":
		case "white_smoke":
		case "bubble":
		case "happy_villager":
		case "angry_villager":
		case "heart":
		case "effect":
		case "instant_effect":
		case "entity_effect":
		case "witch":
		case "dragon_breath":
		case "firework":
		case "flash":
		case "flame":
			return true;
		}
	}

	public static void SourceParticle(string kind, Vector3 position, Vector3 velocity, int life = 0, Color? color = null, float power = 1f, Color? fade = null, bool trail = false, bool twinkle = false)
	{
		MinecraftVisualEffects current = Current;
		if (!(current == null) && !(current.manager == null) && current.manager.isMinecraftMode)
		{
			Particle particle = current.CreateSourceParticle(kind, position, velocity, life, color, power);
			if (particle != null && kind == "firework")
			{
				particle.fade = fade;
				particle.trail = trail;
				particle.twinkle = twinkle;
			}
		}
	}

	private static Vector3 ParticleInitialSpeed(Vector3 auxiliary)
	{
		Vector3 vector = auxiliary + new Vector3(UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(-0.4f, 0.4f));
		float num = (UnityEngine.Random.value + UnityEngine.Random.value + 1f) * 0.15f;
		return vector.normalized * num * 0.4f + Vector3.up * 0.1f;
	}

	private Particle CreateSourceParticle(string kind, Vector3 position, Vector3 velocity, int lifetime, Color? color, float power)
	{
		if (!IsSourceParticle(kind) && kind != "squid_ink" && kind != "glow_squid_ink" && kind != "glow" && kind != "dust_plume")
		{
			return null;
		}
		Particle particle = NewParticle(kind, position, Mathf.Max(1, lifetime));
		if (particle == null)
		{
			return null;
		}
		float num = 2.5f;
		Vector3 vector = velocity / num;
		particle.source = true;
		particle.start = position;
		particle.velocity = velocity;
		particle.quadSize = 0.1f * (UnityEngine.Random.value * 0.5f + 0.5f) * 2f;
		Color color2 = Color.white;
		int num2 = 20;
		switch (kind)
		{
		case "dust_plume":
		{
			num2 = Mathf.Max(1, (int)(7f / (UnityEngine.Random.value * 0.8f + 0.2f)));
			particle.quadSize *= 0.75f;
			particle.frames = 8;
			particle.friction = 0.96f;
			particle.gravity = 0.5f;
			particle.grow = true;
			particle.velocity = (Vector3.Scale(ParticleInitialSpeed(Vector3.zero), new Vector3(0.7f, 0.6f, 0.7f)) + vector + Vector3.up * 0.15f) * num;
			float num11 = UnityEngine.Random.value * 0.2f;
			color2 = new Color(186f / 255f - num11, 177f / 255f - num11, 194f / 255f - num11);
			break;
		}
		case "explosion":
		{
			num2 = UnityEngine.Random.Range(6, 10);
			particle.frames = 16;
			particle.quadSize = 2f * (1f - vector.x * 0.5f);
			particle.velocity = Vector3.zero;
			float num9 = UnityEngine.Random.value * 0.6f + 0.4f;
			color2 = new Color(num9, num9, num9);
			break;
		}
		case "end_rod":
			num2 = UnityEngine.Random.Range(60, 72);
			particle.quadSize *= 0.75f;
			particle.frames = 8;
			particle.friction = 0.91f;
			particle.gravity = 0.0125f;
			particle.fade = new Color32(242, 222, 201, byte.MaxValue);
			break;
		case "mycelium":
		{
			num2 = (int)(20f / (UnityEngine.Random.value * 0.8f + 0.2f));
			particle.quadSize *= UnityEngine.Random.value * 0.6f + 0.5f;
			particle.bodyWidth = 0.02f;
			particle.friction = 0.99f;
			particle.velocity = ParticleInitialSpeed(vector) * 0.02f * num;
			float num10 = UnityEngine.Random.value * 0.1f + 0.2f;
			color2 = new Color(num10, num10, num10);
			break;
		}
		case "squid_ink":
		case "glow_squid_ink":
			particle.quadSize = 0.5f;
			num2 = (int)(6f / (UnityEngine.Random.value * 0.8f + 0.2f));
			particle.frames = 8;
			particle.friction = 0.92f;
			color2 = ((kind == "squid_ink") ? Color.black : new Color(0.2f, 0.8f, 0.6f));
			break;
		case "glow":
			num2 = UnityEngine.Random.Range(10, 30);
			particle.quadSize *= 0.75f;
			particle.frames = 8;
			particle.friction = 0.96f;
			color2 = new Color(0.2f, 0.8f, 0.6f);
			break;
		case "portal":
		{
			num2 = UnityEngine.Random.Range(40, 50);
			particle.quadSize = 0.1f * (UnityEngine.Random.value * 0.2f + 0.5f);
			float num6 = UnityEngine.Random.value * 0.6f + 0.4f;
			color2 = new Color(num6 * 0.9f, num6 * 0.3f, num6, 1f);
			particle.visual.sprite = Sprite("portal_" + UnityEngine.Random.Range(0, 8));
			break;
		}
		case "sonic_boom":
		{
			num2 = 16;
			particle.quadSize = 1.5f;
			particle.frames = 16;
			particle.velocity = Vector3.zero;
			float num3 = UnityEngine.Random.value * 0.6f + 0.4f;
			color2 = new Color(num3, num3, num3);
			break;
		}
		case "gust":
			num2 = UnityEngine.Random.Range(12, 16);
			particle.quadSize = 1f;
			particle.frames = 12;
			particle.velocity = Vector3.zero;
			break;
		case "firework":
			num2 = UnityEngine.Random.Range(48, 60);
			particle.quadSize *= 0.75f;
			particle.frames = 8;
			particle.friction = 0.91f;
			particle.gravity = 0.1f;
			particle.physics = true;
			break;
		case "flash":
			num2 = 4;
			particle.velocity = Vector3.zero;
			break;
		case "dragon_breath":
			num2 = (int)(20f / (UnityEngine.Random.value * 0.8f + 0.2f));
			particle.quadSize *= 0.75f;
			particle.frames = 3;
			particle.friction = 0.96f;
			particle.grow = true;
			color2 = new Color(UnityEngine.Random.Range(183f / 255f, 223f / 255f), 0f, UnityEngine.Random.Range(210f / 255f, 249f / 255f));
			break;
		case "smoke":
		case "large_smoke":
		case "white_smoke":
		{
			float num7 = ((kind == "large_smoke") ? 2.5f : 1f);
			num2 = Mathf.Max(1, (int)(8f / (UnityEngine.Random.value * 0.8f + 0.2f) * num7));
			particle.quadSize *= 0.75f * num7;
			particle.velocity = (ParticleInitialSpeed(Vector3.zero) * 0.1f + vector) * num;
			particle.gravity = -0.1f;
			particle.friction = 0.96f;
			particle.physics = true;
			particle.grow = true;
			particle.frames = 8;
			float num8 = UnityEngine.Random.value * 0.3f;
			color2 = ((kind == "white_smoke") ? new Color(186f / 255f, 177f / 255f, 194f / 255f) : new Color(num8, num8, num8));
			break;
		}
		case "flame":
			num2 = (int)(8f / (UnityEngine.Random.value * 0.8f + 0.2f)) + 4;
			particle.friction = 0.96f;
			particle.velocity = (ParticleInitialSpeed(vector) * 0.01f + vector) * num;
			particle.position += new Vector3(UnityEngine.Random.value - UnityEngine.Random.value, UnityEngine.Random.value - UnityEngine.Random.value, UnityEngine.Random.value - UnityEngine.Random.value) * 0.05f * num;
			particle.previous = particle.position;
			break;
		case "item_slime":
		{
			num2 = (int)(4f / (UnityEngine.Random.value * 0.9f + 0.1f));
			particle.quadSize *= 0.5f;
			particle.gravity = 1f;
			particle.friction = 0.98f;
			particle.physics = true;
			particle.velocity = ParticleInitialSpeed(Vector3.zero) * num;
			Texture2D texture2D = MinecraftItemRegistry.WorldSprite(new MinecraftItemStack("minecraft:slime_ball")) as Texture2D;
			if (texture2D != null)
			{
				float num4 = (float)texture2D.width / 4f;
				float num5 = (float)texture2D.height / 4f;
				particle.visual.sprite = UnityEngine.Sprite.Create(texture2D, new Rect(UnityEngine.Random.value * num4 * 3f, UnityEngine.Random.value * num5 * 3f, num4, num5), new Vector2(0.5f, 0.5f), num4);
				particle.visual.flipX = true;
				particle.ownsSprite = true;
			}
			break;
		}
		case "bubble":
			num2 = (int)(8f / (UnityEngine.Random.value * 0.8f + 0.2f));
			particle.quadSize *= UnityEngine.Random.value * 0.6f + 0.2f;
			particle.friction = 0.85f;
			particle.physics = true;
			particle.bodyWidth = 0.02f;
			particle.velocity = (vector * 0.2f + new Vector3(UnityEngine.Random.Range(-0.02f, 0.02f), UnityEngine.Random.Range(-0.02f, 0.02f), UnityEngine.Random.Range(-0.02f, 0.02f))) * num;
			break;
		case "happy_villager":
			num2 = (int)(20f / (UnityEngine.Random.value * 0.8f + 0.2f));
			particle.quadSize *= UnityEngine.Random.value * 0.6f + 0.5f;
			particle.velocity = ParticleInitialSpeed(vector) * 0.02f * num;
			particle.friction = 0.99f;
			particle.bodyWidth = 0.02f;
			break;
		case "heart":
		case "angry_villager":
			num2 = 16;
			particle.quadSize *= 1.5f;
			particle.velocity = (ParticleInitialSpeed(Vector3.zero) * 0.01f + Vector3.up * 0.1f) * num;
			particle.friction = 0.86f;
			particle.grow = true;
			if (kind == "angry_villager")
			{
				particle.position += Vector3.up * 0.5f * num;
				particle.previous = particle.position;
			}
			break;
		case "effect":
		case "instant_effect":
		case "entity_effect":
		case "witch":
		{
			num2 = (int)(8f / (UnityEngine.Random.value * 0.8f + 0.2f));
			particle.quadSize *= 0.75f;
			particle.frames = 8;
			particle.friction = 0.96f;
			particle.gravity = -0.1f;
			Vector3 vector2 = ParticleInitialSpeed(new Vector3(0.5f - UnityEngine.Random.value, vector.y, 0.5f - UnityEngine.Random.value));
			vector2.y *= 0.2f;
			if (vector.x == 0f && vector.z == 0f)
			{
				vector2.x *= 0.1f;
				vector2.z *= 0.1f;
			}
			particle.velocity = vector2 * num;
			break;
		}
		}
		if (power != 1f)
		{
			particle.velocity.x *= power;
			particle.velocity.y = (particle.velocity.y - 0.1f * num) * power + 0.1f * num;
			particle.velocity.z *= power;
		}
		particle.life = ((lifetime > 0) ? lifetime : num2);
		particle.visual.color = color ?? color2;
		if (kind == "firework")
		{
			Color color3 = particle.visual.color;
			color3.a = 0.99f;
			particle.visual.color = color3;
		}
		if (particle.frames > 1)
		{
			particle.visual.sprite = Sprite(kind + "_0");
		}
		particle.visual.transform.localScale = Vector3.one * particle.quadSize * 2f * num;
		return particle;
	}

	private Particle NewParticle(string kind, Vector3 position, int life)
	{
		if (!MinecraftVideoOptions.ShouldSpawnParticle(kind == "sweep" || kind == "sonic_boom" || kind == "vibration"))
		{
			return null;
		}
		if (particles.Count >= 4096)
		{
			return null;
		}
		if (root == null)
		{
			root = new GameObject("Minecraft transient effects");
		}
		if (particleMaterial == null)
		{
			particleMaterial = new Material(Resources.Load<Shader>("MinecraftBlockTranslucent"));
			particleMaterial.SetFloat("_Cull", 0f);
		}
		SpriteRenderer spriteRenderer = ((pool.Count > 0) ? pool.Pop() : new GameObject("Minecraft particle", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>());
		spriteRenderer.transform.SetParent(root.transform, worldPositionStays: false);
		spriteRenderer.gameObject.SetActive(value: true);
		spriteRenderer.enabled = true;
		spriteRenderer.flipX = false;
		spriteRenderer.sharedMaterial = particleMaterial;
		spriteRenderer.sprite = Sprite((kind == "sweep") ? "sweep_0" : kind);
		spriteRenderer.transform.position = position;
		Particle particle = new Particle
		{
			visual = spriteRenderer,
			kind = kind,
			position = position,
			previous = position,
			life = life
		};
		particles.Add(particle);
		return particle;
	}

	private Sprite Sprite(string id, int frame = 0)
	{
		string key = id + "/" + frame;
		if (sprites.TryGetValue(key, out var value))
		{
			return value;
		}
		Texture2D texture2D = Resources.Load<Texture2D>("MinecraftParticles/" + id);
		if (texture2D == null)
		{
			return null;
		}
		texture2D.filterMode = FilterMode.Point;
		texture2D.wrapMode = TextureWrapMode.Clamp;
		int num = ((!(id == "vibration")) ? 1 : Mathf.Max(1, texture2D.height / texture2D.width));
		value = UnityEngine.Sprite.Create(texture2D, new Rect(0f, (num > 1) ? (texture2D.height - (frame % num + 1) * texture2D.width) : 0, texture2D.width, (num > 1) ? texture2D.width : texture2D.height), new Vector2(0.5f, 0.5f), texture2D.width);
		sprites[key] = value;
		return value;
	}

	public void Tick()
	{
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		for (int num = particles.Count - 1; num >= 0; num--)
		{
			Particle particle = particles[num];
			particle.previous = particle.position;
			particle.age++;
			if (particle.source ? (particle.age > particle.life) : (particle.age >= particle.life))
			{
				if (particle.ownsSprite && particle.visual.sprite != null)
				{
					UnityEngine.Object.Destroy(particle.visual.sprite);
				}
				particle.visual.gameObject.SetActive(value: false);
				pool.Push(particle.visual);
				particles.RemoveAt(num);
			}
			else if (particle.kind == "trail")
			{
				particle.position = Vector3.Lerp(particle.start, particle.end, (float)particle.age / (float)Mathf.Max(1, particle.life - 1));
			}
			else if (particle.source)
			{
				TickSourceParticle(particle);
			}
			else
			{
				if (particle.travel)
				{
					particle.position = Vector3.Lerp(particle.start, particle.end, (float)particle.age / (float)particle.life);
					particle.visual.sprite = Sprite("vibration", ticks % 7);
				}
				else
				{
					particle.position += particle.velocity;
					particle.velocity *= 0.7f;
					if (particle.kind != "sweep")
					{
						particle.velocity.y -= 0.049999997f;
					}
					Color color = particle.visual.color;
					color.g *= 0.96f;
					color.b *= 0.9f;
					particle.visual.color = color;
				}
				if (particle.kind == "sweep")
				{
					particle.visual.sprite = Sprite("sweep_" + Mathf.Min(7, particle.age * 8 / particle.life));
				}
			}
		}
		AnimateFire(bodyFire0);
		AnimateFire(bodyFire1);
		AnimateFire(screenMaterial);
	}

	private void TickSourceParticle(Particle p)
	{
		float num = 2.5f;
		if (p.kind == "dust_plume")
		{
			p.gravity *= 0.88f;
			p.friction *= 0.92f;
		}
		if (p.kind == "portal")
		{
			float num2 = (float)p.age / (float)p.life;
			float num3 = 1f + num2 - 2f * num2 * num2;
			p.position = p.start + p.velocity * num3 + Vector3.up * (1f - num2) * num;
		}
		else if (p.kind == "dragon_breath")
		{
			p.position += p.velocity;
			if (p.velocity.y == 0f)
			{
				p.velocity.x *= 1.1f;
				p.velocity.z *= 1.1f;
			}
			p.velocity.x *= p.friction;
			p.velocity.z *= p.friction;
		}
		else if (p.kind != "gust" && p.kind != "sonic_boom")
		{
			p.velocity.y += ((p.kind == "bubble") ? 0.002f : (-0.04f * p.gravity)) * num;
			Vector3 velocity = p.velocity;
			Vector3 vector = (p.stopped ? Vector3.zero : velocity);
			bool flag = false;
			if (p.physics && motor != null && motor.World != null && !p.stopped)
			{
				DVec dVec = motor.ToBlocks(p.position);
				DVec dVec2 = motor.ToBlocks(velocity);
				double num4 = (double)p.bodyWidth / 2.0;
				DBox box = new DBox(dVec + new DVec(0.0 - num4, 0.0, 0.0 - num4), dVec + new DVec(num4, p.bodyWidth, num4));
				particleShapes.Clear();
				motor.World.GetShapes(box.Expand(dVec2), particleShapes);
				DVec p2 = MinecraftPhysics.Resolve(box, dVec2, particleShapes);
				vector = motor.ToWorld(p2);
				flag = dVec2.y < 0.0 && p2.y != dVec2.y;
				if (Math.Abs(dVec2.y) >= 1E-05 && Math.Abs(p2.y) < 1E-05)
				{
					p.stopped = true;
				}
				if (dVec2.x != p2.x)
				{
					p.velocity.x = 0f;
				}
				if (dVec2.z != p2.z)
				{
					p.velocity.z = 0f;
				}
			}
			p.position += vector;
			if ((p.grow || p.kind == "effect" || p.kind == "instant_effect" || p.kind == "entity_effect" || p.kind == "witch") && vector.y == 0f)
			{
				p.velocity.x *= 1.1f;
				p.velocity.z *= 1.1f;
			}
			p.velocity *= p.friction;
			if (flag)
			{
				p.velocity.x *= 0.7f;
				p.velocity.z *= 0.7f;
			}
			if (p.kind == "bubble")
			{
				MinecraftFluids component = GetComponent<MinecraftFluids>();
				if (component == null || component.At(MinecraftBlockWorld.WorldCell(p.position)).kind != "minecraft:water")
				{
					p.age = p.life + 1;
				}
			}
		}
		if (p.frames > 1)
		{
			p.visual.sprite = Sprite(p.kind + "_" + Mathf.Min(p.frames - 1, p.age * (p.frames - 1) / p.life));
		}
		if (p.kind == "squid_ink" || p.kind == "glow_squid_ink")
		{
			if (GetComponent<MinecraftFluids>()?.At(MinecraftBlockWorld.WorldCell(p.position)).kind != "minecraft:water")
			{
				p.velocity.y -= 0.0074f * num;
			}
			if (p.age > p.life / 2)
			{
				Color color = p.visual.color;
				color.a = 1f - (float)(p.age - p.life / 2) / (float)p.life;
				p.visual.color = color;
			}
		}
		if (!(p.kind == "firework") && !(p.kind == "end_rod"))
		{
			return;
		}
		if (p.age > p.life / 2)
		{
			Color color2 = p.visual.color;
			if (p.fade.HasValue)
			{
				Color value = p.fade.Value;
				color2.r += (value.r - color2.r) * 0.2f;
				color2.g += (value.g - color2.g) * 0.2f;
				color2.b += (value.b - color2.b) * 0.2f;
			}
			color2.a = 1f - (float)(p.age - p.life / 2) / (float)p.life;
			p.visual.color = color2;
		}
		if (p.trail && p.age < p.life / 2 && (p.age + p.life) % 2 == 0)
		{
			Particle particle = CreateSourceParticle("firework", p.position, Vector3.zero, 0, p.visual.color, 1f);
			if (particle != null)
			{
				particle.age = particle.life / 2;
				particle.fade = p.fade;
				particle.twinkle = p.twinkle;
				particle.visual.sprite = Sprite("firework_" + particle.age * 7 / particle.life);
			}
		}
	}

	private void AnimateFire(Material material)
	{
		if (!(material == null) && !(material.mainTexture == null))
		{
			Texture mainTexture = material.mainTexture;
			int num = Mathf.Max(1, mainTexture.height / mainTexture.width);
			material.mainTextureScale = new Vector2(1f, 1f / (float)num);
			material.mainTextureOffset = new Vector2(0f, 1f - (float)(ticks % num + 1) / (float)num);
		}
	}

	private Material FireMaterial(bool overlay, int layer)
	{
		Material material = new Material(Resources.Load<Shader>(overlay ? "MinecraftFireOverlay" : "MinecraftBlock"))
		{
			mainTexture = Resources.Load<Texture2D>("MinecraftBlocks/Textures/block/fire_" + layer)
		};
		material.color = new Color(1f, 1f, 1f, overlay ? 0.9f : 1f);
		if (material.HasProperty("_Cull"))
		{
			material.SetFloat("_Cull", 0f);
		}
		return material;
	}

	private Flame MakeFlame(MinecraftNpcHealth npc = null)
	{
		if (bodyFire0 == null)
		{
			bodyFire0 = FireMaterial(overlay: false, 0);
		}
		if (bodyFire1 == null)
		{
			bodyFire1 = FireMaterial(overlay: false, 1);
		}
		Flame flame = new Flame();
		flame.root = new GameObject("Minecraft entity fire", typeof(MeshFilter), typeof(MeshRenderer));
		flame.mesh = new Mesh
		{
			name = "Source entity fire layers"
		};
		Flame flame2 = flame;
		if (npc != null && npc.IsSchoolNpc)
		{
			flame2.spriteBodies = CaptureSpriteBodies(npc);
		}
		flame2.root.GetComponent<MeshFilter>().sharedMesh = flame2.mesh;
		flame2.root.GetComponent<MeshRenderer>().sharedMaterials = new Material[2] { bodyFire0, bodyFire1 };
		return flame2;
	}

	private static SpriteBody[] CaptureSpriteBodies(MinecraftNpcHealth npc)
	{
		List<SpriteBody> list = new List<SpriteBody>();
		List<Vector2> list2 = new List<Vector2>();
		SpriteRenderer[] componentsInChildren = npc.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		foreach (SpriteRenderer spriteRenderer in componentsInChildren)
		{
			Sprite sprite = spriteRenderer.sprite;
			if (sprite == null)
			{
				continue;
			}
			bool flag = false;
			Bounds localBounds = sprite.bounds;
			for (int j = 0; j < sprite.GetPhysicsShapeCount(); j++)
			{
				list2.Clear();
				sprite.GetPhysicsShape(j, list2);
				foreach (Vector2 item in list2)
				{
					Vector3 vector = new Vector3(item.x, item.y, 0f);
					if (!flag)
					{
						localBounds = new Bounds(vector, Vector3.zero);
						flag = true;
					}
					else
					{
						localBounds.Encapsulate(vector);
					}
				}
			}
			if (!flag)
			{
				localBounds.size = new Vector3(Mathf.Min(localBounds.size.x, localBounds.size.y / 3f), localBounds.size.y, 0f);
				Vector3 center = localBounds.center;
				center.x = spriteRenderer.transform.InverseTransformPoint(npc.transform.position).x;
				localBounds.center = center;
			}
			list.Add(new SpriteBody
			{
				renderer = spriteRenderer,
				localBounds = localBounds
			});
		}
		return list.ToArray();
	}

	private static Bounds FlameBounds(Flame flame, MinecraftNpcHealth npc)
	{
		bool flag = false;
		Bounds result = default;
		if (flame.spriteBodies != null)
		{
			SpriteBody[] spriteBodies = flame.spriteBodies;
			foreach (SpriteBody spriteBody in spriteBodies)
			{
				SpriteRenderer renderer = spriteBody.renderer;
				if (!(renderer == null) && renderer.enabled && renderer.gameObject.activeInHierarchy)
				{
					Bounds localBounds = spriteBody.localBounds;
					Vector3 center = localBounds.center;
					if (renderer.flipX)
					{
						center.x = 0f - center.x;
					}
					if (renderer.flipY)
					{
						center.y = 0f - center.y;
					}
					float magnitude = renderer.transform.TransformVector(Vector3.right * localBounds.size.x).magnitude;
					float magnitude2 = renderer.transform.TransformVector(Vector3.up * localBounds.size.y).magnitude;
					Bounds bounds = new Bounds(renderer.transform.TransformPoint(center), new Vector3(magnitude, magnitude2, magnitude));
					if (!flag)
					{
						result = bounds;
						flag = true;
					}
					else
					{
						result.Encapsulate(bounds);
					}
				}
			}
		}
		if (!flag)
		{
			return npc.BodyBounds;
		}
		return result;
	}

	private static void RebuildFlame(Flame fire, float aspect)
	{
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<Color> list3 = new List<Color>();
		List<int>[] array = new List<int>[2]
		{
			new List<int>(),
			new List<int>()
		};
		float num = 0.5f;
		float num2 = 0f;
		float num3 = 0.3f - (float)(int)aspect * 0.02f;
		int num4 = 0;
		while (num2 < aspect)
		{
			int count = list.Count;
			list.AddRange(new Vector3[4]
			{
				new Vector3(0f - num, num2, 0f - num3),
				new Vector3(num, num2, 0f - num3),
				new Vector3(num, num2 + 1.4f, 0f - num3),
				new Vector3(0f - num, num2 + 1.4f, 0f - num3)
			});
			float num5 = ((num4 / 2 % 2 != 0) ? 1 : 0);
			float x = 1f - num5;
			list2.AddRange(new Vector2[4]
			{
				new Vector2(num5, 0f),
				new Vector2(x, 0f),
				new Vector2(x, 1f),
				new Vector2(num5, 1f)
			});
			for (int i = 0; i < 4; i++)
			{
				list3.Add(Color.white);
			}
			array[num4 % 2].AddRange(new int[6]
			{
				count,
				count + 2,
				count + 1,
				count,
				count + 3,
				count + 2
			});
			num2 += 0.45f;
			num3 -= 0.03f;
			num *= 0.9f;
			num4++;
		}
		fire.mesh.Clear();
		fire.mesh.SetVertices(list);
		fire.mesh.SetUVs(0, list2);
		fire.mesh.SetColors(list3);
		fire.mesh.subMeshCount = 2;
		fire.mesh.SetTriangles(array[0], 0);
		fire.mesh.SetTriangles(array[1], 1);
		fire.mesh.RecalculateBounds();
		fire.aspect = aspect;
	}

	private void DrawFlame(Flame flame, Bounds bounds, Camera camera)
	{
		float num = Mathf.Max(0.01f, bounds.size.x) * 1.4f;
		float num2 = Mathf.Max(0.01f, bounds.size.y) / num;
		if (Mathf.Abs(flame.aspect - num2) > 0.001f)
		{
			RebuildFlame(flame, num2);
		}
		flame.root.transform.localScale = Vector3.one * num;
		flame.root.SetActive(value: true);
		flame.root.transform.position = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
		flame.root.transform.rotation = Quaternion.Euler(0f, camera.transform.eulerAngles.y, 0f);
	}

	private void ScreenFire(Camera camera)
	{
		if (screen == null)
		{
			screen = new GameObject("Minecraft first-person fire", typeof(MeshFilter), typeof(MeshRenderer));
			screen.transform.SetParent(camera.transform, worldPositionStays: false);
			screenMaterial = FireMaterial(overlay: true, 1);
			screen.GetComponent<MeshRenderer>().sharedMaterial = screenMaterial;
			List<Vector3> list = new List<Vector3>();
			List<Vector2> list2 = new List<Vector2>();
			List<int> list3 = new List<int>();
			int[] array = new int[2] { -1, 1 };
			foreach (int num in array)
			{
				Matrix4x4 matrix4x = Matrix4x4.TRS(new Vector3((float)num * 0.24f, -0.3f, 0.5f), Quaternion.Euler(0f, num * 10, 0f), Vector3.one);
				int count = list.Count;
				Vector3[] array2 = new Vector3[4]
				{
					new Vector3(-0.5f, -0.5f, 0f),
					new Vector3(0.5f, -0.5f, 0f),
					new Vector3(0.5f, 0.5f, 0f),
					new Vector3(-0.5f, 0.5f, 0f)
				};
				foreach (Vector3 point in array2)
				{
					list.Add(matrix4x.MultiplyPoint3x4(point));
				}
				list2.AddRange(new Vector2[4]
				{
					Vector2.right,
					Vector2.zero,
					Vector2.up,
					Vector2.one
				});
				list3.AddRange(new int[6]
				{
					count,
					count + 1,
					count + 2,
					count,
					count + 2,
					count + 3
				});
			}
			screenMesh = new Mesh
			{
				name = "26.3 ScreenEffectRenderer fire"
			};
			screenMesh.SetVertices(list);
			screenMesh.SetUVs(0, list2);
			screenMesh.SetTriangles(list3, 0);
			screenMesh.RecalculateBounds();
			screen.GetComponent<MeshFilter>().sharedMesh = screenMesh;
		}
		screen.SetActive(value: true);
		float num2 = Mathf.Tan(camera.fieldOfView * (MathF.PI / 180f) / 2f) / Mathf.Tan(0.61086524f);
		screen.transform.localScale = new Vector3(num2, num2, 1f);
	}

	private void LateUpdate()
	{
		bool flag = manager != null && manager.isMinecraftMode;
		Camera camera = (flag ? manager.minecraftCamera : null);
		if (root != null)
		{
			root.SetActive(flag);
		}
		if (screen != null)
		{
			screen.SetActive(value: false);
		}
		if (playerFlame != null)
		{
			playerFlame.root.SetActive(value: false);
		}
		stale.Clear();
		foreach (KeyValuePair<MinecraftNpcHealth, Flame> flame in flames)
		{
			if (flame.Key == null)
			{
				UnityEngine.Object.Destroy(flame.Value.mesh);
				UnityEngine.Object.Destroy(flame.Value.root);
				stale.Add(flame.Key);
			}
			else
			{
				flame.Value.root.SetActive(value: false);
			}
		}
		foreach (MinecraftNpcHealth item in stale)
		{
			flames.Remove(item);
		}
		if (camera == null)
		{
			return;
		}
		foreach (Particle particle in particles)
		{
			particle.visual.transform.position = Vector3.Lerp(particle.previous, particle.position, motor.RenderAlpha);
			if (particle.source)
			{
				particle.visual.enabled = particle.age <= particle.life && (!particle.twinkle || particle.age < particle.life / 3 || (particle.age + particle.life) / 3 % 2 == 0);
				float num = particle.quadSize;
				float num2 = ((float)particle.age + motor.RenderAlpha) / (float)particle.life;
				if (particle.kind == "portal")
				{
					num *= 1f - (1f - num2) * (1f - num2);
				}
				else if (particle.kind == "flame")
				{
					num *= 1f - num2 * num2 * 0.5f;
				}
				else if (particle.grow)
				{
					num *= Mathf.Clamp01(num2 * 32f);
				}
				if (particle.kind == "flash")
				{
					float num3 = (float)particle.age + motor.RenderAlpha - 1f;
					num = 7.1f * Mathf.Sin(num3 * 0.25f * MathF.PI);
					Color color = particle.visual.color;
					color.a = 0.6f - num3 * 0.25f * 0.5f;
					particle.visual.color = color;
				}
				particle.visual.transform.localScale = Vector3.one * num * 2f * 2.5f;
			}
			if (particle.travel)
			{
				Vector3 vector = particle.start - particle.end;
				float y = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
				float num4 = Mathf.Atan2(vector.y, new Vector2(vector.x, vector.z).magnitude) * 57.29578f;
				float angle = Mathf.Sin(((float)particle.age + motor.RenderAlpha - MathF.PI * 2f) * 0.05f) * 2f * 57.29578f;
				particle.visual.transform.rotation = Quaternion.Euler(0f - num4 - 90f, y, 0f) * Quaternion.AngleAxis(angle, Vector3.up);
			}
			else
			{
				particle.visual.transform.rotation = camera.transform.rotation;
			}
		}
		foreach (MinecraftNpcHealth item2 in MinecraftNpcHealth.All)
		{
			if (item2 == null || !item2.IsAvailable)
			{
				continue;
			}
			if (!item2.IsBurning)
			{
				if (!(item2.EntityId == "minecraft:blaze"))
				{
					continue;
				}
				MinecraftEntityWorld component = manager.GetComponent<MinecraftEntityWorld>();
				if ((object)component == null || component.FindActor(item2)?.BlazeCharged != true)
				{
					continue;
				}
			}
			if (!flames.TryGetValue(item2, out var value))
			{
				value = MakeFlame(item2);
				flames[item2] = value;
			}
			DrawFlame(value, FlameBounds(value, item2), camera);
		}
		if (!(stats != null) || stats.fireTicks <= 0 || stats.IsDead || manager.isSpectator)
		{
			return;
		}
		MinecraftCamera component2 = camera.GetComponent<MinecraftCamera>();
		if (component2 == null || component2.currentPerspective == MinecraftCamera.CameraPerspective.FirstPerson)
		{
			if (manager.GameController == null || !manager.GameController.IsLearningActive)
			{
				ScreenFire(camera);
			}
			return;
		}
		if (playerFlame == null)
		{
			playerFlame = MakeFlame();
		}
		DrawFlame(playerFlame, new Bounds(base.transform.position + Vector3.up * 0.9f * motor.unitsPerBlock, new Vector3(0.6f, 1.8f, 0.6f) * motor.unitsPerBlock), camera);
	}

	public void ExitMode()
	{
		if (root != null)
		{
			root.SetActive(value: false);
		}
		if (screen != null)
		{
			screen.SetActive(value: false);
		}
		foreach (KeyValuePair<MinecraftNpcHealth, Flame> flame in flames)
		{
			if (flame.Value.root != null)
			{
				flame.Value.root.SetActive(value: false);
			}
		}
		if (playerFlame != null)
		{
			playerFlame.root.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		foreach (Particle particle in particles)
		{
			if (particle.ownsSprite && particle.visual != null && particle.visual.sprite != null)
			{
				UnityEngine.Object.Destroy(particle.visual.sprite);
			}
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
		if (screen != null)
		{
			UnityEngine.Object.Destroy(screen);
		}
		if (screenMesh != null)
		{
			UnityEngine.Object.Destroy(screenMesh);
		}
		foreach (KeyValuePair<MinecraftNpcHealth, Flame> flame in flames)
		{
			if (flame.Value.root != null)
			{
				UnityEngine.Object.Destroy(flame.Value.root);
			}
			if (flame.Value.mesh != null)
			{
				UnityEngine.Object.Destroy(flame.Value.mesh);
			}
		}
		if (playerFlame != null)
		{
			UnityEngine.Object.Destroy(playerFlame.root);
			UnityEngine.Object.Destroy(playerFlame.mesh);
		}
		foreach (Sprite value in sprites.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		Material[] array = new Material[4] { particleMaterial, bodyFire0, bodyFire1, screenMaterial };
		foreach (Material material in array)
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
			}
		}
	}
}
