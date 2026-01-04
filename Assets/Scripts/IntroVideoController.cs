using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(VideoPlayer))]
public class IntroVideoController : MonoBehaviour
{
    [Tooltip("Nombre exacto de la escena que quieres cargar al terminar el video")]
    public string escenaSiguiente = "Nivel1";

    VideoPlayer vp;

    void Awake()
    {
        vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += OnVideoFinished;
    }

    void OnVideoFinished(VideoPlayer source)
    {
        SceneManager.LoadScene(escenaSiguiente);
    }
}
