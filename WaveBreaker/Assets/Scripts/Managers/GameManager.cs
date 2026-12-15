using System;
using Unity.VisualScripting;
using UnityEngine;

// GameManager : 게임에 대한 전반적인 데이터를 관리하는 객체
// Stage 데이터, 몬스터 데이터, 게임 진행 상황... 

public enum GameState
{
    Playing,
    End
}

public class GameManager : Managers<GameManager>
{
    [SerializeField] private StageDataSo stageDataSo;

    public Transform player;
    
    public GameState GameState { get; private set; } = GameState.Playing;
    
    private float _stageTimer;
    
    private void Start()
    {
        _stageTimer = stageDataSo.StageTimer;
        GameState = GameState.Playing;
        StartCoroutine(GUIManager.Instance.
            GameStartCountDownPopup.CountDown(3));
    }

    private void Update()
    {
        if(IsGameEnd())
            return;
        _stageTimer -= Time.deltaTime;
        
        if (_stageTimer <= 0)
        {
            _stageTimer = 0;
            GameOver();
        }
        GUIManager.Instance.GameHud.SetTimer(_stageTimer);
    }

    private void GameOver()
    {
        GameState = GameState.End;
        // Debug.Log("GameOver");
    }

    public bool IsGameEnd()
    {
        return GameState == GameState.End;
    }
}
