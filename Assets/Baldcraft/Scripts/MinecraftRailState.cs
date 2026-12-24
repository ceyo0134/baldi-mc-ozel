using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftRailState
{
	public interface IWorld
	{
		MinecraftRailState GetRail(Vector3Int position);

		void SetShape(Vector3Int position, string shape);
	}

	public static readonly string[] Shapes = new string[10] { "north_south", "east_west", "ascending_east", "ascending_west", "ascending_north", "ascending_south", "south_east", "south_west", "north_west", "north_east" };

	private readonly IWorld world;

	public readonly Vector3Int Position;

	public readonly bool IsStraight;

	public readonly List<Vector3Int> Connections = new List<Vector3Int>();

	private static readonly Vector3Int N = Vector3Int.back;

	private static readonly Vector3Int S = Vector3Int.forward;

	private static readonly Vector3Int W = Vector3Int.left;

	private static readonly Vector3Int E = Vector3Int.right;

	private static readonly Vector3Int U = Vector3Int.up;

	public string Shape { get; private set; }

	public MinecraftRailState(IWorld world, Vector3Int position, bool straight, string shape)
	{
		this.world = world;
		Position = position;
		IsStraight = straight;
		Shape = shape;
		UpdateConnections(shape);
	}

	private void UpdateConnections(string shape)
	{
		Connections.Clear();
		Vector3Int vector3Int;
		Vector3Int vector3Int2;
		switch (shape)
		{
		case "east_west":
			vector3Int = W;
			vector3Int2 = E;
			break;
		case "ascending_east":
			vector3Int = W;
			vector3Int2 = E + U;
			break;
		case "ascending_west":
			vector3Int = W + U;
			vector3Int2 = E;
			break;
		case "ascending_north":
			vector3Int = N + U;
			vector3Int2 = S;
			break;
		case "ascending_south":
			vector3Int = N;
			vector3Int2 = S + U;
			break;
		case "south_east":
			vector3Int = E;
			vector3Int2 = S;
			break;
		case "south_west":
			vector3Int = W;
			vector3Int2 = S;
			break;
		case "north_west":
			vector3Int = W;
			vector3Int2 = N;
			break;
		case "north_east":
			vector3Int = E;
			vector3Int2 = N;
			break;
		default:
			vector3Int = N;
			vector3Int2 = S;
			break;
		}
		Connections.Add(Position + vector3Int);
		Connections.Add(Position + vector3Int2);
	}

	private MinecraftRailState Rail(Vector3Int position)
	{
		return world.GetRail(position) ?? world.GetRail(position + U) ?? world.GetRail(position - U);
	}

	private bool HasConnection(Vector3Int position)
	{
		return Connections.Exists((Vector3Int p) => p.x == position.x && p.z == position.z);
	}

	private bool CanConnectTo(MinecraftRailState rail)
	{
		if (!HasConnection(rail.Position))
		{
			return Connections.Count != 2;
		}
		return true;
	}

	private void RemoveSoftConnections()
	{
		for (int i = 0; i < Connections.Count; i++)
		{
			MinecraftRailState minecraftRailState = Rail(Connections[i]);
			if (minecraftRailState != null && minecraftRailState.HasConnection(Position))
			{
				Connections[i] = minecraftRailState.Position;
			}
			else
			{
				Connections.RemoveAt(i--);
			}
		}
	}

	private bool HasNeighborRail(Vector3Int position)
	{
		MinecraftRailState minecraftRailState = Rail(position);
		if (minecraftRailState == null)
		{
			return false;
		}
		minecraftRailState.RemoveSoftConnections();
		return minecraftRailState.CanConnectTo(this);
	}

	private string Slopes(string shape)
	{
		if (shape == "north_south")
		{
			if (world.GetRail(Position + N + U) != null)
			{
				shape = "ascending_north";
			}
			if (world.GetRail(Position + S + U) != null)
			{
				shape = "ascending_south";
			}
		}
		if (shape == "east_west")
		{
			if (world.GetRail(Position + E + U) != null)
			{
				shape = "ascending_east";
			}
			if (world.GetRail(Position + W + U) != null)
			{
				shape = "ascending_west";
			}
		}
		return shape;
	}

	private void ConnectTo(MinecraftRailState rail)
	{
		Connections.Add(rail.Position);
		bool flag = HasConnection(Position + N);
		bool flag2 = HasConnection(Position + S);
		bool flag3 = HasConnection(Position + W);
		bool flag4 = HasConnection(Position + E);
		string shape = null;
		if (flag || flag2)
		{
			shape = "north_south";
		}
		if (flag3 || flag4)
		{
			shape = "east_west";
		}
		if (!IsStraight)
		{
			if (flag2 && flag4 && !flag && !flag3)
			{
				shape = "south_east";
			}
			if (flag2 && flag3 && !flag && !flag4)
			{
				shape = "south_west";
			}
			if (flag && flag3 && !flag2 && !flag4)
			{
				shape = "north_west";
			}
			if (flag && flag4 && !flag2 && !flag3)
			{
				shape = "north_east";
			}
		}
		Shape = Slopes(shape) ?? "north_south";
		world.SetShape(Position, Shape);
	}

	public MinecraftRailState Place(bool hasSignal, bool first, string defaultShape)
	{
		bool flag = HasNeighborRail(Position + N);
		bool flag2 = HasNeighborRail(Position + S);
		bool flag3 = HasNeighborRail(Position + W);
		bool flag4 = HasNeighborRail(Position + E);
		bool flag5 = flag || flag2;
		bool flag6 = flag3 || flag4;
		bool flag7 = flag2 && flag4;
		bool flag8 = flag2 && flag3;
		bool flag9 = flag && flag4;
		bool flag10 = flag && flag3;
		string text = null;
		if (flag5 && !flag6)
		{
			text = "north_south";
		}
		if (flag6 && !flag5)
		{
			text = "east_west";
		}
		if (!IsStraight)
		{
			if (flag7 && !flag && !flag3)
			{
				text = "south_east";
			}
			if (flag8 && !flag && !flag4)
			{
				text = "south_west";
			}
			if (flag10 && !flag2 && !flag4)
			{
				text = "north_west";
			}
			if (flag9 && !flag2 && !flag3)
			{
				text = "north_east";
			}
		}
		if (text == null)
		{
			if (flag5 && flag6)
			{
				text = defaultShape;
			}
			else if (flag5)
			{
				text = "north_south";
			}
			else if (flag6)
			{
				text = "east_west";
			}
			if (!IsStraight)
			{
				if (hasSignal)
				{
					if (flag7)
					{
						text = "south_east";
					}
					if (flag8)
					{
						text = "south_west";
					}
					if (flag9)
					{
						text = "north_east";
					}
					if (flag10)
					{
						text = "north_west";
					}
				}
				else
				{
					if (flag10)
					{
						text = "north_west";
					}
					if (flag9)
					{
						text = "north_east";
					}
					if (flag8)
					{
						text = "south_west";
					}
					if (flag7)
					{
						text = "south_east";
					}
				}
			}
		}
		text = Slopes(text) ?? defaultShape;
		bool flag11 = Shape != text;
		Shape = text;
		UpdateConnections(text);
		if (first || flag11)
		{
			world.SetShape(Position, Shape);
			foreach (Vector3Int connection in Connections)
			{
				MinecraftRailState minecraftRailState = Rail(connection);
				if (minecraftRailState != null)
				{
					minecraftRailState.RemoveSoftConnections();
					if (minecraftRailState.CanConnectTo(this))
					{
						minecraftRailState.ConnectTo(this);
					}
				}
			}
		}
		return this;
	}

	public int PotentialConnections()
	{
		int num = 0;
		Vector3Int[] array = new Vector3Int[4] { N, S, W, E };
		foreach (Vector3Int vector3Int in array)
		{
			if (Rail(Position + vector3Int) != null)
			{
				num++;
			}
		}
		return num;
	}

	public static void Exits(string shape, out Vector3Int a, out Vector3Int b)
	{
		switch (shape)
		{
		case "east_west":
			a = W;
			b = E;
			break;
		case "ascending_east":
			a = W - U;
			b = E;
			break;
		case "ascending_west":
			a = W;
			b = E - U;
			break;
		case "ascending_north":
			a = N;
			b = S - U;
			break;
		case "ascending_south":
			a = N - U;
			b = S;
			break;
		case "south_east":
			a = S;
			b = E;
			break;
		case "south_west":
			a = S;
			b = W;
			break;
		case "north_west":
			a = N;
			b = W;
			break;
		case "north_east":
			a = N;
			b = E;
			break;
		default:
			a = N;
			b = S;
			break;
		}
	}
}
