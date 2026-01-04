using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider2D), typeof(AudioSource))]
public class EventoAgua : MonoBehaviour
{
    [Header("Sprite de agua (hijo)")]
    public SpriteRenderer spriteAgua;

    [Header("Audio de agua")]
    public AudioClip sonidoAgua;
    [Range(0f, 1f)] public float volumenInicial = 0.5f;

    [Header("Parametros de llenado")]
    public float velocidadSubida = 1f;
    public float tiempoEsperaArriba = 3f;
    public float velocidadBajada = 1f;

    private BoxCollider2D triggerAgua;
    private AudioSource audioFuente;
    private Vector2 tamanoTrigger;
    private float baseLocalY;

    private bool iniciado = false;
    private Coroutine rutina;

    void Awake()
    {
        audioFuente = GetComponent<AudioSource>();
        audioFuente.clip = sonidoAgua;
        audioFuente.playOnAwake = false;
        audioFuente.loop = true;
        audioFuente.volume = volumenInicial;
    }

    void Start()
    {
        triggerAgua = GetComponent<BoxCollider2D>();
        triggerAgua.isTrigger = true;

        tamanoTrigger = triggerAgua.size;
        baseLocalY = triggerAgua.offset.y - tamanoTrigger.y / 2f;

        float ancho = spriteAgua.transform.localScale.x;
        spriteAgua.transform.localScale = new Vector3(ancho, 0f, 1f);
        spriteAgua.transform.localPosition = new Vector3(
            triggerAgua.offset.x,
            baseLocalY,
            0f
        );
    }

    void OnEnable()
    {
        GameManager.OnPlayerRespawn += ResetEvento;
    }

    void OnDisable()
    {
        GameManager.OnPlayerRespawn -= ResetEvento;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!iniciado && other.CompareTag("Player"))
        {
            iniciado = true;
            if (sonidoAgua != null)
                audioFuente.Play();

            rutina = StartCoroutine(CicloAgua());
        }
    }

    IEnumerator CicloAgua()
    {
        float altura = 0f;

        while (altura < tamanoTrigger.y)
        {
            altura = Mathf.Min(
                tamanoTrigger.y,
                altura + velocidadSubida * Time.deltaTime
            );

            ActualizaAgua(altura);
            yield return null;
        }

        yield return new WaitForSeconds(tiempoEsperaArriba);

        while (altura > 0f)
        {
            altura = Mathf.Max(
                0f,
                altura - velocidadBajada * Time.deltaTime
            );

            ActualizaAgua(altura);

            float fraccion = altura / tamanoTrigger.y;
            audioFuente.volume = volumenInicial * fraccion;

            yield return null;
        }

        audioFuente.Stop();
        audioFuente.volume = volumenInicial;
        iniciado = false;
    }

    void ActualizaAgua(float alturaActual)
    {
        Vector3 escala = spriteAgua.transform.localScale;
        spriteAgua.transform.localScale = new Vector3(
            escala.x,
            alturaActual,
            escala.z
        );

        float yCentro = baseLocalY + alturaActual / 2f;

        spriteAgua.transform.localPosition = new Vector3(
            triggerAgua.offset.x,
            yCentro,
            0f
        );
    }

    void ResetEvento()
    {
        if (rutina != null)
            StopCoroutine(rutina);

        rutina = null;
        iniciado = false;

        audioFuente.Stop();
        audioFuente.volume = volumenInicial;

        ActualizaAgua(0f);
    }
}
