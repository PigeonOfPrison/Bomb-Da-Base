using UnityEngine;

public class PlayerDoubleJumpState : PlayerAirState
{
    public PlayerDoubleJumpState(Player _player, PlayerStateMachine _stateMachine, string _animName) : base(_player, _stateMachine, _animName)
    {

    }

    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = new Vector2(rb.linearVelocityX, stats.doubleJumpForce);
        player.DisableDoubleJump();

        Debug.Log("Enteres the DoubleJump State");
    }

    public override void Update()
    {
        base.Update();
        if (rb.linearVelocity.y < 0)
            stateMachine.ChangeState(stateMachine.airState);

    }

    public override void Exit()
    {
        base.Exit();
    }
}