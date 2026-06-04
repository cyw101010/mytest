using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Serialization;

namespace HiZLogic
{
    //[Serializable]
    public struct ClusterData
    {
        public Vector3 m_pos;
        public Vector3 m_extent;
        public float m_displayDistanceMin;
        public float m_displayDistanceMax;
        public uint m_drawIndex;
        public uint m_clusterOffset;
        
        public ClusterData(Bounds bounds, float min, float max, uint drawIndex)
        {
            this.m_pos = bounds.center;
            this.m_extent = bounds.extents;
            this.m_displayDistanceMin = min;
            this.m_displayDistanceMax = max;
            this.m_drawIndex = drawIndex;
            this.m_clusterOffset = 0;
        }
        
        public ClusterData(ClusterData other, uint mClusterOffset)
        {
            this.m_pos = other.m_pos;
            this.m_extent = other.m_extent;
            this.m_displayDistanceMin = other.m_displayDistanceMin;
            this.m_displayDistanceMax = other.m_displayDistanceMax;
            this.m_drawIndex = other.m_drawIndex;
            this.m_clusterOffset = mClusterOffset;
        }
    }
    
    //[Serializable]
    public struct InstanceData
    {
        public Matrix4x4 m_mat;
        public Matrix4x4 m_InverseMat;

        public InstanceData(Matrix4x4 mMat, Matrix4x4 mInverseMat)
        {
            this.m_mat = mMat;
            this.m_InverseMat = mInverseMat;
        }
    }
    
    //[Serializable]
    public struct DrawParamsKey
    {
        public Mesh m_mesh;
        public int m_meshIndex;
        public int m_submeshIndex;
        public Material m_mat;
            
        public DrawParamsKey(Mesh mMesh, int mMeshIndex, int mSubmeshIndex, Material mMat)
        {
            m_mesh = mMesh;
            
            this.m_meshIndex = mMeshIndex;
            this.m_submeshIndex = mSubmeshIndex;
            this.m_mat = mMat;
        }
            
        public static bool operator ==(DrawParamsKey c1, DrawParamsKey c2)
        {
            return c1.m_mesh == c2.m_mesh && c1.m_meshIndex == c2.m_meshIndex && c1.m_submeshIndex == c2.m_submeshIndex && c1.m_mat == c2.m_mat;
        }

        public static bool operator !=(DrawParamsKey c1, DrawParamsKey c2) 
        {
            return c1.m_mesh!= c2.m_mesh || c1.m_meshIndex != c2.m_meshIndex || c1.m_submeshIndex != c2.m_submeshIndex || c1.m_mat == c2.m_mat;
        }
    }
    
    //[Serializable]
    public class DrawParams
    {
        public DrawParams(DrawParamsKey key, uint drawIndex)
        {
            this.m_mesh = key.m_mesh;
            this.m_meshIndex = key.m_meshIndex;
            this.m_submeshIndex = key.m_submeshIndex;
            this.m_mat = key.m_mat;
            this.m_drawIndex = drawIndex;
            
#if UNITY_EDITOR
            this.m_clusters = new List<ClusterData>();
            this.m_instances = new List<InstanceData>();
#endif
        }
        
        #region SerializeField
        [SerializeField]
        public uint m_drawIndex;
        [SerializeField]
        public uint m_clusterOffset;
       
        [SerializeField]
        public int m_meshIndex;
        [SerializeField]
        public int m_submeshIndex;
        
        [SerializeField]
        public byte[] m_runtimeInstances;
        [SerializeField] 
        public int m_instanceCount;
        #endregion

        #region NonSerialized | RunTime
        [NonSerialized]
        public Mesh m_mesh;
        [NonSerialized]
        public Material m_mat;
        [NonSerialized] 
        public ComputeBuffer m_instanceBuffer;
        #endregion
        
#if UNITY_EDITOR
        #region EditTime
        // [NonSerialized]
        [SerializeField]
        // just for debug
        public List<ClusterData> m_clusters;
        // [NonSerialized] 
        [SerializeField]
        // just for debug
        public List<InstanceData> m_instances;
        #endregion
#endif
    }

    //[Serializable]
    public class HiZData
    {
        public bool isEmpty => m_clustersCount <= 0;

        public void Reset()
        {
            m_allDraws?.Clear();
            m_clustersCount = 0;
        }
        
        [SerializeField] 
        public List<DrawParams> m_allDraws;
 
        [SerializeField]
        public byte[] m_clusters;
        [SerializeField]
        public int m_clustersCount;
    }
}

