using UnityEngine;

public class Attacker : MonoBehaviour , IMonsterDataInitializer
{
    [SerializeField] private int attack;
    
    public void Initialize(MonsterDataSo monsterDataSo)
    {
        attack = monsterDataSo.ATK;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var damageable = other.GetComponent<Damageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(attack);
        }
    }
}