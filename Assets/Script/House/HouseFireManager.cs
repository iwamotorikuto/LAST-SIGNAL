using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseFireManager : MonoBehaviour
{
    //燃やす順番に登録する
    [SerializeField] private GameObject[] fireObjects;

    [Header("時間")]
    [SerializeField] private float startDelay = 90.0f; //火がつくまでの時間
    [SerializeField] private float burnInterval = 180.0f; //2つ目以降の火が付くまでの間隔

    private float timer;  //次の炎までの残り時間
    private int nextIndex = 0; //次につける炎の番号

    private void Start()
    {
        //最初の炎の時間をセットする
        timer = startDelay;
    }

    private void Update()
    {
        //全て燃やし終わっても何もしない
        if(nextIndex >= fireObjects.Length) return;

        //残りの時間を減らす
        timer -= Time.deltaTime;

        //まだ残っているならつくまで待つ
        if (timer > 0.0f) return;

        //次の炎をつける
        fireObjects[nextIndex].SetActive(true);
        nextIndex++;

        //次の炎までの時間をセットし直す
        timer = burnInterval;
    }
}
