using UnityEngine;

public abstract class StateMachine : MonoBehaviour
{
    protected State currentState;

    public void SetCurrentState(State state)
    {
        // Whenever a new state is set
        var message = "";
        if (currentState != null)
        {
            // Exit the old one if it exists
            // Note: The currentState will be null if we just started the state machine
            message += $"Exiting {currentState.GetType()} state... ";

            // Call exit state to clean up the state if necessary
            currentState.ExitState();
        }

        // Set the current state
        
        currentState = state;
        message += $"Entering {state.GetType()} state";
        Debug.Log(message);

        // Call enter state to setup the state if necessary
        currentState.EnterState();

    }

    public void ExecuteCurrentState()
    {
        // Execute the current state
        currentState.ExecuteState();
    }

    public virtual void CheckForTransitions()
    {
        // Nothing is defined here... on purpose
        // We want each class derived from StateMachine
        // to make their own decisions on how to transition
        // to other states
    }
}

public class Wander : State
{
    public float lastPositionSelectedTime;
    public Vector3 lastPositionSelected;
    public Wander(StateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void EnterState()
    {
    }

    public override void ExecuteState()
    {
    }

    public override void ExitState()
    {
    }
}

public class Death : State
{
    public Death(StateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void EnterState()
    {
    }

    public override void ExecuteState()
    {
    }

    public override void ExitState()
    {
    }
}

public class Attack : State
{
    public Attack(StateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void EnterState()
    {
    }

    public override void ExecuteState()
    {
    }

    public override void ExitState()
    {
    }
}

public class Chase : State
{
    public Chase(StateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void EnterState()
    {
    }

    public override void ExecuteState()
    {
    }

    public override void ExitState()
    {
    }
}

public abstract class State
{
    protected StateMachine stateMachine;

    // Allow every state to hold a reference to the state machine
    // This is used for grabbing data i.e. NavMeshAgents or Rigidbodies
    // that are attached to the AI
    public State(StateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    // Abstract methods that all states must implement
    public virtual void EnterState()
    {
    }

    public virtual void ExecuteState()
    {
    }

    public virtual void ExitState()
    {
    }
}