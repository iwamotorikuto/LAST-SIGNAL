using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("--- 移動設定 ---")]
    [SerializeField] private float walkSpeed = 3.0f;
    [SerializeField] private float runSpeed = 6.0f;
    [SerializeField] private float crouchSpeed = 1.5f;
    [SerializeField] private float aimSpeed = 1.5f;
    [SerializeField] private float strafeSpeed = 2.0f;
    [SerializeField] private float gravity = -9.0f;
    [SerializeField] private float jumpHeight = 3.0f;
    [SerializeField] private float rotateSpeed = 100.0f;
    private PlayerStats stats;
    private CharacterController controller;
    private PlayerRescueOperation rescueOperation;
    private Vector3 velocity;
    private bool wasGrounded;
    private bool wasMoving;
    private bool wasRunning;
    private bool wasCrouching;

    [SerializeField] private float footstepInterval = 0.5f;
    private float footstepTimer;
    public float MoveX { get; private set; }
    public float MoveZ { get; private set; }
    public bool IsAiming { get; private set; }
    public bool IsCrouching { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsMoving { get; private set; }
    public bool IsStrafing { get; private set; }

    
    public GameObject Cube1;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        stats = GetComponent<PlayerStats>();
        rescueOperation = GetComponent<PlayerRescueOperation>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // Update の先頭で
        if (stats != null && stats.IsDead)return;

        if (rescueOperation != null && rescueOperation.IsBusy)
        {
            return;
        }

        //HandleStrafing();
        RotateToCamera();
        HandleMovement();
        HandleSE();
        
    }
    private void HandleSE()
    {
        bool grounded = controller.isGrounded;

        // 着地
        if (!wasGrounded && grounded)
        {
            SEManager.Instance?.PlaySE(SEType.PlayerJumpEnd, 0.2f);
        }

        // しゃがみ開始
        if (!wasCrouching && IsCrouching)
        {
            SEManager.Instance?.PlaySE(SEType.PlayerSquat, 0.2f);
        }

        // 足音
        if (grounded && IsMoving)
        {
            footstepTimer += Time.deltaTime;

            float interval =
                IsRunning
                ? footstepInterval * 0.6f
                : footstepInterval;

            if (footstepTimer >= interval)
            {
                footstepTimer = 0f;

                if (IsRunning)
                {
                    SEManager.Instance?.PlaySE(SEType.PlayerDash, 0.2f);
                }
                else
                {
                    SEManager.Instance?.PlaySE(SEType.PlayerWalk, 0.2f);
                }
            }
        }
        else
        {
            footstepTimer = 0f;
        }

        wasGrounded = grounded;
        wasCrouching = IsCrouching;
    }
    private void RotateToCamera()
    {
        if (!IsAiming) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 lookDir = cam.transform.forward;

        lookDir.y = 0f;

        if (lookDir.sqrMagnitude <= 0.01f)
            return;

        Quaternion targetRot =
            Quaternion.LookRotation(lookDir);

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRot,
                10f * Time.deltaTime);
    }
    private void HandleMovement()
    {
        float moveX = 0f;
        float moveZ = 0f;

        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveZ -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveZ += 1f;
        }

        Gamepad pad = Gamepad.current;
        if (pad != null)
        {
            Vector2 leftStick = pad.leftStick.ReadValue();
            if (Mathf.Abs(leftStick.x) > 0.1f) moveX = leftStick.x;
            if (Mathf.Abs(leftStick.y) > 0.1f) moveZ = leftStick.y;
        }

        IsMoving = Mathf.Abs(moveX) > 0.1f || Mathf.Abs(moveZ) > 0.1f;

        bool runRequested = (kb != null && kb.leftShiftKey.isPressed) ||
                            (pad != null && pad.leftStickButton.isPressed);

        // 右クリック長押しでエイム
        IsAiming = (Mouse.current != null && Mouse.current.rightButton.isPressed) ||
                   (pad != null && pad.leftTrigger.isPressed);

        IsCrouching = (kb != null && kb.leftCtrlKey.isPressed) ||
                      (pad != null && pad.buttonEast.isPressed);

        IsRunning = runRequested && IsMoving && !IsAiming && !IsCrouching && !IsStrafing;

        float currentSpeed = walkSpeed;
        if (IsAiming) currentSpeed = aimSpeed;
        else if (IsCrouching) currentSpeed = crouchSpeed;
        else if (IsStrafing) currentSpeed = strafeSpeed;
        else if (IsRunning) currentSpeed = runSpeed;

        Vector3 move = Vector3.zero;
        if (IsMoving)
        {
            move = (transform.right * moveX + transform.forward * moveZ).normalized;
        }

       
        float lookDeltaX = 0f;
        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            // マウスの急激な暴走を防ぐため、一瞬の移動量に上限（-50 〜 50）を設ける
            float rawDeltaX = mouse.delta.x.ReadValue();
            lookDeltaX = Mathf.Clamp(rawDeltaX, -50f, 50f) * 0.1f;
        }

        MoveX = moveX;
        MoveZ = moveZ;

        if (pad != null)
        {
            Vector2 rightStick = pad.rightStick.ReadValue();
            if (Mathf.Abs(rightStick.x) > 0.1f)
            {
                lookDeltaX += rightStick.x * 2.5f;
            }
        }

        // 回転処理
        if (Mathf.Abs(lookDeltaX) > 0.001f)
        {
            transform.RotateAround(transform.position, Vector3.up, lookDeltaX * rotateSpeed * Time.deltaTime);
        }

        // 平面方向の移動を適用
        controller.Move(move * currentSpeed * Time.deltaTime);

        // ジャンプ処理
        // Move の前に接地判定を確定させる
        bool isGrounded = controller.isGrounded;

        // 接地中は落下速度をリセット
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        // 重力の適用
        velocity.y += gravity * Time.deltaTime;

        Vector3 finalMove = move * currentSpeed + velocity;
        controller.Move(velocity * Time.deltaTime);
    }

    //private void HandleStrafing()
    //{
    //    Keyboard kb = Keyboard.current;
    //    Gamepad pad = Gamepad.current;

    //    IsStrafing = (kb != null && kb.iKey.isPressed) ||
    //                 (pad != null && pad.buttonNorth.isPressed);
    //}

  
}