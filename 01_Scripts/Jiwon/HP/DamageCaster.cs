using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageCaster : MonoBehaviour
{
    public ContactFilter2D filter;
    public float damageRadius = 1;
    public int detectCount = 1;

    private Collider2D[] _collider;

    private void Awake()
    {
        _collider = new Collider2D[detectCount];
    }

    public bool CastDamage(int damage)
    {
        int cnt = Physics2D.OverlapCircle(transform.position, damageRadius, filter, _collider);

        for (int i = 0; i < cnt; i++)
        {
            if (_collider[i].TryGetComponent(out Health health))
            {
                health.TakeDamage(damage);
            }
        }

        return cnt > 0;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
        Gizmos.color = Color.white;
    }
#endif
}
