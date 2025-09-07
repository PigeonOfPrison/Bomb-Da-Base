using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerWallJumpState : PlayerAirState
{

    public PlayerWallJumpState(Player _player, PlayerStateMachine _stateMachine, string animName) : base(_player, _stateMachine, animName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if(player.dust != null) player.dust.Play();

        int wallDirection = 0;
        if (player.IsWallDetectedOnSide(1)) wallDirection = 1;
        else if (player.IsWallDetectedOnSide(-1)) wallDirection = -1;

        int jumpDirection = -wallDirection;
        // The x-input instead of jumpdirection has made the problem much better but 
        // the character still faces the opp direction sometimes.
        // the problem might be that the flip is not functioning properly for this.
        // perhaps i need to update the wall slide sprite to face the opp direction.

        player.StartCoroutine(BusyFor(stats.wallJumpLock));

        player.SetFacingDirection((int) -xInput);
        player.Flip();
        player.SetVelocity(stats.wallJumpForce * jumpDirection, stats.jumpForce);
    }

    public override void Update()
    {
        base.Update();
        if (player.IsGrounded())
        {
            stateMachine.ChangeState(stateMachine.idleState);
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
}
