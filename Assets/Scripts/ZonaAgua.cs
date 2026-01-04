// ZonaAgua.cs
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider2D))]
public class ZonaAgua : MonoBehaviour
{
    [Header("Sprite de agua (hijo)")]
    public Transform agua;                

    [Header("Parámetros")]
    public float velocidadSubida    = 1f;
    public float tiempoEsperaArriba = 2f;
    public float velocidadBajada    = 1f;
    public bool  autoReiniciar      = false;

    BoxCollider2D triggerAgua;
    float baseLocalY;
    float alturaMaxima;
    bool  cicloEnMarcha;
    float anchoInicial;  

    void Start()
    {
        triggerAgua   = GetComponent<BoxCollider2D>();
        triggerAgua.isTrigger = true;

        alturaMaxima = triggerAgua.size.y * transform.lossyScale.y;
        baseLocalY   = triggerAgua.offset.y - alturaMaxima / 2f;
        anchoInicial = agua.localScale.x;
        agua.localScale   = new Vector3(anchoInicial, 0f, 1f);
        agua.localPosition = new Vector3(
            triggerAgua.offset.x,
            baseLocalY,
            0f
        );
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player") && !cicloEnMarcha)
            StartCoroutine(CicloAgua());
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (autoReiniciar && col.CompareTag("Player") && !cicloEnMarcha)
            StartCoroutine(CicloAgua());
    }

    IEnumerator CicloAgua()
    {
        cicloEnMarcha = true;
        float escalaY = 0f;

        while (escalaY < alturaMaxima)
        {
            escalaY += velocidadSubida * Time.deltaTime;
            if (escalaY > alturaMaxima) escalaY = alturaMaxima;
            AjustaAgua(escalaY);
            yield return null;
        }

        yield return new WaitForSeconds(tiempoEsperaArriba);

        while (escalaY > 0f)
        {
            escalaY -= velocidadBajada * Time.deltaTime;
            if (escalaY < 0f) escalaY = 0f;
            AjustaAgua(escalaY);
            yield return null;
        }

        cicloEnMarcha = false;
    }

    void AjustaAgua(float alturaActual)
    {
        agua.localScale = new Vector3(
            anchoInicial,
            alturaActual,
            1f
        );

        float yCentro = baseLocalY + alturaActual / 2f;
        agua.localPosition = new Vector3(
            triggerAgua.offset.x,
            yCentro,
            0f
        );
    }
}
