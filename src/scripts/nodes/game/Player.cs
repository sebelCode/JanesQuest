using Godot;
using System;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{

	// Onready.
	public StateMachine StateMachine;

	public override void _Ready()
	{
		StateMachine = GetNode<StateMachine>("StateMachine");
		
		GetTree().CreateTimer(1.0).Timeout += Timeout;

		
	}

	public void Timeout()
	{
		StateMachine.ChangeState("default");
	}
}
