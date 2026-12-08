using System;
using DragonPlus.Localization;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Scripts.Install
{
    public class UILaunchTips : MonoBehaviour
    {
        private UILaunchTips _ui;

        public static void Open(string tips, string okKey, Action retry)
        {
            var canvas = GameObject.Find("CanvasWidth").GetComponent<Canvas>();
            var root = canvas.transform.Find("Root");

            var prefab = Resources.Load<GameObject>("UI/UICommon/Prefab/UIPopupCommonTips");
            var obj = Object.Instantiate(prefab, root);

            var ui = obj.AddComponent<UILaunchTips>();

            ui._tipsText.SetTerm(tips);
            ui._btnOkText1.SetTerm(okKey);
            ui._btnOkText2.SetTerm(okKey);

            ui.OnOkBtnClick = retry;
        }

        private LocalizeTextMeshProUGUI _tipsText;
        private Action                  OnOkBtnClick;

        private LocalizeTextMeshProUGUI _btnOkText1;
        private LocalizeTextMeshProUGUI _btnOkText2;

        private void Awake()
        {
            transform.Find("Root/CommonPopupItem/CommonGroup/ButtonClose").gameObject.SetActive(false);
            transform.Find("Root/MiddleGroup/ButtonGroup/ButtonNo").gameObject.SetActive(false);
            transform.Find("Root/MiddleGroup/ButtonGroup/ButtonYes").gameObject.SetActive(false);

            var btn = transform.Find("Root/MiddleGroup/ButtonGroup/ButtonContinue").GetComponent<Button>();
            btn.gameObject.SetActive(true);
            btn.onClick.AddListener(OnOKClick);

            _tipsText = transform.Find("Root/MiddleGroup/TextTip").GetComponent<LocalizeTextMeshProUGUI>();
            _btnOkText1 = transform.Find("Root/MiddleGroup/ButtonGroup/ButtonContinue/TextGroup/TextNameOutline").GetComponent<LocalizeTextMeshProUGUI>();
            _btnOkText2 = transform.Find("Root/MiddleGroup/ButtonGroup/ButtonContinue/TextGroup/TextName").GetComponent<LocalizeTextMeshProUGUI>();
        }

        private void OnOKClick()
        {
            OnOkBtnClick?.Invoke();

            Destroy(gameObject);
            _ui = null;
        }
    }
}