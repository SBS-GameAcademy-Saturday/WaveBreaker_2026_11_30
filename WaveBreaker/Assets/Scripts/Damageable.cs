using System;
using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private int _currentHealth = 100;
    
    [SerializeField] private int _maxHealth = 100;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            Destroy(this.gameObject);
        }
    }
}