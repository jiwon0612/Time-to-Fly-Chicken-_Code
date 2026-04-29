using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/Obstacle/List")]
public class ObstacleListDataSO : ScriptableObject
{
    public List<PoolItemSO> obstacleList;
}
