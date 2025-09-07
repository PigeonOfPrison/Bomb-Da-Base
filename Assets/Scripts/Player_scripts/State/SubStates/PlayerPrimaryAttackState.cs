using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class PlayerPrimaryAttackState : PlayerState
{
    public PlayerPrimaryAttackState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
    {
    }

    private int comboCounter;

    private float lastTimeAttacked;
    private int numOfAttacks;
    private AttackData[] attacks;

    public override void Enter()
    {
        attacks = stats.attacks;

        OverrideAnimation(attacks[comboCounter].animationName); // This overrides the attack animations depending on the combo counter.
        base.Enter();
        HandleComboCounter();

        stateDuration = attacks[comboCounter].duration;
        numOfAttacks = attacks.Length;

        player.SetVelocity(attacks[comboCounter].displacement * player.facingDirection, rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        if (stateDuration < 0)
            player.SetVelocity(0, 0);

        if (triggerCalled)
            stateMachine.ChangeState(stateMachine.idleState);
    }

    public override void Exit()
    {
        base.Exit();
        player.StartCoroutine(BusyFor(stats.inertionTime));
        comboCounter++;
        HandleComboCounter();
        lastTimeAttacked = Time.time;
    }

    private void HandleComboCounter()
    {
        
        if (comboCounter >= numOfAttacks || Time.time >= lastTimeAttacked + stats.comboWindow)
            comboCounter = 0;
    }

}