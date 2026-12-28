public class WalkingState : PlayerState
{
    public WalkingState(PlayerMovement player) : base(player, "isWalking") { }

    public override void Tick()
    {
        player.Move(player.WalkSpeed);

        if (TryLeaveGround()) return;
        if (player.GroundState != this) player.Machine.ChangeState(player.GroundState);
    }
}
