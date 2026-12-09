
using UnityEngine;
using UnityEngine.Rendering;
[RequireComponent(typeof(Rigidbody))]

[RequireComponent(typeof(Collider))]
public class Move : MonoBehaviour
{
    [SerializeField] private float moveAcceleration = 25f;
    [SerializeField] private float maxMoveSpeed = 5f;
    [SerializeField] private float groundFriction = 30f;
    [SerializeField] private float hoverHeight = 0.15f;
    [SerializeField] private float probeStartHeight = 0.25f;
    [SerializeField] private float probeDistance = 0.5f;
    [SerializeField] private LayerMask groundLayers = ~0;

    private Rigidbody body;
    private Collider bodyCollider;
    private Vector3 movementInput;
    private Animator anim;
    public int facingDirection = 1;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        bodyCollider = GetComponent<Collider>();
        anim = GetComponentInChildren<Animator>();
    }

    public void Movement(Vector3 dir)
    {
        dir.y = 0f;
        movementInput = Vector3.ClampMagnitude(dir, 1f);

        if (anim != null)
        {
            const float movementThreshold = 0.01f;
            anim.SetBool("isWalkingX", Mathf.Abs(movementInput.x) > movementThreshold);
            anim.SetBool("isWalkingUp", movementInput.z > movementThreshold);
            anim.SetBool("isWalkingDown", movementInput.z < -movementThreshold);
            anim.SetBool("isIdle", movementInput.sqrMagnitude < movementThreshold * movementThreshold);
        }
        Flip();
    }

    private void FixedUpdate()
    {
        bool grounded = TryGetGround(out RaycastHit groundHit, out float targetDistance);

        if (grounded)
        {
            float distanceError = targetDistance - groundHit.distance;
            Vector3 velocity = body.linearVelocity;
            velocity.y = 0f;
            body.linearVelocity = velocity;
            body.MovePosition(body.position + Vector3.up * distanceError);
        }

        Vector3 moveDirection = movementInput;
        if (grounded)
        {
            moveDirection = Vector3.ProjectOnPlane(moveDirection, groundHit.normal).normalized;
        }

        Vector3 horizontalVelocity = Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up);
        if (moveDirection.sqrMagnitude > 0f)
        {
            Vector3 targetVelocity = moveDirection * maxMoveSpeed;
            Vector3 acceleration = (targetVelocity - horizontalVelocity) / Time.fixedDeltaTime;
            body.AddForce(Vector3.ClampMagnitude(acceleration, moveAcceleration), ForceMode.Acceleration);
        }
        else if (grounded && horizontalVelocity.sqrMagnitude > 0f)
        {
            body.AddForce(-horizontalVelocity * groundFriction, ForceMode.Acceleration);
        }
    }

    private bool TryGetGround(out RaycastHit hit, out float targetDistance)
    {
        Vector3 rayOrigin;
        float colliderHeight;

        if (bodyCollider != null)
        {
            Bounds bounds = bodyCollider.bounds;
            colliderHeight = bounds.size.y;
            rayOrigin = new Vector3(bounds.center.x, bounds.max.y + probeStartHeight, bounds.center.z);
        }
        else
        {
            colliderHeight = 0f;
            rayOrigin = body.position + Vector3.up * probeStartHeight;
        }

        targetDistance = colliderHeight + probeStartHeight + hoverHeight;
        float rayLength = targetDistance + probeDistance;
        RaycastHit[] hits = Physics.RaycastAll(rayOrigin, Vector3.down, rayLength, groundLayers, QueryTriggerInteraction.Ignore);

        float nearestDistance = float.PositiveInfinity;
        hit = default;
        bool foundGround = false;

        foreach (RaycastHit candidate in hits)
        {
            Transform hitTransform = candidate.collider.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform))
            {
                continue;
            }

            if (candidate.distance < nearestDistance)
            {
                nearestDistance = candidate.distance;
                hit = candidate;
                foundGround = true;
            }
        }

        return foundGround;
    }

    void Flip()
    {
        if (movementInput.x == 0f)
        {
            facingDirection = 1;
        }
        if (movementInput.x > 0.1f)
        {
            facingDirection = 1;
        }
        else if (movementInput.x < -0.1f)
        {
            facingDirection = -1;
        }

        transform.localScale = new Vector3(facingDirection, 1, 1);
    }
}