using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.Playables;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [SerializeField]
    private PlayableDirector playableDirector;


    public UnityEvent OnGameStart;
    [field: SerializeField] public float Score { get; set; } = 0;
    [SerializeField] private float _visualScore = 0;

    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private float _scoreMultiplier = 9.4f;
    [SerializeField] private DeadLine _deadLine;
    [field: SerializeField] public bool IsRunning { get; set; } = true;


    private void Awake()
    {
        _deadLine = GameObject.Find("Player").GetComponentInChildren<DeadLine>();
    }
    private void Start()
    {
        StartGame();
    }

    private void OnEnable()
    {
        _deadLine.Dead += EndGame;

    }

    private void OnDisable()
    {
        _deadLine.Dead -= EndGame;
    }

    private void Update()
    {
        if (TFC.isEnding)
        {
            playableDirector.Play();
        }

        if (Input.GetKeyDown(KeyCode.Tab))
            TFC.isEnding = true;

        if(IsRunning)
        {
            Score += Time.deltaTime * _scoreMultiplier;
            _visualScore += Time.deltaTime * _scoreMultiplier;
            int displayedScore = Mathf.FloorToInt(_visualScore);

            _scoreText.text = displayedScore.ToString();
        }
    }

    private void EndGame()
    {
        IsRunning = false;
    }

    public void StartGame()
    {
        _visualScore = 0.0f;
        IsRunning = true;
        OnGameStart?.Invoke();
    }

}
