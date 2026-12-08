/************************************************
 * Storage class : StorageSetting
 * This file is can not be modify !!!
 * If there is some problem, ask bin.guo.
 ************************************************/

using System;
using DragonPlus.Save;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace DragonU3DSDK.Storage
{
    [System.Serializable]
    public class StorageSetting : StorageBase
    {
        // 震动开关
        [JsonProperty] bool vibrateSwitch;

        [JsonIgnore]
        public bool VibrateSwitch
        {
            get { return vibrateSwitch; }
            set
            {
                if (vibrateSwitch != value)
                {
                    vibrateSwitch = value;
                    Profile.Instance.UpdateLocalVersion();
                }
            }
        }
        // ---------------------------------//

        // 音乐开关
        [JsonProperty] bool musicSwitch;

        [JsonIgnore]
        public bool MusicSwitch
        {
            get { return musicSwitch; }
            set
            {
                if (musicSwitch != value)
                {
                    musicSwitch = value;
                    Profile.Instance.UpdateLocalVersion();
                }
            }
        }
        // ---------------------------------//

        // 音效开关
        [JsonProperty] bool soundSwitch;

        [JsonIgnore]
        public bool SoundSwitch
        {
            get { return soundSwitch; }
            set
            {
                if (soundSwitch != value)
                {
                    soundSwitch = value;
                    Profile.Instance.UpdateLocalVersion();
                }
            }
        }
        // ---------------------------------//

        // 通知开关
        [JsonProperty] bool noticeSwitch;

        [JsonIgnore]
        public bool NoticeSwitch
        {
            get { return noticeSwitch; }
            set
            {
                if (noticeSwitch != value)
                {
                    noticeSwitch = value;
                    Profile.Instance.UpdateLocalVersion();
                }
            }
        }
        // ---------------------------------//
    }
}