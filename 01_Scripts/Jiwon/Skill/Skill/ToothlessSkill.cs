using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ToothlessSkill : Skill
{
    public UnityEvent OnEndSkillEvent;
    public UnityEvent OnDefenseEvent;

    [Header("SkillSetting")]
    [SerializeField] private float duration = 1f;
    [SerializeField] private ContactFilter2D filter;
    [SerializeField] private int defenseCount = 1;
    [SerializeField] private float defenseRadius = 1.5f;

    private Collider2D[] _colliders;

    private Health _playerHp;
    private Tilted _playerTilted;
    private SpriteRenderer _playerSpriteRenderer;
    private Material _mat;

    private float _timer;
    private bool _isUseSkill;

    private readonly int isOutLineHash = Shader.PropertyToID("_IsOutLine");

    protected override void Start()
    {
        base.Start();
        _colliders = new Collider2D[defenseCount];
    }

    public override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        base.OnSceneLoaded(scene, mode);
        if (scene.name != "CutScene" && scene.name != "TitleScene")
        {
            _playerHp = _player.GetComponent<Health>();
            _playerTilted = _player.GetChild(0).GetChild(0).GetComponent<Tilted>();
            _playerSpriteRenderer = _player.GetChild(0).GetChild(0).GetChild(0).GetComponent<SpriteRenderer>();
            _mat = _playerSpriteRenderer.material;
        }
    }

    public override void UseSkill()
    {
        base.UseSkill();

        if (_isUseSkill)
            _timer = 0;

        else
            SetSkill();

    }

    private void SetSkill()
    {
        _playerHp.isCanHit = false;
        _playerTilted.isRotateStart = false;
        _playerTilted.SetCenter();
        _mat.SetInt(isOutLineHash, 1);
        _isUseSkill = true;
        _timer = 0;
    }

    private void Update()
    {
        if (null != ObstacleManager.Instance)
        {
            if (ObstacleManager.Instance._isDead)
                return;
        }

        if (_isUseSkill)
        {
            _timer += Time.deltaTime;
        }

        if (_timer >= duration)
            EndSkill();
    }

    private void FixedUpdate()
    {
        if (null != ObstacleManager.Instance)
        {
            if (ObstacleManager.Instance._isDead)
                return;
        }

        if (_isUseSkill)
        {
            int cnt = Physics2D.OverlapCircle(_player.position, defenseRadius, filter, _colliders);

            for (int i = 0; i < cnt; i++)
            {
                if (_colliders[i].TryGetComponent(out Obstacle obstacle))
                {
                    obstacle.DestroyObstacle();
                    OnDefenseEvent?.Invoke();
                }
            }

        }
    }

    private void EndSkill()
    {
        OnEndSkillEvent?.Invoke();
        _playerHp.isCanHit = true;
        _playerTilted.isRotateStart = true;
        _mat.SetInt(isOutLineHash, 0);
        _isUseSkill = false;
    }
}
