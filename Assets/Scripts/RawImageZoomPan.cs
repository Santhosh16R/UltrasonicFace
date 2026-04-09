using UnityEngine;
using UnityEngine.UI;

public class RawImageZoomPan : MonoBehaviour
{
    public RawImage rawImage;

    [Header("Settings")]
    public float zoomSpeed = 0.1f;
    public float minZoom = 0.1f;
    public float maxZoom = 1f;

    public Rect uvRect;

    void Start()
    {
       // rawImage = GetComponent<RawImage>();
        uvRect = rawImage.uvRect;
    }

    void Update()
    {
        HandleZoom();
        HandlePan();
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            // Zooming in means making the UV size smaller
            float zoomAmount = scroll * zoomSpeed;

            float newWidth = Mathf.Clamp(uvRect.width - zoomAmount, minZoom, maxZoom);
            float newHeight = Mathf.Clamp(uvRect.height - zoomAmount, minZoom, maxZoom);

            // Center the zoom: adjust X and Y so we zoom into the middle
            uvRect.x += (uvRect.width - newWidth) / 2f;
            uvRect.y += (uvRect.height - newHeight) / 2f;

            uvRect.width = newWidth;
            uvRect.height = newHeight;

            ApplyRect();
        }
    }

    void HandlePan()
    {
        if (Input.GetMouseButton(0)) // Left click or touch
        {
            // Calculate movement based on mouse delta
            // We multiply by uvRect size so panning feels consistent at all zoom levels
            float deltaX = -Input.GetAxis("Mouse X") * zoomSpeed * uvRect.width;
            float deltaY = -Input.GetAxis("Mouse Y") * zoomSpeed * uvRect.height;

            uvRect.x += deltaX;
            uvRect.y += deltaY;

            ApplyRect();
        }
    }

    void ApplyRect()
    {
        // Optional: Clamp X and Y here if you don't want users to pan into the void
        rawImage.uvRect = uvRect;
    }
}