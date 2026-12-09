using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class RewardItemSpawnStrategy : ISpawnStrategy
{
    private RewardDataSo _rewardDataSo;
    
    // 프리팹 별로 Object Pool 관리
    private Dictionary<int, ObjectPool<GameObject>> _objectPools = new Dictionary<int, ObjectPool<GameObject>>();
    
    private Dictionary<GameObject, int> _instanceToId = new Dictionary<GameObject, int>();
    
    public RewardItemSpawnStrategy(RewardDataSo rewardDataSo)
    {
        _rewardDataSo = rewardDataSo;
        
        foreach (var rewardData in _rewardDataSo.RewardDatas)
        {
            if (rewardData.prefab == null || _objectPools.ContainsKey(rewardData.Id))
            {
                continue;
            }
            _objectPools[rewardData.Id] = new ObjectPool<GameObject>(
                () => OnCreate(rewardData),
                OnGet,
                OnRelease);
        }
    }
    
    private GameObject OnCreate(RewardData rewardData)
    {
        var rewardObject = Object.Instantiate(rewardData.prefab);
        _instanceToId.Add(rewardObject, rewardData.Id);
        return rewardObject;
    }

    private void OnGet(GameObject rewardItem)
    {
        rewardItem.SetActive(true);
    }

    private void OnRelease(GameObject rewardItem)
    {
        rewardItem.SetActive(false);
    }

    public GameObject SpawnObject()
    {
        var rewardData = _rewardDataSo.GetRewardData();
        if (_objectPools.ContainsKey(rewardData.Id))
        {
            return _objectPools[rewardData.Id].Get();
        }
        return null;
    }

    public void Release(GameObject rewardItem)
    {
        if (_instanceToId.ContainsKey(rewardItem))
        {
            var id = _instanceToId[rewardItem];
            _objectPools[id].Release(rewardItem);
            return;
        }
        rewardItem.SetActive(false);
    }
}