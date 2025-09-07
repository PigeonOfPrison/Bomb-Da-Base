using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerMoveState : PlayerGroundedState
{
    public PlayerMoveState(Player _player, PlayerStateMachine _stateMachine, string animName) : base(_player, _stateMachine, animName)
    {
    }


    public override void Enter()
    {
        base.Enter();

        player.dust.Play();
        //Debug.Log("Enters the Move State");
    }

    public override void Update()
    {
        base.Update();
        player.dust.Play();

        if (xInput == 0)
            stateMachine.ChangeState(stateMachine.idleState);
        else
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
        if (stats.canApplyPhysicsMovements)
        {
            ApplyPhysicsMovement();
            return;
        }
            
        player.SetVelocity(xInput * stats.moveSpeed, rb.linearVelocity.y);

    }

    private void ApplyPhysicsMovement()
    {
        float currVelocity = rb.linearVelocity.x;
        float targetVelocity = xInput * stats.moveSpeed;   // x input is just for direction (-x or +x)
        float velocityDifference = targetVelocity - currVelocity;

        float accelRate = (Mathf.Abs(targetVelocity) > 0.1f) ? stats.acceleration : stats.deceleration;
        // since we need to accelerate for both +ve and -ve xInput and decelerate when xInput == 0 

        float movement = Mathf.Pow(Mathf.Abs(velocityDifference) * accelRate, stats.velocityPower) * Mathf.Sign(velocityDifference);
        // can't Math.pow with sign. Will effect value + sign;

        rb.AddForce(movement * Vector2.right);

        if (Math.Abs(rb.linearVelocity.x) > stats.moveSpeed)
            player.SetVelocity(xInput * stats.moveSpeed, rb.linearVelocity.y);

        if (xInput == 0 && Math.Abs(rb.linearVelocity.x) < 0.1f)
            //if (xInput == 0)
            stateMachine.ChangeState(stateMachine.idleState);
    }
}