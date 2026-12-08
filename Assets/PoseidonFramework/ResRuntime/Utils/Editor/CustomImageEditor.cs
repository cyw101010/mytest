using UnityEditor;
using UnityEditor.UI;
using UnityEngine;


[CustomEditor(typeof(CustomImage))]
public class CustomImageEditor : ImageEditor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var customImage = (CustomImage)target;

        // 添加Mesh选择器
        customImage.newMesh = (Mesh)EditorGUILayout.ObjectField("New Mesh", customImage.newMesh, typeof(Mesh), false);

        // 检查是否有更改，并标记场景脏
        if (GUI.changed)
        {
            EditorUtility.SetDirty(customImage);
        }
    }
}