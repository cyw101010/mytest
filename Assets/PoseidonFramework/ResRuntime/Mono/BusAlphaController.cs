using System;
using UnityEngine;


public class BusAlphaController : MonoBehaviour
{
    [Range(0f, 1f)] public float alpha = 1;

    private MeshRenderer[] _renderers;

    public static readonly int AlphaFading = Shader.PropertyToID("_AlphaFading");
    public static readonly int DirtAlpha   = Shader.PropertyToID("_DirtAlpha");

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        _renderers = GetComponentsInChildren<MeshRenderer>();
    }

    private void SetColor()
    {
        Init();

        if (_renderers == null) return;

        foreach (var meshRenderer in _renderers)
        {
            if (!meshRenderer || meshRenderer.materials == null) continue;

            foreach (var material in meshRenderer.materials)
            {
                material.SetFloat(AlphaFading, alpha);
                material.SetFloat(DirtAlpha, 0);

#if UNITY_EDITOR
                material.hideFlags = HideFlags.DontSave;
#endif
            }
        }
    }

    private void OnValidate()
    {
        SetColor();
    }

    private void OnDidApplyAnimationProperties()
    {
        SetColor();
    }
}