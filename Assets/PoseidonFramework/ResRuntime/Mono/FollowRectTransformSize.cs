using UnityEngine;

/// <summary>
/// 同步另一个 RectTransform 的大小（宽/高）。
/// - 支持运行时
/// - 支持编辑器下（非 Play）实时预览（ExecuteAlways）
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("Poseidon/UI/Copy RectTransform Size")]
public sealed class FollowRectTransformSize : MonoBehaviour
{
    public enum CopyMode
    {
        /// <summary>
        /// 使用目标 RectTransform.rect 的真实宽高，并用 SetSizeWithCurrentAnchors 进行同步（推荐，支持 Stretch Anchor）。
        /// </summary>
        RectSize = 0,

        /// <summary>
        /// 直接同步 sizeDelta（需要两者锚点配置一致才直观）。
        /// </summary>
        SizeDelta = 1,
    }

    [SerializeField] private RectTransform _target;

    [Header("Options")]
    [SerializeField] private CopyMode _mode = CopyMode.RectSize;
    [SerializeField] private bool _copyWidth = true;
    [SerializeField] private bool _copyHeight = true;

    private RectTransform _self;

    private void Awake()
    {
        Cache();
        Sync();
    }

    private void OnEnable()
    {
        Cache();
        Sync();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        Cache();
        Sync();
    }
#endif

    // 用 LateUpdate 更不容易被布局系统（LayoutGroup/ContentSizeFitter）在同帧覆盖
    private void LateUpdate()
    {
        Sync();
    }

    private void Cache()
    {
        if (!_self) _self = transform as RectTransform;
    }

    private void Sync()
    {
        if (!_self || !_target) return;
        if (ReferenceEquals(_self, _target)) return;
        if (!_copyWidth && !_copyHeight) return;

        switch (_mode)
        {
            case CopyMode.RectSize:
            {
                if (_copyWidth)
                {
                    float w = _target.rect.width;
                    if (!Mathf.Approximately(_self.rect.width, w))
                        _self.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, w);
                }

                if (_copyHeight)
                {
                    float h = _target.rect.height;
                    if (!Mathf.Approximately(_self.rect.height, h))
                        _self.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
                }

                break;
            }

            case CopyMode.SizeDelta:
            {
                var sd = _self.sizeDelta;
                var targetSd = _target.sizeDelta;

                if (_copyWidth) sd.x = targetSd.x;
                if (_copyHeight) sd.y = targetSd.y;

                if (_self.sizeDelta != sd)
                    _self.sizeDelta = sd;

                break;
            }
        }
    }
}

