using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Prefab da moeda")]
    public GameObject coinPrefab;

    [Header("Quantidade de moedas")]
    public int quantidadeMoedas = 30;

    [Header("Área de Spawn")]
    public float minX = -76f;
    public float maxX = 75.7f;

    public float minZ = -53f;
    public float maxZ = 86f;

    public float altura = 0.5f;

    private void Start()
    {
        GerarMoedas();
    }

    void GerarMoedas()
    {
        for (int i = 0; i < quantidadeMoedas; i++)
        {
            Vector3 posicao = new Vector3(
                Random.Range(minX, maxX),
                altura,
                Random.Range(minZ, maxZ)
            );

            Instantiate(coinPrefab, posicao, Quaternion.identity);
        }
    }
}