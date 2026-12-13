using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 5f;
    [SerializeField] float acceleration = 10f;
    [SerializeField] float decayRate = 10f;
    [SerializeField] float groundDrag = 3f;
    [SerializeField] float airDrag = 0.5f;
    [SerializeField] float maxSlope = 60f;

    [Header("Aerial")]
    [SerializeField] float maxFallSpeed = -100f;
    [SerializeField] float jumpForce = 5f;
    [SerializeField] float airMult = 0.5f;
    [SerializeField, Range(0f, 1f)] float jumpCutoff = 0.5f;

    [Header("Hookshot")]
    [SerializeField] float lungeSpeed = 50f;

    [Header("Keybinds")]
    [SerializeField] KeyCode slideKey = KeyCode.LeftShift;

    [Header("References")]
    [SerializeField] Rigidbody rb;
    [SerializeField] Transform orientation;
    [SerializeField] Transform cam;
    [SerializeField] LayerMask ground;
    [SerializeField] new CapsuleCollider collider;
    [SerializeField] CameraEffects camFx;

    enum State { Running, Jumping, Falling, Lunging }

    public static PlayerMovement Instance;

    State state;

    bool grounded;

    Vector2 input;

    RaycastHit slope;
    float slopeAngle;

    Vector3 lungePoint;
    Vector3 startLungePoint;
    Vector3 lungeVelocity;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    void FixedUpdate()
    {
        grounded = Physics.SphereCast(new(transform.position, Vector3.down), 0.5f, 1.05f);

        HandleInput();
        UpdateState();
        HandleMovement();
    }

    public void Lunge(Vector3 target)
    {
        state = State.Lunging;

        lungePoint = target;
        startLungePoint = rb.position;

        lungeVelocity = (target - rb.position).normalized * lungeSpeed;
        rb.velocity = lungeVelocity;
        rb.drag = 0f;

        camFx.EnableChromaticEffects();
    }

    void HandleInput()
    {
        input = new Vector3(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    bool OnSlope()
    {
        bool isOnSlope = Physics.Raycast(transform.position, Vector3.down, out slope, 1.05f, ground);

        if (!isOnSlope) return false;

        var angle = Vector3.Angle(Vector3.up, slope.normal);
        return angle != 0 && angle <= maxSlope;
    }

    void UpdateState()
    {

        if (grounded && state is State.Jumping or State.Falling)
        {
            state = State.Running;
        }
    }

    void HandleMovement()
    {
        bool onSlope = OnSlope();

        if (state is not State.Lunging)
        {
            bool stopping = input.x == 0 && input.y == 0;
            
            var baseForce = (grounded ? 1f : airMult) * acceleration * (input.x * orientation.right + input.y * orientation.forward).normalized;
            var force = baseForce;
            
            if (onSlope)
            {
                force = Vector3.ProjectOnPlane(baseForce, slope.normal);
            }
            rb.AddForce(force, ForceMode.VelocityChange);
        
            var flatVel = new Vector2(rb.velocity.x, rb.velocity.z);
            var currentSpeed = flatVel.magnitude;

            if (!stopping && currentSpeed >= speed)
            {
                var targetVel = flatVel.normalized * speed;
                var newVel = Vector2.Lerp(flatVel, targetVel, decayRate * Time.fixedDeltaTime);
                rb.velocity = new(newVel.x, rb.velocity.y, newVel.y);
            }
            
            if (stopping)
            {
                var targetVel = Vector2.zero;
                var newVel = Vector2.Lerp(flatVel, targetVel, decayRate * Time.fixedDeltaTime);
                rb.velocity = new(newVel.x, rb.velocity.y, newVel.y);
            }

            if (grounded && Input.GetKeyDown(KeyCode.Space))
            {
                state = State.Jumping;
                rb.velocity = new(rb.velocity.x, 0f, rb.velocity.z);
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }

            if (!grounded && Input.GetKeyUp(KeyCode.Space))
            {
                state = State.Falling;
                rb.velocity = new(rb.velocity.x, jumpCutoff * rb.velocity.y, rb.velocity.z);
            }
        }
        else if (state is State.Lunging)
        {
            if (Vector3.Distance(rb.position, lungePoint) <= 5f)
            {
                state = State.Running;
                camFx.DisableChromaticEffects();
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                // apply force in look direction
                state = State.Jumping;
                camFx.DisableChromaticEffects();
            }
            else
            {
                rb.velocity = lungeVelocity;
            }
        }

        rb.drag = (state is State.Lunging) ? 0 : (grounded ? groundDrag : airDrag);
        rb.velocity = new(rb.velocity.x, Mathf.Max(rb.velocity.y, maxFallSpeed), rb.velocity.z);
    }
}