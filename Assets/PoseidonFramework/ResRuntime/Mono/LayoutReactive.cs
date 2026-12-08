using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LayoutReactive : MonoBehaviour
{
    private LayoutGroup _layout;

    private int _tickCount;

    private void Awake()
    {
        _layout = GetComponent<LayoutGroup>();
        if (_layout) _layout.enabled = false;
    }

    private void FixedUpdate()
    {
        _tickCount++;

        if (_tickCount == 2)
        {
            if (!_layout) return;
            _layout.enabled = true;
            LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
        }
    }
}