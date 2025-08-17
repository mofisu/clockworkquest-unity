using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector2 offset;
    public float smoothTime = 0.15f;
    public Vector2 lookAhead = new Vector2(2f, 0.5f);

    Vector3 vel;

    void LateUpdate()
    {
        if (!target) return;

        // Anticipation improves readability of jumps
        float dirX = Mathf.Sign(Input.GetAxisRaw("Horizontal"));
        Vector3 desired = new Vector3(
            target.position.x + offset.x + lookAhead.x * dirX,
            target.position.y + offset.y + (Input.GetButton("Jump") ? lookAhead.y : 0f),
            transform.position.z
        );
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref vel, smoothTime);
    }
}