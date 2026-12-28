using UnityEngine;

// Base de los estados del jugador: cada estado enciende su bool del Animator al entrar y lo apaga al salir.
public abstract class PlayerState : IState
{
    protected readonly PlayerMovement player;
    private readonly int animatorBool;

    protected PlayerState(PlayerMovement player, string animatorBool)
    {
        this.player = player;
        this.animatorBool = Animator.StringToHash(animatorBool);
    }

    public virtual void Enter() => player.Animator.SetBool(animatorBool, true);
    public abstract void Tick();
    public virtual void Exit() => player.Animator.SetBool(animatorBool, false);

    // Transiciones comunes a Idle, Walking y Running. Devuelve true si cambió de estado.
    protected bool TryLeaveGround()
    {
        if (player.WantsJump)
        {
            player.Machine.ChangeState(player.JumpState);
            return true;
        }
        if (player.IsFalling)
        {
            player.Machine.ChangeState(player.FallingState);
            return true;
        }
        return false;
    }
}
