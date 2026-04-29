using System;
using UnityEngine.SceneManagement;

public class PhoenixSkill : Skill
{
    private Health health;

    protected override void Start()
    {
        base.Start();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        base.OnSceneLoaded(scene, mode);
        if (scene.name != "TitleScene")
        {
            health = FindAnyObjectByType<Health>();
        }
    }

    public override void UseSkill()
    {
        base.UseSkill();
        if (health._currentHealth == 2)
        {
            health.health.SetHp(3);
            health._maxHealth = 3;
            health._currentHealth = 3;
            OnUseEvent?.Invoke();
        }
        else if (health._currentHealth < 2)
        {
            health._currentHealth += 1;
            health.health.SetHp(health._currentHealth);
            OnUseEvent?.Invoke();
        }
    }
}
