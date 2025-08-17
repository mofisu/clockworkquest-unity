using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 10f;
    public float acceleration = 80f;
    public float deceleration = 100f;
    [Range(0f, 1f)] public float airControl = 0.5f;

    [Header("Jumping")]
    public float jumpForce = 16f;
    public float coyoteTime = 0.1f;           // Forgiveness after step-off
    public float jumpBufferTime = 0.1f;       // Forgiveness before landing
    public float gravityScale = 4.5f;
    public float fallGravityMultiplier = 1.6f; // Makes falls feel snappier
    public float lowJumpMultiplier = 2.0f;     // Tap-jump for short hops
    public float maxFallSpeed = -25f;

    [Header("Ground Check")]
    public Vector2 groundBoxSize = new Vector2(0.8f, 0.1f);
    public Vector2 groundBoxOffset = new Vector2(0f, -0.6f);
    public LayerMask groundMask;

    [Header("FX")]
    public ParticleSystem landDust; // Optional

    Rigidbody2D rb;
    Collider2D col;

    float moveInput;
    float desiredVelX;
    bool jumpPressed;
    bool jumpReleased;

    bool isGrounded;
    float coyoteCounter;
    float jumpBufferCounter;
    bool wasGroundedLastFrame;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        rb.gravityScale = gravityScale;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; // smoother feel
    }

    void Update()
    {
        // Input System note: Old Input works fine for a first project.
        moveInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump")) jumpPressed = true;
        if (Input.GetButtonUp("Jump")) jumpReleased = true;

        // Ground check
        isGrounded = Physics2D.OverlapBox((Vector2)transform.position + groundBoxOffset, groundBoxSize, 0f, groundMask);

        // Coyote
        coyoteCounter = isGrounded ? coyoteTime : Mathf.Max(0f, coyoteCounter - Time.deltaTime);

        // Jump buffer
        if (jumpPressed) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - Time.deltaTime);

        // Landing FX
        if (isGrounded && !wasGroundedLastFrame && landDust != null) landDust.Play(); // Visual clarity

        wasGroundedLastFrame = isGrounded;
    }

    void FixedUpdate()
    {
        // Horizontal
        float targetSpeed = moveInput * moveSpeed;
        float accel = Mathf.Abs(targetSpeed) > 0.01f
            ? (isGrounded ? acceleration : acceleration * airControl)
            : (isGrounded ? deceleration : deceleration * airControl);

        desiredVelX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, accel * Time.fixedDeltaTime);

        // Jump (use buffered + coyote)
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(desiredVelX, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }

        // Variable jump height
        if (rb.linearVelocity.y > 0.01f && jumpReleased)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f); // Prevent floaty tops
        }

        // Better gravity feel
        float g = Physics2D.gravity.y * rb.gravityScale;
        if (rb.linearVelocity.y < 0f) g *= fallGravityMultiplier;
        else if (rb.linearVelocity.y > 0f && !Input.GetButton("Jump")) g *= lowJumpMultiplier;

        // Clamp fall for camera stability
        float newVelY = Mathf.Max(maxFallSpeed, rb.linearVelocity.y + g * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector2(desiredVelX, newVelY);

        // Clear one-frame inputs
        jumpPressed = false;
        jumpReleased = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundBoxOffset, groundBoxSize);
    }
}