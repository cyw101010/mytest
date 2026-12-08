using Framework.Utils;
using Lofelt.NiceVibrations;
using UnityEngine;

namespace PoseidonFramework.Utils
{
    public class VibrateTool
    {
        public static void Selection()
        {
            if (!Settings.Instance.VibrateSwitch)
            {
                return;
            }

#if UNITY_EDITOR
            LogTool.Info(() => "Vibrate Selection");
#endif

#if UNITY_ANDROID
            HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
#else
            HapticPatterns.PlayPreset(HapticPatterns.PresetType.RigidImpact);
#endif
        }

        public static void Medium()
        {
            if (!Settings.Instance.VibrateSwitch)
            {
                return;
            }

#if UNITY_EDITOR
            LogTool.Info(() => "Vibrate Medium");
#endif
            HapticPatterns.PlayPreset(HapticPatterns.PresetType.RigidImpact);
        }

        public static void Light()
        {
            if (!Settings.Instance.VibrateSwitch)
            {
                return;
            }

#if UNITY_EDITOR
            LogTool.Info(() => "Vibrate Selection");
#endif

            HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
        }
    }
}