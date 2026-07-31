using UnityEngine;

public class PlayerColisao : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Moeda"))
       {
           GameManager.instance.ColetarMoeda();
           Destroy(other.gameObject);
       }
    }
}
