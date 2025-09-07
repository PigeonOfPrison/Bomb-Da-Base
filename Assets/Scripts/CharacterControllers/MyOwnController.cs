using UnityEngine;
using System.Collections;

public struct Timers
{
    public float lastOnGroundTime;
    public float lastOnWallTime;
    public float wallJumpStartTime;
    public float lastJumpPressedTime;
    public float lastDashPressedTime;


    public void UpdateTimers(float deltaTime)
    {
        lastOnGroundTime -= deltaTime;
        lastOnWallTime -= deltaTime;
    }
}

public struct Checks
{
    public bool isFacingRight;
    public bool isJumping;
    public bool IsWallJumping;
    public bool IsDashing;
    public bool IsSliding;

    public bool isJumpCut;
    public bool isFalling;

    public bool isDashAttacking;
    public bool isDashRefilling;
}

public class MyOwnController2D
{
    private PlayerData2 data;
    public Rigidbody2D Rb { get; private set; }
    private Checks check;
    private Timers timer;
    private Vector2 movement;

    [Header("Checks")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private Vector2 groundCheckSize = new(0.49f, 0.03f);

    [Space(5)]
    [SerializeField] private Transform fronttWallCheckPoint;
    [SerializeField] private Transform backWallCheckPoint;
    [SerializeField] private Vector2 wallCheckSize = new(0.5f, 0.1f);

    [Header("Layers and Tags")]
    [SerializeField] private LayerMask groundLayer;


    private void Awake()
    {
        Rb.GetComponent<Rigidbody2D>();
        SetGravityScale(data.gravityScale);
    }

    public void SetInput(Vector2 move, bool jumpPressed, bool jumpHeld, bool dashPressed)
    {
        movement = move;
    }

    private void SetGravityScale(float gravityScale)
    {
        
    }

    private void CheckCollision()
    {

    }

    public void HandleRun()
    {

    }

    public void HandleJump()
    {

    }

    public void HandleDoubleJump()
    {

    }

    public void HandleFall()
    {

    }

    public void HandleSlide()
    {

    }

    public void HandleWallCling()
    {

    }

    public void HandleWallJump()
    {

    }

    public void HandleDash()
    {

    }

    public void HandleDashJump()
    {

    }

    public void CanJump()
    {

    }

    public void CanDoubleJump()
    {

    }

    public void CanWallJump()
    {

    }

    public void CanDash()
    {

    }

    public void CanRun()
    {

    }

    public void CanWallCling()
    {
        
    }
}