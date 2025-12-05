using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moneda : MonoBehaviour
{
    [SerializeField] private float cantidadPuntos = 1f;
    [SerializeField] private Puntaje puntaje;

    private void Start()
    {
        // Si no se asignó desde el Inspector, lo buscamos automáticamente
        if (puntaje == null)
        {
            puntaje = FindObjectOfType<Puntaje>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (puntaje != null)
            {
                puntaje.SumarPuntos(cantidadPuntos);
            }
            else
            {
                Debug.LogWarning("No se encontró el script Puntaje en la escena.");
            }

            Destroy(gameObject);
        }
    }
}