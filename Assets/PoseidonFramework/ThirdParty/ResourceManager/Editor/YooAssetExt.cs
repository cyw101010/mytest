// **********************************************
// Copyright(c) 2024 by com.dragonplus
// All right reserved
// 
// Author : guomeng.lu
// Date : 2024/08/07
// Ver : 1.0.0
// **********************************************

using System.Collections.Generic;
using YooAsset.Editor;

namespace DragonPlus.Asset.Editor
{
    [DisplayName("定位地址: 相对路径")]
    public class AddressByRelativePath : IAddressRule
    {
        private static string[] FixedExtensions = {".shader", ".mat", ".txt", ".bytes", ".json", ".anim"};

        public static string GetRelativePath(string path)
        {
            string prefix = "Assets/";
            if (path.StartsWith(prefix))
            {
                return path.Substring(path.IndexOf("/", prefix.Length) + 1);
            }

            return path;
        }

        string IAddressRule.GetAssetAddress(AddressRuleData data)
        {
            string path = GetRelativePath(data.AssetPath);
            foreach (var fixedExtension in FixedExtensions)
            {
                if (path.EndsWith(fixedExtension))
                {
                    return path;
                }
            }

            int index = path.LastIndexOf(".");
            return index > 0 ? path.Substring(0, index) : path;
        }
    }

    [DisplayName("资源包名: 第二层文件夹路径")]
    public class PackSecondDirectory : IPackRule
    {
        PackRuleResult IPackRule.GetPackRuleResult(PackRuleData data)
        {
            string path = data.AssetPath.Substring(data.CollectPath.Length);

            int endIndex = 0;
            for (int i = 0; i < 2; i++)
            {
                int index = path.IndexOf('/', endIndex + 1);
                if (index == -1)
                {
                    break;
                }

                endIndex = index;
            }

            string bundleName = $"{data.CollectPath}{path.Substring(0, endIndex)}";
            PackRuleResult result = new PackRuleResult(bundleName, DefaultPackRule.AssetBundleFileExtension);
            return result;
        }
    }

    [DisplayName("收集自定义资源")]
    public class CollectCustom : IFilterRule
    {
        static HashSet<string> SpecialSet = new HashSet<string>();

        public bool IsCollectAsset(FilterRuleData data)
        {
            if (data.AssetPath.Contains(".spriteatlas"))
            {
                return false;
            }

            if (data.UserData.Contains("Special"))
            {
                SpecialSet.Add(data.AssetPath);
                return true;
            }
            else
            {
                return !SpecialSet.Contains(data.AssetPath);
            }
        }
    }
}