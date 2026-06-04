using System;
using UnityEngine;

namespace BlockPuzzle.Config
{
    [Serializable]
    public class BlockGroupData
    {
        public Vector3                    Position;
        public Vector3                    Rotation;
        public BlockGroupType             BlockGroupType;
        public int                        BlockType;    //颜色类型
        public bool                       IsOneWayMovementActive;
        public WayDirection               WayDirection;
        public BlockGroupLevelElementData LevelElement;
        public BlockGroupJoinedGroupData  JoinedGroupData;
        public BlockGroupLayerData        LayerData;
        public bool                       IsBlocker;
        public bool                       IsBlockerFixed;
        public bool                       IsBlockerCounterActive;
        public int                        BlockerCounter;
        public BlockGroupSpriteData       SpriteData;
        public BlockTagType               blockTagType;

        public void CopyFrom(BlockGroupData config)
        {
            Position = config.Position;
            Rotation = config.Rotation;
            BlockGroupType = config.BlockGroupType;
            BlockType = config.BlockType;
            IsOneWayMovementActive = config.IsOneWayMovementActive;
            WayDirection = config.WayDirection;
            if (config.LevelElement != null)
            {
                if (LevelElement == null)
                    LevelElement = new BlockGroupLevelElementData();
                LevelElement.CopyFrom(config.LevelElement);
            }
            else
            {
                LevelElement = null;
            }
            JoinedGroupData = config.JoinedGroupData;
            LayerData = config.LayerData;
            IsBlocker = config.IsBlocker;
            IsBlockerFixed = config.IsBlockerFixed;
            IsBlockerCounterActive = config.IsBlockerCounterActive;
            BlockerCounter = config.BlockerCounter;
            
            if (config.SpriteData != null)
            {
                if (SpriteData == null)
                    SpriteData = new BlockGroupSpriteData();
                SpriteData.CopyFrom(config.SpriteData);
            }
            else
            {
                SpriteData = null;
            }
            blockTagType = config.blockTagType;
        }
    }
}