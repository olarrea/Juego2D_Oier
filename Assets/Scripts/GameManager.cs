using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int vidasMaximas = 5;
    public int vidasActuales = 5;

    public Image[] corazones;     public Sprite corazonLleno;
    public Sprite corazonVacio;

    private void Awake()
    {
        
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ActualizarVidasHUD();
    }

    public void RestarVida()
    {
        vidasActuales--;

        if (vidasActuales < 0)
            vidasActuales = 0;

        ActualizarVidasHUD();

        if (vidasActuales == 0)
        {
            Invoke(nameof(VolverAlMenu), 1.5f);
        }
    }

    public void SumarVida()
    {
        if (vidasActuales < vidasMaximas)
        {
            vidasActuales++;
            ActualizarVidasHUD();
        }
    }

    public void ActualizarVidasHUD()
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (i < vidasActuales)
                corazones[i].sprite = corazonLleno;
            else
                corazones[i].sprite = corazonVacio;
        }
    }

    private void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu"); 
    }
}
