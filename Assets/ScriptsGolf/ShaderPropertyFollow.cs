using UnityEngine;

[ExecuteInEditMode]
public class ShaderPropertyFollow : MonoBehaviour
{
	public Transform player;
	public Material wallMaterial;
	private Camera cam;

	void Start()
	{
		cam = Camera.main;
	}

	void Update()
	{
		if (player != null && wallMaterial != null && cam != null)
		{
			// Convertimos la posición 3D del jugador a un punto 0-1 en la pantalla
			Vector3 screenPoint = cam.WorldToViewportPoint(player.position);

			// Pasamos ese Vector2 al shader
			wallMaterial.SetVector("_PlayerScreenPos", new Vector3(screenPoint.x, screenPoint.y, screenPoint.z));
		}
	}
}