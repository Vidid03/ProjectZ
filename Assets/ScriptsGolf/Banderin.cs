using UnityEngine;
using System.Collections;

public class Banderin : MonoBehaviour
{
	BallPhysics ballPhysics;
	public Animator anim;

	[Header("Configuración de Distancia")]
	public float distanciaUmbral = 5.0f; // La distancia exacta "X"
	public float intervalo = 0.15f;

	private bool estaCerca = false;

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
}