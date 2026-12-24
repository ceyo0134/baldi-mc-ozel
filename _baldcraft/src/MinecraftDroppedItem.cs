using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftDroppedItem : MonoBehaviour
{
	public static readonly HashSet<MinecraftDroppedItem> All = new HashSet<MinecraftDroppedItem>();

	public MinecraftItemStack stack;

	private MinecraftInventory inventory;

	private MinecraftPlayerController motor;

	private MinecraftPlayerStats stats;

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private MinecraftFluids fluids;

	private MinecraftDroppedItemVisuals visuals;

	private DVec position;

	private DVec previousPosition;

	private DVec velocity;

	private readonly List<DBox> shapes = new List<DBox>();

	private readonly List<MinecraftDroppedItem> neighbours = new List<MinecraftDroppedItem>();

	private double accumulator;

	private int age;

	private int ticks;

	private int pickupDelay = 40;

	private int health = 5;

	private int fireTicks;

	private float bobOffset;

	private bool ground;

	private bool removed;

	public int PickupDelayTicks => pickupDelay;

	public bool IsBurning
	{
		get
		{
			if (fireTicks > 0)
			{
				return !Resists("minecraft:in_fire");
			}
			return false;
		}
	}

	public Bounds BodyBounds => new Bounds((motor != null) ? motor.ToWorld(position + new DVec(0.0, 0.125, 0.0)) : base.transform.position, Vector3.one * 0.25f * ((motor != null) ? motor.unitsPerBlock : 2.5f));

	private DBox Bounds => new DBox(position - new DVec(0.125, 0.0, 0.125), position + new DVec(0.125, 0.25, 0.125));

	private bool Mergeable
	{
		get
		{
			if (!removed && stack != null && !stack.IsEmpty && pickupDelay != 32767 && age != -32768 && age < 6000)
			{
				return stack.count < stack.MaxStack;
			}
			return false;
		}
	}

	public MinecraftItemStack Take(int count)
	{
		if (removed || stack == null || stack.IsEmpty || count <= 0 || pickupDelay > 0)
		{
			return new MinecraftItemStack();
		}
		MinecraftItemStack minecraftItemStack = stack.Clone();
		minecraftItemStack.count = Math.Min(count, stack.count);
		stack.count -= minecraftItemStack.count;
		if (stack.IsEmpty)
		{
			Discard();
		}
		else
		{
			visuals?.Present(stack.count, age, bobOffset);
		}
		return minecraftItemStack;
	}

	private void OnEnable()
	{
		All.Add(this);
	}

	private void OnDisable()
	{
		All.Remove(this);
	}

	private static MinecraftDroppedItem Create(MinecraftInventory owner, MinecraftItemStack item)
	{
		if (owner == null || item == null || item.IsEmpty)
		{
			return null;
		}
		GameObject gameObject = new GameObject("Minecraft dropped " + item.id);
		MinecraftDroppedItem minecraftDroppedItem = gameObject.AddComponent<MinecraftDroppedItem>();
		minecraftDroppedItem.inventory = owner;
		minecraftDroppedItem.motor = owner.GetComponent<MinecraftPlayerController>();
		minecraftDroppedItem.manager = owner.GetComponent<MinecraftIntegrationManager>();
		minecraftDroppedItem.stats = owner.GetComponent<MinecraftPlayerStats>();
		minecraftDroppedItem.world = owner.GetComponent<MinecraftBlockWorld>();
		minecraftDroppedItem.fluids = owner.GetComponent<MinecraftFluids>();
		minecraftDroppedItem.stack = item.Clone();
		minecraftDroppedItem.bobOffset = UnityEngine.Random.value * MathF.PI * 2f;
		minecraftDroppedItem.visuals = new MinecraftDroppedItemVisuals(gameObject.transform, minecraftDroppedItem.stack, minecraftDroppedItem.motor.unitsPerBlock);
		return minecraftDroppedItem;
	}

	public static MinecraftDroppedItem Spawn(MinecraftInventory owner, MinecraftItemStack item)
	{
		MinecraftDroppedItem minecraftDroppedItem = Create(owner, item);
		if (minecraftDroppedItem == null)
		{
			return null;
		}
		MinecraftPlayerController minecraftPlayerController = minecraftDroppedItem.motor;
		MinecraftIntegrationManager minecraftIntegrationManager = minecraftDroppedItem.manager;
		minecraftDroppedItem.position = ((minecraftPlayerController.Simulation != null) ? minecraftPlayerController.Simulation.position : minecraftPlayerController.ToBlocks(minecraftPlayerController.transform.position));
		minecraftDroppedItem.position.y += minecraftPlayerController.EyeHeight - 0.3f;
		Vector3 direction = minecraftIntegrationManager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay().direction;
		float num = UnityEngine.Random.value * MathF.PI * 2f;
		float num2 = 0.02f * UnityEngine.Random.value;
		minecraftDroppedItem.velocity = new DVec((double)(direction.x * 0.3f) + Math.Cos(num) * (double)num2, direction.y * 0.3f + 0.1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.1f, (double)(direction.z * 0.3f) + Math.Sin(num) * (double)num2);
		minecraftDroppedItem.Snap();
		return minecraftDroppedItem;
	}

	public static MinecraftDroppedItem SpawnAt(MinecraftInventory owner, MinecraftItemStack item, Vector3 worldPosition, int delay = 10)
	{
		MinecraftDroppedItem minecraftDroppedItem = Create(owner, item);
		if (minecraftDroppedItem == null)
		{
			return null;
		}
		minecraftDroppedItem.position = minecraftDroppedItem.motor.ToBlocks(worldPosition);
		minecraftDroppedItem.velocity = new DVec(UnityEngine.Random.Range(-0.1f, 0.1f), 0.2, UnityEngine.Random.Range(-0.1f, 0.1f));
		minecraftDroppedItem.pickupDelay = delay;
		minecraftDroppedItem.Snap();
		return minecraftDroppedItem;
	}

	private void Snap()
	{
		previousPosition = position;
		base.transform.position = motor.ToWorld(position);
		visuals.Present(stack.count, age, bobOffset);
	}

	public void SetVelocity(DVec value)
	{
		velocity = value;
	}

	private void Update()
	{
		if (manager == null || motor == null || stack == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		bool isMinecraftMode = manager.isMinecraftMode;
		visuals?.SetActive(isMinecraftMode);
		if (!isMinecraftMode || manager.WorldPaused || motor.World == null || removed)
		{
			return;
		}
		accumulator += Time.deltaTime;
		while (accumulator >= 0.05)
		{
			accumulator -= 0.05;
			previousPosition = position;
			Tick();
			if (removed)
			{
				return;
			}
		}
		float num = (float)(accumulator * 20.0);
		base.transform.position = Vector3.Lerp(motor.ToWorld(previousPosition), motor.ToWorld(position), num);
		visuals?.Present(stack.count, (float)age + num, bobOffset);
	}

	private void Tick()
	{
		if (stack.IsEmpty)
		{
			Discard();
			return;
		}
		ticks++;
		if (pickupDelay > 0 && pickupDelay != 32767)
		{
			pickupDelay--;
		}
		SampleFluids(out var waterDepth, out var lavaDepth, out var current);
		velocity += current;
		if (waterDepth > 0.1)
		{
			FluidMovement(0.9900000095367432);
		}
		else if (lavaDepth > 0.1)
		{
			FluidMovement(0.949999988079071);
		}
		else
		{
			velocity.y -= 0.04;
		}
		DVec dVec = position;
		DBox bounds = Bounds;
		bool flag = Collides(bounds.Deflate(1E-07));
		if (flag)
		{
			EscapeSolid();
		}
		if (flag || !ground || velocity.HorizontalSquared > 9.999999747378752E-06 || (ticks + GetInstanceID()) % 4 == 0)
		{
			DVec dVec2;
			if (flag)
			{
				dVec2 = velocity;
			}
			else
			{
				shapes.Clear();
				motor.World.GetShapes(bounds.Expand(velocity), shapes);
				dVec2 = MinecraftPhysics.Resolve(bounds, velocity, shapes);
			}
			position += dVec2;
			ground = !flag && dVec2.y != velocity.y && velocity.y < 0.0;
			if (dVec2.x != velocity.x)
			{
				velocity.x = 0.0;
			}
			if (dVec2.z != velocity.z)
			{
				velocity.z = 0.0;
			}
			if (dVec2.y != velocity.y)
			{
				double num = ((ground && 0.0 - velocity.y > 0.04) ? GroundBounce() : 0.0);
				double num2 = ((num > 0.0 && velocity.y != 0.0) ? (dVec2.y / velocity.y) : 0.0);
				velocity.y = (num2 * 0.04 - velocity.y) * ((num > 0.0) ? (1.0 + num2 * -0.019999980926513672) : 1.0) * num;
			}
			MinecraftPlacedBlock minecraftPlacedBlock = ((world != null) ? world.BlockAt(Cell(position)) : null);
			float num3 = ((minecraftPlacedBlock != null) ? MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId) : null)?.speedFactor ?? 1f;
			if (num3 == 1f && waterDepth <= 0.0 && lavaDepth <= 0.0)
			{
				MinecraftPlacedBlock minecraftPlacedBlock2 = ((world != null) ? world.BlockAt(Cell(position - new DVec(0.0, 0.9999989867210388, 0.0))) : null);
				num3 = ((minecraftPlacedBlock2 != null) ? MinecraftBlockCatalog.Get(minecraftPlacedBlock2.blockId) : null)?.speedFactor ?? 1f;
			}
			velocity.x *= num3;
			velocity.z *= num3;
			float num4 = 0.98f;
			float num5 = (ground ? (num4 * GroundFriction()) : num4);
			velocity = velocity.Multiply(num5, num4, num5);
			if (ground && velocity.y < 0.0)
			{
				velocity.y *= -0.5;
			}
		}
		SampleHazards();
		if (removed)
		{
			return;
		}
		bool flag2 = Math.Floor(dVec.x) != Math.Floor(position.x) || Math.Floor(dVec.y) != Math.Floor(position.y) || Math.Floor(dVec.z) != Math.Floor(position.z);
		if (ticks % (flag2 ? 2 : 40) == 0 && Mergeable)
		{
			MergeNeighbours();
		}
		if (removed)
		{
			return;
		}
		if (age != -32768)
		{
			age++;
		}
		if (age >= 6000 || position.y < -128.0)
		{
			Discard();
			return;
		}
		SampleFluids(out waterDepth, out lavaDepth, out current);
		velocity += current;
		if (pickupDelay != 0 || manager.isSpectator || !(stats != null) || stats.IsDead || motor.Simulation == null)
		{
			return;
		}
		DBox bounds2 = motor.Simulation.Bounds;
		if (new DBox(bounds2.min - new DVec(1.0, 0.5, 1.0), bounds2.max + new DVec(1.0, 0.5, 1.0)).Intersects(Bounds))
		{
			int count = stack.count;
			stack.count = inventory.Add(stack);
			if (stack.count < count)
			{
				MinecraftAudio.PlayAt("entity.item.pickup", motor.ToWorld(position), 0.2f, (UnityEngine.Random.value - UnityEngine.Random.value) * 0.7f + 1f);
			}
			if (stack.IsEmpty)
			{
				Discard();
			}
		}
	}

	private void FluidMovement(double multiplier)
	{
		velocity = velocity.Multiply(multiplier, 1.0, multiplier);
		if (velocity.y < 0.05999999865889549)
		{
			velocity.y += 0.0005000000237487257;
		}
	}

	private bool Collides(DBox box)
	{
		shapes.Clear();
		motor.World.GetShapes(box, shapes);
		foreach (DBox shape in shapes)
		{
			if (box.Intersects(shape))
			{
				return true;
			}
		}
		return false;
	}

	private void EscapeSolid()
	{
		DVec dVec = position + new DVec(0.0, 0.125, 0.0);
		Vector3Int vector3Int = Cell(dVec);
		DVec dVec2 = dVec - new DVec(vector3Int.x, vector3Int.y, vector3Int.z);
		Vector3Int[] obj = new Vector3Int[5]
		{
			Vector3Int.back,
			Vector3Int.forward,
			Vector3Int.left,
			Vector3Int.right,
			Vector3Int.up
		};
		Vector3Int vector3Int2 = Vector3Int.up;
		double num = double.MaxValue;
		Vector3Int[] array = obj;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3Int vector3Int3 = array[i];
			Vector3Int vector3Int4 = vector3Int + vector3Int3;
			DBox box = new DBox(new DVec(vector3Int4.x, vector3Int4.y, vector3Int4.z), new DVec(vector3Int4.x + 1, vector3Int4.y + 1, vector3Int4.z + 1)).Deflate(1E-05);
			if (!Collides(box))
			{
				int axis = ((vector3Int3.x == 0) ? ((vector3Int3.y != 0) ? 1 : 2) : 0);
				double num2 = ((vector3Int3.x + vector3Int3.y + vector3Int3.z > 0) ? (1.0 - dVec2.Get(axis)) : dVec2.Get(axis));
				if (num2 < num)
				{
					num = num2;
					vector3Int2 = vector3Int3;
				}
			}
		}
		velocity *= 0.75;
		int axis2 = ((vector3Int2.x == 0) ? ((vector3Int2.y != 0) ? 1 : 2) : 0);
		velocity.Set(axis2, (float)(vector3Int2.x + vector3Int2.y + vector3Int2.z) * (UnityEngine.Random.value * 0.2f + 0.1f));
	}

	private float GroundFriction()
	{
		MinecraftPlacedBlock minecraftPlacedBlock = ((world != null) ? world.BlockAt(Cell(position - new DVec(0.0, 0.9999989867210388, 0.0))) : null);
		return ((minecraftPlacedBlock != null) ? MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId) : null)?.friction ?? 0.6f;
	}

	private double GroundBounce()
	{
		MinecraftPlacedBlock minecraftPlacedBlock = ((world != null) ? world.BlockAt(Cell(position - new DVec(0.0, 0.2, 0.0))) : null);
		if (minecraftPlacedBlock == null || MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "suppresses_bounce"))
		{
			return 0.0;
		}
		return (minecraftPlacedBlock.blockId == "minecraft:slime_block") ? 0.8f : ((minecraftPlacedBlock.blockId.EndsWith("_bed", StringComparison.Ordinal) || minecraftPlacedBlock.blockId == "minecraft:shelf_mushroom") ? 0.6f : 0f);
	}

	private static Vector3Int Cell(DVec p)
	{
		return new Vector3Int((int)Math.Floor(p.x), (int)Math.Floor(p.y), (int)Math.Floor(p.z));
	}

	private void SampleFluids(out double waterDepth, out double lavaDepth, out DVec current)
	{
		waterDepth = (lavaDepth = 0.0);
		current = default(DVec);
		if (fluids == null)
		{
			return;
		}
		DVec total = default(DVec);
		DVec total2 = default(DVec);
		int num = 0;
		int num2 = 0;
		DBox dBox = Bounds.Deflate(0.001);
		for (int i = (int)Math.Floor(dBox.min.x); (double)i < Math.Ceiling(dBox.max.x); i++)
		{
			for (int j = (int)Math.Floor(dBox.min.y); (double)j < Math.Ceiling(dBox.max.y); j++)
			{
				for (int k = (int)Math.Floor(dBox.min.z); (double)k < Math.Ceiling(dBox.max.z); k++)
				{
					Vector3Int cell = new Vector3Int(i, j, k);
					MinecraftFluids.Cell cell2 = fluids.At(cell);
					if (cell2.Empty)
					{
						continue;
					}
					double num3 = (double)((float)j + fluids.Height(cell)) - dBox.min.y;
					if (!(num3 < 0.0))
					{
						DVec dVec = fluids.FlowVector(cell);
						if (num3 < 0.4)
						{
							dVec *= num3;
						}
						if (cell2.kind == "minecraft:water")
						{
							waterDepth = Math.Max(waterDepth, num3);
							total += dVec;
							num++;
						}
						else
						{
							lavaDepth = Math.Max(lavaDepth, num3);
							total2 += dVec;
							num2++;
						}
					}
				}
			}
		}
		current = FluidCurrent(total, num, 0.014) + FluidCurrent(total2, num2, 0.0023333333333333335);
	}

	private DVec FluidCurrent(DVec total, int count, double push)
	{
		if (count == 0 || total.LengthSquared < 9.999999747378752E-06)
		{
			return default(DVec);
		}
		DVec result = total * (push / (double)count);
		double num = Math.Sqrt(result.LengthSquared);
		if (Math.Abs(velocity.x) < 0.003 && Math.Abs(velocity.z) < 0.003 && num < 0.0045000000000000005 && num > 0.0)
		{
			result *= 0.0045000000000000005 / num;
		}
		return result;
	}

	private void SampleHazards()
	{
		if (world == null)
		{
			return;
		}
		DBox dBox = Bounds.Deflate(0.001);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		float num = 1f;
		for (int i = (int)Math.Floor(dBox.min.x); (double)i < Math.Ceiling(dBox.max.x); i++)
		{
			for (int j = (int)Math.Floor(dBox.min.y); (double)j < Math.Ceiling(dBox.max.y); j++)
			{
				for (int k = (int)Math.Floor(dBox.min.z); (double)k < Math.Ceiling(dBox.max.z); k++)
				{
					Vector3Int vector3Int = new Vector3Int(i, j, k);
					MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int);
					if (!(minecraftPlacedBlock == null))
					{
						MinecraftFluids.Cell cell = ((fluids != null) ? fluids.At(vector3Int) : default(MinecraftFluids.Cell));
						if (!cell.Empty && (double)((float)j + fluids.Height(vector3Int)) >= dBox.min.y)
						{
							flag |= cell.kind == "minecraft:water";
							flag2 |= cell.kind == "minecraft:lava";
						}
						if (minecraftPlacedBlock.blockId == "minecraft:bubble_column" && fluids != null)
						{
							velocity.y = MinecraftFluids.BubbleVelocity(velocity.y, MinecraftBlockConnections.Value(minecraftPlacedBlock.state, "drag", "true") == "true", fluids.At(vector3Int + Vector3Int.up).Empty);
						}
						if (MinecraftFire.IsFire(minecraftPlacedBlock.blockId))
						{
							flag3 = true;
							num = Math.Max(num, (!(minecraftPlacedBlock.blockId == "minecraft:soul_fire")) ? 1 : 2);
						}
						if (minecraftPlacedBlock.blockId == "minecraft:cactus")
						{
							DamageByType(1f, "minecraft:cactus");
						}
						if (removed)
						{
							return;
						}
					}
				}
			}
		}
		if (flag)
		{
			fireTicks = 0;
		}
		if (Resists("minecraft:in_fire"))
		{
			fireTicks = 0;
			return;
		}
		if (fireTicks > 0)
		{
			if (fireTicks % 20 == 0 && !flag2)
			{
				DamageByType(1f, "minecraft:on_fire");
			}
			fireTicks--;
		}
		if (flag2)
		{
			fireTicks = 300;
			DamageByType(4f, "minecraft:lava");
			if (ticks % 10 == 0 || removed)
			{
				MinecraftAudio.PlayAt("entity.generic.burn", motor.ToWorld(position), 0.4f, 2f + UnityEngine.Random.value * 0.4f);
			}
		}
		else if (flag3)
		{
			if (++fireTicks >= 0)
			{
				fireTicks = 160;
			}
			DamageByType(num, "minecraft:in_fire");
		}
		else if (fireTicks <= 0)
		{
			fireTicks = 0;
		}
	}

	public bool Resists(string damageType)
	{
		if (stack == null || stack.IsEmpty)
		{
			return false;
		}
		MinecraftDamageTypes.Definition definition = MinecraftDamageTypes.Get(damageType);
		if (definition == null)
		{
			return false;
		}
		if (stack.components != null && stack.components.TryGetValue("minecraft:damage_resistant", out var value))
		{
			try
			{
				if (!MinecraftCommandDispatcher.ComponentMap(value).TryGetValue("types", out value))
				{
					return false;
				}
				value = value.Trim();
				if (value.StartsWith("["))
				{
					foreach (string item in MinecraftCommandReader.SplitTopLevel(value.Substring(1, value.Length - 2), ','))
					{
						if (MinecraftItemRegistry.NormalizeId(MinecraftCommandDispatcher.SnbtString(item)) == definition.id)
						{
							return true;
						}
					}
					return false;
				}
				string text = MinecraftCommandDispatcher.SnbtString(value);
				return text.StartsWith("#") ? definition.Has(MinecraftItemRegistry.NormalizeId(text.Substring(1)).Substring(10)) : (MinecraftItemRegistry.NormalizeId(text) == definition.id);
			}
			catch (MinecraftCommandException)
			{
				return false;
			}
		}
		string text2 = stack.Definition?.damageResistantTag;
		if (!string.IsNullOrEmpty(text2))
		{
			return definition.Has(text2.Substring(text2.IndexOf(':') + 1));
		}
		return false;
	}

	public bool DamageByType(float amount, string damageType)
	{
		if (removed || stack == null || stack.IsEmpty || amount <= 0f || Resists(damageType))
		{
			return false;
		}
		health = (int)((float)health - amount);
		if (health <= 0)
		{
			if (stack.components != null && stack.components.TryGetValue("minecraft:container", out var value))
			{
				stack.components.Remove("minecraft:container");
				MinecraftItemStack[] array = MinecraftContainerContents.Parse(value);
				foreach (MinecraftItemStack minecraftItemStack in array)
				{
					if (!minecraftItemStack.IsEmpty)
					{
						SpawnAt(inventory, minecraftItemStack, motor.ToWorld(position), 0);
					}
				}
			}
			Discard();
		}
		return true;
	}

	private void MergeNeighbours()
	{
		neighbours.Clear();
		neighbours.AddRange(All);
		DBox bounds = Bounds;
		DBox dBox = new DBox(bounds.min - new DVec(0.5, 0.0, 0.5), bounds.max + new DVec(0.5, 0.0, 0.5));
		foreach (MinecraftDroppedItem neighbour in neighbours)
		{
			if (neighbour == null || neighbour == this || neighbour.manager != manager || !neighbour.Mergeable || !dBox.Intersects(neighbour.Bounds) || !stack.CanStackWith(neighbour.stack) || stack.count + neighbour.stack.count > stack.MaxStack)
			{
				continue;
			}
			MinecraftDroppedItem minecraftDroppedItem = ((neighbour.stack.count < stack.count) ? this : neighbour);
			MinecraftDroppedItem minecraftDroppedItem2 = ((minecraftDroppedItem == this) ? neighbour : this);
			int num = Math.Min(Math.Min(minecraftDroppedItem.stack.MaxStack, 64) - minecraftDroppedItem.stack.count, minecraftDroppedItem2.stack.count);
			if (num > 0)
			{
				minecraftDroppedItem.stack.count += num;
				minecraftDroppedItem2.stack.count -= num;
				minecraftDroppedItem.pickupDelay = Math.Max(minecraftDroppedItem.pickupDelay, minecraftDroppedItem2.pickupDelay);
				minecraftDroppedItem.age = Math.Min(minecraftDroppedItem.age, minecraftDroppedItem2.age);
				if (minecraftDroppedItem2.stack.IsEmpty)
				{
					minecraftDroppedItem2.Discard();
				}
				if (removed)
				{
					break;
				}
			}
		}
	}

	private void Discard()
	{
		if (!removed)
		{
			removed = true;
			if (stack != null)
			{
				stack.count = 0;
			}
			visuals?.SetActive(active: false);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void OnDestroy()
	{
		visuals?.Dispose();
	}
}
