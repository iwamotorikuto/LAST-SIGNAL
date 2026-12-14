using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class OperationGuide : MonoBehaviour
{
    [SerializeField] private GameObject controlPanel;

    private static OperationGuide instance;

    private bool isOpen;

    private void Start()
    {
        controlPanel.SetActive(false);
    }

    private void Update()
    {
        bool pressed = false;

        if (Keyboard.current != null)
        {
            pressed = Keyboard.current.f1Key.wasPressedThisFrame;
        }

        if (Gamepad.current != null)
        {
            pressed |= Gamepad.current.selectButton.wasPressedThisFrame;
        }

        if (pressed)
        {
            ToggleGuide();
        }
    }

    private void ToggleGuide()
    {
        isOpen = !isOpen;

        controlPanel.SetActive(isOpen);

        if (isOpen)
        {
            Time.timeScale = 0f;

            SEManager.Instance.IsSEPaused = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f;

            SEManager.Instance.IsSEPaused = false;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}