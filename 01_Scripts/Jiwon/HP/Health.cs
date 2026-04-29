using System;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public UnityEvent OnHitEvent;
    public UnityEvent OnDaedEvent;

    public int _maxHealth = 2;

    public int _currentHealth;

    public bool isCanHit;

    public UIHealth health;

    private void Awake()
    {
        health = FindAnyObjectByType<UIHealth>();
    }

    private void Start()
    {
        ResetHealth();
    }

    public void ResetHealth()
    {
        _maxHealth = 2;
        _currentHealth = _maxHealth;
        isCanHit = true;
        health.SetHp(_maxHealth);
        //health.UpdateUI(_currentHealth);
        //health.heartCount = 2;
    }

    public void TakeDamage(int amount)
    {
        if(isCanHit)
        {
            _currentHealth -= amount;
            health.SetHp(_currentHealth);
            OnHitEvent?.Invoke();
            if(_currentHealth < 1)
            {
                OnDaedEvent?.Invoke();
            }
        }
    }
}
