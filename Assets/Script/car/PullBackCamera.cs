using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PullBackCamera : MonoBehaviour
{
    //後ろに下がる距離
    [SerializeField] private float pullDistance = 3.0f;

    [SerializeField] private float pullTime = 2.0f;

    //下がり終わった時の処理
    [SerializeField] private UnityEvent onPullFinished;

    //引きの動きを開始
    public void StartPullBack()
    {
        StartCoroutine(PullBack());
    }

    private IEnumerator PullBack()
    {
        //開始位置と後ろに下がった時の終了位置
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos - transform.forward * pullDistance;

        float elapsed = 0.0f;

        while (elapsed < pullTime)
        {
            elapsed += Time.deltaTime;

            //進み具合(0～1)
            float t = Mathf.Clamp01(elapsed / pullTime);

            //動き出しと止まり際をゆっくりにする
            transform.position = Vector3.Lerp(startPos, endPos, Mathf.SmoothStep(0.0f, 1.0f, t));

            //1フレームだけ待つ
            yield return null;
        }

        //ずれることなくぴったりで止める
        transform.position = endPos;

        //下がり終わったのを通知
        onPullFinished.Invoke();
    }
}
