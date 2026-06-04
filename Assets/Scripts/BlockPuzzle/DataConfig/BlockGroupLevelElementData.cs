using System;
using UnityEngine.Serialization;

namespace BlockPuzzle.Config
{
    [Serializable]
    public class BlockGroupLevelElementData
    {
        public LevelElementType Type;

        public int IceCount;

        public int LockCount;

        public float TimerBombDuration;

        public bool CurtainIsClosed;

        public RopesData RopesData;

        public int ScissorsColorType;
        public int HiddenColorCount;
        public int BombCount;

        public BindsData BindsData;

        public void CopyFrom(BlockGroupLevelElementData data)
        {
            Type = data.Type;
            IceCount = data.IceCount;
            LockCount = data.LockCount;
            TimerBombDuration = data.TimerBombDuration;
            CurtainIsClosed = data.CurtainIsClosed;
            ScissorsColorType = data.ScissorsColorType;
            HiddenColorCount = data.HiddenColorCount;
            BombCount = data.BombCount;

            if (data.RopesData != null)
            {
                if (RopesData == null)
                    RopesData = new RopesData();
                RopesData.CopyFrom(data.RopesData);
            }
            else
            {
                RopesData = null;
            }

            if (data.BindsData != null)
            {
                if (BindsData == null)
                    BindsData = new BindsData();
                BindsData.CopyFrom(data.BindsData);
            }
            else
            {
                BindsData = null;
            }
        }
    }
}