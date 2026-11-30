using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseFireManager : MonoBehaviour
{
    //燃やす順番に登録する
    [SerializeField] private GameObject[] fireObjects;

    //救助人数を受け取って、その人数に対応する炎を追加
    public void BurnHouse(int rescueCount)
    {
        //人数から配列の番号を計算
        int index = rescueCount - 1;

        //番号が配列の範囲外なら何もしない
        if (index < 0 || index >= fireObjects.Length) return;

        //対応する炎を表示
        fireObjects[index].SetActive(true);
    }
}
