using System;

namespace BlockPuzzle.Config
{
    [Serializable]
    public struct RopeData
    {
        public int RopeIndex { get; set; }
        public int ColorType { get; set; }
    }

    [Serializable]
    public struct BindData
    {
        public int BindIndex { get; set; }
        public BlockColorType ColorType { get; set; }
    }
} 