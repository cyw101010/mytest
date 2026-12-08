using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class RectTransformExtend : MonoBehaviour
{
    public RectTransform FollowTarget;
    public bool          FollowPosX;
    public bool          FollowPosY;
    public bool          FollowWidth;
    public bool          FollowHeight;
    public bool          FollowScale;

    private RectTransform _rectTransform;

    private Vector2 _followTargetAnchoredPosition;

    private Vector2 _followTargetSizeDelta;

    private Vector3 _followTargetScale;

    void Awake()
    {
        _rectTransform = transform.GetComponent<RectTransform>();
        _followTargetAnchoredPosition = Vector2.zero;
        _followTargetSizeDelta = Vector2.zero;
        _followTargetScale = Vector3.zero;
    }

    private void Update()
    {
        OnFollowCheck();
    }

    private void OnFollowCheck()
    {
        if (_rectTransform == null || FollowTarget == null)
            return;

        if (!FollowPosX && !FollowPosY && !FollowWidth && !FollowHeight && !FollowScale)
            return;

        _followTargetAnchoredPosition.x = FollowPosX ? FollowTarget.anchoredPosition.x : _rectTransform.anchoredPosition.x;
        _followTargetAnchoredPosition.y = FollowPosY ? FollowTarget.anchoredPosition.y : _rectTransform.anchoredPosition.y;
        _followTargetSizeDelta.x = FollowWidth ? FollowTarget.sizeDelta.x : _rectTransform.sizeDelta.x;
        _followTargetSizeDelta.y = FollowHeight ? FollowTarget.sizeDelta.y : _rectTransform.sizeDelta.y;
        _followTargetScale = FollowScale ? FollowTarget.localScale : _rectTransform.localScale;

        if (_followTargetAnchoredPosition != _rectTransform.anchoredPosition)
        {
            _rectTransform.anchoredPosition = _followTargetAnchoredPosition;
        }

        if (_followTargetSizeDelta != _rectTransform.sizeDelta)
        {
            _rectTransform.sizeDelta = _followTargetSizeDelta;
        }

        if (_followTargetScale != _rectTransform.localScale)
        {
            _rectTransform.localScale = _followTargetScale;
        }
    }
}