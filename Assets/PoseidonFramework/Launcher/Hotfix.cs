using System.Collections;
using UnityEngine;
using DragonPlus.Asset;
using YooAsset;
using GameFoundation.Utils;

namespace Launcher
{
    public class Hotfix
    {
        private bool _downloadFinish;

        public IEnumerator Start()
        {
            yield return RequestPackageVersion();

            while (!_downloadFinish) yield return new WaitForEndOfFrame();
        }

        private IEnumerator RequestPackageVersion()
        {
            while ((ResourceManager.Package.InitializeStatus != EOperationStatus.Succeed)) yield return new WaitForEndOfFrame();

            var packageVersion = ResourceManager.Package.GetPackageVersion();
            Debug.Log($"Hotfix-- packageVersion - 1:{packageVersion}");
            var versionOp = ResourceManager.Package.UpdatePackageVersionAsync();
            yield return versionOp;
            if (versionOp.Status == EOperationStatus.Succeed)
            {
                packageVersion = versionOp.PackageVersion;
                Debug.Log($"Hotfix-- packageVersion - 2:{packageVersion}");

                var manifestOp = ResourceManager.Package.UpdatePackageManifestAsync(packageVersion, true, 15);
                yield return manifestOp;

                if (manifestOp.Status == EOperationStatus.Succeed)
                {
                    Download();
                }
                else
                {
                    _downloadFinish = true;

                    Debug.LogError($"Hotfix-- Update package version failed: {manifestOp.Status}");
                }
            }
            else
            {
                _downloadFinish = true;

                Debug.LogError($"Hotfix-- update packageVersion fail:{versionOp.Status}");
            }
        }

        private void Download()
        {
            var downloader = ResourceManager.Package.CreateResourceDownloader(ResourceManager.InstallTag, 5, 3, 10);

            Debug.Log($"Hotfix-- download count {downloader.TotalDownloadCount}");

            if (downloader.TotalDownloadCount > 0)
            {
                downloader.OnDownloadErrorCallback = OnDownloadErrorCallback; // 当某个文件下载失败
                downloader.OnDownloadOverCallback = OnDownloadOverCallback; // 当下载器结束（无论成功或失败）
                downloader.OnDownloadProgressCallback = OnDownloadProgressCallback; // 当下载进度发生变化
                downloader.OnStartDownloadFileCallback = OnStartDownloadFileCallback; // 当开始下载某个文件

                downloader.BeginDownload();
            }
            else
            {
                _downloadFinish = true;
            }
        }

        private void OnStartDownloadFileCallback(string fileName, long sizeBytes)
        {
            Debug.Log($"Hotfix-- Starting download file {fileName}");

            EventBus.DispatchInMainThread(new EventLauncherDownloadStart(fileName));
        }

        private void OnDownloadProgressCallback(int totalDownloadCount, int currentDownloadCount, long totalDownloadBytes, long currentDownloadBytes)
        {
            Debug.Log($"Hotfix-- Download Progress change: {currentDownloadCount}/{totalDownloadCount} - {totalDownloadBytes / (float)currentDownloadBytes}");

            var progress = currentDownloadBytes / (float)totalDownloadBytes;

            EventBus.DispatchInMainThread(new EventLauncherDownloadProgressChanged(progress));
        }

        private void OnDownloadOverCallback(bool isSucceed)
        {
            Debug.Log($"Hotfix-- Download finish {isSucceed}");

            if (isSucceed)
            {
                _downloadFinish = true;
                EventBus.DispatchInMainThread(new EventLauncherDownloadFinish());
            }
            else
            {
                EventBus.DispatchInMainThread(new EventLauncherDownloadFailPop());
            }
        }

        private void OnDownloadErrorCallback(string fileName, string error)
        {
            Debug.LogError($"Hotfix-- Download Error: {error}");

            EventBus.DispatchInMainThread(new EventLauncherDownloadFail(fileName));
        }

        public void DownloadRetry()
        {
            Download();
        }
    }
}