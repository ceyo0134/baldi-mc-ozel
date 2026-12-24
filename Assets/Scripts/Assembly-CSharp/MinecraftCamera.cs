using System;
using SchoolMinecraft;
using UnityEngine;

[DefaultExecutionOrder(150)]
public class MinecraftCamera : MonoBehaviour
{
	public enum CameraPerspective
	{
		FirstPerson = 0,
		ThirdPersonBack = 1,
		ThirdPersonFront = 2
	}

	public Transform playerBody;

	public float mouseSensitivity = 2f;

	public float xRotation;

	public CameraPerspective currentPerspective;

	public float thirdPersonDistance = 4f;

	public LayerMask collisionMask = -1;

	public bool viewBobbing = true;

	public float sprintFovMultiplier = 1.15f;

	private MinecraftPlayerController controller;

	private MinecraftPlayerStats stats;

	private MinecraftIntegrationManager manager;

	private Transform model;

	private Transform hand;

	private Transform handProjection;

	private Camera cam;

	private float eye = 1.62f;

	private float oldEye = 1.62f;

	private float fov = 1f;

	private float oldFov = 1f;

	private float walk;

	private float oldWalk;

	private float bob;

	private float oldBob;

	private float xBob;

	private float oldXBob;

	private float yBob;

	private float oldYBob;

	private float javaYaw;

	private float lastUnityYaw;

	private float bodyYaw;

	private float oldBodyYaw;

	private float lookYaw;

	private float oldLookYaw;

	private DVec lastBodyPosition;

	private MinecraftCombat combat;

	private MinecraftDarknessView darkness;

	private bool initialized;

	private float baseFov = 70f;

	private readonly MinecraftCameraCollision cameraCollision = new MinecraftCameraCollision();

	public float RenderBodyYaw => Mathf.LerpAngle(oldBodyYaw, bodyYaw, (controller != null) ? controller.RenderAlpha : 1f);

	public float RenderLookYaw => Mathf.LerpAngle(oldLookYaw, lookYaw, (controller != null) ? controller.RenderAlpha : 1f);

	public Matrix4x4 FirstPersonMotion { get; private set; } = Matrix4x4.identity;

	private void Initialize()
	{
		if (initialized || playerBody == null)
		{
			return;
		}
		controller = playerBody.GetComponent<MinecraftPlayerController>();
		stats = playerBody.GetComponent<MinecraftPlayerStats>();
		manager = playerBody.GetComponent<MinecraftIntegrationManager>();
		combat = playerBody.GetComponent<MinecraftCombat>();
		cam = GetComponent<Camera>();
		baseFov = MinecraftOptions.FieldOfView;
		darkness = GetComponent<MinecraftDarknessView>();
		if (darkness == null)
		{
			darkness = base.gameObject.AddComponent<MinecraftDarknessView>();
		}
		darkness.Initialize(playerBody);
		MinecraftRigFollower minecraftRigFollower = UnityEngine.Object.FindObjectOfType<MinecraftRigFollower>();
		if (minecraftRigFollower != null)
		{
			model = minecraftRigFollower.transform.Find("MinecraftPlayerModel");
		}
		if (model == null)
		{
			GameObject gameObject = GameObject.Find("MinecraftRig");
			if (gameObject != null)
			{
				model = gameObject.transform.Find("MinecraftPlayerModel");
			}
		}
		hand = base.transform.Find("FirstPersonHand");
		if (hand != null)
		{
			handProjection = new GameObject("HandProjection").transform;
			handProjection.SetParent(base.transform, worldPositionStays: false);
			hand.SetParent(handProjection, worldPositionStays: false);
			hand.localScale = Vector3.one;
		}
		thirdPersonDistance = 4f;
		currentPerspective = CameraPerspective.FirstPerson;
		initialized = true;
		MinecraftFirstPersonRenderer.Ensure(this);
		ResetLookSway();
		UpdateVisibility();
	}

	private void OnEnable()
	{
		Initialize();
	}

	public void SyncRotation(float pitch)
	{
		xRotation = Mathf.Clamp(pitch, -90f, 90f);
	}

	private void Update()
	{
		Initialize();
		mouseSensitivity = MinecraftOptions.LookSensitivity;
		baseFov = MinecraftOptions.FieldOfView;
		viewBobbing = MinecraftVideoOptions.ViewBobbing;
		if (!(controller == null) && controller.isActive && !manager.InputBlocked)
		{
			if (MinecraftOptions.GetKeyDown("perspective"))
			{
				currentPerspective = (CameraPerspective)((int)(currentPerspective + 1) % 3);
				UpdateVisibility();
			}
			xRotation = Mathf.Clamp(xRotation - Input.GetAxis("Mouse Y") * mouseSensitivity * (float)((!MinecraftControlOptions.InvertMouse) ? 1 : (-1)), -90f, 90f);
			playerBody.Rotate(Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity, Space.World);
		}
	}

	private void UpdateVisibility()
	{
		bool flag = currentPerspective == CameraPerspective.FirstPerson;
		if (model != null)
		{
			model.gameObject.SetActive(!flag && (!(manager != null) || !manager.isSpectator));
		}
		if (hand != null)
		{
			hand.gameObject.SetActive(flag && (!(manager != null) || !manager.isSpectator));
		}
	}

	public void TickView()
	{
		Initialize();
		if (!(controller == null) && controller.Simulation != null)
		{
			darkness?.Tick();
			MinecraftPhysics simulation = controller.Simulation;
			oldBodyYaw = bodyYaw;
			oldLookYaw = lookYaw;
			lookYaw = playerBody.eulerAngles.y;
			DVec movement = simulation.position - lastBodyPosition;
			lastBodyPosition = simulation.position;
			bodyYaw = TickBodyYaw(bodyYaw, lookYaw, movement, controller.TickSwingProgress > 0f, combat != null && combat.IsBlocking);
			oldXBob = xBob;
			oldYBob = yBob;
			float y = playerBody.eulerAngles.y;
			javaYaw -= Mathf.DeltaAngle(lastUnityYaw, y);
			lastUnityYaw = y;
			xBob += (xRotation - xBob) * 0.5f;
			yBob += (javaYaw - yBob) * 0.5f;
			oldEye = eye;
			eye += (simulation.EyeHeight - eye) * 0.5f;
			oldFov = fov;
			float num = simulation.MovementSpeed / 0.1f;
			float num2 = (simulation.flying ? 1.1f : 1f) * ((num + 1f) / 2f);
			fov += (num2 - fov) * 0.5f;
			oldWalk = walk;
			walk += (float)Math.Sqrt(simulation.lastMovement.HorizontalSquared) * 0.6f;
			oldBob = bob;
			float num3 = ((simulation.onGround && stats != null && !stats.IsDead) ? Mathf.Min(0.1f, (float)Math.Sqrt(simulation.velocity.HorizontalSquared)) : 0f);
			bob += (num3 - bob) * 0.4f;
		}
	}

	private void LateUpdate()
	{
		if (initialized && !(controller == null) && controller.isActive && !manager.WorldPaused)
		{
			UpdateVisibility();
			Render(snap: false);
		}
	}

	private void Render(bool snap)
	{
		float unitsPerBlock = controller.unitsPerBlock;
		float num = (snap ? 1f : controller.RenderAlpha);
		Vector3 vector = (snap ? playerBody.position : controller.RenderPosition) + Vector3.up * Mathf.Lerp(oldEye, eye, num) * unitsPerBlock;
		Quaternion quaternion = playerBody.rotation * Quaternion.Euler(xRotation, 0f, 0f);
		bool flag = currentPerspective == CameraPerspective.FirstPerson;
		if (currentPerspective == CameraPerspective.ThirdPersonFront)
		{
			quaternion = playerBody.rotation * Quaternion.Euler(0f - xRotation, 180f, 0f);
		}
		cam.fieldOfView = baseFov * Mathf.Lerp(1f, Mathf.Lerp(oldFov, fov, num), MinecraftVideoOptions.FovEffects) * (controller.HeadUnderwater ? (3510f / 4095f) : 1f);
		float num2 = Mathf.Tan(cam.fieldOfView * (MathF.PI / 180f) * 0.5f);
		float num3 = Mathf.Sqrt(1f + num2 * num2 * (1f + cam.aspect * cam.aspect));
		float num4 = 0.1f * unitsPerBlock;
		cam.nearClipPlane = Mathf.Max(0.001f, Mathf.Min(0.05f * unitsPerBlock, num4 / num3));
		float backwardsWalk = BackwardsInterpolatedWalkDistance(oldWalk, walk, num);
		float amount = (viewBobbing ? Mathf.Lerp(oldBob, bob, num) : 0f);
		float hurtTilt = ((stats != null && stats.hurtTime > 0f) ? (14f * Mathf.Sin(Mathf.Pow(stats.hurtTime / 0.5f, 4f) * MathF.PI) * MinecraftVideoOptions.DamageTilt) : 0f);
		float num5 = javaYaw - Mathf.DeltaAngle(lastUnityYaw, playerBody.eulerAngles.y);
		FirstPersonMotion = (flag ? EvaluateFirstPersonMotion(backwardsWalk, amount, hurtTilt, xRotation - Mathf.Lerp(oldXBob, xBob, num), num5 - Mathf.Lerp(oldYBob, yBob, num)) : Matrix4x4.identity);
		if (!flag)
		{
			Vector3 vector2 = -(quaternion * Vector3.forward);
			MinecraftEntityWorld component = controller.GetComponent<MinecraftEntityWorld>();
			float num6 = (((object)component != null && component.IsRidingHappyGhast) ? 8f : thirdPersonDistance) * unitsPerBlock;
			vector += vector2 * num6;
		}
		Matrix4x4 inverse = EvaluateViewMotion(backwardsWalk, amount, hurtTilt).inverse;
		Vector3 vector3 = vector + quaternion * inverse.GetColumn(3) * unitsPerBlock;
		Vector3 vector4 = playerBody.position + Vector3.up * controller.EyeHeight * unitsPerBlock;
		Vector3 position = (manager.isSpectator ? vector3 : cameraCollision.Resolve(controller, vector4, vector3, num4, (collisionMask.value == 0) ? (-1) : collisionMask.value));
		base.transform.SetPositionAndRotation(position, quaternion * Quaternion.LookRotation(inverse.GetColumn(2), inverse.GetColumn(1)));
		if ((hand != null) & flag)
		{
			Matrix4x4 matrix4x = FirstPersonMotion * MinecraftHandPose.Evaluate(controller.swingProgress);
			hand.localPosition = matrix4x.GetColumn(3);
			hand.localRotation = Quaternion.LookRotation(matrix4x.GetColumn(2), matrix4x.GetColumn(1));
			float num7 = Mathf.Tan(cam.fieldOfView * (MathF.PI / 180f) / 2f) / Mathf.Tan(0.61086524f);
			handProjection.localScale = new Vector3(num7, num7, 1f);
		}
	}

	public Ray InteractionRay()
	{
		Initialize();
		return new Ray(playerBody.position + Vector3.up * controller.EyeHeight * controller.unitsPerBlock, playerBody.rotation * Quaternion.Euler(xRotation, 0f, 0f) * Vector3.forward);
	}

	public void SnapToTarget()
	{
		Initialize();
		if (!(controller == null))
		{
			eye = (oldEye = controller.EyeHeight);
			bob = (oldBob = 0f);
			walk = (oldWalk = 0f);
			fov = (oldFov = 1f);
			ResetLookSway();
			Render(snap: true);
		}
	}

	private void ResetLookSway()
	{
		lastUnityYaw = ((playerBody != null) ? playerBody.eulerAngles.y : 0f);
		javaYaw = (yBob = (oldYBob = 0f - lastUnityYaw));
		xBob = (oldXBob = xRotation);
		bodyYaw = (oldBodyYaw = (lookYaw = (oldLookYaw = lastUnityYaw)));
		lastBodyPosition = ((controller != null && controller.Simulation != null) ? controller.Simulation.position : default(DVec));
	}

	public static float TickBodyYaw(float body, float look, DVec movement, bool swinging, bool blocking)
	{
		float target = body;
		if (movement.HorizontalSquared > 0.002500000176951289)
		{
			float num = (float)Math.Atan2(movement.z, movement.x) * 57.29578f - 90f;
			float num2 = Mathf.Abs(Mathf.DeltaAngle(0f, 0f - look) - num);
			target = 0f - ((num2 > 95f && num2 < 265f) ? (num - 180f) : num);
		}
		if (swinging)
		{
			target = look;
		}
		body += Mathf.DeltaAngle(body, target) * 0.3f;
		float num3 = Mathf.DeltaAngle(body, look);
		float num4 = (blocking ? 15 : 50);
		if (Mathf.Abs(num3) > num4)
		{
			body += num3 - Mathf.Sign(num3) * num4;
		}
		return body;
	}

	public static Matrix4x4 EvaluateFirstPersonMotion(float backwardsWalk, float amount, float hurtTilt, float pitchDelta, float javaYawDelta)
	{
		return EvaluateViewMotion(backwardsWalk, amount, hurtTilt) * Matrix4x4.Rotate(Quaternion.AngleAxis((0f - pitchDelta) * 0.1f, Vector3.right)) * Matrix4x4.Rotate(Quaternion.AngleAxis((0f - javaYawDelta) * 0.1f, Vector3.up));
	}

	public static Matrix4x4 EvaluateViewMotion(float backwardsWalk, float amount, float hurtTilt)
	{
		float num = backwardsWalk * MathF.PI;
		Vector3 vector = new Vector3(MinecraftPhysics.Sin(num) * amount * 0.5f, 0f - Mathf.Abs(MinecraftPhysics.Cos(num) * amount), 0f);
		float angle = MinecraftPhysics.Sin(num) * amount * 3f;
		float num2 = Mathf.Abs(MinecraftPhysics.Cos(num - 0.2f) * amount) * 5f;
		return Matrix4x4.Rotate(Quaternion.AngleAxis(0f - hurtTilt, Vector3.forward)) * Matrix4x4.Translate(vector) * Matrix4x4.Rotate(Quaternion.AngleAxis(angle, Vector3.forward)) * Matrix4x4.Rotate(Quaternion.AngleAxis(0f - num2, Vector3.right));
	}

	public static float BackwardsInterpolatedWalkDistance(float previous, float current, float partial)
	{
		return 0f - (current + (current - previous) * partial);
	}
}
