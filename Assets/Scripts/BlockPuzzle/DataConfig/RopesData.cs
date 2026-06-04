using System;
using System.Collections.Generic;
// using GybeGames.Game.LevelElements;

namespace BlockPuzzle.Config
{
    [Serializable]
    public class RopesData
    {
        public List<RopeData> RopeDatas { get; set; }

        public void CopyFrom(RopesData data)
        {
            if (data.RopeDatas == null)
            {
                RopeDatas = null;
                return;
            }
            if (RopeDatas == null)
                RopeDatas = new List<RopeData>(data.RopeDatas.Count);
            else
                RopeDatas.Clear();
            foreach (var rope in data.RopeDatas)
            {
                RopeDatas.Add(new RopeData { RopeIndex = rope.RopeIndex, ColorType = rope.ColorType });
            }
        }
    }

    [Serializable]
    public class BindsData
    {
        public List<BindData> BindDatas { get; set; }

        public void CopyFrom(BindsData data)
        {
            if (data.BindDatas == null)
            {
                BindDatas = null;
                return;
            }
            if (BindDatas == null)
                BindDatas = new List<BindData>(data.BindDatas.Count);
            else
                BindDatas.Clear();
            foreach (var bind in data.BindDatas)
            {
                BindDatas.Add(new BindData { BindIndex = bind.BindIndex, ColorType = bind.ColorType });
            }
        }
    }
}