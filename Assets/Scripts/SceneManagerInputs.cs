// SceneManagerInputs.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerInputs : MonoBehaviour
{
    [Header("Nombres de escena")]
    [Tooltip("El nombre exacto de la escena donde está tu selector de niveles")]
    public string escenaSelector = "LevelSelect";

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            string actual = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(actual);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(escenaSelector);
        }
    }
}
