using GlobalEnums;
using UnityEngine;

namespace ItemChanger.Silksong.Components;

/// <summary>
/// Aligns a <see cref="GameObject"/> flush onto flat terrain beneath it and freezes any attached <see cref="Rigidbody2D"/>.
/// </summary>
public class DropIntoPlace : MonoBehaviour
{
    private const int TerrainLayerMask = 1 << (int)PhysLayers.TERRAIN;
    private const float NoColliderStartPadding = 0.05f;
    private static readonly List<RaycastHit2D> _hitBuffer = new(16);

    /// <summary>Invoked when the object lands on valid terrain.</summary>
    public event Action? OnLand;

    /// <summary>Whether the object has landed on valid terrain.</summary>
    public bool Landed { get; private set; }

    /// <summary>Maximum downward distance to search for terrain.</summary>
    public float MaxDropDistance { get; set; } = 100f;

    /// <summary>Minimum <see cref="RaycastHit2D.normal"/>.y required to treat a hit as flat ground.</summary>
    public float MinGroundNormalY { get; set; } = 0.95f;

    /// <summary>Extra vertical offset above the detected ground surface.</summary>
    public float SkinOffset { get; set; }

    /// <summary>Logs landing and fallback results when true.</summary>
    public bool LogResults { get; set; }

    private void Start()
    {
        if (!Landed) DropNow();
    }

    /// <summary>
    /// Raycasts downward against <see cref="PhysLayers.TERRAIN"/> and aligns the object flush onto flat ground if found.
    /// </summary>
    public bool DropNow()
    {
        if (Landed) return true;

        Physics2D.SyncTransforms();

        bool hasBounds = TryGetSolidColliderBounds(out Bounds bounds);
        float bottomY = hasBounds ? bounds.min.y : transform.position.y;
        Vector2 origin = hasBounds
            ? bounds.center
            : new Vector2(transform.position.x, transform.position.y + NoColliderStartPadding);
        float distance = MaxDropDistance + (hasBounds ? bounds.center.y - bounds.min.y : NoColliderStartPadding);

        ContactFilter2D filter = new() { useLayerMask = true, layerMask = TerrainLayerMask, useTriggers = false };
        _hitBuffer.Clear();
        int count = Physics2D.Raycast(origin, Vector2.down, filter, _hitBuffer, distance);

        RaycastHit2D closest = default;
        bool found = false;
        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = _hitBuffer[i];
            if (hit.collider == null || IsSelfCollider(hit.collider) || (hasBounds && hit.distance <= 0f)) continue;
            if (!found || hit.distance < closest.distance)
            {
                closest = hit;
                found = true;
            }
        }
        _hitBuffer.Clear();

        if (!found)
        {
            if (LogResults) LogWarn($"[DropIntoPlace] No terrain within {MaxDropDistance:F2} below '{name}'.");
            return false;
        }
        if (closest.normal.y < MinGroundNormalY)
        {
            if (LogResults) LogWarn($"[DropIntoPlace] '{closest.collider.name}' below '{name}' too steep (normal.y={closest.normal.y:F2}).");
            return false;
        }

        float deltaY = (closest.point.y + SkinOffset) - bottomY;
        transform.position += new Vector3(0f, deltaY, 0f);
        Physics2D.SyncTransforms();

        if (TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        Landed = true;
        if (LogResults) LogDebug($"[DropIntoPlace] '{name}' landed on '{closest.collider.name}' at y={closest.point.y:F3} (deltaY={deltaY:F3}).");
        OnLand?.Invoke();
        return true;
    }

    private bool IsSelfCollider(Collider2D col) => col.transform == transform || col.transform.IsChildOf(transform);

    private bool TryGetSolidColliderBounds(out Bounds combined)
    {
        combined = default;
        bool hasAny = false;
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>(includeInactive: false))
        {
            if (!col.enabled || col.isTrigger) continue;
            if (!hasAny) { combined = col.bounds; hasAny = true; }
            else combined.Encapsulate(col.bounds);
        }
        return hasAny;
    }
}
