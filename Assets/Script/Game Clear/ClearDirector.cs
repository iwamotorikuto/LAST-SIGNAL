using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearDirector : MonoBehaviour
{
    //画面の暗転・明転
    [SerializeField] private ClearFadeController clearFadeController;

    //カメラの切り替え
    [SerializeField] private CameraSwitcher cameraSwitcher;

    //引きの動き
    [SerializeField] private PullBackCamera pullBackCamera;

    //車が止まってから暗転を始めるまでの秒数
    [SerializeField] private float waitBeforeFade = 1.0f;

    //明暗してから引きが始まるまでの秒数
    [SerializeField] private float waitBeforePull = 0.5f;

    //到着時に呼ぶ
    public void StartClear()
    {
        StartCoroutine(ClearSequence());
    }

    private IEnumerator ClearSequence()
    {
        //車が止まった余韻
        yield return new WaitForSeconds(waitBeforeFade);

        //暗転
        yield return StartCoroutine(clearFadeController.FadeIn());

        //画面が真っ暗な間にカメラを切り替える
        cameraSwitcher.SwitchToClearCamera();

        //明転
        yield return StartCoroutine(clearFadeController.FadeOut());

        //少し間を置いてから、引きを始める
        yield return new WaitForSeconds(waitBeforePull);
        pullBackCamera.StartPullBack();
    }
}
