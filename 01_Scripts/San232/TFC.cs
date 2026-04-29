using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TFC : Obstacle
{
    public static bool isEnding = false;

    public override void Enter()
    {
        base.Enter();
        _direction = Vector2.left;
    }



    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        isEnding = true;
    }
}
