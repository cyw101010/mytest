using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Res
{
    /// <summary>
    /// GameObject对象池管理器
    /// </summary>
    public static class GameObjectPool
    {
        private static Transform poolRoot;

        private static Transform PoolRoot
        {
            get
            {
                if (poolRoot == null)
                {
                    GameObject go = new GameObject("GameObjectPool");
                    poolRoot = go.transform;
                    Object.DontDestroyOnLoad(go);
                }

                return poolRoot;
            }
        }

        // 对象池字典，key为预制体路径，value为对象池
        private static Dictionary<string, Queue<GameObject>> poolDictionary = new Dictionary<string, Queue<GameObject>>();

        // 预制体缓存字典，key为预制体路径，value为预制体
        private static Dictionary<string, GameObject> prefabCache = new Dictionary<string, GameObject>();

        /// <summary>
        /// 从对象池中获取对象
        /// </summary>
        /// <param name="prefabPath">预制体路径</param>
        /// <param name="position">位置</param>
        /// <param name="rotation">旋转</param>
        /// <returns>GameObject实例</returns>
        public static GameObject Get(string prefabPath)
        {
            GameObject obj;

            var position = Vector3.zero;
            var rotation = Quaternion.identity;

            // 如果对象池中存在该预制体的队列
            if (poolDictionary.TryGetValue(prefabPath, out Queue<GameObject> pool))
            {
                // 如果队列中有可用对象
                if (pool.Count > 0)
                {
                    obj = pool.Dequeue();
                    obj.transform.position = position;
                    obj.transform.rotation = rotation;
                }
                else
                {
                    // 如果没有可用对象，创建新对象
                    obj = CreateNewInstance(prefabPath, position, rotation);
                }
            }
            else
            {
                // 如果没有该预制体的对象池，创建新的队列和对象
                pool = new Queue<GameObject>();
                poolDictionary.Add(prefabPath, pool);
                obj = CreateNewInstance(prefabPath, position, rotation);
            }

            obj.SetActive(true);
            return obj;
        }

        /// <summary>
        /// 回收对象到对象池
        /// </summary>
        /// <param name="prefabPath">预制体路径</param>
        /// <param name="obj">要回收的对象</param>
        public static void Return(string prefabPath, GameObject obj)
        {
            if (!poolDictionary.ContainsKey(prefabPath))
            {
                poolDictionary.Add(prefabPath, new Queue<GameObject>());
            }

            obj.SetActive(false);
            obj.transform.SetParent(PoolRoot);
            poolDictionary[prefabPath].Enqueue(obj);
        }

        /// <summary>
        /// 预热对象池，预先创建指定数量的对象
        /// </summary>
        /// <param name="prefabPath">预制体路径</param>
        /// <param name="count">预创建数量</param>
        public static void Preload(string prefabPath, int count)
        {
            if (!poolDictionary.ContainsKey(prefabPath))
            {
                poolDictionary.Add(prefabPath, new Queue<GameObject>());
            }

            for (int i = 0; i < count; i++)
            {
                GameObject obj = CreateNewInstance(prefabPath, Vector3.zero, Quaternion.identity);
                if (obj)
                {
                    obj.SetActive(false);
                    obj.transform.SetParent(PoolRoot);
                    poolDictionary[prefabPath].Enqueue(obj);
                }
            }
        }

        /// <summary>
        /// 预加载预制体
        /// </summary>
        /// <param name="prefabPath">预制体路径</param>
        public static void PreloadPrefab(string prefabPath)
        {
            if (!prefabCache.ContainsKey(prefabPath))
            {
                GameObject prefab = ResTool.Instance.Load<GameObject>(prefabPath);
                if (prefab != null)
                {
                    prefabCache[prefabPath] = prefab;
                }
                else
                {
                    Debug.LogError($"预制体加载失败: {prefabPath}");
                }
            }
        }

        /// <summary>
        /// 批量预加载预制体
        /// </summary>
        /// <param name="prefabPaths">预制体路径数组</param>
        public static void PreloadPrefabs(string[] prefabPaths)
        {
            foreach (var path in prefabPaths)
            {
                PreloadPrefab(path);
            }
        }

        /// <summary>
        /// 清空指定预制体的对象池
        /// </summary>
        /// <param name="prefabPath">预制体路径</param>
        public static void Clear(string prefabPath)
        {
            if (poolDictionary.TryGetValue(prefabPath, out Queue<GameObject> pool))
            {
                foreach (var obj in pool)
                {
                    Object.Destroy(obj);
                }

                pool.Clear();
            }
        }

        /// <summary>
        /// 清空所有对象池
        /// </summary>
        public static void ClearAll()
        {
            foreach (var pool in poolDictionary.Values)
            {
                foreach (var obj in pool)
                {
                    Object.Destroy(obj);
                }

                pool.Clear();
            }

            poolDictionary.Clear();
            prefabCache.Clear();
        }

        private static GameObject CreateNewInstance(string prefabPath, Vector3 position, Quaternion rotation)
        {
            if (!prefabCache.TryGetValue(prefabPath, out GameObject prefab))
            {
                prefab = ResTool.Instance.Load<GameObject>(prefabPath);
                if (prefab == null)
                {
                    Debug.LogError($"预制体加载失败: {prefabPath}");
                    return null;
                }

                prefabCache[prefabPath] = prefab;
            }

            return Object.Instantiate(prefab, position, rotation);
        }
    }
}