using UnityEngine;
using UnityEngine.SceneManagement;

public class AvanceNivel : MonoBehaviour
{
    public string nombreSiguienteNivel = "Pueblo";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(nombreSiguienteNivel);
        }
    }
}
