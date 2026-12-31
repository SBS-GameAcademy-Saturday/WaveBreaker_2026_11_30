using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class SpawnManager : Managers<SpawnManager>
{
    // Reward Data
    [SerializeField] private RewardDataSo rewardDataSo;

    // Player 오브젝트
    [SerializeField] private GameObject player;

    // 플레이어를 중심으로 몬스터를 스폰할 최소 Radius
    [SerializeField] private float spawnMinRadius;

    // 플레이어를 중심으로 몬스터를 스폰할 최대 Radius
    [SerializeField] private float spawnMaxRadius;
    
    private ObjectPool<GameObject> _rewardItemPool;
    
    private List<MonsterSpawner> _monsterSpawners;

    private void Start()
    {
#if UNITY_EDITOR
        if (GameManager.Instance.CurrentStageData == null)
        {
            SetCurrentStageData(StageTableSo.GetDefaultStageData());
            return;
        }
#endif
        SetCurrentStageData(GameManager.Instance.CurrentStageData);
    }

    void SetCurrentStageData(StageData stageData)
    {
        _monsterSpawners = new List<MonsterSpawner>();
        foreach (var stageLevelData in stageData.StageLevelDatas)
        {
            foreach (var monsterDataSo in stageLevelData.MonsterDataSos)
            {
                _monsterSpawners.Add(new MonsterSpawner(stageLevelData, monsterDataSo));
            }
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        if (player == null || 
            LevelManager.Instance.IsGameEnd())
            return;

        foreach (var monsterSpawnerStrategy in _monsterSpawners)
        {
            monsterSpawnerStrategy.Update(LevelManager.Instance.StageElapsedTime,
                GetSpawnPositionOnPlayer());
        }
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