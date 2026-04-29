using System;
using UnityEngine;

public abstract class Obstacle : MonoBehaviour, IPoolable
{
    [Header("Setting")]
    [SerializeField] private string poolName;
    [SerializeField] private float moveSpeed;
    public float lifeTime;
    [SerializeField] private int damage;
    public StartPositionType startPosition;

    protected DamageCaster _damageCaster;
    protected Rigidbody2D _rigidComp;

    protected bool _isDead = false;
    protected float _timer = 0;
    protected bool _isCanMove = true;

    protected Vector2 _direction;
    protected float _currentSpeed;

    public string PoolName => poolName;

    public GameObject ObjectPrefab => gameObject;

    protected virtual void Awake()
    {
        Initialize();
    }
    protected virtual void Initialize()
    {
        _damageCaster = transform.Find("DamageCaster").GetComponent<DamageCaster>();
        _rigidComp = GetComponent<Rigidbody2D>();
        ResetItem();
    }

    protected virtual void OnEnable()
    {
        Enter();
    }

    public virtual void Enter()
    {

    }

    protected virtual void FixedUpdate()
    {
        if (ObstacleManager.Instance._isDead)
        {
            _rigidComp.velocity = Vector2.zero;
            return;
        }

        if (_isCanMove)
            _rigidComp.velocity = _direction * _currentSpeed;

        _timer += Time.fixedDeltaTime;

        if (_timer >= lifeTime)
        {
            DestroyObstacle();
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isDead) return;

        if (_damageCaster.CastDamage(damage))
        {
            DestroyObstacle();
        }
    }

    public virtual void DestroyObstacle()
    {
        _isDead = true;

        PoolManager.Instance.Push(this);
    }

    public virtual void ObstacleUpdate()
    {

    }

    public virtual void ResetItem()
    {
        _isDead = false;
        _timer = 0;
        _currentSpeed = moveSpeed;
        _isCanMove = true;
    }
}
