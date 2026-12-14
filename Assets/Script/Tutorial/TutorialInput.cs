using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

//蘇生の時に押せるボタン
public enum TutorialButton
{
    E,
    F
}

//チュートリアル用の入力判定をまとめたクラス
public static class TutorialInput
{
    private const float StickDeadZone = 0.2f; //スティックの傾き

    //歩く入力をしているか
    public static bool IsMoveing()
    {
        Gamepad pad = Gamepad.current;
        if (pad == null) return false;
        return pad.leftStick.ReadValue().magnitude > StickDeadZone;
    }

    //視点を動かした量
    public static float LookDelta()
    {
        Gamepad pad = Gamepad.current;
        if (pad == null) return 0.0f;

        float amount = pad.rightStick.ReadValue().magnitude;
        if (amount < StickDeadZone) return 0.0f;
        return amount * 10.0f;
    }

    // 銃を構えているか(右クリック押しっぱなし)
    public static bool IsAiming()
    {
        Gamepad pad = Gamepad.current;
        if (pad == null) return false;
        return pad.leftTrigger.isPressed;
    }

    // 撃った瞬間か(左クリックを押したフレーム)
    public static bool FirePressed()
    {
        Gamepad pad = Gamepad.current;
        if (pad == null) return false;
        return pad.rightTrigger.wasPressedThisFrame;
    }

    // 指定ボタンを押した瞬間か
    public static bool WasPressed(TutorialButton button)
    {
        Gamepad pad = Gamepad.current;
        if (pad == null) return false;
        switch (button)
        {
            case TutorialButton.E: return pad.buttonEast.wasPressedThisFrame;
            case TutorialButton.F: return pad.buttonSouth.wasPressedThisFrame;
        }
        return false;
    }
}                   
