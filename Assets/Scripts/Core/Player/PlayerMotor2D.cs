// Assets/Scripts/Player/PlayerMotor2D.cs
// Movement controller with StartDash() used by DashAbility
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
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
    public float gravityScale = 4.5f;
    public float fallGravityMul = 1.6f;
    public float lowJumpMul = 2.0f;
    public float maxFallSpeed = -25f;

    [Header("Ground Check")]
    public Vector2 groundBox = new Vector2(0.8f, 0.1f);
    public Vector2 groundOffset = new Vector2(0f, -0.6f);
    public LayerMask groundMask;

    Rigidbody2D _rb; Collider2D _col;
    float _moveInput; bool _jumpPressed, _jumpReleased;
    bool _isGrounded, _wasGrounded; float _coyote, _jumpBuf;

    public bool IsDashing { get; private set; }
    float _dashTimer; float _dashBaseSpeed; int _dashDir; AnimationCurve _dashCurve;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
        _rb.gravityScale = gravityScale;
        _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void Update()
    {
        _moveInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump")) _jumpPressed = true;
        if (Input.GetButtonUp("Jump")) _jumpReleased = true;

        _isGrounded = Physics2D.OverlapBox((Vector2)transform.position + groundOffset, groundBox, 0f, groundMask);
        _coyote = _isGrounded ? coyoteTime : Mathf.Max(0f, _coyote - Time.deltaTime);
        if (_jumpPressed) _jumpBuf = jumpBuffer; else _jumpBuf = Mathf.Max(0f, _jumpBuf - Time.deltaTime);
        _wasGrounded = _isGrounded;
    }

    void FixedUpdate()
    {
        if (IsDashing)
        {
            _dashTimer -= Time.fixedDeltaTime;
            float t = 1f - Mathf.Clamp01(_dashTimer / Mathf.Max(0.0001f, _dashCurve.keys[_dashCurve.length - 1].time));
            float spd = _dashBaseSpeed * _dashCurve.Evaluate(t);
            _rb.linearVelocity = new Vector2(spd * _dashDir, 0f);
            if (_dashTimer <= 0f) IsDashing = false;
            _jumpPressed = _jumpReleased = false; return;
        }

        float target = _moveInput * maxSpeed;
        float accel = Mathf.Abs(target) > 0.01f ? (_isGrounded ? acceleration : acceleration * airControl)
                                               : (_isGrounded ? deceleration : deceleration * airControl);
        float newX = Mathf.MoveTowards(_rb.linearVelocity.x, target, accel * Time.fixedDeltaTime);

        if (_jumpBuf > 0f && _coyote > 0f)
        {
            _rb.linearVelocity = new Vector2(newX, 0f);
            _rb.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            _jumpBuf = 0f; _coyote = 0f;
        }

        if (_rb.linearVelocity.y > 0.01f && _jumpReleased)
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * 0.5f);

        float gy = Physics2D.gravity.y * gravityScale;
        if (_rb.linearVelocity.y < 0) gy *= fallGravityMul;
        else if (_rb.linearVelocity.y > 0 && !Input.GetButton("Jump")) gy *= lowJumpMul;
        float newY = Mathf.Max(maxFallSpeed, _rb.linearVelocity.y + gy * Time.fixedDeltaTime);
        _rb.linearVelocity = new Vector2(newX, newY);

        _jumpPressed = _jumpReleased = false;
    }

    // Called by DashAbility
    public void StartDash(float speed, float time, AnimationCurve curve)
    {
        IsDashing = true;
        _dashBaseSpeed = speed; _dashTimer = time; _dashCurve = (curve != null && curve.length > 0) ? curve : AnimationCurve.Linear(0,1,1,1);
        _dashDir = _moveInput == 0 ? 1 : (_moveInput > 0 ? 1 : -1);
        _rb.linearVelocity = Vector2.zero;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green; Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(groundOffset, groundBox);
    }
}