using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    //走行中に使っているカメラ
    [SerializeField] private GameObject driveCamera;

    //引きの映像カメラ
    [SerializeField] private GameObject clearCamera;

    //引きのカメラに切り替える
    public void SwitchToClearCamera()
    {
        driveCamera.SetActive(false);
        clearCamera.SetActive(true);
    }
}
