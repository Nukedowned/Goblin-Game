using Godot;
using System;
using System.Reflection.Metadata;

public partial class Goblin : CharacterBody2D
{
	[ExportGroup("Movement")] 
	[Export] public float Speed = 300.0f;
	[Export] public float JumpVelocity = -600.0f;
	[Export] public float Slam = 400.0f;
	[Export] public float Dash = 1000.0f;
	[Export] private double _dashTimer = 2;
	[Export] private float _dashTimerReset = 2f;
	
	private bool _isDashing = false;
	private Vector2 velocity  = new Vector2();
	
	private AnimationTree _animationTree;
	
	private Sprite2D _sprite;


	public override void _Ready()
	{
		_animationTree = GetNode<AnimationTree>("AnimationTree");
		_animationTree.Active = true;
		
		_sprite = GetNode<Sprite2D>("Goblin sprite");
		
	}
	
	
	
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		if (!_isDashing)
		{

			// Handle Jump.
			if (Input.IsActionJustPressed("jump") && IsOnFloor())
			{
				velocity.Y = JumpVelocity;
				_animationTree.Set("parameters/OneShotJump/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
			}

			// Get the input direction and handle the movement/deceleration.
			Vector2 direction = Input.GetVector("left", "right", "up", "down");
			if (direction != Vector2.Zero)
			{
				velocity.X = direction.X * Speed;

			}
			else
			{
				velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			}

			if (Input.IsActionJustPressed("right") && IsOnFloor())
			{
				_animationTree.Set("parameters/OneShotWalk/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
			}
			else if (Input.IsActionJustReleased("right") && IsOnFloor())
			{
				_animationTree.Set("parameters/OneShotWalk/request", (int)AnimationNodeOneShot.OneShotRequest.Abort);
			}

			if (Input.IsActionJustPressed("left") && IsOnFloor())
			{
				_animationTree.Set("parameters/OneShotWalk/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
			}
			
			else if (Input.IsActionJustReleased("left") && IsOnFloor())
			{
				_animationTree.Set("parameters/OneShotWalk/request", (int)AnimationNodeOneShot.OneShotRequest.Abort);
			}

		if (Velocity.X < 0)
			{
				_sprite.FlipH = true;
			}
			else if (Velocity.X > 0)
			{
				_sprite.FlipH = false;
			}
		}
		
	

		Velocity = velocity;
		MoveAndSlide();
	}

	public override void _Process(double delta)
	{
		
		//Dash
		//if (Input.IsActionJustPressed("dash"))
		//{
			//if (Input.IsActionPressed("right"))
			//{
				//GD.Print("dash right");
				//velocity.X = Dash;
				//_isDashing = true;
			//}

			//if (Input.IsActionPressed("left"))
			//{
				//GD.Print("dash left");
				//velocity.X = -Dash;
				//_isDashing = true;
			//}

			//_dashTimer = _dashTimerReset;
		//}

		//if (_isDashing)
		//{
			//_dashTimer -= delta;
			//if (_dashTimer < 0)
			//{
				//_isDashing = false;
			//}
		//}
		//Slam
		if (Input.IsActionPressed("down"))
		{
			this.Velocity = new Vector2(0.0f, 500f) * Slam;
			_animationTree.Set("parameters/OneShotSlam/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
		}
		
		//MoveAndSlide();
	}

	public void jump()
	{
		Velocity= new Vector2(Velocity.X, JumpVelocity);
	}
}

