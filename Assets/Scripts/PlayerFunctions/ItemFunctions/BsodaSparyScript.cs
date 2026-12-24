using UnityEngine;

public class BsodaSparyScript : MonoBehaviour
{
	private void Start()
	{
		rb = GetComponent<Rigidbody>(); //Get the RigidBody
		rb.velocity = transform.forward * speed; //Move forward
		lifeSpan = 30f; //Set the lifespan
	}
	private void Update()
	{
		rb.velocity = transform.forward * speed; //Move forward
		lifeSpan -= Time.deltaTime; // Decrease the lifespan variable
		if (lifeSpan < 0f) //When the lifespan timer ends, destroy the BSODA
		{
			Destroy(gameObject, 0f);
		}
	}
	public float speed;
	private float lifeSpan;
	private Rigidbody rb;
	private static readonly System.Collections.Generic.List<BsodaSparyScript> activeSprays = new System.Collections.Generic.List<BsodaSparyScript>();
	private void OnEnable()
	{
		activeSprays.Add(this);
	}
	private void OnDisable()
	{
		activeSprays.Remove(this);
	}
	// Minecraft yaratiklarini da gazoz itsin
	public static bool TryGetMinecraftPush(Bounds body, out Vector3 velocity)
	{
		velocity = Vector3.zero;
		for (int i = activeSprays.Count - 1; i >= 0; i--)
		{
			BsodaSparyScript spray = activeSprays[i];
			if (spray == null)
			{
				continue;
			}
			Collider col = spray.GetComponent<Collider>();
			if (col != null && col.enabled && col.bounds.Intersects(body))
			{
				velocity = Vector3.ProjectOnPlane(spray.transform.forward, Vector3.up).normalized * spray.speed;
				return true;
			}
		}
		return false;
	}
}
