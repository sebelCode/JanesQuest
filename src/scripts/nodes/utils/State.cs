using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Threading.Tasks.Dataflow;

// A state in a state machine.
[GlobalClass]
public partial class State : Node
{	

	[Export]
	public StateMachine StateMachine;

	#nullable enable
	// Called when the state is entered.
	public virtual void OnStateEntered(string lastState, Variant? flags = null)
	{
		//GD.Print("State entered!", flags);
	}
	#nullable disable

	// Called every frame on process.
	public virtual void StateProcess(double delta)
	{
		
	}

	// Called every physics frame.
	public virtual void StatePhysicsProcess(double delta)
	{	
		
	}

	#nullable enable
	// Called when the state is exited.
	public virtual void OnStateExited(string nextState, Variant? flags = null)
	{
		//GD.Print("State exited!", flags);
	}
	#nullable disable
}
