using System;
//using DragonPlus.Core;
using GameFoundation.Utils;
using DragonPlus.Localization;
//using Framework;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Scripts.Install
{
    public class UILoading : MonoBehaviour //, IEventHandler<DiskFullEvent>
    {
        
        private static UILoading _ui;

        private Slider _slider;

        private float _targetProgress;

        public static UILoading Open()
        {
            var canvas = GameObject.Find("CanvasWidth").GetComponent<Canvas>();
            var root = canvas.transform.Find("Root");

            var isPad = false;//iPadAdapter.IsLE_16_10();
#if UNITY_ANDROID
            var prefab = Resources.Load<GameObject>(isPad ? "UI/UILaunching/Prefab/UILaunching_Pad" : "UI/UILaunching/Prefab/UILaunching");
#else
            var prefab = Resources.Load<GameObject>(isPad ? "UI/UILaunching/Prefab/UILaunchingIOS_Pad" : "UI/UILaunching/Prefab/UILaunchingIOS");
#endif

            var obj = Object.Instantiate(prefab, root);
            var ui = obj.AddComponent<UILoading>();
            ui._slider.value = 0;

            return ui;
        }

        public void Close()
        {
            Destroy(gameObject);
        }

        private LocalizeTextMeshProUGUI _loadingText;

        private void Awake()
        {
            _loadingText = transform.Find("Root/BottomGroup/SliderLoading/TextLoad").GetComponent<LocalizeTextMeshProUGUI>();

            _slider = transform.Find("Root/BottomGroup/SliderLoading").GetComponent<Slider>();

            // EventManager.Instance.Subscribe(this);
        }

        private float _deltaTime;

        private void FixedUpdate()
        {
            _deltaTime += Time.deltaTime;

            var progress = Mathf.Lerp(_slider.value, _targetProgress, _deltaTime);

            _slider.value = progress;

            _loadingText.SetTerm("UI_loading_load", ((int)(_slider.value * 100)).ToString());
        }

        public void SetTargetProgress(float progress)
        {
            _targetProgress = progress;
        }

        private void OnSupportClick()
        {
            EventBus.DispatchInMainThread(new EventShowSupportUI());
        }

        // public void OnNotify(DiskFullEvent message)
        // {
        //     UIInstallTips.Open("Oops, your phone storage is full, please clean up and try again.", "UI_common_button_yes", null);
        // }

    }

    public struct EventShowSupportUI : IEvent
    {
    }
}