using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameRecord : MonoBehaviour
{
    //どこからでもアクセス可能
    public static GameRecord Instance { get; private set; }

    //ゾンビを倒した数
    public int KillCount { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    //ゾンビを倒した時に呼ぶ
    public void AddKill()
    {
        KillCount++;
    }
}
