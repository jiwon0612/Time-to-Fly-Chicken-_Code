using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CcachiDanger : MonoBehaviour
{
    private SpriteRenderer _spriteR, _spriteL;

    private bool isStartCoroutine = false;

    private void Awake()
    {
        _spriteR = transform.Find("CcachiAttackR").GetChild(0).GetComponent<SpriteRenderer>();
        _spriteL = transform.Find("CcachiAttackL").GetChild(0).GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _spriteL.enabled = false;
        _spriteR.enabled = false;
        isStartCoroutine = false;
    }

    public void SetCcachiDangeL()
    {
        if (!isStartCoroutine)
            StartCoroutine(SpriteBlinkCoroutine(_spriteL));
    }

    public void SetCcachiDangeR()
    {
        if (!isStartCoroutine)
            StartCoroutine(SpriteBlinkCoroutine(_spriteR));
    }

    private IEnumerator SpriteBlinkCoroutine(SpriteRenderer renderer)
    {
        isStartCoroutine = true;
        for (int i = 0; i < 3; i++)
        {
            renderer.enabled = true;
            yield return new WaitForSeconds(0.15f);
            renderer.enabled = false;
            yield return new WaitForSeconds(0.15f);
        }
        isStartCoroutine = false;
    }
}
