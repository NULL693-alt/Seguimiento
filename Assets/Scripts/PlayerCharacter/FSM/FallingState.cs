public class FallingState : PlayerState
{
    public FallingState(PlayerMovement player) : base(player, "isFalling") { }

    public override void Tick()
    {
        player.Move(player.AirSpeed);

        if (player.WantsJump) player.Machine.ChangeState(player.JumpState);
        else if (player.IsGrounded) player.Machine.ChangeState(player.GroundState);
    }
}
