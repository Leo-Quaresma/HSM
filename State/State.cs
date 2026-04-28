
using System.Collections;
using System.Collections.Generic;

public abstract class State
{
    // So the state can ask for a transition
    public readonly StateMachine Machine;

    // Let us walk up to share ancestors
    public readonly State Parent;

    // Live child of the node. Example: Idle is a child of Grounded.
    public State ActiveChild;

    public State(StateMachine machine, State parent)
    {
        Machine = machine;
        Parent = parent;
    }

    protected virtual State GetInitialState() => null; // If null, this is a leaf node. Otherwise, we will enter the returned state immediately after entering this state.
    protected virtual State GetTransition() => null; // If null, we will stay in this state. Otherwise, we will transition to the returned state immediately after entering this state.

    // Lifecyle Hooks
    protected virtual void OnEnter() { }
    protected virtual void OnExit() { }
    protected virtual void OnUpdate(float deltaTime) { }

    internal void Enter()
    {
        if (Parent != null) Parent.ActiveChild = this;
        OnEnter();
        var initialState = GetInitialState();
        if(initialState != null) initialState.Enter();
    }

    internal void Exit()
    {
        if (ActiveChild != null) ActiveChild.Exit();
        ActiveChild = null;
        OnExit();
    }

    internal void Update(float deltaTime)
    {
        State t = GetTransition();
        if (t != null)
        {
            Machine.Sequencer.RequestTransition(this, t);
            return;
        }

        if(ActiveChild != null) ActiveChild.Update(deltaTime);
        
        OnUpdate(deltaTime);
    }

    // Get the leaf node of the active path. Example: if we are in Grounded, and Idle is active, then Leaf() will return Idle.
    public State Leaf()
    {
        State s = this;
        while (s.ActiveChild != null) s = s.ActiveChild;
        return s;
    }


    // Get the path from this node up to the root. Example: if we are in Idle, then GetPathToRoot() will return [Idle, Grounded, Root].
    public IEnumerable<State> PathToRoot()
    {
        for (State s = this; s != null; s = s.Parent) yield return s;
    }
}