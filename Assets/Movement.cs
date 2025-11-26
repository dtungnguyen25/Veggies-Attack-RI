using UnityEngine;

public class Movement : MonoBehaviour
{
    public Animator animator;


   [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;

    [Header("References")]
    public Transform cameraTransform; // assign your main camera (Cinemachine output) here

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Auto-assign camera if not set
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // Check if grounded
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f; // keeps the player grounded

        // --- MOVEMENT INPUT ---
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Camera-relative direction
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        // Flatten camera direction (ignore vertical tilt)
        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        // Combine input with camera direction
        Vector3 move = camForward * vertical + camRight * horizontal;

        // Move player
        controller.Move(move * moveSpeed * Time.deltaTime);

        // --- JUMP ---
        if (Input.GetButtonDown("Jump") && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        // --- APPLY GRAVITY ---
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // --- OPTIONAL: Rotate player to face movement direction ---
        if (move.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
        // --- ANIMATION HANDLING ---
        if (animator != null)
        {
            float speedPercent = move.magnitude;
            animator.SetFloat("Speed", speedPercent);
            animator.SetBool("IsFalling", !isGrounded && velocity.y < -0.1f);
            animator.SetBool("IsJumping", !isGrounded && velocity.y > 0.1f);
        }
    }
}
