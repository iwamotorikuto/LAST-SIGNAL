using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugItemLife : MonoBehaviour
{
    private float spawnTime;
    private void Awake() { spawnTime = Time.time; }
    private void OnDisable() { Debug.Log($"{name} が無効化 {Time.time - spawnTime:F1}秒後 / pos={transform.position}"); }
    private void OnDestroy() { Debug.Log($"{name} が破棄 {Time.time - spawnTime:F1}秒後 / pos={transform.position}"); }
}