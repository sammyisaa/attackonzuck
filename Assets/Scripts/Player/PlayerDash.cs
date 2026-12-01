
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    private Rigidbody2D playerRigidbody;
    private PlayerMovement playerMovement;

    private float lastDirection = 1f;
    private float nextDashTime;
    private bool isDashing;

    private void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        ReadDirection();
        CheckDashInput();
    }

    private void ReadDirection()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            lastDirection = -1f;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            lastDirection = 1f;
    }

    private void CheckDashInput()
    {
        if (Keyboard.current == null || isDashing)
            return;

        if (Keyboard.current.qKey.wasPressedThisFrame && Time.time >= nextDashTime)
            StartCoroutine(PerformDash());
    }

    private IEnumerator PerformDash()
    {
        isDashing = true;
        nextDashTime = Time.time + dashCooldown;

        float originalGravity = playerRigidbody.gravityScale;
        float originalVerticalVelocity = playerRigidbody.linearVelocity.y;

        playerMovement.enabled = false;
        playerRigidbody.gravityScale = 0f;
        playerRigidbody.linearVelocity = new Vector2(lastDirection * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);

        playerRigidbody.gravityScale = originalGravity;
        playerRigidbody.linearVelocity = new Vector2(0f, originalVerticalVelocity);

        playerMovement.enabled = true;
        isDashing = false;
    }
}
