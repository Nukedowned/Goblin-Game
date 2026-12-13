using Godot;
using System;



public partial class EnemyG : CharacterBody2D
{
	[Export] public float Speed = 100f;
	[Export] public float Distance = 120f;

	[Export] public float DMG = -1;

	private float _start;
	private int _direction = 1;
	private Control _healthbar;
	

	public override void _Ready()
	{
		_start = GlobalPosition.X;
		_healthbar = GetNode<Control>("Health Bar");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		if (GlobalPosition.X >= _start + Distance || (IsOnWall() && _direction == 1))
		{
			_direction = -1;
		}
		else if (GlobalPosition.X <= _start - Distance || (IsOnWall() && _direction == -1))
		{
			_direction = 1;
		}

		velocity.X = _direction * Speed;
		Velocity = velocity;

		MoveAndSlide();
	}

	public void _on_area_2d_body_entered(Node2D body)
	{
		if (body.Name == "Goblin")
		{
			var y_delta = Position.Y - body.Position.Y;
			
			if (y_delta > 16)
				{
				GD.Print("Goblin won");
				QueueFree();
				body.Call("jump");
				}
			else if (y_delta < 16)
			{
				GD.Print("Goblin died");
				if (_healthbar != null)
				{
					_healthbar.Call("decrease_health");
				}
				else
				{
					GD.Print("error");
				}
			}
		}
	}
	
	
	

}
