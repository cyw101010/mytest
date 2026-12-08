using System.IO;
using System.Linq;
using Launcher;
using UnityEditor;
using UnityEngine;

namespace Install
{
    public class CopyDllToBytes : Editor
    {
        public static string[] dlls =
        {
            "Scripts.Storage",
            "Framework.Runtime",
        };

        [MenuItem("Tools/复制元数据")]
        public static void CopyDll()
        {
            var platForm = "Android";
#if UNITY_IOS
            platForm = "iOS";
#endif

            var sourcePath = $"{Application.dataPath}/../HybridCLRData/HotUpdateDlls/{platForm}/";
            var targetPath = $"{Application.dataPath}/Bundle/Bytes/";

            //Dll
            Copy($"Scripts.Runtime", sourcePath);
            Copy($"HotFixDllLoader", sourcePath);
            foreach (var fileName in dlls) Copy($"{fileName}", sourcePath);
            foreach (var fileName in HotfixDllLoad.dlls) Copy($"{fileName}", sourcePath);

            //补充元数据
            sourcePath = $"{Application.dataPath}/../HybridCLRData/AssembliesPostIl2CppStrip/{platForm}/";
            foreach (var fileName in AOTGenericReferences.PatchedAOTAssemblyList) Copy(fileName, sourcePath);

            void Copy(string fileName, string sourceDir)
            {
                fileName = fileName.Replace(".dll", "");
                var sourceFile = $"{sourceDir}{fileName}.dll";
                var dic = $"{targetPath}/{fileName}";
                AssetDatabase.CreateFolder("Assets/Bundle/Bytes", fileName);
                var targetFile = $"{dic}/{fileName}.bytes";
                File.Copy(sourceFile, targetFile, true);
            }

            AssetDatabase.Refresh();
        }
    }
}