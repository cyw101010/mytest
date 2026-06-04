using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class Tool
{

    [MenuItem("Assets/Tool/tt")]
    public static void HandleTest()
    {
        var theGo = (GameObject)Selection.activeObject;
        if (theGo)
        {
            StringBuilder sb = new StringBuilder();
            var theMrs = theGo.GetComponentsInChildren<MeshRenderer>();
            foreach (var mr in theMrs)
            {
                sb.Append($"{mr.gameObject.name},");
            }
            Debug.Log($"{theGo.name}:{sb.ToString()}");
        }
        
    }
}
