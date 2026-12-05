using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class RescueGauge : MonoBehaviour
{
    [SerializeField] private GameObject view;    //表示と非表示を切り替える見た目の親
    [SerializeField] private Image ringFill;     //緑のリング
    [SerializeField] private TMP_Text countText; //中央の数字

    void Start()
    {
        view.SetActive(false);
    }

    //表示する
    public void Show()
    {
        view.SetActive(true);
    }

    //非表示にする
    public void Hide()
    {
        view.SetActive(false);
    }

    //見た目の更新
    public void SetGauge(float rate, float remainSeconds)
    {
        ringFill.fillAmount = rate;
        countText.text = (Mathf.Ceil(remainSeconds * 10.0f) / 10.0f).ToString("F1");
    }
}
