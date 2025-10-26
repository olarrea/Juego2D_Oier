using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 10f;
    public float fuerzaRodar = 8f;
    private bool mirandoDerecha = true;
    private bool enSuelo = true;
    private bool rodando = false;

    public AudioSource audioPasos;
    public AudioClip[] clipsPasos;

    public AudioSource audioDisparo;
    public AudioClip clipDisparo;
    public GameObject balaPrefab;
    public Transform puntoDisparo;
    public float fuerzaDisparo = 1f;
    public bool armaEquipada = false;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        anim.SetBool("Vivo", true);
        anim.SetBool("ArmaEquipada", false);
    }

    void Update()
    {
        if (!anim.GetBool("Vivo")) return;

        Movimiento();
        Saltar();
        Agacharse();
        Arma();
        Disparar();
        Rodar();

        anim.SetFloat("Velocidad", Mathf.Abs(rb.velocity.x));
        anim.SetBool("EnSuelo", enSuelo);
        anim.SetBool("ArmaEquipada", armaEquipada);
    }

    void Movimiento()
    {
        if (rodando) return;

        float mov = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(mov * velocidad, rb.velocity.y);

        if (Mathf.Abs(mov) > 0.1f && enSuelo)
        {
            if (!audioPasos.isPlaying)
            {
                audioPasos.clip = clipsPasos[Random.Range(0, clipsPasos.Length)];
                audioPasos.pitch = Random.Range(0.9f, 1.1f);
                audioPasos.Play();
            }
        }
        else
        {
            audioPasos.Stop();
        }

        if ((mirandoDerecha && mov < 0) || (!mirandoDerecha && mov > 0))
            Girar();
    }


    void Saltar()
    {
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo && !rodando)
        {
            rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
            enSuelo = false;
        }
    }

    void Agacharse()
    {
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.S))
            anim.SetBool("Agachar", true);
        else
            anim.SetBool("Agachar", false);
    }

    void Rodar()
    {
        if (Input.GetKeyDown(KeyCode.Q) && enSuelo && !rodando)
        {
            rodando = true;
            anim.SetTrigger("Rodar");

            Vector2 direccion = mirandoDerecha ? Vector2.right : Vector2.left;
            rb.AddForce(direccion * fuerzaRodar, ForceMode2D.Impulse);

            StartCoroutine(FinRodar());
        }
    }

    IEnumerator FinRodar()
    {
        yield return new WaitForSeconds(0.8f); 
        rodando = false;
    }

    void Arma()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            armaEquipada = !armaEquipada;
            anim.SetBool("ArmaEquipada", armaEquipada);
        }
    }

    void Disparar()
    {
        if (armaEquipada && Input.GetMouseButtonDown(0))
        {
            anim.SetTrigger("Disparar");

        if (audioDisparo != null && clipDisparo != null)
        {
            audioDisparo.pitch = Random.Range(0.95f, 1.05f); 
            audioDisparo.PlayOneShot(clipDisparo);
        }

            GameObject bala = Instantiate(balaPrefab, puntoDisparo.position, Quaternion.identity);
            Rigidbody2D rbBala = bala.GetComponent<Rigidbody2D>();
            rbBala.velocity = new Vector2(mirandoDerecha ? fuerzaDisparo : -fuerzaDisparo, 0f);

            Destroy(bala, 2f);
        }
    }

    void Girar()
    {
        mirandoDerecha = !mirandoDerecha;
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
            enSuelo = true;

        if (other.gameObject.CompareTag("Enemy"))
            RecibirDaño();
    }

    public void RecibirDaño()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestarVida();
        }

        anim.SetTrigger("RecibirDaño");

        StartCoroutine(ResetearTriggerDaño());
    }

    IEnumerator ResetearTriggerDaño()
{
    yield return new WaitForSeconds(0.6f); 
    anim.ResetTrigger("RecibirDaño");
}


    IEnumerator VolverAlMenu()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Menu");
    }
}
