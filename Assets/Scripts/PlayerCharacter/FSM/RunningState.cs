public class RunningState : PlayerState
{
    public RunningState(PlayerMovement player) : base(player, "isRunning") { }

    public override void Tick()
    {
        player.Move(player.SprintSpeed);

        if (TryLeaveGround()) return;
        if (player.GroundState != this) player.Machine.ChangeState(player.GroundState);
    }
}
