namespace Framework.Utils
{
    using UnityEngine;

    public static class PlayerPrefsHelper
    {
        private const string KeysKey = "UnityPlayerPrefsViewer_Keys";

        public static void SetString(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
            SaveKey(key);
            PlayerPrefs.Save();
        }

        public static string GetString(string key, string defaultValue = "")
        {
            return PlayerPrefs.GetString(key, defaultValue);
        }

        public static void SetInt(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            SaveKey(key);
            PlayerPrefs.Save();
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            return PlayerPrefs.GetInt(key, defaultValue);
        }

        public static void SetFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            SaveKey(key);
            PlayerPrefs.Save();
        }

        public static float GetFloat(string key, float defaultValue = 0.0f)
        {
            return PlayerPrefs.GetFloat(key, defaultValue);
        }

        public static void DeleteKey(string key)
        {
            PlayerPrefs.DeleteKey(key);
            RemoveKey(key);
            PlayerPrefs.Save();
        }

        public static void DeleteAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.DeleteKey(KeysKey);
        }

        public static void RemoveUselessCachedKeys()
        {
            PlayerPrefs.DeleteKey(KeysKey);
            PlayerPrefs.Save();
        }

        public static string[] GetAllKeys()
        {
            string keysString = PlayerPrefs.GetString(KeysKey, "");
            return keysString.Split(new char[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
        }

        private static void SaveKey(string key)
        {
#if UNITY_EDITOR
            string keysString = PlayerPrefs.GetString(KeysKey, "");
            keysString += key + ",";
            PlayerPrefs.SetString(KeysKey, keysString);
#endif
        }

        private static void RemoveKey(string key)
        {
            string keysString = PlayerPrefs.GetString(KeysKey, "");
            keysString = keysString.Replace(key + ",", "");
            PlayerPrefs.SetString(KeysKey, keysString);
        }

        public static bool HasKey(string key)
        {
            return PlayerPrefs.HasKey(key);
        }
    }
}