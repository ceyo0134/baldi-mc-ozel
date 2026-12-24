using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class MinecraftDragonDeathPresentation : MonoBehaviour
{
	private struct RayRandom
	{
		private long state;

		public RayRandom(long seed)
		{
			state = (seed ^ 0x5DEECE66DL) & 0xFFFFFFFFFFFFL;
		}

		public float NextFloat()
		{
			state = (state * 25214903917L + 11) & 0xFFFFFFFFFFFFL;
			return (float)(state >> 24) / 16777216f;
		}
	}

	private Material dissolveMaterial;

	private Material rayMaterial;

	private Mesh rayMesh;

	private Transform rays;

	private readonly List<MeshRenderer> body = new List<MeshRenderer>();

	private readonly List<Material> originalMaterials = new List<Material>();

	private readonly List<Vector3> vertices = new List<Vector3>(540);

	private readonly List<Color> colors = new List<Color>(540);

	private readonly List<int> indices = new List<int>(540);

	private float lastProgress = -1f;

	public void Initialize(IEnumerable<MeshRenderer> renderers)
	{
		Shader shader = Resources.Load<Shader>("MinecraftDragonDissolve");
		if (shader != null)
		{
			dissolveMaterial = new Material(shader)
			{
				name = "26.3 dying dragon"
			};
			dissolveMaterial.SetTexture("_MainTex", Resources.Load<Texture2D>("MinecraftEntities/Textures/ender_dragon"));
			dissolveMaterial.SetTexture("_DissolveMask", Resources.Load<Texture2D>("MinecraftEntities/Textures/ender_dragon_exploding"));
			foreach (MeshRenderer renderer in renderers)
			{
				if (renderer != null)
				{
					body.Add(renderer);
					originalMaterials.Add(renderer.sharedMaterial);
					renderer.sharedMaterial = dissolveMaterial;
				}
			}
		}
		shader = Resources.Load<Shader>("MinecraftDragonRays");
		if (!(shader == null))
		{
			rayMaterial = new Material(shader)
			{
				name = "26.3 dragon death rays"
			};
			rays = new GameObject("Dragon death rays", typeof(MeshFilter), typeof(MeshRenderer)).transform;
			rays.gameObject.layer = base.gameObject.layer;
			rays.SetParent(base.transform, worldPositionStays: false);
			rays.localScale = Vector3.one * 2.5f;
			rayMesh = new Mesh
			{
				name = "26.3 seed-432 dragon rays"
			};
			rayMesh.MarkDynamic();
			rays.GetComponent<MeshFilter>().sharedMesh = rayMesh;
			MeshRenderer component = rays.GetComponent<MeshRenderer>();
			component.sharedMaterial = rayMaterial;
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
		}
	}

	public void Present(MinecraftEntityWorld.Actor actor, float partial)
	{
		float num = Mathf.Clamp01(((float)actor.deathAge + partial) / 200f);
		if (dissolveMaterial != null)
		{
			dissolveMaterial.SetFloat("_Remaining", 1f - num);
		}
		if (rays == null || rayMesh == null)
		{
			return;
		}
		float x = (actor.DragonHistoricalY(5) - actor.DragonHistoricalY(10)) * 10f;
		float y = Mathf.DeltaAngle(actor.health.transform.eulerAngles.y, actor.DragonHistoricalYaw(7));
		Quaternion quaternion = Quaternion.Euler(x, y, 0f);
		rays.localPosition = quaternion * new Vector3(0f, 2.501f, 1f) * 2.5f;
		rays.localRotation = quaternion;
		if (num != lastProgress)
		{
			lastProgress = num;
			vertices.Clear();
			colors.Clear();
			indices.Clear();
			float num2 = Mathf.Clamp01((num - 0.8f) / 0.2f);
			int num3 = Mathf.FloorToInt((num + num * num) * 0.5f * 60f);
			RayRandom rayRandom = new RayRandom(432L);
			Quaternion identity = Quaternion.identity;
			Color center = new Color(1f, 1f, 1f, 1f - num2);
			Color edge = new Color(1f, 0f, 1f, 0f);
			for (int i = 0; i < num3; i++)
			{
				Quaternion quaternion2 = RotationXYZ(rayRandom.NextFloat() * 360f, rayRandom.NextFloat() * 360f, rayRandom.NextFloat() * 360f) * RotationXYZ(rayRandom.NextFloat() * 360f, rayRandom.NextFloat() * 360f, rayRandom.NextFloat() * 360f + num * 90f);
				identity *= quaternion2;
				float y2 = rayRandom.NextFloat() * 20f + 5f + num2 * 10f;
				float num4 = rayRandom.NextFloat() * 2f + 1f + num2 * 2f;
				Vector3 vector = Convert(identity * new Vector3(-0.8660254f * num4, y2, -0.5f * num4));
				Vector3 vector2 = Convert(identity * new Vector3(0.8660254f * num4, y2, -0.5f * num4));
				Vector3 vector3 = Convert(identity * new Vector3(0f, y2, num4));
				Triangle(vector, vector2, center, edge);
				Triangle(vector2, vector3, center, edge);
				Triangle(vector3, vector, center, edge);
			}
			rayMesh.Clear();
			rayMesh.SetVertices(vertices);
			rayMesh.SetColors(colors);
			rayMesh.SetTriangles(indices, 0);
			rayMesh.RecalculateBounds();
		}
	}

	private static Quaternion RotationXYZ(float x, float y, float z)
	{
		return Quaternion.AngleAxis(x, Vector3.right) * Quaternion.AngleAxis(y, Vector3.up) * Quaternion.AngleAxis(z, Vector3.forward);
	}

	private static Vector3 Convert(Vector3 source)
	{
		return new Vector3(source.x, 0f - source.y, 0f - source.z);
	}

	private void Triangle(Vector3 a, Vector3 b, Color center, Color edge)
	{
		int count = vertices.Count;
		vertices.Add(Vector3.zero);
		vertices.Add(a);
		vertices.Add(b);
		colors.Add(center);
		colors.Add(edge);
		colors.Add(edge);
		indices.Add(count);
		indices.Add(count + 1);
		indices.Add(count + 2);
	}

	private void OnDestroy()
	{
		for (int i = 0; i < body.Count; i++)
		{
			if (body[i] != null && body[i].sharedMaterial == dissolveMaterial)
			{
				body[i].sharedMaterial = originalMaterials[i];
			}
		}
		if (dissolveMaterial != null)
		{
			Object.Destroy(dissolveMaterial);
		}
		if (rayMaterial != null)
		{
			Object.Destroy(rayMaterial);
		}
		if (rayMesh != null)
		{
			Object.Destroy(rayMesh);
		}
	}
}
