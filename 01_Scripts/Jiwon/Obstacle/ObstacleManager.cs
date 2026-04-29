using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StartPositionType
{
    Top,
    Middle
}
public class ObstacleManager : MonoSingleton<ObstacleManager>
{
    [Header("Setting")]
    [SerializeField] private List<ObstacleListDataSO> osbtacleDatas;
    [SerializeField] private float minTime, maxTime;

    private Dictionary<StartPositionType, Transform> _posDictionary = new Dictionary<StartPositionType, Transform>();

    private float _timer = 0;
    private float _randomTime = 0;

    public Transform player;
    public Danger _danger;

    private BackgroundChange _background;

    private bool isCanSummon;
    public bool _isDead;

    private void Awake()
    {
        //player = GameObject.Find("Player").transform;
        _posDictionary.Add(StartPositionType.Top, transform.Find("TopPosition"));
        _posDictionary.Add(StartPositionType.Middle, transform.Find("MiddlePosition"));
        _danger = FindAnyObjectByType<Danger>();
        _background = FindAnyObjectByType<BackgroundChange>();
    }

    private void Start()
    {
        _timer = 0;
        isCanSummon = true;
        _isDead = false;
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= _randomTime)
        {
            RandomObstacle();
        }
    }

    public void SetDaed()
    {
        _isDead = true;
    }

    private void RandomObstacle()
    {
        if (isCanSummon && !_isDead)
        {
            isCanSummon = false;
            int randomIndex = Random.Range(0, osbtacleDatas[_background.BackgroundIndex].obstacleList.Count);

            Obstacle obstacle = PoolManager.Instance.Pop(osbtacleDatas[_background.BackgroundIndex].obstacleList[randomIndex].PoolName) as Obstacle;
            obstacle.transform.position = _posDictionary[obstacle.startPosition].position;

            StartCoroutine(SummonCoroutine(obstacle.lifeTime - 4));
        }
        
    }

    private IEnumerator SummonCoroutine(float time)
    {
        yield return new WaitForSeconds(time);
        isCanSummon = true;

        _randomTime = Random.Range(minTime, maxTime);
        _timer = 0;
    }
}
