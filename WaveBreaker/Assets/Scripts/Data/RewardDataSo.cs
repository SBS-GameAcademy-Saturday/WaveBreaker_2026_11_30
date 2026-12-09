using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "RewardData", menuName = "Data/RewardData")]
public class RewardDataSo : ScriptableObject
{
    public List<RewardData> RewardDatas;

    public RewardData GetRewardData()
    {
        if (RewardDatas.Count == 0)
        {
            throw new Exception("RewardDatas.Count is 0");
        }
        // 현재 Reward Data이 총 가중치 계산
        float totalWeight = 0;
        foreach (var rewardData in RewardDatas)
        {
            totalWeight += rewardData.weight;
        }
        
        // 0 ~ 총합 사이의 랜덤한 값을 뽑는다.
        float randomWeight = Random.Range(0, totalWeight);
        // ex) randomWeight = 0.96
        
        float currentWeight = 0;
        foreach (var rewardData in RewardDatas)
        {
            // 현재 weight값에 각 보상 데이터 가중치를 더한다.
            currentWeight += rewardData.weight;
            if (randomWeight <= currentWeight)
            {
                return rewardData;
            }
        }

        return RewardDatas[RewardDatas.Count - 1];
    }
}

[Serializable]
public struct RewardData
{
    public int Id;
    public GameObject prefab;
    public float weight;
}