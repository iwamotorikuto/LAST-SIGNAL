using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMapCamera : MonoBehaviour
{
    [SerializeField] private Transform player;         //追従するプレイヤー
    [SerializeField] private float height = 50.0f;     //カメラの高さ
    [SerializeField] private bool followPlayer = true; //カメラの位置の固定

    //真上から見下ろす向き
    private readonly Quaternion topDown = Quaternion.Euler(90.0f, 0.0f, 0.0f);

    void Start()
    {
        transform.rotation = topDown;
    }

    
    void LateUpdate()
    {
        //追従しない設定、又はプレイヤーが未設定なら処理しない
        if (!followPlayer || player == null) return;

        //XZ座標はプレイヤーに合わせて高さは固定
        transform.position = new Vector3(player.position.x,height,player.position.z);

        //向きは毎フレーム固定
        transform.rotation = topDown;
    }
}
