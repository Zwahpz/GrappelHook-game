using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform cameraTransform;          // Drag the Main Camera in here

    [Header("Movement")]
    [SerializeField] float moveSpeed = 8f;               // Running speed
    [SerializeField] float groundAcceleration = 60f;     // How snappy it is on the ground
    [SerializeField] float airAcceleration = 15f;        // How much you can steer in the air
    [SerializeField] float jumpForce = 7f;

    [Header("Ground Check")]
    [SerializeField] float groundCheckDistance = 0.15f;
    [SerializeField] LayerMask groundMask = ~0;          // Your own Player layer is removed automatically

    Rigidbody rb;
    CapsuleCollider capsule;
    Vector2 moveInput;
    bool jumpRequested;
    bool isGrounded;
    GrappleHook[] hooks;                                 // Both hands' hooks

    public bool IsGrounded => isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        // Make sure the ground check never hits the player itself
        groundMask &= ~(1 << gameObject.layer);

        // Find the hooks on both hands
        hooks = GetComponentsInChildren<GrappleHook>();
    }

    void Update()
    {
        // Read input every frame
        var kb = Keyboard.current;
        if (kb == null) return;

        moveInput = Vector2.zero;
        if (kb.wKey.isPressed) moveInput.y += 1f;
        if (kb.sKey.isPressed) moveInput.y -= 1f;
        if (kb.dKey.isPressed) moveInput.x += 1f;
        if (kb.aKey.isPressed) moveInput.x -= 1f;
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        if (kb.spaceKey.wasPressedThisFrame) jumpRequested = true;
    }

    void FixedUpdate()
    {
       
        CheckGround();

        // Normalises directions so the speed is the same wherever you look 
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 wasdDir = forward * moveInput.y + right * moveInput.x;

        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);

        if (isGrounded && !IsGrappling())   // Don't brake on the ground while hooked
        {
            Vector3 target = wasdDir * moveSpeed;
            Vector3 newHorizontal = Vector3.MoveTowards(horizontal, target, groundAcceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector3(newHorizontal.x, velocity.y, newHorizontal.z);
        }
        else if (wasdDir != Vector3.zero)
        {
            float speedAlongInput = Vector3.Dot(horizontal, wasdDir);
            float add = Mathf.Clamp(moveSpeed - speedAlongInput, 0f, airAcceleration * Time.fixedDeltaTime);
            rb.linearVelocity += wasdDir * add;
        }

        if (jumpRequested && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }
        jumpRequested = false;
    }

    // True if at least one hook is attached
    bool IsGrappling()
    {
        foreach (GrappleHook hook in hooks)
        {
            if (hook.IsGrappling) return true;
        }
        return false;
    }

    void CheckGround()
    {
        float castRadius = capsule.radius * 0.95f;
        Vector3 bottomSphereCenter = transform.position + capsule.center
                                     + Vector3.down * (capsule.height * 0.5f - capsule.radius);
        float distance = (capsule.radius - castRadius) + groundCheckDistance;

        isGrounded = Physics.SphereCast(bottomSphereCenter, castRadius, Vector3.down,
                                        out _, distance, groundMask, QueryTriggerInteraction.Ignore);
    }
}