using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftEntityCommandTags : MonoBehaviour
{
	public readonly HashSet<string> Tags = new HashSet<string>();

	public string Uuid = Guid.NewGuid().ToString();

	public string Team = "";
}
