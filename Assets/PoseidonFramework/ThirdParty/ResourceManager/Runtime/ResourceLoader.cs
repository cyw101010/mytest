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
using UnityEngine.U2D;
using System.Collections.Generic;

namespace DragonPlus.Asset
{
    public class ResourceLoader : MonoBehaviour
    {
        class AssetWrap
        {
            public string path;
            public int count;
        }

        private static readonly ObjectPool<AssetWrap> AssetWrapPool = new(() => new AssetWrap(), null, null, null, false, 1024, 2048);
        private static readonly ObjectPool<Dictionary<Object, AssetWrap>> ObjectAssetDictPool = new(() => new Dictionary<Object, AssetWrap>(64), null, null, null, false, 64, 64);

        Dictionary<Object, AssetWrap> objectAssetDict;

        Object Retain(string path, Object assetObject)
        {
            if (!assetObject)
            {
                return null;
            }

            if (objectAssetDict == null)
            {
                if (!this)
                {
                    ResourceManager.Release(path);
                    return null;
                }

                objectAssetDict = ObjectAssetDictPool.Get();
            }

            if (objectAssetDict.TryGetValue(assetObject, out var wrap))
            {
                wrap.count++;
            }
            else
            {
                wrap = AssetWrapPool.Get();
                wrap.path = path;
                wrap.count = 1;
                objectAssetDict.Add(assetObject, wrap);
            }

            return assetObject;
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        void CheckPath(string path, System.Type type)
        {
            // if (path.StartsWith("Assets/"))
            // {
            //     throw new System.Exception($"请使用相对路径: {path}");
            // }

            if (type == typeof(Shader) || type == typeof(Material) || type == typeof(TextAsset) || type == typeof(Animation))
            {
                if (path.IndexOf(".") == -1)
                {
                    throw new System.Exception($"{type} 类型需要带后缀名: {path}");
                }
            }
        }

        public bool Exists(string path)
        {
            CheckPath(path, typeof(Object));
            return ResourceManager.Exists(path);
        }

        internal Object LoadSyncByFullPath(string path, System.Type type)
        {
            return Retain(path, ResourceManager.LoadSync(path, type));
        }

        public Object LoadSync(string path, System.Type type)
        {
            CheckPath(path, type);
            return Retain(path, ResourceManager.LoadSync(path, type));
        }

        public Object LoadSync(string path)
        {
            return LoadSync(path, typeof(Object));
        }

        public T LoadSync<T>(string path) where T : Object
        {
            return LoadSync(path, typeof(T)) as T;
        }

        public Sprite LoadSpriteSync(string path)
        {
            return LoadSync(path, typeof(Sprite)) as Sprite;
        }

        public Sprite LoadSpriteFromAtlas(string atlas, string spriteName)
        {
            var spriteAtlas = LoadSync(atlas, typeof(SpriteAtlas)) as SpriteAtlas;
            if (spriteAtlas != null)
            {
                return spriteAtlas.GetSprite(spriteName);
            }

            return null;
        }

        private void _LoadAsync<T>(string path, System.Type type, System.Action<T> callback = null) where T : Object
        {
            CheckPath(path, type);
            ResourceManager.LoadAsync(path, type, assetObject =>
            {
                Retain(path, assetObject);
                callback?.Invoke(assetObject as T);
            });
        }

        public void LoadAsync(string path, System.Type type, System.Action<Object> callback = null)
        {
            _LoadAsync(path, type, callback);
        }

        public void LoadAsync(string path, System.Action<Object> callback = null)
        {
            _LoadAsync(path, typeof(Object), callback);
        }

        public void LoadAsync<T>(string path, System.Action<T> callback = null) where T : Object
        {
            _LoadAsync(path, typeof(T), callback);
        }

        public void LoadSpriteAsync(string path, System.Action<Sprite> callback = null)
        {
            _LoadAsync(path, typeof(Sprite), callback);
        }

        private void Release(AssetWrap wrap, int count = 1)
        {
            count = Mathf.Min(wrap.count, count);
            ResourceManager.Release(wrap.path, count);
            wrap.count -= count;
            if (wrap.count == 0)
            {
                wrap.path = null;
                AssetWrapPool.Release(wrap);
            }
        }

        public void Release(Object o)
        {
            if (objectAssetDict != null && !ReferenceEquals(o, null) && objectAssetDict.TryGetValue(o, out var wrap))
            {
                Release(wrap);
                if (wrap.count == 0)
                {
                    objectAssetDict.Remove(o);
                }
            }
            else
            {
                Debug.LogError($"{name}释放资源异常 {o}");
            }
        }

        public void ClearAllRes()
        {
            if (objectAssetDict == null)
            {
                return;
            }

            foreach (var kv in objectAssetDict)
            {
                var wrap = kv.Value;
                Release(wrap, wrap.count);
            }
            objectAssetDict.Clear();
        }

        protected virtual void OnDestroy()
        {
            if (objectAssetDict == null)
            {
                return;
            }

            ClearAllRes();
            ObjectAssetDictPool.Release(objectAssetDict);
            objectAssetDict = null;
        }

#if UNITY_EDITOR
        ~ResourceLoader()
        {
            if (objectAssetDict != null)
            {
                Debug.LogError($"{GetType()} missed calling base.OnDestroy");
            }
        }
#endif
    }
}