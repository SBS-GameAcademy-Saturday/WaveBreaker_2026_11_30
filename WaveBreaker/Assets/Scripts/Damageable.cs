using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class Damageable : MonoBehaviour , IMonsterDataInitializer
{
    [SerializeField] private int currentHealth = 100;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float invincibleTime = 0.7f;
    [SerializeField] private RewardDataSo rewardDataSo;
    [SerializeField] private float deathAnimationTime = 0.5f;
    [SerializeField] private float fadeEffectTickTime = 0.1f;
    
    public bool IsDead => currentHealth <= 0;
    public bool IsInvincible => _invincibleTimer > 0;
    
    private SpriteRenderer _renderer;
    private Animator _animator;
    private float _invincibleTimer = 0;
    
    private void Start()
    {
        currentHealth = maxHealth;
        _invincibleTimer = 0;
        
        if (gameObject.CompareTag("Player"))
        {
            var hud = GUIManager.Instance.Get<HUD>();
            hud.SetPlayerHealth(currentHealth, maxHealth);
        }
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
        _renderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        
        maxHealth = monsterDataSo.Hp;
        currentHealth = monsterDataSo.Hp;
        _renderer.color = new Color(1f, 1f, 1f, 1f);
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

        if (gameObject.CompareTag("Player"))
        {
            var hud = GUIManager.Instance.Get<HUD>();
            hud.SetPlayerHealth(currentHealth, maxHealth);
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
            var rewardData = rewardDataSo.GetRewardData();
            var rewardObject = PoolingManager.Instance.Get(rewardData.prefab);
            rewardObject.transform.position = transform.position;
        }
            
        if (gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(OnDeathRoutine());
        }
        else
        {
            _animator.SetBool(Constants.DeathString,true);
            LevelManager.Instance.GameOver();
        }
    }

    
    private IEnumerator OnDeathRoutine()
    {
        // Death Animation 재생
        _animator.SetBool(Constants.DeathString,true);
        // 일정 초 동안 해당 코드의 작업을 멈춘다.
        yield return new WaitForSeconds(deathAnimationTime);
        
        // Fade 효과
        var c = _renderer.color;
        for (float alpha = 1f; alpha >= 0; alpha -= 0.1f)
        {
            c.a = alpha;
            _renderer.color = c;
            yield return new WaitForSeconds(fadeEffectTickTime);
        }

        yield return null;
        // PoolingManager에 자기 자신을 반환
        PoolingManager.Instance.Release(gameObject);
    }


}