// ParallaxBackground.cs
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Tooltip("Transform de la c�mara (Camera.main si lo dejas vac�o)")]
    public Transform cameraTransform;
    [Range(0f, 1f)]
    [Tooltip("Qu� porcentaje del movimiento de la c�mara copia el fondo")]
    public float parallaxFactor = 0.5f;
    
    Vector3 previousCamPos;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
        previousCamPos = cameraTransform.position;
    }

    void LateUpdate()
    {
        float deltaX = cameraTransform.position.x - previousCamPos.x;
        transform.position += Vector3.right * (deltaX * parallaxFactor);

        previousCamPos = cameraTransform.position;
    }
}
