using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerKnifeOperater : MonoBehaviour
{
    [Header("--- ナイフの設定 ---")]
    [SerializeField] private float attackInterval = 0.5f;
    [Min(0.1f)]
    [SerializeField] private float knifeRange = 1.2f;   // 判定の球の半径
    [SerializeField] private int knifeDamage = 10;

    [Header("--- 当たり判定 ---")]
    [SerializeField] private Transform attackPoint;      // 空なら、プレイヤーの前方
    [SerializeField] private float forwardOffset = 1.0f; // 前方へ、どれだけ出すか
    [SerializeField] private float heightOffset = 1.0f;  // 地面から、どれだけ上か
    [SerializeField] private LayerMask enemyLayer;
  
    [Header("--- タイミング ---")]
    [SerializeField] private float hitDelay = 0.25f;     // 振り始めから、判定が出るまでの秒数
    [SerializeField] private bool useAnimationEvent = false; // true: アニメのイベント(OnKnifeHit)で判定する

    [Header("--- アニメーション連携 ---")]
    [SerializeField] private PlayerAnimation playerAnimation;

    private float timeSinceLastAttack;

    private void Start()
    {
        if (playerAnimation == null) playerAnimation = GetComponent<PlayerAnimation>();
        timeSinceLastAttack = attackInterval; // 持ち替えてすぐ、振れるようにする
    }

    private void Update()
    {
        timeSinceLastAttack += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            SwingKnife();
        }
    }

    private void SwingKnife()
    {
        if (playerAnimation != null && playerAnimation.IsAttacking) return;
        if (timeSinceLastAttack < attackInterval) return;
        timeSinceLastAttack = 0f;

        bool played = playerAnimation != null && playerAnimation.PlaySlash();

        if (!played)
        {
            OnKnifeHit();               // アニメが再生できなければ、その場で判定する
        }
        else if (!useAnimationEvent)
        {
            StartCoroutine(HitAfterDelay()); // 秒数で判定する
        }
        // useAnimationEvent が true のときは、アニメの途中の OnKnifeHit(イベント)を待つ
    }

    private IEnumerator HitAfterDelay()
    {
        yield return new WaitForSeconds(hitDelay);
        OnKnifeHit();
    }

    // アニメーションイベントからも呼べるように、public にしてある
    public void OnKnifeHit()
    {
        if (!enabled) return;

        Vector3 center = GetHitCenter();

     
        Collider[] hits = Physics.OverlapSphere(
            center,
            knifeRange,
            enemyLayer,
            QueryTriggerInteraction.Ignore);

        Debug.Log($"ヒット数: {hits.Length}");

        foreach (Collider col in hits)
        {
            if (col.transform.root == transform.root)
                continue;

            Debug.Log($"当たった: {col.name}");

            bool result = DamageHelper.Apply(col, knifeDamage);

            if (result)
            {
                Debug.Log($"{col.name} に {knifeDamage} ダメージ！");
            }
        }
    }
    //public void OnKnifeHit()
    //{
    //    if (!enabled) return; // 持ち替え済みなら、無視する

    //    Vector3 center = GetHitCenter();
    //    Collider[] hits = Physics.OverlapSphere(center, knifeRange, enemyLayer, QueryTriggerInteraction.Ignore);

    //    // 1回の攻撃で、同じ敵に2回当てない(コライダーが複数ある敵対策)
    //    HashSet<Object> hitOwners = new HashSet<Object>();

    //    foreach (Collider col in hits)
    //    {
    //        Component owner = (Component)col.GetComponentInParent<ZombiAI>() ?? col;
    //        if (!hitOwners.Add(owner)) continue;

    //        DamageHelper.Apply(col, knifeDamage);
    //    }

    //    Debug.Log($"[Knife] 判定: {hitOwners.Count} 体にヒット");
    //}

    private Vector3 GetHitCenter()
    {
        if (attackPoint != null) return attackPoint.position;
        return transform.position + Vector3.up * heightOffset + transform.forward * forwardOffset;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetHitCenter(), knifeRange);
    }
}