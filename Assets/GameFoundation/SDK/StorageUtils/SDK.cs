/************************************************
 * Storage class : SDK
 * 全局服务访问入口：SDK<T>.Instance 返回 T 对应的服务实例。
 * 默认实现：IStorage → StorageManager，IAccount → AccountManager；
 * 其它服务可用 Register 注入。
 ************************************************/

using System;
using System.Collections.Generic;
using DragonU3DSDK.Account;
using DragonPlus.Save;

namespace Game.SDK
{
    /// <summary>
    /// 通用服务定位入口。<br/>
    /// 用法：<c>SDK&lt;IStorage&gt;.Instance.Get&lt;StorageCommon&gt;()</c>、
    /// <c>SDK&lt;IAccount&gt;.Instance.HasBindFacebook()</c>
    /// </summary>
    public static class SDK<T> where T : class
    {
        private static T s_Instance;
        private static Func<T> s_Factory;

        public static T Instance
        {
            get
            {
                if (s_Instance == null)
                {
                    s_Instance = s_Factory != null ? s_Factory() : CreateDefault();
                }

                return s_Instance;
            }
        }

        /// <summary>注入指定实现（覆盖默认实现）。</summary>
        public static void Register(T instance)
        {
            s_Instance = instance ?? throw new ArgumentNullException(nameof(instance));
        }

        /// <summary>注入工厂，首次访问 Instance 时创建。</summary>
        public static void Register(Func<T> factory)
        {
            s_Factory = factory ?? throw new ArgumentNullException(nameof(factory));
            s_Instance = null;
        }

        private static T CreateDefault()
        {
            object service;
            if (typeof(T) == typeof(IStorage))
            {
                service = new StorageAdapter();
            }
            else if (typeof(T) == typeof(IAccount))
            {
                service = new AccountAdapter();
            }
            else
            {
                throw new InvalidOperationException(
                    $"服务 {typeof(T).Name} 还没有注册实现，请先调用 SDK<{typeof(T).Name}>.Register(...)。");
            }

            return (T)service;
        }

        /// <summary>IStorage → StorageManager 单例。</summary>
        private sealed class StorageAdapter : IStorage
        {
            public void InitializeStorage(List<StorageBase> storages)
            {
                StorageManager.Instance.Init(storages);
            }

            public TStorage Get<TStorage>() where TStorage : StorageBase
            {
                return StorageManager.Instance.GetStorage<TStorage>();
            }
        }

        /// <summary>IAccount → AccountManager 单例。</summary>
        private sealed class AccountAdapter : IAccount
        {
            public bool HasBindEmail()
            {
                AccountManager account = AccountManager.Instance;
                return account != null && account.HasBindEmail();
            }

            public bool HasBindFacebook()
            {
                AccountManager account = AccountManager.Instance;
                return account != null && account.HasBindFacebook();
            }
        }
    }
}
