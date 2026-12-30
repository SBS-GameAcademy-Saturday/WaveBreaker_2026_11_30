using System;
using UnityEngine;

public class PersistentManagers<T> : MonoBehaviour where T : Component
{
    private static  T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Create();
            }
            return _instance;
        }
    }
    
    private static T Create()
    {
        // Resources/Managers/클래스이름 프리팹이 있으면 그걸로, 없으면 빈 오브젝트로 생성
        var prefab = Resources.Load<T>("Managers/" + typeof(T).Name);
        if (prefab != null)
        {
            return Instantiate(prefab);
        }
        return new GameObject(typeof(T).Name).AddComponent<T>();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = GetComponent<T>();
        Init();
        DontDestroyOnLoad(this);
    }

    // 초기화 코드
    protected virtual void Init()
    {
        
    }
}