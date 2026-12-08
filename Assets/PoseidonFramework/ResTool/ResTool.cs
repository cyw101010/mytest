using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DragonPlus.Asset;
using DragonU3DSDK.Asset;
using Framework.Utils;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace Framework.Res
{
    public partial class ResTool
    {
        private class AtlasInfo
        {
            public string      atlasName;
            public SpriteAtlas atlas;
        }

        private class BundleInfo
        {
            public AssetBundle bundle;
        }
        
        private Dictionary<string, BundleInfo> _bundleCache;
        private Dictionary<string, AtlasInfo>  _atlasCache;
        private Dictionary<string, Sprite>     _spriteCache;

        private Dictionary<string, string> _bundlePathCache;
        private List<string>               _matchBundlePaths;

        public static ResTool Instance { get; } = new();
        public bool IsSdVariant { get; set; }

        private ResTool()
        {
            _bundleCache = new();
            _atlasCache = new();
            _spriteCache = new();
            _bundlePathCache = new();
            _matchBundlePaths = new();

#if !UNITY_EDITOR
            AssetConfigController.Instance.UseAssetBundle = true;// 非编辑器模式下，永远使用ab包
#endif

            SpriteAtlasManager.atlasRequested += SpriteAtlasManagerOnatlasRequested;
            SpriteAtlasManager.atlasRegistered += SpriteAtlasManagerOnatlasRegistered;
        }

        private void SpriteAtlasManagerOnatlasRegistered(SpriteAtlas spriteAtlas)
        {
            _atlasCache[spriteAtlas.name].atlas = spriteAtlas;
        }

        private void SpriteAtlasManagerOnatlasRequested(string atlasName, Action<SpriteAtlas> register)
        {
            var atlasInfo = GetAtlas(atlasName);

            register(atlasInfo.atlas);
        }


        public Sprite GetSprite(string atlasName, string spriteName)
        {
            var cacheKey = $"{atlasName}:{spriteName}";
            
            if (_spriteCache.TryGetValue(cacheKey, out var cachedSprite))
            {
                if (cachedSprite != null)
                {
                    return cachedSprite;
                }
                _spriteCache.Remove(cacheKey);
            }

            var atlasInfo = GetAtlas(atlasName);

            if (atlasInfo == null)
            {
                LogTool.Error(() => $"Sprite: {atlasName} : {spriteName} not found");
                return null;
            }

            var sp = atlasInfo.atlas.GetSprite(spriteName);

            if (sp == null)
            {
                LogTool.Error(() => $"Sprite: {atlasName} : {spriteName} not found");
                return null;
            }

            // 缓存Sprite
            _spriteCache[cacheKey] = sp;

            return sp;
        }

        private AtlasInfo GetAtlas(string atlasName)
        {
            if (!_atlasCache.TryGetValue(atlasName, out var atlasInfo))
            {
                atlasInfo = new AtlasInfo();
                var subNanme = IsSdVariant ? $"{atlasName}.sd" : atlasName;
                var path = $"Atlas/{atlasName}/{subNanme}.spriteatlas";

                atlasInfo.atlas = Load<SpriteAtlas>(path);
                if (atlasInfo.atlas == null)
                {
                    path = $"Activity/{atlasName}/Atlas/{subNanme}.spriteatlas";
                    atlasInfo.atlas = Load<SpriteAtlas>(path);
                }

                if (atlasInfo.atlas == null)
                {
                    path = $"Atlas/Room/{atlasName}/{subNanme}.spriteatlas";
                    atlasInfo.atlas = Load<SpriteAtlas>(path);
                }
                if (atlasInfo.atlas == null)
                {
                    path = $"Merge/Card/Atlas/{atlasName}/{subNanme}.spriteatlas";
                    atlasInfo.atlas = Load<SpriteAtlas>(path);
                }
                
                atlasInfo.atlasName = atlasName;
                if (atlasInfo.atlas != null)
                {
                    _atlasCache.Add(atlasName, atlasInfo);
                }
            }

            return atlasInfo;
        }

        public Sprite GetSpriteVariant(string atlasPath, string spriteName)
        {
            try
            {
                SpriteAtlas sa = GetAtlasByPath(atlasPath);
                if (sa == null)
                {
                    LogTool.Error(() => "sprite load error:" + atlasPath + ":" + spriteName);
                    return null;
                }

                var sprite = sa.GetSprite(spriteName);
                if (sprite == null)
                {
                    LogTool.Error(() => $"sprite load error, atlas : {atlasPath}, sprite name : {spriteName}");
                }

                return sprite;
            }
            catch (Exception e)
            {
                LogTool.Error(() => e.ToString());
            }

            return null;
        }

        public SpriteAtlas GetAtlasByInfo(string atlasName)
        {
            var atlasInfo = GetAtlas(atlasName);

            if (atlasInfo == null)
            {
                LogTool.Error(() => $"atlas: {atlasName} not found");
                return null;
            }

            return atlasInfo.atlas;
        }
        public SpriteAtlas GetAtlasByPath(string atlasPath)
        {
            string[] paths = atlasPath.Split('/');
            string atlasName = paths[paths.Length - 1];
            var subNanme = IsSdVariant ? $"{atlasName}.sd" : atlasName;
            var subPath = IsSdVariant ? $"{atlasPath}.sd" : atlasPath;
            if (!_atlasCache.TryGetValue(subNanme, out var atlasInfo))
            {
                atlasInfo = new AtlasInfo();

                atlasInfo.atlas = Load<SpriteAtlas>(subPath);
                atlasInfo.atlasName = subNanme;
                if (atlasInfo.atlas != null)
                {
                    _atlasCache.Add(subNanme, atlasInfo);
                }
            }

            return atlasInfo.atlas;
        }

        public T Load<T>(string resPath) where T : Object
        {
            var normalizepath = FilePathTools.NormalizePath(resPath);
            var obj = SubLoadResource<T>(normalizepath);

            // if (!obj) Debug.LogError($"Res Load Failed:{normalizepath}");

            return obj;
        }


        #region Async

        public void LoadAsync<T>(string resPath, Action<T> callback) where T : Object
        {
            var normalizepath = FilePathTools.NormalizePath(resPath);

            SubLoadResourceAsync(normalizepath, callback);
        }


        private void SubLoadResourceAsync<T>(string path, Action<T> callback) where T : Object
        {
//             if (!AssetConfigController.Instance.UseAssetBundle) //使用编辑器里资源
//             {
// #if UNITY_EDITOR
//                 var go = LoadFromEditor<T>(path);
//
//                 callback?.Invoke(go);
// #endif
//             }
//             else
            {
                LoadFromBundleAsync(path, callback);
            }
        }

        public void LoadFromBundleAsync<T>(string path, Action<T> callback) where T : UnityEngine.Object
        {
            LoadFromBundleCoroutine(path, callback);
        }

        private void LoadFromBundleCoroutine<T>(string path, Action<T> callback) where T : UnityEngine.Object
        {
            var filePath = $"Assets/Bundle/{path}";
            ResourceManager.Manual.LoadAsync<T>(filePath, callback);

            // path = path.Replace("//", "/").ToLower();
            // var loadedBundles = new List<string>();
            // var dir = GetBundlePath(path);
            // var bundlePath = $"{dir}{FilePathTools.bundle_post_name}";
            //
            // bool isBundleLoaded = false;
            // AssetBundle targetAb = null;
            //
            // yield return CoroutineManager.Instance.StartCoroutine(LoadBundleAsync(bundlePath, loadedBundles, (ab) =>
            // {
            //     isBundleLoaded = true;
            //     targetAb = ab;
            // }));
            //
            // if (!isBundleLoaded || targetAb == null)
            // {
            //     Debug.LogError($"Failed to load bundle: {bundlePath}");
            //     callback?.Invoke(null);
            //     yield break;
            // }
            //
            // var tempFileName = System.IO.Path.GetFileName(path);
            // var request = targetAb.LoadAssetAsync<T>(tempFileName);
            //
            // yield return request;
            //
            // if (request.asset != null)
            // {
            //     callback?.Invoke(request.asset as T);
            // }
            // else
            // {
            //     Debug.LogError("Failed to load asset");
            //     callback?.Invoke(null);
            // }
        }

//         private IEnumerator LoadBundleAsync(string path, List<string> bundles, Action<AssetBundle> callback, int stackSizeForCheck = 0)
//         {
//             if (stackSizeForCheck > 6)
//             {
// #if DEBUG || DEVELOPMENT_BUILD
//                 Debug.LogWarning($"{GetType()}.LoadBundle, path = {path}, dependency stack reach max count({6}, check if its a bad bundle strategy or a dead code cycle!)");
// #endif
//                 callback?.Invoke(null);
//                 yield break;
//             }
//
//             if (stackSizeForCheck == 0) // 第一层
//             {
//                 path = FilePathTools.EncodePath(path.Replace(FilePathTools.bundle_post_name, "")) + FilePathTools.bundle_post_name;
//             }
//
//             VersionManager.Instance.InitImmediately();
//             var abInfo = VersionManager.Instance.GetAssetBundleInfo(path);
//             var dependencies = abInfo.DependenciesBundleNames;
//
//             var bundleFilePath = FilePathTools.GetBundleLoadPath(path);
//             if (System.IO.File.Exists(bundleFilePath))
//             {
//                 if (!_bundleCache.TryGetValue(path, out var bundleInfo))
//                 {
//                     var bundleRequest = AssetBundle.LoadFromFileAsync(bundleFilePath);
//                     yield return bundleRequest;
//
//                     if (bundleRequest.assetBundle != null)
//                     {
//                         bundleInfo = new BundleInfo();
//                         bundleInfo.r.bundlePath = bundleFilePath;
//                         bundleInfo.bundle = bundleRequest.assetBundle;
//                         _bundleCache.Add(path, bundleInfo);
//
//                         Debug.Log($"Load Bundle:{path}");
//                     }
//                 }
//
//                 if (bundleInfo != null)
//                 {
//                     bundles.Add(path);
//
//                     // 加载依赖包
//                     if (dependencies != null && dependencies.Length > 0)
//                     {
//                         ++stackSizeForCheck;
//                         foreach (var fileName in dependencies)
//                         {
//                             if (!bundles.Contains(fileName))
//                             {
//                                 yield return CoroutineManager.Instance.StartCoroutine(LoadBundleAsync(fileName, bundles, callback, stackSizeForCheck));
//                             }
//                         }
//                     }
//
//                     callback?.Invoke(bundleInfo.bundle);
//                     yield break; // 确保在成功加载后提前退出
//                 }
//             }
//
//             callback?.Invoke(null);
//         }

        #endregion

        private T SubLoadResource<T>(string path) where T : Object
        {
            var filePath = $"Assets/Bundle/{path}";

            if (ResourceManager.Manual.Exists(filePath))
            {
                return ResourceManager.Manual.LoadSync<T>(filePath);
            }

            return null;
        }

        public void Release(Object obj)
        {
            ResourceManager.Manual.Release(obj);
        }
    }
}