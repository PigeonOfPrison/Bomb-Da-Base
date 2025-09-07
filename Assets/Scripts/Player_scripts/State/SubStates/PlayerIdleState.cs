using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;

public class PlayerIdleState : PlayerGroundedState
{
    public PlayerIdleState(Player _player, PlayerStateMachine _stateMachine, string animName) : base(_player, _stateMachine, animName)
    {
    }

    public override void Enter()
    {

        base.Enter();
        if (player.IsGrounded())
            player.SetVelocity(0, 0);
            
        Debug.Log("Enteres the idle State");
    }

    // Needless, since even without this function, the Exit() Method from the parent 
    // class will be called if idleState.Exit() is used
    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if(stats.canApplyPhysicsMovements)
            ApplyDeceleration();

        if (xInput != 0 && player.canMove)
            stateMachine.ChangeState(stateMachine.moveState);
    }

    private void ApplyDeceleration()
    {
        float currVelocity = rb.linearVelocity.x;
        if (Mathf.Abs(currVelocity) > 0.1f)
        {
            float decelForce = Math.Min(Math.Abs(currVelocity), stats.deceleration * Time.deltaTime);
            rb.AddForce(-Mathf.Sign(currVelocity) * decelForce * Vector2.right, ForceMode2D.Impulse);
        }
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }  
}