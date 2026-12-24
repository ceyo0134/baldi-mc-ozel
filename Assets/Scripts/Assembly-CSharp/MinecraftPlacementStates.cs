using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftPlacementStates
{
	private static readonly HashSet<string> OppositeHorizontal = new HashSet<string>(new string[24]
	{
		"BeehiveBlock", "FurnaceBlock", "BlastFurnaceBlock", "SmokerBlock", "CarvedPumpkinBlock", "ChiseledBookShelfBlock", "CopperGolemStatueBlock", "DriedGhastBlock", "EndPortalFrameBlock", "EnderChestBlock",
		"GlazedTerracottaBlock", "LecternBlock", "LoomBlock", "ComparatorBlock", "RepeaterBlock", "ShelfBlock", "SmallDripleafBlock", "StonecutterBlock", "VaultBlock", "FlowerBedBlock",
		"LeafLitterBlock", "ChestBlock", "TrappedChestBlock", "CopperChestBlock"
	});

	private static readonly HashSet<string> WallAttached = new HashSet<string>(new string[14]
	{
		"LadderBlock", "BaseCoralWallFanBlock", "CoralWallFanBlock", "TripWireHookBlock", "WallBannerBlock", "WallSignBlock", "WallSkullBlock", "PiglinWallSkullBlock", "PlayerWallHeadBlock", "WitherWallSkullBlock",
		"WallTorchBlock", "RedstoneWallTorchBlock", "ShelfMushroomBlock", "CocoaBlock"
	});

	public static string Opposite(string direction)
	{
		if (!(direction == "up"))
		{
			if (!(direction == "down"))
			{
				return MinecraftPairedBlocks.Opposite(direction);
			}
			return "up";
		}
		return "down";
	}

	public static Vector3Int Direction(string direction)
	{
		if (!(direction == "up"))
		{
			if (!(direction == "down"))
			{
				return MinecraftPairedBlocks.Direction(direction);
			}
			return Vector3Int.down;
		}
		return Vector3Int.up;
	}

	public static string Axis(string direction)
	{
		switch (direction)
		{
		default:
			return "z";
		case "east":
		case "west":
			return "x";
		case "up":
		case "down":
			return "y";
		}
	}

	public static string Clockwise(string direction)
	{
		return direction switch
		{
			"south" => "west", 
			"east" => "south", 
			"north" => "east", 
			_ => "north", 
		};
	}

	public static string Face(Vector3 direction)
	{
		float num = Mathf.Abs(direction.x);
		float num2 = Mathf.Abs(direction.y);
		float num3 = Mathf.Abs(direction.z);
		if (!(num2 > num) || !(num2 > num3))
		{
			if (!(num > num3))
			{
				if (!(direction.z > 0f))
				{
					return "north";
				}
				return "south";
			}
			if (!(direction.x > 0f))
			{
				return "west";
			}
			return "east";
		}
		if (!(direction.y > 0f))
		{
			return "down";
		}
		return "up";
	}

	public static float JavaYaw(Vector3 forward)
	{
		return Mathf.Atan2(0f - forward.x, forward.z) * 57.29578f;
	}

	public static int RotationSegment(float degrees)
	{
		return Mathf.FloorToInt(degrees * 16f / 360f + 0.5f) & 0xF;
	}

	public static string ResolveBlockId(string id, Vector3 normal)
	{
		id = MinecraftItemRegistry.NormalizeId(id);
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(id);
		if (minecraftBlockDefinition == null || Mathf.Abs(normal.y) > 0.5f)
		{
			return id;
		}
		string text = id;
		switch (minecraftBlockDefinition.blockClass)
		{
		case "StandingSignBlock":
			text = id.Replace("_sign", "_wall_sign");
			break;
		case "CeilingHangingSignBlock":
			text = id.Replace("_hanging_sign", "_wall_hanging_sign");
			break;
		case "BannerBlock":
			text = id.Replace("_banner", "_wall_banner");
			break;
		case "TorchBlock":
		case "RedstoneTorchBlock":
			text = id.Replace("torch", "wall_torch");
			break;
		case "SkullBlock":
		case "PlayerHeadBlock":
		case "WitherSkullBlock":
			text = (id.EndsWith("_skull") ? id.Replace("_skull", "_wall_skull") : id.Replace("_head", "_wall_head"));
			break;
		case "BaseCoralFanBlock":
		case "CoralFanBlock":
			text = id.Replace("_fan", "_wall_fan");
			break;
		}
		if (MinecraftBlockCatalog.Get(text) == null)
		{
			return id;
		}
		return text;
	}

	public static string[] NearestLookingDirections(Vector3 look, string clickedFace = null)
	{
		string text = ((look.x > 0f) ? "east" : "west");
		string text2 = ((look.y > 0f) ? "up" : "down");
		string text3 = ((look.z > 0f) ? "south" : "north");
		float num = Mathf.Abs(look.x);
		float num2 = Mathf.Abs(look.y);
		float num3 = Mathf.Abs(look.z);
		string text4;
		string text5;
		string text6;
		if (num > num3)
		{
			if (num2 > num)
			{
				text4 = text2;
				text5 = text;
				text6 = text3;
			}
			else if (num3 > num2)
			{
				text4 = text;
				text5 = text3;
				text6 = text2;
			}
			else
			{
				text4 = text;
				text5 = text2;
				text6 = text3;
			}
		}
		else if (num2 > num3)
		{
			text4 = text2;
			text5 = text3;
			text6 = text;
		}
		else if (num > num2)
		{
			text4 = text3;
			text5 = text;
			text6 = text2;
		}
		else
		{
			text4 = text3;
			text5 = text2;
			text6 = text;
		}
		List<string> list = new List<string>
		{
			text4,
			text5,
			text6,
			Opposite(text6),
			Opposite(text5),
			Opposite(text4)
		};
		if (clickedFace != null)
		{
			string item = Opposite(clickedFace);
			list.Remove(item);
			list.Insert(0, item);
		}
		return list.ToArray();
	}

	private static string Value(MinecraftPlacedBlock block, string key, string fallback)
	{
		if (!(block != null) || !block.state.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	private static bool Support(MinecraftBlockWorld world, Vector3Int cell, string toward)
	{
		if (world == null)
		{
			return true;
		}
		Vector3Int vector3Int = Direction(toward);
		MinecraftPlacedBlock minecraftPlacedBlock = world.BlockAt(cell + vector3Int);
		if (minecraftPlacedBlock != null)
		{
			Vector3 vector = Vector3.one * 0.5f - (Vector3)vector3Int * 0.5f;
			foreach (Bounds collisionBox in MinecraftBlockCatalog.GetCollisionBoxes(minecraftPlacedBlock.blockId, minecraftPlacedBlock.state))
			{
				if (vector.x >= collisionBox.min.x - 0.001f && vector.x <= collisionBox.max.x + 0.001f && vector.y >= collisionBox.min.y - 0.001f && vector.y <= collisionBox.max.y + 0.001f && vector.z >= collisionBox.min.z - 0.001f && vector.z <= collisionBox.max.z + 0.001f)
				{
					return true;
				}
			}
			return false;
		}
		RaycastHit[] array = Physics.RaycastAll(MinecraftBlockWorld.CellOrigin(cell) + Vector3.one * 2.5f / 2f, vector3Int, 1.29f, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.collider != null && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null && raycastHit.collider.GetComponentInParent<PlayerScript>() == null && raycastHit.collider.GetComponentInParent<MinecraftBodyProxy>() == null)
			{
				return true;
			}
		}
		return false;
	}

	private static string FindSupport(MinecraftBlockWorld world, Vector3Int cell, string[] nearest, Func<string, bool> allowed)
	{
		foreach (string text in nearest)
		{
			if (allowed(text) && Support(world, cell, text))
			{
				return text;
			}
		}
		return null;
	}

	private static bool SpikeWithDirection(MinecraftPlacedBlock block, string direction)
	{
		if (block != null && MinecraftBlockCatalog.HasTag(block.blockId, "speleothems"))
		{
			return Value(block, "vertical_direction", Value(block, "tip_direction", "up")) == direction;
		}
		return false;
	}

	private static bool SpikeSupport(MinecraftBlockWorld world, Vector3Int cell, string id, string direction)
	{
		MinecraftPlacedBlock minecraftPlacedBlock = ((world != null) ? world.BlockAt(cell - Direction(direction)) : null);
		if (!(minecraftPlacedBlock != null) || !(minecraftPlacedBlock.blockId == id) || !SpikeWithDirection(minecraftPlacedBlock, direction))
		{
			return Support(world, cell, Opposite(direction));
		}
		return true;
	}

	public static string SpeleothemThickness(string id, string tipDirection, string frontId, string frontDirection, string frontThickness, string backId, string backDirection, bool merge)
	{
		bool flag = MinecraftBlockCatalog.HasTag(frontId ?? "minecraft:air", "speleothems");
		if (flag && frontDirection == Opposite(tipDirection) && frontId == id)
		{
			if (merge || !(frontThickness != "tip_merge"))
			{
				return "tip_merge";
			}
			return "tip";
		}
		if (!flag || frontDirection != tipDirection)
		{
			return "tip";
		}
		if (frontThickness == "tip" || frontThickness == "tip_merge")
		{
			return "frustum";
		}
		if (!MinecraftBlockCatalog.HasTag(backId ?? "minecraft:air", "speleothems") || !(backDirection == tipDirection))
		{
			return "base";
		}
		return "middle";
	}

	public static Dictionary<string, string> Resolve(string id, Vector3 playerForward, Vector3 lookDirection, Vector3 hitPoint, Vector3 hitNormal, Vector3Int cell, MinecraftBlockWorld world)
	{
		MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(id);
		Dictionary<string, string> dictionary = MinecraftBlockCatalog.State(id);
		if (minecraftBlockDefinition == null)
		{
			return dictionary;
		}
		string cls = minecraftBlockDefinition.blockClass;
		string text = MinecraftPairedBlocks.Facing(playerForward);
		string text2 = Face(hitNormal);
		string text3 = NearestLookingDirections(lookDirection)[0];
		bool flag = text2 == "down" || (text2 != "up" && hitPoint.y / 2.5f - (float)cell.y > 0.5f);
		string[] array = NearestLookingDirections(lookDirection, text2);
		bool flag2 = world != null && world.GetComponent<MinecraftPlayerController>() != null && world.GetComponent<MinecraftPlayerController>().isSneaking;
		if (MinecraftPairedBlocks.IsPaired(id) || MinecraftPairedBlocks.IsInteractive(id))
		{
			MinecraftPairedBlocks minecraftPairedBlocks = ((world != null) ? world.GetComponent<MinecraftPairedBlocks>() : null);
			if (minecraftPairedBlocks != null)
			{
				return minecraftPairedBlocks.PlacementState(cell, id, playerForward, hitPoint, hitNormal);
			}
			dictionary["facing"] = text;
			if (MinecraftPairedBlocks.IsTrapdoor(id))
			{
				dictionary["facing"] = ((Axis(text2) != "y") ? text2 : Opposite(text));
				dictionary["half"] = (flag ? "top" : "bottom");
			}
			return dictionary;
		}
		if (OppositeHorizontal.Contains(cls))
		{
			dictionary["facing"] = Opposite(text);
		}
		MinecraftContainers.ResolveChestPlacement(world, id, dictionary, cell, text2, flag2);
		if (WallAttached.Contains(cls))
		{
			string text4 = FindSupport(world, cell, array, (string d) => Axis(d) != "y");
			if (text4 == null)
			{
				return null;
			}
			dictionary["facing"] = ((cls == "CocoaBlock") ? text4 : Opposite(text4));
		}
		bool flag3;
		switch (cls)
		{
		case "RotatedPillarBlock":
		case "HayBlock":
		case "ChainBlock":
		case "InfestedRotatedPillarBlock":
		case "CreakingHeartBlock":
			dictionary["axis"] = Axis(text2);
			break;
		case "AmethystClusterBlock":
		case "LightningRodBlock":
		case "ShulkerBoxBlock":
			dictionary["facing"] = text2;
			break;
		case "EndRodBlock":
		{
			MinecraftPlacedBlock minecraftPlacedBlock5 = ((world != null) ? world.BlockAt(cell - Direction(text2)) : null);
			dictionary["facing"] = ((minecraftPlacedBlock5 != null && minecraftPlacedBlock5.blockId == id && Value(minecraftPlacedBlock5, "facing", "up") == text2) ? Opposite(text2) : text2);
			break;
		}
		case "BarrelBlock":
		case "CommandBlock":
		case "DispenserBlock":
		case "DropperBlock":
		case "PistonBaseBlock":
			dictionary["facing"] = Opposite(text3);
			break;
		case "ObserverBlock":
			dictionary["facing"] = text3;
			break;
		case "CalibratedSculkSensorBlock":
		case "CampfireBlock":
			dictionary["facing"] = text;
			break;
		case "DecoratedPotBlock":
			dictionary["horizontal_facing"] = text;
			break;
		case "AnvilBlock":
			dictionary["facing"] = Clockwise(text);
			break;
		case "StairBlock":
			dictionary["facing"] = text;
			dictionary["half"] = (flag ? "top" : "bottom");
			dictionary["shape"] = "straight";
			break;
		case "SlabBlock":
		{
			MinecraftPlacedBlock minecraftPlacedBlock6 = ((world != null) ? world.BlockAt(cell) : null);
			dictionary["type"] = ((minecraftPlacedBlock6 != null && minecraftPlacedBlock6.blockId == id) ? "double" : (flag ? "top" : "bottom"));
			break;
		}
		case "HopperBlock":
			dictionary["facing"] = ((Axis(text2) == "y") ? "down" : Opposite(text2));
			break;
		case "CrafterBlock":
		{
			string text14 = Opposite(text3);
			dictionary["orientation"] = text14 + "_" + ((text14 == "down") ? Opposite(text) : ((text14 == "up") ? text : "up"));
			break;
		}
		case "JigsawBlock":
			dictionary["orientation"] = text2 + "_" + ((Axis(text2) == "y") ? Opposite(text) : "up");
			break;
		case "ButtonBlock":
		case "LeverBlock":
		case "GrindstoneBlock":
		{
			string text12 = FindSupport(world, cell, array, (string d) => true);
			if (text12 == null)
			{
				return null;
			}
			dictionary["face"] = ((text12 == "up") ? "ceiling" : ((text12 == "down") ? "floor" : "wall"));
			dictionary["facing"] = ((Axis(text12) == "y") ? text : Opposite(text12));
			break;
		}
		case "LanternBlock":
		{
			string text11 = FindSupport(world, cell, array, (string d) => Axis(d) == "y");
			if (text11 == null)
			{
				return null;
			}
			dictionary["hanging"] = ((text11 == "up") ? "true" : "false");
			break;
		}
		case "BannerBlock":
			if (!Support(world, cell, "down"))
			{
				return null;
			}
			dictionary["rotation"] = RotationSegment(JavaYaw(playerForward) + 180f).ToString();
			break;
		case "StandingSignBlock":
			dictionary["rotation"] = RotationSegment(JavaYaw(playerForward) + 180f).ToString();
			break;
		case "SkullBlock":
		case "PlayerHeadBlock":
		case "WitherSkullBlock":
			dictionary["rotation"] = RotationSegment(JavaYaw(playerForward)).ToString();
			break;
		case "CeilingHangingSignBlock":
		{
			flag3 = flag2 || !Support(world, cell, "up");
			MinecraftPlacedBlock minecraftPlacedBlock4 = ((world != null) ? world.BlockAt(cell + Vector3Int.up) : null);
			if (!flag2 && minecraftPlacedBlock4 != null && minecraftPlacedBlock4.blockId.Contains("hanging_sign"))
			{
				string text13 = Value(minecraftPlacedBlock4, "facing", null);
				int result;
				if (text13 != null && Axis(text13) == Axis(text))
				{
					flag3 = false;
				}
				else if (int.TryParse(Value(minecraftPlacedBlock4, "rotation", "-1"), out result))
				{
					bool num2;
					if (result != 0 && result != 8)
					{
						if (result != 4 && result != 12)
						{
							goto IL_0daa;
						}
						num2 = Axis(text) == "x";
					}
					else
					{
						num2 = Axis(text) == "z";
					}
					if (num2)
					{
						flag3 = false;
					}
				}
			}
			goto IL_0daa;
		}
		case "WallHangingSignBlock":
		{
			string text8 = null;
			string[] array2 = array;
			foreach (string text9 in array2)
			{
				if (Axis(text9) != "y" && Axis(text9) != Axis(text2))
				{
					string text10 = Clockwise(text9);
					if (Support(world, cell, text10) || Support(world, cell, Opposite(text10)))
					{
						text8 = text9;
						break;
					}
				}
			}
			if (text8 == null)
			{
				return null;
			}
			dictionary["facing"] = Opposite(text8);
			break;
		}
		case "BellBlock":
			if (world != null)
			{
				return MinecraftDecorations.ResolveBellPlacement(world, cell, hitNormal, text);
			}
			dictionary["facing"] = ((Axis(text2) == "y") ? text : Opposite(text2));
			dictionary["attachment"] = ((text2 == "up") ? "floor" : ((text2 == "down") ? "ceiling" : ((Support(world, cell, text2) && Support(world, cell, Opposite(text2))) ? "double_wall" : "single_wall")));
			if (!Support(world, cell, Opposite(text2)))
			{
				dictionary["attachment"] = (Support(world, cell, "down") ? "floor" : "ceiling");
			}
			break;
		case "BigDripleafBlock":
		{
			MinecraftPlacedBlock minecraftPlacedBlock = ((world != null) ? world.BlockAt(cell + Vector3Int.down) : null);
			dictionary["facing"] = ((minecraftPlacedBlock != null && (minecraftPlacedBlock.blockId == "minecraft:big_dripleaf" || minecraftPlacedBlock.blockId == "minecraft:big_dripleaf_stem")) ? Value(minecraftPlacedBlock, "facing", "north") : Opposite(text));
			break;
		}
		case "RailBlock":
		case "PoweredRailBlock":
		case "DetectorRailBlock":
			dictionary["shape"] = ((Axis(text) == "x") ? "east_west" : "north_south");
			break;
		case "PointedDripstoneBlock":
		case "SulfurSpikeBlock":
		{
			string text6 = ((lookDirection.y < 0f) ? "up" : "down");
			if (!SpikeSupport(world, cell, id, text6))
			{
				text6 = Opposite(text6);
				if (!SpikeSupport(world, cell, id, text6))
				{
					return null;
				}
			}
			MinecraftPlacedBlock minecraftPlacedBlock2 = ((world != null) ? world.BlockAt(cell + Direction(text6)) : null);
			MinecraftPlacedBlock minecraftPlacedBlock3 = ((world != null) ? world.BlockAt(cell - Direction(text6)) : null);
			string value = (dictionary["vertical_direction"] = text6);
			dictionary["tip_direction"] = value;
			dictionary["thickness"] = SpeleothemThickness(id, text6, (minecraftPlacedBlock2 != null) ? minecraftPlacedBlock2.blockId : null, Value(minecraftPlacedBlock2, "vertical_direction", Value(minecraftPlacedBlock2, "tip_direction", null)), Value(minecraftPlacedBlock2, "thickness", null), (minecraftPlacedBlock3 != null) ? minecraftPlacedBlock3.blockId : null, Value(minecraftPlacedBlock3, "vertical_direction", Value(minecraftPlacedBlock3, "tip_direction", null)), !flag2);
			break;
		}
		case "VineBlock":
		case "MultifaceBlock":
		case "GlowLichenBlock":
		case "SculkVeinBlock":
			{
				string text5 = FindSupport(world, cell, array, (string d) => cls != "VineBlock" || d != "down");
				if (text5 == null)
				{
					return null;
				}
				dictionary[text5] = "true";
				break;
			}
			IL_0daa:
			dictionary["attached"] = (flag3 ? "true" : "false");
			dictionary["rotation"] = RotationSegment(JavaYaw(flag3 ? playerForward : ((Vector3)Direction(text))) + 180f).ToString();
			break;
		}
		if (dictionary.ContainsKey("waterlogged"))
		{
			dictionary["waterlogged"] = "false";
		}
		object value2;
		if (MinecraftMobHeads.Supports(id))
		{
			if (world != null)
			{
				MinecraftRedstoneWorld component = world.GetComponent<MinecraftRedstoneWorld>();
				if ((object)component != null && component.GetSignal(cell) > 0)
				{
					value2 = "true";
					goto IL_11cc;
				}
			}
			value2 = "false";
			goto IL_11cc;
		}
		goto IL_11d1;
		IL_11cc:
		dictionary["powered"] = (string)value2;
		goto IL_11d1;
		IL_11d1:
		return dictionary;
	}
}
