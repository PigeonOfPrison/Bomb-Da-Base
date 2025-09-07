using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string animName) : base(_player, _stateMachine, animName)
    {
    }

    private bool wasGrounded = true;

    public override void Enter()
    {
        base.Enter();
        Subscribe();
        wasGrounded = player.IsGrounded();
    }


    public override void Update()
    {
        base.Update();

        if (!player.IsGrounded() && wasGrounded)
            lastTimeOnGround = Time.time;

        wasGrounded = player.IsGrounded();
        CheckiIfIsFalling();

    }

    public override void Exit()
    {
        base.Exit();
        Unsubscribe();

    }

    private void Subscribe()
    {
        if(stats.canJump)
            PlayerInputManager.jumpPerformed += OnJump;
        if(stats.canAttack)
            PlayerInputManager.attackPerformed += OnAttack;
    }


    private void Unsubscribe()
    {
        if(stats.canJump)
            PlayerInputManager.jumpPerformed -= OnJump;
        if(stats.canAttack)
            PlayerInputManager.attackPerformed -= OnAttack;
    }

    private void OnAttack()
    {
        stateMachine.ChangeState(stateMachine.primaryAttackState);
    }


    private void OnJump()
    {
        if (wasGrounded || Time.time <= lastTimeOnGround + stats.coyoteTime)
        {
            player.Flip();
            stateMachine.ChangeState(stateMachine.jumpState);
        }
        else
        {
            stats.jumpBufferCounter = stats.jumpBuffer;
        }
            
    }

    private void CheckiIfIsFalling()
    {
        if ((Mathf.Abs(rb.linearVelocity.y) > stats.yThreshold) && Time.time > (lastTimeOnGround + stats.coyoteTime))
        {
            stateMachine.ChangeState(stateMachine.airState); 
        }
              
    }
}
