using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class Salida : MonoBehaviour
{
[Tooltip("Número de este nivel. Nivel 1 → 1, Nivel 2 → 2, etc.")]
    public int nivelActual = 1;

    [Tooltip("Nombre de la escena selector de niveles")]
    public string escenaSelector = "LevelSelect";

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        int maxDesbloqueado = PlayerPrefs.GetInt("MaxLevelUnlocked", 1);
        if (nivelActual >= maxDesbloqueado)
        {
            PlayerPrefs.SetInt("MaxLevelUnlocked", nivelActual + 1);
            PlayerPrefs.Save();
        }
        SceneManager.LoadScene(escenaSelector);
    }
}
