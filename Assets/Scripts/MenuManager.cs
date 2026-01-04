using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void CargarSelectorNiveles()
    {
        SceneManager.LoadScene("LevelSelector");  
    }
}
