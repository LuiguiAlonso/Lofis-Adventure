using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target y Offset")]
    public Transform target;
    public Vector3 offset = new Vector3(2f, 1f, -10f);
    public float smoothTime = 0.3f;

    [Header("Zoom")]
    public float zoomFactor = 1.2f;
    public float zoomSpeed = 2f;

    Vector3 velocity;
    Camera cam;
    float defaultSize;
    Vector3 defaultOffset;

    void Start()
    {
        cam = GetComponent<Camera>();
        defaultSize = cam.orthographicSize;
        defaultOffset = offset;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 pos = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, pos, ref velocity, smoothTime);
    }

    public void ZoomOut()
    {
        StopAllCoroutines();
        StartCoroutine(LerpZoom(defaultSize * zoomFactor, zoomSpeed));
        offset = defaultOffset + new Vector3(2f, 0, 0);
    }

    public void ResetCamera()
    {
        StopAllCoroutines();
        StartCoroutine(LerpZoom(defaultSize, zoomSpeed));
        offset = defaultOffset;
    }

    System.Collections.IEnumerator LerpZoom(float targetSize, float speed)
    {
        while (Mathf.Abs(cam.orthographicSize - targetSize) > 0.01f)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, speed * Time.deltaTime);
            yield return null;
        }
        cam.orthographicSize = targetSize;
    }
}
