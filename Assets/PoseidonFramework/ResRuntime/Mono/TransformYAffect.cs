using System;
using UnityEngine;


public class TransformYAffect : MonoBehaviour
{
    public RectTransform affect;
    public float         newY;

    private void OnEnable()
    {
        affect.anchoredPosition = new Vector2(affect.anchoredPosition.x, newY);
    }
}