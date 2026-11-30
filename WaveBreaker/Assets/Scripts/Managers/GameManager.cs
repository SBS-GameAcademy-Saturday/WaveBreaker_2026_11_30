using System;
using UnityEngine;

// GameManager : 게임에 대한 전반적인 데이터를 관리하는 객체
// Stage 데이터, 몬스터 데이터, 게임 진행 상황... 
public class GameManager : MonoBehaviour
{
    // 이 GameManager의 객체(인스턴스를 어디서든 접근 가능해야 한다.)
    // 객체는 생성될 때 heap 메모리에 저장이 되고 주소값을 통해서 어디서든 접근이 가능
    // 이 주소값을 static으로 만들어서 객체와 상관 없이 외부에서 접근이 가능하도록 세팅하는 프로그래밍
    // 기법을 Singleton 패턴

    private static GameManager _instance;

    public static GameManager Instance => _instance;

    public Transform player;

    private void Awake()
    {
        _instance = this;
    }

}
