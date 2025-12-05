using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PisoDead : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Si el objeto que colisiona es el jugador
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && !player.muerto)
        {
            // Quitarle toda la vida
            player.RecibeDanio(transform.position, player.vida);
        }
    }
}
