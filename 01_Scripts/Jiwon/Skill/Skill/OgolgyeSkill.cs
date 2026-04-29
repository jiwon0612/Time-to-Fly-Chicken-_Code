using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class OgolgyeSkill : Skill
{
    public UnityEvent OnDefenseEvent;

    [Header("SkillSettin")]
    [SerializeField] private ContactFilter2D filter;
    [SerializeField] private int defenseCount = 1;
    [SerializeField] private float defenseRadius = 1.5f;

    private readonly int isOutLineHash = Shader.PropertyToID("_IsOutLine");
    private Material mat;

    private bool _isUseSkill = false;

    private Collider2D[] _colliders;
    protected override void Start()
    {
        base.Start();
        _colliders = new Collider2D[defenseCount];
    }

    public override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        base.OnSceneLoaded(scene, mode);
        if (_player != null)
            mat = _player.GetChild(0).GetChild(0).Find("EggSprite").GetComponent<SpriteRenderer>().material;
    }

    public override void UseSkill()
    {
        base.UseSkill();
        _isUseSkill = true;
        mat.SetInt(isOutLineHash, 1);
    }

    private void FixedUpdate()
    {
        if (null != ObstacleManager.Instance)
        {
            if (ObstacleManager.Instance._isDead)
                return;
        }


        Defense();
    }

    private void Defense()
    {
        if (_isUseSkill)
        {
            int cnt = Physics2D.OverlapCircle(_player.position, defenseRadius, filter, _colliders);

            for (int i = 0; i < cnt; i++)
            {
                if (_colliders[i].TryGetComponent(out Obstacle obstacle))
                {
                    obstacle.DestroyObstacle();
                    mat.SetInt(isOutLineHash, 0);
                    _isUseSkill = false;
                    OnDefenseEvent?.Invoke();
                }
            }
        }
    }

}
