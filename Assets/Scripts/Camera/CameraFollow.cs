using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Movement")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Camera Zoom")]
    [SerializeField] private float normalZoom = 3f;
    [SerializeField] private float jumpZoom = 5f;
    [SerializeField] private float zoomSpeed = 3f;

    private Camera cameraComponent;
    private Rigidbody2D targetRigidbody;
    private float? zoomOverride;

    private void Awake()
    {
        CacheReferences();
    }

    private void Start()
    {
        FindTargetRigidbody();
    }

    private void LateUpdate()
    {
        if (target == null || targetRigidbody == null)
            return;

        FollowTarget();
        UpdateZoom();
    }

    private void CacheReferences()
    {
        cameraComponent = GetComponent<Camera>();
    }

    private void FindTargetRigidbody()
    {
        if (target != null)
            targetRigidbody = target.GetComponent<Rigidbody2D>();
    }

    private void FollowTarget()
    {
        Vector3 targetPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    private void UpdateZoom()
    {
        float desiredZoom = GetDesiredZoom();

        cameraComponent.orthographicSize = Mathf.Lerp(
            cameraComponent.orthographicSize,
            desiredZoom,
            zoomSpeed * Time.deltaTime
        );
    }

    private float GetDesiredZoom()
    {
        if (zoomOverride.HasValue)
            return zoomOverride.Value;

        bool isAirborne = Mathf.Abs(targetRigidbody.linearVelocity.y) > 0.1f;
        return isAirborne ? jumpZoom : normalZoom;
    }

    public void SetZoomOverride(float zoom)
    {
        zoomOverride = zoom;
    }

    public void ClearZoomOverride()
    {
        zoomOverride = null;
    }
}
