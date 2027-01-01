using UnityEngine;

namespace ItemChanger.Silksong.Components;

/// <summary>
/// Component which tracks the per-frame acceleration of a <see cref="Rigidbody2D"/> to determine whether it is falling.
/// </summary>
public class AccelerationMonitor : MonoBehaviour
{
    private Rigidbody2D rb = null!;
    private Vector2 v;
    private Vector2 dv;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        v = rb.linearVelocity;
    }

    private void FixedUpdate()
    {
        dv = rb.linearVelocity - v;
        v = rb.linearVelocity;
    }

    /// <summary>
    /// Returns true while the tracked body is accelerating downward under gravity.
    /// </summary>
    public bool IsFalling() => dv.y < Physics2D.gravity.y * rb.gravityScale * Time.fixedDeltaTime * 0.5f;
}
