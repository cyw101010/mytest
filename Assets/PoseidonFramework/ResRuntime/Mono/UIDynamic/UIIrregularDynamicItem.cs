using UnityEngine;
using System.Collections;

/// <summary>
/// 动态容器下的子节点，自动添加
/// @author:dingjie
/// </summary>
[DisallowMultipleComponent]
public class UIIrregularDynamicItem : MonoBehaviour
{
    public UIIrregularDynamic root;
    /// <summary>
    /// 位置
    /// </summary>
    /// <value>The index.</value>
    public int Index
    {
        get;
        set;
    }
}