using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DragonPlus.Asset;
using HybridCLR;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Launcher
{
    public class HotfixDllLoad
    {
        public static string[] dlls = new[]
        {
            "Framework.ResRuntime.Utils",
            "Framework.Utils",
            "Framework.Main",
            "Framework.BI",
            "Framework.Res",
            "Framework.StateMachine",
            "Scripts.Storage",
            "Framework.Runtime",
        };


#if USE_OBFUZ
        [Obfuz.ObfuzIgnore]
        public static void LoadHotUpdateDlls()
        {
            for (var i = 0; i < dlls.Length; i++) Launcher.LoadDll(dlls[i]);

#if !UNITY_EDITOR
             LoadMetadataForAOTAssemblies();
#endif
        }

#else
        public static void LoadHotUpdateDlls()
        {
            for (var i = 0; i < dlls.Length; i++) Launcher.LoadDll(dlls[i]);

#if !UNITY_EDITOR
             LoadMetadataForAOTAssemblies();
#endif
        }
#endif


        public static void LoadMetadataForAOTAssemblies()
        {
            foreach (var aotDllName in AOTGenericReferences.PatchedAOTAssemblyList)
            {
                var dllName = aotDllName.Replace(".dll", "");
                var txt = Launcher.LoadDllTxt(dllName);
                if (txt)
                {
                    Debug.Log($"Load dll:{dllName} Finish");
                }
                else
                {
                    Debug.LogError($"Load dll:{dllName} Failed");
                }

                var err = RuntimeApi.LoadMetadataForAOTAssembly(txt.bytes, HomologousImageMode.SuperSet);
                if (err != LoadImageErrorCode.OK)
                {
                    Debug.LogError($"LoadMetadataForAOTAssembly:{dllName}. ret:{err}");
                }
                else
                {
                    Debug.Log($"LoadMetadataForAOTAssembly:{dllName}. ret:{err}");
                }

                ResourceManager.Manual.Release(txt);
                Object.Destroy(txt);
                // bundle.Unload(true);
            }
        }
    }
}