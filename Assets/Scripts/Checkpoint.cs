using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(AudioSource))]
public class Checkpoint : MonoBehaviour
{
    [Header("Posicion de respawn")]
    [Tooltip("Offset local para ajustar el punto exacto de spawn")]
    public Vector3 spawnOffset = Vector3.zero;

    [Header("Audio")]
    [Tooltip("Sonido que se reproduce al activar el checkpoint")]
    public AudioClip sonidoActivar;

    private AudioSource fuenteAudio;

    void Awake()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;

        fuenteAudio = GetComponent<AudioSource>();
        fuenteAudio.playOnAwake = false;
        fuenteAudio.loop = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        Vector3 wp = transform.position + spawnOffset;
        GameManager.Instance.SetCheckpoint(wp);

        if (sonidoActivar != null)
            fuenteAudio.PlayOneShot(sonidoActivar);
    }
}
