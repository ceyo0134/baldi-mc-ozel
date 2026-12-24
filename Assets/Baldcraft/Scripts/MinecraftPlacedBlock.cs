using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftPlacedBlock : MonoBehaviour
{
	public string blockId;

	public Vector3Int cell;

	public Dictionary<string, string> state = new Dictionary<string, string>();
}
