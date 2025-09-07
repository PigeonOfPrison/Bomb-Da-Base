using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class PlayerDashState : PlayerState
{

    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string animName) : base(_player, _stateMachine, animName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if(player.dust != null) player.dust.Play();

        player.StartCoroutine(DashCooldownRoutine(stats.dashCooldown));
        stateDuration = stats.dashDuration;
        player.DisableDash();

        Debug.Log("Enteres the Dash State");
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(stats.dashSpeed * player.dashDirection, 0);
        if (stateDuration < 0)
            stateMachine.ChangeState(stateMachine.idleState);
    }

    public override void Exit()
    {
        base.Exit();
        player.SetVelocity(0, rb.linearVelocity.y);
    }

    public IEnumerator DashCooldownRoutine(float time)
    {
        yield return new WaitForSeconds(time);
        player.EnableDash();
    }

}
