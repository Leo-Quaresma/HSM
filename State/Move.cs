using UnityEngine;

public class Move : State
{
    readonly PlayerContext ctx;
    public Move(StateMachine m, State parent, PlayerContext ctx) : base(m, parent)
    {
        this.ctx = ctx;

    }

    protected override void OnEnter()
    {
        Debug.Log("Entering Move state");
        ctx.animator.CrossFade(PlayerContext.AnimHashes.Move, ctx.crossFadeDuration);
    }

    protected override State GetTransition()
    {
        if (!ctx.grounded) return ((PlayerRoot)Parent).Airborne;

        return Mathf.Abs(ctx.moveInput.x) <= 0.01f ? ((Grounded)Parent).Idle : null;
    }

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