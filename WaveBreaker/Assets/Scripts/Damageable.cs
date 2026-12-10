using System;
using UnityEngine;
using UnityEngine.Serialization;

public class Damageable : MonoBehaviour , IMonsterDataInitializer
{
    [SerializeField] private int currentHealth = 100;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float invincibleTime = 0.7f;
    [SerializeField] private RewardDataSo rewardDataSo;

    public bool IsDead => currentHealth <= 0;
    public bool IsInvincible => _invincibleTimer > 0;
    
    private Animator _animator;
    private float _invincibleTimer = 0;
    
    private void Start()
    {
        currentHealth = maxHealth;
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

    public void Initialize(MonsterDataSo monsterDataSo)
    {
        maxHealth = monsterDataSo.Hp;
        currentHealth = monsterDataSo.Hp;
    }

    public void TakeDamage(int damage)
    {
        if(IsDead) return;
        // 무적 시간이면 데미지를 받지 않는다.
        if(_invincibleTimer > 0)
            return;
        
        //Mathf.Clamp(현재 갱신할 값, 최솟값, 최댓값) => 최소, 최대 사이의 값으로 보간 처리한다.
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        // 데미지를 받으면 무적 시간으로 초기화 한다.
        _invincibleTimer = invincibleTime;
        
        if (_animator != null)
        {
            _animator.SetTrigger(Constants.HitString);
        }
        
        if (currentHealth <= 0)
        {
            OnDeath();
        }
    }

    private void OnDeath()
    {
        if (rewardDataSo != null)
        {
            var rewardObject = SpawnManager.Instance.GetSpawnStrategy(SpawnManager.SpawnType.RewardItem)
                .SpawnObject();
            rewardObject.transform.position = transform.position;
        }
            
        if (gameObject.CompareTag("Enemy"))
        {
            SpawnManager.Instance.GetSpawnStrategy(SpawnManager.SpawnType.Monster)
                .Release(gameObject);
        }
        else
        {
            _animator.SetBool(Constants.DeathString,true);
        }
    }
}