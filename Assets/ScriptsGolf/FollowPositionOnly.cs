using UnityEngine;

public class FollowPositionOnly : MonoBehaviour
{
	public Transform target; // Arrastra aquí la pelota de golf

	void LateUpdate()
	{
		if (target != null)
		{
			// Solo copiamos la posición, la rotación se queda quieta
			transform.position = target.position;
		}
	}
}