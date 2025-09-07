using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerAirState
{
    public PlayerJumpState(Player _player, PlayerStateMachine _stateMachine,  string animName) : base(_player, _stateMachine, animName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if(player.land != null) player.land.Play();

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpForce);

        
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
