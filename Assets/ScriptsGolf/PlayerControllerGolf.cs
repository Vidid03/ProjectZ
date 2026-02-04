using DG.Tweening;
using MoreMountains.Feedbacks;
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

	public GameObject palo;
	public Animator anim;
	float a = 1;
	public MMF_Player shootEffect;

	public PredictDirection predict;

	[Header("Configuración de Oscilación")]
	public float swingAngleRange = 15f; // Rango de grados (+15/-15)
	public float swingSpeed = 2f;      // Velocidad de la oscilación

	// Variable para guardar el ángulo actual y que el disparo coincida con la visualización
	private float currentVisualAngle = 0f;
	void Update()
	{
		// 1. Detectar inicio del clic sobre la bola
		if (Input.GetMouseButtonDown(0) && ball.CanShoot() && !isDragging)
		{
			CheckIfTouchingBall();

		}

		// 2. Procesar el arrastre
		if (isDragging && Input.GetMouseButton(0))
		{
			CalculateDrag();
			CalculatePredict();
		}

		// 3. Soltar y disparar
		if (Input.GetMouseButtonUp(0) && isDragging && ball.CanShoot())
		{
			anim.CrossFade("Swing1", 0.1f);

			Invoke("Shoot", 0.1f);
		}

		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			ball.ResetPos();
		}

		if(ball.CanShoot())
		{
			palo.SetActive(true);
		}
		else
		{
			palo.SetActive(false);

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


		// En lugar de la asignación directa:
		float smoothBlend = Mathf.Lerp(anim.GetFloat("Blend"), currentForcePercent, Time.deltaTime * 10f);
		anim.SetFloat("Blend", smoothBlend);
	}
	void CalculatePredict()
	{
		Vector3 direction = cameraTransform.forward;
		direction.y = 0;
		direction.Normalize();

		// 1. Calculamos la oscilación: PingPong va de 0 a (swingAngleRange * 2)
		// Luego restamos swingAngleRange para que el rango sea de -15 a +15
		currentVisualAngle = Mathf.PingPong(Time.time * swingSpeed * 50f, swingAngleRange * 2f) - swingAngleRange;

		// 2. Aplicamos la rotación a la dirección base
		Quaternion rotation = Quaternion.Euler(0, currentVisualAngle, 0);
		Vector3 finalDirection = rotation * direction;

		// 3. Mostramos la predicción con la dirección ya rotada
		predict.ShowPredict(finalDirection, currentForcePercent);
	}

	void Shoot()
	{
		if (currentForcePercent > 0.05f)
		{
			Vector3 direction = cameraTransform.forward;
			direction.y = 0;
			direction.Normalize();

			// USAMOS EL MISMO ÁNGULO QUE SE VEÍA EN EL PREDICT
			// Aplicamos la rotación calculada en el último frame del arrastre
			Quaternion rotation = Quaternion.Euler(0, currentVisualAngle, 0);
			Vector3 finalDirection = rotation * direction;

			float finalForce = Mathf.Pow(currentForcePercent, 1.25f) * maxForce;

			shootEffect.PlayFeedbacks();
			ball.AddImpulse(finalDirection, finalForce);
		}

		isDragging = false;
		currentForcePercent = 0;
		currentVisualAngle = 0; // Resetear ángulo
		predict.EndPredict();
	}



}