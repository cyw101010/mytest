using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Hotfix.Common
{
    [Serializable]
    public class LightMapData

    {

        //Mesh Renderer组件

        public MeshRenderer meshRenderer;

        //引用的光照贴图在本场景的下标( MeshRenderer.lightmapIndex)

        public int lightmapIndex;

        //“Tilling”与“Offset”他们合并成一个Vector4返回(MeshRenderer.lightmapScaleOffset)

        public Vector4 lightmapScaleOffset;

        public LightMapData(MeshRenderer meshRenderer)
        {
            this.meshRenderer = meshRenderer;

            lightmapIndex = meshRenderer.lightmapIndex;

            lightmapScaleOffset = meshRenderer.lightmapScaleOffset;

        }

    }

    public class SubSceneLightMapData : MonoBehaviour
    {
        //本场景的所需要的光照贴图集合

        public List<Texture2D> subLightMaps = new List<Texture2D>();

        //本场景所有的模型对象以及光照信息

        public List<LightMapData> lightMaps = new List<LightMapData>();

#if UNITY_EDITOR
        //在组件的菜单中增加一个选项，不理解的可以直接抄
        [ContextMenu("执行函数")]
        public void ExecuteAction()
        {
            subLightMaps.Clear();
            lightMaps.Clear();
            LoadSubSceneLightMap();
            GetLightMapData(transform);

            //代码自动保存预制体，如果感觉波浪线不好看，可以不写手动保存
            if (PrefabUtility.GetPrefabParent(gameObject) != null)
            {
                PrefabUtility.ReplacePrefab(gameObject, PrefabUtility.GetPrefabParent(gameObject),
                    ReplacePrefabOptions.ConnectToPrefab);
            }
        }

        //加载本场景的光照贴图
        void LoadSubSceneLightMap()
        {
            foreach (var item in LightmapSettings.lightmaps)
            {
                subLightMaps.Add(item.lightmapColor);
            }
        }

        //判断节点是否具有Mesh Renderer,保存相关数据，并判断当前节点是否具有子节点，如果有那么递归操作。
        private void GetLightMapData(Transform node)
        {
            if (node.gameObject.isStatic)
            {
                var render = node.GetComponent<MeshRenderer>();
                if (render != null)
                {
                    lightMaps.Add(new LightMapData(render));
                }
            }

            for (int i = 0; i < node.childCount; i++)
            {
                GetLightMapData(node.GetChild(i));
            }
        }
#endif

        private List<Texture2D> TempLightMapList;
        //综合加载时，将对应的光照贴图数据再还原回去
        public void SetAllLightmapData()
        {
            if (subLightMaps == null || subLightMaps.Count <= 0) return;

            //LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
            var theLightmaps = LightmapSettings.lightmaps;
            var preCount = theLightmaps.Length;
            if (preCount > 0)
            {
                if (theLightmaps[0].lightmapColor == subLightMaps[0])
                {
                    preCount = 0;
                }
                else
                {
                    var curCount = preCount + subLightMaps.Count;
                    LightmapData[] tempLightMaps = new LightmapData[curCount];
                    for (int i = 0; i < curCount; i++)
                    {
                        if (i < preCount)
                        {
                            tempLightMaps[i] = LightmapSettings.lightmaps[i];
                        }
                        else
                        {
                            tempLightMaps[i] = new LightmapData();
                            tempLightMaps[i].lightmapColor = subLightMaps[i - preCount];
                        }
                    }
                    LightmapSettings.lightmaps = tempLightMaps;
                }
            }
            else
            {
                var curCount = subLightMaps.Count;
                LightmapData[] tempLightMaps = new LightmapData[curCount];
                for (int i = 0; i < curCount; i++)
                {
                    tempLightMaps[i] = new LightmapData();
                    tempLightMaps[i].lightmapColor = subLightMaps[i];
                }
                LightmapSettings.lightmaps = tempLightMaps;
            }

            for (int i = 0; i < lightMaps.Count; i++)
            {
                //综合加载时，光照贴图的顺序要随着加载顺序发生变化
                lightMaps[i].meshRenderer.lightmapIndex = lightMaps[i].lightmapIndex + preCount;
                lightMaps[i].meshRenderer.lightmapScaleOffset = lightMaps[i].lightmapScaleOffset;
            }
        }
    }
}