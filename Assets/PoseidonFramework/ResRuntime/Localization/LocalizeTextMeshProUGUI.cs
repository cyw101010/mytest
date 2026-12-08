using System;
using UnityEngine;
using TMPro;
using System.Collections;
using Framework.Utils;

namespace DragonPlus.Localization
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class LocalizeTextMeshProUGUI : AbstractLocalize
    {
        [SerializeField] private string m_Matrial;

        private string m_CurrentFontMaterialName = string.Empty;
        private TextMeshProUGUI m_TmpText;
        // public TextMeshProUGUI TmpText
        // {
        //     get => m_TmpText;
        //     set => m_TmpText = value;
        // }

        [SerializeField] private SpecialFontEnum m_SpecialFont;

        private string[] m_parameter;

        private void Awake()
        {
            InitComp();

            EventBus.Register<EventLanguageChange>(OnEventLanageChange);
        }

        private void OnDestroy()
        {
            EventBus.UnRegister<EventLanguageChange>(OnEventLanageChange);
        }

        private void InitComp()
        {
            m_TmpText = transform.GetComponent<TextMeshProUGUI>();
            m_Matrial = GetMaterialSuffix2(m_TmpText.materialForRendering.name);
        }


        private void OnEventLanageChange(EventLanguageChange e)
        {
            Localize();
        }

        protected override void Localize()
        {
            if (Application.isPlaying)
                SetText();
        }

        public void SetMaxSize(float font)
        {
            m_TmpText.fontSizeMax = font;
        }

        // public TextMeshProUGUI GetTmpText()
        // {
        //     return m_TmpText;
        // }

        public void SetNoTransilationText(string text)
        {
            Term = "";
            m_parameter = null;
            SetFont();

            if (text == m_TmpText.text) return;

            m_TmpText.SetText(text);
        }

        private void SetText()
        {
            if (string.IsNullOrEmpty(Term))
            {
                SetFont();
                return;
            }

            string translation;
            if (m_parameter == null || m_parameter.Length <= 0)
                translation = LocalizationManager.Instance.GetLocalizedString(Term);
            else
                translation = LocalizationManager.Instance.GetLocalizedStringWithFormats(Term, m_parameter);
            if (!String.IsNullOrEmpty(translation))
            {
                SetText(translation);
            }
            else
            {
                SetText(Term);
                Debug.Log(transform.name + " ### LocalizeTextMeshProUGUI Term error: " + Term + " ###");
            }
        }

        public void SetTerm(string term, params string[] parameter)
        {
            Term = term;
            m_parameter = parameter;
            Localize();
        }

        private void SetText(string str)
        {
            if (str == null)
                return;

            if (m_TmpText == null)
                m_TmpText = transform.GetComponent<TextMeshProUGUI>();

            if (m_TmpText != null)
            {
                if (str != m_TmpText.text) m_TmpText.SetText(str);
                SetFont();
                CurrLocalize = LocalizationManager.Instance.GetCurrentLocale();
            }
            else
                Debug.Log("### LocalizeTextMeshProUGUI Component error: " + str + " ###");
        }

        public string GetText()
        {
            if (m_TmpText == null)
                InitComp();
            if (m_TmpText != null)
                return m_TmpText.text;
            else
            {
                Debug.Log("### LocalizeTextMeshProUGUI Component error: " + gameObject.name + " ###");
                return string.Empty;
            }
        }

        public void SetColor(Color color)
        {
            if (m_TmpText == null)
                InitComp();
            if (m_TmpText != null)
                m_TmpText.color = color;
            else
                Debug.Log("### LocalizeTextMeshProUGUI Component error: " + gameObject.name + " ###");
        }

        public Color GetColor()
        {
            if (m_TmpText == null)
                InitComp();
            if (m_TmpText != null)
                return m_TmpText.color;

            return Color.white;
        }

        public void HideAlpha()
        {
            var c = GetColor();
            c.a = 0;
            SetColor(c);
        }

        public void ShowAlpha()
        {
            var c = GetColor();
            c.a = 1;
            SetColor(c);
        }

        public void SetEffectColor(Color color)
        {
            //GetComponent<TextMeshProUGUI>().e = color;
        }

        public void DoFade(float endvalue, float duration, Action cb = null)
        {
            StartCoroutine(dofade(endvalue, duration, cb));
        }

        private IEnumerator dofade(float endvalue, float time, Action cb)
        {
            int count = (int)(30 * time); // 1秒变化30次
            float timeDelta = time / count;
            float valueDelta = (float)(endvalue - m_TmpText.color.a) / count;
            var c = GetColor();
            float startvalue = endvalue > 0 ? 0 : 1f;
            for (int i = 0; i <= count; i++)
            {
                if (i == count)
                {
                    c.a = endvalue;
                    SetColor(c);
                }
                else
                {
                    c.a = startvalue + i * valueDelta;
                    SetColor(c);
                }

                //yield return new WaitForSeconds(timeDelta);
                yield return new WaitForEndOfFrame();
            }

            cb?.Invoke();
        }

        /// <summary>
        /// 设置字体
        /// </summary>
        /// <param name="language"></param>
        public void SetFont(string language)
        {
            SetFont(LocalizationManager.Instance.GetFont(language, m_SpecialFont));
            if (!string.IsNullOrEmpty(m_Matrial) && !m_Matrial.Equals("Material"))
            {
                SetMaterial(LocalizationManager.Instance.GetMaterial(language, m_Matrial, m_SpecialFont));
            }
        }

        /// <summary>
        /// 设置字体
        /// </summary>
        /// <param name="font"></param>
        private void SetFont(TMP_FontAsset font)
        {
            if (font == null) return;
            if (m_TmpText == null) m_TmpText = transform.GetComponent<TextMeshProUGUI>();
            if (m_TmpText.font == font) return;

            m_TmpText.font = font;
        }

        /// <summary>
        /// 设置材质
        /// </summary>
        /// <param name="material"></param>
        private void SetMaterial(Material material)
        {
            if (material != null)
            {
                if (m_CurrentFontMaterialName.Equals(material.name))
                {
                    return;
                }

                m_TmpText.fontMaterial = material;
                m_CurrentFontMaterialName = material.name;
            }
            else
            {
                Debug.Log(transform.name + "  ######  " + m_Matrial);
            }
        }

        private void SetFont()
        {
            if (!String.IsNullOrEmpty(m_Matrial))
            {
                LocalizeFont();
            }

            LocalizeMaterial();
        }

        private void LocalizeFont()
        {
            SetFont(LocalizationManager.Instance.GetLocaleFont(m_SpecialFont));
        }

        private void LocalizeMaterial()
        {
            if (!string.IsNullOrEmpty(m_Matrial) && !m_Matrial.Equals("Material"))
            {
                SetMaterial(LocalizationManager.Instance.GetLocaleMaterial(m_Matrial, m_SpecialFont));
            }
        }

#if UNITY_EDITOR
        private void LateUpdate()
        {
            if (!Application.isPlaying)
                m_Matrial = GetMaterialSuffix2(m_TmpText.materialForRendering.name);
        }

        private void OnValidate()
        {
            if (!Application.isPlaying && !gameObject.activeSelf && m_TmpText)
                m_Matrial = GetMaterialSuffix2(m_TmpText.materialForRendering.name);
        }

        [ContextMenu("RefreshMaterialName", false)]
        public void RefreshMaterialName()
        {
            if (!Application.isPlaying)
                m_Matrial = GetMaterialSuffix2(m_TmpText.materialForRendering.name);
        }

#endif
        private static string GetMaterialSuffix2(string materialName)
        {
            // LocaleFont_En SDF combo Shadow 2
            string mName = materialName;
            if (mName.EndsWith("(Instance)"))
            {
                mName = mName.Substring(0, mName.LastIndexOf("(Instance)"));
            }

            if (mName.LastIndexOf("SDF") > -1)
            {
                mName = mName.Substring(mName.LastIndexOf("SDF") + 3);
            }

            if (mName.EndsWith(")"))
            {
                mName = mName.Substring(0, mName.LastIndexOf(")"));
            }

            mName = mName.Trim();

            return mName;
        }
        // 新增一个字体材质设置函数
        public void SetMaterialStringValue(string m)
        {
            m_Matrial = m;
        }
        public string GetMaterialString()
        {
            return m_Matrial;
        }
    }
}