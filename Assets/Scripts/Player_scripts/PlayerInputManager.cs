using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour, IInputManager
{
    public static PlayerInputManager Instance;

    public Vector2 moveVector { get; private set; }

    public PlayerActionAsset actions { get; private set; }


    [Header(" Actions ")]
    public static Action jumpPerformed;
    public static Action jumpCanceled;
    public static Action attackPerformed;
    public static Action attackCanceled;
    public static Action dashPerformed;
    public static Action movePerformed;
    public static Action moveCanceled;
    public static Action crouchPerformed;
    public static Action crouchCanceled;
    public static Action escapePerformed;

    public static float attackPerformTime;
    public static float attackCancelTime;
    public static float jumpPerformTime;
    public static float jumpCancelTime;
    public static float crouchPerformTime;
    public static float crouchCancelTime;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void OnEnable()
    {
        SetupInputsOnEnable();
    }

    private void OnDisable()
    {
        SetupInputsOnDisable();
    }

    void Start()
    {
        actions = new PlayerActionAsset();
    }

    private void SetupInputsOnEnable()
    {
        actions ??= new PlayerActionAsset();
        actions.Enable();

        actions.Player.Move.performed += OnMovePerformed;
        actions.Player.Move.canceled += OnMoveCanceled;

        actions.Player.Jump.performed += OnJumpPerformed;
        actions.Player.Jump.canceled += OnJumpCanceled;

        actions.Player.Attack.performed += OnAttackPerformed;
        actions.Player.Attack.canceled += OnAttackCanceled;

        actions.Player.Dash.performed += OnDashPerformed;

        actions.Player.Crouch.performed += OnCrouchPerformed;
        actions.Player.Crouch.canceled += OnCrouchCanceled;

        actions.UI.Escape.performed += OnEscapePerformed;
    }



    private void SetupInputsOnDisable()
    {
        actions.Player.Move.performed -= OnMovePerformed;
        actions.Player.Move.canceled -= OnMoveCanceled;

        actions.Player.Jump.performed -= OnJumpPerformed;
        actions.Player.Jump.canceled -= OnJumpCanceled;

        actions.Player.Attack.performed -= OnAttackPerformed;
        actions.Player.Attack.canceled -= OnAttackCanceled;

        actions.Player.Dash.performed -= OnDashPerformed;

        actions.Player.Crouch.performed -= OnCrouchPerformed;
        actions.Player.Crouch.canceled -= OnCrouchCanceled;
        actions.Disable();
    }


    private void OnAttackPerformed(InputAction.CallbackContext context) => OnAttackPerformed();
    private void OnAttackCanceled(InputAction.CallbackContext context) => OnAttackCanceled();
    private void OnJumpPerformed(InputAction.CallbackContext context) => OnJumpPerformed();
    private void OnJumpCanceled(InputAction.CallbackContext context) => OnJumpCanceled();
    private void OnDashPerformed(InputAction.CallbackContext context) => OnDashPerformed();
    private void OnCrouchPerformed(InputAction.CallbackContext context) => OnCrouchPerformed();
    private void OnCrouchCanceled(InputAction.CallbackContext context) => OnCrouchCanceled();
    private void OnMoveCanceled(InputAction.CallbackContext context) => OnMoveCanceled();
    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
        OnMovePerformed();
    }

    protected void OnMovePerformed()
    {
        movePerformed?.Invoke();
    }
    protected void OnMoveCanceled()
    {
        moveVector = Vector2.zero;
        moveCanceled?.Invoke();
    }

    protected void OnAttackPerformed()
    {
        attackPerformTime = Time.time;
        attackPerformed?.Invoke();
    }

    protected void OnAttackCanceled()
    {
        attackCancelTime = Time.time;
        attackCanceled?.Invoke();
    }

    protected void OnJumpPerformed()
    {
        Player.instance.stats.jumpBufferCounter = Player.instance.stats.jumpBuffer; // reset jumpBufferCounter
        jumpPerformTime = Time.time;
        jumpPerformed?.Invoke();
    }

    protected void OnJumpCanceled()
    {
        jumpCancelTime = Time.time;
        jumpCanceled?.Invoke();
    }

    protected void OnDashPerformed()
    {
        dashPerformed?.Invoke();
    }

    protected void OnCrouchPerformed()
    {
        crouchPerformTime = Time.time;
        crouchPerformed?.Invoke();
    }

    protected void OnCrouchCanceled()
    {
        crouchCancelTime = Time.time;
        crouchCanceled?.Invoke();
    }

    private void OnEscapePerformed(InputAction.CallbackContext context)
    {
        escapePerformed?.Invoke();
    }
}
