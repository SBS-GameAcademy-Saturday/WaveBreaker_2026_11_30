using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName="StageData",menuName="Data/Stage",order=3)]
public class StageTableSo : ScriptableObject
{
    public List<StageData> StageDatabases = new List<StageData>();
}

public enum StageMode
{
    Easy,
    Normal,
    Hard
}

[Serializable]
public class StageData
{
    public int StageId;
    public string StageName;
    public string StageDescription;
    public StageMode StageMode;
    public Sprite StageIcon;
    public int StageLevel;
    public int StageTimer = 600;
    public float StartCountDown = 3;
    public List<StageLevelData> StageLevelDatas = new List<StageLevelData>();
    public List<StageRewardData> StageRewardDatas = new List<StageRewardData>();
}

[Serializable]
public class StageRewardData
{
    public int RewardItemId;
    public int RewardItemCount;
}

[Serializable]
public class StageLevelData
{
    public int Order = 0;
    public float StartTime = 0;
    public float EndTime = 0;
    public List<MonsterDataSo> MonsterDataSos = new List<MonsterDataSo>();
    
    public StageLevelData(int order, float startTime, float endTime)
    {
        Order = order;
        StartTime = startTime;
        EndTime = endTime;
        MonsterDataSos.Clear();
    }
}