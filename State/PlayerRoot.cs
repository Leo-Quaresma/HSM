public class PlayerRoot : State
{
    public readonly Grounded Grounded;
    public readonly Airborne Airborne;
    public readonly Attack Attack;
    readonly PlayerContext ctx;

    public PlayerRoot(StateMachine m, PlayerContext ctx): base(m, null)
    {
        this.ctx = ctx;
        Grounded = new Grounded(m, this, ctx);
        Airborne = new Airborne(m, this, ctx);
        Attack   = new Attack(m, this, ctx);
    }

    // Initial State is grounded
    protected override State GetInitialState() => Grounded;
}