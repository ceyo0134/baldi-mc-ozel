using UnityEngine;

public sealed class MinecraftMinecart : MonoBehaviour
{
	public MinecraftRails Owner;

	public MinecraftRails.Cart Data;

	public Vector3 FeetPosition
	{
		get
		{
			if (!(Owner != null) || Data == null)
			{
				return Vector3.zero;
			}
			return base.transform.position;
		}
	}
}
