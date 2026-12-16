using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderValueLabel : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] TMP_Text valueText;
    [SerializeField] float scale = 10.0f;
    [SerializeField] string format = "0.0"; //表示の形(0.0→5.0)

    private float lastValue = float.NaN;

    void Update()
    {
        //値が変わった時だけ、文字を作り直す
        if(slider.value == lastValue)
        {
            return;
        }

        lastValue = slider.value;
        valueText.text = (slider.value / scale).ToString(format);
    }
}
