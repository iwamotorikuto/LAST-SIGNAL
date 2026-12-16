using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.ComponentModel;

public class NPCInteractTrigger : MonoBehaviour
{
    //ゾンビなどの攻撃などで救助が邪魔された時に、外から通知するためのイベント
    public static event Action OnRescueInterrupted;

    public static void  NotifyInterrupted()
    {
        OnRescueInterrupted?.Invoke();
    }

    [Header("設定")]
    [SerializeField] private float interactRange = 2.0f; // 治療できる距離
    [SerializeField] private float rescueTime = 5.0f;   // 治療にかかる時間
    [SerializeField] private float decreaseSpeed = 1.0f; //中断中に減少する速さ
    [SerializeField] private bool requireBandage = false;

    [SerializeField]private PlayerInventory inventory;

    private Transform playerTransform;
    private NPCDown npcDown;
    private RescueGauge gauge;           //UI担当

    private float progress;              //現在の進行度
    private bool isRescuing;             //救助中かどうか
    private bool isInterrupted;          //救助中に邪魔をされたかどうか

    void OnEnable()
    {
        OnRescueInterrupted += CancelRescue;
    }

    void OnDisable()
    {
        OnRescueInterrupted -= CancelRescue;
    }


    void Start()
    {
        // 同じNPCについている NPCDown を取得
        npcDown = GetComponent<NPCDown>();

        //UIとカメラの取得
        gauge = FindFirstObjectByType<RescueGauge>();

        // "Player" タグがついているオブジェクトを探す
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            playerTransform = p.transform;
        }
    }

    void Update()
    {
        // NPCコンポーネントがない、またはすでに起き上がっているなら何もしない
        if (npcDown == null || !npcDown.IsDown) return;
        if (playerTransform == null) return;
        
        // プレイヤーとの距離を計算
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        bool isInRange = distance <= interactRange;

        //ボタンが押されているかどうか
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;  

        //FキーかAボタン
        bool isHolding = (keyboard != null && keyboard.fKey.isPressed) || (gamepad != null && gamepad.buttonSouth.isPressed);

        //EキーかXボタン
        bool isHoldingE = (keyboard != null && keyboard.eKey.isPressed) || (gamepad != null && gamepad.buttonSouth.isPressed);

        //Fキーを離した時と蘇生の邪魔をされたときは解除
        bool canRescue = true;

        if (requireBandage)
        {
            if (inventory == null)
                inventory =
                    playerTransform.GetComponent<PlayerInventory>();

            canRescue =
                inventory != null &&
                inventory.Count(ItemType.Bandage) > 0;
        }

        if (!isHolding)
        {
            isInterrupted = false;
        }

        if (isInRange &&
            isHolding &&
            !isInterrupted &&
            canRescue)
        {
            Rescuing();
        }
        else
        {
            //救助中だったら
            if (isRescuing)
                StopRescue();

            DecreaseProgress();
        }
    }

    //救助中の処理
    private void Rescuing()
    {
        if(!isRescuing)
        {
            isRescuing = true;
            if(gauge != null) gauge.Show();
        }

        progress += Time.deltaTime;
        progress = Mathf.Clamp(progress, 0.0f, rescueTime);

        if (gauge != null) gauge.SetGauge(progress / rescueTime, rescueTime - progress);

        if(progress >= rescueTime)
        {
            Complete();
        }
    }

    //中断の処理
    private void StopRescue()
    {
        isRescuing = false;
        if (gauge != null) gauge.Hide();
    }

    //中断中に進行度を減少させる処理
    private void DecreaseProgress()
    {
        if(progress <= 0.0f) return;

        progress -= decreaseSpeed * Time.deltaTime;
        progress = Mathf.Max(progress, 0.0f);
    }

    //救助完了の処理
    private void Complete()
    {
        if (requireBandage &&
            inventory != null)
        {
            inventory.Consume(
                ItemType.Bandage,
                1);
        }

        StopRescue();

        npcDown.Revive();
    }
    //private void Complete()
    //{
    //    StopRescue();
    //    npcDown.Revive();
    //}

    //救助中に邪魔された時。救助中のNPCが反応する
    private void CancelRescue()
    {
        if (!isRescuing) return;

        isInterrupted = true;
        StopRescue();
    }

    //NPCを助けれたときにUIを元に戻す
    void OnDestroy()
    {
        if (isRescuing) StopRescue();
    }
}