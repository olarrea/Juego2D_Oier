using UnityEngine;
using UnityEngine.SceneManagement;

public class AvanzarBosque : MonoBehaviour
{
    [SerializeField] private string nombreSiguienteNivel = "Bosque";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(nombreSiguienteNivel);
        }
    }
}
