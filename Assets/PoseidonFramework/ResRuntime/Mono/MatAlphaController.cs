using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class MatAlphaController : MonoBehaviour
{
    [Range(0, 1)] public float Alpha;

    private MeshRenderer _meshRenderer;

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        if (_meshRenderer != null) return;

        _meshRenderer = GetComponent<MeshRenderer>();
    }

    private void SetColor()
    {
        Init();

        var color = _meshRenderer.materials[0].GetColor("_BaseColor");
        color.a = Alpha;
        _meshRenderer.materials[0].SetColor("_BaseColor", color);
    }

    private void OnValidate()
    {
        if (Application.isPlaying) return;

        SetColor();
    }

    private void OnDidApplyAnimationProperties()
    {
        SetColor();
    }
}