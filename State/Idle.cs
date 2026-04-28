using UnityEngine;

public class Idle : State {
    readonly PlayerContext ctx;
    public Idle(StateMachine m, State parent, PlayerContext ctx) : base(m, parent)
    {
        this.ctx = ctx;
    }

    protected override void OnEnter()
    {
        Debug.Log("Entering Idle state");
        ctx.animator.CrossFade(PlayerContext.AnimHashes.Idle, ctx.crossFadeDuration + 0.5f);
    }

    // If we have any input at x move to the move state
    protected override State GetTransition() => Mathf.Abs(ctx.moveInput.x) > 0.01f ? ((Grounded)Parent).Move : null;
    protected override void OnUpdate(float deltaTime)
    {
        var targetSpeed = ctx.moveInput.x * ctx.moveSpeed;

        ctx.velocity.x = Mathf.MoveTowards(
            ctx.velocity.x,
            targetSpeed,
            ctx.currentAccel * deltaTime
        );
    }
}