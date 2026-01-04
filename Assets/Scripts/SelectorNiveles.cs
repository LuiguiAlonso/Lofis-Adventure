using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class SelectorNiveles : MonoBehaviour
{
    [Header("Botones de Nivel")]
    public Button botonNivel1;
    public Button botonNivel2;
    public Button botonNivel3;

    [Header("Nombres de escena")]
    public string escenaNivel1 = "IntroVideo";
    public string escenaNivel2 = "Nivel2";
    public string escenaNivel3 = "Nivel3";

    void Start()
    {

    #if !UNITY_EDITOR
        if (!PlayerPrefs.HasKey("HasResetPrefs"))
        {
            PlayerPrefs.DeleteKey("MaxLevelUnlocked");
            PlayerPrefs.SetInt("HasResetPrefs", 1);
            PlayerPrefs.Save();
        }
    #endif

        int maxDesbloqueado = PlayerPrefs.GetInt("MaxLevelUnlocked", 1);
        ConfiguraBoton(botonNivel1, true);
        ConfiguraBoton(botonNivel2, maxDesbloqueado >= 2);
        ConfiguraBoton(botonNivel3, maxDesbloqueado >= 3);

        botonNivel1.onClick.AddListener(() => CargarNivel(escenaNivel1));
        botonNivel2.onClick.AddListener(() => CargarNivel(escenaNivel2));
        botonNivel3.onClick.AddListener(() => CargarNivel(escenaNivel3));
    }

    void CargarNivel(string nombre)
    {
        SceneManager.LoadScene(nombre);
    }
    void ConfiguraBoton(Button btn, bool habilitado)
    {
        btn.interactable = habilitado;

        var colores = btn.colors;
        colores.disabledColor = new Color(
            colores.normalColor.r,
            colores.normalColor.g,
            colores.normalColor.b,
            0.5f
        );
        btn.colors = colores;
    }
    [ContextMenu("Resetear progreso de niveles")]
    void ResetearProgreso()
    {
        PlayerPrefs.DeleteKey("MaxLevelUnlocked");
        PlayerPrefs.Save();
        Debug.Log("Progreso de niveles reseteado.");
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
