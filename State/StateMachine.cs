using System.Collections.Generic;
public class StateMachine
{
    public readonly State Root;
    public readonly TransitionSequencer Sequencer;
    bool started;
    public StateMachine(State root)
    {
        Root = root;
        Sequencer = new TransitionSequencer(this);
    }

    public void Start()
    {
        if (started) return;
        
        started = true;
        Root.Enter();
    }

    public void Tick(float deltaTime)
    {
        if (!started) Start();
        InternalTick(deltaTime);
    }

    public void InternalTick(float deltaTime) => Root.Update(deltaTime);

    // Get to the Lowest Common Ancestor of the two states, then exit from the "from" state up to (but not including) the LCA, and then enter from the LCA down to the "to" state.
    public void ChangeState(State from, State to)
    {
        if (from == to || from == null || to == null) return;

        State lca = TransitionSequencer.LowestCommonAncestor(from, to);

        // Get to the LCA
        for (State s = from; s != lca; s = s.Parent) s.Exit();

        // Now enter the "to" state from the LCA down. We use a stack.
        var stack = new Stack<State>();
        for (State s = to; s != lca; s = s.Parent) stack.Push(s);

        while (stack.Count > 0) stack.Pop().Enter();
    }
}
