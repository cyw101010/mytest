using System;
using System.Collections.Generic;
using System.Text;
using Framework;
using Framework.Utils;
using TMPro;
using UnityEngine;

namespace DragonPlus.Localization
{
    public sealed class LocalizationManager /*: IEventHandler<ProfileReplacedEvent>, IEventHandler<ProfileFetchedEvent>*/
    {
        // 拉取到远端存档后，切换语言的委托事件
        public delegate void LocalizationAction();

        public static event LocalizationAction OnLocalization;

        private string current_locale = Locale.ENGLISH;

        private Dictionary<string, Material>      m_CacheMaterial = new Dictionary<string, Material>();
        private Dictionary<string, TMP_FontAsset> m_CacheFont     = new Dictionary<string, TMP_FontAsset>();

        // 配置已经支持的语言
        public readonly List<string> supportedLocale = new List<string>
        {
            Locale.ENGLISH,
            Locale.GERMAN,
            Locale.FRENCH,
            Locale.KOREA,
            Locale.JAPANESE,
            Locale.SPANISH,
            Locale.PORTUGUESE,
            Locale.CHINESE_SIMPLIFIED,
            Locale.CHINESE_TRADITION,
            Locale.RUSSIAN,
        };

        private static readonly LocalizationManager instance = new LocalizationManager();

        static LocalizationManager()
        {
        }

        private LocalizationManager()
        {
            //EventManager.Instance.Subscribe<ProfileReplacedEvent>(this);
            //EventManager.Instance.Subscribe<ProfileFetchedEvent>(this);
        }

        public static LocalizationManager Instance
        {
            get { return instance; }
        }

        // private static readonly StringBuilder m_builder = new StringBuilder();
        // private static readonly object m_lock = new object(); // thread safe
        //
        // private static string Format(string s, params object[] values)
        // {
        //     if (string.IsNullOrEmpty(s)) return string.Empty;
        //     if (values.Length < 1) return s; // params is empty
        //
        //     int vi = 0, start = 0, now = 0, len = s.Length; // value index, current start position, current search position
        //
        //     lock (m_lock)
        //     {
        //         m_builder.Clear();
        //         while (now < len)
        //         {
        //             if (s[now++] != '%') continue;
        //             var c = s[now++];
        //             if (c != 's' && c != 'S') continue;
        //
        //             var v = values[vi++];
        //             m_builder.Append(s.Substring(start, now - start - 2)).Append(v == null ? string.Empty : v.ToString());
        //             start = now;
        //
        //             if (vi >= values.Length) break;
        //         }
        //
        //         if (start < len) m_builder.Append(s.Substring(start));
        //
        //         return m_builder.ToString();
        //     }
        // }

        // 多个%s情况下的不定参替换
        public string GetLocalizedStringWithFormats(string key, params string[] values)
        {
            var newStr = GetLocalizedString(key);

            if (newStr == string.Empty || newStr.Equals(key)) return newStr;

            newStr = string.Format(newStr, values);

            return newStr;
        }

        public string GetLocalizedStringWithFormat(string key, string content)
        {
            return GetLocalizedStringWithFormats(key, new string[] { content });
        }

        public string GetLocalizedString(string term)
        {
            if (string.IsNullOrEmpty(term)) return null;
            if (string.IsNullOrEmpty(term)) return string.Empty;

            return LocaleConfigManager.Instance.GetLocalString(term, current_locale);
        }


        public string GetLocalizedString(string term, string givenLocale)
        {
            string _key = term.Trim();

            if (String.IsNullOrEmpty(_key))
            {
                return String.Empty;
            }

            if (_key.StartsWith("&key", StringComparison.InvariantCulture))
            {
                _key = _key.Substring(5);
            }

            return LocaleConfigManager.Instance.GetLocalString(_key, givenLocale);
        }

        public bool SetCurrentLocale(string locale)
        {
            if (string.IsNullOrEmpty(locale))
            {
                return false;
            }

            if (current_locale == locale)
            {
                return false;
            }

            if (!supportedLocale.Contains(locale))
            {
                return false;
            }

            current_locale = locale;

            return true;
        }

        public string GetCurrentLocale()
        {
            return current_locale;
        }

        public TMP_FontAsset GetLocaleFont(SpecialFontEnum specialFont)
        {
            return GetFont(current_locale, specialFont);
        }

        /// <summary>
        /// 获取字体
        /// </summary>
        /// <param name="language"></param>
        /// <returns></returns>
        public TMP_FontAsset GetFont(string language, SpecialFontEnum specialFont)
        {
            string locale = FirstCharToUpper(language);
            string specialFontAssetsName = specialFont == SpecialFontEnum.Normal ? "" : $"_{specialFont.ToString()}";
            string fontAssetName = string.Format("LocaleFont_{0} SDF", locale);
            string cacheKey = fontAssetName + specialFontAssetsName;
            TMP_FontAsset fontAsset = null;
            if (!m_CacheFont.TryGetValue(cacheKey, out fontAsset))
            {
                string path = string.Format("Fonts/{0}{1}/{2}", locale, specialFontAssetsName, fontAssetName);
                //fontAsset = ResourcesManager.Instance.LoadResource<TMP_FontAsset>(path);
                fontAsset = Resources.Load<TMP_FontAsset>(path);
                if (fontAsset == null)
                {
                    path = string.Format("Fonts/{0}/{1}", locale, fontAssetName);
                    fontAsset = Resources.Load<TMP_FontAsset>(path);
                }

                m_CacheFont.Add(cacheKey, fontAsset);
            }

            return fontAsset;
        }

        /// <summary>
        /// 获取材质
        /// </summary>
        /// <param name="language"></param>
        /// <param name="suffix"></param>
        /// <returns></returns>
        /// todo:默认材质的加载路径，目前不对
        public Material GetMaterial(string language, string suffix, SpecialFontEnum specialFont)
        {
            string locale = FirstCharToUpper(language);
            string specialFontAssetsName = specialFont == SpecialFontEnum.Normal ? "" : $"_{specialFont.ToString()}";
            string matAssetName = string.Format("LocaleFont_{0} SDF {1}", locale, suffix);
            string cacheKey = matAssetName + specialFontAssetsName;
            Material mat = null;

            if (m_CacheMaterial.TryGetValue(cacheKey, out mat))
            {
                return mat;
            }
            else
            {
                string path = string.Format("Fonts/{0}{1}/{2}", locale, specialFontAssetsName, matAssetName);
                //mat = ResourcesManager.Instance.LoadResource<Material>(path);
                mat = Resources.Load<Material>(path);
                if (mat == null)
                {
                    path = string.Format("Fonts/{0}/{1}", locale, matAssetName);
                    mat = Resources.Load<Material>(path);
                }

                m_CacheMaterial.Add(cacheKey, mat);
                return mat;
            }
        }

        // todo:默认材质的加载路径，目前不对
        public Material GetLocaleMaterial(string suffix, SpecialFontEnum specialFont)
        {
            return GetMaterial(current_locale, suffix, specialFont);
            //string locale = CommonUtils.FirstCharToUpper(current_locale);
            //string key = string.Format("LocaleFont_{0} SDF {1}", locale, suffix);
            //Material mat = null;

            //if (m_CacheMaterial.TryGetValue(key, out mat))
            //{
            //    return mat;
            //}
            //else
            //{
            //    string path = string.Format("Fonts/{0}/{1}", locale, key);
            //    //mat = ResourcesManager.Instance.LoadResource<Material>(path);
            //    mat = Resources.Load<Material>(path);
            //    m_CacheMaterial.Add(key, mat);
            //    return mat;
            //}
        }

        #region 匹配操作系统的语言

        public string GetSystemLanguage()
        {
            string osLanguage = GetSystemLanguage(Application.systemLanguage);
            return GetLocal(osLanguage);
        }

        public string GetSystemLanguage(SystemLanguage language)
        {
            switch (language)
            {
                case SystemLanguage.Afrikaans:          return "af";
                case SystemLanguage.Arabic:             return "ar";
                case SystemLanguage.Basque:             return "eu";
                case SystemLanguage.Belarusian:         return "be";
                case SystemLanguage.Bulgarian:          return "bg";
                case SystemLanguage.Catalan:            return "ca";
                case SystemLanguage.Chinese:            return "zh";
                case SystemLanguage.ChineseSimplified:  return "zh";
                case SystemLanguage.ChineseTraditional: return "zht";
                case SystemLanguage.Czech:              return "cs";
                case SystemLanguage.Danish:             return "da";
                case SystemLanguage.Dutch:              return "nl";
                case SystemLanguage.English:            return "en";
                case SystemLanguage.Estonian:           return "et";
                case SystemLanguage.Faroese:            return "fo";
                case SystemLanguage.Finnish:            return "fi";
                case SystemLanguage.French:             return "fr";
                case SystemLanguage.German:             return "de";
                case SystemLanguage.Greek:              return "el";
                case SystemLanguage.Hebrew:             return "he";
                case SystemLanguage.Icelandic:          return "is";
                case SystemLanguage.Indonesian:         return "id";
                case SystemLanguage.Japanese:           return "jp";
                case SystemLanguage.Korean:             return "kr";
                case SystemLanguage.Latvian:            return "lv";
                case SystemLanguage.Lithuanian:         return "lt";
                case SystemLanguage.Norwegian:          return "no";
                case SystemLanguage.Polish:             return "pl";
                case SystemLanguage.Portuguese:         return "pt";
                case SystemLanguage.Romanian:           return "ro";
                case SystemLanguage.Russian:            return "ru";
                case SystemLanguage.SerboCroatian:      return "hr";
                case SystemLanguage.Slovak:             return "sk";
                case SystemLanguage.Slovenian:          return "sl";
                case SystemLanguage.Spanish:            return "es";
                case SystemLanguage.Swedish:            return "sv";
                case SystemLanguage.Thai:               return "th";
                case SystemLanguage.Turkish:            return "tr";
                case SystemLanguage.Ukrainian:          return "uk";
                case SystemLanguage.Vietnamese:         return "vi";
                case SystemLanguage.Hungarian:          return "hu";
                case SystemLanguage.Italian:            return "it";
                case SystemLanguage.Unknown:            return "en";
            }

            return "en";
        }

        // 过滤不支持的语言
        private string GetLocal(string language)
        {
            if (supportedLocale.Contains(language))
                return language;

            return Locale.ENGLISH;
        }

        //public void OnNotify(ProfileReplacedEvent message)
        //{
        //    this.MatchLanguage();
        //    //OnLocalization();
        //}

        //public void OnNotify(ProfileFetchedEvent message)
        //{
        //    this.MatchLanguage();
        //    //OnLocalization();
        //}

        #endregion

        public static string FirstCharToUpper(string str)
        {
            char[] a = str.ToCharArray();
            a[0] = char.ToUpper(a[0]);
            return new string(a);
        }
    }
}