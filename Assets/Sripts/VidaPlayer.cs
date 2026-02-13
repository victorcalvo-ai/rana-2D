using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int vidaMax = 5;
    public int vidaActual;
    //nuevo
    public float tiempoDaño = 0.15f;
    //nuevo
    private SpriteRenderer sr;

    void Start()
    {
        vidaActual = vidaMax;
        //nuevo
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    public void TomarDaño(int cantidad)
    {
        vidaActual -= cantidad;
        //nuevo
        StartCoroutine(DañoVisual());
        if (vidaActual <= 0)
        {
            Muerte();
        }
    }

    IEnumerator DañoVisual()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(tiempoDaño);
        sr.color = Color.white;
    }

    void Muerte()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}