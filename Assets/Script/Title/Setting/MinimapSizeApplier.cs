using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinimapSizeApplier : MonoBehaviour
{
    [SerializeField] RectTransform minimapWindow;
    [SerializeField] float[] sizes = { 200.0f, 400.0f, 600.0f };

    private int currentSize = -1;

    void Update()
    {
        int index = Mathf.Clamp(SettingManager.GetMinimapSize(), 0, sizes.Length - 1);
        if (index == currentSize)
        {
            return;
        }

        currentSize = index;

        //アンカーの種類に関係なく、幅と高さを指定する
        minimapWindow.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sizes[index]);
        minimapWindow.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, sizes[index]);
    }
}
