using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

// A state in a state machine.
public partial class State : Node
{	
	#nullable enable
	// Called when the state is entered.
	public void OnStateEntered(string lastState, Dictionary? flags = null)
	{
		
	}
	#nullable disable

	// Called every frame on process.
	public void StateProcess(double delta)
	{
		
	}

	// Called every physics frame.
	public void StatePhysicsProcess(double delta)
	{
		
	}

	#nullable enable
	// Called when the state is exited.
	public void OnStateExited(string nextState, Dictionary? flags = null)
	{
		
	}
	#nullable disable
}
