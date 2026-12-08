using UnityEngine;

namespace BlockPuzzle3.Rendering
{
    /// <summary>
    /// Editor/运行时可直接在 Inspector 调整 Block/Wall 的全局调色参数。
    /// 依赖：BlockPuzzle/Lit (Local ColorAdjust + NeutralTonemap) shader 读取全局参数 _BP_*。
    /// </summary>
    [ExecuteAlways]
    public sealed class BlockPuzzleColorGradeController : MonoBehaviour
    {
        [Header("Config")]
        [Tooltip("策划调参并保存的配置资产（.asset）。")]
        public BlockPuzzleColorGradeConfig config;

        void OnEnable() => Apply();
        void OnValidate() => Apply();

        void Update()
        {
            if (Application.isPlaying)
            {
                Apply();
                return;
            }
            // 编辑器下是否预览由 config.applyInEditMode 决定
            Apply();
        }

        [ContextMenu("Apply Now")]
        public void Apply()
        {
            if (config == null)
                return;
            config.Apply();
        }
    }
}

