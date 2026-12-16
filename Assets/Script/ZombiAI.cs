
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombiAI : MonoBehaviour
{
    // エネミーの状態
    public enum ZombiState
    {
        Idle,
        Chase,
        Attack,
        Dead
    }

    [Header("移動設定")]
    [SerializeField] private float chaseRange = 10.0f;
    [SerializeField] private float attackRange = 2.0f;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float wanderSpeed = 1.5f;

    [Header("徘徊設定")]
    [SerializeField] private float wanderRadius = 5.0f;
    [SerializeField] private float wanderWaitTime = 3.0f;

    private float wanderTimer = 0.0f;
    private bool isWandering = false;

    [Header("攻撃設定")]
    [SerializeField] private float attackCooldown = 1.0f;
    [SerializeField] private float attackDamage = 10.0f;

    private float attackTimer = 0.0f;

    [Header("攻撃判定")]
    [SerializeField] private float attackHitRadius = 1.0f;
    [SerializeField] private float attackHitHeight = 1.0f;
    [SerializeField] private float attackHitForward = 1.2f;

    private bool hasHitPlayer = false;

    [Header("発見時SE")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip discoveryGroan;
    [SerializeField] private AudioClip hitSE;

    private bool hasPlayedDetectionGroan = false;

    [Header("参照")]
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private ZombiStates states;

    private ZombiState currentState;

    // =========================
    // NavMeshAgent確認
    // =========================
    private bool IsAgentReady()
    {
        return agent != null &&
               agent.enabled &&
               agent.isOnNavMesh;
    }

    // =========================
    // 安全な停止処理
    // =========================
    private void StopAgent()
    {
        if (IsAgentReady())
        {
            agent.isStopped = true;
        }
    }

    // =========================
    // 安全な移動処理
    // =========================
    private void ResumeAgent()
    {
        if (IsAgentReady())
        {
            agent.isStopped = false;
        }
    }

    // =========================
    // 初期化
    // =========================
    void Start()
    {
        currentState = ZombiState.Idle;

        if (IsAgentReady())
        {
            agent.speed = wanderSpeed;
            agent.isStopped = false;
        }

        animator.SetInteger("State", 0);
        animator.CrossFade("Idle", 0.0f, 0);

        wanderTimer = wanderWaitTime;
    }

    // =========================
    // 更新処理
    // =========================
    void Update()
    {
        if (currentState == ZombiState.Dead)
            return;

        // HPが0なら死亡
        if (states != null && states.IsDead())
        {
            ChangeState(ZombiState.Dead);
            return;
        }

        if (player == null)
            return;

        if (attackTimer > 0.0f)
        {
            attackTimer -= Time.deltaTime;
        }

        switch (currentState)
        {
            case ZombiState.Idle:
                IdleUpdate();
                break;

            case ZombiState.Chase:
                ChaseUpdate();
                break;

            case ZombiState.Attack:
                AttackUpdate();
                break;
        }
    }

    // =========================
    // 待機・徘徊
    // =========================
    void IdleUpdate()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // プレイヤーが近づいたら追跡
        if (distance <= chaseRange)
        {
            isWandering = false;

            PlayDetectionSE();

            ChangeState(ZombiState.Chase);
            return;
        }

        Wander();
    }

    // =========================
    // 徘徊
    // =========================
    void Wander()
    {
        // NavMesh上にいない場合は移動しない
        if (!IsAgentReady())
            return;

        if (isWandering)
        {
            ResumeAgent();

            if (!agent.pathPending &&
                agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                isWandering = false;

                StopAgent();

                wanderTimer = wanderWaitTime;

                animator.SetInteger("State", 0);
                animator.CrossFade("Idle", 0.1f, 0);
            }

            return;
        }

        wanderTimer -= Time.deltaTime;

        if (wanderTimer <= 0.0f)
        {
            Vector3 randomDirection =
                Random.insideUnitSphere * wanderRadius;

            randomDirection.y = 0.0f;

            Vector3 targetPosition =
                transform.position + randomDirection;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                targetPosition,
                out hit,
                wanderRadius,
                NavMesh.AllAreas))
            {
                agent.speed = wanderSpeed;

                ResumeAgent();

                agent.SetDestination(hit.position);

                isWandering = true;

                animator.SetInteger("State", 1);
                animator.CrossFade("Walk", 0.1f, 0);
            }
            else
            {
                wanderTimer = 1.0f;
            }
        }
    }

    // =========================
    // 追跡
    // =========================
    void ChaseUpdate()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // プレイヤーを見失ったら徘徊に戻る
        if (distance > chaseRange)
        {
            isWandering = false;
            wanderTimer = wanderWaitTime;

            hasPlayedDetectionGroan = false;

            ChangeState(ZombiState.Idle);
            return;
        }

        // 攻撃範囲に入ったら攻撃
        if (distance <= attackRange && attackTimer <= 0.0f)
        {
            ChangeState(ZombiState.Attack);
            return;
        }

        // NavMesh上にいない場合は移動しない
        if (!IsAgentReady())
            return;

        // プレイヤーを追跡
        agent.speed = chaseSpeed;

        ResumeAgent();

        agent.SetDestination(player.position);
    }

    // =========================
    // 攻撃
    // =========================
    void AttackUpdate()
    {
        StopAgent();

        Vector3 direction = player.position - transform.position;
        direction.y = 0.0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        AnimatorStateInfo stateInfo =
            animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("Attack") &&
            stateInfo.normalizedTime >= 1.0f &&
            !animator.IsInTransition(0))
        {
            attackTimer = attackCooldown;

            float distance = Vector3.Distance(
                transform.position,
                player.position
            );

            if (distance <= chaseRange)
            {
                ChangeState(ZombiState.Chase);
            }
            else
            {
                isWandering = false;
                wanderTimer = wanderWaitTime;

                hasPlayedDetectionGroan = false;

                ChangeState(ZombiState.Idle);
            }
        }
    }

    // =========================
    // 発見時SE
    // =========================
    private void PlayDetectionSE()
    {
        if (hasPlayedDetectionGroan)
            return;

        hasPlayedDetectionGroan = true;

        if (audioSource != null && discoveryGroan != null)
        {
            audioSource.PlayOneShot(discoveryGroan);

            Debug.Log("ゾンビがプレイヤーを発見！うめき声再生！");
        }
    }

    // =========================
    // プレイヤー攻撃ヒット時SE
    // =========================
    public void PlayHitSE()
    {
        if (audioSource != null && hitSE != null)
        {
            audioSource.PlayOneShot(hitSE);

            Debug.Log("プレイヤーの攻撃が命中！ヒットSE再生！");
        }
    }

    // =========================
    // 攻撃判定
    // =========================
    public void AttackHit()
    {
        if (currentState != ZombiState.Attack)
            return;

        if (hasHitPlayer)
            return;

        Vector3 hitPosition =
            transform.position +
            transform.forward * attackHitForward;

        hitPosition.y += attackHitHeight;

        Collider[] hitColliders = Physics.OverlapSphere(
            hitPosition,
            attackHitRadius
        );

        foreach (Collider hitCollider in hitColliders)
        {
            PlayerStats playerStats =
                hitCollider.GetComponentInParent<PlayerStats>();

            if (playerStats != null)
            {
                playerStats.TakeDamage(attackDamage);

                hasHitPlayer = true;

                Debug.Log(
                    $"ゾンビの攻撃が命中！ {attackDamage}ダメージ"
                );

                break;
            }
        }
    }

    // =========================
    // ステート切り替え
    // =========================
    void ChangeState(ZombiState newState)
    {
        if (currentState == ZombiState.Dead)
            return;

        if (currentState == newState)
            return;

        currentState = newState;

        switch (currentState)
        {
            case ZombiState.Idle:

                isWandering = false;

                StopAgent();

                animator.SetInteger("State", 0);
                animator.CrossFade("Idle", 0.0f, 0);

                break;

            case ZombiState.Chase:

                ResumeAgent();

                if (IsAgentReady())
                {
                    agent.speed = chaseSpeed;
                }

                animator.SetInteger("State", 1);
                animator.CrossFade("Walk", 0.0f, 0);

                break;

            case ZombiState.Attack:

                StopAgent();

                hasHitPlayer = false;

                animator.SetInteger("State", 2);
                animator.CrossFade("Attack", 0.0f, 0);

                break;

            case ZombiState.Dead:

                isWandering = false;

                // 安全に停止
                StopAgent();

                // NavMeshAgentを無効化
                if (agent != null && agent.enabled)
                {
                    agent.enabled = false;
                }

                animator.SetInteger("State", 3);
                animator.CrossFade("Die", 0.0f, 0);

                break;
        }
    }

    // =========================
    // 状態取得
    // =========================
    public ZombiState GetCurrentState()
    {
        return currentState;
    }

    // =========================
    // 攻撃判定をSceneビューで確認
    // =========================
    private void OnDrawGizmosSelected()
    {
        Vector3 hitPosition =
            transform.position +
            transform.forward * attackHitForward;

        hitPosition.y += attackHitHeight;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            hitPosition,
            attackHitRadius
        );
    }
}
