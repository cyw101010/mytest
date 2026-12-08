// **********************************************
// Copyright(c) 2024 by com.dragonplus
// All right reserved
// 
// Author : guomeng.lu
// Date : 2024/08/07
// Ver : 1.0.0
// **********************************************

using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;
using YooAsset;

namespace DragonPlus.Asset
{
    public class ResourceDownloader
    {
        public delegate void OnInitDelegate(bool isOk);

        public delegate void OnFinishDelegate(bool isSucceed);

        public delegate void OnRefreshDelegate(float progress, bool isWaiting);


        class DownloadInfo
        {
            public string key;
            public string[] tags;
            public System.Action<bool> onFinish;
            public System.Action<float, bool> onRefresh;
            public float progress;
        }

        private static ObjectPool<DownloadInfo> downloadInfoPool = new ObjectPool<DownloadInfo>(() => new DownloadInfo(), null, (info) =>
        {
            info.tags = null;
            info.onFinish = null;
            info.onRefresh = null;
        });

        static List<string> tempList = new List<string>();

        Queue<DownloadInfo> queue = new Queue<DownloadInfo>();
        Dictionary<string, DownloadInfo> dict = new Dictionary<string, DownloadInfo>();
        DownloadInfo current;

        static string GetKey(string[] tags)
        {
            if (tags.Length == 1)
            {
                return tags[0];
            }

            tempList.AddRange(tags);
            tempList.Sort();
            string key = tempList[0];
            for (int i = 1; i < tempList.Count; i++)
            {
                key += "_" + tempList[i];
            }
            tempList.Clear();
            return key;
        }

        ResourceDownloaderOperation GetDownloaderOperation(string[] tags)
        {
            return ResourceManager.Package.CreateResourceDownloader(tags, 2, 3, 20);
        }

        // 注释参考重载方法
        public void CheckDownloadState(Object binder, string tag, OnInitDelegate onInit, OnFinishDelegate onFinish = null, OnRefreshDelegate onRefresh = null)
        {
            CheckDownloadState(binder, new string[] {tag}, onInit, onFinish, onRefresh);
        }

        /// <summary>
        /// 下载状态刷新方法，目前有三个状态
        /// 1，当资源正在下载中(此前调用过Download)，会将onFinish，onRefresh注入进去用来刷新(之前注册的还在，但是如果之前的binder被销毁后就不会被调用了)，同时立即执行一次onRefresh  (会忽略onInit)
        /// 2，当资源没在下载中且并不需要下载，会立即执行 onInit(true)  (会忽略onFinish，onRefresh，等下次执行Download时重新传入)
        /// 3，当资源没在下载中且需要下载，会立即执行 onInit(false)  (会忽略onFinish，onRefresh，等下次执行Download时重新传入)
        /// </summary>
        /// <param name="binder">生命周期绑定对象，当binder为null时(或被销毁后)回调不会被执行</param>
        /// <param name="tags">需要下载的标签数组</param>
        /// <param name="onInit">未下载时的静态状态回调，如果资源准备就绪返回true，如果未就绪(需要下载)返回false</param>
        /// <param name="onFinish">下载完成回调，成功返回true</param>
        /// <param name="onRefresh">进度更新回调，progress为进度0-1，isWaiting表示是否在等待其他任务下载</param>
        public void CheckDownloadState(Object binder, string[] tags, OnInitDelegate onInit, OnFinishDelegate onFinish = null, OnRefreshDelegate onRefresh = null)
        {
            string key = GetKey(tags);
            if (dict.ContainsKey(key))
            {
                Download(key, binder, tags, onFinish, onRefresh);
            }
            else
            {
                if (binder)
                {
                    onInit?.Invoke(!IsNeedDownload(tags));
                }
            }
        }

        public bool IsNeedDownload(string tag)
        {
            return IsNeedDownload(new string[] {tag});
        }

        public bool IsNeedDownload(string[] tags)
        {
            return GetDownloaderOperation(tags).TotalDownloadCount > 0;
        }

        public bool IsDownloading(string tag)
        {
            return dict.ContainsKey(tag);
        }

        public bool IsDownloading(string[] tags)
        {
            return dict.ContainsKey(GetKey(tags));
        }

        // 注释参考重载方法
        public void Download(Object binder, string tag, OnFinishDelegate onFinish = null, OnRefreshDelegate onRefresh = null)
        {
            Download(binder, new string[] {tag}, onFinish, onRefresh);
        }

        /// <summary>
        /// 通过标签方式的下载接口(当前帧会执行一次onRefresh回调用来立即刷新）
        /// </summary>
        /// <param name="binder">生命周期绑定对象，当binder为null时(或被销毁后)回调不会被执行</param>
        /// <param name="tags">需要下载的标签数组</param>
        /// <param name="onFinish">下载完成回调，成功返回true</param>
        /// <param name="onRefresh">进度更新回调，progress为进度0-1，isWaiting表示是否在等待其他任务下载</param>
        public void Download(Object binder, string[] tags, OnFinishDelegate onFinish = null, OnRefreshDelegate onRefresh = null)
        {
            Download(GetKey(tags), binder, tags, onFinish, onRefresh);
        }

        void Download(string key, Object binder, string[] tags, OnFinishDelegate onFinish = null, OnRefreshDelegate onRefresh = null)
        {
            System.Action<bool> onFinishWrap = isSucceed =>
            {
                if (binder)
                {
                    onFinish?.Invoke(isSucceed);
                }
            };

            System.Action<float, bool> onRefreshWrap = (progress, isWaiting) =>
            {
                if (binder)
                {
                    onRefresh?.Invoke(progress, isWaiting);
                }
            };

            if (dict.TryGetValue(key, out var downloadInfo))
            {
                downloadInfo.onFinish += onFinishWrap;
                downloadInfo.onRefresh += onRefreshWrap;
            }
            else
            {
                downloadInfo = downloadInfoPool.Get();
                downloadInfo.key = key;
                downloadInfo.tags = tags;
                downloadInfo.onFinish = onFinishWrap;
                downloadInfo.onRefresh = onRefreshWrap;
                downloadInfo.progress = 0;
                dict.Add(key, downloadInfo);

                if (current == null)
                {
                    BeginDownload(downloadInfo);
                }
                else
                {
                    queue.Enqueue(downloadInfo);
                }
            }
            onRefreshWrap(downloadInfo.progress, downloadInfo != current);
        }

        void BeginDownload(DownloadInfo downloadInfo)
        {
            current = downloadInfo;
            var downloaderOperation = GetDownloaderOperation(downloadInfo.tags);

            downloaderOperation.OnDownloadOverCallback = isSucceed =>
            {
                downloadInfo.onFinish(isSucceed);
                dict.Remove(downloadInfo.key);
                downloadInfoPool.Release(downloadInfo);
                if (queue.TryDequeue(out var next))
                {
                    BeginDownload(next);
                }
                else
                {
                    current = null;
                }
            };

            downloaderOperation.OnDownloadProgressCallback = (totalDownloadCount, currentDownloadCount, totalDownloadBytes, currentDownloadBytes) =>
            {
                downloadInfo.progress = (float)currentDownloadBytes / totalDownloadBytes;
                downloadInfo.onRefresh(downloadInfo.progress, false);
            };

            downloaderOperation.BeginDownload();
        }
    }
}