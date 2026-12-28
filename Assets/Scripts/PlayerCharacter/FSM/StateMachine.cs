using UnityEngine;

public class StateMachine
{
    private IState currentState;

    public IState CurrentState => currentState;

    public void ChangeState(IState newState)
    {
        Debug.Log($"[Jugador] {currentState?.GetType().Name ?? "Inicio"} -> {newState.GetType().Name}");
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void Tick() => currentState?.Tick();
}
