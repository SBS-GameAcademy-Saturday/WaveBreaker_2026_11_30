using UnityEngine;
using UnityEngine.Pool;

public class MonsterSpawnerStrategy : ISpawnStrategy
{
    private ObjectPool<GameObject> _objectPool;

    private MonsterDataSo _monsterDataSo;
    
    public MonsterSpawnerStrategy(MonsterDataSo monsterDataSo)
    {
        _monsterDataSo = monsterDataSo;
        _objectPool = new ObjectPool<GameObject>(OnCreate, 
            OnGet, 
            OnRelease);
    }
    
    private GameObject OnCreate()
    {
        if(_monsterDataSo == null || _monsterDataSo.Prefab == null)
            return null;
        // Prefab을 동적으로 하이러라키에 생성해주는 코드
        var enemy = Object.Instantiate(_monsterDataSo.Prefab);
        return enemy;
    }

    private void OnGet(GameObject monster)
    {
        monster.SetActive(true);

        var monsterDataInitializers = monster.GetComponents<IMonsterDataInitializer>();
        foreach (var initializer in monsterDataInitializers)
        {
            initializer.Initialize(_monsterDataSo);
        }
    }

    private void OnRelease(GameObject monster)
    {
        monster.SetActive(false);
    }

    public GameObject SpawnObject()
    {
        return _objectPool.Get();
    }

    public void Release(GameObject monster)
    {
        _objectPool.Release(monster);
    }
}