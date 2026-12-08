using UnityEngine;

namespace BlockPuzzle3.Rendering
{
    /// <summary>
    /// 可保存的调色配置（策划在 Inspector 调完会写入 .asset）。
    /// 用于 BlockPuzzle/Lit (Local ColorAdjust + NeutralTonemap) 的全局参数 _BP_*。
    /// </summary>
    [CreateAssetMenu(menuName = "BlockPuzzle/Rendering/Block & Wall Color Grade Config", fileName = "BlockWallColorGrade")]
    public sealed class BlockPuzzleColorGradeConfig : ScriptableObject
    {
        [Header("Block/Wall Color Grade (Global)")]
        [Tooltip("以 EV 为单位：color *= 2^EV")]
        public float exposureEV = -1.16f;

        [Range(-100f, 100f)]
        public float contrast = 23f;

        [Range(-100f, 100f)]
        public float saturation = 40f;

        public bool useNeutralTonemap = true;

        [Header("Preview")]
        [Tooltip("在编辑器里改动该 asset 时，是否立刻预览到场景/游戏视图")]
        public bool applyInEditMode = true;

        public void Apply()
        {
            BlockPuzzleColorGradeGlobals.Apply(exposureEV, contrast, saturation, useNeutralTonemap);
        }

        private void OnValidate()
        {
            if (!Application.isPlaying && !applyInEditMode)
                return;
            Apply();
        }
    }
}

