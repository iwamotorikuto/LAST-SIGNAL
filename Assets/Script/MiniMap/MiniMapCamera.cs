using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMapCamera : MonoBehaviour
{
    [SerializeField] private Transform player;         //追従するプレイヤー
    [SerializeField] private float height = 50.0f;     //カメラの高さ
    [SerializeField] private bool followPlayer = true; //カメラの位置の固定

    void Start()
    {
        ApplyRotation();
    }

    
    void LateUpdate()
    {
        //追従しない設定、又はプレイヤーが未設定なら処理しない
        if (!followPlayer || player == null)
        {
            return;
        }

        //XZ座標はプレイヤーに合わせて高さは固定
        transform.position = new Vector3(player.position.x,height,player.position.z);

        //向きは毎フレーム固定
        ApplyRotation();
    }

    private void ApplyRotation()
    {
        float yaw = 0.0f; //回転しない時は常に同じ向き

        if(player != null && SettingManager.GetMinimapRotate())
        {
            yaw = player.eulerAngles.y; //プレイヤーの向いてる方向が、ミニマップ上でも向きが変わる
        }

        transform.rotation = Quaternion.Euler(90.0f, yaw, 0.0f);
    }
}
