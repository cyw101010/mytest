using UnityEngine;

namespace DragonPlus.Asset
{
    public class AssetConfigController : ScriptableObject
    {
#if UNITY_EDITOR
		public static string TargetName => UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.iOS ? "iphone" : "android";
#elif UNITY_IPHONE
        public static string TargetName => "iphone";
#else
        public static string TargetName => "android";
#endif

        private static string AssetConfigPath = "Settings/AssetConfigController";
        private static AssetConfigController _instance = null;

        public static AssetConfigController Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<AssetConfigController>(AssetConfigPath);
                }
                return _instance;
            }
        }

        [Space(10)]
        [Header(" --------------------- 资源版本号 ----------------------")]
        public string RootVersion = "v1_0_0";
        public string IOSRootVersion = "v1_0_0";

        [Space(10)]
        [Header(" ------------------ bundleVersionCode ----------------")]
        public string VersionCode = "1";
        public string IOSVersionCode = "1";

        [Space(10)]
        [Header("[true:使用AB包  false:使用编辑器里资源   真机下应为true   ]")]
        [Header("------------------ UseAssetBundle--------------------")]
        public bool UseAssetBundle = false;

        [Space(5)]
        [Header("-------------------增强版加密-------------------")]
        public string EnhancedEncryptionSecret = "";

        public string GetRootVersion()
        {
#if UNITY_EDITOR
            return UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.iOS ? IOSRootVersion : RootVersion;
#elif UNITY_IOS
            return IOSRootVersion;
#else
            return RootVersion;
#endif
        }

        public string GetVersionCode()
        {
#if UNITY_EDITOR
            return UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.iOS ? IOSVersionCode : VersionCode;
#elif UNITY_IOS
            return IOSVersionCode;
#else
            return VersionCode;
#endif
        }
    }
}