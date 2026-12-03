using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class ClearResultUI : MonoBehaviour
{
    [Header("背景")]
    [SerializeField] private CanvasGroup backgroundGroup;
    [SerializeField] private float backgroundAlpha = 0.6f;
    [SerializeField] private float backgroundFadeTime = 1.0f;

    [Header("MISSION CREAR")]
    [SerializeField] private CanvasGroup missionClearGroup;
    [SerializeField] private float missionClearDelay = 0.5f;
    [SerializeField] private float missionClearFadeTime = 1.0f;

    [Header("撃破数")]
    [SerializeField] private CanvasGroup killCountGroup;
    [SerializeField] private TextMeshProUGUI killCountText;
    [SerializeField] private float killCountFadeTime = 0.5f;
    [SerializeField] private float countUpTime = 1.5f;

    [Header("ボタン")]
    [SerializeField] private CanvasGroup buttonGroup;
    [SerializeField] private GameObject firstSelectedButton;
    [SerializeField] private float buttonFadeTime = 0.5f;
    [SerializeField] private string titleSceneName = "TitleScene";

    //各表示の間の秒数
    [SerializeField] private float intervalTime = 1.0f;

    //引きが終わった時に呼ぶ
    public void Show()
    {
        StartCoroutine(ShowSequence());
    }

    private IEnumerator ShowSequence()
    {
        //撃破数は0から始める
        SetKillText(0);

        //背景を灰色にしてから始める
        StartCoroutine(FadeGroup(backgroundGroup, 0.0f, backgroundAlpha, backgroundFadeTime));


        //背景が変わり始めてから、少し遅れてから文字を出す
        yield return new WaitForSeconds(missionClearDelay);
        yield return StartCoroutine(FadeGroup(missionClearGroup, 0.0f, 1.0f, missionClearFadeTime));
        yield return new WaitForSeconds(intervalTime);

        //撃破数を出して、カウントアップをする
        yield return StartCoroutine(FadeGroup(killCountGroup, 0.0f, 1.0f, killCountFadeTime));
        yield return StartCoroutine(CountUp(GetKillCount()));
        yield return new WaitForSeconds(intervalTime);

        //ボタンを出して、押せる状態にする
        yield return StartCoroutine(FadeGroup(buttonGroup, 0.0f, 1.0f, buttonFadeTime));
        EnableButtons();
    }

    //撃破数を取得
    private int GetKillCount()
    {
        if (GameRecord.Instance == null) return 0;
        return GameRecord.Instance.KillCount;
    }

    //0から目標の数までカウントアップする
    private IEnumerator CountUp(int target)
    {
        float elapsed = 0.0f;

        while (elapsed < countUpTime)
        {
            elapsed += Time.deltaTime;

            //進み具合
            float t = Mathf.Clamp01(elapsed / countUpTime);
            int value = Mathf.RoundToInt(Mathf.Lerp(0.0f, target, t));
            SetKillText(value);

            yield return null;
        }

        //目標の数に合わせる
        SetKillText(target);
    }

    //撃破数の文字を更新する
    private void SetKillText(int value)
    {
        killCountText.text = value.ToString();
    }

    //CanvasGroupのアルファ値を変えて表示する
    private IEnumerator FadeGroup(CanvasGroup group, float from, float to, float time)
    {
        float elapsed = 0.0f;

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / time);
            group.alpha = Mathf.Lerp(from, to, t);

            yield return null;
        }

        group.alpha = to;
    }

    //ボタンを押せる状態にして、コントローラーで選択できるようにする
    private void EnableButtons()
    {
        buttonGroup.interactable = true;
        buttonGroup.blocksRaycasts = true;

        //ゲーム中にカーソルを隠している場合に備えて表示する
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        //一度選択を解除し、最初のボタンを選ぶ
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }

    //タイトルボタンから呼ぶ
    public void OnTitle()
    {
        LoadScene(titleSceneName);
    }

    //フェード付きでシーンを移動する
    private void LoadScene(string sceneName)
    {
        //二重で押されないようにする
        buttonGroup.interactable = false;

        if(FadeManager.Instance != null)
        {
            FadeManager.Instance.LoadScene("TitleScene");
        }
        else
        {
            //ゲームシーンから直接再生している時の代わり
            SceneManager.LoadScene("TitleScene");
        }
    }

}
