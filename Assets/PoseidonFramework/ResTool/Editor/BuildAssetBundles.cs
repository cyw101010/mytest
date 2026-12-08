using UnityEditor;
using YooAsset.Editor;
using AssetBundleBuilder = DragonPlus.Asset.Editor.AssetBundleBuilder;

namespace Framework.Res
{
    public static partial class BuildAssetBundles
    {
        [MenuItem("Tools/BuildAssetBundles")]
        public static void BuildAllAssetBundle()
        {
#if UNITY_IOS
            AssetBundleBuilder.Build(BuildTarget.iOS, EBuildMode.ForceRebuild);
#elif UNITY_ANDROID
            AssetBundleBuilder.Build(BuildTarget.Android, EBuildMode.ForceRebuild);
#endif
        }
        [MenuItem("Tools/BuildAssetBundles(增量构建)")]
        public static void IncrementalBuildAllAssetBundle()
        {
#if UNITY_IOS
            AssetBundleBuilder.Build(BuildTarget.iOS, EBuildMode.IncrementalBuild);
#elif UNITY_ANDROID
            AssetBundleBuilder.Build(BuildTarget.Android, EBuildMode.IncrementalBuild);
#endif
        }
    }
}