using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalPueblo : MonoBehaviour
{
    [SerializeField] private string nombreMenu = "Menu";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(nombreMenu);
        }
    }
}
