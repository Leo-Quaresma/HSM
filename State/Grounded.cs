public class Grounded : State
{
    readonly PlayerContext ctx;
    public readonly Idle Idle;
    public readonly Move Move;
    public Grounded(StateMachine m, State parent, PlayerContext ctx) : base(m, parent)
    {
        this.ctx = ctx;
        Idle = new(m, this, ctx);
        Move = new(m, this, ctx);
    }

    protected override State GetInitialState() => Idle;

    protected override State GetTransition()
    {
        if (ctx.isAttacking) {
            return ((PlayerRoot)Parent).Attack;
        }

        //Check if jump was pressed to switch to airborne branch or
        if (ctx.jumpPressed) { 
            ctx.jumpPressed = false;
            var rb = ctx.rb;

            if (rb != null) {
                var v = rb.linearVelocity;
                v.y = ctx.jumpForce;
                rb.linearVelocity = v;
            }

            return ((PlayerRoot)Parent).Airborne;
        }
        // if the player isn't grounded for whatever reason
        return ctx.grounded ? null : ((PlayerRoot)Parent).Airborne;
    }
}
