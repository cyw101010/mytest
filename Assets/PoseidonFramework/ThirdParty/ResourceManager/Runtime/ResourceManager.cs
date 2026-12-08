// **********************************************
// Copyright(c) 2024 by com.dragonplus
// All right reserved
// 
// Author : guomeng.lu
// Date : 2024/08/07
// Ver : 1.0.0
// **********************************************

using System.Collections;
using UnityEngine;
using YooAsset;

namespace DragonPlus.Asset
{
    public static partial class ResourceManager
    {
        public const string PackageName = "DefaultPackage";
        public const string InstallTag = "Install";
        
        public static ResourcePackage Package { get; private set; }
        public static ResourceLoader Manual { get; private set; }
        public static ResourceLoader Temp { get; private set; }
        private static ResourceLoader Temp2 { get; set; }
        public static ResourceDownloader Downloader { get; private set; }

        private static AsyncOperation _lastGCOperation;
        private static float _lastGCTime = float.MinValue;
        private static int _gcTryCount;

        public static IEnumerator Init(GameObject root)
        {
            yield return InitYooAsset();
            Manual = root.AddComponent<ResourceLoader>();
            Temp = root.AddComponent<ResourceLoader>();
            Temp2 = root.AddComponent<ResourceLoader>();
            Downloader = new ResourceDownloader();

            // SDKUtil.Unity.AddLooseUpdateListener(() =>
            // {
            //     Temp2.ClearAllRes();
            //     (Temp2, Temp) = (Temp, Temp2);
            //     GC();
            // }, 10);
        }

        public static IEnumerator InitYooAsset()
        {
            YooAssets.Initialize();
            Package = YooAssets.CreatePackage(PackageName);
            YooAssets.SetDefaultPackage(Package);

#if UNITY_EDITOR
            if (!AssetConfigController.Instance.UseAssetBundle)
            {
                var editorParameters = new EditorSimulateModeParameters();
                var simulateManifestFilePath = EditorSimulateModeHelper.SimulateBuild(EDefaultBuildPipeline.BuiltinBuildPipeline, PackageName);
                editorParameters.SimulateManifestFilePath = simulateManifestFilePath;
                yield return Package.InitializeAsync(editorParameters);
                yield break;
            }
#endif

            string defaultHostServer = "";//$"{ConfigurationController.Instance.ResServerURL}{AssetConfigController.TargetName}/{AssetConfigController.Instance.GetRootVersion()}";
            string fallbackHostServer = defaultHostServer;
            var hostParameters = new HostPlayModeParameters();
            GameQueryServices.CompareFileCRC = true;
            hostParameters.BuildinQueryServices = new GameQueryServices();
            hostParameters.RemoteServices = new RemoteServices(defaultHostServer, fallbackHostServer);
            hostParameters.DecryptionServices = new FileStreamDecryption();
            // yield return Package.InitializeAsync(hostParameters);
            var initOperation = Package.InitializeAsync(hostParameters);
            yield return initOperation;

            if (initOperation.Status == EOperationStatus.Succeed)
                Debug.Log("Resources successfully initialized.！");
            else
                Debug.LogError($"Resources initialized failed：{initOperation.Error}");
        }

        public static void UnloadUnusedAssets()
        {
            Package.UnloadUnusedAssets();
        }

        public static AsyncOperation GC(bool forced = false, int gcIgnoreCount = 0)
        {
            if (forced || Time.time > _lastGCTime + 600)
            {
                _lastGCTime = float.MinValue;
                if (_lastGCOperation == null || _lastGCOperation.isDone)
                {
                    _lastGCTime = Time.time;
                    if (++_gcTryCount > gcIgnoreCount)
                    {
                        System.GC.Collect();
                        _gcTryCount = 0;
                    }
                    _lastGCOperation = Resources.UnloadUnusedAssets();
                }
            }
            return _lastGCOperation;
        }

        public static void Clear()
        {
            Temp.ClearAllRes();
            Temp2.ClearAllRes();
            UnloadUnusedAssets();
        }
    }
}