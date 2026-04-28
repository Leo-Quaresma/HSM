public class Attack : State
{
    readonly PlayerContext ctx;

    public Attack(StateMachine m, State parent, PlayerContext ctx) : base(m, parent)
    {
        this.ctx = ctx;
    }

    protected override void OnEnter()
    {
        ctx.animator.CrossFade(PlayerContext.AnimHashes.Jab, ctx.crossFadeDuration);
    }

    protected override State GetTransition() => ctx.isAttacking ? ((PlayerRoot)Parent).Grounded : null;
}