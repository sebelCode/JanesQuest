using Godot;
using Godot.Collections;
using System;

// State for main player physics code.
public partial class PlayerStatePhysics : State
{
	
	// Speed when moving horizontally.
	private const float _runSpeed = 360.0f;

	// The rate at which the player's horizontal velocity moves to _runSpeed.
	// Multiplied by delta.
	private const float _acceleration = 4200.0f;

	// Gravity that is applied if the player's vertical velocity is upwards.
	private const float _slowGravity = 2000.0f;

	// Gravity applied (in general)
	private const float _gravity = 4750.0f;

	private const float _fallSpeed = 900.0f;

	private const float _fastFallSpeed = 1050.0f;
	
	private bool _canJump = false;

	// Whether the last jump was a wall jump or not.
	private bool _didWallJump = false;
	private int _lastWallJumpDirection = 0;

	[Export]
	private Player _player;

	[Export]
	private Timer _jumpTimer;

	[Export]
	private Timer _jumpBuffer;

	[Export]
	private Timer _coyoteTimer;
	
	#nullable enable
	public override void OnStateEntered(string lastState, Variant? flags = null)
	{
		flags = (Dictionary)flags;
		GD.Print(flags);
	}
	#nullable disable

	private Vector2 ApplyGravity(Vector2 velocity, double delta)
	{
		// Gravity
		float currentGravity = _gravity;

		if (velocity.Y <= 0.0f)
		{
			currentGravity = _slowGravity;
		}
		velocity.Y = Mathf.MoveToward(velocity.Y, _fallSpeed, currentGravity * (float)delta);

		if (velocity.Y >= _fallSpeed)
		{
			velocity.Y = _fastFallSpeed;
		}

		return velocity;
	}

	private Vector2 HandleJump(Vector2 velocity, bool canWallJump)
	{
		if (_player.Controller.IsActionPressed("jump"))
		{
			
			if ((_canJump || canWallJump || _coyoteTimer.TimeLeft > 0.0f) && _jumpTimer.TimeLeft <= 0.0f)
			{
				_didWallJump = canWallJump && !_canJump;

				_jumpTimer.Start();
				_jumpBuffer.Stop();
				_coyoteTimer.Stop();
				_canJump = false;

				// Thrust player away from wall
				if (_didWallJump)
				{
					_lastWallJumpDirection = _player.GetWallDirection();
					velocity.X = -(float)_lastWallJumpDirection * _runSpeed;
				}
			}

			if (_jumpTimer.TimeLeft > 0.0f)
			{	

				// Thrust player away from wall but only if they are holding left or right
				float direction = _player.Controller.GetAxis("left", "right");
				if (_didWallJump && !Mathf.IsZeroApprox(direction))
				{
					velocity.X = -(float)_lastWallJumpDirection * _runSpeed;
				}

				velocity.Y = -450.0f;

				// Bumped head on ceiling, interrupt jump
				if (_player.IsOnCeiling())
				{
					velocity.Y = 0.0f;
					_jumpTimer.Stop();
					_didWallJump = false;
				}
			}
		}
		else
		{
			_jumpTimer.Stop();
			_didWallJump = false;
			_lastWallJumpDirection = 0;
		}

		return velocity;
	}

	public override  void StatePhysicsProcess(double delta)
	{	

		Vector2 velocity = _player.Velocity;

		float direction = _player.Controller.GetAxis("left", "right");
		int directionSign = Mathf.Sign(direction);

		velocity.X = Mathf.MoveToward(velocity.X, direction * _runSpeed, _acceleration * (float)delta);

		int wallDirection = _player.GetWallDirection();
		bool canWallJump = wallDirection == directionSign && directionSign != 0 && _player.IsOnWall();

		// Reset vertical velocity on the groumd.
		if (_player.IsOnFloor())
		{
			velocity.Y = 0.0f;

			if ((!_player.Controller.IsActionPressed("jump")) || _jumpBuffer.TimeLeft > 0.0f)
			{
				_canJump = true;
				_coyoteTimer.Stop();
			}
		}
		else
		{	

			velocity = ApplyGravity(velocity, delta);

			// Jump buffer
			if (_player.Controller.IsActionJustPressed("jump"))
			{
				_jumpBuffer.Start();
			}

			// Coyote time
			if (_canJump)
			{	
				_coyoteTimer.Start();
				_canJump = false;
			}

		}

		velocity = HandleJump(velocity, canWallJump);

		_player.Velocity = velocity;
		_player.MoveAndSlide();

	}

	#nullable enable
	public override void OnStateExited(string nextState, Variant? flags = null)
	{
		GD.Print("State exited!", flags);
	}
	#nullable disable
}
