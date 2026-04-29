using UnityEngine;
using System;

public class DeadLine : MonoBehaviour
{
    private GameObject legs;
    public event Action Dead;
    private GameOverUI overUI;

    private void Awake()
    {
        legs = GameObject.Find("Leg");
        overUI = FindAnyObjectByType<GameOverUI>();
    }

    private void OnEnable()
    {
        Dead += overUI.SetGameOverUI;
        Dead += () => ObstacleManager.Instance.SetDaed();
        Dead += () => Debug.Log("Á×À½½ÇÇà");
    }

    private void OnDisable()
    {
        Dead -= overUI.SetGameOverUI;
        
    }

    public void Rotate(bool dead)
    {
        if(dead)
        {
            Dead?.Invoke();
            legs.SetActive(false);
        }
    }
}
