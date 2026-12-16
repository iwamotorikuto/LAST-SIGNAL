using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCameraScript : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Vector3 firstPersonOffset = new Vector3(0.15f, 1.65f, 0.1f);
    [SerializeField] float stickRotateSpeed = 50.0f; //スティックの左右速度
    [SerializeField] float stickPitchSpeed  = 3.0f; //スティックの上下速度
   

    public GameObject Player; //playerのゲームオブジェクトを入れる変数を設定

    public float rotateSpeed = 50.0f; //左右の回転速度
    public float pitchSpeed  = 3.0f;   //上下の回転速度
    public float minPitch    = -10.0f; //下限(マイナスでカメラが低くなる)
    public float maxPitch    = 10.0f;  //上限(プラスでカメラが高くなる)

    public float distance    = 15.0f;
    public float height      = 2.0f;
    public float followSpeed = 100.0f;

    public Camera camera;
    public float normalFOV = 60.0f;
    public float zoomedFOV = 40.0f;
    public float zoomSpeed = 10.0f;
    public LayerMask wallMask;

    float pitch = 0.0f; //現状の上下角度

    void Start()
    {
        if (camera == null) camera = GetComponent<Camera>();

        if (playerController == null && Player != null)
        {
            playerController = Player.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        //設定を読む
        float sensX = SettingManager.GetSensitivityX();
        float sensY = SettingManager.GetSensitivityY();
        float invertX = SettingManager.GetInvertX() ? -1.0f : 1.0f;
        float invertY = SettingManager.GetInvertY() ? -1.0f : 1.0f;

        //設定の視野角
        float baseFov = SettingManager.GetFov(normalFOV);
        float zoomRate = zoomedFOV / normalFOV;

        //左右:Player回転
        float mx = (Input.GetAxis("Mouse X") * rotateSpeed + Input.GetAxis("Look X") * stickRotateSpeed) * sensX * invertX;
        Player.transform.Rotate(Vector3.up, mx * Time.deltaTime);

        //上下:角度を更新し、範囲内に制限
        pitch -= Input.GetAxis("Mouse Y") * pitchSpeed * sensY * invertY;
        pitch -= Input.GetAxis("Look Y") * stickPitchSpeed * Time.deltaTime * sensY * invertY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        //銃を構えているときは一人称カメラにする
        if(playerController != null && playerController.IsAiming)
        {
            transform.position = Player.transform.TransformPoint(firstPersonOffset);
            transform.rotation = Player.transform.rotation * Quaternion.Euler(pitch, 0.0f, 0.0f);

            camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, baseFov, Time.deltaTime * zoomSpeed);

            return;
            
        }

        // Player側の基準点
        Vector3 pivot = Player.transform.position + Vector3.up * height;

        //Playerの向き + 上下角度から、カメラの方向を決める
        Quaternion rot = Player.transform.rotation * Quaternion.Euler(pitch, 0.0f, 0.0f);
        Vector3 desiredPos = pivot - rot * Vector3.forward * distance;

        Vector3 dirToCam  = desiredPos - pivot;
        float desiredDist = dirToCam.magnitude;
        Vector3 targetPos = desiredPos;

        if (Physics.Raycast(pivot, dirToCam.normalized, out RaycastHit hit, desiredDist, wallMask))
        {
            // 壁に当たったら、その手前(少し余裕を持たせる)に位置を修正
            targetPos = hit.point - dirToCam.normalized * 0.2f;
        }


        //滑らかにその位置へ移動
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

        //常にCube1の方を向く
        transform.LookAt(Player.transform.position + Vector3.up * height * 0.5f);

        //壁に遮られたら、設定の視野角を狭める
        float targetFOV = CheckWallBlocking() ? baseFov * zoomRate : baseFov;
        camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, targetFOV, Time.deltaTime * zoomSpeed);
    }

    bool CheckWallBlocking()
    {
        Vector3 dir = Player.transform.position - transform.position;
        return Physics.Raycast(transform.position, dir.normalized, dir.magnitude, wallMask);
    }
}
