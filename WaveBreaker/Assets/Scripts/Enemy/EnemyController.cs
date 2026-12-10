using System;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Transform target;
    [SerializeField] private Rigidbody2D rigidbody;
    
    private Animator _animator;

    private void Awake()
    {
         rigidbody = GetComponent<Rigidbody2D>();
         _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        target = GameManager.Instance.player;
    }

    private void FixedUpdate()
    {
        if(GameManager.Instance.player == null)
            return;
        Vector3 direction = (target.position - transform.position).normalized;
        rigidbody.linearVelocity = direction * speed;
    }

    private void Update()
    {
        _animator.SetBool(Constants.IsMovingString, rigidbody.linearVelocity.sqrMagnitude > 0);
        FlipDirection();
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
