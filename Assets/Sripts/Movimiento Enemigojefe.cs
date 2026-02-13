using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoEnemigojefe : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public float speed = 2f;

    private Vector3 destino;
    private Animator animator;

    void Start()
    {
        destino = puntoA.position;
        animator = GetComponent<Animator>();

    }

    void Update()
    {
        
        // Dirección hacia donde va
        Vector3 direccion = destino - transform.position;

         // Girar (2D: flip horizontal)
         if (direccion.x < 0.01f)
            transform.localScale = new Vector3(18f, 18f, 18f);     // mira derecha
        else if (direccion.x > -0.01f)
            transform.localScale = new Vector3(-18f, 18f, 18f);    // mira izquierda

        // Movimiento automático hacia el destino
        transform.position = Vector3.MoveTowards(transform.position, destino, speed * Time.deltaTime);


        // Cuando llega al destino, cambia al otro
        if (Vector3.Distance(transform.position, destino) < 0.1f)
        {
            if (destino == puntoA.position)
                destino = puntoB.position;
            else
                destino = puntoA.position;
        }
    }

}
