using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    public PlayerWallSlideState(Player _player, PlayerStateMachine _stateMachine, string animName) : base(_player, _stateMachine, animName)
    {
    }

    //int wallDirection;

    public override void Enter()
    {
        base.Enter();
        PlayerInputManager.jumpPerformed += OnJump;
        player.EnableDoubleJump();

        Debug.Log("Enteres the WallSlide State");
    } 

    public override void Update()
    {
        base.Update();
        Slide();
        IfNotOnWall(); // since ISOnWall  didn't make any sense as it is checking 
        LedgeDetection();
    }

    public override void Exit()
    {
        base.Exit();
        PlayerInputManager.jumpPerformed -= OnJump;
    }

    private void OnJump()
    {
        // player.SetFacingDirection(-player.facingDirection);
        // player.Flip();
        stateMachine.ChangeState(stateMachine.wallJumpState);
    }


    private void Slide()
    {
        //player.SetVelocity(xInput, rb.linearVelocity.y * stats.wallSlideSpeed);
        player.SetVelocity(xInput, - stats.wallSlideSpeed);
    }

    private void IfNotOnWall()
    {
        //if (rb.linearVelocity.y == 0 && !isGrabbingLedge || !player.IsWallDetected())
        if(rb.linearVelocity.y == 0 && !isGrabbingLedge || !player.IsWallDetectedOnSide(player.facingDirection))
        {
            stateMachine.ChangeState(stateMachine.idleState); 
        }
            
    }

    
}
