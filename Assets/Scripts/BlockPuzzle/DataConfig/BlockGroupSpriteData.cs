using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlockPuzzle.Config
{
    [Serializable]
    public class BlockGroupSpriteData
    {
        public ulong pieceKey;          //block碎块的拼凑信息- 所在整块的行数(1~3bit)以及列数(4~6bit),大于6bit的是所在整块的形状信息，例如短L在2X2块里的信息 (0111)<<6
        public string spriteName;       //贴图的名称
        public Vector3 spritePos;       //贴图的位置-世界坐标
        public List<Vector3> gridPos;   //每个格子的位置-世界坐标
        public ulong pieceKeyForLayer;          //block碎块的拼凑信息- 所在整块的行数(1~3bit)以及列数(4~6bit),大于6bit的是所在整块的形状信息，例如短L在2X2块里的信息 (0111)<<6
        public string spriteNameForLayer;       //贴图的名称
        public Vector3 spritePosForLayer;       //贴图的位置-世界坐标

        public void CopyFrom(BlockGroupSpriteData data)
        {
            pieceKey = data.pieceKey;
            spriteName = data.spriteName;
            spritePos = data.spritePos;
            gridPos = data.gridPos;
            pieceKeyForLayer = data.pieceKeyForLayer;
            spriteNameForLayer = data.spriteNameForLayer;
            spritePosForLayer = data.spritePosForLayer;
        }
    }
}