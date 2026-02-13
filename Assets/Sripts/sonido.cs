using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class sonido : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sonidoSalto;
    // Start is called before the first frame update
    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            audioSource.PlayOneShot(sonidoSalto);
        }
    }
}