using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Threading.Tasks.Dataflow;

// A state in a state machine.
public partial class State : Node
{	

	[Export]
	private Player plr;


	[Export]
	private bool right;

	#nullable enable
	// Called when the state is entered.
	public void OnStateEntered(string lastState, Dictionary? flags = null)
	{
		GD.Print("State entered!", flags);
	}
	#nullable disable

	// Called every frame on process.
	public void StateProcess(double delta)
	{
		
	}

	// Called every physics frame.
	public void StatePhysicsProcess(double delta)
	{	
		if (right)
		{
			plr.MoveAndCollide(new Vector2(1.0f, 0.0f));
		}
		else
		{
			plr.MoveAndCollide(new Vector2(-1.0f, 0.0f));
		}
	}

	#nullable enable
	// Called when the state is exited.
	public void OnStateExited(string nextState, Dictionary? flags = null)
	{
		GD.Print("State exited!", flags);
	}
	#nullable disable
}
