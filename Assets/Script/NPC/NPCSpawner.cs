using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.AI;

public class NPCSpawner : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private GameObject npcPrefab;   //救助NPCのプレハブ
    [SerializeField] private Transform player;       //プレイヤー
    [SerializeField] private Transform goalPoint;    //ゴール地点

    [Header("スポーン地点")]
    [SerializeField] private Transform[] spawnPoints;              //スポーンをさせたところの位置
    [SerializeField] private float minDistanceFromPlayer =  15.0f; //プレイヤーの視野角内では出現させない
    [SerializeField] private int maxTry = 10;                      //地点選びを何回やり直すか
    [SerializeField] private float sampleDistance = 2.0f;          //NavMeshを探す距離

    [Header("建物")]
    [SerializeField] private LayerMask buildingMask;   //建物のレイヤー
    [SerializeField] private float checkRadius = 0.5f; //建物からどのくらい離すか

    [Header("寿命")]
    [SerializeField] private float lifeTime = 10.0f;   //助けられなかった場合の消えるまでの秒数
    [SerializeField] private float rescueDistance = 3.0f;  //プレイヤーが近づいた距離に応じて助けたかどうかを決める

    [Header("ミニマップ")]
    [SerializeField] private GameObject miniMapRipplePrefab; //ミニマップに出す波紋
    [SerializeField] private float iconHegiht = 10.0f;        //波紋を置く高さ

    [Header("スポーン間隔")]
    [SerializeField] private float spawnInterval = 10.0f; //何秒おきにスポーンするか
    [SerializeField] private bool spawnAtStart = true;    //開始直後にも1体出すか

    [Header("デバック")]
    [SerializeField] private bool showPoints = true;     //Sceneビューに範囲を表示する

    private float spawnTimer;      //経過時間
    private GameObject currentNpc; //今のNPC
    private int lastIndex = -1;    //直前に使った地点


    void Start()
    {
        if(!CanSpawn())
        {
            return;
        }

        if(spawnAtStart)
        {
            SpawnOne();
        }
    }

    void Update()
    {
        if (!CanSpawn())
        {
            return;
        }

        if (currentNpc != null)
        {
            return;
        }

        //時間を数えて、間隔が来たらスポーンする
        spawnTimer += Time.deltaTime;
        if(spawnTimer >= spawnInterval)
        {
            spawnTimer = 0.0f;
            SpawnOne();
        }
    }

    private bool CanSpawn()
    {
        return npcPrefab != null && player != null && spawnPoints != null && spawnPoints.Length > 0;
    }

    private void SpawnOne()
    {
        for (int i = 0; i < maxTry; i++)
        {
            //固定の地点の中からランダムで1つ選ぶ
            int index = Random.Range(0, spawnPoints.Length);

            //直前と同じ位置は避ける
            if(index == lastIndex && spawnPoints.Length > 1)
            {
                continue;
            }

            Transform point = spawnPoints[index];
            if(point == null)
            {
                continue;
            }

            //プレイヤーに近い地点では出現させない
            if (Vector3.Distance(point.position,player.position) < minDistanceFromPlayer)
            {
                continue;
            }

            //NavMesh上を歩けるかの確認
            if (!NavMesh.SamplePosition(point.position, out NavMeshHit hit, sampleDistance, NavMesh.AllAreas))
            {
                continue;
            }

            //建物と重なっていないかの確認
            Vector3 checkPos = hit.position + Vector3.up * (checkRadius + 0.1f);
            if (Physics.CheckSphere(checkPos, checkRadius, buildingMask))
            {
                continue;
            }

            currentNpc = Instantiate(npcPrefab, hit.position, point.rotation, transform);
            lastIndex = index;

            //寿命を管理するスクリプトを付けて、必要な情報を渡す
            NPCLifeTime life = currentNpc.AddComponent<NPCLifeTime>();
            life.Init(player, lifeTime, rescueDistance);

            //生成したNPCに、プレイヤーとゴール地点を渡す
            FollowPlayer follow = currentNpc.GetComponent<FollowPlayer>();
            if (follow != null)
            {
                follow.Init(player, goalPoint);
            }

            AddMiniMapRipple(currentNpc);
            return;
        }
    }

    //NPCが出現した際に、ミニマップで生体反応のレーダーを出す
    private void AddMiniMapRipple(GameObject npc)
    {
        if(miniMapRipplePrefab == null)
        {
            return;
        }

        GameObject ripple = Instantiate(miniMapRipplePrefab, npc.transform);
        ripple.transform.localPosition = Vector3.up * iconHegiht;
    }

    //選択中だけ、Sceneビューに枠を表示する
    private void OnDrawGizmosSelected()
    {
        if (!showPoints || spawnPoints == null)
        {
            return;
        }

        Gizmos.color = Color.green;
        foreach (Transform point in spawnPoints)
        {
            if(point == null)
            {
                continue;
            }

            Gizmos.DrawWireCube(Vector3.zero, new Vector3(1.0f, 0.1f, 1.0f));
        }

        
    }


}
