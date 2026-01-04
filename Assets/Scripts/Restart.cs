// Restart.cs
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class Restart : MonoBehaviour
{
    [Header("Tag del jugador")]
    public string jugadorTag = "Player";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(jugadorTag))
        {
            
            GameManager.Instance.RespawnPlayer();
        }
    }
}
