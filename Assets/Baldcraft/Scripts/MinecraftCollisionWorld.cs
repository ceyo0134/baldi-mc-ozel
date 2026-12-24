using System;
using System.Collections.Generic;
using System.Diagnostics;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftCollisionWorld : IMinecraftCollisionWorld, IMinecraftFallResetWorld
{
	private sealed class Shape
	{
		public Collider collider;

		public DBox box;

		public Vector3Int lo;

		public Vector3Int hi;

		public bool oversized;

		public bool nonAxis;
	}

	private readonly Transform owner;

	private readonly MinecraftBoats boats;

	private readonly MinecraftEntityWorld entities;

	private readonly MinecraftSchoolDoors schoolDoors;

	private readonly float scale;

	private readonly Dictionary<Vector3Int, List<Shape>> grid = new Dictionary<Vector3Int, List<Shape>>();

	private readonly HashSet<Shape> found = new HashSet<Shape>();

	private readonly List<Shape> oversized = new List<Shape>();

	private const int CellSize = 8;

	private readonly Dictionary<Collider, Shape> indexed = new Dictionary<Collider, Shape>();

	public int ShapeCount { get; private set; }

	public int NonAxisAlignedCount { get; private set; }

	public int FullRefreshCount { get; private set; }

	public int IncrementalUpdateCount { get; private set; }

	public double LastRefreshMilliseconds { get; private set; }

	public MinecraftCollisionWorld(Transform owner, float scale)
	{
		this.owner = owner;
		this.scale = scale;
		boats = owner.GetComponent<MinecraftBoats>();
		entities = owner.GetComponent<MinecraftEntityWorld>();
		schoolDoors = owner.GetComponent<MinecraftSchoolDoors>();
		Refresh();
	}

	public bool ResetsFallDistance(DVec start, DVec movement)
	{
		double num = Math.Sqrt(movement.LengthSquared);
		if (num <= 0.0)
		{
			return false;
		}
		movement *= Math.Min(1.0, 8.0 / num);
		MinecraftFluids component = owner.GetComponent<MinecraftFluids>();
		if ((object)component == null || !component.IntersectsWaterSegment(start, movement))
		{
			return owner.GetComponent<MinecraftBlockWorld>()?.PowderSnowOnSegment(start, movement) ?? false;
		}
		return true;
	}

	public void Refresh()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		int fullRefreshCount = FullRefreshCount + 1;
		FullRefreshCount = fullRefreshCount;
		grid.Clear();
		oversized.Clear();
		indexed.Clear();
		fullRefreshCount = (NonAxisAlignedCount = 0);
		ShapeCount = fullRefreshCount;
		Physics.SyncTransforms();
		Collider[] array = UnityEngine.Object.FindObjectsOfType<Collider>(includeInactive: true);
		foreach (Collider c in array)
		{
			IndexCollider(c);
		}
		LastRefreshMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
	}

	public void UpdateCollider(Collider collider)
	{
		int incrementalUpdateCount = IncrementalUpdateCount + 1;
		IncrementalUpdateCount = incrementalUpdateCount;
		RemoveCollider(collider);
		if (collider != null && collider.enabled)
		{
			IndexCollider(collider);
		}
	}

	public void UpdateHierarchy(Transform movedRoot)
	{
		if (!(movedRoot == null))
		{
			Physics.SyncTransforms();
			Collider[] componentsInChildren = movedRoot.GetComponentsInChildren<Collider>(includeInactive: true);
			foreach (Collider collider in componentsInChildren)
			{
				UpdateCollider(collider);
			}
		}
	}

	public void RemoveCollider(Collider collider)
	{
		if ((object)collider == null || !indexed.TryGetValue(collider, out var value))
		{
			return;
		}
		indexed.Remove(collider);
		int shapeCount = ShapeCount - 1;
		ShapeCount = shapeCount;
		if (value.nonAxis)
		{
			shapeCount = NonAxisAlignedCount - 1;
			NonAxisAlignedCount = shapeCount;
		}
		if (value.oversized)
		{
			oversized.Remove(value);
			return;
		}
		for (int i = value.lo.x; i <= value.hi.x; i++)
		{
			for (int j = value.lo.y; j <= value.hi.y; j++)
			{
				for (int k = value.lo.z; k <= value.hi.z; k++)
				{
					Vector3Int key = new Vector3Int(i, j, k);
					if (grid.TryGetValue(key, out var value2))
					{
						value2.Remove(value);
						if (value2.Count == 0)
						{
							grid.Remove(key);
						}
					}
				}
			}
		}
	}

	private void IndexCollider(Collider c)
	{
		if (c == null || c.GetComponentInParent<MinecraftSchoolBackface>() != null)
		{
			return;
		}
		bool flag = false;
		if (c.isTrigger || c is CharacterController || c.transform.IsChildOf(owner) || c.GetComponent<MinecraftBodyProxy>() != null || c.GetComponentInParent<MinecraftNpcHealth>() != null || !c.gameObject.activeInHierarchy)
		{
			return;
		}
		Bounds bounds = GeometryBounds(c);
		if (bounds.size == Vector3.zero)
		{
			return;
		}
		DBox box = new DBox(ToBlocks(bounds.min), ToBlocks(bounds.max));
		if (c is MeshCollider && ((MeshCollider)c).sharedMesh != null && ((MeshCollider)c).sharedMesh.vertexCount == 4)
		{
			Mesh sharedMesh = ((MeshCollider)c).sharedMesh;
			Vector3 normalized = c.transform.TransformDirection(sharedMesh.normals[0]).normalized;
			int num = ((!(Mathf.Abs(normalized.x) > 0.9999f)) ? ((Mathf.Abs(normalized.y) > 0.9999f) ? 1 : ((Mathf.Abs(normalized.z) > 0.9999f) ? 2 : (-1))) : 0);
			if (num >= 0)
			{
				double num2 = (box.min.Get(num) + box.max.Get(num)) * 0.5;
				double num3 = Math.Round(num2 * (double)scale, 4) / (double)scale;
				if (Math.Abs(num3 - num2) < 1E-05)
				{
					num2 = num3;
				}
				box.min.Set(num, num2 - ((normalized[num] > 0f) ? 0.001 : 0.0));
				box.max.Set(num, num2 + ((normalized[num] < 0f) ? 0.001 : 0.0));
			}
			else
			{
				flag = true;
			}
		}
		else
		{
			Vector3 eulerAngles = c.transform.eulerAngles;
			if (Mathf.Abs(Mathf.DeltaAngle(eulerAngles.x, Mathf.Round(eulerAngles.x / 90f) * 90f)) > 0.01f || Mathf.Abs(Mathf.DeltaAngle(eulerAngles.y, Mathf.Round(eulerAngles.y / 90f) * 90f)) > 0.01f || Mathf.Abs(Mathf.DeltaAngle(eulerAngles.z, Mathf.Round(eulerAngles.z / 90f) * 90f)) > 0.01f)
			{
				flag = true;
				BoxCollider boxCollider = c as BoxCollider;
				if (boxCollider != null)
				{
					Vector3 vector = c.transform.TransformVector(Vector3.right);
					Vector3 vector2 = c.transform.TransformVector(Vector3.up);
					Vector3 vector3 = c.transform.TransformVector(Vector3.forward);
					Vector3 vector4 = Vector3.Scale(boxCollider.size * 0.5f / scale, new Vector3(vector.magnitude, vector2.magnitude, vector3.magnitude));
					vector.Normalize();
					vector2.Normalize();
					vector3.Normalize();
					box.detail = new MinecraftOrientedShape(ToBlocks(c.transform.TransformPoint(boxCollider.center)), new DVec(vector4.x, vector4.y, vector4.z), new DVec(vector.x, vector.y, vector.z), new DVec(vector2.x, vector2.y, vector2.z), new DVec(vector3.x, vector3.y, vector3.z));
				}
			}
		}
		Shape shape = new Shape
		{
			collider = c,
			box = box,
			nonAxis = flag,
			lo = Cell(box.min),
			hi = Cell(box.max)
		};
		indexed[c] = shape;
		int shapeCount = ShapeCount + 1;
		ShapeCount = shapeCount;
		if (flag)
		{
			shapeCount = NonAxisAlignedCount + 1;
			NonAxisAlignedCount = shapeCount;
		}
		if ((long)(shape.hi.x - shape.lo.x + 1) * (long)(shape.hi.y - shape.lo.y + 1) * (shape.hi.z - shape.lo.z + 1) > 4096)
		{
			shape.oversized = true;
			oversized.Add(shape);
			return;
		}
		for (int i = shape.lo.x; i <= shape.hi.x; i++)
		{
			for (int j = shape.lo.y; j <= shape.hi.y; j++)
			{
				for (int k = shape.lo.z; k <= shape.hi.z; k++)
				{
					Vector3Int key = new Vector3Int(i, j, k);
					if (!grid.TryGetValue(key, out var value))
					{
						value = new List<Shape>();
						grid.Add(key, value);
					}
					value.Add(shape);
				}
			}
		}
	}

	private static Bounds GeometryBounds(Collider c)
	{
		Bounds bounds;
		if (c is BoxCollider)
		{
			BoxCollider boxCollider = (BoxCollider)c;
			bounds = new Bounds(boxCollider.center, boxCollider.size);
		}
		else
		{
			if (!(c is MeshCollider) || !(((MeshCollider)c).sharedMesh != null))
			{
				return c.bounds;
			}
			bounds = ((MeshCollider)c).sharedMesh.bounds;
		}
		Bounds result = new Bounds(c.transform.TransformPoint(bounds.center), Vector3.zero);
		for (int i = 0; i < 8; i++)
		{
			Vector3 position = bounds.center + Vector3.Scale(bounds.extents, new Vector3((((uint)i & (true ? 1u : 0u)) != 0) ? 1 : (-1), (((uint)i & 2u) != 0) ? 1 : (-1), (((uint)i & 4u) != 0) ? 1 : (-1)));
			result.Encapsulate(c.transform.TransformPoint(position));
		}
		return result;
	}

	public void GetShapes(DBox region, List<DBox> shapes)
	{
		GetBlockShapes(region, shapes);
		boats?.AppendCollisionShapes(region, shapes);
		entities?.AppendHappyGhastCollision(region, shapes);
		entities?.AppendShulkerCollision(region, shapes);
		MinecraftNativeNpcClone.AppendBlockingShapes(region, shapes);
	}

	void IMinecraftCollisionWorld.GetShapes(DBox region, List<DBox> shapes)
	{
		GetShapes(region, shapes);
		owner.GetComponent<MinecraftBlockWorld>()?.AppendPowderSnowCollision(region, shapes);
	}

	public void GetEntityShapes(DBox region, List<DBox> shapes, MinecraftNpcHealth entity, float fallDistance = 0f)
	{
		if (entity != null && schoolDoors != null)
		{
			DVec dVec = (region.min + region.max) * 0.5;
			DVec dVec2 = region.max - region.min;
			Bounds sweptBody = new Bounds(new Vector3((float)dVec.x, (float)dVec.y, (float)dVec.z) * scale, new Vector3((float)dVec2.x, (float)dVec2.y, (float)dVec2.z) * scale);
			schoolDoors.TouchMob(entity, sweptBody);
		}
		GetShapes(region, shapes);
		if (!(entity == null))
		{
			owner.GetComponent<MinecraftBlockWorld>()?.AppendPowderSnowCollision(region, shapes, entity.CanWalkOnPowderSnow, entity.FeetPosition.y / scale, fallDistance);
		}
	}

	public void GetBlockShapes(DBox region, List<DBox> shapes)
	{
		GatherBlockShapes(region, shapes, -1);
	}

	public void GetCameraShapes(DBox region, List<DBox> shapes, int layerMask)
	{
		GatherBlockShapes(region, shapes, layerMask);
	}

	private void GatherBlockShapes(DBox region, List<DBox> shapes, int layerMask)
	{
		found.Clear();
		Vector3Int vector3Int = Cell(region.min - new DVec(1E-05, 1E-05, 1E-05));
		Vector3Int vector3Int2 = Cell(region.max + new DVec(1E-05, 1E-05, 1E-05));
		for (int i = vector3Int.x; i <= vector3Int2.x; i++)
		{
			for (int j = vector3Int.y; j <= vector3Int2.y; j++)
			{
				for (int k = vector3Int.z; k <= vector3Int2.z; k++)
				{
					if (!grid.TryGetValue(new Vector3Int(i, j, k), out var value))
					{
						continue;
					}
					foreach (Shape item in value)
					{
						if (found.Add(item))
						{
							Add(item, region, shapes, layerMask);
						}
					}
				}
			}
		}
		foreach (Shape item2 in oversized)
		{
			Add(item2, region, shapes, layerMask);
		}
	}

	private void Add(Shape entry, DBox region, List<DBox> shapes, int layerMask)
	{
		Collider collider = entry.collider;
		if (!(collider == null) && collider.enabled && collider.gameObject.activeInHierarchy && (layerMask & (1 << collider.gameObject.layer)) != 0 && !Physics.GetIgnoreLayerCollision(owner.gameObject.layer, collider.gameObject.layer))
		{
			DBox box = entry.box;
			if (region.max.x >= box.min.x - 1E-05 && region.min.x <= box.max.x + 1E-05 && region.max.y >= box.min.y - 1E-05 && region.min.y <= box.max.y + 1E-05 && region.max.z >= box.min.z - 1E-05 && region.min.z <= box.max.z + 1E-05)
			{
				shapes.Add(box);
			}
		}
	}

	private static Vector3Int Cell(DVec p)
	{
		return new Vector3Int((int)Math.Floor(p.x / 8.0), (int)Math.Floor(p.y / 8.0), (int)Math.Floor(p.z / 8.0));
	}

	private DVec ToBlocks(Vector3 p)
	{
		return new DVec((double)p.x / (double)scale, (double)p.y / (double)scale, (double)p.z / (double)scale);
	}
}
