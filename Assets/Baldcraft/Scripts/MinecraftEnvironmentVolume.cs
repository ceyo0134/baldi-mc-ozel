using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MinecraftEnvironmentVolume : MonoBehaviour
{
	public enum Kind
	{
		Water,
		Lava,
		Ladder,
		Scaffolding,
		Cobweb,
		Fire,
		PowderSnow,
		BubbleUp,
		BubbleDown
	}

	public Kind kind;

	public Vector3 flowBlocksPerTick;

	public static readonly List<MinecraftEnvironmentVolume> Active = new List<MinecraftEnvironmentVolume>();

	public Collider Volume { get; private set; }

	private void Awake()
	{
		Volume = GetComponent<Collider>();
	}

	private void OnEnable()
	{
		if (!Active.Contains(this))
		{
			Active.Add(this);
		}
	}

	private void OnDisable()
	{
		Active.Remove(this);
	}
}
