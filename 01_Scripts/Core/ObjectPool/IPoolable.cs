using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public interface IPoolable
{
    public string PoolName { get; }

    public GameObject ObjectPrefab { get; }

    public void ResetItem();
}
