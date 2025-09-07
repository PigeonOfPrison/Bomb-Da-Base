using UnityEngine;

public class PlayerCrouchState : PlayerGroundedState
{
    public PlayerCrouchState(Player _player, PlayerStateMachine _stateMachine, string _animName) : base(_player, _stateMachine, _animName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        Subscribe();
        if (xInput != 0 && !IsCeilingDetected())
        {

        }
        Move();
    }

    public override void Exit()
    {
        base.Exit();
    }

    private void Move()
    {
        if (!player.canMove)
            return;

        player.SetVelocity(xInput * stats.crouchMoveSpeed, rb.linearVelocity.y);
    }

    private void Subscribe()
    {
        PlayerInputManager.crouchCanceled += OnCrouchCancel;
    }

    private void OnCrouchCancel()
    {
        
    }

    private bool IsCeilingDetected() => Physics2D.BoxCast(player.transform.position, stats.ceilCheckBoxSize, 0, player.transform.up, stats.ceilCastDistance, stats.whatIsCeil);

}