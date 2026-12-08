/************************************************
 * Storage class : StorageUserGroup
 * This file is can not be modify !!!
 * If there is some problem, ask bin.guo.
 ************************************************/

using System;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using DragonPlus.Save;

namespace DragonU3DSDK.Storage
{
    [System.Serializable]
    public class StorageUserGroup : StorageBase
    {
        
        // 强制使用用户分层ID字典
        [JsonProperty] StorageDictionary<string,int> forceUseIdDic = new StorageDictionary<string,int>();
        [JsonIgnore]
        public StorageDictionary<string,int> ForceUseIdDic
        {
            get { return forceUseIdDic; }
        }
        // ---------------------------------//
        
    }
}