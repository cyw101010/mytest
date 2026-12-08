/************************************************
 * 网络服务接口（占位）
 * 原工程该模块尚未迁移，这里先定义接口保证编译通过。
 * 运行时如需使用，请调用 SDK<INetwork>.Register(实现) 注入，
 * 否则 SDK<INetwork>.Instance 会抛出“还没有注册实现”。
 ************************************************/

namespace Game.SDK
{
    public interface INetwork
    {
        /// <summary>获取校验后的服务器时间（毫秒）。</summary>
        long GetValidateServerTime();

        /// <summary>获取上次同步的服务器时间（毫秒）。</summary>
        long GetLastSyncServerTime();
    }
}
