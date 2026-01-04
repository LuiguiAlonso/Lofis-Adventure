using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using Random = UnityEngine.Random;

[RequireComponent(typeof(BoxCollider2D), typeof(AudioSource))]
public class EventoOscuridad : MonoBehaviour
{
    [Header("Parpadeo antes de oscurecer")]
    public float durParpadeo = 5f;
    public float intervaloMin = 0.05f;
    public float intervaloMax = 0.2f;

    [Header("Radio final del Spot")]
    public float radioMinimo = 1f;

    [Header("Sonidos")]
    public AudioClip sonidoParpadeo;   
    public AudioClip sonidoRestaurar; 

    bool iniciado = false;
    float radioOriginal;
    AudioSource audioFuente;
    Light2D spotLight;
    Coroutine rutinaParpadeo;

    void Awake()
    {
        audioFuente = GetComponent<AudioSource>();
        audioFuente.playOnAwake = false;
        audioFuente.loop = false;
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
        if (iniciado || !other.CompareTag("Player")) return;

        spotLight = other.GetComponentInChildren<Light2D>();
        if (spotLight == null)
        {
            Debug.LogWarning("EventoOscuridad: no encontr� Light2D en el Player.");
            return;
        }
        radioOriginal = spotLight.pointLightOuterRadius;
        if (sonidoParpadeo != null)
            audioFuente.PlayOneShot(sonidoParpadeo);

        iniciado = true;
        rutinaParpadeo = StartCoroutine(ParpadeoYReducir());
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || spotLight == null) return;
        if (sonidoRestaurar != null)
            audioFuente.PlayOneShot(sonidoRestaurar);
        spotLight.pointLightOuterRadius = radioOriginal;
    }

    IEnumerator ParpadeoYReducir()
    {
        float fin = Time.time + durParpadeo;

        while (Time.time < fin)
        {
            spotLight.pointLightOuterRadius = 0f;
            yield return new WaitForSeconds(Random.Range(intervaloMin, intervaloMax));

            spotLight.pointLightOuterRadius = radioOriginal;
            yield return new WaitForSeconds(Random.Range(intervaloMin, intervaloMax));
        }
        spotLight.pointLightOuterRadius = radioMinimo;
    }
    void ResetEvento()
    {
        if (rutinaParpadeo != null)
            StopCoroutine(rutinaParpadeo);

        iniciado = false;

        if (spotLight != null)
            spotLight.pointLightOuterRadius = radioOriginal;

        audioFuente.Stop();
    }
}
