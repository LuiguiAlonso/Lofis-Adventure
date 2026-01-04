using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class MaterialParallax : MonoBehaviour
{
    [Tooltip("Porcentaje de movimiento X (0=est�tico, 1=sigue 1:1)")]
    public float factorX = 0.5f;
    [Tooltip("Porcentaje de movimiento Y (0=est�tico, 1=sigue 1:1)")]
    public float factorY = 0.3f;

    private Transform cam;
    private Vector3 lastCamPos;
    private Material mat;

    void Awake()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;
        mat = GetComponent<Renderer>().material;
        mat.mainTexture.wrapMode = TextureWrapMode.Repeat;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - lastCamPos;
        Vector2 off = mat.mainTextureOffset;
        off.x += delta.x * factorX;
        off.y += delta.y * factorY;
        off.x = (off.x % 1f + 1f) % 1f;
        off.y = (off.y % 1f + 1f) % 1f;

        mat.mainTextureOffset = off;
        lastCamPos = cam.position;
    }
}
