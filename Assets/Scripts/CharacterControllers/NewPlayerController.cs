using System;
using UnityEngine;
// By - Tarodev
    
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class NewPlayerController : MonoBehaviour, IPlayerController
{
    [SerializeField] private ScriptableStats _stats;

    private Rigidbody2D _rb;
    private CapsuleCollider2D _col;
    private FrameInput _frameInput;
    private Vector2 _frameVelocity;
    private bool _cachedQueryStartInColliders;

    #region Interface

    public Vector2 FrameInput => _frameInput.Move;
    public event Action<bool, float> GroundedChanged;
    public event Action Jumped;

    #endregion

    private float _time;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();

        _cachedQueryStartInColliders = Physics2D.queriesStartInColliders;
    }

    public void UpdateTime(float newTime)
    {
         _time = newTime;
    }

    public void SetInput(Vector2 moveDirection, bool jumpPressed, bool jumpHeld)
    {

        _frameInput.Move = moveDirection;
        _frameInput.JumpHeld = jumpHeld;
        _frameInput.JumpDown = jumpPressed;

            // if (_stats.SnapInput)
            // {
            //     _frameInput.Move.x = Mathf.Abs(moveDirection.x) < _stats.HorizontalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.x);
            //     _frameInput.Move.y = Mathf.Abs(moveDirection.y) < _stats.VerticalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.y);
            // }


        if (jumpPressed)
        {
             _jumpToConsume = true;
             _timeJumpWasPressed = _time;
        }
    }

        // private void FixedUpdate()
        // {
        //     CheckCollisions();

        //     HandleJump();
        //     HandleDirection();
        //     HandleGravity();

        //     ApplyMovement();
        // }

    #region Collisions

    private float _frameLeftGrounded = float.MinValue;
    private bool _grounded;

    public void CheckCollisions()
    {
        Physics2D.queriesStartInColliders = false;

            // Ground and Ceiling
        bool groundHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.down, _stats.GrounderDistance, ~_stats.PlayerLayer);
        bool ceilingHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.up, _stats.GrounderDistance, ~_stats.PlayerLayer);

        // Hit a Ceiling
        if (ceilingHit) _frameVelocity.y = Mathf.Min(0, _frameVelocity.y);

        // Landed on the Ground
        if (!_grounded && groundHit)
        {
            _grounded = true;
            _coyoteUsable = true;
            _bufferedJumpUsable = true;
            _endedJumpEarly = false;
            GroundedChanged?.Invoke(true, Mathf.Abs(_frameVelocity.y));
        }
        // Left the Ground
        else if (_grounded && !groundHit)
        {
            _grounded = false;
            _frameLeftGrounded = _time;
            GroundedChanged?.Invoke(false, 0);
        }

        Physics2D.queriesStartInColliders = _cachedQueryStartInColliders;
    }

    #endregion


    #region Jumping

    private bool _jumpToConsume;
    private bool _bufferedJumpUsable;
    private bool _endedJumpEarly;
    private bool _coyoteUsable;
    private float _timeJumpWasPressed;

    private bool HasBufferedJump => _bufferedJumpUsable && _time < _timeJumpWasPressed + _stats.JumpBuffer;
    private bool CanUseCoyote => _coyoteUsable && !_grounded && _time < _frameLeftGrounded + _stats.CoyoteTime;

    public void HandleJump()
    {
        if (!_endedJumpEarly && !_grounded && !_frameInput.JumpHeld && _rb.linearVelocity.y > 0) _endedJumpEarly = true;

        if (!_jumpToConsume && !HasBufferedJump) return;

        if (_grounded || CanUseCoyote) ExecuteJump();

        _jumpToConsume = false;
    }

    private void ExecuteJump()
    {
        _endedJumpEarly = false;
        _timeJumpWasPressed = 0;
        _bufferedJumpUsable = false;
        _coyoteUsable = false;
        _frameVelocity.y = _stats.JumpPower;

        Jumped?.Invoke();
    }

    #endregion

    #region Horizontal

    private bool _facingRight = true;

    public void HandleDirection()
    {
        if (_frameInput.Move.x == 0)
        {
            var deceleration = _grounded ? _stats.GroundDeceleration : _stats.AirDeceleration;
            _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, 0, deceleration * Time.fixedDeltaTime);
        }
        else
        {
            _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, _frameInput.Move.x * _stats.MaxSpeed, _stats.Acceleration * Time.fixedDeltaTime);

            if (_frameInput.Move.x > 0 && !_facingRight)
                Flip();
            else if (_frameInput.Move.x < 0 && _facingRight)
                Flip();
        }
    }

    private void Flip()
    {
        _facingRight = !_facingRight;

        Vector3 theScale = transform.localScale;
        theScale.x *= -1;

        transform.localScale = theScale;

    }

    #endregion

    #region Gravity

    public void HandleGravity()
    {
        if (_grounded && _frameVelocity.y <= 0f)
        {
            _frameVelocity.y = _stats.GroundingForce;
        }
        else
        {
            var inAirGravity = _stats.FallAcceleration;
            if (_endedJumpEarly && _frameVelocity.y > 0) inAirGravity *= _stats.JumpEndEarlyGravityModifier;
            _frameVelocity.y = Mathf.MoveTowards(_frameVelocity.y, -_stats.MaxFallSpeed, inAirGravity * Time.fixedDeltaTime);
        }
    }

    #endregion

    #region Query Character State

    public bool IsGrounded => _grounded;
    public Vector2 Velocity => _frameVelocity;
    public bool IsJumping => !_grounded && _frameVelocity.y > 0;
    public bool IsFalling => !_grounded && _frameVelocity.y < 0;
    public float TimeSinceGrounded => _time - _frameLeftGrounded;
    public bool SnapInput => _stats.SnapInput;
    public float HorizontalDeadZoneThreshold => _stats.HorizontalDeadZoneThreshold;
    public float VerticalDeadZoneThreshold => _stats.VerticalDeadZoneThreshold;

        #endregion


    public void ApplyMovement() => _rb.linearVelocity = _frameVelocity;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_stats == null) Debug.LogWarning("Please assign a ScriptableStats asset to the Player Controller's Stats slot", this);
    }
#endif
}


public struct FrameInput
{
    public bool JumpDown;
    public bool JumpHeld;
    public Vector2 Move;
}

public interface IPlayerController
{
    public event Action<bool, float> GroundedChanged;

    public event Action Jumped;
    public Vector2 FrameInput { get; }
}
