using UnityEngine;
using System.Collections;
using DG.Tweening;
using MoreMountains.Feedbacks;

public class Banderin : MonoBehaviour
{
	BallPhysics ballPhysics;
	public Animator anim;

	[Header("Configuración de Distancia")]
	public float distanciaUmbral = 5.0f; // La distancia exacta "X"
	public float intervalo = 0.15f;

	private bool estaCerca = false;

	public float atractionForce = 1;
	public MMF_Player effect;
	void Start()
	{
		ballPhysics = Object.FindFirstObjectByType<BallPhysics>();

		if (ballPhysics != null)
		{
			StartCoroutine(ChequearDistancia());
		}
	}

	IEnumerator ChequearDistancia()
	{
		while (true)
		{
			float distanciaActual = Vector3.Distance(transform.position, ballPhysics.transform.position);

			// CASO 1: La pelota entra en el rango (Pasa de lejos a cerca)
			if (distanciaActual <= distanciaUmbral && !estaCerca)
			{
				estaCerca = true;
				anim.CrossFadeInFixedTime("Banderin2", 0.1f);
				Debug.Log("Entró en rango: Ejecutando Banderin1");
			}
			// CASO 2: La pelota sale del rango (Pasa de cerca a lejos)
			else if (distanciaActual > distanciaUmbral && estaCerca)
			{
				estaCerca = false;
				anim.CrossFadeInFixedTime("Banderin1", 0.1f);
				Debug.Log("Salió de rango: Ejecutando Banderin2");
			}

			yield return new WaitForSeconds(intervalo);
		}
	}

	// Para que puedas ver el rango en la vista de Escena
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(transform.position, distanciaUmbral);
	}

	private void OnTriggerStay(Collider other)
	{
		if(other.CompareTag("Player"))
		{
			BallPhysics ball = other.GetComponent<BallPhysics>();

			if (ball == null)
				return;

            if (ball.end)
			{
				return;
			}

			Vector3 dir = this.transform.position - other.transform.position;
			ball.AddVelocity(dir, atractionForce);

			if (Vector3.Distance(this.transform.position, other.transform.position) < 0.05f && ball.velocity.magnitude < 2f)
			{
				effect.PlayFeedbacks();
				ball.transform.DOMove(this.transform.position,0.35f);
				ball.end = true;
				ball.StopBall();
			}
		}
	}
}