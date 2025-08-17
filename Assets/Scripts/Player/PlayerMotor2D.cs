using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerMotor2D : MonoBehaviour
{
    [Header("Movement")]
    public float maxSpeed = 8f;
    public float acceleration = 60f;
    public float deceleration = 80f;
    [Range(0f, 1f)] public float airControl = 0.5f;

    [Header("Jump")]
    public float jumpImpulse = 14f;
    public float coyoteTime = 0.1f;
    public float jumpBuffer = 0.1f;

    [Header("Ground Check (optional for jump)")]
    public Vector2 groundBox = new Vector2(0.8f, 0.1f);
    public Vector2 groundOffset = new Vector2(0f, -0.5f);
    public LayerMask groundMask;

    private Rigidbody2D rb;
    private float moveInput;           // -1..1
    private float coyoteCounter;
    private float jumpBufferCounter;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void Update()
    {
        // 1) Read old input axis
        float axis = 0f;
        try { axis = Input.GetAxisRaw("Horizontal"); } catch { axis = 0f; }

        // 2) Fallback: raw keys if axis is zero (works even if Input Manager is off)
        int right = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) ? 1 : 0;
        int left  = (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) ? 1 : 0;
        float keys = right - left;

        moveInput = Mathf.Abs(axis) > 0.01f ? Mathf.Sign(axis) : keys;

        // Jump input (axis or Space key)
        bool jumpPressed = false;
        try { jumpPressed = Input.GetButtonDown("Jump"); } catch { /* ignore */ }
        if (!jumpPressed) jumpPressed = Input.GetKeyDown(KeyCode.Space);

        if (jumpPressed) jumpBufferCounter = jumpBuffer;

        // Grounding (only needed for jump features)
        isGrounded = Physics2D.OverlapBox((Vector2)transform.position + groundOffset, groundBox, 0f, groundMask);
        coyoteCounter = isGrounded ? coyoteTime : Mathf.Max(0f, coyoteCounter - Time.deltaTime);
        jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - Time.deltaTime);

        // Debug to verify input arriving
        if (Mathf.Abs(moveInput) > 0.1f) Debug.Log("Horizontal input OK");
    }

    void FixedUpdate()
    {
        // 🟡 TEST: force move to the right (remove later)
        rb.linearVelocity = new Vector2(3f, rb.linearVelocity.y);

        // Horizontal movement
        float target = moveInput * maxSpeed;
        float accel = (Mathf.Abs(target) > 0.01f) ? acceleration : deceleration;
        if (!isGrounded) accel *= airControl;

        float newX = Mathf.MoveTowards(rb.linearVelocity.x, target, accel * Time.fixedDeltaTime);

        // Jump with coyote/buffer
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(newX, 0f);
            rb.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }
        else
        {
            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube((Vector2)transform.position + groundOffset, groundBox);
    }
}
