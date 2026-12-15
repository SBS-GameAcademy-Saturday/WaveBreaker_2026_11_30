using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.DualShock;

public class GameStartCountDownPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private float peakScale = 1.3f;
    [SerializeField] private float popUpRatio = 0.2f;         // 1초 중 커지는 데 걸리는 비율 (0.2초)
    [SerializeField] private float fadeOutStartRatio = 0.65f; // 65% 지점부터 페이드 아웃 시작

    public IEnumerator CountDown(float countdownTime)
    {
        int count = Mathf.CeilToInt(countdownTime);

        for (int i = count; i > 0; i--)
        {
            countdownText.text = $"{i}";
            yield return StartCoroutine(AnimatePopAndFade(1.0f));
        }

        countdownText.text = "GAME START!";
        yield return StartCoroutine(AnimatePopAndFade(0.8f));
        
        gameObject.SetActive(false);
    }

    public IEnumerator AnimatePopAndFade(float duration)
    {
        float elapsed = 0;
        RectTransform rect = countdownText.rectTransform;
        Color color = countdownText.color;

        rect.localScale = Vector3.one;
        color.a = 1f;
        countdownText.color = color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // 1) 스케일 연출: 0 ~ 0.2 구간에서 커지고(1.0 -> 1.3), 이후 원래 크기로 복귀(1.3 -> 1.0)
            float scale = 0;
            if (t > popUpRatio)
            {
                float upT = t / popUpRatio;
                scale = Mathf.Lerp(1.0f, peakScale, Mathf.SmoothStep(0f, 1f, upT));
            }
            else
            {
                float downT = (t - popUpRatio) / (1f - popUpRatio);
                scale = Mathf.Lerp(peakScale, 1.0f, Mathf.SmoothStep(0f, 1f, downT));
            }
            rect.localScale = Vector3.one * scale;

            // 2) 페이드 아웃: 후반부에 서서히 투명해짐
            if (t >= fadeOutStartRatio)
            {
                float fadeT = (t - fadeOutStartRatio) / (1f - fadeOutStartRatio);
                color.a = Mathf.Lerp(1f, 0f, fadeT);
                countdownText.color = color;
            }

            yield return null;
        }
        
        // 종료 시점 값 보정
        rect.localScale = Vector3.one;
        color.a = 0f;
        countdownText.color = color;
    }
}
