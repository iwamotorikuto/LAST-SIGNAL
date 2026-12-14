using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TextFade : MonoBehaviour
{
    //文字
    [SerializeField] private CanvasGroup textGroup;

    //フェードにかける時間
    [SerializeField] private float fadeTime = 1.0f;

    //表示してから消えるまでの待ち時間
    [SerializeField] private float showTime = 5.0f;

    void Start()
    {
        //最初は文字を見えなくしておく
        textGroup.alpha = 0.0f;
    }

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

    //表示→5秒間待つ→消えるを続けて行う
    public IEnumerator FadeInOut()
    {
        yield return FadeIn();
        yield return new WaitForSeconds(showTime);
        yield return FadeOut();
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
            textGroup.alpha = Mathf.Lerp(from, to, t);

            //1フレーム待つ
            yield return null;
        }

        //ずれずに合わせる
        textGroup.alpha = to;
    }
}

