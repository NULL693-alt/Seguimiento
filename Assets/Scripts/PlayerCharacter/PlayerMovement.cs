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

    private CharacterController controller;
    private PlayerInputReader input;
    private float verticalVelocity;
    private bool isGrounded;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();
    }

    void Update()
    {
        Vector3 direction = GetMoveDirection();
        RotateCharacter(direction);
        Jump();
        MoveCharacter(direction, Sprint());
        UpdateAnimator();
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

    // Velocidad normal o de carrera; al soltar Shift vuelve a la normal.
    private float Sprint()
    {
        return input.SprintHeld ? sprintSpeed : speed;
    }

    private void Jump()
    {
        bool jumpPressed = input.ConsumeJump();
        if (!jumpPressed) return;

        // Versión corregida: solo salta si está en el suelo.
        if (requireGrounded && !isGrounded) return;

        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity); // v = √(2·|g|·h)
        isGrounded = false;
        animator.SetTrigger("Jump");
    }

    private void MoveCharacter(Vector3 direction, float currentSpeed)
    {
        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * currentSpeed;
        velocity.y = verticalVelocity;

        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);
        isGrounded = (flags & CollisionFlags.Below) != 0;
        // Pequeño empuje hacia abajo en vez de 0: con FPS altos el paso de gravedad es menor que
        // Min Move Distance, el CharacterController no se mueve y isGrounded parpadea.
        if (isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
    }

    private void UpdateAnimator()
    {
        bool moving = input.Move.sqrMagnitude >= 0.001f;
        animator.SetBool("isWalking", moving);
        animator.SetBool("isRunning", moving && input.SprintHeld);
        animator.SetBool("isGrounded", isGrounded);
    }
}
