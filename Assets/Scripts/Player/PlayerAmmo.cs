using System;
using UnityEngine;

public class PlayerAmmo : MonoBehaviour
{
    [Header("Ammo Settings")]
    [SerializeField] private int startingAmmo = 5;
    [SerializeField] private int maxAmmo = 5;

    private int currentAmmo;

    public int CurrentAmmo => currentAmmo;
    public int MaxAmmo => maxAmmo;

    public event Action<int, int> AmmoChanged;

    private void Awake()
    {
        InitializeAmmo();
    }

    private void Start()
    {
        NotifyAmmoChanged();
    }

    private void InitializeAmmo()
    {
        maxAmmo = Mathf.Max(0, maxAmmo);
        currentAmmo = Mathf.Clamp(startingAmmo, 0, maxAmmo);
    }

    public bool TryUseAmmo()
    {
        if (currentAmmo <= 0)
            return false;

        currentAmmo--;
        NotifyAmmoChanged();

        return true;
    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0)
            return;

        currentAmmo = Mathf.Clamp(currentAmmo + amount, 0, maxAmmo);
        NotifyAmmoChanged();
    }

    private void NotifyAmmoChanged()
    {
        AmmoChanged?.Invoke(currentAmmo, maxAmmo);
    }
}
