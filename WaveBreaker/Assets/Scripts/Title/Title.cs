using System;
using TMPro;
using UnityEngine;

public class Title : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tapToStartText;

    [SerializeField] private float fadeTime = 1f;

    private float _timer;
    
    private void Start()
    {
            
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        
        float alpha = Mathf.PingPong(_timer / fadeTime, 1f);
        
        Color currentColor = tapToStartText.color;
        currentColor.a = alpha;
        tapToStartText.color = currentColor;
    }
}
