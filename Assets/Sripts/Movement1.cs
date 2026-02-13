using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float velocidad = 5f;
    public float runspeed = 10f;
    public float fuerzaSalto = 7f;

    private float currentspeed;
    private float movimiento;

    public Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movimiento = Input.GetAxis("Horizontal");

        // GIRO DEL PERSONAJE -------------------------
        if (movimiento < 0)
        {
            transform.localScale = new Vector3(-5, 5, 5); // usa -1 y 1
        }
        else if (movimiento > 0)
        {
            transform.localScale = new Vector3(5, 5, 5);
        }
        // --------------------------------------------

        // correr
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentspeed = runspeed;
        }
        else
        {
            currentspeed = velocidad;
        }

        // animación de caminar/correr
        animator.SetFloat("movement", Mathf.Abs(movimiento));

        // movimiento horizontal
        transform.Translate(Vector2.right * movimiento * currentspeed * Time.deltaTime);

        // salto
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.velocity.y) < 0.01f)
        {
            rb.velocity = new Vector2(rb.velocity.x, fuerzaSalto);
        }

        // --------- ANIMACIÓN DE SALTO -------------
        if (Mathf.Abs(rb.velocity.y) > 0.1f) 
        {
            animator.SetBool("Isjumping", true);
        }
        else
        {
            animator.SetBool("Isjumping", false);
        }
        // -------------------------------------------
    }
}
