using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class StageCardListView : MonoBehaviour
{
    [SerializeField] private StageTableSo stageTableSo;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private StageCard cardPrefab;

    [SerializeField] private float maxScale = 1.15f;
    [SerializeField] private float minScale = 0.85f;
    [SerializeField] private float smoothSpeed = 12f;
    [SerializeField] private float distanceThreshold = 358f;
    
    [SerializeField] private List<StageCard> _stageCards = new List<StageCard>();
    private RectTransform _viewport;
    private RectTransform _content;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _viewport = scrollRect.viewport;
        _content = scrollRect.content;
        _stageCards = GetComponentsInChildren<StageCard>().ToList();
    }

    public void RebuildStageCards(List<StageData> stageDatas)
    {
        if (_content == null || cardPrefab == null)
        {
            Debug.Log("_content == null || cardPrefab == null 입니다.");
            return;
        }

        for (int i = 0; i < _stageCards.Count; i++)
        {
            if(_stageCards[i] != null)
                Destroy(_stageCards[i].gameObject);
        }
        _stageCards.Clear();

        for (int i = 0; i < stageDatas.Count; i++)
        {
            StageCard card = Instantiate(cardPrefab, _content);
            _stageCards.Add(card);
        }
    }

    private void LateUpdate()
    {
        float centerX = _viewport.TransformPoint(_viewport.rect.center).x;

        for (int i = 0; i < _stageCards.Count; i++)
        {
            var stageCard = _stageCards[i];
            if(stageCard == null || !stageCard.gameObject.activeSelf)
                continue;
            
            if(!stageCard.TryGetComponent(out RectTransform rt))
                continue;

            float cardX = rt.TransformPoint(rt.rect.center).x;
            float dist = Mathf.Abs(centerX - cardX);
            
            float t = Mathf.Clamp01(dist / distanceThreshold);
            float scaleVal = Mathf.Lerp(maxScale, minScale, t);
            Vector3 targetScale = new Vector3(scaleVal, scaleVal, scaleVal);
            
            rt.localScale = smoothSpeed > 0
                ? Vector3.Lerp(rt.localScale, targetScale, Time.deltaTime * smoothSpeed)
                : targetScale;
        }
        
    }
    
}
