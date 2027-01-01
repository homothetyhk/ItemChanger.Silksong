using System.Collections;
using UnityEngine;

namespace ItemChanger.Silksong.Components;

/// <summary>
/// Component which causes a <see cref="Rigidbody2D"/> to fall vertically under gravity and lock position when it lands.
/// </summary>
public class DropIntoPlace : MonoBehaviour
{
    private Rigidbody2D rb = null!;
    private bool artificialRB;

    /// <summary>Invoked when the object lands.</summary>
    public event Action? OnLand;

    /// <summary>Whether the object has landed.</summary>
    public bool Landed { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            artificialRB = true;
        }
    }

    private void OnEnable()
    {
        if (Landed) return;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
        AccelerationMonitor am = GetComponent<AccelerationMonitor>();
        if (am == null) am = gameObject.AddComponent<AccelerationMonitor>();
        StartCoroutine(DetectLanding(rb, am));
    }

    private IEnumerator DetectLanding(Rigidbody2D rb, AccelerationMonitor am)
    {
        yield return new WaitForSeconds(0.05f);
        while (am && am.IsFalling())
        {
            yield return null;
        }

        OnLand?.Invoke();
        Landed = true;
        if (artificialRB)
        {
            if (am) Destroy(am);
            if (rb) Destroy(rb);
        }
        else if (rb)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
    }
}
