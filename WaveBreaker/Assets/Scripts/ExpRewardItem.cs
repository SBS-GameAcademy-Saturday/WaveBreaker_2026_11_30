using System;
using Unity.VisualScripting;
using UnityEngine;

public class ExpRewardItem : MonoBehaviour
{
    [SerializeField] private ExpDataSo expDataSo;
    
    public Action<int> OnExpReward;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        var playerExp = other.GetComponent<PlayerExp>();
        if (playerExp != null)
        {
            playerExp.AddExp(expDataSo.RewardExp);
            SpawnManager.Instance.GetSpawnStrategy(SpawnManager.SpawnType.RewardItem)
                .Release(gameObject);
        }

        OnExpReward = (a) =>
        {
            Init(3.15f);
        };
    }

    private void Init(float a)
    {
        
    }
}
