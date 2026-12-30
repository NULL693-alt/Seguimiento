# Máquina de Estados Finita (FSM) para el Player Character y Sistema Multi-Idle

**Repositorio:** https://github.com/NULL693-alt/Seguimiento
**Video demostrativo:** https://drive.google.com/file/d/1wikG0ZoX05zKVerMp4O78Q4uZVk_X3DE/view?usp=sharing

## 1. Arquitectura en C#

- `IState`: contrato de todos los estados (`Enter()`, `Tick()`, `Exit()`).
- `StateMachine`: guarda `currentState`. `ChangeState()` llama a `Exit()` del estado actual y a `Enter()` del nuevo; `Tick()` ejecuta el estado activo.
- `PlayerState`: clase base que enciende el bool del Animator en `Enter()` y lo apaga en `Exit()`.
- `PlayerMovement`: crea los estados en `Awake()`, entra a `IdleState` en `Start()` y delega en `Machine.Tick()` desde `Update()`. Conserva la física (movimiento, rotación y gravedad).

[Captura: IState.cs, StateMachine.cs y PlayerState.cs]
[Captura: Awake() y Update() de PlayerMovement.cs]

## 2. Estados y transiciones

| Estado | Parámetro del Animator | Sale hacia |
|---|---|---|
| `IdleState` | `isIdle` | Walking, Running, Jump, Falling |
| `WalkingState` | `isWalking` | Idle, Running, Jump, Falling |
| `RunningState` | `isRunning` | Idle, Walking, Jump, Falling |
| `JumpState` | `isJumping` | Falling, cuando la velocidad vertical es negativa |
| `FallingState` | `isFalling` | Idle, Walking o Running al tocar el suelo |

[Captura: scripts de los estados]
[Captura: Consola con los mensajes "[Jugador] IdleState -> WalkingState"]

## 3. Integración con el Animator

La FSM de C# decide el estado y el Animator reproduce la animación. En el Base Layer están `Walking`, `Running`, `Jumping` y `Falling`, más la Sub-State Machine `IdleGrup`. Cada estado se alcanza desde `Any State` con su bool. Como en C# solo hay un estado activo, solo hay un bool encendido, y no hacen falta flechas entre cada par de estados. Todas las transiciones tienen `Has Exit Time = false` y `Can Transition To Self = false`.

[Captura: Base Layer del Animator]
[Captura: Inspector de una transición]

## 4. Multi-Idle aleatorio

`IdleGrup` contiene `Idle_1` (reposo base), `Idle_2` (mira alrededor) e `Idle_3` (Happy Idle, de Mixamo). Mientras el personaje está quieto, `IdleState` empieza en `Idle_1`, espera entre 3 y 6 segundos y asigna a `IdleIndex` un valor aleatorio distinto del actual. No bloquea el movimiento: en cada `Tick()` se revisa primero si hay que saltar, caer o caminar.

[Captura: interior de IdleGrup]
[Captura: IdleState.cs]
