using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    public void SetTimer(float time)
    {
        Debug.Log(time);
        float minutes = Mathf.FloorToInt(time / 60);
        float seconds = Mathf.FloorToInt(time % 60);
        timerText.text = $"{minutes}:{seconds}";
    }
}
