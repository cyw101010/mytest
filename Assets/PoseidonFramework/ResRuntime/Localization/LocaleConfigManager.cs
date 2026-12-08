using System.Collections.Generic;
using System.Text.RegularExpressions;
using Framework;
using Newtonsoft.Json;
using UnityEngine;

namespace DragonPlus.Localization
{
    public class LocaleConfigManager
    {
        private LocaleConfigManager()
        {
        }

        public static LocaleConfigManager Instance { get; } = new();

        Dictionary<string, Dictionary<string, string>> localeConfigs = new Dictionary<string, Dictionary<string, string>>();

        ////////////////
        // 备份版多语言，从app里读取的
        Dictionary<string, Dictionary<string, string>> bakLocaleConfigs = new Dictionary<string, Dictionary<string, string>>();
        private bool                                   loadedFromApp    = false;

        /// <summary>
        /// 读取一份本地的多语言
        /// </summary>
        public void LoadBakLocale()
        {
            if (loadedFromApp)
            {
                return;
            }

            foreach (string locale in LocalizationManager.Instance.supportedLocale)
            {
                var configPath = "Config/LocaleConfig/locale_loading_" + locale;
                TextAsset ta = Resources.Load<TextAsset>(configPath);
                string content = ta.text;


                List<LocaleItemConfig> localeConfig = JsonConvert.DeserializeObject<List<LocaleItemConfig>>(content);
                if (localeConfig != null && localeConfig.Count > 0)
                {
                    Dictionary<string, string> configs = new Dictionary<string, string>();
                    foreach (LocaleItemConfig c in localeConfig)
                    {
                        configs[c.Key] = c.Value;
                    }

                    ////add home
                    //if(locale.Equals(Locale.ENGLISH))
                    //{
                    //    TextAsset textAssetHome = Resources.Load<TextAsset>("Configs/global_localization");
                    //    if (textAssetHome.text != null)
                    //    {
                    //        List<TableGlobal_Localization> configHome = DragonU3DSDK.Config.TableManager.DeSerialize<TableGlobal_Localization>(textAssetHome.text);
                    //        foreach (TableGlobal_Localization kv in configHome)
                    //        {
                    //            configs[kv.key] = kv.en;
                    //        }
                    //    }
                    //}
                    bakLocaleConfigs[locale] = configs;
                }
            }

            loadedFromApp = true;
        }

        public void InitConfigs(string content, string locale)
        {
            if (localeConfigs.ContainsKey(locale)) return;

            var localeConfig = JsonConvert.DeserializeObject<List<LocaleItemConfig>>(content);

            if (localeConfig != null && localeConfig.Count > 0)
            {
                Dictionary<string, string> configs = new Dictionary<string, string>();
                foreach (LocaleItemConfig c in localeConfig)
                {
                    if (string.IsNullOrEmpty(c.Key))
                    {
                        Debug.LogError("key is " + c.Key + "  value is " + c.Value);
                        continue;
                    }

                    if (configs.ContainsKey(c.Key))
                    {
                        configs[c.Key] = c.Value;
                    }
                    else
                    {
                        configs.Add(c.Key, c.Value);
                    }
                }

                localeConfigs[locale] = configs;
            }
        }

        // 对嵌套的key进行处理
        string ReplaceKeyVlaue(Dictionary<string, Dictionary<string, string>> tempLocaleConfigs, string locale, string key)
        {
            string value = tempLocaleConfigs[locale][key];
            if (string.IsNullOrEmpty(value))
                return "";

            MatchCollection Matches = Regex.Matches(value, "%{(.+?)}");
            foreach (Match match in Matches)
                value = value.Replace("%{" + match.Groups[1].Value + "}", GetLocalString(match.Groups[1].Value, locale));

            return value;
        }

        public string GetLocalString(string key, string locale)
        {
            if (localeConfigs.ContainsKey(locale) && localeConfigs[locale].ContainsKey(key)) //从远端多语言里get到了
            {
                return ReplaceKeyVlaue(localeConfigs, locale, key);
            }

            if (bakLocaleConfigs.ContainsKey(locale) && bakLocaleConfigs[locale].ContainsKey(key)) //从备份版多语言里get到了
            {
                return ReplaceKeyVlaue(bakLocaleConfigs, locale, key);
            }

            return key;
        }

        public Dictionary<string, string> GetCurrenLocalFileDic()
        {
            var local = LocalizationManager.Instance.GetCurrentLocale();

            var result = localeConfigs[local];
            var backLocalDic = bakLocaleConfigs[local];
            result.Merge(backLocalDic);

            return result;
        }
    }

    public static class DictionaryExtensions
    {
        public static void Merge<TKey, TValue>(this IDictionary<TKey, TValue> first, IDictionary<TKey, TValue> second)
        {
            if (second == null || first == null) return;
            if (second.Count == 0) return;

            foreach (var item in second)
            {
                if (!first.ContainsKey(item.Key))
                {
                    first.Add(item.Key, item.Value);
                }
            }
        }
    }
}