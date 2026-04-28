using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    // We'll use a context with relevant variables so we can pass the class as an argument to states
    [Header("Context")]
    public PlayerContext ctx = new();

    [Header("References")]
    [SerializeField] Inputs inputs;
    [SerializeField] Rigidbody2D rb;

    [Header("Ground Check")]
    public Transform groundCheck;
    public LayerMask groundMask;
    public float groundCheckRadius = 0.1f;
    public bool drawGizmos = true;

    StateMachine machine;
    State root;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        ctx.rb = rb;
        ctx.animator = GetComponentInChildren<Animator>();

        root = new PlayerRoot(null, ctx);
        var builder = new StateMachineBuilder(root);
        machine = builder.Build();
    }

    void OnEnable()
    {
        inputs.Move += OnMove;
        inputs.JumpPressed += OnJumpPressed;
        inputs.JumpReleased += OnJumpReleased;
        inputs.Attack += OnAttack;
    }

    void OnDisable()
    {
        inputs.Move -= OnMove;
        inputs.JumpPressed -= OnJumpPressed;
        inputs.JumpReleased -= OnJumpReleased;
        inputs.Attack -= OnAttack;
    }

    void OnMove(Vector2 v) => ctx.moveInput = v;
    void OnJumpPressed() => ctx.jumpPressed = true;
    void OnJumpReleased() => ctx.jumpReleased = true;

    void OnAttack() => ctx.isAttacking = true;

    private void Update()
    {
        ctx.grounded = IsGrounded();
        Flip();
        CountCounters();

        machine.Tick(Time.deltaTime);

        bool hasInput = Mathf.Abs(ctx.moveInput.x) > 0.01f;

        bool isTurning =
            hasInput &&
            Mathf.Sign(ctx.velocity.x) != Mathf.Sign(ctx.moveInput.x) &&
            Mathf.Abs(ctx.velocity.x) > 0.01f;

        if (!hasInput)
            ctx.currentAccel = ctx.decel;
        else if (isTurning)
            ctx.currentAccel = ctx.turnAccel;
        else
            ctx.currentAccel = ctx.accel;

    }

    void FixedUpdate()
    {
        var v = rb.linearVelocity;
        v.x = ctx.velocity.x;
        rb.linearVelocity = v;

        ctx.velocity = rb.linearVelocity;
    }

    void CountCounters()
    {
        if (!ctx.grounded) ctx.coyoteTimeCounter -= Time.deltaTime;
        else ctx.coyoteTimeCounter = ctx.coyoteTime;

        if (ctx.jumpBufferCounter > 0) ctx.jumpBufferCounter -= Time.deltaTime;
    }

    bool IsGrounded() => Physics2D.OverlapCircle(groundCheck.transform.position, groundCheckRadius, groundMask);

    void Flip()
    {
        transform.rotation = ctx.moveInput.x > 0 ? Quaternion.Euler(0, 0, 0) : ctx.moveInput.x < 0 ? Quaternion.Euler(0, 180, 0) : transform.rotation;
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos || groundCheck == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.transform.position, groundCheckRadius);
    }


}
