using Godot;
using System;

// A node that switches between multiple states. Used to separate complex logic and lots of it.
public partial class StateMachine : Node
{	

	public const Variant None = Variant.From(0);

	[Signal]
	public delegate void StateChangedEventHandler(string last, string next);

	// State configuration.
	[Export]
	public Godot.Collections.Dictionary<string, State>  States = [];

	// The name of the state machine's current state. Setting this property manually may not work as expected. Use ChangeState.
	[Export]
	public String CurrentStateName;
	
	// Changes the state. The parameter nextState must match one of the keys provided in the dictionary States.
	public void ChangeState(string nextState, Variant flags = None)
	{	

		State oldStateNode = States[CurrentStateName];
		oldStateNode?.OnStateExited(nextState, flags);

		State nextStateNode = States[nextState];

		if (nextStateNode != null)
		{
			nextStateNode.OnStateEntered(nextState, flags);
		} 
		else
		{
			nextState = "";
		}

		EmitSignal(StateMachine.SignalName.StateChanged, CurrentStateName, nextState);
		CurrentStateName = nextState;

	}

	// Change to the initial state.
	public override void _Ready()
	{
		ChangeState(CurrentStateName);
	}

	// If it exists, call the StateProcess method of the current state
	public override void _Process(double delta)
	{
		State CurrentState = States[CurrentStateName];
		CurrentState?.StateProcess(delta);
	}

	// If it exists, call the StatePhysicsProcess method of the current state
	public override void _PhysicsProcess(double delta)
	{
		State CurrentState = States[CurrentStateName];
		CurrentState?.StatePhysicsProcess(delta);
	}
}
