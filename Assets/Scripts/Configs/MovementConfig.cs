// Assets/Scripts/Configs/MovementConfig.cs
// Why: Data-driven tuning without code recompile.
using UnityEngine;

[CreateAssetMenu(menuName = "Configs/MovementConfig")]
public class MovementConfig : ScriptableObject
{
    [Header("Horizontal")]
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
}