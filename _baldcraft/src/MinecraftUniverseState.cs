using System;
using System.Collections.Generic;
using System.Reflection;
using SchoolMinecraft;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public sealed class MinecraftUniverseState : MonoBehaviour
{
	private sealed class ScriptState
	{
		public MonoBehaviour target;

		public FieldInfo[] info;

		public object[] values;

		public ScriptState(MonoBehaviour script)
		{
			target = script;
			info = SavedFields(script.GetType());
			values = new object[info.Length];
			for (int i = 0; i < info.Length; i++)
			{
				values[i] = Copy(info[i].GetValue(script));
			}
		}

		public void Apply()
		{
			if (target == null)
			{
				return;
			}
			for (int i = 0; i < info.Length; i++)
			{
				Array array = values[i] as Array;
				Array array2 = info[i].GetValue(target) as Array;
				if (array != null && array2 != null && array2.GetType() == array.GetType() && array2.Length == array.Length)
				{
					Array.Copy(array, array2, array.Length);
				}
				else
				{
					info[i].SetValue(target, Copy(values[i]));
				}
			}
		}
	}

	private sealed class ObjectState
	{
		public Transform target;

		public Vector3 position;

		public Vector3 scale;

		public Quaternion rotation;

		public bool active;

		public ObjectState(Transform value)
		{
			target = value;
			position = value.localPosition;
			rotation = value.localRotation;
			scale = value.localScale;
			active = value.gameObject.activeSelf;
		}
	}

	private sealed class RendererState
	{
		public Renderer target;

		public bool enabled;

		public Material[] materials;

		public Sprite sprite;

		public Color color;

		public RendererState(Renderer value)
		{
			target = value;
			enabled = value.enabled;
			materials = value.sharedMaterials;
			if (value is SpriteRenderer spriteRenderer)
			{
				sprite = spriteRenderer.sprite;
				color = spriteRenderer.color;
			}
		}

		public void Apply()
		{
			if (!(target == null))
			{
				target.enabled = enabled;
				target.sharedMaterials = materials;
				if (target is SpriteRenderer spriteRenderer)
				{
					spriteRenderer.sprite = sprite;
					spriteRenderer.color = color;
				}
			}
		}
	}

	private sealed class AudioState
	{
		public AudioSource target;

		public AudioClip clip;

		public float time;

		public float volume;

		public float pitch;

		public bool playing;

		public bool loop;

		public AudioState(AudioSource value)
		{
			target = value;
			clip = value.clip;
			time = value.time;
			volume = value.volume;
			pitch = value.pitch;
			playing = value.isPlaying;
			loop = value.loop;
		}

		public void Apply()
		{
			if (target == null)
			{
				return;
			}
			target.Stop();
			target.clip = clip;
			target.loop = loop;
			target.volume = volume;
			target.pitch = pitch;
			if (clip != null)
			{
				target.time = Mathf.Clamp(time, 0f, Mathf.Max(0f, clip.length - 0.001f));
				if (playing && target.isActiveAndEnabled)
				{
					target.Play();
				}
			}
		}
	}

	private sealed class AgentState
	{
		public NavMeshAgent target;

		public bool enabled;

		public bool updatePosition;

		public bool updateRotation;

		public bool stopped;

		public bool path;

		public Vector3 position;

		public Vector3 destination;

		public Vector3 velocity;

		public float speed;

		public AgentState(NavMeshAgent value)
		{
			target = value;
			enabled = value.enabled;
			updatePosition = value.updatePosition;
			updateRotation = value.updateRotation;
			speed = value.speed;
			position = value.transform.position;
			if (value.enabled && value.gameObject.activeInHierarchy && value.isOnNavMesh)
			{
				stopped = value.isStopped;
				path = value.hasPath;
				destination = value.destination;
				velocity = value.velocity;
			}
		}

		public void Apply()
		{
			if (target == null)
			{
				return;
			}
			target.speed = speed;
			target.updateRotation = updateRotation;
			target.updatePosition = false;
			target.enabled = enabled;
			if (enabled && target.gameObject.activeInHierarchy)
			{
				if (target.Warp(position) && target.isOnNavMesh)
				{
					if (path)
					{
						target.SetDestination(destination);
					}
					else
					{
						target.ResetPath();
					}
					target.isStopped = stopped;
					target.velocity = velocity;
					target.updatePosition = updatePosition;
				}
				target.transform.position = position;
			}
			else
			{
				target.updatePosition = updatePosition;
			}
		}
	}

	private sealed class AnimatorState
	{
		public Animator target;

		public float speed;

		public int[] hashes;

		public float[] times;

		public AnimatorControllerParameter[] parameters;

		public object[] values;

		public AnimatorState(Animator value)
		{
			target = value;
			speed = value.speed;
			if (!value.isInitialized || value.runtimeAnimatorController == null)
			{
				return;
			}
			hashes = new int[value.layerCount];
			times = new float[value.layerCount];
			for (int i = 0; i < hashes.Length; i++)
			{
				AnimatorStateInfo currentAnimatorStateInfo = value.GetCurrentAnimatorStateInfo(i);
				hashes[i] = currentAnimatorStateInfo.fullPathHash;
				times[i] = currentAnimatorStateInfo.normalizedTime;
			}
			parameters = value.parameters;
			values = new object[parameters.Length];
			for (int j = 0; j < values.Length; j++)
			{
				AnimatorControllerParameter animatorControllerParameter = parameters[j];
				if (animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
				{
					values[j] = value.GetBool(animatorControllerParameter.nameHash);
				}
				else if (animatorControllerParameter.type == AnimatorControllerParameterType.Int)
				{
					values[j] = value.GetInteger(animatorControllerParameter.nameHash);
				}
				else if (animatorControllerParameter.type == AnimatorControllerParameterType.Float)
				{
					values[j] = value.GetFloat(animatorControllerParameter.nameHash);
				}
			}
		}

		public void Apply()
		{
			if (target == null)
			{
				return;
			}
			target.speed = speed;
			if (hashes == null || !target.isActiveAndEnabled || target.runtimeAnimatorController == null)
			{
				return;
			}
			for (int i = 0; i < hashes.Length; i++)
			{
				if (hashes[i] != 0)
				{
					target.Play(hashes[i], i, times[i]);
				}
			}
			for (int j = 0; j < values.Length; j++)
			{
				AnimatorControllerParameter animatorControllerParameter = parameters[j];
				if (animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
				{
					target.SetBool(animatorControllerParameter.nameHash, (bool)values[j]);
				}
				else if (animatorControllerParameter.type == AnimatorControllerParameterType.Int)
				{
					target.SetInteger(animatorControllerParameter.nameHash, (int)values[j]);
				}
				else if (animatorControllerParameter.type == AnimatorControllerParameterType.Float)
				{
					target.SetFloat(animatorControllerParameter.nameHash, (float)values[j]);
				}
				else
				{
					target.ResetTrigger(animatorControllerParameter.nameHash);
				}
			}
		}
	}

	private sealed class Snapshot
	{
		private readonly List<ObjectState> objects = new List<ObjectState>();

		private readonly List<ScriptState> scripts = new List<ScriptState>();

		private readonly List<RendererState> renderers = new List<RendererState>();

		private readonly List<AudioState> audio = new List<AudioState>();

		private readonly List<AgentState> agents = new List<AgentState>();

		private readonly List<AnimatorState> animators = new List<AnimatorState>();

		private readonly List<Action> componentRestores = new List<Action>();

		private readonly UnityEngine.Random.State random = UnityEngine.Random.state;

		private readonly Color ambient = RenderSettings.ambientLight;

		private readonly Material skybox = RenderSettings.skybox;

		public void Read(Transform target)
		{
			objects.Add(new ObjectState(target));
			MonoBehaviour[] components = target.GetComponents<MonoBehaviour>();
			foreach (MonoBehaviour script in components)
			{
				if (!(script != null) || !nativeTypes.Contains(script.GetType().Name))
				{
					continue;
				}
				scripts.Add(new ScriptState(script));
				bool enabled = script.enabled;
				componentRestores.Add(delegate
				{
					if (script != null)
					{
						script.enabled = enabled;
					}
				});
			}
			Renderer[] components2 = target.GetComponents<Renderer>();
			foreach (Renderer value4 in components2)
			{
				renderers.Add(new RendererState(value4));
			}
			Collider[] components3 = target.GetComponents<Collider>();
			foreach (Collider c in components3)
			{
				bool enabled2 = c.enabled;
				componentRestores.Add(delegate
				{
					if (c != null)
					{
						c.enabled = enabled2;
					}
				});
			}
			Canvas[] components4 = target.GetComponents<Canvas>();
			foreach (Canvas c2 in components4)
			{
				bool enabled3 = c2.enabled;
				componentRestores.Add(delegate
				{
					if (c2 != null)
					{
						c2.enabled = enabled3;
					}
				});
			}
			AudioSource[] components5 = target.GetComponents<AudioSource>();
			foreach (AudioSource value5 in components5)
			{
				audio.Add(new AudioState(value5));
			}
			NavMeshAgent[] components6 = target.GetComponents<NavMeshAgent>();
			foreach (NavMeshAgent value6 in components6)
			{
				agents.Add(new AgentState(value6));
			}
			Animator[] components7 = target.GetComponents<Animator>();
			foreach (Animator animator in components7)
			{
				animators.Add(new AnimatorState(animator));
				bool enabled4 = animator.enabled;
				componentRestores.Add(delegate
				{
					if (animator != null)
					{
						animator.enabled = enabled4;
					}
				});
			}
			NavMeshObstacle[] components8 = target.GetComponents<NavMeshObstacle>();
			foreach (NavMeshObstacle obstacle in components8)
			{
				bool enabled5 = obstacle.enabled;
				componentRestores.Add(delegate
				{
					if (obstacle != null)
					{
						obstacle.enabled = enabled5;
					}
				});
			}
			TMP_Text[] components9 = target.GetComponents<TMP_Text>();
			foreach (TMP_Text text in components9)
			{
				string value = text.text;
				componentRestores.Add(delegate
				{
					if (text != null)
					{
						text.text = value;
					}
				});
			}
			Text[] components10 = target.GetComponents<Text>();
			foreach (Text text2 in components10)
			{
				string value2 = text2.text;
				componentRestores.Add(delegate
				{
					if (text2 != null)
					{
						text2.text = value2;
					}
				});
			}
			RawImage[] components11 = target.GetComponents<RawImage>();
			foreach (RawImage image in components11)
			{
				Texture texture = image.texture;
				componentRestores.Add(delegate
				{
					if (image != null)
					{
						image.texture = texture;
					}
				});
			}
			Image[] components12 = target.GetComponents<Image>();
			foreach (Image image2 in components12)
			{
				Sprite sprite = image2.sprite;
				componentRestores.Add(delegate
				{
					if (image2 != null)
					{
						image2.sprite = sprite;
					}
				});
			}
			Slider[] components13 = target.GetComponents<Slider>();
			foreach (Slider slider in components13)
			{
				float value3 = slider.value;
				componentRestores.Add(delegate
				{
					if (slider != null)
					{
						slider.SetValueWithoutNotify(value3);
					}
				});
			}
			Rigidbody[] components14 = target.GetComponents<Rigidbody>();
			foreach (Rigidbody body in components14)
			{
				Vector3 v = body.velocity;
				Vector3 angular = body.angularVelocity;
				componentRestores.Add(delegate
				{
					if (body != null && !body.isKinematic)
					{
						body.velocity = v;
						body.angularVelocity = angular;
					}
				});
			}
			Camera[] components15 = target.GetComponents<Camera>();
			foreach (Camera camera in components15)
			{
				float near = camera.nearClipPlane;
				float far = camera.farClipPlane;
				float fov = camera.fieldOfView;
				int mask = camera.cullingMask;
				componentRestores.Add(delegate
				{
					if (camera != null)
					{
						camera.nearClipPlane = near;
						camera.farClipPlane = far;
						camera.fieldOfView = fov;
						camera.cullingMask = mask;
					}
				});
			}
		}

		public void Apply()
		{
			foreach (AgentState agent in agents)
			{
				if (agent.target != null)
				{
					agent.target.enabled = false;
				}
			}
			foreach (ObjectState @object in objects)
			{
				if (@object.target != null && @object.target.gameObject.activeSelf != @object.active)
				{
					@object.target.gameObject.SetActive(@object.active);
				}
			}
			foreach (Action componentRestore in componentRestores)
			{
				componentRestore();
			}
			foreach (ObjectState object2 in objects)
			{
				if (object2.target != null)
				{
					object2.target.localPosition = object2.position;
					object2.target.localRotation = object2.rotation;
					object2.target.localScale = object2.scale;
				}
			}
			foreach (ScriptState script in scripts)
			{
				script.Apply();
			}
			foreach (RendererState renderer in renderers)
			{
				renderer.Apply();
			}
			foreach (AnimatorState animator in animators)
			{
				animator.Apply();
			}
			foreach (AgentState agent2 in agents)
			{
				agent2.Apply();
			}
			foreach (AudioState item in audio)
			{
				item.Apply();
			}
			RenderSettings.ambientLight = ambient;
			RenderSettings.skybox = skybox;
			UnityEngine.Random.state = random;
			Physics.SyncTransforms();
		}
	}

	private MinecraftIntegrationManager manager;

	private readonly List<Transform> originalObjects = new List<Transform>();

	private readonly HashSet<int> originalIds = new HashSet<int>();

	private readonly Dictionary<GameObject, bool> transientOwners = new Dictionary<GameObject, bool>();

	private Snapshot baldi;

	private Snapshot minecraft;

	private MinecraftPhysics minecraftSimulation;

	private Vector3 initialMinecraftFeet;

	private float minecraftPitch;

	private static readonly Dictionary<Type, FieldInfo[]> fields = new Dictionary<Type, FieldInfo[]>();

	private static readonly HashSet<string> nativeTypes = new HashSet<string>(StringComparer.Ordinal)
	{
		"GameControllerScript", "PlayerScript", "PlayerMovement", "CameraScript", "CameraScript_Simple", "BaldiScript", "PrincipalScript", "PlaytimeScript", "BullyScript", "FirstPrizeScript",
		"FirstPrizeSpriteScript", "SweepScript", "CraftersScript", "CraftersTriggerScript", "HuggingScript", "AILocationSelectorScript", "DoorScript", "SwingingDoorScript", "EntranceScript", "ExitTriggerScript",
		"NearExitTriggerScript", "NotebookScript", "EndlessNotebookScript", "PickupScript", "PickupAnimationScript", "QuarterSpawnScript", "TapePlayerScript", "BsodaSparyScript", "BsodaEffectScript", "AlarmClockScript",
		"FacultyTriggerScript", "JumpRopeScript", "DetentionTextScript", "AudioQueueScript", "AmbienceScript", "Billboard", "NeedMoreScript"
	};

	public bool Initialized => baldi != null;

	public int NativeObjectCount => originalObjects.Count;

	public int TransitionCount { get; private set; }

	public Vector3 MinecraftEntryFeet
	{
		get
		{
			if (minecraftSimulation == null)
			{
				return initialMinecraftFeet;
			}
			return manager.minecraftController.ToWorld(minecraftSimulation.position);
		}
	}

	public void Initialize(MinecraftIntegrationManager owner)
	{
		if (Initialized)
		{
			return;
		}
		manager = owner;
		CharacterController component = GetComponent<CharacterController>();
		initialMinecraftFeet = base.transform.position;
		initialMinecraftFeet.y += component.center.y * base.transform.lossyScale.y - component.height * base.transform.lossyScale.y * 0.5f;
		GameObject[] rootGameObjects = base.gameObject.scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			Transform[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				if (!IsMinecraftObject(transform))
				{
					originalObjects.Add(transform);
					originalIds.Add(transform.GetInstanceID());
				}
			}
		}
		baldi = (minecraft = Read(minecraftMode: false));
	}

	private bool IsMinecraftObject(Transform target)
	{
		MinecraftPlayerStats component = manager.GetComponent<MinecraftPlayerStats>();
		if (component != null && component.minecraftCanvas != null && target.IsChildOf(component.minecraftCanvas.transform))
		{
			return true;
		}
		Transform transform = target;
		while (transform != null)
		{
			if (transform.name.StartsWith("Minecraft", StringComparison.Ordinal) || transform.GetComponent<MinecraftCamera>() != null || transform.GetComponent<MinecraftBodyProxy>() != null || transform.GetComponent<MinecraftPlacedBlock>() != null)
			{
				return true;
			}
			MinecraftNpcHealth component2 = transform.GetComponent<MinecraftNpcHealth>();
			if (component2 != null && component2.IsRuntimeSpawned)
			{
				return true;
			}
			transform = transform.parent;
		}
		return false;
	}

	public void Capture(bool minecraftMode)
	{
		if (!Initialized)
		{
			Initialize(GetComponent<MinecraftIntegrationManager>());
		}
		DiscoverTransients(minecraftMode);
		Snapshot snapshot = Read(minecraftMode);
		if (minecraftMode)
		{
			minecraft = snapshot;
			minecraftSimulation = manager.minecraftController.Simulation;
			MinecraftCamera component = manager.minecraftCamera.GetComponent<MinecraftCamera>();
			minecraftPitch = ((component != null) ? component.xRotation : 0f);
			{
				foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
				{
					if (item != null)
					{
						item.CaptureUniverseMotion();
					}
				}
				return;
			}
		}
		baldi = snapshot;
	}

	public void Restore(bool minecraftMode)
	{
		if (!Initialized)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, bool> transientOwner in transientOwners)
		{
			if (transientOwner.Key != null && transientOwner.Value != minecraftMode)
			{
				transientOwner.Key.SetActive(value: false);
			}
		}
		(minecraftMode ? minecraft : baldi).Apply();
		if (minecraftMode)
		{
			if (minecraftSimulation == null)
			{
				CharacterController component = GetComponent<CharacterController>();
				Vector3 position = base.transform.position;
				position.y += component.center.y * base.transform.lossyScale.y - component.height * base.transform.lossyScale.y * 0.5f;
				manager.minecraftController.Teleport(position);
			}
			else
			{
				manager.minecraftController.RestoreUniverseSimulation(minecraftSimulation);
			}
			foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
			{
				if (item != null)
				{
					item.RestoreUniverseMotion();
				}
			}
			MinecraftCamera component2 = manager.minecraftCamera.GetComponent<MinecraftCamera>();
			if (component2 != null)
			{
				component2.SyncRotation(minecraftPitch);
				component2.SnapToTarget();
			}
		}
		else
		{
			manager.BaldiPlayer?.SyncModeRotation();
		}
		int transitionCount = TransitionCount + 1;
		TransitionCount = transitionCount;
	}

	private void DiscoverTransients(bool minecraftMode)
	{
		BsodaSparyScript[] array = UnityEngine.Object.FindObjectsOfType<BsodaSparyScript>(includeInactive: true);
		foreach (BsodaSparyScript bsodaSparyScript in array)
		{
			RegisterTransient(bsodaSparyScript.gameObject, minecraftMode);
		}
		AlarmClockScript[] array2 = UnityEngine.Object.FindObjectsOfType<AlarmClockScript>(includeInactive: true);
		foreach (AlarmClockScript alarmClockScript in array2)
		{
			RegisterTransient(alarmClockScript.gameObject, minecraftMode);
		}
	}

	private void RegisterTransient(GameObject root, bool minecraftMode)
	{
		if (root.scene == base.gameObject.scene && !originalIds.Contains(root.transform.GetInstanceID()) && !transientOwners.ContainsKey(root))
		{
			transientOwners.Add(root, minecraftMode);
		}
	}

	private Snapshot Read(bool minecraftMode)
	{
		Snapshot snapshot = new Snapshot();
		foreach (Transform originalObject in originalObjects)
		{
			if (originalObject != null)
			{
				snapshot.Read(originalObject);
			}
		}
		foreach (KeyValuePair<GameObject, bool> transientOwner in transientOwners)
		{
			if (transientOwner.Key != null && transientOwner.Value == minecraftMode)
			{
				Transform[] componentsInChildren = transientOwner.Key.GetComponentsInChildren<Transform>(includeInactive: true);
				foreach (Transform target in componentsInChildren)
				{
					snapshot.Read(target);
				}
			}
		}
		return snapshot;
	}

	public static bool IsCurrent(bool minecraftMode)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		return (instance != null && instance.isMinecraftMode) == minecraftMode;
	}

	private static FieldInfo[] SavedFields(Type type)
	{
		if (fields.TryGetValue(type, out var value))
		{
			return value;
		}
		List<FieldInfo> list = new List<FieldInfo>();
		Type type2 = type;
		while (type2 != null && type2 != typeof(MonoBehaviour))
		{
			FieldInfo[] array = type2.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in array)
			{
				Type fieldType = fieldInfo.FieldType;
				if (!fieldInfo.IsInitOnly && !fieldInfo.IsLiteral && !(fieldInfo.Name == "isMinecraftMode") && (fieldType.IsPrimitive || fieldType.IsEnum || fieldType.IsValueType || fieldType == typeof(string) || fieldType.IsArray))
				{
					list.Add(fieldInfo);
				}
			}
			type2 = type2.BaseType;
		}
		value = list.ToArray();
		fields.Add(type, value);
		return value;
	}

	private static object Copy(object value)
	{
		if (!(value is Array array))
		{
			return value;
		}
		return array.Clone();
	}
}
