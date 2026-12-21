using System;
using System.Collections;
using System.Collections.Generic;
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
    private struct RewardItem
    {
        public Sprite Icon;
        public int Amount;
    }
    
    [SerializeField] private StageDataSo stageDataSo;
    [SerializeField] private ItemDataSo itemDataSo;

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
            Victory();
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

    public void Victory()
    {
        GameState = GameState.End;
        
        // 보상 아이템을 정보
        List<RewardItem> rewardItems = new List<RewardItem>();
        foreach (var rewardData in stageDataSo.StageRewardDatas)
        {
            var itemData = itemDataSo.GetItemData(rewardData.RewardItemId);
            if (itemData != null)
            {
                rewardItems.Add(new RewardItem
                {
                    Icon = itemData.Icon,
                    Amount = rewardData.RewardItemCount
                });
            }
        }
        
        var ui = GUIManager.Instance.Show<GameResultScene>();
        ui.GameVictory();
        ui.ClearRewardItems();

        foreach (var rewardItem in rewardItems)
        {
            ui.SetRewardItem(rewardItem.Icon, rewardItem.Amount);
        }
    }
    
    public void GameOver()
    {
        GameState = GameState.End;
        var ui = GUIManager.Instance.Show<GameResultScene>();
        ui.GameDefeate();
    }

    public bool IsGameEnd()
    {
        return GameState != GameState.Playing;
    }
}
