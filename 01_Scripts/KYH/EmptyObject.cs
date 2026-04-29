using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmptyObject : MonoBehaviour , IPoolable
{
    public string PoolName => "SibalMerge";

    public GameObject ObjectPrefab => gameObject;

    public void ResetItem()
    {
    }
}
