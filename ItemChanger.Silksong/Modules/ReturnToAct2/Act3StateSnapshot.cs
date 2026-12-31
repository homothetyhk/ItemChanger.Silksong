using GlobalEnums;
using GlobalSettings;

namespace ItemChanger.Silksong.Modules.ReturnToAct2;

public sealed class Act3StateSnapshot
{
    public static readonly string[] ForceEndedQuestNames =
    [
        "Silk Defeat Snare",
        "Grand Gate Bellshrines",
    ];

    public static readonly (string QuestName, string ItemName)[] IncompleteClearedQuests =
    [
        ("Pilgrim Rags", "Pilgrim Rag"),
        ("Skull King", "Skull King Fragment"),
        ("Roach Killing", "Roach Corpse Item"),
        ("Rock Rollers", "Rock Roller Item"),
    ];

    public static readonly string[] JournalRecordNames =
    [
        "Song Handmaiden",
        "Song Golem",
    ];

    public const string EnclaveTubeScene = "Song_Enclave_Tube";
    public const string EnclaveTubeOneWayWallId = "One Way Wall";

    public bool Act3WokeUp { get; set; }
    public bool Act3EnclaveWakeSceneCompleted { get; set; }
    public bool Act3MapUpdated { get; set; }

    public string RespawnScene { get; set; } = string.Empty;
    public string RespawnMarkerName { get; set; } = string.Empty;
    public int RespawnType { get; set; }
    public MapZone MapZone { get; set; }
    public ExtraRestZones ExtraRestZone { get; set; }

    public bool BindCutscenePlayed { get; set; }
    public bool ChurchRhinoBlackThreadCorpse { get; set; }
    public bool MortKeptWeightedAnklet { get; set; }
    public bool FixerBridgeBroken { get; set; }
    public bool ScholarAcolytesReleased { get; set; }
    public bool ScholarAcolytesReleasedAct3 { get; set; }
    public bool SplinterQueenSproutGrewLarge { get; set; }
    public bool GarmondInEnclave { get; set; }
    public bool CrowCourtInSession { get; set; }
    public bool MapperSellingTubePins { get; set; }
    public bool BelltownCouriersBrokenDlgQueued { get; set; }
    public bool HuntressRuntAppeared { get; set; }

    public float GrubFarmerTimer { get; set; }
    public bool FarmerGrubGrowing1 { get; set; }
    public bool FarmerGrubGrown1 { get; set; }
    public bool FarmerGrubGrowing2 { get; set; }
    public bool FarmerGrubGrown2 { get; set; }
    public bool FarmerGrubGrowing3 { get; set; }
    public bool FarmerGrubGrown3 { get; set; }

    public bool SpinnerDefeated { get; set; }
    public bool MarionettesBurned { get; set; }
    public bool EncounteredSongGolem { get; set; }
    public bool DefeatedSongGolem { get; set; }
    public bool EncounteredTrobbio { get; set; }
    public bool DefeatedTrobbio { get; set; }
    public bool SavedPlinney { get; set; }
    public bool SeenLastJudgeGateOpen { get; set; }

    // Equipped IDs only; unlock flags are never reverted.
    public string CurrentCrestID { get; set; } = string.Empty;
    public string PreviousCrestID { get; set; } = string.Empty;
    public bool IsCurrentCrestTemp { get; set; }
    public Dictionary<string, List<string>> EquippedToolsByCrest { get; set; } = [];
    public Dictionary<string, string> ExtraEquippedTools { get; set; } = [];

    public Dictionary<string, QuestCompletionSnapshot> ForceEndedQuests { get; set; } = [];
    public List<IncompleteQuestSnapshot> IncompleteQuests { get; set; } = [];
    public List<JournalKillSnapshot> JournalKills { get; set; } = [];

    public bool EnclaveTubeWallHadEntry { get; set; }
    public bool EnclaveTubeWallPreviousValue { get; set; }
    public bool EnclaveTubeWallIsSemiPersistent { get; set; }
    public SceneData.PersistentMutatorTypes EnclaveTubeWallMutator { get; set; }

    public static Act3StateSnapshot Capture(PlayerData pd, SceneData? sceneData)
    {
        Act3StateSnapshot snapshot = new()
        {
            Act3WokeUp = pd.act3_wokeUp,
            Act3EnclaveWakeSceneCompleted = pd.act3_enclaveWakeSceneCompleted,
            Act3MapUpdated = pd.act3MapUpdated,
            RespawnScene = pd.respawnScene ?? string.Empty,
            RespawnMarkerName = pd.respawnMarkerName ?? string.Empty,
            RespawnType = pd.respawnType,
            MapZone = pd.mapZone,
            ExtraRestZone = pd.extraRestZone,
            BindCutscenePlayed = pd.bindCutscenePlayed,
            ChurchRhinoBlackThreadCorpse = pd.churchRhinoBlackThreadCorpse,
            MortKeptWeightedAnklet = pd.mortKeptWeightedAnklet,
            FixerBridgeBroken = pd.fixerBridgeBroken,
            ScholarAcolytesReleased = pd.scholarAcolytesReleased,
            ScholarAcolytesReleasedAct3 = pd.scholarAcolytesReleasedAct3,
            SplinterQueenSproutGrewLarge = pd.splinterQueenSproutGrewLarge,
            GarmondInEnclave = pd.garmondInEnclave,
            CrowCourtInSession = pd.CrowCourtInSession,
            MapperSellingTubePins = pd.mapperSellingTubePins,
            BelltownCouriersBrokenDlgQueued = pd.BelltownCouriersBrokenDlgQueued,
            HuntressRuntAppeared = pd.HuntressRuntAppeared,
            GrubFarmerTimer = pd.grubFarmerTimer,
            FarmerGrubGrowing1 = pd.farmer_grubGrowing_1,
            FarmerGrubGrown1 = pd.farmer_grubGrown_1,
            FarmerGrubGrowing2 = pd.farmer_grubGrowing_2,
            FarmerGrubGrown2 = pd.farmer_grubGrown_2,
            FarmerGrubGrowing3 = pd.farmer_grubGrowing_3,
            FarmerGrubGrown3 = pd.farmer_grubGrown_3,
            SpinnerDefeated = pd.spinnerDefeated,
            MarionettesBurned = pd.marionettesBurned,
            EncounteredSongGolem = pd.encounteredSongGolem,
            DefeatedSongGolem = pd.defeatedSongGolem,
            EncounteredTrobbio = pd.encounteredTrobbio,
            DefeatedTrobbio = pd.defeatedTrobbio,
            SavedPlinney = pd.savedPlinney,
            SeenLastJudgeGateOpen = pd.SeenLastJudgeGateOpen,
            CurrentCrestID = pd.CurrentCrestID ?? string.Empty,
            PreviousCrestID = pd.PreviousCrestID ?? string.Empty,
            IsCurrentCrestTemp = pd.IsCurrentCrestTemp,
        };

        CaptureToolEquips(pd, snapshot);
        CaptureForceEndedQuests(pd, snapshot);
        CaptureIncompleteQuests(pd, snapshot);
        CaptureJournalKills(pd, snapshot);

        if (sceneData != null && sceneData.PersistentBools.TryGetValue(EnclaveTubeScene, EnclaveTubeOneWayWallId, out PersistentItemData<bool> wallEntry))
        {
            snapshot.EnclaveTubeWallHadEntry = true;
            snapshot.EnclaveTubeWallPreviousValue = wallEntry.Value;
            snapshot.EnclaveTubeWallIsSemiPersistent = wallEntry.IsSemiPersistent;
            snapshot.EnclaveTubeWallMutator = wallEntry.Mutator;
        }

        return snapshot;
    }

    public void RecordPostStartAct3JournalKills(PlayerData pd)
    {
        foreach (JournalKillSnapshot entry in JournalKills)
        {
            entry.KillsAfterStartAct3 = pd.EnemyJournalKillData.GetKillData(entry.RecordName).Kills;
        }
    }

    public void Restore(
        PlayerData pd,
        SceneData? sceneData,
        bool revertStartAct3Changes,
        bool revertBossAndWorldProgress,
        bool restoreRespawn)
    {
        pd.blackThreadWorld = false;
        pd.act3_wokeUp = Act3WokeUp;
        pd.act3_enclaveWakeSceneCompleted = Act3EnclaveWakeSceneCompleted;
        pd.act3MapUpdated = Act3MapUpdated;

        if (restoreRespawn && !string.IsNullOrEmpty(RespawnScene))
        {
            pd.respawnScene = RespawnScene;
            pd.respawnMarkerName = RespawnMarkerName;
            pd.respawnType = RespawnType;
            pd.mapZone = MapZone;
            pd.extraRestZone = ExtraRestZone;
        }

        if (!revertStartAct3Changes)
        {
            RefreshGameManagers();
            return;
        }

        pd.bindCutscenePlayed = BindCutscenePlayed;
        if (!pd.churchRhinoKilled && !pd.rhinoChurchUnlocked)
        {
            pd.churchRhinoBlackThreadCorpse = ChurchRhinoBlackThreadCorpse;
        }
        if (Gameplay.WeightedAnkletTool == null || !Gameplay.WeightedAnkletTool.IsUnlocked)
        {
            pd.mortKeptWeightedAnklet = MortKeptWeightedAnklet;
        }
        pd.fixerBridgeBroken = FixerBridgeBroken;
        pd.scholarAcolytesReleased = ScholarAcolytesReleased;
        pd.scholarAcolytesReleasedAct3 = ScholarAcolytesReleasedAct3;
        if (!pd.splinterQueenSproutCut)
        {
            pd.splinterQueenSproutGrewLarge = SplinterQueenSproutGrewLarge;
        }
        pd.garmondInEnclave = GarmondInEnclave;
        if (!pd.defeatedCrowCourt)
        {
            pd.CrowCourtInSession = CrowCourtInSession;
        }
        pd.mapperSellingTubePins = MapperSellingTubePins;
        pd.BelltownCouriersBrokenDlgQueued = BelltownCouriersBrokenDlgQueued;
        if (!pd.QuestCompletionData.GetData("Huntress Quest Runt").IsCompleted)
        {
            pd.HuntressRuntAppeared = HuntressRuntAppeared;
        }

        pd.grubFarmerTimer = GrubFarmerTimer;
        pd.farmer_grubGrowing_1 = FarmerGrubGrowing1;
        pd.farmer_grubGrown_1 = FarmerGrubGrown1;
        pd.farmer_grubGrowing_2 = FarmerGrubGrowing2;
        pd.farmer_grubGrown_2 = FarmerGrubGrown2;
        pd.farmer_grubGrowing_3 = FarmerGrubGrowing3;
        pd.farmer_grubGrown_3 = FarmerGrubGrown3;

        if (revertBossAndWorldProgress)
        {
            pd.spinnerDefeated = SpinnerDefeated;
            pd.marionettesBurned = MarionettesBurned;
            pd.encounteredSongGolem = EncounteredSongGolem;
            pd.defeatedSongGolem = DefeatedSongGolem;
            pd.encounteredTrobbio = EncounteredTrobbio;
            pd.defeatedTrobbio = DefeatedTrobbio;
            if (!pd.PinsmithMetBelltown)
            {
                pd.savedPlinney = SavedPlinney;
            }
            pd.SeenLastJudgeGateOpen = SeenLastJudgeGateOpen;
            RestoreJournalKills(pd);
        }

        RestoreToolEquips(pd);
        RestoreForceEndedQuests(pd);
        RestoreIncompleteQuests(pd);
        RestoreEnclaveTubeWall(sceneData);
        RefreshGameManagers();
    }

    private static void CaptureToolEquips(PlayerData pd, Act3StateSnapshot snapshot)
    {
        foreach (KeyValuePair<string, ToolCrestsData.Data> pair in pd.ToolEquips.Enumerate())
        {
            if (pair.Value.Slots == null) continue;
            List<string> equipped = new(pair.Value.Slots.Count);
            foreach (ToolCrestsData.SlotData slot in pair.Value.Slots)
            {
                equipped.Add(slot.EquippedTool ?? string.Empty);
            }
            snapshot.EquippedToolsByCrest[pair.Key] = equipped;
        }

        foreach (KeyValuePair<string, ToolCrestsData.SlotData> pair in pd.ExtraToolEquips.Enumerate())
        {
            snapshot.ExtraEquippedTools[pair.Key] = pair.Value.EquippedTool ?? string.Empty;
        }
    }

    private void RestoreToolEquips(PlayerData pd)
    {
        if (!string.IsNullOrEmpty(CurrentCrestID))
        {
            pd.CurrentCrestID = CurrentCrestID;
        }
        pd.PreviousCrestID = PreviousCrestID;
        pd.IsCurrentCrestTemp = IsCurrentCrestTemp;

        foreach (KeyValuePair<string, List<string>> pair in EquippedToolsByCrest)
        {
            ToolCrestsData.Data current = pd.ToolEquips.GetData(pair.Key);
            if (current.Slots == null) continue;
            List<ToolCrestsData.SlotData> updatedSlots = new(current.Slots);
            int count = Math.Min(updatedSlots.Count, pair.Value.Count);
            for (int i = 0; i < count; i++)
            {
                ToolCrestsData.SlotData slot = updatedSlots[i];
                slot.EquippedTool = pair.Value[i];
                updatedSlots[i] = slot;
            }
            current.Slots = updatedSlots;
            pd.ToolEquips.SetData(pair.Key, current);
        }

        foreach (KeyValuePair<string, string> pair in ExtraEquippedTools)
        {
            ToolCrestsData.SlotData slot = pd.ExtraToolEquips.GetData(pair.Key);
            slot.EquippedTool = pair.Value;
            pd.ExtraToolEquips.SetData(pair.Key, slot);
        }

        if (ManagerSingleton<ToolItemManager>.UnsafeInstance != null)
        {
            ToolItemManager.SendEquippedChangedEvent();
        }
    }

    private static void CaptureForceEndedQuests(PlayerData pd, Act3StateSnapshot snapshot)
    {
        HashSet<string> visited = [];
        foreach (string questName in ForceEndedQuestNames)
        {
            CaptureQuestChain(pd, questName, visited, snapshot.ForceEndedQuests);
        }
    }

    private static void CaptureQuestChain(
        PlayerData pd,
        string questName,
        HashSet<string> visited,
        Dictionary<string, QuestCompletionSnapshot> target)
    {
        if (string.IsNullOrEmpty(questName) || !visited.Add(questName)) return;
        target[questName] = QuestCompletionSnapshot.FromCompletion(pd.QuestCompletionData.GetData(questName));

        FullQuestBase? quest = QuestManager.GetQuest(questName);
        while (quest != null && quest.previousQuestStep is FullQuestBase prev)
        {
            if (visited.Add(prev.name))
            {
                target[prev.name] = QuestCompletionSnapshot.FromCompletion(pd.QuestCompletionData.GetData(prev.name));
            }
            quest = prev;
        }
    }

    private void RestoreForceEndedQuests(PlayerData pd)
    {
        foreach (KeyValuePair<string, QuestCompletionSnapshot> pair in ForceEndedQuests)
        {
            pd.QuestCompletionData.SetData(pair.Key, pair.Value.ToCompletion());
        }
    }

    private static void CaptureIncompleteQuests(PlayerData pd, Act3StateSnapshot snapshot)
    {
        foreach ((string questName, string itemName) in IncompleteClearedQuests)
        {
            QuestCompletionData.Completion completion = pd.QuestCompletionData.GetData(questName);
            CollectableItemsData.Data collectable = pd.Collectables.GetData(itemName);
            MateriumItemsData.Data materium = pd.MateriumCollected.GetData(itemName);
            snapshot.IncompleteQuests.Add(new IncompleteQuestSnapshot
            {
                QuestName = questName,
                ItemName = itemName,
                WasIncompleteActive = completion.IsAccepted && !completion.IsCompleted,
                Completion = QuestCompletionSnapshot.FromCompletion(completion),
                PreviousAmount = collectable.Amount,
                PreviousMateriumCollected = materium.IsCollected,
            });
        }
    }

    private void RestoreIncompleteQuests(PlayerData pd)
    {
        foreach (IncompleteQuestSnapshot entry in IncompleteQuests)
        {
            QuestCompletionData.Completion currentQuest = pd.QuestCompletionData.GetData(entry.QuestName);
            if (entry.WasIncompleteActive && !currentQuest.IsCompleted)
            {
                pd.QuestCompletionData.SetData(entry.QuestName, entry.Completion.ToCompletion());
            }

            if (entry.PreviousAmount <= 0) continue;
            CollectableItemsData.Data currentItem = pd.Collectables.GetData(entry.ItemName);
            if (currentItem.Amount != 0) continue;

            currentItem.Amount = entry.PreviousAmount;
            pd.Collectables.SetData(entry.ItemName, currentItem);
            if (!entry.PreviousMateriumCollected)
            {
                MateriumItemsData.Data currentMaterium = pd.MateriumCollected.GetData(entry.ItemName);
                currentMaterium.IsCollected = false;
                pd.MateriumCollected.SetData(entry.ItemName, currentMaterium);
            }
        }
    }

    private static void CaptureJournalKills(PlayerData pd, Act3StateSnapshot snapshot)
    {
        foreach (string recordName in JournalRecordNames)
        {
            EnemyJournalKillData.KillData killData = pd.EnemyJournalKillData.GetKillData(recordName);
            snapshot.JournalKills.Add(new JournalKillSnapshot
            {
                RecordName = recordName,
                KillsBefore = killData.Kills,
                HasBeenSeenBefore = killData.HasBeenSeen,
                KillsAfterStartAct3 = killData.Kills,
            });
        }
    }

    private void RestoreJournalKills(PlayerData pd)
    {
        foreach (JournalKillSnapshot entry in JournalKills)
        {
            EnemyJournalKillData.KillData current = pd.EnemyJournalKillData.GetKillData(entry.RecordName);
            if (current.Kills <= entry.KillsAfterStartAct3)
            {
                current.Kills = entry.KillsBefore;
                current.HasBeenSeen = entry.HasBeenSeenBefore;
                pd.EnemyJournalKillData.RecordKillData(entry.RecordName, current);
            }
        }
    }

    private void RestoreEnclaveTubeWall(SceneData? sceneData)
    {
        if (sceneData == null) return;
        if (!EnclaveTubeWallHadEntry)
        {
            sceneData.PersistentBools.Remove(EnclaveTubeScene, EnclaveTubeOneWayWallId);
            return;
        }

        sceneData.PersistentBools.SetValue(new PersistentItemData<bool>
        {
            SceneName = EnclaveTubeScene,
            ID = EnclaveTubeOneWayWallId,
            Value = EnclaveTubeWallPreviousValue,
            IsSemiPersistent = EnclaveTubeWallIsSemiPersistent,
            Mutator = EnclaveTubeWallMutator,
        });
    }

    private static void RefreshGameManagers()
    {
        QuestManager.IncrementVersion();
        CollectableItemManager.IncrementVersion();
    }

    public sealed class QuestCompletionSnapshot
    {
        public bool HasBeenSeen { get; set; }
        public bool IsAccepted { get; set; }
        public int CompletedCount { get; set; }
        public bool IsCompleted { get; set; }
        public bool WasEverCompleted { get; set; }

        public static QuestCompletionSnapshot FromCompletion(QuestCompletionData.Completion c) => new()
        {
            HasBeenSeen = c.HasBeenSeen,
            IsAccepted = c.IsAccepted,
            CompletedCount = c.CompletedCount,
            IsCompleted = c.IsCompleted,
            WasEverCompleted = c.WasEverCompleted,
        };

        public QuestCompletionData.Completion ToCompletion() => new()
        {
            HasBeenSeen = HasBeenSeen,
            IsAccepted = IsAccepted,
            CompletedCount = CompletedCount,
            IsCompleted = IsCompleted,
            WasEverCompleted = WasEverCompleted,
        };
    }

    public sealed class IncompleteQuestSnapshot
    {
        public string QuestName { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public bool WasIncompleteActive { get; set; }
        public QuestCompletionSnapshot Completion { get; set; } = new();
        public int PreviousAmount { get; set; }
        public bool PreviousMateriumCollected { get; set; }
    }

    public sealed class JournalKillSnapshot
    {
        public string RecordName { get; set; } = string.Empty;
        public int KillsBefore { get; set; }
        public bool HasBeenSeenBefore { get; set; }
        public int KillsAfterStartAct3 { get; set; }
    }
}
