using UnityEngine;

public class Bala : MonoBehaviour
{
    public float duracion = 2f;

    void Start()
    {
        Destroy(gameObject, duracion);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject); 
            Destroy(gameObject); 
        }
    }
}
