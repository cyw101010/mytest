using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using YooAsset.Editor;
using Newtonsoft.Json;
using Game.Core;

namespace DragonPlus.Asset.Editor
{
    public static class AssetBundleBuilder
    {
        public static void Build(BuildTarget buildTarget, EBuildMode buildMode, EFileNameStyle fileNameStyle = EFileNameStyle.BundleName_HashName)
        {
            Debug.Log($"开始构建 : {buildTarget}");
            var ss = SDKUtil.GetName();

            // 构建参数
            string outputRoot = AssetBundleBuilderHelper.GetDefaultBuildOutputRoot();
            BuiltinBuildParameters buildParameters = new BuiltinBuildParameters();
            buildParameters.BuildOutputRoot = outputRoot;
            buildParameters.BuildinFileRoot = AssetBundleBuilderHelper.GetStreamingAssetsRoot();
            buildParameters.BuildPipeline = EBuildPipeline.BuiltinBuildPipeline.ToString();
            buildParameters.BuildTarget = buildTarget;
            buildParameters.BuildMode = buildMode;
            buildParameters.PackageName = ResourceManager.PackageName;
            buildParameters.PackageVersion = SDKUtil.TimeDate.CurrentTimeInSecond().ToString();
            buildParameters.VerifyBuildingResult = true;
            buildParameters.EnableSharePackRule = true;
            buildParameters.FileNameStyle = fileNameStyle;
            buildParameters.BuildinFileCopyOption = EBuildinFileCopyOption.ClearAndCopyByTags;
            buildParameters.BuildinFileCopyParams = ResourceManager.InstallTag;
            buildParameters.EncryptionServices = new FileStreamEncryption();
            buildParameters.CompressOption = ECompressOption.LZ4;

            // 执行构建
            BuiltinBuildPipeline pipeline = new BuiltinBuildPipeline();
            var buildResult = pipeline.Run(buildParameters, true);
            if (buildResult.Success)
            {
                outputRoot = $"{outputRoot}/Upload";
                SDKUtil.FilePath.DeleteDirectory(outputRoot, true);
                outputRoot = $"{outputRoot}/{AssetConfigController.TargetName}";
                string outputDir = $"{outputRoot}/{AssetConfigController.Instance.GetRootVersion()}/";
                SDKUtil.FilePath.CreateDirectory(outputDir);
                SDKUtil.FilePath.CopyDirectory(buildResult.OutputPackageDirectory, outputDir);

                string code = buildTarget == BuildTarget.iOS ? PlayerSettings.Android.bundleVersionCode.ToString() : PlayerSettings.iOS.buildNumber;
                Dictionary<string, string> versionDict = new Dictionary<string, string>();
                versionDict.Add("Version", AssetConfigController.Instance.GetRootVersion());
                string versionText = JsonConvert.SerializeObject(versionDict);
                SDKUtil.FilePath.WriteText($"{outputRoot}/Version.{code}.txt", versionText);
                SDKUtil.FilePath.WriteText("Assets/Resources/versionfile/Version.txt", versionText);

                PreprocessBuild.CreateBuildinFileManifest();
                AssetDatabase.Refresh();
                Debug.Log($"构建成功 : {buildResult.OutputPackageDirectory}");
            }
            else
            {
                Debug.LogError($"构建失败 : {buildResult.ErrorInfo}");
            }
        }
    }
}