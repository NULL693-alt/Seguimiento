using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private float speed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -9.81f;

    [Tooltip("Desactívalo para probar la versión SIN comprobación de suelo (saltos infinitos en el aire).")]
    [SerializeField] private bool requireGrounded = true;

    [Header("Multi-Idle")]
    [Tooltip("Cantidad de estados dentro de IdleGrup en el Animator (IdleIndex va de 0 a este valor - 1).")]
    [SerializeField, Min(1)] private int idleCount = 3;
    [Tooltip("Segundos mínimo y máximo antes de cambiar de animación de reposo.")]
    [SerializeField] private Vector2 idleInterval = new Vector2(3f, 6f);

    private CharacterController controller;
    private PlayerInputReader input;
    private bool jumpPressed;

    // Máquina de estados
    public StateMachine Machine { get; private set; }
    public IdleState IdleState { get; private set; }
    public WalkingState WalkingState { get; private set; }
    public RunningState RunningState { get; private set; }
    public JumpState JumpState { get; private set; }
    public FallingState FallingState { get; private set; }

    // Datos que consultan los estados
    public Animator Animator => animator;
    public float WalkSpeed => speed;
    public float SprintSpeed => sprintSpeed;
    public float AirSpeed => input.SprintHeld ? sprintSpeed : speed;
    public int IdleCount => idleCount;
    public Vector2 IdleInterval => idleInterval;
    public float VerticalVelocity { get; private set; }
    public bool IsGrounded { get; private set; }
    public bool IsMoving => input.Move.sqrMagnitude >= 0.001f;
    public bool WantsJump => jumpPressed && (IsGrounded || !requireGrounded);
    // En el suelo la velocidad vertical es -2: el margen evita entrar a Falling por un parpadeo de IsGrounded.
    public bool IsFalling => !IsGrounded && VerticalVelocity < -3f;

    // Estado que corresponde en el suelo según la entrada.
    public IState GroundState =>
        !IsMoving ? IdleState : input.SprintHeld ? RunningState : WalkingState;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();

        Machine = new StateMachine();
        IdleState = new IdleState(this);
        WalkingState = new WalkingState(this);
        RunningState = new RunningState(this);
        JumpState = new JumpState(this);
        FallingState = new FallingState(this);
    }

    void Start()
    {
        Machine.ChangeState(IdleState);
    }

    void Update()
    {
        jumpPressed = input.ConsumeJump();
        Machine.Tick();
    }

    // Rota, aplica gravedad y desplaza al personaje. Lo llama el estado activo con su velocidad.
    public void Move(float currentSpeed)
    {
        Vector3 direction = GetMoveDirection();
        RotateCharacter(direction);

        VerticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * currentSpeed;
        velocity.y = VerticalVelocity;

        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);
        IsGrounded = (flags & CollisionFlags.Below) != 0;
        // Pequeño empuje hacia abajo en vez de 0: con FPS altos el paso de gravedad es menor que
        // Min Move Distance, el CharacterController no se mueve y IsGrounded parpadea.
        if (IsGrounded && VerticalVelocity < 0f)
            VerticalVelocity = -2f;
    }

    public void StartJump()
    {
        VerticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity); // v = √(2·|g|·h)
        IsGrounded = false;
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.Move.y + right * input.Move.x;
        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void RotateCharacter(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f) return;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target,
            1 - Mathf.Exp(-rotationSpeed * Time.deltaTime)
        );
    }
}
