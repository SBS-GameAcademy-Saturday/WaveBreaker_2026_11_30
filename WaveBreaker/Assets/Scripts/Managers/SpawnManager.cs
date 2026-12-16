using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class SpawnManager : Managers<SpawnManager>
{
    public enum SpawnType
    {
        Monster,
        RewardItem
    }

    // 몬스터 Prefab
    [SerializeField] private StageDataSo stageDataSo;

    // Reward Data
    [SerializeField] private RewardDataSo rewardDataSo;

    // Player 오브젝트
    [SerializeField] private GameObject player;

    // 플레이어를 중심으로 몬스터를 스폰할 최소 Radius
    [SerializeField] private float spawnMinRadius;

    // 플레이어를 중심으로 몬스터를 스폰할 최대 Radius
    [SerializeField] private float spawnMaxRadius;

    // 스폰 주기
    [SerializeField] private float spawnTimer = 1;

    private ObjectPool<GameObject> _rewardItemPool;

    private Dictionary<SpawnType, ISpawnStrategy> _spawnStrategies;

    private List<MonsterSpawnerStrategy> _monsterSpawners;

    // 스폰한 경과 시간
    private float _spawnElapsedTime = 0;

    protected override void Init()
    {
        base.Init();
        _spawnStrategies = new Dictionary<SpawnType, ISpawnStrategy>
        {
            { SpawnType.RewardItem, new RewardItemSpawnStrategy(rewardDataSo) }
        };
        
        _monsterSpawners = new List<MonsterSpawnerStrategy>();
        foreach (var stageLevelData in stageDataSo.StageLevelDatas)
        {
            foreach (var monsterDataSo in stageLevelData.MonsterDataSos)
            {
                _monsterSpawners.Add(new MonsterSpawnerStrategy(monsterDataSo));
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spawnElapsedTime = 0;
    }
    
    // Update is called once per frame
    void Update()
    {
        if (player == null || 
            GameManager.Instance.IsGameEnd())
            return;

        foreach (var monsterSpawnerStrategy in _monsterSpawners)
        {
            monsterSpawnerStrategy.Update();
        }
        
        // _spawnElapsedTime += Time.deltaTime;
        // if (_spawnElapsedTime < spawnTimer)
        // {
        //     return;
        // }
        //
        // // 생성 경과 시간이 생성 시간보다 커지면 0으로 초기화
        // _spawnElapsedTime = 0;
        //
        // var monster = _spawnStrategies[SpawnType.Monster].SpawnObject();
        // monster.transform.position = GetSpawnPositionOnPlayer();
    }

    public ISpawnStrategy GetSpawnStrategy(SpawnType spawnType)
    {
        return _spawnStrategies[spawnType];
    }
    
    private Vector2 GetSpawnPositionOnPlayer()
    {
        // 플레이어를 중심으로 원을 그려서 그 주변에 랜덤으로 몬스터를 생성
        Vector2 randomPosition = Random.insideUnitCircle.normalized * Random.Range(spawnMinRadius, spawnMaxRadius);

        // 플레이어의 위치를 더해서 플레이어 중심으로 해당 Position을 구한다.
        randomPosition.x += player.transform.position.x;
        randomPosition.y += player.transform.position.y;

        return randomPosition;
    }
    

// Scene 뷰에 반경 원을 그려주는 유니티 함수
    private void OnDrawGizmos()
    {
        if (player == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player.transform.position, spawnMinRadius);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(player.transform.position, spawnMaxRadius);
    }
}