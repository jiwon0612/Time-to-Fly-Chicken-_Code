using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trash : Obstacle, IPoolable
{
    public override void Enter()
    {
        base.Enter();
        _direction = Vector2.left;
    }
}

