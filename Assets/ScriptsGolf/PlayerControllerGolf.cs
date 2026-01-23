using UnityEngine;

public class PlayerControllerGolf : MonoBehaviour
{
	[Header("Configuración de Fuerza")]
	public float maxForce = 50f;
	[Range(0.1f, 1.0f)]
	public float maxDragDistancePercent = 0.3f; // 30% de la pantalla para fuerza máxima

	[Header("Referencias")]
	public BallPhysics ball;
	public Transform cameraTransform;
	public string ballTag = "BallTrigger";

	private Vector2 startTouchPos;
	private bool isDragging = false;
	private float currentForcePercent = 0f;

	void Update()
	{
		// 1. Detectar inicio del clic sobre la bola
		if (Input.GetMouseButtonDown(0))
		{
			CheckIfTouchingBall();
		}

		// 2. Procesar el arrastre
		if (isDragging && Input.GetMouseButton(0))
		{
			CalculateDrag();
		}

		// 3. Soltar y disparar
		if (Input.GetMouseButtonUp(0) && isDragging)
		{
			Shoot();
		}
	}

	void CheckIfTouchingBall()
	{
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		if (Physics.Raycast(ray, out RaycastHit hit))
		{
			if (hit.collider.CompareTag(ballTag))
			{
				startTouchPos = Input.mousePosition;
				isDragging = true;
			}
		}
	}

	void CalculateDrag()
	{
		Vector2 currentTouchPos = Input.mousePosition;

		// Calculamos cuánto ha bajado el dedo respecto al punto inicial
		// Si el valor es negativo (hacia arriba), lo fijamos en 0
		float verticalDelta = startTouchPos.y - currentTouchPos.y;
		verticalDelta = Mathf.Max(0, verticalDelta);

		// Convertir a porcentaje basado en la altura de la pantalla
		float screenHeight = Screen.height;
		float dragDistance = verticalDelta / screenHeight;

		// Normalizamos el porcentaje (0 a 1) basado en nuestro límite máximo
		currentForcePercent = Mathf.Clamp01(dragDistance / maxDragDistancePercent);

		// Opcional: Debug para ver la fuerza en consola
		// Debug.Log($"Potencia: {currentForcePercent * 100}%");
	}

	void Shoot()
	{
		if (currentForcePercent > 0.05f)
		{
			// 1. Obtenemos la dirección hacia donde mira la cámara
			Vector3 direction = cameraTransform.forward;

			// 2. IMPORTANTE: Forzamos que la dirección sea puramente horizontal
			// Ignoramos la inclinación vertical de la cámara por completo
			direction.y = 0;
			direction.Normalize();

			// 3. Aplicamos la fuerza
			float finalForce = currentForcePercent * maxForce;

			// Usamos ForceMode.VelocityChange si quieres un golpe seco sin importar la masa
			// O Impulse para un golpe físico estándar.
			ball.AddImpulse(direction, finalForce);

			// OPCIONAL: Si la bola se queda "pegada" al suelo por fricción, 
			// puedes darle un mini impulso hacia arriba (0.05f) para despegarla
			//ballRb.AddForce(Vector3.up * 1f, ForceMode.Impulse); 
		}

		isDragging = false;
		currentForcePercent = 0;
	}
}