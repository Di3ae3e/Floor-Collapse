using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [Header("Other")]
    CharacterController controller;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public Animator animator;
    public enum CurrentState
    {
        idle,
        run,
        jump
    }
    private CurrentState currentState;

    Vector3 move;
    Vector3 input;//stores player input
    Vector3 YVelicity;//moves player to ground

    //player movement states
    bool isGrounded;
    bool isCrouching;
    bool isHitTheRoof;

    [Header("Speed")]
    [HideInInspector]
    public float speed { get; set; }
    public float runSpeed = 8;
    public float crouchSpeed = 4;
    public float airSpeed = 0.3f;

    [Header("Jump")]
    public float jumpHeight = 5;

    [Header("Gravity")]
    float gravity;
    public float normalGravity = -13;

    [Header("Input References")]
    [SerializeField] private InputActionReference moveInput;
    [SerializeField] private InputActionReference jumpInput;

    private void Start() => controller = GetComponent<CharacterController>();

    private void Update()
    {
        HandleInput();
        if (isGrounded)
        {
            GroundedMovement();
        }
        else if (!isGrounded)
        {
            AirMovement();
        }

        CheckGround();
        controller.Move(move * Time.deltaTime);
        ApplyGravity();
    }
    void HandleInput()
    {
        if (!jumpInput.action.WasPressedThisFrame())
            YVelicity.y = gravity;

        input = new Vector3(
            moveInput.action.ReadValue<Vector2>().x,
            moveInput.action.ReadValue<Vector2>().y
            );

        input = transform.TransformDirection(input);
        input = Vector3.ClampMagnitude(input, 1f);

        if (jumpInput.action.WasPressedThisFrame() && isGrounded)
        {
            PlayerJump();
            animator.SetTrigger("jump");
        }

        if (input == Vector3.zero && currentState != CurrentState.idle)
        {
            animator.SetTrigger("idle");
            currentState = CurrentState.idle;
        }
        else if (input != Vector3.zero && currentState != CurrentState.run)
        {
            animator.SetTrigger("run");
            currentState = CurrentState.run;
        }
    }

    void GroundedMovement()
    {
        speed = isCrouching ? crouchSpeed : runSpeed;
        if (input.x != 0)
        {
            move.x += input.x * speed;
        }
        else
        {
            move.x = 0;
        }
        if (input.z != 0)
        {
            move.z += input.z * speed;
        }
        else
        {
            move.z = 0;
        }
        move = Vector3.ClampMagnitude(move, speed);
    }

    void AirMovement()
    {
        move.x += input.x * airSpeed;
        move.z += input.z * airSpeed;

        move = Vector3.ClampMagnitude(move, speed);
    }

    void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.25f, groundLayer);
    }

    void ApplyGravity()
    {
        gravity = normalGravity;
        YVelicity.y += gravity * Time.deltaTime;
        controller.Move(YVelicity * Time.deltaTime);
    }

    void PlayerJump()
    {
        YVelicity.y = Mathf.Sqrt(jumpHeight * -2 * normalGravity);
    }
}
