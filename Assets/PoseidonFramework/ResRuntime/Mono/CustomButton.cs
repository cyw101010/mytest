using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

[AddComponentMenu("UI/CustomButton", 30)]
public class CustomButton : Button
{
    [SerializeField]
    public Animator targetAnimator;

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);
        if (!gameObject.activeInHierarchy)
            return;
        if (targetAnimator == null || targetAnimator == animator)
        {
            return;
        }
        string triggerName;
        switch (state)
        {
            case SelectionState.Normal:
                triggerName = animationTriggers.normalTrigger;
                break;
            case SelectionState.Highlighted:
                triggerName = animationTriggers.highlightedTrigger;
                break;
            case SelectionState.Pressed:
                triggerName = animationTriggers.pressedTrigger;
                break;
            case SelectionState.Selected:
                triggerName = animationTriggers.selectedTrigger;
                break;
            case SelectionState.Disabled:
                triggerName = animationTriggers.disabledTrigger;
                break;
            default:
                triggerName = string.Empty;
                break;
        }
        TriggerAnimationTarget(triggerName);
    }


    protected override void InstantClearState()
    {
        base.InstantClearState();
        TriggerAnimationTarget(animationTriggers.normalTrigger);
    }


    void TriggerAnimationTarget(string triggername)
    {
        if (animator == targetAnimator)
        {
            return;
        }
        //#if PACKAGE_ANIMATION
        if (transition != Transition.Animation || targetAnimator == null || !targetAnimator.isActiveAndEnabled || !targetAnimator.hasBoundPlayables || string.IsNullOrEmpty(triggername))
            return;

        targetAnimator.ResetTrigger(animationTriggers.normalTrigger);
        targetAnimator.ResetTrigger(animationTriggers.highlightedTrigger);
        targetAnimator.ResetTrigger(animationTriggers.pressedTrigger);
        targetAnimator.ResetTrigger(animationTriggers.selectedTrigger);
        targetAnimator.ResetTrigger(animationTriggers.disabledTrigger);

        targetAnimator.SetTrigger(triggername);
        //#endif
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        // OnValidate can be called before OnEnable, this makes it unsafe to access other components
        // since they might not have been initialized yet.
        // OnSetProperty potentially access Animator or Graphics. (case 618186)
        if (isActiveAndEnabled)
        {
            if (!interactable && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
                EventSystem.current.SetSelectedGameObject(null);

            TriggerAnimationTarget(animationTriggers.normalTrigger);
            // And now go to the right state.
            DoStateTransition(currentSelectionState, true);
        }
    }

#endif // if UNITY_EDITOR

}