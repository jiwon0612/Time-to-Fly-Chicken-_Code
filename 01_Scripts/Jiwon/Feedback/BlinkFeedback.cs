using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlinkFeedback : Feedback
{
    private SpriteRenderer _spriteRenderer;
    private Material _mat;
    private readonly int isBlinkHash = Shader.PropertyToID("_IsBlink");

    private void Awake()
    {
        _spriteRenderer = transform.parent.Find("Visual").GetComponent<SpriteRenderer>();
        _mat = _spriteRenderer.material;
    }

    public override void PlayFeedback()
    {
        _mat.SetInt(isBlinkHash, 1);
    }

    public override void StopFeedback()
    {
        
    }
}
