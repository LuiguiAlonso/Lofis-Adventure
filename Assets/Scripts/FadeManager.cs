using UnityEngine;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public UnityEngine.UI.Image pantallaNegra;
    public float duracionFade = 1f;
    void Start()
    {
        StartCoroutine(FadeIn());
    }
    System.Collections.IEnumerator FadeIn()
    {
        Color color = pantallaNegra.color;
        float alpha = 1f;

        while (alpha > 0f)
        {
            alpha -= Time.deltaTime / duracionFade;
            pantallaNegra.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        pantallaNegra.gameObject.SetActive(false);
    }
}
