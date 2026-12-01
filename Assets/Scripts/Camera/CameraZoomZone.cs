using UnityEngine;

public class CameraZoomZone : MonoBehaviour
{
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private float bossZoom = 8f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsPlayer(other))
            SetBossZoom();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other))
            ClearBossZoom();
    }

    private bool IsPlayer(Collider2D other)
    {
        return other.GetComponentInParent<PlayerMovement>() != null;
    }

    private void SetBossZoom()
    {
        if (cameraFollow != null)
            cameraFollow.SetZoomOverride(bossZoom);
    }

    private void ClearBossZoom()
    {
        if (cameraFollow != null)
            cameraFollow.ClearZoomOverride();
    }
}
