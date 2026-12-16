using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ToggleSwitch : MonoBehaviour
{
    [SerializeField] Toggle toggle;
    [SerializeField] Image track;               //土台
    [SerializeField] RectTransform knob;        //丸いつまみ
    [SerializeField] TMP_Text label;            //ON / OFF の文字
    [SerializeField] float knobOffset = 18.0f;  //つまみが、中心から左右に動く量
    [SerializeField] Color onColor = new Color(0.2f, 0.8f, 0.9f);
    [SerializeField] Color offColor = new Color(0.25f, 0.25f, 0.25f);
    [SerializeField] float speed = 15.0f;       //動く速さ

    void Update()
    {
        bool isOn = toggle.isOn;

        //ポーズ中でも動くように、unscaledの時間を使う
        float t = Time.unscaledDeltaTime * speed;

        //つまみを左右にスライドさせる　
        Vector2 pos = knob.anchoredPosition;
        pos.x = Mathf.Lerp(pos.x, isOn ? knobOffset : -knobOffset, t);
        knob.anchoredPosition = pos;

        //土台の色を滑らかに変える
        track.color = Color.Lerp(track.color, isOn ? onColor : offColor, t);

        label.text = isOn ? "ON" : "OFF";
    }
}
