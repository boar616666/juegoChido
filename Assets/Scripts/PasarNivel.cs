using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Necesario para mostrar el mensaje

public class PasarNivel : MonoBehaviour
{
    [SerializeField] private Puntaje puntaje; // Referencia al script de puntaje
    [SerializeField] private TextMeshProUGUI mensajeTexto; // Para mostrar mensajes
    [SerializeField] private float tiempoMensaje = 2f; // Tiempo que se muestra el mensaje
    [SerializeField] private int monedasRequeridas = 5; // Número de monedas necesarias
    
    private void Start()
    {
        // Buscar automáticamente el Puntaje si no está asignado
        if (puntaje == null)
        {
            puntaje = FindObjectOfType<Puntaje>();
        }
        
        // Ocultar el mensaje al inicio
        if (mensajeTexto != null)
        {
            mensajeTexto.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Verificar si el jugador tiene el script Puntaje
            if (puntaje == null)
            {
                Debug.LogError("No se encontró el script Puntaje en la escena.");
                return;
            }
            
            // Obtener el puntaje actual (necesitas agregar un método público en Puntaje)
            float puntosActuales = puntaje.ObtenerPuntosActuales();
            
            // Verificar si tiene suficientes monedas
            if (puntosActuales >= monedasRequeridas)
            {
                // Tiene todas las monedas, pasar al siguiente nivel
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
            else
            {
                // No tiene suficientes monedas, mostrar mensaje
                MostrarMensaje("¡Te faltan Limones por obtener! (" + puntosActuales + "/" + monedasRequeridas + ")");
            }
        }
    }
    
    private void MostrarMensaje(string mensaje)
    {
        if (mensajeTexto != null)
        {
            mensajeTexto.text = mensaje;
            mensajeTexto.gameObject.SetActive(true);
            StartCoroutine(OcultarMensajeDespuesDeTiempo());
        }
        else
        {
            Debug.LogWarning("No hay TextMeshProUGUI asignado para mostrar mensajes");
            Debug.Log(mensaje); // Al menos mostrar en consola
        }
    }
    
    private IEnumerator OcultarMensajeDespuesDeTiempo()
    {
        yield return new WaitForSeconds(tiempoMensaje);
        mensajeTexto.gameObject.SetActive(false);
    }
}