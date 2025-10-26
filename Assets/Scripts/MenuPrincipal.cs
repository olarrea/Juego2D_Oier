using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuPrincipal : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject panelControles; 

    public void Jugar()
    {
        SceneManager.LoadScene("Ciudad");
    }

    public void MostrarControles()
    {
        panelControles.SetActive(true);
    }

    public void OcultarControles()
    {
        panelControles.SetActive(false);
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit(); 
    }
}