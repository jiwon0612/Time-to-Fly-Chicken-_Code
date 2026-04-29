using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoxJump : MonoBehaviour
{
    private Rigidbody2D rigid;

    [SerializeField]
    private LayerMask whatIsPlayer;
    [SerializeField]
    private float jumpRadius;

    [SerializeField]
    private Animator animator;
    private readonly int jumpHash = Animator.StringToHash("Jump");

    [SerializeField]
    private float jumpForce;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, jumpRadius, whatIsPlayer);

        Jump(colliders.Length != 0);
    }

    private void Jump(bool animation)
    {
        animator.SetBool(jumpHash, animation);
        rigid.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, jumpRadius);
    }
}
