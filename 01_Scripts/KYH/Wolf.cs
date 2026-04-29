using UnityEngine;
using UnityEngine.Events;

public class Wolf : Obstacle
{
    [SerializeField]
    private LayerMask whatIsPlayer;
    [SerializeField]
    private float attackRadius;

    [SerializeField]
    private Animator animator;
    private bool isOneTime;
    private readonly int attackHash = Animator.StringToHash("WolfNum");

    private void Update()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position,attackRadius,whatIsPlayer);

        Attack(colliders.Length != 0);
    }

    private void Attack(bool animation)
    {
        animator.SetBool(attackHash,animation);
    }

    public override void Enter()
    {
        base.Enter();
        _direction = Vector2.left;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}
