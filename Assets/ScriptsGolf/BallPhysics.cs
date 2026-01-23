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
	private bool isGrounded;
	Vector3 currentGroundNormal;
	void Update()
	{

		// Separamos el procesamiento en dos etapas limpias
		ApplyVerticalPhysics();
		ApplyHorizontalPhysics();
		//CheckRamp();
		//UpRamp();
		// Aplicar movimiento final resultante de ambas lógicas
		transform.position += velocity * Time.deltaTime;
	}
	private void CheckRamp()
	{

		float rayLength = 0.075f;
		RaycastHit hit;
		if (!Physics.Raycast(transform.position, Vector3.down, out hit, rayLength, groundLayer))
			return;



		if (hit.normal.y < 0.99f)
		{
			// 1. Calcular dirección de caída
			Vector3 gravityDirection = Vector3.ProjectOnPlane(Vector3.down, hit.normal).normalized;

			// 2. Calcular intensidad
			float slopeStrength = Vector3.Dot(Vector3.down, gravityDirection);
			float gravityForce = Mathf.Abs(gravity) * slopeStrength*0.75f;

			// 3. Aplicar a la velocidad
			velocity += gravityDirection * gravityForce * Time.deltaTime;

			// --- VISUALIZACIÓN DEBUG ---
			// Dibujamos una línea azul que sale del centro de la bola hacia abajo de la rampa
			// La longitud de la línea escala con la fuerza que se está aplicando
			Debug.DrawLine(transform.position, transform.position + gravityDirection * (gravityForce * 0.5f), Color.blue);
        
			// Opcional: Dibujamos la Normal en amarillo para ver la inclinación detectada
			Debug.DrawLine(transform.position, transform.position + hit.normal, Color.yellow);
		}
	}

	private void UpRamp()
	{
		float detectionDist = 0.1f + (velocity.magnitude * Time.deltaTime);

		RaycastHit hit;
		if(!Physics.Raycast(transform.position - (this.transform.up*0.04f), velocity.normalized, out hit, detectionDist, groundLayer))
		{
			//if (!Physics.Raycast(transform.position, -Vector3.up, out hit, 0.055f, groundLayer))
			//{
			//	this.transform.up = hit.normal;


			//	return;
			//}

			return;
		}
		this.transform.up = hit.normal;

		// 2. Detectar si es subida o bajada
		// Usamos el Dot Product entre la dirección de movimiento y la nueva normal
		float tiltDot = Vector3.Dot(velocity.normalized, hit.normal);

		if (hit.normal == Vector3.up) 
		{ 
			return; 
		}
		// Si el Dot es negativo, significa que la normal "mira" hacia nosotros -> SUBIDA
		if (tiltDot < -0.05f && tiltDot > -0.65f)
		{
			// --- LÓGICA DE SUBIDA (Redirección de Energía) ---
			// En lugar de chocar, proyectamos la velocidad actual sobre la nueva normal
			// Esto inclina el vector hacia arriba manteniendo la magnitud (fuerza)
			float currentMagnitude = velocity.magnitude;
			velocity = (Vector3.ProjectOnPlane(velocity, hit.normal)).normalized * currentMagnitude;

		}
		else if (tiltDot > 0.01f)
		{
			// --- LÓGICA DE BAJADA ---
			// Aquí podrías aplicar un pequeño "empuje" hacia abajo para asegurar que
			// la bola no despegue al empezar el descenso
		}

	}

	private void ApplyVerticalPhysics()
	{
		// 1. Raycast adaptativo hacia abajo
		float rayLength = hoverHeight + Mathf.Max(0, -velocity.y * Time.deltaTime);
		RaycastHit hit;
		isGrounded = Physics.Raycast(transform.position, Vector3.down, out hit, rayLength, groundLayer);


		if (isGrounded)
		{
			currentGroundNormal = hit.normal;
			// Ajuste de altura (Hover)

			transform.position = new Vector3(transform.position.x, hit.point.y + hoverHeight-0.1f, transform.position.z);

			if (velocity.x == 0 && velocity.z == 0)
				velocity.y = 0;


			Vector3 grav = Vector3.ProjectOnPlane(new Vector3(0,gravity,0), hit.normal);

			velocity += grav * Time.deltaTime;
		}
		else
		{
			// Gravedad en el aire
			velocity.y += gravity * Time.deltaTime;
		}
	}

	private void ApplyHorizontalPhysics()
	{
		// 1. Extraer dirección horizontal y velocidad
		Vector3 horizontalVel = new Vector3(velocity.x, 0, velocity.z);
		float horizontalSpeed = horizontalVel.magnitude;



		if (horizontalSpeed > 0.01f)
		{
			Vector3 horizontalDir = horizontalVel.normalized;

			// 2. Raycast adaptativo hacia adelante (según velocidad)
			// Miramos hacia donde vamos. La distancia depende de la velocidad actual.
			float detectionDist = wallDetectionMargin + (horizontalSpeed * Time.deltaTime);

			if (Physics.Raycast(transform.position - (transform.up*0.04f), horizontalDir, out RaycastHit hit, detectionDist, wallLayer))
			{
				float tiltDot = Vector3.Dot(velocity.normalized, hit.normal);


				Vector3 reflectedVelocity = Vector3.zero;
				if (tiltDot < -0.25f)
				{
					// 3. REBOTE: Reflejar el vector de velocidad usando la normal de la pared
					reflectedVelocity = Vector3.Reflect(horizontalVel, hit.normal);
					// Aplicamos la pérdida de energía (0.75)
					reflectedVelocity *= bouncinessXZ;

					transform.position += hit.normal * 0.01f;


				}
				else
				{
					reflectedVelocity = Vector3.ProjectOnPlane(horizontalVel, hit.normal);

				}





				// Actualizamos la velocidad global (manteniendo la Y actual)
				velocity = reflectedVelocity;


				// Pequeño empuje para evitar que la bola se quede "pegada" dentro de la pared
			}
			else if (isGrounded)
			{
				// 4. FRICCIÓN: Solo si está en el suelo y no ha chocado

				velocity.x = Mathf.MoveTowards(velocity.x, 0, groundFriction * Time.deltaTime);
				velocity.z = Mathf.MoveTowards(velocity.z, 0, groundFriction * Time.deltaTime);
			}
		}
		else
		{
			velocity.x = 0;
			velocity.z = 0;
		}


	}

	public void AddImpulse(Vector3 direction, float force)
	{
		// Sumamos directamente a la velocidad actual
		// V = V0 + (Dir * F)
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
}