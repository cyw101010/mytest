using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEngine;

namespace HiZLogic
{
    public class HiZDataGenerater : MonoBehaviour
    {
        
        List<GameObject> willBeDestroy = new List<GameObject>();
        Dictionary<DrawParamsKey, DrawParams> allDraws = new Dictionary<DrawParamsKey, DrawParams>();
        
        private HiZData hizData = new HiZData();
        
        private void Start()
        {
            Debug.Log($"HiZDataGenerater.Start");
            HandleCollect();
        }

        private void OnDestroy()
        {
            allDraws.Clear();
        }

        public void SetCollectDirty(bool clear = false)
        {
            if (clear)
            {
                HiZMgr.Instance.hizData = null;
                return;
            }
            HandleCollect();
        }

        private void SaveHiZData()
        {
            int clusterCount = 0;
            foreach (var drawParams in allDraws)
            {
                clusterCount += drawParams.Value.m_clusters.Count;
            }

            hizData.Reset();
            if (clusterCount <= 0)
            {
                return;
            }
            
            var allDrawsList = new List<DrawParams>();
            int clusterOffset = 0;
            var clusters = new NativeArray<ClusterData>(clusterCount, Allocator.Temp);
            foreach (var drawParams in allDraws)
            {
                drawParams.Value.m_instanceCount = drawParams.Value.m_instances.Count;
                drawParams.Value.m_runtimeInstances = drawParams.Value.m_instances.ToRawBytes();
                drawParams.Value.m_clusterOffset = (uint)clusterOffset;
                var count = drawParams.Value.m_clusters.Count;
                for (int i = 0; i < count; i++)
                {
                    drawParams.Value.m_clusters[i] = new ClusterData(drawParams.Value.m_clusters[i], (uint)clusterOffset);
                }
                    
                NativeArray<ClusterData>.Copy(drawParams.Value.m_clusters.ToArray(), 0, clusters, clusterOffset, count);
                clusterOffset += count;
                allDrawsList.Add(drawParams.Value);
            }

            hizData.m_allDraws = allDrawsList;
            hizData.m_clusters = clusters.ToRawBytes();
            hizData.m_clustersCount = clusterCount;
           
            clusters.Dispose();
            allDraws.Clear();
        }
        
        private void HandleCollect()
        {
            // foreach (var temp in willBeDestroy)
            // {
            //     DestroyImmediate(temp);
            // }
            willBeDestroy.Clear();

            hizData = new HiZData();
            CollectPrefab(gameObject);
            SaveHiZData();
            HiZMgr.Instance.hizData = hizData.isEmpty ? null : hizData;
            foreach (var temp in willBeDestroy)
            {
                temp.layer = LayerMask.NameToLayer("HizRender");
                temp.gameObject.SetActive(false);
                //DestroyImmediate(temp);
            }
            
        }

        private void CollectPrefab(GameObject root)
        {
            // if (!PrefabUtils.IsPrefab(root))
            // {
            //     for (int i = 0; i < root.transform.childCount; i++)
            //     {
            //         var child = root.transform.GetChild(i);
            //         CollectPrefab(child.gameObject);
            //     }
            //     return;
            // }
            
            var lodGroups = root.GetComponentsInChildren<LODGroup>();
            if (lodGroups?.Length > 0)
            {
                for (int i = 0; i < lodGroups.Length; i++)
                {
                    var lodGroup = lodGroups[i];
                    if (lodGroup.lodCount <= 1)
                    {
                        continue;
                    }
                    
                    var lods = lodGroup.GetLODs();
                    // 拿0算一个DisplayDistanceMax
                    var bounds = lods[0].renderers[0].bounds;
                    foreach (var renderer in lods[0].renderers)
                        bounds.Encapsulate(renderer.bounds);

                    var maxDis = HiZUtility.CalculateDisplayDistanceMax(bounds);
                    var stepDis = maxDis / lods.Length;

                    for (int j = 0; j < lods.Length; j++)
                    {
                        if (lods[i].renderers == null || lods[i].renderers.Length == 0)
                        {
                            Debug.LogError("lod group renderer is null");
                            return;
                        }

                        var displayDistanceMin = i * stepDis;
                        var displayDistanceMax = (i + 1) * stepDis;

                        foreach (var renderer in lods[i].renderers)
                        {
                            AddOneDraw(renderer.gameObject, ref allDraws, displayDistanceMin, displayDistanceMax);
                        }
                    }
                }
            }
           
            
            {
                var mrs = root.GetComponentsInChildren<MeshRenderer>();
                if (mrs.Length > 0)
                {
                    for (int i = 0; i < mrs.Length; i++)
                    {
                        willBeDestroy.Add(mrs[i].gameObject);
                        Bounds bounds = mrs[i].bounds;
                        var displayDistanceMax = HiZUtility.CalculateDisplayDistanceMax(bounds);

                        AddOneDraw(mrs[i].gameObject, ref allDraws, 0, displayDistanceMax);
                    }
                    // Bounds bounds = mrs[0].bounds;
                    // foreach (var mr in mrs)
                    //     bounds.Encapsulate(mr.bounds);
                    //
                    // var displayDistanceMax = HiZUtility.CalculateDisplayDistanceMax(bounds);
                    //
                    // AddOneDraw(root, ref allDraws, 0, displayDistanceMax);
                }
            }
        }

        public void AddOneDraw(GameObject root, ref Dictionary<DrawParamsKey, DrawParams> allDraws,
            float displayDistanceMin, float displayDistanceMax)
        {
            var mfs = root.GetComponentsInChildren<MeshFilter>();
            foreach (var mf in mfs)
            {
                var mr = mf.GetComponent<MeshRenderer>();
                if (mr.sharedMaterials.Length != mf.sharedMesh.subMeshCount)
                {
                    Debug.LogError("mesh count, mat count, mismatch");
                    continue;
                }

                Mesh mesh = mf.sharedMesh;
                int meshIndex = -1;
                
                // var meshPath = AssetDatabase.GetAssetPath(mf.sharedMesh);
                // if (meshPath.EndsWith(".asset"))
                // {
                //     mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                //     meshIndex = -1;
                // }
                // else if (meshPath.ToLower().EndsWith(".fbx"))
                // {
                //     var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(meshPath);
                //     var allMFsInFbx = fbx.GetComponentsInChildren<MeshFilter>();
                //
                //     for (int i = 0; i < allMFsInFbx.Length; i++)
                //     {
                //         if (allMFsInFbx[i].sharedMesh == mf.sharedMesh)
                //         {
                //             meshIndex = i;
                //             break;
                //         }
                //     }
                //
                //     if (meshIndex == -1)
                //     {
                //         throw new Exception("no foud mesh index");
                //     }
                //
                //     mesh = mf.sharedMesh;
                // }
                // else
                // {
                //     Debug.LogError($"{root.name}, {meshPath}, {mf.name}, {mf.sharedMesh.name}");
                //     continue;
                // }

                for (int submeshIndex = 0; submeshIndex < mesh.subMeshCount; submeshIndex++)
                {
                    var mat = mr.sharedMaterials[submeshIndex];
                    var matPath = AssetDatabase.GetAssetPath(mat);
                    if (mat == null || matPath == null)
                    {
                        Debug.LogError("mat error!");
                        break;
                    }

                    var drawParamsKey = new DrawParamsKey(mesh, meshIndex, submeshIndex, mat);
                    if (!allDraws.TryGetValue(drawParamsKey, out DrawParams drawParams))
                    {
                        allDraws.Add(drawParamsKey, new DrawParams(drawParamsKey, (uint) (allDraws.Count - 1)));
                        drawParams = allDraws[drawParamsKey];
                        drawParams.m_drawIndex = (uint) (allDraws.Count - 1);
                    }

                    var matrix = mr.transform.localToWorldMatrix;
                    drawParams.m_clusters.Add(new ClusterData(mr.bounds, displayDistanceMin, displayDistanceMax,
                        drawParams.m_drawIndex));
                    drawParams.m_instances.Add(new InstanceData(matrix, matrix.inverse));
                }
            }
        }
    }
}