using System.Collections.Generic;
using UnityEngine;

public class BsodaSparyScript : MonoBehaviour
{
	private static readonly List<BsodaSparyScript> activeSprays = new List<BsodaSparyScript>();

	private CapsuleCollider sprayCollider;

	public float speed;

	private float lifeSpan;

	private Rigidbody rb;

	private Vector3 direction;

	private void OnEnable()
	{
		sprayCollider = GetComponent<CapsuleCollider>();
		if (!activeSprays.Contains(this))
		{
			activeSprays.Add(this);
		}
	}

	private void OnDisable()
	{
		activeSprays.Remove(this);
	}

	private void OnDestroy()
	{
		activeSprays.Remove(this);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetSprayRegistry()
	{
		activeSprays.Clear();
	}

	public static bool TryGetMinecraftPush(Bounds body, out Vector3 velocity)
	{
		velocity = Vector3.zero;
		for (int num = activeSprays.Count - 1; num >= 0; num--)
		{
			BsodaSparyScript bsodaSparyScript = activeSprays[num];
			if (!(bsodaSparyScript == null) && bsodaSparyScript.isActiveAndEnabled && bsodaSparyScript.OverlapsBody(body))
			{
				Vector3 vector = bsodaSparyScript.direction;
				if (vector.sqrMagnitude < 1E-06f)
				{
					vector = Vector3.ProjectOnPlane(bsodaSparyScript.transform.forward, Vector3.up);
					if (vector.sqrMagnitude < 1E-06f)
					{
						vector = Quaternion.Euler(0f, bsodaSparyScript.transform.eulerAngles.y, 0f) * Vector3.forward;
					}
					vector.Normalize();
				}
				velocity = vector * bsodaSparyScript.speed;
				return true;
			}
		}
		return false;
	}

	private bool OverlapsBody(Bounds body)
	{
		if (sprayCollider == null || !sprayCollider.enabled)
		{
			return false;
		}
		Vector3 lossyScale = base.transform.lossyScale;
		float num = sprayCollider.radius * Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.z));
		float num2 = Mathf.Max(0f, sprayCollider.height * Mathf.Abs(lossyScale.y) * 0.5f - num);
		Vector3 vector = base.transform.TransformPoint(sprayCollider.center);
		float num3 = Mathf.Max(0f, Mathf.Max(body.min.x - vector.x, vector.x - body.max.x));
		float num4 = Mathf.Max(0f, Mathf.Max(body.min.y - (vector.y + num2), vector.y - num2 - body.max.y));
		float num5 = Mathf.Max(0f, Mathf.Max(body.min.z - vector.z, vector.z - body.max.z));
		return num3 * num3 + num4 * num4 + num5 * num5 <= num * num;
	}

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		direction = Vector3.ProjectOnPlane(base.transform.forward, Vector3.up);
		if (direction.sqrMagnitude < 1E-06f)
		{
			direction = Quaternion.Euler(0f, base.transform.eulerAngles.y, 0f) * Vector3.forward;
		}
		direction.Normalize();
		base.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
		rb.velocity = direction * speed;
		lifeSpan = 30f;
	}

	private void Update()
	{
		rb.velocity = direction * speed;
		lifeSpan -= Time.deltaTime;
		if (lifeSpan < 0f)
		{
			Object.Destroy(base.gameObject, 0f);
		}
	}
}
