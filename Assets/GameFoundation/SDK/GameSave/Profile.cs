/************************************************
 * Storage class : StorageConfigHub
 * This file is can not be modify !!!
 * If there is some problem, ask bin.guo.
 ************************************************/

using System;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace DragonPlus.Save
{
    public class Profile
    {
        private static object m_Lock = new object();
        
       private static Profile m_Instance;

       /// <summary>
        /// Access singleton instance through this propriety.
        /// </summary>
        public static Profile Instance
        {
            get
            {

                lock (m_Lock)
                {
                    if (m_Instance == null)
                    {
                        // Create new instance if one doesn't already exist.
                        if (m_Instance == null)
                        {
                            m_Instance = new Profile();                    
                        }
                    }

                    return m_Instance;
                }
            }
        }

        public void UpdateLocalVersion()
        {
            StorageManager.Instance.UpdateLocalVersion();;
        }

        /// <summary>立即把当前存档写入本地磁盘。</summary>
        public void ForceSaveToDisk()
        {
            StorageManager.Instance.SaveToLocal();
        }

    }
}