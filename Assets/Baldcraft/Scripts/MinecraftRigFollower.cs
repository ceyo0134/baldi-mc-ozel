using UnityEngine;

public class MinecraftRigFollower : MonoBehaviour
{
	public Transform target;

	private CharacterController cc;

	private void LateUpdate()
	{
		if (!(target != null))
		{
			return;
		}
		MinecraftPlayerController component = target.GetComponent<MinecraftPlayerController>();
		if (component != null && component.isActive)
		{
			base.transform.position = component.RenderPosition;
			base.transform.rotation = target.rotation;
			return;
		}
		if (cc == null)
		{
			cc = target.GetComponent<CharacterController>();
		}
		float num = 0f;
		if (cc != null)
		{
			float num2 = target.position.y + cc.center.y * target.localScale.y;
			float num3 = cc.height * target.localScale.y;
			float num4 = num2 - num3 / 2f;
			num = target.position.y - num4;
		}
		base.transform.position = new Vector3(target.position.x, target.position.y - num, target.position.z);
		base.transform.rotation = target.rotation;
	}
}
