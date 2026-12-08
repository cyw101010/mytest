/*
 * 其他项目的参考代码
 */

using System;
using System.Collections;
using System.Collections.Generic;
using DragonPlus.Asset;
using UnityEngine;
using YooAsset;
using Random = UnityEngine.Random;

namespace Launcher
{
    public static class DownloadProcess
    {
        private const string UpdateForcedName    = "DownloadUpdateForced";
        private const string UpdateSuggestedName = "DownloadUpdateSuggested";
        private const string UpdateTimeName      = "DownloadUpdateTime";

        private static bool waitFlag  = false;
        private static int  callCount = 0;

        static IEnumerator Waiting()
        {
            waitFlag = true;
            // UIMessageBox.Show("download_failed_retry", () => waitFlag = false);
            while (waitFlag)
            {
                yield return new WaitForSeconds(0.25f);
            }
        }

        public static IEnumerator CheckAndDownload(List<string> tags, System.Action refreshCallback)
        {
            for (var i = tags.Count - 1; i >= 0; i--)
                if (string.IsNullOrEmpty(tags[i]))
                    tags.RemoveAt(i);
            callCount++;
            bool forced = !string.IsNullOrEmpty(PlayerPrefs.GetString(UpdateForcedName));
            bool suggested = !string.IsNullOrEmpty(PlayerPrefs.GetString(UpdateSuggestedName));
            int lastUpdateTime = PlayerPrefs.GetInt(UpdateTimeName);
            int curTime = (int)(GetTimeStampLocal() / 1000);
            string localVersion = ResourceManager.Package.GetPackageVersion();
            string remoteVersion = localVersion;
            // UILoading uiLoading = UIManager.Open<UILoading>();
            UpdatePackageManifestOperation manifestOperation;

            // 获取本地的Manifest(理论上不依赖网络)，如果检查到动态资源需要下载，则进入强制下载模式
            while (true)
            {
                manifestOperation = ResourceManager.Package.UpdatePackageManifestAsync(localVersion, false, 15);
                yield return manifestOperation;

                if (manifestOperation.Status == EOperationStatus.Succeed)
                {
                    foreach (var tag in tags)
                    {
                        var downloaderOperation = ResourceManager.Package.CreateResourceDownloader(tag, 5, 1, 10);
                        if (downloaderOperation.TotalDownloadCount > 0)
                        {
                            forced = true;
                            break;
                        }
                    }

                    break;
                }
                else
                {
                    yield return Waiting();
                }
            }

            // 弱联网游戏在非强制下载模式下有个CD保护
            if (!forced && !suggested && curTime < lastUpdateTime + 3600 * 8)
            {
#if UNITY_EDITOR
                if (Random.Range(0, 2) == 0)
                {
                    refreshCallback();
                }
#endif
                if (callCount == 1)
                {
                    var versionOperation = ResourceManager.Package.UpdatePackageVersionAsync(true, 10);
                    versionOperation.Completed += (_) =>
                    {
                        if (versionOperation.Status == EOperationStatus.Succeed)
                        {
                            if (versionOperation.PackageVersion != localVersion)
                            {
                                PlayerPrefs.SetString(UpdateSuggestedName, "true");
                            }
                        }
                    };
                }

                yield break;
            }

            // 只有启动游戏第一次热更检测时才会拉取远端配置(这个限制只是简化各个功能模块的资源、配置、数据等刷新流程)
            // 因为刚进入游戏热更后需要刷新的数据少且可控，如果在游戏里玩了很久再退回到登录界面进行热更，则变化的数据多且不可控，所以这个时候只下载必须的动态资源
            if (callCount == 1)
            {
                // 获取远端的版本号(依赖网络)
                while (true)
                {
                    var versionOperation = ResourceManager.Package.UpdatePackageVersionAsync(true, 5);
                    yield return versionOperation;

                    if (versionOperation.Status == EOperationStatus.Succeed)
                    {
                        remoteVersion = versionOperation.PackageVersion;
                        break;
                    }
                    else
                    {
                        if (forced)
                        {
                            yield return Waiting();
                        }
                        else
                        {
                            yield break;
                        }
                    }
                }

                // 获取远端的Manifest(在没有下载的情况下依赖网络)
                while (true)
                {
                    manifestOperation = ResourceManager.Package.UpdatePackageManifestAsync(remoteVersion, false, 15);
                    yield return manifestOperation;

                    if (manifestOperation.Status == EOperationStatus.Succeed)
                    {
                        break;
                    }
                    else
                    {
                        if (forced)
                        {
                            yield return Waiting();
                        }
                        else
                        {
                            yield break;
                        }
                    }
                }
            }

            float lastDownloadBytes = 0;
            // 下载资源
            while (true)
            {
                var downloaderOperation = ResourceManager.Package.CreateResourceDownloader("Install", 5, 2, 10);
                foreach (var tag in tags)
                {
                    downloaderOperation.Combine(ResourceManager.Package.CreateResourceDownloader(tag, 5, 2, 10));
                }

                if (downloaderOperation.TotalDownloadCount == 0)
                {
                    break;
                }

                downloaderOperation.OnDownloadProgressCallback = (totalDownloadCount, currentDownloadCount, totalDownloadBytes, currentDownloadBytes) =>
                {
                    // uiLoading.SetProgress((currentDownloadBytes + lastDownloadBytes) / (totalDownloadBytes + lastDownloadBytes));
                };

                PlayerPrefs.SetString(UpdateForcedName, "true");
                downloaderOperation.BeginDownload();
                // BiUtil.SendGameEvent(BiEventScrewHero.Types.GameEventType.GameEventDownloadStart);
                yield return downloaderOperation;
                lastDownloadBytes += downloaderOperation.CurrentDownloadBytes;

                if (downloaderOperation.Status == EOperationStatus.Succeed)
                {
                    // BiUtil.SendGameEvent(BiEventScrewHero.Types.GameEventType.GameEventDownloadFinish);
                    break;
                }
                else
                {
                    // BiUtil.SendGameEvent(BiEventScrewHero.Types.GameEventType.GameEventDownloadFailure);
                    yield return Waiting();
                }
            }

            if (lastDownloadBytes > 0)
            {
                Debug.Log($"Total Download {System.Math.Round(lastDownloadBytes / 1024, 1)}KB");
            }

            PlayerPrefs.SetString(UpdateForcedName, "");
            PlayerPrefs.SetString(UpdateSuggestedName, "");

            if (callCount == 1)
            {
                PlayerPrefs.SetInt(UpdateTimeName, curTime);
            }

            if (localVersion != remoteVersion)
            {
                manifestOperation.SavePackageVersion();
                refreshCallback();
            }
        }

        public static long GetTimeStampLocal()
        {
            return GetTimeStampLocal(DateTime.Now);
        }

        public static long GetTimeStampLocal(DateTime date)
        {
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            long timeStamp = (long)(date - startTime).TotalMilliseconds;
            return timeStamp;
        }
    }
}