using System;
using UnityEngine;

public class PlayerExp : MonoBehaviour
{
    [SerializeField] private PlayerEXPProgressDataSo playerEXPProgressDataSO;

    private int _exp;

    public int Exp => _exp;

    private int _level = 1;

    public int Level => _level;

    private bool IsMaxLevel()
    {
        foreach (var data in playerEXPProgressDataSO.PlayerExpProgressDatas)
        {
            if (data.Level == _level)
            {
                return data.NeedExp < 0;
            }
        }
        return false;
    }

    public void AddExp(int exp)
    {
        if(IsMaxLevel())
            return;
        
        _exp += exp;
        var data = playerEXPProgressDataSO.GetPlayerEXPProgressData(Level);
        if (data.HasValue &&  _exp >= data.Value.NeedExp)
        {
            _level++;
            _exp = 0;
            GUIManager.Instance.Show<ExpRewardPanel>();
        }
    }
    
}