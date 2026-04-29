using UnityEngine;

[CreateAssetMenu(menuName = "SO/Pool/Item")]
public class PoolItemSO : ScriptableObject
{
    public string PoolName;
    public GameObject prefab;
    public int count;

    private void OnValidate()
    {
        if(prefab != null)
        {
            IPoolable item = prefab.GetComponent<IPoolable>();
            if(item == null)
            {
                Debug.LogWarning($"해당 오브젝트는 IPoolable을 상속받지 않았다 다시 하거라");
                prefab = null;
                return;
            }
            else
            {
                PoolName = item.PoolName;
            }
        }
    }
}
