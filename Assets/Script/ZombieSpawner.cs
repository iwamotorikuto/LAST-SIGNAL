using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawner : MonoBehaviour
{

    [Header("参照")]
    [SerializeField] private GameObject zombiePrefab;   //ゾンビのプレハブ
    [SerializeField] private Transform player;          //プレイヤー

    [Header("スポーン地点")]
    [SerializeField] private Transform[] spawnPoints;              //屋外のスポーンの位置
    [SerializeField] private float minDistanceFromPlayer = 20;     //プレイヤーの地点では出現させない
    [SerializeField] private float randomOffset = 3.0f;            //地点からのランダムなずれ
    [SerializeField] private int maxTry = 10;                      //地点選びを何回やり直すか
    [SerializeField] private float sampleDistance = 2.0f;          //NavMeshを探す距離

    [Header("建物")]
    [SerializeField] private LayerMask buildingMask;   //建物のレイヤー
    [SerializeField] private float checkRadius = 0.5f; //建物からどのくらい離すか

    [Header("数の制限")]
    [SerializeField] private int maxZombieCount = 15;  //同時に出現させるゾンビの最大数
    [SerializeField] private int firstSpawnCount = 10; //開始時に出す数

    [Header("スポーン間隔")]
    [SerializeField] private float spawnInterval = 5.0f; //何秒おきにスポーン

    [Header("デバック")]
    [SerializeField] private bool showPoints = true;     //Sceneビューに範囲を表示する

    private float spawnTimer;      //経過時間
    private List<GameObject> zombies = new List<GameObject>();  //今のいるゾンビのリスト


    void Start()
    {
        if (!CanSpawn())
        {
            return;
        }

        //開始時にまとめて出す
        for(int i = 0; i < firstSpawnCount; i++)
        {
            if (zombies.Count >= maxZombieCount)
            {
                break;
            }
            SpawnOne();
        }
    }

    void Update()
    {
        if (!CanSpawn())
        {
            return;
        }

        //倒されて消えたゾンビをリストから外す
        zombies.RemoveAll(zombie => zombie == null);

        //上限数に達していたら出さないようにする
        if(zombies.Count >= maxZombieCount)
        {
            spawnTimer = 0.0f;
            return;
        }

        //時間を数えて、間隔が来たらスポーンする
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0.0f;
            SpawnOne();
        }
    }

    private bool CanSpawn()
    {
        return zombiePrefab != null && player != null && spawnPoints != null && spawnPoints.Length > 0;
    }

    private void SpawnOne()
    {
        for (int i = 0; i < maxTry; i++)
        {
            //固定の地点の中からランダムで1つ選ぶ
            int index = Random.Range(0, spawnPoints.Length);
            Transform point = spawnPoints[index];
            if (point == null)
            {
                continue;
            }

            //地点の周りでランダムでずらす
            Vector2 offset = Random.insideUnitCircle * randomOffset;
            Vector3 candidate = point.position + new Vector3(offset.x, offset.y);

            //プレイヤーに近い地点では出現させない
            if (Vector3.Distance(point.position, player.position) < minDistanceFromPlayer)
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

            //向きはランダムにして生成してリスト化
            Quaternion rot = Quaternion.Euler(0.0f, Random.Range(0.0f, 360.0f), 0.0f);
            GameObject zombie = Instantiate(zombiePrefab, hit.position, rot, transform);
            zombies.Add(zombie);
            return;
        }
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
            if (point == null)
            {
                continue;
            }

            Gizmos.DrawWireCube(Vector3.zero, new Vector3(1.0f, 0.1f, 1.0f));
        }

    }

}

