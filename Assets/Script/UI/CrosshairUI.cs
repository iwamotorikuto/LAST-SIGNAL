using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairUI : MonoBehaviour
{
    [SerializeField] private GameObject crosshair; //照準点の画像
    [SerializeField] private PlayerController playerController; //プレイヤーのアニメーションが構えになる


    private void Start()
    {
        //ゲーム開始時は非表示にしておく
        crosshair.SetActive(false);
    }

    private void Update()
    {
        //もし構えている状態が変わった時に表示するように切り替える
        if(crosshair.activeSelf != playerController.IsAiming)
        {
            crosshair.SetActive(playerController.IsAiming);
        }
    }
}
