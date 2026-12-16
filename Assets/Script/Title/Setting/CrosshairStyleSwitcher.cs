using System.Collections;
using System.Collections.Generic;
using UnityEditor.Timeline.Actions;
using UnityEngine;

public class CrosshairStyleSwitcher : MonoBehaviour
{
    [SerializeField] GameObject dotStyle;   //点の照準点
    [SerializeField] GameObject crossStyle; //十字の照準点

    private int currentStyle = -1;

    //照準点が表示されたときに設定を合わせる
    private void OnEnable()
    {
        Apply();
    }

    //表示中に設定が変わった時
    private void Update()
    {
        if (SettingManager.GetCrosshairStyle() != currentStyle)
        {
            Apply();
        }
    }

    private void Apply()
    {
        currentStyle = SettingManager.GetCrosshairStyle();

        //0なら点、1なら十字を表示
        dotStyle.SetActive(currentStyle == 0);
        crossStyle.SetActive(currentStyle == 1);
    }
}
