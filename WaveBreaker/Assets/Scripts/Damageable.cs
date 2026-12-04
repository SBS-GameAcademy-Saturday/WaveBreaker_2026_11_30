using System;
using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private int _currentHealth = 100;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private float _invincibleTime = 0.7f;

    public bool IsDead => _currentHealth <= 0;
    public bool IsInvincible => _invincibleTimer > 0;
    
    private Animator _animator;
    private float _invincibleTimer = 0;
    
    private void Start()
    {
        _currentHealth = _maxHealth;
        _animator = GetComponent<Animator>();
        _invincibleTimer = 0;
    }

    private void Update()
    {
        if (_invincibleTimer > 0)
        {
            _invincibleTimer -= Time.deltaTime;
        }
    }

    private void OnEnable()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if(IsDead) return;
        // 무적 시간이면 데미지를 받지 않는다.
        if(_invincibleTimer > 0)
            return;
        
        //Mathf.Clamp(현재 갱신할 값, 최솟값, 최댓값) => 최소, 최대 사이의 값으로 보간 처리한다.
        _currentHealth = Mathf.Clamp(_currentHealth - damage, 0, _maxHealth);
        // 데미지를 받으면 무적 시간으로 초기화 한다.
        _invincibleTimer = _invincibleTime;
        
        if (_animator != null)
        {
            _animator.SetTrigger("Hit");
        }
        
        if (_currentHealth <= 0)
        {
            if (gameObject.CompareTag("Enemy"))
            {
                SpawnManager.Instance.ReleaseMonster(gameObject);
            }
            else
            {
                _animator.SetBool("Death",true);
            }
        }
    }
}