using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fox : Obstacle
{

    [SerializeField]
    private LayerMask whatIsPlayer;
    [SerializeField]
    private float jumpRadius;

    [SerializeField]
    private Animator animator;
    private readonly int jumpHash = Animator.StringToHash("Jump");

    [SerializeField]
    private float jumpForce;
    private bool isOneTime = false;

    private void Update()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, jumpRadius, whatIsPlayer);

        Jump(colliders.Length != 0);
    }

    private void Jump(bool animation)
    {
        if(animation && !isOneTime)
        {
            _isCanMove = false;
            animator.SetBool(jumpHash, animation);
            print("¹ßµ¿");
            _rigidComp.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            isOneTime = true;
        }
        if (!animation)
            isOneTime = false;
    }

    public override void Enter()
    {
        base.Enter();
        _direction = Vector2.left;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position,jumpRadius);
    }
}
