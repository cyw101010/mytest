using DragonPlus.Save;
using DragonU3DSDK.Storage;
using Game.SDK;

namespace Framework.Utils
{
    public struct EventSettingsChange : IEvent
    {
    }

    public class Settings
    {
        public StorageSetting Storage;

        private Settings()
        {
            Load();

            EventBus.Register<EventStorageReload>(OnEventStorageReload);
        }

        private void Relase()
        {
            EventBus.UnRegister<EventStorageReload>(OnEventStorageReload);
        }

        private void OnEventStorageReload(EventStorageReload obj)
        {
            Load();
        }

        public void Load()
        {
            Storage = SDK<IStorage>.Instance.Get<StorageSetting>();
        }

        public static Settings Instance { get; } = new();

        public bool MusicSwitch
        {
            get { return Storage.MusicSwitch; }
            set
            {
                Storage.MusicSwitch = value;
                if (value)
                {
                    AudioManager.ResumeAllMusic();
                }
                else
                {
                    AudioManager.PauseAllMusic();
                }
            }
        }

        public bool SoundSwitch
        {
            get { return Storage.SoundSwitch; }
            set
            {
                Storage.SoundSwitch = value;
                if (!value)
                {
                    AudioManager.StopAllSounds();
                }
                else
                {
                    AudioManager.ResumeAllSounds();
                }

                /*if (value)
                {
                    AudioManager.ResumeAllMusic();
                }
                else
                {
                    AudioManager.PauseAllMusic();
                }*/

                EventBus.Send<EventSettingsChange>();
            }
        }

        public bool NoticeSwitch
        {
            get { return Storage.NoticeSwitch; }
            set { Storage.NoticeSwitch = value; }
        }

        public bool VibrateSwitch
        {
            get { return Storage.VibrateSwitch; }
            set { Storage.VibrateSwitch = value; }
        }
    }
}