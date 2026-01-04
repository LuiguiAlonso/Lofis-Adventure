using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(AudioSource))]
public class Barril : MonoBehaviour
{
    [Header("Tecla para interactuar")]
    public KeyCode teclaInteractuar = KeyCode.E;

    [Header("Sonidos")]
    public AudioClip sonidoEntrar;
    public AudioClip sonidoSalir;

    private AudioSource audioFuente;
    private bool playerDentro = false;
    private bool estaEscondido = false;

    private GameObject jugador;
    private SpriteRenderer[] renderizadores;
    private Collider2D colJugador;
    private Rigidbody2D rbJugador;
    private Vector3 posicionGuardada;

    void Awake()
    {
        audioFuente = GetComponent<AudioSource>();
        audioFuente.playOnAwake = false;
        audioFuente.loop = false;
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerDentro = true;
        jugador = other.gameObject;
        renderizadores = jugador.GetComponentsInChildren<SpriteRenderer>();
        colJugador = jugador.GetComponent<Collider2D>();
        rbJugador = jugador.GetComponent<Rigidbody2D>();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!estaEscondido && other.CompareTag("Player"))
            playerDentro = false;
    }

    void Update()
    {
        if (!playerDentro || !Input.GetKeyDown(teclaInteractuar))
            return;
        if (!estaEscondido)
            EntrarEnBarril();
        else
            SalirDelBarril();
    }

    void EntrarEnBarril()
    {
        estaEscondido = true;
        posicionGuardada = jugador.transform.position;
        foreach (var sr in renderizadores)
            sr.enabled = false;
        if (colJugador != null) colJugador.enabled = false;
        if (rbJugador != null) rbJugador.simulated = false;
        if (sonidoEntrar != null)
            audioFuente.PlayOneShot(sonidoEntrar);
    }
    void SalirDelBarril()
    {
        jugador.transform.position = posicionGuardada;
        foreach (var sr in renderizadores)
            sr.enabled = true;
        if (colJugador != null) colJugador.enabled = true;
        if (rbJugador != null) rbJugador.simulated = true;
        estaEscondido = false;
        if (sonidoSalir != null)
            audioFuente.PlayOneShot(sonidoSalir);
    }
}
