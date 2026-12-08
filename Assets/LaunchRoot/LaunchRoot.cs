using System;
using System.Reflection;
//using Game.Core;
using DragonPlus.Localization;
//using DragonPlus.Network;
//using DragonPlus.Save;
//using DragonPlus.Tracking;
//using DragonU3DSDK.Network.API.Protocol;
//using Firebase.Analytics;
using Launcher;
using Scripts.Install;
using UnityEngine;
using EventBus = GameFoundation.Utils.EventBus;
//using GameEventType = DragonU3DSDK.Network.API.Protocol.BiEventBlockPuzzle3.Types.GameEventType;


public class LaunchRoot
{
    public static UILoading LoadingUI;
    public const  float     LoginProgressBase       = 0.8f;
    public const  float     LoginFinishProgressBase = 0.9f;

    [RuntimeInitializeOnLoadMethod]
    private static void AutoStart()
    {
        EventBus.Register<EventLauncherDownloadProgressChanged>(OnEventLauncherDownloadProgressChanged);
        EventBus.Register<EventLauncherDownloadFailPop>(OnEventLauncherDownloadFailPop);
        EventBus.Register<EventLauncherDownloadStart>(OnEventLauncherDownloadStart);
        EventBus.Register<EventLauncherDownloadFinish>(OnEventLauncherDownloadFinish);
        EventBus.Register<EventLauncherDownloadFail>(OnEventLauncherDownloadFail);
        
        LocaleConfigManager.Instance.LoadBakLocale();
        OpenLoadingUI();
        LoadingUI.SetTargetProgress(0f);
        Launcher.Launcher.AutoStart();
    }

    private static void OnEventLauncherDownloadFailPop(EventLauncherDownloadFailPop obj)
    {
        UILaunchTips.Open("UI_common_tips_Lost", $"UI_loading_fail_button", Launcher.Launcher.DownloadRetry);
    }

    private static void OnEventLauncherDownloadProgressChanged(EventLauncherDownloadProgressChanged obj)
    {
        var downloadProgress = obj.progress * LoginProgressBase; //下载占用80%,登陆占用20%
        LoadingUI.SetTargetProgress(downloadProgress);
    }

    private static void OnEventLauncherDownloadFail(EventLauncherDownloadFail obj)
    {
       
    }

    private static void OnEventLauncherDownloadFinish(EventLauncherDownloadFinish obj)
    {
        
    }

    private static void OnEventLauncherDownloadStart(EventLauncherDownloadStart obj)
    {
        
    }

    

    public static void OpenLoadingUI()
    {
        LoadingUI = UILoading.Open();
    }

    public static void CloseLoadingUI()
    {
        LoadingUI?.Close();
        LoadingUI = null;
    }
}