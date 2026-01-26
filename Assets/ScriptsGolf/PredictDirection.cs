using UnityEngine;

public class PredictDirection : MonoBehaviour
{
    public FlechaPredict[] flechas;
    public GameObject prePredict;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		prePredict.SetActive(true);

	}

    // Update is called once per frame
    void Update()
    {
        
    }

	public void ShowPredict(Vector3 dir, float force)
	{
		prePredict.SetActive(false);

		flechas[0].transform.position = transform.position + (this.transform.forward * 0.075f); 

        this.transform.forward = dir;
		flechas[0].transform.forward = dir;

		float a = force * 20;

        int b = (int)a;
        float choque = 1;
        for(int i = 0; i < b; i++)
        {
            if(i == 19)
            {
                flechas[i].Set();
            }
            else
            {
				bool aaa = flechas[i].Set(flechas[i+1], Mathf.Pow(force* choque, 1), 1.22f);

                if (aaa)
                    choque *= 0.55f;
			}
			flechas[i].gameObject.SetActive(true);
		}

		for (int i = b; i < 20; i++)
		{

			flechas[i].gameObject.SetActive(false);
		}
	}

    public void EndPredict()
	{
		prePredict.SetActive(true);

		foreach (var f in flechas)
        {
            f.gameObject.SetActive(false);
        }
        
    }

}
