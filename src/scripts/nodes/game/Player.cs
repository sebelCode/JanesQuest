using Godot;
using System;
using System.Threading.Tasks;

// Player character.
[GlobalClass]
public partial class Player : CharacterBody2D
{

	[Export]
	public Controller Controller;

	// Onready.
	public StateMachine StateMachine;

	// Onready.
	public RayCast2D WallRayL;

	// Onready.
	public RayCast2D WallRayR;

	public override void _Ready()
	{
		StateMachine = GetNode<StateMachine>("StateMachine");
		WallRayL = GetNode<RayCast2D>("WallRayL");
		WallRayR = GetNode<RayCast2D>("WallRayR");
	}

	// Returns the direction of the slidable wall to the side of the player.
	// 0 if no wall.
	public int GetWallDirection()
	{
		if (WallRayL.IsColliding())
		{
			return -1;
		}

		if (WallRayR.IsColliding())
		{
			return 1;
		}

		return 0;
	}
}
