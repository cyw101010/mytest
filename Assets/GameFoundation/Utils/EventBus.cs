using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

namespace GameFoundation.Utils
{
    public interface IEvent
    {
    }

    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> HandlerMap = new Dictionary<Type, Delegate>();

        public static void Register<T>(Action<T> action) where T : IEvent
        {
            var eventType = typeof(T);
            if (HandlerMap.ContainsKey(eventType))
            {
                var handle = HandlerMap[eventType] as Action<T>;
                if (handle != null && handle.GetInvocationList().Contains(action))
                    return;

                handle += action;
                HandlerMap[eventType] = handle;
            }
            else
            {
                HandlerMap.Add(typeof(T), action);
            }
        }

        public static void UnRegister<T>(Action<T> action)
        {
            var eventType = typeof(T);
            if (!HandlerMap.ContainsKey(eventType))
                return;
            var handle = HandlerMap[eventType];
            if (!handle.GetInvocationList().Contains(action))
                return;
            handle = Delegate.Remove(handle, action);
            if (handle == null)
            {
                HandlerMap.Remove(eventType);
                return;
            }

            HandlerMap[eventType] = handle;
        }

        public static void UnRegister(Type eventType, Delegate action)
        {
            if (!HandlerMap.TryGetValue(eventType, out var handle))
            {
                return;
            }

            if (handle == null || !handle.GetInvocationList().Contains(action))
            {
                return;
            }

            if (!HandlerMap.ContainsKey(eventType))
                return;

            handle = Delegate.Remove(handle, action);
            if (handle == null)
            {
                HandlerMap.Remove(eventType);
                return;
            }

            HandlerMap[eventType] = handle;
        }

        public static void Send<T>(T eventData = default) where T : IEvent
        {
            var t = typeof(T);
            if (!HandlerMap.ContainsKey(t))
                return;
            var handle = HandlerMap[t] as Action<T>;
            handle?.Invoke(eventData);
        }

        private static SynchronizationContext s_MainThreadContext;
        private static int s_MainThreadId;

        /// <summary>进入 PlayerLoop 前记录主线程标识与同步上下文。</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CaptureMainThread()
        {
            s_MainThreadId = Thread.CurrentThread.ManagedThreadId;
            s_MainThreadContext = SynchronizationContext.Current;
        }

        /// <summary>
        /// 线程安全派发：主线程直接 Send，后台线程投递到主线程再 Send。
        /// </summary>
        public static void DispatchInMainThread<T>(T eventData = default) where T : IEvent
        {
            if (s_MainThreadContext == null || Thread.CurrentThread.ManagedThreadId == s_MainThreadId)
            {
                Send(eventData);
                return;
            }

            s_MainThreadContext.Post(_ => Send(eventData), null);
        }
    }
}