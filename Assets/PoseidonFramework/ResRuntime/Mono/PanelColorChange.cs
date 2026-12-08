using System;
using System.Collections.Generic;
using UnityEngine;


[ExecuteInEditMode]
public class PanelColorChange : MonoBehaviour
{
    private List<SpriteRenderer> _colorRenders = new();

    public Color color;

    private void Awake()
    {
        var colorRenders = gameObject.GetComponentsInChildren<SpriteRenderer>();
        foreach (var spriteRenderer in colorRenders)
        {
            if (spriteRenderer.gameObject.name == "Body")
            {
                _colorRenders.Add(spriteRenderer);
            }
        }

        var block = new MaterialPropertyBlock();
        _colorRenders[0].GetPropertyBlock(block);
        color = block.GetColor("_MainColor");
    }

    private void Update()
    {
        foreach (var spriteRenderer in _colorRenders)
        {
            var block = new MaterialPropertyBlock();
            spriteRenderer.GetPropertyBlock(block);
            block.SetColor("_MainColor", color);

            spriteRenderer.SetPropertyBlock(block);
        }
    }
}