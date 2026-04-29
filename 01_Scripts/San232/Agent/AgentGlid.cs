using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerState
{
    egg, chick, pullet, chicken
}

public class AgentGlid : MonoBehaviour
{
    [SerializeField] private float _slowFallMultiplier = 0.3f; // 천천히 떨어지기 중력 배율
    [SerializeField] private Rigidbody2D _rigid; // 플레이어의 Rigidbody2D
    [SerializeField] private bool _isCanGlid = false;
    [SerializeField] private float _glidingSec = 1f;
    [SerializeField] private float _glidCoolSec = 3f;
    [SerializeField] private ChickenRebolution _chickenRebolution;

    private PlayerState _currentState;

    public PlayerState CurrentEvolution
    {
        get
        {
            return _currentState;
        }

        set
        {
            CurrentEvolution = value;
        }
    }
    public bool IsGliding { get; set; } = false;

    private void OnEnable()
    {
        _chickenRebolution.OnEvolutionToChick += EvoluteToChick;
        _chickenRebolution.OnInitialize += Initialize;
        _chickenRebolution.OnEvolutionToChicken += EvoluteToChicken;
        _chickenRebolution.OnEvolutionToPullet += EvoluteToPullet;
    }

    private void OnDisable()
    {
        _chickenRebolution.OnEvolutionToChick -= EvoluteToChick;
        _chickenRebolution.OnEvolutionToPullet -= EvoluteToPullet;
        _chickenRebolution.OnEvolutionToChicken -= EvoluteToChicken;
        _chickenRebolution.OnInitialize -= Initialize;
    }

    
    private void SetGradeGliding()
    {
        switch (_currentState)
        {
            case PlayerState.egg:
                _isCanGlid = false;
                break;
            case PlayerState.pullet:
                _isCanGlid = true;
                _slowFallMultiplier = 0.5f;
                _glidingSec = 1f;
                _glidCoolSec = 3f;
                break;
            case PlayerState.chicken:
                _isCanGlid = true;
                _slowFallMultiplier = -0.1f;
                _glidingSec = 3f;
                _glidCoolSec = 5f;
                break;
        }
    }


    public void SlowFall()
    {
        if (!_isCanGlid || IsGliding) return;

        IsGliding = true;
        _rigid.gravityScale = _slowFallMultiplier;
        StartCoroutine(GlidingRoutine());
    }

    private IEnumerator GlidingRoutine()
    {
        yield return new WaitForSeconds(_glidingSec);
        ResetGravity();
    }

    public void ResetGravity()
    {
        if (IsGliding)
        {
            _isCanGlid = false;
            Debug.Log("Reset");
            _rigid.gravityScale = 1f;
            StartCoroutine(GlidCoolRoutine());
            IsGliding = false;
        }
    }

    private IEnumerator GlidCoolRoutine()
    {
        yield return new WaitForSeconds(_glidCoolSec);
        _isCanGlid = true;
    }

    private void Initialize()
    {
        _currentState = PlayerState.egg;
    }

    private void EvoluteToChick()
    {
        _currentState = PlayerState.chick;
    }
    
    private void EvoluteToPullet()
    {
        _currentState = PlayerState.pullet;
        SetGradeGliding();
    }

    private void EvoluteToChicken()
    {
        _currentState = PlayerState.chicken;
        SetGradeGliding();
    }


}
