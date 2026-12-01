using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    // =========================
    // Bossの状態
    // =========================
    public enum BossState
    {
        Idle,        // 0
        Walking,     // 1
        Run,         // 2
        SwordAttack, // 3
        GunAttack,   // 4
        Death        // 5
    }

    [Header("距離設定")]
    [SerializeField] private float chaseRange = 20.0f;
    [SerializeField] private float runRange = 10.0f;
    [SerializeField] private float swordAttackRange = 3.0f;
    [SerializeField] private float gunAttackRange = 15.0f;

    [Header("参照")]
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    private BossState currentState;


    // =========================
    // Start
    // =========================
    private void Start()
    {
        // Inspectorに設定されていなければ取得
        if (animator == null)
            animator = GetComponent<Animator>();

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();


        // NavMeshに乗っているか確認
        if (!agent.isOnNavMesh)
        {
            Debug.LogError("BossがNavMesh上にいません！");
            return;
        }


        // 最初はIdle
        ChangeState(BossState.Idle);
    }


    // =========================
    // Update
    // =========================
    private void Update()
    {
        if (player == null)
        {
            Debug.LogWarning("BossAI：Playerが設定されていません！");
            return;
        }

        if (currentState == BossState.Death)
            return;


        switch (currentState)
        {
            case BossState.Idle:
                IdleUpdate();
                break;

            case BossState.Walking:
                WalkingUpdate();
                break;

            case BossState.Run:
                RunUpdate();
                break;

            case BossState.SwordAttack:
                SwordAttackUpdate();
                break;

            case BossState.GunAttack:
                GunAttackUpdate();
                break;
        }
    }


    // =========================
    // Idle
    // =========================
    private void IdleUpdate()
    {
        float distance = GetDistance();

        if (distance <= chaseRange)
        {
            ChangeState(BossState.Walking);
        }
    }


    // =========================
    // Walking
    // =========================
    private void WalkingUpdate()
    {
        float distance = GetDistance();


        // プレイヤーが遠い
        if (distance > chaseRange)
        {
            ChangeState(BossState.Idle);
            return;
        }


        // 剣攻撃
        if (distance <= swordAttackRange)
        {
            ChangeState(BossState.SwordAttack);
            return;
        }


        // 銃攻撃
        if (distance <= gunAttackRange)
        {
            ChangeState(BossState.GunAttack);
            return;
        }


        // 遠ければRun
        if (distance > runRange)
        {
            ChangeState(BossState.Run);
            return;
        }


        // NavMeshで追跡
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }


    // =========================
    // Run
    // =========================
    private void RunUpdate()
    {
        float distance = GetDistance();


        if (distance > chaseRange)
        {
            ChangeState(BossState.Idle);
            return;
        }


        if (distance <= swordAttackRange)
        {
            ChangeState(BossState.SwordAttack);
            return;
        }


        if (distance <= gunAttackRange)
        {
            ChangeState(BossState.GunAttack);
            return;
        }


        if (distance <= runRange)
        {
            ChangeState(BossState.Walking);
            return;
        }


        // NavMeshで追跡
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }


    // =========================
    // SwordAttack
    // =========================
    private void SwordAttackUpdate()
    {
        agent.isStopped = true;

        LookAtPlayer();


        AnimatorStateInfo info =
            animator.GetCurrentAnimatorStateInfo(0);


        if (info.IsName("SwordAttack") &&
            info.normalizedTime >= 1.0f &&
            !animator.IsInTransition(0))
        {
            ChangeState(BossState.Walking);
        }
    }


    // =========================
    // GunAttack
    // =========================
    private void GunAttackUpdate()
    {
        agent.isStopped = true;

        LookAtPlayer();


        AnimatorStateInfo info =
            animator.GetCurrentAnimatorStateInfo(0);


        if (info.IsName("GunAttack") &&
            info.normalizedTime >= 1.0f &&
            !animator.IsInTransition(0))
        {
            ChangeState(BossState.Walking);
        }
    }


    // =========================
    // State変更
    // =========================
    private void ChangeState(BossState newState)
    {
        if (currentState == newState)
            return;


        currentState = newState;


        switch (currentState)
        {
            // =====================
            // Idle
            // =====================
            case BossState.Idle:

                agent.isStopped = true;

                animator.SetInteger("State", 0);

                Debug.Log("Boss State = Idle");

                break;


            // =====================
            // Walking
            // =====================
            case BossState.Walking:

                agent.isStopped = false;

                animator.SetInteger("State", 1);

                Debug.Log("Boss State = Walking");

                break;


            // =====================
            // Run
            // =====================
            case BossState.Run:

                agent.isStopped = false;

                animator.SetInteger("State", 2);

                Debug.Log("Boss State = Run");

                break;


            // =====================
            // SwordAttack
            // =====================
            case BossState.SwordAttack:

                agent.isStopped = true;

                animator.SetInteger("State", 3);

                Debug.Log("Boss State = SwordAttack");

                break;


            // =====================
            // GunAttack
            // =====================
            case BossState.GunAttack:

                agent.isStopped = true;

                animator.SetInteger("State", 4);

                Debug.Log("Boss State = GunAttack");

                break;


            // =====================
            // Death
            // =====================
            case BossState.Death:

                agent.isStopped = true;

                animator.SetInteger("State", 5);

                Debug.Log("Boss State = Death");

                break;
        }
    }


    // =========================
    // プレイヤーとの距離
    // =========================
    private float GetDistance()
    {
        return Vector3.Distance(
            transform.position,
            player.position
        );
    }


    // =========================
    // プレイヤーを見る
    // =========================
    private void LookAtPlayer()
    {
        Vector3 direction =
            player.position - transform.position;

        direction.y = 0.0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation =
                Quaternion.LookRotation(direction);
        }
    }


    // =========================
    // 外部から死亡
    // =========================
    public void Die()
    {
        ChangeState(BossState.Death);
    }


    // =========================
    // 現在の状態
    // =========================
    public BossState GetCurrentState()
    {
        return currentState;
    }
}