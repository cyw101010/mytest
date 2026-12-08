// **********************************************
// Copyright(c) 2024 by com.dragonplus
// All right reserved
// 
// Author : guomeng.lu
// Date : 2024/08/07
// Ver : 1.0.0
// **********************************************

using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;
using YooAsset;

namespace DragonPlus.Asset
{
    public static partial class ResourceManager
    {
        class AssetHandleWrap
        {
            public AssetHandle handle;
            public int count;
        }

        private static readonly ObjectPool<AssetHandleWrap> AssetHandleWrapPool = new(() => new AssetHandleWrap(), null, null, null, false, 256);
        private static readonly Dictionary<string, AssetHandleWrap> AssetHandleDict = new(1000);

        private static bool TryGet(string path, System.Type type, out Object assetObject)
        {
            if (AssetHandleDict.TryGetValue(path, out var wrap))
            {
                assetObject = wrap.handle.AssetObject;
                var assetType = assetObject.GetType();
                if (assetType == type || assetType.IsSubclassOf(type))
                {
                    wrap.count++;
                    return true;
                }
            }

            assetObject = null;
            return false;
        }

        private static Object Retain(string path, AssetHandle handle)
        {
            var assetObject = handle.AssetObject;

            if (!assetObject)
            {
                handle.Release();
                return assetObject;
            }

            if (AssetHandleDict.TryGetValue(path, out var wrap))
            {
                wrap.count++;
                wrap.handle.Release();
            }
            else
            {
                wrap = AssetHandleWrapPool.Get();
                wrap.count = 1;
                AssetHandleDict.Add(path, wrap);
            }
            wrap.handle = handle;

            return assetObject;
        }

        internal static Object LoadSync(string path, System.Type type)
        {
            if (TryGet(path, type, out var assetObject))
            {
                return assetObject;
            }

            return Retain(path, YooAssets.LoadAssetSync(path, type));
        }

        internal static void LoadAsync(string path, System.Type type, System.Action<Object> callback = null)
        {
            if (TryGet(path, type, out var assetObject))
            {
                callback?.Invoke(assetObject);
                return;
            }

            YooAssets.LoadAssetAsync(path, type).Completed += assetHandle =>
            {
                assetObject = Retain(path, assetHandle);
                callback?.Invoke(assetObject);
            };
        }

        public static object LoadSyncUnsafe(string path, System.Type type)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                return UnityEditor.AssetDatabase.LoadAssetAtPath(path, type);
            }
#endif

            var o = LoadSync(path, type);
            Release(path);
            return o;
        }

        internal static void Release(string path, int count = 1)
        {
            if (AssetHandleDict.TryGetValue(path, out var wrap))
            {
                count = Mathf.Min(wrap.count, count);
                wrap.count -= count;
                if (wrap.count == 0)
                {
                    wrap.handle.Release();
                    wrap.handle = null;
                    AssetHandleWrapPool.Release(wrap);
                    AssetHandleDict.Remove(path);
                }
            }
        }

        public static bool Exists(string path)
        {
            return YooAssets.CheckLocationValid(path);
        }
    }
}