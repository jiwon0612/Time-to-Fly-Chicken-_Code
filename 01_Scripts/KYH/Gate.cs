using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate : Obstacle
{
    public override void Enter()
    {
        base.Enter();
        _direction = Vector2.left;
    }
}

