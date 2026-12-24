using UnityEngine;
using UnityEngine.AI;

public class PrincipalScript : MonoBehaviour
{
	public bool seesRuleBreak;

	public Transform player;

	public Transform bully;

	public bool bullySeen;

	public PlayerScript playerScript;

	public BullyScript bullyScript;

	public BaldiScript baldiScript;

	public Transform wanderTarget;

	public AILocationSelectorScript wanderer;

	public DoorScript officeDoor;

	public Transform principalDetentionPoint;

	public Transform playerDetentionPoint;

	public float coolDown;

	public float timeSeenRuleBreak;

	public bool angry;

	public bool inOffice;

	private int detentions;

	private int[] lockTime = new int[5] { 15, 30, 45, 60, 99 };

	public AudioClip[] audTimes = new AudioClip[5];

	public AudioClip[] audScolds = new AudioClip[3];

	public AudioClip audDetention;

	public AudioClip audNoDrinking;

	public AudioClip audNoEating;

	public AudioClip audNoBullying;

	public AudioClip audNoFaculty;

	public AudioClip audNoLockers;

	public AudioClip audNoRunning;

	public AudioClip audNoStabbing;

	public AudioClip audNoEscaping;

	public AudioClip aud_Whistle;

	public AudioClip aud_Delay;

	private NavMeshAgent agent;

	private AudioQueueScript audioQueue;

	private AudioSource audioDevice;

	public AudioSource quietAudioDevice;

	private RaycastHit hit;

	private Vector3 aim;

	public CharacterController cc;

	private MinecraftIntegrationManager MinecraftPlayer
	{
		get
		{
			if (!(playerScript != null))
			{
				return null;
			}
			return playerScript.GetComponent<MinecraftIntegrationManager>();
		}
	}

	private bool MinecraftDisciplineUnavailable()
	{
		MinecraftIntegrationManager minecraftPlayer = MinecraftPlayer;
		if (minecraftPlayer == null || !minecraftPlayer.isMinecraftMode)
		{
			return false;
		}
		if (minecraftPlayer.GameController != null && minecraftPlayer.GameController.spoopMode && base.isActiveAndEnabled)
		{
			return false;
		}
		seesRuleBreak = false;
		timeSeenRuleBreak = 0f;
		angry = false;
		return true;
	}

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		audioQueue = GetComponent<AudioQueueScript>();
		audioDevice = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (MinecraftDisciplineUnavailable())
		{
			return;
		}
		if (seesRuleBreak)
		{
			timeSeenRuleBreak += 1f * Time.deltaTime;
			if (((double)timeSeenRuleBreak >= 0.5) & !angry)
			{
				angry = true;
				seesRuleBreak = false;
				timeSeenRuleBreak = 0f;
				TargetPlayer();
				CorrectPlayer();
			}
		}
		else
		{
			timeSeenRuleBreak = 0f;
		}
		if (coolDown > 0f)
		{
			coolDown -= 1f * Time.deltaTime;
		}
	}

	private void FixedUpdate()
	{
		if (MinecraftDisciplineUnavailable())
		{
			return;
		}
		if (!angry)
		{
			aim = player.position - base.transform.position;
			MinecraftIntegrationManager minecraftPlayer = MinecraftPlayer;
			if (minecraftPlayer != null && minecraftPlayer.isMinecraftMode && minecraftPlayer.minecraftController.Simulation != null)
			{
				aim += Vector3.up * (float)minecraftPlayer.minecraftController.Simulation.Height * minecraftPlayer.minecraftController.unitsPerBlock * 0.5f;
			}
			QueryTriggerInteraction queryTriggerInteraction = ((minecraftPlayer != null && minecraftPlayer.isMinecraftMode) ? QueryTriggerInteraction.Ignore : QueryTriggerInteraction.UseGlobal);
			if (Physics.Raycast(base.transform.position, aim, out hit, float.PositiveInfinity, 769, queryTriggerInteraction) && hit.transform.CompareTag("Player") && playerScript.guilt > 0f && !inOffice && !angry)
			{
				seesRuleBreak = true;
			}
			else
			{
				seesRuleBreak = false;
				if ((agent.velocity.magnitude <= 1f) & (coolDown <= 0f))
				{
					Wander();
				}
			}
			BullyScript bullyScript = ((minecraftPlayer != null && minecraftPlayer.isMinecraftMode) ? MinecraftNativeNpcClone.VisibleGuiltyBully(this) : this.bullyScript);
			if (bullyScript != null)
			{
				aim = bullyScript.transform.position - base.transform.position;
				if (Physics.Raycast(base.transform.position, aim, out hit, float.PositiveInfinity, 769) && hit.transform.name == "Its a Bully" && bullyScript.guilt > 0f && !inOffice && !angry)
				{
					TargetBully(bullyScript.transform);
				}
			}
		}
		else
		{
			TargetPlayer();
		}
	}

	private void Wander()
	{
		playerScript.principalBugFixer = 1;
		wanderer.GetNewTarget();
		agent.SetDestination(wanderTarget.position);
		if (agent.isStopped)
		{
			agent.isStopped = false;
		}
		coolDown = 1f;
		if (Random.Range(0f, 10f) <= 1f)
		{
			quietAudioDevice.PlayOneShot(aud_Whistle);
		}
	}

	private void TargetPlayer()
	{
		agent.SetDestination(player.position);
		coolDown = 1f;
	}

	private void TargetBully(Transform target)
	{
		if (!bullySeen)
		{
			agent.SetDestination(target.position);
			audioQueue.QueueAudio(audNoBullying);
			bullySeen = true;
		}
	}

	private void CorrectPlayer()
	{
		audioQueue.ClearAudioQueue();
		if (playerScript.guiltType == "faculty")
		{
			audioQueue.QueueAudio(audNoFaculty);
		}
		else if (playerScript.guiltType == "running")
		{
			audioQueue.QueueAudio(audNoRunning);
		}
		else if (playerScript.guiltType == "drink")
		{
			audioQueue.QueueAudio(audNoDrinking);
		}
		else if (playerScript.guiltType == "escape")
		{
			audioQueue.QueueAudio(audNoEscaping);
		}
		else if (playerScript.guiltType == "bullying" && MinecraftPlayer != null && MinecraftPlayer.isMinecraftMode)
		{
			audioQueue.QueueAudio(audNoBullying);
			playerScript.GetComponent<MinecraftSchoolDiscipline>()?.RecordWarning(this);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (MinecraftDisciplineUnavailable())
		{
			return;
		}
		if (other.name == "Office Trigger")
		{
			inOffice = true;
		}
		if (!((other.tag == "Player") & angry))
		{
			return;
		}
		MinecraftIntegrationManager minecraftPlayer = MinecraftPlayer;
		bool flag = minecraftPlayer != null && minecraftPlayer.isMinecraftMode;
		if (flag && (minecraftPlayer.isCreative || minecraftPlayer.isSpectator))
		{
			return;
		}
		inOffice = true;
		playerScript.principalBugFixer = 0;
		agent.Warp(principalDetentionPoint.position);
		agent.isStopped = true;
		if (flag)
		{
			minecraftPlayer.minecraftController.Teleport(new Vector3(playerDetentionPoint.position.x, 0f, playerDetentionPoint.position.z));
			playerScript.DeactivateJumpRope();
			minecraftPlayer.minecraftCamera.GetComponent<MinecraftCamera>()?.SnapToTarget();
			if (playerScript.guiltType == "bullying")
			{
				playerScript.GetComponent<MinecraftSchoolDiscipline>()?.RecordDetention(this);
			}
		}
		else
		{
			other.transform.position = new Vector3(playerDetentionPoint.position.x, 4f, playerDetentionPoint.position.z);
		}
		audioQueue.QueueAudio(aud_Delay);
		audioQueue.QueueAudio(audTimes[detentions]);
		audioQueue.QueueAudio(audDetention);
		int num = Mathf.RoundToInt(Random.Range(0f, 2f));
		audioQueue.QueueAudio(audScolds[num]);
		officeDoor.LockDoor(lockTime[detentions]);
		if (baldiScript.isActiveAndEnabled)
		{
			baldiScript.Hear(base.transform.position, 8f);
		}
		coolDown = 5f;
		angry = false;
		detentions++;
		if (detentions > 4)
		{
			detentions = 4;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name == "Office Trigger")
		{
			inOffice = false;
		}
		if (other.name == "Its a Bully")
		{
			bullySeen = false;
		}
	}
}
