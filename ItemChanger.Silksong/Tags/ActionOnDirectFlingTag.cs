namespace ItemChanger.Silksong.Tags;

/// <summary>
/// Action to be taken when a DelayedShinyLocation flings its items directly instead of using an existing container or swapping in a new one.
/// </summary>
public interface IActionOnDirectFlingTag
{
    void OnDirectFling();
}
