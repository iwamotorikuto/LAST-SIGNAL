using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearFadeController : MonoBehaviour
{
    //画面全体を覆う黒い画像
    [SerializeField] private CanvasGroup fadeGroup;

    //フェードにかける時間
    [SerializeField] private float fadeTime = 1.0f;

    //暗転する
    public IEnumerator FadeIn()
    {
        yield return Fade(0.0f, 1.0f);
    }

    //明暗する
    public IEnumerator FadeOut()
    {
        yield return Fade(1.0f, 0.0f);
    }

    //フェード処理
    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0.0f;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;

            //進み具合
            float t = Mathf.Clamp01(elapsed / fadeTime);
            fadeGroup.alpha = Mathf.Lerp(from, to, t);

            //1フレーム待つ
            yield return null;
        }

        //ずれずに合わせる
        fadeGroup.alpha = to;
    }
}
