using GameFoundation.Utils;

namespace Launcher
{
    public struct EventLauncherDownloadStart : IEvent
    {
        public string fileName;

        public EventLauncherDownloadStart(string fileName)
        {
            this.fileName = fileName;
        }
    }

    public struct EventLauncherDownloadFinish : IEvent
    {
    }

    public struct EventLauncherDownloadFail : IEvent
    {
        public string fileName;

        public EventLauncherDownloadFail(string fileName)
        {
            this.fileName = fileName;
        }
    }

    public struct EventLauncherDownloadFailPop : IEvent
    {
    }

    public struct EventLauncherDownloadProgressChanged : IEvent
    {
        public float progress;

        public EventLauncherDownloadProgressChanged(float progress)
        {
            this.progress = progress;
        }
    }

    public struct EventLauncherDownloadRetry : IEvent
    {
    }
}