using UnityEngine;

namespace ItemChanger.Silksong.Components;

/// <summary>
/// While enabled, makes Hornet invulnerable.
/// </summary>
public class HornetTemporaryInvuln : MonoBehaviour
{
    private void OnEnable() => PrepatcherPlugin.PlayerDataVariableEvents<bool>.OnGetVariable += TempInvuln;

    private void OnDisable() => PrepatcherPlugin.PlayerDataVariableEvents<bool>.OnGetVariable -= TempInvuln;

    private bool TempInvuln(PlayerData pd, string fieldName, bool current) => (!current && fieldName == nameof(PlayerData.isInvincible)) || current;
}
