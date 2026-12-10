using System.Collections.Generic;
using UnityEngine;

public class Attacker : MonoBehaviour , IMonsterDataInitializer
{
    [SerializeField] private int attack;
    [SerializeField] private List<string> tagFilters = new List<string>();
    
    public void Initialize(MonsterDataSo monsterDataSo)
    {
        attack = monsterDataSo.ATK;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var damageable = other.GetComponent<Damageable>();
        if (damageable != null && tagFilters.Contains(other.tag))
        {
            damageable.TakeDamage(attack);
        }
    }
}