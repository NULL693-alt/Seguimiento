using UnityEngine;

// Reposo con Multi-Idle: empieza en Idle_1 y cada cierto tiempo elige al azar otra animación de IdleGrup.
public class IdleState : PlayerState
{
    private static readonly int IdleIndex = Animator.StringToHash("IdleIndex");

    private int index;
    private float timer;

    public IdleState(PlayerMovement player) : base(player, "isIdle") { }

    public override void Enter()
    {
        base.Enter();
        PlayIdle(0);
    }

    public override void Tick()
    {
        player.Move(0f);

        if (TryLeaveGround()) return;
        if (player.IsMoving)
        {
            player.Machine.ChangeState(player.GroundState);
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f) PickRandomIdle();
    }

    private void PickRandomIdle()
    {
        // Avanza entre 1 y count-1 posiciones: es aleatorio y nunca repite el idle actual.
        if (player.IdleCount > 1)
            PlayIdle((index + Random.Range(1, player.IdleCount)) % player.IdleCount);
    }

    private void PlayIdle(int newIndex)
    {
        index = newIndex;
        player.Animator.SetInteger(IdleIndex, index);
        timer = Random.Range(player.IdleInterval.x, player.IdleInterval.y);
    }
}
