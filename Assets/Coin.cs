using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject prefab;
    public Transform plano;

    int quantidade = 30;

    private void OnTriggerEnter(Collider other)
    {


        if (other.CompareTag("Player"))
        {
            //instance.ColetarMoeda();
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Instantiate(prefab,new Vector3(Random.Range(75.7f, -76f),0,Random.Range(86f, -53f)),prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
        Instantiate(prefab, new Vector3(Random.Range(75.7f, -76f), 0, Random.Range(86f, -53f)), prefab.transform.rotation, plano);
    }
}


