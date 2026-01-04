using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Escondite : MonoBehaviour
{
    [Header("Tecla para esconder/mostrar")]
    public KeyCode teclaEsconder = KeyCode.Q;

    private bool jugadorDentro = false;
    private bool estaEscondido = false;

    private GameObject jugador;
    private SpriteRenderer[] renderizadoresSprite;
    private Collider2D colisionadorJugador;
    private Rigidbody2D cuerpoJugador;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player"))
            return;
        jugadorDentro = true;
        if (jugador == null)
        {
            jugador = otro.gameObject;
            renderizadoresSprite = jugador.GetComponentsInChildren<SpriteRenderer>();
            colisionadorJugador = jugador.GetComponent<Collider2D>();
            cuerpoJugador = jugador.GetComponent<Rigidbody2D>();
        }
    }

    void OnTriggerExit2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player"))
            return;
        jugadorDentro = false;
    }

    void Update()
    {
        if (!estaEscondido && jugadorDentro && Input.GetKeyDown(teclaEsconder))
        {
            EsconderJugador();
        }
        else if (estaEscondido && Input.GetKeyDown(teclaEsconder))
        {
            MostrarJugador();
        }
    }

    void EsconderJugador()
    {
        estaEscondido = true;

        foreach (var sr in renderizadoresSprite)
            sr.enabled = false;
        if (colisionadorJugador != null)
            colisionadorJugador.enabled = false;
        if (cuerpoJugador != null)
        {
            cuerpoJugador.simulated = false;
            cuerpoJugador.velocity = Vector2.zero;
        }
    }

    void MostrarJugador()
    {
        estaEscondido = false;
        foreach (var sr in renderizadoresSprite)
            sr.enabled = true;
        if (colisionadorJugador != null)
            colisionadorJugador.enabled = true;
        if (cuerpoJugador != null)
            cuerpoJugador.simulated = true;
    }
}
