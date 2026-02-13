using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 1f;

    void Start()
    {
        Destroy(gameObject, lifeTime);  // destruye la bala tras X segundos
        
    }

}