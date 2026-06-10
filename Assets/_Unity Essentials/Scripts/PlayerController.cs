using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Tooltip("Forward/back speed (units/sec).")]
    public float speed = 2.5f;

    [Tooltip("Turn speed (degrees/sec).")]
    public float rotationSpeed = 120.0f; // 120 degrees/s

    [Tooltip("How high you can jump.")]
    public float jumpForce = 5.0f;

    [Tooltip("Minimum time between jumps.")]
    public float jumpDebounceTime = 0.5f;

    [Tooltip("How long controls remain disabled after resetting the player.")]
    public float flipRecoveryTime = 0.5f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool jumpRequested;
    private bool flipRequested;
    private bool controlsEnabled = true;
    private float nextJumpTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) Debug.LogWarning("PlayerController needs a Rigidbody.");
    }

    void Update()
    {
        if (!controlsEnabled)
        {
            return;
        }

        ReadMovementInput();

        if (Keyboard.current.spaceKey.wasPressedThisFrame && Time.time >= nextJumpTime)
        {
            jumpRequested = true;
        }

        flipRequested = flipRequested || Keyboard.current.fKey.wasPressedThisFrame;
    }

    void FixedUpdate()
    {
        if (flipRequested)
        {
            StartCoroutine(ResetPlayer());
            return;
        }

        if (!controlsEnabled)
        {
            return;
        }

        Move();
        Rotate();
        Jump();
    }

    private void ReadMovementInput()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveInput.y = 1.0f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveInput.y = -1.0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveInput.x = -1.0f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveInput.x = 1.0f;
    }

    private void Move()
    {
        Vector3 movement = transform.forward * moveInput.y * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }

    private void Rotate()
    {
        float turnDirection = moveInput.x;
        if (moveInput.y < 0)
        {
            turnDirection = -turnDirection;
        }

        float turn = turnDirection * rotationSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }

    private void Jump()
    {
        if (!jumpRequested)
        {
            return;
        }

        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        jumpRequested = false;
        nextJumpTime = Time.time + jumpDebounceTime;
    }

    private IEnumerator ResetPlayer()
    {
        controlsEnabled = false;
        flipRequested = false;
        jumpRequested = false;
        moveInput = Vector2.zero;

        float facingDirection = rb.rotation.eulerAngles.y;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);

        yield return new WaitForSeconds(flipRecoveryTime);

        rb.angularVelocity = Vector3.zero;
        rb.MoveRotation(Quaternion.Euler(0f, facingDirection, 0f));
        controlsEnabled = true;
    }
}
