using System;

namespace DragonU3DSDK.Asset
{
    [Serializable]
    public class BundleState
    {
        // ab包路径
        public string Path;

        // 是否在初始包里
        public bool InInitialPacket = false;

        public BundleResType ResType;
    }
}