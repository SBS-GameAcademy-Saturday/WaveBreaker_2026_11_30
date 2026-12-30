using System;
using UnityEngine;

public class Managers<T> : MonoBehaviour
{
    // 이 GameManager의 객체(인스턴스를 어디서든 접근 가능해야 한다.)
    // 객체는 생성될 때 heap 메모리에 저장이 되고 주소값을 통해서 어디서든 접근이 가능
    // 이 주소값을 static으로 만들어서 객체와 상관 없이 외부에서 접근이 가능하도록 세팅하는 프로그래밍
    // 기법을 Singleton 패턴
    private static T _instance;
    
    public static T Instance => _instance;

    private void Awake()
    {
        _instance = GetComponent<T>();
        Init();
        Debug.Log("[Managers] " + typeof(T).Name);
    }

    // 초기화 코드
    protected virtual void Init()
    {
        
    }
}