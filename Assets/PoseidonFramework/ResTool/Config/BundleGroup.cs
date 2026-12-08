using System;
using System.Collections.Generic;

namespace DragonU3DSDK.Asset
{
    [Serializable]
    public class BundleGroup
    {
        public string            GroupName;
        public string            Version;
        public int               GroupIndex;
        public List<BundleState> Paths;

        public List<string> GetBundlePaths(bool inside)
        {
            List<string> _paths = new List<string>();
            foreach (BundleState item in Paths)
            {
                if (inside)
                {
                    _paths.Add(item.Path);
                }
            }

            return _paths;
        }

        public bool IsInInitialPacket(string path)
        {
            string partPath = path.Substring(0, path.Length - 3);
            foreach (BundleState item in Paths)
            {
                if (item.Path.ToLower() == partPath)
                    return item.InInitialPacket;
            }

            return false;
        }

        public List<string> GetInInitialPacketPaths(bool inside)
        {
            var paths = new List<string>();
            foreach (BundleState item in Paths)
            {
                if (item.InInitialPacket)
                {
                    if (inside)
                    {
                        paths.Add(item.Path.ToLower());
                    }
                }
            }

            return paths;
        }
    }
}