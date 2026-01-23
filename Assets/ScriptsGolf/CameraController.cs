using UnityEngine;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
	[Header("Referencias")]
	public CinemachineCamera vcam;
	public Camera mainCamera; // Asigna la cámara principal aquí

	[Header("Configuración")]
	public float sensitivity = 0.5f;
	public string ignoreTag = "BallTarget";

	private CinemachineOrbitalFollow orbitalFollow;
	private bool canRotate = false;

	void Start()
	{
		if (vcam != null)
			orbitalFollow = vcam.GetComponent<CinemachineOrbitalFollow>();

		if (mainCamera == null)
			mainCamera = Camera.main;
	}

	void Update()
	{
		if (orbitalFollow == null) return;

		// 1. Detectamos el inicio del clic o toque
		if (Input.GetMouseButtonDown(0))
		{
			CheckIfCanRotate();
		}

		// 2. Si el clic se mantiene y el inicio fue válido, rotamos
		if (Input.GetMouseButton(0) && canRotate)
		{
			float inputX = 0;

			if (Input.touchCount > 0)
				inputX = Input.GetTouch(0).deltaPosition.x * sensitivity;
			else
				inputX = Input.GetAxis("Mouse X") * sensitivity * 15f;

			orbitalFollow.HorizontalAxis.Value += inputX;
		}

		// 3. Al soltar, reseteamos el permiso
		if (Input.GetMouseButtonUp(0))
		{
			canRotate = false;
		}
	}

	void CheckIfCanRotate()
	{
		// Lanzamos un rayo desde la posición del puntero
		Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
		RaycastHit hit;

		if (Physics.Raycast(ray, out hit))
		{
			// Si golpeamos algo con el Tag prohibido, no permitimos rotar
			if (hit.collider.CompareTag(ignoreTag))
			{
				canRotate = false;
				return;
			}
		}

		// Si no golpeamos nada o no era el trigger, permitimos rotar
		canRotate = true;
	}
}