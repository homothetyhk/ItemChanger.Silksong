using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Silksong.Components;
using ItemChanger.Silksong.Modules;
using ItemChanger.Silksong.Serialization;
using Silksong.FsmUtil;
using System.Diagnostics.CodeAnalysis;

namespace ItemChanger.Silksong.Extensions;

public static class PlayMakerFSMExtensions
{
    extension(GameObject obj)
    {
        /// <summary>
        /// If the object is active, immediately edits its fsm. If it is inactive, adds an <see cref="EditFsmOnEnable"/> to edit the fsm once it is activated.
        /// </summary>
        public void EditFsm(string fsmName, Action<PlayMakerFSM> edit)
        {
            if (obj.activeInHierarchy)
            {
                edit(obj.LocateMyFSM(fsmName));
            }
            else
            {
                EditFsmOnEnable editor = obj.AddComponent<EditFsmOnEnable>();
                editor.FsmName = fsmName;
                editor.Edit = edit;
            }
        }
    }

    extension(FsmState state)
    {
        public void AddDynamicDialogueActions(Func<string> dialogGenerator)
        {
            Guid id = Guid.NewGuid();
            FsmString str = state.Fsm.AddStringVariable(id.ToString());
            state.AddMethod(() => str.Value = dialogGenerator());
            state.AddAction(new RunDialogueV2
            {
                CustomText = str,
                PlayerVoiceTableOverride = new() { Value = null },
                PreventHeroAnimation = false,
                HideDecorators = false,
                TextAlignment = TMProOld.TextAlignmentOptions.TopLeft,
                OffsetY = 0f,
                OverrideContinue = false,
                Target = new() { OwnerOption = OwnerDefaultOption.UseOwner },
            });
        }

        public void AddRunDialogueAction(LanguageString str)
        {
            state.AddAction(new RunDialogue
            {
                Sheet = str.Sheet,
                Key = str.Key,
                PlayerVoiceTableOverride = new() { Value = null },
                PreventHeroAnimation = false,
                HideDecorators = false,
                TextAlignment = TMProOld.TextAlignmentOptions.TopLeft,
                OffsetY = 0f,
                OverrideContinue = false,
                Target = new() { OwnerOption = OwnerDefaultOption.UseOwner },
            });
        }

        /// <summary>
        /// Increase the execution speed of this state. This is a best-effort method and may not support all actions; you may need to add more cases.
        /// FsmVariables are not supported due to their complexity; you must handle named variables manually. Only anonymous values are modified.
        /// </summary>
        /// <param name="hastenFactor">The speed-up factor to apply; 2 = double speed, 0.5 = half speed</param>
        public void Hasten(float hastenFactor)
        {
            List<FsmStateAction> actions = [];
            foreach (FsmStateAction action in state.Actions)
            {
                if (action.Hasten(hastenFactor, out FsmStateAction? hastenAction))
                    actions.Add(hastenAction);
                actions.Add(action);
            }

            state.Actions = [.. actions];
        }
    }

    extension(FsmStateAction action)
    {
        /// <summary>
        /// Increase the speed of the invoking action. This is a best-effort method and may not support all actions; you may need to add more cases.
        /// FsmVariables are not supported due to their complexity; you must handle named variables manually. Only anonymous values are modified.
        /// </summary>
        /// <param name="hastenFactor">The speed-up factor to apply; 2 = double speed, 0.5 = half speed</param>
        /// <param name="hastenAction">An action that should be inserted before this one for custom behaviour.</param>
        /// <returns>True if a new `hastenAction` is returned, false otherwise.</returns>
        public bool Hasten(float hastenFactor, [MaybeNullWhen(false)] out FsmStateAction hastenAction)
        {
            hastenAction = default;

            // This list is not comprehensive; new callers should check for missing actions and add them as they need.
            switch (action)
            {
                case AnimatePositionBy typed:
                    Divide(typed.time);
                    Multiply(typed.speed);
                    Divide(typed.delay);
                    break;
                case AnimatePositionTo typed:
                    Divide(typed.time);
                    Multiply(typed.speed);
                    Divide(typed.delay);
                    break;
                case EaseFsmAction tween:
                    Divide(tween.time);
                    Divide(tween.delay);
                    Multiply(tween.speed);
                    break;
                case ScreenFader typed:
                    Divide(typed.duration);
                    break;
                case Tk2dPlayAnimation typed:
                    hastenAction = new HastenAnimationAction(typed, typed.gameObject, hastenFactor);
                    break;
                case Tk2dPlayAnimationWithEvents typed:
                    hastenAction = new HastenAnimationAction(typed, typed.gameObject, hastenFactor);
                    break;
                case Tk2dSpriteTweenColor typed:
                    Divide(typed.duration);
                    break;
                case TransitionToAudioSnapshot typed:
                    Divide(typed.transitionTime);
                    break;
                case Wait typed:
                    Divide(typed.time);
                    break;
            }
            return hastenAction != default;

            void Multiply(FsmFloat fsmFloat)
            {
                if (!fsmFloat.UsesVariable)
                    fsmFloat.Value *= hastenFactor;
            }
            void Divide(FsmFloat fsmFloat)
            {
                if (!fsmFloat.UsesVariable)
                    fsmFloat.Value /= hastenFactor;
            }
        }
    }
}

file class HastenAnimationAction(FsmStateAction action, FsmOwnerDefault target, float hastenFactor) : FsmStateAction
{
    private tk2dSpriteAnimator? _animator;

    public override void OnEnter()
    {
        GameObject? obj = target.GetSafe(action);
        if (obj == null || !obj.TryGetComponent(out _animator))
            return;

        _animator!.Speed *= hastenFactor;
        Finish();
    }

    public override void OnExit()
    {
        if (_animator == null)
            return;

        _animator.Speed /= hastenFactor;
        _animator = null;
    }
}
