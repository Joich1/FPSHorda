using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private Vector3 velocity;

    private PlayerHealth playerHealth;

    [SerializeField] private Animator armAnimator;
    private void Start()
    {
        armAnimator = gameObject.GetComponentInChildren<Animator>();
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        bool isShiftPressed = Input.GetKey(KeyCode.LeftShift);

        if (isShiftPressed)
        {
            moveSpeed = 12f;
        }
        else
        {
            moveSpeed = 6f;
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            if (playerHealth != null)
            {
                playerHealth.RestartLevel();
            }
        }

        //mudar isso depois, não deixe ele pular infinitamente
        if (Input.GetKeyDown(KeyCode.Space) /* && controller.isGrounded */)
        {
            velocity.y = Mathf.Sqrt(-2f * gravity * 1.5f);
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = transform.right * moveX + transform.forward * moveZ;
        controller.Move(moveDirection * moveSpeed * Time.deltaTime);

        bool isMoving = moveDirection.sqrMagnitude > 0.01f;
        bool isRunningNow = isShiftPressed && isMoving;

        if (armAnimator != null)
        {
            armAnimator.SetBool("IsMoving", isMoving);
            armAnimator.SetBool("IsRunning", isRunningNow);
        }

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}


