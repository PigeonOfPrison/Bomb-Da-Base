using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class PlayerStateMachine
{
    public PlayerState currentState { get; private set; }
    public Animation currentStateAnimation { get; private set; }
    private Player player;
    private CharacterStats stats;

    #region [--- States ---]
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerDoubleJumpState doubleJumpState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerWallSlideState wallSlideState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerPrimaryAttackState primaryAttackState { get; private set; }
    public PlayerAirAttackState airAttackState { get; private set; }
    public PlayerLedgeGrabState ledgeGrabState { get; private set; }
    #endregion

    public void Initialize()
    {
        SetOnInit();
        CreateStateMachine();
        currentState = idleState;
        currentState.Enter();
    }

    private void SetOnInit()
    {
        player = Player.instance;
        stats = player.stats;
    }

    public void CreateStateMachine()
    {
        idleState = new PlayerIdleState(player, this, stats.idleAnim);
        moveState = new PlayerMoveState(player, this, stats.moveAnim);

        jumpState = new PlayerJumpState(player, this, stats.jumpAnim);
        doubleJumpState = new PlayerDoubleJumpState(player, this, string.IsNullOrWhiteSpace(stats.doubleJumpAnim) ? stats.jumpAnim : stats.doubleJumpAnim);
        airState = new PlayerAirState(player, this, stats.jumpAnim);
        wallJumpState = new PlayerWallJumpState(player, this, stats.jumpAnim);
        airAttackState = new PlayerAirAttackState(player, this, "player_air_attack");

        wallSlideState = new PlayerWallSlideState(player, this, stats.wallSlideAnim);
        ledgeGrabState = new PlayerLedgeGrabState(player, this,stats.wallSlideAnim);

        dashState = new PlayerDashState(player, this, string.IsNullOrWhiteSpace(stats.dashAnim) ? stats.moveAnim : stats.dashAnim);

        primaryAttackState = new PlayerPrimaryAttackState(player, this, stats.attacks[0].animationName);
    }

    
    public void ChangeState(PlayerState newState)
    {
        currentState.Exit(); // Ends current state
        currentState = newState; // Sets new state
        currentState.Enter(); // Enters / Starts the new state
    }
}