using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pool
{
    private Stack<IPoolable> _pool;
    private Transform _parentTrs;
    private IPoolable _poolable; //풀링하는 클래스
    private GameObject _prefab; //풀링에 집어넣을 프리팹

    public Pool(IPoolable poolable, Transform parent, int count)
    {
        _pool = new Stack<IPoolable>(count);
        _parentTrs = parent;
        _poolable = poolable;
        _prefab = poolable.ObjectPrefab;

        for (int i = 0; i < count; i++)
        {
            GameObject gameObj = GameObject.Instantiate(_prefab, _parentTrs);
            gameObj.SetActive(false);
            gameObj.name = _poolable.PoolName;
            IPoolable item = gameObj.GetComponent<IPoolable>();
            _pool.Push(item);
        }
    }

    public IPoolable Pop()
    {
        IPoolable item = null;

        if (_pool.Count == 0) // 저장된 풀이 읍다
        {
            GameObject gameObj = GameObject.Instantiate(_prefab, _parentTrs);
            gameObj.name = _poolable.PoolName;
            item = gameObj.GetComponent<IPoolable>();
        }
        else // 저장된 풀이 있다!
        {
            item = _pool.Pop();
            item.ObjectPrefab.SetActive(true);
        }
        return item;
    }

    public void Push(IPoolable item)
    {
        item.ObjectPrefab.SetActive(false);
        _pool.Push(item);
    }
}
