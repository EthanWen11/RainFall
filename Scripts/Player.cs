using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Player : MonoBehaviour 
{
    public float speed = 30f;
    public float xDir = 0f;

    // variables required for jumping and rigidbody physics
    public Rigidbody2D rb;
    public LayerMask whatIsGround;
    public LayerMask whatIsPushable;
    public Transform groundCheck;

    const float checkDistance = 0.1f;
    private bool grounded;

    private bool isJumpPressed = false;
    public bool isJumping = false;
    public float jumpForce = 30f;
    public float jumpHoldForce = 10f;
    public float jumpHoldTime = 3000f;
    private float jumpStartTime = 0f;

    public bool facingRight = true;
    private Vector3 velocity = Vector3.zero;

    // controlEnabled is used to disable the character during cutscenes
    public bool controlEnabled = true;

    // animator
    public Animator animator;
    public bool isPushing = false;
    private SpriteRenderer spriteRenderer;

    // fast fall
    public float normalGravity = 3f;
    public float fastFallGravity = 8f;
    private bool isFastFalling = false;
    private float verticalInput;

    // swim logic
    public bool isSwimming = false;
    public float swimSpeed = 8f;
    public float buoyancy = 4f;
    public bool atBubble = false;

    public bool headAboveWater = true;
    public bool atSurface = true;
    private CircleCollider2D feetCollider;
    public LayerMask waterLayer;
    public Collider2D[] waterColliders;

    // air + checkpoint logic
    public GameObject cp1;
    public GameObject cp2;
    public GameObject currentCheckpoint;
    private float pullSpeed = 35f;
    public bool isBeingPulled;

    void Start() 
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        feetCollider = GetComponent<CircleCollider2D>();

        animator.SetBool("isJumping", false);
        animator.SetBool("isPushing", false);
        animator.SetBool("isSwimming", false);
        animator.SetBool("isTreading", false);

        currentCheckpoint = cp1;
    }

    void Update() 
    {
        // Debug.Log("Grounded: " + grounded);
    }

    private void FixedUpdate() {
        // Debug.Log("At surface? " + atSurface);
        CheckSwimmingState();
        if (isSwimming) {
            grounded = false;
            rb.gravityScale = 0;
        }
        UpdateGrounded();

        if (!controlEnabled) return;

        if (isSwimming) {
            HandleSwimMovement();
        } else {
            HandleLandMovement();
        }

        if (!isSwimming && !isFastFalling) {
            animator.SetBool("isSwimming", false);
            rb.gravityScale = normalGravity;
        }
    }

    private void UpdateGrounded() {
        bool wasGrounded = grounded;
        grounded = false;
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, checkDistance, whatIsGround | whatIsPushable);
        if (hit.collider != null && hit.collider.gameObject != gameObject) {
            grounded = true;
        }
    }

    private void HandleLandMovement() {
        CheckPushing();
        float moddedSpeed = isPushing ? speed * 0.5f : speed;
        rb.linearVelocity = new Vector3(xDir * moddedSpeed, rb.linearVelocity.y, 0);
        if (xDir > 0) {
            facingRight = true;
            spriteRenderer.flipX = false;
        } else if (xDir < 0) {
            facingRight = false;
            spriteRenderer.flipX = true;
        }
        animator.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetFloat("yVel", rb.linearVelocity.y);
        HandleJump();
    }

    private void HandleJump()
    {
        if (isJumpPressed && !isJumping && (grounded || (isSwimming && atSurface)))
        {
            // Start jump
            isJumping = true;
            animator.SetBool("isJumping", true);
            jumpStartTime = Time.time * 1000f; // convert to milliseconds
            rb.gravityScale = normalGravity;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // If jump is held and time limit not exceeded
        if (isJumping && isJumpPressed)
        {
            float heldTime = (Time.time * 1000f) - jumpStartTime;
            if (heldTime < jumpHoldTime)
            {
                rb.AddForce(Vector2.up * jumpHoldForce * Time.fixedDeltaTime, ForceMode2D.Force);
            }
            else
            {
                // Time limit reached
                isJumping = false;
            }
        }

        // Stop jumping early if released
        if (!isJumpPressed && isJumping)
        {
            isJumping = false;
        }

        // Reset when grounded
        if (grounded && !isJumpPressed)
        {
            isJumping = false;
            animator.SetBool("isJumping", false);
        }

        // handle fast fall
        if (!isSwimming) {
            if (!grounded && verticalInput < -0.5f)
            {
                if (!isFastFalling)
                {
                    isFastFalling = true;
                    rb.gravityScale = fastFallGravity;
                }
            } else if (grounded || verticalInput >= -0.5f)
            {
                if (isFastFalling)
                {
                    isFastFalling = false;
                    rb.gravityScale = normalGravity;
                }
            }
        }
    }

    void HandleSwimMovement()
    {
        float horiz = xDir;
        float vert  = verticalInput;

        Vector2 vel = rb.linearVelocity;

        // Horizontal Movement 
        vel.x = horiz * swimSpeed;

        if (xDir > 0) {
            facingRight = true;
            spriteRenderer.flipX = false;
        } else if (xDir < 0) {
            facingRight = false;
            spriteRenderer.flipX = true;
        }

        // Vertical Movement

        bool pressingUp = vert > 0.2f;
        bool pressingDown = vert < -0.2f;

        float buoyancyAmount = atSurface ? 0f : buoyancy;
        if (!pressingDown)
        {
            vel.y += buoyancyAmount;
        } 

        if (pressingUp)
        {
            vel.y = Mathf.Lerp(vel.y, +swimSpeed, 0.4f);
        }
        else if (pressingDown)
        {
            vel.y = Mathf.Lerp(vel.y, -swimSpeed, 0.4f);
        }
        else
        {
            vel.y = Mathf.Lerp(vel.y, 0, 0.05f);
        }

        // Cancel upward swim velocity without cancelling upward jump velocity at surface
        if (atSurface && pressingUp && !isJumpPressed)
        {
            vel.y = Mathf.Min(vel.y, 0f); 
        }

        vel.y = Mathf.Clamp(vel.y, -swimSpeed * 1.2f, swimSpeed * 1.2f);
        rb.linearVelocity = vel;
    }


    public void OnMove(InputAction.CallbackContext ctx) 
    {
        Vector2 raw = ctx.ReadValue<Vector2>();
        xDir = raw.x;
        verticalInput = raw.y;
    }

    public void OnJump(InputAction.CallbackContext ctx) 
    {
        if (ctx.performed)
        {
            // Debug.Log("Jump performed");
            isJumpPressed = true;
        }
        else if (ctx.canceled)
        {
            // Debug.Log("Jump canceled");
            isJumpPressed = false;
        }
    }

    private void CheckPushing()
    {
        // Default: not pushing
        isPushing = false;

        // Not pushing if standing still
        if (Mathf.Abs(xDir) < 0.01f) return;

        // Not pushing if jumping
        if (isJumping) return;

        // Cast ray in direction
        Vector2 rayDirection = facingRight ? Vector2.right : Vector2.left;
        float rayDistance = 2.0f; 
        RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, rayDistance, whatIsPushable);
    
        if (hit.collider != null)
        {
            Debug.DrawRay(transform.position, rayDirection * rayDistance, Color.green);

            // Confirm it's actually a pushable box
            if (hit.collider.CompareTag("Pushable"))
            {
                isPushing = true;
            }
        } else {
            Debug.DrawRay(transform.position, rayDirection * rayDistance, Color.red);
        }
        animator.SetBool("isPushing", isPushing);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Bubble")) {
            atBubble = true;
        }
        if (other.CompareTag("AirCheckpoint")) {
            currentCheckpoint = other.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag("Bubble")) {
            atBubble = false;
        }
    }

    private void CheckSwimmingState() {
        Vector2 worldPos = feetCollider.bounds.center;
        float radius = feetCollider.radius * transform.lossyScale.x;
        // Debug.Log("WaterLayer should not be 0: " + waterLayer.value);
        // Collider2D hit = Physics2D.OverlapCircle(worldPos, radius, waterLayer);
        // Debug.Log($"Player circle at {worldPos}, radius {radius}, hit: {hit}");
        isSwimming = Physics2D.OverlapCircle(worldPos, radius, waterLayer) != null;
        atSurface = headAboveWater || !isSwimming;

        animator.SetBool("isSwimming", isSwimming);
        animator.SetBool("isTreading", isSwimming && atSurface);
    }

    // public so it can be called by AirBubble
    public void GetPulledToCheckpoint() {
        if (currentCheckpoint == null || isBeingPulled) return;

        StartCoroutine(PullToCheckpointRoutine());
    }

    private IEnumerator PullToCheckpointRoutine() {
        isBeingPulled = true;
        controlEnabled = false;
        animator.SetBool("isBeingPulled", true);
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        gameObject.layer = LayerMask.NameToLayer("PlayerBeingPulled");
        int pulledLayer = LayerMask.NameToLayer("PlayerBeingPulled");
        Debug.Log("Pulled Layer Index = " + pulledLayer);

        Transform pullTarget = currentCheckpoint.transform.Find("PullTarget");
        Vector2 target = pullTarget.position;

        while (Vector2.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target,
                pullSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;

        gameObject.layer = LayerMask.NameToLayer("Default");
        rb.simulated = true;
        animator.SetBool("isBeingPulled", false);
        controlEnabled = true;
        isBeingPulled = false;
    }

    private void OnDrawGizmos()
    {
        if (feetCollider == null) return;

        Gizmos.color = Color.cyan;

        Vector2 worldPos = feetCollider.bounds.center;
        float radius = feetCollider.radius * transform.lossyScale.x;

        Gizmos.DrawWireSphere(worldPos, radius);
    }
}
