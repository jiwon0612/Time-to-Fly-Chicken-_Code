using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private PlayerInput playerInput;
    private Rigidbody2D rigid;

    [SerializeField]
    private float moveSpeed;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        playerInput =  GetComponent<PlayerInput>();
    }

    private void Update()
    {
        rigid.velocity = playerInput.moveDir * moveSpeed;
    }
}
