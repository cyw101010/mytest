using DragonPlus.Localization;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LocalizeTextMeshProUGUI)), CanEditMultipleObjects]
public class LocalizeTextMeshProUGUIEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        LocalizeTextMeshProUGUI targetScript = (LocalizeTextMeshProUGUI)target;
        if (GUILayout.Button("刷新材质"))
        {
            targetScript.RefreshMaterialName();
        }
    }
}