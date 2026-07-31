using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Interface")]
    public TMP_Text moedasTexto;

    [Header("Objetivo")]
    public int moedasNecessarias = 20;

    private int moedasColetadas = 0;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        AtualizarUI();
    }

    public void ColetarMoeda()
    {
        moedasColetadas++;

        AtualizarUI();

        if (moedasColetadas >= moedasNecessarias)
        {
            Debug.Log("VOCÊ VENCEU!");
        }
    }

    void AtualizarUI()
    {
        moedasTexto.text = "Moedas: " + moedasColetadas + "/" + moedasNecessarias;
    }
}