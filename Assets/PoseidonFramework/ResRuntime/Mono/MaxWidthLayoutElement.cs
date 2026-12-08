using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

/// <summary>
/// 类似 Unity 自带 LayoutElement，但额外支持 maxWidth：
/// - 宽度超过 maxWidth 时，preferredWidth 会被限制为 maxWidth
/// - 如果该节点上有 Text / TMP_Text，会按 “width=maxWidth” 重新计算 preferredHeight（常用于换行导致高度变高）
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("Poseidon/UI/Max Width Layout Element")]
public class MaxWidthLayoutElement : UIBehaviour, ILayoutElement, ILayoutIgnorer
{
    [SerializeField] private bool m_IgnoreLayout = false;

    // 与 LayoutElement 行为一致：< 0 表示不覆盖，让系统从其它 ILayoutElement 取值
    [SerializeField] private float m_MinWidth = -1;
    [SerializeField] private float m_PreferredWidth = -1;
    [SerializeField] private float m_FlexibleWidth = -1;

    [SerializeField] private float m_MinHeight = -1;
    [SerializeField] private float m_PreferredHeight = -1;
    [SerializeField] private float m_FlexibleHeight = -1;

    [Header("Extra")]
    [Tooltip("最大宽度（< 0 表示不限制）")]
    [SerializeField] private float m_MaxWidth = -1;

    [Tooltip("当超过最大宽度时，尝试用 Text/TMP_Text 按 width=maxWidth 计算 preferredHeight")]
    [SerializeField] private bool m_WrapHeightWhenOverMaxWidth = true;

    [SerializeField] private int m_LayoutPriority = 1;

    private RectTransform _rectTransform;
    private TMP_Text _tmpText;
    private Text _uGuiText;

    private float _calculatedMinWidth;
    private float _calculatedPreferredWidth;
    private float _calculatedFlexibleWidth;
    private float _calculatedMinHeight;
    private float _calculatedPreferredHeight;
    private float _calculatedFlexibleHeight;

    private float _basePreferredWidth; // 未经过 maxWidth 限制的 preferredWidth，用于判断是否需要“换行撑高”

    public bool ignoreLayout
    {
        get => m_IgnoreLayout;
        set
        {
            if (m_IgnoreLayout == value) return;
            m_IgnoreLayout = value;
            SetDirty();
        }
    }

    public float minWidth
    {
        get => _calculatedMinWidth;
        set
        {
            if (Mathf.Approximately(m_MinWidth, value)) return;
            m_MinWidth = value;
            SetDirty();
        }
    }

    public float preferredWidth
    {
        get => _calculatedPreferredWidth;
        set
        {
            if (Mathf.Approximately(m_PreferredWidth, value)) return;
            m_PreferredWidth = value;
            SetDirty();
        }
    }

    public float flexibleWidth
    {
        get => _calculatedFlexibleWidth;
        set
        {
            if (Mathf.Approximately(m_FlexibleWidth, value)) return;
            m_FlexibleWidth = value;
            SetDirty();
        }
    }

    public float minHeight
    {
        get => _calculatedMinHeight;
        set
        {
            if (Mathf.Approximately(m_MinHeight, value)) return;
            m_MinHeight = value;
            SetDirty();
        }
    }

    public float preferredHeight
    {
        get => _calculatedPreferredHeight;
        set
        {
            if (Mathf.Approximately(m_PreferredHeight, value)) return;
            m_PreferredHeight = value;
            SetDirty();
        }
    }

    public float flexibleHeight
    {
        get => _calculatedFlexibleHeight;
        set
        {
            if (Mathf.Approximately(m_FlexibleHeight, value)) return;
            m_FlexibleHeight = value;
            SetDirty();
        }
    }

    public int layoutPriority
    {
        get => m_LayoutPriority;
        set
        {
            if (m_LayoutPriority == value) return;
            m_LayoutPriority = value;
            SetDirty();
        }
    }

    public float maxWidth
    {
        get => m_MaxWidth;
        set
        {
            if (Mathf.Approximately(m_MaxWidth, value)) return;
            m_MaxWidth = value;
            SetDirty();
        }
    }

    public bool wrapHeightWhenOverMaxWidth
    {
        get => m_WrapHeightWhenOverMaxWidth;
        set
        {
            if (m_WrapHeightWhenOverMaxWidth == value) return;
            m_WrapHeightWhenOverMaxWidth = value;
            SetDirty();
        }
    }

    protected override void Awake()
    {
        base.Awake();
        CacheRefs();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        CacheRefs();
        SetDirty();
    }

    protected override void OnTransformParentChanged()
    {
        base.OnTransformParentChanged();
        SetDirty();
    }

    protected override void OnDisable()
    {
        SetDirty();
        base.OnDisable();
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        CacheRefs();
        SetDirty();
    }
#endif

    public void CalculateLayoutInputHorizontal()
    {
        if (ignoreLayout)
        {
            _calculatedMinWidth = _calculatedPreferredWidth = _calculatedFlexibleWidth = 0;
            _basePreferredWidth = 0;
            return;
        }

        float baseMin = m_MinWidth >= 0 ? m_MinWidth : GetOtherLayoutProperty(e => e.minWidth, 0);
        float basePreferred = m_PreferredWidth >= 0 ? m_PreferredWidth : GetOtherLayoutProperty(e => e.preferredWidth, baseMin);
        float baseFlexible = m_FlexibleWidth >= 0 ? m_FlexibleWidth : GetOtherLayoutProperty(e => e.flexibleWidth, 0);

        // 记录“未受 maxWidth 影响”的 preferredWidth，供垂直方向判断是否需要用 maxWidth 重算高度
        _basePreferredWidth = basePreferred;

        if (m_MaxWidth >= 0)
        {
            baseMin = Mathf.Min(baseMin, m_MaxWidth);
            basePreferred = Mathf.Min(basePreferred, m_MaxWidth);
        }

        // preferred 不得小于 min
        basePreferred = Mathf.Max(basePreferred, baseMin);

        _calculatedMinWidth = baseMin;
        _calculatedPreferredWidth = basePreferred;
        _calculatedFlexibleWidth = baseFlexible;
    }

    public void CalculateLayoutInputVertical()
    {
        if (ignoreLayout)
        {
            _calculatedMinHeight = _calculatedPreferredHeight = _calculatedFlexibleHeight = 0;
            return;
        }

        float baseMin = m_MinHeight >= 0 ? m_MinHeight : GetOtherLayoutProperty(e => e.minHeight, 0);
        float basePreferred = m_PreferredHeight >= 0 ? m_PreferredHeight : GetOtherLayoutProperty(e => e.preferredHeight, baseMin);
        float baseFlexible = m_FlexibleHeight >= 0 ? m_FlexibleHeight : GetOtherLayoutProperty(e => e.flexibleHeight, 0);

        // 当发生“宽度超过 maxWidth”时，优先用 Text / TMP_Text 按 width=maxWidth 重新计算 preferredHeight
        if (m_WrapHeightWhenOverMaxWidth && m_MaxWidth >= 0 && _basePreferredWidth > m_MaxWidth + 0.0001f)
        {
            float wrapped = TryGetPreferredHeightByWidth(m_MaxWidth);
            if (wrapped >= 0)
            {
                basePreferred = Mathf.Max(basePreferred, wrapped);
            }
        }

        basePreferred = Mathf.Max(basePreferred, baseMin);

        _calculatedMinHeight = baseMin;
        _calculatedPreferredHeight = basePreferred;
        _calculatedFlexibleHeight = baseFlexible;
    }

    private void CacheRefs()
    {
        if (!_rectTransform) _rectTransform = transform as RectTransform;
        if (!_tmpText) _tmpText = GetComponent<TMP_Text>();
        if (!_uGuiText) _uGuiText = GetComponent<Text>();
    }

    private float TryGetPreferredHeightByWidth(float width)
    {
        if (width <= 0) return -1;

        // TMP 优先
        if (_tmpText && _tmpText.isActiveAndEnabled)
        {
            // 注意：用 Infinity 表示不限制高度，让 TMP 按 width 计算换行后的高度
            return _tmpText.GetPreferredValues(_tmpText.text, width, Mathf.Infinity).y;
        }

        if (_uGuiText && _uGuiText.isActiveAndEnabled)
        {
            // UGUI Text：使用 TextGenerator 按指定宽度计算首选高度
            var settings = _uGuiText.GetGenerationSettings(new Vector2(width, 100000f));
            float h = _uGuiText.cachedTextGeneratorForLayout.GetPreferredHeight(_uGuiText.text, settings);
            return h / _uGuiText.pixelsPerUnit;
        }

        return -1;
    }

    private float GetOtherLayoutProperty(Func<ILayoutElement, float> property, float defaultValue)
    {
        float result = defaultValue;
        int maxPriority = int.MinValue;

        var elements = ListPool<ILayoutElement>.Get();
        try
        {
            GetComponents(elements);
            for (int i = 0; i < elements.Count; i++)
            {
                var e = elements[i];
                if (e == null || ReferenceEquals(e, this)) continue;

                if (!IsActiveLayoutElement(e)) continue;

                float v = property(e);
                if (v < 0) continue;

                int p = e.layoutPriority;
                if (p > maxPriority)
                {
                    maxPriority = p;
                    result = v;
                }
                else if (p == maxPriority)
                {
                    // LayoutUtility 的策略基本是：同优先级取最大值
                    result = Mathf.Max(result, v);
                }
            }
        }
        finally
        {
            ListPool<ILayoutElement>.Release(elements);
        }

        return result;
    }

    private static bool IsActiveLayoutElement(ILayoutElement e)
    {
        if (e is Behaviour b && !b.isActiveAndEnabled) return false;
        if (e is ILayoutIgnorer ignorer && ignorer.ignoreLayout) return false;
        return true;
    }

    private void SetDirty()
    {
        if (!IsActive()) return;
        if (!_rectTransform) _rectTransform = transform as RectTransform;
        if (!_rectTransform) return;
        LayoutRebuilder.MarkLayoutForRebuild(_rectTransform);
    }

    // UnityEngine.UI 内部有 ListPool，这里简单抄一个轻量版本避免 GC
    private static class ListPool<T>
    {
        private static readonly System.Collections.Generic.Stack<System.Collections.Generic.List<T>> Pool =
            new System.Collections.Generic.Stack<System.Collections.Generic.List<T>>();

        public static System.Collections.Generic.List<T> Get()
        {
            return Pool.Count > 0 ? Pool.Pop() : new System.Collections.Generic.List<T>();
        }

        public static void Release(System.Collections.Generic.List<T> toRelease)
        {
            toRelease.Clear();
            Pool.Push(toRelease);
        }
    }
}


