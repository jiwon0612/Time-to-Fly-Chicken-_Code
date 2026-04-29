using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoSingleton<PoolManager>
{
    public PoolListSO poolList;

    private Dictionary<string, Pool> pools;

    private void Awake()
    {
        pools = new Dictionary<string, Pool>();
        foreach (PoolItemSO item in poolList.list)
        {
            CreatePool(item);
        }
    }

    private void CreatePool(PoolItemSO item)
    {
        IPoolable poolable = item.prefab.GetComponent<IPoolable>();
        if (poolable == null)
        {
            Debug.LogWarning($"오브젝트 {item.prefab.name} IPoolable 못찾음!!");
            return;
        }

        Pool pool = new Pool(poolable, transform, item.count);
        pools.Add(poolable.PoolName, pool); //키값 추가


    }

    public IPoolable Pop(string poolName)
    {
        if (pools.ContainsKey(poolName))
        {
            IPoolable item = pools[poolName].Pop();
            item.ResetItem();
            return item;

        }
        Debug.LogError($"그런 이름 없어{poolName}");
        return null;

    }

    public void Push(IPoolable item)
    {
        if (pools.ContainsKey(item.PoolName))
        {
            pools[item.PoolName].Push(item);
            return;
        }
        Debug.LogError($"그런 이름 없어{item.PoolName}");
    }
}
