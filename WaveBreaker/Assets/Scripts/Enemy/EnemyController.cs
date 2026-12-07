using System;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Transform target;
    [SerializeField] private Rigidbody2D rigidbody;

    private void Awake()
    {
         rigidbody = GetComponent<Rigidbody2D>();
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
}
