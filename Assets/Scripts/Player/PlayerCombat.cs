using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerAmmo))]
public class PlayerCombat : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.25f;

    private PlayerAmmo playerAmmo;
    private float nextFireTime;

    private void Awake()
    {
        CacheReferences();
    }

    private void Update()
    {
        CheckShootingInput();
    }

    private void CacheReferences()
    {
        playerAmmo = GetComponent<PlayerAmmo>();
    }

    private void CheckShootingInput()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.isPressed)
            return;

        if (Time.time < nextFireTime)
            return;

        Shoot();
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        nextFireTime = Time.time + fireRate;

        if (!playerAmmo.TryUseAmmo())
        {
            Debug.Log("Out of ammo!");
            return;
        }

        GameObject bulletObject = Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation
        );

        Bullet bullet = bulletObject.GetComponent<Bullet>();

        if (bullet != null)
            bullet.Initialize(-firePoint.right);
    }
}
