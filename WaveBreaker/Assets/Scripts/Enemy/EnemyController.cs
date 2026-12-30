using System;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Transform target;
    [SerializeField] private Rigidbody2D rigidbody;

    private Animator _animator;
    private Damageable _damageable;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _damageable = GetComponent<Damageable>();
    }

    private void Start()
    {
        target = LevelManager.Instance.player;
    }

    private void FixedUpdate()
    {
        if (IsGameOver())
        {
            rigidbody.linearVelocity = Vector2.zero;
            return;
        }
        Vector3 direction = (target.position - transform.position).normalized;
        rigidbody.linearVelocity = direction * speed;
    }

    private void Update()
    {
        if (IsGameOver())
        {
            rigidbody.linearVelocity = Vector2.zero;
            return;
        }
        _animator.SetBool(Constants.IsMovingString, rigidbody.linearVelocity.sqrMagnitude > 0);
        FlipDirection();
    }

    private bool IsGameOver()
    {
        if (_damageable.IsDead)
            return true;
        if (LevelManager.Instance.player == null)
            return true;
        if(LevelManager.Instance.IsGameEnd())
            return true;
        return false;
    }

    private void FlipDirection()
    {
        if (rigidbody.linearVelocity.x < 0 && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (rigidbody.linearVelocity.x > 0 && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
}