using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using DragonPlus.Asset;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;
using Game.SDK;
using DragonPlus.Save;
using DragonU3DSDK.Storage;
using System.Collections.Generic;

namespace Launcher
{
    public class Launcher
    {
        private static Hotfix _hotfix;

        public static void AutoStart()
        {
            if (SceneManager.GetActiveScene().name != "main") return;
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en", false);

            //Debug
            InitDebug();

            // AssetBundle.SetAssetBundleDecryptKey(AssetConfigController.Instance.EnhancedEncryptionSecret);

            //SDKUtil.Unity.StartCoroutine(StartLoad());

        }

        private static IEnumerator StartLoad()
        {
            //初始化SDK
//             SDK.Install<StorageModule>();
//             SDK.Install<NativeModule>();
//             SDK.Install<IAPModule>();
//             SDK.Install<AccountModule>();
//             SDK.Install<NetworkModule>();
//             SDK.Install<GooglePlayModule>();
//             SDK.Install<TrackingModule>();
// #if UA_SDK
//             SDK.Install<HybridAdsModule>();
// #else
//             SDK.Install<MaxModule>();
// #endif
            
//             SDK.Instance.OnGameLaunch();
            
//             SDK.Instance.OnShowLoading();

            SDK<IStorage>.Instance.InitializeStorage(new List<StorageBase>() { new StorageCommon(), new StorageSetting() });

            //初始化资源
            var resRoot = new GameObject("ResourceManager");
            Object.DontDestroyOnLoad(resRoot);
            yield return ResourceManager.Init(resRoot);

            //下载热更
            _hotfix = new Hotfix();
            yield return _hotfix.Start();

            //加载程序集
            LoadDll("HotFixDllLoader").GetType("Launcher.HotfixDllLoad").GetMethod("LoadHotUpdateDlls")!.Invoke(null, null);

            Input.multiTouchEnabled = false;

            //SDK.Instance.OnGameAssetReady();

            LoadDll("Scripts.Runtime").GetType("Scripts.Main.App").GetMethod("Init")!.Invoke(null, null);
        }

        [Conditional("DEBUG")]
        [Conditional("DEVELOPMENT_BUILD")]
        private static void InitDebug()
        {
            //SRDebug.Init();
        }

        public static void DownloadRetry()
        {
            _hotfix.DownloadRetry();
        }

        public static Assembly LoadDll(string dllName)
        {
            if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.LinuxEditor)
            {
                return System.AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == dllName);
            }

            var txt = LoadDllTxt(dllName);
            // var (txt, bundle) = await ResLoader.LoadRes<TextAsset>();

            if (txt)
            {
                Debug.Log($"Load dll:{dllName} Finish");
            }
            else
            {
                Debug.LogError($"Load dll:{dllName} Failed");
            }

            var assembly = Assembly.Load(txt.bytes);


            // bundle.Unload(true);
            
            ResourceManager.Manual.Release(txt);
            Object.Destroy(txt);

            return assembly;
        }

        public static TextAsset LoadDllTxt(string dllName)
        {
            return ResourceManager.Manual.LoadSync<TextAsset>($"Assets/Bundle/Bytes/{dllName}/{dllName}.bytes");
        }
    }
}