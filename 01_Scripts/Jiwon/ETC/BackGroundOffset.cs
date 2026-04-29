using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackGroundOffset : MonoBehaviour
{
    [SerializeField] private float _parallaxOffset;

    private SpriteRenderer _spriteRenderer;
    private Material _backgroundMat;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _backgroundMat = _spriteRenderer.material;

    }

    private void Update()
    {
        _backgroundMat.mainTextureOffset += new Vector2(_parallaxOffset, 0) * Time.deltaTime;
    }

}
