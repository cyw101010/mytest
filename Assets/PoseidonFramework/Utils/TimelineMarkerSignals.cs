using System;
using System.Collections.Generic;
using Framework.Utils;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

/// <summary>
/// Timeline Markers Signal 监听工具类
/// 用于监听Timeline上MarkerTrack中的SignalEmitter发出的信号
/// </summary>
public static class TimelineMarkerSignals
{
    private static readonly Dictionary<PlayableDirector, SignalReceiver> receivers =
        new Dictionary<PlayableDirector, SignalReceiver>();

    private static readonly Dictionary<PlayableDirector, Dictionary<string, List<Action>>> callbacks =
        new Dictionary<PlayableDirector, Dictionary<string, List<Action>>>();

    private static readonly Dictionary<PlayableDirector, HashSet<SignalAsset>> addedReactions =
        new Dictionary<PlayableDirector, HashSet<SignalAsset>>();

    // ======================================================
    // 外部 API：注册信号回调
    // ======================================================
    /// <summary>
    /// 注册Timeline Marker中的Signal回调
    /// </summary>
    /// <param name="director">PlayableDirector实例</param>
    /// <param name="signalName">Signal的名称</param>
    /// <param name="callback">回调函数</param>
    public static void Register(PlayableDirector director, string signalName, Action callback)
    {
        if (director == null)
        {
            // Debug.LogError("[TimelineMarkerSignals] Director不能为空");
            return;
        }

        EnsureInit(director);

        if (!callbacks[director].TryGetValue(signalName, out var list))
        {
            list = new List<Action>();
            callbacks[director][signalName] = list;
        }

        if (!list.Contains(callback))
        {
            list.Add(callback);
            // Debug.Log($"[TimelineMarkerSignals] 已注册Signal回调: {signalName}");
            
            // 如果Signal已存在于Timeline中，立即设置反应
            if (receivers.TryGetValue(director, out var receiver))
            {
                EnsureSignalReaction(director, signalName, receiver);
            }
        }

        // 确保绑定已设置（可能在注册时Timeline还未准备好）
        EnsureBinding(director);
    }

    /// <summary>
    /// 注销Timeline Marker中的Signal回调
    /// </summary>
    /// <param name="director">PlayableDirector实例</param>
    /// <param name="signalName">Signal的名称</param>
    /// <param name="callback">要注销的回调函数</param>
    public static void Unregister(PlayableDirector director, string signalName, Action callback)
    {
        if (director == null) return;

        if (callbacks.TryGetValue(director, out var map) &&
            map.TryGetValue(signalName, out var list))
        {
            list.Remove(callback);
        }
    }

    /// <summary>
    /// 注销指定Director的所有回调
    /// </summary>
    /// <param name="director">PlayableDirector实例</param>
    public static void UnregisterAll(PlayableDirector director)
    {
        if (director == null) return;

        if (callbacks.TryGetValue(director, out var map))
        {
            map.Clear();
        }

        addedReactions.Remove(director);
        receivers.Remove(director);
    }

    // ======================================================
    // 内部初始化
    // ======================================================
    private static void EnsureInit(PlayableDirector director)
    {
        if (receivers.ContainsKey(director))
            return;

        // SignalReceiver需要附加到Director的GameObject上
        var receiver = director.GetComponent<SignalReceiver>();
        if (receiver == null)
        {
            receiver = director.gameObject.AddComponent<SignalReceiver>();
        }

        receivers[director] = receiver;
        callbacks[director] = new Dictionary<string, List<Action>>();
        addedReactions[director] = new HashSet<SignalAsset>();

        SetupMarkerTrackReactions(director, receiver);
    }

    /// <summary>
    /// 确保特定Signal的反应已设置
    /// </summary>
    private static void EnsureSignalReaction(PlayableDirector director, string signalName, SignalReceiver receiver)
    {
        var timeline = director.playableAsset as TimelineAsset;
        if (timeline == null)
            return;

        MarkerTrack markerTrack = timeline.markerTrack;
        if (markerTrack == null)
        {
            foreach (var track in timeline.GetOutputTracks())
            {
                if (track is MarkerTrack)
                {
                    markerTrack = track as MarkerTrack;
                    break;
                }
            }
        }

        if (markerTrack == null)
            return;

        // 查找对应的SignalEmitter
        foreach (var marker in markerTrack.GetMarkers())
        {
            if (!(marker is SignalEmitter emitter) || emitter.asset == null)
                continue;

            if (emitter.asset.name == signalName)
            {
                // 检查是否已经添加过反应
                if (!addedReactions.TryGetValue(director, out var addedSet))
                {
                    addedSet = new HashSet<SignalAsset>();
                    addedReactions[director] = addedSet;
                }

                if (!addedSet.Contains(emitter.asset))
                {
                    var evt = new UnityEngine.Events.UnityEvent();
                    evt.AddListener(() => 
                    {
                        // Debug.Log($"[TimelineMarkerSignals] Signal触发: {signalName}");
                        Invoke(director, signalName);
                    });
                    receiver.AddReaction(emitter.asset, evt);
                    addedSet.Add(emitter.asset);
                    // Debug.Log($"[TimelineMarkerSignals] 为Signal {signalName} 添加反应");
                }
                break;
            }
        }
    }

    /// <summary>
    /// 确保绑定已正确设置
    /// </summary>
    private static void EnsureBinding(PlayableDirector director)
    {
        if (!receivers.TryGetValue(director, out var receiver))
            return;

        var timeline = director.playableAsset as TimelineAsset;
        if (timeline == null)
            return;

        MarkerTrack markerTrack = timeline.markerTrack;
        if (markerTrack == null)
        {
            foreach (var track in timeline.GetOutputTracks())
            {
                if (track is MarkerTrack)
                {
                    markerTrack = track as MarkerTrack;
                    break;
                }
            }
        }

        if (markerTrack != null)
        {
            // 确保绑定已设置
            var currentBinding = director.GetGenericBinding(markerTrack);
            if (currentBinding != receiver)
            {
                director.SetGenericBinding(markerTrack, receiver);
                // Debug.Log($"[TimelineMarkerSignals] 重新绑定MarkerTrack到SignalReceiver");
            }
        }
    }

    private static void SetupMarkerTrackReactions(PlayableDirector director, SignalReceiver receiver)
    {
        var timeline = director.playableAsset as TimelineAsset;
        if (timeline == null)
        {
            // Debug.LogWarning($"[TimelineMarkerSignals] Director {director.name} 的playableAsset不是TimelineAsset");
            return;
        }

        // 获取MarkerTrack - 优先使用timeline.markerTrack属性
        MarkerTrack markerTrack = timeline.markerTrack;
        
        // 如果markerTrack为空，尝试从输出轨道中查找
        if (markerTrack == null)
        {
            foreach (var track in timeline.GetOutputTracks())
            {
                if (track is MarkerTrack)
                {
                    markerTrack = track as MarkerTrack;
                    break;
                }
            }
        }

        if (markerTrack == null)
        {
            // Debug.LogWarning($"[TimelineMarkerSignals] Timeline {timeline.name} 中没有找到MarkerTrack");
            return;
        }

        // Debug.Log($"[TimelineMarkerSignals] 找到MarkerTrack: {markerTrack.name}");

        // 遍历MarkerTrack上的所有Markers
        var markers = markerTrack.GetMarkers();
        bool hasSignal = false;
        int signalCount = 0;

        foreach (var marker in markers)
        {
            if (!(marker is SignalEmitter emitter) || emitter.asset == null)
                continue;

            hasSignal = true;
            signalCount++;
            string signalName = emitter.asset.name;

            // Debug.Log($"[TimelineMarkerSignals] 找到Signal: {signalName} at time {marker.time}");

            // 如果还没这个callback列表，则初始化
            if (!callbacks[director].ContainsKey(signalName))
                callbacks[director][signalName] = new List<Action>();

            // 创建UnityEvent包装回调
            var evt = new UnityEngine.Events.UnityEvent();
            evt.AddListener(() => 
            {
                // Debug.Log($"[TimelineMarkerSignals] Signal触发: {signalName}");
                Invoke(director, signalName);
            });

            // 添加反应到SignalReceiver
            if (!addedReactions[director].Contains(emitter.asset))
            {
                receiver.AddReaction(emitter.asset, evt);
                addedReactions[director].Add(emitter.asset);
            }
        }

        // Debug.Log($"[TimelineMarkerSignals] 共找到 {signalCount} 个Signal");

        // 绑定MarkerTrack → receiver
        if (hasSignal)
        {
            director.SetGenericBinding(markerTrack, receiver);
            // Debug.Log($"[TimelineMarkerSignals] 已绑定MarkerTrack到SignalReceiver");
        }
        else
        {
            // Debug.LogWarning($"[TimelineMarkerSignals] MarkerTrack中没有找到SignalEmitter");
        }
    }

    // ======================================================
    // 执行事件回调
    // ======================================================
    private static void Invoke(PlayableDirector director, string signalName)
    {
        if (callbacks.TryGetValue(director, out var map) &&
            map.TryGetValue(signalName, out var list))
        {
            // 创建副本以避免在回调中修改列表导致的问题
            var callbacksCopy = new List<Action>(list);
            foreach (var cb in callbacksCopy)
            {
                try
                {
                    cb?.Invoke();
                }
                catch (Exception e)
                {
                    LogTool.Error(()=>$"[TimelineMarkerSignals] 执行Signal '{signalName}' 的回调时发生错误: {e}");
                }
            }
        }
    }
}

