using System;
using UnityEngine;

namespace DragonU3DSDK.Asset
{
    [Serializable]
    public class PretreatmentStreamDelegate : ScriptableObject
    {
        public virtual void ExecutePretreatment()
        {
            Debug.LogError("PretreatmentStreamDelegate.ExecutePretreatment");
        }
    }
}