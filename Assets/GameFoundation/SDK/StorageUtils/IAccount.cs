/************************************************
 * Storage class : IStorage
 * 存储接口：定义存储容器的初始化与获取方式，
 * 具体实现由 StorageManager 提供。
 ************************************************/

using System.Collections.Generic;

namespace Game.SDK
{
    public interface IAccount
    {
        bool HasBindEmail();
       
        bool HasBindFacebook();
        
    }
}
