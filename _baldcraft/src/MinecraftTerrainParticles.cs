using System;
using System.Collections.Generic;
using System.Globalization;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftTerrainParticles : MonoBehaviour
{
	private sealed class Fragment
	{
		public Batch batch;

		public DVec position;

		public DVec previous;

		public DVec velocity;

		public float size;

		public float bodySize;

		public int age;

		public int life;

		public Vector4 uv;

		public Color tint;
	}

	private sealed class Batch
	{
		public GameObject root;

		public Mesh mesh;

		public Material material;

		public Material source;

		public readonly List<Vector3> vertices = new List<Vector3>();

		public readonly List<Vector2> uv = new List<Vector2>();

		public readonly List<Color> colors = new List<Color>();

		public readonly List<int> indices = new List<int>();
	}

	private readonly List<Fragment> fragments = new List<Fragment>(512);

	private readonly Dictionary<Material, Batch> batches = new Dictionary<Material, Batch>();

	private readonly List<DBox> shapes = new List<DBox>();

	private RaycastHit[] digHits = new RaycastHit[16];

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		motor = GetComponent<MinecraftPlayerController>();
	}

	public void Emit(MinecraftBlockWorld.Target target, bool broken)
	{
		EmitInternal(target, broken, 0, Vector3.zero);
	}

	public void EmitCrumble(string id, Bounds bounds, int count)
	{
		if (manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		Dictionary<string, string> state = ((id == "minecraft:creaking_heart") ? new Dictionary<string, string> { { "creaking_heart_state", "awake" } } : null);
		Material material = MinecraftBlockModels.ParticleMaterial(id, state);
		if (material == null || material.mainTexture == null)
		{
			return;
		}
		if (!batches.TryGetValue(material, out var value))
		{
			value = new Batch
			{
				source = material,
				root = new GameObject("Minecraft crumble particles"),
				mesh = new Mesh
				{
					name = "Crumble debris batch"
				}
			};
			value.mesh.MarkDynamic();
			value.root.AddComponent<MeshFilter>().sharedMesh = value.mesh;
			value.material = new Material(material.shader.name.StartsWith("Minecraft/SourceBlock", StringComparison.Ordinal) ? material.shader : Resources.Load<Shader>("MinecraftBlock"))
			{
				mainTexture = material.mainTexture
			};
			if (value.material.HasProperty("_Cull"))
			{
				value.material.SetFloat("_Cull", 2f);
			}
			value.root.AddComponent<MeshRenderer>().sharedMaterial = value.material;
			batches[material] = value;
		}
		Color tint = MinecraftBlockModels.ParticleTint(id) * 0.6f;
		tint.a = 1f;
		count = MinecraftVideoOptions.ParticleCount(count);
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = Vector3.Scale(bounds.size, new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), UnityEngine.Random.Range(-0.3f, 0.3f), UnityEngine.Random.Range(-0.3f, 0.3f)));
			Add(value, (bounds.center + vector) / 2.5f, Vector3.zero, new Vector4(0f, 0f, 1f, 1f), tint, hit: false);
			Fragment fragment = fragments[fragments.Count - 1];
			fragment.velocity = default(DVec);
			fragment.life = UnityEngine.Random.Range(1, 11);
		}
	}

	public void EmitWardenDigging(Vector3 feet)
	{
		if (manager == null || !manager.isMinecraftMode)
		{
			return;
		}
		float num = 2.5f;
		int num2;
		while ((num2 = Physics.RaycastNonAlloc(feet + Vector3.up * 0.01f * num, Vector3.down, digHits, 0.25f * num, -1, QueryTriggerInteraction.Ignore)) == digHits.Length)
		{
			Array.Resize(ref digHits, digHits.Length * 2);
		}
		MinecraftBlockWorld component = GetComponent<MinecraftBlockWorld>();
		MinecraftBlockWorld.Target target = null;
		float num3 = float.PositiveInfinity;
		for (int i = 0; i < num2; i++)
		{
			if (digHits[i].distance < num3 && component.TryGetBlastTarget(digHits[i], out var selected))
			{
				num3 = digHits[i].distance;
				target = selected;
			}
		}
		if (target != null)
		{
			EmitInternal(target, broken: false, 30, feet);
		}
	}

	private void EmitInternal(MinecraftBlockWorld.Target target, bool broken, int burstCount, Vector3 burstCenter)
	{
		if (target == null || target.missing || manager == null || !manager.isMinecraftMode || MinecraftFluids.IsFluid(target.itemId) || target.itemId.EndsWith(":fire", StringComparison.Ordinal))
		{
			return;
		}
		Material material = target.school?.material ?? target.furniture?.material;
		if (material == null && target.door != null)
		{
			material = target.collider?.GetComponent<Renderer>()?.sharedMaterial;
		}
		if (material == null)
		{
			material = MinecraftBlockModels.ParticleMaterial(target.itemId, target.placed?.state);
		}
		if (material == null || material.mainTexture == null)
		{
			return;
		}
		if (!batches.TryGetValue(material, out var value))
		{
			value = new Batch
			{
				source = material,
				root = new GameObject("Minecraft terrain particles"),
				mesh = new Mesh
				{
					name = "Terrain debris batch"
				}
			};
			value.mesh.MarkDynamic();
			value.root.AddComponent<MeshFilter>().sharedMesh = value.mesh;
			value.material = new Material(material.shader.name.StartsWith("Minecraft/SourceBlock", StringComparison.Ordinal) ? material.shader : Resources.Load<Shader>("MinecraftBlock"))
			{
				mainTexture = material.mainTexture
			};
			if (value.material.HasProperty("_Cull"))
			{
				value.material.SetFloat("_Cull", 2f);
			}
			value.root.AddComponent<MeshRenderer>().sharedMaterial = value.material;
			batches[material] = value;
		}
		Vector4 crop = ((target.school != null) ? target.school.uvRect : new Vector4(0f, 0f, 1f, 1f));
		if (target.placed != null && target.placed.state.TryGetValue("school_uv", out var value2))
		{
			string[] array = value2.Split(',');
			if (array.Length == 4)
			{
				float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out crop.x);
				float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out crop.y);
				float.TryParse(array[2], NumberStyles.Float, CultureInfo.InvariantCulture, out crop.z);
				float.TryParse(array[3], NumberStyles.Float, CultureInfo.InvariantCulture, out crop.w);
			}
		}
		crop.z -= crop.x;
		crop.w -= crop.y;
		Color tint = MinecraftBlockModels.ParticleTint(target.itemId, target.placed?.state) * 0.6f;
		tint.a = 1f;
		Bounds bounds = target.bounds;
		float num = 2.5f;
		if (burstCount > 0)
		{
			burstCount = MinecraftVideoOptions.ParticleCount(burstCount);
			for (int i = 0; i < burstCount; i++)
			{
				Add(value, burstCenter / num + new Vector3(UnityEngine.Random.Range(-0.7f, 0.7f), 0f, UnityEngine.Random.Range(-0.7f, 0.7f)), Vector3.zero, crop, tint, hit: false);
			}
			return;
		}
		if (!broken)
		{
			if (MinecraftVideoOptions.ShouldSpawnParticle())
			{
				Add(value, (target.point + target.normal * 0.1f * num) / num, Vector3.zero, crop, tint, hit: true);
			}
			return;
		}
		int num2 = Mathf.Clamp(Mathf.CeilToInt(bounds.size.x / num / 0.25f), 2, 4);
		int num3 = Mathf.Clamp(Mathf.CeilToInt(bounds.size.y / num / 0.25f), 2, 4);
		int num4 = Mathf.Clamp(Mathf.CeilToInt(bounds.size.z / num / 0.25f), 2, 4);
		for (int j = 0; j < num2; j++)
		{
			for (int k = 0; k < num3; k++)
			{
				for (int l = 0; l < num4; l++)
				{
					if (MinecraftVideoOptions.ShouldSpawnParticle())
					{
						Vector3 vector = new Vector3(((float)j + 0.5f) / (float)num2, ((float)k + 0.5f) / (float)num3, ((float)l + 0.5f) / (float)num4);
						Add(value, (bounds.min + Vector3.Scale(bounds.size, vector) + target.normal * 0.01f) / num, vector - Vector3.one * 0.5f, crop, tint, hit: false);
					}
				}
			}
		}
	}

	private void Add(Batch batch, Vector3 position, Vector3 direction, Vector4 crop, Color tint, bool hit)
	{
		if (fragments.Count >= 512)
		{
			fragments.RemoveAt(0);
		}
		Vector3 vector = (direction + new Vector3(UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(-0.4f, 0.4f))).normalized * ((UnityEngine.Random.value + UnityEngine.Random.value + 1f) * 0.15f * 0.4f) + Vector3.up * 0.1f;
		if (hit)
		{
			vector = new Vector3(vector.x * 0.2f, (vector.y - 0.1f) * 0.2f + 0.1f, vector.z * 0.2f);
		}
		float num = UnityEngine.Random.value * 0.75f;
		float num2 = UnityEngine.Random.value * 0.75f;
		DVec dVec = new DVec(position.x, position.y, position.z);
		fragments.Add(new Fragment
		{
			batch = batch,
			position = dVec,
			previous = dVec,
			velocity = new DVec(vector.x, vector.y, vector.z),
			size = 0.1f * (UnityEngine.Random.value * 0.5f + 0.5f) * (hit ? 0.6f : 1f),
			bodySize = 0.2f * (hit ? 0.6f : 1f),
			life = (int)(4f / (UnityEngine.Random.value * 0.9f + 0.1f)),
			uv = new Vector4(crop.x + num * crop.z, crop.y + num2 * crop.w, crop.z * 0.25f, crop.w * 0.25f),
			tint = tint
		});
	}

	public void Tick()
	{
		if (manager == null || manager.WorldPaused || motor.World == null)
		{
			return;
		}
		for (int num = fragments.Count - 1; num >= 0; num--)
		{
			Fragment fragment = fragments[num];
			if (fragment.age++ >= fragment.life)
			{
				fragments.RemoveAt(num);
			}
			else
			{
				fragment.previous = fragment.position;
				fragment.velocity.y -= 0.04;
				double num2 = fragment.bodySize / 2f;
				DBox box = new DBox(fragment.position + new DVec(0.0 - num2, 0.0, 0.0 - num2), fragment.position + new DVec(num2, fragment.bodySize, num2));
				shapes.Clear();
				motor.World.GetShapes(box.Expand(fragment.velocity), shapes);
				DVec dVec = MinecraftPhysics.Resolve(box, fragment.velocity, shapes);
				bool num3 = fragment.velocity.y < 0.0 && dVec.y != fragment.velocity.y;
				fragment.position += dVec;
				if (dVec.x != fragment.velocity.x)
				{
					fragment.velocity.x = 0.0;
				}
				if (dVec.y != fragment.velocity.y)
				{
					fragment.velocity.y = 0.0;
				}
				if (dVec.z != fragment.velocity.z)
				{
					fragment.velocity.z = 0.0;
				}
				fragment.velocity *= 0.98;
				if (num3)
				{
					fragment.velocity.x *= 0.7;
					fragment.velocity.z *= 0.7;
				}
			}
		}
	}

	private void LateUpdate()
	{
		Camera camera = ((manager != null && manager.isMinecraftMode) ? manager.minecraftCamera : null);
		foreach (Batch value in batches.Values)
		{
			value.vertices.Clear();
			value.uv.Clear();
			value.colors.Clear();
			value.indices.Clear();
			value.root.SetActive(camera != null);
		}
		if (camera == null)
		{
			return;
		}
		Vector3 right = camera.transform.right;
		Vector3 up = camera.transform.up;
		foreach (Fragment fragment in fragments)
		{
			Batch batch = fragment.batch;
			Vector3 vector = motor.ToWorld(fragment.previous + (fragment.position - fragment.previous) * motor.RenderAlpha);
			float num = fragment.size * 2.5f;
			int count = batch.vertices.Count;
			batch.vertices.Add(vector - (right + up) * num);
			batch.vertices.Add(vector + (-right + up) * num);
			batch.vertices.Add(vector + (right + up) * num);
			batch.vertices.Add(vector + (right - up) * num);
			batch.uv.Add(new Vector2(fragment.uv.x + fragment.uv.z, fragment.uv.y));
			batch.uv.Add(new Vector2(fragment.uv.x + fragment.uv.z, fragment.uv.y + fragment.uv.w));
			batch.uv.Add(new Vector2(fragment.uv.x, fragment.uv.y + fragment.uv.w));
			batch.uv.Add(new Vector2(fragment.uv.x, fragment.uv.y));
			for (int i = 0; i < 4; i++)
			{
				batch.colors.Add(fragment.tint);
			}
			batch.indices.Add(count);
			batch.indices.Add(count + 1);
			batch.indices.Add(count + 2);
			batch.indices.Add(count);
			batch.indices.Add(count + 2);
			batch.indices.Add(count + 3);
		}
		foreach (Batch value2 in batches.Values)
		{
			value2.root.SetActive(value2.vertices.Count > 0);
			if (value2.vertices.Count != 0)
			{
				value2.material.mainTextureScale = value2.source.mainTextureScale;
				value2.material.mainTextureOffset = value2.source.mainTextureOffset;
				value2.mesh.Clear();
				value2.mesh.SetVertices(value2.vertices);
				value2.mesh.SetUVs(0, value2.uv);
				value2.mesh.SetColors(value2.colors);
				value2.mesh.SetTriangles(value2.indices, 0);
				value2.mesh.RecalculateBounds();
			}
		}
	}

	private void OnDestroy()
	{
		foreach (Batch value in batches.Values)
		{
			UnityEngine.Object.Destroy(value.root);
			UnityEngine.Object.Destroy(value.mesh);
			UnityEngine.Object.Destroy(value.material);
		}
	}
}
