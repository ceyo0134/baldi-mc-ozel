using UnityEngine;

public class DoorScript : MonoBehaviour
{
	public float openingDistance;

	public Transform player;

	public BaldiScript baldi;

	public MeshCollider barrier;

	public MeshCollider trigger;

	public MeshCollider invisibleBarrier;

	public MeshRenderer inside;

	public MeshRenderer outside;

	public AudioClip doorOpen;

	public AudioClip doorClose;

	public Material closed;

	public Material open;

	public Material closedOutside;

	public Material openOutside;

	private bool bDoorOpen;

	private bool bDoorLocked;

	public int silentOpens;

	private float openTime;

	public float lockTime;

	private AudioSource myAudio;

	private bool bMinecraftPersistentOpen;

	private int lastLockTimerFrame = -1;

	public bool DoorLocked => bDoorLocked;

	private void Start()
	{
		myAudio = GetComponent<AudioSource>();
	}

	private void Update()
	{
		AdvanceLockTimer();
		if (openTime > 0f && (!(MinecraftIntegrationManager.Instance != null) || !MinecraftIntegrationManager.Instance.isMinecraftMode || !bMinecraftPersistentOpen))
		{
			openTime -= 1f * Time.deltaTime;
		}
		if (openTime <= 0f && bDoorOpen && (!(MinecraftIntegrationManager.Instance != null) || !MinecraftIntegrationManager.Instance.isMinecraftMode || !bMinecraftPersistentOpen))
		{
			CloseDoor();
		}
		bool flag = MinecraftIntegrationManager.Instance != null && MinecraftIntegrationManager.Instance.isMinecraftMode;
		bool flag2 = false;
		flag2 = ((!flag) ? Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact) : (MinecraftInteract.InteractPressed() && !MinecraftInteract.SneakHoldingItem()));
		bool flag3 = MinecraftChatSystem.Instance != null && MinecraftChatSystem.Instance.isChatOpen;
		if (!flag2 || Time.timeScale == 0f || flag3 || !MinecraftInteract.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hit) || !MinecraftInteract.HitsDoor(hit, this) || !MinecraftInteract.WithinLegacyRange(player.position, base.transform.position, openingDistance) || bDoorLocked)
		{
			return;
		}
		if (baldi.isActiveAndEnabled && silentOpens <= 0)
		{
			baldi.Hear(base.transform.position, 1f);
		}
		if (flag)
		{
			player.GetComponent<MinecraftPlayerController>()?.TriggerSwing();
			if (bDoorOpen)
			{
				bMinecraftPersistentOpen = false;
				CloseDoor();
			}
			else
			{
				bMinecraftPersistentOpen = true;
				OpenDoor();
			}
		}
		else
		{
			OpenDoor();
		}
		if (silentOpens > 0)
		{
			silentOpens--;
		}
	}

	public void CloseDoor()
	{
		if (myAudio == null)
		{
			myAudio = GetComponent<AudioSource>();
		}
		barrier.enabled = true;
		invisibleBarrier.enabled = true;
		bDoorOpen = false;
		inside.material = closed;
		outside.material = closedOutside;
		if (silentOpens <= 0 && myAudio != null && myAudio.isActiveAndEnabled)
		{
			myAudio.PlayOneShot(doorClose, 1f);
		}
	}

	public void OpenDoor()
	{
		if (myAudio == null)
		{
			myAudio = GetComponent<AudioSource>();
		}
		if (silentOpens <= 0 && !bDoorOpen && myAudio != null)
		{
			myAudio.PlayOneShot(doorOpen, 1f);
		}
		barrier.enabled = false;
		invisibleBarrier.enabled = false;
		bDoorOpen = true;
		inside.material = open;
		outside.material = openOutside;
		if (!(MinecraftIntegrationManager.Instance != null) || !MinecraftIntegrationManager.Instance.isMinecraftMode || !bMinecraftPersistentOpen)
		{
			openTime = 3f;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (!bDoorLocked & other.CompareTag("NPC"))
		{
			OpenDoor();
		}
	}

	public bool OpenForNpc()
	{
		if (!base.isActiveAndEnabled || bDoorLocked)
		{
			return false;
		}
		OpenDoor();
		return true;
	}

	public void LockDoor(float time)
	{
		bMinecraftPersistentOpen = false;
		openTime = 0f;
		if (bDoorOpen)
		{
			CloseDoor();
		}
		bDoorLocked = true;
		lockTime = Mathf.Max(0f, time);
		lastLockTimerFrame = Time.frameCount;
	}

	public void AdvanceLockTimer()
	{
		if (lastLockTimerFrame != Time.frameCount)
		{
			lastLockTimerFrame = Time.frameCount;
			if (lockTime > 0f)
			{
				lockTime = Mathf.Max(0f, lockTime - Time.deltaTime);
			}
			if (lockTime <= 0f && bDoorLocked)
			{
				UnlockDoor();
			}
		}
	}

	public void UnlockDoor()
	{
		bDoorLocked = false;
	}

	public void SilenceDoor()
	{
		silentOpens = 4;
	}
}
