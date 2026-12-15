using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomItem : MonoBehaviour
{
    [Header("弾薬")]
    [SerializeField] private GameObject ammoPrefab;
    [SerializeField] private Transform[] ammoSpawnPoints;
    [SerializeField] private int ammoSpawnCount = 6;

    [Header("包帯")]
    [SerializeField] private GameObject bandagePrefab;
    [SerializeField] private Transform[] bandageSpawnPoints;
    [SerializeField] private int bandageSpawnCount = 4;

    private void Start()
    {
        SpawnItems(
            ammoPrefab,
            ammoSpawnPoints,
            ammoSpawnCount);

        SpawnItems(
            bandagePrefab,
            bandageSpawnPoints,
            bandageSpawnCount);
    }
    //private void SpawnItems(
    //GameObject prefab,
    //Transform[] spawnPoints,
    //int spawnCount)
    //{
    //    if (prefab == null || spawnPoints.Length == 0)
    //        return;

    //    List<Transform> availablePoints =
    //        new List<Transform>(spawnPoints);

    //    spawnCount = Mathf.Min(
    //        spawnCount,
    //        availablePoints.Count);

    //    for (int i = 0; i < spawnCount; i++)
    //    {
    //        int randomIndex =
    //            Random.Range(0, availablePoints.Count);

    //        Transform point =
    //            availablePoints[randomIndex];

    //        Vector3 spawnPos = point.position;

    //        RaycastHit hit;

    //        if (Physics.Raycast(
    //                point.position + Vector3.up * 10f,
    //                Vector3.down,
    //                out hit,
    //                30f))
    //        {
    //            spawnPos = hit.point + Vector3.up * 0.15f;
    //        }

    //        GameObject item =
    //            Instantiate(
    //                prefab,
    //                spawnPos,
    //                point.rotation);

    //        Debug.Log("Item spawned: " + item.name);

    //        availablePoints.RemoveAt(randomIndex);
    //    }
    //}
    private void SpawnItems(
        GameObject prefab,
        Transform[] spawnPoints,
        int spawnCount)
    {
        if (prefab == null || spawnPoints.Length == 0)
            return;

        List<Transform> availablePoints =
            new List<Transform>(spawnPoints);

        spawnCount = Mathf.Min(
            spawnCount,
            availablePoints.Count);

        for (int i = 0; i < spawnCount; i++)
        {
            int randomIndex =
                Random.Range(0, availablePoints.Count);

            Transform point =
                availablePoints[randomIndex];

            Instantiate(
                prefab,
                point.position,
                point.rotation);

            //スポーン出来たか確認するためのログ
            if (prefab != null)
            {
                Debug.Log("Item spawned: " + prefab.name);
            }

            availablePoints.RemoveAt(randomIndex);
        }
    }
}
