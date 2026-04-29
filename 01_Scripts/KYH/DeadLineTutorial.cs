using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class DeadLineTutorial : MonoBehaviour
{
    private GameObject legs;
    public event Action Dead;

    private void Awake()
    {
        legs = GameObject.Find("Leg");
    }
    public void Rotate(bool dead)
    {
        if (dead)
        {
            Dead?.Invoke();
        }
    }
}
