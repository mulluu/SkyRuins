using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpSpeed = 7f;
    [SerializeField] private LayerMask groundLayers = ~0;

    private Rigidbody body;
    private CapsuleCollider capsule;
    private Vector2 movement;
    private bool jumpPressed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        movement = Vector2.zero;
        if (keyboard == null)
            return;

        if (keyboard.aKey.isPressed) movement.x -= 1f;
        if (keyboard.dKey.isPressed) movement.x += 1f;
        if (keyboard.sKey.isPressed) movement.y -= 1f;
        if (keyboard.wKey.isPressed) movement.y += 1f;
        movement = Vector2.ClampMagnitude(movement, 1f);

        if (keyboard.spaceKey.wasPressedThisFrame)
            jumpPressed = true;
    }

    private void FixedUpdate()
    {
        Vector3 velocity = body.linearVelocity;
        velocity.x = movement.x * moveSpeed;
        velocity.z = movement.y * moveSpeed;
        body.linearVelocity = velocity;

        if (!jumpPressed)
            return;

        jumpPressed = false;
        if (velocity.y > 0.1f || !IsGrounded())
            return;

        velocity.y = 0f;
        body.linearVelocity = velocity;
        body.AddForce(Vector3.up * jumpSpeed, ForceMode.VelocityChange);
    }

    private bool IsGrounded()
    {
        Bounds bounds = capsule.bounds;
        float footRadius = Mathf.Min(bounds.extents.x, bounds.extents.z);
        float sweepRadius = footRadius * 0.85f;
        Vector3 origin = bounds.center;
        origin.y = bounds.min.y + footRadius + 0.05f;

        bool hitGround = Physics.SphereCast(origin, sweepRadius, Vector3.down,
            out RaycastHit hit, footRadius - sweepRadius + 0.10f,
            groundLayers, QueryTriggerInteraction.Ignore);

        return hitGround && hit.normal.y >= 0.65f;
    }
}
