///
/// プレイヤーの救助操作を管理するスクリプト
///
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum RescueState
{
    Idle,           // 待機状態
    KneelingDown,   // しゃがみ込み
    Rescuing,       // 救助中
    Completing      // 救助完了
}

public class PlayerRescueOperation : MonoBehaviour
{
    [Header("--- 救助操作設定 ---")]
    [SerializeField] private RescueState currentState = RescueState.Idle;

    [SerializeField]
    private float rescueDuration = 5.0f;

    [SerializeField]
    private float interactRange = 3.0f;

    [SerializeField]
    private PlayerInventory inventory;

    [SerializeField]
    private RescueGauge gauge;

    public bool IsKneelingDown { get; private set; }
    public bool IsRescuing { get; private set; }

    public bool IsBusy =>
        currentState == RescueState.KneelingDown ||
        currentState == RescueState.Rescuing;

    private NPCDown targetNPC;

    private void Awake()
    {
        if (inventory == null)
            inventory = FindObjectOfType<PlayerInventory>();

        if (gauge == null)
            gauge = FindObjectOfType<RescueGauge>();
    }

    private void Update()
    {
        FindNearestNPC();

        if (currentState == RescueState.Rescuing)
            return;

        // Eキーでしゃがむ
        if (currentState == RescueState.Idle)
        {
            bool keyInput =
                Input.GetKeyDown(KeyCode.E);

            bool padInput =
                Gamepad.current != null &&
                Gamepad.current.buttonWest.wasPressedThisFrame;

            if ((keyInput || padInput) &&
                targetNPC != null &&
                targetNPC.IsDown)
            {
                ChangeState(
                    RescueState.KneelingDown);
            }
        }
        // Fキーで救助開始
        else if (currentState == RescueState.KneelingDown)
        {
            bool startKey =
                Input.GetKeyDown(KeyCode.F);

            bool startPad =
                Gamepad.current != null &&
                Gamepad.current.buttonSouth.wasPressedThisFrame;

            if (startKey || startPad)
            {
                if (inventory == null ||
                    inventory.Count(ItemType.Bandage) <= 0)
                {
                    Debug.Log("包帯がありません");

                    ChangeState(
                        RescueState.Idle);

                    return;
                }

                ChangeState(
                    RescueState.Rescuing);
            }
        }
    }

    private void FindNearestNPC()
    {
        NPCDown[] npcs =
            FindObjectsOfType<NPCDown>();

        float shortestDistance =
            interactRange;

        NPCDown nearest = null;

        foreach (var npc in npcs)
        {
            if (!npc.IsDown)
                continue;

            float dist =
                Vector3.Distance(
                    transform.position,
                    npc.transform.position);

            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                nearest = npc;
            }
        }

        targetNPC = nearest;
    }

    private void ChangeState(
        RescueState newState)
    {
        currentState = newState;

        IsKneelingDown =
            currentState ==
            RescueState.KneelingDown;

        IsRescuing =
            currentState ==
            RescueState.Rescuing;

        switch (currentState)
        {
            case RescueState.Idle:

                if (gauge != null)
                    gauge.Hide();

                Debug.Log("待機状態");
                break;

            case RescueState.KneelingDown:

                Debug.Log(
                    "しゃがみ込みました。蘇生ボタン(F または A)を押してください。");

                break;

            case RescueState.Rescuing:

                Debug.Log(
                    "蘇生（救助）開始！タイマー計測中...");

                StartCoroutine(
                    RescueTimerCoroutine());

                break;

            case RescueState.Completing:

                Debug.Log("救助完了！");

                // 包帯消費
                if (inventory != null)
                {
                    bool consumed =
                        inventory.Consume(
                            ItemType.Bandage,
                            1);

                    if (consumed)
                    {
                        Debug.Log(
                            "包帯を1個消費");
                    }
                    else
                    {
                        Debug.LogWarning(
                            "包帯消費失敗");
                    }
                }

                // NPC蘇生
                if (targetNPC != null)
                {
                    targetNPC.Revive();

                    Vector3 lookDir =
                        transform.position -
                        targetNPC.transform.position;

                    lookDir.y = 0f;

                    if (lookDir != Vector3.zero)
                    {
                        targetNPC.transform.rotation =
                            Quaternion.LookRotation(
                                lookDir);
                    }
                }

                ChangeState(
                    RescueState.Idle);

                break;
        }
    }

    private IEnumerator RescueTimerCoroutine()
    {
        float timer = 0f;

        if (gauge != null)
            gauge.Show();

        while (timer < rescueDuration)
        {
            // NPCが消えた場合
            if (targetNPC == null)
            {
                if (gauge != null)
                    gauge.Hide();

                ChangeState(
                    RescueState.Idle);

                yield break;
            }

            timer += Time.deltaTime;

            if (gauge != null)
            {
                gauge.SetGauge(
                    timer / rescueDuration,
                    rescueDuration - timer);
            }

            yield return null;
        }

        if (gauge != null)
            gauge.Hide();

        ChangeState(
            RescueState.Completing);
    }
}
