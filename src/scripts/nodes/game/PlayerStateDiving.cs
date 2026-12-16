using Godot;
using System;

// State for diving. Diagonal downwards movement in a given horizontal direction until the ground or a wall is hit.
// It is assumed that the StateMachine set for this node and the player's node are the same.
public partial class PlayerStateDiving : State
{

	private const float _diveSpeed = 720.0f;

	[Export]
	private Player _player;

	private int _currentDirection = 0;

	public override void OnStateEntered(string lastState, Variant? flags = null)
	{
		_currentDirection = (int)flags.Value;
		GD.Print("Started dive");
	}

	public override void StatePhysicsProcess(double delta)
	{	
		Vector2 velocity = new Vector2(_currentDirection * _diveSpeed, _diveSpeed);

		_player.Velocity = velocity;
		_player.MoveAndSlide();

		if (_player.IsOnFloor())
		{
			Variant flags = Variant.CreateFrom(_currentDirection);
			StateMachine.ChangeState("Skating", flags);
		}
	}
}
