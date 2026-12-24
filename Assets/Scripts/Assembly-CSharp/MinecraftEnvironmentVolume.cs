using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MinecraftEnvironmentVolume : MonoBehaviour
{
	public enum Kind
	{
		Water = 0,
		Lava = 1,
		Ladder = 2,
		Scaffolding = 3,
		Cobweb = 4,
		Fire = 5,
		PowderSnow = 6,
		BubbleUp = 7,
		BubbleDown = 8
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
