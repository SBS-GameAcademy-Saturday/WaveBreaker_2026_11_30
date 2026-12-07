using System;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class SpawnManager : Managers<SpawnManager>
{
    // 몬스터 Prefab
    [SerializeField] private MonsterDataSo monsterDataSo;
    
    // Player 오브젝트
    [SerializeField] private GameObject player;

    // 플레이어를 중심으로 몬스터를 스폰할 최소 Radius
    [SerializeField] private float spawnMinRadius;

    // 플레이어를 중심으로 몬스터를 스폰할 최대 Radius
    [SerializeField] private float spawnMaxRadius;

    // 스폰 주기
    [SerializeField] private float spawnTimer = 1;

    // 스폰한 몬스터 Object Pool
    private ObjectPool<GameObject> _monsterPool;

    // 스폰한 경과 시간
    private float _spawnElapsedTime = 0;

    protected override void Init()
    {
        base.Init();
        _monsterPool = new ObjectPool<GameObject>(OnCreateMonster, 
            OnGetMonster, 
            OnReleaseMonster);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spawnElapsedTime = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
            return;

        _spawnElapsedTime += Time.deltaTime;
        if (_spawnElapsedTime < spawnTimer)
        {
            return;
        }

        // 생성 경과 시간이 생성 시간보다 커지면 0으로 초기화
        _spawnElapsedTime = 0;
        
        var monster = _monsterPool.Get();
        monster.transform.position = GetSpawnPositionOnPlayer();
    }

    private GameObject OnCreateMonster()
    {
        if(monsterDataSo == null || monsterDataSo.Prefab == null)
            return null;
        // Prefab을 동적으로 하이러라키에 생성해주는 코드
        var enemy = Instantiate(monsterDataSo.Prefab);
        return enemy;
    }

    private void OnGetMonster(GameObject monster)
    {
        monster.SetActive(true);

        var monsterDataInitializers = monster.GetComponents<IMonsterDataInitializer>();
        foreach (var initializer in monsterDataInitializers)
        {
            initializer.Initialize(monsterDataSo);
        }
    }

    private void OnReleaseMonster(GameObject monster)
    {
        monster.SetActive(false);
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

    public void ReleaseMonster(GameObject monster)
    {
        _monsterPool.Release(monster);
    }

// Scene 뷰에 반경 원을 그려주는 유니티 함수
    private void OnDrawGizmos()
    {
        if(player == null)
            return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player.transform.position, spawnMinRadius);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(player.transform.position, spawnMaxRadius);
    }
}
