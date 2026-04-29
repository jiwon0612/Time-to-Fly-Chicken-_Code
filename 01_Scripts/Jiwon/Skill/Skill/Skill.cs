using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public abstract class Skill : MonoBehaviour
{
    public Sprite skillBallSprite;
    protected Transform _player;

    [Header("Event")]
    public UnityEvent OnUseEvent;

    protected virtual void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public virtual void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "TitleScene" && scene.name != "CutScene")
        {
            _player = ObstacleManager.Instance.player;
        }
    }

    public virtual void UseSkill()
    {
        OnUseEvent?.Invoke();
    }
}
