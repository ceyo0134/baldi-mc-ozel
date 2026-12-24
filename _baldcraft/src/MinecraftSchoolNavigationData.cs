using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(-3000)]
[DisallowMultipleComponent]
public sealed class MinecraftSchoolNavigationData : MonoBehaviour
{
	public NavMeshData navigation;

	private static MinecraftSchoolNavigationData current;

	public static bool IsAvailable
	{
		get
		{
			if (current != null && current.isActiveAndEnabled)
			{
				return current.navigation != null;
			}
			return false;
		}
	}

	private void OnEnable()
	{
		if (navigation != null)
		{
			current = this;
		}
	}

	private void OnDisable()
	{
		if (current == this)
		{
			current = null;
		}
	}
}
