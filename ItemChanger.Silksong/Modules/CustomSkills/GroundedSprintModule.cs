using System.Runtime.CompilerServices;
using GlobalEnums;
using HutongGames.PlayMaker;
using ItemChanger.Silksong.Extensions;
using MonoDetour.DetourTypes;
using Silksong.FsmUtil;
using UnityEngine;

namespace ItemChanger.Silksong.Modules.CustomSkills;

/// <summary>
/// Allows sprinting while grounded without granting air dash, air sprint, or shuttlecock jumps.
/// Defers to vanilla Swift Step (and <see cref="SplitSwiftStep"/>) whenever <see cref="PlayerData.hasDash"/> is true.
/// </summary>
public class GroundedSprintModule : CustomSkillModule
{
#pragma warning disable IDE1006
    public bool hasGroundedSprint { get; set; }
#pragma warning restore IDE1006

    private const double SprintStartCooldown = 0.50;

    private static readonly HashSet<string> StatesNeedingEndTransition = new(StringComparer.Ordinal)
    {
        "Start Sprint", "Start Speed", "Start Speed 2", "Ground Dir", "Ground Sprint L",
        "Ground Sprint R", "Air Dir", "Allow Air Jump", "Allow Air Jump 2",
        "Turn Anim", "Turn", "Backflip Jump", "Jump Antic", "Jump",
    };

    private static readonly HashSet<string> ActiveSprintStates = new(StatesNeedingEndTransition, StringComparer.Ordinal)
    {
        "Air Sprint L", "Air Sprint R", "Air Sprint Loop",
    };

    private readonly ConditionalWeakTable<PlayMakerFSM, object> _patchedFsms = new();
    private readonly List<(WeakReference<PlayMakerFSM> Fsm, List<(FsmState State, FsmTransition Transition)> Added)> _trackedTransitions = [];

    private bool _wasOnGround = true;
    private bool _gsAirClampActive;
    private double _nextSprintStartTime;

    public override IEnumerable<string> GettableSkillBools() => [nameof(hasGroundedSprint)];
    public override IEnumerable<string> SettableSkillBools() => [nameof(hasGroundedSprint)];

    public override bool GetBool(string boolName) =>
        boolName == nameof(hasGroundedSprint) ? hasGroundedSprint : throw UnsupportedBoolName(boolName);

    public override void SetBool(string boolName, bool value)
    {
        if (boolName != nameof(hasGroundedSprint)) throw UnsupportedBoolName(boolName);
        hasGroundedSprint = value;
    }

    protected override void DoLoad()
    {
        base.DoLoad();
        _wasOnGround = true;
        _gsAirClampActive = false;
        _nextSprintStartTime = 0.0;

        Using(Md.InventoryItemConditional.Evaluate.Prefix(OverrideInventoryDisplayTest));
        Using(Md.HeroController.CanJump.Postfix(OnCanJump));
        Using(Md.HeroController.Update.Prefix(OnHeroUpdatePrefix));
        Using(Md.HeroController.Update.Postfix(OnHeroUpdatePostfix));
        Using(Md.HeroController.FixedUpdate.Prefix(OnHeroFixedUpdatePrefix));
        Using(Md.HeroController.FixedUpdate.Postfix(OnHeroFixedUpdatePostfix));
        Using(Md.HeroController.LeftGround.Prefix(OnLeftGroundPrefix));
        Using(Md.HeroController.LeftGround.Postfix(OnLeftGroundPostfix));
        Using(Md.HeroController.HeroJump_System_Boolean.Prefix(OnHeroJump));
        Using(Md.HeroController.OnShuttleCockJump.ControlFlowPrefix(OnShuttleCockJump));
    }

    protected override void DoUnload()
    {
        foreach ((WeakReference<PlayMakerFSM> fsmRef, List<(FsmState State, FsmTransition Transition)> added) in _trackedTransitions)
        {
            if (!fsmRef.TryGetTarget(out PlayMakerFSM fsm) || !fsm) continue;
            foreach ((FsmState state, FsmTransition transition) in added)
            {
                if (state.Transitions != null && Array.IndexOf(state.Transitions, transition) >= 0)
                    state.Transitions = [.. state.Transitions.Where(t => !ReferenceEquals(t, transition))];
            }
        }
        _trackedTransitions.Clear();
        _patchedFsms.Clear();
        _gsAirClampActive = false;
        _nextSprintStartTime = 0.0;
        base.DoUnload();
    }

    private bool ShouldUseGroundedSprint() =>
        hasGroundedSprint
        && PlayerData.instance is PlayerData pd
        // Read through GetBool so SplitSwiftStep's directional hasDash is respected.
        && !pd.GetBool(nameof(PlayerData.hasDash));

    private void OverrideInventoryDisplayTest(InventoryItemConditional self)
    {
        if (!hasGroundedSprint || PlayerData.instance is not { hasDash: false }) return;
        if (ActiveProfile?.Modules.Get<SplitSwiftStep>() is { hasDashAny: true }) return;
        if (self.Test.IsSingleTest(out PlayerDataTest.Test t) && t.FieldName == nameof(PlayerData.hasDash))
            self.Test.Modify(test => { test.FieldName = nameof(hasGroundedSprint); return test; });
    }

    // Vanilla CanJump rejects isSprinting (expecting shuttlecock); allow normal grounded jump instead.
    private void OnCanJump(HeroController self, ref bool returnValue)
    {
        if (returnValue || !ShouldUseGroundedSprint()) return;
        if (!self.cState.isSprinting && !self.cState.isBackSprinting) return;
        if (self.cState.onGround && !self.controlReqlinquished && self.acceptingInput
            && !self.cState.transitioning && !self.cState.dashing && !self.cState.jumping
            && !self.cState.hazardDeath && !self.cState.hazardRespawning && !self.cState.dead)
            returnValue = true;
    }

    private ReturnFlow OnShuttleCockJump(HeroController self) =>
        ShouldUseGroundedSprint() ? ReturnFlow.SkipOriginal : ReturnFlow.None;

    private void OnHeroJump(HeroController self, ref bool checkSprint)
    {
        if (!ShouldUseGroundedSprint()) return;
        bool wasSprinting = IsSprintActive(self);
        checkSprint = false;
        self.PreventShuttlecock();
        self.sprintBufferSteps = 0;
        self.syncBufferSteps = false;
        self.noShuttlecockTime = Time.timeAsDouble + 5.0;
        if (wasSprinting)
        {
            _gsAirClampActive = true;
            SoftCancelSprint(self, sendFsmEvent: true, clampAirSpeed: false);
        }
        self.cState.shuttleCock = false;
    }

    private void OnLeftGroundPrefix(HeroController self, ref bool setState)
    {
        if (!ShouldUseGroundedSprint()) return;
        if (IsSprintActive(self)) _gsAirClampActive = true;
        self.cState.isSprinting = false;
        self.cState.isBackSprinting = false;
        self.sprintBufferSteps = 0;
        self.syncBufferSteps = false;
    }

    private void OnLeftGroundPostfix(HeroController self, ref bool setState)
    {
        if (!ShouldUseGroundedSprint()) return;
        if (_gsAirClampActive || IsSprintActive(self))
            SoftCancelSprint(self, sendFsmEvent: true, clampAirSpeed: true);
    }

    private void OnHeroUpdatePrefix(HeroController self)
    {
        if (!ShouldUseGroundedSprint()) return;
        if (InputHandler.Instance?.inputActions.Jump.WasPressed == true && self.cState.onGround && IsSprintActive(self))
        {
            _gsAirClampActive = true;
            SoftCancelSprint(self, sendFsmEvent: true, clampAirSpeed: false);
            self.cState.shuttleCock = false;
            self.PreventShuttlecock();
        }
    }

    private void OnHeroUpdatePostfix(HeroController self) => TickGuards(self, physics: false);
    private void OnHeroFixedUpdatePostfix(HeroController self) => TickGuards(self, physics: true);

    // Clear sprint state before FixedUpdate runs so HeroController.Jump() (gated on !isSprinting) applies full JUMP_SPEED.
    private void OnHeroFixedUpdatePrefix(HeroController self)
    {
        if (!ShouldUseGroundedSprint()) return;
        bool airborne = !IsStrictlyGrounded(self, forStart: false)
            || self.cState.jumping || self.cState.doubleJumping
            || self.cState.downSpiking || self.cState.downSpikeAntic || self.cState.shuttleCock;
        if (!airborne) return;

        if (self.sprintFSM) EnsureSprintFsmPatched(self.sprintFSM);
        if (IsSprintActive(self, includeDashed: true))
        {
            _gsAirClampActive = true;
            SendSprintExitEvent(self.sprintFSM);
        }
        ClearSprintState(self);
    }

    private void TickGuards(HeroController hc, bool physics)
    {
        if (!ShouldUseGroundedSprint())
        {
            _wasOnGround = hc.cState.onGround;
            _gsAirClampActive = false;
            return;
        }

        if (hc.sprintFSM) EnsureSprintFsmPatched(hc.sprintFSM);
        hc.PreventShuttlecock();
        hc.noShuttlecockTime = Time.timeAsDouble + 1.0;

        bool grounded = IsStrictlyGrounded(hc, forStart: false);
        bool busyAir = hc.cState.jumping || hc.cState.doubleJumping
            || hc.cState.downSpiking || hc.cState.downSpikeAntic || hc.cState.attacking;

        if (_wasOnGround && !grounded && IsSprintActive(hc))
        {
            _gsAirClampActive = true;
            SoftCancelSprint(hc, sendFsmEvent: true, clampAirSpeed: true);
        }
        _wasOnGround = grounded;

        if (!grounded || busyAir)
        {
            if (IsSprintActive(hc, includeDashed: true))
            {
                _gsAirClampActive = true;
                SoftCancelSprint(hc, sendFsmEvent: true, clampAirSpeed: !ShouldBypassAirClamp(hc));
            }
            else
            {
                ClearSprintSpeedAdd(hc);
            }
            if (physics && !grounded) UpdateAndApplyScopedAirClamp(hc);
            return;
        }

        _gsAirClampActive = false;
        if (InputHandler.Instance?.inputActions.Dash.IsPressed == true)
            TryStartGroundedSprint(hc);
    }

    private void TryStartGroundedSprint(HeroController hc)
    {
        PlayMakerFSM? fsm = hc.sprintFSM;
        if (!fsm) return;
        EnsureSprintFsmPatched(fsm);

        // MANTLE SPRINT skips Try/CheckHeroCanSprint, so gate it to Idle, strict ground, cooldown, and safety checks.
        if (fsm.ActiveStateName != "Idle" || !IsStrictlyGrounded(hc, forStart: true) || Time.timeAsDouble < _nextSprintStartTime
            || !hc.acceptingInput || hc.controlReqlinquished || hc.IsInputBlocked() || hc.IsPaused()
            || hc.cState.dead || hc.cState.hazardDeath || hc.cState.hazardRespawning || hc.cState.transitioning
            || hc.cState.dashing || hc.cState.backDashing || hc.cState.preventDash || hc.cState.attacking
            || hc.cState.isBinding || hc.cState.isToolThrowing || !hc.CanSprint() || IsTouchingWallInSprintDirection(hc))
            return;

        _nextSprintStartTime = Time.timeAsDouble + SprintStartCooldown;
        _gsAirClampActive = false;
        fsm.SendEvent("MANTLE SPRINT");
    }

    private static bool IsStrictlyGrounded(HeroController hc, bool forStart) =>
        hc.cState.onGround
        && !hc.cState.wallSliding && !hc.cState.wallClinging && !hc.cState.wallScrambling
        && (!forStart || (!hc.cState.jumping && !hc.cState.falling && !hc.cState.doubleJumping
            && !hc.cState.downSpiking && !hc.cState.downSpikeAntic))
        && hc.col2d && hc.CheckTouchingGround();

    private static bool IsTouchingWallInSprintDirection(HeroController hc)
    {
        bool wantRight = hc.cState.facingRight;
        if (InputHandler.Instance is InputHandler ih)
        {
            bool left = ih.inputActions.Left.IsPressed, right = ih.inputActions.Right.IsPressed;
            if (left != right) wantRight = right;
        }
        // Wait for facing to match input before starting (Start Sprint reads localScale.x).
        if (wantRight != hc.cState.facingRight) return true;
        return hc.col2d && hc.CheckStillTouchingWall(wantRight ? CollisionSide.right : CollisionSide.left, checkTop: true, checkNonSliders: false);
    }

    private void EnsureSprintFsmPatched(PlayMakerFSM fsm)
    {
        if (_patchedFsms.TryGetValue(fsm, out _)) return;
        _patchedFsms.Add(fsm, new object());

        List<(FsmState State, FsmTransition Transition)> added = [];
        foreach (string stateName in StatesNeedingEndTransition)
        {
            FsmState? state = fsm.GetState(stateName);
            if (state == null || state.Transitions.Any(t => t.EventName == "END")) continue;
            state.AddTransition("END", "Regain Control Normal");
            if (state.Transitions.LastOrDefault(t => t.EventName == "END") is FsmTransition t)
                added.Add((state, t));
        }
        if (added.Count > 0)
        {
            _trackedTransitions.RemoveAll(e => !e.Fsm.TryGetTarget(out PlayMakerFSM target) || !target);
            _trackedTransitions.Add((new WeakReference<PlayMakerFSM>(fsm), added));
        }
    }

    private void SoftCancelSprint(HeroController hc, bool sendFsmEvent, bool clampAirSpeed)
    {
        if (sendFsmEvent) SendSprintExitEvent(hc.sprintFSM);
        ClearSprintState(hc);
        if (clampAirSpeed && _gsAirClampActive && !IsStrictlyGrounded(hc, forStart: false))
            UpdateAndApplyScopedAirClamp(hc);
    }

    private static void ClearSprintState(HeroController hc)
    {
        hc.cState.isSprinting = false;
        hc.cState.isBackSprinting = false;
        hc.cState.shuttleCock = false;
        hc.sprintBufferSteps = 0;
        hc.syncBufferSteps = false;
        ClearSprintSpeedAdd(hc);
        if (hc.sprintFSM && hc.sprintFSM.FsmVariables.GetFsmBool("Is Sprinting") is FsmBool isSprint)
            isSprint.Value = false;
    }

    private void SendSprintExitEvent(PlayMakerFSM? fsm)
    {
        if (!fsm) return;
        EnsureSprintFsmPatched(fsm);
        string state = fsm.ActiveStateName;
        if (state == "Dashed") fsm.SendEvent("CANCEL SPRINT");
        else if (ActiveSprintStates.Contains(state)) fsm.SendEvent("END"); // Never SPRINT CANCEL, which drops control.
    }

    private static bool ShouldBypassAirClamp(HeroController hc) =>
        hc.cState.floating || hc.cState.attacking || hc.cState.downAttacking || hc.cState.downSpiking
        || hc.cState.downSpikeAntic || hc.cState.wallSliding || hc.cState.wallClinging || hc.cState.wallScrambling
        || hc.cState.wallJumping || hc.cState.isHarpoonDashing || hc.cState.dashing || hc.cState.airDashing
        || hc.cState.shadowDashing || hc.cState.isBinding || SlideSurface.IsHeroInside || SlideSurface.IsHeroSliding
        || (hc.controlReqlinquished && !IsSprintFsmActive(hc));

    private void UpdateAndApplyScopedAirClamp(HeroController hc)
    {
        if (!_gsAirClampActive) return;
        if (ShouldBypassAirClamp(hc) || !hc.rb2d) { _gsAirClampActive = false; return; }

        float max = Mathf.Abs(hc.GetRunSpeed());
        if (max < 0.01f) max = 8.25f;

        Vector2 v = hc.rb2d.linearVelocity;
        if (Mathf.Abs(v.x) > max)
        {
            v.x = Mathf.Sign(v.x) * max;
            hc.rb2d.linearVelocity = v;
        }
        else if (!IsSprintFsmActive(hc))
        {
            _gsAirClampActive = false;
        }
    }

    private static bool IsSprintFsmActive(HeroController hc) =>
        hc.sprintFSM && ActiveSprintStates.Contains(hc.sprintFSM.ActiveStateName);

    private static bool IsSprintActive(HeroController hc, bool includeDashed = false) =>
        hc.cState.isSprinting || hc.cState.isBackSprinting || IsSprintFsmActive(hc)
        || (includeDashed && hc.sprintFSM && hc.sprintFSM.ActiveStateName == "Dashed");

    private static void ClearSprintSpeedAdd(HeroController hc)
    {
        if (hc.sprintSpeedAddFloat != null) hc.sprintSpeedAddFloat.Value = 0f;
    }
}
