using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [HideInInspector]
    public Vector2 moveDir;


    void Update()
    {
        float x;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            x = 1f;
        }
        else if(!Input.GetKey(KeyCode.LeftArrow))
        {
            x = 0f;
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            x = -1f;
        }
        else
        {
            x = 0f;
        }

        moveDir = new Vector2(x, 0);
        moveDir = moveDir.normalized;
    }
}
