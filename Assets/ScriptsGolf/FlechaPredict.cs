using Unity.Cinemachine;
using UnityEngine;

public class FlechaPredict : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float Set(FlechaPredict next = null, float force = 0, float a = 1)
	{
		RaycastHit hit2;

		bool hasHit = Physics.Raycast(transform.position, -transform.up, out hit2, 0.045f, ~0, QueryTriggerInteraction.Ignore);

        if(hasHit)
        {
            Vector3 forw = transform.forward;
			forw = Vector3.ProjectOnPlane(forw, hit2.normal);

			transform.forward = forw;

            transform.position = hit2.point + (hit2.normal*0.045f);
		}

        if(next == null)
        {
            return 1;
        }

		RaycastHit hit;

		bool hasHit2 = Physics.Raycast(transform.position - (transform.forward*0.06f), transform.forward, out hit, 0.21f + (0.165f*force), ~(1 << 7), QueryTriggerInteraction.Ignore);

        if (hasHit2)
        {

			next.transform.position = hit.point - ((this.transform.forward * Mathf.Pow(a,1.25f) * (0.165f * force)));


			Vector3 reflect = Vector3.Reflect(transform.forward,hit.normal);

			next.transform.forward = reflect;

			float tiltDot = Vector3.Dot(transform.forward, hit.normal);

			return Mathf.Max(0.6f, Mathf.Log(1 + tiltDot));
		}
        else
        {
			Vector3 spawn = transform.position + (transform.forward * 0.15f);

			next.transform.position = spawn;
            next.transform.forward = transform.forward;
            return 1;
		}
	}
}
