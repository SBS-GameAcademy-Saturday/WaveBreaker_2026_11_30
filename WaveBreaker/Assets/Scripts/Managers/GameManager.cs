using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

// GameManager : 게임에 대한 전반적인 데이터를 관리하는 객체
// Stage 데이터, 몬스터 데이터, 게임 진행 상황... 

public enum GameState
{
    Start,
    Playing,
    End
}

public class GameManager : Managers<GameManager>
{
    [SerializeField] private StageDataSo stageDataSo;

    public Transform player;
    
    public GameState GameState { get; private set; } = GameState.Start;

    public float StageTimer { get; private set; } = 0;
    public float StageElapsedTime { get; private set; } = 0;

    private HUD _gameHud;
    
    private void Start()
    {
        StageTimer = stageDataSo.StageTimer;
        GameState = GameState.Start;
        _gameHud = GUIManager.Instance.Show<HUD>();
        StartCoroutine(GameStartCountDownPopup());
        
    }
    
    private void Update()
    {
        if(IsGameEnd())
            return;
        StageTimer -= Time.deltaTime;
        
        if (StageTimer <= 0)
        {
            StageTimer = 0;
            GameOver();
        }
        StageElapsedTime = stageDataSo.StageTimer - StageTimer;
        
        _gameHud.SetTimer(StageTimer);
    }

    private IEnumerator GameStartCountDownPopup()
    {
        yield return StartCoroutine(GUIManager.Instance.
            Show<GameStartCountDownPopup>().
            CountDown(stageDataSo.StartCountDown));
        GameState = GameState.Playing;
    }

    private void GameOver()
    {
        GameState = GameState.End;
        // Debug.Log("GameOver");
    }

    public bool IsGameEnd()
    {
        return GameState != GameState.Playing;
    }
}
