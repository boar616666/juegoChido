using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Puntaje : MonoBehaviour
{
    private float puntos;
    private float totalMonedas = 5f;
    public TextMeshProUGUI textMesh;
    
    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        ActualizarTexto();
    }

    public void SumarPuntos(float puntosEntrada)
    {
        puntos += puntosEntrada;
        ActualizarTexto();
    }

    private void ActualizarTexto()
    {
        textMesh.text = puntos.ToString("0") + "/" + totalMonedas.ToString("0");
    }
    
    // === AGREGA ESTOS MÉTODOS ===
    
    // Método para obtener los puntos actuales
    public float ObtenerPuntosActuales()
    {
        return puntos;
    }
    
    // Método opcional para obtener el total requerido
    public float ObtenerTotalRequerido()
    {
        return totalMonedas;
    }
}