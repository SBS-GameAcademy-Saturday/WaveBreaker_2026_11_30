using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BibleController : MonoBehaviour
{
    // 성경 프리팹
    [SerializeField] private GameObject weaponPrefab;
    // 중심으로부터 얼만큼 떨어질건지에 대한 반지름 값
    [SerializeField] private float radius = 2.5f;
    // 공전 속도
    [SerializeField] private float rotateSpeed = 180f;
    
    private List<Transform> _bibles = new List<Transform>();
    // 공전 기준 Angle
    private float _currentAngle;

    public void SetLevel(WeaponLevelData weaponLevelData)
    {
        if (_bibles.Count < weaponLevelData.Count)
        {
            for (int i = _bibles.Count; i < weaponLevelData.Count; i++)
            {
                AddBible();
            }
        }

        foreach (var bible in _bibles)
        {
            if (bible.TryGetComponent<Bible>(out var weapon))
            {
                weapon.SetDamage(weaponLevelData.Damage);
            }
        }
    }
    
    private void AddBible()
    {
        GameObject newBible = Instantiate(weaponPrefab);
        newBible.transform.position = transform.position;
        _bibles.Add(newBible.transform);
    }
    
    // Update is called once per frame
    void Update()
    {
        // 시계 방향은 -=, 반시계 방향은 +=
        _currentAngle -= rotateSpeed * Time.deltaTime;
        if (_currentAngle <= -360f)
            _currentAngle += 360f;
        
        // 바이블 오브젝트를 나눌 각도
        // 바이블이 2개 => angleStep = 360 / 2 = 180
        // 바이블이 3개 => angleStep = 360 / 3 = 120
        // 바이블이 4개 => angleStep = 360 / 4 = 90
        float angleStep = 360f / _bibles.Count;

        // 성경들을 공전
        for (int i = 0; i < _bibles.Count; i++)
        {
            float angleDeg = _currentAngle + (i * angleStep);
            // 각도 *  Mathf.Deg2Rad => 라디안 값
            float angleRad = angleDeg * Mathf.Deg2Rad;
            
            // Mathf.Cos(Radian)은 cosθ 값을 반환하고 cosθ = x / r 이기 때문에 r을 곱하면 x 값이 나온다.
            // Mathf.Sin(Radian)은 sinθ 값을 반환하고 sinθ = y / r 이기 때문에 r을 곱하면 y 값이 나온다.
            Vector2 offset = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)) * radius;
            _bibles[i].position = new Vector3(transform.position.x + offset.x, transform.position.y + offset.y, transform.position.z);
        }
    }


    
    // 공전 궤도
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
