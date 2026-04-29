using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChickenAnim : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private AgentGlid _glid;
    [SerializeField] private ScoreManager _score;
    
    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void LateUpdate()
    {
        if(_glid.CurrentEvolution == PlayerState.pullet)
        {
            //_animator.runtimeAnimatorController = SkillManager.Instance.currentCharData.controller;

            //_animator.SetBool("IsGlid", _glid.IsGliding);
            //_animator.SetBool("IsRunning", _score.IsRunning);
            //_animator.SetBool("IsPullet", _glid.CurrentEvolution == PlayerState.pullet);
        }
    }
}
