using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class MinecraftRails : MonoBehaviour, MinecraftRailState.IWorld
{
	public sealed class Cart
	{
		public GameObject gameObject;

		public Transform model;

		public Transform body;

		public DVec position;

		public DVec previousPosition;

		public DVec velocity;

		public bool grounded;

		public float damage;

		public int hurtTicks;

		public float yaw;

		public float pitch;
	}

	private static readonly Vector3Int N = Vector3Int.back;

	private static readonly Vector3Int S = Vector3Int.forward;

	private static readonly Vector3Int W = Vector3Int.left;

	private static readonly Vector3Int E = Vector3Int.right;

	private static readonly Vector3Int U = Vector3Int.up;

	private readonly HashSet<Vector3Int> dirty = new HashSet<Vector3Int>();

	private readonly Dictionary<Vector3Int, int> detectorChecks = new Dictionary<Vector3Int, int>();

	private readonly Dictionary<Vector3Int, MinecraftPlacedBlock> activeRails = new Dictionary<Vector3Int, MinecraftPlacedBlock>();

	private MinecraftPlacedBlock[] railSnapshot = new MinecraftPlacedBlock[0];

	private bool railIndexChanged;

	private readonly List<Cart> carts = new List<Cart>();

	private readonly List<DBox> shapes = new List<DBox>();

	private MinecraftIntegrationManager manager;

	private MinecraftBlockWorld world;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private MinecraftCombat combat;

	private MinecraftRedstoneWorld redstone;

	private GameObject root;

	private Cart rider;

	private bool active;

	private bool subscribed;

	private int ticks;

	public IReadOnlyList<Cart> Carts => carts;

	public bool IsRiding
	{
		get
		{
			if (active)
			{
				return rider != null;
			}
			return false;
		}
	}

	public Cart RiddenCart => rider;

	public static bool IsRail(string id)
	{
		switch (id)
		{
		default:
			return id == "minecraft:activator_rail";
		case "minecraft:rail":
		case "minecraft:powered_rail":
		case "minecraft:detector_rail":
			return true;
		}
	}

	public static string Shape(MinecraftPlacedBlock block)
	{
		if (!(block != null) || !block.state.TryGetValue("shape", out var value))
		{
			return "north_south";
		}
		return value;
	}

	private static bool Powered(MinecraftPlacedBlock block)
	{
		if (block != null && block.state.TryGetValue("powered", out var value))
		{
			return value == "true";
		}
		return false;
	}

	private void Awake()
	{
		Resolve();
	}

	private void Resolve()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		world = GetComponent<MinecraftBlockWorld>();
		motor = GetComponent<MinecraftPlayerController>();
		inventory = GetComponent<MinecraftInventory>();
		combat = GetComponent<MinecraftCombat>();
		redstone = GetComponent<MinecraftRedstoneWorld>();
		if (world != null && !subscribed)
		{
			world.Changed += NotifyChanged;
			subscribed = true;
		}
	}

	public void EnterMode()
	{
		Resolve();
		active = true;
		if (root == null)
		{
			root = new GameObject("Minecraft minecarts");
		}
		root.SetActive(value: true);
		activeRails.Clear();
		railIndexChanged = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			if (IsRail(placedBlock.blockId))
			{
				NotifyChanged(placedBlock.cell);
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

	private void OnDestroy()
	{
		if (world != null && subscribed)
		{
			world.Changed -= NotifyChanged;
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}

	public void NotifyChanged(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock != null && IsRail(minecraftPlacedBlock.blockId) && minecraftPlacedBlock.blockId != "minecraft:rail")
		{
			if (!activeRails.TryGetValue(cell, out var value) || value != minecraftPlacedBlock)
			{
				activeRails[cell] = minecraftPlacedBlock;
				railIndexChanged = true;
			}
		}
		else if (activeRails.Remove(cell))
		{
			railIndexChanged = true;
			detectorChecks.Remove(cell);
		}
		for (int i = -1; i <= 1; i++)
		{
			Vector3Int[] array = new Vector3Int[5]
			{
				Vector3Int.zero,
				N,
				S,
				W,
				E
			};
			foreach (Vector3Int vector3Int in array)
			{
				dirty.Add(cell + vector3Int + U * i);
			}
		}
	}

	public void NotifyChanged()
	{
		activeRails.Clear();
		railIndexChanged = true;
		foreach (MinecraftPlacedBlock placedBlock in world.PlacedBlocks)
		{
			if (IsRail(placedBlock.blockId))
			{
				NotifyChanged(placedBlock.cell);
			}
		}
	}

	public MinecraftRailState GetRail(Vector3Int position)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(position);
		if (!(minecraftPlacedBlock != null) || !IsRail(minecraftPlacedBlock.blockId))
		{
			return null;
		}
		return new MinecraftRailState(this, position, minecraftPlacedBlock.blockId != "minecraft:rail", Shape(minecraftPlacedBlock));
	}

	public void SetShape(Vector3Int position, string shape)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(position);
		if (!(minecraftPlacedBlock == null) && IsRail(minecraftPlacedBlock.blockId) && !(Shape(minecraftPlacedBlock) == shape))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(minecraftPlacedBlock.state);
			dictionary["shape"] = shape;
			world.UpdateBlockState(position, dictionary);
		}
	}

	private void SetPowered(MinecraftPlacedBlock block, bool powered)
	{
		if (Powered(block) != powered)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(block.state);
			dictionary["powered"] = (powered ? "true" : "false");
			world.UpdateBlockState(block.cell, dictionary);
		}
	}

	public void Tick()
	{
		if (!active || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		ticks++;
		Vector3Int[] array = (from p in dirty
			orderby p.y, p.x, p.z
			select p).ToArray();
		dirty.Clear();
		Vector3Int[] array2 = array;
		foreach (Vector3Int vector3Int in array2)
		{
			MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int);
			if (!(minecraftPlacedBlock == null) && IsRail(minecraftPlacedBlock.blockId))
			{
				MinecraftPistons component = GetComponent<MinecraftPistons>();
				if ((object)component != null && component.IsMoving(minecraftPlacedBlock))
				{
					dirty.Add(vector3Int);
				}
				else if (!Supported(minecraftPlacedBlock))
				{
					DropRail(minecraftPlacedBlock);
				}
				else
				{
					GetRail(vector3Int).Place(redstone != null && redstone.GetSignal(vector3Int) > 0, first: true, Shape(minecraftPlacedBlock));
				}
			}
		}
		if (railIndexChanged)
		{
			railSnapshot = activeRails.Values.ToArray();
			railIndexChanged = false;
		}
		MinecraftPlacedBlock[] array3 = railSnapshot;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock2 in array3)
		{
			if (minecraftPlacedBlock2 != null && world.BlockAt(minecraftPlacedBlock2.cell) == minecraftPlacedBlock2 && (minecraftPlacedBlock2.blockId == "minecraft:powered_rail" || minecraftPlacedBlock2.blockId == "minecraft:activator_rail"))
			{
				SetPowered(minecraftPlacedBlock2, (redstone != null && redstone.GetSignal(minecraftPlacedBlock2.cell) > 0) || FindPower(minecraftPlacedBlock2, forward: true, 0) || FindPower(minecraftPlacedBlock2, forward: false, 0));
			}
		}
		for (int num = carts.Count - 1; num >= 0; num--)
		{
			TickCart(carts[num]);
		}
		PushEntities();
		array3 = railSnapshot;
		foreach (MinecraftPlacedBlock minecraftPlacedBlock3 in array3)
		{
			if (minecraftPlacedBlock3 == null || world.BlockAt(minecraftPlacedBlock3.cell) != minecraftPlacedBlock3 || minecraftPlacedBlock3.blockId != "minecraft:detector_rail")
			{
				continue;
			}
			bool flag = DetectorOccupied(minecraftPlacedBlock3.cell);
			int value;
			if (flag && !Powered(minecraftPlacedBlock3))
			{
				SetPowered(minecraftPlacedBlock3, powered: true);
				detectorChecks[minecraftPlacedBlock3.cell] = ticks + 20;
			}
			else if (Powered(minecraftPlacedBlock3) && (!detectorChecks.TryGetValue(minecraftPlacedBlock3.cell, out value) || value <= ticks))
			{
				SetPowered(minecraftPlacedBlock3, flag);
				if (flag)
				{
					detectorChecks[minecraftPlacedBlock3.cell] = ticks + 20;
				}
				else
				{
					detectorChecks.Remove(minecraftPlacedBlock3.cell);
				}
			}
		}
		UpdateRiderPosition();
	}

	private bool Supported(MinecraftPlacedBlock rail)
	{
		if (!SupportBelow(rail.cell))
		{
			return false;
		}
		return Shape(rail) switch
		{
			"ascending_east" => SupportBelow(rail.cell + E + U), 
			"ascending_west" => SupportBelow(rail.cell + W + U), 
			"ascending_north" => SupportBelow(rail.cell + N + U), 
			"ascending_south" => SupportBelow(rail.cell + S + U), 
			_ => true, 
		};
	}

	private bool SupportBelow(Vector3Int cell)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell - U);
		if (minecraftPlacedBlock != null)
		{
			foreach (Bounds collisionBox in MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
			{
				if (collisionBox.max.y >= 0.999f && collisionBox.min.x <= 0.125f && collisionBox.max.x >= 0.875f && collisionBox.min.z <= 0.125f && collisionBox.max.z >= 0.875f)
				{
					return true;
				}
			}
			return false;
		}
		DBox region = new DBox(new DVec((double)cell.x + 0.125, (double)cell.y - 0.002, (double)cell.z + 0.125), new DVec((double)cell.x + 0.875, (double)cell.y + 0.002, (double)cell.z + 0.875));
		shapes.Clear();
		motor.World.GetShapes(region, shapes);
		return shapes.Any((DBox b) => b.max.y <= (double)cell.y + 0.003 && b.Intersects(region));
	}

	private void DropRail(MinecraftPlacedBlock block)
	{
		string blockId = block.blockId;
		Vector3 worldPosition = block.transform.position + Vector3.one * 2.5f / 2f;
		world.RemoveForPriming(block);
		if (MinecraftCommandRules.GetBool("block_drops"))
		{
			MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack(blockId), worldPosition);
		}
	}

	private bool FindPower(MinecraftPlacedBlock rail, bool forward, int depth)
	{
		if (depth >= 8)
		{
			return false;
		}
		Vector3Int cell = rail.cell;
		string text = Shape(rail);
		bool flag = true;
		switch (text)
		{
		case "north_south":
			cell += (forward ? S : N);
			break;
		case "east_west":
			cell += (forward ? W : E);
			break;
		case "ascending_east":
			cell += (forward ? W : (E + U));
			if (!forward)
			{
				flag = false;
			}
			text = "east_west";
			break;
		case "ascending_west":
			cell += (forward ? (W + U) : E);
			if (forward)
			{
				flag = false;
			}
			text = "east_west";
			break;
		case "ascending_north":
			cell += (forward ? S : (N + U));
			if (!forward)
			{
				flag = false;
			}
			text = "north_south";
			break;
		case "ascending_south":
			cell += (forward ? (S + U) : N);
			if (forward)
			{
				flag = false;
			}
			text = "north_south";
			break;
		}
		if (!SameRailPower(rail.blockId, cell, forward, depth, text))
		{
			if (flag)
			{
				return SameRailPower(rail.blockId, cell - U, forward, depth, text);
			}
			return false;
		}
		return true;
	}

	private bool SameRailPower(string id, Vector3Int cell, bool forward, int depth, string axis)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell);
		if (minecraftPlacedBlock == null || minecraftPlacedBlock.blockId != id || !Powered(minecraftPlacedBlock))
		{
			return false;
		}
		string text = Shape(minecraftPlacedBlock);
		if (axis == "east_west")
		{
			switch (text)
			{
			case "north_south":
			case "ascending_north":
			case "ascending_south":
				goto IL_009f;
			}
		}
		if (axis == "north_south")
		{
			switch (text)
			{
			case "east_west":
			case "ascending_east":
			case "ascending_west":
				break;
			default:
				goto IL_00a1;
			}
			goto IL_009f;
		}
		goto IL_00a1;
		IL_009f:
		return false;
		IL_00a1:
		if (!(redstone != null) || redstone.GetSignal(cell) <= 0)
		{
			return FindPower(minecraftPlacedBlock, forward, depth + 1);
		}
		return true;
	}

	private bool DetectorOccupied(Vector3Int cell)
	{
		DBox box = new DBox(new DVec((double)cell.x + 0.2, cell.y, (double)cell.z + 0.2), new DVec((double)cell.x + 0.8, (double)cell.y + 0.8, (double)cell.z + 0.8));
		return carts.Any((Cart c) => CartBounds(c.position).Intersects(box));
	}

	public Cart SpawnCart(Vector3 worldPosition)
	{
		if (!active)
		{
			throw new MinecraftCommandException("Minecarts are available only in Minecraft mode");
		}
		Cart cart = new Cart
		{
			position = motor.ToBlocks(worldPosition),
			previousPosition = motor.ToBlocks(worldPosition)
		};
		GameObject gameObject = new GameObject("Minecraft minecart");
		gameObject.transform.SetParent(root.transform, worldPositionStays: false);
		cart.gameObject = gameObject;
		cart.model = MinecraftEntityModels.Create(gameObject.transform, "minecart", motor.unitsPerBlock).transform;
		Transform transform = new GameObject("Cart collision box").transform;
		transform.SetParent(gameObject.transform, worldPositionStays: false);
		cart.body = transform;
		BoxCollider boxCollider = transform.gameObject.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.size = new Vector3(0.98f, 0.7f, 0.98f) * motor.unitsPerBlock;
		boxCollider.center = Vector3.up * 0.35f * motor.unitsPerBlock;
		MinecraftMinecart minecraftMinecart = gameObject.AddComponent<MinecraftMinecart>();
		minecraftMinecart.Owner = this;
		minecraftMinecart.Data = cart;
		carts.Add(cart);
		ApplyTransform(cart);
		MinecraftCommandEntity.Register(gameObject, "minecraft:minecart", "Minecart", 0.7f, () => motor.ToWorld(cart.position), delegate(Vector3 p)
		{
			TeleportCart(cart, p);
		}, delegate
		{
			RemoveCart(cart, drop: false);
		}, (float amount, string type, Vector3? source, bool creative) => DamageCart(cart, amount, creative));
		return cart;
	}

	public void RemoveCart(Cart cart, bool drop)
	{
		if (cart != null && carts.Contains(cart))
		{
			if (rider == cart)
			{
				Dismount();
			}
			carts.Remove(cart);
			cart.gameObject.SetActive(value: false);
			if (drop && MinecraftCommandRules.GetBool("entity_drops"))
			{
				MinecraftDroppedItem.SpawnAt(inventory, new MinecraftItemStack("minecraft:minecart"), motor.ToWorld(cart.position));
			}
			UnityEngine.Object.Destroy(cart.gameObject);
		}
	}

	public void TeleportCart(Cart cart, Vector3 position)
	{
		cart.position = (cart.previousPosition = motor.ToBlocks(position));
		cart.velocity.y = 0.0;
		cart.grounded = true;
		ApplyTransform(cart);
	}

	public bool DamageCart(Cart cart, float amount, bool creative = false)
	{
		if (cart == null || !carts.Contains(cart) || amount <= 0f)
		{
			return false;
		}
		cart.damage += amount * 10f;
		cart.hurtTicks = 10;
		if (creative || cart.damage > 40f)
		{
			RemoveCart(cart, !creative);
		}
		return true;
	}

	public void ClearCarts()
	{
		Cart[] array = carts.ToArray();
		foreach (Cart cart in array)
		{
			RemoveCart(cart, drop: false);
		}
		detectorChecks.Clear();
	}

	private void ApplyTransform(Cart cart)
	{
		cart.gameObject.transform.position = motor.ToWorld(cart.position);
		RenderCart(cart, cart.position);
	}

	private void RenderCart(Cart cart, DVec renderPosition)
	{
		DVec dVec = renderPosition;
		float angle = cart.yaw + 90f;
		cart.pitch = 0f;
		DVec? dVec2 = TrackPosition(renderPosition);
		if (dVec2.HasValue)
		{
			DVec dVec3 = TrackOffset(renderPosition, 0.30000001192092896) ?? dVec2.Value;
			DVec dVec4 = TrackOffset(renderPosition, -0.30000001192092896) ?? dVec2.Value;
			DVec dVec5 = dVec4 - dVec3;
			double num = Math.Sqrt(dVec5.x * dVec5.x + dVec5.y * dVec5.y + dVec5.z * dVec5.z);
			if (num > 0.0)
			{
				angle = 0f - (float)(Math.Atan2(dVec5.z, dVec5.x) * 57.295780181884766);
				cart.pitch = (float)(Math.Atan(dVec5.y / num) * 73.0);
			}
			dVec = new DVec(dVec2.Value.x, (dVec3.y + dVec4.y) / 2.0, dVec2.Value.z);
		}
		cart.model.localPosition = motor.ToWorld(dVec - cart.position);
		float angle2 = ((cart.hurtTicks > 0) ? (Mathf.Sin(cart.hurtTicks) * (float)cart.hurtTicks * cart.damage / 10f) : 0f);
		cart.model.localRotation = Quaternion.AngleAxis(angle, Vector3.up) * Quaternion.AngleAxis(cart.pitch, Vector3.forward) * Quaternion.AngleAxis(angle2, Vector3.right);
	}

	private static DBox CartBounds(DVec feet)
	{
		double num = 0.49000000953674316;
		return new DBox(feet + new DVec(0.0 - num, 0.0, 0.0 - num), feet + new DVec(num, 0.699999988079071, num));
	}

	private MinecraftPlacedBlock RailAt(DVec position)
	{
		Vector3Int vector3Int = new Vector3Int((int)Math.Floor(position.x), (int)Math.Floor(position.y), (int)Math.Floor(position.z));
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(vector3Int - U);
		if (minecraftPlacedBlock != null && IsRail(minecraftPlacedBlock.blockId))
		{
			return minecraftPlacedBlock;
		}
		MinecraftPlacedBlock minecraftPlacedBlock2 = world.BlockAt(vector3Int);
		if (!(minecraftPlacedBlock2 != null) || !IsRail(minecraftPlacedBlock2.blockId))
		{
			return null;
		}
		return minecraftPlacedBlock2;
	}

	private bool InWater(Cart cart)
	{
		Vector3 position = motor.ToWorld(cart.position + new DVec(0.0, 0.2, 0.0));
		return MinecraftEnvironmentVolume.Active.Any((MinecraftEnvironmentVolume v) => v != null && v.kind == MinecraftEnvironmentVolume.Kind.Water && v.Volume.bounds.Contains(position));
	}

	private void TickCart(Cart cart)
	{
		if (cart.hurtTicks > 0)
		{
			cart.hurtTicks--;
		}
		if (cart.damage > 0f)
		{
			cart.damage -= 1f;
		}
		bool flag = InWater(cart);
		cart.velocity.y -= (flag ? 0.005 : 0.04);
		DVec dVec = (cart.previousPosition = cart.position);
		MinecraftPlacedBlock minecraftPlacedBlock = RailAt(cart.position);
		if (minecraftPlacedBlock != null)
		{
			AlongTrack(cart, minecraftPlacedBlock, flag);
			if (minecraftPlacedBlock.blockId == "minecraft:activator_rail" && Powered(minecraftPlacedBlock))
			{
				if (rider == cart)
				{
					Dismount();
				}
				if (cart.hurtTicks == 0)
				{
					cart.hurtTicks = 10;
					cart.damage = 50f;
				}
			}
		}
		else
		{
			double num = (flag ? 0.2 : 0.4);
			cart.velocity.x = Clamp(cart.velocity.x, 0.0 - num, num);
			cart.velocity.z = Clamp(cart.velocity.z, 0.0 - num, num);
			if (cart.grounded)
			{
				cart.velocity *= 0.5;
			}
			MoveCart(cart, cart.velocity);
			if (!cart.grounded)
			{
				cart.velocity *= 0.949999988079071;
			}
		}
		DVec dVec2 = cart.position - dVec;
		if (dVec2.HorizontalSquared > 0.001)
		{
			cart.yaw = (float)(Math.Atan2(dVec2.x, dVec2.z) * 57.295780181884766);
		}
		if (cart.position.y < -128.0)
		{
			RemoveCart(cart, drop: false);
		}
		else
		{
			ApplyTransform(cart);
		}
	}

	private void AlongTrack(Cart cart, MinecraftPlacedBlock rail, bool water)
	{
		Vector3Int cell = rail.cell;
		string text = Shape(rail);
		DVec? dVec = TrackPosition(cart.position);
		double num = cell.y;
		bool flag = rail.blockId == "minecraft:powered_rail" && Powered(rail);
		bool flag2 = rail.blockId == "minecraft:powered_rail" && !flag;
		double num2 = 1.0 / 128.0 * (water ? 0.2 : 1.0);
		switch (text)
		{
		case "ascending_east":
			cart.velocity.x -= num2;
			num += 1.0;
			break;
		case "ascending_west":
			cart.velocity.x += num2;
			num += 1.0;
			break;
		case "ascending_north":
			cart.velocity.z += num2;
			num += 1.0;
			break;
		case "ascending_south":
			cart.velocity.z -= num2;
			num += 1.0;
			break;
		}
		MinecraftRailState.Exits(text, out var a, out var b);
		double num3 = b.x - a.x;
		double num4 = b.z - a.z;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (cart.velocity.x * num3 + cart.velocity.z * num4 < 0.0)
		{
			num3 = 0.0 - num3;
			num4 = 0.0 - num4;
		}
		double num6 = Math.Min(2.0, Math.Sqrt(cart.velocity.HorizontalSquared));
		cart.velocity.x = num6 * num3 / num5;
		cart.velocity.z = num6 * num4 / num5;
		if (rider == cart && !manager.InputBlocked)
		{
			Vector3 vector = new Vector3((MinecraftOptions.GetKey("right") ? 1 : 0) - (MinecraftOptions.GetKey("left") ? 1 : 0), 0f, (MinecraftOptions.GetKey("forward") ? 1 : 0) - (MinecraftOptions.GetKey("back") ? 1 : 0));
			Vector3 vector2 = base.transform.rotation * Vector3.ClampMagnitude(vector, 1f);
			if (vector2.sqrMagnitude > 0f && cart.velocity.HorizontalSquared < 0.01)
			{
				cart.velocity.x += (double)vector2.x * 0.001;
				cart.velocity.z += (double)vector2.z * 0.001;
				flag2 = false;
			}
		}
		if (flag2)
		{
			if (cart.velocity.HorizontalSquared < 0.0009)
			{
				cart.velocity = default(DVec);
			}
			else
			{
				cart.velocity = cart.velocity.Multiply(0.5, 0.0, 0.5);
			}
		}
		double num7 = (double)cell.x + 0.5 + (double)a.x * 0.5;
		double num8 = (double)cell.z + 0.5 + (double)a.z * 0.5;
		double num9 = (double)cell.x + 0.5 + (double)b.x * 0.5;
		double num10 = (double)cell.z + 0.5 + (double)b.z * 0.5;
		num3 = num9 - num7;
		num4 = num10 - num8;
		double num11 = ((num3 == 0.0) ? (cart.position.z - (double)cell.z) : ((num4 == 0.0) ? (cart.position.x - (double)cell.x) : (((cart.position.x - num7) * num3 + (cart.position.z - num8) * num4) * 2.0)));
		cart.position = new DVec(num7 + num3 * num11, num, num8 + num4 * num11);
		double num12 = ((rider == cart) ? 0.75 : 1.0);
		double num13 = (water ? 0.2 : 0.4);
		MoveCart(cart, new DVec(Clamp(num12 * cart.velocity.x, 0.0 - num13, num13), 0.0, Clamp(num12 * cart.velocity.z, 0.0 - num13, num13)));
		int num14 = (int)Math.Floor(cart.position.x);
		int num15 = (int)Math.Floor(cart.position.z);
		if (a.y != 0 && num14 - cell.x == a.x && num15 - cell.z == a.z)
		{
			cart.position.y += a.y;
		}
		else if (b.y != 0 && num14 - cell.x == b.x && num15 - cell.z == b.z)
		{
			cart.position.y += b.y;
		}
		cart.velocity = cart.velocity.Multiply((rider == cart) ? 0.997 : 0.96, 0.0, (rider == cart) ? 0.997 : 0.96);
		if (water)
		{
			cart.velocity *= 0.949999988079071;
		}
		DVec? dVec2 = TrackPosition(cart.position);
		if (dVec2.HasValue && dVec.HasValue)
		{
			double num16 = (dVec.Value.y - dVec2.Value.y) * 0.05;
			double num17 = Math.Sqrt(cart.velocity.HorizontalSquared);
			if (num17 > 0.0)
			{
				cart.velocity = cart.velocity.Multiply((num17 + num16) / num17, 1.0, (num17 + num16) / num17);
			}
			cart.position.y = dVec2.Value.y;
		}
		if (num14 != cell.x || num15 != cell.z)
		{
			num6 = Math.Sqrt(cart.velocity.HorizontalSquared);
			cart.velocity.x = num6 * (double)(num14 - cell.x);
			cart.velocity.z = num6 * (double)(num15 - cell.z);
		}
		if (!flag)
		{
			return;
		}
		num6 = Math.Sqrt(cart.velocity.HorizontalSquared);
		if (num6 > 0.01)
		{
			cart.velocity.x += cart.velocity.x / num6 * 0.06;
			cart.velocity.z += cart.velocity.z / num6 * 0.06;
		}
		else if (text == "east_west")
		{
			if (Conductor(cell + W))
			{
				cart.velocity.x = 0.02;
			}
			else if (Conductor(cell + E))
			{
				cart.velocity.x = -0.02;
			}
		}
		else if (text == "north_south")
		{
			if (Conductor(cell + N))
			{
				cart.velocity.z = 0.02;
			}
			else if (Conductor(cell + S))
			{
				cart.velocity.z = -0.02;
			}
		}
	}

	private bool Conductor(Vector3Int cell)
	{
		return MinecraftRedstoneWorld.Conductor(world.BlockAt(cell));
	}

	public DVec? TrackPosition(DVec position)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = RailAt(position);
		if (minecraftPlacedBlock == null)
		{
			return null;
		}
		Vector3Int cell = minecraftPlacedBlock.cell;
		MinecraftRailState.Exits(Shape(minecraftPlacedBlock), out var a, out var b);
		double num = (double)cell.x + 0.5 + (double)a.x * 0.5;
		double num2 = (double)cell.y + 0.0625 + (double)a.y * 0.5;
		double num3 = (double)cell.z + 0.5 + (double)a.z * 0.5;
		double num4 = (double)cell.x + 0.5 + (double)b.x * 0.5;
		double num5 = (double)cell.y + 0.0625 + (double)b.y * 0.5;
		double num6 = (double)cell.z + 0.5 + (double)b.z * 0.5;
		double num7 = num4 - num;
		double num8 = (num5 - num2) * 2.0;
		double num9 = num6 - num3;
		double num10 = ((num7 == 0.0) ? (position.z - (double)cell.z) : ((num9 == 0.0) ? (position.x - (double)cell.x) : (((position.x - num) * num7 + (position.z - num3) * num9) * 2.0)));
		return new DVec(num + num7 * num10, num2 + num8 * num10 + ((num8 < 0.0) ? 1.0 : ((num8 > 0.0) ? 0.5 : 0.0)), num3 + num9 * num10);
	}

	public DVec? TrackOffset(DVec position, double offset)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = RailAt(position);
		if (minecraftPlacedBlock == null)
		{
			return null;
		}
		Vector3Int cell = minecraftPlacedBlock.cell;
		string text = Shape(minecraftPlacedBlock);
		MinecraftRailState.Exits(text, out var a, out var b);
		double num = b.x - a.x;
		double num2 = b.z - a.z;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		position.x += num / num3 * offset;
		position.z += num2 / num3 * offset;
		position.y = cell.y + (text.StartsWith("ascending_") ? 1 : 0);
		int num4 = (int)Math.Floor(position.x) - cell.x;
		int num5 = (int)Math.Floor(position.z) - cell.z;
		if (a.y != 0 && num4 == a.x && num5 == a.z)
		{
			position.y += a.y;
		}
		else if (b.y != 0 && num4 == b.x && num5 == b.z)
		{
			position.y += b.y;
		}
		return TrackPosition(position);
	}

	private void MoveCart(Cart cart, DVec delta)
	{
		DBox box = CartBounds(cart.position);
		shapes.Clear();
		motor.World.GetShapes(box.Expand(delta), shapes);
		DVec dVec = MinecraftPhysics.Resolve(box, delta, shapes);
		cart.position += dVec;
		cart.grounded = delta.y < 0.0 && dVec.y != delta.y;
		if (dVec.x != delta.x)
		{
			cart.velocity.x = 0.0;
		}
		if (dVec.z != delta.z)
		{
			cart.velocity.z = 0.0;
		}
		if (dVec.y != delta.y)
		{
			cart.velocity.y = 0.0;
		}
	}

	private void PushEntities()
	{
		for (int i = 0; i < carts.Count; i++)
		{
			Cart cart = carts[i];
			DBox dBox = CartBounds(cart.position);
			dBox.min.x -= 0.20000000298023224;
			dBox.min.z -= 0.20000000298023224;
			dBox.max.x += 0.20000000298023224;
			dBox.max.z += 0.20000000298023224;
			if (rider != cart && !manager.isSpectator && motor.Simulation != null && dBox.Intersects(motor.Simulation.Bounds))
			{
				DVec dVec = PushForce(cart.position, motor.Simulation.position);
				cart.velocity -= dVec;
				motor.Simulation.velocity += dVec * 0.25;
			}
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (!(item == null) && item.IsAvailable)
				{
					Bounds bodyBounds = item.BodyBounds;
					if (dBox.Intersects(new DBox(motor.ToBlocks(bodyBounds.min), motor.ToBlocks(bodyBounds.max))))
					{
						DVec dVec2 = PushForce(cart.position, motor.ToBlocks(item.FeetPosition));
						cart.velocity -= dVec2;
						item.Push(dVec2 * 0.25);
					}
				}
			}
			for (int j = i + 1; j < carts.Count; j++)
			{
				Cart cart2 = carts[j];
				if (!dBox.Intersects(CartBounds(cart2.position)))
				{
					continue;
				}
				DVec dVec3 = PushForce(cart.position, cart2.position);
				DVec dVec4 = cart2.position - cart.position;
				double num = Math.Sqrt(dVec4.HorizontalSquared);
				if (!(num < 0.0001))
				{
					Vector3 vector = Quaternion.Euler(0f, cart.yaw, 0f) * Vector3.forward;
					if (!(Math.Abs((dVec4.x * (double)vector.x + dVec4.z * (double)vector.z) / num) < 0.800000011920929))
					{
						DVec dVec5 = (cart.velocity + cart2.velocity) * 0.5;
						cart.velocity = cart.velocity.Multiply(0.2, 1.0, 0.2) + new DVec(dVec5.x - dVec3.x, 0.0, dVec5.z - dVec3.z);
						cart2.velocity = cart2.velocity.Multiply(0.2, 1.0, 0.2) + new DVec(dVec5.x + dVec3.x, 0.0, dVec5.z + dVec3.z);
					}
				}
			}
		}
	}

	private static DVec PushForce(DVec cart, DVec other)
	{
		DVec dVec = other - cart;
		double num = Math.Sqrt(dVec.HorizontalSquared);
		if (num < 0.01)
		{
			return default(DVec);
		}
		double num2 = Math.Min(1.0, 1.0 / num) * 0.10000000149011612 * 0.5 / num;
		return new DVec(dVec.x * num2, 0.0, dVec.z * num2);
	}

	public bool Mount(Cart cart)
	{
		if (!active || manager.isSpectator || rider != null || !carts.Contains(cart))
		{
			return false;
		}
		GetComponent<MinecraftCushions>()?.Dismount();
		GetComponent<MinecraftBoats>()?.Dismount();
		GetComponent<MinecraftEntityWorld>()?.DismountHappyGhast();
		GetComponent<MinecraftEntityWorld>()?.DismountLlama();
		GetComponent<MinecraftEntityWorld>()?.DismountAnimal();
		rider = cart;
		UpdateRiderPosition();
		return true;
	}

	public void Dismount()
	{
		if (rider == null)
		{
			return;
		}
		DVec position = rider.position;
		rider = null;
		Vector3Int[] array = new Vector3Int[8]
		{
			E,
			W,
			S,
			N,
			E + S,
			W + S,
			E + N,
			W + N
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector3Int vector3Int = array[i];
			DVec dVec = position + new DVec((double)vector3Int.x * 0.9, 1.0, (double)vector3Int.z * 0.9);
			DBox box = MinecraftPhysics.BoxAt(dVec, 1.8);
			DVec dVec2 = new DVec(0.0, -3.0, 0.0);
			shapes.Clear();
			motor.World.GetShapes(box.Expand(dVec2), shapes);
			DVec dVec3 = MinecraftPhysics.Resolve(box, dVec2, shapes);
			DBox destination = box.Move(dVec3);
			if (dVec3.y > -3.0 && !shapes.Any((DBox s) => s.Intersects(destination.Deflate(1E-06))))
			{
				motor.SetRidingPosition(motor.ToWorld(dVec + dVec3));
				return;
			}
		}
		motor.SetRidingPosition(motor.ToWorld(position + new DVec(0.0, 0.7, 0.0)));
	}

	public void UpdateRiderPosition()
	{
		if (IsRiding && manager.isMinecraftMode)
		{
			if (manager.isSpectator || manager.GetComponent<MinecraftPlayerStats>().IsDead)
			{
				Dismount();
			}
			else
			{
				motor.SetRidingPosition(motor.ToWorld(rider.position + new DVec(0.0, -0.4125, 0.0)));
			}
		}
	}

	private void Update()
	{
		if (IsRiding && !manager.InputBlocked && MinecraftOptions.GetKeyDown("sneak"))
		{
			Dismount();
		}
	}

	private void LateUpdate()
	{
		if (!active || manager.WorldPaused)
		{
			return;
		}
		float renderAlpha = motor.RenderAlpha;
		foreach (Cart cart in carts)
		{
			RenderCart(cart, cart.previousPosition + (cart.position - cart.previousPosition) * renderAlpha);
		}
	}

	private Cart RayCart(Ray ray, float range)
	{
		float num = range * motor.unitsPerBlock;
		RaycastHit[] array = Physics.RaycastAll(ray, num, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (!motor.IsSelf(raycastHit.collider))
			{
				num = Mathf.Min(num, raycastHit.distance);
			}
		}
		Cart result = null;
		foreach (Cart cart in carts)
		{
			DBox dBox = CartBounds(cart.position);
			if (new Bounds((motor.ToWorld(dBox.min) + motor.ToWorld(dBox.max)) / 2f, motor.ToWorld(dBox.max - dBox.min)).IntersectRay(ray, out var distance) && distance <= num)
			{
				num = distance;
				result = cart;
			}
		}
		return result;
	}

	public bool TryUse(int slot)
	{
		if (!active || manager.InputBlocked || manager.isSpectator)
		{
			return false;
		}
		Ray ray = manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay();
		Cart cart = RayCart(ray, combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		if (cart != null && !MinecraftOptions.GetKey("sneak"))
		{
			return Mount(cart);
		}
		if (slot < 0 || slot >= inventory.slots.Length || inventory.slots[slot].id != "minecraft:minecart")
		{
			return false;
		}
		float maxDistance = world.EffectiveInteractionRange * motor.unitsPerBlock;
		foreach (RaycastHit item in from h in Physics.RaycastAll(ray, maxDistance, -1, QueryTriggerInteraction.Collide)
			orderby h.distance
			select h)
		{
			if (motor.IsSelf(item.collider) || item.collider.GetComponentInParent<MinecraftMinecart>() != null)
			{
				continue;
			}
			MinecraftPlacedBlock componentInParent = item.collider.GetComponentInParent<MinecraftPlacedBlock>();
			if (componentInParent != null && IsRail(componentInParent.blockId))
			{
				Vector3 worldPosition = MinecraftBlockWorld.CellOrigin(componentInParent.cell) + new Vector3(0.5f, 0.0625f + (Shape(componentInParent).StartsWith("ascending_") ? 0.5f : 0f), 0.5f) * motor.unitsPerBlock;
				SpawnCart(worldPosition);
				if (!manager.isCreative)
				{
					inventory.Remove(slot, 1);
				}
				motor.TriggerSwing();
				return true;
			}
			if (!item.collider.isTrigger)
			{
				return false;
			}
		}
		return false;
	}

	public bool TryAttack()
	{
		if (!active || manager.InputBlocked || manager.isSpectator)
		{
			return false;
		}
		Cart cart = RayCart(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		if (cart == null)
		{
			return false;
		}
		float attackStrength = combat.AttackStrength;
		DamageCart(cart, combat.AttackDamage * (0.2f + 0.8f * attackStrength * attackStrength), manager.isCreative);
		motor.TriggerSwing();
		return true;
	}

	public bool HasAttackTarget()
	{
		if (active && manager != null && !manager.InputBlocked && !manager.isSpectator)
		{
			return RayCart(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0)) != null;
		}
		return false;
	}

	private static double Clamp(double value, double min, double max)
	{
		return Math.Max(min, Math.Min(max, value));
	}
}
