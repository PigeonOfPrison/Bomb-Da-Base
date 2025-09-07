using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAirState : PlayerState
{
    public PlayerAirState(Player _player, PlayerStateMachine _stateMachine , string animName) : base(_player, _stateMachine, animName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Subscribe();

        Debug.Log("Enteres the Air State");
    }

    public override void Update()
    {
        base.Update();
        if (stats.jumpBufferCounter > 0)
            stats.jumpBufferCounter -= Time.deltaTime;

        if (stats.canWallSlide)
        {
            OnWallSlide();
            player.EnableLedgeRays();

            if (rb.linearVelocity.y < 0)
                LedgeDetection();
        }    

        Move();

        if (player.IsGrounded() && rb.linearVelocity.y < stats.yThreshold)
        {
            if (player.land != null) player.land.Play();
            
            if (stats.canDoubleJump)
                player.EnableDoubleJump();

            if (stats.jumpBufferCounter > 0)
                stateMachine.ChangeState(stateMachine.jumpState);
            // Bug : Directly change the state to running if xInput != 0
            else
                stateMachine.ChangeState(stateMachine.idleState);
        }
            
    }

    public override void Exit()
    {
        base.Exit();
        Unsubscribe();
    }

    private void Subscribe()
    {
        if(stats.canAttack)
            PlayerInputManager.attackPerformed += OnAttack;
        if(stats.canDoubleJump)
            PlayerInputManager.jumpPerformed += OnDoubleJump;
    }


    private void Unsubscribe()
    {   
        if(stats.canAttack)
            PlayerInputManager.attackPerformed -= OnAttack;
        if(stats.canDoubleJump)
            PlayerInputManager.jumpPerformed -= OnDoubleJump;
    }

    private void OnAttack()
    {
        stateMachine.ChangeState(stateMachine.airAttackState);
        // need to 
    }

    private void OnDoubleJump()
    {
        if (player.canDoubleJump)
        {
            stateMachine.ChangeState(stateMachine.doubleJumpState); 
        }
                
    }

    private void Move()
    {
        if (player.canMove)
            player.SetVelocity(xInput * player.stats.airMoveSpeed, rb.linearVelocity.y);
    }

    private void OnWallSlide()
    {
        //used IsWallDetectedOnSide() instead of IsWallFacing()
        if (player.IsWallDetectedOnSide(player.facingDirection) && !player.IsGrounded() && rb.linearVelocity.y < 0)
        {
            stateMachine.ChangeState(stateMachine.wallSlideState);
        }
    }


}
