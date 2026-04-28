using System.Collections.Generic;

public class TransitionSequencer {
    public readonly StateMachine Machine;

    public TransitionSequencer(StateMachine machine)
    {
        Machine = machine;
    }

    // Request a transition from one state to another.
    public void RequestTransition(State from, State to)
    {
        Machine.ChangeState(from, to);
    }

    // Get the lowest common ancestor of two states.
    public static State LowestCommonAncestor(State a, State b)
    {
        // Iterate through the ancestors of a and map them.
        var aParents = new HashSet<State>();
        for (State s = a; s != null; s = s.Parent) aParents.Add(s);

        // Now compare them to the ancestors of b until we find a match.
        for (var s = b; s != null; s = s.Parent)
            if(aParents.Contains(s)) return s;

        // No common ancestor found.
        return null;
    }

}