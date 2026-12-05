using ItemChanger.Extensions;
using ItemChanger.Locations;
using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Tags;

/// <summary>
/// Marks an object location as one that prevents the shiny from being flung.
/// </summary>
[TagConstrainedTo<ObjectLocation>]
public class ShinyNoFlingTag : Tag
{
    private ObjectLocation? _location;

    protected override void DoLoad(TaggableObject parent)
    {
        _location = (parent as ObjectLocation);
        if (_location != null)
            Using(new SceneEditGroup { { _location.SceneName!, PreventFling } });
    }

    protected override void DoUnload(TaggableObject parent) => _location = null;

    private void PreventFling(Scene scene)
    {
        if (_location == null)
            return;

        GameObject? obj = scene.FindGameObject(_location.ObjectName);
        if (obj == null || !obj.TryGetComponent(out Rigidbody2D rigidBody))
            return;

        obj.AddComponent<NoFling>().RigidBody = rigidBody;
    }
}

file class NoFling : MonoBehaviour
{
    internal Rigidbody2D? RigidBody;

    private void FixedUpdate()
    {
        if (RigidBody == null)
            return;

        // Prevent flinging upwards or horizontally.
        Vector2 v = RigidBody.linearVelocity;
        v.x = 0;
        if (v.y > 0)
            v.y = 0;
        RigidBody.linearVelocity = v;
    }
}
