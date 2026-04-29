using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundChange : MonoBehaviour
{
    private ScoreManager scoreManager;
    private BackgroundManager backgroundManager;
    [SerializeField] private ParticleSystem _fireFly;

    [Header("Fade")]
    [SerializeField] private Image _fadeImage;
    [SerializeField] private float _fadeDuration = 0.1f;

    [field: SerializeField] public int BackgroundIndex { get; set; } = 0;

    public Action OnEnding;
    
    
    private void Awake()
    {
        scoreManager = GetComponent<ScoreManager>();
        backgroundManager = GetComponent<BackgroundManager>();
    }

    private void Update()
    {
        ScoreCalculate();
        if(scoreManager.Score >= BackgroundIndex * 500)
        {


            if(BackgroundIndex <= 5)
            {
                FadeOutIn();
                backgroundManager.ChangeBackground(BackgroundIndex);
                _fadeImage.gameObject.SetActive(false);
            }
            else
            {
                OnEnding?.Invoke();
                scoreManager.Score = 0;
                Obstacle obstacle = PoolManager.Instance.Pop("TFC") as Obstacle;
                obstacle.transform.position = gameObject.transform.position;
            }
        }

        if(BackgroundIndex == 1 || BackgroundIndex == 3)
        {
            _fireFly.gameObject.SetActive(true);
        }
        else
        {
            _fireFly.gameObject.SetActive(false);
        }
    }

    private void FadeOutIn()
    {
        Sequence fadeSequence = DOTween.Sequence();

        fadeSequence.Append(_fadeImage.DOFade(1, _fadeDuration));

        fadeSequence.AppendInterval(0.2f);

        fadeSequence.Append(_fadeImage.DOFade(0, _fadeDuration));
    }

    private void ScoreCalculate()
    {
        BackgroundIndex = Mathf.FloorToInt(scoreManager.Score / 500);
    }
}
