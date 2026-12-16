using Godot;
using System;
using System.Threading.Tasks;

// Player character.
[GlobalClass]
public partial class Player : CharacterBody2D
{

	// Speed when moving horizontally.
	public const float RunSpeed = 360.0f;

	// The rate at which the player's horizontal velocity moves to _runSpeed.
	// Multiplied by delta.
	public const float Acceleration = 4200.0f;

	// Gravity that is applied if the player's vertical velocity is upwards.
	public const float SlowGravity = 2000.0f;

	// Gravity applied (in general)
	public const float Gravity = 4750.0f;

	// Speed when falling
	public const float FallSpeed = 900.0f;

	// Maximum falling speed
	public const float FastFallSpeed = 1050.0f;

	// How fast to move upwards when jumping
	public const float JumpForce = -450.0f;

	public bool CanJump = false;

	public int LastDirection = 0;

	[Export]
	public Controller Controller;

	// Onready.
	public StateMachine StateMachine;

	// Onready. Used to detect walls on the left for wall jumps.
	public RayCast2D WallRayL;

	// Onready. Used to detect walls on the right for wall jumps.
	public RayCast2D WallRayR;

	private RayCast2D _groundRay;

	// Onready.
	private Timer _jumpTimer;

	// Onready.
	private Timer _jumpBuffer;

	// Onready.
	private Timer _coyoteTimer;


	public override void _Ready()
	{
		StateMachine = GetNode<StateMachine>("StateMachine");
		WallRayL = GetNode<RayCast2D>("WallRayL");
		WallRayR = GetNode<RayCast2D>("WallRayR");

		_groundRay = GetNode<RayCast2D>("GroundRay");

		_jumpBuffer = GetNode<Timer>("JumpBuffer");
		_jumpTimer = GetNode<Timer>("JumpTimer");
		_coyoteTimer = GetNode<Timer>("CoyoteTimer");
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

	private Vector2 ApplyGeneralGravity(Vector2 velocity, double delta)
	{
		// Gravity
		float currentGravity = Gravity;

		if (velocity.Y <= 0.0f)
		{
			currentGravity = SlowGravity;
		}
		velocity.Y = Mathf.MoveToward(velocity.Y, FallSpeed, currentGravity * (float)delta);

		if (velocity.Y >= FallSpeed)
		{
			velocity.Y = FastFallSpeed;
		}

		return velocity;
	}

	// Moves player up if the jump button is held, accounting for jump buffer and coyote time.
	private Vector2 HandleGeneralJump(Vector2 velocity, bool canWallJump)
	{
		if (Controller.IsActionPressed("jump"))
		{
			
			if ((CanJump || _coyoteTimer.TimeLeft > 0.0f) && _jumpTimer.TimeLeft <= 0.0f)
			{

				_jumpTimer.Start();
				_jumpBuffer.Stop();
				_coyoteTimer.Stop();
				CanJump = false;
			}

			if (_jumpTimer.TimeLeft > 0.0f)
			{	

				velocity.Y = JumpForce;

				// Bumped head on ceiling, interrupt jump
				if (IsOnCeiling())
				{
					velocity.Y = 0.0f;
					_jumpTimer.Stop();
				}
			}
		}
		else
		{
			_jumpTimer.Stop();
		}

		return velocity;
	}

	// Handles jump and gravity simultaneously. Also does wall jumps, and if allowed, diving.
	// The reason for most of this physics code being here instead of in PlayerStatePhysics is because both the physics state and skating state need to use this.
	public Vector2 ApplyGeneralVerticalPhysics(Vector2 velocity, double delta, bool allowDive)
	{
		int wallDirection = GetWallDirection();
		bool canWallJump = wallDirection != 0 && IsOnWall();

		// Reset vertical velocity on the groumd.
		if (IsOnFloor())
		{
			velocity.Y = 0.0f;

			if ((!Controller.IsActionPressed("jump")) || _jumpBuffer.TimeLeft > 0.0f)
			{
				
				CanJump = true;
				_coyoteTimer.Stop();
			}
		}
		else
		{	

			velocity = ApplyGeneralGravity(velocity, delta);

			// Jump buffer. Allows regular jumps and wall jumps.
			if (Controller.IsActionJustPressed("jump"))
			{	

				if (allowDive && !(_groundRay.IsColliding() || canWallJump))
				{
					Variant flags = Variant.CreateFrom(LastDirection);
					StateMachine.ChangeState("Diving", flags);
					return velocity;
				}
				
				_jumpBuffer.Start();
				
			}

			// Wall jump.
			if (canWallJump && (Controller.IsActionJustPressed("jump") || (_jumpBuffer.TimeLeft > 0.0f && Controller.IsActionPressed("jump")) ))
			{
				_jumpBuffer.Stop();
				CanJump = false;
				velocity.Y = JumpForce * 1.3f;
				velocity.X = -wallDirection * RunSpeed * 2.2f;
			}

			// Coyote time
			if (CanJump)
			{	
				_coyoteTimer.Start();
				CanJump = false;
			}

		}

		velocity = HandleGeneralJump(velocity, canWallJump);
		
		return velocity;
	}
}
