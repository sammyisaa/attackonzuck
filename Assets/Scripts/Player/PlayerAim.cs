using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    [Header("Aim Settings")]
    [SerializeField] private Transform weaponPivot;
    [SerializeField] private Camera mainCamera;

    private void Awake()
    {
        FindMainCamera();
    }

    private void Update()
    {
        AimAtMouse();
    }

    private void FindMainCamera()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void AimAtMouse()
    {
        if (Mouse.current == null || mainCamera == null || weaponPivot == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mousePosition);
        Vector2 aimDirection = mouseWorldPosition - weaponPivot.position;

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        weaponPivot.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
