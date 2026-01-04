using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class EnemigoGigante : MonoBehaviour
{
    [Header("Puntos de patrulla (hijos)")]
    public Transform puntoA;
    public Transform puntoB;

    [Header("Velocidad de movimiento")]
    [Tooltip("Unidades por segundo")]
    public float velocidad = 2f;

    Collider2D col;
    Vector3 objetivo;
    Vector3 escalaInicial;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        col.isTrigger = true;

        objetivo = puntoA.position;
        escalaInicial = transform.localScale;
    }

    void Update()
    {
        
        bool mirandoDerecha = objetivo.x > transform.position.x;
        Vector3 escala = escalaInicial;
        escala.x = mirandoDerecha
            ? -Mathf.Abs(escalaInicial.x)
            : Mathf.Abs(escalaInicial.x);
        transform.localScale = escala;

        
        float step = velocidad * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, objetivo, step);

        
        if (Vector3.Distance(transform.position, objetivo) < 0.05f)
        {
            objetivo = (objetivo == puntoA.position)
                ? puntoB.position
                : puntoA.position;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.RespawnPlayer();
    }
}
