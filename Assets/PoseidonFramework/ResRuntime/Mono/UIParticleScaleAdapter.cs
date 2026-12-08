using Coffee.UIExtensions;
using UnityEngine;

namespace Framework
{
    public class UIParticleScaleAdapter : MonoBehaviour
    {
        public int min;
        public int max;

        // 屏幕分辨率是获取的，1720对应222倍，1365对应180倍，线性插值
        private void OnEnable()
        {
            if (!TryGetComponent(out UIParticle particle)) return;

            var t = InverseLerpUnclamped((float)1365 / 768, (float)1720 / 768, (float)Screen.height / Screen.width);
            particle.scale = Mathf.LerpUnclamped(min, max, t);
        }

        private static float InverseLerpUnclamped(float a, float b, float value)
        {
            if (b - a == 0) return 0;
            return (value - a) / (b - a);
        }
    }
}