using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Danger : MonoBehaviour
{
    private SpriteRenderer _spriteR, _spriteL;

    private bool isStartCoroutine = false;

    private void Awake()
    {
        _spriteR = transform.Find("BirdAttackR").GetChild(0).GetComponent<SpriteRenderer>();
        _spriteL = transform.Find("BirdAttackL").GetChild(0).GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _spriteL.enabled = false;
        _spriteR.enabled = false;
        isStartCoroutine = false;
    }

    public void SetDangeL()
    {
        if (!isStartCoroutine)
            StartCoroutine(SpriteBlinkCoroutine(_spriteL));
    }

    public void SetDangeR()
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
