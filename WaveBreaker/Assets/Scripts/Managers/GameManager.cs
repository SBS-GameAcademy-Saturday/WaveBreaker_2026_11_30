using System;
using Unity.VisualScripting;
using UnityEngine;

// GameManager : 게임에 대한 전반적인 데이터를 관리하는 객체
// Stage 데이터, 몬스터 데이터, 게임 진행 상황... 
public class GameManager : Managers<GameManager>
{
    [SerializeField] private StageDataSo stageDataSo;
    public Transform player;
    
    private float _stageTimer;
    
    private void Start()
    {
        _stageTimer = stageDataSo.StageTimer;   
    }

    private void Update()
    {
        _stageTimer -= Time.deltaTime;
        if (_stageTimer <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        // Debug.Log("GameOver");
    }
}
