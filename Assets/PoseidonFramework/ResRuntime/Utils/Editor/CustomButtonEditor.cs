using Framework;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

[CustomEditor(typeof(CustomButton))]

public class CustomButtonEditor : ButtonEditor
{

    public override void OnInspectorGUI()
    {
        var t = (CustomButton)target;
        if (UnityEngine.UI.Selectable.Transition.Animation == t.transition)
        {
            var tempAnimator = (Animator)EditorGUILayout.ObjectField("Target Animator", t.targetAnimator, typeof(Animator), true);
            if (t.targetAnimator != tempAnimator)
            {
                t.targetAnimator = tempAnimator;
            }
        }
        base.OnInspectorGUI();
        serializedObject.ApplyModifiedProperties();
    }
}

