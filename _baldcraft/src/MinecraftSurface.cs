using UnityEngine;

public class MinecraftSurface : MonoBehaviour
{
	[Range(0f, 1f)]
	public float friction = 0.6f;

	[Range(0f, 1f)]
	public float speedFactor = 1f;

	[Range(0f, 1f)]
	public float jumpFactor = 1f;

	[Range(0f, 1f)]
	public float bounce;

	[Min(0f)]
	public float landingDamageMultiplier = 1f;
}
