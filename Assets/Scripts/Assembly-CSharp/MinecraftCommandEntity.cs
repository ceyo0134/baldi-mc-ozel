using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftCommandEntity : MonoBehaviour
{
	private static readonly List<MinecraftCommandEntity> all = new List<MinecraftCommandEntity>();

	public string EntityId;

	public string DisplayName;

	public float HeightBlocks;

	private Func<Vector3> feet;

	private Action<Vector3> teleport;

	private Action kill;

	private Func<float, string, Vector3?, bool, bool> damage;

	public static IReadOnlyList<MinecraftCommandEntity> All => all;

	public bool IsAvailable
	{
		get
		{
			if (base.gameObject.activeInHierarchy && MinecraftIntegrationManager.Instance != null)
			{
				return MinecraftIntegrationManager.Instance.isMinecraftMode;
			}
			return false;
		}
	}

	public Vector3 FeetPosition
	{
		get
		{
			if (feet == null)
			{
				return base.transform.position;
			}
			return feet();
		}
	}

	public static MinecraftCommandEntity Register(GameObject go, string id, string name, float heightBlocks, Func<Vector3> feet, Action<Vector3> teleport, Action kill, Func<float, string, Vector3?, bool, bool> damage = null)
	{
		MinecraftCommandEntity minecraftCommandEntity = go.GetComponent<MinecraftCommandEntity>();
		if (minecraftCommandEntity == null)
		{
			minecraftCommandEntity = go.AddComponent<MinecraftCommandEntity>();
		}
		minecraftCommandEntity.EntityId = id;
		minecraftCommandEntity.DisplayName = name;
		minecraftCommandEntity.HeightBlocks = heightBlocks;
		minecraftCommandEntity.feet = feet;
		minecraftCommandEntity.teleport = teleport;
		minecraftCommandEntity.kill = kill;
		minecraftCommandEntity.damage = damage;
		if (!all.Contains(minecraftCommandEntity))
		{
			all.Add(minecraftCommandEntity);
		}
		return minecraftCommandEntity;
	}

	public void TeleportFeet(Vector3 position)
	{
		if (teleport != null)
		{
			teleport(position);
		}
		else
		{
			base.transform.position = position;
		}
	}

	public void Kill()
	{
		if (kill != null)
		{
			kill();
			return;
		}
		base.gameObject.SetActive(value: false);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public bool Damage(float amount, string type, Vector3? source, bool creativeSource = false)
	{
		if (damage != null)
		{
			return damage(amount, type, source, creativeSource);
		}
		return false;
	}

	private void OnDestroy()
	{
		all.Remove(this);
	}
}
