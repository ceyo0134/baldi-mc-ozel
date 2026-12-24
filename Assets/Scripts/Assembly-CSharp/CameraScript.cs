using UnityEngine;

public class CameraScript : MonoBehaviour
{
	private bool secretLook;

	private float secretPitch;

	public GameObject player;

	public PlayerScript ps;

	public Transform baldi;

	public Vector3 BaldiOffset;

	public float initVelocity;

	public float velocity;

	public float gravity;

	private int lookBehind;

	public Vector3 offset;

	public float jumpHeight;

	public Vector3 jumpHeightV3;

	public void EnableSecretLook()
	{
		secretLook = true;
		secretPitch = Mathf.Clamp(Mathf.DeltaAngle(0f, base.transform.eulerAngles.x), -90f, 90f);
		if (ps != null)
		{
			ps.UseMinecraftLookSettings = true;
		}
	}

	private void OnDisable()
	{
		if (secretLook && ps != null)
		{
			ps.UseMinecraftLookSettings = false;
		}
	}

	private void Start()
	{
		offset = base.transform.position - player.transform.position;
	}

	private void Update()
	{
		if (secretLook && ps != null && !ps.gameOver && !ps.jumpRope && Time.timeScale > 0f && Cursor.lockState == CursorLockMode.Locked)
		{
			secretPitch = Mathf.Clamp(secretPitch - Input.GetAxis("Mouse Y") * MinecraftOptions.LookSensitivity * (MinecraftControlOptions.InvertMouse ? (-1f) : 1f), -90f, 90f);
		}
		if (ps.jumpRope)
		{
			velocity -= gravity * Time.deltaTime;
			jumpHeight += velocity * Time.deltaTime;
			if (jumpHeight <= 0f)
			{
				jumpHeight = 0f;
				if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Jump))
				{
					velocity = initVelocity;
				}
			}
			jumpHeightV3 = new Vector3(0f, jumpHeight, 0f);
		}
		else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.LookBehind))
		{
			lookBehind = 180;
		}
		else
		{
			lookBehind = 0;
		}
	}

	private void LateUpdate()
	{
		base.transform.position = player.transform.position + offset;
		if (!ps.gameOver & !ps.jumpRope)
		{
			base.transform.position = player.transform.position + offset;
			base.transform.rotation = player.transform.rotation * Quaternion.Euler(secretLook ? secretPitch : 0f, lookBehind, 0f);
		}
		else if (ps.gameOver)
		{
			base.transform.position = baldi.transform.position + baldi.transform.forward * BaldiOffset.z + new Vector3(0f, BaldiOffset.y, 0f);
			base.transform.LookAt(new Vector3(baldi.position.x, baldi.position.y + BaldiOffset.y, baldi.position.z));
		}
		else if (ps.jumpRope)
		{
			base.transform.position = player.transform.position + offset + jumpHeightV3;
			base.transform.rotation = player.transform.rotation;
		}
	}
}
