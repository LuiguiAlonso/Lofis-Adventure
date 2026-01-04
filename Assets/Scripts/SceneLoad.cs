using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    [Header("AudioSource con tu clip")]
    public AudioSource sonidoClick; 

    public void CargarEscena(string nombreEscena)
    {
        if (sonidoClick != null && sonidoClick.clip != null)
            StartCoroutine(PlayAndLoad(nombreEscena));
        else
            SceneManager.LoadScene(nombreEscena);
    }

    private IEnumerator PlayAndLoad(string nombreEscena)
    {
        sonidoClick.Play();
        yield return new WaitForSeconds(sonidoClick.clip.length);
        SceneManager.LoadScene(nombreEscena);
    }
}
