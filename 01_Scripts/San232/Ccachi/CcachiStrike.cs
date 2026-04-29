using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public enum CcachiStateType
{
    Air,
    Chase,
    Stop
}
public class CcachiStrike : Obstacle
{
    [Header("CcachiSetting")]
    [SerializeField] private float chaseSpeed;
    [SerializeField] private float airSpeed;
    [SerializeField] private float stopSpeed;
    [SerializeField] private Transform leftPos, rightPos;
    [SerializeField] private LayerMask whatIsGround;

    private CcachiStateType _currentState;

    private bool _isEnter = false;
    private bool _isGround = false;

    private CcachiAnim _anim;

    public UnityEvent OnCcachiShootEvent;
    public UnityEvent OnCcachiHitGroundEvent;

    protected override void Awake()
    {
        base.Awake();
        _anim = transform.Find("Visual").GetComponent<CcachiAnim>();
        leftPos = GameObject.Find("BirdAttackL").transform;
        rightPos = GameObject.Find("BirdAttackR").transform;

    }

    private void Update()
    {
        if (_currentState == CcachiStateType.Air)
            AirState();
        else if (_currentState == CcachiStateType.Chase)
            ChaseState();
        else if (_currentState == CcachiStateType.Stop)
            StopState();
    }

    private void AirState()
    {
        if (!_isEnter)
        {
            _currentState = CcachiStateType.Air;
            _currentSpeed = airSpeed;
            _timer = 0;
            _anim.SetAirAnim();


            _isEnter = true;
        }

        if (_timer < 1f)
        {
            _direction = Vector3.left;
            _anim.SpriteRendererComp.flipX = false;
        }

        else if (_timer < 2f)
        {
            _direction = Vector3.right;
            _anim.SpriteRendererComp.flipX = true;
        }
        else if (_timer < 3f)
        {
            _direction = Vector3.left;
            _anim.SpriteRendererComp.flipX = false;
        }



        else
        {
            OnCcachiShootEvent?.Invoke();
            _currentState = CcachiStateType.Chase;
            _isEnter = false;
        }
    }

    private void ChaseState()
    {
        Vector3 pos = new Vector3();
        if (!_isEnter)
        {
            Vector3 playerPos = Camera.main.WorldToViewportPoint(ObstacleManager.Instance.player.position);

            Vector3 playerDir = new Vector3();

            if (playerPos.x > 0.5f)
            {
                playerDir = rightPos.position;
                _anim.SpriteRendererComp.flipX = true;
                ObstacleManager.Instance._danger.SetDangeR();
            }
            else
            {
                playerDir = leftPos.position;
                _anim.SpriteRendererComp.flipX = false;
                ObstacleManager.Instance._danger.SetDangeL();
            }

            Vector3 dir = playerDir - transform.position;
            pos = dir.normalized;

            float angle = (Mathf.Atan2(pos.y, pos.x) * Mathf.Rad2Deg) + 90;

            transform.eulerAngles = new Vector3(0, 0, angle);
            _currentSpeed = chaseSpeed;
            _anim.SetChaseAnim();
            _direction = pos;

            _isEnter = true;
        }



        if (_isGround)
        {
            OnCcachiHitGroundEvent?.Invoke();
            _currentState = CcachiStateType.Stop;
            pos = Vector3.zero;

            _isEnter = false;

        }
    }

    private void StopState()
    {
        if (!_isEnter)
        {
            _currentSpeed = stopSpeed;
            _direction = Vector3.left;
            _timer = 0;

            _isEnter = true;
        }

        if (_timer >= 6)
            PoolManager.Instance.Push(this);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.CompareTag("Ground"))
        {
            _isGround = true;
        }
    }

    protected override void FixedUpdate()
    {
        _rigidComp.velocity = _direction * _currentSpeed;

        _timer += Time.fixedDeltaTime;
    }

    public override void ResetItem()
    {   
        base.ResetItem();
        _currentState = CcachiStateType.Air;
        _isEnter = false;
        transform.eulerAngles = Vector3.zero;
        _currentSpeed = airSpeed;
        _isGround = false;
    }
}
