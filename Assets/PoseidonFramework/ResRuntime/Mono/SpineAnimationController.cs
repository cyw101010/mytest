using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class SpineAnimationController : MonoBehaviour
{
    // 使用SkeletonGraphic组件
    public  SkeletonGraphic skeletonGraphic;
    public  string[]        animationNames;            // 需要播放的动画名称数组
    private int             currentAnimationIndex = 0; // 当前播放的动画索引

    void Start()
    {
        if (skeletonGraphic == null || animationNames.Length == 0)
        {
            Debug.LogError("SkeletonGraphic component or animation names array not set");
            return;
        }

        // 开始播放动画序列
        PlayNextAnimation();
    }

    private void PlayNextAnimation()
    {
        if (currentAnimationIndex < animationNames.Length)
        {
            string animationName = animationNames[currentAnimationIndex];
            bool isLoop = currentAnimationIndex == animationNames.Length - 1;

            skeletonGraphic.AnimationState.SetAnimation(0, animationName, isLoop).Complete += OnAnimationComplete;
        }
    }

    private void OnAnimationComplete(Spine.TrackEntry trackEntry)
    {
        // 如果当前不是最后一个动画，继续播放下一个动画
        if (currentAnimationIndex < animationNames.Length - 1)
        {
            currentAnimationIndex++;
            PlayNextAnimation();
        }
    }
}