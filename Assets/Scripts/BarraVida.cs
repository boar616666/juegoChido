using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    public Image rellenoBarraVida;   // <-- Nombre correcto
    private PlayerController playerController;
    private float vidaMaxima;

    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        vidaMaxima = playerController.vida;
    }

    void Update()
    {
        // Actualiza el fillAmount usando el nombre correcto
        rellenoBarraVida.fillAmount = playerController.vida / vidaMaxima;
    }
}
