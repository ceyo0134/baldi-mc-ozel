using UnityEngine;

public class Billboard : MonoBehaviour
{
	private void LateUpdate()
	{
		if (Camera.main != null)
		{
			base.transform.LookAt(base.transform.position + Camera.main.transform.rotation * Vector3.forward);
		}
	}
}
