using UnityEngine;

public class GameManager : PersistentManagers<GameManager>
{
    public StageData CurrentStageData { get; private set; }
    
    public void SetCreateStageData(StageData stageData)
    {
        CurrentStageData = stageData;
    }
    
    
    
}
