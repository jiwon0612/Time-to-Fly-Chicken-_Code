using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillBall : Obstacle
{
    private bool _alreadyCollicted;
    private Collider2D _colliderComp;
    private SpriteRenderer _spriteRendererComp;

    protected override void Initialize()
    {
        _rigidComp = GetComponent<Rigidbody2D>();
        _colliderComp = GetComponent<Collider2D>();
        _spriteRendererComp = transform.Find("Visual").GetComponent<SpriteRenderer>();
        ResetItem();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (_isCanMove)
            _rigidComp.velocity = _direction * _currentSpeed;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {

    }

    public override void Enter()
    {
        base.Enter();
        _direction = Vector2.left;
    }

    public void Collect(Transform collector, float magneticPower)
    {
        if (_alreadyCollicted || ObstacleManager.Instance._isDead) return;

        _isCanMove = false;
        _colliderComp.enabled = false;
        _alreadyCollicted = true;
        StartCoroutine(CollectCoroutine(collector, magneticPower));
    }

    private IEnumerator CollectCoroutine(Transform collector, float magneticPower)
    {
        float distnce = Vector2.Distance(transform.position, collector.position);
        float time = distnce / magneticPower;
        float currentTime = 0;

        Vector3 startPos = transform.position;

        while (currentTime <= time)
        {
            currentTime += Time.deltaTime;
            float t = currentTime / time;
            transform.position = Vector3.Lerp(startPos, collector.position, t * t * t);
            yield return null;
        }

        SkillManager.Instance.UseCurrentSkill();
        PoolManager.Instance.Push(this);
    }

    public override void ResetItem()
    {
        base.ResetItem();
        _alreadyCollicted = false;
        _colliderComp.enabled = true;
        _spriteRendererComp.sprite = SkillManager.Instance._currentSkill.skillBallSprite;
    }
}
