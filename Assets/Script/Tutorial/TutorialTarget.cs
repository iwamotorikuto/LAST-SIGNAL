using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ゾンビに見立てた木の板(的)
public class TutorialTarget : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;   // 色を変える対象(空なら子から自動取得)
    [SerializeField] private Color hitColor = Color.red; // 当たったときの色
    [SerializeField] private float flashTime = 0.2f;     // 光っている時間

    private Color defaultColor;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }
        defaultColor = targetRenderer.material.color;
    }

    // TutorialManagerから「当たった」と呼ばれる
    public void OnHit()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        targetRenderer.material.color = hitColor;
        yield return new WaitForSeconds(flashTime);
        targetRenderer.material.color = defaultColor;
        flashCoroutine = null;
    }
}
