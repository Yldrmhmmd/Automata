using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 15f;

    [Header("Resolution Adaptive Padding")]
    public Vector2 basePadding = new Vector2(3f, 3f);
    private Vector2 calculatedPadding;

    [Header("Zoom Settings")]
    public float zoomSpeed = 5f;
    public float minOrthoSize = 3f;
    public float maxOrthoSize = 25f;
    public float zoomSmoothness = 10f;

    private Camera cam;
    private float targetOrthoSize;
    private PlayerController playerController;
    private float lastCalculatedAspect = 0f;

    private void Start()
    {
        cam = GetComponent<Camera>();
        targetOrthoSize = cam.orthographicSize;
        playerController = FindAnyObjectByType<PlayerController>();

        // Dynamic resolution padding setup at initial runtime
        RecalculateAdaptivePadding();
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        // Runtime check for window resizing or screen layout alterations
        if (Mathf.Abs(cam.aspect - lastCalculatedAspect) > 0.001f)
        {
            RecalculateAdaptivePadding();
        }

        // 1. KEYBOARD MOVEMENT (WASD)
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        Vector3 moveDirection = new Vector3(moveX, moveY, 0f).normalized;
        transform.position += moveDirection * moveSpeed * Time.unscaledDeltaTime;

        // 2. MOUSE CONTROL AND ZOOM INPUT
        float scrollInput = Input.mouseScrollDelta.y;

        if (playerController != null && playerController.IsHandEmpty)
        {
            if (Mathf.Abs(scrollInput) > 0.01f)
            {
                targetOrthoSize -= scrollInput * zoomSpeed;
                targetOrthoSize = Mathf.Clamp(targetOrthoSize, minOrthoSize, maxOrthoSize);
            }
        }

        // 3. MOUSE ZOOMING WITH POSITION ADJUSTMENT
        if (Mathf.Abs(cam.orthographicSize - targetOrthoSize) > 0.001f)
        {
            Vector3 mouseWorldBeforeZoom = cam.ScreenToWorldPoint(Input.mousePosition);

            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetOrthoSize, Time.unscaledDeltaTime * zoomSmoothness);

            Vector3 mouseWorldAfterZoom = cam.ScreenToWorldPoint(Input.mousePosition);

            Vector3 positionDifference = mouseWorldBeforeZoom - mouseWorldAfterZoom;
            positionDifference.z = 0f;
            transform.position += positionDifference;
        }

        ClampCameraToGrid();
    }

    private void RecalculateAdaptivePadding()
    {
        lastCalculatedAspect = cam.aspect;

        float standardAspect = 16f / 9f;

        float horizontalScaleFactor = lastCalculatedAspect / standardAspect;

        calculatedPadding.x = basePadding.x * horizontalScaleFactor;
        calculatedPadding.y = basePadding.y;
    }

    private void ClampCameraToGrid()
    {
        if (GridManager.Instance == null) return;

        float totalMapWidth = GridManager.Instance.width * GridManager.Instance.cellSize;
        float totalMapHeight = GridManager.Instance.height * GridManager.Instance.cellSize;

        float maxMapX = totalMapWidth / 2f;
        float maxMapY = totalMapHeight / 2f;

        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect;

        float minXLimit = -maxMapX + camHalfWidth - calculatedPadding.x;
        float maxXLimit = maxMapX - camHalfWidth + calculatedPadding.x;
        float minYLimit = -maxMapY + camHalfHeight - calculatedPadding.y;
        float maxYLimit = maxMapY - camHalfHeight + calculatedPadding.y;

        float clampedX = (minXLimit > maxXLimit) ? 0f : Mathf.Clamp(transform.position.x, minXLimit, maxXLimit);
        float clampedY = (minYLimit > maxYLimit) ? 0f : Mathf.Clamp(transform.position.y, minYLimit, maxYLimit);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}