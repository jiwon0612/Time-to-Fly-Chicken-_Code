using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CcachiAnim : MonoBehaviour
{
    public Animator AnimatorComp { get; private set; }
    public SpriteRenderer SpriteRendererComp { get; private set; }
    private Material _mat;

    private readonly int IsAirHash = Animator.StringToHash("IsAir");
    private readonly int IsChaseHash = Animator.StringToHash("IsChase"); 
    private readonly int isBlinkHash = Shader.PropertyToID("_IsBlink");

    private void Awake()
    {
        AnimatorComp = GetComponent<Animator>();
        SpriteRendererComp = GetComponent<SpriteRenderer>();
        _mat = SpriteRendererComp.material;
    }

    private void OnEnable()
    {
        _mat.SetInt(isBlinkHash, 0);
    }

    public void SetAirAnim()
    {
        AnimatorComp.SetBool(IsChaseHash, false);
        AnimatorComp.SetBool(IsAirHash, true);
    }

    public void SetChaseAnim()
    {
        AnimatorComp.SetBool(IsChaseHash, true);
        AnimatorComp.SetBool(IsAirHash, false);
    }
}
