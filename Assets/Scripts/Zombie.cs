using System.Collections;
using UnityEngine;

public class Zombie : MonoBehaviour
{
    public float velocidad = 2f;
    public float distanciaMovimiento = 3f;
    public float tiempoQuieto = 2f;
    public float distanciaDeteccion = 6f;

    public float distanciaAtaque = 1.2f;
    public float tiempoEntreAtaques = 1.2f;
    public int daño = 1;

    public float knockbackForce = 5f;
    public float knockbackDuration = 0.3f;

    public Transform jugador;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 posicionInicial;
    private bool moviendoIzquierda = true;
    private bool persiguiendo = false;
    private bool atacando = false;
    private bool muerto = false;
    private float tiempoEsperaActual;
    private float tiempoUltimoAtaque;
    private int vida = 2; 

    void Awake()
    {
        transform.localScale = new Vector3(5.78f, 5.78f, 5.78f);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 2f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        posicionInicial = transform.position;
        tiempoEsperaActual = tiempoQuieto;

        if (jugador == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                jugador = playerObj.transform;
        }
    }

    void Update()
    {
        if (muerto || jugador == null) return;

        float distancia = Vector2.Distance(transform.position, jugador.position);
        persiguiendo = distancia <= distanciaDeteccion;

        if (persiguiendo)
        {
            if (distancia <= distanciaAtaque)
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
                IniciarAtaque();
            }
            else
            {
                MoverHaciaJugador();
            }
        }
        else
        {
            Patrullar();
        }
    }

    void Patrullar()
    {
        if (atacando) return;

        animator.SetBool("enMovimiento", true);

        if (tiempoEsperaActual > 0)
        {
            tiempoEsperaActual -= Time.deltaTime;
            animator.SetBool("enMovimiento", false);
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        float direccion = moviendoIzquierda ? -1f : 1f;
        rb.velocity = new Vector2(direccion * velocidad, rb.velocity.y);

        Vector2 destino = posicionInicial + Vector2.right * (moviendoIzquierda ? -distanciaMovimiento : distanciaMovimiento);
        if (Mathf.Abs(transform.position.x - destino.x) < 0.1f)
        {
            moviendoIzquierda = !moviendoIzquierda;
            tiempoEsperaActual = tiempoQuieto;
        }

        transform.localScale = new Vector3(5.78f * direccion, 5.78f, 5.78f);
    }

    void MoverHaciaJugador()
    {
        if (atacando) return;

        animator.SetBool("enMovimiento", true);

        float direccion = (jugador.position.x < transform.position.x) ? -1f : 1f;
        rb.velocity = new Vector2(direccion * velocidad, rb.velocity.y);

        transform.localScale = new Vector3(5.78f * direccion, 5.78f, 5.78f);
    }

    void IniciarAtaque()
    {
        if (Time.time - tiempoUltimoAtaque < tiempoEntreAtaques) return;

        tiempoUltimoAtaque = Time.time;
        atacando = true;
        animator.SetBool("enMovimiento", false);
        animator.SetTrigger("Atacar");
        StartCoroutine(AtaqueRoutine());
    }

    IEnumerator AtaqueRoutine()
    {
        yield return new WaitForSeconds(0.4f);
        if (jugador != null && Vector2.Distance(transform.position, jugador.position) <= distanciaAtaque + 0.5f)
        {
            PlayerController player = jugador.GetComponent<PlayerController>();
            if (player != null)
            {
                player.RecibirDaño();
            }
        }

        yield return new WaitForSeconds(0.6f);
        atacando = false;
    }

    public void RecibirDaño(int cantidad)
    {
        if (muerto) return;

        vida -= cantidad;
        animator.SetTrigger("RecibirDaño");

        if (vida <= 0)
        {
            animator.SetTrigger("Morir");
            MatarZombie();
        }
    }

    void MatarZombie()
    {
        if (muerto) return;

        muerto = true;
        rb.velocity = Vector2.zero;
        animator.SetTrigger("Muerte");

        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;

        Destroy(gameObject, 1.5f);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (muerto) return;

        if (other.gameObject.CompareTag("Bala"))
        {
            Destroy(other.gameObject);
            RecibirDaño(1);
        }
    }
}

