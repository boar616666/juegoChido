using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Final : MonoBehaviour
{
    public Text mensajeUI;               // Texto UI en el Canvas
    private bool activado = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!activado && other.CompareTag("Player"))
        {
            activado = true;
            StartCoroutine(ActivarSecuencia(other));
        }
    }

    IEnumerator ActivarSecuencia(Collider2D other)
    {
        // Mostrar primer mensaje
        mensajeUI.text = "Vamos a protestar juntos...";
        mensajeUI.enabled = true;

        yield return new WaitForSeconds(2f);

        // Quitar toda la vida al personaje
        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.vida = 0;
            pc.muerto = true; // activa el bool muerto para que el Animator cambie de estado
            pc.animator.SetTrigger("Dead"); // dispara la animación Dead
        }

        yield return new WaitForSeconds(3f);

        // Mostrar mensaje final
        mensajeUI.text = "Otro mexicano más silenciado";
        mensajeUI.enabled = true;

        yield return new WaitForSeconds(4f);

        mensajeUI.enabled = false;
    }
}
