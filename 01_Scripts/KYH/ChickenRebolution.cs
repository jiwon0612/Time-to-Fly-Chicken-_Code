using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChickenRebolution : MonoBehaviour
{
    private SpriteRenderer sprite;
    public Action OnInitialize;
    public Action OnEvolutionToPullet;
    public Action OnEvolutionToChicken;
    public Action OnEvolutionToChick;

    private CharacterDataSO charData;

    private readonly int isHash = Shader.PropertyToID("_IsOutLine");

    private ScoreManager scoreManager;

    [Header("진화단계")]
    [SerializeField] private int firstRebolution; //알 발
    [SerializeField] private int secondRebolution; // 병아리
    [SerializeField] private int thirdRebolution; // 영계
    [SerializeField] private int fourthRebolution; // 닭


    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        scoreManager = FindAnyObjectByType<ScoreManager>();
    }

    private void Start()
    {
        charData = SkillManager.Instance.currentCharData;
        sprite.sprite = charData.firstSprite;
        Material material = sprite.material;
        material.SetInt(isHash, 0);
    }

    private void Update()
    {
        if (scoreManager.Score >= fourthRebolution)
        {
            sprite.sprite = charData.fourthSprite;
            OnEvolutionToChicken?.Invoke();
        }
        else if (scoreManager.Score >= thirdRebolution)
        {
            sprite.sprite = charData.thirdSprite;
            OnEvolutionToPullet?.Invoke();
        }
        else if (scoreManager.Score >= secondRebolution)
        {
            sprite.sprite = charData.secondSprite;
            OnEvolutionToChick?.Invoke();
        }
        else if(scoreManager.Score >= firstRebolution)
        {
            sprite.sprite = charData.firstSprite;
            OnInitialize?.Invoke();
        }
    }
}
