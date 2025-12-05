using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float fuerzaSalto = 10f;
    public float fuerzaRebote = 6f;
    public float longitudRaycast = 0.1f;
    public LayerMask capaSuelo;

    [Header("Vida")]
    public int vida = 3;
    public bool muerto;

    [Header("Animaciones")]
    public Animator animator;

    // Estados internos
    private bool enSuelo;
    private bool recibiendoDanio;
    private bool atacando;

    private Rigidbody2D rb;

    // Control móvil
    private float mobileDirection = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!muerto)
        {
            // 🔹 Verifica el suelo con raycast
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);
            enSuelo = hit.collider != null;

            // 🔹 Movimiento (teclado + móvil)
            if (!atacando && !recibiendoDanio)
            {
                Movimiento();
            }

            // 🔹 Salto teclado
            if (Input.GetKeyDown(KeyCode.Space) && enSuelo && !recibiendoDanio)
            {
                Jump();
            }

            // 🔹 Ataque teclado
            if (Input.GetKeyDown(KeyCode.J) && enSuelo && !atacando)
            {
                Atacando();
            }
        }

        // 🔹 Animaciones
        animator.SetBool("ensuelo", enSuelo);
        animator.SetBool("recibeDanio", recibiendoDanio);
        animator.SetBool("Atacando", atacando);
        animator.SetBool("muerto", muerto);
    }

    // ===== MOVIMIENTO =====
    void Movimiento()
    {
        float keyboard = Input.GetAxis("Horizontal");
        float move = keyboard != 0 ? keyboard : mobileDirection;

        rb.velocity = new Vector2(move * velocidad, rb.velocity.y);

        // Animación y volteo
        animator.SetFloat("movement", Mathf.Abs(move));

        if (move < 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (move > 0)
            transform.localScale = new Vector3(1, 1, 1);
    }

    // ===== SALTO =====
    void Jump()
    {
        rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
    }

    // ===== ATAQUE =====
    public void Atacando()
{
    atacando = true;
    animator.SetTrigger("attack");
}


    public void DesactivaAtaque()
    {
        atacando = false;
    }

    // ===== DAÑO =====
    public void RecibeDanio(Vector2 direccion, int cantDanio)
    {
        if (!recibiendoDanio)
        {
            recibiendoDanio = true;
            vida -= cantDanio;

            if (vida <= 0)
            {
                muerto = true;
                if (GameManager.instance != null)
                    GameManager.instance.GameOver();
            }

            if (!muerto)
            {
                Vector2 rebote = new Vector2(transform.position.x - direccion.x, 0.2f).normalized;
                rb.AddForce(rebote * fuerzaRebote, ForceMode2D.Impulse);
            }
        }
    }

    public void DesactivaDanio()
    {
        recibiendoDanio = false;
        rb.velocity = Vector2.zero;
    }

    // ===== CONTROLES MÓVILES =====
    public void SetMobileMoveDirection(float dir)
    {
        mobileDirection = dir;
        Debug.Log("Moviendo: " + dir);
    }

    public void StopMobileMovement()
    {
        mobileDirection = 0;
        rb.velocity = new Vector2(0, rb.velocity.y);
        Debug.Log("Se detuvo");
    }

    public void RequestMobileJump()
    {
        if (enSuelo && !muerto && !recibiendoDanio)
        {
            Jump();
        }
    }

    public void RequestMobileAttack()
    {
        if (!atacando && enSuelo && !muerto)
        {
            Atacando();
        }
    }

    // ===== DETECCIÓN SUELO VISUAL =====
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * longitudRaycast);
    }
}
