// Assets/Scripts/World/MovingPlatform2D.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform2D : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 3f;
    public float waitAtPoint = 0.3f;
    public bool pingPong = true;

    Rigidbody2D _rb;
    int _i = 0, _dir = 1;
    float _wait;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType = RigidbodyType2D.Kinematic;
        _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void FixedUpdate()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        if (_wait > 0) { _wait -= Time.fixedDeltaTime; _rb.linearVelocity = Vector2.zero; return; }

        Vector2 pos = _rb.position;
        Vector2 target = waypoints[_i].position;
        Vector2 to = target - pos;
        Vector2 step = to.normalized * speed * Time.fixedDeltaTime;

        if (to.magnitude <= step.magnitude)
        {
            _rb.MovePosition(target);
            if (pingPong)
            {
                if (_i == waypoints.Length - 1) _dir = -1;
                else if (_i == 0) _dir = 1;
                _i += _dir;
            }
            else
            {
                _i = (_i + 1) % waypoints.Length;
            }
            _wait = waitAtPoint;
        }
        else
        {
            _rb.MovePosition(pos + step);
        }
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (c.transform.CompareTag("Player")) c.transform.SetParent(transform); // avoid slip
    }
    void OnCollisionExit2D(Collision2D c)
    {
        if (c.transform.CompareTag("Player")) c.transform.SetParent(null);
    }
}