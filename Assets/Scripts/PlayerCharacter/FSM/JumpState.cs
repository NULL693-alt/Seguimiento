// Subida del salto: al empezar a bajar pasa a FallingState.
public class JumpState : PlayerState
{
    public JumpState(PlayerMovement player) : base(player, "isJumping") { }

    public override void Enter()
    {
        base.Enter();
        player.StartJump();
    }

    public override void Tick()
    {
        player.Move(player.AirSpeed);

        if (player.WantsJump) player.Machine.ChangeState(player.JumpState);
        else if (player.VerticalVelocity < 0f) player.Machine.ChangeState(player.FallingState);
    }
}
