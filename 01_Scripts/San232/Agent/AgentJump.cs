using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class AgentJump : MonoBehaviour
{
    [SerializeField] private JumpGage jumpGage;
    [SerializeField] private Image[] sprite;
    [SerializeField] private float _basicJumpForce = 2f;
    [SerializeField] private float _maxJumpForce = 6f;
    [SerializeField] private float _chargeTime;
    [SerializeField] private Rigidbody2D _rigid;
    [SerializeField] private AgentGlid _glid;

    private bool isCharging = false;
    private float chargeStartTime;

    [Header("¶¥°¨Áö")]
    [SerializeField]
    private LayerMask layer;
    [SerializeField]
    private Vector2 groundSize;

    [field: SerializeField]
    public bool IsGround { get; set; }
    private void Update()
    {
        if (IsGround)
        {
            if (Input.GetButtonDown("Jump"))
            {
                StartCharging();
            }

            if (Input.GetButtonUp("Jump"))
            {
                Jump();
            }

            if (isCharging)
            {
                for (int i = 0; i < sprite.Length; i++)
                    sprite[i].DOFade(1, 0.1f);
                float elapsedChargeTime = Time.time - chargeStartTime;
                float chargePercentage = Mathf.Clamp(elapsedChargeTime / _chargeTime, 0, 1);
                jumpGage.SliderUI(chargePercentage * 100);
                //Debug.Log("Charge Percentage: " + (chargePercentage * 100) + "%");
            }
        }

        if (!IsGround)
        {
            if (Input.GetButtonDown("Jump"))
            {
                Debug.Log("ddd");
                _glid.SlowFall();
            }
            if (Input.GetButtonUp("Jump"))
            {
                _glid.ResetGravity();
            }
        }

        IsGround = Physics2D.OverlapBox(transform.position, groundSize, 0, layer);
    }


    private void StartCharging()
    {
        isCharging = true;
        chargeStartTime = Time.time;
    }

    private void Jump()
    {
        if (isCharging)
        {
            isCharging = false;
            float elapsedChargeTime = Time.time - chargeStartTime;
            float chargePercentage = Mathf.Clamp(elapsedChargeTime / _chargeTime, 0, 1);

            float jumpForce = chargePercentage * _maxJumpForce + _basicJumpForce;

            _rigid.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            for (int i = 0; i < sprite.Length; i++)
                sprite[i].DOFade(0, .1f);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, groundSize);
    }
}
