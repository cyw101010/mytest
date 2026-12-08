using UnityEngine;
using UnityEngine.Rendering;

public class QualityUtils
{
    public enum QualityLevel
    {
        Low,
        Medium,
        High,
    }


    private QualityUtils()
    {
        QualitySettings.activeQualityLevelChanged += QualitySettingsOnactiveQualityLevelChanged;
    }

    public static QualityUtils Instance { get; } = new();

#if UNITY_EDITOR
    public static QualityLevel Level = QualityLevel.High;
#else
    public static QualityLevel Level = QualityLevel.Medium;
#endif

    private int _scaleWidth  = 0;
    private int _scaleHeight = 0;

    public int originalHeight;
    public int originalWidth;

    public float HeightScale => _scaleHeight / (float)originalHeight;
    public float WidthScale  => _scaleWidth / (float)originalWidth;

    public void MatchQuality()
    {
        originalHeight = Screen.height;
        originalWidth = Screen.width;

        var memLevel = QualityLevel.High;
        var cpuLevel = QualityLevel.High;

        if (Application.platform == RuntimePlatform.Android)
        {
            if (SystemInfo.systemMemorySize != 0)
            {
                if (SystemInfo.systemMemorySize < 2100)
                {
                    memLevel = QualityLevel.Low;
                }
                else if (SystemInfo.systemMemorySize < 4100)
                {
                    memLevel = QualityLevel.Medium;
                }
                else
                {
                    memLevel = QualityLevel.High;
                }
            }
            else
            {
                memLevel = QualityLevel.Medium;
            }

            //cpuLevel
            if ((SystemInfo.processorFrequency != 0 && SystemInfo.processorFrequency < 1900)) // CPU低于1.2GH
            {
                memLevel = QualityLevel.Low;
            }
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer) //苹果设备不能获取cpu频率，这里通过GPU型号和内存判断
        {
#if UNITY_IOS
            var g = UnityEngine.iOS.Device.generation;
            if (g == UnityEngine.iOS.DeviceGeneration.iPhone4 || // <1G iphone
                g == UnityEngine.iOS.DeviceGeneration.iPhone4S ||
                g == UnityEngine.iOS.DeviceGeneration.iPhone5 ||
                g == UnityEngine.iOS.DeviceGeneration.iPhone5S ||
                g == UnityEngine.iOS.DeviceGeneration.iPhone5C ||
                g == UnityEngine.iOS.DeviceGeneration.iPhone6 ||
                g == UnityEngine.iOS.DeviceGeneration.iPhone6Plus ||
                g == UnityEngine.iOS.DeviceGeneration.iPad1Gen || // <1G ipad
                g == UnityEngine.iOS.DeviceGeneration.iPadMini1Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPad2Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPadMini2Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPad3Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPadMini3Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPad4Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPadAir1 ||      // <1G ipadAir
                g == UnityEngine.iOS.DeviceGeneration.iPodTouch1Gen || // <1G ipod
                g == UnityEngine.iOS.DeviceGeneration.iPodTouch2Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPodTouch3Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPodTouch4Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPodTouch5Gen ||
                g == UnityEngine.iOS.DeviceGeneration.iPodTouch6Gen)
            {
                memLevel = QualityLevel.Low;
            }
            else if (g == UnityEngine.iOS.DeviceGeneration.iPhone6S ||
                     g == UnityEngine.iOS.DeviceGeneration.iPhone6SPlus ||
                     g == UnityEngine.iOS.DeviceGeneration.iPhone7 ||
                     g == UnityEngine.iOS.DeviceGeneration.iPhone7Plus ||
                     g == UnityEngine.iOS.DeviceGeneration.iPodTouch7Gen ||
                     g == UnityEngine.iOS.DeviceGeneration.iPad5Gen ||
                     g == UnityEngine.iOS.DeviceGeneration.iPad6Gen ||
                     g == UnityEngine.iOS.DeviceGeneration.iPadMini4Gen ||
                     g == UnityEngine.iOS.DeviceGeneration.iPadAir2 ||
                     g == UnityEngine.iOS.DeviceGeneration.iPadPro1Gen
                    )
            {
                memLevel = QualityLevel.Medium;
            }
            else
            {
                memLevel = QualityLevel.High;
            }
#endif
        }

        Level = (QualityLevel)Mathf.Min((int)memLevel, (int)cpuLevel);

        FitDeviceLevel();
    }

    public void FitDeviceLevel()
    {
        var atlasUseSD = Level <= QualityLevel.Medium;
#if UNITY_ANDROID
        atlasUseSD = Level < QualityLevel.Medium;
#endif

        if (atlasUseSD)
        {
            SetDesignContentScale(538, 1076);
        }
        else
        {
            _scaleWidth = originalWidth;
            _scaleHeight = originalHeight;
        }

        Application.targetFrameRate = 60;

        QualitySettings.SetQualityLevel((int)Level);
    }

    private void QualitySettingsOnactiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel)
    {
        switch ((QualityLevel)currentQualityLevel)
        {
            case QualityLevel.Low:
                MaterialQualityUtilities.SetGlobalShaderKeywords(MaterialQuality.Low);
                break;
            case QualityLevel.Medium:
                MaterialQualityUtilities.SetGlobalShaderKeywords(MaterialQuality.Medium);
                break;
            case QualityLevel.High:
                MaterialQualityUtilities.SetGlobalShaderKeywords(MaterialQuality.High);
                break;
            default:
                MaterialQualityUtilities.SetGlobalShaderKeywords(MaterialQuality.High);
                break;
        }
    }


    public void SetDesignContentScale(int designWidth, int designHeight)
    {
        if (_scaleWidth == 0 && _scaleHeight == 0)
        {
            int width = Screen.currentResolution.width;
            int height = Screen.currentResolution.height;
            float s1 = (float)designWidth / (float)designHeight;
            float s2 = (float)width / (float)height;
            if (s1 < s2)
            {
                designWidth = (int)Mathf.FloorToInt(designHeight * s2);
            }
            else if (s1 > s2)
            {
                designHeight = (int)Mathf.FloorToInt(designWidth / s2);
            }

            float contentScale = (float)designWidth / (float)width;
            if (contentScale < 1.0f)
            {
                _scaleWidth = designWidth;
                _scaleHeight = designHeight;
            }
        }

        if (_scaleWidth > 0 && _scaleHeight > 0)
        {
            if (_scaleWidth % 2 == 0)
            {
                _scaleWidth += 1;
            }
            else
            {
                _scaleWidth -= 1;
            }

            Screen.SetResolution(_scaleWidth, _scaleHeight, true);
        }
    }

    public void SwitchLevel(QualityLevel level)
    {
        QualitySettings.SetQualityLevel((int)level);
    }
}