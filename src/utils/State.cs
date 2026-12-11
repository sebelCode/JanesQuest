using Godot;
using System;

// A state in a state machine.
public partial class State : Node
{	
	// Called when the state is entered.
	public void OnStateEntered(string lastState, ref Godot.Collections.Dictionary flags)
	{
		
	}

	// Called every frame on process.
	public void StateProcess(double delta)
	{
		
	}

	// Called every physics frame.
	public void StatePhysicsProcess(double delta)
	{
		
	}

	// Called when the state is exited.
	public void OnStateExited(string nextState, ref Godot.Collections.Dictionary flags)
	{
		
	}
}
