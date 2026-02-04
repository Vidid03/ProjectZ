using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class BallPhysics : MonoBehaviour
{
	[Header("Configuración Vertical (Y)")]
	public float gravity = -20f;
	public float bouncinessY = 0.6f;
	public float minBounceVelocityY = 1.0f;
	public float hoverHeight = 0.1f;

	[Header("Configuración Horizontal (XZ)")]
	public float bouncinessXZ = 0.75f;
	public float groundFriction = 2f;
	public float wallDetectionMargin = 0.2f; // Radio de la bola + un pequeño margen

	[Header("Capas")]
	public LayerMask groundLayer;
	public LayerMask wallLayer;

	[Header("Estado")]
	public Vector3 velocity;
	public bool isGrounded;
	Vector3 currentGroundNormal;

	bool stopOfset = false;
	bool shoot = false;

	Vector3 savedPos;

	public bool quieto = false;

	public GameObject predict;

	bool delay = false;

	public bool end = false;
	private void Start()
	{
		savedPos = transform.position;

	}
	void Update()
	{
		if(end)
		{
			return;
		}

        if (quieto)
        {
			predict.SetActive(true);
			return; 
        }
		predict.SetActive(false);

		// Separamos el procesamiento en dos etapas limpias
		ApplyHorizontalPhysics();
		ApplyVerticalPhysics();


		if (!quieto)
		{
			transform.position += velocity * Time.deltaTime;
		}

		if (!quieto && velocity.magnitude <= 0.01f && !delay)
		{
			//Invoke("ResetShoot", 0.01f);
			delay = true;
			Invoke("ResetShoot", 0.15f);
			Invoke("Delay", 0.15f);

		}

	}

	void Delay()
	{
		delay = false;
	}
	void ResetShoot()
	{
		if (!quieto && velocity.magnitude <= 0.01f)
		{
			velocity = Vector3.zero;
			savedPos = transform.position;
			quieto = true;

			RaycastHit hit;
			isGrounded = Physics.Raycast(transform.position + (Vector3.up * 0.05f), Vector3.down, out hit, 0.1f, groundLayer, QueryTriggerInteraction.Ignore);
			if (isGrounded)
			{
				this.transform.position = new Vector3(transform.position.x, hit.point.y + (0.0425f) ,transform.position.z);

			}



			shoot = false;
		}
	}

	private void ApplyVerticalPhysics()
	{
		// 1. Raycast adaptativo hacia abajo
		float rayLength = hoverHeight + Mathf.Max(0, -velocity.y * Time.deltaTime);
		RaycastHit hit;
		isGrounded = Physics.Raycast(transform.position + (Vector3.up*0.05f), Vector3.down, out hit, rayLength, groundLayer, QueryTriggerInteraction.Ignore);


		if (isGrounded)
		{
			currentGroundNormal = hit.normal;
			// Ajuste de altura (Hover)

			//if(velocity.y <= 0)
			//{
			//	if (!stopOfset)
			//	{
			//		transform.position = new Vector3(transform.position.x, hit.point.y + hoverHeight-0.1f, transform.position.z);

			//	}
			//}

			//if (velocity.x == 0 && velocity.z == 0)
			//	velocity.y = 0;
			float heightError = hoverHeight - hit.distance;

			if (heightError > 0 || velocity.y < 0)
			{
				// Configuramos la dureza del muelle y la amortiguación
				// Puedes sacar estas variables al Inspector para ajustarlas (Recomendado: Spring 100-500, Damper 10-50)
				float springStrength = 200f;
				float damperStrength = 20f;

				// Calculamos cuánta velocidad tiene la bola en el eje de la normal
				float velAlongNormal = Vector3.Dot(velocity, currentGroundNormal);

				// Fórmula: (Error * Fuerza) - (Velocidad en ese eje * Amortiguación)
				float liftForce = (heightError * springStrength) - (velAlongNormal * damperStrength);

				// Aplicamos la fuerza a la velocidad (multiplicada por la normal para que siempre sea hacia afuera del suelo)
				velocity += currentGroundNormal * liftForce * Time.deltaTime;
			}

			// --- Tu lógica de gravedad en pendiente ---
			if (velocity.x == 0 && velocity.z == 0)
			{
				// Si está quieta en plano, matamos la velocidad residual
				if (currentGroundNormal.y > 0.99f) velocity.y = 0;
			}




			Vector3 grav = Vector3.ProjectOnPlane(new Vector3(0,gravity,0), hit.normal);

			velocity += grav * Time.deltaTime;
		}
		else
		{
			// Gravedad en el aire
			velocity.y += gravity * Time.deltaTime;
		}
	}

	float lastTime = 0;
	private void ApplyHorizontalPhysics()
	{
		RaycastHit hit2;

		bool hasHit2 = Physics.Raycast(transform.position, -transform.up, out hit2, 0.175f, groundLayer, QueryTriggerInteraction.Ignore);

		if(hasHit2)
		{
			lastTime = Time.time;
			this.transform.up = hit2.normal;


		}
		else
		{
			if(Time.time - lastTime > 0.5f)
			{
				this.transform.up = Vector3.up;

			}
		}



		// 1. Extraer dirección horizontal y velocidad
		Vector3 horizontalVel = velocity; // Simplificado: ya usas el vector completo después
		float horizontalSpeed = horizontalVel.magnitude;

		if (horizontalSpeed > 0.01f)
		{
			Vector3 horizontalDir = horizontalVel.normalized;

			// 2. Cálculo del Origen y Distancia (Calculados una vez para el Raycast y el DrawLine)
			Vector3 rayOrigin = (transform.position + velocity * Time.deltaTime) - (transform.up * 0.037f) - (horizontalDir * 0.025f);
			float detectionDist = wallDetectionMargin + (horizontalSpeed/2 * Time.deltaTime);

			// --- DIBUJO DEL RAYCAST ---
			// Verde si no toca nada, Rojo si detecta colisión
			RaycastHit hit;
			bool hasHit = Physics.Raycast(rayOrigin, horizontalDir, out hit, detectionDist, wallLayer, QueryTriggerInteraction.Ignore);

			Debug.DrawRay(rayOrigin, horizontalDir * detectionDist, hasHit ? Color.red : Color.green);

			if (hasHit)
			{
				float tiltDot = Vector3.Dot(velocity.normalized, hit.normal);
				Vector3 reflectedVelocity = Vector3.zero;

				if (Mathf.Abs(hit.normal.y) <= 0.05f)
				{
					float y = velocity.y;
					reflectedVelocity = Vector3.Reflect(velocity, hit.normal);
					reflectedVelocity *= bouncinessXZ * Mathf.Max(0.6f, Mathf.Log(1 + tiltDot));
					reflectedVelocity.y = y;
				}
				else
				{
					if (tiltDot < -0.6f)
					{
						float y = velocity.y;
						reflectedVelocity = Vector3.Reflect(velocity, hit.normal);
						reflectedVelocity *= bouncinessXZ * 0.35f;
						if(y > - 2)
						reflectedVelocity.y = y;
					}
					else
					{
						reflectedVelocity = Vector3.ProjectOnPlane(velocity, hit.normal);
					}
				}

				velocity = reflectedVelocity;

				// Dibujamos la Normal de la pared en azul cuando chocamos
				Debug.DrawRay(hit.point, hit.normal * 0.5f, Color.blue, 0.5f);
			}
			else if (isGrounded)
			{
				// FRICCIÓN CORREGIDA (Sobre magnitud total)
				float speed = velocity.magnitude;
				if (speed > 0)
				{
					float newSpeed = Mathf.MoveTowards(speed, 0, groundFriction * Time.deltaTime);
					velocity = velocity.normalized * newSpeed;
				}
			}
		}
		else
		{
			velocity.x = 0;
			velocity.z = 0;
		}
	}
	void StopDelay()
	{

		stopOfset = false;

	}
	public void AddImpulse(Vector3 direction, float force)
	{
		quieto = false;
		shoot = true;
		stopOfset = true;
		Invoke("StopDelay", 0.05f);
		// Sumamos directamente a la velocidad actual
		// V = V0 + (Dir * F)

		velocity += direction.normalized * force;

	}

	public void AddVelocity(Vector3 direction, float force)
	{
		velocity += direction.normalized * force;

	}
	/// <summary>
	/// Detiene la bola por completo de forma instantánea.
	/// </summary>
	public void StopBall()
	{
		velocity = Vector3.zero;
	}

	/// <summary>
	/// Permite cambiar la velocidad directamente (útil para teletransportes o efectos especiales).
	/// </summary>
	public void SetVelocity(Vector3 newVelocity)
	{
		velocity = newVelocity;
	}

	public bool CanShoot()
	{
		return velocity.magnitude <= 0.1f && !shoot;
	}

	public void ResetPos()
	{
		shoot = false;
		quieto = true;
		transform.position = savedPos;
		velocity = Vector3.zero;
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Die"))
		{
			ResetPos();
		}
	}
}