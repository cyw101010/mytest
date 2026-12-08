using UnityEngine;

namespace BlockPuzzle3.Rendering
{
    /// <summary>
    /// Block/Wall 专用的“局部调色/Neutral”全局参数。
    /// 说明：shader 里读的是全局 uniform（不在材质 Inspector 里调），因此动态加载的材质也会自动生效。
    /// </summary>
    public static class BlockPuzzleColorGradeGlobals
    {
        public const string ExposureEV = "_BP_ExposureEV";              // float, EV
        public const string Contrast = "_BP_Contrast";                  // float, -100..100
        public const string Saturation = "_BP_Saturation";              // float, -100..100
        public const string UseNeutralTonemap = "_BP_UseNeutralTonemap"; // float, 0/1

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitDefaults()
        {
            // 默认值：按你之前 Volume 的那组常用参数初始化（你也可以在游戏启动/配置下发后再覆盖）
            Apply(exposureEV: -1.16f, contrast: 23f, saturation: 40f, useNeutralTonemap: true);
        }

        public static void Apply(float exposureEV, float contrast, float saturation, bool useNeutralTonemap = true)
        {
            Shader.SetGlobalFloat(ExposureEV, exposureEV);
            Shader.SetGlobalFloat(Contrast, contrast);
            Shader.SetGlobalFloat(Saturation, saturation);
            Shader.SetGlobalFloat(UseNeutralTonemap, useNeutralTonemap ? 1f : 0f);
        }
    }
}

