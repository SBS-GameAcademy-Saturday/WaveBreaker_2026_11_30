using System.Collections.Generic;
using UnityEngine;

public static class InGameTimeManager
{
    private static HashSet<GameObject> _stoppers = new();
    
    public static void StopGame(GameObject obj)
    {
        _stoppers.Add(obj);
        Apply();
    }

    public static void ResumeGame(GameObject obj)
    {
        _stoppers.Remove(obj);
        Apply();
    }

    private static void Apply()
    {
        Time.timeScale = _stoppers.Count > 0 ? 0 : 1;
    }
}
