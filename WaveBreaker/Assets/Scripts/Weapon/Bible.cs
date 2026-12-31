using System;
using UnityEngine;

public class Bible : MonoBehaviour
{
    [SerializeField] private int damage = 10;

    public void SetDamage(int damage)
    {
        this.damage = damage;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        var damageable = other.GetComponent<Damageable>();
        if (damageable != null && other.CompareTag("Enemy"))
        {
            damageable.TakeDamage(damage);
        }
    }
}
