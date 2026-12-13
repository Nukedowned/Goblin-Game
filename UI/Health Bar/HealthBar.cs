using Godot;
using System;

public partial class HealthBar : Control
{
	public float HP = 4;
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public void decrease_health(float delta)
	{
		HP -= delta;
		if (HP == 0)
		{
			GetTree().ReloadCurrentScene();
		}
	}
}
