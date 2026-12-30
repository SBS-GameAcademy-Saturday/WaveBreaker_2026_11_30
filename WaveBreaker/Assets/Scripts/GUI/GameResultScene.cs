using System;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameResultScene : MonoBehaviour
{
    // Title
    [SerializeField] private GameObject victoryContainer;
    [SerializeField] private GameObject defeatContainer;
    
    // Reward
    [SerializeField] private GameObject rewardContainer;
    [SerializeField] private List<RewardItem> rewardItems;
    
    // Buttons
    [SerializeField] private Button restartButton;
    [SerializeField] private Button lobbyButton;

    public void GameVictory()
    {
        victoryContainer.SetActive(true);
        defeatContainer.SetActive(false);
        rewardContainer.SetActive(true);
    }

    public void ClearRewardItems()
    {
        foreach (var item in rewardItems)
        {
            item.gameObject.SetActive(false);
        }
    }
    
    public void SetRewardItem(Sprite icon, int amount)
    {
        foreach (var rewardItem in rewardItems)
        {
            if (rewardItem.gameObject.activeInHierarchy)
            {
                continue;
            }
            rewardItem.SetItemData(icon, amount);
            rewardItem.gameObject.SetActive(true);
            return;
        }
    }
    
    public void GameDefeate()
    {
        victoryContainer.SetActive(false);
        defeatContainer.SetActive(true);
        rewardContainer.SetActive(false);
    }
    
    private void OnRestartButton()
    {
        SceneLoader.Instance.LoadScene(SceneName.MainGame);
    }
    
    private void OnLobbyButton()
    {
        SceneLoader.Instance.LoadScene(SceneName.Lobby);
    }
    
    private void OnEnable()
    {
        restartButton.onClick.AddListener(OnRestartButton);
        lobbyButton.onClick.AddListener(OnLobbyButton);
    }
}
