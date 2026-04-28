using UnityEngine;

public class Airborne : State
{
    readonly PlayerContext ctx;
    protected bool isFalling;

    public Airborne(StateMachine m, State parent, PlayerContext ctx): base(m, parent)
    {
        this.ctx = ctx;
    }

    protected override State GetTransition() => ctx.grounded ? ((PlayerRoot)Parent).Grounded : null;

    protected override void OnEnter()
    {
        // Determine immediately if we are falling (e.g., walking off a ledge) or jumping
        isFalling = ctx.velocity.y <= 0f;
        PlayVerticalAnimation();
    }

    protected override void OnUpdate(float deltaTime)
    {
        // Handle horizontal movement
        var targetSpeed = ctx.moveInput.x * ctx.moveSpeed;
        ctx.velocity.x = Mathf.MoveTowards(ctx.velocity.x, targetSpeed, ctx.accel * deltaTime);

        // Monitor vertical velocity to detect the apex of the jump
        bool currentlyFalling = ctx.velocity.y <= 0f;

        if (currentlyFalling != isFalling)
        {
            isFalling = currentlyFalling;
            PlayVerticalAnimation();
        }
    }

    private void PlayVerticalAnimation()
    {
        // A 0f crossfade gives that snappy, responsive feel necessary for 2D platformers
        int animHash = isFalling ? PlayerContext.AnimHashes.Fall : PlayerContext.AnimHashes.Jump;
        ctx.animator.CrossFade(animHash, 0f);
    }
}
