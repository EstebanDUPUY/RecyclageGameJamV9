using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool smoothMovement = true;
    [SerializeField] private float smoothTime = 0.1f;

    [Header("Animation Settings")]
    [SerializeField] private bool snapToDirections = true;
    [SerializeField] private float directionThreshold = 0.1f;

    // Components
    private Rigidbody2D rb;
    private Animator animator;

    // Movement variables
    private Vector2 movementInput;
    private Vector2 currentVelocity;
    private Vector2 velocitySmooth;

    // Animation parameters (these should match your blend tree parameter names)
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int Speed = Animator.StringToHash("Speed");

    void Start()
    {
        // Get required components
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Ensure we have required components
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D component is required on " + gameObject.name);
        }

        if (animator == null)
        {
            Debug.LogWarning("Animator component not found on " + gameObject.name + ". Animation will not work.");
        }

        // Set Rigidbody2D settings for top-down movement
        if (rb != null)
        {
            rb.gravityScale = 0f; // No gravity for top-down
            rb.freezeRotation = true; // Prevent rotation from physics
        }
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    void LateUpdate()
    {
        UpdateAnimationParameters();
    }

    /// <summary>
    /// Called by Unity Input System when movement input is received
    /// Connect this to your Input Action's "Invoke Unity Events" in the inspector
    /// </summary>
    /// <param name="context">Input action context from Unity Input System</param>
    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();

        // Normalize diagonal movement to prevent faster diagonal speed
        if (movementInput.magnitude > 1f)
        {
            movementInput = movementInput.normalized;
        }

        // Apply 6-direction snapping if enabled
        if (snapToDirections)
        {
            movementInput = SnapToSixDirections(movementInput);
        }
    }

    /// <summary>
    /// Alternative method for non-Input System movement (for testing or other input methods)
    /// </summary>
    /// <param name="input">Movement vector</param>
    public void SetMovementInput(Vector2 input)
    {
        movementInput = input;

        if (movementInput.magnitude > 1f)
        {
            movementInput = movementInput.normalized;
        }

        if (snapToDirections)
        {
            movementInput = SnapToSixDirections(movementInput);
        }
    }

    private void HandleMovement()
    {
        if (rb == null) return;

        // Calculate target velocity
        Vector2 targetVelocity = movementInput * moveSpeed;

        // Apply movement (smooth or direct)
        if (smoothMovement)
        {
            currentVelocity = Vector2.SmoothDamp(currentVelocity, targetVelocity, ref velocitySmooth, smoothTime);
            rb.velocity = currentVelocity;
        }
        else
        {
            rb.velocity = targetVelocity;
            currentVelocity = targetVelocity;
        }
    }

    private void UpdateAnimationParameters()
    {
        if (animator == null) return;

        // Use the current movement input for animation (not velocity)
        // This ensures immediate animation response
        Vector2 animationDirection = movementInput;
        bool isMoving = movementInput.magnitude > directionThreshold;

        // If we want to use actual velocity instead of input, uncomment below:
        // Vector2 animationDirection = currentVelocity.normalized * (currentVelocity.magnitude / moveSpeed);
        // bool isMoving = currentVelocity.magnitude > directionThreshold;

        // Set animator parameters
        animator.SetFloat(MoveX, animationDirection.x);
        animator.SetFloat(MoveY, animationDirection.y);
        animator.SetBool(IsWalking, isMoving);
        animator.SetFloat(Speed, animationDirection.magnitude);

        // Enhanced debug output
        Debug.Log($"Input Magnitude: {movementInput.magnitude:F3} | IsMoving: {isMoving} | Threshold: {directionThreshold}");
        Debug.Log($"Animator Params - MoveX: {animationDirection.x:F2}, MoveY: {animationDirection.y:F2}, IsWalking: {isMoving}, Speed: {animationDirection.magnitude:F2}");

        // Check if animator parameters exist
        if (!HasParameter(animator, "MoveX")) Debug.LogError("MoveX parameter not found in Animator!");
        if (!HasParameter(animator, "MoveY")) Debug.LogError("MoveY parameter not found in Animator!");
        if (!HasParameter(animator, "IsWalking")) Debug.LogError("IsWalking parameter not found in Animator!");
        if (!HasParameter(animator, "Speed")) Debug.LogError("Speed parameter not found in Animator!");
    }

    /// <summary>
    /// Check if animator has a specific parameter
    /// </summary>
    private bool HasParameter(Animator anim, string paramName)
    {
        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName)
                return true;
        }
        return false;
    }

    /// <summary>
    /// Snaps the input to one of 6 directions matching your blend tree setup
    /// Based on your animations: IdleDown, IdleLeftDown, IdleRightUp, IdleRightDown, IdleLeftUp, IdleUp
    /// </summary>
    /// <param name="input">Raw input vector</param>
    /// <returns>Snapped direction vector</returns>
    private Vector2 SnapToSixDirections(Vector2 input)
    {
        if (input.magnitude < directionThreshold)
        {
            return Vector2.zero;
        }

        float angle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg;

        // Normalize angle to 0-360 range
        if (angle < 0)
            angle += 360f;

        // Define 6 directions to match your blend tree positions
        // Down: 240-300 degrees
        if (angle >= 240f && angle < 300f)
            return new Vector2(0, -1); // IdleDown
        // Left-Down: 180-240 degrees  
        else if (angle >= 180f && angle < 240f)
            return new Vector2(-1, -1).normalized; // IdleLeftDown
        // Left-Up: 120-180 degrees
        else if (angle >= 120f && angle < 180f)
            return new Vector2(-1, 1).normalized; // IdleLeftUp
        // Up: 60-120 degrees
        else if (angle >= 60f && angle < 120f)
            return new Vector2(0, 1); // IdleUp
        // Right-Up: 0-60 degrees
        else if (angle >= 0f && angle < 60f)
            return new Vector2(1, 1).normalized; // IdleRightUp
        // Right-Down: 300-360 degrees
        else
            return new Vector2(1, -1).normalized; // IdleRightDown
    }

    // Utility methods for external scripts
    public Vector2 GetMovementInput() => movementInput;
    public Vector2 GetCurrentVelocity() => currentVelocity;
    public bool IsMoving() => movementInput.magnitude > directionThreshold;
    public float GetMoveSpeed() => moveSpeed;
    public void SetMoveSpeed(float speed) => moveSpeed = speed;

    // Debug visualization in Scene view
    void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            // Draw movement direction
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, movementInput * 2f);

            // Draw velocity direction
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(transform.position, currentVelocity.normalized * 1.5f);
        }
    }
}