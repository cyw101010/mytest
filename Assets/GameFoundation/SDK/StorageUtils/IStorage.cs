/************************************************
 * Storage class : IStorage
 * 存储接口：定义存储容器的初始化与获取方式，
 * 具体实现由 StorageManager 提供。
 ************************************************/

using System.Collections.Generic;
using DragonPlus.Save;

namespace Game.SDK
{
    public interface IStorage
    {
        /// <summary>注册并初始化所有存储容器（只能初始化一次）。</summary>
        void InitializeStorage(List<StorageBase> storages);

        /// <summary>按类型获取已初始化的存储容器。</summary>
        T Get<T>() where T : StorageBase;
    }
}
