using UnityEngine;
using UnityEngine.UI;

public class AmmoUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerAmmo playerAmmo;
    [SerializeField] private Image ammoImage;

    [Header("Ammo Sprites")]
    [SerializeField] private Sprite[] ammoStates;

    private void OnEnable()
    {
        if (playerAmmo != null)
            playerAmmo.AmmoChanged += UpdateAmmoDisplay;
    }

    private void Start()
    {
        if (playerAmmo != null)
        {
            UpdateAmmoDisplay(
                playerAmmo.CurrentAmmo,
                playerAmmo.MaxAmmo
            );
        }
    }

    private void OnDisable()
    {
        if (playerAmmo != null)
            playerAmmo.AmmoChanged -= UpdateAmmoDisplay;
    }

    private void UpdateAmmoDisplay(int currentAmmo, int maxAmmo)
    {
        if (ammoImage == null || ammoStates.Length != 6)
            return;

        int stateIndex = Mathf.Clamp(
            currentAmmo,
            0,
            5
        );

        ammoImage.sprite = ammoStates[stateIndex];
    }
}
