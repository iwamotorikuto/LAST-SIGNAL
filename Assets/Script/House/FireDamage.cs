using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireDamage : MonoBehaviour
{
    //火のダメージ
    [SerializeField] private int damage = 1;

    //何秒ごとにダメージを与えるか
    [SerializeField] private float damageInterval = 1.0f;

    //次のダメージを与えるまでの時間
    private float nextDamageTime = 0.0f;

    //火に入った瞬間ダメージ
    private void OnTriggerEnter(Collider other)
    {
        TryDamage(other);
    }

    //火にいる間はダメージを与える
    private void OnTriggerStay(Collider other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider other)
    {
        //プレイヤー以外は無視
        if (!other.CompareTag("Player")) return;

        //次のダメージを与える時間になっていないならば何もしない
        if (Time.time < nextDamageTime) return;

        //ダメージを与える
        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats == null) return;

        stats.TakeDamage(damage);
        nextDamageTime = Time.time + damageInterval;
    }


}
