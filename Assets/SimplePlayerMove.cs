using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimplePlayerMove : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 6f;

    [Header("Grounding (Raycast)")]
    public LayerMask groundLayer;
    public float groundRayDistance = 1.25f;   // adjust 1.1–1.4 if needed
    public float groundRayStartOffset = 0.2f; // start ray a bit above the feet

    [Header("Camera")]
    public Transform cameraTransform; // assign Main Camera

    Rigidbody rb;
    Animator animator;

    Vector3 moveDirWorld;
    bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        if (!cameraTransform && Camera.main) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // --- INPUT ---
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // --- CAMERA-RELATIVE MOVE (no player rotation here) ---
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        moveDirWorld = (camForward * v + camRight * h);
        if (moveDirWorld.sqrMagnitude > 1f) moveDirWorld.Normalize();

        // --- JUMP (only if grounded) ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            if (animator) animator.SetTrigger("Jump");
        }

        // --- ANIM SPEED (use actual horizontal velocity so it never “stays idle”) ---
        if (animator)
        {
            Vector3 horizVel = rb.linearVelocity; horizVel.y = 0f;
            animator.SetFloat("Speed", horizVel.magnitude);
            animator.SetBool("IsGrounded", isGrounded);
        }
    }

    void FixedUpdate()
    {
        // --- GROUNDED (Raycast) ---
        Vector3 start = transform.position + Vector3.up * groundRayStartOffset;
        isGrounded = Physics.Raycast(start, Vector3.down, groundRayDistance, groundLayer, QueryTriggerInteraction.Ignore);

        // Debug ray (green grounded, red not)
        Debug.DrawRay(start, Vector3.down * groundRayDistance, isGrounded ? Color.green : Color.red);

        // --- MOVE ---
        Vector3 vel = moveDirWorld * moveSpeed;
        rb.linearVelocity = new Vector3(vel.x, rb.linearVelocity.y, vel.z);
    }
}
